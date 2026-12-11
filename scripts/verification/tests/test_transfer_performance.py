"""Exercise the gate with raw per-click evidence, including a bad sample hidden by good medians."""
import copy
import json
import sys
import tempfile
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from affected.performance import compare_rounds


def transfer_profile():
    policy = json.loads((Path(__file__).resolve().parents[1] / "test-policy.json").read_text())
    return next(rule["measurement"] for rule in policy["obligations"] if rule["id"] == "performance-transfer")


def transfer_samples(profile):
    moved = [str(i) for i in range(8)]
    remaining = [str(i) for i in range(8, 128)]
    pairs = []
    for number in range(1, 4):
        pair = {"round": number}
        for side, reads, events, allocation in (("baseline", 16, 8, 7776352), ("candidate", 1, 1, 384376)):
            row = {"name": "Transfer.Move8Of128", "count": 1, "allocatedBytes": allocation, "elapsedTicks": 40,
                   "visualNodesPerRoot": 10, "sourceEnumerations": reads, "notifications": events,
                   "initialSelectedKeys": moved, "sourceRows": remaining, "targetRows": moved,
                   "targetKeys": moved, "selectedKeys": [], "targetCollectionRetained": True,
                   "sourceSelectedCount": 0, "targetSelectedCount": 0,
                   "eventSourceSelectedCount": 120 if side == "baseline" else 0,
                   "eventTargetSelectedCount": 8 if side == "baseline" else 0,
                   "eventPublicSelectedCount": 0, "eventTargetsFinal": True}
            pair[side] = {"version": 1, "suite": "transfer", "runtime": "10.0.14", "scenarios": [copy.deepcopy(row)]}
        pairs.append(pair)
    return pairs


class TransferComparisonTests(unittest.TestCase):
    def setUp(self):
        self.profile = transfer_profile()
        self.rounds = transfer_samples(self.profile)

    def test_baseline_builder_rejects_unknown_commit_and_symbolic_ref(self):
        from performance.paired import baseline_imports
        with tempfile.TemporaryDirectory() as directory:
            for ref, error in (("0" * 40, "unavailable"), ("HEAD", "full commit SHA")):
                with self.subTest(ref=ref), self.assertRaisesRegex(ValueError, error):
                    baseline_imports(Path(directory), ref, "Transfer", ("AtomUI.Desktop.Controls",))

    def test_equal_allocation_median_passes_and_one_byte_above_fails(self):
        self.assertEqual("c1876ca8bf2dfd283bf49417e5ebad9e2eda3454", self.profile["baseline"])
        for pair, value in zip(self.rounds, [7776351, 7776352, 10000000]):
            pair["candidate"]["scenarios"][0]["allocatedBytes"] = value
        self.assertTrue(compare_rounds(self.profile, self.rounds)["Transfer.Move8Of128"]["passed"])
        self.rounds[1]["candidate"]["scenarios"][0]["allocatedBytes"] += 1
        self.assertFalse(compare_rounds(self.profile, self.rounds)["Transfer.Move8Of128"]["passed"])

    def test_one_bad_round_cannot_be_averaged_away(self):
        for side, field, value in (
            ("candidate", "sourceEnumerations", 2), ("candidate", "sourceEnumerations", 0),
            ("candidate", "notifications", 2), ("candidate", "notifications", 0),
            ("baseline", "sourceEnumerations", 1), ("baseline", "notifications", 1),
            ("candidate", "eventSourceSelectedCount", 1), ("candidate", "eventTargetSelectedCount", None),
            ("candidate", "sourceSelectedCount", 1), ("candidate", "targetSelectedCount", 1),
            ("candidate", "eventPublicSelectedCount", 1), ("candidate", "eventTargetsFinal", False),
        ):
            with self.subTest(side=side, field=field, value=value):
                pairs = copy.deepcopy(self.rounds)
                pairs[1][side]["scenarios"][0][field] = value
                self.assertFalse(compare_rounds(self.profile, pairs)["Transfer.Move8Of128"]["passed"])

    def test_setup_and_final_move_are_checked_on_both_sides(self):
        for side in ("baseline", "candidate"):
            for field, value in (("initialSelectedKeys", ["0"]), ("targetKeys", []), ("sourceRows", ["0"]),
                                 ("targetRows", ["7"] * 8), ("selectedKeys", ["4"]),
                                 ("targetCollectionRetained", False)):
                with self.subTest(side=side, field=field):
                    pairs = copy.deepcopy(self.rounds)
                    pairs[2][side]["scenarios"][0][field] = value
                    self.assertFalse(compare_rounds(self.profile, pairs)["Transfer.Move8Of128"]["passed"])

    def test_requires_one_complete_scenario_per_side_for_three_distinct_rounds(self):
        for defect in ("short", "repeat", "missing", "extra", "wrong-name", "missing-counter", "boolean-counter"):
            with self.subTest(defect=defect):
                pairs = copy.deepcopy(self.rounds)
                rows = pairs[1]["baseline"]["scenarios"]
                if defect == "short":
                    pairs.pop()
                elif defect == "repeat":
                    pairs[2]["round"] = 1
                elif defect == "missing":
                    rows.clear()
                elif defect == "extra":
                    rows.append(rows[0])
                elif defect == "wrong-name":
                    rows[0]["name"] = "other"
                elif defect == "missing-counter":
                    del rows[0]["notifications"]
                else:
                    pairs[0]["candidate"]["scenarios"][0]["notifications"] = True
                with self.assertRaises((ValueError, KeyError)):
                    compare_rounds(self.profile, pairs)
