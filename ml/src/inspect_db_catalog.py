"""Read-only inspection of the PostgreSQL BobaShop catalog."""
from __future__ import annotations

import os
import subprocess
import sys

import psycopg


def get_dsn_from_user_secrets() -> str:
    if os.environ.get("PGDATABASE"):
        # libpq reads PGHOST, PGPORT, PGUSER and PGPASSWORD from the environment.
        return ""
    out = subprocess.check_output(
        ["dotnet", "user-secrets", "list", "--project", "src/Presentation/BobaShop.WebAPI"],
        text=True,
    )
    conn_str = ""
    for line in out.splitlines():
        if line.startswith("ConnectionStrings:DefaultConnection"):
            conn_str = line.split("=", 1)[1].strip()
            break
    if not conn_str:
        raise RuntimeError("Missing ConnectionStrings:DefaultConnection in User Secrets.")
    parts = dict(item.split("=", 1) for item in conn_str.split(";") if "=" in item)
    return (
        f"host={parts['Host']} port={parts.get('Port', '5432')} "
        f"dbname={parts['Database']} user={parts['Username']} password={parts['Password']}"
    )


def main() -> int:
    dsn = get_dsn_from_user_secrets()
    with psycopg.connect(dsn) as conn:
        with conn.cursor() as cur:
            cur.execute('SELECT current_database(), COUNT(*) FROM "Users"')
            db_name, user_count = cur.fetchone()
            cur.execute('SELECT COUNT(*) FROM "Orders"')
            order_count = cur.fetchone()[0]
            cur.execute('SELECT COUNT(*) FROM "Categories"')
            cat_count = cur.fetchone()[0]
            print(f"DB={db_name} | Users={user_count} | Orders={order_count} | Categories={cat_count}")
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
            print(f"Products={len(rows)}")
            for r in rows:
                print(f"{r[0]}|{r[1]}|{r[2]}|{r[3]}|{r[4]}|{r[5]}|{r[6]}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
