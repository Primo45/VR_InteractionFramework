// Read-only dump of Scene 04 objects relevant to the physical-exam instruments.
// Menu: Tools > Claude Look > Exam: dump instruments (Scene 04)
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeExamDump
{
    [MenuItem("Tools/Claude Look/Exam: dump instruments (Scene 04)")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene("Assets/_Scenes/Scene_04_PhysicalExam.unity", OpenSceneMode.Single);
        var sb = new StringBuilder("# Scene 04 instruments dump\n\n");
        string[] roots = { "Medical_Equipment", "InstrumentArrows", "NewDoc_Room", "NewDoc_BP_SideTable", "CasePatient", "NextPanel", "XR Rig Advanced", "NewDoc_Chairs" };
        foreach (var go in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
        {
            sb.AppendLine($"- ROOT {go.name} active={go.activeSelf} pos={go.transform.position:F2}");
            if (!roots.Contains(go.name)) continue;
            int depthMax = go.name == "NewDoc_Room" ? 2 : (go.name == "XR Rig Advanced" ? 3 : 4);
            Walk(go.transform, 1, depthMax, sb);
        }
        // animator states of a patient prefab
        var anyPatient = Resources.LoadAll<GameObject>("Patients").FirstOrDefault();
        if (anyPatient)
        {
            var an = anyPatient.GetComponentInChildren<Animator>(true);
            sb.AppendLine($"\n## patient prefab {anyPatient.name}: animator {(an ? an.runtimeAnimatorController?.name : "none")} humanoid {(an ? an.isHuman : false)}");
            if (an && an.runtimeAnimatorController is UnityEditor.Animations.AnimatorController ac)
            {
                foreach (var p in ac.parameters) sb.AppendLine($"  - param {p.name} {p.type}");
                foreach (var l in ac.layers) foreach (var s in l.stateMachine.states) sb.AppendLine($"  - state {l.name}/{s.state.name} motion {(s.state.motion ? s.state.motion.name : "-")}");
            }
        }
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/exam_dump.md", sb.ToString());
        Debug.Log("[ExamDump] written");
    }

    static void Walk(Transform t, int d, int max, StringBuilder sb)
    {
        foreach (Transform c in t)
        {
            var comps = string.Join(",", c.GetComponents<Component>().Where(x => x && !(x is Transform)).Select(x => x.GetType().Name));
            var r = c.GetComponentsInChildren<Renderer>(true);
            string b = "";
            if (r.Length > 0) { var bb = r[0].bounds; foreach (var x in r) bb.Encapsulate(x.bounds); b = $" bounds c={bb.center:F2} s={bb.size:F2}"; }
            sb.AppendLine($"{new string(' ', d * 2)}- {c.name} active={c.gameObject.activeSelf} pos={c.position:F2} rotY={c.eulerAngles.y:F0}{b} [{comps}]");
            if (d < max) Walk(c, d + 1, max, sb);
        }
    }
}
