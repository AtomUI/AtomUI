"""Generate or verify the reviewed API breaks for the packages produced by BuildNuGetPackages."""
import argparse
import json
import os
import re
import shutil
import subprocess
import tempfile
import urllib.request
import xml.etree.ElementTree as ET
import zipfile
from collections import defaultdict
from pathlib import Path

from compare import HERE, ROOT, compare
from diagnostics import Declarations, coverage
from contract import check_symbols, destination, digest, encode, read, require, unique, validate, version

DOCS = ROOT / "docs/releases"
TOOL = HERE / "bin/Release/net11.0/Symbols.dll"


def git(*args):
    return subprocess.check_output(["git", *args], cwd=ROOT).decode().strip()


def projects(source):
    entries = re.findall(r'PackageId\s*=\s*"([^"]+)";\s*ProjectPath\s*=\s*"([^"]+)"', source)
    require(entries and len(entries) == len(re.findall(r'\bPackageId\s*=\s*"', source)),
            "Unrecognized NuGetPackageProjects.ps1 entry")
    return unique(entries)


def baseline_files(ids, base, local, folder):
    cache = Path(os.getenv("NUGET_PACKAGES", Path.home() / ".nuget/packages"))
    folder.mkdir()
    result = {}
    for package in ids:
        name = f"{package}.{base}.nupkg"
        path = folder / name
        cached = cache / package.lower() / base / name.lower()
        if local or cached.exists():
            shutil.copyfile(local / name if local else cached, path)
        else:
            url = f"https://api.nuget.org/v3-flatcontainer/{package.lower()}/{base}/{name.lower()}"
            with urllib.request.urlopen(url, timeout=120) as response, path.open("wb") as output:
                shutil.copyfileobj(response, output)
        result[package] = path
    return result


def inventory(files, expected, commit):
    frameworks, contracts = {}, set()
    for package, path in files.items():
        with zipfile.ZipFile(path) as archive:
            spec, = [name for name in archive.namelist() if name.endswith(".nuspec") and "/" not in name]
            meta = ET.fromstring(archive.read(spec)).find("{*}metadata")
            repo = meta.find("{*}repository")
            require(meta.findtext("{*}id") == package and meta.findtext("{*}version") == expected,
                    f"Package identity mismatch: {path}")
            if repo is not None and repo.get("commit"):
                require(repo.get("commit") == commit, f"Repository commit mismatch: {path}")
            entries = [item for item in archive.namelist() if not item.endswith("/")]
            require(len(entries) == len(set(entries)), f"Duplicate ZIP entry: {path}")
            frameworks[package] = {item.split("/")[1] for item in entries if item.startswith(("lib/", "ref/"))}
            contracts.add((package, "package", package))
            for item in entries:
                if item.startswith(("lib/", "ref/", "tools/", "build/", "buildTransitive/", "analyzers/")):
                    contracts.add((package, "asset", item))
            for group in meta.findall(".//{*}group") + meta.findall("{*}dependencies"):
                for dep in group.findall("{*}dependency"):
                    value = dep.get("version", "")
                    if dep.get("id") in files:
                        value = value.replace(expected, "$release")
                    contracts.add((package, "dependency", group.get("targetFramework", ""), dep.get("id"), value))
    return frameworks, contracts


def surface(files, folder, name, relevant, resolver):
    source, output = folder / (name + ".json"), folder / (name + ".jsonl")
    source.write_bytes(encode({key: str(value) for key, value in files.items()}))
    with output.open("wb") as stream:
        subprocess.run(["dotnet", TOOL, "surface", source], stdout=stream, check=True)
    index, declarations = {}, set()
    with output.open(encoding="utf-8") as stream:
        for package, tfm, assembly, symbol, signature, owner, displays in map(json.loads, stream):
            resolver.register(name == "after", package, tfm, symbol, owner, displays)
            require(symbol, f"Unidentified declaration in {package}")
            declarations.add((package, "declaration", symbol, tfm, assembly, signature))
            if symbol in relevant:
                index.setdefault(symbol, {}).setdefault(tfm, []).append((package, assembly, signature))
    require(declarations, f"No public API found in {name}")
    return index, declarations


def source_changes(commit, project_paths):
    # Include implementations and AXAML. A changed default or resource can leave every signature intact.
    roots = {str(Path(p).parent.as_posix()): package for package, p in project_paths.items()}
    paths = git("diff", "--no-renames", "--name-only", commit, "--", "src", "build").splitlines()
    for name in paths:
        if name == "build/Versions.props":
            continue
        package = next((roots[p.as_posix()] for p in Path(name).parents if p.as_posix() in roots), "build")
        file = ROOT / name
        fingerprint = digest(file.read_bytes().replace(b"\r\n", b"\n")) if file.exists() else "removed"
        yield package, "source", name, fingerprint


def assign(rules, routes, facts, exclusions=None):
    """CP facts require exact old symbols. Package routes only classify supplementary evidence."""
    symbols, packages = defaultdict(list), {}
    for key, rule in rules.items():
        if "package" in rule:
            packages[rule["package"]] = key
        for symbol in rule.get("rename", rule.get("review", {})):
            symbols[symbol].append((key, rule.get("tfms")))
    excluded = {}
    for key, entry in (exclusions or {}).items():
        require(isinstance(entry, dict) and set(entry) == {"reason", "symbols"} and
                entry["reason"].strip() and entry["symbols"], f"Invalid exclusion: {key}")
        for symbol in entry["symbols"]:
            require(symbol.startswith("M:CompiledAvaloniaXaml.!AvaloniaResources.") and
                    symbol not in symbols and symbol not in excluded, f"Invalid excluded declaration: {symbol}")
            excluded[symbol] = key
    used = set()
    for fact in facts:
        package, kind, value, *rest = fact
        key = None
        if kind in ("CP", "declaration"):
            tfm = rest[0]
            symbol = rest[2] if kind == "CP" else value
            matches = [name for name, scope in symbols.get(symbol, []) if not scope or tfm in scope]
            require(len(matches) <= 1, f"Conflicting rules: {symbol}/{tfm}")
            if matches:
                key = matches[0]
            elif kind == "CP" and symbol in excluded:
                used.add(symbol)
                key = excluded[symbol]
            if kind == "CP":
                require(key, f"Unassigned diagnostic {package}/{tfm} {rest[1]}: {symbol}")
        if key is None:
            key = routes.get(f"{package}/{kind}", packages.get(package, routes.get(package)))
            require(key not in (exclusions or {}), f"Cannot exclude supplementary evidence: {fact[:2]}")
        yield key, fact
    require(used == excluded.keys(), f"Unused exclusions: {excluded.keys() - used}")


def audit(review, facts, folder, rows=None):
    rules = review["rules"]
    groups = defaultdict(list)
    decisions = []
    with (folder / "facts.jsonl").open("w", encoding="utf-8") as stream:
        for key, fact in assign(rules, review.get("routes", {}), sorted(facts), review.get("excluded")):
            if fact[1] == "CP":
                decisions.append((key, fact))
            groups[key or "?"].append(fact)
            stream.write(json.dumps([key, *fact], ensure_ascii=False) + "\n")
    require(not groups.get("?"), f"Unassigned facts: {sorted({row[:2] for row in groups.get('?', [])})}")
    comparison = coverage(rows or (), decisions, folder)
    (folder / "comparison.json").write_bytes(encode(comparison))
    if rows is not None or "comparison" in review:
        require(comparison == review.get("comparison"), f"Unreviewed diagnostic inventory: {comparison}")
    exclusions = review.get("excluded", {})
    require(not rules.keys() & exclusions.keys(),
            "Every exclusion needs a separate decision and reason")
    require(groups.keys() <= (rules.keys() | exclusions.keys()) and exclusions.keys() <= groups.keys(),
            "Unknown audit decision or unused exclusion")
    receipt = {k: digest(encode([rules.get(k, exclusions.get(k)), groups.get(k, [])]))
               for k in sorted(groups.keys() | rules.keys())}
    (folder / "receipt.json").write_bytes(encode(receipt))
    actual = review.get("reviewed", {})
    changed = [key for key in receipt.keys() | actual.keys() if receipt.get(key) != actual.get(key)]
    require(not changed, f"Review required: {sorted(changed)}. See {folder}/facts.jsonl and receipt.json")


def source_receipt(review, facts):
    """Digest the source facts of each decision. Git alone is enough, so this can run before anything is built."""
    groups = defaultdict(list)
    for key, fact in assign(review["rules"], review.get("routes", {}), sorted(facts)):
        require(key is not None, f"No decision covers the source changes in {fact[0]}")
        groups[key].append(fact)
    return {key: digest(encode(group)) for key, group in sorted(groups.items())}


def check_sources(review, path):
    """Fail when a product source changed after its review, naming the files edited since."""
    # A new review has no commit yet. Show all affected files until the first review is committed.
    last_review = git("log", "-1", "--format=%H", "--", path)
    edited = (set(git("diff", "--no-renames", "--name-only", last_review, "--", "src", "build").splitlines())
              if last_review else None)
    current = projects((ROOT / "scripts/NuGetPackageProjects.ps1").read_text(encoding="utf-8"))
    failures = []
    for base, data in review.items():
        tag = git("rev-parse", "--verify", f"refs/tags/v{base}^{{commit}}")
        require(tag == data["commit"], f"Unexpected baseline commit for {base}")
        previous = projects(git("show", f"{tag}:scripts/NuGetPackageProjects.ps1"))
        facts = list(source_changes(tag, previous | current))
        actual, reviewed = source_receipt(data, facts), data.get("sources", {})
        changed = sorted(key for key in actual.keys() | reviewed.keys() if actual.get(key) != reviewed.get(key))
        print(f"{base}: {len(facts)} source facts, {len(changed)} decisions to review", flush=True)
        if changed:
            names = sorted(fact[2] for key, fact in assign(data["rules"], data.get("routes", {}), facts)
                           if key in changed and (edited is None or fact[2] in edited))
            failures.append(f"{base}: review {changed}, then record these digests in 'sources': "
                            f"{json.dumps({key: actual.get(key) for key in changed})}\n  Edited since: " + ("\n    ".join(names) or "nothing, the review itself is incomplete"))
    require(not failures, "Sources changed after the review.\n" + "\n".join(failures))


def check_changelog_links():
    """Check all published guide pairs, including previews and releases before the API manifest."""
    def versions(suffix):
        return {path.name.removesuffix(suffix) for path in DOCS.glob("*" + suffix) if path.is_file()}

    english = versions("-api-changes.md")
    chinese = versions("-api-changes.zh-CN.md")
    require(english == chinese, f"Missing English guides: {sorted(chinese - english)}, "
            f"missing Chinese guides: {sorted(english - chinese)}")

    for name in ("CHANGELOG.md", "CHANGELOG.zh-CN.md"):
        text = (ROOT / name).read_text(encoding="utf-8")
        parts = re.split(r"^## (.+?)[ \t]*$", text, flags=re.M)
        entries = unique(zip(parts[1::2], parts[2::2]))
        missing = english - entries.keys()
        require(not missing, f"{name}: missing versions with migration guides: {sorted(missing)}")
        for number, body in entries.items():
            lines = body.strip().splitlines()
            links = [line for line in lines if line.lstrip().startswith("📖 [Migration Guide]")]
            if number not in english:
                require(not links, f"{name} {number}: migration shortcut without guide files")
                continue
            expected = (f"📖 [Migration Guide](docs/releases/{number}-api-changes.md) · "
                        f"[中文迁移指南](docs/releases/{number}-api-changes.zh-CN.md)")
            require(links == [expected] and re.fullmatch(r"`\d{4}-\d{2}-\d{2}`", lines[0])
                    and lines[1:4] == ["", expected, ""],
                    f"{name} {number}: expected one migration shortcut after the date:\n{expected}")


def check_guides(target, keys):
    check_changelog_links()
    if not keys:
        return
    for language in ("", ".zh-CN"):
        text = (DOCS / f"{target}-api-changes{language}.md").read_text(encoding="utf-8")
        for key in keys:
            require(text.count(f'<a id="{key}"></a>') == 1, f"Expected one {language or 'en'} anchor: {key}")


def run(args):
    target = ET.parse(ROOT / "build/Versions.props").findtext(".//AtomUIVersion")
    version(target)
    source = HERE / "reviews" / f"{target}.json"
    review = read(source)
    document = {"schema": 1, "target": target, "baselines": {v: data["rules"] for v, data in review.items()}}
    validate(document, target)
    check_guides(target, {key for rules in document["baselines"].values() for key in rules})
    check_sources(review, source)
    if args.sources_only:
        return
    current = projects((ROOT / "scripts/NuGetPackageProjects.ps1").read_text(encoding="utf-8"))
    new = {key: args.packages / f"{key}.{target}.nupkg" for key in current}
    require(set(args.packages.glob("*.nupkg")) == set(new.values()), "Incorrect candidate package set")
    _, assets = inventory(new, target, git("rev-parse", "HEAD"))
    subprocess.run(["dotnet", "build", HERE / "Symbols.csproj", "-c", "Release", "--disable-build-servers",
                    "-v:q"], cwd=ROOT, check=True)
    failures, baselines, inventories = [], {}, {}
    for base, data in review.items():
        logs = Path(tempfile.mkdtemp(prefix=f"{base}-", dir=args.evidence))
        print(f"Evidence: {logs}", flush=True)
        try:
            tag = git("rev-parse", "--verify", f"refs/tags/v{base}^{{commit}}")
            require(tag == data["commit"], f"Unexpected baseline commit for {base}")
            previous = projects(git("show", f"{tag}:scripts/NuGetPackageProjects.ps1"))
            old = baseline_files(previous, base, args.baseline_dir, logs / "baseline")
            inventories[base] = tag, previous, *inventory(old, base, tag)
            baselines[base] = old, logs
        except (ValueError, OSError, subprocess.CalledProcessError) as error:
            failures.append(f"{base}: {error}")
    for base, (rows, errors) in compare(current, baselines, new).items():
        data, (old, logs), (tag, previous, frameworks, old_assets) = review[base], baselines[base], inventories[base]
        try:
            require(not errors, "\n".join(errors))
            print(f"{base}: {len(rows)} CP, {len(set(row[:3] for row in rows))} grouped", flush=True)
            subprocess.run(["pwsh", "-NoProfile", "-File", HERE.parent / "verify-package-layout.ps1",
                            "-PackageDirectory", args.packages, "-BaselineDirectory", logs / "baseline",
                            "-BaselineVersion", base], cwd=ROOT, check=True)
            names = set()
            for rule in data["rules"].values():
                for symbol in rule.get("rename", rule.get("review", {})):
                    names.update((symbol, destination(rule, symbol)))
            for entry in data.get("excluded", {}).values():
                names.update(entry["symbols"])
            resolver = Declarations(rows, data.get("nullableDisplays", []))
            before, left = surface(old, logs, "before", names, resolver)
            after, right = surface(new, logs, "after", names, resolver)
            facts = list(resolver.resolve(rows))
            for package, _, _, tfm, code, symbol, _ in facts:
                declarations = before.get(symbol, {}).get(tfm, [])
                require(len(declarations) == 1 and declarations[0][0] == package,
                        f"Unassigned or ambiguous old symbol {package}/{tfm} {code}: {symbol}")
            check_symbols(data["rules"], before, after, frameworks)
            facts.extend(source_changes(tag, previous | current))
            for a, b, action in ((left | old_assets, right | assets, "-"), (right | assets, left | old_assets, "+")):
                facts.extend((*item, action) for item in a - b)
            audit(data, facts, logs, rows)
        except (ValueError, OSError, subprocess.CalledProcessError) as error:
            failures.append(f"{base}: {error}")
    require(not failures, "\n".join(failures))
    path = DOCS / f"{target}-api-breaks.json"
    if args.generate:
        path.write_bytes(encode(document))
    require(path.read_bytes() == encode(document), f"Stale API breaks: {path}")
    if args.stage:
        shutil.copyfile(path, args.packages / path.name)
    print(f"Verified {path.name} SHA256 {digest(path.read_bytes())}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--packages", type=Path)
    parser.add_argument("--baseline-dir", type=Path)
    parser.add_argument("--evidence", type=Path, default=ROOT / ".artifacts/api-breaks")
    mode = parser.add_mutually_exclusive_group()
    mode.add_argument("--generate", action="store_true")
    mode.add_argument("--stage", action="store_true")
    mode.add_argument("--sources-only", action="store_true", help="Compare the reviewed sources without any package")
    args = parser.parse_args()
    if not args.sources_only:
        if args.packages is None:
            parser.error("--packages is required")
        args.packages = args.packages.resolve()
    args.evidence = args.evidence.resolve()
    args.evidence.mkdir(parents=True, exist_ok=True)
    try:
        run(args)
    except (ValueError, TypeError, KeyError, OSError, subprocess.CalledProcessError) as error:
        parser.exit(1, f"Cannot verify API breaks: {error}\n")
