# GLIMP TAG — Build Gate Evidence (2026-12-26)

## Verified repository state

- Repository: `jdlansberry15-jpg/https-github.com-your-username-GLIMP-TAG`
- Default branch: `main`
- Latest verified commit at this review: `818e7c31bc20af1a92179bdbc7658eadf2d73f28`
- Unity Editor pin: `6000.3.28f1`
- Android output intent: ARM64, IL2CPP, APK (AAB disabled)
- Build preparation entry point: `GlimpTagProjectBuilder.PreExport`

## GitHub Actions result — Run #119

- Run ID: `51866429933`
- Triggering commit: `818e7c31bc20af1a92179bdbc7658eadf2d73f28`
- Result: **completed / success**
- Job: `Static project and package checks`
- All 12 substantive steps passed, including project metadata validation, C# grammar parsing, import-bootstrap input checks, generated scene/network prefab source-contract checks, Quest Android OpenXR source-contract checks, and report uploads.

This workflow does **not** run Unity Editor. It does not run Unity Package Manager resolution, compile scripts against Unity assemblies, execute the Editor preparation code, export/sign an Android player, or launch the game on Quest.

## Current package manifest (read from main)

- Input System 1.20.1
- Netcode for GameObjects 2.13.3
- Multiplayer Services 2.4.1
- Unity Transport 2.7.5
- XR Hands 1.7.3
- XR Core Utilities 2.6.0
- XR Management 4.7.0
- Meta OpenXR 2.7.0
- OpenXR 1.18.0
- AR Foundation 6.6.0
- XR Composition Layers 2.4.0
- Vivox 16.12.1

These are the committed version pins, not proof that Unity Package Manager has resolved them successfully.

## Run #119 artifacts

The workflow uploaded two GitHub Actions artifacts. Both were live when checked on 2026-12-26 and expire on 2027-01-08:

- `glimp-tag-preflight-report`
- `glimp-tag-unity-import-readiness`

Open the run to download them:
https://github.com/jdlansberry15-jpg/https-github.com-your-username-GLIMP-TAG/actions/runs/51866429933

## Cloud-build path and blocker

Unity's official Build Automation documentation says it builds projects in the cloud from connected version control and supports Android and Oculus/XR targets:
https://docs.unity.com/en-us/build-automation

The Android build configuration supports APK output by leaving **Build app bundles (.aab) instead of an APK** disabled:
https://docs.unity.com/en-us/build-automation/basic-build-configuration/overview

The project repository is public, and its cloud-build instructions are in `CLOUD_BUILD.md`. However, no Unity Dashboard configuration or cloud build has been created or run in this review. The remaining blocker is account-scoped: a Unity organization/project owner must connect the repository, create the Android configuration, review current DevOps usage/billing, and start the first build. This environment cannot approve that account authorization or billing.

## Chromebook / Quest install requirements

Meta's current developer instructions require a verified developer account in a developer organization and age 18+ to enable Developer Mode. The Quest must be paired in the Meta Horizon mobile app; a USB-C data cable is required for the documented computer-based USB debugging path:
https://developers.meta.com/vr/documentation/android-apps/enable-developer-mode/

Quest 2, Quest 3, and Quest 3S are supported Meta Android development devices:
https://developers.meta.com/vr/documentation/native/android/mobile-device-setup/

A browser sideload path may avoid local ADB, but actual USB/WebUSB compatibility must be confirmed on the user's specific Chromebook and headset. No installation was performed in this review.

## Next gate

1. Unity Dashboard owner creates and saves the Android Build Automation target using the values in `CLOUD_BUILD.md`.
2. Run one manual build after checking the organization's current usage allowance and cost.
3. Diagnose the first real Unity Package Manager or C# compiler error from the Unity build log.
4. Verify the pre-export hook generated the scene, network player prefab, Android settings, and OpenXR configuration.
5. Only after a successful APK artifact exists should installation and Quest runtime testing be reported.

**Status:** static preflight passed; Unity Editor import/compile, Android APK export, and headset validation remain unverified.
