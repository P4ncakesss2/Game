using Godot;
using System.Collections.Generic;

public partial class LookModifier : SkeletonModifier3D
{
    private Godot.Collections.Dictionary<string, Vector2> _lookBones     = new();
    private Godot.Collections.Dictionary<string, Vector2> _headLookBones = new();

    private readonly Dictionary<string, int>     _lookBoneIndices     = new();
    private readonly Dictionary<string, int>     _headLookBoneIndices = new();
    private readonly Dictionary<int, Quaternion> _restPoses           = new();

    private Vector2 _lookDirection;
    private Vector2 _headLookDirection;

    public void Init(
        Godot.Collections.Dictionary<string, Vector2> lookBones,
        Godot.Collections.Dictionary<string, Vector2> headLookBones)
    {
        _lookBones     = lookBones;
        _headLookBones = headLookBones;

        Skeleton3D sk = GetSkeleton();
        if (sk == null) return;

        CacheBoneIndices(sk, _lookBones,     _lookBoneIndices);
        CacheBoneIndices(sk, _headLookBones, _headLookBoneIndices);
        CacheRestPoses(sk, _lookBoneIndices);
        CacheRestPoses(sk, _headLookBoneIndices);
    }
    public override void _ProcessModificationWithDelta(double delta)
    {
        Skeleton3D sk = GetSkeleton();
        if (sk == null) return;

        ApplyBones(sk, _lookBoneIndices,     _lookBones,     _lookDirection,     pitchOnly: true);
        ApplyBones(sk, _headLookBoneIndices, _headLookBones, _headLookDirection, pitchOnly: false);
    }

    public void SetLookDirection(Vector2 dir)     => _lookDirection     = dir;
    public void SetHeadLookDirection(Vector2 dir) => _headLookDirection = dir;

    private void CacheBoneIndices(
        Skeleton3D sk,
        Godot.Collections.Dictionary<string, Vector2> weights,
        Dictionary<string, int> cache)
    {
        foreach (string boneName in weights.Keys)
        {
            int idx = sk.FindBone(boneName);
            if (idx == -1) GD.PrintErr($"[LookModifier] Bone '{boneName}' not found.");
            else           cache[boneName] = idx;
        }
    }

    private void CacheRestPoses(Skeleton3D sk, Dictionary<string, int> indices)
    {
        foreach (int idx in indices.Values)
            if (!_restPoses.ContainsKey(idx))
                _restPoses[idx] = sk.GetBoneRest(idx).Basis.GetRotationQuaternion();
    }

    private void ApplyBones(
        Skeleton3D sk,
        Dictionary<string, int> indices,
        Godot.Collections.Dictionary<string, Vector2> weights,
        Vector2 direction,
        bool pitchOnly)
    {
        foreach (var (boneName, boneIdx) in indices)
        {
            Vector2    w      = weights[boneName];
            Quaternion pitch  = Quaternion.FromEuler(new Vector3(direction.Y * w.Y, 0f, 0f));
            Quaternion offset = pitchOnly
                ? pitch
                : Quaternion.FromEuler(new Vector3(0f, direction.X * w.X, 0f)) * pitch;

            Quaternion scaledOffset = Quaternion.Identity.Slerp(offset, Influence);
            Quaternion animated     = sk.GetBonePoseRotation(boneIdx);
            sk.SetBonePoseRotation(boneIdx, animated * scaledOffset);
        }
    }
}