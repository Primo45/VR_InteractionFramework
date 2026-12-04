// Installs the UnityMCP package (emeryporter/UnityMCP 3.0.1) from a zip placed in the project's Temp folder,
// as an embedded package in Packages/com.emeryporter.unitymcp (no git needed on this computer).
// Menu: Tools > Claude Look > Install UnityMCP (from Temp zip)
using System.IO;
using System.IO.Compression;
using UnityEditor;
using UnityEngine;

public static class ClaudeInstallUnityMCP
{
    [MenuItem("Tools/Claude Look/Install UnityMCP (from Temp zip)")]
    public static void Install()
    {
        string root = Directory.GetParent(Application.dataPath).FullName;
        string zip = Path.Combine(root, "Temp", "UnityMCP_3.0.1.zip");
        string dest = Path.Combine(root, "Packages", "com.emeryporter.unitymcp");
        string report = Path.Combine(root, "SceneCaptures", "unitymcp_install.md");
        if (!File.Exists(zip)) { File.WriteAllText(report, "zip not found: " + zip); Debug.LogError("UnityMCP zip not found: " + zip); return; }
        if (Directory.Exists(dest)) Directory.Delete(dest, true);
        ZipFile.ExtractToDirectory(zip, dest);
        int n = Directory.GetFiles(dest, "*", SearchOption.AllDirectories).Length;
        File.WriteAllText(report, $"# UnityMCP install\n\n- extracted {n} files to {dest}\n");
        Debug.Log($"UnityMCP: extracted {n} files to {dest}");
        UnityEditor.PackageManager.Client.Resolve();
        AssetDatabase.Refresh();
    }
}
