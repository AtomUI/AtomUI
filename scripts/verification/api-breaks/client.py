"""Inspect a trusted, restored consumer project. Reports and evidence live outside its source tree."""
import argparse
import base64
import hashlib
import json
import subprocess
import zipfile
from collections import defaultdict
from pathlib import Path

from contract import destination, digest, encode, path, read, require, trace, unique, validate
from release import TOOL

CHECKS = {"uploadFailed", "uploadSucceeded", "admission"}


def evaluate(project, config, *args):
    output = subprocess.check_output(["dotnet", "msbuild", project, "-nologo", "-nr:false", "-v:q",
                                      f"-p:Configuration={config}", *args], cwd=project.parent)
    return json.loads(output, object_pairs_hook=unique)


def inspect(project, evaluation, framework, expected, rules):
    props, items = evaluation["Properties"], evaluation["Items"]
    assets = Path(props["ProjectAssetsFile"])
    graph = read(assets)
    require(Path(graph["project"]["restore"]["projectPath"]).resolve() == project, "Foreign assets file")
    target = graph["targets"][framework]
    packages, libraries, references = {}, {}, {}
    for key, entry in target.items():
        name, version = key.split("/")
        if not name.startswith("AtomUI.") or name.startswith(("AtomUI.Fonts.", "AtomUI.GalleryKit.")):
            continue
        require(entry["type"] == "package" and version == expected, f"Unexpected dependency: {key}")
        info = graph["libraries"][key]
        root, = [p for folder in graph["packageFolders"] if (p := Path(folder) / info["path"]).is_dir()]
        package = root / f"{name}.{version}.nupkg".lower()
        actual = base64.b64encode(hashlib.sha512(package.read_bytes()).digest()).decode()
        # Signed packages have separate NuGet content and archive hashes.
        metadata = read(root / ".nupkg.metadata")
        require(info["sha512"] == metadata["contentHash"] and
                Path(str(package) + ".sha512").read_text().strip() == actual, f"Package hash mismatch: {key}")
        libraries[name] = (root, package)
        packages[name] = sorted({x.split("/")[1] for x in entry.get("compile", {})
                                 if x.startswith(("ref/", "lib/"))})
    require(packages, f"No AtomUI packages for {framework}")
    for item in items["ReferencePath"]:
        file, name = Path(item["FullPath"]), item.get("NuGetPackageId", "")
        if name in packages:
            root, package = libraries[name]
            member = item["PathInPackage"].replace("\\", "/")
            require(file.resolve() == (root / member).resolve() and member.split("/")[1] in packages[name]
                    and item["NuGetPackageVersion"] == expected, f"Wrong assembly origin: {file}")
            with zipfile.ZipFile(package) as archive:
                require(file.read_bytes() == archive.read(member), f"Modified assembly: {file}")
        references[str(file)] = name if name in packages else ""
    sources = sorted({x["FullPath"] for x in items["Compile"]})
    markup = sorted({x["FullPath"] for group in ("AvaloniaXaml", "AvaloniaResource")
                     for x in items[group] if x["FullPath"].lower().endswith((".axaml", ".xaml"))})
    names = set()
    for rule in rules.values():
        for symbol in rule.get("rename", rule.get("review", {})):
            names.update((symbol, destination(rule, symbol)))
    data = {"symbols": sorted(names - {None}), "defines": props["DefineConstants"],
            "references": references, "sources": sources, "markup": markup}
    output = subprocess.check_output(["dotnet", TOOL, "scan"], input=encode(data)).splitlines()
    rows = [json.loads(line) for line in output]
    pending = [row for row in rows if "reason" in row]
    hits = {}
    for key, rule in rules.items():
        scope = set(rule.get("tfms", []))
        if "package" in rule:
            name = rule["package"]
            if name in packages and (not scope or scope.intersection(packages[name])):
                hits[key] = [{"package": name}]
            continue
        for row in rows:
            if row.get("id") in rule.get("rename", rule.get("review")):
                if not scope or scope.intersection(packages[row["package"]]):
                    hits.setdefault(key, []).append(row)
    inputs = {f: digest(Path(f).read_bytes()) for f in [str(project), *sources, *markup]}
    context = {"assets": digest(assets.read_bytes()), "inputs": inputs, "graph": digest(encode(data)),
               "pending": pending, "hits": hits}
    return context, rows


def edits(context, rules):
    result = {}
    for key, rows in context["hits"].items():
        if "rename" in rules[key]:
            for row in rows:
                point = (row["file"], row["line"], row["column"])
                old = row["id"]
                change = (old, destination(rules[key], old))
                require(result.setdefault(point, change) == change, f"Conflicting changes at {point}")
    return result


def common_edits(contexts, rules):
    plans = [edits(context, rules) for context in contexts.values()]
    require(all(plan == plans[0] for plan in plans[1:]), "Different mappings across frameworks. Review manually.")
    require(all(not ctx["pending"] for ctx in contexts.values()), "Resolve dynamic, style or binding uses first")
    return plans[0]


def apply(project, contexts, rules):
    changes = common_edits(contexts, rules)
    contents = {}
    for (file, line, column), (old, new) in sorted(changes.items(), reverse=True):
        source = Path(file)
        require(source.resolve().is_relative_to(project.parent) and source.resolve() == source
                and not {"obj", "bin"}.intersection(source.relative_to(project.parent).parts),
                f"External or generated source: {source}")
        data = source.read_bytes()
        require(all(digest(data) == ctx["inputs"][file] for ctx in contexts.values()), f"Stale file: {file}")
        lines = contents.setdefault(source, data.decode("utf-8-sig").splitlines(keepends=True))
        text = lines[line - 1]
        offset = len(text.encode("utf-16-le")[:2 * (column - 1)].decode("utf-16-le"))
        name = old.rsplit(".", 1)[1]
        require(text[offset:].startswith(name), f"Invalid token at {file}:{line}:{column}")
        lines[line - 1] = text[:offset] + new.rsplit(".", 1)[1] + text[offset + len(name):]
    for file, lines in contents.items():
        data = file.read_bytes()
        require(all(digest(data) == ctx["inputs"][str(file)] for ctx in contexts.values()), f"Stale file: {file}")
        encoding = "utf-8-sig" if data.startswith(b"\xef\xbb\xbf") else "utf-8"
        file.write_bytes("".join(lines).encode(encoding))
    print(f"Changed {len(changes)} positions in {len(contents)} files")


def verify_locations(ctx, rows, rules):
    actual = {(row["file"], row["line"], row["column"], row["id"]) for row in rows if "id" in row}
    shifts = defaultdict(int)
    for (file, line, column), (old, new) in sorted(edits(ctx, rules).items()):
        expected = column + shifts[file, line]
        require((file, line, expected, new) in actual, f"Missing {new} at {file}:{line}:{expected}")
        require(not any(symbol == old for _, _, _, symbol in actual), f"Old uses remain: {old}")
        shifts[file, line] += len(new) - len(old)


def review_site(row):
    if "file" not in row:
        return "review@" + row["package"]
    return f"review@{row['file']}:{row['line']}:{row['column']}:{row.get('id', row.get('reason'))}"


def obligations(context, rules):
    require(context["hits"].keys() <= rules.keys(), "Unknown migration rule")
    result = {}
    for key, hits in context["hits"].items():
        rule = rules[key]
        require(hits, f"Empty hit list: {key}")
        if "rename" not in rule or "verify" in rule:
            sites = [review_site(row) for row in hits]
            require(len(set(sites)) == len(sites), f"Duplicate hit: {key}")
            result[key] = sorted(sites) + rule.get("verify", [])
    if context["pending"]:
        result["?"] = sorted({review_site(row) for row in context["pending"]})
    return result


def verify_evidence(request, evidence, folder):
    require(evidence.keys() == request.keys() and evidence["snapshot"] == request["snapshot"],
            "Evidence does not match inputs")
    for framework, expected in request.items():
        if framework == "snapshot":
            continue
        answers = evidence[framework]
        require(expected.keys() == answers.keys(), f"Missing or extra rule: {framework}")
        for key, checks in expected.items():
            difference = set(checks) ^ answers[key].keys()
            require(not difference, f"Missing or extra evidence: {framework}/{key} {sorted(difference)}")
            for check, item in answers[key].items():
                require(check.startswith("review@") or check in CHECKS, f"Unknown verification: {check}")
                require(set(item) == {"file", "sha256"}, f"Invalid evidence: {key}/{check}")
                body = (folder / item["file"]).read_bytes()
                name = f"{framework} {key} {check}"
                results = [line for line in body.decode().splitlines()
                           if line in (f"PASS {name}", f"FAIL {name}", f"SKIP {name}")]
                require(digest(body) == item["sha256"] and results == [f"PASS {name}"],
                        f"Unverified: {framework}/{key}/{check}")


def load_snapshot(file, identity, tfms):
    previous = read(file)
    checksum = previous.pop("sha256")
    require(checksum == digest(encode(previous)), "Snapshot was modified or truncated")
    require(identity == previous["identity"] and set(tfms) == previous["contexts"].keys(), "Snapshot mismatch")
    return previous


def run(args):
    docs = [read(file) for file in args.manifest]
    if args.action == "route":
        steps = path(docs, args.base, args.target)
        for start, end, rules in steps:
            print(f"{start} -> {end}: {len(rules)} rules")
        if args.symbol:
            for record in trace(steps, args.symbol):
                print(json.dumps(record))
        return
    require(len(docs) == 1 and args.project and args.state and args.sha256, "One pinned comparison required")
    manifest = digest(args.manifest[0].read_bytes())
    require(manifest == args.sha256.lower(), "Untrusted manifest digest")
    rules = validate(docs[0], args.target)[args.base]
    project = args.project.resolve(strict=True)
    require(not args.state.resolve().is_relative_to(project.parent), "Use a temporary state file")
    frameworks = evaluate(project, args.config, "-getProperty:TargetFrameworks,TargetFramework")["Properties"]
    tfms = (frameworks["TargetFrameworks"] or frameworks["TargetFramework"]).split(";")
    require(all(tfms) and len(set(tfms)) == len(tfms), "Ambiguous framework matrix")
    tool = digest(Path(__file__).read_bytes() + Path(__file__).with_name("contract.py").read_bytes()
                  + TOOL.read_bytes())
    state = {"tool": tool, "manifest": manifest,
             "project": str(project), "configuration": args.config, "base": args.base}
    previous = None
    if args.action != "scan":
        previous = load_snapshot(args.state, state, tfms)
    contexts, request = {}, {}
    for framework in tfms:
        if args.action == "verify":
            subprocess.run(["dotnet", "build", project, "-c", args.config, "-f", framework, "--no-restore",
                            "--disable-build-servers", "-v:q"], cwd=project.parent, check=True)
        evaluation = evaluate(project, args.config, f"-p:TargetFramework={framework}", "-t:ResolveReferences",
                              "-getItem:Compile,ReferencePath,AvaloniaResource,AvaloniaXaml",
                              "-getProperty:DefineConstants,ProjectAssetsFile")
        ctx, rows = inspect(project, evaluation, framework, args.target if args.action == "verify" else args.base, rules)
        contexts[framework] = ctx
        if args.action == "verify":
            before = previous["contexts"][framework]
            verify_locations(before, rows, rules)
            request[framework] = obligations(before, rules)
            if ctx["pending"]:
                pending = {review_site(row) for row in ctx["pending"]}
                request[framework]["?"] = sorted(pending.union(request[framework].get("?", [])))
        else:
            print(f"{framework}: {len(rules)} rules, {len(ctx['hits'])} matched, "
                  f"{len(edits(ctx, rules))} rename locations, {len(ctx['pending'])} unresolved")
    snapshot = {"identity": state, "contexts": contexts}
    if args.action == "scan":
        args.state.write_bytes(encode({**snapshot, "sha256": digest(encode(snapshot))}))
    elif args.action == "apply":
        require(previous == snapshot, "Stale snapshot. Scan again.")
        apply(project, contexts, rules)
    else:
        request["snapshot"] = digest(encode([previous, snapshot]))
        pending = args.state.with_suffix(".required.json")
        pending.write_bytes(encode(request))
        if any(request[tfm] for tfm in tfms):
            require(args.evidence, f"Pending checks: {pending}")
            verify_evidence(request, read(args.evidence), args.evidence.parent)
        for framework, before in previous["contexts"].items():
            hits = before["hits"]
            count = sum(len(values) for values in hits.values())
            print(f"{framework}: {len(hits)} matched rules, {count} verified uses, "
                  f"{len(rules) - len(hits)} rules with no detected uses")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action", choices=["route", "scan", "apply", "verify"])
    parser.add_argument("--manifest", type=Path, required=True, action="append")
    parser.add_argument("--base", required=True)
    parser.add_argument("--target", required=True)
    parser.add_argument("--symbol", help="Trace an old declaration ID in route mode")
    parser.add_argument("--project", type=Path)
    parser.add_argument("--config", default="Release")
    parser.add_argument("--sha256")
    parser.add_argument("--state", type=Path)
    parser.add_argument("--evidence", type=Path)
    try:
        run(parser.parse_args())
    except (ValueError, TypeError, KeyError, OSError, subprocess.CalledProcessError) as error:
        parser.exit(1, f"Cannot verify upgrade: {error}\n")
