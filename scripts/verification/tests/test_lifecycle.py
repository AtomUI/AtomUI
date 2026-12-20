"""Exercise the native suite's evidence gate with synthetic measurement records."""
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

import lifecycle


class LifecycleEvidenceTests(unittest.TestCase):
    def setUp(self):
        self.plan = {"types": [{"type": "Example", "assembly": "Controls", "paths": {"basic": ["cycle"]}}]}
        self.result = dict(id="Example", path="cycle", iteration=0, alive={}, observed={"Example": 1},
                           errors=[], rounds=[1, 0, 0, 0])
        self.rows = [
            ("host", dict(mode="controls", window="NSWindow", Filter="*", Repeats=1)),
            ("calibration", dict(free=[0] * 4, kept=[1] * 4 + [0] * 4)),
            ("variant", dict(Variant="A", Fingerprint="theme")),
            ("case", dict(Variant="A", passed=True, evidence=self.result)),
            ("end-variant", dict(Variant="A")),
            ("end", dict(Count=1, Failures=0)),
        ]

    def check(self, rows=None):
        return lifecycle.audit(self.plan, self.rows if rows is None else rows, "controls", "*", ["A"], 1)

    def test_control_with_matching_evidence(self):
        self.assertEqual(0, self.check()["status"])

    def test_live_theme_requires_a_different_registered_variant(self):
        self.plan["variants"] = ["A", "B"]
        self.plan["types"][0]["paths"]["themes"] = ["roundtrip"]
        self.rows[0][1]["mode"] = "themes"
        self.result["path"] = "roundtrip"
        for alternate, expected in [(None, 2), ("A", 2), ("unknown", 2), ("B", 0)]:
            with self.subTest(alternate=alternate):
                self.result["State"] = alternate
                report = lifecycle.audit(self.plan, self.rows, "themes", "*", ["A"], 1)
                self.assertEqual(expected, report["status"])

    def test_absent_stage_does_not_pass(self):
        for i, (stage, _) in enumerate(self.rows):
            with self.subTest(stage=stage):
                self.assertEqual(2, self.check(self.rows[:i] + self.rows[i + 1:])["status"])

    def test_counter_cannot_replace_identity(self):
        self.result["iteration"] = 1
        report = self.check()
        self.assertEqual(1, len(report["missing"]))
        self.assertEqual(1, len(report["unexpected"]))
        self.assertEqual(2, report["status"])

    def test_duplicate_case(self):
        self.rows[-1][1]["Count"] = 2
        self.rows.insert(4, self.rows[3])
        self.assertEqual(1, len(self.check()["duplicates"]))

    def test_incomplete_calibration(self):
        self.rows[1][1]["kept"] = [0]
        self.assertEqual(2, self.check()["status"])

    def test_missing_round(self):
        self.result["rounds"].pop()
        self.assertEqual(2, self.check()["status"])

    def test_unmeasured_target(self):
        self.result["observed"] = {}
        self.assertEqual(2, self.check()["status"])

    def test_pooled_lease_cannot_satisfy_a_release_assertion(self):
        self.result["leases"] = {"Example": 8, "Outline": 24, "Unused": 0}
        self.result["observed"] = {"Button": 1}
        report = self.check()
        self.assertIn("Outline", report["observed"])
        self.assertNotIn("Unused", report["observed"])
        self.assertEqual(2, report["status"])

    def test_generic_owner_needs_a_closed_observation(self):
        name, closed = "Window`1", "Window`1[[Model]]"
        scenario = dict(path="cycle", isolated=False, group="reactive", participants=[], subject=closed)
        plan = {"types": [dict(assembly="Controls", visible=True, type=name, paths=dict(startup=[], owner=[scenario]))]}
        self.rows[0][1].update(mode="owners")
        self.result["id"] = name
        self.assertEqual({(name, "cycle")}, lifecycle.expected_paths(plan, "owners", "Window"))
        self.assertNotIn(name, lifecycle.audit(plan, self.rows, "owners", "*", ["A"], 1)["observed"])
        self.result["observed"] = {closed: 1}
        report = lifecycle.audit(plan, self.rows, "owners", "*", ["A"], 1)
        self.assertEqual(0, report["status"])
        self.assertIn(name, report["observed"])

    def test_late_release_does_not_erase_failure(self):
        self.result.update(rounds=[1] * 4, alive={"Example": 1})
        self.rows[3][1]["passed"] = False
        self.rows[-1][1]["Failures"] = 1
        self.rows.insert(4, ("after-release", dict(alive=0)))
        self.assertEqual(1, self.check()["status"])

    def test_missing_specialized_scenario_is_rejected(self):
        control = dict(assembly="Controls", visible=True, type="Example", paths=dict(startup=[], owner=[]))
        with self.assertRaisesRegex(ValueError, "Example"):
            lifecycle.validate_participants({"types": [control]})

    def test_participant_requires_its_actual_parent_case(self):
        scenario = dict(path="cycle", isolated=False, group="parts", participants=["Example.Part"])
        plan = {"types": [
            dict(assembly="Controls", visible=True, type="Example", paths=dict(startup=[], owner=[scenario])),
            dict(assembly="Controls", visible=True, type="Example.Part", paths=dict(startup=[], owner=[])),
        ]}
        with self.assertRaisesRegex(ValueError, "Example.Part"):
            lifecycle.validate_participants(plan)
        plan["types"][1]["visible"] = False
        lifecycle.validate_participants(plan)
        self.assertEqual({("Example", "cycle")}, lifecycle.expected_paths(plan, "owners", "Part"))
        self.rows[0][1].update(mode="owners", Filter="Part")
        self.assertEqual(2, lifecycle.audit(plan, self.rows, "owners", "Part", ["A"], 1)["status"])
        self.result["observed"]["Example.Part"] = 1
        self.assertEqual(0, lifecycle.audit(plan, self.rows, "owners", "Part", ["A"], 1)["status"])
        del self.result["observed"]["Example"]
        self.assertEqual(2, lifecycle.audit(plan, self.rows, "owners", "Part", ["A"], 1)["status"])

    def test_external_owner_requires_recorded_consumer(self):
        scenario = dict(path="cycle", isolated=False, group="resources", participants=[], subject="Node")
        plan = {"types": [dict(assembly="Controls", visible=True, type="Example",
                              paths=dict(startup=[], owner=[scenario]))]}
        self.rows[0][1].update(mode="owners")
        self.assertEqual(2, lifecycle.audit(plan, self.rows, "owners", "*", ["A"], 1)["status"])
        self.result["observed"] = {"Node": 1}
        self.assertEqual(0, lifecycle.audit(plan, self.rows, "owners", "*", ["A"], 1)["status"])
