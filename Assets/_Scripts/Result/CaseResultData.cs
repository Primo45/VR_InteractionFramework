using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using JarColor = PingPongJarTrigger.JarColor;

/// <summary>
/// Everything the result tablet shows, derived from the patient record + the colour the player chose.
/// Add a new case to PatientRecordDatabase (and optionally a reason line below) and the result screen follows.
/// </summary>
public static class CaseResultData
{
    public class ColorInfo
    {
        public string Name;        // "สีส้ม"
        public string Group;       // "กลุ่มผู้ป่วยอันตราย (ระดับ 2)"
        public Color Color;        // ball tint
        public string Criteria;    // short criteria line
        public string Meaning;     // what the colour means clinically
        public float Severity;     // for scoring distance
    }

    public class Result
    {
        public PatientRecordDatabase.PatientRecord Patient;
        public ColorInfo Correct;
        public ColorInfo Chosen;            // null when nothing was chosen
        public bool HasChoice, IsCorrect;
        public int Score;                   // 0-100, -1 when nothing was chosen
        public List<string> Measurements = new List<string>();
        public string Analysis;             // why this patient is this colour
        public string ColorReason;          // shown next to the big ball
        public List<(string head, string body)> Advice = new List<(string, string)>();   // 3อ. 3ลด
        public List<string> ExtraAdvice = new List<string>();                             // patient specific
        public List<string> Improvements = new List<string>();                            // when score < 100
    }

    public static readonly Dictionary<JarColor, ColorInfo> Colors = new Dictionary<JarColor, ColorInfo>
    {
        { JarColor.White,      new ColorInfo { Name = "สีขาว", Group = "กลุ่มผู้ป่วยปกติ", Color = new Color(0.97f, 0.97f, 0.95f), Severity = 0f,
            Criteria = "FBS < 100 mg/dL · ความดันโลหิต < 120/80 mmHg", Meaning = "ค่าทางสุขภาพอยู่ในเกณฑ์ปกติ ยังไม่มีความเสี่ยงต่อโรคเรื้อรัง" } },
        { JarColor.LightGreen, new ColorInfo { Name = "สีเขียวอ่อน", Group = "กลุ่มผู้ป่วยเสี่ยง", Color = new Color(0.55f, 0.92f, 0.50f), Severity = 1f,
            Criteria = "FBS 100-125 mg/dL · ความดันโลหิต 120-139/80-89 mmHg", Meaning = "อยู่ในภาวะก่อนเป็นโรค เสี่ยงสูงที่จะเป็นโรคเรื้อรังถ้าไม่ปรับพฤติกรรม" } },
        { JarColor.DarkGreen,  new ColorInfo { Name = "สีเขียวเข้ม", Group = "กลุ่มผู้ป่วยคุมได้ดี (ระดับ 0)", Color = new Color(0.12f, 0.62f, 0.28f), Severity = 1.5f,
            Criteria = "ป่วยแล้ว แต่ FBS < 126 mg/dL · ความดันโลหิต < 140/90 mmHg ขณะใช้ยา", Meaning = "ได้รับการวินิจฉัยแล้ว ควบคุมได้ตามเป้าหมาย และยังไม่มีภาวะแทรกซ้อน" } },
        { JarColor.Yellow,     new ColorInfo { Name = "สีเหลือง", Group = "กลุ่มผู้ป่วยเฝ้าระวัง (ระดับ 1)", Color = new Color(1.00f, 0.86f, 0.15f), Severity = 2f,
            Criteria = "FBS 126-154 mg/dL · ความดันโลหิต 140-159/90-99 mmHg", Meaning = "ควบคุมโรคได้ปานกลาง เริ่มมีความเสี่ยงต่อภาวะแทรกซ้อน" } },
        { JarColor.Orange,     new ColorInfo { Name = "สีส้ม", Group = "กลุ่มผู้ป่วยอันตราย (ระดับ 2)", Color = new Color(1.00f, 0.55f, 0.10f), Severity = 3f,
            Criteria = "FBS 155-182 mg/dL · ความดันโลหิต 160-179/100-109 mmHg", Meaning = "ควบคุมโรคไม่ได้ เสี่ยงสูงต่อความเสียหายของอวัยวะเป้าหมาย" } },
        { JarColor.Red,        new ColorInfo { Name = "สีแดง", Group = "กลุ่มผู้ป่วยวิกฤต (ระดับ 3)", Color = new Color(0.92f, 0.16f, 0.14f), Severity = 4f,
            Criteria = "FBS ≥ 183 mg/dL · ความดันโลหิต ≥ 180/110 mmHg", Meaning = "ระดับสูงจนอันตราย เสี่ยงต่อภาวะหัวใจหรือหลอดเลือดสมองเฉียบพลัน" } },
        { JarColor.Black,      new ColorInfo { Name = "สีดำ", Group = "กลุ่มผู้ป่วยโรคแทรกซ้อน", Color = new Color(0.13f, 0.13f, 0.15f), Severity = 5f,
            Criteria = "มีภาวะแทรกซ้อนแล้ว เช่น โรคไต จอประสาทตา หลอดเลือดสมอง หัวใจ แผลที่เท้า", Meaning = "มีความเสียหายของอวัยวะหรือภาวะแทรกซ้อนเรื้อรังแล้ว ต้องดูแลเฉพาะทาง" } },
    };

    // Why each case is its colour (values taken from PatientRecordDatabase)
    static readonly Dictionary<string, string> Reasons = new Dictionary<string, string>
    {
        { "HT01", "ความดันโลหิตเฉลี่ย 112/72 mmHg ต่ำกว่า 120/80 ไม่มีโรคประจำตัว และมีพฤติกรรมสุขภาพดี" },
        { "HT02", "ความดันโลหิตเฉลี่ย 132/84 mmHg อยู่ในช่วง 120-139/80-89 (ก่อนความดันสูง) ยังไม่ได้รับการวินิจฉัย ร่วมกับ BMI 26.4 และพฤติกรรมเสี่ยง" },
        { "HT03", "เป็นความดันโลหิตสูงที่ได้รับยาสม่ำเสมอ ความดันเฉลี่ย 128/78 mmHg ต่ำกว่า 140/90 และยังไม่พบภาวะแทรกซ้อน" },
        { "HT04", "ความดันโลหิตเฉลี่ย 148/94 mmHg อยู่ในช่วง 140-159/90-99 และมีอาการปวดศีรษะท้ายทอย" },
        { "HT05", "ความดันโลหิตเฉลี่ย 166/104 mmHg อยู่ในช่วง 160-179/100-109 รับประทานยาไม่สม่ำเสมอ มีอาการเวียนศีรษะ สูบบุหรี่ และ BMI 31.0" },
        { "HT06", "ความดันโลหิตเฉลี่ย 184/114 mmHg สูงเกิน 180/110 มีอาการปวดศีรษะรุนแรงและตามัว หยุดยาเอง" },
        { "HT07", "มีภาวะแทรกซ้อนแล้ว คือโรคหลอดเลือดสมองตีบ (แขนซ้ายยังอ่อนแรง) จึงจัดเป็นกลุ่มโรคแทรกซ้อน แม้ความดันจะ 172/102 mmHg" },
        { "HT08", "ความดันโลหิตเฉลี่ย 126/82 mmHg อยู่ในช่วงเสี่ยง ยังไม่เคยได้รับการวินิจฉัย ร่วมกับน้ำหนักเพิ่มและ BMI 27.4" },
        { "HT09", "เป็นความดันโลหิตสูงที่รับประทานยาสม่ำเสมอ ความดันเฉลี่ย 134/86 mmHg ต่ำกว่า 140/90 และไม่มีภาวะแทรกซ้อน" },
        { "HT10", "มีภาวะแทรกซ้อนแล้ว คือโรคไตเรื้อรังจากความดันโลหิตสูงที่เป็นมานาน" },
        { "DL01", "ระดับไขมันในเลือดอยู่ในเกณฑ์ปกติ (LDL-C 88, TC 165, TG 110 mg/dL) ไม่มีโรคร่วม และออกกำลังกายสม่ำเสมอ" },
        { "DL02", "LDL-C 124 และ TG 185 mg/dL สูงกว่าเกณฑ์เล็กน้อย ยังไม่เคยได้รับการวินิจฉัย และมีพฤติกรรมเสี่ยง" },
        { "DL03", "เป็นไขมันในเลือดผิดปกติที่รับประทานยาสม่ำเสมอ LDL-C 76 mg/dL อยู่ในเป้าหมาย และไม่มีโรคหัวใจและหลอดเลือด" },
        { "DL04", "LDL-C 152 และ TC 232 mg/dL สูงกว่าเกณฑ์ ไม่เคยรักษาต่อเนื่อง ร่วมกับ BMI 27.0" },
        { "DL05", "LDL-C 178, TG 245 และ HDL-C 38 mg/dL สูบบุหรี่ รับประทานยาไม่สม่ำเสมอ และ BMI 31.2" },
        { "DL06", "LDL-C 215 และ TG 500 mg/dL สูงมาก (TG สูงขนาดนี้เสี่ยงตับอ่อนอักเสบ) หยุดยาเองเป็นช่วง ๆ" },
        { "DL07", "มีภาวะแทรกซ้อนแล้ว คือเคยเป็นโรคหลอดเลือดสมองตีบ" },
        { "DL08", "LDL-C 128 และ TG 165 mg/dL สูงกว่าเกณฑ์เล็กน้อย ยังไม่เคยได้รับการวินิจฉัย น้ำหนักเพิ่มและ BMI 27.4" },
        { "DL09", "รักษาต่อเนื่องและปรับอาหารได้ดี LDL-C 62 mg/dL อยู่ในเป้าหมายของผู้ป่วยเบาหวาน และยังไม่มีภาวะแทรกซ้อน" },
        { "DL10", "มีภาวะแทรกซ้อนแล้ว คือเคยเป็นกล้ามเนื้อหัวใจตาย และมีโรคไตเรื้อรัง" },
        { "P01",  "FBS 80 mg/dL, HbA1c 4.5% และความดันโลหิต 110/70 mmHg อยู่ในเกณฑ์ปกติ" },
        { "P02",  "เป็นเบาหวานชนิดที่ 1 ที่ควบคุมได้ดี FBS 115 mg/dL (ต่ำกว่า 126) HbA1c 5.9% และไม่มีภาวะแทรกซ้อน (ความดัน 128/84 mmHg ควรเฝ้าระวังตามเกณฑ์เด็ก)" },
        { "P03",  "มีภาวะแทรกซ้อนแล้ว คือโรคหลอดเลือดสมองตีบและโรคไตเรื้อรังระยะที่ 3" },
        { "P04",  "FBS 120 mg/dL และ HbA1c 6.3% อยู่ในภาวะก่อนเบาหวาน ความดัน 130/85 mmHg อยู่ในช่วงเสี่ยง" },
        { "P05",  "ความดันโลหิต 185/105 mmHg และ FBS 190 mg/dL อยู่ในระดับวิกฤต (≥ 180 และ ≥ 183)" },
        { "P06",  "ความดันโลหิต 170/102 mmHg และ FBS 170 mg/dL อยู่ในช่วงระดับ 2 (160-179 และ 155-182)" },
        { "P07",  "ความดันโลหิต 150/95 mmHg และ FBS 145 mg/dL อยู่ในช่วงระดับ 1 (140-159 และ 126-154)" },
        { "P08",  "FBS 118 mg/dL, HbA1c 6.1% และความดัน 135/85 mmHg อยู่ในช่วงเสี่ยง ยังไม่ได้รับการวินิจฉัย" },
        { "P09",  "มีภาวะแทรกซ้อนแล้ว คือเบาหวานขึ้นจอประสาทตาและโรคไตจากเบาหวานระยะเริ่มต้น" },
        { "P10",  "FBS 140 mg/dL (126-154) HbA1c 6.5% และความดัน 148/96 mmHg (เกณฑ์เด็ก) อยู่ในกลุ่มเฝ้าระวัง" },
    };

    // 3อ. 3ลด by colour group
    static readonly Dictionary<JarColor, string[]> Advice3A3L = new Dictionary<JarColor, string[]>
    {
        { JarColor.White, new[] {
            "กินอาหารครบ 5 หมู่ เน้นผักและผลไม้รสไม่หวาน",
            "ออกกำลังกายระดับปานกลางอย่างน้อย 150 นาทีต่อสัปดาห์",
            "นอนหลับพักผ่อน 7-8 ชั่วโมง และจัดการความเครียด",
            "เลี่ยงเครื่องดื่มรสหวาน น้ำตาลไม่เกิน 6 ช้อนชาต่อวัน",
            "เลี่ยงของทอดและเนื้อติดมัน",
            "ลดเครื่องปรุงรสเค็ม เกลือไม่เกิน 1 ช้อนชาต่อวัน" } },
        { JarColor.LightGreen, new[] {
            "คุมปริมาณข้าวแป้ง เพิ่มผักครึ่งจาน ลดน้ำหนักให้ BMI ต่ำกว่า 23",
            "ออกกำลังกายอย่างน้อย 30 นาที 5 วันต่อสัปดาห์",
            "พักผ่อนให้พอ ลดความเครียดจากงาน",
            "งดชานม น้ำอัดลม กาแฟใส่น้ำตาล",
            "งดของทอด เลือกนึ่ง ต้ม ย่าง",
            "ลดน้ำปลา ซอส และอาหารแปรรูป (โซเดียม < 2,000 มก./วัน)" } },
        { JarColor.DarkGreen, new[] {
            "กินอาหารตามแผนเดิมที่คุมได้ดี ไม่ปล่อยให้กลับไปกินตามใจ",
            "ออกกำลังกายสม่ำเสมอต่อไป",
            "ดูแลอารมณ์ และรับประทานยาตรงเวลาตามแพทย์สั่ง",
            "คงการลดหวาน ตรวจระดับน้ำตาลตามนัด",
            "คงการลดมัน ตรวจไขมันตามนัด",
            "คงการลดเค็ม วัดความดันที่บ้านสม่ำเสมอ" } },
        { JarColor.Yellow, new[] {
            "ควบคุมอาหารอย่างเคร่งครัด แบ่งจานตามสัดส่วน (ผัก ½ ข้าว ¼ เนื้อ ¼)",
            "ออกกำลังกายแบบแอโรบิกสม่ำเสมอตามที่แพทย์แนะนำ",
            "จัดการความเครียด และนอนหลับให้เพียงพอ",
            "งดเครื่องดื่มและขนมหวานทุกชนิด",
            "งดของทอด กะทิ และเนื้อสัตว์ติดมัน",
            "ลดเค็มจริงจัง เลี่ยงอาหารหมักดองและบะหมี่กึ่งสำเร็จรูป" } },
        { JarColor.Orange, new[] {
            "คุมอาหารเคร่งครัดร่วมกับนักกำหนดอาหาร",
            "ออกกำลังกายเบา ๆ เมื่อแพทย์อนุญาต เลี่ยงการออกแรงหนักขณะค่ายังสูง",
            "ลดความเครียด และไม่หยุดยาเอง",
            "งดหวานทุกชนิด ตรวจน้ำตาลตามนัด",
            "งดมัน งดของทอด",
            "จำกัดเกลือและโซเดียมอย่างเคร่งครัด" } },
        { JarColor.Red, new[] {
            "ต้องพบแพทย์ทันทีเพื่อปรับการรักษา และกินอาหารตามแผนการรักษา",
            "งดออกแรงหนักจนกว่าค่าจะลดลง",
            "พักผ่อน ลดความเครียด หากเจ็บหน้าอก แขนขาอ่อนแรง พูดไม่ชัด โทร 1669 ทันที",
            "งดหวานทุกชนิด",
            "งดมันและของทอด",
            "งดอาหารเค็มจัดและอาหารหมักดอง" } },
        { JarColor.Black, new[] {
            "กินอาหารเฉพาะโรคตามคำแนะนำของแพทย์และนักกำหนดอาหาร (เช่น อาหารสำหรับโรคไต)",
            "ฟื้นฟูร่างกายและกายภาพบำบัดตามแผน ป้องกันความพิการ",
            "ดูแลจิตใจ ให้ครอบครัวช่วยดูแลและจัดยา",
            "คุมน้ำตาลอย่างเคร่งครัด ป้องกันภาวะแทรกซ้อนเพิ่ม",
            "คุมไขมันตามเป้าหมาย ป้องกันหลอดเลือดอุดตันซ้ำ",
            "จำกัดเกลือและโซเดียมตามแพทย์สั่ง" } },
    };

    static readonly string[] AdviceHeads = { "อาหาร", "ออกกำลังกาย", "อารมณ์", "ลดหวาน", "ลดมัน", "ลดเค็ม" };

    public static Result Evaluate(PatientRecordDatabase.PatientRecord p, bool hasChoice, JarColor chosen)
    {
        var r = new Result { Patient = p, HasChoice = hasChoice };
        r.Correct = Colors[p.CorrectColor];
        r.Chosen = hasChoice ? Colors[chosen] : null;
        r.IsCorrect = hasChoice && chosen == p.CorrectColor;
        r.Score = !hasChoice ? -1 : r.IsCorrect ? 100 : Mathf.Max(0, 100 - Mathf.RoundToInt(25f * Mathf.Abs(r.Correct.Severity - r.Chosen.Severity)));

        // measured values: one line per item
        foreach (var line in (p.PhysicalExamAndLabs ?? "").Split('\n'))
        {
            var parts = line.Split('|');
            string head = null;
            foreach (var raw in parts)
            {
                var t = raw.Trim();
                if (t.Length == 0) continue;
                // "ระดับไขมันในเลือด: TC 165 | LDL-C 88 ..." keeps the lipid panel on one entry per value
                if (head != null && !t.Contains(":")) { r.Measurements.Add(t.Contains("mg/dL") ? t : t + " mg/dL"); continue; }
                int c = t.IndexOf(':');
                if (c > 0 && t.StartsWith("ระดับไขมันในเลือด")) { head = t.Substring(0, c); r.Measurements.Add(t.Substring(c + 1).Trim() + " mg/dL"); continue; }
                r.Measurements.Add(t);
            }
        }

        r.Analysis = Reasons.TryGetValue(p.Code, out var why) ? why : r.Correct.Meaning;
        r.ColorReason = $"{r.Correct.Meaning}\n<size=80%><color=#9AA4B2>เกณฑ์: {r.Correct.Criteria}</color></size>";

        var lines = Advice3A3L[p.CorrectColor];
        for (int i = 0; i < 6; i++) r.Advice.Add((AdviceHeads[i], lines[i]));

        // patient-specific extras from the history
        string b = (p.BehaviorAndSocial ?? "") + " " + (p.PresentIllness ?? "") + " " + (p.CurrentMedications ?? "");
        if (Regex.IsMatch(b, "สูบบุหรี่(วันละ|ประมาณ)")) r.ExtraAdvice.Add("งดสูบบุหรี่ ขอรับคำปรึกษาคลินิกเลิกบุหรี่");
        if (Regex.IsMatch(b, "ดื่มเบียร์|ดื่มแอลกอฮอล์ตามโอกาส|ดื่มแอลกอฮอล์เป็นครั้งคราว")) r.ExtraAdvice.Add("ลดหรืองดเครื่องดื่มแอลกอฮอล์");
        if (Regex.IsMatch(b, "ไม่สม่ำเสมอ|หยุดยา|ลืม|ขาดนัด")) r.ExtraAdvice.Add("รับประทานยาให้ตรงเวลา ห้ามหยุดยาเอง และมาตามนัดทุกครั้ง");
        if (Regex.IsMatch(b, "นอนหลับน้อย|นอนหลับไม่ดี|ทำงานดึก|เป็นกะ")) r.ExtraAdvice.Add("จัดเวลานอนให้สม่ำเสมอ");
        if (Regex.IsMatch(b, "อินซูลิน|insulin")) r.ExtraAdvice.Add("ฉีดอินซูลินและเจาะน้ำตาลตามแผน พกของหวานไว้แก้น้ำตาลต่ำ");

        // what to improve when the answer was not 100%
        if (!hasChoice)
        {
            r.Improvements.Add("ยังไม่ได้เลือกสีปิงปองสำหรับผู้ป่วยรายนี้ กลับไปประเมินและใส่ลูกปิงปองลงโหลก่อน");
        }
        else if (!r.IsCorrect)
        {
            var c = r.Correct; var ch = r.Chosen;
            if (p.CorrectColor == JarColor.Black)
                r.Improvements.Add("ผู้ป่วยมีภาวะแทรกซ้อนแล้ว ซึ่งจัดเป็นสีดำเสมอ ไม่ว่าค่าความดันหรือน้ำตาลจะเป็นเท่าใด ให้อ่านประวัติการเจ็บป่วยให้ครบ");
            else if (chosen == JarColor.Black)
                r.Improvements.Add("สีดำใช้เมื่อมีภาวะแทรกซ้อนที่ยืนยันแล้ว (ไต จอประสาทตา หลอดเลือดสมอง หัวใจ แผลที่เท้า) ผู้ป่วยรายนี้ยังไม่มี");
            else if (p.CorrectColor == JarColor.DarkGreen)
                r.Improvements.Add("ผู้ป่วยได้รับการวินิจฉัยและรักษาอยู่แล้ว และค่าอยู่ในเป้าหมาย จึงเป็นสีเขียวเข้ม (คุมได้ดี)");
            else if (chosen == JarColor.DarkGreen)
                r.Improvements.Add("สีเขียวเข้มใช้กับผู้ป่วยที่ได้รับการวินิจฉัยแล้วและคุมได้ดีด้วยการรักษาเท่านั้น");
            else if (ch.Severity < c.Severity)
                r.Improvements.Add($"ประเมินต่ำกว่าความเป็นจริง {(c.Severity - ch.Severity >= 2 ? "หลายระดับ" : "1 ระดับ")} ควรดูค่าที่สูงที่สุดของผู้ป่วยเทียบกับเกณฑ์");
            else
                r.Improvements.Add("ประเมินสูงกว่าความเป็นจริง ค่าของผู้ป่วยยังไม่ถึงเกณฑ์ของสีที่เลือก");
            r.Improvements.Add($"ค่าที่ควรใช้ตัดสิน: {r.Analysis}");
            r.Improvements.Add($"ทบทวนเกณฑ์{c.Name}: {c.Criteria}");
        }
        return r;
    }

    public static string Hex(Color c) => "#" + ColorUtility.ToHtmlStringRGB(c);

    /// <summary>Age in years parsed from "39 ปี" / "39 years".</summary>
    public static int Age(PatientRecordDatabase.PatientRecord p)
    {
        var m = Regex.Match(p.AgeText ?? "", "\\d+");
        return m.Success ? int.Parse(m.Value) : 40;
    }

    public static float Bmi(PatientRecordDatabase.PatientRecord p)
    {
        var m = Regex.Match(p.PhysicalExamAndLabs ?? "", "BMI:\\s*([0-9.]+)");
        return m.Success && float.TryParse(m.Groups[1].Value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : 23f;
    }

    public static bool IsFemale(PatientRecordDatabase.PatientRecord p) => (p.Gender ?? "").Contains("หญิง") || (p.Gender ?? "").Contains("Female");
}
