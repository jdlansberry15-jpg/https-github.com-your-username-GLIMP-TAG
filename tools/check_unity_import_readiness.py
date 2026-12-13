#!/usr/bin/env python3
"""Audit committed Unity bootstrap inputs and the cloud pre-export contract.

This check never claims to run Unity. In strict mode it fails only when a
committed input or required source-level pre-export contract is absent.
Editor-generated assets remain pending until a real Unity import/build.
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

# These checks verify the committed source contract only; Unity must still compile and execute it.
PREEXPORT_CONTRACT = [
    ("builder-class", "public sealed class GlimpTagProjectBuilder : IPreprocessBuildWithReport", "Expected Unity build hook class"),
    ("pre-export-entry-point", "public static void PreExport()", "Public static Unity Build Automation hook"),
    ("build-target-guard", "EditorApplication.isCompiling || EditorApplication.isUpdating", "Rejects execution while Unity is compiling/updating"),
    ("project-preparation", "PrepareProject();", "Runs project generation before export"),
    ("asset-persistence", "AssetDatabase.SaveAssets();", "Saves generated assets before export"),
    ("scene-builder", "GlimpTagNetworkPrefabBuilder.EnsureNetworkPlayerPrefabAndScene(ScenePath);", "Generates network player prefab and scene wiring"),
    ("apk-output", "EditorUserBuildSettings.buildAppBundle = false;", "Selects APK rather than Android App Bundle"),
    ("arm64-target", "PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;", "Targets 64-bit Android devices"),
    ("il2cpp-backend", "ScriptingImplementation.IL2CPP", "Selects IL2CPP scripting backend"),
]

def inspect(root: Path):
    inputs = []
    outputs = []
    for code, relative, label in COMMITTED_INPUTS:
        path = root / relative
        present = path.is_file()
        inputs.append({"code": code, "path": relative, "label": label,
                       "present": present, "status": "present" if present else "missing"})

    builder_path = root / "Assets/Editor/GlimpTagProjectBuilder.cs"
    builder_text = builder_path.read_text(encoding="utf-8") if builder_path.is_file() else ""
    contract = []
    for code, needle, label in PREEXPORT_CONTRACT:
        present = needle in builder_text
        contract.append({"code": code, "label": label, "present": present,
                         "status": "present" if present else "missing"})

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
    missing_contract = [item["code"] for item in contract if not item["present"]]
    return {
        "project": "GLIMP TAG",
        "result": "IMPORT_INPUTS_PRESENT" if not missing_inputs and not missing_contract else "IMPORT_INPUTS_INCOMPLETE",
        "committed_inputs": inputs,
        "preexport_source_contract": contract,
        "editor_generated_outputs": outputs,
        "missing_committed_inputs": missing_inputs,
        "missing_preexport_contract": missing_contract,
        "scope": "Repository/source inspection only. Does not launch Unity, resolve packages, compile C#, generate assets, build an APK, or test a headset.",
        "next_action": "Run Unity 6000.3.28f1 import/build through Unity Build Automation with PreExport configured; inspect the Editor log and preserve generated outputs." if not missing_inputs and not missing_contract else "Restore missing committed inputs or the required PreExport source contract before attempting cloud import."
    }

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parents[1])
    parser.add_argument("--report", type=Path)
    parser.add_argument("--strict", action="store_true",
                        help="Return exit code 2 when committed inputs or required PreExport source checks are missing.")
    args = parser.parse_args()
    result = inspect(args.root.resolve())
    output = json.dumps(result, indent=2) + "\n"
    print(output, end="")
    if args.report:
        args.report.parent.mkdir(parents=True, exist_ok=True)
        args.report.write_text(output, encoding="utf-8")
    if args.strict and (result["missing_committed_inputs"] or result["missing_preexport_contract"]):
        print("STRICT CHECK FAILED: missing inputs/contract: " +
              ", ".join(result["missing_committed_inputs"] + result["missing_preexport_contract"]))
        return 2
    return 0

if __name__ == "__main__":
    raise SystemExit(main())
