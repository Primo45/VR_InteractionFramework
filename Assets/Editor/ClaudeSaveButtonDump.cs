#if UNITY_EDITOR
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>Reads (changes nothing) the green save buttons on the Scene 04 station panels.</summary>
public static class ClaudeSaveButtonDump
{
    [MenuItem("Tools/Claude Props/Read the save buttons (Scene 04)")]
    static void Run()
    {
        var sb = new StringBuilder("# Save buttons\n\n");
        foreach (var s in Object.FindObjectsByType<SaveExamButton>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var rt = s.transform as RectTransform;
            sb.Append($"- SaveExamButton {Path(s.transform)} active {s.gameObject.activeSelf}/{s.gameObject.activeInHierarchy} enabled {s.enabled} button {(s.button ? Path(s.button.transform) + " active " + s.button.gameObject.activeSelf : "none")} pos {rt?.anchoredPosition} size {rt?.sizeDelta} scale {s.transform.localScale}\n");
        }
        var c = Object.FindFirstObjectByType<ExamStationsController>(FindObjectsInactive.Include);
        if (c)
            foreach (var p in new[] { c.panelAnthro, c.panelBP, c.panelBlood, c.panelAnalyzer })
            {
                if (!p) continue;
                sb.Append($"\n## {p.name}\n");
                foreach (var t in p.GetComponentsInChildren<RectTransform>(true))
                {
                    var tmp = t.GetComponent<TMPro.TextMeshProUGUI>();
                    bool interesting = t.name.ToLower().Contains("save") || t.name.Contains("End") || (tmp && (tmp.text.Contains("บันทึก") || tmp.text.Contains("สิ้นสุด")));
                    if (interesting) sb.Append($"- {Path(t)} active {t.gameObject.activeSelf}/{t.gameObject.activeInHierarchy} pos {t.anchoredPosition} size {t.sizeDelta}{(tmp ? " text \"" + tmp.text.Replace("\n", " ") + "\"" : "")}\n");
                }
            }
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/save_buttons.md", sb.ToString());
        Debug.Log("[Claude] save buttons read");
    }

    static string Path(Transform t) { var s = t.name; while (t.parent) { t = t.parent; s = t.name + "/" + s; } return s; }
}
#endif
