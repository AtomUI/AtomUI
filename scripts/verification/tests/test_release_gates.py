"""Release gates must reject every missing, failed, repeated or foreign result."""
import copy
import json
import sys
import tempfile
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
import release_gates as gates

DIGEST = "ab" * 32
FRAMEWORKS = ["net8.0", "net10.0", "net11.0"]


class ReleaseGateTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory(prefix="atomui-release-gates-")
        self.addCleanup(temp.cleanup)
        self.folder = Path(temp.name)
        self.needs = {job: {"result": "success", "outputs": {}} for jobs in gates.GATES.values() for job in jobs}
        self.needs["BuildAtomUINuget"]["outputs"] = {
            "source_commit": "c1", "manifest_sha256": DIGEST.upper(), "artifact_id": "7", "frameworks": json.dumps(FRAMEWORKS)}
        self.needs["VerifyLibrary"]["outputs"] = {"source_commit": "c1"}
        for tfm in FRAMEWORKS:
            self.diagnostics(tfm)
        self.checks()

    def write(self, name, report):
        path = self.folder / name / "results.json"
        path.parent.mkdir(exist_ok=True)
        path.write_text(json.dumps(report), encoding="utf-8")

    def diagnostics(self, tfm, modes=gates.MODES, digest=DIGEST, name=None):
        self.write(f"PackageDiagnostics-{name or tfm}", {
            "manifestSha256": digest, "results": [{"tfm": tfm, "mode": mode, "sha256": "x"} for mode in modes]})

    def checks(self, digest=DIGEST, **changes):
        self.write("PackageChecks", {"manifestSha256": digest, "results": dict.fromkeys(gates.CHECKS, "passed") | changes})

    def rejected(self, needs=None):
        return {job for job, reasons in gates.problems(needs or self.needs, self.folder).items() if reasons}

    def test_complete_evidence_passes(self):
        self.assertEqual(set(), self.rejected())

    def test_every_job_must_succeed(self):
        for job in self.needs:
            for result in ("failure", "cancelled", "skipped"):
                needs = copy.deepcopy(self.needs)
                needs[job]["result"] = result
                self.assertIn(job, self.rejected(needs))
            needs = copy.deepcopy(self.needs)
            del needs[job]
            self.assertIn(job, self.rejected(needs))

    def test_library_tests_must_cover_the_packaged_commit(self):
        self.needs["VerifyLibrary"]["outputs"]["source_commit"] = "c2"
        self.assertEqual({"VerifyLibrary"}, self.rejected())

    def test_matrix_must_match_exactly_once(self):
        self.diagnostics("net8.0", modes=("build", "trim"))
        self.assertEqual({"VerifyPackageDiagnostics"}, self.rejected())
        self.diagnostics("net8.0", modes=("build", "trim", "trim"))
        self.assertEqual({"VerifyPackageDiagnostics"}, self.rejected())
        self.diagnostics("net8.0")
        self.diagnostics("net8.0", name="again")
        self.assertEqual({"VerifyPackageDiagnostics"}, self.rejected())

    def test_evidence_of_other_packages_is_rejected(self):
        self.diagnostics("net8.0", digest="cd" * 32)
        self.checks(digest="cd" * 32)
        self.assertEqual({"VerifyPackageDiagnostics", "VerifyPackageChecks"}, self.rejected())

    def test_failed_or_unknown_package_check_is_rejected(self):
        self.checks(localization="failed")
        self.assertEqual({"VerifyPackageChecks"}, self.rejected())
        self.checks(other="passed")
        self.assertEqual({"VerifyPackageChecks"}, self.rejected())


if __name__ == "__main__":
    unittest.main()
