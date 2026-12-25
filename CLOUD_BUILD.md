# Chromebook-first Quest APK build

The repository is being prepared for Unity Build Automation so the Android build can run in the cloud instead of on a local PC.

## Project version and package pins

The project is pinned to **Unity 6000.3.28f1 (Unity 6.3 LTS)** in ProjectSettings/ProjectVersion.txt. Unity Build Automation lists Unity 6000.3 LTS as supported.

The manifest pins these XR and multiplayer dependencies:
- OpenXR Plugin 1.18.0
- XR Plug-in Management 4.7.0
- XR Hands 1.7.3
- XR Core Utilities 2.6.0
- Unity OpenXR Meta 2.7.0
- AR Foundation 6.6.0 (Meta OpenXR dependency)
- XR Composition Layers 2.4.0 (Meta OpenXR dependency)
- Unity Transport 2.7.5
- Input System 1.20.1
- Multiplayer Services 2.4.1
- Netcode for GameObjects 2.13.3
- Vivox 16.12.1

**Netcode compatibility correction:** NGO 2.13.3 is the released 6000.3 package line used by this 6000.3.28f1 project. Do not upgrade to a newer pre-release without a compile and multiplayer regression test.

**Quest XR package dependency correction:** Meta OpenXR 2.7.0 declares minimum dependencies on OpenXR 1.18.0, XR Plug-in Management 4.7.0, XR Core Utilities 2.6.0, AR Foundation 6.6.0, and XR Composition Layers 2.4.0. The manifest pins are aligned to that declared dependency set. This is a manifest-level correction, not proof that Unity Package Manager has resolved or compiled the full project.

## Required pre-export hook

The project exposes a deterministic Unity Build Automation pre-export method in `Assets/Editor/GlimpTagProjectBuilder.cs`:

```csharp
public static void PreExport()
```

For the Android build target, open **Advanced settings → Script hooks → Pre-Export Method Name** and enter **`GlimpTagProjectBuilder.PreExport`**. The class is in the global namespace; do not enter only `PreExport`.

Unity Build Automation calls this public static method after Editor script compilation and before Player export. It generates the forest scene and network player prefab, configures Android ARM64 / IL2CPP / APK settings, prepares OpenXR, and validates the generated scene/prefab. If preparation throws, the pre-export hook fails instead of silently continuing.

The method name is case-sensitive. If the Dashboard has a separate **Pre-Build Script** field, leave it blank; this project uses the C# **Pre-Export Method** field. Save the target before launching the build.

Official reference: https://docs.unity.com/en-us/build-automation/advanced-build-configuration/run-custom-scripts-during-the-build-process

## Dashboard target settings

| Dashboard setting | Value |
|---|---|
| Source control | GitHub |
| Repository | `jdlansberry15-jpg/https-github.com-your-username-GLIMP-TAG` |
| Branch | `main` |
| Project subfolder path | blank (Unity folders are at repository root) |
| Unity Editor | `6000.3.28f1` |
| Target platform | Android |
| Android SDK | choose highest available for selected Editor; SDK 37 is listed for Unity 6000.3.26+ |
| Build app bundles (.aab) instead of an APK | OFF |
| Pre-Export Method Name | `GlimpTagProjectBuilder.PreExport` |
| Scenes | use project Build Settings; the hook inserts `Assets/Scenes/GLIMP_TAG.unity` |

## Set up the cloud build from a Chromebook

1. Open Unity Dashboard in Chrome and sign in with a Unity ID.
2. Open **Development → Build Automation → Configurations**.
3. Connect the GitHub source repository and select branch `main`. Unity documents public Git repositories as directly accessible without SSH-key setup.
4. Create a build configuration with Android as the target.
5. Select Unity 6000.3.28f1, or use version detection from ProjectVersion.txt.
6. Leave project subfolder blank because Assets, Packages, and ProjectSettings are at repository root.
7. In Android settings, turn OFF **Build app bundles (.aab) instead of an APK**.
8. In Advanced settings, set **Pre-Export Method Name** to `GlimpTagProjectBuilder.PreExport`.
9. Save the configuration and start one manual build.

References:
- Build configuration: https://docs.unity.com/en-us/build-automation/basic-build-configuration/overview
- Git source control: https://docs.unity.com/en-us/build-automation/get-started-with-build-automation/connect-your-version-control-system
- Supported Unity versions: https://docs.unity.com/en-us/build-automation/reference/supported-unity-versions
- Android SDK availability: https://docs.unity.com/en-us/build-automation/reference/available-android-sdk-versions

## Cost and signing

Unity Build Automation is part of Unity DevOps and is billed through the organization. Current documentation describes a shared free usage allowance; usage depends on build minutes, concurrency, machine specification, and artifact storage. Older fixed-minute estimates can become stale, so check the Dashboard's current **Manage organization → Usage allowance** and **Cost and usage** before starting.

The organization owner can create budget alerts and optionally enable a DevOps spend limit. Unity warns that usage can exceed the budget before the spend limit pauses service. Do not start repeated builds until the owner has reviewed the current allowance and budget settings.

Official references:
- https://docs.unity.com/en-us/build-automation/pricing-and-usage
- https://docs.unity.com/en-us/devops/pricing/free-plan

For a first development/sideload test, choose Unity Build Automation's auto-generated debug keystore if offered. Never put keystore files, passwords, aliases, access tokens, or Unity credentials in GitHub. Keep a release keystore backed up securely if a later store release is planned.

Signing reference: https://docs.unity.com/en-us/build-automation/sign-build-artifacts/sign-an-android-application

## Download and install on Chromebook

After Unity Build Automation reports a successful build:
1. Download the APK artifact from the build result page.
2. Open QuestLoad at https://frizzlem.github.io/QuestLoad/ (open-source browser sideloader; documentation: https://github.com/FrizzleM/QuestLoad).
3. Connect the Quest with a data-capable USB-C cable, select it in Chrome's USB picker, and accept the USB debugging prompt inside the headset.
4. Select the downloaded APK and choose Install APK.
5. Launch from Apps → Unknown Sources.

QuestLoad documents support for Quest 2, Quest 3, Quest 3S, and Quest Pro, and WebUSB-capable browsers such as Chrome/Edge. It does not explicitly certify every Chromebook model, so test the actual Chromebook's USB/WebUSB path before relying on it. SideQuest separately documents a Chromebook-compatible Chromium browser installer for its in-headset app: https://sidequestvr.com/setup-howto.

Meta Developer Mode requires a verified Meta developer account in a developer organization and the developer must be at least 18. Enable Developer Mode in the Meta Horizon mobile app after pairing the headset:
https://developers.meta.com/vr/documentation/android-apps/enable-developer-mode/

## Important limitations

- No Unity Build Automation cloud build has been started or completed.
- This environment cannot sign into the user's Unity Dashboard, create the user's Build Automation configuration, accept legal/account prompts, or approve billing.
- The editor automation and pre-build validator have not run in an actual Unity Editor yet. Generated prefab and scene therefore remain unverified.
- If Unity Build Automation reports a compile or XR configuration error, use the build log to identify the first failing script or package before retrying.
- A successful APK build would still need to be installed and tested on the actual Quest headset.

## Relay room-code dependency

The project pins `com.unity.services.multiplayer` 2.4.1 for the Unity 6000.3 line. The generated NetworkManager receives a Relay session component and the lobby UI uses Relay join codes rather than same-Wi-Fi IP addresses. Before a real connection test, the Unity Cloud project must be linked and Authentication plus Relay enabled in Unity Dashboard. See RELAY_SETUP.md.

## Fail-fast generated-project validation

The configured `GlimpTagProjectBuilder.PreExport` hook runs `GlimpTagBuildValidation.ValidatePreparedProject()` immediately after generating and saving the scene, network player prefab, Android settings, and OpenXR settings. If generated references, scene NetworkManager wiring, Android output settings, or Android OpenXR loader are incomplete, the pre-export method throws and the cloud build stops before player export.

This is an Editor-time check, not evidence that Unity has successfully compiled or run the project. The first Build Automation execution remains required.
