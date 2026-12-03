using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

/// <summary>
/// Everything the player did with the medical instruments for the current patient (Scene 04):
/// the measured values, the order of the steps and the mistakes. Cleared on every new case.
/// </summary>
public static class ExamSession
{
    public static string PatientCode { get; private set; }
    public static PatientVitals Vitals { get; private set; }
    public static bool HasData => !string.IsNullOrEmpty(PatientCode);

    // weight / height
    public static bool ScaleZeroed, OnScale, WeightMeasured, HeightMeasured, AnthroSaved;
    // blood pressure
    public static string Cuff = "";
    public static bool Rested, Positioned, CuffOn, BPSaved, CuffReturned;
    public static readonly List<Vector2Int> Readings = new List<Vector2Int>();
    // blood draw
    public static readonly List<string> BloodSteps = new List<string>();
    public static bool Gloves, Tourniquet, Alcohol, Drawn, Released, Labeled, LabelCorrect, Disposed;
    public static bool SwabBinned, CottonBinned, GlovesOff, NeedleOut;
    public static float WipeProgress;
    // analyzer
    public static bool TubeLoaded, ResultReady, BloodSaved;
    public static string TestChosen = "";
    /// <summary>The player ended the physical exam with the floating button before every exam was done.</summary>
    public static bool EndedEarly;

    public static readonly List<string> Errors = new List<string>();
    public static readonly List<string> Log = new List<string>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Clear();

    public static void Begin(string code)
    {
        if (PatientCode == code && Vitals != null) return;
        Clear();
        PatientCode = code;
        Vitals = PatientVitals.From(PatientRecordDatabase.FindByCode(code));
    }

    public static void Clear()
    {
        PatientCode = null; Vitals = null;
        ScaleZeroed = OnScale = WeightMeasured = HeightMeasured = AnthroSaved = false;
        Cuff = ""; Rested = Positioned = CuffOn = BPSaved = CuffReturned = false; Readings.Clear();
        BloodSteps.Clear(); Gloves = Tourniquet = Alcohol = Drawn = Released = Labeled = LabelCorrect = Disposed = false;
        SwabBinned = CottonBinned = GlovesOff = NeedleOut = false; WipeProgress = 0f;
        TubeLoaded = ResultReady = BloodSaved = false; TestChosen = ""; EndedEarly = false;
        Errors.Clear(); Log.Clear();
    }

    public static void Event(string s) { Log.Add(s); Debug.Log("[Exam] " + s); }
    public static void Error(string s) { if (!Errors.Contains(s)) Errors.Add(s); Event("ERROR " + s); }

    public static bool NeedsBP => Vitals != null && Vitals.HasBP;
    public static bool NeedsBlood => Vitals != null && Vitals.NeedsBlood;
    /// <summary>Used things are in the right bins (needle in the sharps box, swab + cotton in the waste bin) and the gloves are off.</summary>
    public static bool BloodCleanUp => Disposed && SwabBinned && CottonBinned && GlovesOff;
    public static bool BloodDone => Labeled && ResultReady && BloodSaved && TestChosen == Vitals?.BloodTest && BloodCleanUp;
    /// <summary>BP is complete once the average is saved and the cuff is taken off the arm and put back on the monitor.</summary>
    public static bool BPDone => BPSaved && CuffReturned;
    public static bool RequiredDone => Vitals != null && AnthroSaved && (!NeedsBP || BPDone) && (!NeedsBlood || BloodDone);
    /// <summary>The exam is over: everything required is done, or the player ended it early.</summary>
    public static bool Finished => RequiredDone || EndedEarly;

    public static Vector2Int BPAverage
    {
        get
        {
            if (Readings.Count == 0) return Vector2Int.zero;
            int s = 0, d = 0; foreach (var r in Readings) { s += r.x; d += r.y; }
            return new Vector2Int(Mathf.RoundToInt((float)s / Readings.Count), Mathf.RoundToInt((float)d / Readings.Count));
        }
    }

    public struct Summary
    {
        public int Required, Done, Score;
        public List<string> Missing, Errors;
        public string Measured;
    }

    public static Summary Evaluate()
    {
        var s = new Summary { Missing = new List<string>(), Errors = new List<string>(Errors) };
        void Item(bool need, bool ok, string name) { if (!need) return; s.Required++; if (ok) s.Done++; else s.Missing.Add(name); }
        Item(true, AnthroSaved, "ชั่งน้ำหนัก/วัดส่วนสูง");
        Item(NeedsBP, BPSaved, "วัดความดันโลหิต");
        Item(NeedsBP, Readings.Count >= 2, "วัดความดันครั้งที่ 2");
        Item(NeedsBP, CuffReturned, "ถอดผ้าพันแขนและเก็บคืนที่เดิม");
        Item(NeedsBlood, Labeled && Drawn, "เจาะเลือดและติดฉลาก");
        Item(NeedsBlood, Disposed, "ทิ้งเข็มลงภาชนะของมีคม");
        Item(NeedsBlood, SwabBinned && CottonBinned && GlovesOff, "ทิ้งสำลี/ถอดถุงมือลงถังขยะติดเชื้อ");
        Item(NeedsBlood, ResultReady && BloodSaved && TestChosen == Vitals?.BloodTest, "ตรวจวิเคราะห์และบันทึกผลเลือด (" + (Vitals?.BloodTestName ?? "") + ")");
        if (EndedEarly && s.Missing.Count > 0) s.Missing.Insert(0, "สิ้นสุดการตรวจร่างกายก่อนตรวจครบ");
        int pct = s.Required > 0 ? Mathf.RoundToInt(100f * s.Done / s.Required) : 0;
        s.Score = Mathf.Clamp(pct - 10 * Errors.Count, 0, 100);
        s.Measured = MeasuredText();
        return s;
    }

    /// <summary>Values the player actually measured (for the EMR tablet and the round report).</summary>
    public static string MeasuredText()
    {
        if (Vitals == null) return "";
        var sb = new StringBuilder();
        var v = Vitals;
        if (WeightMeasured) sb.Append($"น้ำหนัก {v.WeightKg.ToString("0.#", CultureInfo.InvariantCulture)} kg  ");
        if (HeightMeasured) sb.Append($"ส่วนสูง {v.HeightCm:0} cm  ");
        if (WeightMeasured && HeightMeasured) sb.Append($"BMI {v.BMI.ToString("0.0", CultureInfo.InvariantCulture)} ({v.BmiText(v.BMI)})  ");
        for (int i = 0; i < Readings.Count; i++) sb.Append($"BP ครั้งที่ {i + 1} {Readings[i].x}/{Readings[i].y}  ");
        if (Readings.Count > 0) sb.Append($"BP เฉลี่ย {BPAverage.x}/{BPAverage.y} mmHg  ");
        if (ResultReady) sb.Append(v.BloodResultText().Replace("\n", "  "));
        return sb.ToString().Trim();
    }
}
