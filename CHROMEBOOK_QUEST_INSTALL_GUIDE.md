# GLIMP TAG — Chromebook cloud-build and Quest install handoff

Last checked: 2026-12-22

This guide records the shortest browser-first path from the repository to a Quest test install. It does not claim that a Unity cloud build or APK already exists.

## A. Create the remote Android build

Open Unity Dashboard in Chrome and go to **Development → Build Automation → Configurations**.

Create a configuration with:

| Field | Value |
|---|---|
| Source control | GitHub |
| Repository | `jdlansberry15-jpg/https-github.com-your-username-GLIMP-TAG` |
| Branch | `main` |
| Project subfolder | Leave blank; Unity folders are at repository root |
| Unity version | `6000.3.28f1` (or auto-detect from ProjectVersion.txt) |
| Target platform | Android |
| Android SDK | Choose a version offered for this Editor; currently verify SDK 37 availability in the Dashboard |
| Build App Bundle (.aab) | OFF — request APK for direct headset sideload |
| Pre-Export Method Name | `GlimpTagProjectBuilder.PreExport` |

Save the configuration, then queue one manual build. Keep the full Editor and Gradle logs if it fails. The first cloud run must prove Package Manager resolution, Editor script compilation, generator execution, and APK export; GitHub's source checks do not prove any of those.

Unity's current configuration guide says a first Build Automation configuration requires source control to be configured. It also documents Android APK/AAB selection and builder/SDK settings:
https://docs.unity.com/en-us/build-automation/basic-build-configuration/overview

The project builder's hook is public static and is intended to run after Editor script compilation, before Player export. Its actual execution remains unverified until a Unity Build Automation run completes.

## B. Android signing for a private test

For a first development/sideload test, choose Unity Build Automation's **Auto-generated debug keystore (for development only)** if that option is offered. Do not create or upload a release keystore for this first test unless publication is intended.

Never put keystore files, passwords, aliases, access tokens, or Unity credentials in GitHub. A release keystore must be backed up securely and retained for future updates; losing it prevents signing compatible updates. Unity's signing guide documents the debug and release credential choices:
https://docs.unity.com/en-us/build-automation/sign-build-artifacts/sign-an-android-application

## C. Install from a Chromebook browser

Once (and only once) a successful APK artifact exists:

1. Download the APK from the Unity Build Automation build result page to the Chromebook.
2. Use the official SideQuest browser installer at https://sdq.st/download in Chrome. SideQuest's setup page describes installing its in-headset app from a browser with a USB cable:
   https://sidequestvr.com/setup-howto
3. Connect the Quest with a USB-C cable that supports data, choose the headset in Chrome's USB device picker, and accept the USB debugging prompt inside the headset.
4. Follow SideQuest's current browser instructions to install its in-headset app. Then use the in-headset app's APK installation flow if supported by the current release, or use a compatible browser sideloader.
5. Launch GLIMP TAG from the headset's Apps / Unknown Sources area if it was installed as a sideloaded app.

Browser WebUSB avoids installing local ADB, but still needs a supported Chromium browser, HTTPS, a data-capable cable, Developer Mode, and the headset's debugging authorization. It has not been tested with this GLIMP TAG APK because no APK has been built.

Meta's developer-mode documentation says a verified Meta developer account, developer-organization membership, age 18+, a paired headset, and enabling Developer Mode in the Meta Horizon mobile app are prerequisites:
https://developers.meta.com/vr/documentation/android-apps/enable-developer-mode/

Meta's standard ADB instructions use a computer shell and USB debugging. This project is targeting the browser sideloader path to avoid local ADB/Unity setup:
https://developers.meta.com/vr/documentation/native/android/ts-adb/

## D. Verified vs. pending

Verified from repository:
- Unity Editor version is `6000.3.28f1`.
- Android build automation script configures ARM64, IL2CPP, landscape, and APK output.
- The pre-export hook is `GlimpTagProjectBuilder.PreExport`.
- The repository's latest recorded GitHub static preflight passed on 2026-12-19 (Run #111).

Not verified:
- Unity Package Manager dependency resolution.
- Unity Editor C# compilation against actual Unity assemblies.
- Execution of scene and network-prefab generation.
- Unity Build Automation configuration or cloud build.
- APK signature, installation, gameplay, networking, frame rate, or Quest compatibility.

## E. Next engineering gate

Run the first Unity Build Automation Android configuration. Fix the first real package/compiler/editor error from the log before adding further static checks. After a successful APK is produced, verify install and launch on Quest 3S, then regression-test Quest 2 and Quest 3.
