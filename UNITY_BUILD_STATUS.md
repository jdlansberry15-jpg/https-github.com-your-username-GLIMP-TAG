# Unity build status — verified checkpoint

Last checked: 2026-12-18

## Latest verified GitHub preflight

- GitHub Actions run [#110](https://github.com/jdlansberry15-jpg/https-github.com-your-username-GLIMP-TAG/actions/runs/50191233344) completed successfully.
- Head commit: `7c9842cce64dac8086a727c91edeb0a907089ed2`.
- The `Static project and package checks` job completed all 12 steps successfully.
- Passed steps included Python validator syntax, Unity project metadata, C# grammar parsing, committed Unity import bootstrap inputs, generated scene/network prefab source contract, Quest Android OpenXR source contract, and both report uploads.

## What this result proves

The repository's static checks passed. C# source files were parsed with a C# grammar, and source-level validators found the expected Unity build/bootstrap and Quest OpenXR markers.

## What it does not prove

This workflow does **not** launch the Unity Editor, resolve the Unity Package Manager dependency graph, execute the Editor scene/prefab generators, compile scripts against Unity assemblies, export an Android APK, or test a headset. No Unity Build Automation run or APK has been verified.

## Current cloud-build handoff

The project is pinned to Unity `6000.3.28f1`, Android ARM64, IL2CPP, APK output, and the pre-export hook:

`GlimpTagProjectBuilder.PreExport`

The remaining external step is to create/connect a Unity Build Automation target in the Unity Dashboard for this GitHub repository and configure the Android target. This requires the user's Unity account and any applicable organization billing/usage approval; it cannot be completed by a public GitHub Actions preflight.

See [CLOUD_BUILD.md](CLOUD_BUILD.md) for the Chromebook browser setup and [PACKAGE_COMPATIBILITY.md](PACKAGE_COMPATIBILITY.md) for package-version evidence.

## Chromebook and headset notes

The intended workflow is cloud compilation in Unity Build Automation, APK download in Chrome, then sideloading to a Quest. Meta's current developer-mode instructions require a registered developer account, a paired headset, and a USB-C data cable for the standard USB debugging flow. A browser-based WebUSB sideloader may avoid installing local ADB, but the exact sideloader/headset path still needs to be tested; it is not yet verified for GLIMP TAG.

## Next engineering gate

Do not treat more source-only checks as a substitute for a Unity build. The next meaningful gate is the first real Unity Build Automation log. Triage the first Package Manager or C# compiler error from that log, fix it in source, then rerun the cloud build. After a successful APK export, test XR startup, locomotion comfort, hand tracking/controller fallback, and two-client Relay/infection behavior on Quest hardware.
