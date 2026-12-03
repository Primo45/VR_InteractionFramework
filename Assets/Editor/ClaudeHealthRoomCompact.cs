#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Tools > Claude Look > Health room: compact room (Scene 05)
// Makes the 3อ. 3ส. room small enough for a real VR play space: the player stands in the middle,
// the crate table is in front of them and every display table is one or two steps away.
//   two tables along each side wall, three tables across the far wall (under the post-it board),
//   crate table in the middle. Door wall stays where it is.
public static class ClaudeHealthRoomCompact
{
    const float NearZ = 3.25f;        // door wall (unchanged)
    const float EntryClear = 0.85f;   // free floor inside the door before the side tables start
    const float WallGap = 0.08f;      // tables to the wall
    const float TableGap = 0.12f;     // between tables
    const float RowGap = 0.22f;       // side columns to the far row
    const float MinHalfW = 2.45f;   // ~1 m aisles each side of the crate table

    [MenuItem("Tools/Claude Look/Health room: compact room (Scene 05)")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_05_SelectPingPong.unity", OpenSceneMode.Single);
        var log = new StringBuilder("# Health room compact\n\n");
        var rig = scene.GetRootGameObjects().FirstOrDefault(g => g.activeInHierarchy && g.name.Contains("XR Rig"));

        var shell = GameObject.Find("HealthChoice_Room/Room_Shell").transform;
        var props = GameObject.Find("HealthChoice_Room/HealthChoice_Props").transform;
        var lights = GameObject.Find("HealthChoice_Room/Room_Lights").transform;
        float oldFar = shell.Find("Wall_Far").localPosition.z;
        float oldHalfW = shell.Find("Wall_Left").localPosition.x;
        Shoot("hcc_before", shell, rig, oldHalfW, oldFar);

        Transform T(string prefix) => props.Cast<Transform>().FirstOrDefault(t => t.name.StartsWith(prefix));
        var t01 = T("Table_01"); var t02 = T("Table_02"); var t03 = T("Table_03");
        var t04 = T("Table_04"); var t05 = T("Table_05"); var t06 = T("Table_06");
        var t07 = T("Table_07"); var centre = T("Table_00");
        foreach (var t in props.Cast<Transform>())
            log.AppendLine($"- prop {t.name} at local {LocalBox(t, shell).c} size {LocalBox(t, shell).s}");

        // ---------- far row: the two outer tables turn to face the door ----------
        // side tables face the room centre: x>0 side faces -x (turn -90°), x<0 side faces +x (turn +90°)
        void Turn(Transform t, float deg)
        {
            var (c, _) = LocalBox(t, shell);
            t.RotateAround(shell.TransformPoint(c), Vector3.up, deg);
        }
        bool t03Left = LocalBox(t03, shell).c.x >= 0, t06Left = LocalBox(t06, shell).c.x >= 0;
        if (LocalBox(t03, shell).s.z > LocalBox(t03, shell).s.x) Turn(t03, t03Left ? -90f : 90f);
        if (LocalBox(t06, shell).s.z > LocalBox(t06, shell).s.x) Turn(t06, t06Left ? -90f : 90f);
        Physics.SyncTransforms();

        var s01 = LocalBox(t01, shell).s; var s02 = LocalBox(t02, shell).s; var s03 = LocalBox(t03, shell).s;
        var s04 = LocalBox(t04, shell).s; var s05 = LocalBox(t05, shell).s; var s06 = LocalBox(t06, shell).s; var s07 = LocalBox(t07, shell).s;
        float farWidth = s03.x + s07.x + s06.x + 2 * TableGap;
        float halfW = Mathf.Max(MinHalfW, farWidth / 2f + WallGap);
        float colStart = NearZ + EntryClear;
        float colLenL = s04.z + s05.z + TableGap, colLenR = s01.z + s02.z + TableGap;
        float colEnd = colStart + Mathf.Max(colLenL, colLenR);
        float farDepth = Mathf.Max(s03.z, Mathf.Max(s06.z, s07.z));
        float farBack = colEnd + RowGap + farDepth;
        float newFar = farBack + WallGap;
        float len = newFar - NearZ, zc = (NearZ + newFar) / 2f;
        log.AppendLine($"\n- far row width {farWidth:F2}, half width {halfW:F2}, columns {colLenL:F2}/{colLenR:F2}, far depth {farDepth:F2}");

        void Place(Transform t, float x, float z)
        {
            var (c, s) = LocalBox(t, shell);
            MoveTo(t, shell, c, new Vector3(x, c.y, z));
            log.AppendLine($"- {t.name} -> x {x:F2} z {z:F2} (size {s.x:F2} x {s.z:F2})");
        }
        // which side wall does each column belong to? keep the current sides (x>0 = shell left)
        bool leftIs45 = LocalBox(t04, shell).c.x >= 0;
        float sL = leftIs45 ? 1f : -1f;
        float z = colStart;
        Place(t04, sL * (halfW - WallGap - s04.x / 2f), z + s04.z / 2f); z += s04.z + TableGap;
        Place(t05, sL * (halfW - WallGap - s05.x / 2f), z + s05.z / 2f);
        z = colStart;
        Place(t01, -sL * (halfW - WallGap - s01.x / 2f), z + s01.z / 2f); z += s01.z + TableGap;
        Place(t02, -sL * (halfW - WallGap - s02.x / 2f), z + s02.z / 2f);
        // far row: 03 on the 01/02 side, 06 on the 04/05 side, exercise table in the middle
        float x03 = -sL * (farWidth / 2f - s03.x / 2f);
        float x06 = sL * (farWidth / 2f - s06.x / 2f);
        float x07 = x03 + sL * (s03.x / 2f + TableGap + s07.x / 2f);
        Place(t03, x03, farBack - s03.z / 2f);
        Place(t07, x07, farBack - s07.z / 2f);
        Place(t06, x06, farBack - s06.z / 2f);

        // crate table in the middle of the U, a step in from the door
        float centreZ = (colStart + colEnd) / 2f;
        if (centre) Place(centre, 0f, centreZ);
        float interior = 2f * halfW - 2f * WallGap - Mathf.Max(s01.x, s04.x) - Mathf.Max(s02.x, s05.x);
        if (centre) log.AppendLine($"- aisles beside the crate table: {(interior - LocalBox(centre, shell).s.x) / 2f:F2} m each, room {2 * halfW:F2} x {len:F2} m (was {2 * oldHalfW:F2} x {oldFar - NearZ:F2})");

        // ---------- shell ----------
        void Set(string n, Vector3 lp, Vector3 ls)
        {
            var t = shell.Find(n); if (!t) { log.AppendLine("- missing " + n); return; }
            t.localPosition = lp; t.localScale = ls;
        }
        var fl = shell.Find("Floor");
        Set("Floor", new Vector3(0, fl.localPosition.y, zc), new Vector3(2 * halfW + 0.1f, fl.localScale.y, len + 0.1f));
        var ce = shell.Find("Ceiling");
        Set("Ceiling", new Vector3(0, ce.localPosition.y, zc), new Vector3(2 * halfW + 0.1f, ce.localScale.y, len + 0.1f));
        var wf = shell.Find("Wall_Far");
        Set("Wall_Far", new Vector3(0, wf.localPosition.y, newFar), new Vector3(2 * halfW + 0.1f, wf.localScale.y, wf.localScale.z));
        var wl = shell.Find("Wall_Left");
        Set("Wall_Left", new Vector3(halfW, wl.localPosition.y, zc), new Vector3(wl.localScale.x, wl.localScale.y, len + 0.1f));
        Set("Wall_Right", new Vector3(-halfW, wl.localPosition.y, zc), new Vector3(wl.localScale.x, wl.localScale.y, len + 0.1f));
        var nl = shell.Find("Wall_Near_L"); float nlL = -0.95f, nlR = halfW + 0.05f;
        Set("Wall_Near_L", new Vector3((nlL + nlR) / 2f, nl.localPosition.y, nl.localPosition.z), new Vector3(nlR - nlL, nl.localScale.y, nl.localScale.z));
        var nr = shell.Find("Wall_Near_R"); float nrL = -halfW - 0.05f, nrR = -1.95f;
        Set("Wall_Near_R", new Vector3((nrL + nrR) / 2f, nr.localPosition.y, nr.localPosition.z), new Vector3(nrR - nrL, nr.localScale.y, nr.localScale.z));
        var sf = shell.Find("Skirting_Far");
        Set("Skirting_Far", new Vector3(0, sf.localPosition.y, newFar - 0.06f), new Vector3(2 * halfW - 0.1f, sf.localScale.y, sf.localScale.z));
        var sl = shell.Find("Skirting_Left");
        Set("Skirting_Left", new Vector3(halfW - 0.06f, sl.localPosition.y, zc), new Vector3(sl.localScale.x, sl.localScale.y, len - 0.1f));
        Set("Skirting_Right", new Vector3(-(halfW - 0.06f), sl.localPosition.y, zc), new Vector3(sl.localScale.x, sl.localScale.y, len - 0.1f));
        var fr = fl.GetComponent<Renderer>();
        if (fr && fr.sharedMaterial && fr.sharedMaterial.name.StartsWith("S05_HC"))
            fr.sharedMaterial.mainTextureScale = new Vector2((2 * halfW) / 1.2f, len / 1.2f);

        // ---------- post-it board stays on the far wall ----------
        var board = props.Find("Board_PostIts");
        if (board)
        {
            var (c, s) = LocalBox(board, shell);
            float offset = oldFar - c.z;
            MoveTo(board, shell, c, new Vector3(0f, c.y, newFar - offset));
            log.AppendLine($"- post-it board on the far wall (width {s.x:F2})");
        }

        // ---------- guide arrows inside the door + room intro sign ----------
        var guide = GameObject.Find("AF_Guide_ToHealthRoom");
        if (guide)
        {
            var arrows = guide.transform.Cast<Transform>().Where(a => a.name.StartsWith("AF_FloorArrow_")).OrderBy(a => a.name).ToList();
            var inside = arrows.Where(a => shell.InverseTransformPoint(a.position).z > NearZ + 0.1f).ToList();
            Vector3 target = new Vector3(0f, 0f, centreZ - (centre ? LocalBox(centre, shell).s.z / 2f : 0.6f) - 0.25f);
            var pts = new List<Vector3>();
            for (int i = 0; i < inside.Count; i++)
            {
                float k = (i + 1f) / (inside.Count + 1f);
                pts.Add(Vector3.Lerp(new Vector3(-1.45f, 0, NearZ + 0.15f), target, k));
            }
            for (int i = 0; i < inside.Count; i++)
            {
                var a = inside[i];
                var oldNext = i < inside.Count - 1 ? inside[i + 1].position : a.position + a.forward;
                var oldDir = oldNext - a.position; oldDir.y = 0;
                var w = shell.TransformPoint(pts[i]);
                var nextW = shell.TransformPoint(i < pts.Count - 1 ? pts[i + 1] : target);
                var newDir = nextW - w; newDir.y = 0;
                a.position = new Vector3(w.x, a.position.y, w.z);
                if (oldDir.sqrMagnitude > 1e-4f && newDir.sqrMagnitude > 1e-4f)
                    a.rotation = Quaternion.FromToRotation(oldDir.normalized, newDir.normalized) * a.rotation;
            }
            log.AppendLine($"- {inside.Count} floor arrows inside the door re-aimed at the crate table");
        }
        var intro = GameObject.Find("AF_Sign_RoomIntro");
        if (!intro) { var ir = FindInactive("AF_Sign_RoomIntro"); intro = ir ? ir.gameObject : null; }
        if (intro)
        {
            var p = shell.TransformPoint(new Vector3(0f, 2.15f, centreZ - 0.35f));
            intro.transform.position = new Vector3(p.x, shell.position.y + 2.15f, p.z);
            log.AppendLine("- room intro sign above the crate table");
        }

        // ---------- ceiling lights: 2 x 2 panels ----------
        var panels = lights.Cast<Transform>().Where(t => t.name == "Panel").OrderBy(t => t.localPosition.z).ThenBy(t => t.localPosition.x).ToList();
        var points = lights.Cast<Transform>().Where(t => t.name == "Point").OrderBy(t => t.localPosition.z).ThenBy(t => t.localPosition.x).ToList();
        float[] rows = { NearZ + len * 0.28f, NearZ + len * 0.72f };
        for (int i = 0; i < panels.Count; i++)
        {
            bool on = i < 4;
            panels[i].gameObject.SetActive(on);
            if (i < points.Count) points[i].gameObject.SetActive(on);
            if (!on) continue;
            float x = (i % 2 == 0 ? -1f : 1f) * halfW * 0.48f;
            float zz = rows[i / 2];
            panels[i].localPosition = new Vector3(x, panels[i].localPosition.y, zz);
            if (i < points.Count) points[i].localPosition = new Vector3(x, points[i].localPosition.y, zz);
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
            l.lightmapBakeType = LightmapBakeType.Baked; l.intensity = 4.0f; l.range = 6f;
            l.color = new Color(1f, 0.965f, 0.92f); l.shadows = LightShadows.Soft;
        }
        log.AppendLine("- ceiling lights: 4 panels (2 x 2)");

        // ---------- light probes ----------
        var lpgT = lights.Find("LightProbes");
        if (lpgT && lpgT.GetComponent<LightProbeGroup>())
        {
            var pts = new List<Vector3>();
            for (int ix = 0; ix < 4; ix++) for (int iz = 0; iz < 5; iz++) foreach (float hy in new[] { 0.3f, 1.1f, 2.2f })
                    {
                        float x = -halfW + 0.3f + ix * (2 * halfW - 0.6f) / 3f;
                        float zz = NearZ + 0.3f + iz * (len - 0.6f) / 4f;
                        pts.Add(lpgT.InverseTransformPoint(shell.TransformPoint(new Vector3(x, hy, zz))));
                    }
            lpgT.GetComponent<LightProbeGroup>().probePositions = pts.ToArray();
            log.AppendLine($"- light probes rebuilt: {pts.Count}");
        }

        // anything left outside the new walls?
        foreach (var r in GameObject.Find("HealthChoice_Room").GetComponentsInChildren<Renderer>())
        {
            var lp = shell.InverseTransformPoint(r.bounds.center);
            if (lp.z > NearZ && (Mathf.Abs(lp.x) > halfW + 0.05f || lp.z > newFar + 0.05f) && !r.transform.IsChildOf(shell))
                log.AppendLine($"  ! outside the walls: {r.name} at {lp}");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        var rigLights = new List<Light>();
        if (rig) foreach (var l in rig.GetComponentsInChildren<Light>(true)) if (l.enabled) { rigLights.Add(l); l.enabled = false; }
        var t0 = System.DateTime.Now;
        bool ok = Lightmapping.Bake();
        log.AppendLine($"- bake ok={ok} in {(System.DateTime.Now - t0).TotalSeconds:F0}s");
        foreach (var l in rigLights) if (l) l.enabled = true;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Shoot("hcc_after", shell, rig, halfW, newFar);
        File.WriteAllText("SceneCaptures/health_room_compact.md", log.ToString());
        Debug.Log("[HCC]\n" + log);
    }

    static Transform FindInactive(string name)
    {
        foreach (var r in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
        {
            var t = r.GetComponentsInChildren<Transform>(true).FirstOrDefault(x => x.name == name);
            if (t) return t;
        }
        return null;
    }

    static (Vector3 c, Vector3 s) LocalBox(Transform t, Transform shell)
    {
        bool any = false; Vector3 mn = Vector3.one * 1e9f, mx = -Vector3.one * 1e9f;
        foreach (var mf in t.GetComponentsInChildren<MeshFilter>())
        {
            if (!mf.sharedMesh || !mf.GetComponent<Renderer>() || !mf.GetComponent<Renderer>().enabled) continue;
            if (!mf.name.EndsWith("_Table") && t.name.StartsWith("Table_")) continue;   // the table top decides the footprint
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
        S("_1_door.png", new Vector3(-1.45f, 1.65f, NearZ + 0.3f), new Vector3(0.2f, 0.5f, (NearZ + farZ) / 2f + 0.8f), 80f);
        S("_2_far.png", new Vector3(halfW - 0.4f, 1.7f, farZ - 0.4f), new Vector3(-0.6f, 0.4f, NearZ + 1.5f), 80f);
        S("_3_high.png", new Vector3(0f, 2.7f, NearZ + 0.1f), new Vector3(0f, 0f, (NearZ + farZ) / 2f + 0.6f), 84f);
        S("_4_centre.png", new Vector3(0.9f, 1.6f, (NearZ + farZ) / 2f - 0.4f), new Vector3(-0.6f, 0.8f, farZ), 80f);
    }
}
#endif
