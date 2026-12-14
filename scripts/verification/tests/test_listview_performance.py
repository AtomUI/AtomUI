"""ListView allocation gates and the two-product historical build contract."""
import json
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch

from test_form_performance import samples
from affected.performance import compare_rounds
from performance.paired import baseline_imports, verify_baseline_references


def listview_profile():
    policy = json.loads((Path(__file__).resolve().parents[1] / "test-policy.json").read_text())
    return next(rule["measurement"] for rule in policy["obligations"] if rule["id"] == "performance-listview")


def listview_samples(profile):
    rounds = samples(profile)
    for pair in rounds:
        for side in ("baseline", "candidate"):
            run = pair[side]
            run["frameProtocol"] = profile["frameProtocol"]
            for row in run["scenarios"]:
                row.update(renderedBatches=2, measurePasses=4, arrangePasses=4, panelWidth=1280, panelHeight=4096)
    return rounds


class ListViewComparisonTests(unittest.TestCase):
    def setUp(self):
        self.profile = listview_profile()

    def test_each_of_nine_medians_must_pass_independently(self):
        self.assertEqual("19631e65bfdd13ba114b902cb3cd7d000cd56885", self.profile["baseline"])
        self.assertEqual((9, 12, 3), (len(self.profile["scenarios"]), self.profile["count"], self.profile["rounds"]))
        for index, name in enumerate(self.profile["scenarios"]):
            with self.subTest(scenario=name):
                rounds = listview_samples(self.profile)
                for pair in rounds:
                    for row in pair["candidate"]["scenarios"]:
                        row.update(allocatedBytes=1, elapsedTicks=999999, visualNodesPerRoot=200)
                for pair, baseline, candidate in zip(rounds, (900000, 99999, 100000), (100000, 900000, 99999)):
                    pair["baseline"]["scenarios"][index]["allocatedBytes"] = baseline
                    pair["candidate"]["scenarios"][index]["allocatedBytes"] = candidate
                self.assertTrue(all(row["passed"] for row in compare_rounds(self.profile, rounds).values()))
                rounds[0]["candidate"]["scenarios"][index]["allocatedBytes"] += 1
                result = compare_rounds(self.profile, rounds)
                self.assertEqual([name], [scenario for scenario, row in result.items() if not row["passed"]])
                self.assertEqual((100000, 100001), (result[name]["baselineMedianBytes"], result[name]["candidateMedianBytes"]))

    def test_all_rounds_and_both_scenario_sets_are_required(self):
        for side in ("baseline", "candidate"):
            for defect in ("missing scenario", "duplicate scenario", "unknown scenario", "wrong count",
                           "missing round", "duplicate round", "different runtime"):
                with self.subTest(side=side, defect=defect):
                    rounds = listview_samples(self.profile)
                    run = rounds[1][side]
                    rows = run["scenarios"]
                    if defect == "missing scenario":
                        rows.pop()
                    elif defect == "duplicate scenario":
                        rows[-1] = rows[0]
                    elif defect == "unknown scenario":
                        rows[0]["name"] = "ListView.Other"
                    elif defect == "wrong count":
                        rows[0]["count"] = 11
                    elif defect == "missing round":
                        rounds.pop()
                    elif defect == "duplicate round":
                        rounds[2]["round"] = 2
                    else:
                        run["runtime"] = "another runtime"
                    with self.assertRaises(ValueError):
                        compare_rounds(self.profile, rounds)

    def test_requires_fixed_frames_and_equal_layout_work_in_every_sample(self):
        for side in ("baseline", "candidate"):
            for field, value in (("frameProtocol", None), ("renderedBatches", 1), ("measurePasses", 0),
                                 ("arrangePasses", 3), ("panelWidth", 640), ("panelHeight", float("nan"))):
                with self.subTest(side=side, field=field):
                    rounds = listview_samples(self.profile)
                    run = rounds[1][side]
                    if field == "frameProtocol":
                        del run[field]
                    else:
                        run["scenarios"][0][field] = value
                    with self.assertRaises(ValueError):
                        compare_rounds(self.profile, rounds)

    def test_historical_input_renames_only_registered_boolean_members(self):
        product = self.profile["products"][1]
        commit = self.profile["baseline"]
        folder = "src/AtomUI.Desktop.Controls/ListView/"
        tracked = "\0".join(folder + name for name in ("View.cs", "View.axaml")).encode()
        code = b"AutoScrollToSelectedItemProperty WrapSelection AutoScrollToSelectedItemIfNecessary IsWrapSelection"
        template = b'<Panel ClipContentToCornerRadius="True" />'
        for text in (template, b"<Panel />"):
            with self.subTest(text=text), tempfile.TemporaryDirectory() as directory:
                temp = Path(directory)
                # AXAML sorts before the C# file in the historical input list.
                with patch("performance.paired.git", side_effect=[
                    commit.encode(), tracked, b"", tracked, text, code,
                ]):
                    if text != template:
                        with self.assertRaisesRegex(ValueError, "ClipContentToCornerRadius"):
                            baseline_imports(temp, commit, [product])
                        continue
                    baseline_imports(temp, commit, [product])
                linked = temp / "inputs" / folder
                self.assertEqual(b"IsAutoScrollToSelectedItemProperty IsWrapSelection "
                                 b"AutoScrollToSelectedItemIfNecessary IsWrapSelection",
                                 (linked / "View.cs").read_bytes())
                self.assertEqual(b'<Panel IsClipContentToCornerRadius="True" />', (linked / "View.axaml").read_bytes())

    def test_historical_build_requires_pinned_commit_and_historical_shared_reference(self):
        with tempfile.TemporaryDirectory() as directory:
            temp = Path(directory)
            for ref in ("0" * 40, "HEAD"):
                with self.subTest(ref=ref), self.assertRaises(ValueError):
                    baseline_imports(temp, ref, self.profile["products"])
            desktop = self.profile["products"][1]
            self.assertEqual(["AtomUI.Controls.Shared"], desktop["references"])
            reference_file = temp / (desktop["project"] + ".references")
            dll = "AtomUI.Controls.Shared.dll"
            runtime = temp / "bin/net10.0" / dll
            reference = temp / "obj/AtomUI.Controls.Shared/Debug/net10.0/ref" / dll
            candidate = temp / "candidate" / dll
            candidate.parent.mkdir()
            candidate.touch()
            for paths in ([], [candidate], [reference]):
                with self.subTest(paths=paths):
                    reference_file.write_text("\n".join(map(str, paths)))
                    with self.assertRaisesRegex(ValueError, "did not compile against baseline"):
                        verify_baseline_references(temp, desktop, "Debug", "net10.0")
            for path in (runtime, reference):
                path.parent.mkdir(parents=True)
                path.touch()
                reference_file.write_text(str(path))
                verify_baseline_references(temp, desktop, "Debug", "net10.0")
            reference_file.write_text(f"{reference}\n{candidate}")
            with self.assertRaisesRegex(ValueError, "did not compile against baseline"):
                verify_baseline_references(temp, desktop, "Debug", "net10.0")
