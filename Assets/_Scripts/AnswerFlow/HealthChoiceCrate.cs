using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// One of the two crates on the centre table: "ควรทำ" (kind Good) and "ไม่ควรทำ" (kind Bad). Its transform is the inner bottom centre (x = width, z = depth, y up).
/// Items released over it are taken in, made still, scaled to fit and arranged in a tidy grid
/// (up to 3 layers), so nothing floats, pokes through the walls or sticks out of the crate.
/// </summary>
public class HealthChoiceCrate : MonoBehaviour
{
    public enum Kind { Good, Bad }
    public static HealthChoiceCrate Instance { get; private set; }       // the "ควรทำ" crate
    public static readonly List<HealthChoiceCrate> All = new List<HealthChoiceCrate>();
    public Kind kind = Kind.Good;
    public float width = 0.6f, depth = 0.5f, height = 0.3f;   // inner size (m)
    public float catchMargin = 0.12f, catchAbove = 0.5f;
    public bool locked;

    readonly List<HealthChoiceItem> items = new List<HealthChoiceItem>();
    public List<HealthChoiceItem> Items => new List<HealthChoiceItem>(items);

    void OnEnable() { if (!All.Contains(this)) All.Add(this); if (kind == Kind.Good || Instance == null) Instance = this; }
    void OnDisable() { All.Remove(this); if (Instance == this) Instance = All.Find(c => c.kind == Kind.Good); }

    /// <summary>Gives a just-released item to the crate it is over (nearest one first).</summary>
    public static bool TryCatch(HealthChoiceItem it)
    {
        if (it == null) return false;
        var c = it.GetComponent<Collider>();
        Vector3 p = c ? c.bounds.center : it.transform.position;
        var order = new List<HealthChoiceCrate>(All);
        order.Sort((a, b) => Flat(a.transform.position - p).CompareTo(Flat(b.transform.position - p)));
        foreach (var cr in order) if (cr && cr.TryAccept(it)) return true;
        return false;
    }

    static float Flat(Vector3 v) { v.y = 0; return v.sqrMagnitude; }

    public bool Contains(Vector3 worldPoint, float margin)
    {
        Vector3 p = transform.InverseTransformPoint(worldPoint);
        return Mathf.Abs(p.x) <= width / 2 + margin && Mathf.Abs(p.z) <= depth / 2 + margin && p.y >= -0.06f && p.y <= height + catchAbove;
    }

    public bool TryAccept(HealthChoiceItem it)
    {
        if (locked || it == null || items.Contains(it)) return false;
        var c = it.GetComponent<Collider>();
        Vector3 p = transform.InverseTransformPoint(c ? c.bounds.center : it.transform.position);
        if (Mathf.Abs(p.x) > width / 2 + catchMargin || Mathf.Abs(p.z) > depth / 2 + catchMargin) return false;
        if (p.y < -0.06f || p.y > height + catchAbove) return false;
        if (!it.rb.isKinematic) { it.rb.linearVelocity = Vector3.zero; it.rb.angularVelocity = Vector3.zero; }
        it.rb.isKinematic = true;
        it.inCrate = this;
        it.transform.SetParent(transform, true);
        items.Add(it);
        Relayout();
        return true;
    }

    public void Remove(HealthChoiceItem it)
    {
        if (!items.Remove(it)) return;
        it.inCrate = null;
        it.RestoreSize();
        Relayout();
    }

    void Relayout()
    {
        int n = items.Count;
        if (n == 0) return;
        // choose the grid (cols x rows x layers) that gives the biggest cell
        int bc = 1, br = 1, bl = 1; float best = -1f;
        for (int L = 1; L <= 3; L++)
        {
            int per = Mathf.CeilToInt(n / (float)L);
            int cols = Mathf.Max(1, Mathf.CeilToInt(Mathf.Sqrt(per * width / depth)));
            int rows = Mathf.CeilToInt(per / (float)cols);
            float s = Mathf.Min(width / cols, depth / rows, height / L * 1.4f);
            if (s > best + 1e-4f) { best = s; bc = cols; br = rows; bl = L; }
        }
        int perLayer = bc * br;
        float cw = width / bc, cd = depth / br, lh = height / bl;
        for (int i = 0; i < n; i++)
        {
            var it = items[i];
            int layer = i / perLayer, idx = i % perLayer, col = idx % bc, row = idx / bc;
            Vector3 cell = new Vector3(-width / 2 + (col + 0.5f) * cw, layer * lh, -depth / 2 + (row + 0.5f) * cd);
            Place(it, cell, cw * 0.86f, cd * 0.86f, lh * 0.92f);
        }
    }

    void Place(HealthChoiceItem it, Vector3 cell, float maxW, float maxD, float maxH)
    {
        var t = it.transform;
        // upright as on its table; thin flat things (post-its, signs) lie flat
        t.rotation = it.homeWorldRot;
        SetWorldScale(t, it.homeLossyScale);
        var b = Bounds(t);
        float thin = Mathf.Min(b.size.x, b.size.z);
        if (thin < 0.035f && b.size.y > 2.5f * thin)
        {
            Vector3 axis = b.size.x < b.size.z ? Vector3.right : Vector3.forward;
            t.rotation = Quaternion.FromToRotation(axis, Vector3.up) * t.rotation;
        }
        b = Bounds(t);
        Vector3 sz = transform.InverseTransformVector(b.size);
        sz = new Vector3(Mathf.Abs(sz.x), Mathf.Abs(sz.y), Mathf.Abs(sz.z));
        float f = Mathf.Min(1f, maxW / Mathf.Max(sz.x, 1e-3f), maxD / Mathf.Max(sz.z, 1e-3f), maxH / Mathf.Max(sz.y, 1e-3f));
        SetWorldScale(t, it.homeLossyScale * f);
        b = Bounds(t);
        Vector3 want = transform.TransformPoint(cell);
        t.position += new Vector3(want.x - b.center.x, want.y - b.min.y + 0.002f, want.z - b.center.z);
    }

    static void SetWorldScale(Transform t, Vector3 world)
    {
        var p = t.parent ? t.parent.lossyScale : Vector3.one;
        t.localScale = new Vector3(world.x / p.x, world.y / p.y, world.z / p.z);
    }

    static Bounds Bounds(Transform t)
    {
        var rs = t.GetComponentsInChildren<Renderer>();
        var b = rs.Length > 0 ? rs[0].bounds : new Bounds(t.position, Vector3.one * 0.05f);
        for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
        return b;
    }
}
