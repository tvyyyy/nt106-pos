"""Export a consistent, read-only snapshot. No customer contact fields."""
from pathlib import Path

import pandas as pd
import psycopg

from inspect_db_catalog import get_dsn_from_user_secrets

OUTPUT = Path(__file__).resolve().parents[1] / "data/raw/bobashop"
QUERIES = {
    "catalog": '''
        SELECT p."ProductID" AS product_id, p."ProductName" AS name,
               c."CategoryName" AS category, p."IsAvailable" AS available
        FROM "Products" p JOIN "Categories" c USING ("CategoryID")
        ORDER BY 1
    ''',
    "users": '''
        SELECT u."UserID" AS user_id
        FROM "Users" u JOIN "Roles" r USING ("RoleID")
        WHERE r."RoleName" = 'Customer' ORDER BY 1
    ''',
    "orders": '''
        SELECT o."UserID" AS user_id, d."ProductID" AS product_id,
               SUM(d."Quantity") AS quantity, o."OrderID" AS order_id,
               o."CreatedAt" AS created_at
        FROM "Orders" o JOIN "OrderDetails" d USING ("OrderID")
        JOIN "Users" u USING ("UserID") JOIN "Roles" r USING ("RoleID")
        JOIN "Products" p USING ("ProductID")
        WHERE r."RoleName" = 'Customer' AND o."Status" = 'Completed'
          AND o."CreatedAt" <= CURRENT_TIMESTAMP AND d."Quantity" > 0
        GROUP BY 1, 2, 4, 5 ORDER BY 5, 4, 2
    ''',
}


def main():
    frames = {}
    with psycopg.connect(get_dsn_from_user_secrets()) as conn:
        conn.execute("SET TRANSACTION ISOLATION LEVEL REPEATABLE READ READ ONLY")
        conn.execute("SET LOCAL TIME ZONE 'UTC'")
        for name, query in QUERIES.items():
            cursor = conn.execute(query)
            frames[name] = pd.DataFrame(cursor.fetchall(), columns=[c.name for c in cursor.description])
            if frames[name].empty:
                raise ValueError(f"Empty export: {name}")
    OUTPUT.mkdir(parents=True, exist_ok=True)
    for name, frame in frames.items():
        frame.to_csv(OUTPUT / f"{name}.csv", index=False)
        print(name, len(frame))


if __name__ == "__main__":
    main()
