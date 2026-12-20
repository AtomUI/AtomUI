"""Drive the native desktop lifecycle suite and check measured rows against the product inventory."""
import argparse
from collections import Counter
import json
import os
from pathlib import Path
import subprocess
import sys
import tempfile

ROOT = Path(__file__).resolve().parents[2]
PROJECT = "AtomUI.ResourceLifecycle.Tests"
PROJECT_DIR = ROOT / "tests" / PROJECT
DEFAULT_THEME = "AntDesign.Light.Normal"
SUITES = ("startup", "controls", "windows", "themes", "owners", "stress", "self-test")


def entries(lines):
    for line in lines:
        if line.startswith("RL "):
            event = json.loads(line[3:])
            yield event["kind"], event["data"]


def build():
    subprocess.run(["dotnet", "build", str(PROJECT_DIR), "-c", "Release", "--nologo", "-v:q"],
                   cwd=ROOT, check=True)
    target = subprocess.check_output(
        ["dotnet", "msbuild", str(PROJECT_DIR), "-nologo", "-p:Configuration=Release", "-getProperty:TargetPath"],
        cwd=ROOT, text=True).strip()
    executable = Path(target).resolve().with_suffix(".exe" if os.name == "nt" else "")
    if ROOT not in executable.parents or not executable.is_file():
        raise RuntimeError(f"Missing workspace executable: {executable}")
    return executable


def inventory(executable):
    raw = subprocess.check_output([str(executable), "inventory"], text=True, cwd=ROOT)
    [result] = [event for kind, event in entries(raw.splitlines()) if kind == "inventory"]
    names = [record["type"] for record in result["types"]]
    if not names or len(set(names)) != len(names):
        raise ValueError("Empty or ambiguous product type inventory")
    if not result["variants"] or len(set(result["variants"])) != len(result["variants"]):
        raise ValueError("Empty or duplicate variant list")
    validate_participants(result)
    return result


def validate_participants(plan):
    """Each public non-icon control needs a dedicated scenario, even if owned by another control."""
    types = {t["type"]: t for t in plan["types"]}
    participants, owners, scenarios = set(), set(), set()
    for name, record in types.items():
        if record["paths"]["startup"]:
            owners.add(name)
        for spec in record["paths"]["owner"]:
            identity = (name, spec["path"])
            if identity in scenarios:
                raise ValueError(f"Duplicate scenario: {identity}")
            owners.add(name)
            scenarios.add(identity)
            participants.update(spec["participants"])
    missing = {name for name, t in types.items() if t["visible"] and t["assembly"] != "AtomUI.Icons.AntDesign"}
    missing -= owners
    unknown = participants - types.keys()
    if missing or unknown:
        raise ValueError(f"Review missing controls {sorted(missing)} or unknown participants {sorted(unknown)}")


def matching(target, selected):
    simple = target.rsplit(".", 1)[-1]
    return selected in ("*", target, simple, simple.partition("`")[0])


def expected_paths(plan, mode, selected):
    paths = set()
    for record in plan["types"]:
        target, spec = record["type"], record["paths"]
        if mode == "startup":
            paths.update((target, name) for name in spec["startup"])
        if mode in ("controls", "windows", "themes", "stress"):
            icons = record["assembly"] == "AtomUI.Icons.AntDesign"
            if matching(target, selected) or selected == ("icons" if icons else "widgets"):
                key = mode if mode in ("windows", "themes") else "basic"
                paths.update((target, name) for name in spec[key])
        if mode == "owners":
            for scenario in spec["owner"]:
                if (matching(target, selected) or selected in (scenario["path"], scenario["group"]) or
                        any(matching(part, selected) for part in scenario["participants"]) or
                        selected == ("isolated" if scenario["isolated"] else "regular")):
                    paths.add((target, scenario["path"]))
    return paths


def audit(plan, events, mode, selected, themes, repeats, executable=None):
    expected = expected_paths(plan, mode, selected)
    required = {(t["type"], s["path"]): [s.get("subject", t["type"]), *s["participants"]] for t in plan["types"]
                for s in t["paths"].get("owner", [])}
    paths = Counter()
    coverage = set()
    actual_variants = []
    started = []
    failures, gaps = [], []
    releases = []
    hosts, calibrations, ends = [], [], []
    for kind, data in events:
        if kind == "host":
            hosts.append(data)
        elif kind == "calibration":
            calibrations.append(data)
        elif kind == "end":
            ends.append(data)
        elif kind == "variant":
            if data.get("Fingerprint") is not None:
                started.append(data["Variant"])
        elif kind == "end-variant":
            actual_variants.append(data["Variant"])
        elif kind == "error":
            gaps.append(data["error"])
        elif kind == "after-release":
            releases.append(data)
        elif kind == "case":
            evidence = data["evidence"]
            key = (data["Variant"], evidence["id"], evidence["path"], evidence["iteration"])
            paths[key] += 1
            coverage.update(evidence["observed"])
            coverage.update(name for name, count in (evidence.get("leases") or {}).items() if count > 0)
            # Inventory keys for open generics name the definition. Count a closed instance
            # only when the scenario's declared concrete subject was actually observed.
            if mode == "owners" and "`" in key[1]:
                subjects = required.get((key[1], key[2]))
                if subjects and subjects[0].startswith(key[1] + "[") and evidence["observed"].get(subjects[0], 0):
                    coverage.add(key[1])
            if not data["passed"] or evidence["errors"] or (mode != "stress" and evidence["alive"]):
                failures.append([key, evidence["errors"], sum(evidence["alive"].values())])
            if not evidence["observed"] or (mode != "stress" and len(evidence["rounds"]) != 4):
                gaps.append(f"Missing measurements: {key}")
            if mode == "themes" and (evidence.get("State") not in plan["variants"] or evidence["State"] == key[0]):
                gaps.append(f"Missing alternate theme: {key}")
            participants = required.get((key[1], key[2]), []) if mode == "owners" else [key[1]]
            for participant in participants:
                if evidence["observed"].get(participant, 0) < 1:
                    gaps.append(f"Missing participant {participant}: {key}")
    if (len(hosts) != 1 or not hosts[0].get("window") or hosts[0]["mode"] != mode or
            hosts[0]["Filter"] != selected or hosts[0]["Repeats"] != repeats):
        gaps.append("Missing native host identity")
    elif executable and Path(hosts[0]["binary"]).resolve() != executable:
        gaps.append("Unexpected executable path")
    if (len(calibrations) != 1 or len(calibrations[0]["free"]) != 4 or len(calibrations[0]["kept"]) != 8 or
            (calibrations[0]["free"][-1], calibrations[0]["kept"][3],
             calibrations[0]["kept"][-1]) != (0, 1, 0)):
        gaps.append("Collector calibration failed")
    if mode == "startup":
        themes = ["startup"]
    elif started != themes or actual_variants != themes:
        gaps.append("Missing, duplicate or unexpected theme completions")
    keys = {(theme, target, path, iteration) for theme in themes for target, path in expected
            for iteration in range(repeats)}
    missing = keys - paths.keys()
    unexpected = paths.keys() - keys
    duplicates = [key for key, count in paths.items() if count > 1]
    if not keys and mode != "self-test":
        gaps.append("No applicable paths selected")
    if len(ends) != 1 or ends[0]["Count"] != sum(paths.values()) or ends[0]["Failures"] != len(failures):
        gaps.append("Missing or inconsistent completion record")
    status = 1 if failures else 2 if gaps or missing or unexpected or duplicates else 0
    return dict(status=status, planned=len(keys), measured=len(keys & paths.keys()), failures=failures,
                missing=sorted(missing), unexpected=sorted(unexpected), duplicates=duplicates,
                gaps=gaps, observed=sorted(coverage), host=hosts, after_release=releases)


def execute(executable, plan, args, folder, mode, selected, isolated_theme=None):
    theme = DEFAULT_THEME if mode in ("startup", "self-test") else isolated_theme or args.variant
    themes = plan["variants"] if theme == "*" else [theme]
    if not set(themes) <= set(plan["variants"]):
        raise ValueError(f"Unknown theme: {theme}")
    repeats = 1 if mode in ("startup", "self-test") else args.repeat
    command = [str(executable), mode, theme, selected, str(repeats)]
    if mode == "windows" and selected == "icons" and args.icon_batch:
        command.append(str(args.icon_batch))
    tag = mode + ("-" + selected if selected in ("isolated", "regular", "widgets", "icons") else "")
    if isolated_theme:
        tag += "-" + isolated_theme
    target = folder / (tag + ".log")
    print(f"Running {command}", flush=True)
    with target.open("x", encoding="utf-8") as output:
        try:
            rc = subprocess.run(command, cwd=ROOT, stdout=output, stderr=subprocess.STDOUT,
                                timeout=args.timeout).returncode
        except subprocess.TimeoutExpired:
            rc = 3
    with target.open(encoding="utf-8", errors="replace") as source:
        report = audit(plan, entries(source), mode, selected, themes, repeats, executable)
    if mode == "windows" and selected == "icons" and any(
            host.get("IconBatch") != (args.icon_batch or 160) for host in report["host"]):
        report["status"] = 3
        report["gaps"].append("Unexpected icon batch size")
    if rc not in (0, 1, 2) or (rc and not report["status"]):
        report["status"] = 3
        report["gaps"].append(f"Process exit: {rc}")
    report["command"] = command
    report["selected"] = selected
    (folder / (tag + ".json")).write_text(json.dumps(report, indent=2), encoding="utf-8")
    outcome = ("passed", "assertion failure", "incomplete evidence", "execution failed")[report["status"]]
    if mode == "self-test":
        print(f"Native collector calibration {outcome}, {len(report['gaps'])} evidence gaps", flush=True)
        return report
    print(f"{tag} {outcome}, {report['measured']}/{report['planned']} measured, "
          f"{len(report['failures'])} failed assertions, {len(report['missing'])} missing, "
          f"{len(report['gaps'])} evidence gaps", flush=True)
    return report


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("suite", choices=(*SUITES, "inventory", "all"))
    parser.add_argument("--variant", default=DEFAULT_THEME, help="Exact variant key or '*' for all variants")
    parser.add_argument("--select", default="*", help="Full control type, owner path, widgets or icons")
    parser.add_argument("--repeat", type=int, default=1)
    parser.add_argument("--icon-batch", type=int, help="Icons per native window in windows --select icons (default 160)")
    parser.add_argument("--timeout", type=int, default=7200, help="Watchdog seconds per process")
    parser.add_argument("--output", type=Path, help="Parent directory outside the checkout for transient evidence")
    args = parser.parse_args()
    if args.icon_batch is not None and (args.suite != "windows" or args.select != "icons" or args.icon_batch < 1):
        parser.error("--icon-batch requires windows --select icons and a positive batch size")
    if args.repeat < 1 or args.timeout < 1 or (args.suite in ("all", "startup", "self-test", "inventory") and args.select != "*"):
        parser.error("Positive budgets required. Use a specific suite when selecting a control.")
    parent = (args.output or Path(tempfile.gettempdir())).resolve()
    if ROOT == parent or ROOT in parent.parents:
        parser.error("Output must be outside the repository")
    executable = build()
    plan = inventory(executable)
    if args.suite == "inventory":
        print(json.dumps(plan, indent=2))
        return 0
    parent.mkdir(parents=True, exist_ok=True)
    folder = Path(tempfile.mkdtemp(prefix="atomui-lifecycle-", dir=parent))
    print(f"Private transient evidence {folder}", flush=True)
    (folder / "plan.json").write_text(json.dumps(plan), encoding="utf-8")
    suites = [s for s in SUITES if s != "self-test"] if args.suite == "all" else [args.suite]
    reports = []
    for mode in suites:
        # An animated icon batch or a live dialog teardown can stop the native renderer.
        groups = {"windows": ("widgets", "icons"), "owners": ("regular", "isolated")}
        selections = groups.get(mode, ["*"]) if args.select == "*" else [args.select]
        for selected in selections:
            if mode == "owners" and selected == "isolated" and args.variant == "*":
                for theme in plan["variants"]:
                    reports.append(execute(executable, plan, args, folder, mode, selected, theme))
            else:
                reports.append(execute(executable, plan, args, folder, mode, selected))
    statuses = {r["status"] for r in reports}
    if args.suite == "all":
        observed = set().union(*(r["observed"] for r in reports))
        missing = [t["type"] for t in plan["types"] if t["type"] not in observed]
        (folder / "unobserved.json").write_text(json.dumps(missing, indent=2), encoding="utf-8")
        print(f"Unobserved product types {len(missing)}")
        if missing:
            statuses.add(2)
    return next(code for code in (3, 1, 2, 0) if code in statuses)


if __name__ == "__main__":
    sys.exit(main())
