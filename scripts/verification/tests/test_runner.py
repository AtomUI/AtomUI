"""Exercise real orchestration with a process fixture at the dotnet boundary."""
import copy
import json
import os
import sys
import tempfile
import unittest
from unittest.mock import patch
from pathlib import Path

from test_planner import RepositoryCase
from test_form_performance import form_profile, samples
from test_lineedit_performance import input_samples, lineedit_profile
from test_listview_performance import listview_profile, listview_samples
from test_transfer_performance import transfer_profile, transfer_samples

try:
    from affected.evidence import read_trx, output_fingerprint
    from affected.performance import BENCHMARK, compare_rounds, runtime_hashes
    from affected.runner import run_verification, RunLock, run_specialist_check
except ImportError:
    read_trx = output_fingerprint = run_verification = RunLock = run_specialist_check = None


FAKE_DOTNET = r'''import sys, pathlib, xml.etree.ElementTree as E
root=pathlib.Path.cwd()
mode=(root/"behavior").read_text().strip() if (root/"behavior").exists() else "pass"
args=sys.argv[1:]
if args==["--info"]:
 print("SDK 10.0.300 test boundary");sys.exit(0)
state=root/".artifacts"
state.mkdir(exist_ok=True)
with (state/"calls").open("a") as f: f.write(args[0]+"\n")
if args[0]=="build":
 out=state/"bin"/"Debug"/"net10.0";out.mkdir(parents=True,exist_ok=True)
 (out/"UI.Tests.dll").write_text("fresh assembly")
 if mode=="replace-benchmark": (out/"AtomUI.Performance.dll").write_bytes(b"rebuilt different benchmark")
 if mode=="build-fails": sys.exit(1)
elif args[0]=="test":
 if mode=="test-fails": sys.exit(1)
 output=pathlib.Path(args[args.index("--results-directory")+1]);output.mkdir(parents=True,exist_ok=True)
 settings=E.parse(args[args.index("--settings")+1])
 names=settings.find(".//TestCaseFilter").text.split("|")
 names=[n.split("~",1)[1].rstrip(".") for n in names]
 run=E.Element("TestRun");defs=E.SubElement(run,"TestDefinitions");results=E.SubElement(run,"Results")
 for i,name in enumerate(names):
  unit=E.SubElement(defs,"UnitTest",id=str(i));E.SubElement(unit,"TestMethod",className=name,name="Works")
  E.SubElement(results,"UnitTestResult",testId=str(i),outcome="NotExecuted" if mode=="skipped" else "Passed")
 count=0 if mode=="zero" else len(names)
 summary=E.SubElement(run,"ResultSummary",outcome="Completed")
 E.SubElement(summary,"Counters",total=str(count),executed=str(count),passed=str(count),failed="0",notExecuted="0")
 E.ElementTree(run).write(output/"result.trx")
 if mode=="source-changes": (root/"src/Controls/Button/Button.cs").write_text("class Button { int changedDuringTest; }")
 if mode=="output-changes": (state/"bin/Debug/net10.0/UI.Tests.dll").write_text("untested replacement assembly")
 if mode=="fixture-output": (state/"bin/Debug/net10.0/FixtureModule.dll").write_text("independent integration fixture")
'''


def generic_profile(check_id="performance"):
    policy = json.loads((Path(__file__).resolve().parents[1] / "test-policy.json").read_text())
    return next(rule["measurement"] for rule in policy["obligations"] if rule["id"] == check_id)


class RunnerTests(RepositoryCase):
    def setUp(self):
        super().setUp()
        self.write("fake_dotnet.py", FAKE_DOTNET)
        self.command = [sys.executable, str(self.root / "fake_dotnet.py")]
        self.report_dir = self.root / ".artifacts/verification"

    def run_plan(self, plan=None, reuse=True):
        self.assertIsNotNone(run_verification, "Verification runner has not been implemented")
        planner = self.planner()
        plan = plan or planner.plan(["src/Controls/Button/Button.cs"])
        return run_verification(planner.repo, plan, self.report_dir, dotnet=self.command, reuse=reuse)

    def test_success_uses_fresh_build_and_reuses_only_identical_receipt(self):
        first = self.run_plan()
        self.assertEqual("passed", first["status"])
        self.assertEqual(1, first["test_results"][0]["passed"])
        second = self.run_plan()
        self.assertEqual("reused", second["status"])
        self.assertEqual(["build", "test"], (self.root / ".artifacts/calls").read_text().splitlines())

    def test_changed_source_invalidates_receipt(self):
        self.run_plan()
        self.write("src/Controls/Button/Button.cs", "class Button { int changed; }")
        self.assertEqual("passed", self.run_plan()["status"])
        self.assertEqual(2, (self.root / ".artifacts/calls").read_text().splitlines().count("test"))

    def test_changed_assembly_invalidates_receipt(self):
        self.run_plan()
        self.write(".artifacts/bin/Debug/net10.0/UI.Tests.dll", "old assembly from another build")
        self.assertEqual("passed", self.run_plan()["status"])

    def test_new_runtime_configuration_invalidates_receipt(self):
        self.run_plan()
        self.write(".artifacts/bin/Debug/net10.0/UI.Tests.runtimeconfig.dev.json", '{"runtimeOptions":{"additionalProbingPaths":["different"]}}')
        self.assertEqual("passed", self.run_plan()["status"])

    def test_ci_test_phase_does_not_discharge_specialist_obligations(self):
        self.assertIsNotNone(run_verification)
        planner = self.planner()
        plan = planner.plan(["src/Controls/Button/Button.cs"])
        plan["obligations"] = [{"id": "native-aot", "description": "Real publish required"}]
        report = run_verification(planner.repo, plan, self.report_dir, dotnet=self.command, tests_only=True)
        self.assertEqual("tests-passed", report["status"])
        self.assertEqual(1, len(report["remaining_obligations"]))
        self.assertEqual("pending", self.run_plan(plan)["status"])

    def test_zero_tests_is_failure_despite_successful_process(self):
        self.write("behavior", "zero")
        self.assertEqual("failed", self.run_plan()["status"])

    def test_skipped_results_cannot_be_reported_as_full_coverage(self):
        self.write("behavior", "skipped")
        self.assertEqual("failed", self.run_plan()["status"])

    def test_build_failure_does_not_run_stale_tests(self):
        self.write("behavior", "build-fails")
        self.assertEqual("failed", self.run_plan()["status"])
        self.assertEqual(["build"], (self.root / ".artifacts/calls").read_text().splitlines())

    def test_source_change_during_test_invalidates_success(self):
        self.write("behavior", "source-changes")
        self.assertEqual("failed", self.run_plan()["status"])

    def test_output_change_during_test_cannot_certify_untested_assembly(self):
        self.write("behavior", "output-changes")
        self.assertEqual("failed", self.run_plan()["status"])

    def test_new_independent_fixture_output_does_not_invalidate_tested_dependencies(self):
        self.write("behavior", "fixture-output")
        self.assertEqual("passed", self.run_plan()["status"])

    def test_pending_publish_obligation_prevents_complete_receipt(self):
        plan = self.planner().plan(["src/Controls/Button/Button.cs"])
        plan["obligations"] = [{"id": "native-aot", "description": "Real publish required"}]
        self.assertEqual("pending", self.run_plan(plan)["status"])

    def test_successful_specialist_command_is_bound_to_current_inputs(self):
        self.assertIsNotNone(run_specialist_check, "Specialist command evidence is not implemented")
        planner = self.planner()
        check = {"id": "native-aot", "description": "Fixture specialist verification"}
        command = [sys.executable, "-c", "print('verified fixture')"]
        check["verifier"] = command
        result = run_specialist_check(planner.repo, check, command, self.report_dir)
        self.assertEqual("passed", result["status"])
        plan = planner.plan(["src/Controls/Button/Button.cs"])
        plan["obligations"] = [check]
        self.assertEqual("passed", self.run_plan(plan)["status"])
        self.write("src/Controls/Button/Button.cs", "class Button { int changed; }")
        plan = self.planner().plan(["src/Controls/Button/Button.cs"])
        plan["obligations"] = [check]
        self.assertEqual("pending", self.run_plan(plan)["status"])

    def form_measurement_fixture(self):
        profile = form_profile()
        return self.measurement_fixture(profile, samples(profile), ["AtomUI.Controls.dll", "AtomUI.Desktop.Controls.dll"])

    def transfer_measurement_fixture(self):
        profile = transfer_profile()
        return self.measurement_fixture(profile, transfer_samples(profile), ["AtomUI.Desktop.Controls.dll"])

    def measurement_fixture(self, profile, rounds, products):
        from affected.evidence import fingerprint

        suite = profile["suite"]
        # Only the external process boundary is a fixture. The runner still executes, checks
        # and re-reads the report, and matches against real files in its build output.
        self.write(f"{suite}_verifier.py", f"""import os, shutil
shutil.copyfile(".artifacts/{suite}-output.json", os.environ["ATOMUI_MEASUREMENT_REPORT"])
""")
        bin_dir = self.root / ".artifacts/bin/Debug" / profile["framework"]
        host = profile.get("benchmark", BENCHMARK)
        dlls = set(products) | {host + ".dll"}
        for name in dlls:
            self.write(str((bin_dir / name).relative_to(self.root)), name)
        deps = {"runtimeTarget": {"name": "target"}, "targets": {"target": {
            "fixture": {"runtime": {name: {} for name in dlls}}}}}
        (bin_dir / (host + ".deps.json")).write_text(json.dumps(deps))
        (bin_dir / (host + ".runtimeconfig.json")).write_text("{}")
        artifacts = runtime_hashes(bin_dir, host)
        data = {"profile": profile, "stateVerified": True, "sdk": "10.0.300",
                "toolchain": fingerprint("SDK 10.0.300 test boundary\n"),
                "candidateArtifacts": artifacts, "baselineProducts": {n: artifacts[n] for n in products},
                "rounds": rounds, "comparison": compare_rounds(profile, rounds)}
        payload = self.root / f".artifacts/{suite}-output.json"
        payload.write_text(json.dumps(data))
        check = {"id": "performance-" + profile["control"].lower(), "measurement": profile,
                 "verifier": [sys.executable, f"{suite}_verifier.py"]}
        return check, payload, data

    def test_comparable_workload_reports_increases_without_relabelling_them_as_improvements(self):
        profile = generic_profile()
        rounds = samples(profile)
        for index, pair in enumerate(rounds):
            row = pair["candidate"]["scenarios"][0]
            row.update(allocatedBytes=(100001, 100002, 140000)[index], elapsedTicks=(300, 200, 10)[index])
        result = compare_rounds(profile, rounds)[profile["scenarios"][0]]
        self.assertTrue(result["allocationIncreased"])
        self.assertEqual(2 / profile["count"], result["deltaBytesPerInstance"])
        self.assertEqual(200, result["candidateMedianTicks"])
        self.assertEqual(100, result["baselineMedianTicks"])
        self.assertNotIn("passed", result)

    def test_generic_comparison_rejects_invalid_or_different_workloads(self):
        profile = generic_profile()
        for side in ("baseline", "candidate"):
            for defect in ("order", "nodes", "zero", "ticks", "count", "runtime", "missing", "round"):
                with self.subTest(side=side, defect=defect):
                    rounds = samples(profile)
                    run = rounds[1][side]
                    rows = run["scenarios"]
                    if defect == "order":
                        rows.reverse()
                    elif defect == "nodes":
                        rows[0]["visualNodesPerRoot"] += 1
                    elif defect == "zero":
                        rows[0]["visualNodesPerRoot"] = 0
                    elif defect == "ticks":
                        rows[0]["elapsedTicks"] = 0
                    elif defect == "count":
                        rows[0]["count"] -= 1
                    elif defect == "runtime":
                        run["runtime"] = "different"
                    elif defect == "missing":
                        rows.pop()
                    else:
                        rounds.pop()
                    with self.assertRaises(ValueError):
                        compare_rounds(profile, rounds)

    def test_dialog_receipt_pins_only_the_declared_visual_changes(self):
        policy = json.loads((Path(__file__).resolve().parents[1] / "test-policy.json").read_text())
        profile = next(rule["measurement"] for rule in policy["obligations"] if rule["id"] == "performance-dialog")
        sizes = profile["visualNodesPerRoot"]
        rounds = samples(profile)
        for pair in rounds:
            for side in ("baseline", "candidate"):
                for row in pair[side]["scenarios"]:
                    if row["name"] in sizes:
                        row["visualNodesPerRoot"] = sizes[row["name"]][side]

        check, path, data = self.measurement_fixture(profile, rounds, [p["project"] + ".dll" for p in profile["products"]])
        planner = self.planner()
        plan = planner.plan(["src/Controls/Button/Button.cs"], scope="iterate")
        plan["obligations"] = [check]
        args = (planner.repo, check, check["verifier"], self.report_dir)
        self.assertEqual("pending", self.run_plan(plan)["status"])
        self.assertEqual("passed", run_specialist_check(*args)["status"])
        self.assertEqual("iteration-passed", self.run_plan(plan)["status"])

        for side in ("baseline", "candidate"):
            for name in profile["scenarios"]:
                with self.subTest(name=name, side=side):
                    bad = copy.deepcopy(rounds)
                    row = next(item for item in bad[1][side]["scenarios"] if item["name"] == name)
                    row["visualNodesPerRoot"] += 1
                    with self.assertRaisesRegex(ValueError, "visual workload"):
                        compare_rounds(profile, bad)
        # Even a consistent change on both sides must not hide a missing baseline panel.
        for pair in data["rounds"]:
            for row in pair["baseline"]["scenarios"]:
                if row["name"] in sizes:
                    row["visualNodesPerRoot"] = sizes[row["name"]]["candidate"]
        path.write_text(json.dumps(data))
        self.assertEqual("failed", run_specialist_check(*args)["status"])
        self.assertEqual("pending", self.run_plan(plan)["status"])

    def test_notification_requires_the_gallery_host_and_every_stack_measurement(self):
        from affected.evidence import companion_hashes

        policy = json.loads((Path(__file__).resolve().parents[1] / "test-policy.json").read_text())
        profile = next(o["measurement"] for o in policy["obligations"] if o["id"] == "performance-notification")
        products = [p["project"] + ".dll" for p in profile["products"]]
        check, path, data = self.measurement_fixture(profile, samples(profile), products)
        root = self.root / ".artifacts/bin/Debug" / profile["framework"]
        host = profile["companionProducts"][-1]["project"]
        (root / f"{host}.dll").write_bytes(b"gallery benchmark")
        (root / f"{host}.runtimeconfig.json").write_text("{}")
        (root / f"{host}.deps.json").write_text(json.dumps({"targets": {"target": {
            "fixture": {"runtime": {"AtomUIGallery.Desktop.dll": {}}}}}}))
        (root / "AtomUIGallery.Desktop.dll").write_bytes(b"gallery app")
        data["companionArtifacts"] = companion_hashes(root, host)
        data["baselineCompanion"] = {p["project"] + ".dll": "a" * 64 for p in profile["companionProducts"]}
        path.write_text(json.dumps(data))
        planner = self.planner()
        plan = planner.plan(["src/Controls/Button/Button.cs"], scope="iterate")
        plan["obligations"] = [check]
        args = (planner.repo, check, check["verifier"], self.report_dir)
        self.assertEqual("passed", run_specialist_check(*args)["status"])
        self.assertEqual("iteration-passed", self.run_plan(plan)["status"])
        for name in (f"{host}.dll", "AtomUIGallery.Desktop.dll", "AtomUI.Controls.dll", "AtomUI.Desktop.Controls.dll"):
            dll = root / name
            original = dll.read_bytes()
            dll.write_bytes(b"replaced")
            self.assertEqual("pending", self.run_plan(plan)["status"])
            dll.write_bytes(original)
        for defect in ("companion", "old host", "missing operation", "different stack"):
            with self.subTest(defect=defect):
                bad = copy.deepcopy(data)
                if defect == "companion":
                    bad.pop("companionArtifacts")
                elif defect == "old host":
                    bad["baselineCompanion"]["AtomUIGallery.Desktop.dll"] = "invalid"
                elif defect == "missing operation":
                    bad["rounds"][0]["baseline"]["scenarios"].pop()
                else:
                    bad["rounds"][1]["candidate"]["scenarios"][-2]["visualNodesPerRoot"] += 1
                path.write_text(json.dumps(bad))
                self.assertEqual("failed", run_specialist_check(*args)["status"])
                self.assertEqual("pending", self.run_plan(plan)["status"])

    def test_gallery_receipt_binds_to_gallery_host_and_recomputes_navigation_data(self):
        profile = generic_profile("performance-gallery")
        rounds = samples(profile)
        for pair in rounds:
            for side in ("baseline", "candidate"):
                run = pair[side]
                run.update(showcase="radiobutton", warmup=5)
                row = run["scenarios"][0]
                row.update(allocatedBytes=3000, elapsedTicks=300, visualNodesPerRoot=1016)
                row["samples"] = [dict(iteration=i, trigger="SideNavLeafClick", allocatedBytes=100,
                                       elapsedTicks=10, stats=[1016, 3] + [9] * (profile["shapeFields"] - 2))
                                  for i in range(1, 31)]
        check, _, data = self.measurement_fixture(profile, rounds, [p["project"] + ".dll" for p in profile["products"]])
        self.assertEqual(10, data["comparison"]["RadioButtonShowCase"]["candidateP95Ticks"])
        planner = self.planner()
        plan = planner.plan(["src/Controls/Button/Button.cs"], scope="iterate")
        plan["obligations"] = [check]
        self.assertEqual("passed", run_specialist_check(planner.repo, check, check["verifier"], self.report_dir)["status"])
        self.assertEqual("iteration-passed", self.run_plan(plan)["status"])
        release = copy.deepcopy(check)
        release["measurement"]["configuration"] = "Release"
        self.assertEqual("pending", self.run_plan(dict(plan, obligations=[release]))["status"])
        (self.root / ".artifacts/bin/Debug" / profile["framework"] / "AtomUI.GalleryPerformance.dll").write_bytes(b"changed")
        self.assertEqual("pending", self.run_plan(plan)["status"])

        for defect in ("shape", "route", "trigger", "sequence", "total", "warmup", "count"):
            with self.subTest(defect=defect):
                wrong = copy.deepcopy(rounds)
                run = wrong[-1]["baseline"]
                row = run["scenarios"][0]
                sample = row["samples"][-1]
                if defect == "shape":
                    sample["stats"][-1] += 1
                elif defect == "route":
                    run["showcase"] = "button"
                elif defect == "trigger":
                    sample["trigger"] = "NavigateToCommand"
                elif defect == "sequence":
                    sample["iteration"] = 1
                elif defect == "total":
                    sample["elapsedTicks"] += 1
                elif defect == "warmup":
                    run["warmup"] = 0
                else:
                    row["samples"].pop()
                with self.assertRaises(ValueError):
                    compare_rounds(profile, wrong)

    def test_receipt_requires_every_registered_state_check(self):
        for check_id in ("performance-icon", "performance-mentions"):
            with self.subTest(check_id=check_id):
                profile = generic_profile(check_id)
                products = [p["project"] + ".dll" for p in profile["products"]]
                check, path, data = self.measurement_fixture(profile, samples(profile), products)
                args = (self.planner().repo, check, check["verifier"], self.report_dir)
                for missing in profile["stateChecks"]:
                    partial = {k: v for k, v in profile["stateChecks"].items() if k != missing}
                    path.write_text(json.dumps(dict(data, stateChecks=partial)))
                    self.assertEqual("failed", run_specialist_check(*args)["status"])
                path.write_text(json.dumps(dict(data, stateChecks=profile["stateChecks"])))
                self.assertEqual("passed", run_specialist_check(*args)["status"])

    def test_generic_receipt_cannot_cover_a_different_scope_or_survive_a_failed_replacement(self):
        profile = generic_profile()
        products = [p["project"] + ".dll" for p in profile["products"]]
        check, path, data = self.measurement_fixture(profile, samples(profile), products)
        check["id"] = "performance"
        planner = self.planner()
        plan = planner.plan(["src/Controls/Button/Button.cs"], scope="iterate")
        plan["obligations"] = [check]
        args = (planner.repo, check, check["verifier"], self.report_dir)
        self.assertEqual("pending", self.run_plan(plan)["status"])
        with patch.dict(os.environ, SHLVL="2"):
            self.assertEqual("passed", run_specialist_check(*args)["status"])
        with patch.dict(os.environ, SHLVL="1"):
            self.assertEqual("iteration-passed", self.run_plan(plan)["status"])
        unrelated = dict(plan, obligations=[{"id": "performance"}])
        self.assertEqual("pending", self.run_plan(unrelated)["status"])
        proof = self.report_dir / "specialist.json"
        saved = proof.read_text()
        changed = json.loads(saved)
        changed["performance"]["command"] = ["other-verifier"]
        proof.write_text(json.dumps(changed))
        self.assertEqual("pending", self.run_plan(plan)["status"])
        proof.write_text(saved)
        binary = self.root / ".artifacts/bin/Debug/net10.0" / (BENCHMARK + ".dll")
        original = binary.read_bytes()
        binary.write_bytes(b"other host")
        self.assertEqual("pending", self.run_plan(plan)["status"])
        binary.write_bytes(original)
        for defect in ("nodes", "summary", "partial"):
            with self.subTest(defect=defect):
                bad = copy.deepcopy(data)
                if defect == "nodes":
                    bad["rounds"][1]["candidate"]["scenarios"][0]["visualNodesPerRoot"] = 0
                elif defect == "summary":
                    bad["comparison"][profile["scenarios"][0]]["allocationIncreased"] = True
                else:
                    bad["rounds"].pop()
                path.write_text(json.dumps(bad))
                self.assertEqual("failed", run_specialist_check(*args)["status"])
                self.assertEqual("pending", self.run_plan(plan)["status"])
                path.write_text(json.dumps(data))
                self.assertEqual("passed", run_specialist_check(*args)["status"])

    def test_form_receipt_reuse_and_invalidation(self):
        check, _, _ = self.form_measurement_fixture()
        planner = self.planner()
        plan = planner.plan(["src/Controls/Button/Button.cs"], scope="iterate")
        plan["obligations"] = [check]
        self.assertEqual("pending", self.run_plan(plan)["status"])
        with patch.dict(os.environ, CODEX_TOOL_CALL_ID="first-invocation"):
            receipt = run_specialist_check(planner.repo, check, check["verifier"], self.report_dir)
        self.assertEqual("passed", receipt["status"], receipt.get("error"))
        with patch.dict(os.environ, CODEX_TOOL_CALL_ID="next-invocation"):
            self.assertEqual("iteration-passed", self.run_plan(plan)["status"])
        with patch.dict(os.environ, DOTNET_TieredCompilation="different"):
            self.assertEqual("pending", self.run_plan(plan)["status"])
        changed_rule = dict(check, measurement=dict(check["measurement"], baseline="0" * 40))
        self.assertEqual("pending", self.run_plan(dict(plan, obligations=[changed_rule]))["status"])

        binary = self.root / ".artifacts/bin/Debug/net10.0/AtomUI.Performance.dll"
        original = binary.read_bytes()
        binary.write_bytes(b"different benchmark host")
        self.assertEqual("pending", self.run_plan(plan)["status"])
        binary.write_bytes(original)
        self.write("src/Controls/Button/Button.cs", "class Button { int edits; }")
        changed_plan = self.planner().plan(["src/Controls/Button/Button.cs"], scope="iterate")
        changed_plan["obligations"] = [check]
        self.assertEqual("pending", self.run_plan(changed_plan)["status"])

    def test_run_rechecks_measured_products_after_its_build(self):
        check, _, _ = self.form_measurement_fixture()
        self.write("behavior", "replace-benchmark")
        planner = self.planner()
        self.assertEqual("passed", run_specialist_check(planner.repo, check, check["verifier"], self.report_dir)["status"])
        plan = planner.plan(["src/Controls/Button/Button.cs"], scope="iterate")
        plan["obligations"] = [check]
        self.assertEqual("pending", self.run_plan(plan)["status"])

    def test_partial_and_regressed_measurements_replace_old_success_with_failure(self):
        check, path, valid = self.form_measurement_fixture()
        planner = self.planner()
        plan = planner.plan(["src/Controls/Button/Button.cs"], scope="iterate")
        plan["obligations"] = [check]
        for condition in ("missing round", "missing scenario", "regression", "wrong baseline", "failed state"):
            with self.subTest(condition=condition):
                path.write_text(json.dumps(valid))
                self.assertEqual("passed", run_specialist_check(planner.repo, check, check["verifier"], self.report_dir)["status"])
                bad = copy.deepcopy(valid)
                if condition == "missing round":
                    bad["rounds"].pop()
                elif condition == "missing scenario":
                    bad["rounds"][0]["baseline"]["scenarios"].pop()
                elif condition == "regression":
                    for pair in bad["rounds"]:
                        pair["candidate"]["scenarios"][3]["allocatedBytes"] += 1
                elif condition == "wrong baseline":
                    bad["profile"]["baseline"] = "0" * 40
                else:
                    bad["stateVerified"] = False
                path.write_text(json.dumps(bad))
                result = run_specialist_check(planner.repo, check, check["verifier"], self.report_dir)
                self.assertEqual("failed", result["status"])
                self.assertEqual("pending", self.run_plan(plan)["status"])

    def test_transfer_failed_remeasurement_revokes_passing_receipt(self):
        check, path, valid = self.transfer_measurement_fixture()
        repo = self.planner().repo
        plan = self.planner().plan(["src/Controls/Button/Button.cs"], scope="iterate")
        plan["obligations"] = [check]
        self.assertEqual("pending", self.run_plan(plan)["status"])
        for defect in ("enumerations", "notifications", "allocation", "move", "event", "missing scenario",
                       "missing round", "wrong baseline", "wrong product", "state check"):
            with self.subTest(defect=defect):
                path.write_text(json.dumps(valid))
                self.assertEqual("passed", run_specialist_check(repo, check, check["verifier"], self.report_dir)["status"])
                self.assertEqual("iteration-passed", self.run_plan(plan)["status"])
                bad = copy.deepcopy(valid)
                row = bad["rounds"][1]["candidate"]["scenarios"][0]
                if defect == "enumerations":
                    row["sourceEnumerations"] = 2
                elif defect == "notifications":
                    row["notifications"] = 2
                elif defect == "allocation":
                    for pair in bad["rounds"][:2]:
                        pair["candidate"]["scenarios"][0]["allocatedBytes"] = 7776353
                elif defect == "move":
                    row["targetKeys"] = []
                elif defect == "event":
                    row["eventSourceSelectedCount"] = 1
                elif defect == "missing scenario":
                    bad["rounds"][0]["baseline"]["scenarios"].clear()
                elif defect == "missing round":
                    bad["rounds"].pop()
                elif defect == "wrong baseline":
                    bad["profile"]["baseline"] = form_profile()["baseline"]
                elif defect == "wrong product":
                    bad["baselineProducts"].clear()
                else:
                    bad["stateVerified"] = False
                # The old passing comparison is deliberately retained: validation must recompute it.
                path.write_text(json.dumps(bad))
                self.assertEqual("failed", run_specialist_check(repo, check, check["verifier"], self.report_dir)["status"])
                self.assertEqual("pending", self.run_plan(plan)["status"])

    def test_transfer_receipt_is_bound_to_inputs_and_artifacts(self):
        check, _, _ = self.transfer_measurement_fixture()
        planner = self.planner()
        plan = planner.plan(["src/Controls/Button/Button.cs"], scope="iterate")
        plan["obligations"] = [check]
        self.assertEqual("passed", run_specialist_check(planner.repo, check, check["verifier"], self.report_dir)["status"])
        self.assertEqual("iteration-passed", self.run_plan(plan)["status"])
        with patch.dict(os.environ, DOTNET_TieredCompilation="different"):
            self.assertEqual("pending", self.run_plan(plan)["status"])
        for name in ("AtomUI.Performance.dll", "AtomUI.Desktop.Controls.dll"):
            binary = self.root / ".artifacts/bin/Debug/net10.0" / name
            original = binary.read_bytes()
            binary.write_bytes(b"replaced")
            self.assertEqual("pending", self.run_plan(plan)["status"])
            binary.write_bytes(original)
        manifest = self.report_dir / "specialist.json"
        evidence = manifest.read_text()
        corrupt = json.loads(evidence)
        corrupt[check["id"]]["measurement"]["rounds"][0]["candidate"]["scenarios"][0]["notifications"] = 0
        manifest.write_text(json.dumps(corrupt))
        self.assertEqual("pending", self.run_plan(plan)["status"])
        manifest.write_text(evidence)
        self.write("src/Controls/Button/Button.cs", "class Button { int revision; }")
        revised = self.planner().plan(["src/Controls/Button/Button.cs"], scope="iterate")
        revised["obligations"] = [check]
        self.assertEqual("pending", self.run_plan(revised)["status"])

    def test_listview_receipt_requires_current_products_and_complete_paired_evidence(self):
        profile = listview_profile()
        products = ["AtomUI.Controls.Shared.dll", "AtomUI.Desktop.Controls.dll"]
        self.assert_paired_receipt(profile, listview_samples(profile), products)

    def test_numeric_page_requires_fresh_gallery_and_control_measurements(self):
        from affected.gallery_performance import compare_gallery, gallery_artifacts

        policy = json.loads((Path(__file__).resolve().parents[1] / "test-policy.json").read_text())
        profile = next(r["measurement"] for r in policy["obligations"] if r["id"] == "performance-numericupdown")
        gallery = profile["gallery"]
        products = ["AtomUI.Controls.dll", "AtomUI.Desktop.Controls.dll"]
        check, path, data = self.measurement_fixture(profile, samples(profile), products)
        host = Path(gallery["project"]).stem
        binaries = self.root / ".artifacts/bin/Debug" / profile["framework"]
        self.write(gallery["project"], '<Project><ItemGroup><ProjectReference Include="Gallery.csproj"/></ItemGroup></Project>')
        self.write(str(Path(gallery["project"]).with_name("Gallery.csproj")), '<Project><PropertyGroup>'
                   '<AssemblyName>AtomUIGallery</AssemblyName></PropertyGroup></Project>')
        deps = {"targets": {profile["framework"]: {"controls": {"runtime": {dll: {} for dll in products}}}}}
        (binaries / (host + ".deps.json")).write_text(json.dumps(deps))
        for dll in ("AtomUIGallery.dll", host + ".dll"):
            (binaries / dll).write_bytes(b"assembly")
        planner = self.planner()
        plan = planner.plan(["src/Controls/Button/Button.cs"], scope="iterate")
        plan["obligations"] = [check]
        rows = [{"iteration": i + 1, "trigger": "SideNavLeafClick", "milliseconds": 20.0, "allocatedKB": 100.0,
                 "counts": dict(gallery["minimumCounts"])} for i in range(gallery["iterations"])]
        navigation = [{key: {"route": gallery["route"], "rows": copy.deepcopy(rows)} for key in ("baseline", "candidate")}
                      for _ in range(profile["rounds"])]
        data.update(gallerySamples=navigation, galleryComparison=compare_gallery(profile, navigation),
                    galleryArtifacts=gallery_artifacts(planner.repo, profile))

        def record(report):
            path.write_text(json.dumps(report))
            return run_specialist_check(planner.repo, check, check["verifier"], self.report_dir)["status"]

        self.assertEqual("passed", record(data))
        self.assertEqual("iteration-passed", self.run_plan(plan)["status"])
        for dll in ("AtomUIGallery.dll", host + ".dll"):
            (binaries / dll).write_bytes(b"stale")
            self.assertEqual("pending", self.run_plan(plan)["status"])
            (binaries / dll).write_bytes(b"assembly")
        for defect in ("round", "order", "allocation", "nodes", "page", "missing", "trigger", "load", "stale", "summary"):
            with self.subTest(defect=defect):
                bad = copy.deepcopy(data)
                controls = bad["rounds"][0]["candidate"]["scenarios"]
                page = bad["gallerySamples"][0]["candidate"]
                if defect == "round":
                    bad["rounds"].pop()
                elif defect == "order":
                    controls.reverse()
                elif defect == "allocation":
                    for pair in bad["rounds"]:
                        pair["candidate"]["scenarios"][0]["allocatedBytes"] += 1
                    bad["comparison"] = compare_rounds(profile, bad["rounds"])
                elif defect == "nodes":
                    controls[0]["visualNodesPerRoot"] += 1
                elif defect == "page":
                    page["route"] = "AnotherPage"
                elif defect == "missing":
                    page["rows"].pop()
                elif defect == "trigger":
                    page["rows"][0]["trigger"] = "NavigateToCommand"
                elif defect == "load":
                    page["rows"][0]["counts"]["ButtonSpinner"] += 1
                elif defect == "stale":
                    bad["galleryArtifacts"]["sha256"] = "0" * 64
                else:
                    bad["galleryComparison"]["candidate"]["milliseconds"] += 1
                self.assertEqual("failed", record(bad))
        self.assertEqual("pending", self.run_plan(plan)["status"])

    def test_lineedit_receipt_requires_current_products_and_complete_paired_evidence(self):
        profile = lineedit_profile()
        products = ["AtomUI.Controls.dll", "AtomUI.Desktop.Controls.dll"]
        self.assert_paired_receipt(profile, input_samples(profile), products)

    def test_interrupted_lineedit_rerun_revokes_only_its_own_receipt(self):
        profile = lineedit_profile()
        check, _, _ = self.measurement_fixture(profile, input_samples(profile),
                                               ["AtomUI.Controls.dll", "AtomUI.Desktop.Controls.dll"])
        self.assertEqual("performance-lineedit", check["id"])
        planner = self.planner()
        plan = planner.plan(["src/Controls/Button/Button.cs"], scope="iterate")
        plan["obligations"] = [check]
        manifest = self.report_dir / "specialist.json"
        self.report_dir.mkdir(exist_ok=True)
        other = {"performance-form": {"status": "passed"}}
        manifest.write_text(json.dumps(other))
        args = (planner.repo, check, check["verifier"], self.report_dir)
        self.assertEqual("passed", run_specialist_check(*args)["status"])
        with patch("affected.runner.execute", side_effect=KeyboardInterrupt), self.assertRaises(KeyboardInterrupt):
            run_specialist_check(*args)
        self.assertEqual(other, json.loads(manifest.read_text()))
        self.assertEqual("pending", self.run_plan(plan)["status"])

    def assert_paired_receipt(self, profile, rounds, products):
        check, path, data = self.measurement_fixture(profile, rounds, products)
        planner = self.planner()
        plan = planner.plan(["src/Controls/Button/Button.cs"], scope="iterate")
        plan["obligations"] = [check]

        def record():
            return run_specialist_check(planner.repo, check, check["verifier"], self.report_dir)["status"]

        self.assertEqual("pending", self.run_plan(plan)["status"])
        self.assertEqual("passed", record())
        self.assertEqual("iteration-passed", self.run_plan(plan)["status"])
        for artifact in [*products, "AtomUI.Performance.dll"]:
            dll = self.root / ".artifacts/bin/Debug" / profile["framework"] / artifact
            original = dll.read_bytes()
            dll.write_bytes(b"changed")
            self.assertEqual("pending", self.run_plan(plan)["status"])
            dll.write_bytes(original)
        with patch.dict(os.environ, DOTNET_TieredCompilation="different"):
            self.assertEqual("pending", self.run_plan(plan)["status"])
        manifest = self.report_dir / "specialist.json"
        original = manifest.read_text()
        receipts = json.loads(original)
        receipts[check["id"]]["measurement"]["rounds"][0]["baseline"]["scenarios"].pop()
        manifest.write_text(json.dumps(receipts))
        self.assertEqual("pending", self.run_plan(plan)["status"])
        manifest.write_text(original)
        for defect in ("baseline", "historical hash", "product list", "regression", "round", "scenario", "state"):
            with self.subTest(defect=defect):
                path.write_text(json.dumps(data))
                self.assertEqual("passed", record())
                bad = copy.deepcopy(data)
                if defect == "baseline":
                    bad["profile"]["baseline"] = transfer_profile()["baseline"]
                elif defect == "historical hash":
                    bad["baselineProducts"][products[0]] = ""
                elif defect == "product list":
                    bad["baselineProducts"] = list(bad["baselineProducts"])
                elif defect == "regression":
                    for pair in bad["rounds"]:
                        rows = pair["candidate"]["scenarios"]
                        next(row for row in rows if row["name"] == profile["scenarios"][0])["allocatedBytes"] += 1
                elif defect == "round":
                    bad["rounds"].pop()
                elif defect == "scenario":
                    bad["rounds"][0]["baseline"]["scenarios"].pop()
                else:
                    bad["stateVerified"] = False
                path.write_text(json.dumps(bad))
                self.assertEqual("failed", record())
                self.assertEqual("pending", self.run_plan(plan)["status"])
        path.write_text(json.dumps(data))
        self.assertEqual("passed", record())
        path.unlink()  # The registered fixture verifier exits unsuccessfully before producing any report.
        self.assertEqual("failed", record())
        self.assertEqual("pending", self.run_plan(plan)["status"])
        path.write_text(json.dumps(data))
        self.assertEqual("passed", record())
        self.write("src/Controls/Button/Button.cs", "class Button { int revision; }")
        revised = self.planner().plan(["src/Controls/Button/Button.cs"], scope="iterate")
        revised["obligations"] = [check]
        self.assertEqual("pending", self.run_plan(revised)["status"])

    def test_failed_specialist_command_cannot_satisfy_obligation(self):
        self.assertIsNotNone(run_specialist_check, "Specialist command evidence is not implemented")
        check = {"id": "native-aot", "description": "Fixture specialist verification"}
        command = [sys.executable, "-c", "raise SystemExit(1)"]
        check["verifier"] = command
        result = run_specialist_check(self.planner().repo, check, command, self.report_dir)
        self.assertEqual("failed", result["status"])
        plan = self.planner().plan(["src/Controls/Button/Button.cs"])
        plan["obligations"] = [check]
        self.assertEqual("pending", self.run_plan(plan)["status"])

    def test_unregistered_successful_command_cannot_discharge_specialist_obligation(self):
        self.assertIsNotNone(run_specialist_check)
        with self.assertRaises(ValueError):
            run_specialist_check(self.planner().repo, {"id": "native-aot"}, [sys.executable, "-c", "print('ok')"], self.report_dir)

    def test_quick_variant_cannot_replace_registered_full_verifier(self):
        self.assertIsNotNone(run_specialist_check)
        check = {"id": "native-aot", "verifier": ["bash", "verify.sh", "--full"]}
        with self.assertRaises(ValueError):
            run_specialist_check(self.planner().repo, check, ["bash", "verify.sh", "--quick"], self.report_dir)

    def test_unmapped_changes_are_rejected_before_build(self):
        plan = self.planner().plan(["unknown.input"])
        self.assertEqual("blocked", self.run_plan(plan)["status"])
        self.assertFalse((self.root / ".artifacts/calls").exists())

    def test_a_plan_made_before_a_new_change_is_rejected(self):
        plan = self.planner().plan(["src/Controls/Button/Button.cs"])
        self.write("src/Controls/Select/Select.cs", "class Select { int changed; }")
        self.assertEqual("failed", self.run_plan(plan)["status"])
        self.assertFalse((self.root / ".artifacts/calls").exists())

    def test_report_survives_but_raw_results_are_cleaned(self):
        report = self.run_plan()
        self.assertTrue((self.report_dir / "latest.json").exists())
        self.assertEqual([], list(self.root.rglob("*.trx")))
        self.assertFalse(Path(report["temporary_directory"]).exists())

    def test_second_runner_cannot_mutate_shared_outputs(self):
        self.assertIsNotNone(RunLock, "Shared output lock has not been implemented")
        with RunLock(self.report_dir):
            with self.assertRaises(RuntimeError):
                with RunLock(self.report_dir):
                    self.fail("Concurrent runner acquired the same output lock")


class EvidenceTests(unittest.TestCase):
    def test_missing_trx_cannot_count_as_passing(self):
        self.assertIsNotNone(read_trx, "TRX evidence reader has not been implemented")
        with tempfile.TemporaryDirectory() as temp:
            with self.assertRaises(ValueError):
                read_trx(Path(temp), ["Tests.ButtonTests"])

    def test_unexecuted_selected_class_is_detected(self):
        self.assertIsNotNone(read_trx, "TRX evidence reader has not been implemented")
        with tempfile.TemporaryDirectory() as temp:
            Path(temp, "a.trx").write_text('<TestRun><TestDefinitions><UnitTest id="1"><TestMethod className="Tests.OtherTests"/></UnitTest></TestDefinitions><Results><UnitTestResult testId="1" outcome="Passed"/></Results><ResultSummary><Counters total="1" executed="1" passed="1" failed="0"/></ResultSummary></TestRun>')
            with self.assertRaises(ValueError):
                read_trx(Path(temp), ["Tests.ButtonTests"])


if __name__ == "__main__":
    unittest.main()
