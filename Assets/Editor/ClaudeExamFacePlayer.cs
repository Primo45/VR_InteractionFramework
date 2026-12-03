// Scene 04: every world-space panel / sign / label turns to the player so it can be read from wherever they stand.
//  - station panels, banners, arrow signs: FaceViewer (upright, small tilt)
//  - small name tags on tools / buttons: bigger and spaced apart, keep facing the eyes (GuideArrow.faceCamera)
//  - skipped: panels that already follow the gaze, the tablet screen, the wipe guide lying on the arm
// Menu: Tools > Claude Look > Exam: all panels face the player (Scene 04)
using System.IO;
using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeExamFacePlayer
{
    const string Scene04 = "Assets/_Scenes/Scene_04_PhysicalExam.unity";
    static string OutDir => System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
    static readonly string[] Skip = { "EMR_LiveBMI", "BMI_Pointer", "WipeGuide" };
    const float TagGrow = 1.7f;

    [MenuItem("Tools/Claude Look/Exam: all panels face the player (Scene 04)")]
    public static void Run()
    {
        var log = new StringBuilder("# Scene 04: panels face the player\n\n");
        Directory.CreateDirectory(OutDir);
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene(Scene04, OpenSceneMode.Single);

        var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Canvas>(true)).ToList();
        int faced = 0, tags = 0, skipped = 0;
        foreach (var cv in all)
        {
            if (cv.renderMode != RenderMode.WorldSpace) continue;
            if (cv.transform.parent && cv.transform.parent.GetComponentInParent<Canvas>(true)) continue;   // nested canvas: its root turns it
            var go = cv.gameObject;
            if (go.transform.root.name.StartsWith("XR Rig"))      // the player's own rig / hands / debug menu: leave alone
            { var f = go.GetComponent<FaceViewer>(); if (f) Object.DestroyImmediate(f); continue; }
            if (Skip.Contains(go.name) || go.GetComponentInParent<GazeFollowPanel>(true) || go.GetComponentInParent<CanvasFollowCamera>(true)
                || HasParentNamed(go.transform, "Tablet"))
            { skipped++; log.AppendLine($"- skip {PathOf(go.transform)}"); continue; }

            var ga = go.GetComponent<GuideArrow>();
            if (ga && ga.faceCamera)
            {
                // small floating tag: make it bigger (once) – it already turns to the eyes
                var fv0 = go.GetComponent<FaceViewer>(); if (fv0) Object.DestroyImmediate(fv0);
                if (go.transform.lossyScale.x < 0.0005f)
                {
                    go.transform.localScale *= TagGrow; EditorUtility.SetDirty(go.transform);
                    foreach (var t in go.GetComponentsInChildren<TextMeshProUGUI>(true)) { t.enableAutoSizing = true; t.fontSizeMin = 24; t.fontSizeMax = 44; EditorUtility.SetDirty(t); }
                }
                tags++; log.AppendLine($"- tag  {PathOf(go.transform)} (scale {go.transform.lossyScale.x:0.00000})");
                continue;
            }
            var fv = go.GetComponent<FaceViewer>(); if (!fv) fv = go.AddComponent<FaceViewer>();
            var rt = (RectTransform)go.transform;
            float wM = rt.rect.width * go.transform.lossyScale.x;
            fv.maxPitch = wM > 0.45f ? 12f : 35f;      // big panels stay upright, small signs may tilt
            fv.smooth = 6f; bool station = go.name.StartsWith("Station"); fv.maxDistance = station ? 1.05f : 0f; fv.pullIn = station ? 0.3f : 0f;
            EditorUtility.SetDirty(fv);
            faced++; log.AppendLine($"- face {PathOf(go.transform)} (w {wM:0.00} m)");
        }

        // cuff name tags hang over the same spot on the monitor: spread their heights so the bigger tags don't overlap
        var cuffTags = new[] { "S", "M", "L", "XL" }.Select(s => Find(scene, "Tool_Cuff_" + s)).Where(t => t).Select(t => t.Find("NameTag")).Where(t => t).ToList();
        if (cuffTags.Count > 0)
        {
            float baseY = cuffTags.Min(t => t.position.y);
            for (int i = 0; i < cuffTags.Count; i++)
            {
                var p = cuffTags[i].position; p.y = baseY + i * 0.075f; cuffTags[i].position = p;
                EditorUtility.SetDirty(cuffTags[i]);
            }
            log.AppendLine($"- {cuffTags.Count} cuff tags spaced 7.5 cm apart");
        }
        log.AppendLine($"\nfaced {faced}, tags {tags}, skipped {skipped}");

        // captures: stand at each station, open its panel, turn it to the eye
        var ctl = Object.FindFirstObjectByType<ExamStationsController>();
        var rig = Find(scene, "XR Rig Advanced");
        if (ctl)
        {
            var pairs = new (string file, GameObject panel, Transform anchor)[]
            {
                ("face_anthro.png", ctl.panelAnthro, ctl.anchorAnthro), ("face_bp.png", ctl.panelBP, ctl.anchorBP),
                ("face_blood.png", ctl.panelBlood, ctl.anchorBlood), ("face_analyzer.png", ctl.panelAnalyzer, ctl.anchorAnalyzer),
            };
            var sp = Object.FindFirstObjectByType<CasePatientSpawner>(); float floorY = sp ? sp.transform.position.y : 0f;
            foreach (var (file, panel, anchor) in pairs)
            {
                if (panel)
                {   // layout dump: anything sticking out of the panel's own rect
                    var prt = (RectTransform)panel.transform; var pr = prt.rect;
                    log.AppendLine($"  - {panel.name} rect {pr.width:0}x{pr.height:0}, masks {panel.GetComponentsInChildren<UnityEngine.UI.RectMask2D>(true).Length + panel.GetComponentsInChildren<UnityEngine.UI.Mask>(true).Length}");
                    foreach (RectTransform c in panel.transform)
                    {
                        var cs = new Vector3[4]; c.GetWorldCorners(cs);
                        var a = prt.InverseTransformPoint(cs[0]); var b = prt.InverseTransformPoint(cs[2]);
                        if (a.x < pr.xMin - 2 || b.x > pr.xMax + 2 || b.y > pr.yMax + 2 || a.y < pr.yMin - 2)
                            log.AppendLine($"    - out: {c.name} x {a.x:0}..{b.x:0} y {a.y:0}..{b.y:0}");
                    }
                }
                if (!panel || !anchor) { log.AppendLine($"- {file}: panel/anchor missing"); continue; }
                bool was = panel.activeSelf; panel.SetActive(true);
                var keep = panel.transform.rotation; var keepPos = panel.transform.position;
                Vector3 eye = anchor.position; eye.y = floorY + 1.55f;
                // stand a little to the side so the old orientation would have been hard to read
                var toPanel = panel.transform.position - eye; toPanel.y = 0;
                eye += Vector3.Cross(Vector3.up, toPanel.normalized) * 0.5f;
                var fv = panel.GetComponent<FaceViewer>(); if (fv) fv.FaceNow(eye);
                foreach (var t in panel.GetComponentsInChildren<TextMeshProUGUI>(true)) t.ForceMeshUpdate();
                Canvas.ForceUpdateCanvases();
                ClaudeSceneCapture.Capture(System.IO.Path.Combine(OutDir, file), eye, Quaternion.LookRotation(panel.transform.position - eye), 75f, rig ? rig.gameObject : null);
                float ang = Vector3.Angle(panel.transform.forward, panel.transform.position - eye);
                log.AppendLine($"- {file}: panel {panel.name}, angle to the eye after turning {ang:0.0}°");
                panel.transform.SetPositionAndRotation(keepPos, keep); panel.SetActive(was);
            }
            // close-up of the cuff tags from the doctor side
            var bp = Find(scene, "Tool_Cuff_M");
            if (bp && ctl.anchorBP)
            {
                Vector3 eye = ctl.anchorBP.position; eye.y = floorY + 1.5f;
                var tagsOn = bp.parent.GetComponentsInChildren<GuideArrow>(true).Where(g => g.faceCamera).ToList();
                foreach (var g in tagsOn) { var d = g.transform.position - eye; d.y = 0; if (d.sqrMagnitude > 1e-4f) g.transform.rotation = Quaternion.LookRotation(d); }
                Canvas.ForceUpdateCanvases();
                ClaudeSceneCapture.Capture(System.IO.Path.Combine(OutDir, "face_cuff_tags.png"), eye, Quaternion.LookRotation(bp.position + Vector3.up * 0.1f - eye), 55f, rig ? rig.gameObject : null);
            }
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        File.WriteAllText(System.IO.Path.Combine(OutDir, "exam_face.md"), log.ToString());
        Debug.Log(log.ToString());
    }

    static bool HasParentNamed(Transform t, string part)
    {
        for (var p = t.parent; p; p = p.parent) if (p.name.Contains(part)) return true;
        return false;
    }

    static string PathOf(Transform t) { var s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }

    static Transform Find(UnityEngine.SceneManagement.Scene scene, string name)
    {
        foreach (var r in scene.GetRootGameObjects())
        {
            if (r.name == name) return r.transform;
            var t = r.GetComponentsInChildren<Transform>(true).FirstOrDefault(x => x.name == name);
            if (t) return t;
        }
        return null;
    }
}
