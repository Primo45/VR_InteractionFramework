#if UNITY_EDITOR
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>Reads (changes nothing) the blood set: every object, its components, position and size.</summary>
public static class ClaudeNeedleDump
{
    [MenuItem("Tools/Claude Props/Read the blood set (Scene 04)")]
    static void Run()
    {
        var sb = new StringBuilder("# Blood set\n\n");
        Transform set = null;
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "Blood_Collection_Set" && t.gameObject.scene.IsValid()) set = t;
        if (set) Dump(set, 0, sb);
        sb.Append("\n## BloodTool everywhere\n");
        foreach (var bt in Object.FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            sb.Append($"- {Path(bt.transform)} tool={bt.tool} reach={bt.reach} tip={bt.tipRadius} active={bt.gameObject.activeInHierarchy}\n");
        var c = Object.FindFirstObjectByType<ExamStationsController>(FindObjectsInactive.Include);
        if (c)
        {
            sb.Append("\n## Controller links\n");
            var so = new SerializedObject(c); var it = so.GetIterator();
            while (it.NextVisible(true))
                if (it.propertyType == SerializedPropertyType.ObjectReference && it.objectReferenceValue)
                {
                    var o = it.objectReferenceValue; var tr = o is Component cc ? cc.transform : o is GameObject g ? g.transform : null;
                    if (tr) sb.Append($"- {it.propertyPath} → {Path(tr)}\n");
                }
        }
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/blood_set.md", sb.ToString());
        Debug.Log("[Claude] blood set read");
    }

    static void Dump(Transform t, int d, StringBuilder sb)
    {
        var comps = new StringBuilder();
        foreach (var c in t.GetComponents<Component>())
        {
            if (!c || c is Transform) continue;
            comps.Append(c.GetType().Name);
            if (c is BoxCollider bc) comps.Append($"(c{bc.center:F3} s{bc.size:F3} trig{bc.isTrigger})");
            if (c is Rigidbody rb) comps.Append($"(kin{rb.isKinematic} grav{rb.useGravity})");
            if (c is BloodTool bt) comps.Append($"({bt.tool})");
            if (c is MeshFilter mf && mf.sharedMesh) comps.Append($"({mf.sharedMesh.name})");
            if (c is Renderer r && r.sharedMaterial) comps.Append($"({r.sharedMaterial.name})");
            comps.Append(' ');
        }
        sb.Append(new string(' ', d * 2)).Append($"- {t.name}{(t.gameObject.activeSelf ? "" : " [OFF]")} pos {t.position:F3} lpos {t.localPosition:F3} rot {t.eulerAngles:F0} scl {t.lossyScale:F3} : {comps}\n");
        if (d < 5) foreach (Transform ch in t) Dump(ch, d + 1, sb);
    }

    static string Path(Transform t) { var s = t.name; while (t.parent) { t = t.parent; s = t.name + "/" + s; } return s; }
}
#endif
