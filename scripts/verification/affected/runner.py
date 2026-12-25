"""Serialized build/test execution, short-lived raw evidence, exact-input receipts."""
import hashlib
import json
import os
import platform
import signal
import subprocess
import sys
import tempfile
import time
import xml.etree.ElementTree as ET
from datetime import datetime, timezone
from pathlib import Path

from .evidence import companion_hashes, fingerprint, output_fingerprint, output_manifest, read_trx, write_json
from .gallery_performance import validate_gallery
from .performance import measurement_matches, validate_measurement


class RunLock:
    """OS-owned lock automatically releases on crash; never guess stale PIDs."""
    def __init__(self, directory):
        self.path = Path(directory) / "run.lock"
        self.stream = None

    def __enter__(self):
        self.path.parent.mkdir(parents=True, exist_ok=True)
        self.stream = self.path.open("a+b")
        try:
            if os.name == "nt":
                import msvcrt
                if self.path.stat().st_size == 0:
                    self.stream.write(b"0")
                    self.stream.flush()
                self.stream.seek(0)
                msvcrt.locking(self.stream.fileno(), msvcrt.LK_NBLCK, 1)
            else:
                import fcntl
                fcntl.flock(self.stream, fcntl.LOCK_EX | fcntl.LOCK_NB)
        except OSError:
            self.stream.close()
            raise RuntimeError("Another verification is using shared build outputs: " + str(self.path))
        return self

    def __exit__(self, *args):
        if os.name == "nt":
            import msvcrt
            self.stream.seek(0)
            msvcrt.locking(self.stream.fileno(), msvcrt.LK_UNLCK, 1)
        self.stream.close()


def execute(command, cwd, log, timeout, announce, env=None):
    """No shell; keep output on disk temporarily, surface progress and failure tail."""
    announce("Running: " + subprocess.list2cmdline([str(c) for c in command]))
    start = time.monotonic()
    with Path(log).open("w+") as stream:
        process = subprocess.Popen(command, cwd=cwd, stdout=stream, stderr=subprocess.STDOUT,
                                   start_new_session=os.name != "nt", env=env)
        try:
            while True:
                try:
                    code = process.wait(timeout=min(30, max(0.1, timeout - (time.monotonic() - start))))
                    break
                except subprocess.TimeoutExpired:
                    elapsed = time.monotonic() - start
                    if elapsed >= timeout:
                        raise TimeoutError("Command exceeded " + str(timeout) + " seconds")
                    announce("Still running (" + str(round(elapsed)) + "s): " + str(command[0]))
        except BaseException:
            if process.poll() is None:
                if os.name == "nt":
                    subprocess.run(["taskkill", "/PID", str(process.pid), "/T", "/F"], stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
                else:
                    os.killpg(process.pid, signal.SIGTERM)
                try:
                    process.wait(timeout=5)
                except subprocess.TimeoutExpired:
                    if os.name != "nt":
                        os.killpg(process.pid, signal.SIGKILL)
                    else:
                        process.kill()
                    process.wait()
            raise
        if code:
            stream.seek(0, 2)
            size = stream.tell()
            stream.seek(max(0, size - 16000))
            raise RuntimeError("Command exited " + str(code) + ":\n" + stream.read())
    return round(time.monotonic() - start, 3)


def write_solution(path, repo, projects):
    solution = ET.Element("Solution")
    for project in sorted(set(projects)):
        ET.SubElement(solution, "Project", Path=str(repo.root / project))
    ET.ElementTree(solution).write(path, encoding="utf-8", xml_declaration=True)


def write_settings(path, classes, excluded_methods=()):
    root = ET.Element("RunSettings")
    config = ET.SubElement(root, "RunConfiguration")
    # Settings avoid OS command-line limits when several hundred classes are selected.
    selection = "|".join("FullyQualifiedName~" + name + "." for name in classes)
    if excluded_methods:
        selection = "(" + selection + ")&" + "&".join("FullyQualifiedName!=" + name for name in excluded_methods)
    ET.SubElement(config, "TestCaseFilter").text = selection
    ET.SubElement(config, "MaxCpuCount").text = "1"
    ET.ElementTree(root).write(path, encoding="utf-8", xml_declaration=True)


def specialist_environment(check):
    env = dict(os.environ)
    if check.get("measurement"):
        # A shell can exec the last command or fork it at a different nesting level.
        # Remove invocation metadata from both the fingerprint and the measured process.
        for key in ("CODEX_TOOL_CALL_ID", "SHLVL", "ATOMUI_MEASUREMENT_REPORT", "ATOMUI_MEASUREMENT_CONFIGURATION"):
            env.pop(key, None)
    return env


def specialist_context(repo, check, source=None):
    return fingerprint({"source": source or repo.snapshot(), "environment": specialist_environment(check),
                        "python": sys.version, "platform": platform.platform()})


def validate_companion(root, profile, data):
    projects = profile.get("companionProducts")
    if not projects:
        return
    directory = root / ".artifacts/bin" / profile["configuration"] / profile["framework"]
    actual = companion_hashes(directory, projects[-1]["project"])
    if actual != data["companionArtifacts"]:
        raise ValueError("Companion measurement artifacts changed")
    expected = {item["project"] + ".dll" for item in projects}
    baseline = data["baselineCompanion"]
    if not isinstance(baseline, dict) or set(baseline) != expected or not expected.issubset(actual):
        raise ValueError("Missing companion host or startup image")
    for digest in baseline.values():
        if not isinstance(digest, str) or len(digest) != 64 or len(bytes.fromhex(digest)) != 32:
            raise ValueError("Invalid historical companion identity")


def specialist_key(check):
    """Keep evidence for explicitly supported build configurations independent."""
    profile = check.get("measurement", {})
    if profile.get("configurations"):
        return check["id"] + ":" + profile["configuration"]
    return check["id"]


def run_specialist_check(repo, check, command, output, timeout=3600, announce=None):
    """Record actual specialist commands; the command must implement the stated check.

    This records auditable execution evidence, not a manual 'acknowledged' flag.
    A multi-step obligation requires a verifier script that checks every step.
    """
    if not command:
        raise ValueError("A specialist check requires an executable verification command")
    if not check.get("verifier") or command != check["verifier"]:
        raise ValueError("Specialist completion requires the exact complete verifier registered in test-policy.json; unregistered or partial commands cannot discharge " + check["id"])
    output = Path(output)
    announce = announce or (lambda message: None)
    with RunLock(output):
        source = repo.snapshot()
        context = specialist_context(repo, check, source)
        result = {"check": check, "context": context, "command": command, "status": "failed", "time_utc": datetime.now(timezone.utc).isoformat()}
        path = output / "specialist.json"
        try:
            evidence = json.loads(path.read_text())
        except (OSError, ValueError):
            evidence = {}
        if check.get("measurement"):
            # An interrupted replacement must not leave the previous measurement marked as current.
            evidence.pop(specialist_key(check), None)
            write_json(path, evidence)
            result["source_fingerprint"] = source
        with tempfile.TemporaryDirectory(prefix="atomui-specialist-") as temporary:
            log = Path(temporary) / "check.log"
            measured = Path(temporary) / "measurement.json"
            env = dict(specialist_environment(check), ATOMUI_MEASUREMENT_REPORT=str(measured)) if check.get("measurement") else None
            if check.get("measurement", {}).get("configurations"):
                env["ATOMUI_MEASUREMENT_CONFIGURATION"] = check["measurement"]["configuration"]
            try:
                result["seconds"] = execute(command, repo.root, log, timeout, announce, env)
                if specialist_context(repo, check) != context:
                    raise ValueError("Inputs changed during specialist verification")
                if check.get("measurement"):
                    data = json.loads(measured.read_text())
                    validate_measurement(check["measurement"], data)
                    validate_gallery(repo, check["measurement"], data)
                    validate_companion(repo.root, check["measurement"], data)
                    result["measurement"] = data
                    result["measurement_sha256"] = fingerprint(data)
                result["log_sha256"] = hashlib.sha256(log.read_bytes()).hexdigest()
                result["status"] = "passed"
            except (OSError, ValueError, KeyError, TypeError, RuntimeError, TimeoutError, subprocess.SubprocessError) as error:
                result["error"] = str(error)
                if measured.is_file():
                    try:
                        result["measurement"] = json.loads(measured.read_text())
                    except (OSError, ValueError):
                        pass
        evidence[specialist_key(check)] = result
        write_json(path, evidence)
        return result


def matching_specialist_checks(repo, plan, output, configuration, info):
    if not plan["obligations"]:
        return []
    try:
        evidence = json.loads((output / "specialist.json").read_text())
    except (OSError, ValueError):
        return []
    source = repo.snapshot()
    results = []
    for check in plan["obligations"]:
        receipt = evidence.get(specialist_key(check), {})
        if not check.get("verifier") or receipt.get("command") != check["verifier"]:
            continue
        if receipt.get("status") != "passed" or receipt.get("check") != check or receipt.get("context") != specialist_context(repo, check, source):
            continue
        # A profile names its own framework: hosts of the Desktop Gallery run on its framework, not the test framework.
        if check.get("measurement") and not measurement_matches(repo.root, check["measurement"], receipt, configuration,
                                                                 check["measurement"]["framework"], info):
            continue
        if check.get("measurement"):
            try:
                validate_gallery(repo, check["measurement"], receipt["measurement"])
                validate_companion(repo.root, check["measurement"], receipt["measurement"])
            except (OSError, ValueError, KeyError, TypeError):
                continue
        results.append(receipt)
    return results


def run_verification(repo, plan, output, dotnet=None, reuse=True, configuration="Debug", framework="net10.0", timeout=1800, announce=None, tests_only=False, preparation_seconds=0):
    announce = announce or (lambda message: None)
    dotnet = dotnet or ["dotnet"]
    output = Path(output)
    started = time.monotonic()
    report = {"version": 1, "status": "blocked", "time_utc": datetime.now(timezone.utc).isoformat(), "plan": plan, "test_results": [], "timings": {"preparation": round(preparation_seconds, 3)}, "errors": [], "reused": False}
    current_outputs = lambda: output_fingerprint(repo.root, configuration, framework, output_manifest(repo, plan["builds"], configuration)) if plan["builds"] else {"files": 0, "sha256": "no-dotnet-build"}
    with RunLock(output):
        try:
            if plan["gaps"]:
                report["errors"] = plan["gaps"]
                return report
            if not plan["changes"] and not plan.get("requested_tests") and plan["scope"] != "full":
                report["status"] = "no-changes"
                return report
            snapshot = repo.snapshot()
            if snapshot != plan.get("source_fingerprint", snapshot):
                raise ValueError("Plan is stale: repository inputs changed after impact discovery")
            info = subprocess.check_output(dotnet + ["--info"], cwd=repo.root, stderr=subprocess.STDOUT, text=True, timeout=30) if plan["builds"] else "No .NET checks"
            # Values are hashed, never persisted: environment can contain credentials.
            environment = fingerprint(dict(os.environ))
            identity = {"source": snapshot, "toolchain": info, "python": sys.version, "platform": platform.platform(), "environment": environment, "configuration": configuration, "framework": framework, "plan": plan}
            key = fingerprint(identity)
            receipt_path = output / "receipt.json"
            report["input_fingerprint"] = key
            def match_obligations():
                report["specialist_results"] = matching_specialist_checks(repo, plan, output, configuration, info)
                satisfied = {r["check"]["id"] for r in report["specialist_results"]}
                report["remaining_obligations"] = [o for o in plan["obligations"] if o["id"] not in satisfied]

            match_obligations()

            def completion(reused=False):
                # The build may have replaced measured binaries after the initial receipt check.
                if not reused and any(o.get("measurement") for o in plan["obligations"]):
                    match_obligations()
                if tests_only:
                    return "tests-passed"
                if report["remaining_obligations"]:
                    return "pending"
                if plan["scope"] == "iterate":
                    return "iteration-passed"
                return "reused" if reused else "passed"

            if reuse and receipt_path.is_file():
                try:
                    receipt = json.loads(receipt_path.read_text())
                except (ValueError, OSError):
                    receipt = {}
                if receipt.get("input_fingerprint") == key and receipt.get("outputs") == current_outputs():
                    if repo.snapshot() != snapshot:
                        raise ValueError("Repository inputs changed during receipt validation")
                    report.update(status=completion(True), reused=True, test_results=receipt["test_results"], receipt_time_utc=receipt["time_utc"])
                    return report
            with tempfile.TemporaryDirectory(prefix="atomui-verification-") as temporary:
                temporary = Path(temporary)
                report["temporary_directory"] = str(temporary)
                if plan["tooling"]:
                    command = [sys.executable, "-B", "-m", "unittest", "discover", "-s", str(repo.root / "scripts/verification/tests"), "-v"]
                    report["timings"]["tooling"] = execute(command, repo.root, temporary / "tooling.log", timeout, announce)
                if plan["builds"]:
                    solution = temporary / "Affected.slnx"
                    write_solution(solution, repo, plan["builds"])
                    command = dotnet + ["build", str(solution), "--configuration", configuration, "--nologo", "--verbosity", "minimal", "-m:1", "-nr:false"]
                    report["timings"]["build_and_restore"] = execute(command, repo.root, temporary / "build.log", timeout, announce)
                built_outputs = current_outputs()
                for index, job in enumerate(plan["tests"]):
                    directory = temporary / ("results-" + str(index))
                    settings = temporary / ("tests-" + str(index) + ".runsettings")
                    write_settings(settings, job["classes"], job.get("excluded_methods", ()))
                    command = dotnet + ["test", str(repo.root / job["project"]), "--configuration", configuration, "--framework", framework, "--no-build", "--no-restore", "--nologo", "--settings", str(settings), "--logger", "trx", "--results-directory", str(directory), "-m:1", "-nr:false"]
                    duration = execute(command, repo.root, temporary / ("tests-" + str(index) + ".log"), timeout, announce)
                    evidence = read_trx(directory, job["classes"])
                    evidence.update(project=job["project"], seconds=duration)
                    report["test_results"].append(evidence)
                    announce(str(evidence["passed"]) + " tests passed: " + job["project"] + " (" + str(duration) + "s)")
                if repo.snapshot() != snapshot:
                    raise ValueError("Repository inputs changed during verification; results cannot certify the current snapshot")
                outputs = current_outputs()
                if outputs != built_outputs:
                    raise ValueError("Build outputs changed during test execution; untested replacement bytes cannot receive a passing receipt")
                if plan["builds"] and not outputs["files"]:
                    raise ValueError("No build outputs found; cannot certify or cache this build configuration")
                report["status"] = completion()
                # A receipt stores completed test evidence, never waives specialist obligations.
                receipt = {"version": 1, "status": "tests-passed", "input_fingerprint": key, "outputs": outputs, "time_utc": report["time_utc"], "test_results": report["test_results"]}
                write_json(receipt_path, receipt)
        except (OSError, ValueError, RuntimeError, TimeoutError, subprocess.SubprocessError, ET.ParseError) as error:
            report["status"] = "failed"
            report["errors"].append(str(error))
        finally:
            report["timings"]["total"] = round(preparation_seconds + time.monotonic() - started, 3)
            write_json(output / "latest.json", report)
            # Bounded compact history supports latency tracking without accumulating raw logs.
            history_path = output / "history.json"
            try:
                history = json.loads(history_path.read_text()) if history_path.exists() else []
            except (OSError, ValueError):
                history = []
            history.append({"time_utc": report["time_utc"], "status": report["status"], "scope": plan["scope"], "test_projects": len(plan["tests"]), "selected_classes": sum(len(j["classes"]) for j in plan["tests"]), "passed": sum(j["passed"] for j in report["test_results"]), "timings": report["timings"]})
            write_json(history_path, history[-100:])
    return report
