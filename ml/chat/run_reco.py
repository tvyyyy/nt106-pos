"""Run labelled conversations against a local API. Read the bearer token on stdin."""
import argparse
import getpass
import json
import sys
import time
import uuid
from pathlib import Path
import requests

HERE = Path(__file__).resolve().parent


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("output", type=Path)
    ap.add_argument("--port", type=int, default=5227)
    ap.add_argument("--split", choices=["dev", "test"], default="dev")
    args = ap.parse_args()
    rows = [json.loads(s) for s in (HERE/"reco_eval.jsonl").read_text(encoding="utf8").splitlines()]
    base = f"http://127.0.0.1:{args.port}/api"
    client = requests.Session()
    snapshot = json.loads((HERE/"reco_catalog.json").read_text(encoding="utf8"))
    products = client.get(base+"/products",timeout=15).json()["data"]
    live = sorted(products, key=lambda p:p["productID"])
    if [{k:p[k] for k in snapshot[0]} for p in live] != snapshot:
        raise ValueError("Catalog changed. Review the labels and snapshot before evaluating.")
    token = getpass.getpass("Customer JWT: ") if sys.stdin.isatty() else sys.stdin.readline().strip()
    client.headers["Authorization"] = "Bearer "+token
    sessions = {}
    with args.output.open("x",encoding="utf8") as log:
        for row in rows:
            if row["split"] != args.split:
                continue
            payload = dict(sessionId=sessions.setdefault(row["session"],str(uuid.uuid4())),message=row["message"])
            retries = 0
            while True:
                start = time.perf_counter()
                response = client.post(base+"/chat",json=payload,timeout=35,allow_redirects=False)
                elapsed = (time.perf_counter()-start)*1000
                if response.status_code != 429:
                    break
                retries += 1
                if retries > 12:
                    raise RuntimeError("Rate limit did not reset")
                time.sleep(6)
            if response.status_code not in (200,503):
                raise RuntimeError(f'HTTP {response.status_code} for case {row["id"]}')
            record = dict(id=row["id"],message=row["message"],trace=response.headers["X-Chat-Trace"],
                status=response.status_code,ms=round(elapsed,2),retries=retries,
                text=(response.json().get("data") or {}).get("text",""))
            print(json.dumps(record,ensure_ascii=False),file=log,flush=True)
            print(row["id"],response.status_code,flush=True)


if __name__ == "__main__":
    main()
