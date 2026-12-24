"""Check nullable annotations, type initialization, localization and the template of one Release package set."""
import argparse
import json
import os
from pathlib import Path
import shutil
import subprocess
import xml.etree.ElementTree as ET

from verify_package_diagnostics import HERE, ROOT, check, inventory, verify_manifest, verify_package_sources, write_config

TEMPLATE = "AtomUI.LanguagePack.Template"


def verify_sources(project, output, packages, hashes, version):
    assets = json.loads((project / "obj/project.assets.json").read_text(encoding="utf-8"))
    found = verify_package_sources(assets, project.name, output / "packages", packages, hashes, version)
    check("AtomUI.Core" in found, f"{project.name}: incomplete package closure")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--packages", required=True, type=Path)
    parser.add_argument("--manifest-sha256", required=True, help="Digest recorded by the build job")
    parser.add_argument("--output", required=True, type=Path)
    args = parser.parse_args()
    packages, output = args.packages.resolve(), args.output.resolve()
    check(not output.is_relative_to(ROOT), "Use a fresh directory outside the repository")
    versions = ET.parse(ROOT / "build/Versions.props")
    version, avalonia = versions.findtext(".//AtomUIVersion"), versions.findtext(".//AvaloniaVersion")
    contract, hashes, _ = inventory(packages, version)
    verify_manifest(packages, args.manifest_sha256, version, hashes)
    frameworks, runtime = contract["tfms"], contract["runtime"]
    check(frameworks and runtime, "Empty release contract")

    work = output / "checks"
    shutil.copytree(HERE / "PackageChecks", work, ignore=shutil.ignore_patterns("bin", "obj"))
    write_config(output / "NuGet.Config", packages)
    project = ET.Element("Project")
    items = ET.SubElement(project, "ItemGroup")
    for package in runtime:
        ET.SubElement(items, "PackageReference", Include=package, Version=f"[{version}]")
    ET.ElementTree(project).write(work / "References/Packages.props", encoding="utf-8")
    frameworks_file = ET.Element("Project")
    ET.SubElement(ET.SubElement(frameworks_file, "PropertyGroup"), "CheckFrameworks").text = ";".join(frameworks)
    ET.ElementTree(frameworks_file).write(work / "Frameworks.props", encoding="utf-8")
    env = dict(os.environ, NUGET_PACKAGES=str(output / "packages"), NUGET_HTTP_CACHE_PATH=str(output / "http"),
               DOTNET_CLI_UI_LANGUAGE="en-US", DOTNET_NOLOGO="1", DOTNET_CLI_HOME=str(output / "cli"))
    properties = [f"-p:AtomUIVersion={version}", f"-p:AvaloniaVersion={avalonia}"]

    def run(name, *command, cwd=work):
        with (output / f"{name}.log").open("a", encoding="utf-8") as log:
            result = subprocess.run(command, cwd=cwd, env=env, stdout=subprocess.PIPE, stderr=subprocess.STDOUT,
                                    text=True, encoding="utf-8", errors="replace", timeout=1800)
            print(json.dumps(command), result.stdout, f"exit={result.returncode}", sep="\n", file=log, flush=True)
        check(result.returncode == 0, f"{name} failed:\n{result.stdout[-4000:]}")
        return result.stdout

    def restore(name):
        run(name, "dotnet", "restore", f"{name}/{name}.csproj", "--configfile", str(output / "NuGet.Config"), *properties)

    def nullability():
        for name in ("References", "Nullability"):
            restore(name)
        verify_sources(work / "References", output, packages, hashes, version)
        run("Nullability", "dotnet", "build", "Nullability/Nullability.csproj", "-c", "Release", "--no-restore", *properties)
        for tfm in frameworks:
            run("References", "dotnet", "msbuild", "References/References.csproj", "-t:WriteReferences", "-nologo",
                f"-p:TargetFramework={tfm}", *properties)
            text = run("Nullability", "dotnet", "Nullability/bin/Release/net11.0/Nullability.dll",
                       f"References/{tfm}.txt", *runtime)
            print(tfm, text.strip().splitlines()[-1], flush=True)

    def initialization():
        restore("Initialization")
        verify_sources(work / "Initialization", output, packages, hashes, version)
        run("Initialization", "dotnet", "build", "Initialization/Initialization.csproj", "-c", "Release", "--no-restore",
            *properties)
        binary = next((work / "Initialization/bin/Release/net10.0").glob("Initialization" + (".exe" if os.name == "nt" else "")))
        print(run("Initialization", str(binary)).strip().splitlines()[-1], flush=True)

    def localization():
        restore("Localization")
        verify_sources(work / "Localization", output, packages, hashes, version)
        run("Localization", "dotnet", "build", "Localization/Localization.csproj", "-c", "Release", "--no-restore", *properties)
        for tfm in frameworks:
            text = run("Localization", "dotnet", f"Localization/bin/Release/{tfm}/Localization.dll")
            check(f"LOCALIZATION_PASS {tfm}" in text, f"Localization did not run on {tfm}")
            print(tfm, "LOCALIZATION_PASS", flush=True)

    def template():
        folder = output / "template"
        run("Template", "dotnet", "new", "install", str(packages / f"{TEMPLATE}.{version}.nupkg"))
        for name, extra, expected in (("Default", (), version), ("Override", ("--atomUIVersion", "0.0.1-override"), "0.0.1-override")):
            run("Template", "dotnet", "new", "atomui-language-pack", "-n", name, "-o", str(folder / name), *extra)
            source = (folder / name / f"{name}.csproj").read_text(encoding="utf-8")
            check(expected in source, f"{name} template project does not use AtomUI {expected}")
        run("Template", "dotnet", "restore", str(folder / "Default/Default.csproj"),
            "--configfile", str(output / "NuGet.Config"), cwd=folder)
        print("TEMPLATE_PASS", flush=True)

    results = {}
    for item in (nullability, initialization, localization, template):
        try:
            item()
            results[item.__name__] = "passed"
        except (RuntimeError, OSError, StopIteration, subprocess.TimeoutExpired) as error:
            results[item.__name__] = str(error) or type(error).__name__
            print(item.__name__, "FAILED", results[item.__name__], flush=True)
    (output / "results.json").write_text(json.dumps({
        "version": version, "manifestSha256": args.manifest_sha256, "packages": hashes, "results": results
    }, indent=2), encoding="utf-8")
    check(all(result == "passed" for result in results.values()), f"See {output}")


if __name__ == "__main__":
    main()
