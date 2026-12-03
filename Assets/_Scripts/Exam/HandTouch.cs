using System.Collections.Generic;
using BNG;
using UnityEngine;

/// <summary>
/// Where the player's hands are (fingertips + palms, controller or hand tracking) and the "gloves on" look.
/// Gloves: every hand model of BOTH hands turns blue (all hand meshes under the left and right hand anchors,
/// whichever model is showing — controller hands, hand-tracking hands, models switched on later) and goes back
/// to the original materials when the gloves come off.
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
    /// <summary>Glove material used when set (an asset, so it is in the build); otherwise a blue copy of the hand material.</summary>
    public static Material GloveMaterial;
    public static bool GlovesOn { get; private set; }
    public static int GlovedRenderers => original.Count;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { roots.Clear(); rootsAt = 0; original.Clear(); GlovesOn = false; points.Clear(); nextScan = 0; glove = null; GloveMaterial = null; }

    /// <summary>Blue nitrile gloves on both hands (true) or bare hands again (false).</summary>
    public static void SetGloves(bool on)
    {
        if (on == GlovesOn && (!on || original.Count > 0)) { if (on) ApplyGloves(); return; }
        GlovesOn = on;
        if (on) { ApplyGloves(); GloveWatcher.Ensure(); }
        else
        {
            foreach (var kv in original) if (kv.Key) kv.Key.sharedMaterials = kv.Value;
            original.Clear();
        }
    }

    /// <summary>Puts the glove material on every hand mesh that does not have it yet (called again while gloved,
    /// so a hand model that appears later — the other hand, hand tracking starting — is gloved too).</summary>
    public static void ApplyGloves()
    {
        if (!GlovesOn) return;
        foreach (var r in HandRenderers())
        {
            if (!r || original.ContainsKey(r) || r.sharedMaterials.Length == 0) continue;
            var g = Glove(r);
            original[r] = r.sharedMaterials;
            var m = new Material[r.sharedMaterials.Length];
            for (int i = 0; i < m.Length; i++) m[i] = g;
            r.sharedMaterials = m;
        }
        // drop renderers that were destroyed
        var dead = new List<Renderer>();
        foreach (var kv in original) if (!kv.Key) dead.Add(kv.Key);
        foreach (var d in dead) original.Remove(d);
    }

    static Material Glove(Renderer r)
    {
        if (GloveMaterial) return GloveMaterial;
        if (glove == null)
        {
            glove = new Material(r.sharedMaterial) { name = "NitrileGlove" };
            var c = new Color(0.25f, 0.55f, 0.95f);
            glove.color = c;
            if (glove.HasProperty("_BaseColor")) glove.SetColor("_BaseColor", c);
            if (glove.HasProperty("_MainTex")) glove.SetTexture("_MainTex", null);
        }
        return glove;
    }

    /// <summary>Every skinned hand mesh of the player: under any HandController and under the left / right hand anchors
    /// (hand-tracking hands), inactive ones included. Controller models and held objects are left alone.</summary>
    static IEnumerable<Renderer> HandRenderers()
    {
        var seen = new HashSet<Renderer>();
        if (Time.unscaledTime >= rootsAt || roots.Exists(x => x == null))
        {
            rootsAt = Time.unscaledTime + 3f;
            roots.Clear();
            foreach (var hc in Object.FindObjectsByType<HandController>(FindObjectsInactive.Include, FindObjectsSortMode.None)) roots.Add(hc.transform);
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (t.name == "LeftHandAnchor" || t.name == "RightHandAnchor" || t.name.StartsWith("OVRHandPrefab") || t.name.Contains("HandTracking")) roots.Add(t);
        }
        foreach (var root in roots)
            foreach (var r in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (!seen.Add(r)) continue;
                if (IsController(r.transform) || r.GetComponentInParent<Grabbable>(true)) continue;
                yield return r;
            }
    }

    static readonly List<Transform> roots = new List<Transform>();
    static float rootsAt;

    static bool IsController(Transform t)
    {
        for (var p = t; p; p = p.parent)
        {
            var n = p.name;
            if (n.StartsWith("ControllerReferences") || n.Contains("OculusTouch") || n.Contains("_controller") || n.Contains("Robot2") || n.Contains("BodyIK")) return true;
            if (n == "LeftHandAnchor" || n == "RightHandAnchor") break;
        }
        return false;
    }

    /// <summary>Keeps both hands gloved while the gloves are on.</summary>
    class GloveWatcher : MonoBehaviour
    {
        static GloveWatcher inst;
        float next;
        public static void Ensure()
        {
            if (inst) return;
            var go = new GameObject("GloveWatcher") { hideFlags = HideFlags.HideInHierarchy };
            inst = go.AddComponent<GloveWatcher>();
        }
        void Update()
        {
            if (!GlovesOn) return;
            if (Time.unscaledTime < next) return;
            next = Time.unscaledTime + 0.4f;
            ApplyGloves();
        }
    }
}
