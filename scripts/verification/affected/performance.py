"""Strict comparison of the raw results emitted by AtomUI.Performance."""
import hashlib
import json
import math
from pathlib import Path
from statistics import median

from .evidence import fingerprint

FORM_PRODUCTS = ("AtomUI.Controls", "AtomUI.Desktop.Controls")
BENCHMARK = "AtomUI.Performance"


def runtime_hashes(directory):
    """Hash the benchmark host and its resolved runtime assets, excluding other projects in the shared bin."""
    name = BENCHMARK
    deps = name + ".deps.json"
    paths = {deps, name + ".dll", name + ".runtimeconfig.json"}
    if (directory / (name + ".runtimeconfig.dev.json")).is_file():
        paths.add(name + ".runtimeconfig.dev.json")
    manifest = json.loads((directory / deps).read_text())
    for library in manifest["targets"][manifest["runtimeTarget"]["name"]].values():
        for section in ("runtime", "native", "resources", "runtimeTargets"):
            for asset in library.get(section, {}):
                relative = Path(asset)
                if relative.is_absolute() or ".." in relative.parts:
                    raise ValueError("Invalid runtime asset path: " + asset)
                if section == "resources":
                    fallback = Path(relative.parent.name) / relative.name
                else:
                    fallback = Path(relative.name)
                path = relative if (directory / relative).is_file() else fallback
                paths.add(path.as_posix())
    hashes = {}
    for path in sorted(paths):
        digest = hashlib.sha256()
        with (directory / path).open("rb") as stream:
            for chunk in iter(lambda: stream.read(1024 * 1024), b""):
                digest.update(chunk)
        hashes[path] = digest.hexdigest()
    return hashes


def compare_rounds(profile, rounds):
    """Compare exact total bytes at equal counts; rounding per-instance values is only for display."""
    names = profile["scenarios"]
    count = profile["count"]
    if not names or len(names) != len(set(names)) or count <= 0 or profile["rounds"] <= 0:
        raise ValueError("Invalid measurement profile")
    if len(rounds) != profile["rounds"]:
        raise ValueError("Incomplete measurement rounds")
    samples = {name: {"baseline": [], "candidate": []} for name in names}
    runtimes = set()
    for number, pair in enumerate(rounds, 1):
        if pair["round"] != number:
            raise ValueError("Missing or repeated round " + str(number))
        for side in ("baseline", "candidate"):
            run = pair[side]
            if run["version"] != 1 or run["suite"] != profile["suite"]:
                raise ValueError(f"Wrong measurement format or suite in round {number} ({side})")
            if not isinstance(run["runtime"], str) or not run["runtime"]:
                raise ValueError("Missing runtime version")
            runtimes.add(run["runtime"])
            seen = set()
            for row in run["scenarios"]:
                name = row["name"]
                if name not in samples or name in seen:
                    raise ValueError(f"Unexpected or duplicate scenario {name} in round {number} ({side})")
                if type(row["count"]) is not int or row["count"] != count:
                    raise ValueError(f"Wrong instance count for {name} ({side})")
                allocated = row["allocatedBytes"]
                ticks, nodes = row["elapsedTicks"], row["visualNodesPerRoot"]
                if type(allocated) is not int or allocated <= 0:
                    raise ValueError(f"Invalid allocated bytes for {name} ({side})")
                if type(ticks) is not int or ticks < 0 or type(nodes) not in (float, int) or not math.isfinite(nodes) or nodes < 0:
                    raise ValueError(f"Invalid diagnostic metrics for {name} ({side})")
                seen.add(name)
                samples[name][side].append(allocated)
            if seen != set(names):
                raise ValueError(f"Missing scenarios in round {number} ({side}): " + ", ".join(sorted(set(names) - seen)))
    if len(runtimes) != 1:
        raise ValueError("Baseline and candidate must use one runtime version across all rounds")
    comparison = {}
    for name, sides in samples.items():
        baseline = median(sides["baseline"])
        candidate = median(sides["candidate"])
        comparison[name] = {"baselineMedianBytes": baseline, "candidateMedianBytes": candidate,
                            "deltaBytesPerInstance": (candidate - baseline) / count,
                            "passed": candidate <= baseline}
    return comparison


def validate_measurement(profile, data):
    if data["profile"] != profile or data["stateVerified"] is not True:
        raise ValueError("Measurement profile or state verification does not match the obligation")
    products = {name + ".dll" for name in FORM_PRODUCTS}
    if (not data["sdk"] or not data["toolchain"] or set(data["baselineProducts"]) != products or
            not products.union({BENCHMARK + ".dll"}).issubset(data["candidateArtifacts"])):
        raise ValueError("Missing toolchain, host or product identities in measurement")
    comparison = compare_rounds(profile, data["rounds"])
    if comparison != data["comparison"] or not all(row["passed"] for row in comparison.values()):
        raise ValueError("Raw measurements do not support a passing comparison")


def measurement_matches(root, profile, receipt, configuration, framework, info):
    if (configuration, framework) != (profile["configuration"], profile["framework"]):
        return False
    try:
        data = receipt["measurement"]
        if fingerprint(data) != receipt["measurement_sha256"] or data["toolchain"] != fingerprint(info):
            return False
        validate_measurement(profile, data)
        directory = root / ".artifacts/bin" / configuration / framework
        return runtime_hashes(directory) == data["candidateArtifacts"]
    except (OSError, KeyError, TypeError, ValueError):
        return False
