# Quest build preflight validation

The Editor script `Assets/Editor/GlimpTagBuildValidation.cs` runs before Android builds and is also called immediately by the cloud pre-export hook after the generated scene and prefab are saved.

## Checks that fail the build

- Android target, APK output, IL2CPP, and ARM64 are selected.
- GLIMP TAG main scene is enabled in Build Settings.
- The generated NetworkPlayer prefab exists.
- The prefab contains its NetworkObject, Rigidbody, capsule, XR rig scripts, owner NetworkTransform, avatar pose sync, local hand triggers, remote visuals, and required serialized references.
- The main scene contains the forest bootstrap, NetworkManager, UnityTransport, Relay room session, lobby UI, infection HUD, and temporary XR lobby camera.
- NetworkManager uses the scene UnityTransport and references the generated NetworkPlayer prefab.
- Android XR Plug-in Management settings and an OpenXR loader are assigned.
- Meta Quest Support and at least one supported Quest Touch controller interaction profile are enabled.
- OpenXR stereo rendering is set to Single Pass Instanced, the project's intended single-pass stereo mode for Quest.

## Checks that produce warnings

- Hand-tracking OpenXR features are optional. If the package does not expose an enabled hand-tracking feature, the validator warns and preserves controller input as the fallback.

## Run manually in Unity

Use **GLIMP TAG > Validate Quest Build Setup**. Unity Build Automation runs the same checks automatically before Android player export.

## What this does not prove

- It does not compile C# itself; Unity compiles scripts before build callbacks run.
- It does not simulate multiplayer, validate hand tracking, measure real Quest frame rate, or test a headset.
- Passing preflight means only that generated scene/prefab wiring and selected build settings passed these checks. It is not proof that the APK launches or plays correctly.
