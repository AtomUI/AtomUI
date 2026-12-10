#!/usr/bin/env python3
"""On-demand check of build/AtomUI.AvaloniaXamlIntegrity.targets in throwaway Avalonia projects.

Builds a temporary Lib + App pair outside the repository that imports only the integrity targets and the
toolchain task registry, then drives the failure modes of Avalonia's compilation-triggered XAML compiler:
steady incremental builds, an un-compiled assembly with future-dated outputs, a build killed after Csc,
a reference deleted under a concurrent build, an assembly rewritten before the check or between the check and
the copy, and publish --no-build of an un-compiled assembly. The compiled state is judged independently of the task under test: a compiled
assembly contains the CompiledAvaloniaXaml namespace string, the raw Csc output never does.

Requires a built toolchain task assembly (dotnet build src/AtomUI.Toolchain/AtomUI.Toolchain.csproj) and the
Avalonia package in the local NuGet cache. Run it from any directory; it never builds inside the repository.
"""
import argparse
import os
import re
import shutil
import signal
import subprocess
import sys
import tempfile
import time
from pathlib import Path

REPO = Path(__file__).resolve().parents[3]
MARKER = b"CompiledAvaloniaXaml"

LIB_PROJECT = """<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFramework>net10.0</TargetFramework><Nullable>enable</Nullable></PropertyGroup>
  <ItemGroup><PackageReference Include="Avalonia" Version="{avalonia}" /></ItemGroup>
</Project>
"""
APP_PROJECT = """<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework><Nullable>enable</Nullable></PropertyGroup>
  <ItemGroup><PackageReference Include="Avalonia" Version="{avalonia}" /></ItemGroup>
  <ItemGroup><ProjectReference Include="../Lib/Lib.csproj" /></ItemGroup>
</Project>
"""
DICTIONARY = """<ResourceDictionary xmlns="https://github.com/avaloniaui"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    x:Class="{ns}.{name}">
    <x:String x:Key="{name}Text">{name}</x:String>
</ResourceDictionary>
"""
CODE_BEHIND = """namespace {ns};
public partial class {name} : Avalonia.Controls.ResourceDictionary
{{
    public {name}() => Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);
}}
"""
DIRECTORY_PROPS = """<Project>
  <PropertyGroup><AtomUIBuildTasksAssembly>{tasks}</AtomUIBuildTasksAssembly></PropertyGroup>
</Project>
"""
# The two injection targets reproduce, deterministically, what a concurrent build in a shared output tree does.
DIRECTORY_TARGETS = """<Project>
  {integrity}
  <Target Name="_VerifyDeleteReferenceBeforeXaml" BeforeTargets="CompileAvaloniaXaml"
          Condition="'$(MSBuildProjectName)' == 'App' and '$(ATOMUI_XAML_INTEGRITY_DELETE_REF)' == '1'">
    <Delete Files="$(MSBuildThisFileDirectory)Lib/obj/Debug/net10.0/ref/Lib.dll" />
  </Target>
  <Target Name="_VerifyRewriteBeforeCopy" BeforeTargets="AtomUIVerifyAvaloniaXamlCompilation"
          Condition="'$(MSBuildProjectName)' == 'App' and '$(ATOMUI_XAML_INTEGRITY_REWRITE)' != ''">
    <Copy SourceFiles="$(ATOMUI_XAML_INTEGRITY_REWRITE)" DestinationFiles="@(IntermediateAssembly)" />
  </Target>
  <Target Name="_VerifyRewriteAfterCheck" AfterTargets="AtomUIVerifyAvaloniaXamlCompilation"
          Condition="'$(MSBuildProjectName)' == 'App' and '$(ATOMUI_XAML_INTEGRITY_REWRITE_AFTER_CHECK)' != ''">
    <Copy SourceFiles="$(ATOMUI_XAML_INTEGRITY_REWRITE_AFTER_CHECK)" DestinationFiles="@(IntermediateAssembly)" />
  </Target>
</Project>
"""


class Fixture:
    def __init__(self, root, tasks, avalonia, guard=True):
        self.guard = guard
        self.root = root
        self.tasks = tasks
        self.avalonia = avalonia
        self.logs = root / "logs"
        self.counter = 0

    def project_obj(self, name):
        return self.root / name / "obj" / "Debug" / "net10.0" / (name + ".dll")

    def stamp(self, name):
        return self.root / name / "obj" / "Debug" / "net10.0" / "Avalonia" / "atomui-xaml-compiled.stamp"

    def app_bin_lib(self):
        return self.root / "App" / "bin" / "Debug" / "net10.0" / "Lib.dll"

    def create(self):
        self.logs.mkdir(parents=True)
        (self.root / "Directory.Build.props").write_text(DIRECTORY_PROPS.format(tasks=self.tasks))
        integrity = REPO / "build" / "AtomUI.AvaloniaXamlIntegrity.targets"
        guard = '<Import Project="' + str(integrity) + '" />' if self.guard else "<!-- guard omitted -->"
        (self.root / "Directory.Build.targets").write_text(DIRECTORY_TARGETS.format(integrity=guard))
        for name, template in (("Lib", LIB_PROJECT), ("App", APP_PROJECT)):
            directory = self.root / name / "Themes"
            directory.mkdir(parents=True)
            (self.root / name / (name + ".csproj")).write_text(template.format(avalonia=self.avalonia))
            resource = name + "Resources"
            (directory / (resource + ".axaml")).write_text(DICTIONARY.format(ns=name, name=resource))
            (directory / (resource + ".axaml.cs")).write_text(CODE_BEHIND.format(ns=name, name=resource))
            (self.root / name / "Source.cs").write_text("namespace " + name + ";\npublic static class Source { }\n")
        (self.root / "App" / "Program.cs").write_text(
            "namespace App;\npublic static class Program { public static void Main() => _ = new AppResources(); }\n")

    def touch_source(self, name):
        path = self.root / name / "Source.cs"
        self.counter += 1
        path.write_text(path.read_text() + "// edit " + str(self.counter) + "\n")

    def dotnet(self, label, arguments, env=None, background=False):
        self.counter += 1
        log = self.logs / (str(self.counter).zfill(3) + "-" + label + ".log")
        command = ["dotnet"] + arguments + ["-nologo", "-nodeReuse:false",
                                            "-flp:logfile=" + str(log) + ";verbosity=detailed"]
        environment = dict(os.environ)
        environment.update(env or {})
        environment["MSBUILDDISABLENODEREUSE"] = "1"
        if background:
            process = subprocess.Popen(command, cwd=self.root, env=environment, stdout=subprocess.DEVNULL,
                                       stderr=subprocess.DEVNULL, start_new_session=True)
            return process, log
        result = subprocess.run(command, cwd=self.root, env=environment, stdout=subprocess.DEVNULL,
                                stderr=subprocess.DEVNULL)
        return result.returncode, read(log)

    def build(self, label, env=None, extra=None):
        return self.dotnet(label, ["build", "App/App.csproj"] + (extra or []), env)


def read(path):
    try:
        return path.read_text(errors="replace")
    except FileNotFoundError:
        return ""


def compiled(path):
    return path.exists() and MARKER in path.read_bytes()


def corecompile_runs(log):
    return len(re.findall(r'Building target "CoreCompile" completely', log))


class Checks:
    def __init__(self):
        self.failures = []

    def expect(self, condition, description):
        print(("  PASS " if condition else "  FAIL ") + description)
        if not condition:
            self.failures.append(description)
        return condition


def make_raw(fixture, name):
    """Csc output without XAML compilation, in place: the state an interrupted or failed XAML compile leaves."""
    fixture.touch_source(name)
    code, _ = fixture.dotnet("raw-" + name, ["build", name + "/" + name + ".csproj",
                                             "-p:EnableAvaloniaXamlCompilation=false"])
    return code == 0 and not compiled(fixture.project_obj(name))


def scenario_steady(fixture, checks):
    print("steady incremental builds")
    code, _ = fixture.build("steady-1")
    checks.expect(code == 0 and compiled(fixture.project_obj("Lib")) and compiled(fixture.project_obj("App")),
                  "build 1 succeeds and both assemblies have compiled XAML")
    for index in range(2, 6):
        code, log = fixture.build("steady-" + str(index))
        checks.expect(code == 0 and corecompile_runs(log) == 0,
                      "build " + str(index) + " skips CoreCompile in both projects")
        checks.expect(fixture.stamp("Lib").exists() and fixture.stamp("App").exists(),
                      "build " + str(index) + " keeps both stamps")


def scenario_future_dated(fixture, checks):
    print("un-compiled assembly with future-dated outputs")
    checks.expect(make_raw(fixture, "Lib"), "Lib's intermediate assembly is raw Csc output")
    future = time.time() + 86400
    for path in (fixture.root / "Lib" / "obj" / "Debug" / "net10.0").rglob("*"):
        if path.is_file():
            os.utime(path, (future, future))
    code, log = fixture.build("future-heal")
    checks.expect(code == 0 and "not a completed Avalonia XAML compilation" in log,
                  "the next build reports the assembly and succeeds")
    checks.expect(compiled(fixture.project_obj("Lib")) and compiled(fixture.app_bin_lib()),
                  "Lib's assembly and its copy in App's output have compiled XAML")


def scenario_killed(fixture, checks, repeat):
    print("build killed after Csc wrote the assembly")
    target = fixture.project_obj("Lib")
    for attempt in range(1, repeat + 1):
        before = target.stat().st_mtime_ns
        fixture.touch_source("Lib")
        process, _ = fixture.dotnet("kill-" + str(attempt), ["build", "App/App.csproj", "-m:1"], background=True)
        killed = False
        while process.poll() is None:
            if target.exists() and target.stat().st_mtime_ns != before:
                os.killpg(process.pid, signal.SIGKILL)
                killed = True
                break
            time.sleep(0.002)
        process.wait()
        raw = not compiled(target)
        code, _ = fixture.build("kill-heal-" + str(attempt))
        checks.expect(killed and raw and code == 0 and compiled(target) and compiled(fixture.app_bin_lib()),
                      "attempt " + str(attempt) + ": killed with raw output, next build heals")


def scenario_reference_deleted(fixture, checks, repeat):
    print("reference deleted under a concurrent build")
    target = fixture.project_obj("App")
    for attempt in range(1, repeat + 1):
        fixture.touch_source("App")
        code, log = fixture.build("refdel-" + str(attempt), env={"ATOMUI_XAML_INTEGRITY_DELETE_REF": "1"})
        failed_loudly = code != 0 and "AVLN9999" in log
        code, _ = fixture.build("refdel-heal-" + str(attempt))
        checks.expect(failed_loudly and code == 0 and compiled(target),
                      "attempt " + str(attempt) + ": XAML compile fails loudly, next build heals")


def scenario_rewritten(fixture, checks, repeat):
    print("assembly rewritten by another build before the check, and between the check and the copy")
    raw = fixture.root / "raw-App.dll"
    if not checks.expect(make_raw(fixture, "App"), "a raw App assembly is available"):
        return
    shutil.copyfile(fixture.project_obj("App"), raw)
    code, _ = fixture.build("rewrite-prepare")
    bin_app = fixture.root / "App" / "bin" / "Debug" / "net10.0" / "App.dll"
    checks.expect(code == 0 and compiled(bin_app), "App is compiled again")
    for attempt in range(1, repeat + 1):
        fixture.touch_source("App")
        code, log = fixture.build("rewrite-" + str(attempt), env={"ATOMUI_XAML_INTEGRITY_REWRITE": str(raw)})
        failed_loudly = code != 0 and "ATOMUIBUILD001" in log
        kept = compiled(bin_app) and (fixture.root / "App" / "obj" / "Debug" / "net10.0" / "ref" / "App.dll").exists()
        code, _ = fixture.build("rewrite-heal-" + str(attempt))
        checks.expect(failed_loudly and kept and code == 0 and compiled(bin_app),
                      "attempt " + str(attempt) + ": ATOMUIBUILD001, output and reference assembly intact, next build heals")
    for attempt in range(1, repeat + 1):
        fixture.touch_source("App")
        code, log = fixture.build("race-" + str(attempt), env={"ATOMUI_XAML_INTEGRITY_REWRITE_AFTER_CHECK": str(raw)})
        failed_loudly = code != 0 and "ATOMUIBUILD001" in log
        nothing_raw = not bin_app.exists() or compiled(bin_app)
        code, _ = fixture.build("race-heal-" + str(attempt))
        checks.expect(failed_loudly and nothing_raw and code == 0 and compiled(bin_app),
                      "attempt " + str(attempt) + ": rewrite after the check is caught on the copy, next build heals")


def scenario_publish_no_build(fixture, checks):
    print("publish --no-build of an un-compiled assembly")
    checks.expect(make_raw(fixture, "App"), "App's intermediate assembly is raw Csc output")
    publish = fixture.root / "publish"
    code, log = fixture.dotnet("publish-no-build", ["publish", "App/App.csproj", "-c", "Debug", "--no-build", "-o", str(publish)])
    checks.expect(code != 0 and "ATOMUIBUILD001" in log and not (publish / "App.dll").exists(),
                  "publish fails with ATOMUIBUILD001 and publishes no App.dll")
    code, _ = fixture.build("publish-heal")
    checks.expect(code == 0 and compiled(fixture.project_obj("App")), "the next build heals")


def avalonia_version():
    text = (REPO / "build" / "Versions.props").read_text()
    match = re.search(r"<AvaloniaVersion>([^<]+)</AvaloniaVersion>", text)
    if not match:
        raise SystemExit("AvaloniaVersion is missing from build/Versions.props.")
    return match.group(1)


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--tasks-assembly", default=str(
        REPO / ".artifacts" / "bin" / "Debug" / "toolchain" / "tasks" / "net10.0" / "AtomUI.Build.Tasks.dll"))
    parser.add_argument("--repeat", type=int, default=1,
                        help="attempts for the killed, reference-deleted and rewritten scenarios")
    parser.add_argument("--keep", action="store_true", help="keep the temporary projects and logs")
    parser.add_argument("--without-guard", action="store_true",
                        help="negative control: omit the integrity targets; the failure scenarios must then fail")
    arguments = parser.parse_args()
    if sys.platform == "win32":
        raise SystemExit("The killed-build scenario uses POSIX process groups; run this check on macOS or Linux.")
    tasks = Path(arguments.tasks_assembly).resolve()
    if not tasks.exists():
        raise SystemExit("Toolchain task assembly not found at " + str(tasks) +
                         "; build src/AtomUI.Toolchain/AtomUI.Toolchain.csproj first.")
    sources = [path for path in (REPO / "src" / "AtomUI.Toolchain").rglob("*") if path.is_file()]
    sources.append(REPO / "build" / "AtomUI.Build.Tasks.Process.cs")
    newest = max(sources, key=lambda path: path.stat().st_mtime)
    if newest.stat().st_mtime > tasks.stat().st_mtime:
        raise SystemExit("Toolchain task assembly " + str(tasks) + " is older than " + str(newest.relative_to(REPO)) +
                         "; rebuild src/AtomUI.Toolchain/AtomUI.Toolchain.csproj so this check runs the current task.")

    root = Path(tempfile.mkdtemp(prefix="atomui-xaml-integrity-"))
    fixture = Fixture(root, tasks, avalonia_version(), guard=not arguments.without_guard)
    checks = Checks()
    started = time.time()
    try:
        fixture.create()
        code, _ = fixture.dotnet("restore", ["restore", "App/App.csproj"])
        if code != 0:
            raise SystemExit("Restoring the temporary projects failed; logs are in " + str(fixture.logs))
        scenario_steady(fixture, checks)
        scenario_killed(fixture, checks, arguments.repeat)
        scenario_reference_deleted(fixture, checks, arguments.repeat)
        scenario_rewritten(fixture, checks, arguments.repeat)
        scenario_publish_no_build(fixture, checks)
        # Last: future-dated outputs would make every later build of App compile regardless of the guard.
        scenario_future_dated(fixture, checks)
    finally:
        elapsed = time.time() - started
        if checks.failures or arguments.keep:
            print("Temporary projects and logs kept in " + str(root))
        else:
            shutil.rmtree(root, ignore_errors=True)
    print(("FAILED: " + str(len(checks.failures)) + " check(s)") if checks.failures else "PASSED",
          "in " + str(round(elapsed)) + "s")
    return 1 if checks.failures else 0


if __name__ == "__main__":
    sys.exit(main())
