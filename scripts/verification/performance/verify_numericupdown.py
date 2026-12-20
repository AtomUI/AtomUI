#!/usr/bin/env python3
"""Run the NumericUpDown allocation suite and compare navigation to its real Gallery page."""
import hashlib
import json
import os
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from performance.input_baselines import ROOT, measure
from affected.evidence import write_json
from affected.gallery_performance import compare_gallery, gallery_artifacts, validate_gallery
from affected.performance import failed_scenarios
from affected.repository import Repository


def read_samples(text, gallery):
    """Read individual measured navigations, never the summary or the cold launch."""
    header, separator, samples = text.partition("## Samples")
    route, = [line.removeprefix("- Route type: ").strip("`") for line in header.splitlines()
              if line.startswith("- Route type: ")]
    if not separator or f"- Warmup: {gallery['warmup']}, measured iterations: {gallery['iterations']}," not in header:
        raise ValueError("Missing Gallery sample header or wrong warmup")
    lines = [[cell.strip() for cell in line.strip("|").split("|")] for line in samples.splitlines() if line.startswith("|")]
    columns, _, *values = lines
    result = []
    for cells in values:
        if len(cells) != len(columns):
            raise ValueError("Incomplete Gallery sample")
        row = dict(zip(columns, cells))
        if row["Phase"] == "Measured":
            result.append({"iteration": int(row["Iteration"]), "trigger": row["Trigger"],
                           "milliseconds": float(row["Elapsed ms"]), "allocatedKB": float(row["Alloc KB"]),
                           "counts": {key: int(row[key]) for key in gallery["minimumCounts"]}})
    return {"route": route, "rows": result}


def compare_page(repo, temp, report):
    profile = report["profile"]
    gallery = profile["gallery"]
    config, framework = profile["configuration"], profile["framework"]
    output = ROOT / ".artifacts/bin" / config
    baseline = temp / "old" / framework
    candidate = temp / "new" / framework
    artifacts = gallery_artifacts(repo, profile)
    # Reuse the two products that paired.measure actually built. Both runs must load the
    # same Gallery host, example page and dependencies, including the readiness predicate.
    for name in artifacts["manifest"]:
        source = output / name
        relative = Path(name).relative_to(framework)
        (candidate / relative).parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(source, candidate / relative)
        target = baseline / relative
        if target.name in report["baselineProducts"]:
            if hashlib.sha256(target.read_bytes()).hexdigest() != report["baselineProducts"][target.name]:
                raise ValueError("Historical Gallery product changed: " + name)
        else:
            target.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(source, target)
    report["galleryArtifacts"] = artifacts
    report["gallerySamples"] = []
    for number in range(profile["rounds"]):
        pair = {}
        order = [("baseline", baseline), ("candidate", candidate)]
        for side, directory in (order if number % 2 == 0 else reversed(order)):
            host = directory / Path(gallery["project"]).with_suffix(".dll").name
            command = ["dotnet", str(host), "--showcase", gallery["showcase"], "--timeout-ms", "30000",
                       "--warmup", str(gallery["warmup"]), "--iterations", str(gallery["iterations"])]
            text = subprocess.check_output(command, cwd=ROOT, text=True)
            pair[side] = read_samples(text, gallery)
        report["gallerySamples"].append(pair)
    report["galleryComparison"] = compare_gallery(profile, report["gallerySamples"])
    validate_gallery(repo, profile, report)


def main():
    target = os.environ.get("ATOMUI_MEASUREMENT_REPORT")
    if not target:
        raise ValueError("Run through test.py check --id performance-numericupdown")
    policy = json.loads((ROOT / "scripts/verification/test-policy.json").read_text())
    profile = next(rule["measurement"] for rule in policy["obligations"] if rule["id"] == "performance-numericupdown")
    if sys.argv[1:] == ["--release"]:
        profile["configuration"] = "Release"
    elif sys.argv[1:]:
        raise ValueError("Unexpected verifier arguments")
    subprocess.run(["dotnet", "build", profile["gallery"]["project"], "-c", profile["configuration"],
                    "-f", profile["framework"], "--nologo", "-m:1", "-nr:false"], cwd=ROOT, check=True)
    with tempfile.TemporaryDirectory(prefix="atomui-numericupdown-") as directory:
        temp = Path(directory)
        report = measure(profile, temp)
        failures = failed_scenarios(profile, report["comparison"])
        if failures:
            write_json(Path(target), report)
            raise ValueError("Allocation regression: " + json.dumps(failures, sort_keys=True))
        compare_page(Repository(ROOT), temp, report)
        write_json(Path(target), report)


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError, KeyError, subprocess.CalledProcessError) as error:
        sys.exit(f"NumericUpDown performance verification failed: {error}")
