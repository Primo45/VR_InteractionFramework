#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Tools > Claude > Fix: Update TMP Essentials (keep settings)
// Unity 6 moved TextMeshPro into com.unity.ugui 2.x. Old TMP shaders in Assets/TextMesh Pro
// make text render as solid boxes. This re-imports the essentials package silently while
// keeping the project's TMP Settings (default/fallback Thai fonts) exactly as they were.
public static class ClaudeTmpEssentialsFix
{
    const string SettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";

    [MenuItem("Tools/Claude/Fix: Update TMP Essentials (keep settings)")]
    public static void Run()
    {
        string root = Path.GetFullPath("Packages/com.unity.ugui");
        string pkg = Directory.Exists(root)
            ? Directory.GetFiles(root, "*.unitypackage", SearchOption.AllDirectories)
                .FirstOrDefault(p => Path.GetFileName(p).Contains("Essential"))
            : null;
        if (pkg == null)
        {
            Debug.LogError("[TmpFix] TMP Essential Resources package not found under " + root);
            return;
        }

        string backup = null;
        if (File.Exists(SettingsPath))
        {
            backup = Path.Combine(Path.GetTempPath(), "TMP_Settings_backup.asset");
            File.Copy(SettingsPath, backup, true);
        }

        AssetDatabase.importPackageCompleted += OnDone;
        AssetDatabase.importPackageFailed += OnFail;
        EditorPrefs.SetString("ClaudeTmpFix.Backup", backup ?? "");
        Debug.Log("[TmpFix] importing " + pkg);
        AssetDatabase.ImportPackage(pkg, false);
    }

    static void OnFail(string name, string err)
    {
        AssetDatabase.importPackageCompleted -= OnDone;
        AssetDatabase.importPackageFailed -= OnFail;
        Debug.LogError("[TmpFix] import failed: " + err);
    }

    static void OnDone(string name)
    {
        AssetDatabase.importPackageCompleted -= OnDone;
        AssetDatabase.importPackageFailed -= OnFail;
        string backup = EditorPrefs.GetString("ClaudeTmpFix.Backup", "");
        if (!string.IsNullOrEmpty(backup) && File.Exists(backup))
        {
            File.Copy(backup, SettingsPath, true);
            AssetDatabase.ImportAsset(SettingsPath, ImportAssetOptions.ForceUpdate);
        }
        // Re-import every TMP font asset so their materials pick up the new shaders.
        foreach (var guid in AssetDatabase.FindAssets("t:TMP_FontAsset"))
            AssetDatabase.ImportAsset(AssetDatabase.GUIDToAssetPath(guid), ImportAssetOptions.ForceUpdate);
        AssetDatabase.SaveAssets();
        Debug.Log("[TmpFix] done: TMP Essentials updated, TMP Settings kept");
    }
}
#endif
