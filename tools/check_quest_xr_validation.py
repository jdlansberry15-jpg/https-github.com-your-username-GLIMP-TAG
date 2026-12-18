#!/usr/bin/env python3
"""Check the committed Android OpenXR validation contract for Quest builds.

This is source inspection only; it does not resolve Unity packages or run XR.
"""
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[1]
VALIDATOR = ROOT / "Assets/Editor/GlimpTagBuildValidation.cs"

REQUIRED = {
    "android-openxr-settings": 'perTarget.ManagerSettingsForBuildTarget(BuildTargetGroup.Android)',
    "openxr-loader": 'loader is OpenXRLoader',
    "single-pass-instanced-rendering": 'settings.renderMode != OpenXRSettings.RenderMode.SinglePassInstanced',
    "single-pass-failure-message": 'OpenXR stereo rendering must use Single Pass Instanced for the Quest build.',
    "meta-quest-support": 'featureName == "MetaQuestFeature"',
    "touch-controller-profile": 'featureName == "OculusTouchControllerProfile"',
    "quest-touch-plus-profile": 'featureName == "MetaQuestTouchPlusControllerProfile"',
    "missing-meta-feature-fails": 'errors.Add("Meta Quest Support OpenXR feature is not enabled for Android.")',
    "missing-controller-profile-fails": 'errors.Add("No supported Quest Touch controller interaction profile is enabled for Android.")',
    "hand-tracking-fallback-warning": 'warnings.Add("OpenXR hand tracking features were not detected as enabled. Controller input remains the fallback.")',
}

def main() -> int:
    if not VALIDATOR.is_file():
        print("ERROR: missing " + str(VALIDATOR.relative_to(ROOT)))
        return 2

    source = VALIDATOR.read_text(encoding="utf-8")
    missing = [name for name, token in REQUIRED.items() if token not in source]
    print("GLIMP TAG Quest OpenXR validation contract")
    for name in REQUIRED:
        print(("FAIL " if name in missing else "PASS ") + name)
    if missing:
        print("ERROR: missing validation requirements:", ", ".join(missing))
        return 2
    print("PASS: Quest OpenXR source checks are present.")
    print("LIMIT: source inspection only; Unity compilation, package resolution, and headset XR startup remain untested.")
    return 0

if __name__ == "__main__":
    raise SystemExit(main())
