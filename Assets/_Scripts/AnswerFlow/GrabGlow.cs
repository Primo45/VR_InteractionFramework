using System.Collections.Generic;
using BNG;
using UnityEngine;

/// <summary>
/// Glows (emission) while a hand is near enough to grab this object or the laser is aiming at it,
/// so the player sees which ball / item the system has detected.
/// </summary>
public class GrabGlow : GrabbableEvents
{
    public Color glowColor = new Color(0.65f, 0.62f, 0.45f);
    public float pulseSpeed = 6f;

    static readonly Dictionary<Material, Material> cache = new Dictionary<Material, Material>();
    Renderer[] rends; Material[][] orig, lit;
    int nearHands, remoteHands;
    bool on;

    protected override void Awake()
    {
        base.Awake();
        rends = GetComponentsInChildren<Renderer>(true);
        orig = new Material[rends.Length][]; lit = new Material[rends.Length][];
        for (int i = 0; i < rends.Length; i++)
        {
            orig[i] = rends[i].sharedMaterials;
            lit[i] = new Material[orig[i].Length];
            for (int m = 0; m < orig[i].Length; m++) lit[i][m] = GlowOf(orig[i][m]);
        }
    }

    Material GlowOf(Material src)
    {
        if (src == null) return null;
        if (cache.TryGetValue(src, out var g) && g) return g;
        g = new Material(src) { name = src.name + "_Glow" };
        if (g.HasProperty("_EmissionColor"))
        {
            g.EnableKeyword("_EMISSION");
            g.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            if (g.HasProperty("_MainTex") && g.HasProperty("_EmissionMap")) g.SetTexture("_EmissionMap", g.GetTexture("_MainTex"));
            g.SetColor("_EmissionColor", glowColor);
        }
        cache[src] = g;
        return g;
    }

    void Set(bool v)
    {
        if (v == on) return;
        on = v;
        for (int i = 0; i < rends.Length; i++) if (rends[i]) rends[i].sharedMaterials = v ? lit[i] : orig[i];
    }

    void Update()
    {
        bool want = (nearHands > 0 || remoteHands > 0) && grab != null && grab.enabled && !grab.BeingHeld;
        Set(want);
        if (on)
        {
            float k = 0.75f + 0.25f * Mathf.Sin(Time.time * pulseSpeed);
            for (int i = 0; i < lit.Length; i++)
                foreach (var m in lit[i]) if (m && m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", glowColor * k);
        }
    }

    void OnDisable() { nearHands = remoteHands = 0; Set(false); }

    public override void OnGrab(Grabber grabber) { nearHands = remoteHands = 0; Set(false); }
    public override void OnBecomesClosestGrabbable(ControllerHand h) { nearHands++; }
    public override void OnNoLongerClosestGrabbable(ControllerHand h) { nearHands = Mathf.Max(0, nearHands - 1); }
    public override void OnBecomesClosestRemoteGrabbable(ControllerHand h) { remoteHands++; }
    public override void OnNoLongerClosestRemoteGrabbable(ControllerHand h) { remoteHands = Mathf.Max(0, remoteHands - 1); }
}
