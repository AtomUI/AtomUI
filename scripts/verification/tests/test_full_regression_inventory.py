"""Keep the release regression entry point aligned with real test projects."""

import os
import subprocess
import tempfile
import unittest
import xml.etree.ElementTree as ET
from pathlib import Path


class FullRegressionInventoryTests(unittest.TestCase):
    def test_project_inventory_follows_integration_mode(self):
        root = Path(__file__).resolve().parents[3]
        projects = {
            project.parent.name for project in (root / "tests").glob("*/*.csproj")
            if ET.parse(project).findtext(".//IsTestProject", "").strip().lower() != "false"
        }
        # The Gallery is verified and released separately from the library packages.
        unit_projects = {name for name in projects if name.endswith(".Tests")} - {"AtomUIGallery.Tests"}
        integration_projects = {name for name in projects if name.endswith("IntegrationTests")}
        with tempfile.TemporaryDirectory() as directory:
            bin_dir = Path(directory)
            (bin_dir / "dotnet").write_text(
                '#!/bin/sh\ncase " $* " in\n'
                '  *" --list-tests "*) printf "    SampleTest\\n" ;;\n'
                '  *) printf "  Passed SampleTest\\n" ;;\n'
                'esac\n'
            )
            (bin_dir / "sleep").write_text("#!/bin/sh\nexit 0\n")
            (bin_dir / "dotnet").chmod(0o755)
            (bin_dir / "sleep").chmod(0o755)
            environment = os.environ.copy()
            environment["PATH"] = f"{bin_dir}:{environment['PATH']}"
            for args, expected in (([], unit_projects), (["--with-integration"], unit_projects | integration_projects)):
                with self.subTest(args=args):
                    result = subprocess.run(
                        [str(root / "scripts/run-full-regression.sh"), *args],
                        cwd=root,
                        env=environment,
                        capture_output=True,
                        text=True,
                        errors="replace",
                        timeout=30,
                    )
                    self.assertEqual(0, result.returncode, result.stdout + result.stderr)
                    actual = {
                        line.split()[1].rstrip(":")
                        for line in result.stdout.splitlines()
                        if line.startswith("[SUMMARY] ") and line.endswith(" tests")
                    }
                    self.assertEqual(expected, actual)


if __name__ == "__main__":
    unittest.main()
