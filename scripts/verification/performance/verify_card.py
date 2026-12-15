#!/usr/bin/env python3
"""Pair the shared and desktop Card implementations with a matching startup image on each side."""
import os
import sys
import tempfile
from pathlib import Path

sys.dont_write_bytecode = True
from paired import run


if __name__ == "__main__":
    # paired copies the resolved host manifest before compiling the historical startup image.
    # A standalone host build would list package-provided Avalonia assemblies twice as file references.
    # Keep the candidate manifest and let paired verify every runtime asset against it.
    with tempfile.TemporaryDirectory(prefix="atomui-card-host-") as directory:
        targets = Path(directory) / "CardBenchmark.targets"
        targets.write_text("""<Project>
  <PropertyGroup Condition="'$(MSBuildProjectName)' == 'AtomUI.Performance' and
                            '$(BuildProjectReferences)' == 'false' and
                            '$([System.IO.Path]::GetFileName($(DirectoryBuildTargetsPath)))' == 'base.targets'">
    <GenerateDependencyFile>false</GenerateDependencyFile>
  </PropertyGroup>
</Project>
""", encoding="utf-8")
        os.environ["CustomAfterMicrosoftCommonTargets"] = str(targets)
        run("card")
