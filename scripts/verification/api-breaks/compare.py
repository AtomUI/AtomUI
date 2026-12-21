"""Collect SDK diagnostics from the packaged binaries without altering the strict pack gate."""
import os
import re
import subprocess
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


def compare(projects, old, new, version, logs):
    rows, failures = [], []
    for package in sorted(old.keys() & new.keys()):
        stamp = logs / (package + ".stamp")
        targets = HERE / "ComparePackages.targets"
        result = subprocess.run([
            "dotnet", "msbuild", projects[package], "-t:CompareAtomUIPackage",
            "-p:Configuration=Release", f"-p:AtomUIPackageValidationBaselineVersion={version}",
            f"-p:CustomAfterMicrosoftCommonCrossTargetingTargets={targets}",
            f"-p:CustomAfterMicrosoftCommonTargets={targets}",
            f"-p:AtomUICandidatePackage={new[package]}", f"-p:PackageValidationBaselinePath={old[package]}",
            f"-p:AtomUIComparisonStamp={stamp}", "-m:1", "-nr:false", "-nologo", "-v:minimal"
        ], cwd=ROOT, env=dict(os.environ, DOTNET_CLI_UI_LANGUAGE="en-US", DOTNET_CLI_USE_MSBUILD_SERVER="0"),
           stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, encoding="utf-8")
        (logs / (package + ".log")).write_text(result.stdout, encoding="utf-8")
        try:
            found = list(diagnostics(result.stdout, package, old[package].name, new[package].name))
            if result.returncode != int(bool(found)) or (not found and not stamp.exists()):
                raise ValueError(f"unexpected MSBuild exit {result.returncode}")
            rows.extend(found)
            print(f"{package}: {len(found)} CP", flush=True)
        except ValueError as error:
            failures.append(f"{package}: {error}")
    if failures:
        raise ValueError("\n".join(failures))
    return rows
