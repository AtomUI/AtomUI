"""Allocation thresholds and completeness of paired Form measurements."""
import copy
import json
import sys
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from affected.performance import compare_rounds


def form_profile():
    policy = json.loads((Path(__file__).resolve().parents[1] / "test-policy.json").read_text())
    return next(rule["measurement"] for rule in policy["obligations"] if rule["id"] == "performance-form")


def samples(profile):
    rows = [{"name": name, "count": profile["count"], "allocatedBytes": 100000, "elapsedTicks": 100,
             "visualNodesPerRoot": 10} for name in profile["scenarios"]]
    run = {"version": 1, "suite": profile["suite"], "runtime": "10.0.1", "scenarios": rows}
    return [{"round": i + 1, "baseline": copy.deepcopy(run), "candidate": copy.deepcopy(run)}
            for i in range(profile["rounds"])]


class FormComparisonTests(unittest.TestCase):
    def setUp(self):
        self.profile = form_profile()
        self.rounds = samples(self.profile)

    def test_known_tooltip_regression_cannot_be_offset_by_seven_improvements(self):
        for pair in self.rounds:
            for left, right in zip(pair["baseline"]["scenarios"], pair["candidate"]["scenarios"]):
                if left["name"] == "Form.WithTooltip":
                    left["allocatedBytes"] = round(3478.7 * 1024 * 6)
                    right["allocatedBytes"] = round(3515.1 * 1024 * 6)
                else:
                    right["allocatedBytes"] = 1
        report = compare_rounds(self.profile, self.rounds)
        self.assertEqual(["Form.WithTooltip"], [name for name, row in report.items() if not row["passed"]])

    def test_equal_medians_pass_and_one_raw_byte_regression_fails(self):
        for pair in self.rounds:
            for row in pair["candidate"]["scenarios"]:
                row.update(elapsedTicks=999999, visualNodesPerRoot=200)
        self.rounds[0]["candidate"]["scenarios"][0]["allocatedBytes"] *= 3
        self.assertTrue(all(row["passed"] for row in compare_rounds(self.profile, self.rounds).values()))
        self.rounds[1]["candidate"]["scenarios"][0]["allocatedBytes"] += 1
        self.assertFalse(compare_rounds(self.profile, self.rounds)["Form.Basic3"]["passed"])

    def test_missing_or_repeated_round_is_incomplete(self):
        with self.assertRaisesRegex(ValueError, "Incomplete measurement rounds"):
            compare_rounds(self.profile, self.rounds[:-1])
        self.rounds[-1]["round"] = 1
        with self.assertRaisesRegex(ValueError, "repeated round"):
            compare_rounds(self.profile, self.rounds)

    def test_each_side_needs_exactly_the_eight_scenarios_and_six_instances(self):
        for side in ("baseline", "candidate"):
            for mutation in ("missing", "duplicate", "count", "unknown"):
                with self.subTest(side=side, mutation=mutation):
                    rounds = copy.deepcopy(self.rounds)
                    rows = rounds[1][side]["scenarios"]
                    if mutation == "missing":
                        rows.pop()
                    elif mutation == "duplicate":
                        rows.append(rows[0])
                    elif mutation == "count":
                        rows[0]["count"] -= 1
                    else:
                        rows[0]["name"] = "Form.Unknown"
                    with self.assertRaises(ValueError):
                        compare_rounds(self.profile, rounds)

    def test_wrong_runtime_or_invalid_metrics_are_rejected(self):
        self.rounds[1]["baseline"]["runtime"] = "9.0.0"
        with self.assertRaisesRegex(ValueError, "runtime version"):
            compare_rounds(self.profile, self.rounds)
        for field, value in (("allocatedBytes", 0), ("allocatedBytes", 1.25), ("elapsedTicks", -1),
                             ("visualNodesPerRoot", float("nan"))):
            with self.subTest(field=field):
                rounds = samples(self.profile)
                rounds[-1]["candidate"]["scenarios"][0][field] = value
                with self.assertRaises(ValueError):
                    compare_rounds(self.profile, rounds)
