"""Export precomputed Top-N ALS recommendations for BobaShop users using atomic replace."""
from __future__ import annotations

import argparse
import json
import os
from datetime import datetime, timezone
from pathlib import Path

import numpy as np
from implicit.als import AlternatingLeastSquares
from scipy.sparse import load_npz

from src.evaluate import ARTIFACTS, PROCESSED, load_mappings


def export_recommendations(top_n: int = 15, output_path: Path | None = None) -> Path:
    dataset = "bobashop"
    artifact_dir = ARTIFACTS / dataset
    dataset_dir = PROCESSED / dataset
    split_dir = dataset_dir / "temporal"

    users, items = load_mappings(dataset_dir)
    train_matrix = load_npz(split_dir / "train.npz").tocsr()
    model = AlternatingLeastSquares().load(str(artifact_dir / "als_model.npz"))

    if train_matrix.shape != (len(users), len(items)):
        raise ValueError(f"Matrix shape {train_matrix.shape} != ({len(users)}, {len(items)})")

    users_payload: dict[str, list[dict[str, float | int]]] = {}
    for u_idx, user_id in enumerate(users):
        ids, scores = model.recommend(
            u_idx,
            train_matrix[u_idx],
            N=min(top_n, len(items)),
            filter_already_liked_items=False,
        )
        if np.isnan(scores).any() or np.isinf(scores).any():
            raise ValueError(f"Invalid score detected for user {user_id}")

        recs = []
        for item_idx, score in zip(ids.tolist(), scores.tolist()):
            recs.append({
                "productId": int(items[item_idx]),
                "score": round(float(score), 6),
            })
        users_payload[str(user_id)] = recs

    payload = {
        "modelVersion": "als-v1",
        "generatedAtUtc": datetime.now(timezone.utc).isoformat(),
        "users": users_payload,
    }

    target = output_path or (artifact_dir / "recommendations.json")
    target.parent.mkdir(parents=True, exist_ok=True)
    tmp_path = target.with_suffix(".json.tmp")
    tmp_path.write_text(json.dumps(payload, indent=2), encoding="utf-8")
    os.replace(tmp_path, target)
    return target


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--top-n", type=int, default=15)
    parser.add_argument("--output", type=Path, default=None)
    args = parser.parse_args()
    out = export_recommendations(top_n=args.top_n, output_path=args.output)
    print(f"Exported ALS recommendations to {out}")


if __name__ == "__main__":
    main()
