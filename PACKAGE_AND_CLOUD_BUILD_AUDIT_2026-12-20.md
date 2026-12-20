# GLIMP TAG package and cloud-build audit

Audit date: 2026-12-20

## Files inspected

- `Packages/manifest.json`
- `README.md`

The manifest pins these direct dependencies:

| Package | Pinned version |
|---|---:|
| Input System | 1.20.1 |
| Netcode for GameObjects | 2.13.3 |
| Multiplayer Services | 2.4.1 |
| Unity Transport | 2.7.5 |
| XR Hands | 1.7.3 |
| XR Core Utils | 2.6.0 |
| XR Management | 4.7.0 |
| Meta OpenXR | 2.7.0 |
| OpenXR | 1.18.0 |
| AR Foundation | 6.6.0 |
| Vivox | 16.12.1 |

## Findings and limits

1. Unity's current NGO installation documentation states support for Unity Editor 2021.3 or later, Mono and IL2CPP, Android, and XR platforms. This is compatible at the stated platform/backend level with the project's Unity 6 Android/IL2CPP target. It does not prove every API call in this repository compiles.
2. Unity Build Automation supports Android and Git-based source control. Its current configuration flow is through Unity Dashboard > Development > Build Automation > Configurations. Android target settings include SDK selection and APK versus AAB output.
3. Unity's current Build Automation documentation describes the Unity 6 Build Automation Editor package and build-profile cloud-build workflow. A project must be linked to a Unity Cloud project and Build Automation project. A repository commit alone does not start or authorize a cloud build.
4. The inspected manifest does not establish that these package versions resolve together in the selected Unity 6000.3 patch. A successful Package Manager resolution requires the Unity Editor or a real Unity cloud build.
5. No `Packages/packages-lock.json` was inspected in this audit. Transitive dependency resolution is therefore unknown.
6. AR Foundation is listed as a direct dependency, but the README's stated Quest vertical slice is OpenXR/Meta OpenXR. Its necessity should be reviewed after a real Editor import; removing it blindly could break scripts or package references.
7. The README explicitly says the project is a source scaffold; generated scene and prefab assets are created by Editor automation. No Unity Editor compilation, cloud build, APK export, or headset test is claimed by this audit.

## Chromebook-first build route

The lowest-friction intended route remains:
1. Connect the GitHub repository to a Unity Cloud project in Unity Dashboard.
2. Create an Android Build Automation configuration for the repository and the project's exact Unity 6000.3 patch.
3. Select APK output (not AAB) for direct sideload testing, ARM64, and the required Android SDK available for that Editor version.
4. Trigger one manual cloud build first. Keep auto-build disabled until the first successful import/compile is confirmed.
5. Download the resulting APK in Chrome. Installation still requires a supported Quest sideload workflow and developer-mode/device authorization.

The Dashboard connection, organization permissions, credentials, and any billing/usage approval are external account actions and cannot be performed from this repository audit.

## References

- Unity NGO installation and platform compatibility: https://docs.unity.cn/Packages/com.unity.netcode.gameobjects%402.13/manual/install.html
- Unity Build Automation overview: https://docs.unity.com/en-us/build-automation
- Build Automation configuration and Android settings: https://docs.unity.com/en-us/build-automation/basic-build-configuration/overview
- Unity 6 Build Automation Editor package: https://docs.unity.com/en-us/build-automation/build-automation-editor-package
- Android APK output format: https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/android/building-and-delivering/build-process

## Next engineering gate

Do not add more source-only pass counters. Obtain a real Unity Package Manager resolve and Editor compile log first; fix errors from that log. Then verify the generated scene, NetworkManager, player prefab, and XR rig in a cloud build before moving to headset tests.
