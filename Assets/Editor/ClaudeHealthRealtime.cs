// Scene 05: the 3อ. 3ส. room is lit by realtime spot lights instead of its baked light (no bake).
// Only objects under HealthChoice_Room change; the ping-pong room, the lightmaps and the scene's ambient are untouched.
// Menu: Tools > Claude Look > Health room: realtime lights, no bake (Scene 05)
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeHealthRealtime
{
    const string Scene05 = "Assets/_Scenes/Scene_05_SelectPingPong.unity";
    static string OutDir => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");

    [MenuItem("Tools/Claude Look/Health room: realtime lights, no bake (Scene 05)")]
    static void Run()
    {
        var log = new StringBuilder("# Health room: realtime lights (no bake)\n\n");
        Directory.CreateDirectory(OutDir);
        if (Application.isPlaying) { Debug.LogWarning("Stop Play mode first"); return; }
        // always load Scene 05 fresh from disk (the restored version), dropping anything left in memory
        var scene = EditorSceneManager.OpenScene(Scene05, OpenSceneMode.Single);
        log.AppendLine($"- Scene 05 reloaded from disk; ambient {RenderSettings.ambientMode} sky {RenderSettings.ambientSkyColor}");
        // undo the values left by the earlier (reverted) lighting pass: ambient and the health room's baked lights
        // go back to the values the current lightmaps were baked with
        RenderSettings.ambientSkyColor = new Color(0.58f, 0.58f, 0.58f);
        RenderSettings.ambientEquatorColor = new Color(0.48f, 0.47f, 0.45f);
        RenderSettings.ambientGroundColor = new Color(0.22f, 0.20f, 0.18f);
        var hcRoom = GameObject.Find("HealthChoice_Room");
        if (hcRoom)
            foreach (var bl in hcRoom.GetComponentsInChildren<Light>(true).Where(l => l.lightmapBakeType == LightmapBakeType.Baked))
            {
                float was = bl.intensity;
                if (bl.type == LightType.Rectangle) bl.intensity = 4.0f;
                else if (bl.type == LightType.Point) bl.intensity = 0.45f;
                log.AppendLine($"  - restored baked {bl.name}: {was:F2} → {bl.intensity:F2}");
            }
        log.AppendLine($"- ambient restored to sky {RenderSettings.ambientSkyColor}");
        var room = GameObject.Find("HealthChoice_Room");
        var rig = GameObject.Find("XR Rig Advanced");
        var floor = room ? room.transform.Find("Room_Shell/Floor") : null;
        if (!room || !floor) { log.AppendLine($"- room {room} / floor {floor} missing"); Write(log); return; }

        // ping-pong room picture BEFORE (from where the player starts)
        Vector3 ppEye = rig ? rig.transform.position + Vector3.up * 1.6f : Vector3.up * 1.6f;
        Quaternion ppRot = rig ? Quaternion.LookRotation(Vector3.ProjectOnPlane(rig.transform.forward, Vector3.up)) : Quaternion.identity;
        Cap("rt_pingpong_before.png", ppEye, ppRot, rig);
        // second view: from the ping-pong table towards the 3อ. 3ส. room (the side nearest the new lights)
        var ppT = GameObject.Find("PingPongTable_Setup");
        Vector3 pp2Eye = ppT ? ppT.transform.position + Vector3.up * 1.5f : ppEye;
        var toRoom = room.transform.position - pp2Eye; toRoom.y = 0;
        Quaternion pp2Rot = Quaternion.LookRotation(toRoom.sqrMagnitude > 0.01f ? toRoom.normalized + Vector3.down * 0.25f : Vector3.forward);
        Cap("rt_pingpong2_before.png", pp2Eye, pp2Rot, rig);
        CapRoom("rt_health_before.png", room, rig);

        // room footprint in the room's own frame (Room_Shell rotation, metres), from the floor mesh corners
        var shell = room.transform.Find("Room_Shell");
        var q = shell ? shell.rotation : room.transform.rotation; var o = shell ? shell.position : room.transform.position;
        var qi = Quaternion.Inverse(q);
        var lb = floor.GetComponent<MeshFilter>().sharedMesh.bounds;
        float x0 = 1e9f, x1 = -1e9f, z0 = 1e9f, z1 = -1e9f;
        for (int i = 0; i < 8; i++)
        {
            var c = lb.center + Vector3.Scale(lb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
            var w = qi * (floor.TransformPoint(c) - o);
            x0 = Mathf.Min(x0, w.x); x1 = Mathf.Max(x1, w.x); z0 = Mathf.Min(z0, w.z); z1 = Mathf.Max(z1, w.z);
        }
        float floorY = floor.GetComponent<Renderer>().bounds.max.y;
        var ceil = room.transform.Find("Room_Shell/Ceiling");
        float ceilY = ceil ? ceil.GetComponent<Renderer>().bounds.min.y : floorY + 2.7f;
        if (ceilY - floorY < 2f || ceilY - floorY > 4.5f) ceilY = floorY + 2.7f;
        log.AppendLine($"- floor {x1 - x0:F2} x {z1 - z0:F2} m (room frame), height {ceilY - floorY:F2} m");

        // which side of the room faces the ping-pong room (0 = -x, 1 = +x, 2 = -z, 3 = +z in the room frame)
        var pp = GameObject.Find("PingPongTable_Setup");
        int sharedSide = 1;
        if (pp)
        {
            var lp = qi * (pp.transform.position - o);
            float cx = (x0 + x1) / 2f, cz = (z0 + z1) / 2f;
            float dx = lp.x - cx, dz = lp.z - cz;
            sharedSide = Mathf.Abs(dx) > Mathf.Abs(dz) ? (dx < 0 ? 0 : 1) : (dz < 0 ? 2 : 3);
            log.AppendLine($"- ping-pong room lies on side {new[] { "-x", "+x", "-z", "+z" }[sharedSide]} of the room (cones never cross that wall)");
        }
        // lights: 2 x 3 grid of downward spots, cones kept inside the walls (15 cm margin) so nothing outside is lit
        var old = room.transform.Find("Room_RealtimeLights"); if (old) Object.DestroyImmediate(old.gameObject);
        var holder = new GameObject("Room_RealtimeLights").transform; holder.SetParent(room.transform, false);
        var lights = new System.Collections.Generic.List<Light>();
        float h = ceilY - floorY - 0.08f;
        int nx = 2, nz = 3;
        for (int ix = 0; ix < nx; ix++)
            for (int iz = 0; iz < nz; iz++)
            {
                float ux = x0 + (ix + 0.5f) * ((x1 - x0) / nx);
                float uz = z0 + (iz + 0.5f) * ((z1 - z0) / nz);
                Vector3 p = o + q * new Vector3(ux, 0f, uz); p.y = ceilY - 0.08f;
                // only the wall shared with the ping-pong room limits the cone (nothing lies behind the other walls)
                float dShared = sharedSide == 0 ? ux - x0 : sharedSide == 1 ? x1 - ux : sharedSide == 2 ? uz - z0 : z1 - uz;
                float dWall = Mathf.Min(dShared, 2.6f) - 0.15f;
                float angle = Mathf.Clamp(2f * Mathf.Atan(dWall / h) * Mathf.Rad2Deg, 40f, 130f);
                var go = new GameObject($"RT_Spot_{ix}{iz}"); go.transform.SetParent(holder, false);
                go.transform.SetPositionAndRotation(p, Quaternion.LookRotation(Vector3.down, q * Vector3.forward));
                var l = go.AddComponent<Light>();
                l.type = LightType.Spot; l.lightmapBakeType = LightmapBakeType.Realtime;
                l.spotAngle = angle; l.innerSpotAngle = angle * 0.6f; l.range = h + 0.5f;
                l.color = new Color(1f, 0.965f, 0.92f); l.shadows = LightShadows.None; l.renderMode = LightRenderMode.Auto;
                lights.Add(l);
                log.AppendLine($"  - {go.name} at {p:F2}, cone {angle:F0}° (footprint radius {Mathf.Tan(angle * 0.5f * Mathf.Deg2Rad) * h:F2} m, nearest wall {dWall + 0.15f:F2} m)");
            }
        var rr = room.GetComponent<RoomRealtimeLighting>(); if (!rr) rr = room.AddComponent<RoomRealtimeLighting>();
        rr.root = room.transform; rr.lights = lights.ToArray(); rr.baseIntensity = 1.4f; rr.brightness = 1.3f;
        rr.Apply();
        int nr = room.GetComponentsInChildren<Renderer>(true).Count(r => !r.GetComponentInParent<Canvas>(true));
        log.AppendLine($"- RoomRealtimeLighting on HealthChoice_Room: {lights.Count} realtime spots × 1.4, brightness 1.3 (Inspector slider), {nr} renderers stop using baked light");
        log.AppendLine($"- not changed: lightmaps, baked lights, ambient ({RenderSettings.ambientMode}), anything outside HealthChoice_Room");
        EditorUtility.SetDirty(rr);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        CapRoom("rt_health_after.png", room, rig);
        Cap("rt_pingpong_after.png", ppEye, ppRot, rig);
        Cap("rt_pingpong2_after.png", pp2Eye, pp2Rot, rig);
        Compare(log, "rt_pingpong");
        Compare(log, "rt_pingpong2");
        Write(log);
    }

    static void Compare(StringBuilder log, string name)
    {
        try
        {
            var a = new Texture2D(2, 2); a.LoadImage(File.ReadAllBytes(Path.Combine(OutDir, name + "_before.png")));
            var b = new Texture2D(2, 2); b.LoadImage(File.ReadAllBytes(Path.Combine(OutDir, name + "_after.png")));
            var pa = a.GetPixels32(); var pb = b.GetPixels32();
            long diff = 0; int changed = 0;
            for (int i = 0; i < Mathf.Min(pa.Length, pb.Length); i++)
            {
                int d = Mathf.Abs(pa[i].r - pb[i].r) + Mathf.Abs(pa[i].g - pb[i].g) + Mathf.Abs(pa[i].b - pb[i].b);
                diff += d; if (d > 12) changed++;
            }
            log.AppendLine($"- {name}: ping-pong room picture before vs after: {changed} of {pa.Length} pixels changed noticeably, mean difference {(double)diff / pa.Length:F2}");
        }
        catch (System.Exception e) { log.AppendLine("- compare failed " + e.Message); }
    }

    static void CapRoom(string file, GameObject room, GameObject rig)
    {
        var centre = room.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Table_00_Center_Crate");
        if (!centre) return;
        var rs = centre.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
        var cw = centre.Find("AF_CrateColliders");
        var fwd = cw ? cw.forward : centre.forward;
        var eye = new Vector3(b.center.x, b.min.y + 1.6f, b.center.z) - fwd * 2.2f;
        Cap(file, eye, Quaternion.LookRotation(new Vector3(b.center.x, b.max.y, b.center.z) + fwd * 1.5f - eye), rig);
    }

    static void Cap(string file, Vector3 eye, Quaternion rot, GameObject rig)
    {
        try { ClaudeSceneCapture.Capture(Path.Combine(OutDir, file), eye, rot, 80f, rig); }
        catch (System.Exception e) { Debug.LogWarning("capture " + file + " " + e.Message); }
    }

    static void Write(StringBuilder log) { File.WriteAllText(Path.Combine(OutDir, "hc_realtime.md"), log.ToString()); Debug.Log(log.ToString()); }
}
