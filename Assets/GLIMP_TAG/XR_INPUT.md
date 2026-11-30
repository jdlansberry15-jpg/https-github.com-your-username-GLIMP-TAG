# Quest XR rig and hand input

The Unity Editor builder generates a network player prefab and wires the local XR rig automatically.

## Generated local player rig
- Root Rigidbody and capsule collider for hand-contact locomotion
- Tracking-space transform and center-eye camera
- XR Hands palm-joint tracking when the hand subsystem is running
- Quest Touch controller pose fallback
- Left and right tracked hand proxy objects with tag trigger colliders
- Arm-swing locomotion enabled only for the owning network client
- A small start overlay that enables locomotion after the player spawns

## Remote avatar rig
- Remote player body, head, and hand visuals
- Head and hand pose snapshot synchronized by an owner-writable NetworkVariable
- 20 Hz default pose update rate
- Smoothed remote visual targets
- Remote Rigidbody made kinematic and local camera/audio disabled

## OpenXR setup
The Editor automation attempts to:
- Assign the OpenXR loader for Android
- Enable Meta Quest Support
- Enable the Oculus Touch and Meta Quest Touch Plus interaction profiles
- Enable XR Hands OpenXR features when available
- Set Android ARM64, IL2CPP, and APK output settings

## Locomotion and comfort
The existing movement prototype uses hand contact to move the player in the opposite direction, with per-step correction and speed limits. The networked player prefab starts with the locomotion menu enabled and only the local owner's rig reads XR devices.

This remains prototype movement. Tracking-origin behavior, collisions, hand placement, avatar interpolation, and comfort need real Quest testing.

## Build status
The editor-generated prefab and scene have not been compiled or tested. No APK has been produced. See CLOUD_BUILD.md for the Chromebook-friendly cloud build route.

## Local pose sanitation (Update 24)

Before a palm, wrist-root, or Touch-controller pose is written to a hand proxy, the input driver now checks:
- All position components are finite (no NaN or Infinity).
- The local position is within a 4.0 m radius of the tracking-space origin.
- All quaternion components are finite and its squared magnitude is within 0.25–4.0; accepted rotations are normalized before use.
- The final transform assignment repeats the validation as a last safety boundary.

A rejected hand pose disables only that hand proxy. The locomotion component treats an inactive proxy as untracked and clears that hand's movement history, so a bad sample cannot become a large movement impulse on the next valid frame. The other hand and the controller fallback can continue independently.

This is defensive input filtering, not proof of correct tracking. The limits are conservative prototype bounds and still need calibration with real Quest hand tracking, controller fallback, recentering, and different player heights.
