"""Exercise generated public APIs and the global clock from one Release package set on the current desktop SDK host."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import struct
import subprocess
import xml.etree.ElementTree as ET
from zipfile import ZipFile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
APP = "AtomUI.Registration.Fixtures"
LIBRARIES = ("Controls", "Language", "Values")


def check(condition, message):
    if not condition:
        raise RuntimeError(message)


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def verify_manifest(packages, expected, version, hashes):
    path = packages / "release-manifest.json"
    check(digest(path) == expected.lower(), "Unexpected release manifest digest")
    manifest = json.loads(path.read_text(encoding="utf-8-sig"))
    commit = subprocess.check_output(["git", "rev-parse", "HEAD"], cwd=ROOT, text=True).strip()
    check(manifest["version"] == version and manifest["commit"] == commit, "Wrong release version or source")
    files = manifest["packages"]
    check(len(files) == len(hashes) and
          {item["fileName"].lower(): item["sha256"].lower() for item in files} == hashes,
          "Package hashes differ from the release manifest")


def package_contract():
    return json.loads(subprocess.check_output([
        "pwsh", "-NoProfile", "-Command",
        "$ErrorActionPreference='Stop'; . ./scripts/NuGetPackageProjects.ps1; "
        ". ./scripts/verification/PackageFrameworks.ps1; "
        "@{ids=$AtomUIExpectedPackageIds; tfms=@(Get-AtomUIExpectedProductFrameworks Release); "
        "runtime=@($AtomUIReleasePackages | Where-Object PackageRole -eq RuntimeProduct | "
        "Select-Object -ExpandProperty PackageId)} | ConvertTo-Json"
    ], cwd=ROOT))


def inventory(packages, version, contract_path=None):
    # Alpine Arm64 has no PowerShell. Its runner exports the same contract before starting the container.
    contract = json.loads(contract_path.read_text()) if contract_path else package_contract()
    expected = {f"{name}.{version}.nupkg" for name in contract["ids"]}
    difference = expected.symmetric_difference(path.name for path in packages.glob("*.nupkg"))
    check(expected and not difference, f"Release package set mismatch: {sorted(difference)}")
    hashes = {}
    generators = {}
    for name in sorted(expected):
        path = packages / name
        hashes[name.lower()] = digest(path)
        with ZipFile(path) as archive:
            specs = [entry for entry in archive.namelist() if entry.endswith(".nuspec") and "/" not in entry]
            check(len(specs) == 1, f"Expected one nuspec in {name}")
            metadata = ET.fromstring(archive.read(specs[0])).find("{*}metadata")
            package = metadata.findtext("{*}id")
            check(metadata.findtext("{*}version") == version and name == f"{package}.{version}.nupkg",
                  f"Wrong package identity in {name}")
            frameworks = {entry.split("/")[1] for entry in archive.namelist()
                          if re.fullmatch(r"lib/[^/]+/[^/]+\.dll", entry)}
            required = set(contract["tfms"]) if package in contract["runtime"] else set()
            check(frameworks == required, f"Wrong runtime frameworks in {name}: {sorted(frameworks)}")
            for member in archive.namelist():
                if member.endswith("/AtomUI.Generator.dll"):
                    generators[f"{name}/{member}"] = hashlib.sha256(archive.read(member)).hexdigest()
    check(len(set(generators.values())) == 1, f"Missing or inconsistent generator payloads: {generators}")
    return contract, hashes, generators


def verify_package_sources(assets, project, cache, packages, hashes, version):
    check([Path(p).resolve() for p in assets["packageFolders"]] == [cache], "Unexpected package cache")
    found = set()
    for name, info in assets["libraries"].items():
        package, actual = name.split("/")
        if not package.startswith("AtomUI."):
            continue
        found.add(package)
        path = cache / info["path"]
        archive = name.lower().replace("/", ".") + ".nupkg"
        check(info["type"] == "package" and actual == version and archive in hashes, f"Unexpected {name}")
        check(Path(json.loads((path / ".nupkg.metadata").read_text())["source"]).resolve() == packages
              and digest(path / archive) == hashes[archive], f"{project}: wrong source or bytes for {name}")
    return found


def verify_restore(folder, cache, packages, hashes, version, tfm):
    for project in (*LIBRARIES, "Host"):
        assets = json.loads((folder / project / "obj/project.assets.json").read_text())
        check(tfm in assets["targets"], f"{project}: missing {tfm} restore")
        found = verify_package_sources(assets, project, cache, packages, hashes, version)
        check("AtomUI.Core" in found and (project == "Host" or "AtomUI.Generator" in found),
              f"Incomplete {project} package closure")


def write_config(path, packages, dependencies=None):
    """Restore AtomUI packages only from the candidate and everything else from nuget.org."""
    config = ET.fromstring("""<configuration>
      <packageSources><clear/><add key="candidate"/><add key="public" value="https://api.nuget.org/v3/index.json"/></packageSources>
      <packageSourceMapping>
        <packageSource key="candidate"><package pattern="AtomUI.*"/></packageSource>
        <packageSource key="public"><package pattern="*"/></packageSource>
      </packageSourceMapping>
    </configuration>""")
    config.find("packageSources/add").set("value", str(packages))
    if dependencies:
        ET.SubElement(config.find("packageSources"), "add", key="dependencies", value=str(dependencies.resolve()))
        source = ET.SubElement(config.find("packageSourceMapping"), "packageSource", key="dependencies")
        ET.SubElement(source, "package", pattern="*")
    ET.ElementTree(config).write(path, encoding="utf-8")


def sdk_rid():
    info = subprocess.check_output(["dotnet", "--info"], text=True, env=dict(os.environ, DOTNET_CLI_UI_LANGUAGE="en-US"))
    match = re.search(r"^\s*RID:\s+(\S+)", info, re.M)
    check(match and re.fullmatch(r"(linux(-musl)?|win|osx)-(x64|arm64)", match[1]), f"Unsupported SDK host\n{info}")
    return match[1]


def verify_executable(binary, rid, execute, log):
    arm = rid.endswith("-arm64")
    if rid.startswith("win-"):
        with binary.open("rb") as stream:
            check(stream.read(2) == b"MZ", f"Missing DOS header in {binary}")
            stream.seek(60)
            stream.seek(struct.unpack("<I", stream.read(4))[0])
            signature, machine = struct.unpack("<4sH", stream.read(6))
        check(signature == b"PE\0\0" and machine == (0xAA64 if arm else 0x8664), f"Expected {rid} PE image")
        return
    execute("file", str(binary))
    if rid.startswith("linux-"):
        markers = ("ELF 64-bit LSB", "aarch64" if arm else "x86-64")
    else:
        markers = ("Mach-O 64-bit executable", "arm64" if arm else "x86_64")
    check(any(line.startswith(str(binary) + ":") and all(marker in line for marker in markers)
              for line in log.read_text().splitlines()), f"Expected {rid} image")


def verify_native8_receipt(folder, binary, rid, log):
    receipts = list((folder / "Host/obj").rglob("verified.json"))
    check(len(receipts) == 1, f"Expected one Native8 publication receipt, got {receipts}")
    published = json.loads(receipts[0].read_text())
    linked_path = receipts[0].with_name("linked.json")
    linked = json.loads(linked_path.read_text())
    check(published["stage"] == "published-copy-verified" and linked["stage"] == "sdk-link-verified"
          and linked["targetRid"] == rid and linked["backend"] == "AtomUI.Registration.ILC8"
          and published["invocationId"] == linked["invocationId"] == linked_path.parent.name
          and Path(published["linkedReceiptPath"]) == linked_path and published["linkedReceiptHash"] == digest(linked_path)
          and Path(published["binaryPath"]) == binary and published["binaryHash"] == linked["binaryHash"] == digest(binary),
          f"Native8 receipts do not identify the published {rid} executable")
    with log.open("a") as stream:
        print("NATIVE8_PASS", rid, linked["receiptSymbol"], published["binaryHash"], file=stream)


def run_case(output, packages, env, version, avalonia, hashes, generator, tfm, mode, rid):
    case = f"{tfm}-{rid}-{mode}"
    folder = output / case
    shutil.copytree(HERE / "PackageDiagnostics", folder, ignore=shutil.ignore_patterns("bin", "obj"))
    log = output / f"{case}.log"
    trimmed, native = mode != "build", mode == "aot"
    common = ["Host/Host.csproj", "-r", rid, "-m:1", "/nr:false", "--disable-build-servers",
              "-p:Configuration=Release", f"-p:FixtureFramework={tfm}",
              f"-p:AtomUIVersion={version}", f"-p:AvaloniaVersion={avalonia}",
              f"-p:SelfContained={trimmed}", f"-p:PublishTrimmed={trimmed}", "-p:TrimMode=full",
              f"-p:PublishAot={native}"]
    if native and rid.startswith("osx-") and tfm == "net8.0":
        # The .NET 8 SDK requests -ld_classic by default. Current Xcode has removed that linker.
        common.append("-p:UseLdClassicXCodeLinker=false")
    if native and rid.startswith("osx-") and tfm == "net11.0":
        # Keep the symbols in this diagnostic executable. The runtime archive references Swift
        # modules from its build machine that dsymutil cannot reconstruct on a consumer machine.
        common.append("-p:StripSymbols=false")

    def execute(*cmd):
        with log.open("a") as stream:
            print(json.dumps(cmd), file=stream, flush=True)
            result = subprocess.run(cmd, cwd=folder, env=env, stdout=stream, stderr=subprocess.STDOUT, timeout=1200)
            print(f"exit={result.returncode}", file=stream)
        check(result.returncode == 0, f"{cmd[0]} failed, see {log}")

    execute("dotnet", "--version")
    execute("dotnet", "restore", *common, "--configfile", str(output / "NuGet.Config"))
    cache = output / "packages"
    verify_restore(folder, cache, packages, hashes, version, tfm)
    if trimmed:
        execute("dotnet", "publish", *common, "--no-restore", "-o", str(folder / "publish"))
        binary = folder / "publish" / APP
    else:
        execute("dotnet", "build", *common, "--no-restore")
        binary = folder / "Host/bin/Release" / tfm / rid / APP
    if rid.startswith("win-"):
        binary = binary.with_name(binary.name + ".exe")
    verify_executable(binary, rid, execute, log)
    if native and tfm == "net8.0":
        verify_native8_receipt(folder, binary, rid, log)
    execute(str(binary))
    text = log.read_text()
    for project in LIBRARIES:
        inputs = folder / project / "obj/api-inputs.txt"
        paths = {Path(line).resolve() for line in inputs.read_text(encoding="utf-8-sig").splitlines()}
        expected = {folder / "PublicAPI.Shipped.txt", folder / project / "PublicAPI.Unshipped.txt",
                    cache / "microsoft.codeanalysis.publicapianalyzers/5.6.0/analyzers/dotnet/Microsoft.CodeAnalysis.PublicApiAnalyzers.dll"}
        if project == "Values" and tfm != "net8.0":
            expected.add(folder / project / "TypeMap/PublicAPI.Unshipped.txt")
        check(expected <= paths, f"{project}: missing analyzer or API inputs {expected - paths}")
        loaded = [p for p in paths if p.name == "AtomUI.Generator.dll"]
        check(len(loaded) == 1 and loaded[0].is_relative_to(cache) and digest(loaded[0]) == generator,
              f"{project}: unexpected generator {loaded}")
    for marker in ("GENERATED_API_PASS", "CLOCK_PASS frames=", "THEME_PASS",
                   f"DEPLOYMENT {tfm} trimmed={trimmed} dynamic={not native}"):
        check(marker in text, f"Missing {marker}")
    diagnostics = [line for line in text.splitlines() if re.search(r"\b(?:warning|error)(?:\s+\w+\d+)?\s*:", line, re.I)]
    check(not diagnostics, "\n".join(dict.fromkeys(diagnostics)))
    return digest(binary)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--packages", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path)
    parser.add_argument("--dependencies", type=Path, help="Optional local feed for third-party dependencies")
    parser.add_argument("--manifest-sha256", help="Bind a complete run to the build job's release manifest")
    parser.add_argument("--framework", help="Run one TFM. The release runs one job for each expected TFM")
    parser.add_argument("--mode", choices=("build", "trim", "aot"), help="Run one deployment mode for diagnosis")
    parser.add_argument("--expected-rid", help="Require a specific SDK host for platform verification")
    parser.add_argument("--package-contract", type=Path, help="Host-generated package contract for Alpine diagnostics")
    args = parser.parse_args()
    rid = sdk_rid()
    check(not args.expected_rid or args.expected_rid == rid, f"Expected SDK host {args.expected_rid}, got {rid}")
    packages, output = args.packages.resolve(), args.output.resolve()
    check(not output.is_relative_to(ROOT), "Use a fresh directory outside the repository")
    versions = ET.parse(ROOT / "build/Versions.props")
    version = versions.findtext(".//AtomUIVersion")
    if args.package_contract:
        check(not args.manifest_sha256 and rid.startswith("linux-musl-"), "External contracts are only for Alpine diagnostics")
    contract, hashes, generators = inventory(packages, version, args.package_contract)
    frameworks = contract["tfms"]
    check(frameworks and (not args.framework or args.framework in frameworks), "Unexpected release framework")
    if args.manifest_sha256 is not None:
        check(not (args.mode or args.dependencies), "Release checks require every deployment mode")
        verify_manifest(packages, args.manifest_sha256, version, hashes)
    output.mkdir(parents=True)
    write_config(output / "NuGet.Config", packages, args.dependencies)
    env = dict(os.environ, NUGET_PACKAGES=str(output / "packages"), NUGET_HTTP_CACHE_PATH=str(output / "http"),
               DOTNET_CLI_UI_LANGUAGE="en-US", DOTNET_NOLOGO="1")
    cases = [(tfm, mode) for tfm in ([args.framework] if args.framework else frameworks)
             for mode in ([args.mode] if args.mode else ("build", "trim", "aot"))]
    results = []
    for tfm, mode in cases:
        result = {"tfm": tfm, "mode": mode, "rid": rid}
        try:
            result["sha256"] = run_case(output, packages, env, version, versions.findtext(".//AvaloniaVersion"),
                                        hashes, next(iter(generators.values())), tfm, mode, rid)
        except (RuntimeError, OSError, subprocess.TimeoutExpired) as exc:
            result["error"] = str(exc)
        results.append(result)
        print(tfm, mode, result.get("error", "PASS"), flush=True)
        (output / "results.json").write_text(json.dumps({
            "version": version, "manifestSha256": args.manifest_sha256, "packages": hashes,
            "generators": generators, "expected": cases, "results": results
        }, indent=2))
    check(len(results) == len(cases) and all("sha256" in item for item in results), f"See {output}/results.json")


if __name__ == "__main__":
    main()
