// Scene 04: station panels turn to the player but must never sink into a wall.
// Menu: Tools/Claude Look/Exam: panels clear of walls (Scene 04)
//  - turns on FaceViewer.avoidWalls for the four station panels
//  - reports which walls / fixed objects the panels can see around them (colliders)
//  - simulates the player standing all around each station and checks no panel corner goes through a wall
//  - pictures, saves the scene; log in SceneCaptures/clinic/walls.md
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudePanelWalls
{
    static string OutDir => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures", "clinic");
    static readonly StringBuilder log = new StringBuilder();

    static readonly (string panel, Vector3 spot)[] Panels =
    {
        ("Station1_Panel", new Vector3(1.05f, -2.3f, 7.45f)),
        ("Station2_BP_Panel", new Vector3(-1.0f, -2.3f, 4.75f)),
        ("Station3_Blood_Panel", new Vector3(1.05f, -2.3f, 5.30f)),
        ("Station4_Analyzer_Panel", new Vector3(2.10f, -2.3f, 6.20f)),
    };
    const float EyeY = -1.57f;

    static bool Blocks(Collider c, Transform panel)
    {
        if (c == null || c.isTrigger) return false;
        if (c.transform.IsChildOf(panel)) return false;
        if (c.attachedRigidbody != null) return false;
        if (c is CharacterController) return false;
        if (c.GetComponentInParent<Canvas>() != null) return false;
        return true;
    }

    [MenuItem("Tools/Claude Look/Exam: panels clear of walls (Scene 04)")]
    static void Run()
    {
        log.Clear();
        log.AppendLine("# Station panels vs walls\n");
        Directory.CreateDirectory(OutDir);
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        Physics.SyncTransforms();

        foreach (var (name, spot) in Panels)
        {
            var t = all.FirstOrDefault(x => x && x.name == name);
            if (!t) { log.AppendLine($"- {name}: not found"); continue; }
            var fv = t.GetComponent<FaceViewer>();
            if (!fv) { log.AppendLine($"- {name}: no FaceViewer"); continue; }
            Undo.RecordObject(fv, "panel walls");
            fv.avoidWalls = true; fv.wallGap = 0.05f;
            EditorUtility.SetDirty(fv);

            var home = t.position; var homeRot = t.rotation;
            fv.SetHome(home);
            var h = fv.HalfSize();
            log.AppendLine($"## {name}: home {home:F2}, {h.x * 2:F2}×{h.y * 2:F2} m");

            // what fixed things are around the panel (walls etc.)
            for (int a = 0; a < 360; a += 45)
            {
                var dir = Quaternion.Euler(0, a, 0) * Vector3.forward;
                var hs = Physics.RaycastAll(home, dir, 1.5f, ~0, QueryTriggerInteraction.Ignore).Where(x => Blocks(x.collider, t)).OrderBy(x => x.distance).ToList();
                if (hs.Count > 0) log.AppendLine($"  - {a,3}°: {hs[0].collider.name} ({hs[0].collider.GetType().Name}) at {hs[0].distance:F2} m");
            }

            // the player all around the station
            int bad = 0, tried = 0; float worstPush = 0f;
            foreach (float r in new[] { 0.3f, 0.8f, 1.3f, 2.0f })
                for (int a = 0; a < 360; a += 30)
                {
                    var eye = new Vector3(spot.x, EyeY, spot.z) + Quaternion.Euler(0, a, 0) * Vector3.forward * r;
                    // only places a player can stand: not through a wall from the station spot, not on top of the panel
                    var from = new Vector3(spot.x, EyeY, spot.z);
                    if (Physics.Linecast(from, eye, out var blk, ~0, QueryTriggerInteraction.Ignore) && Blocks(blk.collider, t)) continue;
                    if (Vector3.Distance(new Vector3(eye.x, 0, eye.z), new Vector3(home.x, 0, home.z)) < 0.5f) continue;
                    tried++;
                    fv.SetHome(home);
                    fv.FaceNow(eye);
                    Physics.SyncTransforms();
                    worstPush = Mathf.Max(worstPush, (t.position - home).magnitude);
                    string hit = Through(t, h, out var what);
                    if (hit != null) { bad++; if (bad <= 6) log.AppendLine($"  - player at {eye:F2}: corner {hit} goes into {what}"); }
                }
            log.AppendLine($"  - {tried} player spots tried, {bad} with a corner in a wall; panel moved at most {worstPush:F2} m from home");
            fv.SetHome(home);
            t.SetPositionAndRotation(home, homeRot);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine("\n- Scene 04 saved");

        // pictures: the weight/height panel seen from the door side and from its spot
        var rig = all.FirstOrDefault(x => x && x.name == "XR Rig Advanced");
        var p1 = all.FirstOrDefault(x => x && x.name == "Station1_Panel");
        if (p1)
        {
            var fv = p1.GetComponent<FaceViewer>(); var home = p1.position; var rot = p1.rotation;
            foreach (var (file, eye) in new[] { ("walls_anthro_from_side", new Vector3(0.2f, EyeY, 6.6f)), ("walls_anthro_from_spot", new Vector3(1.05f, EyeY, 7.45f)), ("walls_anthro_far", new Vector3(1.6f, EyeY, 6.3f)) })
            {
                fv.SetHome(home); fv.FaceNow(eye);
                ClaudeSceneCapture.Capture(Path.Combine(OutDir, file + ".png"), eye, Quaternion.LookRotation(p1.position - eye), 75f, rig ? rig.gameObject : null);
                log.AppendLine($"- {file}: panel at {p1.position:F2}");
            }
            fv.SetHome(home); p1.SetPositionAndRotation(home, rot);
        }
        File.WriteAllText(Path.Combine(OutDir, "walls.md"), log.ToString());
        Debug.Log(log.ToString());
    }

    /// <summary>Which corner / edge point of the panel lies past a wall (line from the centre crosses a fixed collider).</summary>
    static string Through(Transform t, Vector2 h, out string what)
    {
        what = null;
        var c = t.position; var right = t.right; var up = t.up; var back = t.forward;
        var pts = new (string n, Vector3 p)[]
        {
            ("top-left", c - right * h.x + up * h.y), ("top-right", c + right * h.x + up * h.y),
            ("bottom-left", c - right * h.x - up * h.y), ("bottom-right", c + right * h.x - up * h.y),
            ("left", c - right * h.x), ("right", c + right * h.x), ("back", c + back * 0.02f),
        };
        foreach (var (n, p) in pts)
        {
            foreach (var hit in Physics.RaycastAll(c, (p - c).normalized, (p - c).magnitude, ~0, QueryTriggerInteraction.Ignore))
                if (Blocks(hit.collider, t)) { what = hit.collider.name; return n; }
            foreach (var col in Physics.OverlapSphere(p, 0.005f, ~0, QueryTriggerInteraction.Ignore))
                if (Blocks(col, t)) { what = col.name + " (inside)"; return n; }
        }
        return null;
    }
}
