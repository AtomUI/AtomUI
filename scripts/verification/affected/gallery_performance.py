"""Scope a Gallery readiness change and check the page samples alongside the control benchmark."""
import math
import re
from pathlib import Path
from statistics import median

from .evidence import fingerprint, output_fingerprint, output_manifest


def scoped_gallery_changes(repo, rules, changes, base, scope):
    """Only a single registered page's count predicate may leave the shared host obligation."""
    result = {}
    for rule in rules:
        gallery = rule.get("measurement", {}).get("gallery")
        if not gallery:
            continue
        path = Path(gallery["project"]).with_name("Program.cs").as_posix()
        if path not in changes:
            continue
        old = repo.old_text(path, base).replace("\r\n", "\n")
        new = repo.text(path)
        # After a fast-forward the focused host already matches HEAD. Check the last commit's
        # actual change with the same restrictions, leaving explicit comparisons untouched.
        if scope == "iterate" and base == "HEAD" and old == new:
            old = repo.old_text(path, "HEAD^1").replace("\r\n", "\n")
        if not old or old == new or not rule.get("verifier"):
            continue
        # Match the route identity and XAML path, then remove just the count expression for comparison.
        # Changes to the trigger, sampling, other pages or the host itself must still require a wider verifier.
        route = re.escape(gallery["route"])
        counter = r"stats\.(?:" + "|".join(map(re.escape, gallery["minimumCounts"])) + r")Count"
        comparison = rf"{counter} >= (?:\d+|{counter})"
        predicate = re.compile(
            rf'(?m)^                "{route}",\n                "[^"\n]+\.axaml",\n'
            rf'(?P<condition>(?:                //[^\n]*\n)*                stats => {comparison}(?: && {comparison})*)\),$')
        before, after = list(predicate.finditer(old)), list(predicate.finditer(new))
        if len(before) == len(after) == 1:
            a, b = before[0], after[0]
            if old[:a.start("condition")] == new[:b.start("condition")] and old[a.end():] == new[b.end():]:
                result[path] = rule["id"]
    return result


def gallery_artifacts(repo, profile):
    gallery = profile["gallery"]
    config, framework = profile["configuration"], profile["framework"]
    files = output_manifest(repo, [gallery["project"]], config)
    # The build directory is shared with tests. Keep the Gallery runtime, not test adapters or debug symbols.
    files = [name for name in files if name.startswith(framework + "/") and not name.endswith(".pdb")
             and not Path(name).name.startswith(("testhost.", "Microsoft.TestPlatform.", "xunit."))]
    for name in (Path(gallery["project"]).stem, "AtomUIGallery", *(p["project"] for p in profile["products"])):
        if f"{framework}/{name}.dll" not in files:
            raise ValueError("Missing Gallery build output: " + name)
    return output_fingerprint(repo.root, config, framework, files)


def compare_gallery(profile, samples):
    gallery = profile["gallery"]
    if gallery["iterations"] < 1 or len(samples) != profile["rounds"]:
        raise ValueError("Incomplete Gallery rounds")
    shape = None
    summary = {}
    for side in ("baseline", "candidate"):
        rows = []
        for pair in samples:
            run = pair[side]
            if run["route"] != gallery["route"] or len(run["rows"]) != gallery["iterations"]:
                raise ValueError("Missing Gallery navigation samples or incorrect route")
            for index, row in enumerate(run["rows"], 1):
                if (type(row["iteration"]) is not int or row["iteration"] != index or row["trigger"] != "SideNavLeafClick" or
                        any(type(row[k]) not in (int, float) or not math.isfinite(row[k]) or row[k] <= 0
                            for k in ("milliseconds", "allocatedKB"))):
                    raise ValueError(f"Invalid Gallery navigation sample: {side} {index}")
                counts = row["counts"]
                if any(type(counts[k]) is not int or counts[k] < v for k, v in gallery["minimumCounts"].items()):
                    raise ValueError("Gallery page failed to realize its editors")
                if shape is None:
                    shape = counts
                if shape != counts:
                    raise ValueError("Unequal Gallery workload")
                rows.append(row)
        summary[side] = {key: median(row[key] for row in rows) for key in ("milliseconds", "allocatedKB")}
    return summary


def validate_gallery(repo, profile, data):
    if "gallery" not in profile:
        return
    if (fingerprint(compare_gallery(profile, data["gallerySamples"])) != fingerprint(data["galleryComparison"]) or
            gallery_artifacts(repo, profile) != data["galleryArtifacts"]):
        raise ValueError("Gallery samples, summary or runtime outputs do not match")
    # The template can shed wrappers. Each side still has to realize its own complete, stable tree.
    for side in ("baseline", "candidate"):
        shape = None
        for pair in data["rounds"]:
            rows = pair[side]["scenarios"]
            if [row["name"] for row in rows] != profile["scenarios"] or any(
                    row["visualNodesPerRoot"] <= 0 or row["elapsedTicks"] <= 0 for row in rows):
                raise ValueError("Incomplete or out-of-order control workload")
            nodes = [row["visualNodesPerRoot"] for row in rows]
            if shape is not None and nodes != shape:
                raise ValueError("Unstable control workload")
            shape = nodes
