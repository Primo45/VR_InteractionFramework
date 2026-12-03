using System.Collections.Generic;
using BNG;
using UnityEngine;

/// <summary>
/// Where the player's hands are (fingertips + palms, controller or hand tracking) and the "gloves on" look.
/// </summary>
public static class HandTouch
{
    static readonly List<Transform> points = new List<Transform>();
    static float nextScan;

    public static List<Transform> Points
    {
        get
        {
            if (Time.unscaledTime >= nextScan || points.Exists(p => p == null))
            {
                nextScan = Time.unscaledTime + 2f;
                points.Clear();
                foreach (var t in Object.FindObjectsByType<UITrigger>(FindObjectsSortMode.None)) points.Add(t.transform);
                foreach (var g in Object.FindObjectsByType<Grabber>(FindObjectsSortMode.None)) points.Add(g.transform);
            }
            return points;
        }
    }

    /// <summary>A fingertip or palm within r metres of p.</summary>
    public static bool Within(Vector3 p, float r)
    {
        foreach (var t in Points) if (t && t.gameObject.activeInHierarchy && (t.position - p).sqrMagnitude < r * r) return true;
        return false;
    }

    // ---------------------------------------------------------------- gloves
    static readonly Dictionary<Renderer, Material[]> original = new Dictionary<Renderer, Material[]>();
    static Material glove;
    public static bool GlovesOn { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { original.Clear(); GlovesOn = false; points.Clear(); nextScan = 0; }

    /// <summary>Blue nitrile gloves on the player's hand models (true) or bare hands again (false).</summary>
    public static void SetGloves(bool on)
    {
        if (on == GlovesOn) return;
        GlovesOn = on;
        if (on)
        {
            original.Clear();
            foreach (var hc in Object.FindObjectsByType<HandController>(FindObjectsSortMode.None))
                foreach (var r in hc.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    if (original.ContainsKey(r) || r.sharedMaterials.Length == 0) continue;
                    original[r] = r.sharedMaterials;
                    if (glove == null)
                    {
                        glove = new Material(r.sharedMaterial) { name = "NitrileGlove" };
                        glove.color = new Color(0.25f, 0.55f, 0.95f);
                        if (glove.HasProperty("_BaseColor")) glove.SetColor("_BaseColor", new Color(0.25f, 0.55f, 0.95f));
                        if (glove.HasProperty("_MainTex")) glove.SetTexture("_MainTex", null);
                    }
                    var m = new Material[r.sharedMaterials.Length];
                    for (int i = 0; i < m.Length; i++) m[i] = glove;
                    r.sharedMaterials = m;
                }
        }
        else
        {
            foreach (var kv in original) if (kv.Key) kv.Key.sharedMaterials = kv.Value;
            original.Clear();
        }
    }
}
