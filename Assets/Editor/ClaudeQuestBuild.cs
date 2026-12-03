// Test build for Meta Quest 3 (Android APK) with the scenes in Build Settings. The APK goes OUTSIDE the repository
// (…/GitHub/QuestBuilds) so nothing large ends up in git. Report: SceneCaptures/quest_build.md
// Menu: Tools > Claude > Build: Quest APK test build
#if UNITY_EDITOR
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class ClaudeQuestBuild
{
    [MenuItem("Tools/Claude/Build: Quest APK test build")]
    public static void Run()
    {
        var sb = new StringBuilder("# Quest test build\n\n");
        var proj = Directory.GetParent(Application.dataPath).FullName;
        var outDir = Path.Combine(Directory.GetParent(proj).FullName, "QuestBuilds");
        Directory.CreateDirectory(outDir);
        var apk = Path.Combine(outDir, "PingPong7Colors_test.apk");
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        sb.AppendLine($"- target {EditorUserBuildSettings.activeBuildTarget}, scenes {scenes.Length}: {string.Join(", ", scenes.Select(Path.GetFileNameWithoutExtension))}");
        sb.AppendLine($"- backend {PlayerSettings.GetScriptingBackend(BuildTargetGroup.Android)}, arch {PlayerSettings.Android.targetArchitectures}, min sdk {PlayerSettings.Android.minSdkVersion}, package {PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android)}");
        Write(sb);
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            sb.AppendLine("- STOP: active target is not Android (run Tools > Claude > Build: Switch to Android (Quest) first)");
            Write(sb); return;
        }
        var opt = new BuildPlayerOptions { scenes = scenes, locationPathName = apk, target = BuildTarget.Android, targetGroup = BuildTargetGroup.Android, options = BuildOptions.None };
        var t0 = System.DateTime.Now;
        BuildReport report = null;
        try { report = BuildPipeline.BuildPlayer(opt); }
        catch (System.Exception e) { sb.AppendLine("- build threw: " + e); }
        if (report != null)
        {
            var s = report.summary;
            sb.AppendLine($"- result **{s.result}**, errors {s.totalErrors}, warnings {s.totalWarnings}, size {s.totalSize / (1024f * 1024f):F1} MB, time {(System.DateTime.Now - t0).TotalMinutes:F1} min");
            sb.AppendLine($"- output {s.outputPath} exists {File.Exists(apk)}");
            foreach (var step in report.steps)
                foreach (var m in step.messages.Where(m => m.type == LogType.Error || m.type == LogType.Exception))
                    sb.AppendLine($"  - ERROR in '{step.name}': {m.content.Split('\n')[0]}");
            var big = report.packedAssets.SelectMany(p => p.contents).OrderByDescending(c => c.packedSize).Take(12);
            sb.AppendLine("- biggest assets:");
            foreach (var c in big) sb.AppendLine($"  - {c.sourceAssetPath} {c.packedSize / (1024f * 1024f):F1} MB");
        }
        Write(sb);
        Debug.Log(sb.ToString());
    }

    static void Write(StringBuilder sb)
    {
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/quest_build.md", sb.ToString());
    }
}
#endif
