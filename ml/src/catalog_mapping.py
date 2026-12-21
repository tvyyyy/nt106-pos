"""Resolve and verify product mapping between Coffee Sales index_1.csv and BobaShop catalog."""
from __future__ import annotations

import re
import sys
from pathlib import Path
from unicodedata import normalize

import pandas as pd

from inspect_db_catalog import get_dsn_from_user_secrets


def norm_text(value: object) -> str:
    if value is None or (isinstance(value, float) and pd.isna(value)):
        return ""
    return " ".join(normalize("NFC", str(value)).split()).casefold()


def load_catalog_from_postgres() -> tuple[pd.DataFrame, str]:
    import psycopg

    dsn = get_dsn_from_user_secrets()
    with psycopg.connect(dsn, options="-c default_transaction_read_only=on") as conn:
        with conn.cursor() as cur:
            cur.execute(
                '''
                SELECT p."ProductID", p."ProductName", c."CategoryID", c."CategoryName",
                       p."Price", p."IsAvailable", COALESCE(p."ImageURL", '')
                FROM "Products" p
                JOIN "Categories" c ON p."CategoryID" = c."CategoryID"
                ORDER BY p."ProductID"
                '''
            )
            rows = cur.fetchall()
    df = pd.DataFrame(
        rows,
        columns=["ProductID", "ProductName", "CategoryID", "CategoryName", "Price", "IsAvailable", "ImageURL"],
    )
    return df, "postgresql"


def load_catalog_from_seed_cs(repo_root: Path) -> tuple[pd.DataFrame, str]:
    seed_path = repo_root / "src" / "Infrastructure" / "BobaShop.Persistence" / "Seeding" / "SeedCatalog.cs"
    text = seed_path.read_text(encoding="utf-8")
    const_map = dict(re.findall(r'public const string (\w+)\s*=\s*"([^"]+)";', text))
    pattern = re.compile(
        r'new\("([A-Z0-9]+)",\s*"([^"]+)",\s*(\w+),\s*(\d+)m,\s*\d+,\s*(true|false),\s*\d+\)'
    )
    rows = []
    for idx, m in enumerate(pattern.finditer(text), start=1):
        code, name, cat_const, price, avail = m.groups()
        rows.append({
            "ProductID": None,
            "Code": code,
            "ProductName": name,
            "CategoryID": None,
            "CategoryName": const_map.get(cat_const, cat_const),
            "Price": int(price),
            "IsAvailable": avail == "true",
            "ImageURL": "",
        })
    return pd.DataFrame(rows), "seed_cs_fallback"


def main() -> int:
    ml_root = Path(__file__).resolve().parents[1]
    repo_root = ml_root.parent
    mapping_csv = ml_root / "config" / "product_mapping.csv"
    index1_csv = ml_root / "data" / "raw" / "coffee_sales" / "index_1.csv"

    mapping_df = pd.read_csv(mapping_csv, encoding="utf-8")
    sales_df = pd.read_csv(index1_csv, encoding="utf-8-sig")
    sales_df["source_key"] = sales_df["coffee_name"].map(norm_text)
    sales_df["has_card"] = sales_df["card"].fillna("").astype(str).str.strip() != ""

    seed, _ = load_catalog_from_seed_cs(repo_root)
    catalog_df, source_mode = load_catalog_from_postgres()
    seed["name_key"] = seed["ProductName"].map(norm_text)
    seed["category_key"] = seed["CategoryName"].map(norm_text)
    catalog_df["category_key"] = catalog_df["CategoryName"].map(norm_text)

    catalog_df["name_key"] = catalog_df["ProductName"].map(norm_text)
    keys = ["category_key", "name_key"]
    catalog_df = catalog_df.merge(seed[keys + ["Code"]], how="left", on=keys, validate="many_to_one")
    additions = seed[~seed.Code.isin(catalog_df.Code)]
    extra = catalog_df[catalog_df.Code.isna()]
    new_categories = set(seed.category_key) - set(catalog_df.category_key)
    dup_catalog = catalog_df[catalog_df.duplicated(subset=["name_key"], keep=False)]

    mapping_df["source_key"] = mapping_df["source_product_name"].map(norm_text)
    mapping_df["boba_key"] = mapping_df["bobashop_product_name"].map(norm_text)

    dup_mapping = mapping_df[mapping_df.duplicated(subset=["source_key"], keep=False)]
    if not dup_mapping.empty or mapping_df.canonical_product_code.duplicated().any():
        raise ValueError("Duplicate Coffee Sales source or target mapping")
    if set(mapping_df.source_key) != set(sales_df.source_key):
        raise ValueError("Mapping and CSV product names differ")
    resolved_rows = []
    missing_items = []
    ambiguous_items = []

    for _, row in mapping_df.iterrows():
        code = row["canonical_product_code"]
        if len(seed[(seed.Code == code) & (seed.name_key == row["boba_key"])]) != 1:
            raise ValueError(f"Invalid catalog mapping for {code}")
        matches = catalog_df[catalog_df.Code == code]
        if len(matches) == 0:
            missing_items.append(row["bobashop_product_name"])
            resolved_rows.append({**row.to_dict(), "ProductID": None, "CategoryName": None, "MatchCount": 0})
        elif len(matches) > 1:
            ambiguous_items.append(row["bobashop_product_name"])
            resolved_rows.append({**row.to_dict(), "ProductID": None, "CategoryName": None, "MatchCount": len(matches)})
        else:
            m = matches.iloc[0]
            resolved_rows.append({
                **row.to_dict(),
                "ProductID": int(m["ProductID"]) if pd.notna(m["ProductID"]) else None,
                "CategoryName": m["CategoryName"],
                "MatchCount": 1,
            })

    resolved_df = pd.DataFrame(resolved_rows)
    mapped_keys = set(resolved_df.loc[resolved_df["MatchCount"] == 1, "source_key"])

    total_products = int(sales_df["source_key"].nunique())
    mapped_products = len(set(sales_df["source_key"]).intersection(mapped_keys))
    total_tx = len(sales_df)
    mapped_tx = int(sales_df["source_key"].isin(mapped_keys).sum())
    card_df = sales_df[sales_df["has_card"]]
    total_card_tx = len(card_df)
    mapped_card_tx = int(card_df["source_key"].isin(mapped_keys).sum())

    if source_mode == "postgresql" and not missing_items and not ambiguous_items:
        out_map = ml_root / "data" / "processed" / "product_id_mapping.csv"
        out_map.parent.mkdir(parents=True, exist_ok=True)
        resolved_df[[
            "source_dataset", "source_product_name", "canonical_product_code",
            "bobashop_product_name", "ProductID", "CategoryName", "mapping_type"
        ]].to_csv(out_map, index=False, encoding="utf-8")

    # Write catalog_analysis.md
    cat_counts = catalog_df.groupby("CategoryName").size().reset_index(name="Count")
    cat_table = "\n".join(f"| {r['CategoryName']} | {r['Count']} |" for _, r in cat_counts.iterrows())
    prod_table = "\n".join(
        f"| {r['ProductID']} | {r['Code'] if pd.notna(r['Code']) else '—'} | {r['ProductName']} | {r['CategoryID']} | {r['CategoryName']} | {int(r['Price']):,} | {r['IsAvailable']} | {r['ImageURL']} |"
        for _, r in catalog_df.iterrows()
    )
    catalog_report = f"""# Báo cáo khảo sát Catalog BobaShop

- **Nguồn dữ liệu khảo sát:** `{source_mode}`
- Chỉ có trong DB: {', '.join(extra.ProductName) or 'Không'}
- Thiếu so với seed: {', '.join(additions.ProductName) or 'Không'}
- Dự kiến thêm {len(new_categories)} danh mục và {len(additions)} món, tổng {len(catalog_df)+len(additions)} món.
- **Tổng số danh mục:** {len(cat_counts)}
- **Tổng số sản phẩm:** {len(catalog_df)}
- **Sản phẩm trùng tên chuẩn hóa trong catalog:** {len(dup_catalog)}

## Phân bổ theo danh mục
| Danh mục | Số sản phẩm |
|---|---:|
{cat_table}

## Danh sách sản phẩm hiện tại
| ProductID | Mã seed | ProductName | CategoryID | CategoryName | Price (VNĐ) | IsAvailable | ImageURL |
|---:|---|---|---:|---|---:|:---:|---|
{prod_table}
"""
    (ml_root / "reports" / "catalog_analysis.md").write_text(catalog_report, encoding="utf-8")

    # Write product_mapping_report.md
    map_table = "\n".join(
        f"| {r['source_product_name']} | {r['canonical_product_code']} | {r['bobashop_product_name']} | "
        f"{int(r['ProductID']) if pd.notna(r['ProductID']) else 'Chờ DB'} | {r['MatchCount']} | {r['mapping_type']} |"
        for _, r in resolved_df.iterrows()
    )
    mapping_report = f"""# Báo cáo Product Mapping (Coffee Sales -> BobaShop)

- **Nguồn catalog đối chiếu:** `{source_mode}`
- **Product coverage (`index_1.csv`):** {mapped_products} / {total_products} ({mapped_products / total_products * 100:.1f}%)
- **Transaction coverage (`index_1.csv`):** {mapped_tx:,} / {total_tx:,} ({mapped_tx / total_tx * 100:.1f}%)
- **Identified (card) transaction coverage:** {mapped_card_tx:,} / {total_card_tx:,} ({mapped_card_tx / total_card_tx * 100:.1f}%)
- **Duplicate mapping rows:** {len(dup_mapping)}
- **Missing mapping:** {len(missing_items)} ({', '.join(missing_items) if missing_items else 'Không'})
- **Ambiguous mapping:** {len(ambiguous_items)} ({', '.join(ambiguous_items) if ambiguous_items else 'Không'})

## Chi tiết 8 sản phẩm mapping
| Source (`index_1.csv`) | Code | BobaShop Name | ProductID | Match | Type |
|---|---|---|---:|---:|---|
{map_table}
"""
    (ml_root / "reports" / "product_mapping_report.md").write_text(mapping_report, encoding="utf-8")

    print(
        f"source={source_mode} | products={mapped_products}/{total_products} | "
        f"tx={mapped_tx}/{total_tx} | card_tx={mapped_card_tx}/{total_card_tx} | "
        f"missing={len(missing_items)} | ambiguous={len(ambiguous_items)}"
    )
    return 2 if missing_items or ambiguous_items else 0


if __name__ == "__main__":
    raise SystemExit(main())
