# GLIMP TAG — Update 56: build gate evidence (2026-12-31)

## Verified repository state

- Default branch: `main`
- Latest commit at check: `42fb76d7348db8a0638a3a6b56e60f37c1e9aefb`
- Latest GitHub Actions run: **#124**, run ID `52868972500`
- Result: **success**, completed 2026-12-31 00:16:54 UTC.
- Workflow: `.github/workflows/glimp-tag-preflight.yml`
- Workflow job: `Static project and package checks`

## What run #124 actually did

The successful job ran Python validator syntax checks, Unity project metadata validation, Tree-sitter C# grammar parsing, import-bootstrap input checks, scene/network-prefab source-contract checks, and Quest Android OpenXR validation-contract checks.

It did **not** launch Unity Editor, run Unity Package Manager, compile C# against resolved Unity assemblies, run IL2CPP, or build an APK. The green result is a static preflight pass, not a Unity build result.

## Available run artifacts

Both artifacts were listed by GitHub Actions and were not expired at the time of this check (2026-12-31):

- `glimp-tag-unity-import-readiness` — artifact ID `18289492256`, 1,302 bytes, expires 2027-01-14 00:16:49 UTC.
- `glimp-tag-preflight-report` — artifact ID `18288479313`, 2,205 bytes, expires 2027-01-14 00:16:50 UTC.

Run page: https://github.com/jdlansberry15-jpg/https-github.com-your-username-GLIMP-TAG/actions/runs/52868972500

## Current project configuration checked

- Unity Editor: `6000.3.28f1`
- Android: ARM64, IL2CPP, APK (AAB disabled by the project builder)
- Android Build Automation SDK selector: SDK 37
- Editor pre-export method exposed in source: `GlimpTagProjectBuilder.PreExport`
- Direct package pins are in `Packages/manifest.json`; a resolved `Packages/packages-lock.json` is not currently committed.

The absence of a committed lockfile means the pinned manifest is known, but the resolved transitive dependency graph has not been evidenced by this workflow.

## Required external action for a real APK

The repository has no Unity Build Automation workflow run or APK artifact. A Unity organization/project owner must authenticate to Unity Dashboard, connect the GitHub repository, configure the Android target and pre-export method, review usage/billing settings, and start a remote build. This session cannot authenticate to or configure the user's private Unity organization.

After that remote build is started, the next evidence required is the Unity Build Automation result and complete Editor/package/compiler log. If it fails, fix the first concrete resolution or compilation error before retrying.

## Chromebook-first path

No Unity Editor installation is required on the Chromebook for a Unity Build Automation build. Once an APK exists, installation still requires a supported sideload path and a Meta developer account/organization with account verification and Developer Mode enabled. Meta's current instructions describe a USB data cable and computer-based ADB flow; do not assume a Chromebook browser installer is an officially supported Meta deployment route.

Official current references:
- Unity Android SDK selector matrix: https://docs.unity.com/en-us/build-automation/reference/available-android-sdk-versions
- Meta Developer Mode and device testing: https://developers.meta.com/vr/documentation/android-apps/enable-developer-mode/
- Meta Quest device setup: https://developers.meta.com/vr/documentation/native/android/mobile-device-setup/

## Status

Static preflight: **passed**.
Unity package resolution: **not run**.
Unity Editor compilation: **not run**.
Android APK build: **not run**.
Quest 2 / Quest 3 / Quest 3S device test: **not run**.
