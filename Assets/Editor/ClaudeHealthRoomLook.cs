#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Tools > Claude Look > Health room: tables + floor + light (Scene 05)
//  - shortens each display table and packs its items into two tidy rows
//  - sage vinyl floor (same family as the exam rooms) so floor/walls/tables stop blending
//  - soft baked ceiling area lights + dimmer fill points, then rebakes Scene 05
public static class ClaudeHealthRoomLook
{
    const string Dir = "Assets/_Scenes/Scene05_Look";
    const float Gap = 0.04f;

    [MenuItem("Tools/Claude Look/Health room: tables + floor + light (Scene 05)")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_05_SelectPingPong.unity", OpenSceneMode.Single);
        var log = new StringBuilder("# Health room look\n\n");
        var rig = scene.GetRootGameObjects().FirstOrDefault(g => g.activeInHierarchy && g.name.Contains("XR Rig"));
        if (!File.Exists("SceneCaptures/hc_before_1_door.png")) Shoot("hc_before", rig);

        var props = GameObject.Find("HealthChoice_Room/HealthChoice_Props");
        if (!props) { Debug.LogError("[HC] HealthChoice_Props not found"); return; }

        // ---------------- tables ----------------
        foreach (Transform table in props.transform)
        {
            if (!table.name.StartsWith("Table_")) continue;
            var groups = table.Cast<Transform>().Where(t => t.name.StartsWith("Group_")).ToList();
            var tableMesh = table.Cast<Transform>().FirstOrDefault(t => t.name.EndsWith("_Table"));
            if (groups.Count == 0 || !tableMesh) continue;

            Vector3 dirX = table.TransformDirection(Vector3.right).normalized;   // table length
            Vector3 dirY = table.TransformDirection(Vector3.up).normalized;      // table width (local y)

            float L = 0.55f;
            var plans = new List<(Transform g, List<(Transform item, float ext, float offX, float offY, int row, float x)> items)>();
            foreach (var g in groups)
            {
                var items = g.Cast<Transform>().Where(t => !t.name.StartsWith("Mat_") && !t.name.Contains("_Sign_")).ToList();
                var sign = g.Cast<Transform>().FirstOrDefault(t => t.name.Contains("_Sign_"));
                float signSide = -1f;
                if (sign && sign.GetComponent<Renderer>())
                    signSide = Mathf.Sign(Vector3.Dot(sign.GetComponent<Renderer>().bounds.center - g.position, dirY));

                var info = new List<(Transform item, float ext, float offX, float offY, float h, float origX)>();
                foreach (var it in items)
                {
                    var rs = it.GetComponentsInChildren<Renderer>();
                    if (rs.Length == 0) continue;
                    var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
                    float ext = Proj(b.size, dirX);
                    float offX = Vector3.Dot(b.center - it.position, dirX);
                    float offY = Vector3.Dot(b.center - it.position, dirY);
                    info.Add((it, ext, offX, offY, b.size.y, it.localPosition.x));
                }
                // tall things to the back row, then balance the two rows by length
                int nRows = info.Count >= 6 ? 3 : 2;
                float[] len = new float[nRows];   // 0 = back ... last = front
                var assigned = new List<(Transform item, float ext, float offX, float offY, int row, float x)>();
                foreach (var e in info.OrderByDescending(e => e.h))
                {
                    int row = 0; for (int r = 1; r < nRows; r++) if (len[r] < len[row] - 0.001f) row = r;
                    len[row] += e.ext + (len[row] > 0 ? Gap : 0);
                    assigned.Add((e.item, e.ext, e.offX, e.offY, row, e.origX));
                }
                L = Mathf.Max(L, len.Max() + 0.14f);
                RowCount[g] = nRows;
                // remember sign side via row Y later
                plans.Add((g, assigned));
                g.gameObject.name = g.gameObject.name; // no-op, keeps order
                g.SetSiblingIndex(g.GetSiblingIndex());
                // store sign side on a temp dictionary
                SignSide[g] = signSide;
            }

            float oldTableLen = Proj(tableMesh.GetComponent<Renderer>().bounds.size, dirX);
            float newTableLen = Mathf.Min(oldTableLen, groups.Count * L + 0.12f);
            float k = newTableLen / oldTableLen;
            // scale the table mesh along its length axis (local x of the table frame)
            var ls = tableMesh.localScale; ls.x *= k; tableMesh.localScale = ls;

            float groupL = (newTableLen - 0.12f) / groups.Count;
            foreach (var (g, items) in plans)
            {
                // move the group toward the table centre
                var gp = g.localPosition;
                if (groups.Count > 1) gp.x = Mathf.Sign(gp.x) * groupL / 2f; else gp.x = 0f;
                g.localPosition = gp;

                // shrink the coloured mat to the new length
                var mat = g.Cast<Transform>().FirstOrDefault(t => t.name.StartsWith("Mat_"));
                if (mat && mat.GetComponent<Renderer>())
                {
                    float mlen = Proj(mat.GetComponent<Renderer>().bounds.size, dirX);
                    var ms = mat.localScale; ms.x *= (groupL - 0.05f) / mlen; mat.localScale = ms;
                }

                float side = SignSide[g];          // sign side == front
                int nr = RowCount[g];
                float[] rowY = nr == 3 ? new[] { -side * 0.28f, -side * 0.04f, side * 0.19f } : new[] { -side * 0.18f, side * 0.12f };
                for (int row = 0; row < nr; row++)
                {
                    var r = items.Where(e => e.row == row).OrderBy(e => e.x).ToList();
                    float total = r.Sum(e => e.ext) + Gap * Mathf.Max(0, r.Count - 1);
                    float cursor = -total / 2f;
                    foreach (var e in r)
                    {
                        float cx = cursor + e.ext / 2f;
                        var p = e.item.localPosition;
                        p.x = cx - e.offX;
                        p.y = rowY[row] - e.offY;
                        e.item.localPosition = p;
                        cursor += e.ext + Gap;
                    }
                }
                log.AppendLine($"- {table.name}/{g.name}: {items.Count} items in {nr} rows");
            }
            log.AppendLine($"- {table.name}: length {oldTableLen:F2} -> {newTableLen:F2} m");
        }
        SignSide.Clear(); RowCount.Clear();

        // ---------------- floor ----------------
        if (!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder("Assets/_Scenes", "Scene05_Look");
        var vinylTex = MakeVinyl(Dir + "/S05_HC_Vinyl.png", new Color(0.66f, 0.74f, 0.72f), new Color(0.80f, 0.86f, 0.84f), new Color(0.52f, 0.60f, 0.58f));
        var floor = GameObject.Find("HealthChoice_Room/Room_Shell/Floor");
        if (floor)
        {
            if (!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder("Assets/_Scenes", "Scene05_Look");
            AssetDatabase.DeleteAsset(Dir + "/S05_HC_Floor.mat");
            var m = new Material(Shader.Find("Standard")) { name = "S05_HC_Floor" };
            m.mainTexture = vinylTex;
            m.color = Color.white;
            m.SetFloat("_Glossiness", 0.45f);
            var fb = floor.GetComponent<Renderer>().bounds.size;
            m.mainTextureScale = new Vector2(fb.x / 1.2f, fb.z / 1.2f);
            AssetDatabase.CreateAsset(m, Dir + "/S05_HC_Floor.mat");
            floor.GetComponent<Renderer>().sharedMaterial = m;
            var door = GameObject.Find("HealthChoice_Room/Room_Shell/Doorway_Floor");
            if (door) door.GetComponent<Renderer>().sharedMaterial = m;
            log.AppendLine("- floor -> pale sage-grey vinyl");
        }

        // ---------------- lights ----------------
        // lights that belong to gameplay objects stay realtime (they may be switched on/off by scripts)
        foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var p = l.transform.parent ? l.transform.parent.name : "";
            if (p == "Cylinder" || p == "TeleportMarker" || (rig && l.transform.IsChildOf(rig.transform)))
            {
                if (l.lightmapBakeType != LightmapBakeType.Realtime) { l.lightmapBakeType = LightmapBakeType.Realtime; log.AppendLine($"- {p}/{l.name} back to Realtime"); }
            }
        }
        var roomLights = GameObject.Find("HealthChoice_Room/Room_Lights");
        if (roomLights)
        {
            var old = roomLights.transform.Find("Area_Panels"); if (old) Object.DestroyImmediate(old.gameObject);
            var area = new GameObject("Area_Panels"); area.transform.SetParent(roomLights.transform, false);
            int n = 0;
            foreach (Transform c in roomLights.transform)
            {
                if (c.name == "Point" && c.GetComponent<Light>())
                {
                    var l = c.GetComponent<Light>();
                    l.lightmapBakeType = LightmapBakeType.Baked; l.intensity = 0.45f; l.shadows = LightShadows.Soft; l.shadowRadius = 0.2f;
                }
                if (c.name == "Panel" && c.GetComponent<Renderer>())
                {
                    var b = c.GetComponent<Renderer>().bounds;
                    var go = new GameObject("PanelArea"); go.transform.SetParent(area.transform, false);
                    go.transform.position = new Vector3(b.center.x, b.min.y - 0.02f, b.center.z);
                    go.transform.rotation = Quaternion.Euler(90f, roomLights.transform.eulerAngles.y, 0f);
                    var l = go.AddComponent<Light>();
                    l.type = LightType.Rectangle; l.areaSize = new Vector2(1.2f, 0.6f);
                    l.lightmapBakeType = LightmapBakeType.Baked; l.intensity = 4.2f; l.range = 8f;
                    l.color = new Color(1f, 0.965f, 0.92f); l.shadows = LightShadows.Soft;
                    n++;
                }
            }
            log.AppendLine($"- {n} baked ceiling area lights (4.2) added, fill points 0.45");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // ---------------- bake ----------------
        var rigLights = new List<Light>();
        if (rig) foreach (var l in rig.GetComponentsInChildren<Light>(true)) if (l.enabled) { rigLights.Add(l); l.enabled = false; }
        var dyn = Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Where(l => l.lightmapBakeType == LightmapBakeType.Realtime && l.enabled).ToList();
        var t0 = System.DateTime.Now;
        bool ok = Lightmapping.Bake();
        log.AppendLine($"- bake ok={ok} in {(System.DateTime.Now - t0).TotalSeconds:F0}s, lightmaps {LightmapSettings.lightmaps.Length}");
        foreach (var l in rigLights) if (l) l.enabled = true;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Shoot("hc_after", rig);
        File.WriteAllText("SceneCaptures/health_room_look.md", log.ToString());
        Debug.Log("[HC] done");
    }

    static readonly Dictionary<Transform, float> SignSide = new Dictionary<Transform, float>();
    static readonly Dictionary<Transform, int> RowCount = new Dictionary<Transform, int>();


    static Texture2D MakeVinyl(string path, Color baseCol, Color light, Color dark)
    {
        const int N = 1024;
        var rnd = new System.Random(11);
        var px = new Color[N * N];
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.012f, y * 0.012f) * 0.6f + Mathf.PerlinNoise(x * 0.05f + 31, y * 0.05f + 17) * 0.4f;
                px[y * N + x] = baseCol * (0.96f + 0.07f * n);
            }
        for (int i = 0; i < 8000; i++)
        {
            int cx = rnd.Next(N), cy = rnd.Next(N); double r = rnd.NextDouble();
            Color c = r < 0.5 ? light : r < 0.9 ? dark : new Color(0.95f, 0.96f, 0.95f);
            int sz = rnd.Next(1, 4);
            for (int dy = 0; dy < sz; dy++) for (int dx = 0; dx < sz; dx++)
                { int xx = (cx + dx) % N, yy = (cy + dy) % N; px[yy * N + xx] = Color.Lerp(px[yy * N + xx], c, 0.7f); }
        }
        var tex = new Texture2D(N, N, TextureFormat.RGB24, true); tex.SetPixels(px); tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.wrapMode = TextureWrapMode.Repeat; imp.mipmapEnabled = true; imp.anisoLevel = 4; imp.maxTextureSize = 1024; imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static float Proj(Vector3 size, Vector3 dir) =>
        Mathf.Abs(dir.x) * size.x + Mathf.Abs(dir.y) * size.y + Mathf.Abs(dir.z) * size.z;

    static void Shoot(string name, GameObject rig)
    {
        string dir = Path.GetFullPath("SceneCaptures"); Directory.CreateDirectory(dir);
        void S(string n, Vector3 eye, Vector3 at, float fov) =>
            ClaudeSceneCapture.Capture(Path.Combine(dir, name + n), eye, Quaternion.LookRotation((at - eye).normalized), fov, rig);
        S("_1_door.png", new Vector3(1.0f, 0.25f, -2.3f), new Vector3(-0.8f, -0.7f, -9.5f), 75f);
        S("_2_left.png", new Vector3(-1.6f, 0.2f, -4.0f), new Vector3(-3.7f, -0.7f, -6.2f), 65f);
        S("_3_right.png", new Vector3(0.0f, 0.2f, -6.8f), new Vector3(2.1f, -0.7f, -9.5f), 65f);
    }
}
#endif
