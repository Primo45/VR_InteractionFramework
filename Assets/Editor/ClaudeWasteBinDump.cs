#if UNITY_EDITOR
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>Reads (changes nothing) the infectious-waste bin in Scene 04: its parts, sizes and the controller's waste point.</summary>
public static class ClaudeWasteBinDump
{
    [MenuItem("Tools/Claude Props/Read the waste bin (Scene 04)")]
    static void Run()
    {
        var sb = new StringBuilder("# Waste bin\n\n");
        var c = Object.FindFirstObjectByType<ExamStationsController>(FindObjectsInactive.Include);
        if (c && c.wastePoint) sb.Append($"- wastePoint {Path(c.wastePoint)} at {c.wastePoint.position:F3}\n");
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                     .Where(t => t.gameObject.scene.IsValid() && (t.name.ToLower().Contains("waste") || t.name.ToLower().Contains("bin")) && (!t.parent || !(t.parent.name.ToLower().Contains("waste")))))
        {
            sb.Append($"\n## {Path(t)}\n");
            foreach (var x in t.GetComponentsInChildren<Transform>(true))
            {
                var comps = string.Join(" ", x.GetComponents<Component>().Where(k => k && !(k is Transform)).Select(k => k.GetType().Name));
                var r = x.GetComponent<Renderer>();
                var mf = x.GetComponent<MeshFilter>();
                sb.Append($"- {x.name} pos {x.position:F3} lrot {x.localEulerAngles:F0} scl {x.lossyScale:F3} [{comps}]");
                if (r) sb.Append($" bounds c{r.bounds.center:F3} s{r.bounds.size:F3}");
                if (mf && mf.sharedMesh) sb.Append($" mesh {mf.sharedMesh.name} local c{mf.sharedMesh.bounds.center:F3} s{mf.sharedMesh.bounds.size:F3}");
                var col = x.GetComponent<Collider>(); if (col) sb.Append($" collider {col.GetType().Name} trig {col.isTrigger} c{col.bounds.center:F3} s{col.bounds.size:F3}");
                sb.Append('\n');
            }
        }
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/waste_bin.md", sb.ToString());
        Debug.Log("[Claude] waste bin read");
    }

    static string Path(Transform t) { var s = t.name; while (t.parent) { t = t.parent; s = t.name + "/" + s; } return s; }
}
#endif
