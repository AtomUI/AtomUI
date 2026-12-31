"""Release comparison, closed migration contract and local evidence invariants."""
import json
import sys
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "api-breaks"))
import client
import compare
import contract
import diagnostics
import release


OLD = "P:Example.Editor.Clear"
NEW = "P:Example.Editor.ShowClear"


def document(rules, base="1.0.0", target="2.0.0"):
    return {"schema": 1, "target": target, "baselines": {base: rules}}


class ApiBreaksTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.folder = Path(temp.name)
        self.rename = {"clear": {"rename": {OLD: "ShowClear"}}}

    def test_duplicate_keys_rejected_before_construction(self):
        for raw in ('{"schema":1,"schema":1}', '{"a":{"b":1,"\\u0062":2}}'):
            file = self.folder / "duplicate"
            file.write_text(raw)
            self.assertRaisesRegex(ValueError, "Duplicate", contract.read, file)

    def test_closed_schema(self):
        for rule in ({}, {"rename": {}}, {"rename": {OLD: "Clear"}}, {"rename": {OLD: "Other.Name"}},
                     {"rename": {"E:A.B": "C"}}, {"package": "A", "review": {OLD: None}},
                     {"package": "A", "verify": []}, {"review": {OLD: "NewName"}},
                     {"package": "A", "tfms": ["a", "a"]}, {"package": "A", "command": "unused"}):
            with self.subTest(rule=rule):
                self.assertRaises(ValueError, contract.validate, document({"id": rule}), "2.0.0")
        self.assertRaises(ValueError, contract.validate, document({}), "2.0.1")
        self.assertRaises(ValueError, contract.validate, dict(document({}), schema=True), "2.0.0")
        self.assertRaises(ValueError, contract.validate, dict(document({}), baselines={}), "2.0.0")
        self.assertRaises(ValueError, contract.validate, document(
            dict(self.rename, conflict={"review": {OLD: None}})), "2.0.0")

    def test_verified_empty_is_not_a_gap(self):
        self.assertEqual(contract.path([document({})], "1.0.0", "2.0.0")[0][2], {})
        self.assertRaises(ValueError, contract.path, [document({})], "0.9.0", "2.0.0")
        self.assertRaises(ValueError, contract.path, [document({}, "2.0.0")], "2.0.0", "2.0.0")
        for version in ("01.0.0", "1.0.0-preview.01", "1.0.0-x..a", "1.0.0+build"):
            self.assertRaises(ValueError, contract.version, version)

    def test_path_preserves_manual_decisions_and_prefers_direct_comparison(self):
        first = document({"upload": {"review": {"E:Upload.InputBatchCompleted": "E:Upload.BatchCompleted"}}})
        second = document({"admit": {"review": {"E:Upload.BatchCompleted": "E:Upload.AdmissionCompleted"}}},
                          "2.0.0", "3.0.0-preview.1")
        route = contract.path([first, second], "1.0.0", "3.0.0-preview.1")
        results = contract.trace(route, "E:Upload.InputBatchCompleted")
        self.assertEqual([row[2] for row in results], ["upload", "admit"])
        self.assertTrue(all(row[-1] for row in results))
        second["baselines"]["1.0.0"] = {}
        self.assertEqual(len(contract.path([first, second], "1.0.0", "3.0.0-preview.1")), 1)

    def test_renames_require_the_same_owner_kind_and_signature_for_every_asset(self):
        def symbol(name):
            return {t: [("Package", "Assembly", f"public bool {name}")] for t in ["net8.0", "net10.0"]}
        before, after = {OLD: symbol("Clear")}, {NEW: symbol("ShowClear")}
        contract.check_symbols(self.rename, before, after, {})
        after[NEW]["net10.0"] = [("Package", "Assembly", "public bool? ShowClear")]
        self.assertRaises(ValueError, contract.check_symbols, self.rename, before, after, {})
        self.rename["clear"]["tfms"] = ["net8.0"]
        contract.check_symbols(self.rename, before, after, {})
        before[OLD]["net8.0"] *= 2
        self.assertRaises(ValueError, contract.check_symbols, self.rename, before, after, {})
        self.rename["clear"]["tfms"] = ["net8.0", "net10.0"]
        self.assertRaises(ValueError, contract.check_symbols, self.rename, before, after, {})

    def test_compatibility_facts_require_a_real_baseline_and_complete_references(self):
        header = "error : API compatibility errors between 'lib/net8.0/A.dll' (old) and 'lib/net8.0/A.dll' (new)"
        body = "error CP0002: Member 'A.B' exists on [Baseline] lib/net8.0/A.dll only [p.csproj]"
        def parse(log):
            return list(compare.diagnostics(log, "A", "old", "new"))
        rows = parse(header + "\n" + body)
        self.assertEqual(rows[0][-1], "net8.0")
        self.assertIn("[Baseline]", rows[0][2])
        for log in (body, header + "\n" + body.replace("CP0002", "CP0999"),
                    "warning : Could not resolve reference", "error MSB1234: Invalid build"):
            self.assertRaises(ValueError, parse, log)

    def test_failed_comparison_does_not_skip_the_next_package(self):
        files = {x: self.folder / x for x in ("A", "B")}
        for path in files.values():
            path.touch()
        with patch("compare.subprocess.run") as run:
            run.return_value.stdout = "error MSB1234: missing reference"
            rows, failures = compare.compare(files, {"1.0.0": (files, self.folder)}, files)["1.0.0"]
            self.assertEqual(([], len(files)), (rows, len(failures)))
            self.assertEqual(run.call_count, 2)

    def test_diagnostics_bind_the_correct_overload_package_asset_and_side(self):
        old = "M:Example.IEditor.Set(System.String)"
        new = "M:Example.IEditor.Add(System.Int32)"
        owner = "T:Example.IEditor"
        rows = [("A", "CP0002", "Removed 'Set(string)'", "net8.0"),
                ("A", "CP0006", "Added 'Add(int)'", "net8.0")]
        index = diagnostics.Declarations(rows, [])
        index.register(False, "A", "net8.0", old, owner, ["Set(string)"])
        index.register(False, "A", "net8.0", "other", owner, ["Set(int)", "Add(int)"])
        index.register(False, "B", "net8.0", "other", owner, ["Set(string)"])
        index.register(False, "A", "net10.0", "other", owner, ["Set(string)"])
        self.assertRaisesRegex(ValueError, "Missing", list, index.resolve(rows))
        index.register(True, "A", "net8.0", new, owner, ["Add(int)"])
        removed, added = index.resolve(rows)
        self.assertEqual(removed[-2:], (old, None))
        self.assertEqual(added[-2:], (owner, new))
        index.register(False, "A", "net8.0", "ambiguous", owner, ["Set(string)"])
        self.assertRaisesRegex(ValueError, "ambiguous", list, index.resolve(rows))
        self.assertEqual(diagnostics.subject("CP0011", "'Day' on 'Mode' from '0' to '1'"), "Mode.Day")
        self.assertEqual(diagnostics.subject("CP0012", "'base' changed on 'Derived'"), "Derived")

    def test_nullable_display_approval_is_declaration_specific(self):
        rows = [("A", "CP0002", "Changed 'string? Editor.Name'", "net8.0")]
        for approved in ([], ["P:Editor.Other"], ["P:Editor.Name"]):
            index = diagnostics.Declarations(rows, approved)
            index.register(False, "A", "net8.0", "P:Editor.Name", "T:Editor", ["string Editor.Name"])
            if approved == ["P:Editor.Name"]:
                self.assertEqual(list(index.resolve(rows))[0][-2], "P:Editor.Name")
                index.register(False, "A", "net8.0", "unapproved", "T:Other", ["string Editor.Name"])
            self.assertRaises(ValueError, list, index.resolve(rows))

    def test_package_routes_and_type_rules_cannot_absorb_a_missing_member(self):
        rules = {"all": {"package": "A"}, "type": {"review": {"T:Example.Editor": None}}}
        routes = {"A": "all", "A/CP": "all"}
        fact = ("A", "CP", "Removed 'Clear'", "net8.0", "CP0002", OLD, None)
        for scope in (None, ["net10.0"], ["net8.0"]):
            if scope:
                rules["member"] = {"review": {OLD: None}, "tfms": scope}
            result = release.assign(rules, routes, [fact])
            if scope == ["net8.0"]:
                self.assertEqual(list(result), [("member", fact)])
            else:
                self.assertRaisesRegex(ValueError, "Unassigned diagnostic", list, result)
        exclusions = {"generated": {"reason": "unchecked", "symbols": [OLD]}}
        self.assertRaisesRegex(ValueError, "Invalid excluded", list, release.assign({}, {}, [fact], exclusions))

    def test_coverage_checks_exact_rows_before_grouping_or_accepting_a_receipt(self):
        message = "Removed 'Clear'"
        rows = [("A", "CP0002", message, t) for t in ("net8.0", "net10.0")]
        decisions = [("clear", (p, "CP", m, t, c, OLD, None)) for p, c, m, t in rows]
        inventory = diagnostics.coverage(rows, decisions, self.folder)
        self.assertEqual(inventory["count"], 1)
        self.assertEqual(set(json.loads((self.folder / "coverage.jsonl").read_text())[3]), {"net8.0", "net10.0"})
        for broken in (decisions[:1], decisions[:1] * 2, decisions + decisions[:1]):
            self.assertRaises(ValueError, diagnostics.coverage, rows, broken, self.folder)
        review = {"comparison": inventory, "rules": self.rename}
        reduced = [decisions[0][1]]
        self.assertRaisesRegex(ValueError, "Unreviewed diagnostic", release.audit,
                               review, reduced, self.folder, rows[:1])
        self.assertRaisesRegex(ValueError, "Unreviewed diagnostic", release.audit,
                               review, [], self.folder, [])

    def test_receipt_binds_the_rule_and_every_fact_including_retirements(self):
        review = {"rules": {"retired": {"package": "Legacy"}}}
        facts = [("Legacy", "package", "Legacy", "-")]
        self.assertRaisesRegex(ValueError, "Review required", release.audit, review, facts, self.folder)
        review["reviewed"] = contract.read(self.folder / "receipt.json")
        release.audit(review, facts, self.folder)
        self.assertRaises(ValueError, release.audit, review, [], self.folder)
        self.assertRaises(ValueError, release.audit, {"rules": {}}, facts, self.folder)
        review["rules"]["retired"]["verify"] = ["extra"]
        self.assertRaises(ValueError, release.audit, review, facts, self.folder)

    def test_source_digests_follow_each_decision_without_packages(self):
        review = {"rules": {"grid": {"package": "Grid"}}, "routes": {"build": "tooling"}}
        facts = [("Grid", "source", "src/Grid/A.cs", "1"), ("build", "source", "build/X.props", "2")]
        before = release.source_receipt(review, facts)
        after = release.source_receipt(review, [("Grid", "source", "src/Grid/A.cs", "3"), facts[1]])
        self.assertEqual({"grid", "tooling"}, before.keys())
        self.assertEqual({"grid"}, {key for key in before if before[key] != after[key]})
        self.assertRaisesRegex(ValueError, "Core", release.source_receipt, review, [("Core", "source", "src/Core/A.cs", "1")])

    def test_guides_require_bilingual_shortcuts_and_unique_anchors(self):
        docs = self.folder / "docs/releases"
        docs.mkdir(parents=True)
        entry = "## 2.0.0-preview.1\n\n`2026-01-01`\n\n"
        links = ("📖 [Migration Guide](docs/releases/2.0.0-preview.1-api-changes.md) · "
                 "[中文迁移指南](docs/releases/2.0.0-preview.1-api-changes.zh-CN.md)\n\n")
        changes = "- Breaking Changes\n  - [Editor](docs/releases/2.0.0-preview.1-api-changes{lang}.md#clear)\n"
        current = "## 2.0.0\n\n`2026-01-02`\n\n- Fix layout.\n\n"
        for lang in ("", ".zh-CN"):
            log = self.folder / f"CHANGELOG{lang}.md"
            log.write_text(current + entry + links + changes.format(lang=lang), encoding="utf-8")
            (docs / f"2.0.0-preview.1-api-changes{lang}.md").write_text('<a id="clear"></a>')

        with patch.object(release, "ROOT", self.folder), patch.object(release, "DOCS", docs):
            release.check_guides("2.0.0-preview.1", {"clear"})
            # A release without new breaks must still protect the previous preview's links.
            release.check_guides("2.0.0", set())
            log = self.folder / "CHANGELOG.zh-CN.md"
            original = log.read_text(encoding="utf-8")
            for replacement in ("", links + links, "Notes\n\n" + links, links.replace("-preview.1", "")):
                with self.subTest(replacement=replacement):
                    log.write_text(original.replace(links, replacement), encoding="utf-8")
                    self.assertRaisesRegex(ValueError, "CHANGELOG.zh-CN.md", release.check_guides, "2.0.0", set())
            log.write_text(original, encoding="utf-8")
            file = docs / "2.0.0-preview.1-api-changes.zh-CN.md"
            for count in [0, 2]:
                file.write_text('<a id="clear"></a>' * count)
                self.assertRaises(ValueError, release.check_guides, "2.0.0-preview.1", {"clear"})
            file.unlink()
            self.assertRaises(ValueError, release.check_guides, "2.0.0", set())

    def test_shared_edits_need_every_configuration_and_rebinding(self):
        location = {"id": OLD, "file": "Page.axaml", "line": 2, "column": 4}
        ctx = {"pending": [], "hits": {"clear": [location]}}
        other = {"pending": [], "hits": {}}
        self.assertRaises(ValueError, client.common_edits, {"a": ctx, "b": other}, self.rename)
        self.assertEqual(len(client.common_edits({"a": ctx, "b": ctx}, self.rename)), 1)
        self.assertRaises(ValueError, client.verify_locations, ctx, [], self.rename)
        client.verify_locations(ctx, [dict(location, id=NEW)], self.rename)
        ctx["pending"].append("dynamic")
        self.assertRaises(ValueError, client.common_edits, {"a": ctx}, self.rename)

    def test_stale_or_truncated_snapshot_is_not_negative_evidence(self):
        file = self.folder / "state"
        state = {"identity": {}, "contexts": {"net8.0": {"hits": {"old": [1]}}}}
        state["sha256"] = contract.digest(contract.encode(state))
        state["contexts"]["net8.0"]["hits"].clear()
        file.write_text(json.dumps(state))
        self.assertRaises(ValueError, client.load_snapshot, file, {}, ["net8.0"])

    def test_two_renames_on_one_line_must_both_rebind_at_adjusted_columns(self):
        first = {"file": "View.cs", "line": 1, "column": 8, "id": OLD}
        ctx = {"hits": {"clear": [first, dict(first, column=32)]}}
        after = [dict(first, id=NEW), dict(first, id=NEW, column=36)]
        client.verify_locations(ctx, after, self.rename)
        self.assertRaises(ValueError, client.verify_locations, ctx, after[:1], self.rename)
        after[1]["column"] -= 1
        self.assertRaises(ValueError, client.verify_locations, ctx, after, self.rename)

    def test_one_group_requires_separate_evidence_for_each_use(self):
        rules = {"editor": {"review": {OLD: None}}}
        first = {"file": "View.cs", "line": 1, "column": 8, "id": OLD}
        ctx = {"hits": {"editor": [first, dict(first, column=32)]}, "pending": []}
        required = client.obligations(ctx, rules)
        self.assertEqual(len(required["editor"]), 2)
        a, b = map(client.review_site, ctx["hits"]["editor"])
        log = self.folder / "review"
        log.write_text(f"PASS net8.0 editor {a}\nPASS net8.0 editor {b}\n")
        pointer = {"file": log.name, "sha256": contract.digest(log.read_bytes())}
        request = {"snapshot": "p", "net8.0": required}
        answers = {a: pointer}
        evidence = {"snapshot": "p", "net8.0": {"editor": answers}}
        self.assertRaisesRegex(ValueError, "View.cs:1:32", client.verify_evidence, request, evidence, self.folder)
        answers[b] = pointer
        client.verify_evidence(request, evidence, self.folder)
        ctx["hits"]["editor"].append(first)
        self.assertRaisesRegex(ValueError, "Duplicate hit", client.obligations, ctx, rules)

    def test_missing_unknown_or_failed_evidence_cannot_pass(self):
        request = {"snapshot": "pin", "net8.0": {"upload": ["uploadFailed"]}}
        evidence = {"snapshot": "pin", "net8.0": {}}
        def verify():
            client.verify_evidence(request, evidence, self.folder)
        self.assertRaises(ValueError, verify)
        evidence["net8.0"]["upload"] = {}
        self.assertRaises(ValueError, verify)
        log = self.folder / "tests"
        for result in ("FAIL", "SKIP", "PASS"):
            log.write_text(result + " net8.0 upload uploadFailed\n")
            evidence["net8.0"]["upload"]["uploadFailed"] = {
                "file": log.name, "sha256": contract.digest(log.read_bytes())}
            if result == "PASS":
                verify()
            else:
                self.assertRaises(ValueError, verify)
        log.write_text("changed")
        self.assertRaises(ValueError, verify)
        request["net8.0"]["upload"] = ["unknown"]
        evidence["net8.0"]["upload"] = {"unknown": {}}
        self.assertRaisesRegex(ValueError, "Unknown verification", verify)
