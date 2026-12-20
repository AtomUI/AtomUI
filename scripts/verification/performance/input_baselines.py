"""Build pinned input controls with today's shared editor, popup and button contracts."""
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import sys
import tempfile

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from performance.paired import (PROJECT, ROOT, baseline_imports, project_directory,
                                verify_baseline_languages, verify_baseline_references)
from affected.evidence import fingerprint, write_json
from affected.performance import BENCHMARK, compare_rounds, failed_scenarios, listview_workload, runtime_hashes


def adapt_inputs(directory, suite):
    """Translate linked C# and AXAML only. Never rename PART names or unrelated cancellation events."""
    names = {}
    edits = {}
    if suite in ("autocomplete", "mentions", "input", "numericupdown"):
        for side in ("Left", "Right"):
            for suffix in ("", "Template"):
                if suite != "numericupdown" or side == "Right":
                    names[f"Content{side}AddOn{suffix}"] = f"Inner{side}Content{suffix}"
    if suite in ("autocomplete", "mentions", "input"):
        names["Lines"] = "PreferredLines"
    if suite in ("autocomplete", "mentions"):
        names["CandidateSelectedItem"] = "ActiveItem"
        edits.update({"_candidateList.Commit ": "_candidateList.Committed ",
                      "_candidateList.Cancel ": "_candidateList.Canceled ",
                      "CandidateList.HandleKeyDown(": "CandidateList.ProcessKeyDown("})
    if suite in ("input", "autocomplete"):
        names["SearchButtonText"] = "SearchButtonContent"
    if suite == "autocomplete":
        names.update(AsyncLoadDebounce="QueryDelay", MinimumPrefixLength="MinQueryLength")
        edits.update({"StyledProperty<string?> SearchButtonTextProperty": "StyledProperty<object?> SearchButtonTextProperty",
                      "public string? SearchButtonText": "public object? SearchButtonText"})
    if suite == "form":
        # The old switch hid labels. Keep its propagation and invert only the public setter used by the host.
        names["IsShowItemDeleteButton"] = "IsDeleteButtonVisible"
        edits["public bool IsHideItemLabel\n"] = (
            "public bool IsLabelVisible { get => !IsHideItemLabel; set => IsHideItemLabel = !value; }\n"
            "    public bool IsHideItemLabel\n")
    if suite == "input":
        names["UnCheckedIcon"] = "UncheckedIcon"
    if suite == "numericupdown":
        names.update(IsShowHandle="IsButtonSpinnerVisible", IsHandleFloatable="IsButtonSpinnerFloatable")
        edits.update({"StyledProperty<double> SpinnerHandleWidthProperty": "StyledProperty<double?> SpinnerHandleWidthProperty",
                      "internal double SpinnerHandleWidth": "internal double? SpinnerHandleWidth"})
        # The current Gallery assigns an icon template and styles the suffix group separately.
        # Keep the historical eager icon creation and both spinner layouts.
        edits.update({
            'Classes.semantic-suffix="True"': 'Classes.semantic-suffix-group="True"',
            'Name="PART_InnerRightContentPresenter"': 'Name="PART_InnerRightContentPresenter" Classes.semantic-suffix="True"',
            'public PathIcon? ClearIcon\n': (
                'public IIconTemplate? ClearIconTemplate { get; set; }\n    public PathIcon? ClearIcon\n'),
            'SetCurrentValue(ClearIconProperty, new CloseCircleFilled());':
                'SetCurrentValue(ClearIconProperty, ClearIconTemplate?.Build() ?? new CloseCircleFilled());'
        })
    pattern = re.compile(r"\b(" + "|".join(map(re.escape, names)) + r")(?=Property\b|\b)")
    used = set()
    for path in directory.rglob("*"):
        if path.suffix not in (".cs", ".axaml"):
            continue
        old = source = path.read_text()
        for key, value in edits.items():
            if suite == "form" and path.name != "Form.cs":
                continue
            if key in source:
                used.add(key)
                source = source.replace(key, value)
        if names:
            used.update(pattern.findall(source))
            source = pattern.sub(lambda match: names[match[0]], source)
        if old != source:
            path.write_text(source)
    missing = (names.keys() | edits.keys()) - used
    if missing:
        raise ValueError(f"Review unused {suite} baseline mappings: {sorted(missing)}")


def prepare(temp, profile):
    languages = baseline_imports(temp, profile["baseline"], profile["products"])
    adapt_inputs(temp / "inputs/src/AtomUI.Desktop.Controls", profile["suite"])
    return languages


def build_pair(temp, profile, prepare_inputs=prepare):
    config, framework = profile["configuration"], profile["framework"]
    flags = ["-c", config, "-f", framework, "--nologo", "-v:minimal", "-m:1", "-nr:false"]
    languages = prepare_inputs(temp, profile)
    companions = profile.get("companionProducts", [])
    for project in companions:
        name = project["project"]
        subprocess.run(["dotnet", "build", str(project_directory(project) / (name + ".csproj")), *flags],
                       cwd=ROOT, check=True)
    subprocess.run(["dotnet", "build", PROJECT, *flags], cwd=ROOT, check=True)
    current = ROOT / ".artifacts/bin" / config / framework
    # Mirror runtime assets at equal-length paths. Debug symbols and unrelated projects in the
    # shared output directory must not affect only one side of a stack trace or binding diagnostic.
    output = temp / "bin" / framework
    baseline = temp / "old" / framework
    candidate = temp / "new" / framework
    projects = profile["products"] + companions
    products = {p["project"] + ".dll" for p in projects}
    hosts = [BENCHMARK, *(p["project"] for p in companions)]
    assets = {k: v for host in hosts for k, v in runtime_hashes(current, host).items()}
    for item in assets.keys() - products:
        target = output / item
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(current / item, target)
    built = {}
    for project in projects:
        name = project["project"]
        path = project_directory(project) / (name + ".csproj")
        subprocess.run(["dotnet", "build", str(path), *flags, "--no-restore", "-p:BuildProjectReferences=false",
                        "-p:EmitCompilerGeneratedFiles=false", f"-p:DirectoryBuildPropsPath={temp / 'base.props'}",
                        f"-p:DirectoryBuildTargetsPath={temp / 'base.targets'}"], cwd=ROOT, check=True)
        dll = name + ".dll"
        built[dll] = hashlib.sha256((output / dll).read_bytes()).hexdigest()
        if project.get("references"):
            verify_baseline_references(temp, project, config, framework)
        if name in languages:
            verify_baseline_languages(temp, name, languages[name])

    for directory, source in ((candidate, current), (baseline, output)):
        for item in assets:
            target = directory / item
            target.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(source / item, target)

    def verify_assets():
        for folder, expected in ((current, assets), (candidate, assets), (baseline, {**assets, **built})):
            actual = {k: v for host in hosts for k, v in runtime_hashes(folder, host).items()}
            if actual != expected:
                changed = sorted(k for k in actual.keys() | expected.keys() if actual.get(k) != expected.get(k))
                raise ValueError(f"Unexpected runtime assets in {folder}: {changed}")

    verify_assets()
    return baseline, candidate, built, verify_assets


def sample(temp, directory, profile, label):
    rows = []
    runtime = None
    jobs = []
    for suite in profile.get("suites", [profile["suite"]]):
        if suite in profile.get("isolatedSuites", []):
            # Palette views leave queued work that can otherwise be charged to the next scenario.
            jobs.extend((suite, name.split("/", 1)[1]) for name in profile["scenarios"] if name.startswith(suite + "/"))
        else:
            jobs.append((suite, None))
    for index, (suite, scenario) in enumerate(jobs):
        path = temp / f"{label}-{index}-{suite}.json"
        command = ["dotnet", str(directory / (BENCHMARK + ".dll")), "--suite", suite,
                   "--count", str(profile["count"]), "--json", str(path)]
        if "frameProtocol" in profile:
            command.append("--input-fixed-frames")
        if scenario is not None:
            command.extend(["--input-scenario", scenario])
        subprocess.run(command, cwd=ROOT, check=True, stdout=subprocess.DEVNULL, timeout=300)
        data = json.loads(path.read_text())
        if scenario is not None and [row["name"] for row in data["scenarios"]] != [scenario]:
            raise ValueError("Wrong isolated scenario: " + scenario)
        if data.get("frameProtocol") != profile.get("frameProtocol"):
            raise ValueError("Wrong frame protocol for " + suite)
        if (data["version"] != 1 or data["suite"] != suite or not data["runtime"] or
                (runtime is not None and data["runtime"] != runtime)):
            raise ValueError("Unexpected runtime, format or suite: " + label)
        runtime = data["runtime"]
        for row in data["scenarios"]:
            if "suites" in profile:
                row["name"] = suite + "/" + row["name"]
            rows.append(row)
    result = {"suite": profile["suite"], "version": 1, "runtime": runtime, "scenarios": rows}
    if "frameProtocol" in profile:
        result["frameProtocol"] = profile["frameProtocol"]
    return result


def verify_frames(profile, rounds):
    if "frameProtocol" not in profile:
        return
    shapes = {}
    for pair in rounds:
        for side in ("baseline", "candidate"):
            if pair[side].get("frameProtocol") != profile["frameProtocol"]:
                raise ValueError("Missing fixed input frame protocol")
            for row in pair[side]["scenarios"]:
                work = listview_workload(profile, row)
                if shapes.setdefault(row["name"], work) != work:
                    raise ValueError("Unmatched input layout or rendered batches: " + row["name"])


def measure(profile, temp, prepare_inputs=prepare, companion_check=None):
    info = subprocess.check_output(["dotnet", "--info"], cwd=ROOT, text=True)
    baseline, candidate, built, verify_assets = build_pair(temp, profile, prepare_inputs)
    control = profile.get("stateControl", profile["control"])
    checks = profile.get("stateChecks", {"--verify-" + profile["suite"] + "-states": control + " state verification passed."})
    for folder in ((baseline, candidate) if companion_check else (candidate,)):
        state = subprocess.check_output(["dotnet", str(folder / (BENCHMARK + ".dll")), *checks], cwd=ROOT, text=True)
        if not checks or not all(value in state.splitlines() for value in checks.values()):
            raise ValueError(f"Incomplete {control} state verification in {folder}")
    extra = companion_check(temp, profile, baseline, candidate, built) if companion_check else {}
    rounds = []
    for number in range(1, profile["rounds"] + 1):
        pair = {"round": number}
        order = [("baseline", baseline), ("candidate", candidate)]
        for side, folder in (order if number % 2 else reversed(order)):
            pair[side] = sample(temp, folder, profile, f"round-{number}-{side}")
        rounds.append(pair)
    verify_assets()
    verify_frames(profile, rounds)
    if subprocess.check_output(["dotnet", "--info"], cwd=ROOT, text=True) != info:
        raise ValueError("Toolchain changed during comparison")
    products = {p["project"] + ".dll" for p in profile["products"]}
    return {"profile": profile, "sdk": subprocess.check_output(["dotnet", "--version"], cwd=ROOT, text=True).strip(),
            "toolchain": fingerprint(info), "candidateArtifacts": runtime_hashes(candidate),
            "baselineProducts": {key: built[key] for key in products}, "stateVerified": True, "stateChecks": checks,
            "rounds": rounds, "comparison": compare_rounds(profile, rounds), **extra}


def run(suite, prepare_inputs=prepare, companion_check=None):
    target = os.environ.get("ATOMUI_MEASUREMENT_REPORT")
    if not target:
        sys.exit("Run via test.py check --id performance-" + suite)
    policy = json.loads((ROOT / "scripts/verification/test-policy.json").read_text())
    profile = next(o["measurement"] for o in policy["obligations"] if o["id"] == "performance-" + suite)
    if profile.get("configurations"):
        config = os.environ.get("ATOMUI_MEASUREMENT_CONFIGURATION", profile["configuration"])
        if config not in profile["configurations"]:
            raise ValueError("Unregistered configuration: " + config)
        profile["configuration"] = config
    with tempfile.TemporaryDirectory(prefix="atomui-" + suite + "-") as directory:
        report = measure(profile, Path(directory), prepare_inputs, companion_check)
    write_json(Path(target), report)
    failures = failed_scenarios(profile, report["comparison"])
    if failures:
        sys.exit("Allocation regression: " + json.dumps(failures, sort_keys=True))
