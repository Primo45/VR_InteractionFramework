// Debug report for Scene_03_Tutorial desk setup -> SceneCaptures/tutorial_debug.txt (+ close-up capture)
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeTutorialDebug
{
    [MenuItem("Tools/Claude/Debug: Tutorial desk report")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_03_Tutorial.unity", OpenSceneMode.Single);
        var sb = new StringBuilder();
        GameObject R(string n) => scene.GetRootGameObjects().FirstOrDefault(g => g.name == n);
        var room = R("exam_room");
        void Rend(string n)
        {
            var t = room.transform.Find(n);
            if (!t) { sb.AppendLine(n + ": missing"); return; }
            var r = t.GetComponent<Renderer>(); var mf = t.GetComponent<MeshFilter>();
            sb.AppendLine($"{n}: pos {t.position} rot {t.eulerAngles} scale {t.lossyScale} worldBounds c{r.bounds.center} s{r.bounds.size} localMesh c{mf.sharedMesh.bounds.center} s{mf.sharedMesh.bounds.size} right{t.right} up{t.up} fwd{t.forward}");
        }
        foreach (var n in new[] { "Monitor_Screen", "Monitor_Body", "DocChair_Seat", "Desk_Top", "Floor", "Wall_Back", "Wall_Left", "Wall_Right", "Ceiling", "Keyboard" }) Rend(n);
        var rig = R("XR Rig Advanced");
        sb.AppendLine($"Rig: pos {rig.transform.position} rot {rig.transform.eulerAngles}");
        var pc = rig.transform.Find("PlayerController");
        if (pc) sb.AppendLine($"PlayerController: pos {pc.position}");
        var cam = rig.GetComponentsInChildren<Camera>(true).FirstOrDefault();
        if (cam) sb.AppendLine($"Camera {cam.name}: pos {cam.transform.position} fwd {cam.transform.forward}");
        var cv = R("Canvas");
        if (cv)
        {
            var c = cv.GetComponent<Canvas>(); var rt = (RectTransform)cv.transform;
            sb.AppendLine($"Canvas active {cv.activeInHierarchy} mode {c.renderMode} pos {rt.position} rot {rt.eulerAngles} scale {rt.localScale} size {rt.sizeDelta} layer {LayerMask.LayerToName(cv.layer)}");
            foreach (var b in cv.GetComponents<Behaviour>()) sb.AppendLine($"  comp {b.GetType().Name} enabled {b.enabled}");
            foreach (Transform ch in cv.transform)
            {
                var crt = ch as RectTransform;
                sb.AppendLine($"  child {ch.name} active {ch.gameObject.activeSelf} anchoredPos {crt?.anchoredPosition} size {crt?.sizeDelta} anchors {crt?.anchorMin}-{crt?.anchorMax} scale {ch.localScale}");
            }
        }
        string outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        File.WriteAllText(Path.Combine(outDir, "tutorial_debug.txt"), sb.ToString(), new UTF8Encoding(false));

        // close-up from the player's eye toward the monitor
        var scr = room.transform.Find("Monitor_Screen").GetComponent<Renderer>().bounds.center;
        Vector3 eye = pc ? pc.position : rig.transform.position; eye.y = rig.transform.position.y + 1.6f;
        ClaudeSceneCapture.Capture("Tutorial_desk_closeup.png", eye, Quaternion.LookRotation(scr - eye), 60f, rig);
        Debug.Log("[TutorialDebug] written");
    }
}
