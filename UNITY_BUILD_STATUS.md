# Unity build status — verified checkpoint

Last checked: 2026-12-02

## Verified in GitHub

- Repository default branch: `main`.
- Unity editor version declared by `ProjectSettings/ProjectVersion.txt`: `6000.3.28f1`.
- Package manifest parses as JSON.
- The six XR package pins checked against the repository validator agree:
  - `com.unity.xr.meta-openxr`: `2.7.0`
  - `com.unity.xr.openxr`: `1.18.0`
  - `com.unity.xr.management`: `4.7.0`
  - `com.unity.xr.core-utils`: `2.6.0`
  - `com.unity.xr.arfoundation`: `6.6.0`
  - `com.unity.xr.compositionlayers`: `2.4.0`
- GitHub Actions run [46773510775](https://github.com/jdlansberry15-jpg/https-github.com-your-username-GLIMP-TAG/actions/runs/46773510775), for commit `f2af2e5e9007b4ee7edb8d0fbb2a52e147c67240`, completed successfully on 2026-12-01. Its job ran Python validator syntax checks and static project/package checks, then uploaded a preflight report.

## Not yet verified

The workflow above does **not** launch Unity. It does not prove that Unity Package Manager can resolve every package, that Editor scripts compile, that the generated scene/prefab passes the Editor build validator, or that Android IL2CPP produces an APK. No Quest hardware test has been recorded.

## Current next gate

Run the existing Unity Build Automation Android configuration against `main` using Unity `6000.3.28f1`, with the repository-root project path and the documented `PreExport` method. The build must reach Unity Editor compilation and pre-build validation before an APK can be claimed.

The account owner must complete the one-time Unity Dashboard project/repository connection and any organization billing or licensing prompts. Do not commit Unity credentials, signing passwords, keystores, or service secrets to this repository.

## Chromebook path after a successful build

Download the APK from the Unity Build Automation result page. Install it from Chrome using a WebUSB-based Quest sideloader, with Meta Developer Mode enabled, a USB data cable, and the headset's USB debugging approval. This install path still needs an actual headset test.
