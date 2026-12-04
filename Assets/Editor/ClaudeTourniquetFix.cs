// Scene 04 tourniquet: the grab point of Tool_Tourniquet moves onto the strap itself (it was 26 cm away, next to the
// gloves), with a slightly bigger grab box. The band on the arm is sized in ExamStationsController.AttachTourniquet.
// Menus: Tools > Claude Look > Exam: tourniquet grab fix (Scene 04)
//        Tools > Claude Look > Exam: tourniquet play test (Scene 04 playing)
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeTourniquetFix
{
    const string Scene04 = "Assets/_Scenes/Scene_04_PhysicalExam.unity";
    static string OutDir => System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");

    [MenuItem("Tools/Claude Look/Exam: tourniquet grab fix (Scene 04)")]
    static void Fix()
    {
        var log = new StringBuilder("# Tourniquet grab fix\n\n");
        if (Application.isPlaying) { Debug.LogWarning("Stop Play mode first"); return; }
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (scene.path != Scene04)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            scene = EditorSceneManager.OpenScene(Scene04, OpenSceneMode.Single);
        }
        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        var t = all.FirstOrDefault(x => x.name == "Tool_Tourniquet");
        var mesh = t ? t.GetComponentsInChildren<MeshRenderer>(true).Where(r => !r.GetComponentInParent<Canvas>(true) && !r.name.Contains("NameTag") && !(r.transform.parent && r.transform.parent.name.Contains("NameTag")) && r.GetComponent<MeshFilter>()).Select(r => r.transform).FirstOrDefault() : null;
        if (t) foreach (Transform k in t) log.AppendLine($"- child {k.name} renderers {k.GetComponentsInChildren<Renderer>(true).Length}");
        var bc = t ? t.GetComponent<BoxCollider>() : null;
        foreach (var x in all.Where(x => x.name.ToLower().Contains("tourniquet") || x.name.ToLower().Contains("strap")))
        {
            var r = x.GetComponent<Renderer>(); var mf = x.GetComponent<MeshFilter>();
            log.AppendLine($"- found {PathOf(x)} active {x.gameObject.activeInHierarchy} pos {x.position:F3} renderer {(r ? r.bounds.size.ToString("F3") : "-")} mesh {(mf && mf.sharedMesh ? mf.sharedMesh.name : "-")}");
        }
        if (!t || !mesh || !bc) { log.AppendLine($"- missing: tool {t} mesh {mesh} collider {bc}"); Write(log, "tourniquet_fix.md"); return; }
        var gloves = all.FirstOrDefault(x => x.name == "Tool_Gloves");
        Vector3 boxWorld = t.TransformPoint(bc.center);
        Vector3 target = mesh.GetComponent<Renderer>().bounds.center;
        log.AppendLine($"- strap mesh: {mesh.name}");
        log.AppendLine($"- before: pivot {t.position:F3}, strap centre {target:F3} ({Vector3.Distance(t.position, target) * 100f:F0} cm apart); gloves pivot {(gloves ? gloves.position.ToString("F3") : "-")} ({(gloves ? (Vector3.Distance(t.position, gloves.position) * 100f).ToString("F0") : "-")} cm from the tourniquet pivot)");
        Vector3 delta = target - t.position;
        var kids = t.Cast<Transform>().ToList();
        Undo.RecordObject(t, "tourniquet pivot");
        t.position = target;
        foreach (var k in kids) { Undo.RecordObject(k, "tourniquet pivot"); k.position -= delta; }
        Undo.RecordObject(bc, "tourniquet collider");
        bc.center = t.InverseTransformPoint(boxWorld);
        var s = bc.size; bc.size = new Vector3(Mathf.Max(s.x, 0.07f), Mathf.Max(s.y, 0.05f), Mathf.Max(s.z, 0.29f));
        log.AppendLine($"- after: pivot {t.position:F3} (on the strap), grab box centre {bc.center:F3} size {bc.size:F3}; strap mesh stays at {mesh.GetComponent<Renderer>().bounds.center:F3}");
        if (gloves) log.AppendLine($"- gloves pivot now {Vector3.Distance(t.position, gloves.position) * 100f:F0} cm from the tourniquet pivot");
        EditorUtility.SetDirty(t.gameObject);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Write(log, "tourniquet_fix.md");
    }

    // ------------------------------------------------------------------------------------------ play test
    static int step; static double next; static StringBuilder plog;
    const BindingFlags NP = BindingFlags.NonPublic | BindingFlags.Instance;

    [MenuItem("Tools/Claude Look/Exam: tourniquet play test (Scene 04 playing)")]
    static void Play()
    {
        if (!Application.isPlaying) { Debug.LogWarning("Enter Play mode first"); return; }
        plog = new StringBuilder("# Tourniquet play test\n\n");
        step = 0; next = EditorApplication.timeSinceStartup + 0.5;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
    }

    static BloodTool Tool(string name) => Object.FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(b => b.tool == name);

    static void Tick()
    {
        if (!Application.isPlaying) { EditorApplication.update -= Tick; return; }
        if (EditorApplication.timeSinceStartup < next) return;
        var c = ExamStationsController.Instance;
        try
        {
            switch (step)
            {
                case 0:
                    {   // same setup as the visual test: a lipid case (DL03) with the history already taken
                        var rec = PatientRecordDatabase.FindByCode("DL03");
                        PatientRecordDatabase.SelectPatient(rec);
                        c.spawner.Show(rec);
                        ExamSession.Begin("DL03");
                        HistorySession.Begin("DL03");
                        for (int i = 0; i < HistorySession.TopicCount; i++) { HistorySession.Ask(i, 0); HistorySession.Save(i); }
                        typeof(HistoryTakingPanel).GetProperty("FolderClosed").SetValue(null, true);
                        var hp = Object.FindFirstObjectByType<HistoryTakingPanel>(); if (hp) hp.gameObject.SetActive(false);
                    }
                    plog.AppendLine($"- patient {ExamSession.PatientCode}, needs blood {ExamSession.NeedsBlood}, history done {HistorySession.AllSaved}");
                    var tq = Tool("tourniquet");
                    plog.AppendLine($"- tourniquet grabbable at {tq.transform.position:F3}, tip {tq.Tip():F3} (pivot on the strap: {(tq.transform.position - tq.Tip()).magnitude * 100f:F1} cm)");
                    step = 10; next = EditorApplication.timeSinceStartup + 1.5; break;
                case 10:
                    if (c.btnGoBed) c.btnGoBed.onClick.Invoke();
                    plog.AppendLine("- patient asked to the bed (sleeve rolls up)");
                    step = 1; next = EditorApplication.timeSinceStartup + 14; break;
                case 1:
                    var g = Tool("gloves"); if (g) g.debugHeld = true;
                    step = 2; next = EditorApplication.timeSinceStartup + 0.6; break;
                case 2:
                    var g2 = Tool("gloves"); if (g2) g2.debugHeld = false;
                    var t = Tool("tourniquet");
                    t.debugHeld = true;
                    t.transform.position += c.TourniquetPoint() - t.Tip();      // the player brings the strap to the upper arm
                    step = 3; next = EditorApplication.timeSinceStartup + 0.6; break;
                case 3:
                    var t3 = Tool("tourniquet"); t3.debugHeld = false;
                    var band = c.tourniquetVisual;
                    plog.AppendLine($"- blood panel says: {(c.txtBloodStatus ? c.txtBloodStatus.text : "-")}");
                    plog.AppendLine($"- gloves {ExamSession.Gloves}, tourniquet step {ExamSession.Tourniquet}, strap on the table hidden {!t3.gameObject.activeInHierarchy || !t3.GetComponentInChildren<Renderer>().enabled}");
                    if (band)
                    {
                        var an = c.spawner.Anim;
                        var up = an.GetBoneTransform(HumanBodyBones.RightUpperArm); var low = an.GetBoneTransform(HumanBodyBones.RightLowerArm);
                        var body = PatientBodyInfo.On(an.gameObject);
                        plog.AppendLine($"- band on the arm: active {band.activeInHierarchy}, parent {(band.transform.parent ? band.transform.parent.name : "-")}, diameter {band.transform.lossyScale.x * 100f:F1} cm (arm {(body ? body.upperArmRadius * 200f : 0f):F1} cm), {Vector3.Distance(band.transform.position, low.position) * 100f:F0} cm above the elbow");
                        var p = band.transform.position; var d = (low.position - up.position).normalized;
                        var side = Vector3.Cross(d, Vector3.up).normalized;
                        var eye = p + side * 0.35f + Vector3.up * 0.15f;
                        ClaudeSceneCapture.Capture(System.IO.Path.Combine(OutDir, "tourniquet_on_arm.png"), eye, Quaternion.LookRotation(p - eye), 45f, GameObject.Find("XR Rig Advanced"));
                        var eye2 = p + Vector3.up * 0.45f - side * 0.25f;
                        ClaudeSceneCapture.Capture(System.IO.Path.Combine(OutDir, "tourniquet_on_arm2.png"), eye2, Quaternion.LookRotation(p - eye2), 45f, GameObject.Find("XR Rig Advanced"));
                    }
                    step = 99; break;
            }
        }
        catch (System.Exception e) { plog.AppendLine("EXCEPTION " + e); step = 99; }
        if (step >= 99) { EditorApplication.update -= Tick; Write(plog, "tourniquet_play.md"); }
    }

    static string PathOf(Transform x) => x.parent ? PathOf(x.parent) + "/" + x.name : x.name;
    static void Write(StringBuilder log, string file) { Directory.CreateDirectory(OutDir); File.WriteAllText(System.IO.Path.Combine(OutDir, file), log.ToString()); Debug.Log(log.ToString()); }
}
