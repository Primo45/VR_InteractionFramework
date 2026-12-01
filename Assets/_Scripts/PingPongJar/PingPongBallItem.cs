using UnityEngine;
using BNG;

/// <summary>
/// One grabbable ping-pong ball on the colour table (Scene_06).
/// Remembers its place in the pile so the jar's "หยิบใหม่" button can put it back.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PingPongBallItem : MonoBehaviour
{
    public PingPongSelector.PingPongColor color = PingPongSelector.PingPongColor.White;

    [HideInInspector] public Grabbable grabbable;
    [HideInInspector] public Rigidbody rb;

    Vector3 homePos;
    Quaternion homeRot;
    Transform homeParent;

    public bool IsHeld => grabbable != null && grabbable.BeingHeld;

    /// <summary>Still sitting in its pile (never picked up, or already returned).</summary>
    public bool IsHome => rb != null && rb.isKinematic && (transform.position - homePos).sqrMagnitude < 0.0001f;

    void Awake()
    {
        grabbable = GetComponent<Grabbable>();
        rb = GetComponent<Rigidbody>();
        homeParent = transform.parent;
        homePos = transform.position;
        homeRot = transform.rotation;
    }

    public void ReturnHome()
    {
        if (IsHeld) return;
        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        rb.isKinematic = true;   // piles stay still until a hand picks a ball up again
        if (transform.parent != homeParent) transform.SetParent(homeParent, true);
        transform.SetPositionAndRotation(homePos, homeRot);
    }
}
