using UnityEngine;

/// <summary>
/// Carries the player's assessment between scenes:
/// - which ping-pong colour the player put in the jar (Scene 05) for the current patient,
/// - whether the next exam scene should keep the patient chosen on the result screen ("ผู้ป่วยรายถัดไป").
/// </summary>
public static class AssessmentSession
{
    public static bool HasSelection { get; private set; }
    public static PingPongJarTrigger.JarColor SelectedColor { get; private set; }
    public static string SelectedForPatientCode { get; private set; }

    static bool keepPatientForNextExam;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        HasSelection = false;
        SelectedForPatientCode = null;
        keepPatientForNextExam = false;
    }

    public static void SetSelected(PingPongJarTrigger.JarColor color)
    {
        SelectedColor = color;
        HasSelection = true;
        var p = PatientRecordDatabase.CurrentPatient;
        SelectedForPatientCode = p != null ? p.Code : null;
    }

    public static void SetSelected(PingPongSelector.PingPongColor color)
    {
        if (color == PingPongSelector.PingPongColor.None) { Clear(); return; }
        if (System.Enum.TryParse(color.ToString(), out PingPongJarTrigger.JarColor jc)) SetSelected(jc);
    }

    public static void Clear()
    {
        HasSelection = false;
        SelectedForPatientCode = null;
    }

    /// <summary>Selection that belongs to the given patient (ignores a stale one from an earlier case).</summary>
    public static bool TryGetSelectionFor(PatientRecordDatabase.PatientRecord p, out PingPongJarTrigger.JarColor color)
    {
        color = SelectedColor;
        return HasSelection && p != null && (SelectedForPatientCode == null || SelectedForPatientCode == p.Code);
    }

    public static void KeepPatientForNextExam() => keepPatientForNextExam = true;

    /// <summary>Called by the exam scene: true once if the result screen already picked the next patient.</summary>
    public static bool ConsumeKeepPatient()
    {
        bool k = keepPatientForNextExam;
        keepPatientForNextExam = false;
        return k;
    }
}
