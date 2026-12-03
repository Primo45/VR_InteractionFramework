// Scene 05 + Scene 06 fixes:
//  05: the 3อ. 3ส. room is made just big enough for its tables (walls never cut into a table, board on the far wall
//      above the tables), the door opens flat against the inside wall instead of standing in the walkway, the room
//      sign above the door is larger and clear of the door; ViewZoom on the rig.
//  06: the result tablet stands free in front of the player at eye level and turns to where the player looks
//      (GazeFollowPanel on a pivot), never inside a wall (walls get colliders), patient position unchanged.
// Menu: Tools > Claude Look > Rooms: health room + door + result tablet (Scenes 05, 06)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeRooms3
{
    static readonly StringBuilder log = new StringBuilder();
    static string OutDir => System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
    const float WallHalf = 0.05f, Margin = 0.18f;

    [MenuItem("Tools/Claude Look/Rooms: health room + door + result tablet (Scenes 05, 06)")]
    public static void Run()
    {
        log.Clear(); log.AppendLine("# Rooms fix\n");
        Directory.CreateDirectory(OutDir);
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        try { Scene05(); } catch (System.Exception e) { log.AppendLine("- 05 FAILED " + e); }
        try { Scene06(); } catch (System.Exception e) { log.AppendLine("- 06 FAILED " + e); }
        File.WriteAllText(System.IO.Path.Combine(OutDir, "rooms3.md"), log.ToString());
        Debug.Log(log.ToString());
    }

    // =========================================================================== 05
    static void Scene05()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_05_SelectPingPong.unity", OpenSceneMode.Single);
        log.AppendLine("## Scene 05");
        var shell = Find("Room_Shell"); var props = Find("HealthChoice_Props");
        var rig = Find("XR Rig Advanced");
        if (!shell || !props) { log.AppendLine("- room shell / props missing"); return; }
        Shoot("rooms3_05_before.png", shell, rig);

        // ---------- room size from the tables (shell-local)
        float maxX = 0f, maxZ = 0f, nearZ = shell.Find("Wall_Near_L").localPosition.z;
        float farTablesTop = 0f;
        foreach (Transform t in props)
        {
            if (!t.name.StartsWith("Table_")) continue;
            var (mn, mx) = LocalBox(t, shell);
            maxX = Mathf.Max(maxX, Mathf.Abs(mn.x), Mathf.Abs(mx.x));
            maxZ = Mathf.Max(maxZ, mx.z);
            if (mx.z > maxZ - 0.8f) farTablesTop = Mathf.Max(farTablesTop, mx.y);
        }
        float halfW = maxX + WallHalf + Margin;
        float far = maxZ + WallHalf + Margin;
        float oldHalf = shell.Find("Wall_Left").localPosition.x, oldFar = shell.Find("Wall_Far").localPosition.z;
        float len = far - nearZ, zc = (nearZ + far) / 2f;
        log.AppendLine($"- tables reach x ±{maxX:F2}, z {maxZ:F2} → room half width {oldHalf:F2} → {halfW:F2}, far wall {oldFar:F2} → {far:F2} (inner faces {Margin * 100f:F0} cm clear of every table)");

        void Set(string n, Vector3 lp, Vector3 ls) { var t = shell.Find(n); if (!t) { log.AppendLine("  - missing " + n); return; } t.localPosition = lp; t.localScale = ls; }
        var fl = shell.Find("Floor"); Set("Floor", new Vector3(0, fl.localPosition.y, zc), new Vector3(2 * halfW + 0.1f, fl.localScale.y, len + 0.1f));
        var ce = shell.Find("Ceiling"); Set("Ceiling", new Vector3(0, ce.localPosition.y, zc), new Vector3(2 * halfW + 0.1f, ce.localScale.y, len + 0.1f));
        var wf = shell.Find("Wall_Far"); Set("Wall_Far", new Vector3(0, wf.localPosition.y, far), new Vector3(2 * halfW + 0.1f, wf.localScale.y, wf.localScale.z));
        var wl = shell.Find("Wall_Left");
        Set("Wall_Left", new Vector3(halfW, wl.localPosition.y, zc), new Vector3(wl.localScale.x, wl.localScale.y, len + 0.1f));
        Set("Wall_Right", new Vector3(-halfW, wl.localPosition.y, zc), new Vector3(wl.localScale.x, wl.localScale.y, len + 0.1f));
        var nl = shell.Find("Wall_Near_L"); float nlL = -0.95f, nlR = halfW + 0.05f;
        Set("Wall_Near_L", new Vector3((nlL + nlR) / 2f, nl.localPosition.y, nl.localPosition.z), new Vector3(nlR - nlL, nl.localScale.y, nl.localScale.z));
        var nr = shell.Find("Wall_Near_R"); float nrL = -halfW - 0.05f, nrR = -1.95f;
        Set("Wall_Near_R", new Vector3((nrL + nrR) / 2f, nr.localPosition.y, nr.localPosition.z), new Vector3(nrR - nrL, nr.localScale.y, nr.localScale.z));
        var sf = shell.Find("Skirting_Far"); if (sf) Set("Skirting_Far", new Vector3(0, sf.localPosition.y, far - 0.06f), new Vector3(2 * halfW - 0.1f, sf.localScale.y, sf.localScale.z));
        var sl = shell.Find("Skirting_Left");
        if (sl)
        {
            Set("Skirting_Left", new Vector3(halfW - 0.06f, sl.localPosition.y, zc), new Vector3(sl.localScale.x, sl.localScale.y, len - 0.1f));
            Set("Skirting_Right", new Vector3(-(halfW - 0.06f), sl.localPosition.y, zc), new Vector3(sl.localScale.x, sl.localScale.y, len - 0.1f));
        }
        var fr = fl.GetComponent<Renderer>();
        if (fr && fr.sharedMaterial && fr.sharedMaterial.name.StartsWith("S05_HC")) fr.sharedMaterial.mainTextureScale = new Vector2(2 * halfW / 1.2f, len / 1.2f);

        // ---------- board: on the far wall, above everything on the far tables
        var board = props.Find("Board_PostIts");
        if (board)
        {
            var (mn, mx) = LocalBox(board, shell);
            float h = mx.y - mn.y, depth = mx.z - mn.z;
            float bottom = Mathf.Max(mn.y, farTablesTop + 0.12f);
            float ceilY = ce.localPosition.y - ce.localScale.y / 2f;
            if (bottom + h > ceilY - 0.08f) bottom = ceilY - 0.08f - h;
            Vector3 c = (mn + mx) / 2f;
            Vector3 want = new Vector3(0f, bottom + h / 2f, far - WallHalf - depth / 2f - 0.005f);
            board.position += shell.TransformVector(want - c);
            log.AppendLine($"- post-it board on the far wall, bottom {bottom:F2} m (far tables up to {farTablesTop:F2} m)");
        }

        // ---------- ceiling lights spread over the new room
        var lights = Find("Room_Lights");
        if (lights)
        {
            float[] rows = { nearZ + len * 0.28f, nearZ + len * 0.72f };
            var panels = lights.Cast<Transform>().Where(t => t.name == "Panel" && t.gameObject.activeSelf).OrderBy(t => t.localPosition.z).ThenBy(t => t.localPosition.x).ToList();
            var points = lights.Cast<Transform>().Where(t => t.name == "Point" && t.gameObject.activeSelf).OrderBy(t => t.localPosition.z).ThenBy(t => t.localPosition.x).ToList();
            for (int i = 0; i < panels.Count && i < 4; i++)
            {
                float x = (i % 2 == 0 ? -1f : 1f) * halfW * 0.48f, z = rows[i / 2];
                panels[i].localPosition = new Vector3(x, panels[i].localPosition.y, z);
                if (i < points.Count) points[i].localPosition = new Vector3(x, points[i].localPosition.y, z);
            }
            var area = lights.Find("Area_Panels");
            if (area)
            {
                var al = area.Cast<Transform>().ToList();
                for (int i = 0; i < al.Count && i < panels.Count; i++) { var b = panels[i].GetComponent<Renderer>().bounds; al[i].position = new Vector3(b.center.x, b.min.y - 0.02f, b.center.z); }
            }
        }

        // ---------- door: opens flat against the inside wall (no longer stands in the walkway)
        var door = Object.FindFirstObjectByType<HealthRoomDoor>(FindObjectsInactive.Include);
        if (door)
        {
            var db = R(door.transform);
            Vector3 inward = shell.TransformDirection(Vector3.forward); inward.y = 0; inward.Normalize();
            Vector3 wallPlane = shell.TransformPoint(new Vector3(0, 0, nearZ));
            float closed = Vector3.Dot(db.center - wallPlane, inward);
            float thick = Mathf.Abs(Vector3.Dot(db.size, new Vector3(Mathf.Abs(inward.x), 0, Mathf.Abs(inward.z))));
            thick = Mathf.Clamp(thick, 0.03f, 0.2f);
            float want = WallHalf + thick / 2f + 0.012f;
            Vector3 hinge0 = door.hingeWorld;
            if (Mathf.Abs(door.openAngle) < 150f)        // first time only: move the hinge line to the inside face
            {
                float a0 = Vector3.Dot(hinge0 - db.center, inward);
                door.hingeWorld = hinge0 + inward * ((want - closed) / 2f - a0);
            }
            float sign = Mathf.Sign(door.openAngle == 0 ? 1f : door.openAngle);
            // which way is "into the room"? test the 90° pose
            Vector3 p90 = door.hingeWorld + Quaternion.AngleAxis(90f * sign, Vector3.up) * (db.center - door.hingeWorld);
            if (Vector3.Dot(p90 - wallPlane, inward) < 0) sign = -sign;
            door.openAngle = 176f * sign;
            door.duration = 2.0f;
            EditorUtility.SetDirty(door);
            Vector3 p176 = door.hingeWorld + Quaternion.AngleAxis(door.openAngle, Vector3.up) * (db.center - door.hingeWorld);
            log.AppendLine($"- door: opens {door.openAngle:F0}° and ends flat on the inside wall (centre {Vector3.Dot(p176 - wallPlane, inward):F3} m in from the wall line, thickness {thick:F2}); hinge {hinge0:F3} → {door.hingeWorld:F3}");
        }
        else log.AppendLine("- door not found");

        // ---------- room sign above the door: larger, clear of the door, readable
        var sign2 = Find("AF_Sign_Door");
        if (sign2 && door)
        {
            var rt = (RectTransform)sign2;
            if (!sign2.name.EndsWith("_x")) { }
            float s0 = sign2.localScale.x;
            if (s0 < 0.00125f) sign2.localScale = sign2.localScale * 1.3f;
            float hgt = rt.rect.height * sign2.lossyScale.y;
            float doorTop = R(door.transform).max.y;
            float ceil = Find("Ceiling") ? R(Find("Ceiling")).min.y : doorTop + 1f;
            float y = Mathf.Max(sign2.position.y, doorTop + 0.06f + hgt / 2f);
            y = Mathf.Min(y, ceil - 0.05f - hgt / 2f);
            sign2.position = new Vector3(sign2.position.x, y, sign2.position.z);
            log.AppendLine($"- room sign ×1.3 ({rt.rect.width * sign2.lossyScale.x:F2} × {hgt:F2} m), bottom {y - hgt / 2f:F2} above the door top {doorTop:F2}");
        }

        // ---------- zoom on the rig
        if (rig && !rig.GetComponent<ViewZoom>()) rig.gameObject.AddComponent<ViewZoom>();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Shoot("rooms3_05_after.png", shell, rig);
        if (door)
        {
            var dc = R(door.transform).center;
            Vector3 inward = shell.TransformDirection(Vector3.forward); inward.y = 0; inward.Normalize();
            Cap("rooms3_05_door_out.png", dc - inward * 2.2f + Vector3.up * 0.3f, dc + Vector3.up * 0.5f, 70f, rig);
            // the door fully open
            var t0 = door.transform.position; var r0 = door.transform.rotation;
            var q = Quaternion.AngleAxis(door.openAngle, Vector3.up);
            door.transform.SetPositionAndRotation(door.hingeWorld + q * (t0 - door.hingeWorld), q * r0);
            Cap("rooms3_05_door_open_inside.png", dc + inward * 2.4f + Vector3.up * 0.4f, dc + inward * 0.2f, 75f, rig);
            door.transform.SetPositionAndRotation(t0, r0);
        }
    }

    static (Vector3 mn, Vector3 mx) LocalBox(Transform t, Transform space)
    {
        var rs = t.GetComponentsInChildren<Renderer>(true).Where(r => !r.GetComponentInParent<Canvas>(true)).ToArray();
        Vector3 mn = Vector3.one * 1e9f, mx = -Vector3.one * 1e9f;
        foreach (var r in rs)
        {
            var b = r.bounds;
            for (int i = 0; i < 8; i++)
            {
                var c = new Vector3((i & 1) == 0 ? b.min.x : b.max.x, (i & 2) == 0 ? b.min.y : b.max.y, (i & 4) == 0 ? b.min.z : b.max.z);
                var l = space.InverseTransformPoint(c);
                mn = Vector3.Min(mn, l); mx = Vector3.Max(mx, l);
            }
        }
        return (mn, mx);
    }

    static void Shoot(string file, Transform shell, Transform rig)
    {
        var top = shell.TransformPoint(new Vector3(0, 7.2f, 6.0f));
        Cap(file, top, shell.TransformPoint(new Vector3(0, 0, 6.0f)) + shell.TransformDirection(Vector3.forward) * 0.01f, 70f, rig);
        Cap(file.Replace(".png", "_in.png"), shell.TransformPoint(new Vector3(0, 1.6f, 3.6f)), shell.TransformPoint(new Vector3(0, 1.0f, 7.5f)), 80f, rig);
    }

    // =========================================================================== 06
    static void Scene06()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_06_Result.unity", OpenSceneMode.Single);
        log.AppendLine("## Scene 06");
        var ctrl = Object.FindFirstObjectByType<ResultCaseController>();
        var rig = Find("XR Rig Advanced");
        if (!ctrl || !ctrl.txtName) { log.AppendLine("- result controller missing"); return; }
        var screen = ctrl.txtName.canvas.rootCanvas.transform;
        var tablet = Find("ResultTablet") ?? screen;
        // walls must block (the tablet keeps out of them)
        int added = 0;
        foreach (var w in All().Where(t => t.name.StartsWith("Wall_") && t.GetComponent<Renderer>() && !t.GetComponent<Collider>()))
        {
            var bc = w.gameObject.AddComponent<BoxCollider>(); added++;
        }
        log.AppendLine($"- {added} walls got colliders");
        // pivot at the screen centre, forward = the screen's forward (the reading side faces -forward = the player)
        var pivot = tablet.parent && tablet.parent.name == "ResultTabletPivot" ? tablet.parent : null;
        if (!pivot)
        {
            pivot = new GameObject("ResultTabletPivot").transform;
            pivot.SetParent(tablet.parent, false);
            Vector3 sc = ((RectTransform)screen).TransformPoint(((RectTransform)screen).rect.center);
            Vector3 f = screen.forward; f.y = 0; f.Normalize();
            pivot.SetPositionAndRotation(sc, Quaternion.LookRotation(f, Vector3.up));
            tablet.SetParent(pivot, true);
        }
        var gf = pivot.GetComponent<GazeFollowPanel>(); if (!gf) gf = pivot.gameObject.AddComponent<GazeFollowPanel>();
        gf.distance = 0.9f; gf.heightOffset = -0.08f; gf.followAngle = 38f; gf.sideOffset = 16f; gf.clearAngle = 24f; gf.avoidWalls = true; gf.minDistance = 0.5f;
        var spot = Find("PatientSpot"); var seat = spot ? spot.Find("SeatPoint") : null;
        gf.keepClear = seat ? seat : spot;
        EditorUtility.SetDirty(gf);
        // size: about 0.85 m wide (big, easy to read at 0.9 m)
        float w0 = ((RectTransform)screen).rect.width * screen.lossyScale.x;
        if (Mathf.Abs(w0 - 0.85f) > 0.03f) { tablet.localScale *= 0.85f / Mathf.Max(0.01f, w0); }
        log.AppendLine($"- result tablet on a pivot that follows the player's gaze at eye level (0.9 m, keeps clear of the patient and the walls), width {((RectTransform)screen).rect.width * screen.lossyScale.x:F2} m");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    // =========================================================================== helpers
    static IEnumerable<Transform> All() => UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true));
    static Transform Find(string name) => All().FirstOrDefault(t => t.name == name);
    static Bounds R(Transform t)
    {
        var rs = t.GetComponentsInChildren<Renderer>(true).Where(r => !r.GetComponentInParent<Canvas>(true)).ToArray();
        if (rs.Length == 0) return new Bounds(t.position, Vector3.zero);
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b;
    }
    static void Cap(string file, Vector3 eye, Vector3 target, float fov, Transform rig)
    {
        try { ClaudeSceneCapture.Capture(System.IO.Path.Combine(OutDir, file), eye, Quaternion.LookRotation(target - eye), fov, rig ? rig.gameObject : null); log.AppendLine($"- capture {file}"); }
        catch (System.Exception e) { log.AppendLine($"- capture {file} failed {e.Message}"); }
    }
}
