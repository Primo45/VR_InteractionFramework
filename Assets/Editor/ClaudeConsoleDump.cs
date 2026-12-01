#if UNITY_EDITOR
using System;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

// Tools > Claude > Debug: Dump console to file
public static class ClaudeConsoleDump
{
    [MenuItem("Tools/Claude/Debug: Dump console to file")]
    public static void Dump()
    {
        var asm = typeof(EditorWindow).Assembly;
        var entries = asm.GetType("UnityEditor.LogEntries");
        var entryT = asm.GetType("UnityEditor.LogEntry");
        var sb = new StringBuilder();
        try
        {
            int count = (int)entries.GetMethod("StartGettingEntries", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Invoke(null, null);
            var get = entries.GetMethod("GetEntryInternal", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            var msgF = entryT.GetField("message", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            var modeF = entryT.GetField("mode", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            for (int i = 0; i < count; i++)
            {
                var e = Activator.CreateInstance(entryT);
                get.Invoke(null, new object[] { i, e });
                int mode = Convert.ToInt32(modeF.GetValue(e));
                string kind = (mode & (1 | 2 | 16 | 64 | 256 | 2048 | 131072 | 1048576)) != 0 ? "ERROR"
                            : (mode & (128 | 512 | 4096 | 262144)) != 0 ? "WARN" : "LOG";
                string msg = (string)msgF.GetValue(e);
                sb.AppendLine("## [" + kind + "] (mode " + mode + ")");
                sb.AppendLine(msg.Length > 1500 ? msg.Substring(0, 1500) + " …" : msg);
                sb.AppendLine();
            }
            entries.GetMethod("EndGettingEntries", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Invoke(null, null);
        }
        catch (Exception ex) { sb.AppendLine("dump failed: " + ex); }
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/console_dump.md", sb.ToString());
        Debug.Log("[ClaudeConsoleDump] written");
    }
}
#endif
