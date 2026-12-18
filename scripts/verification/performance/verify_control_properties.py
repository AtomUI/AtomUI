#!/usr/bin/env python3
"""Measure all suites consuming the migrated Boolean properties against the original control contracts."""
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import sys
import tempfile
import xml.etree.ElementTree as ET

sys.dont_write_bytecode = True
from paired import ROOT, PROJECT, baseline_imports, project_directory, verify_baseline_references
from affected.evidence import fingerprint, write_json
from affected.performance import BENCHMARK, compare_rounds, runtime_hashes, validate_measurement


def prepare_inputs(temp, profile):
    # Keep the same behavior assertions and scenario definitions on each side.
    # The historical compiler must see the old member names only in the corresponding tool sources.
    baseline_imports(temp, profile["baseline"], profile["products"])
    targets = ET.parse(temp / "base.targets")
    condition = f"'$(MSBuildProjectName)' == '{BENCHMARK}'"
    # A separate host build can list package-provided Avalonia assemblies again as
    # file references. Both hosts must run with the same resolved dependency graph.
    host = ET.SubElement(targets.getroot(), "PropertyGroup", Condition=condition)
    ET.SubElement(host, "GenerateDependencyFile").text = "false"
    items = ET.SubElement(targets.getroot(), "ItemGroup", Condition=condition)
    aliases = profile["historicalNames"]
    pattern = re.compile(r"\b(" + "|".join(map(re.escape, aliases)) + r")(?=Property\b|\b)")
    seen = set()
    # The host also compiles unmeasured suites. Translate the AvatarGroup overflow names
    # and the old Mentions completion call only in the historical build.
    suites = Path(PROJECT).parent / "Suites"
    avatar = suites / "Avatar/AvatarScenarios.cs"
    calendar = suites / "Calendar/CalendarScenarios.cs"
    mentions = suites / "Mentions/MentionsStateVerification.cs"
    for path in [*profile["coverage"], avatar.as_posix(), mentions.as_posix()]:
        if not path.endswith(".cs"):
            continue
        relative = Path(path).relative_to(Path(PROJECT).parent).as_posix()
        source = (ROOT / path).read_text()
        seen.update(pattern.findall(source))
        historical = source
        if "PopupHostMode" in source:
            # The old workload requests an overlay with true and a native popup with false.
            historical = historical.replace("using PopupHostMode = AtomUI.Desktop.Controls.PopupHostMode;\n", "")
            historical = historical.replace(" ? PopupHostMode.Overlay : PopupHostMode.Native", "")
            historical = historical.replace("PopupHostMode.Overlay", "true").replace("PopupHostMode.Native", "false")
        historical = pattern.sub(lambda match: aliases[match[0]], historical)
        if Path(path) == calendar:
            # The historical Calendar took a Boolean. Preserve both layouts and the scenario inputs.
            historical, count = re.subn(
                r"\bPresentation\s*= fullscreen \? DateViewerPresentation\.Content : DateViewerPresentation\.Compact,",
                "Fullscreen = fullscreen,", historical)
            if count != 1:
                raise ValueError("Unexpected Calendar presentation mapping in the benchmark host")
        if Path(path) == mentions:
            call = "mentions.PopulateComplete(request, CreateMentionOptions());"
            if source.count(call) != 1:
                raise ValueError("Unexpected Mentions completion call in the benchmark host")
            historical = historical.replace(call, "mentions.OptionsSource = CreateMentionOptions(); mentions.PopulateComplete();")
        if historical == source:
            continue
        linked = temp / "benchmark" / relative
        linked.parent.mkdir(parents=True, exist_ok=True)
        linked.write_text(historical)
        ET.SubElement(items, "Compile", Remove=relative)
        ET.SubElement(items, "Compile", Include=str(linked), Link=relative)
    if seen != set(aliases):
        raise ValueError(f"Unused benchmark mappings: {sorted(set(aliases) - seen)}")
    targets.write(temp / "base.targets", encoding="utf-8")


def build(temp, profile):
    config, framework = profile["configuration"], profile["framework"]
    flags = ["-c", config, "-f", framework, "-m:1", "-nr:false", "--nologo", "-v:minimal"]
    prepare_inputs(temp, profile)
    subprocess.run(["dotnet", "build", PROJECT, *flags], cwd=ROOT, check=True)
    current = ROOT / ".artifacts/bin" / config / framework
    historical = temp / "bin" / framework
    assets = runtime_hashes(current)
    products = {item["project"] + ".dll" for item in profile["products"]}
    manifest = BENCHMARK + ".deps.json"
    for name in assets.keys() - products - {manifest}:
        dest = historical / name
        dest.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(current / name, dest)
    built = {}
    for project in profile["products"]:
        name = project["project"]
        path = project_directory(project) / (name + ".csproj")
        subprocess.run(["dotnet", "build", str(path), *flags, "--no-restore", "-p:BuildProjectReferences=false",
                        "-p:EmitCompilerGeneratedFiles=false", f"-p:DirectoryBuildPropsPath={temp / 'base.props'}",
                        f"-p:DirectoryBuildTargetsPath={temp / 'base.targets'}"], cwd=ROOT, check=True)
        dll = name + ".dll"
        built[dll] = hashlib.sha256((historical / dll).read_bytes()).hexdigest()
        if project.get("references"):
            verify_baseline_references(temp, project, config, framework)
    shutil.copy2(current / manifest, historical / manifest)
    if runtime_hashes(historical) != {**assets, **built}:
        raise ValueError("Unexpected runtime dependency or replaced historical assembly")
    return current, historical, assets, built


def run_side(temp, directory, profile, label):
    rows = []
    runtime = None
    for suite in profile["suites"]:
        path = temp / f"{label}-{suite}.json"
        subprocess.run(["dotnet", str(directory / (BENCHMARK + ".dll")), "--suite", suite,
                        "--count", str(profile["count"]), "--json", str(path)],
                       cwd=ROOT, stdout=subprocess.DEVNULL, check=True, timeout=300)
        data = json.loads(path.read_text())
        if (data["version"] != 1 or data["suite"] != suite or not data["runtime"] or
                (runtime is not None and runtime != data["runtime"])):
            raise ValueError(f"Wrong suite, format or runtime for {label}/{suite}")
        runtime = data["runtime"]
        rows.extend(data["scenarios"])
    return {"version": 1, "suite": profile["suite"], "runtime": runtime, "scenarios": rows}


def measure(temp, profile):
    info = subprocess.check_output(["dotnet", "--info"], cwd=ROOT, text=True)
    current, historical, assets, built = build(temp, profile)
    for suite, control in profile["suites"].items():
        flag = "flyout" if suite == "flyouts" else suite
        result = subprocess.check_output(["dotnet", str(current / (BENCHMARK + ".dll")), f"--verify-{flag}-states"],
                                         cwd=ROOT, text=True, timeout=1500)
        if f"{control} state verification passed." not in result.splitlines():
            raise ValueError(f"No positive state check for {suite}")
    rounds = []
    for number in range(1, profile["rounds"] + 1):
        pair = {"round": number}
        order = (("baseline", historical), ("candidate", current))
        for side, directory in (order if number % 2 else reversed(order)):
            pair[side] = run_side(temp, directory, profile, f"round-{number}-{side}")
        rounds.append(pair)
    if runtime_hashes(current) != assets or runtime_hashes(historical) != {**assets, **built}:
        raise ValueError("Measured assemblies changed")
    if subprocess.check_output(["dotnet", "--info"], cwd=ROOT, text=True) != info:
        raise ValueError("SDK changed during comparison")
    return {"profile": profile, "toolchain": fingerprint(info), "sdk": subprocess.check_output(
                ["dotnet", "--version"], cwd=ROOT, text=True).strip(), "stateVerified": True,
            "candidateArtifacts": assets, "baselineProducts": built, "rounds": rounds,
            "comparison": compare_rounds(profile, rounds)}


if __name__ == "__main__":
    if "ATOMUI_MEASUREMENT_REPORT" not in os.environ:
        sys.exit("Run via test.py check --id performance-control-properties")
    policy = json.loads((ROOT / "scripts/verification/test-policy.json").read_text())
    profile = next(o["measurement"] for o in policy["obligations"] if o["id"] == "performance-control-properties")
    with tempfile.TemporaryDirectory(prefix="atomui-properties-") as folder:
        report = measure(Path(folder), profile)
    validate_measurement(profile, report)
    write_json(Path(os.environ["ATOMUI_MEASUREMENT_REPORT"]), report)
