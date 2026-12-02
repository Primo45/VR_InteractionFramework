using UnityEngine;
using BNG;

/// <summary>
/// One pickable item (3อ. 3ส. tables and post-its). Rests until grabbed; when released over the crate
/// the crate takes it and arranges it inside; taken out again it gets its normal size back.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class HealthChoiceItem : MonoBehaviour
{
    public string key;
    [HideInInspector] public Grabbable grabbable;
    [HideInInspector] public Rigidbody rb;
    [System.NonSerialized] public HealthChoiceCrate inCrate;

    Vector3 homePos; Quaternion homeRot; Transform homeParent;
    [System.NonSerialized] public Vector3 homeLocalScale, homeLossyScale;
    [System.NonSerialized] public Quaternion homeWorldRot;
    float floorY, catchWindow; bool wasHeld;

    public bool IsHeld => grabbable != null && grabbable.BeingHeld;

    void Awake()
    {
        grabbable = GetComponent<Grabbable>();
        rb = GetComponent<Rigidbody>();
        if (string.IsNullOrEmpty(key)) key = name;
        homeParent = transform.parent; homePos = transform.position; homeRot = transform.rotation;
        homeWorldRot = homeRot; homeLocalScale = transform.localScale; homeLossyScale = transform.lossyScale;
        floorY = homePos.y - 2.2f;
    }

    void Update()
    {
        bool held = IsHeld;
        if (held && !wasHeld && inCrate) inCrate.Remove(this);          // taken out of the crate
        if (!held && wasHeld) catchWindow = 1.5f;                       // just released: give the crate a chance
        if (catchWindow > 0f)
        {
            catchWindow -= Time.deltaTime;
            if (!inCrate && HealthChoiceCrate.Instance && HealthChoiceCrate.Instance.TryAccept(this)) catchWindow = 0f;
        }
        wasHeld = held;
        if (!held && !inCrate && transform.position.y < floorY) ReturnHome();
    }

    public void RestoreSize()
    {
        transform.SetParent(homeParent, true);
        transform.localScale = homeLocalScale;
    }

    public void ReturnHome()
    {
        if (IsHeld) return;
        if (inCrate) inCrate.Remove(this);
        if (!rb.isKinematic) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; }
        rb.isKinematic = true;
        RestoreSize();
        transform.SetPositionAndRotation(homePos, homeRot);
    }

    public void Lock()
    {
        if (grabbable == null) return;
        if (IsHeld) grabbable.DropItem(true, true);
        grabbable.enabled = false;
    }
}
