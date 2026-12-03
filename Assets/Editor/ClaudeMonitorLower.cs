// Scene 04: lower the doctor's PC monitor so it no longer hides the patient's face.
// The monitor is part of the Doctor_Desk mesh (NewDoc DoctorOfficeRoom.fbx), so this makes a copy of that mesh
// with the monitor body/screen (and the top of its stand) moved down, and moves the world canvases on the screen
// (NextPanel) by the same amount. Previews before/after in SceneCaptures/monitor_*.png + monitor_lower.md.
// Menu: Tools > Claude Look > Scene 04 lower doctor monitor (+ shots)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeMonitorLower
{
    const string Scene04 = "Assets/_Scenes/Scene_04_PhysicalExam.unity";
    const string MeshOut = "Assets/Model/NewDoc/Doctor_Desk_LowMonitor.asset";
    const float WantDrop = 0.12f;
    static readonly StringBuilder log = new StringBuilder();
    static string OutDir => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");

    [MenuItem("Tools/Claude Look/Scene 04 lower doctor monitor (+ shots)")]
    public static void Run()
    {
        log.Clear();
        log.AppendLine("# Scene 04 — lower doctor monitor\n");
        try { Do(); }
        catch (System.Exception e) { log.AppendLine("\nERROR " + e); Debug.LogException(e); }
        Directory.CreateDirectory(OutDir);
        File.WriteAllText(Path.Combine(OutDir, "monitor_lower.md"), log.ToString());
        Debug.Log("[ClaudeMonitorLower]\n" + log);
    }

    static void Do()
    {
        var scene = EditorSceneManager.OpenScene(Scene04, OpenSceneMode.Single);

        // the desk renderer: the one whose materials include the pc screen
        MeshFilter mf = null; int screenSub = -1;
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
                if (mats[i] != null && mats[i].name.ToLowerInvariant().Contains("pc_screen"))
                {
                    var f = r.GetComponent<MeshFilter>();
                    if (f != null && f.sharedMesh != null) { mf = f; screenSub = i; }
                }
            if (mf != null) break;
        }
        if (mf == null) { log.AppendLine("- no renderer with a pc_screen material found"); return; }
        log.AppendLine($"- desk: {PathOf(mf.transform)} mesh '{mf.sharedMesh.name}' ({AssetDatabase.GetAssetPath(mf.sharedMesh)}), screen submesh {screenSub}");
        bool already = mf.sharedMesh.name.EndsWith("_LowMonitor");

        var src = mf.sharedMesh;
        var ltw = mf.transform.localToWorldMatrix;
        var wtl = mf.transform.worldToLocalMatrix;
        var verts = src.vertices;
        var world = verts.Select(v => ltw.MultiplyPoint3x4(v)).ToArray();

        // screen quad in world space
        var sIdx = src.GetTriangles(screenSub).Distinct().ToList();
        var sb = new Bounds(world[sIdx[0]], Vector3.zero);
        foreach (var i in sIdx) sb.Encapsulate(world[i]);
        log.AppendLine($"- screen world bounds c={sb.center:F3} s={sb.size:F3}");
        bool wideX = sb.size.x >= sb.size.z;
        float halfW = (wideX ? sb.size.x : sb.size.z) * 0.5f + 0.045f;   // body is a bit wider than the screen
        float halfD = 0.09f;                                              // body + stand behind the screen
        System.Func<Vector3, bool> inFoot = p =>
        {
            float a = wideX ? p.x - sb.center.x : p.z - sb.center.z;
            float b = wideX ? p.z - sb.center.z : p.x - sb.center.x;
            return Mathf.Abs(a) <= halfW && Mathf.Abs(b) <= halfD;
        };
        float threshold = sb.min.y - 0.035f;

        if (already)
        {
            log.AppendLine("- mesh is already the lowered copy; only taking the 'after' shots");
            Shots(scene, "monitor_after");
            return;
        }

        Shots(scene, "monitor_before");

        var move = new List<int>(); float bodyBottom = float.MaxValue, floorTop = float.MinValue;
        for (int i = 0; i < world.Length; i++)
        {
            if (!inFoot(world[i])) continue;
            if (world[i].y > threshold) { move.Add(i); bodyBottom = Mathf.Min(bodyBottom, world[i].y); }
            else floorTop = Mathf.Max(floorTop, world[i].y);
        }
        float drop = Mathf.Min(WantDrop, bodyBottom - floorTop - 0.015f);
        log.AppendLine($"- threshold y {threshold:F3}, moving {move.Count} verts, monitor bottom {bodyBottom:F3}, base/stand below {floorTop:F3} → drop {drop:F3} m");
        if (move.Count == 0 || drop < 0.02f) { log.AppendLine("- nothing safe to move"); return; }

        var mesh = Object.Instantiate(src);
        mesh.name = src.name + "_LowMonitor";
        var nv = (Vector3[])verts.Clone();
        foreach (var i in move) nv[i] = wtl.MultiplyPoint3x4(world[i] + Vector3.down * drop);
        mesh.vertices = nv;
        mesh.RecalculateBounds();
        if (AssetDatabase.LoadAssetAtPath<Mesh>(MeshOut) != null) AssetDatabase.DeleteAsset(MeshOut);
        AssetDatabase.CreateAsset(mesh, MeshOut);
        AssetDatabase.SaveAssets();
        Undo.RecordObject(mf, "lower monitor");
        mf.sharedMesh = mesh;
        foreach (var mc in mf.GetComponents<MeshCollider>()) if (mc.sharedMesh == src) mc.sharedMesh = mesh;
        log.AppendLine($"- new mesh {MeshOut} assigned");

        // world canvases sitting on the screen (NextPanel etc.) move down with it
        foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (c.renderMode != RenderMode.WorldSpace || (c.transform.parent != null && c.transform.parent.GetComponentInParent<Canvas>(true) != null)) continue;
            var p = c.transform.position;
            if (!inFoot(p) || p.y < sb.min.y - 0.06f || p.y > sb.max.y + 0.06f) continue;
            Undo.RecordObject(c.transform, "lower monitor");
            c.transform.position = p + Vector3.down * drop;
            log.AppendLine($"- canvas {PathOf(c.transform)} {p:F3} → {c.transform.position:F3}");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Shots(scene, "monitor_after");
    }

    static void Shots(UnityEngine.SceneManagement.Scene scene, string prefix)
    {
        var doctorChair = Find("Chair_Doctor");
        var spawner = Object.FindFirstObjectByType<CasePatientSpawner>(FindObjectsInactive.Include);
        if (doctorChair == null || spawner == null || spawner.seatPoint == null) { log.AppendLine($"- {prefix}: no doctor chair / spawner, no shots"); return; }
        var rig = Find("XR Rig Advanced");
        var seat = spawner.seatPoint.position;
        Vector3 docEye = doctorChair.position + Vector3.up * 1.25f;
        Vector3 head = seat + Vector3.up * 0.6f;

        CaseRound.StartNew(10, "HT05");
        var p = PatientRecordDatabase.FindByCode("HT05");
        var mi = typeof(ClaudeRoundBuilder).GetMethod("PreviewSeated", BindingFlags.NonPublic | BindingFlags.Static);
        if (p != null && mi != null) mi.Invoke(null, new object[] { spawner, p });
        else log.AppendLine($"- {prefix}: preview not available (record {p != null}, method {mi != null})");
        ClaudeSceneCapture.Capture(Path.Combine(OutDir, prefix + "_doctor.png"), docEye, Quaternion.LookRotation(head - docEye), 60f, rig ? rig.gameObject : null);
        var eyeLow = doctorChair.position + Vector3.up * 1.15f;     // a shorter player
        ClaudeSceneCapture.Capture(Path.Combine(OutDir, prefix + "_doctor_low.png"), eyeLow, Quaternion.LookRotation(head - eyeLow), 60f, rig ? rig.gameObject : null);
        spawner.Clear();
        CaseRound.Reset();
        log.AppendLine($"- {prefix}: shots from doctor eye {docEye:F2} (and 10 cm lower)");
    }

    static Transform Find(string name)
    {
        foreach (var r in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (r.name == name) return r.transform;
            var t = r.GetComponentsInChildren<Transform>(true).FirstOrDefault(x => x.name == name);
            if (t != null) return t;
        }
        return null;
    }

    static string PathOf(Transform t) => t.parent == null ? t.name : PathOf(t.parent) + "/" + t.name;
}
