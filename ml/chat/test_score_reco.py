import unittest

from score_reco import labels, score


class ReportTests(unittest.TestCase):
    def test_split_by_session(self):
        dev, catalog = labels("dev")
        test, _ = labels("test")
        self.assertEqual((len(dev), len(test), len(catalog)), (70, 30, 42))
        self.assertFalse({r["session"] for r in dev.values()} &
                         {r["session"] for r in test.values()})

    def test_duplicate_items_constraints_and_fallback(self):
        ref = {k:dict(message="q", acceptable_ids=[1] if k == 1 else [],
                      must_ask=k != 1, min_vnd=None, max_vnd=30000, category_ids=[2])
               for k in (1, 2, 3)}
        catalog = {1:dict(price=30000, categoryID=2), 2:dict(price=40000, categoryID=3)}
        answers = [dict(id=k, trace=k, message="q", text="?", status=503 if k == 3 else 200,
                        ms=k, retries=0) for k in ref]
        traces = {a["id"]:dict(status=a["status"], paths=["rule"], stages={}, loadMs=None,
                               error="timeout", productIds=[1, 1, 2] if a["id"] == 1 else [])
                  for a in answers}
        result = score(ref, catalog, answers, traces)["summary"]
        for key in ("precision_at_3", "type_violation_rate", "price_violation_rate", "fallback_rate"):
            self.assertEqual(result[key], .33333)
        self.assertEqual(result["hit_at_3"], 1)
        self.assertEqual(result["clarification_recall"], .5)
        self.assertEqual(result["request_ms"]["p95"], 3)
        with self.assertRaises(ValueError):
            score(ref, catalog, answers[:-1], traces)
