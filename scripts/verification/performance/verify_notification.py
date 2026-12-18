#!/usr/bin/env python3
"""Compare the same notification workloads in the control and Gallery measurement hosts."""
import hashlib
import json
import os
import re
import shutil
import subprocess
import sys
import tempfile
import xml.etree.ElementTree as ET
from pathlib import Path

sys.dont_write_bytecode = True
from paired import ROOT, PROJECT, baseline_imports, project_directory, verify_baseline_references
from affected.evidence import companion_hashes, fingerprint, write_json
from affected.performance import BENCHMARK, compare_rounds, runtime_hashes, validate_measurement


def prepare_baseline(temp, profile):
    products = profile["products"]
    baseline_imports(temp, profile["baseline"], products)
    # Each host must bind the historical constructor. Gallery also embeds a startup
    # image that must be generated against the corresponding control manifests.
    props = ET.parse(temp / "base.props")
    targets = ET.parse(temp / "base.targets")
    outputs = props.find("PropertyGroup")
    for project in profile["companionProducts"]:
        name = project["project"]
        condition = f"'$(MSBuildProjectName)' == '{name}'"
        outputs.set("Condition", outputs.get("Condition") + " Or " + condition)
        group = ET.SubElement(props.getroot(), "PropertyGroup", Condition=condition)
        if name == "AtomUIGallery.Desktop":
            # Keep the Gallery's adapted Avalonia.Base in its private output directory.
            ET.SubElement(group, "OutputPathWithoutFramework").text = str(temp / "bin")
        elif name == "AtomUI.GalleryPerformance":
            # Use the same host manifest on both sides. An isolated build can add duplicate
            # Avalonia references. Keep this setting local so the build tasks still get their own manifest.
            ET.SubElement(group, "GenerateDependencyFile").text = "false"
        record = ET.SubElement(targets.getroot(), "Target", Name="RecordInputs_" + name.replace(".", "_"),
                               BeforeTargets="CoreCompile", Condition=condition)
        ET.SubElement(record, "WriteLinesToFile", File=str(temp / f"{name}.references"),
                      Lines="@(ReferencePathWithRefAssemblies->'%(FullPath)')", Overwrite="true")
    props.write(temp / "base.props", encoding="utf-8")

    def link_source(project, relative, source):
        path = temp / relative.name
        path.write_text(source)
        group = ET.SubElement(targets.getroot(), "ItemGroup", Condition=f"'$(MSBuildProjectName)' == '{project}'")
        ET.SubElement(group, "Compile", Remove=relative.as_posix())
        ET.SubElement(group, "Compile", Include=str(path), Link=relative.as_posix())

    # The historical queue owns both managers. Keep the same current message
    # visual and template, dropping only the request slot absent from its old interface.
    relative = Path("Message/MessageCard.cs")
    source = (ROOT / "src/AtomUI.Desktop.Controls" / relative).read_text()
    slot = "object? IFeedbackStackItem.Request { get; set; }"
    if source.count(slot) != 1:
        raise ValueError("Review the historical message card queue contract")
    link_source("AtomUI.Desktop.Controls", relative, source.replace(slot, ""))

    # The historical model and card used different spellings. The state checks
    # also compile into the shared benchmark executable, even during measurement.
    for name in ("NotificationScenarios.cs", "NotificationStateVerification.cs"):
        relative = Path("Suites/Notification") / name
        source = (ROOT / Path(PROJECT).parent / relative).read_text()
        if name == "NotificationScenarios.cs":
            source, count = re.subn(r"\bIsProgressBarEnabled(?=\s*=\s*_isShowProgress\b)", "ShowProgress", source)
            if count != 1:
                raise ValueError("Review the historical Notification progress initializer")
        adapted, count = re.subn(r"\bIsProgressBarEnabled\b", "IsShowProgress", source)
        if not count:
            raise ValueError(f"Review the historical NotificationCard progress references in {name}")
        link_source(BENCHMARK, relative, adapted)
    targets.write(temp / "base.targets", encoding="utf-8")
    # The two headless hosts share their output directory. Match the verification
    # solution order on both sides: Gallery can copy its adapted Avalonia.Base,
    # then AtomUI.Performance resolves the common runtime from the SDK assets.
    return [*products[:-1], *profile["companionProducts"], products[-1]]


def verify_assets(directory, host, expected):
    actual = {**runtime_hashes(directory), **companion_hashes(directory, host)}
    differences = sorted(k for k in actual.keys() | expected.keys() if actual.get(k) != expected.get(k))
    if differences:
        raise ValueError(f"Unexpected runtime assets in {directory}: {differences}")


def build_pair(temp, profile):
    config, framework = profile["configuration"], profile["framework"]
    flags = ["-c", config, "-f", framework, "--nologo", "-v:minimal", "-m:1", "-nr:false"]
    projects = prepare_baseline(temp, profile)
    host = profile["companionProducts"][-1]["project"]
    for project in projects:
        name = project["project"]
        if name in (host, BENCHMARK):
            path = project_directory(project) / (name + ".csproj")
            subprocess.run(["dotnet", "build", str(path), *flags], cwd=ROOT, check=True)
    current = ROOT / ".artifacts/bin" / config / framework
    historical = temp / "bin" / framework
    primary = runtime_hashes(current)
    gallery = companion_hashes(current, host)
    assets = {**primary, **gallery}
    products = {item["project"] + ".dll" for item in projects}
    manifest = host + ".deps.json"
    for asset in assets.keys() - products - {manifest}:
        target = historical / asset
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(current / asset, target)
    built = {}
    for project in projects:
        name = project["project"]
        path = project_directory(project) / (name + ".csproj")
        subprocess.run(["dotnet", "build", str(path), *flags, "--no-restore", "-p:BuildProjectReferences=false",
                        "-p:EmitCompilerGeneratedFiles=false", f"-p:DirectoryBuildPropsPath={temp / 'base.props'}",
                        f"-p:DirectoryBuildTargetsPath={temp / 'base.targets'}"], cwd=ROOT, check=True)
        dll = name + ".dll"
        if name == "AtomUIGallery.Desktop":
            shutil.copy2(temp / "bin" / name / framework / dll, historical / dll)
        built[dll] = hashlib.sha256((historical / dll).read_bytes()).hexdigest()
        if project.get("references"):
            verify_baseline_references(temp, project, config, framework)
    shutil.copy2(current / manifest, historical / manifest)
    verify_assets(historical, host, {**assets, **built})
    return current, historical, primary, gallery, built


def measure_side(profile, directory, path):
    subprocess.run(["dotnet", str(directory / (BENCHMARK + ".dll")), "--suite", profile["suite"],
                    "--count", str(profile["count"]), "--json", str(path)], cwd=ROOT, check=True,
                   stdout=subprocess.DEVNULL, timeout=240)
    batch = path.with_suffix(".stack.json")
    gallery = profile["companionProducts"][-1]["project"]
    subprocess.run(["dotnet", str(directory / (gallery + ".dll")), "--feedback-stack",
                    "--iterations", str(profile["count"]), "--warmup", "5"], cwd=ROOT, check=True,
                   env=dict(os.environ, ATOMUI_FEEDBACK_MEASUREMENT=str(batch)), timeout=240)
    result = json.loads(path.read_text())
    stack = json.loads(batch.read_text())
    if stack["runtime"] != result["runtime"] or (stack["items"], stack["cycles"]) != (24, 20):
        raise ValueError("Unexpected feedback stack workload or runtime")
    for name in ("AtomUI.Controls", "AtomUI.Desktop.Controls"):
        if Path(stack[name]).resolve() != (directory / (name + ".dll")).resolve():
            raise ValueError(f"Gallery loaded the wrong {name} from {stack[name]}")
    result["scenarios"].extend(stack["scenarios"])
    return result


def measure(temp, profile):
    info = subprocess.check_output(["dotnet", "--info"], cwd=ROOT, text=True)
    current, historical, primary, gallery, built = build_pair(temp, profile)
    state = subprocess.check_output(["dotnet", str(current / (BENCHMARK + ".dll")), "--verify-notification-states"],
                                    cwd=ROOT, text=True, timeout=120)
    if "Notification state verification passed." not in state.splitlines():
        raise ValueError("Notification state verification did not report success")
    rounds = []
    for index in range(1, profile["rounds"] + 1):
        pair = {"round": index}
        order = (("baseline", historical), ("candidate", current))
        for side, directory in (order if index % 2 else reversed(order)):
            pair[side] = measure_side(profile, directory, temp / f"round-{index}-{side}.json")
        rounds.append(pair)
    host = profile["companionProducts"][-1]["project"]
    verify_assets(current, host, {**primary, **gallery})
    verify_assets(historical, host, {**primary, **gallery, **built})
    if subprocess.check_output(["dotnet", "--info"], cwd=ROOT, text=True) != info:
        raise ValueError("SDK changed during the comparison")
    companion = {p["project"] + ".dll": built[p["project"] + ".dll"] for p in profile["companionProducts"]}
    return {"profile": profile, "toolchain": fingerprint(info), "sdk": subprocess.check_output(
                ["dotnet", "--version"], cwd=ROOT, text=True).strip(), "stateVerified": True,
            "candidateArtifacts": primary, "companionArtifacts": gallery,
            "baselineCompanion": companion,
            "baselineProducts": {dll: digest for dll, digest in built.items() if dll not in companion},
            "rounds": rounds, "comparison": compare_rounds(profile, rounds)}


if __name__ == "__main__":
    if "ATOMUI_MEASUREMENT_REPORT" not in os.environ:
        sys.exit("Run this verifier via test.py check --id performance-notification")
    policy = json.loads((ROOT / "scripts/verification/test-policy.json").read_text())
    profile = next(item["measurement"] for item in policy["obligations"] if item["id"] == "performance-notification")
    with tempfile.TemporaryDirectory(prefix="atomui-notification-performance-") as folder:
        report = measure(Path(folder), profile)
    validate_measurement(profile, report)
    write_json(Path(os.environ["ATOMUI_MEASUREMENT_REPORT"]), report)
