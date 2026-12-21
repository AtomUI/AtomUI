"""Bind SDK diagnostics to declarations before applying any migration decision."""
import json
import re
from collections import defaultdict

from contract import digest, encode, require

ADDITIONS = {"CP0005", "CP0006"}


def subject(code, message):
    parts = re.findall("'([^']*)'", message)
    require(parts, f"Unrecognized {code}: {message}")
    if code == "CP0011":
        # ApiCompat emits just the enum name and field name for changed constants.
        require(len(parts) == 4, message)
        return parts[1] + "." + parts[0]
    if code == "CP0012":
        return parts[-1]
    return parts[0]


class Declarations:
    def __init__(self, rows, nullable):
        self.exact = {}
        self.alternate = {}
        self.nullable = set(nullable)
        self.used = set()
        for package, code, message, tfm in rows:
            key = (code in ADDITIONS, package, tfm, subject(code, message))
            self.exact[key] = set()
            if self.nullable and not key[0]:
                self.alternate[package, tfm, key[3].replace("?", "")] = set()

    def register(self, target, package, tfm, symbol, owner, displays):
        for name in displays:
            key = (target, package, tfm, name)
            if key in self.exact:
                self.exact[key].add((symbol, owner))
            if not target and self.alternate:
                candidates = self.alternate.get((package, tfm, name.replace("?", "")))
                if candidates is not None:
                    candidates.add((symbol, owner))

    def resolve(self, rows):
        for package, code, message, tfm in rows:
            name = subject(code, message)
            added = code in ADDITIONS
            matches = self.exact[added, package, tfm, name]
            if not matches and not added and self.nullable:
                # Only individually reviewed display differences may omit '?' annotations.
                matches = self.alternate[package, tfm, name.replace("?", "")]
                require(all(symbol in self.nullable for symbol, _ in matches),
                        f"Unreviewed nullable display: {package}/{tfm} {name}")
                self.used.update(symbol for symbol, _ in matches)
            require(len(matches) == 1, f"Missing or ambiguous declaration: {package}/{tfm} {code} {name}")
            (symbol, owner), = matches
            # An added abstract/interface member affects implementers of the old contract.
            if added:
                require(owner and owner.startswith("T:"), f"No contract for {symbol}")
            yield (package, "CP", message, tfm, code, owner if added else symbol, symbol if added else None)
        require(self.used == self.nullable, f"Unused display approvals: {self.nullable - self.used}")


def coverage(rows, decisions, folder):
    """Keep each TFM until the raw inventory and assignment have both been checked."""
    seen = set()
    grouped = defaultdict(dict)
    for rule, (package, _, message, tfm, code, symbol, added) in decisions:
        identity = package, code, message, tfm
        require(identity not in seen, f"Duplicate diagnostic: {identity}")
        seen.add(identity)
        grouped[package, code, message][tfm] = [rule, symbol, added]
    require(len(seen) == len(rows) and seen == set(rows), "Diagnostic inventory and decisions differ")
    with (folder / "coverage.jsonl").open("wb") as output:
        for (package, code, message), targets in sorted(grouped.items()):
            output.write((json.dumps([package, code, message, targets], sort_keys=True) + "\n").encode())
    return {"count": len(grouped), "sha256": digest(encode(sorted(seen)))}
