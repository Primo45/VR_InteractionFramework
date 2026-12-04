// Scene 05: put the 3อ. 3ส. room back on its original baked light (undo "realtime lights, no bake").
// Only lighting: removes the realtime spots and RoomRealtimeLighting, renderers use the baked lightmaps / probes again.
// No bake. Nothing else in the scene changes.
// Menu: Tools > Claude Look > Health room: back to baked light (Scene 05)
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeHealthBakedBack
{
    const string Scene05 = "Assets/_Scenes/Scene_05_SelectPingPong.unity";
    static string OutDir => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");

    [MenuItem("Tools/Claude Look/Health room: back to baked light (Scene 05)")]
    static void Run()
    {
        var log = new StringBuilder("# Health room: back to baked light\n\n");
        if (Application.isPlaying) { Debug.LogWarning("Stop Play mode first"); return; }
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (scene.path != Scene05)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            scene = EditorSceneManager.OpenScene(Scene05, OpenSceneMode.Single);
        }
        var room = GameObject.Find("HealthChoice_Room");
        if (!room) { log.AppendLine("- HealthChoice_Room missing"); Write(log); return; }
        var rr = room.GetComponent<RoomRealtimeLighting>();
        if (rr) { Object.DestroyImmediate(rr); log.AppendLine("- RoomRealtimeLighting removed"); }
        var holder = room.transform.Find("Room_RealtimeLights");
        if (holder) { Object.DestroyImmediate(holder.gameObject); log.AppendLine("- realtime spots removed"); }
        int n = 0;
        foreach (var r in room.GetComponentsInChildren<Renderer>(true))
        {
            if (r is ParticleSystemRenderer || r is LineRenderer || r is TrailRenderer || r.GetComponentInParent<Canvas>(true)) continue;
            if (r.lightProbeUsage == UnityEngine.Rendering.LightProbeUsage.Off) { r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.BlendProbes; n++; }
        }
        log.AppendLine($"- {n} renderers use the baked light probes again (Blend Probes)");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        // reload so every renderer gets its baked lightmap back
        EditorSceneManager.OpenScene(Scene05, OpenSceneMode.Single);
        log.AppendLine($"- scene saved and reloaded: lightmaps reassigned ({LightmapSettings.lightmaps.Length} lightmaps); ambient {RenderSettings.ambientSkyColor}");
        room = GameObject.Find("HealthChoice_Room");
        var rig = GameObject.Find("XR Rig Advanced");
        try
        {
            var centre = room.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Table_00_Center_Crate");
            var rs = centre.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            var cw = centre.Find("AF_CrateColliders"); var fwd = cw ? cw.forward : centre.forward;
            var eye = new Vector3(b.center.x, b.min.y + 1.6f, b.center.z) - fwd * 2.2f;
            ClaudeSceneCapture.Capture(Path.Combine(OutDir, "baked_back_health.png"), eye, Quaternion.LookRotation(new Vector3(b.center.x, b.max.y, b.center.z) + fwd * 1.5f - eye), 80f, rig);
        }
        catch (System.Exception e) { log.AppendLine("- capture failed " + e.Message); }
        Write(log);
    }

    static void Write(StringBuilder log) { Directory.CreateDirectory(OutDir); File.WriteAllText(Path.Combine(OutDir, "hc_baked_back.md"), log.ToString()); Debug.Log(log.ToString()); }
}
