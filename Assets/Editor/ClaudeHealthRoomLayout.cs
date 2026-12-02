#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Tools > Claude Look > Health room: smaller room, U layout (Scene 05)
// Shrinks the health-choice room (door wall stays where it is) and lays the 7 display tables out
// in a U: three along each side wall, the exercise table at the far end under the post-it board.
public static class ClaudeHealthRoomLayout
{
    const float HalfW = 3.2f;          // room half width (was 4.62)
    const float NearZ = 3.25f;         // door wall (unchanged)
    const float EntryClear = 1.3f;     // free floor inside the door before the first tables
    const float WallGap = 0.4f;        // tables to side wall
    const float TableGap = 0.4f;       // between tables in a column
    const float EndGap = 0.8f;         // column end to the far table
    const float BackGap = 0.5f;        // far table to far wall

    [MenuItem("Tools/Claude Look/Health room: smaller room, U layout (Scene 05)")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_05_SelectPingPong.unity", OpenSceneMode.Single);
        var log = new StringBuilder("# Health room layout\n\n");
        var rig = scene.GetRootGameObjects().FirstOrDefault(g => g.activeInHierarchy && g.name.Contains("XR Rig"));

        var shell = GameObject.Find("HealthChoice_Room/Room_Shell").transform;
        var props = GameObject.Find("HealthChoice_Room/HealthChoice_Props").transform;
        var lights = GameObject.Find("HealthChoice_Room/Room_Lights").transform;
        if (!File.Exists("SceneCaptures/hcl_before_1_door.png")) Shoot("hcl_before", shell, rig, 4.62f, 15.26f);

        float oldFar = shell.Find("Wall_Far").localPosition.z;

        // ---------- tables ----------
        var tables = props.Cast<Transform>().Where(t => t.name.StartsWith("Table_")).ToList();
        var info = new Dictionary<Transform, (Vector3 c, Vector3 size)>();
        foreach (var t in tables) info[t] = LocalBox(t, shell);

        var far = tables.FirstOrDefault(t => t.name.Contains("07"));
        var sideTables = tables.Where(t => t != far).ToList();
        var right = sideTables.Where(t => info[t].c.x < 0).OrderBy(t => t.name).ToList();   // shell-local -x side
        var left = sideTables.Where(t => info[t].c.x >= 0).OrderBy(t => t.name).ToList();

        float ColLen(List<Transform> col) => col.Sum(t => info[t].size.z) + TableGap * Mathf.Max(0, col.Count - 1);
        float maxCol = Mathf.Max(ColLen(left), ColLen(right));
        float zMid = NearZ + EntryClear + maxCol / 2f;

        void PlaceColumn(List<Transform> col, float side)
        {
            float z = zMid - ColLen(col) / 2f;
            foreach (var t in col)
            {
                var (c, s) = info[t];
                float cx = side * (HalfW - WallGap - s.x / 2f);
                float cz = z + s.z / 2f;
                MoveTo(t, shell, c, new Vector3(cx, c.y, cz));
                log.AppendLine($"- {t.name} -> x {cx:F2} z {cz:F2} (len {s.z:F2})");
                z += s.z + TableGap;
            }
        }
        PlaceColumn(left, +1f);
        PlaceColumn(right, -1f);

        float colEnd = zMid + maxCol / 2f;
        float farZ = colEnd + EndGap;
        if (far)
        {
            var (c, s) = info[far];
            float cz = farZ + s.z / 2f;
            MoveTo(far, shell, c, new Vector3(0f, c.y, cz));
            farZ = cz + s.z / 2f;
            log.AppendLine($"- {far.name} -> centre far end z {cz:F2}");
        }
        float newFar = farZ + BackGap;
        float len = newFar - NearZ;
        float zc = (NearZ + newFar) / 2f;
        log.AppendLine($"- room: width {2 * HalfW:F2} m (was 9.24), length {len:F2} m (was {oldFar - NearZ:F2})");

        // ---------- shell ----------
        void Set(string n, Vector3 lp, Vector3 ls)
        {
            var t = shell.Find(n); if (!t) { log.AppendLine("- missing " + n); return; }
            t.localPosition = lp; t.localScale = ls;
        }
        var fl = shell.Find("Floor");
        Set("Floor", new Vector3(0, fl.localPosition.y, zc), new Vector3(2 * HalfW + 0.1f, fl.localScale.y, len + 0.1f));
        var ce = shell.Find("Ceiling");
        Set("Ceiling", new Vector3(0, ce.localPosition.y, zc), new Vector3(2 * HalfW + 0.1f, ce.localScale.y, len + 0.1f));
        var wf = shell.Find("Wall_Far");
        Set("Wall_Far", new Vector3(0, wf.localPosition.y, newFar), new Vector3(2 * HalfW + 0.1f, wf.localScale.y, wf.localScale.z));
        var wl = shell.Find("Wall_Left");
        Set("Wall_Left", new Vector3(HalfW, wl.localPosition.y, zc), new Vector3(wl.localScale.x, wl.localScale.y, len + 0.1f));
        Set("Wall_Right", new Vector3(-HalfW, wl.localPosition.y, zc), new Vector3(wl.localScale.x, wl.localScale.y, len + 0.1f));
        // door wall pieces: door opening stays at x -1.45 .. keep its edges (-1.95, -0.95)
        var nl = shell.Find("Wall_Near_L"); float nlL = -0.95f, nlR = HalfW + 0.05f;
        Set("Wall_Near_L", new Vector3((nlL + nlR) / 2f, nl.localPosition.y, nl.localPosition.z), new Vector3(nlR - nlL, nl.localScale.y, nl.localScale.z));
        var nr = shell.Find("Wall_Near_R"); float nrL = -HalfW - 0.05f, nrR = -1.95f;
        Set("Wall_Near_R", new Vector3((nrL + nrR) / 2f, nr.localPosition.y, nr.localPosition.z), new Vector3(nrR - nrL, nr.localScale.y, nr.localScale.z));
        var sf = shell.Find("Skirting_Far");
        Set("Skirting_Far", new Vector3(0, sf.localPosition.y, newFar - 0.06f), new Vector3(2 * HalfW - 0.1f, sf.localScale.y, sf.localScale.z));
        var sl = shell.Find("Skirting_Left");
        Set("Skirting_Left", new Vector3(HalfW - 0.06f, sl.localPosition.y, zc), new Vector3(sl.localScale.x, sl.localScale.y, len - 0.1f));
        Set("Skirting_Right", new Vector3(-(HalfW - 0.06f), sl.localPosition.y, zc), new Vector3(sl.localScale.x, sl.localScale.y, len - 0.1f));
        // floor texture keeps the same real-world tile size
        var fr = fl.GetComponent<Renderer>();
        if (fr && fr.sharedMaterial && fr.sharedMaterial.name.StartsWith("S05_HC"))
            fr.sharedMaterial.mainTextureScale = new Vector2((2 * HalfW) / 1.2f, len / 1.2f);

        // ---------- post-it board on the new far wall ----------
        var board = props.Find("Board_PostIts");
        if (board)
        {
            var (c, s) = LocalBox(board, shell);
            float offset = oldFar - c.z;
            MoveTo(board, shell, c, new Vector3(0f, c.y, newFar - offset));
            log.AppendLine("- post-it board moved to the new far wall, centred");
        }

        // ---------- ceiling lights: 3 rows x 2 ----------
        var panels = lights.Cast<Transform>().Where(t => t.name == "Panel").OrderBy(t => t.localPosition.z).ThenBy(t => t.localPosition.x).ToList();
        var points = lights.Cast<Transform>().Where(t => t.name == "Point").OrderBy(t => t.localPosition.z).ThenBy(t => t.localPosition.x).ToList();
        float[] rows = { NearZ + len / 6f, NearZ + len / 2f, NearZ + len * 5f / 6f };
        for (int i = 0; i < panels.Count; i++)
        {
            bool on = i < 6;
            panels[i].gameObject.SetActive(on);
            if (i < points.Count) points[i].gameObject.SetActive(on);
            if (!on) continue;
            float x = (i % 2 == 0 ? -1f : 1f) * HalfW * 0.5f;
            float z = rows[i / 2];
            panels[i].localPosition = new Vector3(x, panels[i].localPosition.y, z);
            if (i < points.Count) points[i].localPosition = new Vector3(x, points[i].localPosition.y, z);
        }
        var oldArea = lights.Find("Area_Panels"); if (oldArea) Object.DestroyImmediate(oldArea.gameObject);
        var area = new GameObject("Area_Panels"); area.transform.SetParent(lights, false);
        foreach (var p in panels.Where(p => p.gameObject.activeSelf))
        {
            var b = p.GetComponent<Renderer>().bounds;
            var go = new GameObject("PanelArea"); go.transform.SetParent(area.transform, false);
            go.transform.position = new Vector3(b.center.x, b.min.y - 0.02f, b.center.z);
            go.transform.rotation = Quaternion.Euler(90f, lights.eulerAngles.y, 0f);
            var l = go.AddComponent<Light>();
            l.type = LightType.Rectangle; l.areaSize = new Vector2(1.2f, 0.6f);
            l.lightmapBakeType = LightmapBakeType.Baked; l.intensity = 4.0f; l.range = 7f;
            l.color = new Color(1f, 0.965f, 0.92f); l.shadows = LightShadows.Soft;
        }
        log.AppendLine("- ceiling lights: 6 panels in 3 rows (2 extra panels switched off)");

        // ---------- light probes ----------
        var lpgT = lights.Find("LightProbes");
        if (lpgT && lpgT.GetComponent<LightProbeGroup>())
        {
            var pts = new List<Vector3>();
            for (int ix = 0; ix < 5; ix++) for (int iz = 0; iz < 7; iz++) foreach (float hy in new[] { 0.3f, 1.1f, 2.2f })
                    {
                        float x = -HalfW + 0.4f + ix * (2 * HalfW - 0.8f) / 4f;
                        float z = NearZ + 0.4f + iz * (len - 0.8f) / 6f;
                        pts.Add(lpgT.InverseTransformPoint(shell.TransformPoint(new Vector3(x, hy, z))));
                    }
            lpgT.GetComponent<LightProbeGroup>().probePositions = pts.ToArray();
            log.AppendLine($"- light probes rebuilt: {pts.Count}");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // ---------- bake ----------
        var rigLights = new List<Light>();
        if (rig) foreach (var l in rig.GetComponentsInChildren<Light>(true)) if (l.enabled) { rigLights.Add(l); l.enabled = false; }
        var t0 = System.DateTime.Now;
        bool ok = Lightmapping.Bake();
        log.AppendLine($"- bake ok={ok} in {(System.DateTime.Now - t0).TotalSeconds:F0}s");
        foreach (var l in rigLights) if (l) l.enabled = true;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Shoot("hcl_after", shell, rig, HalfW, newFar);
        File.WriteAllText("SceneCaptures/health_room_layout.md", log.ToString());
        Debug.Log("[HCL] done");
    }

    // oriented bounds of an object's renderers, expressed in the shell's local space
    static (Vector3 c, Vector3 size) LocalBox(Transform t, Transform shell)
    {
        bool any = false; Vector3 mn = Vector3.one * 1e9f, mx = -Vector3.one * 1e9f;
        foreach (var mf in t.GetComponentsInChildren<MeshFilter>())
        {
            if (!mf.sharedMesh || !mf.GetComponent<Renderer>() || !mf.GetComponent<Renderer>().enabled) continue;
            var b = mf.sharedMesh.bounds;
            for (int i = 0; i < 8; i++)
            {
                var corner = b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                var p = shell.InverseTransformPoint(mf.transform.TransformPoint(corner));
                mn = Vector3.Min(mn, p); mx = Vector3.Max(mx, p); any = true;
            }
        }
        if (!any) { var p = shell.InverseTransformPoint(t.position); return (p, Vector3.zero); }
        return ((mn + mx) / 2f, mx - mn);
    }

    static void MoveTo(Transform t, Transform shell, Vector3 fromLocal, Vector3 toLocal)
    {
        var d = shell.TransformPoint(toLocal) - shell.TransformPoint(fromLocal);
        d.y = 0;
        t.position += d;
    }

    static void Shoot(string name, Transform shell, GameObject rig, float halfW, float farZ)
    {
        string dir = Path.GetFullPath("SceneCaptures"); Directory.CreateDirectory(dir);
        void S(string n, Vector3 eyeL, Vector3 atL, float fov)
        {
            var eye = shell.TransformPoint(eyeL); var at = shell.TransformPoint(atL);
            ClaudeSceneCapture.Capture(Path.Combine(dir, name + n), eye, Quaternion.LookRotation((at - eye).normalized), fov, rig);
        }
        S("_1_door.png", new Vector3(-1.45f, 1.65f, NearZ + 0.3f), new Vector3(0.2f, 0.5f, (NearZ + farZ) / 2f + 1.5f), 78f);
        S("_2_far.png", new Vector3(halfW - 0.5f, 1.7f, farZ - 0.4f), new Vector3(-0.8f, 0.4f, NearZ + 2.5f), 78f);
        S("_3_high.png", new Vector3(0f, 2.6f, NearZ + 0.2f), new Vector3(0f, 0f, (NearZ + farZ) / 2f + 1f), 80f);
    }
}
#endif
