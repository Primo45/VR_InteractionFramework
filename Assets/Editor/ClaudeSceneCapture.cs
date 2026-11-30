// Captures every scene in Build Settings: a player-eye view + a top-down plan (ceilings hidden),
// and writes a hierarchy/UI inventory. Output: <project>/SceneCaptures/
// Menu: Tools > Claude > Capture All Scenes (report)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeSceneCapture
{
    [MenuItem("Tools/Claude/Capture All Scenes (report)")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string startScene = EditorSceneManager.GetActiveScene().path;
        string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "SceneCaptures"));
        Directory.CreateDirectory(outDir);
        var md = new StringBuilder("# Scene inventory\n\n");

        foreach (var s in EditorBuildSettings.scenes.Where(x => x.enabled))
        {
            var scene = EditorSceneManager.OpenScene(s.path, OpenSceneMode.Single);
            string name = scene.name;
            EditorUtility.DisplayProgressBar("Capture", name, 0.5f);
            try
            {
                var roots = scene.GetRootGameObjects();
                var rig = roots.FirstOrDefault(g => g.activeInHierarchy && g.name.Contains("XR Rig"));
                Vector3 rp = rig ? rig.transform.position : Vector3.zero;
                Vector3 fwd = rig ? rig.transform.forward : Vector3.forward; fwd.y = 0; if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward; fwd.Normalize();
                Physics.SyncTransforms();
                float floorY = rp.y;
                var hits = Physics.RaycastAll(rp + Vector3.up * 0.5f, Vector3.down, 20f, ~0, QueryTriggerInteraction.Ignore)
                    .Where(h => !rig || !h.collider.transform.IsChildOf(rig.transform)).OrderBy(h => h.distance).ToList();
                if (hits.Count > 0) floorY = hits[0].point.y;

                // player eye view
                Capture(Path.Combine(outDir, name + "_1_player.png"), new Vector3(rp.x, floorY + 1.6f, rp.z), Quaternion.LookRotation(fwd + Vector3.down * 0.15f), 75f, rig);

                // top-down plan of the playable area (ceilings hidden)
                var rends = Object.FindObjectsOfType<Renderer>().Where(r => r.enabled && r.gameObject.activeInHierarchy
                              && !(r is ParticleSystemRenderer) && r.bounds.size.magnitude < 40f && r.bounds.size.magnitude > 0.01f
                              && (!rig || !r.transform.IsChildOf(rig.transform))).ToList();
                var hidden = rends.Where(r => { var n = r.name.ToLower(); return n.Contains("ceiling") || n.Contains("roof") || n.Contains("pendant") || n.Contains("cloud_lamp") || n.Contains("cloud"); }).ToList();
                foreach (var r in hidden) r.enabled = false;
                Bounds b = new Bounds(new Vector3(rp.x, floorY, rp.z), Vector3.one * 2f);
                foreach (var r in rends.Except(hidden)) if (Vector3.Distance(r.bounds.center, rp) < 15f) b.Encapsulate(r.bounds);
                float span = Mathf.Max(b.size.x, b.size.z);
                Vector3 camPos = new Vector3(b.center.x, floorY + span * 1.05f + 2f, b.center.z) - fwd * span * 0.35f;
                Capture(Path.Combine(outDir, name + "_2_top.png"), camPos, Quaternion.LookRotation((new Vector3(b.center.x, floorY, b.center.z) - camPos).normalized, fwd), 60f, null);
                foreach (var r in hidden) r.enabled = true;

                // inventory
                md.Append("## ").Append(name).Append("\n\n");
                foreach (var g in roots)
                {
                    md.Append("- ").Append(g.activeSelf ? "" : "(off) ").Append(g.name).Append(Summary(g)).Append('\n');
                    foreach (Transform c in g.transform)
                        if (c.childCount > 0 || c.GetComponents<Component>().Length > 2)
                            md.Append("  - ").Append(c.gameObject.activeSelf ? "" : "(off) ").Append(c.name).Append(Summary(c.gameObject)).Append('\n');
                }
                var texts = new List<string>();
                foreach (var t in Object.FindObjectsOfType<TMPro.TMP_Text>(true)) if (!string.IsNullOrWhiteSpace(t.text)) texts.Add(Clean(t.text));
                foreach (var t in Object.FindObjectsOfType<UnityEngine.UI.Text>(true)) if (!string.IsNullOrWhiteSpace(t.text)) texts.Add(Clean(t.text));
                if (texts.Count > 0) md.Append("\nUI text: ").Append(string.Join(" | ", texts.Distinct().Take(40))).Append('\n');
                var buttons = Object.FindObjectsOfType<UnityEngine.UI.Button>(true).Select(x => x.name + " -> " + string.Join(",", Enumerable.Range(0, x.onClick.GetPersistentEventCount()).Select(i => x.onClick.GetPersistentMethodName(i)))).ToList();
                if (buttons.Count > 0) md.Append("Buttons: ").Append(string.Join(" | ", buttons)).Append('\n');
                md.Append($"Grabbables: {Object.FindObjectsOfType<BNG.Grabbable>(true).Length}, Lights: {Object.FindObjectsOfType<Light>().Length}, floor y {floorY:F2}, rig {rp}\n\n");
            }
            catch (System.Exception e) { md.Append("capture error: ").Append(e.Message).Append("\n\n"); Debug.LogException(e); }
        }
        EditorUtility.ClearProgressBar();
        File.WriteAllText(Path.Combine(outDir, "scene_inventory.md"), md.ToString(), Encoding.UTF8);
        if (!string.IsNullOrEmpty(startScene)) EditorSceneManager.OpenScene(startScene, OpenSceneMode.Single);
        Debug.Log("[SceneCapture] done -> " + outDir);
        EditorUtility.RevealInFinder(outDir);
    }

    static string Summary(GameObject g)
    {
        var comps = g.GetComponents<Component>().Where(c => c && !(c is Transform) && !(c is MeshFilter) && !(c is CanvasRenderer))
                     .Select(c => c.GetType().Name).Distinct().ToList();
        return comps.Count > 0 ? "  [" + string.Join(", ", comps.Take(6)) + "]" : "";
    }

    static string Clean(string s) => s.Replace("\n", " ").Replace("\r", " ").Trim().Length > 80 ? s.Replace("\n", " ").Trim().Substring(0, 80) + "…" : s.Replace("\n", " ").Trim();

    public static void Capture(string file, Vector3 pos, Quaternion rot, float fov, GameObject hideRig)
    {
        var go = new GameObject("__capcam") { hideFlags = HideFlags.HideAndDontSave };
        var cam = go.AddComponent<Camera>();
        cam.transform.SetPositionAndRotation(pos, rot);
        cam.fieldOfView = fov; cam.nearClipPlane = 0.05f; cam.farClipPlane = 500f;
        cam.clearFlags = CameraClearFlags.Skybox;
        var rt = new RenderTexture(1600, 900, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
        cam.targetTexture = rt;
        var hidden = new List<Renderer>();
        if (hideRig) foreach (var r in hideRig.GetComponentsInChildren<Renderer>()) if (r.enabled) { r.enabled = false; hidden.Add(r); }
        cam.Render();
        foreach (var r in hidden) r.enabled = true;
        RenderTexture.active = rt;
        var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); tex.Apply();
        RenderTexture.active = null;
        File.WriteAllBytes(file, tex.EncodeToPNG());
        Object.DestroyImmediate(tex); cam.targetTexture = null; rt.Release(); Object.DestroyImmediate(rt); Object.DestroyImmediate(go);
    }
}
