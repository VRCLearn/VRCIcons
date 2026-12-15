"""Offline release checks against the actual editor package."""
import json
from pathlib import Path
import tempfile
import unittest

import build_package as package
import prepare_release


class DistributionTests(unittest.TestCase):
    def setUp(self):
        temporary = tempfile.TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.root = Path(temporary.name)
        self.version = json.loads((package.ROOT / "package.json").read_bytes())["version"]

    def test_release(self):
        result = prepare_release.prepare(self.root, self.version, package.REPOSITORY, "ab" * 20)
        manifest = json.loads(Path(result["manifest"]).read_bytes())
        self.assertEqual(manifest["dependencies"], {})
        self.assertEqual(manifest["vpmDependencies"], {})
        self.assertEqual(manifest["sourceRevision"], "ab" * 20)
        zipped = package.validate_zip(Path(result["archive"]), manifest)
        assets = package.validate_unitypackage(Path(result["unitypackage"]), manifest)
        for name in ("Icons/LICENSE.txt", "THIRD-PARTY-NOTICES.md", "Editor/Icons.cs"):
            self.assertEqual(zipped[name], assets[package.UNITY_ROOT + "/" + name]["asset"])
        self.assertIn("Documentation~/Catalog.md", zipped)
        self.assertTrue(any(path.startswith(manifest["samples"][0]["path"] + "/") for path in zipped))
        self.assertFalse(any(path.startswith(("Tests~/", ".github/", "Output~/")) for path in zipped))
        self.assertIn(b"archtemp.tar", Path(result["unitypackage"]).read_bytes()[:32])

    def test_reject_wrong_tag(self):
        with self.assertRaisesRegex(ValueError, "Release tag"):
            prepare_release.prepare(self.root, "v" + self.version, package.REPOSITORY, "ab" * 20)

    def test_reproducible(self):
        first, second = (package.build(self.root / name) for name in ("a", "b"))
        for key in ("sha256", "unitypackageSha256"):
            self.assertEqual(first[key], second[key])
