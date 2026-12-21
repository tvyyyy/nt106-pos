"""Evaluate Implicit ALS and baseline recommenders on preprocessed datasets."""
from __future__ import annotations

import argparse
import json
import math
import time
from pathlib import Path
from typing import Any

import matplotlib.pyplot as plt
import numpy as np
import pandas as pd
from implicit.als import AlternatingLeastSquares
from scipy.sparse import csr_matrix, load_npz

ROOT = Path(__file__).resolve().parents[1]
PROCESSED = ROOT / "data" / "processed"
ARTIFACTS = ROOT / "artifacts"
REPORTS = ROOT / "reports"
FIGURES = REPORTS / "figures"


def _parse_id(val: Any) -> int:
    s = str(val)
    return int(s.split(":")[-1]) if ":" in s else int(s)


def load_mappings(dataset_dir: Path) -> tuple[list[int], list[int]]:
    with (dataset_dir / "user_mapping.json").open(encoding="utf-8") as f:
        user_map = json.load(f)
    with (dataset_dir / "product_mapping.json").open(encoding="utf-8") as f:
        item_map = json.load(f)
    users = [_parse_id(x) for x in user_map] if isinstance(user_map, list) else [_parse_id(k) for k, _ in sorted(user_map.items(), key=lambda kv: kv[1])]
    items = [_parse_id(x) for x in item_map] if isinstance(item_map, list) else [_parse_id(k) for k, _ in sorted(item_map.items(), key=lambda kv: kv[1])]
    return users, items


def build_ground_truth(
    df: pd.DataFrame,
    user_to_idx: dict[int, int],
    item_to_idx: dict[int, int],
    discovery_only: bool = False,
) -> dict[int, set[int]]:
    subset = df[~df["cold_user"] & ~df["unseen_item"]].copy()
    if discovery_only:
        subset = subset[~subset["repeat_item"]]
    truth: dict[int, set[int]] = {}
    for row in subset.itertuples(index=False):
        u = user_to_idx.get(_parse_id(row.user_id))
        i = item_to_idx.get(_parse_id(row.product_id))
        if u is not None and i is not None:
            truth.setdefault(u, set()).add(i)
    return truth


def dcg_at_k(ranked: list[int], relevant: set[int], k: int) -> float:
    score = 0.0
    for idx, item in enumerate(ranked[:k]):
        if item in relevant:
            score += 1.0 / math.log2(idx + 2)
    return score


def ndcg_at_k(ranked: list[int], relevant: set[int], k: int) -> float:
    if not relevant:
        return 0.0
    ideal_hits = min(len(relevant), k)
    idcg = sum(1.0 / math.log2(i + 2) for i in range(ideal_hits))
    return dcg_at_k(ranked, relevant, k) / idcg if idcg > 0 else 0.0


def evaluate_rankings(
    recommendations: dict[int, list[int]],
    truth: dict[int, set[int]],
    n_items: int,
    k_values: list[int],
) -> dict[str, float]:
    eval_users = [u for u, rel in truth.items() if rel]
    if not eval_users:
        out: dict[str, float] = {"eval_users": 0}
        for k in k_values:
            out[f"precision@{k}"] = 0.0
            out[f"recall@{k}"] = 0.0
            out[f"hitrate@{k}"] = 0.0
            out[f"ndcg@{k}"] = 0.0
            out[f"coverage@{k}"] = 0.0
        return out

    metrics: dict[str, float] = {"eval_users": len(eval_users)}
    for k in k_values:
        precisions, recalls, hits, ndcgs = [], [], [], []
        covered: set[int] = set()
        for u in eval_users:
            rel = truth[u]
            recs = recommendations.get(u, [])[:k]
            covered.update(recs)
            hit_count = len(set(recs) & rel)
            precisions.append(hit_count / k)
            recalls.append(hit_count / len(rel))
            hits.append(1.0 if hit_count > 0 else 0.0)
            ndcgs.append(ndcg_at_k(recs, rel, k))
        metrics[f"precision@{k}"] = float(np.mean(precisions))
        metrics[f"recall@{k}"] = float(np.mean(recalls))
        metrics[f"hitrate@{k}"] = float(np.mean(hits))
        metrics[f"ndcg@{k}"] = float(np.mean(ndcgs))
        metrics[f"coverage@{k}"] = float(len(covered) / n_items) if n_items > 0 else 0.0
    return metrics


def recommend_most_popular(
    train_matrix: csr_matrix,
    users: list[int],
    max_k: int,
    filter_liked: bool,
) -> dict[int, list[int]]:
    item_scores = np.asarray(train_matrix.sum(axis=0)).ravel()
    ranked_all = np.argsort(-item_scores, kind="mergesort").tolist()
    recs: dict[int, list[int]] = {}
    for u in users:
        if filter_liked:
            liked = set(train_matrix[u].indices.tolist())
            recs[u] = [i for i in ranked_all if i not in liked][:max_k]
        else:
            recs[u] = ranked_all[:max_k]
    return recs


def recommend_user_most_frequent(
    train_matrix: csr_matrix,
    users: list[int],
    max_k: int,
    filter_liked: bool,
) -> dict[int, list[int]]:
    global_scores = np.asarray(train_matrix.sum(axis=0)).ravel()
    global_ranked = np.argsort(-global_scores, kind="mergesort").tolist()
    recs: dict[int, list[int]] = {}
    for u in users:
        row = train_matrix[u]
        liked = set(row.indices.tolist())
        if filter_liked:
            recs[u] = [i for i in global_ranked if i not in liked][:max_k]
            continue
        user_pairs = sorted(zip(row.indices.tolist(), row.data.tolist()), key=lambda x: (-x[1], x[0]))
        user_ranked = [i for i, _ in user_pairs]
        seen = set(user_ranked)
        combined = user_ranked + [i for i in global_ranked if i not in seen]
        recs[u] = combined[:max_k]
    return recs


def recommend_als(
    model: AlternatingLeastSquares,
    train_matrix: csr_matrix,
    users: list[int],
    max_k: int,
    filter_liked: bool,
) -> tuple[dict[int, list[int]], float]:
    t0 = time.perf_counter()
    recs: dict[int, list[int]] = {}
    for u in users:
        ids, scores = model.recommend(
            u,
            train_matrix[u],
            N=max_k,
            filter_already_liked_items=filter_liked,
        )
        if np.isnan(scores).any() or np.isinf(scores).any():
            raise ValueError(f"NaN or Inf score detected for user index {u}")
        recs[u] = [int(i) for i in ids.tolist()]
    elapsed = time.perf_counter() - t0
    return recs, elapsed


def evaluate_dataset(dataset: str, split: str = "temporal") -> dict[str, Any]:
    dataset_dir = PROCESSED / dataset
    split_dir = dataset_dir / split
    artifact_dir = ARTIFACTS / dataset

    users, items = load_mappings(dataset_dir)
    user_to_idx = {u: idx for idx, u in enumerate(users)}
    item_to_idx = {i: idx for idx, i in enumerate(items)}

    train_matrix = load_npz(split_dir / "train.npz").tocsr()
    test_df = pd.read_csv(split_dir / "test.csv")
    model = AlternatingLeastSquares().load(str(artifact_dir / "als_model.npz"))

    n_items = len(items)
    k_values = [3, 5, 10] if n_items >= 10 else [3, 5]
    max_k = max(k_values)

    truth_repeat = build_ground_truth(test_df, user_to_idx, item_to_idx, discovery_only=False)
    truth_discovery = build_ground_truth(test_df, user_to_idx, item_to_idx, discovery_only=True)
    eval_users = sorted(set(truth_repeat.keys()) | set(truth_discovery.keys()))

    als_repeat, inf_repeat = recommend_als(model, train_matrix, eval_users, max_k, filter_liked=False)
    als_disc, inf_disc = recommend_als(model, train_matrix, eval_users, max_k, filter_liked=True)

    pop_repeat = recommend_most_popular(train_matrix, eval_users, max_k, filter_liked=False)
    pop_disc = recommend_most_popular(train_matrix, eval_users, max_k, filter_liked=True)

    freq_repeat = recommend_user_most_frequent(train_matrix, eval_users, max_k, filter_liked=False)
    freq_disc = recommend_user_most_frequent(train_matrix, eval_users, max_k, filter_liked=True)

    return {
        "dataset": dataset,
        "k_values": k_values,
        "inference_time_sec": {"repeat": inf_repeat, "discovery": inf_disc},
        "repeat": {
            "als": evaluate_rankings(als_repeat, truth_repeat, n_items, k_values),
            "most_popular": evaluate_rankings(pop_repeat, truth_repeat, n_items, k_values),
            "user_most_frequent": evaluate_rankings(freq_repeat, truth_repeat, n_items, k_values),
        },
        "discovery": {
            "als": evaluate_rankings(als_disc, truth_discovery, n_items, k_values),
            "most_popular": evaluate_rankings(pop_disc, truth_discovery, n_items, k_values),
            "user_most_frequent": evaluate_rankings(freq_disc, truth_discovery, n_items, k_values),
        },
    }


def generate_plots(all_metrics: dict[str, dict[str, Any]]) -> None:
    FIGURES.mkdir(parents=True, exist_ok=True)
    datasets = [d for d in ("coffee_sales", "bobashop") if d in all_metrics]
    if not datasets:
        return

    # 1. ALS vs Popularity (NDCG@5 & Recall@5 on Repeat)
    fig, ax = plt.subplots(figsize=(7, 4))
    x = np.arange(len(datasets))
    w = 0.25
    als_ndcg = [all_metrics[d]["test"]["repeat"]["als"]["ndcg@5"] for d in datasets]
    pop_ndcg = [all_metrics[d]["test"]["repeat"]["most_popular"]["ndcg@5"] for d in datasets]
    freq_ndcg = [all_metrics[d]["test"]["repeat"]["user_most_frequent"]["ndcg@5"] for d in datasets]
    ax.bar(x - w, als_ndcg, w, label="ALS")
    ax.bar(x, pop_ndcg, w, label="Most Popular")
    ax.bar(x + w, freq_ndcg, w, label="User Most Frequent")
    ax.set_xticks(x)
    ax.set_xticklabels(datasets)
    ax.set_ylabel("NDCG@5")
    ax.set_title("ALS vs Baselines (Repeat Purchase, NDCG@5)")
    ax.legend()
    fig.tight_layout()
    fig.savefig(FIGURES / "als_vs_popularity.png", dpi=150)
    plt.close(fig)

    # 2. Recall@K
    fig, ax = plt.subplots(figsize=(7, 4))
    for d in datasets:
        ks = all_metrics[d]["k_values"]
        vals = [all_metrics[d]["test"]["repeat"]["als"][f"recall@{k}"] for k in ks]
        ax.plot(ks, vals, marker="o", label=f"{d} (ALS)")
    ax.set_xlabel("K")
    ax.set_ylabel("Recall@K")
    ax.set_title("ALS Recall@K (Repeat Purchase)")
    ax.legend()
    fig.tight_layout()
    fig.savefig(FIGURES / "recall_at_k.png", dpi=150)
    plt.close(fig)

    # 3. NDCG@K
    fig, ax = plt.subplots(figsize=(7, 4))
    for d in datasets:
        ks = all_metrics[d]["k_values"]
        vals = [all_metrics[d]["test"]["repeat"]["als"][f"ndcg@{k}"] for k in ks]
        ax.plot(ks, vals, marker="s", label=f"{d} (ALS)")
    ax.set_xlabel("K")
    ax.set_ylabel("NDCG@K")
    ax.set_title("ALS NDCG@K (Repeat Purchase)")
    ax.legend()
    fig.tight_layout()
    fig.savefig(FIGURES / "ndcg_at_k.png", dpi=150)
    plt.close(fig)

    # 4. Hyperparameter comparison (validation NDCG@5 by factors)
    fig, ax = plt.subplots(figsize=(7, 4))
    for d in datasets:
        trials = pd.DataFrame(all_metrics[d]["tuning_trials"])
        if not trials.empty:
            grouped = trials.groupby("factors")["val_ndcg@5"].max()
            ax.plot(grouped.index, grouped.values, marker="o", label=d)
    ax.set_xlabel("Latent Factors")
    ax.set_ylabel("Best Validation NDCG@5")
    ax.set_title("Hyperparameter Comparison: Factors vs Validation NDCG@5")
    ax.legend()
    fig.tight_layout()
    fig.savefig(FIGURES / "hyperparameter_comparison.png", dpi=150)
    plt.close(fig)

    # 5. Catalog coverage@5
    fig, ax = plt.subplots(figsize=(7, 4))
    als_cov = [all_metrics[d]["test"]["repeat"]["als"]["coverage@5"] for d in datasets]
    pop_cov = [all_metrics[d]["test"]["repeat"]["most_popular"]["coverage@5"] for d in datasets]
    ax.bar(x - 0.18, als_cov, 0.35, label="ALS")
    ax.bar(x + 0.18, pop_cov, 0.35, label="Most Popular")
    ax.set_xticks(x)
    ax.set_xticklabels(datasets)
    ax.set_ylabel("Catalog Coverage@5")
    ax.set_title("Catalog Coverage@5: ALS vs Most Popular")
    ax.legend()
    fig.tight_layout()
    fig.savefig(FIGURES / "catalog_coverage.png", dpi=150)
    plt.close(fig)

    # 6. Training time
    fig, ax = plt.subplots(figsize=(6, 4))
    times = [all_metrics[d]["training_time_sec"] for d in datasets]
    ax.bar(datasets, times, width=0.4)
    ax.set_ylabel("Training Time (s)")
    ax.set_title("Best ALS Model Training Time (CPU)")
    fig.tight_layout()
    fig.savefig(FIGURES / "training_time.png", dpi=150)
    plt.close(fig)


def write_report(all_metrics: dict[str, dict[str, Any]]) -> None:
    REPORTS.mkdir(parents=True, exist_ok=True)
    lines = ["# Đánh giá mô hình Implicit ALS (Giai đoạn 3)", ""]
    for d in ("coffee_sales", "bobashop"):
        if d not in all_metrics:
            continue
        m = all_metrics[d]
        ks = m["k_values"]
        lines.append(f"## Dataset: `{d}`")
        lines.append(f"- **Best Hyperparameters:** `{m['best_params']}`")
        lines.append(f"- **Training time:** `{m['training_time_sec']:.4f}s` | **Model size:** `{m['model_size_bytes'] / 1024:.2f} KB`")
        lines.append("")
        for mode in ("repeat", "discovery"):
            lines.append(f"### Chế độ: `{mode}`")
            lines.append("| Model | Eval Users | " + " | ".join([f"P@{k} | R@{k} | HR@{k} | NDCG@{k} | Cov@{k}" for k in ks]) + " |")
            lines.append("|---|---:|" + "|".join(["---:|---:|---:|---:|---:" for _ in ks]) + "|")
            for model_name in ("als", "most_popular", "user_most_frequent"):
                row = m["test"][mode][model_name]
                vals = [
                    f"{row[f'precision@{k}']:.4f} | {row[f'recall@{k}']:.4f} | {row[f'hitrate@{k}']:.4f} | {row[f'ndcg@{k}']:.4f} | {row[f'coverage@{k}']:.4f}"
                    for k in ks
                ]
                lines.append(f"| {model_name} | {row['eval_users']} | " + " | ".join(vals) + " |")
            lines.append("")
    (REPORTS / "model_evaluation.md").write_text("\n".join(lines), encoding="utf-8")


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--dataset", choices=["coffee_sales", "bobashop", "all"], default="bobashop")
    parser.add_argument("--report", action="store_true")
    args = parser.parse_args()

    targets = ["coffee_sales", "bobashop"] if args.dataset == "all" else [args.dataset]
    for ds in targets:
        res = evaluate_dataset(ds)
        print(f"=== {ds} ===")
        print(json.dumps(res, indent=2))

    if args.report:
        all_metrics = {}
        for ds in ("coffee_sales", "bobashop"):
            p = ARTIFACTS / ds / "metrics.json"
            if p.exists():
                all_metrics[ds] = json.loads(p.read_text(encoding="utf-8"))
        generate_plots(all_metrics)
        write_report(all_metrics)
        print("Generated report and plots in ml/reports/")


if __name__ == "__main__":
    main()
