#!/usr/bin/env python3
"""Compare the same accessory workloads across the clear and reveal button API migration."""
import hashlib
from pathlib import Path
import re
import subprocess
import sys
import xml.etree.ElementTree as ET

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from performance.input_baselines import run
from performance.paired import ROOT, baseline_imports, project_directory
from affected.evidence import companion_hashes
from affected.performance import BENCHMARK


def historical_host(relative, source):
    # Rate already had IsAllowClear. Only ColorPicker used IsClearEnabled.
    if relative == "StateSnapshots.cs":
        # Normalize the captions only, so the labels themselves cannot create pixel differences.
        toggle = 'variants.Add(($"{property.Name}={!(current ?? false)}", control));'
        if source.count(toggle) != 1:
            raise ValueError("Review the historical snapshot captions")
        source = source.replace(toggle, '''var caption = property.Name switch
                    {
                        "IsAllowClear" when type.Name != "Rate" => "IsClearButtonEnabled",
                        "IsClearEnabled" => "IsClearButtonEnabled",
                        "IsEnableRevealButton" => "IsRevealButtonEnabled",
                        _ => property.Name
                    };
                    variants.Add(($"{caption}={!(current ?? false)}", control));''')
        return source.replace("nameof(AtomUI.Desktop.Controls.TextBox.IsClearButtonEnabled)",
                              "nameof(AtomUI.Desktop.Controls.ColorPicker.IsClearEnabled)").replace(
            "nameof(AtomUI.Desktop.Controls.TextBox.IsRevealButtonEnabled)",
            "nameof(AtomUI.Desktop.Controls.TextBox.IsEnableRevealButton)")
    clear = "IsClearEnabled" if relative.startswith("Suites/ColorPicker/") else "IsAllowClear"
    names = {"IsClearButtonEnabled": clear, "IsRevealButtonEnabled": "IsEnableRevealButton"}
    return re.sub(r"\b(IsClearButtonEnabled|IsRevealButtonEnabled)(?=Property\b|\b)",
                  lambda match: names[match[0]], source)


def prepare_hosts(temp, profile):
    projects = profile["products"] + profile["companionProducts"]
    languages = baseline_imports(temp, profile["baseline"], projects)
    targets = ET.parse(temp / "base.targets")
    for project in (profile["products"][-1], profile["companionProducts"][-1]):
        name = project["project"]
        root = project_directory(project)
        condition = f"'$(MSBuildProjectName)' == '{name}'"
        # Use the resolved dependency graph of the current hosts in both directories.
        group = ET.SubElement(targets.getroot(), "PropertyGroup", Condition=condition)
        ET.SubElement(group, "GenerateDependencyFile").text = "false"
        items = ET.SubElement(targets.getroot(), "ItemGroup", Condition=condition)
        files = sorted((ROOT / root / "Suites").rglob("*.cs")) if name == BENCHMARK else [ROOT / root / "StateSnapshots.cs"]
        for path in files:
            relative = path.relative_to(ROOT / root).as_posix()
            source = path.read_text()
            adapted = historical_host(relative, source)
            if adapted == source:
                continue
            linked = temp / "inputs" / root / relative
            linked.parent.mkdir(parents=True, exist_ok=True)
            linked.write_text(adapted)
            if name == BENCHMARK:
                ET.SubElement(items, "Compile", Remove=relative)
                ET.SubElement(items, "Compile", Include=str(linked), Link=relative)
    targets.write(temp / "base.targets", encoding="utf-8")
    return languages


def snapshots(directory, output, types, host):
    text = subprocess.check_output(["dotnet", str(directory / (host + ".dll")), "--state-snapshots",
                                    str(output), "--filter", ",".join(types)], cwd=ROOT, text=True, timeout=180)
    if f"state snapshots: types={len(types)} failed=0" not in text.splitlines():
        raise ValueError("Incomplete snapshot run: " + text[-500:])
    result = {}
    for kind in types:
        data = (output / (kind + ".png")).read_bytes()
        if not data.startswith(b"\x89PNG\r\n\x1a\n"):
            raise ValueError("Invalid state snapshot: " + kind)
        result[kind] = hashlib.sha256(data).hexdigest()
    return result


def interactions(profile, text):
    rows = []
    for line in text.splitlines():
        if not line.startswith("Select."):
            continue
        name, updates, ms, us, kb, allocated, mismatches, measure, arrange, size, visual, logical = line.split()
        if (int(updates) != profile["interactionCount"] or any(int(n) for n in (mismatches, measure, arrange, size)) or
                not all(0 < float(n) < float("inf") for n in (ms, us, kb, allocated, visual, logical))):
            raise ValueError("Select state or layout regression: " + line)
        rows.append({"name": name, "updates": int(updates), "bytesPerUpdate": float(allocated),
                     "elapsedMs": float(ms), "visual": float(visual), "logical": float(logical)})
    if [r["name"] for r in rows] != profile["interactions"]:
        raise ValueError("Missing or out-of-order Select interaction measurements")
    return rows


def check_companion(temp, profile, baseline, candidate, built):
    host = profile["companionProducts"][-1]["project"]
    images = {}
    pairs = []
    shape = None
    order = [("baseline", baseline), ("candidate", candidate)]
    for side, directory in order:
        images[side] = snapshots(directory, temp / side, profile["snapshotTypes"], host)
    mismatches = [key for key in profile["snapshotTypes"] if images["baseline"][key] != images["candidate"][key]]
    if mismatches:
        raise ValueError("Changed accessory snapshots: " + ", ".join(mismatches))
    for index in range(profile["rounds"]):
        pair = {}
        for side, directory in (order if index % 2 == 0 else reversed(order)):
            text = subprocess.check_output(["dotnet", str(directory / (BENCHMARK + ".dll")),
                                            "--measure-select-interactions", "--count", str(profile["interactionCount"])],
                                           cwd=ROOT, text=True, timeout=120)
            pair[side] = interactions(profile, text)
            current = [(row["visual"], row["logical"]) for row in pair[side]]
            if shape is not None and shape != current:
                raise ValueError("Unequal Select interaction workload")
            shape = current
        pairs.append(pair)
    return {"companionArtifacts": companion_hashes(candidate, host),
            "baselineCompanion": {host + ".dll": built[host + ".dll"]},
            "snapshots": images, "selectInteractions": pairs}


if __name__ == "__main__":
    run("input-accessories", prepare_hosts, check_companion)
