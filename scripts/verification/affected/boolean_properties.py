"""Enforce the AtomUI Is prefix on new control properties, including staged source."""
import re
import subprocess
from pathlib import Path

from comments import scan_csharp, is_generated


ROOTS = ("src/AtomUI.Controls/", "src/AtomUI.Controls.Shared/", "src/AtomUI.Desktop.Controls/",
         "src/AtomUI.Desktop.Controls.ColorPicker/", "src/AtomUI.Desktop.Controls.DataGrid/",
         "src/AtomUI.Desktop.Controls.Extras/", "src/AtomUI.Core/Controls/", "src/AtomUI.Toolkits.GalleryBase/Controls/")
BOOL = r"(?:bool|(?:(?:global::)?System\.)?Boolean)"
VALUE = rf"(?:{BOOL}\s*\??|(?:(?:global::)?System\.)?Nullable\s*<\s*{BOOL}\s*>)"
DECLARATION = re.compile(
    r"\b(?:class|interface|struct|record(?:\s+(?:class|struct))?)\s+@?(?P<owner>\w+)|"
    r"(?P<brace>[{};])|"
    rf"\b{VALUE}\s+@?(?P<property>\w+)\s*(?=\{{|=>)|"
    rf"\b(?:(?:StyledProperty|AttachedProperty)\s*<|DirectProperty\s*<[^;{{}}]+?,)"
    rf"\s*{VALUE}\s*>\s+@?(?P<field>\w+Property)\b"
)


def violations(text):
    # Preserve line positions while excluding comments and literal text, including raw strings.
    source = "\n".join(scan_csharp(text)[1])
    stack = []
    owner = None
    start = 0
    for match in DECLARATION.finditer(source):
        if match["owner"]:
            owner = match["owner"]
        elif match["brace"]:
            if match["brace"] == "{":
                stack.append(owner)
            elif match["brace"] == "}" and stack:
                stack.pop()
            start, owner = match.end(), None
        elif stack and stack[-1]:
            name = match["property"] or match["field"]
            if name.startswith("Is") or re.search(r"\boverride\b", source[start:match.start()]):
                continue
            yield ".".join(part for part in [*stack, name] if part), source.count("\n", 0, match.start()) + 1


def changes(path, before, after):
    previous = {name for name, _ in violations(before)}
    return [f"BOOL001 {path}:{line}: {name} must start with Is"
            for name, line in violations(after) if name not in previous]


def audit_boolean_names(root, paths=None, base="HEAD"):
    """Read only the index for a staged audit. Module checks compare the requested files against their base."""
    root = Path(root)

    def git(*args):
        return subprocess.run(["git", *args], cwd=root, stdout=subprocess.PIPE, stderr=subprocess.DEVNULL)

    staged = paths is None
    if staged:
        listing = git("diff", "--cached", "--no-renames", "--diff-filter=AM", "--name-only", "-z")
        listing.check_returncode()
        paths = listing.stdout.decode().split("\0")
    errors = []
    for path in sorted(set(paths)):
        if not path.startswith(ROOTS) or not path.endswith(".cs"):
            continue
        if staged:
            content = git("show", ":" + path)
            content.check_returncode()
            current = content.stdout.decode("utf-8-sig")
        elif (root / path).is_file():
            current = (root / path).read_text(encoding="utf-8-sig")
        else:
            continue
        if is_generated(current, path) or not re.search(r"\b(bool|Boolean)\b", current):
            continue
        old = git("show", base + ":" + path).stdout.decode("utf-8-sig")
        if current != old:
            errors.extend(changes(path, old, current))
    return errors
