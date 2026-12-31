# GLIMP TAG — Update 55: Verified Build Handoff

Checked: 2026-12-30

## What was verified this run

- Latest repository commit: `e43a2d55ae1ea0c10a753a21edd2ccf08ee9aaa0`
- GitHub Actions workflow: `GLIMP TAG Project Preflight`
- Run number: `123`
- Run ID: `52647149291`
- Result: `completed / success`

This is the repository's static preflight workflow. It is not a Unity Editor build, Unity Package Manager resolution, IL2CPP compile, APK export, or headset test.

## Current Unity project facts

- Editor: `6000.3.28f1`
- Android architecture/backend/output configured by the Editor build hook: ARM64 / IL2CPP / APK
- Build hook: `GlimpTagProjectBuilder.PreExport`
- Generated main scene: `Assets/Scenes/GLIMP_TAG.unity`
- Generated network player prefab: `Assets/Resources/GLIMP_TAG/NetworkPlayer.prefab`
- Manifest includes NGO, Unity Transport, Multiplayer Services, XR Hands, XR Management, Meta OpenXR, OpenXR, AR Foundation, XR Composition Layers, and Vivox.

The build hook and generated scene/prefab have not yet been executed in the real Unity Editor in this environment.

## Important Build Automation source-control clarification

Unity Build Automation supports GitHub. For a **public** GitHub repository, Unity's documented setup can connect automatically and does not require a GitHub personal access token. Private repositories require an authorized access method (PAT or SSH). This repository is public, so do not create or share a token just for this connection.

The user still needs to sign in to Unity Dashboard and create/save a Build Automation configuration. That account-level authorization cannot be performed by this automation.

## Unity Dashboard target to configure

1. Open Unity Dashboard → Development → Build Automation → Configurations.
2. Connect the Unity project to the public GitHub repository:
   `jdlansberry15-jpg/https-github.com-your-username-GLIMP-TAG`
3. Branch: `main`; project subfolder: blank (Unity project is at repository root).
4. Editor version: `6000.3.28f1`.
5. Target platform: Android.
6. Android SDK selector: choose the highest SDK offered for this Editor version (Unity's current availability table lists SDK 37 for 6000.3.26+).
7. APK output: ensure “Build App Bundle (.aab)” is OFF.
8. Pre-Export Method Name: `GlimpTagProjectBuilder.PreExport`.
9. Review organization usage/budget and start one manual build.

Do not confuse Build Automation's SDK selector with Android Build Tools. For the exact Editor version, the current toolchain audit records Build Tools 36.0.0, command-line tools 16, platform-tools 36.0.0, NDK r27c, and JDK 17.

## First real-build acceptance criteria

A successful static workflow is not sufficient. The first cloud build must show:
- Unity package resolution completed;
- Editor scripts compiled with no errors;
- `GlimpTagProjectBuilder.PreExport` executed;
- generated scene/prefab/XR structural validation passed;
- Android ARM64 IL2CPP APK exported.

After export, installation and runtime behavior still need separate testing on Quest 2, Quest 3, and Quest 3S.

## Chromebook-first route

No Unity installation or local compilation is required on the Chromebook. Use Chrome for Unity Dashboard and download the APK from the completed cloud build. Sideloading is a separate step: Meta Developer Mode requires a verified Meta developer account and organization, and Meta's standard documented install path uses Android Studio/ADB on a development computer. A browser sideload tool may be a Chromebook workaround, but it must be tested on the actual Chromebook and headset before it is promised.

## Official references checked 2026-12-30

- Unity Build Automation GitHub connection: https://docs.unity.com/en-us/build-automation/get-started-with-build-automation/connect-your-version-control-system
- Unity Build Automation configuration: https://docs.unity.com/en-us/build-automation/basic-build-configuration/overview
- Unity Android SDK availability: https://docs.unity.com/en-us/build-automation/reference/available-android-sdk-versions
- Meta Developer Mode and device testing: https://developers.meta.com/vr/documentation/android-apps/enable-developer-mode/

## Remaining blockers

- No Unity Dashboard Build Automation configuration has been confirmed.
- No real Unity Editor/package resolution/compiler log has been produced.
- No APK has been built.
- No Quest installation or device test has been performed.
