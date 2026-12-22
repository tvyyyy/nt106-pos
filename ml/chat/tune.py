"""Fit a supervised Qwen3 taste head with frozen local Ollama features. No API key."""
import json
import argparse
from pathlib import Path
import numpy as np
import requests
from sklearn.metrics import precision_score, accuracy_score

HERE = Path(__file__).resolve().parent
MODEL = 'qwen3:1.7b'
def rows(file):
    return [line.split('\t') for line in (HERE / file).read_text(encoding='utf8').splitlines() if line]

def encode(text, cache):
    needed = list(dict.fromkeys(q for q in text if q not in cache))
    for start in range(0, len(needed), 5):
        batch = needed[start:start+5]
        response = requests.post('http://127.0.0.1:11434/api/embed',
            json=dict(model=MODEL, input=batch, keep_alive='30m'),timeout=180)
        response.raise_for_status()
        cache.update(zip(batch, response.json()['embeddings'], strict=True))
        print(f'Embedded {len(cache)}',flush=True)
    return np.asarray([cache[q] for q in text], dtype=np.float64)

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('output', type=Path)
    args = parser.parse_args()
    train, hold = rows('taste.tsv'), rows('holdout.tsv')
    labels = [r[0] for r in train]
    inputs = [s for r in train for s in r[2:]]
    valid = [s for r in hold for s in r[1:]]
    evaluation = json.loads((HERE.parents[1]/'tests/BobaShop.Chat.Tests/vietnamese-questions.json').read_text(encoding='utf8'))
    assert not set(inputs).intersection(valid + sum(evaluation,[]))
    cache = {}
    initial = encode([r[1] for r in train],cache)
    x = encode(inputs,cache)
    y = np.asarray([labels.index(r[0]) for r in train for s in r[2:]])
    mean = x.mean(axis=0)
    def unit(v):
        v = v-mean
        return v/np.maximum(np.linalg.norm(v,axis=1,keepdims=True),1e-9)
    x = unit(x)
    w = unit(initial)
    initial = w.copy()
    # Cross-entropy on the final linear classifier, anchored to class prototypes.
    for _ in range(160):
        score = x@w.T * 8
        prob = np.exp(score-score.max(1,keepdims=True))
        prob /= prob.sum(1,keepdims=True)
        grad = (prob-np.eye(len(labels))[y]).T@x * (8/len(x)) + 0.003*(w-initial)
        w -= 0.22*grad
    test = unit(encode(valid,cache))
    expected = [labels.index(r[0]) for r in hold for s in r[1:]]
    report = {}
    for name,weights in [('prototype',initial),('tuned',w)]:
        pred = np.argmax(test@weights.T,axis=1)
        report[name] = dict(accuracy=accuracy_score(expected,pred),
            precision_macro=precision_score(expected,pred,average='macro',zero_division=0),
            mistakes=[q for q,i,j in zip(valid,pred,expected) if i!=j])
    print(json.dumps(report,ensure_ascii=True),flush=True)
    args.output.mkdir(parents=True,exist_ok=True)
    (args.output/'holdout.json').write_text(json.dumps(report,indent=2,ensure_ascii=False),encoding='utf8')
    (args.output/'TasteHead.json').write_text(json.dumps(dict(Model=MODEL,Labels=labels,
        Mean=mean.round(7).tolist(),Weights=w.round(7).tolist()),separators=(',',':')),encoding='utf8')

if __name__ == '__main__':
    main()
