# GLIMP TAG — Unity Build Automation Status (2026-12-24)

## Repository state verified

- Repository: `jdlansberry15-jpg/https-github.com-your-username-GLIMP-TAG`
- Visibility: public
- Default branch: `main`
- Latest commit at review: `23e6c4ac88534160840007257ffe7bcffc3d63f9`
- Unity Editor pin: `6000.3.28f1`
- Android SDK 37 is listed by Unity Build Automation for Unity 6000.3.26 and later 6000.3 releases. Unity explicitly warns that SDK availability does not guarantee project compatibility.

## Latest GitHub Actions result

Run #116, `51475634456`, completed successfully on 2026-12-24.

The job was named **Static project and package checks**. Its successful steps included Python validator syntax, project metadata validation, C# grammar parsing, Unity import-input checks, scene/prefab source-contract checks, Quest OpenXR source-contract checks, and report uploads.

This is not a Unity Editor build. No Unity Package Manager resolution, Unity C# compilation, Android player export, APK signing, or headset launch occurred in this workflow.

Artifacts from Run #116:
- `glimp-tag-preflight-report` (expires 2027-01-07)
- `glimp-tag-unity-import-readiness` (expires 2027-01-07)

## Important Build Automation cost clarification

Do not rely on hard-coded free-minute numbers in older project notes. Unity's current Build Automation pricing-and-usage documentation says Build Automation usage is billed through the organization's Unity DevOps subscription and that a shared free usage allowance exists, but directs account owners to Unity Plans & Pricing and the Dashboard's **Manage organization → Usage allowance** for the applicable allowance. Actual usage depends on builder OS/specification, build duration, concurrency, and artifact storage.

Before starting the first build:
1. Open the Unity Dashboard and select the correct organization.
2. Open **Manage organization → Usage allowance** and **Cost and usage**.
3. Check the current DevOps allowance, available machine type, and any budget spend limit.
4. If the dashboard asks for billing approval or a payment method, review it before authorizing. Do not assume a cloud build is free.
5. Keep the first build manual; enable auto-build only after a successful baseline.

Official references (checked 2026-12-24):
- Build Automation pricing and usage: https://docs.unity.com/en-us/build-automation/pricing-and-usage
- Unity plans and pricing: https://unity.com/products
- Configure a build: https://docs.unity.com/en-us/build-automation/basic-build-configuration/overview
- Available Android SDK versions: https://docs.unity.com/en-us/build-automation/reference/available-android-sdk-versions
- Unity Build Automation quick start: https://learn.unity.com/tutorial/unity-build-automation?version=6.0

## Cloud target still required

The project is public, so the source-control connection should not require private-repository credentials. However, a Unity account owner must still select the Unity organization/project, authorize/configure GitHub as the source provider in Unity Dashboard, create an Android Build Automation target, and review any billing/usage prompts.

Recommended target:
- Branch: `main`
- Project subfolder: blank (Assets, Packages, ProjectSettings are at repository root)
- Unity: `6000.3.28f1`
- Platform: Android / Meta Quest
- Architecture: ARM64
- Scripting backend: IL2CPP
- Android SDK: 37 if offered for this editor target
- Output: APK (AAB option OFF for direct sideload)
- Pre-export hook: `GlimpTagProjectBuilder.PreExport`

## Chromebook workflow

Unity Build Automation performs the Unity Editor import and Android build remotely; the Chromebook only needs a browser to manage the Dashboard and download a successful APK. APK sideloading is a separate step and still requires Meta Developer Mode, headset USB debugging approval, a data-capable cable, and a browser/installer that can communicate with the headset. ChromeOS USB/WebUSB support must be verified on the user's actual Chromebook.

## Next gate

The next decisive evidence is a real Unity Build Automation build log. Fix package-resolution errors first, then Unity compiler errors, then generated scene/prefab and OpenXR issues. Do not call the project playable or an APK ready until the Android build artifact exists and the app has been installed and tested on a Quest headset.
