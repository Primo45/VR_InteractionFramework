// Dumps the EMR tablet hierarchy (local/world rotations, components) in the active scene.
// Menu: Tools > Claude > Debug: EMR tablet
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class ClaudeTabletDebug
{
    [MenuItem("Tools/Claude/Debug: EMR tablet")]
    public static void Run()
    {
        var sb = new StringBuilder();
        foreach (var t in Object.FindObjectsOfType<Transform>(true).Where(t => t.name.Contains("EMR") || t.name.Contains("BMI")))
            if (t.parent == null || !(t.parent.name.Contains("EMR") || t.parent.name.Contains("BMI"))) Walk(t, 0, sb);
        File.WriteAllText(Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures", "tablet_debug.txt"), sb.ToString());
        Debug.Log("[TabletDebug] written");
    }

    static void Walk(Transform t, int d, StringBuilder sb)
    {
        sb.AppendLine($"{new string(' ', d * 2)}{t.name} lp={t.localPosition} le={t.localEulerAngles} ls={t.localScale} we={t.eulerAngles} up={t.up} fwd={t.forward} comps={string.Join(",", t.GetComponents<Component>().Select(c => c ? c.GetType().Name : "null"))}");
        if (d < 6) foreach (Transform c in t) Walk(c, d + 1, sb);
    }
}
