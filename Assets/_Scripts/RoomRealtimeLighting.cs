using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Lights one room with realtime lights only (no bake needed): every renderer under <see cref="root"/> stops using
/// the baked lightmap and the baked light probes, so the room is lit by the ambient light plus the realtime lights
/// listed here. Change <see cref="brightness"/> in the Inspector to make the whole room brighter or darker at once.
/// Nothing outside <see cref="root"/> is touched (the lights are spots pointing down whose cones stay inside the room).
/// </summary>
[ExecuteAlways]
public class RoomRealtimeLighting : MonoBehaviour
{
    [Tooltip("The room whose renderers stop using baked light")]
    public Transform root;
    [Tooltip("Realtime lights of this room")]
    public Light[] lights = new Light[0];
    [Tooltip("Intensity of each light at brightness 1")]
    public float baseIntensity = 1.4f;
    [Range(0f, 3f), Tooltip("Overall brightness of the room (1 = default)")]
    public float brightness = 1f;

    readonly List<Renderer> done = new List<Renderer>();

    void OnEnable() { Apply(); }
    void Start() { Apply(); }
    void OnValidate() { SetIntensity(); }

    public void Apply()
    {
        SetIntensity();
        if (!root) return;
        done.Clear();
        foreach (var r in root.GetComponentsInChildren<Renderer>(true))
        {
            if (r is ParticleSystemRenderer || r is LineRenderer || r is TrailRenderer) continue;
            if (r.GetComponentInParent<Canvas>(true)) continue;
            r.lightmapIndex = -1;                                        // no baked lightmap
            r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; // no baked probes: ambient + realtime lights
            done.Add(r);
        }
    }

    void SetIntensity()
    {
        foreach (var l in lights) if (l) l.intensity = baseIntensity * brightness;
    }
}
