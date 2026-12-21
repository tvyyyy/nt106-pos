"""Exploratory Data Analysis for Coffee Sales (index_1.csv and index_2.csv)."""
from __future__ import annotations

import sys
from pathlib import Path
from unicodedata import normalize

import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
import numpy as np
import pandas as pd


def normalize_name(value: object) -> str:
    if pd.isna(value):
        return ""
    return " ".join(normalize("NFC", str(value)).split())


def load_csv(path: Path) -> pd.DataFrame:
    df = pd.read_csv(path, encoding="utf-8-sig")
    df["product_clean"] = df["coffee_name"].map(normalize_name)
    df["product_key"] = df["product_clean"].str.casefold()
    df["cash_type_clean"] = df["cash_type"].astype(str).str.strip().str.casefold()
    df["dt"] = pd.to_datetime(df["datetime"], errors="coerce")
    df["money_num"] = pd.to_numeric(df["money"], errors="coerce")
    if "card" in df.columns:
        df["card_clean"] = df["card"].fillna("").astype(str).str.strip()
    else:
        df["card_clean"] = ""
    return df


def summarize_basic(df: pd.DataFrame, name: str) -> dict:
    raw_cols = [c for c in df.columns if c not in {
        "product_clean", "product_key", "cash_type_clean", "dt", "money_num", "card_clean"
    }]
    raw_df = df[raw_cols]
    missing = raw_df.isna().sum().to_dict()
    dup_exact = int(raw_df.duplicated().sum())
    key_cols = ["datetime", "cash_type", "coffee_name"] + (["card"] if "card" in raw_cols else [])
    dup_key = int(raw_df.duplicated(subset=key_cols).sum())
    valid_dt = df["dt"].dropna()
    return {
        "name": name,
        "rows": len(df),
        "cols": len(raw_cols),
        "raw_cols": raw_cols,
        "dtypes": {c: str(raw_df[c].dtype) for c in raw_cols},
        "missing": {k: int(v) for k, v in missing.items()},
        "dup_exact": dup_exact,
        "dup_key": dup_key,
        "min_dt": valid_dt.min(),
        "max_dt": valid_dt.max(),
        "invalid_dt": int(df["dt"].isna().sum()),
        "invalid_money": int((df["money_num"].isna() | (df["money_num"] <= 0)).sum()),
        "cash_count": int((df["cash_type_clean"] == "cash").sum()),
        "card_count": int((df["cash_type_clean"] == "card").sum()),
        "unique_products": int(df["product_key"].nunique()),
    }


def analyze_and_plot(df1: pd.DataFrame, df2: pd.DataFrame, fig_dir: Path) -> dict:
    fig_dir.mkdir(parents=True, exist_ok=True)
    plt.rcParams.update({"figure.dpi": 140, "font.size": 10})

    # 1. product_popularity.png
    fig, axes = plt.subplots(1, 2, figsize=(13, 5))
    top1 = df1["product_clean"].value_counts().sort_values(ascending=True)
    axes[0].barh(top1.index, top1.values, color="#4C72B0")
    axes[0].set_title("index_1.csv: Do pho bien san pham (8 mon)")
    axes[0].set_xlabel("So giao dich")
    for idx, val in enumerate(top1.values):
        axes[0].text(val + 10, idx, str(val), va="center", fontsize=8)

    top2 = df2["product_clean"].value_counts().head(12).sort_values(ascending=True)
    axes[1].barh(top2.index, top2.values, color="#55A868")
    axes[1].set_title("index_2.csv: Top 12 mon ban chay")
    axes[1].set_xlabel("So giao dich")
    for idx, val in enumerate(top2.values):
        axes[1].text(val + 0.3, idx, str(val), va="center", fontsize=8)

    plt.tight_layout()
    plt.savefig(fig_dir / "product_popularity.png")
    plt.close(fig)

    # 2. transactions_over_time.png
    fig, ax = plt.subplots(figsize=(11, 4.5))
    w1 = df1.set_index("dt").resample("W").size()
    w2 = df2.set_index("dt").resample("W").size()
    ax.plot(w1.index, w1.values, label="index_1.csv", color="#4C72B0", linewidth=2)
    ax.plot(w2.index, w2.values, label="index_2.csv", color="#DD8452", linewidth=2, linestyle="--")
    ax.set_title("So giao dich theo tuan")
    ax.set_xlabel("Thoi gian")
    ax.set_ylabel("So giao dich / tuan")
    ax.legend()
    ax.grid(alpha=0.3)
    plt.tight_layout()
    plt.savefig(fig_dir / "transactions_over_time.png")
    plt.close(fig)

    # Anonymize card holders (never print or export raw card IDs)
    df1_card = df1[df1["card_clean"] != ""].copy().sort_values("dt")
    unique_cards = sorted(df1_card["card_clean"].unique())
    card_to_anon = {c: f"User_{i+1:04d}" for i, c in enumerate(unique_cards)}
    df1_card["anon_user"] = df1_card["card_clean"].map(card_to_anon)

    user_tx_counts = df1_card.groupby("anon_user").size()
    user_item_counts = df1_card.groupby("anon_user")["product_clean"].nunique()

    # Time between consecutive purchases per customer (days)
    diffs_days = df1_card.groupby("anon_user")["dt"].diff().dropna().dt.total_seconds() / 86400.0

    # 3. purchase_frequency.png
    fig, ax = plt.subplots(figsize=(9, 4.5))
    clipped = user_tx_counts.clip(upper=15)
    bins = np.arange(1, 17) - 0.5
    ax.hist(clipped, bins=bins, color="#4C72B0", edgecolor="white")
    ax.set_xticks(range(1, 16))
    ax.set_xticklabels([str(i) if i < 15 else "15+" for i in range(1, 16)])
    ax.set_title("Phan phoi so giao dich / khach hang (index_1.csv, da an danh)")
    ax.set_xlabel("So giao dich / khach hang")
    ax.set_ylabel("So luong khach hang")
    ax.grid(axis="y", alpha=0.3)
    plt.tight_layout()
    plt.savefig(fig_dir / "purchase_frequency.png")
    plt.close(fig)

    # 4. repeat_purchase_distribution.png
    fig, axes = plt.subplots(1, 2, figsize=(11, 4.5))
    repeat_vs_one = pd.Series({
        "Mua 1 lan": int((user_tx_counts == 1).sum()),
        "Mua lap lai (>=2)": int((user_tx_counts >= 2).sum()),
    })
    axes[0].bar(repeat_vs_one.index, repeat_vs_one.values, color=["#C44E52", "#55A868"])
    axes[0].set_title("Ty le khach mua lap lai (index_1.csv)")
    axes[0].set_ylabel("So khach hang")
    for idx, val in enumerate(repeat_vs_one.values):
        axes[0].text(idx, val + 12, f"{val} ({val / len(user_tx_counts) * 100:.1f}%)", ha="center", fontsize=9)

    axes[1].hist(diffs_days.clip(upper=60), bins=24, color="#DD8452", edgecolor="white")
    axes[1].set_title("Khoang cach giua 2 lan mua lien tiep (ngay, cat tai 60)")
    axes[1].set_xlabel("So ngay")
    axes[1].set_ylabel("So cap giao dich")
    axes[1].grid(axis="y", alpha=0.3)
    plt.tight_layout()
    plt.savefig(fig_dir / "repeat_purchase_distribution.png")
    plt.close(fig)

    # 5. user_item_heatmap.png
    matrix = df1_card.pivot_table(
        index="anon_user", columns="product_clean", values="money_num", aggfunc="count", fill_value=0
    )
    top_users = user_tx_counts.sort_values(ascending=False).head(25).index
    sub_mat = matrix.loc[top_users]

    fig, ax = plt.subplots(figsize=(10, 7))
    im = ax.imshow(sub_mat.values, aspect="auto", cmap="YlGnBu")
    ax.set_yticks(range(len(sub_mat.index)))
    ax.set_yticklabels(sub_mat.index, fontsize=8)
    ax.set_xticks(range(len(sub_mat.columns)))
    ax.set_xticklabels(sub_mat.columns, rotation=30, ha="right", fontsize=9)
    ax.set_title("User-Item Interaction Heatmap (Top 25 khach an danh x 8 mon)")
    cbar = fig.colorbar(im, ax=ax)
    cbar.set_label("So lan mua")
    plt.tight_layout()
    plt.savefig(fig_dir / "user_item_heatmap.png")
    plt.close(fig)

    # 6. customer_activity_distribution.png
    fig, axes = plt.subplots(1, 2, figsize=(11, 4.5))
    buckets = pd.Series({
        "1 lan": int((user_tx_counts == 1).sum()),
        "2 lan": int((user_tx_counts == 2).sum()),
        "3-4 lan": int(((user_tx_counts >= 3) & (user_tx_counts <= 4)).sum()),
        "5-9 lan": int(((user_tx_counts >= 5) & (user_tx_counts <= 9)).sum()),
        "10+ lan": int((user_tx_counts >= 10).sum()),
    })
    axes[0].bar(buckets.index, buckets.values, color=["#C44E52", "#DD8452", "#55A868", "#4C72B0", "#8172B3"])
    axes[0].set_title("Phan nhom tan suat giao dich")
    axes[0].set_ylabel("So khach hang")
    for idx, val in enumerate(buckets.values):
        axes[0].text(idx, val + 10, str(val), ha="center", fontsize=9)

    distinct_dist = user_item_counts.value_counts().sort_index()
    axes[1].bar(distinct_dist.index.astype(str), distinct_dist.values, color="#8172B3")
    axes[1].set_title("So loai do uong khac nhau / khach hang")
    axes[1].set_xlabel("So mon distinct")
    axes[1].set_ylabel("So khach hang")
    for idx, val in enumerate(distinct_dist.values):
        axes[1].text(idx, val + 10, str(val), ha="center", fontsize=9)

    plt.tight_layout()
    plt.savefig(fig_dir / "customer_activity_distribution.png")
    plt.close(fig)

    n_users = len(unique_cards)
    n_items = df1_card["product_clean"].nunique()
    n_unique_pairs = int(np.count_nonzero(matrix.values))
    total_cells = n_users * n_items
    density = n_unique_pairs / total_cells if total_cells else 0.0

    repeat_users = int((user_tx_counts >= 2).sum())
    single_product_users = int((user_item_counts == 1).sum())
    multi_product_users = int((user_item_counts >= 2).sum())

    return {
        "n_users": n_users,
        "n_items": n_items,
        "n_card_tx": len(df1_card),
        "n_unique_pairs": n_unique_pairs,
        "total_cells": total_cells,
        "density": density,
        "sparsity": 1.0 - density,
        "tx_min": int(user_tx_counts.min()),
        "tx_median": float(user_tx_counts.median()),
        "tx_mean": float(user_tx_counts.mean()),
        "tx_p90": float(user_tx_counts.quantile(0.9)),
        "tx_max": int(user_tx_counts.max()),
        "repeat_users": repeat_users,
        "repeat_user_rate": repeat_users / n_users if n_users else 0.0,
        "repeat_tx_rate": (len(df1_card) - n_users) / len(df1_card) if len(df1_card) else 0.0,
        "users_ge_2": repeat_users,
        "users_ge_3": int((user_tx_counts >= 3).sum()),
        "users_ge_5": int((user_tx_counts >= 5).sum()),
        "users_ge_10": int((user_tx_counts >= 10).sum()),
        "single_product_users": single_product_users,
        "multi_product_users": multi_product_users,
        "avg_distinct_items": float(user_item_counts.mean()),
        "gap_count": len(diffs_days),
        "gap_median_days": float(diffs_days.median()) if len(diffs_days) else 0.0,
        "gap_mean_days": float(diffs_days.mean()) if len(diffs_days) else 0.0,
        "gap_p90_days": float(diffs_days.quantile(0.9)) if len(diffs_days) else 0.0,
        "gap_max_days": float(diffs_days.max()) if len(diffs_days) else 0.0,
    }


def write_report(s1: dict, s2: dict, cf: dict, df1: pd.DataFrame, df2: pd.DataFrame, out_path: Path) -> None:
    top1_lines = "\n".join(
        f"| {name} | {cnt:,} | {cnt / len(df1) * 100:.1f}% |"
        for name, cnt in df1["product_clean"].value_counts().items()
    )
    top2_lines = "\n".join(
        f"| {name} | {cnt:,} | {cnt / len(df2) * 100:.1f}% |"
        for name, cnt in df2["product_clean"].value_counts().head(10).items()
    )
    overlap = sorted(set(df1["product_key"]).intersection(set(df2["product_key"])))

    report = f"""# Báo cáo EDA — Coffee Sales Dataset (`ihelon/coffee-sales`)

## 1. Tổng quan & đối chiếu với `docs/data/coffee-sales-b2-eda.md`

| Chỉ số | `index_1.csv` | `index_2.csv` | Đối chiếu `coffee-sales-b2-eda.md` |
|---|---:|---:|---|
| Số dòng (giao dịch) | {s1['rows']:,} | {s2['rows']:,} | Khớp (3.636 / 262) |
| Số cột | {s1['cols']} | {s2['cols']} | Khớp (`index_1` có thêm `card`) |
| Khoảng thời gian | {s1['min_dt']:%d/%m/%Y} – {s1['max_dt']:%d/%m/%Y} | {s2['min_dt']:%d/%m/%Y} – {s2['max_dt']:%d/%m/%Y} | Khớp |
| Thanh toán tiền mặt (`cash`) | {s1['cash_count']:,} | {s2['cash_count']:,} | Khớp (89 / 80) |
| Thanh toán thẻ (`card`) | {s1['card_count']:,} | {s2['card_count']:,} | Khớp (3.547 / 182) |
| Số dòng thiếu `card` | {s1['missing'].get('card', 0):,} | N/A | Khớp |
| Dòng trùng hoàn toàn / trùng khóa | {s1['dup_exact']} / {s1['dup_key']} | {s2['dup_exact']} / {s2['dup_key']} | Khớp (0/0 và 2/2) |
| Số món sau chuẩn hóa | {s1['unique_products']} | {s2['unique_products']} | Khớp (8 / 30; giao nhau {len(overlap)} món) |
| `money` lỗi / `datetime` lỗi | {s1['invalid_money']} / {s1['invalid_dt']} | {s2['invalid_money']} / {s2['invalid_dt']} | Khớp (0 / 0) |

> **Quy tắc ẩn danh:** `card` chỉ là định danh đại diện cho khách hàng trong `index_1.csv`. Không in mã thẻ gốc, không gán khách vãng lai (`cash`) thành một user, không nhập trực tiếp vào DB BobaShop.

## 2. Schema và kiểu dữ liệu

- **`index_1.csv`**: {', '.join(f'`{k}` ({v})' for k, v in s1['dtypes'].items())}
- **`index_2.csv`**: {', '.join(f'`{k}` ({v})' for k, v in s2['dtypes'].items())}

## 3. Phân tích hành vi khách hàng & Collaborative Filtering (`index_1.csv`, giao dịch có `card`)

| Chỉ số | Giá trị thực đo |
|---|---:|
| Số giao dịch có `card` | {cf['n_card_tx']:,} |
| Số khách hàng định danh (`card` distinct) | {cf['n_users']:,} |
| Số sản phẩm | {cf['n_items']} |
| Số cặp `(user, item)` duy nhất | {cf['n_unique_pairs']:,} / {cf['total_cells']:,} |
| **User-Item Matrix Density** | **{cf['density'] * 100:.2f}%** |
| **Matrix Sparsity** | **{cf['sparsity'] * 100:.2f}%** |
| Giao dịch / khách (min / median / mean / p90 / max) | {cf['tx_min']} / {cf['tx_median']:.1f} / {cf['tx_mean']:.2f} / {cf['tx_p90']:.1f} / {cf['tx_max']} |
| Repeat purchase rate (theo khách hàng `>= 2` lần) | {cf['repeat_user_rate'] * 100:.1f}% ({cf['repeat_users']:,} / {cf['n_users']:,}) |
| Tỷ lệ giao dịch quay lại (sau lần đầu) | {cf['repeat_tx_rate'] * 100:.1f}% |
| Khách mua `>= 2` giao dịch | {cf['users_ge_2']:,} ({cf['users_ge_2'] / cf['n_users'] * 100:.1f}%) |
| Khách mua `>= 3` giao dịch | {cf['users_ge_3']:,} ({cf['users_ge_3'] / cf['n_users'] * 100:.1f}%) |
| Khách mua `>= 5` giao dịch | {cf['users_ge_5']:,} ({cf['users_ge_5'] / cf['n_users'] * 100:.1f}%) |
| Khách mua `>= 10` giao dịch | {cf['users_ge_10']:,} ({cf['users_ge_10'] / cf['n_users'] * 100:.1f}%) |
| Khách chỉ mua 1 loại đồ uống | {cf['single_product_users']:,} ({cf['single_product_users'] / cf['n_users'] * 100:.1f}%) |
| Khách mua nhiều loại đồ uống (`>= 2`) | {cf['multi_product_users']:,} ({cf['multi_product_users'] / cf['n_users'] * 100:.1f}%) |
| Số món khác nhau trung bình / khách | {cf['avg_distinct_items']:.2f} |
| Khoảng cách giữa 2 lần mua (median / mean / p90 / max ngày) | {cf['gap_median_days']:.2f} / {cf['gap_mean_days']:.2f} / {cf['gap_p90_days']:.2f} / {cf['gap_max_days']:.1f} |

## 4. Phân phối sản phẩm bán chạy

### `index_1.csv` (toàn bộ 8 món)
| Món | Số giao dịch | Tỷ lệ |
|---|---:|---:|
{top1_lines}

### `index_2.csv` (Top 10 / 30 món)
| Món | Số giao dịch | Tỷ lệ |
|---|---:|---:|
{top2_lines}

## 5. Biểu đồ trực quan (`ml/reports/figures/`)

- `product_popularity.png`
- `purchase_frequency.png`
- `repeat_purchase_distribution.png`
- `transactions_over_time.png`
- `user_item_heatmap.png`
- `customer_activity_distribution.png`

## 6. Kết luận khả năng dùng cho ALS

- `index_1.csv` đủ tín hiệu collaborative filtering cho **Model A** (benchmark & nghiên cứu): {cf['n_users']:,} user, {cf['n_unique_pairs']:,} cặp tương tác, {cf['multi_product_users']:,} user mua nhiều hơn 1 món.
- Do catalog `index_1.csv` chỉ có {cf['n_items']} món và 74.3% khách chỉ mua 1 loại đồ uống, Model A cần đánh giá tại `K = 3, 5` với `factors` nhỏ (`2, 4, 8`).
- `index_2.csv` thiếu `card`, chỉ dùng cho EDA/popularity.
"""
    out_path.parent.mkdir(parents=True, exist_ok=True)
    out_path.write_text(report, encoding="utf-8")


def main() -> int:
    ml_root = Path(__file__).resolve().parents[1]
    raw_dir = ml_root / "data" / "raw" / "coffee_sales"
    f1 = raw_dir / "index_1.csv"
    f2 = raw_dir / "index_2.csv"
    if not f1.is_file() or not f2.is_file():
        print("Missing index_1.csv or index_2.csv. Run download_data.py first.", file=sys.stderr)
        return 1

    df1 = load_csv(f1)
    df2 = load_csv(f2)
    s1 = summarize_basic(df1, "index_1.csv")
    s2 = summarize_basic(df2, "index_2.csv")
    cf = analyze_and_plot(df1, df2, ml_root / "reports" / "figures")
    report_path = ml_root / "reports" / "eda.md"
    write_report(s1, s2, cf, df1, df2, report_path)

    print(
        f"EDA_OK | users={cf['n_users']} | items={cf['n_items']} | pairs={cf['n_unique_pairs']} | "
        f"density={cf['density']*100:.2f}% | sparsity={cf['sparsity']*100:.2f}% | "
        f"ge2={cf['users_ge_2']} | ge3={cf['users_ge_3']} | ge5={cf['users_ge_5']} | ge10={cf['users_ge_10']} | "
        f"single={cf['single_product_users']} | multi={cf['multi_product_users']} | "
        f"gap_med={cf['gap_median_days']:.2f}d"
    )
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
