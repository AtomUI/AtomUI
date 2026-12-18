"""Build historical control sources against current dependencies and measure both with the same host."""
import hashlib
import json
import os
import re
import shutil
import subprocess
import sys
import tempfile
import xml.etree.ElementTree as ET
from pathlib import Path

sys.dont_write_bytecode = True
ROOT = Path(__file__).resolve().parents[3]
sys.path.insert(0, str(ROOT / "scripts/verification"))
from affected.evidence import fingerprint, write_json
from affected.performance import BENCHMARK, compare_rounds, failed_scenarios, runtime_hashes

PROJECT = "tools/performances/AtomUI.Performance/AtomUI.Performance.csproj"


def git(*args):
    return subprocess.check_output(["git", *args], cwd=ROOT)


def file_list(data):
    return [os.fsdecode(item) for item in data.split(b"\0") if item]


def project_directory(product):
    return Path(product.get("directory", "src/" + product["project"]))


def adapt_menu_popup_host(source):
    # Historical menu and button templates share the current Flyout, MenuItem and SplitButton registrations.
    source = source.replace(b"IsOverlayPopupEnabled", b"PopupHostMode")
    source = source.replace(b"StyledProperty<bool> PopupHostModeProperty", b"StyledProperty<PopupHostMode> PopupHostModeProperty")
    source = source.replace(b"bool PopupHostMode\n", b"PopupHostMode PopupHostMode\n")
    source = source.replace(b"Register<DropdownButton, bool>(nameof(PopupHostMode), true)",
                            b"Register<DropdownButton, PopupHostMode>(nameof(PopupHostMode), PopupHostMode.Overlay)")
    source = source.replace(b"Register<MenuItem, bool>(nameof(PopupHostMode))",
                            b"Register<MenuItem, PopupHostMode>(nameof(PopupHostMode), PopupHostMode.Native)")
    source = source.replace(b"PopupHostModeProperty.OverrideDefaultValue<MenuFlyout>(true)",
                            b"PopupHostModeProperty.OverrideDefaultValue<MenuFlyout>(PopupHostMode.Overlay)")
    source = source.replace(b"_popup[!Popup.ShouldUseOverlayLayerProperty] = this[!PopupHostModeProperty];",
                            b"_popup.Bind(Popup.ShouldUseOverlayLayerProperty, this.GetObservable(PopupHostModeProperty, PopupHostModeConverter.ShouldUseOverlayLayer));")
    source = source.replace(b'Property="PopupHostMode" Value="True"', b'Property="PopupHostMode" Value="Overlay"')
    source = source.replace(b"[PopupHostMode=False]", b"[PopupHostMode=Native]")
    return source.replace(b"{TemplateBinding PopupHostMode}",
                          b"{TemplateBinding PopupHostMode, Converter={x:Static atom:PopupHostModeConverter.UseOverlayLayer}}")


def adapt_popup_placement(relative, source):
    # The linked templates use Popup, while Flyout still owns a nullable override.
    if relative.endswith(".axaml"):
        return re.sub(rb"(<atom:Popup\b[^>]*)\bRequestedPlacement=", rb"\1Placement=", source)
    if relative in ("Menu/ContextMenu.cs", "TabControl/TabScrollViewer.cs", "Tooltip/ToolTip.cs"):
        return source.replace(b"RequestedPlacement", b"Placement")
    if relative == "Flyouts/Flyout.cs":
        source = source.replace(b"PopupControl.RequestedPlacementProperty.AddOwner<Flyout>()",
                                b"AvaloniaProperty.Register<Flyout, PlacementMode?>(nameof(RequestedPlacement))")
        return re.sub(rb"popup\[!PopupControl\.RequestedPlacementProperty\]\s*= this\[!RequestedPlacementProperty\];",
                      b"popup.Bind(PopupControl.PlacementProperty, "
                      b"this.GetObservable(RequestedPlacementProperty, value => value ?? Placement));\n"
                      b"        popup.Bind(PopupControl.PlacementStrategyProperty, "
                      b"this.GetObservable(RequestedPlacementProperty, static value => value.HasValue ? "
                      b"PopupPlacementStrategy.Enhanced : PopupPlacementStrategy.Native));", source)
    return source


def baseline_imports(temp, baseline, products):
    # Link preserves the logical resource path of historical AXAML stored outside the checkout.
    try:
        resolved = git("rev-parse", "--verify", baseline + "^{commit}").decode().strip()
    except subprocess.CalledProcessError as error:
        raise ValueError("Performance baseline commit is unavailable locally: " + baseline) from error
    if resolved != baseline:
        raise ValueError("The performance baseline must be a full commit SHA")
    props = ET.Element("Project")
    ET.SubElement(props, "Import", Project=str(ROOT / "Directory.Build.props"))
    condition = " Or ".join(f"'$(MSBuildProjectName)' == '{p['project']}'" for p in products)
    group = ET.SubElement(props, "PropertyGroup", Condition=condition)
    ET.SubElement(group, "OutputPath").text = str(temp / "bin")
    ET.SubElement(group, "IntermediateOutputPath").text = str(temp / "obj/$(MSBuildProjectName)/$(Configuration)") + "/"

    targets = ET.Element("Project")
    ET.SubElement(targets, "Import", Project=str(ROOT / "Directory.Build.targets"))
    languages = {}
    for product in products:
        name = product["project"]
        project_dir = project_directory(product)
        scopes = [(project_dir / path).as_posix() for path in product["inputs"]]
        # A linked startup image must be rebuilt against its own token schema. Both builds
        # compile the current benchmark sources, without importing historical scenarios.
        if name == BENCHMARK and (scopes or not product.get("references")):
            raise ValueError("The benchmark must use current sources and verified baseline references")
        changed, originals = set(), set()
        if scopes:
            changed.update(file_list(git("diff", "--no-renames", "--name-only", "-z", baseline, "--", *scopes)))
            changed.update(file_list(git("ls-files", "--others", "--exclude-standard", "-z", "--", *scopes)))
            originals = set(file_list(git("ls-tree", "-r", "--name-only", "-z", baseline, "--", *scopes)))
        elif name != BENCHMARK:
            raise ValueError("Missing baseline inputs for " + name)
        condition = f"'$(MSBuildProjectName)' == '{name}'"
        # Only the benchmark needs the old spelling of a renamed public API.
        if name == BENCHMARK and product.get("baselineDefine"):
            host = ET.SubElement(targets, "PropertyGroup", Condition=condition)
            ET.SubElement(host, "DefineConstants").text = "$(DefineConstants);" + product["baselineDefine"]
        inputs = ET.SubElement(targets, "ItemGroup", Condition=condition)
        catalogs = {}
        boolean_names = {key.encode("ascii"): ("Is" + key).encode("ascii")
                         for key in product.get("isPrefixProperties", [])}
        boolean_names.update({key.encode("ascii"): value.encode("ascii")
                              for key, value in product.get("booleanRenames", {}).items()})
        matched = set()
        for path in sorted(changed):
            relative = Path(path).relative_to(project_dir).as_posix()
            # Keep dependent adapters paired with the same current infrastructure on both sides.
            if relative in product.get("sharedFiles", []):
                continue
            original = temp / "inputs" / path if path in originals else None
            if original is not None:
                original.parent.mkdir(parents=True, exist_ok=True)
                source = git("show", baseline + ":" + path)
                # Historical controls build against the current resource key generator.
                if path.endswith((".cs", ".axaml")):
                    source = re.sub(rb"\b(?!(?:Design|Compiled|T)TokenKind\b)([A-Za-z_]\w*)TokenKind\b",
                                    rb"\1TokenKey", source)
                    if (relative.startswith(("Menu/", "Flyouts/", "DropdownButton/", "Buttons/Themes/SplitButtonTheme"))
                            and b"IsOverlayPopupEnabled" in source):
                        source = adapt_menu_popup_host(source)
                    if (relative == "Flyouts/MenuFlyoutPresenter.cs" and
                            "Flyouts/MenuFlyoutPresenter.cs" in product["inputs"]):
                        # Both suites use the current presenter template. The dropdown suite also
                        # uses the current Menu registration and its optional DIP limit.
                        source = source.replace(b"MaxPopupHeight", b"EffectiveMaxPopupHeight")
                        if "Menu" not in product["inputs"]:
                            source = source.replace(b"DisplayPageSize", b"MaxVisibleRows")
                            source = source.replace(b"CalculateMaxHeight(IsScrollEnabled, MaxVisibleRows,",
                                                    b"CalculateMaxHeight(IsScrollEnabled, MaxVisibleRows, null,")
                    if relative == "TopNav/Themes/TopNavItemTheme.axaml":
                        # The control-properties baseline links this template against the current TopNavToken.
                        source = source.replace(b"TopNavTokenResource Horizontal", b"TopNavTokenResource ")
                    if b"RequestedPlacement" in source:
                        source = adapt_popup_placement(relative, source)
                # Only the linked historical sources need the current Boolean property spelling.
                # Match the CLR property and its Avalonia field, leaving longer method names intact.
                if boolean_names and path.endswith((".cs", ".axaml")):
                    for key, replacement in boolean_names.items():
                        token = rb"\b" + re.escape(key) + rb"(?=Property\b|\b)"
                        source, count = re.subn(token, replacement, source)
                        if count:
                            matched.add(key)
                original.write_bytes(source)
            if path.endswith(".xlf"):
                # Supply historical catalogs before the localization targets propagate their
                # metadata to Roslyn. Remove the originals from both lists after the normal glob.
                ET.SubElement(inputs, "AtomUILanguage", Remove=str(ROOT / path))
                ET.SubElement(inputs, "AdditionalFiles", Remove=str(ROOT / path))
                catalogs[ROOT / path] = original
                continue
            item = {".cs": "Compile", ".axaml": "AvaloniaXaml"}.get(Path(path).suffix)
            if item is None:
                raise ValueError("Unmapped baseline input: " + path)
            ET.SubElement(inputs, item, Remove=relative)
            if original is not None:
                ET.SubElement(inputs, item, Include=str(original), Link=relative)
        if matched != boolean_names.keys():
            raise ValueError(f"Unused Boolean property mappings for {name}: {sorted(boolean_names.keys() - matched)}")
        if catalogs:
            languages[name] = catalogs
            items = ET.SubElement(props, "ItemGroup", Condition=condition)
            for current, historical in catalogs.items():
                if historical is not None:
                    ET.SubElement(items, "AtomUILanguage", Include=str(historical),
                                  AtomUILanguagePackagePath=current.relative_to(ROOT / project_dir).as_posix())
        if product.get("references") or catalogs:
            target = ET.SubElement(targets, "Target", Name="RecordPerformanceBaselineInputs_" + name.replace(".", "_"),
                                   BeforeTargets="CoreCompile", Condition=condition)
            if product.get("references"):
                ET.SubElement(target, "WriteLinesToFile", File=str(temp / f"{name}.references"),
                              Lines="@(ReferencePathWithRefAssemblies->'%(FullPath)')", Overwrite="true")
            if catalogs:
                for item in ("AtomUILanguage", "AdditionalFiles"):
                    ET.SubElement(target, "WriteLinesToFile", File=str(temp / f"{name}.{item}"),
                                  Lines=f"@({item}->'%(FullPath)')", Overwrite="true")
    for name, xml in (("base.props", props), ("base.targets", targets)):
        ET.ElementTree(xml).write(temp / name, encoding="utf-8", xml_declaration=True)
    return languages


def verify_baseline_languages(temp, name, replacements):
    for item in ("AtomUILanguage", "AdditionalFiles"):
        actual = [Path(line).resolve() for line in (temp / f"{name}.{item}").read_text().splitlines()]
        for current, historical in replacements.items():
            if current.resolve() in actual or (historical is not None and
                                               (not historical.is_file() or actual.count(historical.resolve()) != 1)):
                raise ValueError(f"{name} contains incorrect baseline {item} for {current}")


def verify_baseline_references(temp, project, config, framework):
    name = project["project"]
    actual = [Path(line).resolve() for line in (temp / f"{name}.references").read_text().splitlines()]
    for dependency in project["references"]:
        dll = dependency + ".dll"
        matches = [path for path in actual if path.name == dll]
        root = temp.resolve()
        expected = (root / "bin" / framework / dll, root / "obj" / dependency / config / framework / "ref" / dll)
        if len(matches) != 1 or matches[0] not in expected or not matches[0].is_file():
            raise ValueError(f"{name} did not compile against baseline {dll}: {matches}")


def measure(profile, temp):
    suite = profile["suite"]
    benchmark = profile.get("benchmark", BENCHMARK)
    project_file = PROJECT if benchmark == BENCHMARK else f"tools/performances/{benchmark}/{benchmark}.csproj"
    projects = profile["products"]
    config, framework = profile["configuration"], profile["framework"]
    build = ["--configuration", config, "--framework", framework, "--nologo", "--verbosity", "minimal", "-m:1", "-nr:false"]
    languages = baseline_imports(temp, profile["baseline"], projects)
    if suite == "message":
        from verify_message import adapt_baseline
        adapt_baseline(temp)
    info = subprocess.check_output(["dotnet", "--info"], cwd=ROOT, text=True)
    subprocess.run(["dotnet", "build", project_file, *build], cwd=ROOT, check=True)
    candidate = ROOT / ".artifacts/bin" / config / framework
    assets = runtime_hashes(candidate, benchmark)
    baseline = temp / "bin" / framework
    products = {project["project"] + ".dll" for project in projects}
    # Leave baseline products absent until the historical sources have actually been built.
    for name in assets.keys() - products:
        dest = baseline / name
        dest.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(candidate / name, dest)
    built_products = {}
    for project in projects:
        name = project["project"]
        subprocess.run(["dotnet", "build", str(project_directory(project) / (name + ".csproj")), *build, "--no-restore",
                        "-p:EmitCompilerGeneratedFiles=false",
                        "-p:BuildProjectReferences=false", f"-p:DirectoryBuildPropsPath={temp / 'base.props'}",
                        f"-p:DirectoryBuildTargetsPath={temp / 'base.targets'}"], cwd=ROOT, check=True)
        dll = name + ".dll"
        built_products[dll] = hashlib.sha256((baseline / dll).read_bytes()).hexdigest()
        if project.get("references"):
            verify_baseline_references(temp, project, config, framework)
        if name in languages:
            verify_baseline_languages(temp, name, languages[name])

    baseline_assets = runtime_hashes(baseline, benchmark)
    if any(baseline_assets.get(dll) != digest for dll, digest in built_products.items()):
        raise ValueError("A later baseline build replaced an earlier historical product")
    if baseline_assets.keys() != assets.keys() or any(baseline_assets[n] != assets[n] for n in assets.keys() - products):
        raise ValueError("Benchmark host or runtime dependencies differ between the two sides")
    verified = {}
    if suite != "gallery":
        control = profile.get("stateControl", profile["control"])
        checks = profile.get("stateChecks", {f"--verify-{suite}-states": f"{control} state verification passed."})
        state = subprocess.check_output(["dotnet", str(candidate / (benchmark + ".dll")), *checks],
                                        cwd=ROOT, text=True)
        verified = {option: marker for option, marker in checks.items() if marker in state.splitlines()}
        if not checks or verified != checks:
            raise ValueError(f"Candidate {control} state verification produced incomplete evidence")

    rounds = []
    for number in range(1, profile["rounds"] + 1):
        pair = {"round": number}
        order = [("baseline", baseline), ("candidate", candidate)]
        for side, directory in (order if number % 2 else reversed(order)):
            path = temp / f"round-{number}-{side}.json"
            args = ["dotnet", str(directory / (benchmark + ".dll"))]
            if suite == "gallery":
                # Gallery verifies readiness on every navigation. compare_rounds also checks each raw shape.
                args += ["--showcase", profile["showcase"], "--warmup", str(profile["warmup"]),
                         "--iterations", str(profile["count"]), "--cold-iterations", "1"]
            else:
                args += ["--suite", suite, "--count", str(profile["count"])]
            args += ["--json", str(path)]
            if suite == "listview":
                args.append("--listview-fixed-frames")
            subprocess.run(args, cwd=ROOT, stdout=subprocess.DEVNULL, check=True)
            pair[side] = json.loads(path.read_text())
        rounds.append(pair)
    if runtime_hashes(candidate, benchmark) != assets or runtime_hashes(baseline, benchmark) != baseline_assets:
        raise ValueError("Measured binaries changed during verification")
    if subprocess.check_output(["dotnet", "--info"], cwd=ROOT, text=True) != info:
        raise ValueError("Toolchain changed during performance verification")
    comparison = compare_rounds(profile, rounds)
    return {"profile": profile, "toolchain": fingerprint(info), "sdk": subprocess.check_output(
                ["dotnet", "--version"], cwd=ROOT, text=True).strip(),
            "candidateArtifacts": assets, "baselineProducts": built_products,
            "stateVerified": True, "stateChecks": verified, "rounds": rounds, "comparison": comparison}


def main(suite):
    check_id = "performance-" + suite if suite else "performance"
    if "ATOMUI_MEASUREMENT_REPORT" not in os.environ:
        raise ValueError(f"Use test.py check --id {check_id} with the registered verifier command")
    report_path = Path(os.environ["ATOMUI_MEASUREMENT_REPORT"])
    policy = json.loads((ROOT / "scripts/verification/test-policy.json").read_text())
    profile = next(rule["measurement"] for rule in policy["obligations"] if rule["id"] == check_id)
    if profile.get("configurations"):
        config = os.environ.get("ATOMUI_MEASUREMENT_CONFIGURATION", profile["configuration"])
        if config not in profile["configurations"]:
            raise ValueError("Unregistered measurement configuration: " + config)
        profile["configuration"] = config
    with tempfile.TemporaryDirectory(prefix=f"atomui-{profile['suite']}-performance-") as directory:
        report = measure(profile, Path(directory))
    write_json(report_path, report)
    failures = failed_scenarios(profile, report["comparison"])
    if failures:
        raise ValueError("Performance gates failed: " + json.dumps(failures, sort_keys=True))
    return 0


def run(suite=None):
    try:
        sys.exit(main(suite))
    except (OSError, ValueError, KeyError, subprocess.CalledProcessError) as error:
        sys.exit(f"{suite or 'Generic'} performance verification failed: {error}")
