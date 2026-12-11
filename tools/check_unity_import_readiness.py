#!/usr/bin/env python3
"""Audit committed Unity bootstrap inputs separately from Editor-generated outputs.

This check never claims to run Unity. In strict mode it fails only when a
committed input required to start a clean Unity import is absent. Scene,
prefab, package-lock, ProjectSettings.asset, XR settings, and .meta files are
expected to be generated/resolved by the real Unity Editor import/build.
"""
import argparse
import json
from pathlib import Path

COMMITTED_INPUTS = [
    ("unity-version", "ProjectSettings/ProjectVersion.txt", "Pinned Unity Editor version"),
    ("package-manifest", "Packages/manifest.json", "Declared Unity package dependencies"),
    ("project-builder", "Assets/Editor/GlimpTagProjectBuilder.cs", "Unity Editor project bootstrap and PreExport hook"),
    ("network-prefab-builder", "Assets/Editor/GlimpTagNetworkPrefabBuilder.cs", "Editor-generated network player prefab and scene wiring"),
    ("build-validator", "Assets/Editor/GlimpTagBuildValidation.cs", "Pre-build validation callback"),
    ("runtime-bootstrap", "Assets/GLIMP_TAG/Scripts/GlimpTagRuntimeBootstrap.cs", "Runtime forest arena bootstrap"),
]

EDITOR_OUTPUTS = [
    ("project-settings-asset", "ProjectSettings/ProjectSettings.asset", "Unity-generated project settings asset"),
    ("package-lock", "Packages/packages-lock.json", "Package Manager resolved dependency lock"),
    ("generated-scene", "Assets/Scenes/GLIMP_TAG.unity", "Editor-generated forest scene"),
    ("generated-prefab", "Assets/Resources/GLIMP_TAG/NetworkPlayer.prefab", "Editor-generated network player prefab"),
    ("xr-settings", "Assets/XR/Settings/XRGeneralSettingsPerBuildTarget.asset", "Editor-generated Android XR settings"),
]

def inspect(root: Path):
    inputs = []
    outputs = []
    for code, relative, label in COMMITTED_INPUTS:
        present = (root / relative).is_file()
        inputs.append({"code": code, "path": relative, "label": label,
                       "present": present, "status": "present" if present else "missing"})
    for code, relative, label in EDITOR_OUTPUTS:
        present = (root / relative).is_file()
        outputs.append({"code": code, "path": relative, "label": label,
                        "present": present,
                        "status": "present" if present else "expected-from-editor-import"})
    meta_files = list((root / "Assets").rglob("*.meta")) if (root / "Assets").exists() else []
    outputs.append({"code": "asset-metadata", "path": "Assets/**/*.meta",
                    "label": "Unity-generated asset GUID metadata", "present": bool(meta_files),
                    "count": len(meta_files),
                    "status": "present" if meta_files else "expected-from-editor-import"})
    missing_inputs = [item["code"] for item in inputs if not item["present"]]
    return {
        "project": "GLIMP TAG",
        "result": "IMPORT_INPUTS_PRESENT" if not missing_inputs else "IMPORT_INPUTS_INCOMPLETE",
        "committed_inputs": inputs,
        "editor_generated_outputs": outputs,
        "missing_committed_inputs": missing_inputs,
        "scope": "Repository inventory only. Does not launch Unity, resolve packages, compile scripts, generate assets, build an APK, or test a headset.",
        "next_action": "Run Unity 6000.3.28f1 import through Unity Build Automation with PreExport configured; inspect its Editor log and preserve generated outputs." if not missing_inputs else "Restore the missing committed bootstrap input(s) before attempting Unity import."
    }

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parents[1])
    parser.add_argument("--report", type=Path)
    parser.add_argument("--strict", action="store_true",
                        help="Return exit code 2 only when committed Unity bootstrap inputs are missing.")
    args = parser.parse_args()
    result = inspect(args.root.resolve())
    output = json.dumps(result, indent=2) + "\n"
    print(output, end="")
    if args.report:
        args.report.parent.mkdir(parents=True, exist_ok=True)
        args.report.write_text(output, encoding="utf-8")
    if args.strict and result["missing_committed_inputs"]:
        print("STRICT CHECK FAILED: missing committed inputs: " +
              ", ".join(result["missing_committed_inputs"]))
        return 2
    return 0

if __name__ == "__main__":
    raise SystemExit(main())
