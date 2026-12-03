using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;

/// <summary>
/// The measurable values of one patient, read from the doctor-checked record (PatientRecordDatabase.PhysicalExamAndLabs).
/// The instruments in the exam room show exactly these numbers — nothing is invented except the two blood-pressure
/// readings, which are the recorded average ±2/±1 mmHg so that their mean equals the recorded value.
/// </summary>
public class PatientVitals
{
    public string Code, Name;
    public int Age;
    public bool IsChild;
    public float HeightCm, WeightKg;
    public bool HasBP; public int Sys, Dia;
    public bool HasGlucose; public int FBS; public float HbA1c;
    public bool HasLipid; public int TC, LDL, HDL, TG, NonHDL; public string LdlNote = "";

    public enum Group { Diabetes, Hypertension, Dyslipidemia }
    public Group Disease => Code.StartsWith("HT") ? Group.Hypertension : Code.StartsWith("DL") ? Group.Dyslipidemia : Group.Diabetes;
    public bool NeedsBlood => HasGlucose || HasLipid;
    public string BloodTest => HasLipid ? "lipid" : HasGlucose ? "glucose" : "";
    public string BloodTestName => HasLipid ? "Lipid profile (TC, LDL-C, HDL-C, TG)" : "FBS + HbA1c";

    public float BMI => HeightCm > 0 ? Mathf.Round(WeightKg / Mathf.Pow(HeightCm / 100f, 2) * 10f) / 10f : 0;
    public string BmiText(float bmi)
    {
        if (IsChild) return "เด็ก: ประเมินด้วย BMI ตามอายุและเพศ";
        return bmi < 18.5f ? "น้ำหนักน้อย" : bmi < 23f ? "สมส่วน" : bmi < 25f ? "น้ำหนักเกิน" : bmi < 30f ? "อ้วนระดับ 1" : "อ้วนระดับ 2";
    }

    /// <summary>Cuff size that fits: children → S, BMI ≥ 30 → L (large arm), otherwise M (standard adult).</summary>
    public string CorrectCuff => IsChild ? "S" : BMI >= 30f ? "L" : "M";
    public static string CuffName(string c) => c == "S" ? "S (เด็ก/แขนเล็ก)" : c == "M" ? "M (ผู้ใหญ่มาตรฐาน)" : c == "L" ? "L (แขนใหญ่)" : c == "XL" ? "XL (ต้นขา/แขนใหญ่มาก)" : c;

    /// <summary>Reading n (1 or 2). Average of both = the recorded value.</summary>
    public Vector2Int Reading(int n) => n <= 1 ? new Vector2Int(Sys + 2, Dia + 1) : new Vector2Int(Sys - 2, Dia - 1);

    public string BloodResultText()
    {
        if (HasLipid)
            return $"TC {TC} mg/dL\nLDL-C {LDL} mg/dL {LdlNote}\nHDL-C {HDL} mg/dL\nTG {TG} mg/dL\nNon-HDL-C {NonHDL} mg/dL";
        if (HasGlucose) return $"FBS {FBS} mg/dL\nHbA1c {HbA1c.ToString("0.0", CultureInfo.InvariantCulture)} %";
        return "-";
    }

    public static PatientVitals From(PatientRecordDatabase.PatientRecord p)
    {
        var v = new PatientVitals { Code = p?.Code ?? "", Name = p?.FullName ?? "" };
        if (p == null) return v;
        string s = p.PhysicalExamAndLabs ?? "";
        var m = Regex.Match(p.AgeText ?? "", @"\d+"); if (m.Success) v.Age = int.Parse(m.Value);
        v.IsChild = v.Age > 0 && v.Age < 18 || (p.FullName ?? "").StartsWith("เด็ก");
        v.HeightCm = F(s, @"ส่วนสูง:\s*([\d.]+)");
        v.WeightKg = F(s, @"น้ำหนัก:\s*([\d.]+)");
        m = Regex.Match(s, @"ความดันโลหิต[^:]*:\s*(\d+)\s*/\s*(\d+)");
        if (m.Success) { v.HasBP = true; v.Sys = int.Parse(m.Groups[1].Value); v.Dia = int.Parse(m.Groups[2].Value); }
        m = Regex.Match(s, @"FBS:\s*(\d+)");
        if (m.Success) { v.HasGlucose = true; v.FBS = int.Parse(m.Groups[1].Value); v.HbA1c = F(s, @"HbA1c:\s*([\d.]+)"); }
        m = Regex.Match(s, @"TC\s*(\d+)");
        if (m.Success)
        {
            v.HasLipid = true; v.TC = int.Parse(m.Groups[1].Value);
            v.LDL = (int)F(s, @"LDL-C\s*(\d+)"); v.HDL = (int)F(s, @"HDL-C\s*(\d+)"); v.TG = (int)F(s, @"TG\s*(\d+)");
            v.NonHDL = (int)F(s, @"Non-HDL-C\s*(\d+)");
            var n = Regex.Match(s, @"LDL-C\s*\d+\s*(\([^)]*\))"); if (n.Success) v.LdlNote = n.Groups[1].Value;
        }
        return v;
    }

    static float F(string s, string pattern)
    {
        var m = Regex.Match(s, pattern);
        return m.Success && float.TryParse(m.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var f) ? f : 0f;
    }
}
