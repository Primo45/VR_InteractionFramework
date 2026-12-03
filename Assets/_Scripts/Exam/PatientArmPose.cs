using UnityEngine;

/// <summary>
/// Puts one arm of a (seated) patient in the position an exam needs, on top of the animation:
/// BP = left arm resting forward at heart level on the table, blood draw = right arm stretched out, elbow straight.
/// Blends in/out smoothly; LateUpdate runs after the Animator so the pose wins over the clip.
/// </summary>
[DisallowMultipleComponent]
public class PatientArmPose : MonoBehaviour
{
    public enum Kind { None, RestOnTable, Extended }
    public float blendSpeed = 1.8f;

    Animator an;
    Kind left, right;
    float wL, wR;

    public static PatientArmPose On(GameObject patient)
    {
        if (!patient) return null;
        var p = patient.GetComponent<PatientArmPose>();
        return p ? p : patient.AddComponent<PatientArmPose>();
    }

    public void Set(bool leftArm, Kind k) { if (leftArm) left = k; else right = k; }
    public void Clear() { left = right = Kind.None; }
    public float Weight(bool leftArm) => leftArm ? wL : wR;

    Kind lastL, lastR;

    void Awake() { an = GetComponent<Animator>(); if (!an) an = GetComponentInChildren<Animator>(); }

    void LateUpdate()
    {
        if (!an || !an.isHuman) return;
        wL = Mathf.MoveTowards(wL, left != Kind.None ? 1f : 0f, Time.deltaTime * blendSpeed);
        wR = Mathf.MoveTowards(wR, right != Kind.None ? 1f : 0f, Time.deltaTime * blendSpeed);
        if (left != Kind.None) lastL = left;
        if (right != Kind.None) lastR = right;
        if (wL > 0f) Pose(true, lastL, Smooth(wL));
        if (wR > 0f) Pose(false, lastR, Smooth(wR));
    }

    static float Smooth(float w) => w * w * (3f - 2f * w);

    void Pose(bool isLeft, Kind k, float w)
    {
        var up = an.GetBoneTransform(isLeft ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm);
        var low = an.GetBoneTransform(isLeft ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm);
        var hand = an.GetBoneTransform(isLeft ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand);
        if (!up || !low || !hand) return;
        Vector3 fwd = transform.forward; fwd.y = 0f; fwd.Normalize();
        Vector3 outward = Vector3.Cross(Vector3.up, fwd) * (isLeft ? -1f : 1f);
        Vector3 dUp, dLow;
        if (k == Kind.RestOnTable)        // elbow by the side, forearm forward and level (heart height)
        {
            dUp = (fwd * 0.35f + Vector3.down * 0.9f + outward * 0.22f).normalized;
            dLow = (fwd * 0.95f + Vector3.down * 0.05f + outward * 0.18f).normalized;
        }
        else                              // arm stretched out, slightly down, elbow straight (antecubital fossa up)
        {
            dUp = (fwd * 0.75f + Vector3.down * 0.55f + outward * 0.32f).normalized;
            dLow = (fwd * 0.82f + Vector3.down * 0.42f + outward * 0.3f).normalized;
        }
        Aim(up, low.position - up.position, dUp, w);
        Aim(low, hand.position - low.position, dLow, w);
    }

    static void Aim(Transform bone, Vector3 cur, Vector3 want, float w)
    {
        if (cur.sqrMagnitude < 1e-6f) return;
        var q = Quaternion.FromToRotation(cur.normalized, want);
        bone.rotation = Quaternion.Slerp(Quaternion.identity, q, w) * bone.rotation;
    }

    /// <summary>Inside of the elbow (where blood is drawn) of the given arm.</summary>
    public Vector3 ElbowPoint(bool isLeft)
    {
        if (!an) return transform.position;
        var low = an.GetBoneTransform(isLeft ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm);
        var hand = an.GetBoneTransform(isLeft ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand);
        if (!low || !hand) return transform.position;
        return Vector3.Lerp(low.position, hand.position, 0.18f);
    }
}
