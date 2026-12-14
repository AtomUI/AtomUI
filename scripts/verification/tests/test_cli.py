"""CLI contracts for the mandatory bug-fix verification phases."""
import importlib.util
import json
import sys
import unittest
from pathlib import Path


MODULE_PATH = Path(__file__).resolve().parents[1] / "test.py"
sys.path.insert(0, str(MODULE_PATH.parent))
SPEC = importlib.util.spec_from_file_location("atomui_verification_cli", MODULE_PATH)
CLI = importlib.util.module_from_spec(SPEC)
assert SPEC.loader is not None
SPEC.loader.exec_module(CLI)


class VerificationCliTests(unittest.TestCase):
    def parse(self, *argv):
        return CLI.parser().parse_args(argv)

    def test_registered_configurations_use_distinct_verifiers_and_receipts(self):
        policy = json.loads((MODULE_PATH.parent / "test-policy.json").read_text())
        rule = next(r for r in policy["obligations"] if r["id"] == "performance-numericupdown")
        debug = CLI.configured_check(rule, "Debug")
        release = CLI.configured_check(rule, "Release")
        self.assertEqual("performance-numericupdown-release", release["id"])
        self.assertEqual("Release", release["measurement"]["configuration"])
        self.assertEqual("Debug", debug["measurement"]["configuration"])
        self.assertEqual(debug["verifier"] + ["--release"], release["verifier"])
        self.assertNotEqual(debug["id"], release["id"])
        other = next(r for r in policy["obligations"] if r["id"] == "performance-form")
        self.assertEqual(other, CLI.configured_check(other, "Release"))

    def test_select_configuration_only_for_workloads_that_register_it(self):
        args = self.parse("check", "--id", "performance-icon", "--configuration", "Release",
                          "--", "python3", "scripts/verification/performance/verify_performance.py", "icon")
        check = {"measurement": {"configuration": "Debug", "configurations": ["Debug", "Release"]}}
        release = CLI.configured_check(check, args.configuration)
        self.assertEqual("Release", release["measurement"]["configuration"])
        self.assertEqual("Debug", check["measurement"]["configuration"])
        fixed = {"measurement": {"configuration": "Debug"}}
        self.assertEqual(fixed, CLI.configured_check(fixed, args.configuration))

    def test_iterate_run_requires_explicit_bug_module_paths(self):
        args = self.parse("run", "--scope", "iterate")

        with self.assertRaisesRegex(ValueError, "--path"):
            CLI.validate_run_arguments(args)

    def test_iterate_run_accepts_one_or_more_focus_paths(self):
        args = self.parse(
            "run",
            "--scope", "iterate",
            "--path", "src/Controls/Button/Button.cs",
            "--path", "tests/UI.Tests/Button/ButtonTests.cs")

        CLI.validate_run_arguments(args)
        self.assertEqual(2, len(args.path))

    def test_focused_iteration_plans_only_supplied_paths_not_all_worktree_changes(self):
        class Repository:
            def changes(self, _base):
                return ["src/Controls/Popup/Popup.cs", "src/Controls/Select/Select.cs"]

            def focus_paths(self, paths):
                return paths

        args = self.parse(
            "run", "--scope", "iterate",
            "--path", "src/Controls/Button/Button.cs")

        self.assertEqual(
            ["src/Controls/Button/Button.cs"],
            CLI.verification_changes(args, Repository()))

    def test_focus_paths_cannot_be_used_to_claim_change_or_full_coverage(self):
        for scope in ("change", "full"):
            with self.subTest(scope=scope):
                args = self.parse("run", "--scope", scope, "--path", "src/Controls/Button/Button.cs")
                with self.assertRaisesRegex(ValueError, "only valid with --scope iterate"):
                    CLI.validate_run_arguments(args)

    def test_local_change_run_is_rejected_during_bug_fixing(self):
        args = self.parse("run", "--scope", "change")

        with self.assertRaisesRegex(ValueError, "--scope iterate --path"):
            CLI.validate_run_arguments(args)

    def test_branch_or_ci_change_validation_remains_available(self):
        for argv in (
            ("run", "--scope", "change", "--base", "origin/main"),
            ("run", "--scope", "change", "--tests-only"),
        ):
            with self.subTest(argv=argv):
                CLI.validate_run_arguments(self.parse(*argv))

    def test_local_full_run_uses_the_progress_aware_canonical_script(self):
        args = self.parse("run", "--scope", "full")

        with self.assertRaisesRegex(ValueError, "scripts/run-full-regression.sh"):
            CLI.validate_run_arguments(args)

    def test_ci_full_test_phase_remains_available(self):
        CLI.validate_run_arguments(self.parse("run", "--scope", "full", "--tests-only"))


if __name__ == "__main__":
    unittest.main()
