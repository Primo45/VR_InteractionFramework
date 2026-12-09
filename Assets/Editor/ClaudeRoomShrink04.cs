#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Scene 04: makes the exam room smaller — 80 % of its width (6.0 → 4.8 m) and depth (5.0 → 4.0 m), the height stays —
/// while every piece of furniture and equipment keeps its real size. The layout is planned by hand from
/// SceneCaptures/room80_plan.md so that everything keeps its place as far as the smaller room allows:
///  - back wall row (sink, waste bin, blood table, exam bed) stays together in the same order, against the back wall;
///  - the BP table, the doctor's desk with the chairs and the doctor's chair keep their places along the left wall;
///  - door, window, supply shelf, weight/height station stay on their walls;
///  - what no longer fits: the plant moves from the back-left corner to the front wall, and the two wall posters
///    (BMI, health) from the back wall (now covered by the sink cabinet) to the right wall above the bed.
/// Room_Shell: walls move in rigidly, floor and ceiling shrink. Wall_Decor_Equipment (one mesh with many wall items) is
/// split into its items and each moved. Points, panels and the player start follow the thing they belong to; lights
/// and probes scale toward the middle. A backup of the scene is kept (ClaudeRoomPlan04.Backup).
/// Report and pictures: SceneCaptures/room80.md, room80_top_before/after.png, room80_view_*.png
/// </summary>
public static class ClaudeRoomShrink04
{
    const float S = 0.8f;
    // old inside of the room and the new one
    const float Lx = -3.00f, Rx = 3.00f, Lz = 3.62f, Rz = 8.62f;
    const float cx = 0f, cz = 6.12f;
    const float nLx = -2.40f, nRx = 2.40f, nLz = 4.12f, nRz = 8.12f;

    class Move { public Vector2 d; public float rotY; public Vector3 pivot; public Vector3 to; public bool rotate; }

    [MenuItem("Tools/Claude Props/Room 80 percent (Scene 04)")]
    public static void Run()
    {
        var log = new StringBuilder("# Scene 04 room to 80 %\n\n");
        var scene = EditorSceneManager.GetActiveScene();
        if (!scene.name.Contains("Scene_04")) { Debug.LogError("[Claude] open Scene_04_PhysicalExam first"); return; }
        Transform Root(string n) => scene.GetRootGameObjects().FirstOrDefault(g => g.name == n)?.transform;
        if (Root("ExamStations") && Root("ExamStations").Find("Room80_Done")) { Debug.LogError("[Claude] the room was already made smaller"); return; }
        EditorSceneManager.SaveScene(scene);
        Directory.CreateDirectory("Assets/_Scenes/_Backups");
        if (!File.Exists(ClaudeRoomPlan04.Backup)) AssetDatabase.CopyAsset(scene.path, ClaudeRoomPlan04.Backup);
        log.Append($"- backup: {ClaudeRoomPlan04.Backup}\n- inside x {Lx}..{Rx}, z {Lz}..{Rz}  ->  x {nLx}..{nRx} ({nRx - nLx:F1} m), z {nLz}..{nRz} ({nRz - nLz:F1} m)\n");
        var exam = Root("exam_room");
        Transform F(string n) => scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).FirstOrDefault(t => t.name == n && (!exam || !t.IsChildOf(exam)));
        var room = Root("NewDoc_Room");
        var shell = room.Find("Room_Shell");
        var decorT = room.Find("Wall_Decor_Equipment");
        var sb = shell.GetComponent<Renderer>().bounds;
        Top(sb, "SceneCaptures/room80_top_before.png");

        // ---------------------------------------------------------------- the plan (moves in metres: x, z)
        var moves = new Dictionary<Transform, Vector2>();
        void M(string n, float dx, float dz) { var t = F(n); if (!t) { log.Append($"- (not found: {n})\n"); return; } moves[t] = new Vector2(dx, dz); log.Append($"- {n}: moved {dx:+0.00;-0.00} x, {dz:+0.00;-0.00} z\n"); }
        Vector2 backRow = new Vector2(-0.55f, 0.50f);
        M("Sink_Cabinet", backRow.x, backRow.y);
        M("Medical_Waste_Bin", backRow.x, backRow.y);
        M("Exam_Table", backRow.x, backRow.y);
        M("Blood_Collection_Set", backRow.x, backRow.y);
        M("Blood_Analyzer", backRow.x, backRow.y);
        M("Sharps_Container", backRow.x, backRow.y);
        M("ExamBed", backRow.x, backRow.y);
        Vector2 bp = new Vector2(-0.04f, 0.44f);
        M("NewDoc_BP_SideTable", bp.x, bp.y);
        M("BP_Monitor_Cuffs", bp.x, bp.y);
        Vector2 desk = new Vector2(0.55f, -0.15f);
        M("Doctor_Desk", desk.x, desk.y);
        M("Chair_Patient_1", desk.x, desk.y);
        M("Chair_Patient_2", desk.x, desk.y);
        M("07_EMR_Tablet_BMI", desk.x, desk.y);
        M("Chair_Doctor", 0.60f, -0.14f);
        M("Door", 0.60f, -0.50f);
        M("Window_Blinds", -0.60f, -0.40f);
        M("Supply_Shelf", -0.60f, -0.50f);
        M("Station_1_Weight_Height", -0.35f, -0.50f);

        // decor items (piece numbers from room80_plan.md)
        var decorMove = new Dictionary<int, Move>();
        void D(Vector2 d, params int[] ids) { foreach (var i in ids) decorMove[i] = new Move { d = d }; }
        D(backRow, 6, 7, 10, 11, 12, 17);                                  // x-ray viewer, clock, handwash poster: with the back row
        D(backRow, 4, 40, 41, 42, 43, 44, 45, 46, 47, 48, 49);             // IV pole: with the bed
        D(bp, 8, 9, 50, 51, 72);                                           // the two bins under the BP table
        D(new Vector2(0.60f, 0.40f), 2, 18);                               // eye chart (left wall), above the BP table
        D(new Vector2(0.60f, 0.40f), 16);                                  // BP poster (left wall), above the doctor's chair
        D(new Vector2(0.60f, -0.17f), 5, 52, 53, 54, 55, 56, 57, 58, 59, 60, 61, 62, 63, 64, 65, 66, 67, 68, 69, 70, 71, 73); // height strip, before the door
        D(new Vector2(-0.60f, 0f), 3, 14, 19);                             // air conditioner, right wall up high
        D(new Vector2(0.91f, 3.85f), Enumerable.Range(20, 20).ToArray()); // plant: back-left corner -> front wall, left of the station
        // the two posters: from the back wall (now behind the sink cabinet) onto the right wall above the bed, turned to face the room
        decorMove[1] = decorMove[15] = new Move { rotate = true, rotY = -90f, pivot = new Vector3(-2.55f, 0, 3.63f), to = new Vector3(2.39f, 0, 4.63f) };
        decorMove[0] = decorMove[13] = new Move { rotate = true, rotY = -90f, pivot = new Vector3(-2.00f, 0, 3.63f), to = new Vector3(2.39f, 0, 5.19f) };

        // footprints before the move (for "what belongs to what")
        var ownerBefore = moves.Keys.Where(t => t.gameObject.activeInHierarchy).Select(t => (t, b: Bnd(t, out var bb) ? bb : new Bounds(t.position, Vector3.one * 0.2f))).ToList();

        // ---------------------------------------------------------------- apply: objects
        foreach (var kv in moves) { Undo.RecordObject(kv.Key, "room 80"); kv.Key.position += new Vector3(kv.Value.x, 0, kv.Value.y); }

        // ---------------------------------------------------------------- apply: decor mesh
        {
            var mf = decorT.GetComponent<MeshFilter>(); var mesh = mf.sharedMesh;
            var v = mesh.vertices; var world = v.Select(p => decorT.TransformPoint(p)).ToArray();
            var parent = Enumerable.Range(0, v.Length).ToArray();
            int Find(int a) { while (parent[a] != a) { parent[a] = parent[parent[a]]; a = parent[a]; } return a; }
            void Join(int a, int b) { a = Find(a); b = Find(b); if (a != b) parent[a] = b; }
            var weld = new Dictionary<Vector3Int, int>();
            for (int i = 0; i < world.Length; i++) { var k = Vector3Int.RoundToInt(world[i] * 1000f); if (weld.TryGetValue(k, out var j)) Join(i, j); else weld[k] = i; }
            for (int s = 0; s < mesh.subMeshCount; s++) { var tri = mesh.GetTriangles(s); for (int i = 0; i < tri.Length; i += 3) { Join(tri[i], tri[i + 1]); Join(tri[i], tri[i + 2]); } }
            var groups = new Dictionary<int, List<int>>();
            for (int i = 0; i < v.Length; i++) { int r = Find(i); if (!groups.TryGetValue(r, out var l)) groups[r] = l = new List<int>(); l.Add(i); }
            var ordered = groups.Values.OrderBy(g => g.Min()).ToList();
            log.Append($"- wall decor: {ordered.Count} pieces (plan had 74)\n");
            var nw = (Vector3[])world.Clone();
            var normals = mesh.normals; var nn = normals != null && normals.Length == v.Length ? (Vector3[])normals.Clone() : null;
            var tangents = mesh.tangents; var nt = tangents != null && tangents.Length == v.Length ? (Vector4[])tangents.Clone() : null;
            int placed = 0;
            for (int id = 0; id < ordered.Count; id++)
            {
                if (!decorMove.TryGetValue(id, out var mv)) { foreach (var i in ordered[id]) nw[i] = MapInterior(world[i]); continue; }   // not planned: toward the middle
                placed++;
                var q = Quaternion.Euler(0, mv.rotY, 0);
                foreach (var i in ordered[id])
                {
                    if (mv.rotate)
                    {
                        var rel = world[i] - new Vector3(mv.pivot.x, world[i].y, mv.pivot.z);
                        nw[i] = new Vector3(mv.to.x, world[i].y, mv.to.z) + q * rel;
                        if (nn != null) nn[i] = decorT.InverseTransformDirection(q * decorT.TransformDirection(normals[i]));
                        if (nt != null) { var td = decorT.InverseTransformDirection(q * decorT.TransformDirection(tangents[i])); nt[i] = new Vector4(td.x, td.y, td.z, tangents[i].w); }
                    }
                    else nw[i] = world[i] + new Vector3(mv.d.x, 0, mv.d.y);
                }
            }
            var m = Object.Instantiate(mesh); m.name = mesh.name + "_room80";
            m.vertices = nw.Select(p => decorT.InverseTransformPoint(p)).ToArray();
            if (nn != null) m.normals = nn;
            if (nt != null) m.tangents = nt;
            m.RecalculateBounds();
            SaveMesh(m, "Assets/_Scenes/Scene_04_PhysicalExam/Wall_Decor_Equipment_room80.asset");
            Undo.RecordObject(mf, "room 80"); mf.sharedMesh = m;
            var mc = decorT.GetComponent<MeshCollider>(); if (mc) { Undo.RecordObject(mc, "room 80"); mc.sharedMesh = m; }
            log.Append($"- wall decor: {placed} pieces placed by the plan\n");
        }

        // ---------------------------------------------------------------- apply: shell (walls rigid, floor/ceiling shrink)
        {
            var mf = shell.GetComponent<MeshFilter>(); var src = mf.sharedMesh;
            var m = Object.Instantiate(src); m.name = src.name + "_room80";
            m.vertices = src.vertices.Select(p => shell.InverseTransformPoint(MapShell(shell.TransformPoint(p)))).ToArray();
            m.RecalculateBounds();
            SaveMesh(m, "Assets/_Scenes/Scene_04_PhysicalExam/Room_Shell_room80.asset");
            Undo.RecordObject(mf, "room 80"); mf.sharedMesh = m;
            var mc = shell.GetComponent<MeshCollider>(); if (mc) { Undo.RecordObject(mc, "room 80"); mc.sharedMesh = m; }
        }

        // ---------------------------------------------------------------- front wall (box wall on the open side), floor collider
        var front = Root("NewDoc_FrontWall");
        if (front) foreach (Transform c in front)
        {
            Undo.RecordObject(c, "room 80");
            c.position = new Vector3(c.position.x, c.position.y, c.position.z + (nRz - Rz));
            var ls = c.localScale; if (ls.x > 3f) { ls.x *= (nRx - nLx + 0.1f) / (Rx - Lx + 0.1f); c.localScale = ls; }
        }
        var floorCol = Root("ExamRoom_FloorCollider");
        if (floorCol)
        {
            Undo.RecordObject(floorCol, "room 80"); floorCol.position = MapInterior(floorCol.position);
            foreach (var bc in floorCol.GetComponents<BoxCollider>()) { Undo.RecordObject(bc, "room 80"); var s = bc.size; s.x *= S; s.z *= S; bc.size = s; bc.center = new Vector3(bc.center.x * S, bc.center.y, bc.center.z * S); }
        }

        // ---------------------------------------------------------------- lights and probes: toward the middle
        var rig = Root("Lighting_Rig");
        if (rig) foreach (var t in rig.GetComponentsInChildren<Transform>(true))
        {
            if (t == rig) continue;
            if (t.GetComponent<Light>() || t.GetComponent<MeshRenderer>()) { Undo.RecordObject(t, "room 80"); t.position = MapInterior(t.position); }
            var rp = t.GetComponent<ReflectionProbe>(); if (rp) { Undo.RecordObject(rp, "room 80"); var s = rp.size; s.x *= S; s.z *= S; rp.size = s; }
            var lpg = t.GetComponent<LightProbeGroup>();
            if (lpg) { Undo.RecordObject(lpg, "room 80"); lpg.probePositions = lpg.probePositions.Select(p => t.InverseTransformPoint(MapInterior(t.TransformPoint(p)))).ToArray(); }
        }

        // ---------------------------------------------------------------- everything else with a place in the room: with the thing it belongs to
        var loose = new List<Transform>();
        foreach (var n in new[] { "XR Rig Advanced", "CasePatient", "HistoryFolder", "HistoryReadyBanner", "BMI_Pointer", "CaseAnalysis", "CuffHomeMarker", "ExamToolbar", "NextPanel" })
        { var t = Root(n); if (t) loose.Add(t); }
        foreach (var n in new[] { "InstrumentArrows", "ExamStations" }) { var r = Root(n); if (r) foreach (Transform c in r) loose.Add(c); }
        foreach (var t in loose)
        {
            if (moves.ContainsKey(t) || t.position.sqrMagnitude < 1e-4f) continue;            // runtime-placed things wait at the origin
            Transform best = null; float bd = 0.9f;
            foreach (var (ot, b) in ownerBefore)
            {
                var q = new Vector3(Mathf.Clamp(t.position.x, b.min.x, b.max.x), 0, Mathf.Clamp(t.position.z, b.min.z, b.max.z));
                float d = new Vector2(q.x - t.position.x, q.z - t.position.z).magnitude;
                if (d < bd) { bd = d; best = ot; }
            }
            Undo.RecordObject(t, "room 80");
            var before = t.position;
            t.position = best ? t.position + new Vector3(moves[best].x, 0, moves[best].y) : MapInterior(t.position);
            var fv = t.GetComponent<FaceViewer>(); if (fv) fv.SetHome(t.position);
            log.Append($"- {t.name}: {(best ? "with " + best.name : "toward the middle")} {before:F2} -> {t.position:F2}\n");
        }

        // ---------------------------------------------------------------- check: overlaps between the moved things, and the walls
        var list = ownerBefore.Select(o => o.t).Where(t => t.GetComponentInChildren<Renderer>()).ToList();
        int bad = 0;
        for (int i = 0; i < list.Count; i++)
        {
            Bnd(list[i], out var a);
            if (a.min.x < nLx - 0.15f || a.max.x > nRx + 0.15f || a.min.z < nLz - 0.15f || a.max.z > nRz + 0.15f) { bad++; log.Append($"- CHECK {list[i].name} goes through a wall: x {a.min.x:F2}..{a.max.x:F2} z {a.min.z:F2}..{a.max.z:F2}\n"); }
            for (int j = i + 1; j < list.Count; j++)
            {
                if (list[i].IsChildOf(list[j]) || list[j].IsChildOf(list[i])) continue;
                Bnd(list[j], out var c);
                var a2 = a; a2.Expand(-0.02f);
                if (!a2.Intersects(c)) continue;
                var ob = ownerBefore.First(o => o.t == list[i]).b; ob.Expand(-0.02f);
                var oc = ownerBefore.First(o => o.t == list[j]).b;
                if (ob.Intersects(oc)) continue;                                                 // touched before too (things on a table)
                bad++; log.Append($"- CHECK {list[i].name} now overlaps {list[j].name}\n");
            }
        }
        log.Append($"- checks: {bad} problem(s)\n");

        var mark = new GameObject("Room80_Done"); mark.transform.SetParent(Root("ExamStations"), false);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.Append($"- {scene.name} saved\n");
        float floorY = sb.min.y;
        Top(sb, "SceneCaptures/room80_top_after.png");
        View(new Vector3(cx, floorY + 1.6f, nRz - 0.2f), new Vector3(cx, floorY + 0.9f, nLz), "SceneCaptures/room80_view_back.png");
        View(new Vector3(cx, floorY + 1.6f, nLz + 0.2f), new Vector3(cx, floorY + 0.9f, nRz), "SceneCaptures/room80_view_front.png");
        View(new Vector3(nRx - 0.2f, floorY + 1.6f, cz), new Vector3(nLx, floorY + 0.9f, cz), "SceneCaptures/room80_view_left.png");
        View(new Vector3(nLx + 0.2f, floorY + 1.6f, cz), new Vector3(nRx, floorY + 0.9f, cz), "SceneCaptures/room80_view_right.png");
        File.WriteAllText("SceneCaptures/room80.md", log.ToString());
        Debug.Log("[Claude] room is now 80 % - see SceneCaptures/room80.md");
    }

    // walls move in rigidly (everything within `band` of a wall face, or beyond it); in between it stretches evenly
    const float band = 0.45f;
    static float MapAxis(float v, float L, float R, float nL, float nR)
    {
        if (v <= L + band) return v + (nL - L);
        if (v >= R - band) return v + (nR - R);
        float t = (v - (L + band)) / ((R - band) - (L + band));
        return Mathf.Lerp(nL + band, nR - band, t);
    }
    static Vector3 MapShell(Vector3 p) => new Vector3(MapAxis(p.x, Lx, Rx, nLx, nRx), p.y, MapAxis(p.z, Lz, Rz, nLz, nRz));
    static Vector3 MapInterior(Vector3 p) => new Vector3(cx + (p.x - cx) * S, p.y, cz + (p.z - cz) * S);

    static bool Bnd(Transform t, out Bounds b)
    {
        b = default; bool any = false;
        foreach (var r in t.GetComponentsInChildren<Renderer>(false))
        {
            if (!r.enabled || r is ParticleSystemRenderer || r is LineRenderer || r.GetComponentInParent<Canvas>(true)) continue;
            if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds);
        }
        return any;
    }
    static void SaveMesh(Mesh m, string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(m, path);
        AssetDatabase.SaveAssets();
    }
    static void Top(Bounds roomB, string file)
    {
        var go = new GameObject("tmpcam"); var cam = go.AddComponent<Camera>();
        cam.orthographic = true; cam.orthographicSize = 2.9f;
        cam.transform.position = new Vector3(0f, roomB.max.y - 0.15f, 6.12f);
        cam.transform.rotation = Quaternion.Euler(90, 0, 0); cam.nearClipPlane = 0.01f; cam.farClipPlane = 6f;
        Shot(cam, file, 1280, 1000); Object.DestroyImmediate(go);
    }
    static void View(Vector3 eye, Vector3 at, string file)
    {
        var go = new GameObject("tmpcam"); var cam = go.AddComponent<Camera>();
        cam.transform.position = eye; cam.transform.LookAt(at); cam.fieldOfView = 80; cam.nearClipPlane = 0.02f;
        Shot(cam, file, 1280, 1000); Object.DestroyImmediate(go);
    }
    static void Shot(Camera cam, string file, int wpx, int hpx)
    {
        Directory.CreateDirectory("SceneCaptures");
        var rt = new RenderTexture(wpx, hpx, 24); cam.targetTexture = rt; cam.Render();
        RenderTexture.active = rt; var tex = new Texture2D(wpx, hpx, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, wpx, hpx), 0, 0); tex.Apply(); RenderTexture.active = null;
        File.WriteAllBytes(file, tex.EncodeToPNG());
        cam.targetTexture = null; Object.DestroyImmediate(rt); Object.DestroyImmediate(tex);
    }
}
#endif
