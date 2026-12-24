"""Guard real cross-project boundaries that have caused selection omissions."""
import json
import re
import sys
import unittest
from pathlib import Path
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from affected.planner import Planner
from affected.repository import Repository


SHARED_PERFORMANCE_CHECKS = {
    "performance-input-accessories",
    "performance-button", "performance", "performance-form", "performance-transfer", "performance-listview", "performance-dropdownbutton",
    "performance-buttonspinner", "performance-card", "performance-empty", "performance-imagepreviewer", "performance-lineedit", "performance-dialog", "performance-menu",
    "performance-autocomplete", "performance-mentions", "performance-collapse", "performance-expander", "performance-carousel", "performance-groupbox", "performance-numericupdown", "performance-message",
    "performance-notification", "performance-control-properties", "performance-icon", "performance-gallery",
    "performance-breadcrumb", "performance-tabcontrol",
}


class RealPolicyContracts(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.root = Path(__file__).resolve().parents[3]
        cls.planner = Planner(Repository(cls.root), json.loads((cls.root / "scripts/verification/test-policy.json").read_text()))

    def test_generic_performance_only_certifies_the_registered_workload(self):
        root = "tools/performances/AtomUI.Performance/"
        suite = root + "Suites/DatePicker/"
        inputs = [suite + "DatePickerScenarios.cs", suite + "DatePickerStateVerification.cs"]
        verifier = "scripts/verification/performance/verify_performance.py"
        for paths in (inputs, inputs[:1], inputs[1:]):
            with self.subTest(paths=paths):
                plan = self.planner.plan(paths, scope="iterate")
                self.assertEqual([], plan["gaps"])
                check, = plan["obligations"]
                self.assertEqual("performance", check["id"])
                self.assertEqual(["python3", verifier], check.get("verifier"))
                self.assertEqual("datepicker", check["measurement"]["suite"])
                self.assertIn(root + "AtomUI.Performance.csproj", plan["builds"])
        profile = check["measurement"]
        self.assertEqual("22e12e74331767fead18e1686ac0d8f8d39a1761", profile["baseline"])
        self.assertEqual((3, 20), (profile["rounds"], profile["count"]))
        source = (self.root / inputs[0]).read_text()
        self.assertEqual(re.findall(r'new PerfScenario\("([^"]+)"', source), profile["scenarios"])
        host = profile["products"][-1]
        self.assertEqual("AtomUI.Performance", host["project"])
        self.assertEqual([], host["inputs"])
        self.assertEqual(["AtomUI.Desktop.Controls", "AtomUI.Desktop.Controls.Themes.AntDesign"], host["references"])
        mixed = self.planner.plan([*inputs, root + "Suites/Form/FormScenarios.cs"], scope="iterate")
        self.assertEqual({"performance", "performance-form"}, {o["id"] for o in mixed["obligations"]})
        self.assertTrue(all(o.get("verifier") for o in mixed["obligations"]))
        for unknown in (root + "Program.cs", root + "Suites/TimePicker/TimePickerStateVerification.cs",
                        suite + "AnotherBenchmark.cs", "tools/performances/AtomUI.GalleryPerformance/NativeMotionProbe.cs"):
            for paths in ([unknown], [unknown, *inputs], [*inputs, unknown]):
                with self.subTest(paths=paths), patch.object(self.planner.repo, "old_text", return_value=""):
                    check, = self.planner.plan(paths, scope="iterate")["obligations"]
                    self.assertEqual("performance", check["id"])
                    self.assertNotIn("verifier", check)
                    self.assertNotIn("measurement", check)

    def test_numeric_measurement_owns_its_suite_and_only_its_gallery_predicate(self):
        host = "tools/performances/AtomUI.GalleryPerformance/Program.cs"
        suite = "tools/performances/AtomUI.Performance/Suites/NumericUpDown/"
        scenarios = suite + "NumericUpDownScenarios.cs"
        states = suite + "NumericUpDownStateVerification.cs"
        verifier = "scripts/verification/performance/verify_numericupdown.py"
        original = ('                "AtomUIGallery.ShowCases.NumberUpDown.NumberUpDownShowCase",\n'
                    '                "Views/NumberUpDownShowCase.axaml",\n'
                    '                stats => stats.ButtonSpinnerCount >= 30 && stats.AddOnDecoratedBoxCount >= 30),\n'
                    '                stats => stats.VisualCount > 0),\n')
        ready = original.replace("stats.ButtonSpinnerCount >= 30 && stats.AddOnDecoratedBoxCount >= 30",
                                 "stats.ButtonSpinnerCount >= 5 && stats.AddOnDecoratedBoxCount >= stats.ButtonSpinnerCount")
        self.assertNotEqual(original, ready)
        for paths in ([scenarios], [states], [verifier], [host], [states, host]):
            with self.subTest(paths=paths), patch.object(self.planner.repo, "old_text", return_value=original), \
                    patch.dict(self.planner.repo._texts, {host: ready}):
                plan = self.planner.plan(paths, scope="iterate")
                self.assertEqual([], plan["gaps"])
                check, = plan["obligations"]
                self.assertEqual("performance-numericupdown", check["id"])
                self.assertEqual(["python3", verifier], check["verifier"])
                self.assertEqual("numberupdown", check["measurement"]["gallery"]["showcase"])
                self.assertIn("tools/performances/AtomUI.GalleryPerformance/AtomUI.GalleryPerformance.csproj", plan["builds"])
        profile = check["measurement"]
        self.assertEqual((3, 15), (profile["rounds"], profile["count"]))
        self.assertEqual("3d80c786079707f305c49cf5696ed34e088e7bb5", profile["baseline"])
        self.assertEqual(re.findall(r'new PerfScenario\("([^"]+)"', (self.root / scenarios).read_text()),
                         profile["scenarios"])
        self.assertEqual(["Input/AbstractNumericUpDown.cs"], profile["products"][0]["inputs"])
        self.assertEqual(["NumericUpDown"], profile["products"][1]["inputs"])
        self.assertEqual({"IsAllowClear": "IsClearButtonEnabled"}, profile["products"][1]["booleanRenames"])
        # A focused rerun after a fast-forward sees the committed host in both HEAD and the worktree.
        for parent, expected in ((original, "performance-numericupdown"),
                                 (original + "// shared edit", "performance-gallery"), ("", "performance-gallery")):
            def version(path, base):
                return parent if base == "HEAD^1" else ready

            with self.subTest(parent=parent[-18:]), patch.object(self.planner.repo, "old_text", side_effect=version), \
                    patch.dict(self.planner.repo._texts, {host: ready}):
                post_merge, = self.planner.plan([host], scope="iterate")["obligations"]
                self.assertEqual(expected, post_merge["id"])
                comparison, = self.planner.plan([host], scope="change")["obligations"]
                self.assertEqual("performance-gallery", comparison["id"])
                self.assertEqual("gallery", comparison["measurement"]["suite"])
        for outside in (ready + "\n// shared change", ready.replace("stats.VisualCount > 0", "stats.VisualCount > 1"),
                        ready.replace("stats.ButtonSpinnerCount >= 5", "true"), "", original):
            with self.subTest(outside=outside[-20:]), patch.object(self.planner.repo, "old_text", return_value=original), \
                    patch.dict(self.planner.repo._texts, {host: outside}):
                plan = self.planner.plan([host, states], scope="iterate")
                checks = {o["id"]: o for o in plan["obligations"]}
                self.assertEqual({"performance-numericupdown", "performance-gallery"}, set(checks))
                self.assertEqual("gallery", checks["performance-gallery"]["measurement"]["suite"])

    def test_autocomplete_pairs_both_popups_and_keeps_other_suites_independent(self):
        root = "tools/performances/AtomUI.Performance/"
        suite = root + "Suites/AutoComplete/"
        scenarios = suite + "AutoCompleteScenarios.cs"
        states = suite + "AutoCompleteStateVerification.cs"
        verifier = "scripts/verification/performance/verify_autocomplete.py"
        for path in (scenarios, states, verifier):
            with self.subTest(path=path):
                plan = self.planner.plan([path], scope="iterate")
                self.assertEqual([], plan["gaps"])
                check, = plan["obligations"]
                self.assertEqual("performance-autocomplete", check["id"])
                self.assertEqual(["python3", verifier], check["verifier"])
                self.assertIn(root + "AtomUI.Performance.csproj", plan["builds"])
        profile = check["measurement"]
        self.assertEqual("compare-workload", profile["mode"])
        self.assertEqual("c5f9ed08ab05818267d242ae172802e8a2281e3b", profile["baseline"])
        self.assertEqual([{"project": "AtomUI.Desktop.Controls", "inputs": ["AutoComplete"],
                           "booleanRenames": {"IsAllowClear": "IsClearButtonEnabled"}}], profile["products"])
        self.assertEqual(("autocomplete", 3, 3), (profile["suite"], profile["rounds"], profile["count"]))
        self.assertEqual({"--verify-autocomplete-states": "AutoComplete state verification failures: 0"},
                         profile["stateChecks"])
        names = re.findall(r'new PerfScenario\("([^"]+)"', (self.root / scenarios).read_text())
        self.assertEqual(names, profile["scenarios"])
        self.assertEqual(8, len(names))
        self.assertIn("AutoComplete.PopupMaterialized", names)
        self.assertIn("AutoComplete.SearchEdit.PopupMaterialized", names)
        for other, expected in ((suite + "Other.cs", "performance"),
                                (root + "Suites/Mentions/MentionsScenarios.cs", "performance-mentions")):
            mixed = self.planner.plan([states, other], scope="iterate")
            checks = {item["id"]: item for item in mixed["obligations"]}
            self.assertEqual({"performance-autocomplete", expected}, set(checks))
            self.assertEqual(expected != "performance", "verifier" in checks[expected])

    def test_mentions_comparison_includes_the_popup_and_requires_the_state_check(self):
        suite = "tools/performances/AtomUI.Performance/Suites/Mentions/"
        scenarios = suite + "MentionsScenarios.cs"
        states = suite + "MentionsStateVerification.cs"
        verifier = "scripts/verification/performance/verify_mentions.py"
        for path in (scenarios, states, verifier):
            with self.subTest(path=path):
                plan = self.planner.plan([path], scope="iterate")
                self.assertEqual([], plan["gaps"])
                check, = plan["obligations"]
                self.assertEqual("performance-mentions", check["id"])
                self.assertEqual(["python3", verifier], check["verifier"])
        profile = check["measurement"]
        self.assertEqual("fa517fbff09d085025635bda2ece1c6f8160bb99", profile["baseline"])
        self.assertEqual([{"project": "AtomUI.Desktop.Controls", "inputs": ["Mentions"],
                           "booleanRenames": {"IsAllowClear": "IsClearButtonEnabled"}}], profile["products"])
        self.assertEqual(("mentions", 3, 3), (profile["suite"], profile["rounds"], profile["count"]))
        self.assertEqual({"--verify-mentions-states": "Mentions state verification failures: 0"},
                         profile["stateChecks"])
        names = re.findall(r'new PerfScenario\("([^"]+)"', (self.root / scenarios).read_text())
        self.assertEqual(8, len(names))
        self.assertIn("Mentions.PopupMaterialized", names)
        self.assertEqual(names, profile["scenarios"])

    def test_mentions_covers_only_the_registered_window_factory_change(self):
        root = "tools/performances/AtomUI.Performance/"
        suite = root + "Suites/Mentions/"
        scenarios = suite + "MentionsScenarios.cs"
        host = [root + "Core/PerfModels.cs", root + "Core/PerfRunner.cs"]
        paths = [scenarios, suite + "MentionsStateVerification.cs", *host]
        check, = self.planner.plan([scenarios], scope="iterate")["obligations"]
        profile = check["measurement"]
        self.assertEqual("e6a7e7abd2376e6dd8755c796ef9e2e9ae5cbce2", profile["sharedHost"]["revision"])
        repo = self.planner.repo
        before = {path: "original " + path for path in host}
        after = {path: "window factory " + path for path in host}

        def historical(path, ref):
            if ref in ("HEAD", profile["sharedHost"]["revision"]):
                return after.get(path, "")
            return before.get(path, "") if ref == profile["baseline"] else ""

        def unregistered(inputs, **kwargs):
            plan = self.planner.plan(inputs, **(kwargs or {"scope": "iterate"}))
            checks = {c["id"]: c for c in plan["obligations"]}
            self.assertNotIn("verifier", checks["performance"])
            self.assertNotIn("measurement", checks["performance"])
            if scenarios in inputs:
                self.assertEqual(check, checks["performance-mentions"])

        with patch.dict(repo._texts, after), patch.object(repo, "old_text", side_effect=historical):
            self.assertEqual([check], self.planner.plan(paths, scope="iterate")["obligations"])
            self.assertEqual([check], self.planner.plan(paths, base=profile["baseline"])["obligations"])
            unregistered(paths, base="other")
            unregistered(host)
            unregistered([scenarios, host[1]])
            unregistered([*paths, root + "Program.cs"])
            unregistered([*paths, suite + "Extra.cs"])
            for path in host:
                with self.subTest(changed=path), patch.dict(repo._texts, {path: after[path] + "// shared change"}):
                    unregistered(paths)
            with patch.object(repo, "old_text", return_value=""):
                unregistered(paths)

    def test_menu_comparison_covers_only_its_registered_scenarios(self):
        root = "tools/performances/AtomUI.Performance/"
        suite = root + "Suites/Menu/"
        inputs = [suite + "MenuScenarios.cs", suite + "MenuStateVerification.cs"]
        verifier = "scripts/verification/performance/verify_menu.py"
        for path in [*inputs, verifier]:
            with self.subTest(path=path):
                plan = self.planner.plan([path], scope="iterate")
                self.assertEqual([], plan["gaps"])
                check, = plan["obligations"]
                self.assertEqual("performance-menu", check["id"])
                self.assertEqual(["python3", verifier], check.get("verifier"))
        profile = self.planner.plan(inputs, scope="iterate")["obligations"][0]["measurement"]
        self.assertEqual(("menu", 3, 60), (profile["suite"], profile["rounds"], profile["count"]))
        self.assertEqual("98803871a69f5e795f78aef0c437e13fb6bae0e8", profile["baseline"])
        self.assertEqual([{"project": "AtomUI.Desktop.Controls",
                           "inputs": ["Menu", "Flyouts/MenuFlyout.cs", "Flyouts/MenuFlyoutPresenter.cs"]}],
                         profile["products"])
        source = (self.root / inputs[0]).read_text()
        self.assertEqual(re.findall(r'new PerfScenario\("([^"]+)"', source), profile["scenarios"])
        mixed = self.planner.plan([*inputs, root + "Program.cs"], scope="iterate")
        checks = {check["id"]: check for check in mixed["obligations"]}
        self.assertEqual({"performance", "performance-menu"}, set(checks))
        self.assertNotIn("verifier", checks["performance"])

    def test_dialog_and_message_box_share_a_scoped_comparison(self):
        root = "tools/performances/AtomUI.Performance/"
        paths = [f"{root}Suites/{family}/{family}{part}.cs" for family in ("Dialog", "MessageBox")
                 for part in ("Scenarios", "StateVerification")]
        verifier = "scripts/verification/performance/verify_dialog.py"
        directories = self.planner.repo.focus_paths([root + "Suites/Dialog", root + "Suites/MessageBox"])
        self.assertIn(root + "Suites/Dialog/Regression.md", directories)
        for inputs in (directories, paths, *([path] for path in paths), [verifier]):
            with self.subTest(inputs=inputs):
                plan = self.planner.plan(inputs, scope="iterate")
                self.assertEqual([], plan["gaps"])
                check, = plan["obligations"]
                self.assertEqual("performance-dialog", check["id"])
                self.assertEqual(["python3", verifier], check.get("verifier"))
                self.assertIn(root + "AtomUI.Performance.csproj", plan["builds"])
        profile = check["measurement"]
        self.assertEqual("3d80c786079707f305c49cf5696ed34e088e7bb5", profile["baseline"])
        self.assertEqual(("dialog", 3, 6), (profile["suite"], profile["rounds"], profile["count"]))
        self.assertEqual(["Dialog", "MessageBox"], profile["products"][0]["inputs"])
        self.assertEqual("ATOMUI_MESSAGEBOX_STYLE_BASELINE", profile["products"][-1]["baselineDefine"])
        source = [(self.root / path).read_text() for path in (paths[0], paths[2])]
        self.assertIn(".. CreateMessageBoxScenarios()", source[0])
        self.assertEqual(re.findall(r'new PerfScenario\("([^"]+)"', "".join(source)), profile["scenarios"])
        sizes = profile["visualNodesPerRoot"]
        self.assertEqual(set(profile["scenarios"]), set(sizes))
        button_groups = {"DialogButtonBox.OkCancel": 29, "DialogButtonBox.AllStandard": 119,
                         "DialogButtonBox.Custom": 39}
        for name, pair in sizes.items():
            if name in button_groups:
                baseline = button_groups[name]
                self.assertEqual({"baseline": baseline, "candidate": baseline - 3}, pair)
            else:
                self.assertTrue(name.startswith("MessageBox."))
                size = 12 if ".OpenWindow." in name else 1
                self.assertEqual({"baseline": size + 1, "candidate": size}, pair)
        combined = self.planner.plan([*paths, root + "Suites/DatePicker/DatePickerScenarios.cs"], scope="iterate")
        self.assertEqual({"performance", "performance-dialog"}, {o["id"] for o in combined["obligations"]})
        self.assertTrue(all(o.get("verifier") for o in combined["obligations"]))
        for path in (root + "Program.cs", root + "Suites/Dialog/Unregistered.cs",
                     root + "Suites/MessageBox/Unregistered.cs"):
            mixed = self.planner.plan([*paths, path], scope="iterate")
            checks = {check["id"]: check for check in mixed["obligations"]}
            self.assertEqual({"performance", "performance-dialog"}, set(checks))
            self.assertNotIn("verifier", checks["performance"])
            self.assertTrue(checks["performance-dialog"]["verifier"])

    def test_button_checks_cover_the_registered_button_workloads_only(self):
        suite = "tools/performances/AtomUI.Performance/Suites/Button/"
        scenarios = suite + "ButtonScenarios.cs"
        paths = [scenarios, suite + "ButtonStateVerification.cs"]
        plan = self.planner.plan(paths + [suite + "Other.cs"], scope="iterate")
        checks = {check["id"]: check for check in plan["obligations"]}
        self.assertEqual({"performance-button", "performance"}, set(checks))
        self.assertNotIn("verifier", checks["performance"])
        profile = checks["performance-button"]["measurement"]
        source = (self.root / scenarios).read_text()
        self.assertEqual(re.findall(r'new PerfScenario\("([^"]+)"', source), profile["scenarios"])
        self.assertEqual(set(profile["scenarios"]), set(profile["visualNodesPerRoot"]))
        self.assertEqual({"--verify-button-states": "Button state verification passed."}, profile["stateChecks"])

    def test_dropdownbutton_compares_the_migrated_host_without_certifying_unknown_inputs(self):
        suite = "tools/performances/AtomUI.Performance/Suites/DropdownButton/"
        scenarios = suite + "DropdownButtonScenarios.cs"
        verifier = "scripts/verification/performance/verify_dropdownbutton.py"
        for path in [scenarios, suite + "DropdownButtonStateVerification.cs", verifier]:
            with self.subTest(path=path):
                check, = self.planner.plan([path], scope="iterate")["obligations"]
                self.assertEqual("performance-dropdownbutton", check["id"])
                self.assertEqual(["python3", verifier], check["verifier"])
        profile = check["measurement"]
        self.assertEqual("883785c8bc465856ccdb81e1c3c002051db56b77", profile["baseline"])
        self.assertEqual(("dropdownbutton", 3, 60), (profile["suite"], profile["rounds"], profile["count"]))
        self.assertEqual({"--verify-dropdownbutton-states": "DropdownButton state verification passed."},
                         profile["stateChecks"])
        names = re.findall(r'new PerfScenario\("([^"]+)"', (self.root / scenarios).read_text())
        self.assertEqual(names, profile["scenarios"])
        self.assertEqual(7, len(names))
        self.assertEqual(set(names), set(profile["visualNodesPerRoot"]))
        self.assertEqual("ATOMUI_DROPDOWNBUTTON_BASELINE", profile["products"][-1]["baselineDefine"])
        mixed = self.planner.plan([scenarios, suite + "Other.cs"], scope="iterate")
        checks = {o["id"]: o for o in mixed["obligations"]}
        self.assertEqual({"performance-dropdownbutton", "performance"}, set(checks))
        self.assertNotIn("verifier", checks["performance"])

    def test_collapse_comparison_matches_the_two_style_contracts(self):
        root = "tools/performances/AtomUI.Performance/Suites/Collapse/"
        scenarios = root + "CollapseScenarios.cs"
        verifier = "scripts/verification/performance/verify_collapse.py"
        for path in (scenarios, root + "CollapseStateVerification.cs", verifier):
            with self.subTest(path=path):
                plan = self.planner.plan([path], scope="iterate")
                self.assertEqual([], plan["gaps"])
                check, = plan["obligations"]
                self.assertEqual("performance-collapse", check["id"])
                self.assertEqual(["python3", verifier], check.get("verifier"))
        profile = check["measurement"]
        self.assertEqual("c5f9ed08ab05818267d242ae172802e8a2281e3b", profile["baseline"])
        self.assertEqual("ATOMUI_COLLAPSE_STYLE_BASELINE", profile["products"][-1]["baselineDefine"])
        self.assertEqual(re.findall(r'new PerfScenario\("([^"]+)"', (self.root / scenarios).read_text()),
                         profile["scenarios"])
        self.assertEqual(set(profile["scenarios"]), set(profile["visualNodesPerRoot"]))

    def test_expander_comparison_matches_the_two_style_contracts(self):
        root = "tools/performances/AtomUI.Performance/Suites/Expander/"
        scenarios = root + "ExpanderScenarios.cs"
        verifier = "scripts/verification/performance/verify_expander.py"
        for path in (scenarios, root + "ExpanderStateVerification.cs", verifier):
            with self.subTest(path=path):
                plan = self.planner.plan([path], scope="iterate")
                self.assertEqual([], plan["gaps"])
                check, = plan["obligations"]
                self.assertEqual("performance-expander", check["id"])
                self.assertEqual(["python3", verifier], check.get("verifier"))
        profile = check["measurement"]
        self.assertEqual("883785c8bc465856ccdb81e1c3c002051db56b77", profile["baseline"])
        self.assertEqual("ATOMUI_EXPANDER_STYLE_BASELINE", profile["products"][-1]["baselineDefine"])
        # The shared host needs the matching API of every suite compiled into the historical executable.
        properties, = [rule for rule in self.planner.policy["obligations"]
                       if rule["id"] == "performance-control-properties"]
        host, = [item for item in properties["measurement"]["products"] if item["project"] == "AtomUI.Performance"]
        self.assertCountEqual(["ATOMUI_DROPDOWNBUTTON_BASELINE", "ATOMUI_EXPANDER_STYLE_BASELINE",
                               "ATOMUI_DATEPICKER_RANGE_BASELINE"], host["baselineDefine"].split(";"))
        self.assertEqual(re.findall(r'new PerfScenario\("([^"]+)"', (self.root / scenarios).read_text()),
                         profile["scenarios"])
        self.assertEqual({"baseline": 18, "candidate": 17}, profile["visualNodesPerRoot"]["Expander.Expanded.Basic"])

    def test_groupbox_comparison_pins_the_seven_workloads_and_both_visual_trees(self):
        root = "tools/performances/AtomUI.Performance/"
        suite = root + "Suites/GroupBox/"
        scenarios = suite + "GroupBoxScenarios.cs"
        states = suite + "GroupBoxStateVerification.cs"
        verifier = "scripts/verification/performance/verify_groupbox.py"
        for path in (scenarios, states, verifier):
            with self.subTest(path=path):
                plan = self.planner.plan([path], scope="iterate")
                self.assertFalse(plan["gaps"])
                check, = plan["obligations"]
                self.assertEqual("performance-groupbox", check["id"])
                self.assertEqual(["python3", verifier], check["verifier"])
                self.assertIn(root + "AtomUI.Performance.csproj", plan["builds"])
        profile = check["measurement"]
        self.assertEqual("compare-workload", profile["mode"])
        self.assertIn("Release", profile["configurations"])
        self.assertEqual("5fa13302430b1a4cb94721b402921b4e31425eb8", profile["baseline"])
        self.assertEqual([{"project": "AtomUI.Desktop.Controls", "inputs": ["GroupBox"]}], profile["products"])
        self.assertEqual(("groupbox", 3, 60), (profile["suite"], profile["rounds"], profile["count"]))
        self.assertEqual({"--verify-groupbox-states": "GroupBox state verification passed."}, profile["stateChecks"])
        names = re.findall(r'new PerfScenario\("([^"]+)"', (self.root / scenarios).read_text())
        self.assertEqual(names, profile["scenarios"])
        self.assertEqual(7, len(names))
        self.assertEqual(set(names), set(profile["visualNodesPerRoot"]))
        for name in names:
            before, after = {"GroupBox.WithIcon": (12, 10), "GroupBox.GalleryShape": (103, 85)}.get(name, (11, 9))
            self.assertEqual({"baseline": before, "candidate": after}, profile["visualNodesPerRoot"][name])
        mixed = self.planner.plan([states, suite + "Other.cs"], scope="iterate")
        checks = {o["id"]: o for o in mixed["obligations"]}
        self.assertEqual({"performance-groupbox", "performance"}, set(checks))
        self.assertNotIn("verifier", checks["performance"])

    def test_groupbox_only_owns_its_entry_in_the_shared_performance_index(self):
        path = "tools/performances/README.md"
        states = "tools/performances/AtomUI.Performance/Suites/GroupBox/GroupBoxStateVerification.cs"
        before = "- `Suites/GroupBox/`: old\n- `Suites/Icon/`: unchanged\n"
        after = before.replace("old", "new")

        def checks(current, original=before, base="HEAD", scope="iterate", inputs=(path, states)):
            def version(file, ref):
                return before if ref == "HEAD^1" else original

            with patch.object(self.planner.repo, "old_text", side_effect=version), \
                    patch.dict(self.planner.repo._texts, {path: current}):
                plan = self.planner.plan(inputs, scope=scope, base=base)
                return {o["id"]: o for o in plan["obligations"]}

        for selected in (checks(after), checks(after, inputs=[path]), checks(after, original=after),
                         checks(after, base="other", scope="change")):
            self.assertEqual({"performance-groupbox"}, set(selected))
            self.assertIn("verifier", selected["performance-groupbox"])
        for selected in (checks(after + "extra\n"), checks(after.replace("unchanged", "changed")),
                         checks(before.replace("unchanged", "changed")), checks(after, original=""),
                         checks(after.replace("GroupBox", "Other")), checks(after + after), checks(""),
                         checks(after, original=after, base="other", scope="change")):
            self.assertEqual({"performance-groupbox", "performance"}, set(selected))
            self.assertNotIn("verifier", selected["performance"])

    def test_message_comparison_keeps_unregistered_workloads_separate(self):
        suite = "tools/performances/AtomUI.Performance/Suites/Message/"
        inputs = [suite + "MessageScenarios.cs", suite + "MessageStateVerification.cs"]
        verifier = "scripts/verification/performance/verify_message.py"
        for path in [*inputs, verifier]:
            with self.subTest(path=path):
                check, = self.planner.plan([path], scope="iterate")["obligations"]
                self.assertEqual("performance-message", check["id"])
                self.assertEqual(["python3", verifier], check["verifier"])
        scenarios = re.findall(r'new PerfScenario\("([^"]+)"', (self.root / inputs[0]).read_text())
        self.assertEqual(scenarios, check["measurement"]["scenarios"])
        mixed = self.planner.plan([*inputs, suite + "Other.cs"], scope="iterate")
        checks = {item["id"]: item for item in mixed["obligations"]}
        self.assertEqual({"performance-message", "performance"}, set(checks))
        self.assertNotIn("verifier", checks["performance"])

    def test_notification_comparison_owns_both_hosts_without_swallowing_other_suites(self):
        root = "tools/performances/AtomUI.Performance/"
        suite = root + "Suites/Notification/"
        gallery = "tools/performances/AtomUI.GalleryPerformance/"
        verifier = "scripts/verification/performance/verify_notification.py"
        inputs = [suite + "NotificationScenarios.cs", suite + "NotificationStateVerification.cs",
                  gallery + "FeedbackStackPerformanceProbe.cs", verifier]
        for paths in [inputs, *([path] for path in inputs)]:
            with self.subTest(paths=paths):
                plan = self.planner.plan(paths, scope="iterate")
                self.assertEqual([], plan["gaps"])
                check, = plan["obligations"]
                self.assertEqual("performance-notification", check["id"])
                self.assertEqual(["python3", verifier], check["verifier"])
                self.assertIn(root + "AtomUI.Performance.csproj", plan["builds"])
                self.assertIn(gallery + "AtomUI.GalleryPerformance.csproj", plan["builds"])
        profile = check["measurement"]
        self.assertEqual("3d80c786079707f305c49cf5696ed34e088e7bb5", profile["baseline"])
        self.assertEqual(("notification", 3, 20), (profile["suite"], profile["rounds"], profile["count"]))
        single = re.findall(r'new PerfScenario\("([^"]+)"', (self.root / inputs[0]).read_text())
        self.assertEqual(10, len(single))
        stack = [f"{control}.Stack.{operation}" for control in ("Message", "Notification")
                 for operation in ("Show24", "Toggle20", "Destroy24")]
        self.assertEqual(single + stack, profile["scenarios"])
        for extra in (root + "Program.cs", gallery + "Other.cs", suite + "Other.cs"):
            with self.subTest(extra=extra), patch.object(self.planner.repo, "old_text", return_value=""):
                mixed = self.planner.plan([*inputs, extra], scope="iterate")
                checks = {item["id"]: item for item in mixed["obligations"]}
                self.assertEqual({"performance", "performance-notification"}, set(checks))
                self.assertNotIn("verifier", checks["performance"])
        mixed = self.planner.plan([*inputs, gallery + "Program.cs"], scope="iterate")
        self.assertEqual({"notification", "gallery"}, {o["measurement"]["suite"] for o in mixed["obligations"]})
        mixed = self.planner.plan([*inputs, root + "Suites/DatePicker/DatePickerScenarios.cs"], scope="iterate")
        self.assertEqual({"notification", "datepicker"}, {o["measurement"]["suite"] for o in mixed["obligations"]})

    def test_boolean_migration_measures_all_eight_suites_and_keeps_other_checks(self):
        host = "tools/performances/AtomUI.Performance/"
        calendar = host + "Suites/Calendar/CalendarScenarios.cs"
        browser = "controlgallery/AtomUIGallery.Browser/BrowserGalleryView.cs"
        plan = self.planner.plan([calendar, browser], scope="iterate")
        self.assertEqual([], plan["gaps"])
        checks = {o["id"]: o for o in plan["obligations"]}
        self.assertEqual({"performance-control-properties", "platform-browser-menu"}, set(checks))
        self.assertTrue(all(o.get("verifier") for o in checks.values()))
        profile = checks["performance-control-properties"]["measurement"]
        self.assertEqual(("compare-workload", 3, 3), (profile["mode"], profile["rounds"], profile["count"]))
        inputs = [p for p in profile["coverage"] if p.startswith(host)]
        for path in inputs:
            selected = self.planner.plan([path], scope="iterate")["obligations"]
            self.assertEqual(["performance-control-properties"], [o["id"] for o in selected])
        self.assertEqual({"Badge", "Calendar", "ComboBox", "DataGrid", "Flyouts", "InfoFlyout",
                          "PopupConfirm", "TextBlock"}, {Path(p).parent.name for p in inputs})
        self.assertEqual(64, len(set(profile["scenarios"])))
        mixed = self.planner.plan([calendar, browser, host + "Program.cs",
                                   "controlgallery/AtomUIGallery.Browser/Program.cs"], scope="iterate")
        self.assertEqual(set(checks) | {"platform-interaction", "performance"},
                         {o["id"] for o in mixed["obligations"]})

    def test_generic_tool_workloads_are_independent_and_do_not_cover_unknown_paths(self):
        icon = "tools/performances/AtomUI.Performance/Suites/Icon/IconVerifications.cs"
        gallery = "tools/performances/AtomUI.GalleryPerformance/Program.cs"
        verifier = "scripts/verification/performance/verify_performance.py"
        gallery_project = gallery.replace("Program.cs", "AtomUI.GalleryPerformance.csproj")
        registered = {"performance-icon", "performance-gallery"}
        for paths, ids in (([icon], {"performance-icon"}),
                           ([icon.replace("Verifications", "Scenarios")], {"performance-icon"}),
                           ([gallery], {"performance-gallery"}),
                           ([gallery_project], {"performance-gallery"}), ([icon, gallery], registered),
                           ([verifier], registered | {"performance"})):
            with self.subTest(paths=paths):
                plan = self.planner.plan(paths, scope="iterate")
                self.assertFalse(plan["gaps"])
                self.assertEqual(ids, {check["id"] for check in plan["obligations"]})
                for check in plan["obligations"]:
                    profile = check["measurement"]
                    self.assertEqual("compare-workload", profile["mode"])
                    if check["id"] == "performance":
                        self.assertEqual("datepicker", profile["suite"])
                        continue
                    self.assertEqual(["python3", verifier, profile["suite"]], check["verifier"])
                    baseline = ("98803871a69f5e795f78aef0c437e13fb6bae0e8" if profile["suite"] == "gallery"
                                else "3d80c786079707f305c49cf5696ed34e088e7bb5")
                    self.assertEqual(baseline, profile["baseline"])
                    self.assertEqual(3, profile["rounds"])
                    self.assertIn(self.planner.repo.owner(profile["coverage"][0]), plan["builds"])
                    if check["id"] == "performance-icon":
                        source = (self.root / icon).with_name("IconScenarios.cs").read_text()
                        self.assertEqual(re.findall(r'new PerfScenario\("([^"]+)"', source), profile["scenarios"])
                        self.assertEqual({"--verify-icon-hidden-slots", "--verify-icon-provider-cache"},
                                         set(profile["stateChecks"]))
                    else:
                        self.assertEqual("AtomUI.GalleryPerformance", profile["benchmark"])
                        self.assertEqual(("radiobutton", 5, 30), (profile["showcase"], profile["warmup"], profile["count"]))
        unknown = "tools/performances/AtomUI.GalleryPerformance/Other.cs"
        plan = self.planner.plan([icon, gallery, unknown], scope="iterate")
        checks = {check["id"]: check for check in plan["obligations"]}
        self.assertEqual(registered | {"performance"}, set(checks))
        self.assertNotIn("verifier", checks["performance"])

    def test_form_measurement_does_not_cover_other_performance_inputs(self):
        form = "tools/performances/AtomUI.Performance/Suites/Form/FormStateVerification.cs"
        select = "tools/performances/AtomUI.Performance/Suites/Select/SelectStateVerification.cs"
        for paths, expected in (([form], {"performance-form"}), ([select], {"performance"}),
                                ([form, select], {"performance", "performance-form"})):
            plan = self.planner.plan(paths, scope="iterate")
            self.assertEqual(expected, {o["id"] for o in plan["obligations"]})
            self.assertEqual([], plan["gaps"])

    def test_transfer_performance_is_scoped_to_its_own_measurement(self):
        transfer = "tools/performances/AtomUI.Performance/Suites/Transfer/TransferMoveMeasurement.cs"
        form = "tools/performances/AtomUI.Performance/Suites/Form/FormScenarios.cs"
        host = "tools/performances/AtomUI.Performance/Program.cs"
        for paths, expected in (([transfer], {"performance-transfer"}),
                                (["scripts/verification/performance/verify_transfer.py"], {"performance-transfer"}),
                                ([form, transfer], {"performance-form", "performance-transfer"}),
                                (["scripts/verification/performance/paired.py"], SHARED_PERFORMANCE_CHECKS),
                                ([transfer, host], {"performance", "performance-transfer"})):
            with self.subTest(paths=paths):
                plan = self.planner.plan(paths, scope="iterate")
                self.assertEqual(expected, {o["id"] for o in plan["obligations"]})
                self.assertEqual([], plan["gaps"])

    def test_listview_measurement_is_scoped_to_its_suite_and_shared_verifier(self):
        suite = "tools/performances/AtomUI.Performance/Suites/ListView/ListViewScenarios.cs"
        for paths, expected in (([suite], {"performance-listview"}),
                                (["scripts/verification/performance/verify_listview.py"], {"performance-listview"}),
                                (["scripts/verification/affected/performance.py"], SHARED_PERFORMANCE_CHECKS),
                                ([suite, "tools/performances/AtomUI.Performance/Program.cs"], {"performance-listview", "performance"})):
            with self.subTest(paths=paths):
                plan = self.planner.plan(paths, scope="iterate")
                self.assertEqual(expected, {o["id"] for o in plan["obligations"]})
                self.assertEqual([], plan["gaps"])

    def test_suite_evidence_only_covers_the_registered_input_files(self):
        root = "tools/performances/AtomUI.Performance/"
        for folder, suite in (("Empty", "empty"), ("Input", "lineedit"), ("ImagePreviewer", "imagepreviewer")):
            prefix = root + f"Suites/{folder}/"
            scenarios = prefix + folder + "Scenarios.cs"
            states = prefix + folder + "StateVerification.cs"
            verifier = f"scripts/verification/performance/verify_{suite}.py"
            check_id = "performance-" + suite
            for paths, expected in (
                ([scenarios], {check_id}),
                ([states], {check_id}),
                ([verifier], {check_id}),
                ([states, root + "Suites/Form/FormScenarios.cs"], {check_id, "performance-form"}),
                ([states, root + "Program.cs"], {check_id, "performance"}),
                ([scenarios, root + "Suites/Select/SelectStateVerification.cs"], {check_id, "performance"}),
                ([prefix + "Other.cs"], {"performance"}),
            ):
                with self.subTest(paths=paths):
                    plan = self.planner.plan(paths, scope="iterate")
                    self.assertEqual(expected, {o["id"] for o in plan["obligations"]})
                    self.assertEqual([], plan["gaps"])

            check, = self.planner.plan([scenarios, states], scope="iterate")["obligations"]
            self.assertEqual(["python3", verifier], check.get("verifier"))
            profile = check["measurement"]
            source = (self.root / scenarios).read_text()
            self.assertEqual(re.findall(r'new PerfScenario\("([^"]+)"', source),
                             profile.get("scenarioOrder", profile["scenarios"]))
            if suite == "imagepreviewer":
                self.assertEqual(suite, profile["suite"])
                self.assertEqual("5fa13302430b1a4cb94721b402921b4e31425eb8", profile["baseline"])
                self.assertEqual([{"project": "AtomUI.Desktop.Controls", "inputs": ["ImagePreviewer"]}],
                                 profile["products"])
                self.assertEqual((5, 20, 6), (profile["rounds"], profile["count"], len(profile["scenarios"])))
                self.assertEqual({"--verify-imagepreviewer-states": "ImagePreviewer state verification passed."},
                                 profile["stateChecks"])

    def test_all_current_production_roots_and_test_projects_have_selection_owners(self):
        self.assertEqual([], self.planner.audit()["errors"])

    def test_full_regression_script_selects_verification_tooling_without_policy_gaps(self):
        changed = "scripts/run-full-regression.sh"
        plan = self.planner.plan([changed])
        self.assertEqual([], plan["gaps"])
        self.assertTrue(plan["tooling"])
        self.assertNotIn(changed, plan["ignored"])

    def test_source_reading_consumers_are_selected_across_project_boundaries(self):
        cases = [
            ("tests/fixtures/LanguagePackEndToEnd/Module/Localization/Welcome/en-US.xlf", "LanguagePackEndToEndTests"),
            ("tests/AtomUI.Core.Tests/Localization/Generated/en-US.xlf", "ApplicationLocalizationStartupTests"),
            ("controlgallery/Versions.props", "GalleryVersionInfoTests"),
            (".github/workflows/release-nuget-packages.yml", "NuGetPackagingTests"),
            ("controlgallery/AtomUIGallery.Desktop/Program.cs", "AtomUIGalleryModuleTests"),
        ]
        for changed, expected in cases:
            with self.subTest(changed=changed):
                plan = self.planner.plan([changed])
                names = {c.rsplit(".", 1)[-1] for job in plan["tests"] for c in job["classes"]}
                self.assertIn(expected, names)

    def test_library_verification_leaves_out_every_project_that_depends_on_the_gallery(self):
        full = self.planner.plan([], scope="full")
        catalog = self.planner.plan(["src/AtomUI.Controls/Localization/Common/en-US.xlf"])
        self.assertIn("tests/AtomUIGallery.Tests/AtomUIGallery.Tests.csproj", {job["project"] for job in full["tests"]})
        for plan in (full, catalog):
            library = self.planner.without_gallery(plan)
            projects = {job["project"] for job in library["tests"]} | set(library["builds"])
            self.assertIn("tests/AtomUI.OfficialPackages.Tests/AtomUI.OfficialPackages.Tests.csproj", projects)
            for project in projects:
                self.assertFalse([d for d in self.planner.dependencies[project] if "allery" in d], project)

    def test_localization_integration_acceptance_is_selected_by_contract_boundary(self):
        cases = [
            (
                "src/AtomUI.Localization/Services/LanguageManager.cs",
                set(),
            ),
            (
                "src/LanguagePacks/pt-BR/AtomUI.Controls.I18n.PtBR/Localization/Common/pt-BR.xlf",
                {"OfficialPtBrLanguagePackTests"},
            ),
            (
                "src/AtomUI.Controls/Localization/Common/en-US.xlf",
                {"OfficialPtBrLanguagePackTests"},
            ),
            (
                "src/AtomUI.LanguagePack.Template/content/AtomUI.LanguagePack/AtomUI.LanguagePack.csproj",
                {"LanguageTemplateExportAcceptanceTests"},
            ),
            (
                "tests/fixtures/LanguagePackEndToEnd/Module/Localization/Welcome/en-US.xlf",
                {
                    "LanguagePackEndToEndTests",
                    "LanguageTemplateExportAcceptanceTests",
                },
            ),
            (
                "build/OutputPaths.props",
                {
                    "LanguagePackEndToEndTests",
                    "LanguageTemplateExportAcceptanceTests",
                    "OfficialPtBrLanguagePackTests",
                },
            ),
        ]
        integration_project = (
            "tests/AtomUI.Localization.IntegrationTests/"
            "AtomUI.Localization.IntegrationTests.csproj"
        )
        for changed, expected in cases:
            with self.subTest(changed=changed):
                plan = self.planner.plan([changed])
                classes = {
                    test_class.rsplit(".", 1)[-1]
                    for job in plan["tests"]
                    if job["project"] == integration_project
                    for test_class in job["classes"]
                }
                self.assertEqual(expected, classes)

    def test_registration_and_shared_generator_inputs_preserve_publish_obligations(self):
        for changed in ["src/AtomUI.Core/Theme/ControlPackageRegistration.cs", "src/AtomUI.Desktop.Controls/AtomUI.Desktop.Controls.csproj", "src/AtomUI.Toolchain/Common/SourceGeneration/GeneratedCodeNamespace.cs"]:
            with self.subTest(changed=changed):
                self.assertIn("native-aot", {o["id"] for o in self.planner.plan([changed])["obligations"]})

    def test_typemap_backend_and_fixture_changes_select_backend_tests_and_publish_checks(self):
        for changed in ["src/AtomUI.Toolchain/Backends/ILLink10/RegistrationAbi.cs",
                        "tests/AtomUI.TypeMap.Linker.Tests/Fixtures/Contracts/FixtureContracts.cs"]:
            with self.subTest(changed=changed):
                plan = self.planner.plan([changed])
                self.assertEqual([], plan["gaps"])
                self.assertIn("tests/AtomUI.TypeMap.Linker.Tests/AtomUI.TypeMap.Linker.Tests.csproj",
                              {job["project"] for job in plan["tests"]})
                self.assertIn("native-aot", {item["id"] for item in plan["obligations"]})

    def test_ordinary_package_consumers_require_package_and_publish_validation(self):
        for changed in ["tests/AtomUI.Registration.Fixtures/PackageConsumers/Host/Host.csproj",
                        "tests/AtomUI.Registration.Fixtures/run_package_consumers.py"]:
            with self.subTest(changed=changed):
                plan = self.planner.plan([changed])
                self.assertEqual([], plan["gaps"])
                self.assertTrue({"native-aot", "package-layout"}.issubset({o["id"] for o in plan["obligations"]}))
                names = {c.rsplit(".", 1)[-1] for job in plan["tests"] for c in job["classes"]}
                self.assertIn("RegistrationSourceConsumerTests", names)

    def test_leaf_control_does_not_expand_to_repository_wide_tests(self):
        plan = self.planner.plan(["src/AtomUI.Desktop.Controls/Badge/CountBadge.cs"])
        projects = {j["project"] for j in plan["tests"]}
        self.assertNotIn("tests/AtomUI.Localization.IntegrationTests/AtomUI.Localization.IntegrationTests.csproj", projects)
        self.assertNotIn("tests/AtomUI.Core.Tests/AtomUI.Core.Tests.csproj", projects)
        self.assertLess(len(projects), plan["inventory"]["projects"])


if __name__ == "__main__":
    unittest.main()
