import json
from pathlib import Path
import unittest


ROOT = Path(__file__).resolve().parents[2]
PACKAGE = ROOT / "Packages/com.vrclearn.vrcicons"


class PackageTests(unittest.TestCase):
    def test_package_identity(self):
        manifest = json.loads((PACKAGE / "package.json").read_bytes())
        self.assertEqual(manifest["name"], "com.vrclearn.vrcicons")
        self.assertEqual(manifest["license"], "(MIT OR Apache-2.0) AND CC0-1.0")
        self.assertNotIn("zipSHA256", manifest)
        # Let the builder link to the license section at the release tag.
        self.assertNotIn("licensesUrl", manifest)
        self.assertIn("## License", (ROOT / "README.md").read_text(encoding="utf-8").splitlines())
        self.assertTrue(manifest["author"]["email"])
        self.assertEqual(manifest["vpmDependencies"], {"com.vrclearn.editoricons": ">=1.0.0"})
        self.assertNotIn("com.vrclearn.editoricons", manifest["dependencies"])
        listing = json.loads((ROOT / "source.json").read_bytes())
        self.assertIn({
            "url": "https://vrclearn.github.io/EditorIcons/index.json",
            "packages": ["com.vrclearn.editoricons"],
        }, listing["vpmRepos"])
        self.assertEqual(json.loads((ROOT / "source.json").read_bytes())["githubRepos"][0]["packages"], ["com.vrclearn.vrcicons"])

    def test_standalone_editor_assembly(self):
        definition, = PACKAGE.rglob("*.asmdef")
        assembly = json.loads(definition.read_bytes())
        self.assertEqual(assembly["name"], "VRCLearn.VRCIcons.Editor")
        self.assertEqual(assembly["includePlatforms"], ["Editor"])
        self.assertFalse(assembly.get("references"))
        self.assertTrue((PACKAGE / "Icons/LICENSE.txt").is_file())
