// The EMR/BMI tablet on the exam desk was rotated (0,180,180) - turned upside down.
// Turns it upright (0,180,0) and moves it back so it stands on the desk where it was.
// Applies to every scene in Assets/_Scenes that contains "07_EMR_Tablet_BMI".
// Menu: Tools > Claude > Fix: EMR tablet upside down (all scenes)
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeTabletFlipFix
{
    [MenuItem("Tools/Claude/Fix: EMR tablet upside down (all scenes)")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var start = EditorSceneManager.GetActiveScene().path;
        foreach (var g in AssetDatabase.FindAssets("t:Scene", new[] { "Assets/_Scenes" }))
        {
            var path = AssetDatabase.GUIDToAssetPath(g);
            if (path.Contains("/_Backups/") || path.Contains("/_Removed/")) continue;
            var sc = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            bool changed = false;
            foreach (var t in Object.FindObjectsOfType<Transform>(true).Where(t => t.name == "07_EMR_Tablet_BMI"))
            {
                var e = t.localEulerAngles;
                if (Mathf.Abs(Mathf.DeltaAngle(e.z, 180f)) > 1f && Mathf.Abs(Mathf.DeltaAngle(e.x, 180f)) > 1f) continue;
                var before = Bounds(t);
                t.localEulerAngles = new Vector3(0f, Mathf.Abs(Mathf.DeltaAngle(e.z, 180f)) <= 1f ? e.y : e.y + 180f, 0f);
                var after = Bounds(t);
                t.position += new Vector3(before.center.x - after.center.x, before.min.y - after.min.y, before.center.z - after.center.z);
                Debug.Log($"[TabletFix] {path}: {e} -> {t.localEulerAngles}");
                changed = true;
            }
            if (changed) { EditorSceneManager.MarkSceneDirty(sc); EditorSceneManager.SaveScene(sc); }
        }
        if (!string.IsNullOrEmpty(start)) EditorSceneManager.OpenScene(start);
    }

    static Bounds Bounds(Transform t)
    {
        var rs = t.GetComponentsInChildren<Renderer>(true);
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
        return b;
    }
}
