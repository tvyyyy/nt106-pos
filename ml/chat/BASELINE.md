# Recommendation evaluation · PR #13

The proposed labels refer to the 42 available products in reco_catalog.json.
Review the IDs and must_ask values before tuning. Prices are base VND prices.
Bounds are inclusive. Category IDs are allowed categories. Empty constraints
are unscored. A subjective preference translated into a bound (for example
“mắc xíu”) is a proposed annotation, not a store policy.

Keep sessions intact. Dev has 50 standalone turns plus four five-turn
conversations. Test has 20 standalone turns plus two five-turn conversations.
Use dev for experiments. Run both the original and final versions on test only
after freezing all parameters. Never use test results to pick parameters.

## Run locally

Use Python 3 with requests. Start the API with Information console logging
redirected to a private UTF-8 file. Use a disposable customer on a local
database copy. Use the same database snapshot, model versions, hardware and
warm-up conditions for each run. Enter a customer JWT at the hidden prompt.
Use a new output file per run. Keep raw logs outside Git.

    python -B -m unittest discover -s ml/chat -p test_score_reco.py
    python ml/chat/run_reco.py answers.jsonl --port 5260 --split dev
    python ml/chat/score_reco.py answers.jsonl server.log report.json --split dev

The runner compares IDs, names, prices and categories against the snapshot.
Each session gets a fresh UUID. The report joins HTTP responses to server logs
via X-Chat-Trace. After label-only edits rerun scoring. Rerun inference after
changes to prompts, conversation structure, models or menu.

## Interpretation

- Precision@3 counts distinct acceptable IDs among the first three divided by
  three per recommendation turn. Empty slots and fallback count as misses.
  max_possible_p3 accounts for labels with fewer than three valid IDs.
  Hit@3 needs at least one correct ID. Both exclude must_ask turns.
- Clarification recall counts questions with '?' and no IDs on must_ask
  turns, excluding fallback and the standard scope refusal. Check wording
  manually before interpreting this heuristic as a successful clarification.
- Violations count returned top-three items outside explicit price or category
  constraints divided by returned items with that constraint. No items means
  no denominator. Fallback is the share of API failures routed to client
  fallback. The harness does not evaluate client-generated text.
- Latency includes HTTP 200 and 503. Rate-limit retries and their sleeps are
  recorded separately. p50 is the median and p95 uses nearest rank.
- Paths can overlap. Stage percentiles use active requests only. SQL measures
  EF async reader execution, excluding result materialization. ALS may include
  SQL time. Generation includes the model call, including any model loading.
  Native Qwen embedding load_duration is converted from ns to ms. Null means
  unavailable, including OpenAI-compatible calls. Do not sum stage durations.
  Client fallback exceptions are recorded in %LOCALAPPDATA%/DrinkPOS/Logs/chat-client.jsonl.

## Step 1a · dev only

The 70 dev labels were approved without edits. Compare two complete runs using
their own API logs. Keep the CSV and interactive HTML next to private logs.

    python ml/chat/audit_dev.py before.jsonl before.log before.csv
    python ml/chat/audit_dev.py after.jsonl after.log after.csv before.csv

The last command also writes after.html. A regression is a lost Hit@3 or a
missed required clarification. Check decreases in the number of acceptable
items separately. The original API did not log slots. Before-slot values
are a reconstruction of common legacy parser rules, not observed state.
After-slot values are from ChatMetrics. Error tags are diagnostic hypotheses.
The expected constraints are the approved price/category/ID fields. The
dataset does not independently annotate every excluded flavor.

Prices are in VND. A lone approximate amount uses ±10%, an explicit interval
includes both limits, and strict comparisons exclude equality. For a vague
high/low preference the rule takes the highest/lowest 10% of eligible items
rounded up, including ties, and displays at most three. Superlatives select
the extreme price only. These preferences do not overwrite the next turn's
numeric budget. The generator deadline is 8 seconds per call. A timed-out
vote preserves the already filtered candidates, records error=timeout and
path=rule-timeout, and returns HTTP 200. Count these separately from HTTP 503
client fallback. The overall API timeout is unchanged.
