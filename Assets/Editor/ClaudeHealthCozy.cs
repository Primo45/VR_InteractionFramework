// Scene 05: the 3อ. 3ลด room (HealthChoice_Room) — softer, dimmer, warmer light ("cozy"), then re-bake.
// Only the lights under HealthChoice_Room change. Ambient, the sun and the ping-pong room's lights are not touched.
// Menu: Tools > Claude > Health room: cozy light + bake (Scene 05)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeHealthCozy
{
    const string Scene05 = "Assets/_Scenes/Scene_05_SelectPingPong.unity";
    const string Scene04 = "Assets/_Scenes/Scene_04_PhysicalExam.unity";
    static string OutDir => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");

    static readonly Color WarmPanel = new Color(1f, 0.86f, 0.70f);   // ~3200 K
    static readonly Color WarmPoint = new Color(1f, 0.80f, 0.60f);   // ~2800 K, lamp-like

    [MenuItem("Tools/Claude/Health room: cozy light + bake (Scene 05)")]
    static void Run()
    {
        if (Application.isPlaying) { Debug.LogWarning("Stop Play mode first"); return; }
        var log = new StringBuilder("# Health room: cozy light (Scene 05)\n\n");
        Directory.CreateDirectory(OutDir);
        EditorSceneManager.SaveOpenScenes();
        var scene = EditorSceneManager.OpenScene(Scene05, OpenSceneMode.Single);
        var room = GameObject.Find("HealthChoice_Room");
        var rig = GameObject.Find("XR Rig Advanced");
        if (!room) { log.AppendLine("- HealthChoice_Room missing"); Write(log); return; }
        Capture("cozy_before.png", room, rig);
        CapturePingPong("cozy_pingpong_before.png", rig);
        foreach (var l in room.GetComponentsInChildren<Light>(true))
        {
            if (rig && l.transform.IsChildOf(rig.transform)) continue;
            float i0 = l.intensity; var c0 = l.color;
            Undo.RecordObject(l, "cozy");
            if (l.type == LightType.Rectangle) { l.intensity = 3.0f; l.color = WarmPanel; }          // was 4.0 (fixed values: running again does not dim further)
            else if (l.type == LightType.Point) { l.intensity = 0.36f; l.color = WarmPoint; }        // was 0.45
            else if (l.type == LightType.Spot) { l.intensity = i0 * 0.7f; l.color = WarmPoint; }
            else continue;
            EditorUtility.SetDirty(l);
            log.AppendLine($"- {l.transform.parent?.name}/{l.name} {l.type} {l.lightmapBakeType}: {i0:F2} → {l.intensity:F2}, colour {c0} → {l.color}");
        }
        log.AppendLine($"- ambient / sun / ping-pong room lights unchanged (ambient sky {RenderSettings.ambientSkyColor})");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        var rigLights = new List<Light>();
        if (rig) foreach (var l in rig.GetComponentsInChildren<Light>(true)) if (l.enabled) { rigLights.Add(l); l.enabled = false; }
        var t0 = System.DateTime.Now;
        bool ok = Lightmapping.Bake();
        foreach (var l in rigLights) if (l) l.enabled = true;
        log.AppendLine($"- bake ok={ok} in {(System.DateTime.Now - t0).TotalSeconds:F0}s, lightmaps {LightmapSettings.lightmaps.Length}");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Capture("cozy_after.png", room, rig);
        CapturePingPong("cozy_pingpong_after.png", rig);
        Write(log);
        EditorSceneManager.OpenScene(Scene04, OpenSceneMode.Single);
    }

    static void Capture(string file, GameObject room, GameObject rig)
    {
        try
        {
            var centre = room.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Table_00_Center_Crate");
            if (!centre) return;
            var rs = centre.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            var fwd = centre.Find("AF_CrateColliders") ? centre.Find("AF_CrateColliders").forward : centre.forward;
            var eye = new Vector3(b.center.x, b.min.y + 1.6f, b.center.z) - fwd * 2.2f;
            ClaudeSceneCapture.Capture(Path.Combine(OutDir, file), eye, Quaternion.LookRotation(new Vector3(b.center.x, b.max.y, b.center.z) + fwd * 1.5f - eye), 80f, rig);
        }
        catch (System.Exception e) { Debug.LogWarning("capture " + file + " " + e.Message); }
    }

    static void CapturePingPong(string file, GameObject rig)
    {
        try
        {
            var lights = GameObject.Find("CozyRoom_Lights");
            if (!lights) return;
            var ls = lights.GetComponentsInChildren<Light>();
            if (ls.Length == 0) return;
            var c = Vector3.zero; foreach (var l in ls) c += l.transform.position; c /= ls.Length;   // middle of the ping-pong room's lights
            var floorY = Physics.Raycast(c, Vector3.down, out var hit, 6f) ? hit.point.y : c.y - 2.6f;
            var eye = new Vector3(c.x, floorY + 1.6f, c.z);
            ClaudeSceneCapture.Capture(Path.Combine(OutDir, file), eye, Quaternion.Euler(20f, lights.transform.eulerAngles.y, 0f), 95f, rig);
        }
        catch (System.Exception e) { Debug.LogWarning("capture " + file + " " + e.Message); }
    }

    static void Write(StringBuilder log) { File.WriteAllText(Path.Combine(OutDir, "cozy_light.md"), log.ToString()); Debug.Log(log.ToString()); }
}
