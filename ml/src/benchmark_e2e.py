"""Benchmark ALS recommendations and analyze personalization across 5 customer segments."""
from __future__ import annotations

import json
import time
from pathlib import Path

import numpy as np
import pandas as pd

from src.evaluate import ARTIFACTS, PROCESSED, ROOT
from src.export_recommendations import export_recommendations


def main() -> None:
    raw_dir = ROOT / "data" / "raw" / "bobashop"
    proc_dir = PROCESSED / "bobashop"
    split_dir = proc_dir / "temporal"
    art_dir = ARTIFACTS / "bobashop"

    catalog = pd.read_csv(raw_dir / "catalog.csv").set_index("product_id")
    train_df = pd.read_csv(split_dir / "train.csv")
    train_df["user_id"] = train_df["user_id"].astype(str).str.split(":").str[-1].astype(int)
    metrics = json.loads((art_dir / "metrics.json").read_text(encoding="utf-8"))

    t0 = time.perf_counter()
    rec_path = export_recommendations(top_n=15)
    export_time = time.perf_counter() - t0

    t1 = time.perf_counter()
    recs_json = json.loads(rec_path.read_text(encoding="utf-8"))
    load_json_time = time.perf_counter() - t1

    users_recs = recs_json["users"]
    model_size_kb = (art_dir / "als_model.npz").stat().st_size / 1024
    json_size_kb = rec_path.stat().st_size / 1024

    # Global Most Popular baseline from train
    pop_top5 = (
        train_df.groupby("product_id")["quantity"]
        .sum()
        .sort_values(ascending=False)
        .head(5)
        .index.tolist()
    )
    pop_top5_names = [catalog.loc[pid, "name"] for pid in pop_top5]

    # Map user_id -> category affinity
    train_cat = train_df.join(catalog[["name", "category"]], on="product_id")
    user_orders = train_df.groupby("user_id")["order_id"].nunique()

    def find_user_by_cat(cat_name: str, min_orders: int = 3) -> int | None:
        sub = train_cat[train_cat["category"] == cat_name]
        if sub.empty:
            return None
        counts = sub.groupby("user_id")["quantity"].sum().sort_values(ascending=False)
        for uid in counts.index:
            if user_orders.get(uid, 0) >= min_orders and str(uid) in users_recs:
                return int(uid)
        return None

    coffee_u = find_user_by_cat("Cà phê")
    milktea_u = find_user_by_cat("Trà sữa")
    fruittea_u = find_user_by_cat("Trà trái cây")
    low_hist_users = [int(u) for u, c in user_orders.items() if 1 <= c <= 2 and str(u) in users_recs]
    low_u = low_hist_users[0] if low_hist_users else None

    segments = [
        ("Khách thường mua cà phê", coffee_u),
        ("Khách thường mua trà sữa", milktea_u),
        ("Khách thường mua trà trái cây", fruittea_u),
        ("Khách có ít lịch sử (1-2 đơn)", low_u),
        ("Khách mới (chưa có đơn)", None),
    ]

    segment_rows = []
    for label, uid in segments:
        if uid is None:
            segment_rows.append({
                "segment": label,
                "anon_user": "new_user",
                "orders": 0,
                "top3_bought": "Không có",
                "als_top5": "Fallback (Most Popular / Top Rated)",
                "baseline_top5": ", ".join(pop_top5_names),
                "source": "Fallback rule-based",
            })
            continue
        u_df = train_cat[train_cat["user_id"] == uid]
        top3_bought = (
            u_df.groupby("name")["quantity"].sum().sort_values(ascending=False).head(3).index.tolist()
        )
        als_ids = [x["productId"] for x in users_recs[str(uid)][:5]]
        als_names = [catalog.loc[pid, "name"] for pid in als_ids if pid in catalog.index]
        segment_rows.append({
            "segment": label,
            "anon_user": f"u_{uid}",
            "orders": int(user_orders.get(uid, 0)),
            "top3_bought": ", ".join(top3_bought),
            "als_top5": ", ".join(als_names),
            "baseline_top5": ", ".join(pop_top5_names),
            "source": "ALS (recommendations.json)",
        })

    # Personalization metrics across all users in recommendations.json
    top5_sets = [set(x["productId"] for x in v[:5]) for v in users_recs.values()]
    overlaps = []
    for i in range(len(top5_sets)):
        for j in range(i + 1, len(top5_sets)):
            union = len(top5_sets[i] | top5_sets[j])
            if union > 0:
                overlaps.append(len(top5_sets[i] & top5_sets[j]) / union)
    avg_jaccard = float(np.mean(overlaps)) if overlaps else 0.0
    all_rec_items = set().union(*top5_sets) if top5_sets else set()
    pop_top3 = set(pop_top5[:3])
    pop_bias = float(np.mean([len(s & pop_top3) / 5.0 for s in top5_sets])) if top5_sets else 0.0

    summary = {
        "benchmark": {
            "train_time_sec": metrics["training_time_sec"],
            "export_topn_time_sec": export_time,
            "load_json_time_sec": load_json_time,
            "model_size_kb": model_size_kb,
            "json_size_kb": json_size_kb,
        },
        "personalization": {
            "avg_jaccard_top5": avg_jaccard,
            "popularity_bias_top3_in_top5": pop_bias,
            "catalog_coverage_top5": len(all_rec_items) / len(catalog),
        },
        "segments": segment_rows,
    }
    print(json.dumps(summary, indent=2, ensure_ascii=False))


if __name__ == "__main__":
    main()
