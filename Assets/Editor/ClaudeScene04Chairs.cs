using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// Scene 04: the NewDoc "Chairs" model is ONE mesh (doctor chair + 2 patient chairs) and the chairs face away
/// from the desk. Split it into 3 separate chairs (own pivot at the base) and turn them to face the desk:
/// the doctor behind the desk (wall side), the patient chairs on the opposite side.
public static class ClaudeScene04Chairs
{
    const string Dir = "Assets/Model/NewDoc/Split";

    [MenuItem("Tools/Claude Look/Scene 04 split chairs (doctor + patients)")]
    public static void RunAndBake()
    {
        var cur = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (cur.path != "Assets/_Scenes/Scene_04_PhysicalExam.unity")
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;   // the user decides about unsaved work
            EditorSceneManager.OpenScene("Assets/_Scenes/Scene_04_PhysicalExam.unity", OpenSceneMode.Single);
        }
        Run(true);
    }

    public static void Run(bool bake)
    {
        var log = new StringBuilder("# Scene 04 chairs\n\n");
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        var room = GameObject.Find("NewDoc_Room");
        var chairs = room.GetComponentsInChildren<Transform>(true).First(t => t.name == "Chairs");
        chairs.gameObject.SetActive(true);
        PrefabUtility.RevertObjectOverride(chairs, InteractionMode.AutomatedAction);   // undo any manual move of the merged object
        var desk = room.GetComponentsInChildren<Transform>(true).First(t => t.name == "Doctor_Desk");
        Physics.SyncTransforms();
        var db = desk.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((a, b) => { a.Encapsulate(b); return a; });
        float floorY = db.min.y;

        var mf = chairs.GetComponentInChildren<MeshFilter>();
        var mesh = mf.sharedMesh; var M = mf.transform.localToWorldMatrix;
        var wv = mesh.vertices.Select(v => M.MultiplyPoint3x4(v)).ToArray();

        // triangles → 3 clusters (k-means on the triangle centres, farthest-point start)
        var tris = new List<(int sub, int a, int b, int c, Vector3 cen)>();
        for (int s = 0; s < mesh.subMeshCount; s++)
        {
            var t = mesh.GetTriangles(s);
            for (int i = 0; i < t.Length; i += 3)
            {
                var cen = (wv[t[i]] + wv[t[i + 1]] + wv[t[i + 2]]) / 3f; cen.y = 0;
                tris.Add((s, t[i], t[i + 1], t[i + 2], cen));
            }
        }
        var centers = new List<Vector3> { tris[0].cen };
        while (centers.Count < 3) centers.Add(tris.OrderByDescending(x => centers.Min(c => (x.cen - c).sqrMagnitude)).First().cen);
        var lab = new int[tris.Count];
        for (int it = 0; it < 20; it++)
        {
            for (int i = 0; i < tris.Count; i++) { int best = 0; for (int k = 1; k < 3; k++) if ((tris[i].cen - centers[k]).sqrMagnitude < (tris[i].cen - centers[best]).sqrMagnitude) best = k; lab[i] = best; }
            for (int k = 0; k < 3; k++) { var m = Enumerable.Range(0, tris.Count).Where(i => lab[i] == k).ToList(); if (m.Count > 0) centers[k] = m.Aggregate(Vector3.zero, (acc, i) => acc + tris[i].cen) / m.Count; }
        }

        if (!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder("Assets/Model/NewDoc", "Split");
        var old = GameObject.Find("NewDoc_Chairs"); if (old) Object.DestroyImmediate(old);
        var root = new GameObject("NewDoc_Chairs").transform;

        // doctor = the chair on the wall side of the desk (smallest x), the others are patient chairs
        var order = Enumerable.Range(0, 3).OrderBy(k => centers[k].x).ToList();
        var mats = mf.GetComponent<MeshRenderer>().sharedMaterials;
        var src = new { v = mesh.vertices, n = mesh.normals, t = mesh.tangents, uv = mesh.uv, uv2 = mesh.uv2 };
        var made = new List<Transform>();
        for (int oi = 0; oi < 3; oi++)
        {
            int k = order[oi];
            string name = oi == 0 ? "Chair_Doctor" : $"Chair_Patient_{oi}";
            var map = new Dictionary<int, int>(); var subs = new List<List<int>>();
            for (int s = 0; s < mesh.subMeshCount; s++) subs.Add(new List<int>());
            for (int i = 0; i < tris.Count; i++)
            {
                if (lab[i] != k) continue;
                foreach (var vi in new[] { tris[i].a, tris[i].b, tris[i].c })
                { if (!map.TryGetValue(vi, out var ni)) { ni = map.Count; map[vi] = ni; } subs[tris[i].sub].Add(ni); }
            }
            var idx = map.OrderBy(p => p.Value).Select(p => p.Key).ToArray();
            var pts = idx.Select(i => wv[i]).ToArray();
            var b = new Bounds(pts[0], Vector3.zero); foreach (var p in pts) b.Encapsulate(p);
            var pivotW = new Vector3(b.center.x, b.min.y, b.center.z);
            var pivotL = mf.transform.InverseTransformPoint(pivotW);
            var m2 = new Mesh { name = name, indexFormat = idx.Length > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
            m2.vertices = idx.Select(i => src.v[i] - pivotL).ToArray();
            if (src.n.Length > 0) m2.normals = idx.Select(i => src.n[i]).ToArray();
            if (src.t.Length > 0) m2.tangents = idx.Select(i => src.t[i]).ToArray();
            if (src.uv.Length > 0) m2.uv = idx.Select(i => src.uv[i]).ToArray();
            if (src.uv2.Length > 0) m2.uv2 = idx.Select(i => src.uv2[i]).ToArray();
            m2.subMeshCount = subs.Count;
            for (int s = 0; s < subs.Count; s++) m2.SetTriangles(subs[s], s);
            m2.RecalculateBounds();
            string path = $"{Dir}/{name}.asset";
            AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(m2, path);

            var go = new GameObject(name); go.transform.SetParent(root, false);
            go.transform.SetPositionAndRotation(pivotW, mf.transform.rotation);
            go.transform.localScale = mf.transform.lossyScale;
            go.AddComponent<MeshFilter>().sharedMesh = m2;
            go.AddComponent<MeshRenderer>().sharedMaterials = mats;
            go.AddComponent<MeshCollider>().sharedMesh = m2;
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.ContributeGI | StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic | StaticEditorFlags.ReflectionProbeStatic);
            made.Add(go.transform);
            log.AppendLine($"- {name}: {idx.Length} verts, base {pivotW}");
        }
        chairs.gameObject.SetActive(false);                      // the merged original stays in the room prefab, hidden

        // face the desk: the backrest (top part of the chair) goes away from the desk
        float deskX = db.center.x;
        void Face(Transform t, Vector3 wantBack)
        {
            var mm = t.GetComponent<MeshFilter>().sharedMesh; var tm = t.localToWorldMatrix;
            var w = mm.vertices.Select(v => tm.MultiplyPoint3x4(v)).ToArray();
            float top = w.Max(p => p.y), bot = w.Min(p => p.y);
            var high = w.Where(p => p.y > bot + 0.72f * (top - bot)).ToArray();
            var hc = high.Aggregate(Vector3.zero, (a, p) => a + p) / Mathf.Max(1, high.Length);
            var back = hc - t.position; back.y = 0;
            float ang = Vector3.SignedAngle(back, wantBack, Vector3.up);
            t.RotateAround(t.position, Vector3.up, ang);
            log.AppendLine($"  {t.name}: turned {ang:F0}°");
        }
        // doctor behind the desk (wall side), patients on the other side, facing the doctor
        made[0].position = new Vector3(db.min.x - 0.36f, floorY, db.center.z);
        Face(made[0], Vector3.left);
        made[1].position = new Vector3(db.max.x + 0.45f, floorY, db.center.z);
        Face(made[1], Vector3.right);
        made[2].position = new Vector3(db.max.x + 0.45f, floorY, db.center.z + 0.70f);
        Face(made[2], Vector3.right);
        log.AppendLine($"- desk x {db.min.x:F2}..{db.max.x:F2}, z {db.min.z:F2}..{db.max.z:F2}");

        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        if (bake)
        {
            var rig = GameObject.Find("XR Rig Advanced");
            var rl = new List<Light>(); if (rig) foreach (var l in rig.GetComponentsInChildren<Light>(true)) if (l.enabled) { rl.Add(l); l.enabled = false; }
            bool ok = Lightmapping.Bake(); foreach (var l in rl) if (l) l.enabled = true;
            log.AppendLine($"- bake ok={ok}");
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        }
        var r2 = GameObject.Find("XR Rig Advanced");
        var eye = new Vector3(db.max.x + 1.6f, floorY + 1.7f, db.center.z + 1.3f);
        ClaudeSceneCapture.Capture("SceneCaptures/s04chairs_1.png", eye, Quaternion.LookRotation(new Vector3(db.center.x, floorY + 0.6f, db.center.z) - eye), 70, r2);
        var eye2 = new Vector3(db.center.x + 0.2f, floorY + 2.4f, db.max.z + 1.4f);
        ClaudeSceneCapture.Capture("SceneCaptures/s04chairs_2.png", eye2, Quaternion.LookRotation(new Vector3(db.center.x, floorY + 0.4f, db.center.z) - eye2), 70, r2);
        File.WriteAllText("SceneCaptures/s04chairs.md", log.ToString());
        Debug.Log("[S04 chairs] done");
    }
}
