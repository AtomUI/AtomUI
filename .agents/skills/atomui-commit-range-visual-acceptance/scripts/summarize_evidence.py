#!/usr/bin/env python3
"""Validate coverage records and summarize the results of a commit-range acceptance run."""

import argparse
from collections import Counter, defaultdict
import json
from pathlib import Path


PLATFORMS = {"linux", "macos", "windows"}
METHODS = {"visual", "behavior", "build", "package", "static", "platform"}
STATUSES = {"pass", "failed", "blocked", "uncertain", "not-run", "not-applicable", "out-of-scope"}
PENDING = {"blocked", "uncertain", "not-run"}


def nonempty(record, key, context):
    value = record.get(key)
    if not isinstance(value, str) or not value.strip():
        raise ValueError(f"{context} requires a nonempty {key}.")
    return value


def records(document, key):
    value = document.get(key)
    if not isinstance(value, list) or any(not isinstance(item, dict) for item in value):
        raise ValueError(f"{key} must be a list of objects.")
    result = {}
    for item in value:
        identifier = nonempty(item, "id", key)
        if identifier in result:
            raise ValueError(f"Duplicate ID in {key}: {identifier}.")
        result[identifier] = item
    return result


def unique_strings(value, context):
    if not isinstance(value, list) or not value or any(not isinstance(item, str) or not item.strip() for item in value):
        raise ValueError(f"{context} must be a nonempty list of names.")
    unique = set(value)
    if len(unique) != len(value):
        raise ValueError(f"{context} contains duplicate names.")
    return unique


def select(record, key, choices, context):
    value = nonempty(record, key, context)
    if value not in choices:
        raise ValueError(f"Invalid {key} for {context}: {value}.")
    return value


def summarize(inventory, assessment):
    if not isinstance(inventory, dict) or not isinstance(assessment, dict):
        raise ValueError("The inventory and assessment must be JSON objects.")
    commits = {key: nonempty(inventory, key, "inventory") for key in ("base", "target")}
    if any(assessment.get(key) != value for key, value in commits.items()):
        raise ValueError("Assessment commits must match the inventory commits in the same order.")

    platforms = unique_strings(assessment.get("platforms"), "platforms")
    unknown_platforms = platforms - PLATFORMS
    if unknown_platforms:
        raise ValueError(f"Unknown platforms: {', '.join(sorted(unknown_platforms))}.")
    changes = records(inventory, "changes")
    cases = records(assessment, "cases")
    issues = records(assessment, "issues")
    for issue_id, issue in issues.items():
        nonempty(issue, "title", issue_id)
        select(issue, "classification", {"regression", "preexisting", "unknown"}, issue_id)
        cause_status = select(issue, "cause_status", {"confirmed", "pending"}, issue_id)
        required = ("owner", "root_cause", "fix", "retest") if cause_status == "confirmed" else ("investigation",)
        for key in required:
            nonempty(issue, key, issue_id)

    coverage = {platform: set() for platform in platforms}
    issue_cases = defaultdict(list)
    issue_platforms = defaultdict(set)
    case_counts = Counter()
    platform_counts = {platform: Counter() for platform in platforms}
    pending_cases = []
    for case_id, case in cases.items():
        platform = select(case, "platform", platforms | {"shared"}, case_id)
        method = select(case, "method", METHODS, case_id)
        if platform == "shared" and method != "static":
            raise ValueError(f"{case_id}: shared evidence must use the static method.")
        status = select(case, "status", STATUSES, case_id)
        nonempty(case, "details", case_id)
        changed = unique_strings(case.get("changes"), f"changes for {case_id}")
        if unknown_changes := changed - changes.keys():
            raise ValueError(f"Unknown changes in {case_id}: {', '.join(sorted(unknown_changes))}.")
        if status in {"pass", "failed"}:
            nonempty(case, "evidence", case_id)
        if status == "failed":
            issue = nonempty(case, "issue", case_id)
            if issue not in issues:
                raise ValueError(f"Unknown issue for {case_id}: {issue}.")
            issue_cases[issue].append(case_id)
        elif "issue" in case:
            raise ValueError(f"{case_id}: an issue link requires a confirmed failed case.")
        if status in PENDING:
            pending_cases.append(case_id)

        case_counts[status] += 1
        applicable_platforms = platforms if platform == "shared" else {platform}
        for applicable in applicable_platforms:
            coverage[applicable].update(changed)
            platform_counts[applicable][status] += 1
        if status == "failed":
            issue_platforms[case["issue"]].update(applicable_platforms)

    if unlinked := issues.keys() - issue_cases.keys():
        raise ValueError(f"Issues require at least one failed case: {', '.join(sorted(unlinked))}.")

    missing = {p: sorted(changes.keys() - coverage[p]) for p in sorted(platforms)}
    if issues:
        result = "failed"
    elif not changes:
        result = "no_changes"
    elif pending_cases or any(missing.values()) or not case_counts["pass"]:
        result = "incomplete"
    elif case_counts["out-of-scope"]:
        result = "passed_in_scope"
    else:
        result = "passed"

    return {
        **commits,
        "result": result,
        "change_count": len(changes),
        "issue_count": len(issues),
        "platforms": sorted(platforms),
        "case_counts": dict(case_counts),
        "platform_cases": {p: dict(platform_counts[p]) for p in sorted(platforms)},
        "missing_changes_by_platform": missing,
        "pending_cases": pending_cases,
        "issues": [
            {**issue, "failed_cases": issue_cases[issue_id], "platforms": sorted(issue_platforms[issue_id])}
            for issue_id, issue in issues.items()
        ],
    }


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("inventory", type=Path)
    parser.add_argument("assessment", type=Path)
    args = parser.parse_args()
    try:
        inventory = json.loads(args.inventory.read_text(encoding="utf-8"))
        assessment = json.loads(args.assessment.read_text(encoding="utf-8"))
        summary = summarize(inventory, assessment)
    except (OSError, ValueError) as error:
        parser.exit(2, f"summarize_evidence: {error}\n")
    print(json.dumps(summary, indent=2))
    return {"failed": 1, "incomplete": 2}.get(summary["result"], 0)


if __name__ == "__main__":
    raise SystemExit(main())
