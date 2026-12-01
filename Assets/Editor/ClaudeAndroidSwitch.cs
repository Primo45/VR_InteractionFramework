#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.XR.Management;

// Tools > Claude > Build: Switch to Android (Quest)
// Prepares Player/XR settings for standalone Quest and switches the active build target.
public static class ClaudeAndroidSwitch
{
    const string OculusLoader = "Unity.XR.Oculus.OculusLoader";
    const string OpenXRLoader = "UnityEngine.XR.OpenXR.OpenXRLoader";

    [MenuItem("Tools/Claude/Build: Switch to Android (Quest)")]
    public static void Run()
    {
        var sb = new StringBuilder();
        sb.AppendLine("# Android (Quest) switch report");
        sb.AppendLine();

        bool supported = BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android);
        sb.AppendLine("- Android module installed: " + supported);
        if (!supported)
        {
            sb.AppendLine("- STOP: Android Build Support is not installed for this Unity version. Install it from Unity Hub > Installs > 2022.3.62f2 > Add modules (Android Build Support + OpenJDK + SDK & NDK).");
            Write(sb);
            EditorUtility.DisplayDialog("Android", "Android Build Support is not installed. Install it from Unity Hub first.", "OK");
            return;
        }

        // ---- Player settings for Quest ----
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        if ((int)PlayerSettings.Android.minSdkVersion < 32)
            PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)32;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        var apis = PlayerSettings.GetGraphicsAPIs(BuildTarget.Android).ToList();
        if (!apis.Contains(UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3))
        {
            apis.Insert(0, UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, apis.ToArray());
        }
        PlayerSettings.productName = "PingPong 7 Colors";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.kmutt.pingpong7colors");
        PlayerSettings.Android.preferredInstallLocation = AndroidPreferredInstallLocation.Auto;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;

        sb.AppendLine("- Scripting backend: IL2CPP");
        sb.AppendLine("- Architecture: ARM64");
        sb.AppendLine("- Min SDK: " + PlayerSettings.Android.minSdkVersion + ", target: auto");
        sb.AppendLine("- Graphics APIs: " + string.Join(", ", PlayerSettings.GetGraphicsAPIs(BuildTarget.Android)));
        sb.AppendLine("- Product name: " + PlayerSettings.productName + ", package: " + PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android));
        sb.AppendLine("- Texture compression: ASTC");

        // ---- XR loader for Android ----
        try
        {
            EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out XRGeneralSettingsPerBuildTarget perTarget);
            if (perTarget == null)
            {
                sb.AppendLine("- XR: no XRGeneralSettingsPerBuildTarget found (open Project Settings > XR Plug-in Management once).");
            }
            else
            {
                var stand = perTarget.SettingsForBuildTarget(BuildTargetGroup.Standalone);
                if (stand != null && stand.AssignedSettings != null)
                    sb.AppendLine("- XR loaders (PC): " + string.Join(", ", stand.AssignedSettings.activeLoaders.Select(l => l ? l.GetType().Name : "null")));

                if (!perTarget.HasSettingsForBuildTarget(BuildTargetGroup.Android))
                    perTarget.CreateDefaultSettingsForBuildTarget(BuildTargetGroup.Android);
                if (!perTarget.HasManagerSettingsForBuildTarget(BuildTargetGroup.Android))
                    perTarget.CreateDefaultManagerSettingsForBuildTarget(BuildTargetGroup.Android);
                var gs = perTarget.SettingsForBuildTarget(BuildTargetGroup.Android);
                gs.InitManagerOnStart = true;
                var mgr = gs.AssignedSettings;
                var before = mgr.activeLoaders.Select(l => l ? l.GetType().FullName : "null").ToList();
                sb.AppendLine("- XR loaders (Android) before: " + (before.Count == 0 ? "none" : string.Join(", ", before)));

                bool hasOculus = before.Contains(OculusLoader);
                bool hasOpenXR = before.Contains(OpenXRLoader);
                if (!hasOculus && !hasOpenXR)
                {
                    bool ok = XRPackageMetadataStore.AssignLoader(mgr, OculusLoader, BuildTargetGroup.Android);
                    sb.AppendLine("- Assigned Oculus loader for Android: " + ok);
                }
                else if (hasOculus && hasOpenXR)
                {
                    XRPackageMetadataStore.RemoveLoader(mgr, OpenXRLoader, BuildTargetGroup.Android);
                    sb.AppendLine("- Both Oculus and OpenXR were on for Android; kept Oculus only.");
                }
                EditorUtility.SetDirty(gs);
                EditorUtility.SetDirty(mgr);
                EditorUtility.SetDirty(perTarget);
                sb.AppendLine("- XR loaders (Android) after: " + string.Join(", ", mgr.activeLoaders.Select(l => l ? l.GetType().FullName : "null")));
            }
        }
        catch (System.Exception e)
        {
            sb.AppendLine("- XR setup error: " + e.Message);
        }

        // ---- Quality default for Android ----
        var names = QualitySettings.names;
        sb.AppendLine("- Quality levels: " + string.Join(", ", names));

        AssetDatabase.SaveAssets();

        // ---- Switch ----
        sb.AppendLine("- Active target before: " + EditorUserBuildSettings.activeBuildTarget);
        Write(sb);
        bool switched = EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        sb.AppendLine("- SwitchActiveBuildTarget returned: " + switched);
        sb.AppendLine("- Active target after: " + EditorUserBuildSettings.activeBuildTarget);
        AssetDatabase.SaveAssets();
        Write(sb);
        Debug.Log("[ClaudeAndroidSwitch] done: " + EditorUserBuildSettings.activeBuildTarget);
    }

    static void Write(StringBuilder sb)
    {
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/android_switch.md", sb.ToString());
    }
}
#endif
