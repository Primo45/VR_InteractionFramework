#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

// One-off fix for the overlapping-UV lightmap artifact (dark patch) seen baked
// onto Room_Shell in Scene_04_PhysicalExam. Regenerates a clean, non-overlapping
// lightmap UV (UV2) set for the Room_Shell_room80 mesh asset only.
internal static class ClaudeFixRoomShellLightmapUV
{
    private const string MeshAssetPath = "Assets/_Scenes/Scene_04_PhysicalExam/Room_Shell_room80.asset";

    [MenuItem("Tools/Claude Props/Fix Room_Shell lightmap UVs (Scene 04)")]
    private static void FixLightmapUVs()
    {
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(MeshAssetPath);
        if (mesh == null)
        {
            Debug.LogError($"[Claude] Could not load mesh at {MeshAssetPath}");
            return;
        }

        var before = mesh.uv2 != null ? mesh.uv2.Length : 0;

        var settings = new UnwrapParam();
        UnwrapParam.SetDefaults(out settings);
        settings.packMargin = 0.03f; // wider than default (~0.0078) to stop chart bleed/overlap

        Unwrapping.GenerateSecondaryUVSet(mesh, settings);

        EditorUtility.SetDirty(mesh);
        AssetDatabase.SaveAssets();

        Debug.Log($"[Claude] Regenerated lightmap UV2 for Room_Shell_room80: {before} -> {mesh.uv2.Length} uv2 entries. Re-bake Scene 04 lighting now.");
    }
}
#endif
