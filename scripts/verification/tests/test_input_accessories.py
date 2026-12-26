"""Evidence contracts for pre-migration input controls and the accessory workload."""
import json
from pathlib import Path
import re
import sys
import tempfile
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from affected.planner import Planner
from affected.repository import Repository
from performance.input_baselines import ROOT, adapt_inputs, verify_frames
from performance.verify_input_accessories import historical_host, interactions


class AccessoryComparisonTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        policy = json.loads((ROOT / "scripts/verification/test-policy.json").read_text())
        cls.planner = Planner(Repository(ROOT), policy)
        cls.rule = next(r for r in policy["obligations"] if r["id"] == "performance-input-accessories")
        cls.profile = cls.rule["measurement"]

    def checks(self, paths, base="HEAD"):
        result = self.planner.plan(paths, scope="iterate", base=base)
        self.assertEqual([], result["gaps"])
        return {item["id"]: item for item in result["obligations"]}

    def test_scenario_and_only_the_registered_host_delta_are_covered(self):
        host = self.profile["sharedHost"]
        paths = [host["scenario"], *host["files"]]
        # HEAD may contain an intermediate host while the registered project file is being updated.
        baseline = self.profile["baseline"]
        before = {path: self.planner.repo.old_text(path, baseline) for path in host["files"]}
        checks = self.checks(paths, baseline)
        self.assertEqual([self.rule["id"]], list(checks))
        self.assertTrue(checks[self.rule["id"]]["verifier"])
        self.assertNotIn("verifier", self.checks(host["files"], baseline)["performance"])
        for path in host["files"]:
            with patch.dict(self.planner.repo._texts, {path: self.planner.repo.text(path) + " "}):
                self.assertNotIn("verifier", self.checks(paths, baseline)["performance"])
        with patch.dict(self.planner.repo._texts, before):
            self.assertNotIn("verifier", self.checks(paths, baseline)["performance"])

    def test_coverage_routes_all_seven_inputs_and_rejects_other_suites(self):
        inputs = [path for path in self.profile["coverage"] if path.startswith("tools/")]
        self.assertEqual(7, len(inputs))
        for path in inputs:
            self.assertEqual([self.rule["id"]], list(self.checks([path])))
        other = "tools/performances/AtomUI.Performance/Suites/Select/SelectStateVerification.cs"
        mixed = self.checks([*inputs, other])
        self.assertNotIn("verifier", mixed["performance"])
        self.assertTrue(mixed[self.rule["id"]]["verifier"])
        checks = self.checks(["scripts/verification/performance/input_baselines.py"])
        self.assertEqual({"performance-" + key for key in
                          ["autocomplete", "mentions", "form", "lineedit", "numericupdown", "input-accessories"]},
                         set(checks))
        self.assertTrue(all(check.get("verifier") for check in checks.values()))

    def test_pinned_suites_match_the_real_workload(self):
        self.assertEqual("8d799e097cf6a1627441b179ed24e8411d9b1000", self.profile["baseline"])
        self.assertEqual((5, 12), (self.profile["rounds"], self.profile["count"]))
        names = []
        root = ROOT / "tools/performances/AtomUI.Performance/Suites"
        for suite, control in [("addon", "AddOnDecoratedBox"), ("cascader", "Cascader"),
                               ("colorpicker", "ColorPicker"), ("select", "Select"),
                               ("input", "Input"), ("icon", "Icon")]:
            source = (root / control / (control + "Scenarios.cs")).read_text()
            names.extend(suite + "/" + n for n in re.findall(r'new PerfScenario\("([^"]+)"', source))
        self.assertEqual(102, len(set(names)))
        self.assertEqual(names, self.profile["scenarios"])
        self.assertEqual("Accessory lifecycle verification passed.", self.profile["stateChecks"]["--verify-accessories"])

    def test_historical_names_keep_rate_and_member_boundaries(self):
        source = "IsClearButtonEnabledProperty IsClearButtonEnabledExtra IsRevealButtonEnabled Rate.IsAllowClear"
        self.assertEqual("IsAllowClearProperty IsClearButtonEnabledExtra IsEnableRevealButton Rate.IsAllowClear",
                         historical_host("Suites/Input/Input.cs", source))
        self.assertEqual("IsClearEnabled", historical_host("Suites/ColorPicker/C.cs", "IsClearButtonEnabled"))
        with self.assertRaises(ValueError):
            historical_host("StateSnapshots.cs", "unexpected host")

    def test_pinned_form_switch_is_inverted_and_unused_adapters_fail(self):
        with tempfile.TemporaryDirectory() as directory:
            folder = Path(directory)
            source = folder / "Form.cs"
            source.write_text("public bool IsHideItemLabel\nIsShowItemDeleteButtonProperty IsShowItemDeleteButtonExtra")
            adapt_inputs(folder, "form")
            self.assertIn("IsHideItemLabel = !value", source.read_text())
            self.assertIn("IsDeleteButtonVisibleProperty IsShowItemDeleteButtonExtra", source.read_text())
            with self.assertRaisesRegex(ValueError, "unused"):
                adapt_inputs(folder, "form")

    def test_fixed_frames_require_both_batches_and_identical_layout(self):
        row = {"name": "select/Select.Default", "renderedBatches": 2, "measurePasses": 2,
               "arrangePasses": 2, "panelWidth": 1280, "panelHeight": 4096}
        baseline = {"frameProtocol": "headless-fixed-v1", "scenarios": [row]}
        verify_frames(self.profile, [{"baseline": baseline, "candidate": baseline}])
        for key in ("renderedBatches", "measurePasses", "arrangePasses", "panelWidth", "panelHeight"):
            candidate = dict(baseline, scenarios=[{**row, key: row[key] + 1}])
            with self.assertRaises(ValueError):
                verify_frames(self.profile, [{"baseline": baseline, "candidate": candidate}])
        with self.assertRaises(ValueError):
            verify_frames(self.profile, [{"baseline": baseline, "candidate": dict(baseline, frameProtocol="")}])

    def test_missing_interactions_or_single_layout_regression_fail(self):
        text = "\n".join(f"{key} 100 12.4 124 60 620 0 0 0 0 49 1" for key in self.profile["interactions"])
        self.assertEqual(2, len(interactions(self.profile, text)))
        for bad in ["", text.splitlines()[0], text.replace(" 100 ", " 99 "), text.replace(" 12.4 ", " nan "),
                    *(text.replace(" 0 0 0 0 ", f" {value} ", 1) for value in ["1 0 0 0", "0 1 0 0", "0 0 1 0", "0 0 0 1"])]:
            with self.assertRaises(ValueError):
                interactions(self.profile, bad)
