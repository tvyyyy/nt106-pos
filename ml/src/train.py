"""Train Implicit ALS model on CPU with controlled hyperparameter tuning."""
from __future__ import annotations

import argparse
import json
import shutil
import time
from datetime import datetime, timezone
from pathlib import Path

import implicit
import numpy as np
import pandas as pd
import scipy
from implicit.als import AlternatingLeastSquares
from scipy.sparse import csr_matrix, load_npz

from src.evaluate import (
    ARTIFACTS,
    PROCESSED,
    build_ground_truth,
    evaluate_dataset,
    evaluate_rankings,
    load_mappings,
    recommend_als,
)

RANDOM_SEED = 42

SEARCH_SPACES = {
    "coffee_sales": {
        "factors": [2, 4, 8],
        "regularization": [0.01, 0.1, 1.0],
        "iterations": [10, 20, 30],
        "alpha": [1.0, 5.0, 10.0, 20.0],
    },
    "bobashop": {
        "factors": [4, 8, 16, 32],
        "regularization": [0.01, 0.1, 1.0],
        "iterations": [10, 20, 30],
        "alpha": [1.0, 5.0, 10.0, 20.0],
    },
}


def build_confidence(train_matrix: csr_matrix, alpha: float) -> csr_matrix:
    conf = train_matrix.copy().astype(np.float32)
    conf.data = 1.0 + alpha * np.log1p(conf.data)
    return conf


def train_and_select(dataset: str, split: str = "temporal") -> None:
    dataset_dir = PROCESSED / dataset
    split_dir = dataset_dir / split
    artifact_dir = ARTIFACTS / dataset
    artifact_dir.mkdir(parents=True, exist_ok=True)

    users, items = load_mappings(dataset_dir)
    user_to_idx = {u: idx for idx, u in enumerate(users)}
    item_to_idx = {i: idx for idx, i in enumerate(items)}

    train_matrix = load_npz(split_dir / "train.npz").tocsr()
    if train_matrix.shape != (len(users), len(items)):
        raise ValueError(f"Matrix shape {train_matrix.shape} != ({len(users)}, {len(items)})")

    val_df = pd.read_csv(split_dir / "validation.csv")
    val_truth = build_ground_truth(val_df, user_to_idx, item_to_idx, discovery_only=False)
    val_users = sorted(val_truth.keys())

    space = SEARCH_SPACES[dataset]
    trials = []
    best_score = -1.0
    best_params: dict | None = None

    for alpha in space["alpha"]:
        conf_matrix = build_confidence(train_matrix, alpha)
        for factors in space["factors"]:
            for reg in space["regularization"]:
                for iters in space["iterations"]:
                    t0 = time.perf_counter()
                    model = AlternatingLeastSquares(
                        factors=factors,
                        regularization=reg,
                        iterations=iters,
                        alpha=1.0,  # Confidence already scaled by alpha
                        random_state=RANDOM_SEED,
                        use_gpu=False,
                    )
                    model.fit(conf_matrix, show_progress=False)
                    train_time = time.perf_counter() - t0

                    recs, _ = recommend_als(model, train_matrix, val_users, max_k=5, filter_liked=False)
                    val_metrics = evaluate_rankings(recs, val_truth, len(items), [3, 5])
                    score = val_metrics["ndcg@5"]

                    trials.append({
                        "factors": factors,
                        "regularization": reg,
                        "iterations": iters,
                        "alpha": alpha,
                        "val_ndcg@5": score,
                        "val_recall@5": val_metrics["recall@5"],
                        "train_time_sec": train_time,
                    })
                    if score > best_score:
                        best_score = score
                        best_params = {
                            "factors": factors,
                            "regularization": reg,
                            "iterations": iters,
                            "alpha": alpha,
                        }

    assert best_params is not None
    conf_best = build_confidence(train_matrix, best_params["alpha"])
    t0 = time.perf_counter()
    best_model = AlternatingLeastSquares(
        factors=best_params["factors"],
        regularization=best_params["regularization"],
        iterations=best_params["iterations"],
        alpha=1.0,
        random_state=RANDOM_SEED,
        use_gpu=False,
    )
    best_model.fit(conf_best, show_progress=False)
    final_train_time = time.perf_counter() - t0

    model_path = artifact_dir / "als_model.npz"
    best_model.save(str(model_path))

    # Consistency & bounds check
    reloaded = AlternatingLeastSquares().load(str(model_path))
    if val_users:
        u0 = val_users[0]
        ids1, sc1 = best_model.recommend(u0, train_matrix[u0], N=5, filter_already_liked_items=False)
        ids2, sc2 = reloaded.recommend(u0, train_matrix[u0], N=5, filter_already_liked_items=False)
        if not np.array_equal(ids1, ids2) or not np.allclose(sc1, sc2, atol=1e-6):
            raise RuntimeError("Reloaded model recommendations differ from trained model")
        if any(i < 0 or i >= len(items) for i in ids1.tolist()):
            raise RuntimeError("Recommended item outside catalog")

    shutil.copy2(dataset_dir / "user_mapping.json", artifact_dir / "user_mapping.json")
    shutil.copy2(dataset_dir / "product_mapping.json", artifact_dir / "product_mapping.json")

    prep_meta = json.loads((split_dir / "metadata.json").read_text(encoding="utf-8"))
    metadata = {
        "dataset": dataset,
        "split": split,
        "trained_at_utc": datetime.now(timezone.utc).isoformat(),
        "library_versions": {
            "implicit": implicit.__version__,
            "scipy": scipy.__version__,
            "numpy": np.__version__,
        },
        "hyperparameters": best_params,
        "n_users": len(users),
        "n_items": len(items),
        "n_interactions": int(train_matrix.nnz),
        "dataset_version": prep_meta.get("train_end"),
        "random_seed": RANDOM_SEED,
    }
    (artifact_dir / "metadata.json").write_text(json.dumps(metadata, indent=2), encoding="utf-8")

    test_eval = evaluate_dataset(dataset, split=split)
    metrics_payload = {
        "dataset": dataset,
        "best_params": best_params,
        "best_val_ndcg@5": best_score,
        "training_time_sec": final_train_time,
        "model_size_bytes": model_path.stat().st_size,
        "k_values": test_eval["k_values"],
        "tuning_trials": trials,
        "test": test_eval,
    }
    (artifact_dir / "metrics.json").write_text(json.dumps(metrics_payload, indent=2), encoding="utf-8")
    print(f"[{dataset}] Best params: {best_params} | Val NDCG@5={best_score:.4f} | Test Repeat NDCG@5={test_eval['repeat']['als']['ndcg@5']:.4f}")


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--dataset", choices=["coffee_sales", "bobashop"], required=True)
    parser.add_argument("--split", default="temporal")
    args = parser.parse_args()
    train_and_select(args.dataset, split=args.split)


if __name__ == "__main__":
    main()
