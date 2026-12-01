# GLIMP TAG package and build compatibility notes

Last checked: 2026-12-01

## Editor and cloud build

- Project Editor: Unity 6000.3.28f1 (Unity 6.3 LTS).
- Unity Build Automation lists the 6000.3 LTS line as supported.
- Android output target: APK, not AAB; ARM64; IL2CPP.

Official references:
- [Unity Build Automation supported Unity versions](https://docs.unity.com/en-us/build-automation/reference/supported-unity-versions)
- [Unity Build Automation build configuration](https://docs.unity.com/en-us/build-automation/basic-build-configuration/overview)

## Meta OpenXR dependency alignment (critical resolver fix)\n\nThe project pins `com.unity.xr.meta-openxr` **2.7.0**. Its published Unity Package Manager registry metadata declares these package dependencies:\n\n- `com.unity.xr.openxr` **1.18.0**\n- `com.unity.xr.management` **4.7.0**\n- `com.unity.xr.core-utils` **2.6.0**\n- `com.unity.xr.arfoundation` **6.6.0**\n- `com.unity.xr.compositionlayers` **2.4.0**\n\nThe previous direct manifest pins (`com.unity.xr.openxr` 1.16.1 and `com.unity.xr.management` 4.6.1) were lower than Meta OpenXR 2.7.0’s declared dependencies. Those direct pins could make the Package Manager dependency graph unsatisfiable. The manifest and static validator now pin the compatible versions above. OpenXR 1.18.0 and XR Plug-in Management 4.7.0 are published package versions; XR Core Utilities 2.6.0 is also published.\n\nRegistry references (checked 2026-12-01):\n- [Unity OpenXR Meta package metadata](https://packages.unity.com/com.unity.xr.meta-openxr)\n- [OpenXR Plugin package metadata](https://packages.unity.com/com.unity.xr.openxr)\n- [XR Plug-in Management package metadata](https://packages.unity.com/com.unity.xr.management)\n- [XR Core Utilities package metadata](https://packages.unity.com/com.unity.xr.core-utils)\n\nThis resolves the identified version-floor mismatch in the manifest. It does not prove that all transitive packages resolve in Unity 6000.3.28f1, nor that scripts compile. The first Unity Build Automation run must still confirm Package Manager resolution and compilation.\n\n## Unity 6000.3 package status cross-check

Unity's 6000.3 package documentation currently lists these project versions as released or compatible with Editor 6000.3:

- Unity OpenXR: Meta **2.7.0** — released for 6000.3.
- XR Plug-in Management **4.7.0** — listed as compatible for 6000.3.
- OpenXR Plugin **1.18.0** — listed as compatible for 6000.3.
- XR Hands **1.7.3** — released for 6000.3.
- Input System **1.20.1** — released for 6000.3.
- Vivox **16.12.1** — released for 6000.3; Unity's Vivox release notes say 16.12.1 fixes an Android usability regression in 16.12.0.
- AR Foundation **6.6.0** — listed as compatible for 6000.3.
- XR Composition Layers **2.4.0** — Unity's 6000.3.13 release notes update this package from 2.3.0 to 2.4.0; its package installation guide states compatibility with Unity 2022.3 and later.

References:
- [Unity OpenXR: Meta for Unity 6000.3](https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/packages-all/pack-safe/com-unity-xr-meta-openxr)
- [XR Plug-in Management for Unity 6000.3](https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/packages-all/pack-safe/com-unity-xr-management)
- [OpenXR Plugin for Unity 6000.3](https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/packages-all/pack-safe/com-unity-xr-openxr)
- [XR Hands for Unity 6000.3](https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/packages-all/pack-safe/com-unity-xr-hands)
- [Input System for Unity 6000.3](https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/packages-all/pack-safe/com-unity-inputsystem)
- [Vivox for Unity 6000.3](https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/packages-all/pack-safe/com-unity-services-vivox)
- [AR Foundation for Unity 6000.3](https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/packages-all/pack-safe/com-unity-xr-arfoundation)
- [XR Composition Layers 2.4 installation and editor compatibility](https://docs.unity.cn/Packages/com.unity.xr.compositionlayers%402.4/manual/installation.html)
- [Unity 6000.3.13f1 package changes](https://unity.com/releases/editor/whats-new/6000.3.13f1)
- [Vivox 16.12.1 release notes](https://docs.unity.com/en-us/vivox-unity/release-notes)

This cross-check confirms package-version availability/compatibility from Unity's documentation, not successful resolution in this specific repository. Unity Build Automation must still run Package Manager resolution and compile the project.

## Netcode for GameObjects

The project pins `com.unity.netcode.gameobjects` **2.13.3**.

The Unity 6000.3.26f1 release notes explicitly show Netcode for GameObjects being updated from 2.13.2 to 2.13.3. This corrects an older project note that called 2.13.3 pre-release for Unity 6000.3. The project uses Unity 6000.3.28f1, which is later in that LTS patch line.

- [Unity 6000.3.26f1 release notes](https://unity.com/releases/editor/whats-new/6000.3.26f1)
- [Unity 6000.3 Netcode for GameObjects pre-release listing](https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/packages-all/pack-preview/com-unity-netcode-gameobjects)

Unity's current 6000.3 pre-release listing shows 2.14.0 as a separate pre-release. Do not move the project to 2.14.0 just because it is newer: it needs an actual compile and network regression test first.

## Unity Transport

The project pins Unity Transport **2.7.5**, which Unity lists as released for Unity 6000.3.

- [Unity Transport package status for Unity 6000.3](https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/packages-all/pack-safe/com-unity-transport)

## Locomotion physics API

The locomotion stability increment uses:
- `Physics.OverlapSphereNonAlloc`
- `Physics.SphereCastNonAlloc`

These APIs accept reusable result buffers, return the number of stored hits, and avoid allocating a new result array for each physics query.

- [Unity 6000.3 OverlapSphereNonAlloc API](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/physics/overlapspherenonalloc)
- [Unity SphereCastNonAlloc API](https://docs.unity.cn/6000.1/Documentation/ScriptReference/Physics.SphereCastNonAlloc.html)

## What has and has not been verified

Verified from source/documentation:
- The pinned Editor version is on the Unity 6000.3 LTS line.
- Unity Build Automation supports the 6000.3 LTS line.
- NGO 2.13.3 appears in Unity 6000.3.26f1 release notes.
- Unity Transport 2.7.5 is listed as released for Unity 6000.3.
- The locomotion physics query signatures exist in Unity 6 documentation.

Not verified:
- Actual Package Manager resolution of every manifest dependency in this project.
- C# compilation in Unity 6000.3.28f1.
- Editor-generated scene and prefab correctness.
- Android/Quest APK build.
- Runtime performance, comfort, hand tracking, or multiplayer behavior on Quest 2, Quest 3, or Quest 3S.

The GitHub Actions preflight checks source presence, JSON pins, and expected code markers. It is not a Unity compiler or APK builder.


## XR headset tracking-state API

The local HMD camera driver uses `CommonUsages.isTracked` when the active XR runtime exposes it. Unity 6000.3 documents this as an `InputFeatureUsage<bool>` indicating whether the device is currently tracked. The implementation deliberately treats this feature as optional: if the runtime does not expose it, finite/range-checked center-eye position and rotation data remain usable.

- [Unity 6000.3 CommonUsages.isTracked](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/xr/commonusages/istracked)

This API reference confirms the symbol exists in the pinned Unity line; it does not confirm the Meta OpenXR runtime reports the feature consistently on Quest 2, Quest 3, or Quest 3S. That must be checked in the first Unity cloud build and on-device test.
