#!/usr/bin/env python3
"""Report Unity import prerequisites without pretending to run the Unity Editor.

Exit code is zero for an honest inventory. Missing Unity-generated files are
reported as blockers requiring a real Editor/Build Automation import.
"""
import argparse
import json
from pathlib import Path

CHECKS = [
    ("project-settings", "ProjectSettings/ProjectSettings.asset", "Unity project settings asset"),
    ("package-lock", "Packages/packages-lock.json", "Resolved package lock"),
    ("generated-scene", "Assets/Scenes/GLIMP_TAG.unity", "Generated forest scene"),
    ("generated-prefab", "Assets/Resources/GLIMP_TAG/NetworkPlayer.prefab", "Generated network player prefab"),
]

def inspect(root: Path):
    checks = []
    for code, relative, label in CHECKS:
        present = (root / relative).is_file()
        checks.append({
            "code": code,
            "path": relative,
            "label": label,
            "present": present,
            "status": "present" if present else "not-generated",
        })
    meta_files = list((root / "Assets").rglob("*.meta")) if (root / "Assets").exists() else []
    checks.append({
        "code": "asset-metadata",
        "path": "Assets/**/*.meta",
        "label": "Unity asset GUID metadata",
        "present": bool(meta_files),
        "count": len(meta_files),
        "status": "present" if meta_files else "not-generated",
    })
    blockers = [item["code"] for item in checks if not item["present"]]
    return {
        "project": "GLIMP TAG",
        "result": "READY_FOR_UNITY_IMPORT" if not blockers else "UNITY_IMPORT_REQUIRED",
        "checks": checks,
        "missing": blockers,
        "scope": "Filesystem inventory only. This does not import, resolve, compile, build, or test Unity.",
        "next_action": "Run one Unity 6000.3.28f1 Editor/Build Automation import and preserve generated ProjectSettings, package lock, .meta files, scene, and prefab." if blockers else "Proceed to actual Unity compilation and Android build validation.",
    }

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parents[1])
    parser.add_argument("--report", type=Path)
    parser.add_argument("--strict", action="store_true", help="Return exit code 2 when Unity-generated prerequisites are missing.")
    args = parser.parse_args()
    result = inspect(args.root.resolve())
    output = json.dumps(result, indent=2) + "\n"
    print(output, end="")
    if args.report:
        args.report.parent.mkdir(parents=True, exist_ok=True)
        args.report.write_text(output, encoding="utf-8")
    if args.strict and result["missing"]:
        print("STRICT CHECK FAILED: missing Unity prerequisites: " + ", ".join(result["missing"]))
        return 2
    return 0

if __name__ == "__main__":
    raise SystemExit(main())
