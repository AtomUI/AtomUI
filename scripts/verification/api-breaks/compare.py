"""Collect SDK diagnostics from the packaged binaries without altering the strict pack gate."""
import os
import re
import subprocess
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[2]


def diagnostics(output, package, baseline, candidate):
    tfm = None
    for line in output.replace("\\", "/").splitlines():
        if "error : API compatibility errors between" in line:
            match = re.search(r"between '(?:lib|ref)/([^/]+)/", line)
            if not match or baseline not in line or candidate not in line:
                raise ValueError(f"Unexpected comparison: {line}")
            tfm = match[1]
        elif "error : API breaking changes found." in line:
            continue
        elif match := re.search(r"error (CP\d{4}): (.+) \[.*\.csproj\]$", line):
            code, message = match.groups()
            if not tfm or code not in ("CP0001", "CP0002", "CP0005", "CP0006", "CP0007",
                                       "CP0008", "CP0009", "CP0011", "CP0012", "CP0019"):
                raise ValueError(line)
            if set(re.findall(r"(?:lib|ref)/([^/]+)/", message)) - {tfm}:
                raise ValueError(line)
            yield (package, code, re.sub(r"(lib|ref)/[^/]+/", r"\1/*/", message), tfm)
        elif re.search(r"\b(error|warning)\b|unresolved reference|could not resolve", line, re.I):
            raise ValueError(line)


def compare_package(project, package, old, new, version, logs):
    stamp = logs / (package + ".stamp")
    targets = HERE / "ComparePackages.targets"
    result = subprocess.run([
        "dotnet", "msbuild", project, "-t:CompareAtomUIPackage",
        "-p:Configuration=Release", f"-p:AtomUIPackageValidationBaselineVersion={version}",
        f"-p:CustomAfterMicrosoftCommonCrossTargetingTargets={targets}",
        f"-p:CustomAfterMicrosoftCommonTargets={targets}",
        f"-p:AtomUICandidatePackage={new}", f"-p:PackageValidationBaselinePath={old}",
        # The packages are already built. Concurrent comparisons must not write to the shared project output.
        "-p:BuildProjectReferences=false", "-p:DisablePackageAssetsCache=true", "-p:DisableRarCache=true",
        f"-p:AtomUIComparisonStamp={stamp}", "-m:1", "-nr:false", "-nologo", "-v:minimal"
    ], cwd=ROOT, env=dict(os.environ, DOTNET_CLI_UI_LANGUAGE="en-US", DOTNET_CLI_USE_MSBUILD_SERVER="0"),
       stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, encoding="utf-8")
    (logs / (package + ".log")).write_text(result.stdout, encoding="utf-8")
    found = list(diagnostics(result.stdout, package, old.name, new.name))
    if result.returncode != int(bool(found)) or (not found and not stamp.exists()):
        raise ValueError(f"unexpected MSBuild exit {result.returncode}")
    return found


def compare(projects, baselines, new):
    """Compare every baseline {version: (packages, logs)}. Return {version: (rows, failures)} in package order."""
    jobs = [(version, package) for version, (old, _) in baselines.items() for package in old.keys() & new.keys()]
    # Start the largest packages first so that none of them runs alone at the end.
    jobs.sort(key=lambda job: (-new[job[1]].stat().st_size, job))
    results = {version: ([], []) for version in baselines}
    with ThreadPoolExecutor(max_workers=os.cpu_count()) as pool:
        futures = {job: pool.submit(compare_package, projects[job[1]], job[1], baselines[job[0]][0][job[1]],
                                    new[job[1]], job[0], baselines[job[0]][1]) for job in jobs}
        for version, package in sorted(jobs):
            rows, failures = results[version]
            try:
                found = futures[version, package].result()
                rows.extend(found)
                print(f"{version} {package}: {len(found)} CP", flush=True)
            except (ValueError, OSError) as error:
                failures.append(f"{package}: {error}")
    return results
