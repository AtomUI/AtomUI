"""The shared input workload must remain intact when only LineEdit is gated."""
import json
import re
import tempfile
import unittest
import xml.etree.ElementTree as ET
from pathlib import Path
from unittest.mock import patch

from test_form_performance import samples
from affected.performance import compare_rounds
from performance.paired import ROOT, baseline_imports, verify_baseline_languages, verify_baseline_references


def lineedit_profile():
    policy = json.loads((ROOT / "scripts/verification/test-policy.json").read_text())
    return next(rule["measurement"] for rule in policy["obligations"] if rule["id"] == "performance-lineedit")


def input_samples(profile):
    return samples(dict(profile, scenarios=profile["scenarioOrder"]))


class LineEditComparisonTests(unittest.TestCase):
    def setUp(self):
        self.profile = lineedit_profile()

    def test_original_input_sequence_and_pinned_products(self):
        profile = self.profile
        self.assertEqual("ee66e18d46b86e53838e80d357351194f5f96a70", profile["baseline"])
        self.assertEqual(("input", "Input", 12, 3),
                         (profile["suite"], profile["stateControl"], profile["count"], profile["rounds"]))
        source = ROOT / "tools/performances/AtomUI.Performance/Suites/Input/InputScenarios.cs"
        order = re.findall(r'new PerfScenario\("([^"]+)"', source.read_text())
        self.assertEqual(27, len(order))
        self.assertEqual(order, profile["scenarioOrder"])
        self.assertEqual(order[6:12], profile["scenarios"])
        self.assertEqual([name for name in order if name.startswith("LineEdit.")], profile["scenarios"])
        self.assertEqual([
            {"project": "AtomUI.Controls", "inputs": ["Input", "Localization/Common"],
             "booleanRenames": {"IsAllowClear": "IsClearButtonEnabled", "IsEnableRevealButton": "IsRevealButtonEnabled"},
             "sharedFiles": ["Input/AbstractOtpInput.cs", "Input/AbstractNumericUpDown.cs"]},
            {"project": "AtomUI.Desktop.Controls", "inputs": ["Input", "Tooltip/OverflowTip.cs"],
             "booleanRenames": {"IsAllowClear": "IsClearButtonEnabled", "IsEnableRevealButton": "IsRevealButtonEnabled"},
             "sharedFiles": ["Input/SearchEdit.cs", "Input/SearchEditDecoratedBox.cs",
                             "Input/Themes/SearchEditDecoratedBoxTheme.axaml",
                             "Input/Localization/SearchEditLangResourceKind.cs", "Input/Localization/en-US.xlf",
                             "Input/Localization/zh-CN.xlf", "Input/Localization/zh-TW.xlf"],
             "references": ["AtomUI.Controls"]},
        ], profile["products"])

    def test_one_byte_regression_in_each_lineedit_median_fails_independently(self):
        for name in self.profile["scenarios"]:
            with self.subTest(name=name):
                rounds = input_samples(self.profile)
                index = self.profile["scenarioOrder"].index(name)
                for pair, value in zip(rounds, (99999, 900000, 100000)):
                    for row in pair["candidate"]["scenarios"]:
                        # Faster allocations elsewhere cannot offset a regression. Other input
                        # controls and diagnostic metrics must not affect the six thresholds.
                        row.update(allocatedBytes=1 if row["name"].startswith("LineEdit.") else 999999,
                                   elapsedTicks=9999999, visualNodesPerRoot=222)
                    pair["candidate"]["scenarios"][index]["allocatedBytes"] = value
                result = compare_rounds(self.profile, rounds)
                self.assertEqual(self.profile["scenarios"], list(result))
                self.assertTrue(all(row["passed"] for row in result.values()))
                rounds[2]["candidate"]["scenarios"][index]["allocatedBytes"] += 1
                result = compare_rounds(self.profile, rounds)
                self.assertEqual([name], [k for k, v in result.items() if not v["passed"]])
                self.assertEqual(1 / 12, result[name]["deltaBytesPerInstance"])

    def test_every_run_requires_the_full_ordered_workload(self):
        for side in ("baseline", "candidate"):
            for defect in ("missing", "context", "duplicate", "unknown", "reordered", "six only", "round",
                           "duplicate round", "count", "suite", "runtime", "bytes"):
                with self.subTest(side=side, defect=defect):
                    rounds = input_samples(self.profile)
                    run = rounds[1][side]
                    rows = run["scenarios"]
                    if defect == "missing":
                        rows.pop(6)
                    elif defect == "context":
                        rows.pop(0)
                    elif defect == "duplicate":
                        rows[7] = rows[6]
                    elif defect == "unknown":
                        rows[6]["name"] = "LineEdit.Other"
                    elif defect == "reordered":
                        rows[0], rows[1] = rows[1], rows[0]
                    elif defect == "six only":
                        run["scenarios"] = rows[6:12]
                    elif defect == "round":
                        rounds.pop()
                    elif defect == "duplicate round":
                        rounds[1]["round"] = 1
                    elif defect == "count":
                        rows[6]["count"] = 11
                    elif defect == "suite":
                        run["suite"] = "lineedit"
                    elif defect == "runtime":
                        run["runtime"] = "different"
                    else:
                        rows[6]["allocatedBytes"] = False
                    with self.assertRaises(ValueError):
                        compare_rounds(self.profile, rounds)

    def test_unmeasured_input_dependencies_stay_current_while_line_edit_is_restored(self):
        commit = self.profile["baseline"]
        for product, editor in zip(self.profile["products"], ("Input/AbstractTextInput.cs", "Input/LineEdit.cs")):
            root = "src/" + product["project"] + "/"
            shared = [root + name for name in product["sharedFiles"]]
            tracked = "\0".join([*shared, root + editor]).encode()
            with self.subTest(project=product["project"]), tempfile.TemporaryDirectory() as directory:
                temp = Path(directory)
                with patch("performance.paired.git", side_effect=[
                    commit.encode(), tracked, b"", tracked, b"IsAllowClearProperty IsEnableRevealButton IsAllowClearExtra",
                ]):
                    baseline_imports(temp, commit, [product])
                targets = ET.parse(temp / "base.targets")
                self.assertEqual([editor], [item.get("Remove") for item in targets.findall(".//Compile[@Remove]")])
                self.assertEqual(b"IsClearButtonEnabledProperty IsRevealButtonEnabled IsAllowClearExtra",
                                 (temp / "inputs" / root / editor).read_bytes())

    def test_historical_catalog_replaces_both_msbuild_inputs(self):
        controls, desktop = self.profile["products"]
        commit = self.profile["baseline"]
        source = "src/AtomUI.Controls/Localization/Common/en-US.xlf"
        added = "src/AtomUI.Controls/Localization/Common/new.xlf"
        editor = "src/AtomUI.Controls/Input/AbstractTextInput.cs"
        tracked = "\0".join([editor, source]).encode()
        with tempfile.TemporaryDirectory() as directory:
            temp = Path(directory)
            for ref in ("HEAD", "0" * 40):
                with self.assertRaises(ValueError):
                    baseline_imports(temp, ref, [controls])
            with patch("performance.paired.git", side_effect=[
                commit.encode(), tracked, added.encode(), tracked,
                b"IsAllowClear IsEnableRevealButton", b"historical",
            ]):
                catalogs = baseline_imports(temp, commit, [controls])[controls["project"]]
            historical = temp / "inputs" / source
            self.assertEqual(b"historical", historical.read_bytes())
            self.assertEqual({ROOT / source: historical, ROOT / added: None}, catalogs)
            item = ET.parse(temp / "base.props").find(".//AtomUILanguage")
            self.assertEqual(str(historical), item.get("Include"))
            self.assertEqual("Localization/Common/en-US.xlf", item.get("AtomUILanguagePackagePath"))
            name = controls["project"]
            files = ("AtomUILanguage", "AdditionalFiles")
            for kind in files:
                removed = ET.parse(temp / "base.targets").findall(f".//{kind}[@Remove]")
                self.assertEqual({str(p) for p in catalogs}, {x.get("Remove") for x in removed})
                (temp / f"{name}.{kind}").write_text(str(historical))
            verify_baseline_languages(temp, name, catalogs)
            for kind in files:
                record = temp / f"{name}.{kind}"
                for invalid in ("", str(ROOT / source), f"{historical}\n{ROOT / added}", f"{historical}\n{historical}"):
                    record.write_text(invalid)
                    with self.assertRaises(ValueError):
                        verify_baseline_languages(temp, name, catalogs)
                record.write_text(str(historical))

            refs = temp / (desktop["project"] + ".references")
            refs.write_text(str(ROOT / ".artifacts/bin/Debug/net10.0/AtomUI.Controls.dll"))
            with self.assertRaisesRegex(ValueError, "did not compile against baseline"):
                verify_baseline_references(temp, desktop, "Debug", "net10.0")
