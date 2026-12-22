"""Read the release operator's six commit statuses for one immutable NuGet artifact."""
import json
import os
import re
import subprocess
import time

GATES = frozenset(f"G{index}" for index in range(1, 7))


def missing_gates(pages, prefix, actor_id, digest):
    # GitHub returns the most recent status for each context first, including on retries.
    latest = {}
    for page in pages:
        for status in page:
            context = status["context"]
            if context.startswith(prefix):
                latest.setdefault(context[len(prefix):], status)
    if latest.keys() - GATES:
        raise ValueError("Unexpected release gate for this artifact.")
    for gate, status in sorted(latest.items()):
        if str(status["creator"]["id"]) != actor_id or status["description"] != f"sha256:{digest}":
            raise ValueError(f"{gate} does not match the dispatching user or the release manifest.")
        if status["state"] != "success":
            raise ValueError(f"{gate} has state {status['state']}.")
    return sorted(GATES - latest.keys())


def main():
    env = os.environ
    if env["BUILD_RESULT"] != "success" or env["DIAGNOSTICS_RESULT"] != "success":
        raise SystemExit("Incomplete G1-G6 evidence. Check the package build and diagnostics jobs.")
    commit, digest = env["SOURCE_COMMIT"], env["MANIFEST_SHA256"].lower()
    run, artifact, actor = env["GITHUB_RUN_ID"], env["ARTIFACT_ID"], env["GITHUB_ACTOR_ID"]
    if (not re.fullmatch("[0-9a-f]{40}", commit) or not re.fullmatch("[0-9a-f]{64}", digest)
            or not all(value.isdecimal() for value in (run, artifact, actor))):
        raise SystemExit("Missing or invalid release identity.")
    prefix = f"atomui/nuget/{run}/{artifact}/"
    endpoint = f"repos/{env['GITHUB_REPOSITORY']}/commits/{commit}/statuses?per_page=100"
    deadline = time.monotonic() + 45 * 60
    print(f"Checking {prefix}G1 through G6 for {commit} and sha256:{digest}", flush=True)
    while True:
        pages = json.loads(subprocess.check_output(["gh", "api", endpoint, "--paginate", "--slurp"], timeout=60))
        missing = missing_gates(pages, prefix, actor, digest)
        if not missing:
            print("All six release gates have matching receipts.")
            return
        if time.monotonic() >= deadline:
            raise SystemExit(f"Missing release gates: {missing}")
        print(f"Waiting for {missing}", flush=True)
        time.sleep(30)


if __name__ == "__main__":
    main()
