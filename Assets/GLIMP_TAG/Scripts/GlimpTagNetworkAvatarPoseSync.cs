using System;
using Unity.Netcode;
using UnityEngine;

/// <summary>
/// Compact pose snapshot for the remote head and hands.
/// The owner writes one snapshot at a throttled rate; all peers read it.
/// Positions and rotations are local to the player root.
/// </summary>
public struct GlimpTagAvatarPoseSnapshot : INetworkSerializable, IEquatable<GlimpTagAvatarPoseSnapshot>
{
    public bool IsValid;
    public bool LeftHandTracked;
    public bool RightHandTracked;
    public uint Sequence;
    public Vector3 HeadPosition;
    public Quaternion HeadRotation;
    public Vector3 LeftHandPosition;
    public Quaternion LeftHandRotation;
    public Vector3 RightHandPosition;
    public Quaternion RightHandRotation;

    public static GlimpTagAvatarPoseSnapshot Identity
    {
        get
        {
            return new GlimpTagAvatarPoseSnapshot
            {
                IsValid = false,
                LeftHandTracked = false,
                RightHandTracked = false,
                HeadRotation = Quaternion.identity,
                LeftHandRotation = Quaternion.identity,
                RightHandRotation = Quaternion.identity
            };
        }
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref IsValid);
        serializer.SerializeValue(ref LeftHandTracked);
        serializer.SerializeValue(ref RightHandTracked);
        serializer.SerializeValue(ref Sequence);
        serializer.SerializeValue(ref HeadPosition);
        serializer.SerializeValue(ref HeadRotation);
        serializer.SerializeValue(ref LeftHandPosition);
        serializer.SerializeValue(ref LeftHandRotation);
        serializer.SerializeValue(ref RightHandPosition);
        serializer.SerializeValue(ref RightHandRotation);
    }

    public bool Equals(GlimpTagAvatarPoseSnapshot other)
    {
        return IsValid == other.IsValid &&
            LeftHandTracked == other.LeftHandTracked &&
            RightHandTracked == other.RightHandTracked &&
            Sequence == other.Sequence &&
            HeadPosition.Equals(other.HeadPosition) &&
            HeadRotation.Equals(other.HeadRotation) &&
            LeftHandPosition.Equals(other.LeftHandPosition) &&
            LeftHandRotation.Equals(other.LeftHandRotation) &&
            RightHandPosition.Equals(other.RightHandPosition) &&
            RightHandRotation.Equals(other.RightHandRotation);
    }

    public override bool Equals(object obj)
    {
        return obj is GlimpTagAvatarPoseSnapshot other && Equals(other);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int hash = IsValid ? 1 : 0;
            hash = (hash * 31) + (LeftHandTracked ? 1 : 0);
            hash = (hash * 31) + (RightHandTracked ? 1 : 0);
            hash = (hash * 31) + Sequence.GetHashCode();
            hash = (hash * 31) + HeadPosition.GetHashCode();
            hash = (hash * 31) + HeadRotation.GetHashCode();
            hash = (hash * 31) + LeftHandPosition.GetHashCode();
            hash = (hash * 31) + LeftHandRotation.GetHashCode();
            hash = (hash * 31) + RightHandPosition.GetHashCode();
            hash = (hash * 31) + RightHandRotation.GetHashCode();
            return hash;
        }
    }
}

/// <summary>
/// Owner-driven head/hand pose replication for a network player prefab.
/// Attach to the same root NetworkObject as GlimpTagNetworkPlayer.
/// </summary>
public sealed class GlimpTagNetworkAvatarPoseSync : NetworkBehaviour
{
    // Reject malformed tracking samples before they can poison remote transforms or tag checks.
    private const float MaxHeadLocalDistanceSquared = 9f;
    private const float MaxHandLocalDistanceSquared = 16f;
    [Header("Owner tracking sources")]
    [SerializeField] private Transform headSource;
    [SerializeField] private Transform leftHandSource;
    [SerializeField] private Transform rightHandSource;

    [Header("Remote visual targets")]
    [SerializeField] private Transform remoteHead;
    [SerializeField] private Transform remoteLeftHand;
    [SerializeField] private Transform remoteRightHand;

    [Header("Network tuning")]
    [SerializeField, Range(5f, 30f)] private float sendRate = 20f;
    [SerializeField, Min(1f)] private float remoteSmoothing = 18f;

    public NetworkVariable<GlimpTagAvatarPoseSnapshot> AvatarPose =
        new NetworkVariable<GlimpTagAvatarPoseSnapshot>(
            GlimpTagAvatarPoseSnapshot.Identity,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Owner);

    private GlimpTagAvatarPoseSnapshot targetPose;
    private bool hasRemotePose;
    private float nextSendTime;
    private uint poseSequence;
    private float lastPoseReceivedAt = float.NegativeInfinity;

    /// <summary>
    /// Returns true only on the server when a valid owner pose arrived recently.
    /// Age is measured using server receipt time, not an untrusted client clock.
    /// </summary>
    public bool HasFreshPose(float maxAgeSeconds)
    {
        if (!IsServer || !IsSpawned || !IsSanePose(AvatarPose.Value) ||
            float.IsNegativeInfinity(lastPoseReceivedAt))
            return false;

        return Time.unscaledTime - lastPoseReceivedAt <= Mathf.Max(0.1f, maxAgeSeconds);
    }

    public void Configure(
        Transform head,
        Transform leftHand,
        Transform rightHand,
        Transform remoteHeadTarget,
        Transform remoteLeftHandTarget,
        Transform remoteRightHandTarget)
    {
        headSource = head;
        leftHandSource = leftHand;
        rightHandSource = rightHand;
        remoteHead = remoteHeadTarget;
        remoteLeftHand = remoteLeftHandTarget;
        remoteRightHand = remoteRightHandTarget;
    }

    public override void OnNetworkSpawn()
    {
        AvatarPose.OnValueChanged += OnAvatarPoseChanged;

        if (IsServer && IsSanePose(AvatarPose.Value))
            lastPoseReceivedAt = Time.unscaledTime;

        if (IsOwner)
        {
            // Do not publish prefab-default hand positions before the first XR tracking update.
            AvatarPose.Value = CapturePose(false);
            if (IsServer && IsSanePose(AvatarPose.Value))
                lastPoseReceivedAt = Time.unscaledTime;
            nextSendTime = Time.unscaledTime + 1f / Mathf.Max(1f, sendRate);
        }
        else
        {
            SetTargetActive(remoteLeftHand, false);
            SetTargetActive(remoteRightHand, false);
        }

        if (!IsOwner && IsSanePose(AvatarPose.Value))
        {
            targetPose = AvatarPose.Value;
            hasRemotePose = true;
            ApplyPoseImmediately(targetPose);
        }
    }

    public override void OnNetworkDespawn()
    {
        AvatarPose.OnValueChanged -= OnAvatarPoseChanged;
    }

    private void LateUpdate()
    {
        if (!IsSpawned)
            return;

        if (IsOwner)
        {
            if (Time.unscaledTime >= nextSendTime)
            {
                AvatarPose.Value = CapturePose(true);
                nextSendTime = Time.unscaledTime + 1f / Mathf.Max(1f, sendRate);
            }
            return;
        }

        if (!hasRemotePose)
            return;

        float blend = 1f - Mathf.Exp(-remoteSmoothing * Time.unscaledDeltaTime);
        SmoothTransform(remoteHead, targetPose.HeadPosition, targetPose.HeadRotation, blend);

        SetTargetActive(remoteLeftHand, targetPose.LeftHandTracked);
        SetTargetActive(remoteRightHand, targetPose.RightHandTracked);
        if (targetPose.LeftHandTracked)
            SmoothTransform(remoteLeftHand, targetPose.LeftHandPosition, targetPose.LeftHandRotation, blend);
        if (targetPose.RightHandTracked)
            SmoothTransform(remoteRightHand, targetPose.RightHandPosition, targetPose.RightHandRotation, blend);
    }

    private GlimpTagAvatarPoseSnapshot CapturePose(bool includeHandTracking)
    {
        if (headSource == null)
            return GlimpTagAvatarPoseSnapshot.Identity;

        Vector3 headPosition = transform.InverseTransformPoint(headSource.position);
        Quaternion inverseRootRotation = Quaternion.Inverse(transform.rotation);
        Quaternion headRotation = inverseRootRotation * headSource.rotation;

        // XR providers can briefly report invalid transforms during tracking loss.
        // Never publish NaN, Infinity, or a wildly displaced head sample.
        if (!IsFinite(headPosition) ||
            headPosition.sqrMagnitude > MaxHeadLocalDistanceSquared ||
            !IsFiniteRotation(headRotation))
            return GlimpTagAvatarPoseSnapshot.Identity;

        headRotation = headRotation.normalized;

        bool leftTracked = includeHandTracking && leftHandSource != null &&
            leftHandSource.gameObject.activeInHierarchy;
        bool rightTracked = includeHandTracking && rightHandSource != null &&
            rightHandSource.gameObject.activeInHierarchy;

        Vector3 leftHandPosition = Vector3.zero;
        Quaternion leftHandRotation = Quaternion.identity;
        if (leftTracked)
        {
            leftHandPosition = transform.InverseTransformPoint(leftHandSource.position);
            leftHandRotation = inverseRootRotation * leftHandSource.rotation;
            leftTracked = IsFinite(leftHandPosition) &&
                leftHandPosition.sqrMagnitude <= MaxHandLocalDistanceSquared &&
                IsFiniteRotation(leftHandRotation);

            if (leftTracked)
                leftHandRotation = leftHandRotation.normalized;
            else
            {
                leftHandPosition = Vector3.zero;
                leftHandRotation = Quaternion.identity;
            }
        }

        Vector3 rightHandPosition = Vector3.zero;
        Quaternion rightHandRotation = Quaternion.identity;
        if (rightTracked)
        {
            rightHandPosition = transform.InverseTransformPoint(rightHandSource.position);
            rightHandRotation = inverseRootRotation * rightHandSource.rotation;
            rightTracked = IsFinite(rightHandPosition) &&
                rightHandPosition.sqrMagnitude <= MaxHandLocalDistanceSquared &&
                IsFiniteRotation(rightHandRotation);

            if (rightTracked)
                rightHandRotation = rightHandRotation.normalized;
            else
            {
                rightHandPosition = Vector3.zero;
                rightHandRotation = Quaternion.identity;
            }
        }

        uint sequence = unchecked(++poseSequence);
        return new GlimpTagAvatarPoseSnapshot
        {
            IsValid = true,
            Sequence = sequence,
            LeftHandTracked = leftTracked,
            RightHandTracked = rightTracked,
            HeadPosition = headPosition,
            HeadRotation = headRotation,
            LeftHandPosition = leftHandPosition,
            LeftHandRotation = leftHandRotation,
            RightHandPosition = rightHandPosition,
            RightHandRotation = rightHandRotation
        };
    }

    private void OnAvatarPoseChanged(
        GlimpTagAvatarPoseSnapshot previous,
        GlimpTagAvatarPoseSnapshot current)
    {
        bool sane = IsSanePose(current);
        if (IsServer && current.Sequence != previous.Sequence)
            lastPoseReceivedAt = sane ? Time.unscaledTime : float.NegativeInfinity;

        if (IsOwner)
            return;

        if (!sane)
        {
            hasRemotePose = false;
            SetTargetActive(remoteLeftHand, false);
            SetTargetActive(remoteRightHand, false);
            return;
        }

        targetPose = current;
        hasRemotePose = true;
        SetTargetActive(remoteLeftHand, current.LeftHandTracked);
        SetTargetActive(remoteRightHand, current.RightHandTracked);
    }

    private static bool IsSanePose(GlimpTagAvatarPoseSnapshot pose)
    {
        if (!pose.IsValid ||
            !IsFinite(pose.HeadPosition) ||
            pose.HeadPosition.sqrMagnitude > MaxHeadLocalDistanceSquared ||
            !IsFiniteRotation(pose.HeadRotation))
            return false;

        if (pose.LeftHandTracked &&
            (!IsFinite(pose.LeftHandPosition) ||
             pose.LeftHandPosition.sqrMagnitude > MaxHandLocalDistanceSquared ||
             !IsFiniteRotation(pose.LeftHandRotation)))
            return false;

        if (pose.RightHandTracked &&
            (!IsFinite(pose.RightHandPosition) ||
             pose.RightHandPosition.sqrMagnitude > MaxHandLocalDistanceSquared ||
             !IsFiniteRotation(pose.RightHandRotation)))
            return false;

        return true;
    }

    private static bool IsFinite(Vector3 value)
    {
        return IsFinite(value.x) && IsFinite(value.y) && IsFinite(value.z);
    }

    private static bool IsFinite(Quaternion value)
    {
        return IsFinite(value.x) && IsFinite(value.y) &&
            IsFinite(value.z) && IsFinite(value.w);
    }

    private static bool IsFiniteRotation(Quaternion value)
    {
        if (!IsFinite(value))
            return false;

        float squaredMagnitude = value.x * value.x + value.y * value.y +
            value.z * value.z + value.w * value.w;
        return IsFinite(squaredMagnitude) &&
            squaredMagnitude >= 0.25f && squaredMagnitude <= 4f;
    }

    private static bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }

    private void ApplyPoseImmediately(GlimpTagAvatarPoseSnapshot pose)
    {
        SetTransform(remoteHead, pose.HeadPosition, pose.HeadRotation);
        SetTargetActive(remoteLeftHand, pose.LeftHandTracked);
        SetTargetActive(remoteRightHand, pose.RightHandTracked);
        if (pose.LeftHandTracked)
            SetTransform(remoteLeftHand, pose.LeftHandPosition, pose.LeftHandRotation);
        if (pose.RightHandTracked)
            SetTransform(remoteRightHand, pose.RightHandPosition, pose.RightHandRotation);
    }

    private static void SmoothTransform(
        Transform target,
        Vector3 position,
        Quaternion rotation,
        float blend)
    {
        if (target == null)
            return;

        target.localPosition = Vector3.Lerp(target.localPosition, position, blend);
        target.localRotation = Quaternion.Slerp(target.localRotation, rotation, blend);
    }

    private static void SetTargetActive(Transform target, bool active)
    {
        if (target != null && target.gameObject.activeSelf != active)
            target.gameObject.SetActive(active);
    }

    private static void SetTransform(Transform target, Vector3 position, Quaternion rotation)
    {
        if (target == null)
            return;

        target.localPosition = position;
        target.localRotation = rotation;
    }
}
