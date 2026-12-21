"""Generate independent demo interactions using the activity groups in SeedProfiles."""
import argparse

import numpy as np
import pandas as pd

from export_bobashop import OUTPUT


def generate(users, orders, seed, end):
    rng = np.random.default_rng(seed)
    catalog = pd.read_csv(OUTPUT / "catalog.csv").query("available")
    items = catalog.product_id.to_numpy()
    categories = catalog.category.to_numpy()
    groups = sorted(set(categories)) + ["Explorer"]
    # Reserve 14% for zero orders and 16% for one or two, as in SeedProfiles.
    counts = np.zeros(users, dtype=int)
    active = round(users * 0.70)
    sparse = round(users * 0.16)
    counts[active:active+sparse] = rng.integers(1, 3, sparse)
    counts[:active] = 3
    if active < 1 or orders < counts.sum() or len(items) < 3:
        raise ValueError("Insufficient users, orders or available items")
    counts[:active] += rng.multinomial(orders - counts.sum(), rng.dirichlet(np.ones(active)))
    rng.shuffle(counts)
    start = end - pd.DateOffset(months=6)
    duration = int((end - start).total_seconds())
    rows = []
    order_id = 0
    for user_id, count in enumerate(counts, 1):
        favorite = rng.choice(groups)
        # Personal preferences vary even within a category. No profile labels enter ALS.
        weights = rng.gamma(0.6, 1, len(items))
        mask = categories == favorite
        if mask.any() and not mask.all():
            share = rng.uniform(0.5, 0.8)
            weights[mask] *= share / weights[mask].sum()
            weights[~mask] *= (1 - share) / weights[~mask].sum()
        weights /= weights.sum()
        for second in sorted(rng.choice(duration, count, replace=False)):
            order_id += 1
            timestamp = start + pd.Timedelta(seconds=int(second))
            lines = rng.choice([1, 2, 3], p=[0.70, 0.25, 0.05])
            for item in rng.choice(items, lines, replace=False, p=weights):
                rows.append((user_id, item, 1 + int(rng.random() < 0.1), order_id, timestamp))
    folder = OUTPUT.parent / "synthetic"
    folder.mkdir(exist_ok=True)
    frame = pd.DataFrame(rows, columns=["user_id", "product_id", "quantity", "order_id", "created_at"])
    frame.to_csv(folder / "orders.csv", index=False)
    pd.DataFrame({"user_id": range(1, users + 1)}).to_csv(folder / "users.csv", index=False)
    print(f"Synthetic: {users} users, {order_id} orders, {len(frame)} lines, {frame.product_id.nunique()} items")


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--users", type=int, default=1000)
    parser.add_argument("--orders", type=int, default=15000)
    parser.add_argument("--seed", type=int, default=42)
    parser.add_argument("--end", default="2026-12-16")
    args = parser.parse_args()
    generate(args.users, args.orders, args.seed, pd.Timestamp(args.end, tz="UTC"))
