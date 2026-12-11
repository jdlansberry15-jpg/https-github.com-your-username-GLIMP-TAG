# Unity import readiness: committed inputs vs generated outputs

The strict GitHub preflight previously treated Unity-generated outputs as missing committed source files. That made the workflow fail before Unity had been launched, even though the repository intentionally creates these assets during Editor import / the Build Automation Pre-Export hook.

The checker now separates two lifecycle groups:

## Committed inputs (strict CI requirements)
- Unity version pin
- Package manifest
- Editor project builder and PreExport hook
- Network prefab/scene builder
- Build validation callback
- Runtime bootstrap

A missing item in this group fails strict preflight because Unity cannot execute the intended bootstrap reliably without it.

## Unity-generated outputs (diagnostic, not source blockers)
- ProjectSettings.asset
- packages-lock.json
- GLIMP_TAG.unity
- NetworkPlayer.prefab
- Android XR settings asset
- Unity .meta GUID files

These may legitimately be created/resolved by the Unity Editor during the first import. Their absence in the GitHub source archive is not evidence that the bootstrap source is absent. The report labels them `expected-from-editor-import` until an actual Editor import creates them.

## What a green CI run means

A green run now means the committed bootstrap inputs, package manifest checks, static source validation, and C# grammar scan passed. It does **not** mean Unity imported the project, resolved packages, compiled C#, generated assets, exported an APK, or passed Quest device testing.

## Next real verification

Run Unity 6000.3.28f1 through Unity Build Automation with Android target and Pre-Export Method Name `PreExport`. The Unity Editor/build log is the authoritative evidence for package resolution, C# compilation, generated scene/prefab validation, and APK export.
