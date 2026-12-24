"""Decide whether one release run may publish. Reads the job results and the evidence bound to its package manifest."""
import json
import os
from pathlib import Path

MODES = ("build", "trim", "aot")
CHECKS = {"nullability", "initialization", "localization", "template"}
# Each gate lists the jobs that supply its evidence. See docs/engineering/workflows/release-quality-gates.md.
GATES = {
    "G1": ("BuildAtomUINuget", "VerifyLibrary"),
    "G2": ("BuildAtomUINuget",),
    "G3": ("VerifyPackageDiagnostics", "VerifyPackageChecks"),
    "G4": ("BuildAtomUINuget",),
    "G5": ("VerifyPackageDiagnostics", "VerifyPackageChecks"),
    "G6": ("VerifyPackageDiagnostics",),
}


def problems(needs, evidence):
    """Return {job: [reason]} for every missing, failed or foreign result."""
    found = {job: [] for jobs in GATES.values() for job in jobs}
    for job, reasons in found.items():
        result = needs.get(job, {}).get("result", "missing")
        if result != "success":
            reasons.append(f"job result is {result}")
    build = needs.get("BuildAtomUINuget", {}).get("outputs", {})
    commit, digest = build.get("source_commit"), build.get("manifest_sha256", "").lower()
    frameworks = json.loads(build.get("frameworks") or "[]")
    if not (commit and digest and frameworks and build.get("artifact_id")):
        found["BuildAtomUINuget"].append("incomplete release identity")
    if needs.get("VerifyLibrary", {}).get("outputs", {}).get("source_commit") != commit:
        found["VerifyLibrary"].append("tested a different commit")

    cells = []
    reports = sorted(evidence.glob("PackageDiagnostics-*/**/results.json"))
    for path in reports:
        report = json.loads(path.read_text(encoding="utf-8"))
        if (report["manifestSha256"] or "").lower() != digest:
            found["VerifyPackageDiagnostics"].append(f"{path.parent.name} belongs to other packages")
        cells += [(item["tfm"], item["mode"]) for item in report["results"] if "sha256" in item]
    expected = [(tfm, mode) for tfm in frameworks for mode in MODES]
    if sorted(cells) != sorted(expected):
        missing, extra = sorted(set(expected) - set(cells)), len(cells) - len(set(cells) & set(expected))
        found["VerifyPackageDiagnostics"].append(f"incomplete matrix, missing {missing}, {extra} unexpected or repeated")

    reports = sorted(evidence.glob("PackageChecks/**/results.json"))
    if len(reports) != 1:
        found["VerifyPackageChecks"].append(f"expected one report, found {len(reports)}")
    for path in reports:
        report = json.loads(path.read_text(encoding="utf-8"))
        if report["manifestSha256"].lower() != digest:
            found["VerifyPackageChecks"].append("report belongs to other packages")
        passed = {name for name, result in report["results"].items() if result == "passed"}
        if passed != CHECKS or report["results"].keys() != CHECKS:
            found["VerifyPackageChecks"].append(f"not passed: {sorted(CHECKS - passed)}")
    return found


def main():
    needs = json.loads(os.environ["NEEDS"])
    found = problems(needs, Path(os.environ["EVIDENCE"]))
    lines = ["| Gate | Result |", "| --- | --- |"]
    for gate, jobs in GATES.items():
        reasons = [f"{job}: {reason}" for job in jobs for reason in found[job]]
        lines.append(f"| {gate} | {'<br>'.join(reasons) or 'passed'} |")
    build = needs.get("BuildAtomUINuget", {}).get("outputs", {})
    lines += ["", f"Commit `{build.get('source_commit')}`, artifact `{build.get('artifact_id')}`, "
                  f"manifest `sha256:{build.get('manifest_sha256', '').lower()}`"]
    text = "\n".join(lines)
    print(text)
    if summary := os.environ.get("GITHUB_STEP_SUMMARY"):
        with open(summary, "a", encoding="utf-8") as stream:
            stream.write(text + "\n")
    if any(found.values()):
        raise SystemExit("The release gates have not passed.")


if __name__ == "__main__":
    main()
