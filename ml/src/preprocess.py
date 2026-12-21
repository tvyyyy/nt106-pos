"""Prepare independent implicit-feedback datasets without training the model."""
import argparse
import json
from pathlib import Path

import numpy as np
import pandas as pd
from scipy.sparse import csr_matrix, save_npz

from catalog_mapping import norm_text

ROOT = Path(__file__).resolve().parents[1]
RAW = ROOT / "data/raw"
OUT = ROOT / "data/processed"


def coffee_sales(catalog):
    source = pd.read_csv(RAW / "coffee_sales/index_1.csv", dtype={"card": "string"})
    source["card"] = source.card.str.strip()
    source["key"] = source.coffee_name.map(norm_text)
    source["created_at"] = pd.to_datetime(source.datetime, format="mixed", errors="raise")
    source = source.dropna(subset=["card"]).query("card != ''").copy()
    if source.duplicated(["card", "key", "created_at", "cash_type"]).any():
        raise ValueError("Inspect duplicate coffee transactions before aggregation")
    links = pd.read_csv(OUT / "product_id_mapping.csv")
    current = catalog.set_index("product_id")
    for row in links.itertuples():
        item = current.loc[row.ProductID]
        if norm_text(item["name"]) != norm_text(row.bobashop_product_name) or norm_text(item.category) != norm_text(row.CategoryName):
            raise ValueError("Stale product mapping. Run catalog_mapping.py again.")
    lookup = links.set_index(links.source_product_name.map(norm_text)).ProductID
    source["product_id"] = source.key.map(lookup).astype(int)
    # Deterministic within the snapshot. Never serialize the card-to-index lookup.
    source["user_id"] = pd.factorize(source.card, sort=True)[0] + 1
    source["order_id"] = source.index + 1
    source["quantity"] = 1
    return source[["user_id", "product_id", "quantity", "order_id", "created_at"]]


def split_orders(frame, strategy):
    orders = frame[["order_id", "user_id", "created_at"]].drop_duplicates()
    if orders.order_id.duplicated().any():
        raise ValueError("Order spans multiple customers or timestamps")
    orders = orders.sort_values(["created_at", "order_id"])
    if strategy == "temporal":
        val_start = orders.iloc[int(len(orders) * 0.8)].created_at
        test_start = orders.iloc[int(len(orders) * 0.9)].created_at
        test = orders.created_at >= test_start
        valid = orders.created_at >= val_start
    else:
        by_user = orders.groupby("user_id")
        count = by_user.order_id.transform("size")
        rank = by_user.cumcount(ascending=False)
        test = (rank == 0) & (count >= 2)
        valid = (rank == 1) & (count >= 3)
    orders["split"] = np.select([test, valid], ["test", "validation"], default="train")
    return frame.join(orders.set_index("order_id").split, on="order_id", validate="many_to_one")


def prepare(name, frame, users, products, strategy, alpha):
    folder = OUT / name / strategy
    folder.mkdir(parents=True, exist_ok=True)
    rows = split_orders(frame, strategy)
    train = rows[rows.split == "train"]
    if train.empty or rows.isna().any().any() or (rows.quantity <= 0).any():
        raise ValueError(f"Invalid interactions for {name}")
    user_idx = users.get_indexer(train.user_id)
    item_idx = products.get_indexer(train.product_id)
    if not rows.user_id.isin(users).all() or not rows.product_id.isin(products).all():
        raise ValueError("Interaction outside the snapshot")
    matrix = csr_matrix((train.quantity.to_numpy(dtype=np.float32), (user_idx, item_idx)),
                        shape=(len(users), len(products)))
    matrix.sum_duplicates()
    save_npz(folder / "train.npz", matrix)
    confidence = matrix.copy()
    confidence.data = 1 + alpha * np.log1p(matrix.data)
    save_npz(folder / "confidence.npz", confidence)
    history = train.groupby("user_id").order_id.nunique()
    rows["train_orders"] = rows.user_id.map(history).fillna(0).astype(int)
    rows["cold_user"] = rows.train_orders == 0
    rows["unseen_item"] = ~rows.product_id.isin(train.product_id)
    rows["repeat_item"] = pd.MultiIndex.from_frame(rows[["user_id", "product_id"]]).isin(
        pd.MultiIndex.from_frame(train[["user_id", "product_id"]]))
    order_counts = []
    for part in ("train", "validation", "test"):
        subset = rows[rows.split == part].drop(columns="split")
        if part == "train":
            subset = subset[["user_id", "product_id", "quantity", "order_id", "created_at"]]
        subset.to_csv(folder / f"{part}.csv", index=False)
        order_counts.append(subset.order_id.nunique())
    test = rows[rows.split == "test"]
    eligible = test[(test.train_orders >= 3) & ~test.unseen_item]
    warm = test[~test.cold_user & ~test.unseen_item]
    metadata = {
        "alpha": alpha, "shape": list(matrix.shape), "pairs": matrix.nnz,
        "orders": dict(zip(["train", "validation", "test"], order_counts)),
        "train_end": str(train.created_at.max()), "test_start": str(test.created_at.min()),
        "test_users": test.user_id.nunique(), "warm_test_users": warm.user_id.nunique(),
        "eligible_test_users": eligible.user_id.nunique(),
        "cold_test_users": test[test.cold_user].user_id.nunique(),
        "unseen_test_items": test[test.unseen_item].product_id.nunique(),
        "empty_rows": int((matrix.getnnz(axis=1) == 0).sum()),
        "empty_columns": int((matrix.getnnz(axis=0) == 0).sum()),
    }
    (folder / "metadata.json").write_text(json.dumps(metadata, indent=2), encoding="utf-8")
    return (f"| {name} | {strategy} | {len(users)} × {len(products)} | {matrix.nnz} | "
            f"{' / '.join(map(str, order_counts))} | {test.user_id.nunique()} | "
            f"{len(warm.user_id.unique())} | {eligible.user_id.nunique()} | "
            f"{metadata['cold_test_users']} | {metadata['unseen_test_items']} |")


def main(alpha):
    if not np.isfinite(alpha) or alpha <= 0:
        raise ValueError("alpha must be finite and positive")
    catalog = pd.read_csv(RAW / "bobashop/catalog.csv")
    report = [
        "# Dữ liệu đầu vào ALS",
        "",
        "Ma trận CSR có hàng là khách, cột là món. Số cặp chỉ tính trên train. "
        "Khách đủ ngưỡng có ít nhất 3 đơn train và ít nhất một món test từng có trong train của toàn bộ khách.",
        "",
        "| Nguồn | Cách chia | Kích thước | Cặp | Đơn train / validation / test | Khách test | Có lịch sử và món đã biết | Đủ ngưỡng | Khách mới | Món test mới |",
        "|---|---|---:|---:|---:|---:|---:|---:|---:|---:|",
    ]
    for name, prefix in [("coffee_sales", "coffee"), ("bobashop", "boba"), ("synthetic", "synthetic")]:
        if name == "coffee_sales":
            frame = coffee_sales(catalog)
            user_ids = frame.user_id.unique()
            item_ids = frame.product_id.unique()
        else:
            frame = pd.read_csv(RAW / name / "orders.csv")
            frame["created_at"] = pd.to_datetime(frame.created_at, utc=True, format="mixed")
            user_ids = pd.read_csv(RAW / name / "users.csv").user_id
            item_ids = catalog.product_id
        users = pd.Index([f"{prefix}:{uid}" for uid in sorted(user_ids)])
        products = pd.Index(sorted(item_ids))
        frame["user_id"] = prefix + ":" + frame.user_id.astype(str)
        frame = frame.sort_values(["created_at", "order_id", "product_id"])
        folder = OUT / name
        folder.mkdir(parents=True, exist_ok=True)
        for filename, index in [("user_mapping", users), ("product_mapping", products)]:
            (folder / f"{filename}.json").write_text(json.dumps(index.tolist()), encoding="utf-8")
        for strategy in ("temporal", "last_order"):
            report.append(prepare(name, frame, users, products, strategy, alpha))
    report.extend([
        "", "## Quy ước",
        "",
        "- Dùng temporal cho benchmark chính. Chia theo thời gian chung 80/10/10, giữ nguyên đơn và các mốc trùng nhau. "
        "last_order giữ đơn cuối cho khách có ít nhất 2 đơn, áp chót cho validation nếu có ít nhất 3. "
        "Cách thứ hai chỉ dùng để khảo sát vì khách khác có thể có dữ liệu muộn hơn.",
        "- Coffee Sales dùng một giao dịch làm một sự kiện, giữ giờ gốc, loại 89 dòng thiếu card. "
        "Mã khách ẩn danh chỉ ổn định trong cùng snapshot. index_2 thiếu card nên không tham gia ALS.",
        "- BobaShop là dữ liệu demo, chỉ lấy Customer và Completed tại thời điểm xuất. "
        "Thời gian chia dựa vào CreatedAt vì thiếu thời điểm hoàn tất. Các dòng cùng món trong một đơn được cộng số lượng.",
        "- Synthetic là dữ liệu mô phỏng riêng theo catalog đang bán. Không dùng để kết luận hiệu quả trên khách thật.",
        "- Mapping JSON theo thứ tự chỉ số bắt đầu từ 0. Cột trống hoặc hàng trống cần fallback. "
        "Các cờ trong validation/test đều đối chiếu với train.",
        f"- train.npz lưu tổng số lượng. confidence.npz lưu 1 + {alpha:g} × ln(1 + số lượng) cho ô có tương tác. "
        "Khi đưa ma trận confidence vào implicit, đặt alpha của thư viện bằng 1. Mỗi lần tuning phải tính lại từ train.npz.",
    ])
    (ROOT / "reports/preprocessing.md").write_text("\n".join(report) + "\n", encoding="utf-8")
    print("\n".join(report[6:12]))


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--alpha", type=float, default=10)
    main(parser.parse_args().alpha)
