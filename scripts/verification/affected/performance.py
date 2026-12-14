"""Strict comparison of the raw results emitted by AtomUI.Performance."""
import hashlib
import json
import math
import re
from pathlib import Path
from statistics import median

from .evidence import fingerprint

BENCHMARK = "AtomUI.Performance"


def runtime_hashes(directory, name=BENCHMARK):
    """Hash the benchmark host and its resolved runtime assets, excluding other projects in the shared bin."""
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


def transfer_failures(profile, row, side):
    """Validate the two observable panel projections and the callback captured inside the click."""
    moved = [str(i) for i in range(profile["move"])]
    remaining = [str(i) for i in range(profile["move"], profile["rows"])]
    expected = dict(profile[side + "Counts"], initialSelectedKeys=moved, targetRows=moved, sourceRows=remaining,
                    targetKeys=moved, selectedKeys=[], targetCollectionRetained=True)
    if side == "candidate":
        expected.update(sourceSelectedCount=0, targetSelectedCount=0, eventSourceSelectedCount=0,
                        eventTargetSelectedCount=0, eventPublicSelectedCount=0, eventTargetsFinal=True)
    for counter in ("sourceEnumerations", "notifications"):
        if type(row[counter]) is not int or row[counter] < 0:
            raise ValueError("Invalid Transfer counter: " + counter)
    # Python considers False == 0. Counts, flags and lists must retain their JSON types.
    return [key for key, value in expected.items() if type(row[key]) is not type(value) or row[key] != value]


def listview_workload(profile, row):
    counts = (row["renderedBatches"], row["measurePasses"], row["arrangePasses"])
    size = (row["panelWidth"], row["panelHeight"])
    if (any(type(value) is not int or value <= 0 for value in counts) or counts[0] != profile["renderedBatches"] or
            any(type(value) not in (float, int) or not math.isfinite(value) or value <= 0 for value in size)):
        raise ValueError(f"Invalid ListView frame or layout workload for {row['name']}")
    return counts + size


def gallery_workload(profile, run, row):
    """Reject partial routes, command fallbacks, shape changes and aggregates unsupported by the samples."""
    if (run["showcase"] != profile["showcase"] or type(run["warmup"]) is not int or
            run["warmup"] != profile["warmup"] or len(row["samples"]) != profile["count"]):
        raise ValueError("Wrong Gallery route or navigation sequence")
    shape = None
    allocated = ticks = 0
    for index, sample in enumerate(row["samples"], 1):
        if (type(sample["iteration"]) is not int or sample["iteration"] != index or
                sample["trigger"] != "SideNavLeafClick"):
            raise ValueError("Gallery samples must be consecutive sidebar clicks")
        for metric in ("allocatedBytes", "elapsedTicks"):
            if type(sample[metric]) is not int or sample[metric] <= 0:
                raise ValueError("Invalid Gallery sample " + metric)
        stats = sample["stats"]
        if (not isinstance(stats, list) or len(stats) != profile["shapeFields"] or
                any(type(n) is not int or n < 0 for n in stats) or
                stats[0] != row["visualNodesPerRoot"] or stats[1] <= 0 or
                (shape is not None and stats != shape)):
            raise ValueError("Missing or unstable Gallery route statistics")
        shape = stats
        allocated += sample["allocatedBytes"]
        ticks += sample["elapsedTicks"]
    if (allocated, ticks) != (row["allocatedBytes"], row["elapsedTicks"]):
        raise ValueError("Gallery totals differ from measured navigation samples")
    return shape


def compare_rounds(profile, rounds):
    """Compare exact total bytes at equal counts; rounding per-instance values is only for display."""
    names = profile["scenarios"]
    count = profile["count"]
    if (not names or len(names) != len(set(names)) or type(count) is not int or count <= 0 or
            type(profile["rounds"]) is not int or profile["rounds"] <= 0):
        raise ValueError("Invalid measurement profile")
    # A generic comparison certifies matched work and reports deltas. Dedicated
    # allocation budgets still fail independently on any increase.
    compare_workload = profile.get("mode") == "compare-workload"
    pinned_nodes = profile.get("visualNodesPerRoot", {})
    if (not isinstance(pinned_nodes, dict) or (pinned_nodes and not compare_workload) or
            not pinned_nodes.keys() <= set(names) or
            any(not isinstance(pair, dict) or pair.keys() != {"baseline", "candidate"} or
                any(type(n) is not int or n <= 0 for n in pair.values()) for pair in pinned_nodes.values())):
        raise ValueError("Invalid visual workload profile")
    order = names if compare_workload else profile.get("scenarioOrder")
    expected = set(names if order is None else order)
    if not expected.issuperset(names) or (order is not None and len(order) != len(expected)):
        raise ValueError("Invalid suite scenario order")
    if len(rounds) != profile["rounds"]:
        raise ValueError("Incomplete measurement rounds")
    samples = {name: {"baseline": [], "candidate": []} for name in names}
    times = {name: {"baseline": [], "candidate": []} for name in names} if compare_workload else {}
    failures = {name: [] for name in names}
    runtimes = set()
    workloads = {}
    gallery_shape = None
    navigation = {"baseline": [], "candidate": []}
    for number, pair in enumerate(rounds, 1):
        if type(pair["round"]) is not int or pair["round"] != number:
            raise ValueError("Missing or repeated round " + str(number))
        for side in ("baseline", "candidate"):
            run = pair[side]
            if type(run["version"]) is not int or run["version"] != 1 or run["suite"] != profile["suite"]:
                raise ValueError(f"Wrong measurement format or suite in round {number} ({side})")
            if profile["suite"] == "listview" and run.get("frameProtocol") != profile["frameProtocol"]:
                raise ValueError("Wrong ListView frame protocol")
            if not isinstance(run["runtime"], str) or not run["runtime"]:
                raise ValueError("Missing runtime version")
            runtimes.add(run["runtime"])
            # Warm-up and measurement order affect the observed workload.
            if order is not None and [row["name"] for row in run["scenarios"]] != order:
                raise ValueError(f"Wrong scenario sequence in round {number} ({side})")
            seen = set()
            for row in run["scenarios"]:
                name = row["name"]
                if name not in expected or name in seen:
                    raise ValueError(f"Unexpected or duplicate scenario {name} in round {number} ({side})")
                if type(row["count"]) is not int or row["count"] != count:
                    raise ValueError(f"Wrong instance count for {name} ({side})")
                allocated = row["allocatedBytes"]
                ticks, nodes = row["elapsedTicks"], row["visualNodesPerRoot"]
                if type(allocated) is not int or allocated <= 0:
                    raise ValueError(f"Invalid allocated bytes for {name} ({side})")
                if type(ticks) is not int or ticks < 0 or type(nodes) not in (float, int) or not math.isfinite(nodes) or nodes < 0:
                    raise ValueError(f"Invalid diagnostic metrics for {name} ({side})")
                if compare_workload:
                    # Structural changes must match both registered tree sizes in every round.
                    # All other scenarios still require one identical size across both builds.
                    expected_nodes = (pinned_nodes[name][side] if name in pinned_nodes
                                      else workloads.setdefault(name, nodes))
                    if not ticks or not nodes or expected_nodes != nodes:
                        raise ValueError(f"Missing timing or unequal visual workload for {name} in round {number} "
                                         f"({side}): {ticks} ticks, {nodes} nodes, expected {expected_nodes}")
                    times[name][side].append(ticks)
                if profile["suite"] == "gallery":
                    shape = gallery_workload(profile, run, row)
                    if gallery_shape is not None and shape != gallery_shape:
                        raise ValueError("Gallery workloads differ between runs")
                    gallery_shape = shape
                    navigation[side].extend(item["elapsedTicks"] for item in row["samples"])
                if profile["suite"] == "listview":
                    work = listview_workload(profile, row)
                    if workloads.setdefault(name, work) != work:
                        raise ValueError(f"Unequal ListView workload for {name} in round {number} ({side})")
                if profile["suite"] == "transfer":
                    for field in transfer_failures(profile, row, side):
                        failures[name].append(f"round {number} {side}: {field}")
                seen.add(name)
                if name in samples:
                    samples[name][side].append(allocated)
            if seen != expected:
                raise ValueError(f"Missing scenarios in round {number} ({side}): " + ", ".join(sorted(expected - seen)))
    if len(runtimes) != 1:
        raise ValueError("Baseline and candidate must use one runtime version across all rounds")
    comparison = {}
    for name, sides in samples.items():
        baseline = median(sides["baseline"])
        candidate = median(sides["candidate"])
        comparison[name] = {"baselineMedianBytes": baseline, "candidateMedianBytes": candidate,
                            "deltaBytesPerInstance": (candidate - baseline) / count}
        if compare_workload:
            comparison[name].update(visualNodesPerRoot=pinned_nodes[name] if name in pinned_nodes else workloads[name],
                                    allocationIncreased=candidate > baseline,
                                    baselineMedianTicks=median(times[name]["baseline"]),
                                    candidateMedianTicks=median(times[name]["candidate"]))
        else:
            comparison[name]["passed"] = candidate <= baseline and not failures[name]
        if profile["suite"] == "gallery":
            for side, elapsed in navigation.items():
                comparison[name][side + "P95Ticks"] = sorted(elapsed)[math.ceil(len(elapsed) * 0.95) - 1]
        if failures[name]:
            comparison[name]["failedChecks"] = failures[name]
    return comparison


def failed_scenarios(profile, comparison):
    if profile.get("mode") == "compare-workload":
        # compare_rounds already rejects different work. The generic obligation
        # has no allocation budget, so increases remain explicit in the report.
        return {name: row for name, row in comparison.items() if row.get("failedChecks")}
    return {name: row for name, row in comparison.items() if not row["passed"]}


def validate_measurement(profile, data):
    if data["profile"] != profile or data["stateVerified"] is not True:
        raise ValueError("Measurement profile or state verification does not match the obligation")
    if profile.get("stateChecks") and data.get("stateChecks") != profile["stateChecks"]:
        raise ValueError("Missing candidate state checks")
    benchmark = profile.get("benchmark", BENCHMARK)
    products = {product["project"] + ".dll" for product in profile["products"]}
    if (not data["sdk"] or not data["toolchain"] or not isinstance(data["baselineProducts"], dict) or
            data["baselineProducts"].keys() != products or not isinstance(data["candidateArtifacts"], dict) or
            not products.union({benchmark + ".dll"}).issubset(data["candidateArtifacts"])):
        raise ValueError("Missing toolchain, host or product identities in measurement")
    for dll, digest in data["baselineProducts"].items():
        if not isinstance(digest, str) or not re.fullmatch(r"[0-9a-f]{64}", digest):
            raise ValueError(f"Invalid historical product SHA-256 for {dll}")
    comparison = compare_rounds(profile, data["rounds"])
    if fingerprint(comparison) != fingerprint(data["comparison"]) or failed_scenarios(profile, comparison):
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
        return runtime_hashes(directory, profile.get("benchmark", BENCHMARK)) == data["candidateArtifacts"]
    except (OSError, KeyError, TypeError, ValueError):
        return False
