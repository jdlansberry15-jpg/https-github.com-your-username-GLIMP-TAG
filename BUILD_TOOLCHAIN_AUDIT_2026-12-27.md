# GLIMP TAG — Unity 6000.3.28f1 Android toolchain audit

Checked: 2027-01-01

This is a source/configuration audit for the Chromebook-first Quest cloud-build target. It is not a Unity compilation or device test.

## Repository facts checked

- `ProjectSettings/ProjectVersion.txt`: Unity `6000.3.28f1`.
- `Packages/manifest.json`: Meta OpenXR `2.7.0`, OpenXR `1.18.0`, XR Plug-in Management `4.7.0`, XR Core Utils `2.6.0`, AR Foundation `6.6.0`, XR Composition Layers `2.4.0`.
- `Assets/Editor/GlimpTagProjectBuilder.cs`: exposes public static `GlimpTagProjectBuilder.PreExport()`, sets Android ARM64 + IL2CPP + APK, and prepares the generated scene/player prefab/OpenXR configuration.
- `Assets/Editor/GlimpTagBuildValidation.cs`: validates generated scene, network player prefab, NetworkManager wiring, Android output settings, and OpenXR setup in the Unity Editor.

## Android toolchain values for Unity Build Automation

For Unity Editor `6000.3.28f1`, Unity's current documentation gives:

| Layer | Value |
|---|---|
| Unity Editor | `6000.3.28f1` |
| Unity Android Build Tools | `36.0.0` |
| Unity Android command-line tools | `21.0` |
| Unity Android platform-tools | `37.0.1` |
| Unity Android NDK | `r27c` (`27.2.12479018`) |
| Unity OpenJDK | `17` |
| Build Automation Android SDK selector | `SDK 37` (highest listed for Unity 6000.3.26+) |
| Android output | APK (not AAB) |
| Architecture | ARM64 |
| Scripting backend | IL2CPP |

Important distinction: Build Automation's **Android SDK selector** is a target setting and must be set to the highest available SDK for the chosen Editor version. Unity's bundled Build Tools / command-line tools / platform-tools / NDK / JDK are separate toolchain components. **Correction (2027-01-01):** the earlier values `16` and `36.0.0` were taken from the Unity 6000.3.0f1–6000.3.25f1 row. The project's exact release `6000.3.28f1` falls in the `6000.3.28f1+` row, which specifies command-line tools `21.0` and platform-tools `37.0.1`. Keep Android Build Tools at `36.0.0`; SDK 37 is the separate Build Automation SDK selector.

Unity notes that SDK availability does not guarantee compatibility. The actual package resolution and build log remain the definitive project-specific check. The repository currently has no committed `Packages/packages-lock.json`, so the resolved package graph is not pinned or proven by source checks.

## XR package compatibility

Unity's 6000.3 package documentation lists Meta OpenXR 2.7.0 as released for Editor 6000.3. Its published package metadata declares minimum dependencies that match the direct manifest pins listed above. Meta's Unity/OpenXR guidance recommends Unity OpenXR for current Meta Quest development and describes Horizon OS as OpenXR conformant.

No package versions were changed during this audit; the current manifest already matches the documented Meta OpenXR 2.7.0 dependency floor.

## Required Build Automation configuration

- Source: GitHub
- Repository: `jdlansberry15-jpg/https-github.com-your-username-GLIMP-TAG`
- Branch: `main`
- Project subfolder: blank
- Editor: `6000.3.28f1`
- Target: Android
- Android SDK selector: `SDK 37`
- Build App Bundle / AAB: OFF
- Pre-Export Method Name: `GlimpTagProjectBuilder.PreExport`

The organization owner must connect the Unity project/repository, save this target, review current usage/budget, and manually start the first cloud build. This environment cannot authorize the user's Unity account or approve billing.

## Latest automated check evidence

GitHub Actions run `52414379300` (run number 122, pushed for commit `59bc645`) completed successfully on 2026-12-29. It ran source/static preflight checks only. Its job ran source grammar parsing, project metadata validation, committed import-bootstrap input checks, scene/network-prefab source-contract checks, Quest Android OpenXR validation-contract checks, and uploaded readiness reports.

That workflow did **not** run Unity Editor, Unity Package Manager, IL2CPP, or an Android build. It does not establish compile success.

## Still unverified

- Unity Package Manager resolves all dependencies in the actual Editor.
- All C# scripts compile against Unity 6000.3.28f1 and resolved package assemblies.
- Editor generation succeeds for the scene, NetworkPlayer prefab, NetworkManager, and XR settings.
- Build Automation accepts the configured hook and produces an APK.
- The APK launches and performs comfortably on Quest 2, Quest 3, and Quest 3S.
- Relay and Vivox services work after the Unity Cloud project is linked and services are enabled.

## Chromebook-first next step

No Unity installation is needed on the Chromebook. The missing operation is an authenticated Unity Dashboard setup and remote build. Open Unity Dashboard in Chrome, connect the repository, set the Android target values above, save, review the organization's current usage/cost controls, then start one manual build. If it fails, preserve the full Unity build log and fix the first package/compiler error before retrying.

Official references (rechecked 2027-01-01):

- Unity Build Automation Android SDK availability: https://docs.unity.com/en-us/build-automation/reference/available-android-sdk-versions
- Unity 6000.3 Android dependency versions: https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/getting-started/sdksetup/supported-dependency-versions
- Unity Build Automation target configuration: https://docs.unity.com/en-us/build-automation/basic-build-configuration/overview
- Unity Meta OpenXR 6000.3 package status: https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/packages-all/pack-safe/com-unity-xr-meta-openxr
- Meta Unity/OpenXR compatibility: https://developers.meta.com/vr/documentation/unity/unity-and-openxr-compatibility/
- Meta Developer Mode requirements: https://developers.meta.com/vr/documentation/android-apps/enable-developer-mode/
