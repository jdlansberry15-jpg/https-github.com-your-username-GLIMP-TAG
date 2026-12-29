# GLIMP TAG — Cloud Build Handoff (2026-12-28)

## Verified repository state

Checked against the public `main` branch on 2026-12-28.

- Unity editor pin: `6000.3.28f1` in `ProjectSettings/ProjectVersion.txt`.
- Android packages are pinned in `Packages/manifest.json`; do not update them as part of the first build attempt.
- The repository contains the editor-side project generator:
  - `Assets/Editor/GlimpTagProjectBuilder.cs`
  - `Assets/Editor/GlimpTagNetworkPrefabBuilder.cs`
  - `Assets/Editor/GlimpTagBuildValidation.cs`
- Runtime bootstrap creates the original forest arena and spawn points.
- The network prefab builder creates the player rig and adds the network manager, Relay, voice, lobby, and round HUD components to the generated scene.
- The static workflow is `.github/workflows/glimp-tag-preflight.yml`. It parses C# and validates project/source contracts; it does **not** run the Unity Editor or produce an APK.

## Fresh automated result

GitHub Actions run **#121** for commit `8555aef2a8df397307d9a8dd8ece7105b4be8e9a` completed with conclusion **success** on 2026-12-27. This is a static preflight result only.

## Unity Build Automation target settings

For the first remote build, use:

| Field | Value |
|---|---|
| Source control | GitHub |
| Repository | `jdlansberry15-jpg/https-github.com-your-username-GLIMP-TAG` |
| Branch | `main` |
| Project subfolder | blank (Unity project is at repository root) |
| Unity version | `6000.3.28f1` |
| Platform | Android |
| Android SDK version in UBA target | `37` (highest listed for Unity 6000.3.26+) |
| Output | APK; do not enable AAB |
| Architecture | ARM64 |
| Scripting backend | IL2CPP |
| Pre-export method | `GlimpTagProjectBuilder.PreExport` |

The repository is public, so Unity Build Automation's Git integration can connect without a personal access token. If the repository later becomes private, authorize GitHub with a narrowly scoped token or SSH key.

**SDK clarification:** UBA's Android SDK selector is distinct from the app's Android Target API Level. Unity's available-SDK table says Unity 6000.3.26+ offers SDK 37 and instructs selecting the maximum SDK available in the UBA target. Unity's dependency table for 6000.3.28f1 lists Android Build Tools 36.0.0, command-line tools 21.0, platform-tools 37.0.1, NDK r27c, and OpenJDK 17.

## What the first cloud build will prove

A successful UBA run will prove that Unity resolved the packages, compiled the Editor scripts, ran the configured pre-export hook, generated and validated the scene/prefab, and exported the Android player. It will **not** prove headset tracking, hand tracking, multiplayer connectivity, Vivox credentials, comfort, or frame-rate behavior on Quest hardware.

## External setup still required

A Unity organization owner must connect the repository in Unity Dashboard, create the Android Build Automation configuration, set the pre-export method, and start the first build. Those account-scoped actions cannot be performed from this repository connection.

The user should not install Unity or Android Studio on the Chromebook. Once an APK exists, installation requires a developer-enabled Quest and a compatible browser-based sideloading path or another supported installation method. Meta's current developer setup requires a verified Meta developer account, membership in a developer organization, and age 18 or older to enable Developer Mode.

## Next engineering gate

Do not add more documentation-only preflight checks. Obtain the first real UBA build log and fix the first concrete Unity package-resolution, Editor compile, pre-export, or Android export error. Only call the result an APK after UBA reports a successful artifact and the artifact is downloadable.
