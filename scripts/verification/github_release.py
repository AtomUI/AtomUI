"""Tag the published commit and create its GitHub Release from the changelogs. Safe to run again."""
import json
import os
import re
import subprocess
import xml.etree.ElementTree as ET
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
CHANGELOGS = ("CHANGELOG.md", "CHANGELOG.zh-CN.md")


def section(text, version):
    """Return the changelog entry of one version without its heading."""
    parts = re.split(r"^## (.+?)[ \t]*$", text.replace("\r\n", "\n"), flags=re.M)
    entries = [body.strip() for heading, body in zip(parts[1::2], parts[2::2]) if heading == version]
    if len(entries) != 1 or not entries[0]:
        raise ValueError(f"Expected one changelog entry for {version}")
    return entries[0]


def release_body(texts, version, repository):
    # Relative links in the changelogs only work inside the repository.
    base = f"https://github.com/{repository}/blob/v{version}/"
    entries = [re.sub(r"\]\((?!https?://|#)", f"]({base}", section(text, version)) for text in texts]
    return "\n\n---\n\n".join(entries) + "\n"


def api(*args, missing_ok=False):
    result = subprocess.run(["gh", "api", *args], stdout=subprocess.PIPE, stderr=subprocess.PIPE, text=True, encoding="utf-8")
    if missing_ok and result.returncode and "HTTP 404" in result.stderr:
        return None
    if result.returncode:
        raise SystemExit(f"gh api {args[0]} failed: {result.stderr.strip()}")
    return json.loads(result.stdout)


def main():
    repository, commit = os.environ["GITHUB_REPOSITORY"], os.environ["SOURCE_COMMIT"]
    version = ET.parse(ROOT / "build/Versions.props").findtext(".//AtomUIVersion")
    tag = f"v{version}"
    body = release_body([(ROOT / name).read_text(encoding="utf-8") for name in CHANGELOGS], version, repository)

    reference = api(f"repos/{repository}/git/ref/tags/{tag}", missing_ok=True)
    if reference is None:
        created = api(f"repos/{repository}/git/tags", "-f", f"tag={tag}", "-f", f"message=AtomUI {version}",
                      "-f", f"object={commit}", "-f", "type=commit")
        api(f"repos/{repository}/git/refs", "-f", f"ref=refs/tags/{tag}", "-f", f"sha={created['sha']}")
    else:
        target = reference["object"]
        if target["type"] == "tag":
            target = api(f"repos/{repository}/git/tags/{target['sha']}")["object"]
        if target["sha"] != commit:
            raise SystemExit(f"{tag} points to {target['sha']}, not to the published commit {commit}. Tags are never moved.")

    if api(f"repos/{repository}/releases/tags/{tag}", missing_ok=True):
        print(f"{tag} already has a GitHub Release.")
        return
    options = ["--prerelease", "--latest=false"] if "-" in version else ["--latest"]
    subprocess.run(["gh", "release", "create", tag, "--repo", repository, "--verify-tag", "--title", f"AtomUI {tag}",
                    "--notes-file", "-", *options], input=body, text=True, encoding="utf-8", check=True)


if __name__ == "__main__":
    main()
