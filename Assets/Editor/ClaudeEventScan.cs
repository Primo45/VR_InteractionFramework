// Lists every persistent UnityEvent call (with string arguments) and every scene-loading component in
// each build scene, to see how the player moves from one scene to the next.
// Menu: Tools > Claude > Test: List scene flow events
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;

public static class ClaudeEventScan
{
    [MenuItem("Tools/Claude/Test: List scene flow events")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var start = EditorSceneManager.GetActiveScene().path;
        var sb = new StringBuilder();
        foreach (var bs in EditorBuildSettings.scenes.Where(s => s.enabled))
        {
            var sc = EditorSceneManager.OpenScene(bs.path);
            sb.AppendLine("\n## " + sc.name);
            foreach (var mb in sc.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<MonoBehaviour>(true)).Where(m => m != null))
            {
                if (PathOf(mb.transform).Contains("DebugMenu")) continue;
                var so = new SerializedObject(mb);
                var it = so.GetIterator();
                while (it.NextVisible(true))
                {
                    if (it.type != "PersistentCallGroup" && !it.propertyPath.EndsWith("m_PersistentCalls.m_Calls")) continue;
                    if (!it.isArray) continue;
                    for (int i = 0; i < it.arraySize; i++)
                    {
                        var c = it.GetArrayElementAtIndex(i);
                        var target = c.FindPropertyRelative("m_Target").objectReferenceValue;
                        var method = c.FindPropertyRelative("m_MethodName").stringValue;
                        var sarg = c.FindPropertyRelative("m_Arguments.m_StringArgument").stringValue;
                        sb.AppendLine($"- {PathOf(mb.transform)} [{mb.GetType().Name}.{it.propertyPath.Replace(".m_PersistentCalls.m_Calls", "")}] -> {(target ? target.GetType().Name + "(" + target.name + ")" : "NULL")}.{method}{(sarg.Length > 0 ? "(\"" + sarg + "\")" : "")}  active={mb.gameObject.activeInHierarchy}");
                    }
                }
                var t = mb.GetType().Name;
                if (t.Contains("Scene") || t.Contains("Patient") || t.Contains("Result") || t.Contains("Selector") || t.Contains("Navigation"))
                    sb.AppendLine($"- component {t} on {PathOf(mb.transform)} active={mb.gameObject.activeInHierarchy}");
            }
        }
        File.WriteAllText(Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures", "test_events.md"), sb.ToString());
        if (!string.IsNullOrEmpty(start)) EditorSceneManager.OpenScene(start);
        Debug.Log("[EventScan] done");
    }

    static string PathOf(Transform t) { var s = t.name; while (t.parent) { t = t.parent; s = t.name + "/" + s; } return s; }
}
