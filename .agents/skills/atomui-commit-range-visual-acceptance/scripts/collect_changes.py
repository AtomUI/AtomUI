#!/usr/bin/env python3
"""Inventory the direct tree difference between two AtomUI commits."""

import argparse
import json
import os
from pathlib import Path
import subprocess


def git(repo, *arguments, attributes=None):
    result = subprocess.run(
        ["git", "--no-replace-objects", "-C", str(repo), *arguments],
        env={**os.environ, "GIT_ATTR_SOURCE": attributes} if attributes is not None else None,
        stdout=subprocess.PIPE,
        stderr=subprocess.PIPE,
        check=False,
    )
    if result.returncode != 0:
        raise ValueError(result.stderr.decode("utf-8", errors="replace").strip() or "Git command failed.")
    return result.stdout


def resolve_commit(repo, ref):
    return git(repo, "rev-parse", "--verify", "--end-of-options", f"{ref}^{{commit}}").decode("ascii").strip()


def nul_records(output):
    if not output:
        return []
    if not output.endswith(b"\0"):
        raise ValueError("Git diff output has an incomplete record.")
    return output[:-1].split(b"\0")


def name_status(output):
    fields = nul_records(output)
    index = 0
    while index < len(fields):
        status = fields[index].decode("ascii")
        path_count = 2 if status.startswith(("R", "C")) else 1
        paths = tuple(fields[index + 1:index + 1 + path_count])
        if not status or len(paths) != path_count or not all(paths):
            raise ValueError("Invalid Git name-status record.")
        yield status, paths
        index += 1 + path_count


def numstat(output):
    fields = nul_records(output)
    index = 0
    stats = {}
    while index < len(fields):
        added, deleted, path = fields[index].split(b"\t", 2)
        index += 1
        # With -z, Git writes the old and new path separately for moves and copies.
        if path:
            paths = (path,)
        else:
            paths = tuple(fields[index:index + 2])
            if len(paths) != 2 or not all(paths):
                raise ValueError("Incomplete Git numstat rename or copy record.")
            index += 2
        if paths in stats:
            raise ValueError("Duplicate path record in Git numstat output.")

        binary = (added, deleted) == (b"-", b"-")
        stats[paths] = {
            "binary": binary,
            "added_lines": None if binary else int(added),
            "deleted_lines": None if binary else int(deleted),
        }
    return stats


def collect(repo, base_ref, target_ref):
    base = resolve_commit(repo, base_ref)
    target = resolve_commit(repo, target_ref)
    flags = (
        "-z", "--no-color", "--no-relative", "--no-ext-diff", "--no-textconv",
        "--ignore-submodules=none", "--find-renames=50%",
    )
    changes = name_status(git(repo, "diff", "--name-status", *flags, base, target, "--", attributes=target))
    stats = numstat(git(repo, "diff", "--numstat", *flags, base, target, "--", attributes=target))
    inventory = []
    for number, (status, paths) in enumerate(changes, start=1):
        if paths not in stats:
            raise ValueError("Git name-status and numstat disagree; the inventory is incomplete.")
        inventory.append({
            "id": f"change-{number}",
            "status": status,
            # JSON escaping preserves non-UTF-8 Git paths and embedded control characters.
            "paths": [path.decode("utf-8", errors="surrogateescape") for path in paths],
            **stats.pop(paths),
        })
    if stats:
        raise ValueError("Unmatched numstat records; the inventory is incomplete.")
    return {"base": base, "target": target, "changes": inventory}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("base", help="Baseline Git commit or tag")
    parser.add_argument("target", help="Target Git commit or tag")
    parser.add_argument("--repo", type=Path, default=Path.cwd(), help="Git working directory")
    parser.add_argument("--output", type=Path, help="Write JSON here instead of stdout")
    args = parser.parse_args()

    try:
        result = json.dumps(collect(args.repo, args.base, args.target), indent=2)
        if args.output is None:
            print(result)
        else:
            args.output.write_text(result + "\n", encoding="utf-8")
    except (OSError, ValueError) as error:
        parser.exit(2, f"collect_changes: {error}\n")


if __name__ == "__main__":
    main()
