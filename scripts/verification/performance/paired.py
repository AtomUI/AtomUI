"""Build historical control sources against current dependencies and measure both with the same host."""
import json
import os
import shutil
import subprocess
import sys
import tempfile
import xml.etree.ElementTree as ET
from pathlib import Path

sys.dont_write_bytecode = True
ROOT = Path(__file__).resolve().parents[3]
sys.path.insert(0, str(ROOT / "scripts/verification"))
from affected.evidence import fingerprint, write_json
from affected.performance import BENCHMARK, PRODUCTS, compare_rounds, runtime_hashes

PROJECT = "tools/performances/AtomUI.Performance/AtomUI.Performance.csproj"


def git(*args):
    return subprocess.check_output(["git", *args], cwd=ROOT)


def file_list(data):
    return [os.fsdecode(item) for item in data.split(b"\0") if item]


def baseline_imports(temp, baseline, control, projects):
    # Import the normal repository build first. Override only changed control compiler and AXAML inputs;
    # Link preserves the logical resource path of historical AXAML stored outside the checkout.
    try:
        resolved = git("rev-parse", "--verify", baseline + "^{commit}").decode().strip()
    except subprocess.CalledProcessError as error:
        raise ValueError("Performance baseline commit is unavailable locally: " + baseline) from error
    if resolved != baseline:
        raise ValueError("The performance baseline must be a full commit SHA")
    props = ET.Element("Project")
    ET.SubElement(props, "Import", Project=str(ROOT / "Directory.Build.props"))
    condition = " Or ".join(f"'$(MSBuildProjectName)' == '{name}'" for name in projects)
    group = ET.SubElement(props, "PropertyGroup", Condition=condition)
    ET.SubElement(group, "OutputPath").text = str(temp / "bin")
    ET.SubElement(group, "IntermediateOutputPath").text = str(temp / "obj/$(MSBuildProjectName)/$(Configuration)") + "/"

    targets = ET.Element("Project")
    ET.SubElement(targets, "Import", Project=str(ROOT / "Directory.Build.targets"))
    for product in projects:
        project_dir = Path("src") / product
        scope = (project_dir / control).as_posix()
        changed = set(file_list(git("diff", "--no-renames", "--name-only", "-z", baseline, "--", scope)))
        changed.update(file_list(git("ls-files", "--others", "--exclude-standard", "-z", "--", scope)))
        originals = set(file_list(git("ls-tree", "-r", "--name-only", "-z", baseline, "--", scope)))
        inputs = ET.SubElement(targets, "ItemGroup", Condition=f"'$(MSBuildProjectName)' == '{product}'")
        for path in sorted(changed):
            item = {".cs": "Compile", ".axaml": "AvaloniaXaml"}.get(Path(path).suffix)
            if item is None:
                raise ValueError("Unmapped baseline input: " + path)
            relative = Path(path).relative_to(project_dir).as_posix()
            ET.SubElement(inputs, item, Remove=relative)
            if path in originals:
                original = temp / "inputs" / path
                original.parent.mkdir(parents=True, exist_ok=True)
                original.write_bytes(git("show", baseline + ":" + path))
                ET.SubElement(inputs, item, Include=str(original), Link=relative)
    for name, xml in (("base.props", props), ("base.targets", targets)):
        ET.ElementTree(xml).write(temp / name, encoding="utf-8", xml_declaration=True)


def measure(profile, temp):
    suite = profile["suite"]
    control = suite.capitalize()
    projects = PRODUCTS[suite]
    config, framework = profile["configuration"], profile["framework"]
    build = ["--configuration", config, "--framework", framework, "--nologo", "--verbosity", "minimal", "-m:1", "-nr:false"]
    baseline_imports(temp, profile["baseline"], control, projects)
    info = subprocess.check_output(["dotnet", "--info"], cwd=ROOT, text=True)
    subprocess.run(["dotnet", "build", PROJECT, *build], cwd=ROOT, check=True)
    candidate = ROOT / ".artifacts/bin" / config / framework
    assets = runtime_hashes(candidate)
    baseline = temp / "bin" / framework
    products = {name + ".dll" for name in projects}
    # Leave baseline products absent until the historical sources have actually been built.
    for name in assets.keys() - products:
        dest = baseline / name
        dest.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(candidate / name, dest)
    for name in projects:
        subprocess.run(["dotnet", "build", f"src/{name}/{name}.csproj", *build, "--no-restore",
                        "-p:BuildProjectReferences=false", f"-p:DirectoryBuildPropsPath={temp / 'base.props'}",
                        f"-p:DirectoryBuildTargetsPath={temp / 'base.targets'}"], cwd=ROOT, check=True)

    baseline_assets = runtime_hashes(baseline)
    if baseline_assets.keys() != assets.keys() or any(baseline_assets[n] != assets[n] for n in assets.keys() - products):
        raise ValueError("Benchmark host or runtime dependencies differ between the two sides")
    state = subprocess.check_output(["dotnet", str(candidate / (BENCHMARK + ".dll")), f"--verify-{suite}-states"], cwd=ROOT, text=True)
    if f"{control} state verification passed." not in state.splitlines():
        raise ValueError(f"Candidate {control} state verification produced no passing evidence")

    rounds = []
    for number in range(1, profile["rounds"] + 1):
        pair = {"round": number}
        order = [("baseline", baseline), ("candidate", candidate)]
        for side, directory in (order if number % 2 else reversed(order)):
            path = temp / f"round-{number}-{side}.json"
            subprocess.run(["dotnet", str(directory / (BENCHMARK + ".dll")), "--suite", profile["suite"], "--count", str(profile["count"]),
                            "--json", str(path)], cwd=ROOT, stdout=subprocess.DEVNULL, check=True)
            pair[side] = json.loads(path.read_text())
        rounds.append(pair)
    if runtime_hashes(candidate) != assets or runtime_hashes(baseline) != baseline_assets:
        raise ValueError("Measured binaries changed during verification")
    if subprocess.check_output(["dotnet", "--info"], cwd=ROOT, text=True) != info:
        raise ValueError("Toolchain changed during performance verification")
    comparison = compare_rounds(profile, rounds)
    return {"profile": profile, "toolchain": fingerprint(info), "sdk": subprocess.check_output(
                ["dotnet", "--version"], cwd=ROOT, text=True).strip(),
            "candidateArtifacts": assets, "baselineProducts": {n: baseline_assets[n] for n in sorted(products)},
            "stateVerified": True, "rounds": rounds, "comparison": comparison}


def main(suite):
    check_id = "performance-" + suite
    if "ATOMUI_MEASUREMENT_REPORT" not in os.environ:
        raise ValueError(f"Use test.py check --id {check_id} with the registered verifier command")
    report_path = Path(os.environ["ATOMUI_MEASUREMENT_REPORT"])
    policy = json.loads((ROOT / "scripts/verification/test-policy.json").read_text())
    profile = next(rule["measurement"] for rule in policy["obligations"] if rule["id"] == check_id)
    with tempfile.TemporaryDirectory(prefix=f"atomui-{suite}-performance-") as directory:
        report = measure(profile, Path(directory))
    write_json(report_path, report)
    failures = {name: row for name, row in report["comparison"].items() if not row["passed"]}
    if failures:
        raise ValueError("Performance gates failed: " + json.dumps(failures, sort_keys=True))
    return 0


def run(suite):
    try:
        sys.exit(main(suite))
    except (OSError, ValueError, KeyError, subprocess.CalledProcessError) as error:
        sys.exit(f"{suite.capitalize()} performance verification failed: {error}")
