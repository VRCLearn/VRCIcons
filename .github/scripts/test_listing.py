"""Verify that VRCIcons can be installed from its own repository."""
import json
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch

import build_listing as listing
import build_package as package


class ListingTests(unittest.TestCase):
    def test_standalone(self):
        source = json.loads((listing.ROOT / ".github/vpm/source.json").read_bytes())
        with tempfile.TemporaryDirectory() as folder:
            result = package.build(Path(folder))
            manifest = json.loads(Path(result["manifest"]).read_bytes())
            content = Path(result["archive"]).read_bytes()
        asset = {"url": manifest["url"], "version": result["version"], "digest": "sha256:" + result["sha256"]}
        with patch.object(listing, "release_assets", return_value=[asset]), patch.object(
            listing, "fetch_bytes", return_value=content
        ):
            index = listing.make_listing(source)
        self.assertEqual(list(index["packages"]), [package.PACKAGE_ID])
        self.assertEqual(source["githubRepos"], [package.REPOSITORY])
        published = index["packages"][package.PACKAGE_ID]["versions"][result["version"]]
        self.assertEqual(published["zipSHA256"], result["sha256"])
        self.assertEqual(published["vpmDependencies"], {})


if __name__ == "__main__":
    unittest.main()
