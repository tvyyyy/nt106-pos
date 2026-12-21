"""Export item vectors and aggregate predictions only, keyed by catalog name."""
import argparse
import json
from pathlib import Path

import numpy as np


def export(artifacts: Path, catalog: Path, output: Path):
    # catalog is a UTF-8 psql -At export of ProductID, ProductName from the training DB.
    names = {int(key): name for key, name in
             (row.split("|", 1) for row in catalog.read_text(encoding="utf-8-sig").splitlines())}
    models = {}
    for dataset in ("bobashop", "coffee_sales"):
        folder = artifacts / dataset
        ids = json.loads((folder / "product_mapping.json").read_text())
        with np.load(folder / "als_model.npz") as model:
            items = model["item_factors"].astype(float)
            users = model["user_factors"].astype(float)
        if len(items) != len(ids) or len({names[key] for key in ids}) != len(ids):
            raise ValueError(f"Invalid product mapping for {dataset}")
        # The mean predicted preference gives new customers a non-personalized ranking.
        scores = items @ users.mean(axis=0)
        scores = np.maximum(scores, 0) / max(scores.max(), 1e-12)
        vectors = items / np.maximum(np.linalg.norm(items, axis=1, keepdims=True), 1e-12)
        models[dataset] = {
            names[key]: {"Vector": vector.round(8).tolist(), "Prior": round(float(score), 8)}
            for key, vector, score in zip(ids, vectors, scores)
        }
    if not models["coffee_sales"].keys() <= models["bobashop"].keys():
        raise ValueError("Coffee products missing from BobaShop")
    output.write_text(json.dumps(models, ensure_ascii=False, allow_nan=False, indent=2) + "\n",
                      encoding="utf-8")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for arg in ("artifacts", "catalog", "output"):
        parser.add_argument(arg, type=Path)
    export(**vars(parser.parse_args()))
