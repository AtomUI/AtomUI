#!/usr/bin/env python3
"""List AXAML sizing patterns to review. This read-only audit cannot prove layout correctness."""

import argparse
import re
import xml.etree.ElementTree as ET
from pathlib import Path

PROJECTS = (
    "AtomUI.Controls.Shared", "AtomUI.Controls", "AtomUI.Desktop.Controls",
    "AtomUI.Desktop.Controls.DataGrid", "AtomUI.Desktop.Controls.ColorPicker",
    "AtomUI.Desktop.Controls.Extras",
)
SIZE_PROPERTIES = {"Height", "MinHeight", "Width", "MinWidth", "Padding", "Margin", "FontSize", "LineHeight"}


def tag(node):
    return node.tag.rsplit("}", 1)[-1]


def setters(node):
    return [child for child in node if tag(child) == "Setter"]


def inspect(theme):
    styles = list(theme.iterfind(".//{*}Style"))
    selectors = [style.get("Selector", "") for style in styles]
    for style, selector in zip(styles, selectors):
        if "[SizeType=Custom]" in selector and "[SizeType=Middle]" in selector:
            yield "SIZE001", "Custom and Middle share a selector", selector
        if selector.startswith("^[SizeType=Custom]") and "/template/" not in selector:
            for setter in setters(style):
                if setter.get("Property") in SIZE_PROPERTIES and setter.get("Value", "").startswith("{atom:"):
                    yield "SIZE002", "Custom forces a size token", setter.get("Property")

    if any("[SizeType=" in selector for selector in selectors):
        for setter in setters(theme):
            value = setter.get("Value", "")
            if setter.get("Property") == "MinHeight" and re.search(r"TokenResource ControlHeight\}", value):
                yield "SIZE003", "unconditional minimum height", value

    for node in theme.iter():
        kind = tag(node)
        if kind.endswith("DecoratedBox") and node.get("SizeType") == "{TemplateBinding SizeType}":
            if "Padding" not in node.attrib:
                yield "SIZE004", "frame does not forward padding", kind
            if "CustomControlHeight" in node.attrib and "MaxHeight" not in node.attrib:
                yield "SIZE005", "frame forwards height without its upper bound", kind
        if kind == "EmbeddedTextBox" and node.get("Padding") == "{TemplateBinding Padding}":
            yield "SIZE006", "check if host and editor both consume padding", kind
        if kind in {"AutoCompleteLineEditBox", "AutoCompleteSearchEditBox", "AutoCompleteTextAreaBox", "MentionTextArea"}:
            if node.get("FontSize") != "{TemplateBinding FontSize}" or "Padding" not in node.attrib:
                yield "SIZE007", "check editing host typography and padding", kind


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--src", type=Path, default=Path(__file__).resolve().parents[2] / "src")
    src = parser.parse_args().src
    files = themes = findings = 0
    for project in PROJECTS:
        folder = src / project
        if not folder.is_dir():
            parser.error(f"Missing project directory {folder}")
        for path in sorted(folder.rglob("*.axaml")):
            if {"bin", "obj"}.intersection(path.relative_to(folder).parts):
                continue
            files += 1
            root = ET.parse(path).getroot()
            for theme in root.iter("{https://github.com/avaloniaui}ControlTheme"):
                themes += 1
                for rule, message, value in inspect(theme):
                    findings += 1
                    target = theme.get("TargetType", "")
                    print(f"{path.relative_to(src)} [{target}] {rule} {message} ({value})")
    print(f"Scanned {files} AXAML files, {themes} themes, {findings} review candidates.")


if __name__ == "__main__":
    main()
