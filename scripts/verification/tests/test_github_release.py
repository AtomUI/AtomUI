"""Release notes must contain exactly the published version and working links."""
import sys
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
import github_release as release

LOG = "# Log\n\n## 1.2.0\n\n`2026-01-01`\n\n- A [guide](docs/a.md#x) and [site](https://example.invalid)\n\n## 1.2.0-preview.1\n\n- B\n"


class GitHubReleaseTests(unittest.TestCase):
    def test_entry_is_exact_and_links_are_absolute(self):
        body = release.release_body([LOG, LOG.replace("\n", "\r\n")], "1.2.0", "O/R")
        self.assertEqual(2, body.count("- A [guide](https://github.com/O/R/blob/v1.2.0/docs/a.md#x)"))
        self.assertIn("[site](https://example.invalid)", body)
        self.assertNotIn("- B", body)

    def test_missing_or_repeated_version_is_rejected(self):
        for text, version in ((LOG, "1.2"), (LOG + LOG, "1.2.0"), ("## 1.2.0\n\n## 1.1.0\n\n- C\n", "1.2.0")):
            self.assertRaises(ValueError, release.section, text, version)


if __name__ == "__main__":
    unittest.main()
