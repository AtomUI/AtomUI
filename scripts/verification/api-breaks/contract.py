"""Shared, closed v1 format. No action or verification name is executable."""
import hashlib
import json
import re
from pathlib import Path


def require(test, message):
    if not test:
        raise ValueError(message)


def unique(pairs):
    result = {}
    for key, value in pairs:
        require(key not in result, f"Duplicate key: {key}")
        result[key] = value
    return result


def read(path):
    return json.loads(Path(path).read_bytes(), object_pairs_hook=unique)


def encode(value):
    return (json.dumps(value, ensure_ascii=False, sort_keys=True, indent=2) + "\n").encode()


def digest(data):
    return hashlib.sha256(data).hexdigest()


def version(text):
    # Canonical three-part NuGet release versions, without build metadata or redundant zeroes.
    match = re.fullmatch(r"(\d+)\.(\d+)\.(\d+)(?:-([a-z0-9-]+(?:\.[a-z0-9-]+)*))?", text, re.ASCII)
    require(match, f"Invalid version: {text}")
    core = tuple(int(part) for part in match.groups()[:3])
    labels = match[4].split(".") if match[4] else []
    require(".".join(map(str, core)) == text.split("-")[0] and max(core) <= 2147483647
            and all(not x.isdigit() or str(int(x)) == x for x in labels), f"Noncanonical version: {text}")
    return core, not labels, tuple((0, int(x)) if x.isdigit() else (1, x) for x in labels)


def destination(rule, symbol):
    if "rename" in rule:
        return symbol.rsplit(".", 1)[0] + "." + rule["rename"][symbol]
    return rule["review"][symbol]


def validate(document, target):
    require(set(document) == {"schema", "target", "baselines"} and type(document["schema"]) is int
            and document["schema"] == 1 and document["target"] == target, "Wrong schema or target")
    baselines = document["baselines"]
    require(isinstance(baselines, dict) and baselines, "Missing comparison")
    for start, rules in baselines.items():
        require(version(start) < version(target) and isinstance(rules, dict), f"Invalid edge {start} -> {target}")
        seen = {}
        for key, rule in rules.items():
            require(re.fullmatch(r"[a-z][a-z0-9]*(?:-[a-z0-9]+)*", key) and isinstance(rule, dict),
                    f"Invalid rule: {key}")
            modes = set(rule) - {"tfms", "verify"}
            require(len(modes) == 1 and modes <= {"package", "review", "rename"}, key)
            for field in ("tfms", "verify"):
                if field in rule:
                    items = rule[field]
                    require(isinstance(items, list) and items and all(
                        isinstance(x, str) and re.fullmatch(r"[a-zA-Z0-9][a-zA-Z0-9_.-]*", x) for x in items
                    ) and len(set(items)) == len(items) and "review" not in items, f"{key}.{field}")
            mode = modes.pop()
            entries = rule[mode]
            if mode == "package":
                require(isinstance(entries, str) and re.fullmatch(r"[A-Za-z0-9][A-Za-z0-9_.-]*", entries), key)
                entries = {entries.lower(): None}
            else:
                require(isinstance(entries, dict) and entries, f"Empty {mode}: {key}")
            for symbol, to in entries.items():
                if mode == "rename":
                    require(re.fullmatch(r"[PF]:\S+\.\w+", symbol) and isinstance(to, str)
                            and re.fullmatch(r"[A-Za-z_][A-Za-z0-9_]*", to)
                            and symbol != destination(rule, symbol), f"Invalid rename: {symbol}")
                elif mode == "review":
                    require(re.fullmatch(r"[TPEFM]:\S+", symbol)
                            and (to is None or isinstance(to, str) and re.fullmatch(r"[TPEFM]:\S+", to)), key)
                scope = set(rule.get("tfms", ["*"]))
                prior = seen.setdefault(symbol, set())
                require(not prior or ("*" not in (prior | scope) and not prior & scope), f"Conflict: {symbol}")
                prior.update(scope)
    return baselines


def path(documents, start, target):
    """Prefer a direct comparison. Never guess between two alternative chains."""
    graph = unique((doc["target"], validate(doc, doc["target"])) for doc in documents)
    def routes(end):
        edges = graph.get(end, {})
        if start in edges:
            return [[(start, end, edges[start])]]
        return [prefix + [(base, end, rules)] for base, rules in edges.items()
                if version(start) < version(base) for prefix in routes(base)]
    choices = routes(target)
    require(len(choices) == 1, f"Missing or ambiguous path: {start} -> {target}")
    return choices[0]


def trace(steps, symbol, framework=None):
    """Keep intermediate IDs. Manual decisions and unresolved scopes cannot become automatic again."""
    history = []
    manual = False
    for start, end, rules in steps:
        matches = [(key, rule) for key, rule in rules.items()
                   if symbol in rule.get("rename", rule.get("review", {})) and
                   (not framework or framework in rule.get("tfms", [framework]))]
        if not matches:
            continue
        require(len(matches) == 1, f"Ambiguous migration: {symbol}")
        key, rule = matches[0]
        new = destination(rule, symbol)
        manual = manual or "review" in rule or ("tfms" in rule and not framework) or bool(rule.get("verify"))
        history.append((start, end, key, symbol, new, bool(manual)))
        if new is None:
            break
        symbol = new
    return history


def check_symbols(rules, old, new, packages):
    for key, rule in rules.items():
        scopes = set(rule.get("tfms", []))
        if "package" in rule:
            package = rule["package"]
            require(package in packages, f"Unknown baseline package: {package}")
            require(not scopes or scopes < packages[package], f"Invalid framework subset: {key}")
            continue
        for symbol in rule.get("rename", rule.get("review")):
            assets = old.get(symbol, {})
            require(assets and (not scopes or scopes < assets.keys()), f"Missing old symbol or bad scope: {symbol}")
            to = destination(rule, symbol)
            for tfm in scopes or assets:
                require(len(assets[tfm]) == 1, f"Ambiguous old declaration: {symbol} ({tfm})")
                if to is None:
                    continue
                targets = new.get(to, {}).get(tfm, [])
                require(len(targets) == 1, f"Missing or ambiguous target: {to} ({tfm})")
                if "rename" in rule:
                    package, assembly, signature = assets[tfm][0]
                    member = symbol.rsplit(".", 1)[1]
                    renamed = re.sub(rf"\b{re.escape(member)}\b", rule["rename"][symbol], signature, count=1)
                    require(targets[0] == (package, assembly, renamed) and not new.get(symbol, {}).get(tfm)
                            and not old.get(to, {}).get(tfm), f"Unsafe rename: {symbol} -> {to} ({tfm})")
