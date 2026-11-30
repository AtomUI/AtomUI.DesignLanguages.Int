"""Validate the Int release packages and check their publication on NuGet.org."""

import argparse
import hashlib
import io
import json
from pathlib import Path
import re
import time
from urllib.error import HTTPError
from urllib.request import urlopen
from xml.etree import ElementTree
from zipfile import ZipFile

REPOSITORY = "https://github.com/AtomUI/AtomUI.DesignLanguages.Int"
CONTENT_FEED = "https://api.nuget.org/v3-flatcontainer"
FRAMEWORKS = {"net8.0", "net10.0", "net11.0"}
DEPENDENCIES = {
    "AtomUI.DesignLanguages.Int": {"AtomUI.Core"},
    "AtomUI.Icons.Int": {"AtomUI.Core"},
    "AtomUI.Fonts.Inter": {"AtomUI.Core"},
    "AtomUI.Fonts.JetBrainsMono": {"AtomUI.Core"},
    "AtomUI.Controls.Themes.Int": {"AtomUI.Controls", "AtomUI.DesignLanguages.Int"},
    "AtomUI.Desktop.Controls.Themes.Int": {"AtomUI.Desktop.Controls", "AtomUI.Controls.Themes.Int"},
    "AtomUI.Desktop.Controls.ColorPicker.Themes.Int": {
        "AtomUI.Desktop.Controls.ColorPicker", "AtomUI.Desktop.Controls.Themes.Int",
    },
    "AtomUI.Desktop.Controls.DataGrid.Themes.Int": {
        "AtomUI.Desktop.Controls.DataGrid", "AtomUI.Desktop.Controls.Themes.Int",
    },
}


def require(condition, message):
    if not condition:
        raise ValueError(message)


def fingerprint(content):
    return hashlib.sha256(content).hexdigest()


def verify_package(path, package, version, commit):
    with ZipFile(path) as archive:
        names = set(archive.namelist())
        required = {"README.md", "LICENSE", "THIRD-PARTY-NOTICES.md", "logo.png"}
        if package.startswith(("AtomUI.Fonts.", "AtomUI.Icons.")):
            required.add("PACKAGE-LICENSE.txt")
        if package.startswith("AtomUI.Fonts."):
            required.update({"FONT-LICENSE.txt", "font-manifest.json"})
        require(required <= names, f"{package}: missing files {sorted(required - names)}")

        library = {f"lib/{framework}/{package}.dll" for framework in FRAMEWORKS}
        require({name for name in names if name.endswith(".dll")} == library,
                f"{package}: unexpected assembly layout")
        metadata = ElementTree.fromstring(archive.read(f"{package}.nuspec")).find("{*}metadata")
        require(metadata.findtext("{*}id") == package and metadata.findtext("{*}version") == version,
                f"{package}: unexpected package identity")
        require(metadata.findtext("{*}readme") == "README.md", f"{package}: README metadata is missing")
        repository = metadata.find("{*}repository")
        require(repository is not None and repository.get("commit") == commit
                and repository.get("url") == REPOSITORY, f"{package}: unexpected repository metadata")

        groups = metadata.findall("{*}dependencies/{*}group")
        require(len(groups) == len(FRAMEWORKS) and {group.get("targetFramework") for group in groups} == FRAMEWORKS,
                f"{package}: unexpected target frameworks")
        expected = {(name, f"[{version}]") for name in DEPENDENCIES[package]}
        for group in groups:
            dependencies = group.findall("{*}dependency")
            actual = {(entry.get("id"), entry.get("version")) for entry in dependencies}
            require(len(dependencies) == len(expected) and actual == expected,
                    f"{package}: unexpected dependencies for {group.get('targetFramework')}: {actual}")


def package_contents(content):
    with ZipFile(io.BytesIO(content)) as archive:
        return {
            name: fingerprint(archive.read(name))
            for name in archive.namelist()
            if name != ".signature.p7s"
        }


def unpublished_packages(paths, version):
    missing = []
    for package, path in paths.items():
        name = package.lower()
        address = f"{CONTENT_FEED}/{name}/{version}/{name}.{version}.nupkg"
        try:
            with urlopen(address, timeout=20) as response:
                published = package_contents(response.read())
        except HTTPError as error:
            if error.code != 404:
                raise
            missing.append(path)
            continue
        require(published == package_contents(path.read_bytes()),
                f"{package} {version} already exists with different contents")
    return missing


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("mode", choices=("verify", "pending", "published"))
    parser.add_argument("directory", type=Path)
    parser.add_argument("commit")
    args = parser.parse_args()
    versions = ElementTree.parse(Path(__file__).resolve().parents[1] / "build/Version.props")
    version = versions.findtext("PropertyGroup/IntVersion")
    require(re.fullmatch(r"\d+\.\d+\.\d+", version or ""), "A stable Int version is required")
    require(version == versions.findtext("PropertyGroup/AtomUIVersion"), "Int and AtomUI versions must match")
    require(re.fullmatch(r"[0-9a-f]{40}", args.commit), "The full source commit SHA is required")

    paths = {package: args.directory / f"{package}.{version}.nupkg" for package in DEPENDENCIES}
    require(set(args.directory.glob("*.nupkg")) == set(paths.values()), "Unexpected package set")
    hashes = {}
    for package, path in paths.items():
        verify_package(path, package, version, args.commit)
        hashes[path.name] = fingerprint(path.read_bytes())
    manifest = {"version": version, "commit": args.commit, "sha256": hashes}
    manifest_path = args.directory / "manifest.json"

    if args.mode == "verify":
        manifest_path.write_text(json.dumps(manifest, indent=2) + "\n", encoding="utf-8")
        print(f"Verified {len(paths)} packages for {version} from {args.commit}")
        return

    require(json.loads(manifest_path.read_text(encoding="utf-8")) == manifest, "Package manifest mismatch")
    if args.mode == "pending":
        for path in unpublished_packages(paths, version):
            print(path)
        return

    pending = paths
    for attempt in range(20):
        missing = set(unpublished_packages(pending, version))
        pending = {package: path for package, path in pending.items() if path in missing}
        if not pending:
            print(f"Verified all {len(paths)} published packages for {version} on NuGet.org")
            return
        if attempt < 19:
            time.sleep(15)
    raise ValueError("Packages not yet available on NuGet.org: " + ", ".join(pending))


if __name__ == "__main__":
    main()
