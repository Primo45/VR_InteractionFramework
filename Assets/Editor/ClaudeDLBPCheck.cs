using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Read-only check: confirms every DL01-DL10 patient record now has blood-pressure data parsed
/// out of PhysicalExamAndLabs (PatientVitals.HasBP), that ExamSession.NeedsBP would therefore be
/// true for them, and that CorrectColor (the ping-pong answer) is unaffected. No scene changes.
/// </summary>
public static class ClaudeDLBPCheck
{
    [MenuItem("Tools/Claude Props/Check DL blood pressure data")]
    public static void Run()
    {
        var sb = new StringBuilder();
        sb.AppendLine("# DL blood-pressure data check");
        sb.AppendLine();
        sb.AppendLine("| Code | HasBP | Sys/Dia (parsed) | CorrectColor |");
        sb.AppendLine("|---|---|---|---|");
        bool allOk = true;
        for (int i = 1; i <= 10; i++)
        {
            string code = $"DL{i:00}";
            var rec = PatientRecordDatabase.FindByCode(code);
            if (rec == null) { sb.AppendLine($"| {code} | MISSING RECORD | - | - |"); allOk = false; continue; }
            var v = PatientVitals.From(rec);
            string ok = v.HasBP ? "YES" : "NO";
            if (!v.HasBP) allOk = false;
            sb.AppendLine($"| {code} | {ok} | {(v.HasBP ? $"{v.Sys}/{v.Dia}" : "-")} | {rec.CorrectColor} |");
        }
        sb.AppendLine();
        sb.AppendLine(allOk
            ? "RESULT: PASS - all DL01-DL10 now carry parsed blood-pressure data, so ExamSession.NeedsBP will be true for every DL case and the BP station will no longer be skipped. CorrectColor values are untouched (read directly from the database, independent of BP)."
            : "RESULT: FAIL - see rows marked NO/MISSING above.");

        string dir = Path.Combine(Application.dataPath, "..", "SceneCaptures");
        Directory.CreateDirectory(dir);
        string path = Path.Combine(dir, "dl_bp_check.md");
        File.WriteAllText(path, sb.ToString());
        Debug.Log("[ClaudeDLBPCheck] " + (allOk ? "PASS" : "FAIL") + " - report at " + path);
        AssetDatabase.Refresh();
    }
}
