# GLIMP TAG — Chromebook cloud-build and Quest install handoff

Last checked: 2026-12-25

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
| Unity version | `6000.3.28f1` |
| Target platform | Android |
| Android SDK | Select the highest SDK offered for this Unity version; SDK 37 is listed for Unity 6000.3.26+ |
| Build App Bundle (.aab) | OFF — request APK for direct headset sideload |
| Pre-Export Method Name | `GlimpTagProjectBuilder.PreExport` |

The repository is public, so Unity Build Automation's Git source-control guide says a public repository can be connected without adding an SSH key. If the Dashboard requests GitHub authorization, use the least-privilege public-repository access it offers.

Save the configuration, then queue one manual build. Keep the full Editor and Gradle logs if it fails. The first cloud run must prove Package Manager resolution, Editor script compilation, generator execution, and APK export; GitHub's source checks do not prove any of those.

Official setup references:
- Build configuration: https://docs.unity.com/en-us/build-automation/basic-build-configuration/overview
- Connect Git source control: https://docs.unity.com/en-us/build-automation/get-started-with-build-automation/connect-your-version-control-system
- Pre-export method: https://docs.unity.com/en-us/build-automation/advanced-build-configuration/run-custom-scripts-during-the-build-process
- Supported Unity versions: https://docs.unity.com/en-us/build-automation/reference/supported-unity-versions
- Android SDK availability: https://docs.unity.com/en-us/build-automation/reference/available-android-sdk-versions

## B. Android signing for a private test

For a first development/sideload test, choose Unity Build Automation's **Auto-generated debug keystore (for development only)** if that option is offered. Do not create or upload a release keystore for this first test unless publication is intended.

Never put keystore files, passwords, aliases, access tokens, or Unity credentials in GitHub. A release keystore must be backed up securely and retained for future updates; losing it prevents signing compatible updates.

Signing reference: https://docs.unity.com/en-us/build-automation/sign-build-artifacts/sign-an-android-application

## C. Install from a Chromebook browser

Only do this after Unity Build Automation reports a successful APK artifact.

1. Download the APK from the Unity Build Automation build result page to the Chromebook.
2. Open QuestLoad, an open-source browser sideloader: https://frizzlem.github.io/QuestLoad/
3. Connect the Quest with a USB-C cable that supports data. Choose the headset in Chrome's USB device picker and accept the USB debugging prompt inside the headset.
4. In QuestLoad, choose the downloaded single APK and select Install APK.
5. When installation finishes, open Apps → Unknown Sources in the headset and launch GLIMP TAG.

QuestLoad's project documentation lists Quest 2, Quest 3, Quest 3S, and Quest Pro, and browsers with WebUSB support such as Chrome or Edge. Its README does not specifically certify every Chromebook model, so ChromeOS USB permissions, device policy, cable, and WebUSB support must be tested on the user's actual Chromebook. QuestLoad: https://github.com/FrizzleM/QuestLoad

SideQuest separately documents its browser installer and explicitly includes Chromebook-compatible Chromium browsers. That installer is useful for setting up SideQuest VR, but it is not the same thing as proof that a GLIMP TAG APK has been installed:
- SideQuest Chromebook/browser guidance: https://sidequestvr.com/setup-howto
- SideQuest Web Installer: https://sdq.st/download

Browser sideloading avoids installing local ADB, but still needs a supported Chromium browser, HTTPS, a data-capable cable, Developer Mode, and the headset's debugging authorization. This installation path has not yet been exercised with GLIMP TAG.

## D. Meta Developer Mode requirements

Meta's current documentation (updated 2026-12-14) requires a verified Meta developer account associated with a developer organization, and the developer must be at least 18 years old. Developer Mode is enabled through the Meta Horizon mobile app after pairing the headset. If the user is under 18, they cannot satisfy Meta's stated developer eligibility themselves; a qualifying adult would need to handle the developer account and organization.

Official Meta references:
- Enable Developer Mode: https://developers.meta.com/vr/documentation/android-apps/enable-developer-mode/
- Device setup: https://developers.meta.com/vr/documentation/native/android/mobile-device-setup/

## E. Unity DevOps cost control

Unity Build Automation is billed as part of Unity DevOps. The current Unity documentation describes a shared free usage allowance, with usage measured by builder minutes, concurrency, and artifact storage. Exact allowance and cost depend on the organization plan and selected builder; do not rely on older fixed-minute estimates.

Before starting the first build, the Unity organization owner should check **Manage organization → Usage allowance** and **Cost and usage**, then set a budget alert and (if desired) the DevOps spend limit. The spend limit pauses usage when the configured budget is reached, although Unity warns usage can exceed the budget before pausing.

Official references:
- Pricing and usage: https://docs.unity.com/en-us/build-automation/pricing-and-usage
- DevOps free plan: https://docs.unity.com/en-us/devops/pricing/free-plan
- Budget and immediate-cancel troubleshooting: https://docs.unity.com/en-us/build-automation/check-build-results/troubleshoot-build-failures/builds-failing-immediately

## F. Verified vs. pending

Verified from repository:
- Unity Editor version is `6000.3.28f1`.
- Android build automation script configures ARM64, IL2CPP, landscape, and APK output.
- The pre-export hook is `GlimpTagProjectBuilder.PreExport`.
- GitHub Actions run #117 passed on 2026-12-24 for commit `a78e4aa1962621924475d40ddc0dd94c57ea6e23`.
- The workflow produced source/preflight artifacts; it did not run Unity Editor.

Not verified:
- Unity Package Manager dependency resolution.
- Unity Editor C# compilation against actual Unity assemblies.
- Execution of scene and network-prefab generation.
- Unity Build Automation configuration or cloud build.
- APK signature, installation, gameplay, networking, frame rate, or Quest compatibility.
- QuestLoad on this specific Chromebook and headset.

## G. Next engineering gate

Run the first Unity Build Automation Android configuration. Fix the first real package/compiler/editor error from the log before adding further static checks. After a successful APK is produced, verify install and launch on Quest 3S, then regression-test Quest 2 and Quest 3.
