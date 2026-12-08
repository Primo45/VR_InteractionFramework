#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Scene 04: brings Syringe_10ml.fbx and Stainless_Tray.fbx (Desktop\Medical_Props) into the project and puts them
/// on the blood table: the tray on a free part of the table top, the syringe lying in the tray.
/// Both become children of Blood_Collection_Set, so they move with it if the table set is moved later.
/// Running it again replaces the earlier pair (no duplicates).
/// </summary>
public static class ClaudeBloodProps
{
    const string Src = @"C:\Users\Haruthai\Desktop\Medical_Props";
    const string Dst = "Assets/Medical_Props";
    static readonly string[] Files = { "Syringe_10ml.fbx", "Stainless_Tray.fbx", "Tray_BrushedSteel_BaseColor.png", "Tray_BrushedSteel_Roughness.png" };
    const string TrayName = "Stainless_Tray", SyringeName = "Syringe_10ml";

    [MenuItem("Tools/Claude Props/Syringe and tray on the blood table (Scene 04)")]
    static void Run()
    {
        var log = new StringBuilder("# Syringe + tray on the blood table\n\n");
        var scene = EditorSceneManager.GetActiveScene();
        if (!scene.name.Contains("Scene_04")) { Debug.LogError("[Claude] open Scene_04_PhysicalExam first"); return; }

        // 1. copy into the project
        Directory.CreateDirectory(Dst);
        foreach (var f in Files)
        {
            var from = Path.Combine(Src, f);
            if (!File.Exists(from)) { log.Append($"- missing {from}\n"); continue; }
            File.Copy(from, Path.Combine(Dst, f), true);
        }
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        var trayAsset = AssetDatabase.LoadAssetAtPath<GameObject>($"{Dst}/Stainless_Tray.fbx");
        var syrAsset = AssetDatabase.LoadAssetAtPath<GameObject>($"{Dst}/Syringe_10ml.fbx");
        if (!trayAsset || !syrAsset) { Debug.LogError("[Claude] FBX import failed"); File.WriteAllText(Out("blood_props.md"), log.ToString()); return; }
        FixTrayMaterial(trayAsset, log);

        // 2. the table set
        var set = FindNamed("Blood_Collection_Set");
        if (!set) { Debug.LogError("[Claude] Blood_Collection_Set not found"); return; }
        foreach (var n in new[] { TrayName, SyringeName })
        {
            var old = set.Find(n);
            if (old) Undo.DestroyObjectImmediate(old.gameObject);
        }
        var setB = Bounds(set);
        float top = setB.min.y;                          // the set's things stand on the table top
        log.Append($"- Blood_Collection_Set bounds centre {setB.center:F3} size {setB.size:F3}; table top y {top:F3}\n");

        // 3. tray
        var tray = (GameObject)PrefabUtility.InstantiatePrefab(trayAsset, set);
        Undo.RegisterCreatedObjectUndo(tray, "tray");
        tray.name = TrayName;
        LayFlat(tray.transform, log);
        var table = FindTable(setB, top, log);
        // long side of the tray along the long side of the table
        var tb = Bounds(tray.transform);
        bool tableLongX = table.size.x >= table.size.z, trayLongX = tb.size.x >= tb.size.z;
        if (tableLongX != trayLongX) tray.transform.rotation = Quaternion.Euler(0, 90, 0) * tray.transform.rotation;
        tb = Bounds(tray.transform);
        log.Append($"- tray size {tb.size:F3} m (lying flat)\n");

        float surfaceY = table.max.y;
        Vector3 spot = FindFreeSpot(set, table, top, tb, tray.transform, log);
        tray.transform.position += spot - new Vector3(tb.center.x, 0, tb.center.z);
        tb = Bounds(tray.transform);
        tray.transform.position += Vector3.up * (surfaceY + 0.001f - tb.min.y);
        tb = Bounds(tray.transform);
        log.Append($"- tray placed at {tray.transform.position:F3}, bottom {tb.min.y:F3}\n");

        // 4. syringe lying in the tray
        var syr = (GameObject)PrefabUtility.InstantiatePrefab(syrAsset, set);
        Undo.RegisterCreatedObjectUndo(syr, "syringe");
        syr.name = SyringeName;
        var sb = Bounds(syr.transform);
        if (sb.size.y > sb.size.x && sb.size.y > sb.size.z)   // standing up: lay it down
            syr.transform.rotation = Quaternion.Euler(90, 0, 0) * syr.transform.rotation;
        sb = Bounds(syr.transform);
        // along the tray's long side
        bool trayX = tb.size.x >= tb.size.z, syrX = sb.size.x >= sb.size.z;
        if (trayX != syrX) syr.transform.rotation = Quaternion.Euler(0, 90, 0) * syr.transform.rotation;
        sb = Bounds(syr.transform);
        log.Append($"- syringe size {sb.size:F3} m\n");
        float floorY = TrayFloor(tray, tb);
        syr.transform.position += new Vector3(tb.center.x - sb.center.x, 0, tb.center.z - sb.center.z);
        sb = Bounds(syr.transform);
        syr.transform.position += Vector3.up * (floorY + 0.001f - sb.min.y);
        log.Append($"- tray floor y {floorY:F3}; syringe at {syr.transform.position:F3}\n");

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.Append($"- {scene.name} saved\n");

        Shot(tb.center + new Vector3(0, 0.9f, 0) - set.forward * 0.6f, tb.center, Out("blood_props_view.png"));
        Shot(tb.center + Vector3.up * 1.6f + Vector3.forward * 0.01f, tb.center, Out("blood_props_top.png"));
        File.WriteAllText(Out("blood_props.md"), log.ToString());
        Selection.activeGameObject = tray;
        Debug.Log("[Claude] syringe + tray placed on the blood table");
    }

    /// <summary>The table under the set: the biggest renderer whose top is the table-top height and which lies under the set.</summary>
    static Bounds FindTable(Bounds setB, float top, StringBuilder log)
    {
        Bounds best = default; float bestA = 0; string name = "-";
        foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            if (!r.enabled || r is ParticleSystemRenderer || r is LineRenderer) continue;
            var b = r.bounds;
            if (Mathf.Abs(b.max.y - top) > 0.04f) continue;
            if (setB.center.x < b.min.x || setB.center.x > b.max.x || setB.center.z < b.min.z || setB.center.z > b.max.z) continue;
            float area = b.size.x * b.size.z;
            if (area > bestA && area < 6f) { bestA = area; best = b; name = r.name; }
        }
        if (bestA == 0) { best = new Bounds(new Vector3(setB.center.x, top, setB.center.z), new Vector3(setB.size.x + 0.6f, 0.02f, setB.size.z + 0.3f)); name = "(none found — set area used)"; }
        log.Append($"- table {name}: x {best.min.x:F2}..{best.max.x:F2}, z {best.min.z:F2}..{best.max.z:F2}, top {best.max.y:F3}\n");
        return best;
    }

    /// <summary>A free spot on the table top (no other object standing there), as close to the set's middle as possible.</summary>
    static Vector3 FindFreeSpot(Transform set, Bounds table, float top, Bounds tray, Transform trayT, StringBuilder log)
    {
        // everything standing on the table top (bottom near the top, not floating labels/arrows high above)
        var taken = new List<Bounds>();
        foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            if (!r.enabled || r is ParticleSystemRenderer || r is LineRenderer) continue;
            if (r.transform.IsChildOf(trayT)) continue;
            var b = r.bounds;
            if (b.max.y <= top + 0.004f || b.min.y > top + 0.25f) continue;        // the table itself, or high above it
            if (b.max.x < table.min.x || b.min.x > table.max.x || b.max.z < table.min.z || b.min.z > table.max.z) continue;
            if (b.size.x * b.size.z > 0.8f * table.size.x * table.size.z) continue;  // the table / a big cover
            taken.Add(b);
        }
        float hx = tray.extents.x + 0.025f, hz = tray.extents.z + 0.025f;
        Vector3 aim = new Vector3(table.center.x, top, table.center.z);
        Vector3 best = Vector3.zero; float bestD = float.MaxValue; int free = 0;
        for (float x = table.min.x + hx; x <= table.max.x - hx; x += 0.01f)
            for (float z = table.min.z + hz; z <= table.max.z - hz; z += 0.01f)
            {
                bool clash = false;
                foreach (var b in taken)
                    if (x + hx > b.min.x && x - hx < b.max.x && z + hz > b.min.z && z - hz < b.max.z) { clash = true; break; }
                if (clash) continue;
                free++;
                float d = (new Vector3(x, top, z) - aim).sqrMagnitude;
                if (d < bestD) { bestD = d; best = new Vector3(x, top, z); }
            }
        log.Append($"- {taken.Count} things on the table; {free} free tray spots\n");
        if (bestD == float.MaxValue)
        {
            best = aim;
            log.Append("- NO free spot big enough: tray put at the table centre — check it\n");
        }
        else log.Append($"- free spot {best:F3}\n");
        return best;
    }

    /// <summary>Turns the tray so its thinnest side is vertical and its open side (the wider rim) faces up.</summary>
    static void LayFlat(Transform t, StringBuilder log)
    {
        var start = t.rotation;
        Quaternion bestR = start; float bestH = float.MaxValue;
        foreach (var e in new[] { Vector3.zero, new Vector3(90, 0, 0), new Vector3(-90, 0, 0), new Vector3(0, 0, 90) })
        {
            t.rotation = Quaternion.Euler(e) * start;
            float h = Bounds(t).size.y;
            if (h < bestH - 1e-4f) { bestH = h; bestR = t.rotation; }
        }
        t.rotation = bestR;
        // open side up: the rim (widest ring of vertices) must be at the top
        var pts = new List<Vector3>();
        foreach (var mf in t.GetComponentsInChildren<MeshFilter>())
            if (mf.sharedMesh) foreach (var v in mf.sharedMesh.vertices) pts.Add(mf.transform.TransformPoint(v));
        if (pts.Count > 0)
        {
            float lo = pts.Min(p => p.y), hi = pts.Max(p => p.y), band = (hi - lo) * 0.2f;
            float Spread(IEnumerable<Vector3> q) { var l = q.ToList(); return l.Count == 0 ? 0 : (l.Max(p => p.x) - l.Min(p => p.x)) + (l.Max(p => p.z) - l.Min(p => p.z)); }
            float topS = Spread(pts.Where(p => p.y >= hi - band)), botS = Spread(pts.Where(p => p.y <= lo + band));
            if (botS > topS + 0.005f) { t.rotation = Quaternion.Euler(180, 0, 0) * t.rotation; log.Append("- tray turned over (open side up)\n"); }
            log.Append($"- tray rim spread top {topS:F3} / bottom {botS:F3}\n");
        }
        log.Append($"- tray rotation {t.eulerAngles:F0}\n");
    }

    /// <summary>Height of the tray's inside floor (a ray down the tray centre against a temporary collider).</summary>
    static float TrayFloor(GameObject tray, Bounds tb)
    {
        var added = new List<MeshCollider>();
        foreach (var mf in tray.GetComponentsInChildren<MeshFilter>())
            if (!mf.GetComponent<Collider>()) added.Add(mf.gameObject.AddComponent<MeshCollider>());
        float y = tb.min.y + 0.003f;
        Physics.SyncTransforms();
        foreach (var h in Physics.RaycastAll(tb.center + Vector3.up * 0.5f, Vector3.down, 1f).OrderBy(h => h.distance))
            if (h.collider.transform.IsChildOf(tray.transform)) { y = h.point.y; break; }
        foreach (var c in added) Object.DestroyImmediate(c);
        return y;
    }

    static void FixTrayMaterial(GameObject trayAsset, StringBuilder log)
    {
        // the FBX may come in with a plain material: give the tray its brushed-steel texture
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>($"{Dst}/Tray_BrushedSteel_BaseColor.png");
        var r = trayAsset.GetComponentInChildren<Renderer>();
        if (!tex || !r) return;
        var m = r.sharedMaterial;
        bool hasTex = m && ((m.HasProperty("_BaseMap") && m.GetTexture("_BaseMap")) || (m.HasProperty("_MainTex") && m.GetTexture("_MainTex")));
        log.Append($"- tray material {(m ? m.name : "none")} texture {(hasTex ? "yes" : "no")}\n");
        if (hasTex) return;
        var path = $"{Dst}/Tray_BrushedSteel.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!mat)
        {
            var sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            mat = new Material(sh);
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0.85f);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.55f);
            AssetDatabase.CreateAsset(mat, path);
        }
        var imp = (ModelImporter)AssetImporter.GetAtPath($"{Dst}/Stainless_Tray.fbx");
        var id = new AssetImporter.SourceAssetIdentifier(typeof(Material), m ? m.name : "");
        if (imp && m) { imp.AddRemap(id, mat); imp.SaveAndReimport(); log.Append("- tray material remapped to Tray_BrushedSteel.mat\n"); }
    }

    static Transform FindNamed(string n)
    {
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == n && t.gameObject.scene.IsValid()) return t;
        return null;
    }

    static Bounds Bounds(Transform t)
    {
        bool any = false; var b = new Bounds(t.position, Vector3.zero);
        foreach (var r in t.GetComponentsInChildren<Renderer>())
        {
            if (r is ParticleSystemRenderer || r is LineRenderer) continue;
            if (r.GetComponentInParent<Canvas>()) continue;
            if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds);
        }
        return b;
    }

    static string Out(string f) { Directory.CreateDirectory("SceneCaptures"); return Path.Combine("SceneCaptures", f); }

    static void Shot(Vector3 eye, Vector3 at, string file)
    {
        var go = new GameObject("tmpcam"); var c = go.AddComponent<Camera>();
        c.transform.position = eye; c.transform.LookAt(at); c.fieldOfView = 60; c.nearClipPlane = 0.02f;
        var rt = new RenderTexture(1280, 800, 24); c.targetTexture = rt; c.Render();
        RenderTexture.active = rt; var tex = new Texture2D(1280, 800, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1280, 800), 0, 0); tex.Apply(); RenderTexture.active = null;
        File.WriteAllBytes(file, tex.EncodeToPNG());
        c.targetTexture = null; Object.DestroyImmediate(rt); Object.DestroyImmediate(go); Object.DestroyImmediate(tex);
    }
}
#endif
