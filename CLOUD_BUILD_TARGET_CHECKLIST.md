# GLIMP TAG — Unity Build Automation Target Checklist

Last reviewed: 2026-12-23

This document records the current repository settings and the exact Unity Dashboard decisions needed for a remote Android build. It does not claim that a Unity cloud build has run.

## Repository facts checked on 2026-12-23

- `ProjectSettings/ProjectVersion.txt`: Unity Editor `6000.3.28f1`.
- `Packages/manifest.json`: direct dependencies include NGO `2.13.3`, Multiplayer Services `2.4.1`, Transport `2.7.5`, Meta OpenXR `2.7.0`, OpenXR `1.18.0`, XR Hands `1.7.3`, XR Management `4.7.0`, Input System `1.20.1`, and Vivox `16.12.1`.
- These are manifest declarations only. They do not prove package resolution or API compatibility in the Unity Editor.

## Recommended Unity Build Automation target

| Field | Value |
|---|---|
| Unity version | 6000.3.28f1 |
| Target platform | Android / Meta Quest |
| Android architecture | ARM64 |
| Scripting backend | IL2CPP |
| Output | APK for direct sideload testing |
| Android SDK | 37 (available for Unity 6000.3.26 and later 6000.3 releases) |
| Build trigger | Manual first build; enable auto-build only after a successful baseline |
| Build source | GitHub repository, branch `main` |

Unity's current SDK table says SDK 37 is available for Unity 6000.3.26 or later. It also warns that availability does not guarantee compatibility, so the first cloud log remains authoritative. If the Dashboard does not offer SDK 37 for the selected editor/build image, use the highest SDK version offered by that target and check the resulting log rather than changing project settings blindly.

## Unity Dashboard handoff

1. Open Unity Dashboard and select the organization/project associated with this Unity project.
2. Open Development → Build Automation → Configurations.
3. Connect the Git repository and select branch `main`. Unity Build Automation supports GitHub. Public repositories can be connected without adding a private-repository SSH key; private repositories require an authorized token or SSH access.
4. Create an Android target with the values in the table above.
5. Confirm the output is APK, not AAB, for the first sideload test.
6. Start one manual build and retain the complete log and artifact result.
7. Do not enable automatic builds until the first baseline build succeeds.

Account authorization, organization selection, repository permissions, and any billing/usage approval must be completed by an account owner in the Dashboard. They cannot be inferred or performed by a repository commit.

## Chromebook and headset installation notes

A Chromebook does not need Unity installed if Unity Build Automation performs the build. Download the APK through Chrome after a successful build.

SideQuest describes a browser installer using Chromium/WebUSB, a USB data cable, a SideQuest account, and Developer Mode. However, ChromeOS compatibility should be tested on the actual Chromebook: SideQuest's own material is inconsistent about Chromebook support, and USB/WebUSB permission or device support can vary. Do not promise installation until the Chromebook detects the headset in the browser. An Android phone or another supported computer is the fallback for sideloading if ChromeOS cannot establish the USB debugging connection.

Meta Developer Mode and USB debugging require the appropriate Meta developer-account/organization setup and headset approval. Do not bypass those requirements.

## Current verified limits

- The repository manifest and Unity editor version were read from GitHub on 2026-12-23.
- Unity Build Automation's published documentation lists Unity 6000.3 LTS as supported and documents GitHub source-control setup.
- No Unity package resolution, Editor compilation, Android export, APK signing, or headset installation was executed in this review.
- Existing GitHub static checks are not a substitute for Unity compilation.

## Next engineering gate

The next decisive evidence is a Unity Build Automation build log. Fix package-resolution errors first, then compile errors, then generated-scene/prefab issues. Only call the APK ready after the Dashboard reports a successful Android build and the APK artifact is downloadable.
