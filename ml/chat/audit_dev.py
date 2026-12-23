"""Join dev answers to ChatMetrics, reconstructing legacy slots when not logged."""
import csv
import json
import re
import sys
import unicodedata
from pathlib import Path
from html import escape
from score_reco import read_jsonl, score, labels


def fold(s):
    return " "+re.sub("[^a-z0-9]+"," ", "".join(
        c for c in unicodedata.normalize("NFD",s.lower().replace("đ","d"))
        if not unicodedata.combining(c))).strip()+" "


def legacy(row, state, catalog):
    # Approximation from the old LocalSelection, never infer a slot from a label.
    q = fold(row["message"].replace(".000","000").replace(",000","000"))
    for word in ("cf","cafe","ts","tsua"):
        q=q.replace(" "+word+" "," ca phe " if word.startswith("c") else " tra sua ")
    match=re.search(r"\b(\d{4,6}|\d{1,3}(?= *(k|nghin|ngan)\b))",q)
    cap=None
    if match:
        cap=int(match[1])
        if cap<1000:
            cap*=1000
        cap-=int(bool(re.search(r" (duoi|it hon|nho hon) ",q)))
    elif re.search(" (doi|chuyen|re hon|thay vi|mon khac|them nua) ",q):
        cap=state.get("cap")
    state["cap"]=cap
    items=list(catalog.values())
    anchor=next((p for p in sorted(items,key=lambda p:-len(p["productName"]))
                 if fold(p["productName"]) in q),None)
    group=next((p for p in sorted(items,key=lambda p:-len(p["categoryName"]))
                if fold(p["categoryName"]) in q),None)
    cats=[]
    if anchor:
        cats=[anchor["categoryID"]]
    elif group:
        cats=[group["categoryID"]]
    elif " tra " in q:
        cats=sorted({p["categoryID"] for p in items if fold(p["categoryName"]).startswith(" tra ")})
    elif match and state.get("last") and not re.search(" (doi|chuyen|thay vi) ",q):
        cats=[catalog[state["last"][0]]["categoryID"]]
    order="min" if " re nhat " in q else None
    return dict(Max=cap,Categories=cats,Order=order,source="ước tính từ code cũ")


def audit(answers, log, output, previous=None):
    ref,cat=labels("dev")
    data=read_jsonl(Path(answers))
    traces={}
    with open(log,encoding="utf-8-sig",errors="replace") as stream:
        for line in stream:
            if "ChatMetrics {" in line:
                t=json.loads(line.partition("ChatMetrics ")[2])
                traces[t["trace"]]=t
    report=score(ref,cat,data,traces)
    states={}
    with open(output,"w",encoding="utf-8-sig",newline="") as f:
        out=csv.writer(f)
        out.writerow(["#","Câu hỏi","Nhánh","Mong đợi","Hệ thống","ID trả về","Lỗi dự kiến","Đúng","Câu trả lời"])
        for a,x in zip(data,report["details"]):
            r=ref[x["id"]]
            state=states.setdefault(r["session"],{})
            t=x["metrics"]
            slots=t.get("slots") or legacy(r,state,cat)
            state["last"]=x["ids"]
            expected={k:r[k] for k in ("min_vnd","max_vnd","category_ids","acceptable_ids","must_ask")}
            ok=x["ask"] if r["must_ask"] else x["correct"]>0
            errors=[]
            if t["error"]:
                errors.append(t["error"])
            if r["must_ask"] and not ok:
                errors.append("không hỏi lại")
            if x["priceBad"] or (not ok and not r["must_ask"] and not t["error"] and
                    (r["min_vnd"] is not None and slots.get("Min") != r["min_vnd"] or
                     r["max_vnd"] is not None and slots.get("Max") != r["max_vnd"])):
                errors.append("parse giá")
            if x["typeBad"] or (not ok and r["category_ids"] and not t["error"] and
                               not set(r["category_ids"]).intersection(slots.get("Categories",[]))):
                errors.append("parse loại")
            if not r["must_ask"] and (not ok or x["correct"]<len(x["ids"])):
                if not errors:
                    errors.append("xếp hạng / nhận diện")
                if r["turn"]>1:
                    errors.append("có thể mất ngữ cảnh")
            out.writerow([r["id"],r["message"],"+".join(t["paths"]),json.dumps(expected),
                          json.dumps(slots,ensure_ascii=False),str(x["ids"]),", ".join(errors),int(ok),a["text"]])
    if previous:
        def read(path):
            with open(path,encoding="utf-8-sig") as f:
                return list(csv.reader(f))[1:]
        before={int(row[0]):row for row in read(previous)}
        after={int(row[0]):row for row in read(output)}
        compare(before,after,ref,cat,Path(output).with_suffix(".html"))


def compare(before,after,ref,cat,path):
    def h(value):
        return escape(str(value))

    def products(ids):
        return "<br>".join(f"#{k} {h(cat[k]['productName'])}" for k in ids) or "—"

    def cell(row):
        slots=json.loads(row[4])
        info=" · ".join(f"{h(k)}={h(v)}" for k,v in slots.items() if v)
        return (f"<td><small>{h(row[2])}</small><p>{info or '—'}</p>"
                f"{products(json.loads(row[5]))}<p class=warn>{h(row[6])}</p>"
                f"<details><summary>Phản hồi</summary><pre>{h(row[8])}</pre></details></td>")

    rows=[]
    for key,r in ref.items():
        a,b=before[key],after[key]
        ids=set(r["acceptable_ids"])
        diff=len(ids.intersection(json.loads(b[5])))-len(ids.intersection(json.loads(a[5])))
        status="lost" if a[7]=="1" and b[7]=="0" else "gain" if a[7]=="0" and b[7]=="1" else "same"
        if status=="lost" or diff<0:
            print(key,status,diff)
        title={"lost":"Đúng → Sai","gain":"Sai → Đúng","same":"Giữ nguyên"}[status]
        expected="Phải hỏi lại" if r["must_ask"] else products(r["acceptable_ids"])
        bounds=" · ".join(f"{k}={v}" for k,v in json.loads(b[3]).items()
                          if k in ("min_vnd","max_vnd","category_ids") and v)
        rows.append(f'<tr class="{status} {"err" if b[6] else "ok"} {"less" if diff<0 else ""}">'
                    f'<td>#{key} · {h(r["session"])}<h3>{h(r["message"])}</h3>{title}'
                    f'<p>Δ số món đúng {diff:+d}</p></td><td><small>{h(bounds)}</small><p>{expected}</p></td>'
                    f'{cell(a)}{cell(b)}</tr>')
    page="""<!doctype html><html lang=vi><meta charset=utf-8><title>Đối chiếu dev · POS</title>
<style>body{background:#171615;color:#eee4d5;font:15px/1.5 "Segoe UI",sans-serif;margin:32px}
table{border-collapse:collapse;table-layout:fixed;width:100%;min-width:900px}td,th{padding:14px;text-align:left;
border-bottom:1px solid #514c46;vertical-align:top;overflow-wrap:anywhere}th{position:sticky;top:0;
background:#39332f}tr:nth-child(even){background:#211f1d}small,summary{color:#e8ba87}pre{white-space:pre-wrap}
.warn,.lost td:first-child{color:#ffa595}.gain td:first-child{color:#96dab2}h3{color:#fff}
select,input{padding:10px;margin:0 8px 16px 0;background:#252322;color:inherit;border:1px solid #645444}
</style><h1>Đối chiếu 70 câu dev · Bước 1a</h1>
<p>Đúng khi có ít nhất một món hợp lệ trong top 3 hoặc hỏi lại đúng yêu cầu.
Cột trước dùng điều kiện dựng lại từ code cũ. Cột sau dùng log trực tiếp.
Nguyên nhân lỗi là phân loại tự động. Giá theo đồng, danh mục theo ID.</p>
<select id=kind><option value="">Tất cả</option><option value=err>Còn lỗi</option>
<option value=lost>Đúng → Sai</option><option value=less>Giảm số món đúng</option>
<option value=gain>Sai → Đúng</option></select><input id=query placeholder="Tìm câu hoặc món"><span id=count></span>
<table><thead><tr><th>Câu hỏi</th><th>Nhãn duyệt</th><th>Trước · ước tính slot</th>
<th>Sau · slot từ API</th></tr></thead><tbody>"""
    path.write_text(page+"".join(rows)+"""</tbody></table><script>
const k=document.querySelector('#kind'),q=document.querySelector('#query');
function filter(){let n=0;for(const row of document.querySelectorAll('tbody tr')){
row.hidden=!!(k.value&&!row.classList.contains(k.value))||
 !row.textContent.toLowerCase().includes(q.value.toLowerCase());if(!row.hidden)n++}
document.querySelector('#count').textContent=n+' câu'}
k.onchange=q.oninput=filter;filter()</script></html>""",encoding="utf8")


if __name__=="__main__":
    audit(*sys.argv[1:])
