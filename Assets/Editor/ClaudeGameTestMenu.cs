// Starts the automated game test (see ClaudeGameTester) and runs a static check of all build scenes.
// Menu: Tools > Claude > Test: Run full game test
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;

public static class ClaudeGameTestMenu
{
    [MenuItem("Tools/Claude/Test: Run full game test")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        StaticCheck();
        var first = EditorBuildSettings.scenes.First(s => s.enabled).path;
        EditorSceneManager.OpenScene(first);
        EditorPrefs.SetBool("ClaudeGameTest.Run", true);
        EditorApplication.isPlaying = true;
    }

    [MenuItem("Tools/Claude/Test: Scenes 04-06 only")]
    public static void RunLate()
    {
        EditorPrefs.SetString("ClaudeGameTest.Only", "Scene_04,Scene_05,Scene_06");
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene(EditorBuildSettings.scenes.First(s => s.enabled).path);
        EditorPrefs.SetBool("ClaudeGameTest.Run", true);
        EditorApplication.isPlaying = true;
    }

    [MenuItem("Tools/Claude/Test: Static check of build scenes")]
    public static void StaticCheck()
    {
        var sb = new StringBuilder("# Static check  " + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "\n");
        var buildNames = new HashSet<string>(EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => Path.GetFileNameWithoutExtension(s.path)));
        var start = EditorSceneManager.GetActiveScene().path;
        foreach (var bs in EditorBuildSettings.scenes.Where(s => s.enabled))
        {
            var sc = EditorSceneManager.OpenScene(bs.path, OpenSceneMode.Single);
            sb.AppendLine($"\n## {sc.name}");
            var all = sc.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject).ToList();
            foreach (var go in all)
            {
                int miss = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
                if (miss > 0) sb.AppendLine($"- missing script x{miss}: {PathOf(go.transform)}");
            }
            foreach (var mb in all.SelectMany(g => g.GetComponents<MonoBehaviour>()).Where(m => m != null))
            {
                var so = new SerializedObject(mb);
                var it = so.GetIterator();
                while (it.NextVisible(true))
                {
                    if (it.propertyType == SerializedPropertyType.String && it.stringValue.StartsWith("Scene_") && !buildNames.Contains(it.stringValue))
                        sb.AppendLine($"- scene name not in build: \"{it.stringValue}\" in {mb.GetType().Name}.{it.propertyPath} on {PathOf(mb.transform)}");
                    if (it.propertyType == SerializedPropertyType.ObjectReference && it.objectReferenceValue == null && it.objectReferenceInstanceIDValue != 0)
                        sb.AppendLine($"- broken reference {mb.GetType().Name}.{it.propertyPath} on {PathOf(mb.transform)}");
                }
                foreach (var f in mb.GetType().GetFields().Where(f => typeof(UnityEventBase).IsAssignableFrom(f.FieldType)))
                {
                    var ev = f.GetValue(mb) as UnityEventBase;
                    if (ev == null) continue;
                    for (int i = 0; i < ev.GetPersistentEventCount(); i++)
                    {
                        var target = ev.GetPersistentTarget(i);
                        var method = ev.GetPersistentMethodName(i);
                        if (target == null) sb.AppendLine($"- event {mb.GetType().Name}.{f.Name}[{i}] has NO target (method {method}) on {PathOf(mb.transform)}");
                        else if (string.IsNullOrEmpty(method) || target.GetType().GetMethods().All(m => m.Name != method && m.Name != "set_" + method))
                            sb.AppendLine($"- event {mb.GetType().Name}.{f.Name}[{i}] calls missing method {target.GetType().Name}.{method} on {PathOf(mb.transform)}");
                    }
                }
            }
            int listeners = all.Count(g => g.activeInHierarchy && g.GetComponent<AudioListener>() && g.GetComponent<AudioListener>().enabled);
            if (listeners > 1) sb.AppendLine($"- {listeners} active AudioListeners: " + string.Join(", ", all.Where(g => g.activeInHierarchy && g.GetComponent<AudioListener>() && g.GetComponent<AudioListener>().enabled).Select(g => PathOf(g.transform))));
        }
        File.WriteAllText(Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures", "test_static.md"), sb.ToString());
        if (!string.IsNullOrEmpty(start)) EditorSceneManager.OpenScene(start);
        Debug.Log("[GameTest] static check written");
    }

    static string PathOf(Transform t) { var s = t.name; while (t.parent) { t = t.parent; s = t.name + "/" + s; } return s; }
}
