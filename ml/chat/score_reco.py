"""Score one complete split. Test execution and scoring require explicit --split test."""
import argparse
import json
import math
import statistics
from collections import Counter
from pathlib import Path

HERE = Path(__file__).resolve().parent


def read_jsonl(path):
    return [json.loads(s) for s in path.read_text(encoding="utf-8-sig").splitlines() if s.strip()]


def labels(split):
    rows = read_jsonl(HERE/"reco_eval.jsonl")
    catalog = {p["productID"]:p for p in json.loads((HERE/"reco_catalog.json").read_text(encoding="utf8"))}
    sessions = {}
    seen = set()
    for r in rows:
        key = r["id"]
        ids = r["acceptable_ids"]
        if key in seen or len(ids)!=len(set(ids)) or bool(ids)==r["must_ask"]:
            raise ValueError(f"Ambiguous label {key}")
        seen.add(key)
        turns = sessions.setdefault(r["session"],[])
        if r["turn"]!=len(turns)+1 or (turns and r["split"]!=turns[0]):
            raise ValueError(f"Broken conversation at {key}")
        turns.append(r["split"])
        if any(violations(r,catalog[k])!=(False,False) for k in ids):
            raise ValueError(f"Accepted ID contradicts price/category at {key}")
    return {r["id"]:r for r in rows if r["split"]==split},catalog


def violations(r,p):
    price = p["price"]
    return ((r["min_vnd"] is not None and price < r["min_vnd"]) or
            (r["max_vnd"] is not None and price > r["max_vnd"]),
            bool(r["category_ids"]) and p["categoryID"] not in r["category_ids"])


def distribution(values):
    if not values:
        return None
    return dict(n=len(values),p50=round(statistics.median(values),3),
                p95=round(sorted(values)[math.ceil(.95*len(values))-1],3))


def ratio(n,d):
    return round(n/d,5) if d else None


def score(ref,catalog,answers,traces):
    if len(answers)!=len(ref) or {x["id"] for x in answers}!=set(ref):
        raise ValueError("Incomplete run or duplicate case")
    details = []
    for a in answers:
        r = ref[a["id"]]
        if a["message"]!=r["message"]:
            raise ValueError("Question text changed; rerun this split")
        t = traces[a["trace"]]
        if t["status"]!=a["status"]:
            raise ValueError("Mismatched trace")
        fallback = "fallback" in t["paths"] or a["status"]==503
        ids = [] if fallback else t["productIds"][:3]
        relevant = len(set(ids).intersection(r["acceptable_ids"]))
        bad = [violations(r,catalog[k]) for k in ids]
        ask = not fallback and not ids and "?" in a["text"] and "chỉ tư vấn thực đơn" not in a["text"]
        details.append(dict(id=a["id"],ids=ids,correct=relevant,ask=ask,expectedAsk=r["must_ask"],
            priceBad=sum(x[0] for x in bad),typeBad=sum(x[1] for x in bad),
            priceCheck=(r["min_vnd"]!=None or r["max_vnd"]!=None),typeCheck=bool(r["category_ids"]),
            fallback=fallback,ms=a["ms"],metrics=t))
    reco = [x for x in details if not x["expectedAsk"]]
    asks = [x for x in details if x["expectedAsk"]]
    summary = dict(count=len(details),recommendationCases=len(reco),askCases=len(asks),
        precision_at_3=ratio(sum(x["correct"] for x in reco),3*len(reco)),
        max_possible_p3=ratio(sum(min(3,len(r["acceptable_ids"])) for r in ref.values()),3*len(reco)),
        hit_at_3=ratio(sum(x["correct"]>0 for x in reco),len(reco)),
        clarification_recall=ratio(sum(x["ask"] for x in asks),len(asks)),
        fallback_rate=ratio(sum(x["fallback"] for x in details),len(details)),
        fallback_errors=dict(Counter(x["metrics"]["error"] for x in details if x["fallback"])),
        request_ms=distribution([x["ms"] for x in details]),
        retries_429=sum(x["retries"] for x in answers),
        active_stage_ms={k:distribution([x["metrics"]["stages"][k] for x in details if x["metrics"]["stages"][k]>0])
                         for k in details[0]["metrics"]["stages"]},
        load_ms=distribution([x["metrics"]["loadMs"] for x in details if x["metrics"]["loadMs"]!=None]),
        paths=dict(Counter("+".join(x["metrics"]["paths"]) for x in details)))
    for k in ["price","type"]:
        checked = [x for x in details if x[k+"Check"]]
        count = sum(len(x["ids"]) for x in checked)
        summary[k+"_checked_items"] = count
        summary[k+"_violation_rate"] = ratio(sum(x[k+"Bad"] for x in checked),count)
    return dict(summary=summary,details=details)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("answers",type=Path)
    parser.add_argument("server_log",type=Path)
    parser.add_argument("output",type=Path)
    parser.add_argument("--split",choices=["dev","test"],default="dev")
    args = parser.parse_args()
    traces = {}
    with args.server_log.open(encoding="utf-8-sig",errors="replace") as f:
        for line in f:
            if "ChatMetrics {" in line:
                t = json.loads(line.partition("ChatMetrics ")[2])
                traces[t["trace"]] = t
    report = score(*labels(args.split),read_jsonl(args.answers),traces)
    args.output.write_text(json.dumps(report,indent=2,ensure_ascii=False),encoding="utf8")
    print(json.dumps(report["summary"],indent=2))


if __name__=="__main__":
    main()
