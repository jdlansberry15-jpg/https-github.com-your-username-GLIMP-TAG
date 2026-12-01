using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

/// <summary>
/// Applies a validated XR center-eye pose to the camera relative to the player's tracking space.
/// This is a lightweight alternative to a manually assembled XR Origin prefab.
/// Invalid or temporarily untracked headset samples leave the last safe camera pose untouched.
/// </summary>
public sealed class GlimpTagXRCameraDriver : MonoBehaviour
{
    private const float MaxHeadLocalPositionSquared = 9f;
    private const float MinRotationSquaredMagnitude = 0.25f;
    private const float MaxRotationSquaredMagnitude = 4f;

    [SerializeField] private Transform trackingSpace;
    [SerializeField] private Transform headCamera;

    private readonly List<XRInputSubsystem> inputSubsystems = new List<XRInputSubsystem>(2);
    private InputDevice headDevice;
    private float nextTrackingModeRequest;

    public bool HasValidHeadPose { get; private set; }

    public void Configure(Transform space, Transform cameraTransform)
    {
        trackingSpace = space;
        headCamera = cameraTransform;
        RequestFloorTrackingMode();
        UpdateHeadPose();
    }

    private void OnEnable()
    {
        InputDevices.deviceConnected += OnDeviceChanged;
        InputDevices.deviceDisconnected += OnDeviceChanged;
        Application.onBeforeRender += UpdateHeadPose;
        RequestFloorTrackingMode();
        UpdateHeadPose();
    }

    private void OnDisable()
    {
        InputDevices.deviceConnected -= OnDeviceChanged;
        InputDevices.deviceDisconnected -= OnDeviceChanged;
        Application.onBeforeRender -= UpdateHeadPose;
        HasValidHeadPose = false;
    }

    private void Update()
    {
        if (!headDevice.isValid)
            headDevice = InputDevices.GetDeviceAtXRNode(XRNode.Head);

        if (Time.unscaledTime >= nextTrackingModeRequest)
            RequestFloorTrackingMode();

        UpdateHeadPose();
    }

    private void OnDeviceChanged(InputDevice device)
    {
        if ((device.characteristics & InputDeviceCharacteristics.HeadMounted) == 0)
            return;

        headDevice = device.isValid ? device : default;
        HasValidHeadPose = false;
    }

    private void RequestFloorTrackingMode()
    {
        inputSubsystems.Clear();
        SubsystemManager.GetSubsystems(inputSubsystems);

        for (int i = 0; i < inputSubsystems.Count; i++)
        {
            XRInputSubsystem subsystem = inputSubsystems[i];
            if (subsystem != null && subsystem.running)
                subsystem.TrySetTrackingOriginMode(TrackingOriginModeFlags.Floor);
        }

        nextTrackingModeRequest = Time.unscaledTime + 2f;
    }

    private void UpdateHeadPose()
    {
        if (headCamera == null)
        {
            HasValidHeadPose = false;
            return;
        }

        if (!headDevice.isValid)
            headDevice = InputDevices.GetDeviceAtXRNode(XRNode.Head);

        if (!headDevice.isValid)
        {
            HasValidHeadPose = false;
            return;
        }

        // Some XR runtimes expose isTracked while others omit it. If supplied,
        // a false value is authoritative; if unsupported, validated pose data
        // remains the fallback.
        if (headDevice.TryGetFeatureValue(CommonUsages.isTracked, out bool isTracked) &&
            !isTracked)
        {
            HasValidHeadPose = false;
            return;
        }

        if (!headDevice.TryGetFeatureValue(CommonUsages.centerEyePosition, out Vector3 position) ||
            !headDevice.TryGetFeatureValue(CommonUsages.centerEyeRotation, out Quaternion rotation) ||
            !IsValidHeadPose(position, rotation))
        {
            HasValidHeadPose = false;
            return;
        }

        rotation = rotation.normalized;

        if (trackingSpace != null)
        {
            headCamera.localPosition = position;
            headCamera.localRotation = rotation;
        }
        else
        {
            headCamera.SetPositionAndRotation(position, rotation);
        }

        HasValidHeadPose = true;
    }

    private static bool IsValidHeadPose(Vector3 position, Quaternion rotation)
    {
        if (!IsFinite(position) ||
            position.sqrMagnitude > MaxHeadLocalPositionSquared)
            return false;

        if (!IsFinite(rotation.x) || !IsFinite(rotation.y) ||
            !IsFinite(rotation.z) || !IsFinite(rotation.w))
            return false;

        float rotationMagnitudeSquared =
            rotation.x * rotation.x + rotation.y * rotation.y +
            rotation.z * rotation.z + rotation.w * rotation.w;

        return !float.IsNaN(rotationMagnitudeSquared) &&
            !float.IsInfinity(rotationMagnitudeSquared) &&
            rotationMagnitudeSquared >= MinRotationSquaredMagnitude &&
            rotationMagnitudeSquared <= MaxRotationSquaredMagnitude;
    }

    private static bool IsFinite(Vector3 value)
    {
        return IsFinite(value.x) && IsFinite(value.y) && IsFinite(value.z);
    }

    private static bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
