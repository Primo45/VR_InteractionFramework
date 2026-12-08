#if UNITY_EDITOR
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Scene 04, blood station only: the blood-draw steps canvas (Station3_Blood_Panel) is fixed flat on the wall behind
/// the blood table, so it never floats out over the instruments. Its FaceViewer (turn / slide toward the player)
/// is switched off for this one panel; every other panel is left exactly as it is.
/// </summary>
public static class ClaudeBloodPanelWall
{
    [MenuItem("Tools/Claude Props/Blood canvas flat on the wall (Scene 04)")]
    static void Run()
    {
        var log = new StringBuilder("# Blood canvas on the wall\n\n");
        var scene = EditorSceneManager.GetActiveScene();
        if (!scene.name.Contains("Scene_04")) { Debug.LogError("[Claude] open Scene_04_PhysicalExam first"); return; }
        var c = Object.FindFirstObjectByType<ExamStationsController>(FindObjectsInactive.Include);
        var panel = c ? c.panelBlood : null;
        if (!panel) { Debug.LogError("[Claude] blood panel not found"); return; }
        var t = panel.transform;
        log.Append($"- {panel.name} before: {t.position:F3} rot {t.eulerAngles:F0}\n");

        // the wall behind: the panel's forward points away from the room (into the wall)
        var set = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(x => x.name == "Blood_Collection_Set" && x.gameObject.scene.IsValid());
        Vector3 from = t.position;
        Vector3 dir = t.forward; dir.y = 0; dir.Normalize();
        RaycastHit best = default; bool found = false;
        foreach (var d in new[] { dir, -dir, Vector3.forward, Vector3.back, Vector3.left, Vector3.right })
        {
            foreach (var h in Physics.RaycastAll(from, d, 1.5f, ~0, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance))
            {
                if (h.collider.transform.IsChildOf(t) || h.collider.attachedRigidbody || h.collider.GetComponentInParent<Canvas>()) continue;
                if (Mathf.Abs(h.normal.y) > 0.3f) continue;                       // walls only
                if (!found || h.distance < best.distance) { best = h; found = true; }
                break;
            }
            if (found && d == dir) break;                                          // the wall straight behind it wins
        }
        if (!found) { Debug.LogError("[Claude] no wall found behind the blood canvas"); return; }
        Vector3 n = best.normal; n.y = 0; n.Normalize();
        log.Append($"- wall {best.collider.name} at {best.point:F3}, {best.distance:F2} m away, facing {n:F2}\n");

        Undo.RecordObject(t, "blood canvas on the wall");
        t.rotation = Quaternion.LookRotation(-n, Vector3.up);                        // readable side to the room
        t.position = new Vector3(best.point.x, t.position.y, best.point.z) + n * 0.015f;
        var fv = panel.GetComponent<FaceViewer>();
        if (fv) { Undo.RecordObject(fv, "no turn"); fv.enabled = false; fv.SetHome(t.position); log.Append("- FaceViewer switched off for the blood canvas only (stays flat on the wall)\n"); }

        // never down over the instruments: its bottom stays above the tallest thing on the table
        var rt = (RectTransform)t; var cs = new Vector3[4]; rt.GetWorldCorners(cs);
        float bottom = Mathf.Min(cs[0].y, cs[3].y), top = Mathf.Max(cs[1].y, cs[2].y);
        if (set)
        {
            float itemsTop = set.GetComponentsInChildren<Renderer>().Where(r => r.enabled && !r.GetComponentInParent<Canvas>() && !(r is LineRenderer)).Select(r => r.bounds.max.y).DefaultIfEmpty(bottom).Max();
            if (bottom < itemsTop + 0.10f) { float up = itemsTop + 0.10f - bottom; t.position += Vector3.up * up; log.Append($"- raised {up * 100f:F0} cm so it clears the instruments\n"); }
            log.Append($"- instruments top y {itemsTop:F3}\n");
        }
        // nothing on the wall (clock, poster, cabinet) may cover it: slide it down below such a thing,
        // as long as it still clears the instruments
        rt.GetWorldCorners(cs);
        {
            float minX = cs.Min(p => p.x), maxX = cs.Max(p => p.x), minZ = cs.Min(p => p.z), maxZ = cs.Max(p => p.z);
            float pb = cs.Min(p => p.y), pt = cs.Max(p => p.y);
            float floorLimit = set ? set.GetComponentsInChildren<Renderer>().Where(r => r.enabled && !r.GetComponentInParent<Canvas>() && !(r is LineRenderer)).Select(r => r.bounds.max.y).DefaultIfEmpty(pb).Max() + 0.10f : pb;
            float lowestCover = float.MaxValue; string coverName = null;
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (!r.enabled || r is LineRenderer || r is ParticleSystemRenderer || r.GetComponentInParent<Canvas>() || r.transform.IsChildOf(t)) continue;
                if (set && r.transform.IsChildOf(set)) continue;
                var b = r.bounds;
                if (b.size.x > 3f || b.size.z > 3f || b.size.y > 2.5f) continue;                       // walls, floor, the room
                // in front of the wall, within 0.3 m of the panel plane, overlapping it sideways and up/down
                float dPlane = Vector3.Dot(b.center - t.position, n);
                if (dPlane < -0.05f || dPlane - Vector3.Dot(b.extents, new Vector3(Mathf.Abs(n.x), Mathf.Abs(n.y), Mathf.Abs(n.z))) > 0.3f) continue;
                if (b.max.x < minX || b.min.x > maxX || b.max.z < minZ || b.min.z > maxZ) continue;
                if (b.max.y < pb || b.min.y > pt) continue;
                if (b.center.y < t.position.y) continue;                                               // only things over its upper half
                if (b.min.y < lowestCover) { lowestCover = b.min.y; coverName = r.name; }
            }
            // things with colliders (or merged decor meshes): look at the panel's upper half from the room side
            for (float fx = 0.1f; fx <= 0.9f; fx += 0.2f)
                for (float fy = 0.55f; fy <= 1.0f; fy += 0.075f)
                {
                    Vector3 onPanel = Vector3.Lerp(Vector3.Lerp(cs[0], cs[3], fx), Vector3.Lerp(cs[1], cs[2], fx), fy);
                    Vector3 from2 = onPanel + n * 0.6f;
                    foreach (var h in Physics.RaycastAll(from2, -n, 0.6f, ~0, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance))
                    {
                        if (h.collider.transform.IsChildOf(t) || h.collider.GetComponentInParent<Canvas>() || h.collider.attachedRigidbody) continue;
                        if (h.distance > 0.59f) break;                                         // the wall itself
                        if (h.point.y < lowestCover) { lowestCover = h.point.y; coverName = h.collider.name; }
                        break;
                    }
                }
            // what the panel shows its top under, by mesh: renderers in front of the wall over its upper part
            foreach (var mr in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
            {
                if (!mr.sharedMesh || mr.transform.IsChildOf(t) || (set && mr.transform.IsChildOf(set)) || mr.GetComponentInParent<Canvas>()) continue;
                var rr = mr.GetComponent<Renderer>(); if (!rr || !rr.enabled) continue;
                var bb = rr.bounds;
                if (bb.max.x < minX || bb.min.x > maxX || bb.max.z < minZ - 0.3f || bb.min.z > maxZ + 0.3f || bb.max.y < pb || bb.min.y > pt) continue;
                if (bb.size.x < 3f && bb.size.y < 2.5f) continue;                                   // small ones were checked above
                // a big merged mesh: test its vertices that lie in front of the panel's upper half
                var verts = mr.sharedMesh.vertices; var tr = mr.transform;
                for (int i = 0; i < verts.Length; i += 1)
                {
                    var w = tr.TransformPoint(verts[i]);
                    if (w.x < minX || w.x > maxX || w.y < t.position.y || w.y > pt) continue;
                    float dp = Vector3.Dot(w - t.position, n);
                    if (dp < 0.003f || dp > 0.3f) continue;
                    if (w.y < lowestCover) { lowestCover = w.y; coverName = mr.name + " (merged)"; }
                }
            }
            if (coverName != null)
            {
                float down = pt - (lowestCover - 0.03f);
                float room = pb - floorLimit;
                float move = Mathf.Min(down, Mathf.Max(0f, room));
                t.position += Vector3.down * move;
                log.Append($"- {coverName} on the wall covered its top: moved down {move * 100f:F0} cm{(move < down ? " (as far as the instruments allow)" : "")}\n");
            }
            else log.Append("- nothing on the wall covers it\n");
        }
        rt.GetWorldCorners(cs);
        log.Append($"- after: {t.position:F3} rot {t.eulerAngles:F0}; bottom y {Mathf.Min(cs[0].y, cs[3].y):F3}, top y {Mathf.Max(cs[1].y, cs[2].y):F3}, {Vector3.Distance(cs[0], cs[3]):F2} m wide\n");

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.Append($"- {scene.name} saved\n");

        bool was = panel.activeSelf; panel.SetActive(true);
        var stand = c.anchorBlood ? c.anchorBlood.position : t.position - t.forward * 1.2f;
        var eye = new Vector3(stand.x, t.position.y - 0.15f, stand.z);
        Shot(eye, t.position + Vector3.down * 0.35f, "SceneCaptures/blood_panel_wall.png");
        panel.SetActive(was);
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/blood_panel_wall.md", log.ToString());
        Debug.Log("[Claude] blood canvas on the wall");
    }

    static void Shot(Vector3 eye, Vector3 at, string file)
    {
        Directory.CreateDirectory("SceneCaptures");
        var go = new GameObject("tmpcam"); var cam = go.AddComponent<Camera>();
        cam.transform.position = eye; cam.transform.LookAt(at); cam.fieldOfView = 75; cam.nearClipPlane = 0.02f;
        var rt = new RenderTexture(1280, 1000, 24); cam.targetTexture = rt; cam.Render();
        RenderTexture.active = rt; var tex = new Texture2D(1280, 1000, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1280, 1000), 0, 0); tex.Apply(); RenderTexture.active = null;
        File.WriteAllBytes(file, tex.EncodeToPNG());
        cam.targetTexture = null; Object.DestroyImmediate(rt); Object.DestroyImmediate(go); Object.DestroyImmediate(tex);
    }
}
#endif
