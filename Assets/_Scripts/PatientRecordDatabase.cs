using UnityEngine;

/// <summary>
/// Stores the 30 simulated patient medical records (HT01-HT10, DL01-DL10, P01-P10) in Thai.
/// - Scene 4 uses FormatPlayerHistory() (history only, excludes measurements/labs/answers).
/// - Scene 6 uses FormatPlayerHistoryWithMeasurements() (same info + Physical Exam & Lab Results).
/// - CorrectColor stores เฉลยสีปิงปอง for jar evaluation in Scene 6.
/// </summary>
public static class PatientRecordDatabase
{
    public class PatientRecord
    {
        public string Code;
        public string FullName;
        public string Gender;
        public string AgeText;
        public string ChiefComplaint;
        public string PresentIllness;
        public string MedicalHistory;
        public string FamilyHistory;
        public string BehaviorAndSocial;
        public string CurrentMedications;
        public string PhysicalExamAndLabs;
        public PingPongJarTrigger.JarColor CorrectColor;

        public string FormatPlayerHistory()
        {
            return
                $"<b>[ ประวัติผู้ป่วย ]</b>\n" +
                $"<b>{Code}  {FullName}</b>  |  เพศ: {Gender}  |  อายุ: {AgeText}\n\n" +
                $"<b>• อาการสำคัญ:</b> {ChiefComplaint}\n" +
                $"<b>• ประวัติการเจ็บป่วยปัจจุบัน:</b> {PresentIllness}\n" +
                $"<b>• ประวัติการเจ็บป่วยในอดีต:</b> {MedicalHistory}\n" +
                $"<b>• ประวัติครอบครัว:</b> {FamilyHistory}\n" +
                $"<b>• พฤติกรรมและสังคม:</b> {BehaviorAndSocial}\n" +
                $"<b>• ยาที่ใช้ในปัจจุบัน:</b> {CurrentMedications}";
        }

        public string FormatPlayerHistoryWithMeasurements()
        {
            return
                FormatPlayerHistory() +
                $"\n\n<b>[ ผลการตรวจร่างกายและผลตรวจทางห้องปฏิบัติการ ]</b>\n" +
                PhysicalExamAndLabs;
        }
    }

    public static PatientRecord CurrentPatient { get; private set; }

    public static readonly PatientRecord[] AllPatients = new PatientRecord[]
    {
        // ================= Hypertension Cases (HT01 - HT10) =================
        new PatientRecord
        {
            Code = "HT01",
            FullName = "นายศราวุธ วัฒนชัย",
            Gender = "ชาย",
            AgeText = "39 ปี",
            ChiefComplaint = "ตรวจสุขภาพประจำปีของบริษัท ไม่มีอาการผิดปกติ",
            PresentIllness = "ไม่เคยวัดความดันโลหิตได้สูง ไม่มีอาการปวดศีรษะ ใจสั่น แน่นหน้าอก หรืออ่อนเพลียผิดปกติ",
            MedicalHistory = "ไม่มีโรคประจำตัว และไม่เคยรับประทานยาลดความดันโลหิต",
            FamilyHistory = "บิดาเป็นโรคความดันโลหิตสูงหลังอายุ 60 ปี",
            BehaviorAndSocial = "อาชีพนักบัญชี เดินเร็ววันละ 30 นาที สัปดาห์ละ 5 วัน รับประทานอาหารที่ปรุงเองที่บ้าน ไม่สูบบุหรี่ ไม่ดื่มแอลกอฮอล์",
            CurrentMedications = "ไม่มียาที่ใช้ประจำ",
            PhysicalExamAndLabs = "ส่วนสูง: 170 cm  |  น้ำหนัก: 62 kg  |  BMI: 21.5 (ปกติ)\nความดันโลหิต (เฉลี่ย): 112/72 mmHg",
            CorrectColor = PingPongJarTrigger.JarColor.White
        },
        new PatientRecord
        {
            Code = "HT02",
            FullName = "นางสาวกนกวรรณ พูนทรัพย์",
            Gender = "หญิง",
            AgeText = "34 ปี",
            ChiefComplaint = "ตรวจสุขภาพก่อนเข้าทำงาน",
            PresentIllness = "ไม่มีอาการเฉียบพลัน แต่ความดันโลหิตที่วัดซ้ำในวันตรวจสูงกว่าเกณฑ์ปกติ",
            MedicalHistory = "ไม่เคยได้รับการวินิจฉัยว่าเป็นโรคความดันโลหิตสูง",
            FamilyHistory = "มารดาเป็นโรคความดันโลหิตสูงและเบาหวานชนิดที่ 2",
            BehaviorAndSocial = "ทำงานหน้าคอมพิวเตอร์เป็นเวลานาน ดื่มชานมไข่มุกและรับประทานของทอดบ่อย ออกกำลังกายน้อย ไม่สูบบุหรี่",
            CurrentMedications = "ไม่มียาที่ใช้ประจำ",
            PhysicalExamAndLabs = "ส่วนสูง: 158 cm  |  น้ำหนัก: 66 kg  |  BMI: 26.4 (อ้วนระดับ 1)\nความดันโลหิต (เฉลี่ย): 132/84 mmHg",
            CorrectColor = PingPongJarTrigger.JarColor.LightGreen
        },
        new PatientRecord
        {
            Code = "HT03",
            FullName = "นายสมชาย ศรีสวัสดิ์",
            Gender = "ชาย",
            AgeText = "52 ปี",
            ChiefComplaint = "มาตรวจติดตามโรคความดันโลหิตสูงตามนัด",
            PresentIllness = "ได้รับการวินิจฉัยเมื่อ 3 ปีก่อน ปัจจุบันไม่มีอาการ และรับประทานยาสม่ำเสมอ",
            MedicalHistory = "โรคความดันโลหิตสูง ยังไม่พบภาวะแทรกซ้อน",
            FamilyHistory = "พี่ชายเป็นโรคความดันโลหิตสูง",
            BehaviorAndSocial = "อาชีพขับรถรับจ้าง ปั่นจักรยานสม่ำเสมอ เลิกสูบบุหรี่มา 5 ปี ดื่มแอลกอฮอล์นาน ๆ ครั้ง",
            CurrentMedications = "ยาลดความดันโลหิตตามแพทย์สั่ง",
            PhysicalExamAndLabs = "ส่วนสูง: 172 cm  |  น้ำหนัก: 71 kg  |  BMI: 24.0 (น้ำหนักเกิน)\nความดันโลหิต (เฉลี่ย): 128/78 mmHg",
            CorrectColor = PingPongJarTrigger.JarColor.DarkGreen
        },
        new PatientRecord
        {
            Code = "HT04",
            FullName = "นางกัญญารัตน์ มีสุข",
            Gender = "หญิง",
            AgeText = "46 ปี",
            ChiefComplaint = "ปวดตื้อบริเวณท้ายทอยเป็นพัก ๆ",
            PresentIllness = "วัดความดันโลหิตที่ร้านขายยาได้สูง 2 ครั้งในเดือนที่ผ่านมา จึงมาตรวจประเมิน",
            MedicalHistory = "ไม่เคยได้รับการวินิจฉัยว่าเป็นโรคความดันโลหิตสูง",
            FamilyHistory = "มารดาเป็นโรคความดันโลหิตสูงและไขมันในเลือดสูง",
            BehaviorAndSocial = "อาชีพแม่ค้าขายอาหาร ชิมอาหารบ่อยและใช้เครื่องปรุงรสเค็ม ไม่ค่อยออกกำลังกาย นอนหลับน้อย",
            CurrentMedications = "ไม่มียาที่ใช้ประจำ",
            PhysicalExamAndLabs = "ส่วนสูง: 160 cm  |  น้ำหนัก: 75 kg  |  BMI: 29.3 (อ้วนระดับ 1)\nความดันโลหิต (เฉลี่ย): 148/94 mmHg",
            CorrectColor = PingPongJarTrigger.JarColor.Yellow
        },
        new PatientRecord
        {
            Code = "HT05",
            FullName = "นายนรินทร์ ตั้งมั่น",
            Gender = "ชาย",
            AgeText = "55 ปี",
            ChiefComplaint = "เวียนศีรษะ และมารับยาต่อหลังขาดนัดติดตามการรักษา",
            PresentIllness = "เป็นโรคความดันโลหิตสูงมา 2 ปี ทำงานเป็นกะและลืมรับประทานยาบ่อย ความดันโลหิตที่วัดเองที่บ้านยังสูงอยู่",
            MedicalHistory = "โรคความดันโลหิตสูงและโรคอ้วน ยังไม่ยืนยันภาวะแทรกซ้อน",
            FamilyHistory = "บิดาเสียชีวิตจากโรคหลอดเลือดสมอง",
            BehaviorAndSocial = "รับประทานบะหมี่กึ่งสำเร็จรูปและของทอดบ่อย สูบบุหรี่วันละ 8-10 มวน ดื่มเบียร์ช่วงวันหยุดสุดสัปดาห์",
            CurrentMedications = "ยาลดความดันโลหิตตามแพทย์สั่ง แต่รับประทานไม่สม่ำเสมอ",
            PhysicalExamAndLabs = "ส่วนสูง: 168 cm  |  น้ำหนัก: 87.5 kg  |  BMI: 31.0 (อ้วนระดับ 2)\nความดันโลหิต (เฉลี่ย): 166/104 mmHg",
            CorrectColor = PingPongJarTrigger.JarColor.Orange
        },
        new PatientRecord
        {
            Code = "HT06",
            FullName = "นางสุนีย์ บุญเรือง",
            Gender = "หญิง",
            AgeText = "62 ปี",
            ChiefComplaint = "ปวดศีรษะรุนแรง และตามัวเป็นบางครั้ง",
            PresentIllness = "เป็นโรคความดันโลหิตสูงมา 8 ปี หยุดยาเป็นช่วง ๆ ในช่วง 3 เดือนที่ผ่านมา",
            MedicalHistory = "โรคความดันโลหิตสูง ไขมันในเลือดผิดปกติ และโรคอ้วน ยังไม่ยืนยันภาวะแทรกซ้อนต่ออวัยวะเป้าหมาย",
            FamilyHistory = "มารดามีประวัติเป็นโรคหลอดเลือดสมอง",
            BehaviorAndSocial = "อาชีพแม่ค้าในตลาด ชอบอาหารหมักดองและแกงกะทิ ไม่ออกกำลังกาย นอนหลับไม่ดี",
            CurrentMedications = "ยาลดความดันโลหิตและยาลดไขมันในเลือด หยุดยาเองเป็นช่วง ๆ",
            PhysicalExamAndLabs = "ส่วนสูง: 155 cm  |  น้ำหนัก: 79 kg  |  BMI: 32.9 (อ้วนระดับ 2)\nความดันโลหิต (เฉลี่ย): 184/114 mmHg",
            CorrectColor = PingPongJarTrigger.JarColor.Red
        },
        new PatientRecord
        {
            Code = "HT07",
            FullName = "นายปรีชา แสงทอง",
            Gender = "ชาย",
            AgeText = "68 ปี",
            ChiefComplaint = "มาตรวจติดตามหลังเป็นโรคหลอดเลือดสมองตีบ",
            PresentIllness = "มีอาการอ่อนแรงครึ่งซีกเมื่อ 8 เดือนก่อน ปัจจุบันเดินโดยใช้ไม้เท้า และแขนซ้ายอ่อนแรงเล็กน้อย",
            MedicalHistory = "โรคความดันโลหิตสูง เบาหวาน และโรคหลอดเลือดสมองตีบ",
            FamilyHistory = "บิดาเป็นโรคความดันโลหิตสูง",
            BehaviorAndSocial = "อาศัยอยู่กับภรรยาซึ่งช่วยจัดยาให้ เลิกสูบบุหรี่หลังเป็นโรคหลอดเลือดสมอง",
            CurrentMedications = "ยาลดความดันโลหิตและยาป้องกันการเกิดโรคหลอดเลือดสมองซ้ำ",
            PhysicalExamAndLabs = "ส่วนสูง: 165 cm  |  น้ำหนัก: 75 kg  |  BMI: 27.5 (อ้วนระดับ 1)\nความดันโลหิต (เฉลี่ย): 172/102 mmHg",
            CorrectColor = PingPongJarTrigger.JarColor.Black
        },
        new PatientRecord
        {
            Code = "HT08",
            FullName = "นางสาวรุ่งนภา ชัยวัฒน์",
            Gender = "หญิง",
            AgeText = "32 ปี",
            ChiefComplaint = "ตรวจสุขภาพประจำปี น้ำหนักเพิ่มขึ้น 6 กก. ในปีที่ผ่านมา",
            PresentIllness = "ไม่มีอาการผิดปกติ แต่ทำงานดึกและสั่งอาหารเดลิเวอรีเกือบทุกวัน",
            MedicalHistory = "ไม่เคยได้รับการวินิจฉัยว่าเป็นโรคความดันโลหิตสูง",
            FamilyHistory = "บิดาเป็นโรคความดันโลหิตสูง",
            BehaviorAndSocial = "อาชีพนักออกแบบ ใช้หน้าจอเป็นเวลานาน ดื่มกาแฟใส่น้ำตาลทุกวัน ไม่สูบบุหรี่",
            CurrentMedications = "ไม่มียาที่ใช้ประจำ",
            PhysicalExamAndLabs = "ส่วนสูง: 162 cm  |  น้ำหนัก: 72 kg  |  BMI: 27.4 (อ้วนระดับ 1)\nความดันโลหิต (เฉลี่ย): 126/82 mmHg",
            CorrectColor = PingPongJarTrigger.JarColor.LightGreen
        },
        new PatientRecord
        {
            Code = "HT09",
            FullName = "นางจุฑามาศ พัฒนกิจ",
            Gender = "หญิง",
            AgeText = "57 ปี",
            ChiefComplaint = "มาตรวจติดตามหลังปรับเปลี่ยนพฤติกรรมมา 3 เดือน",
            PresentIllness = "ได้รับการวินิจฉัยโรคความดันโลหิตสูงเมื่อ 1 ปีก่อน ปัจจุบันรับประทานยาสม่ำเสมอและวัดความดันโลหิตเองที่บ้าน",
            MedicalHistory = "โรคความดันโลหิตสูง ไม่มีโรคร่วมสำคัญหรือภาวะแทรกซ้อนที่ยืนยันแล้ว",
            FamilyHistory = "พี่สาวเป็นโรคความดันโลหิตสูง",
            BehaviorAndSocial = "ครูเกษียณ เดินในสวนทุกเช้า ทำอาหารรับประทานเองที่บ้าน ลดน้ำปลาและอาหารแปรรูป ไม่สูบบุหรี่",
            CurrentMedications = "ยาลดความดันโลหิตตามแพทย์สั่ง รับประทานสม่ำเสมอ",
            PhysicalExamAndLabs = "ส่วนสูง: 160 cm  |  น้ำหนัก: 64 kg  |  BMI: 25.0 (อ้วนระดับ 1)\nความดันโลหิต (เฉลี่ย): 134/86 mmHg",
            CorrectColor = PingPongJarTrigger.JarColor.DarkGreen
        },
        new PatientRecord
        {
            Code = "HT10",
            FullName = "นายวิชัย ภักดี",
            Gender = "ชาย",
            AgeText = "67 ปี",
            ChiefComplaint = "มาตรวจติดตามการทำงานของไตและความดันโลหิตตามนัด",
            PresentIllness = "เป็นโรคความดันโลหิตสูงมานาน และเกิดโรคไตเรื้อรังระหว่างการติดตามการรักษา",
            MedicalHistory = "โรคความดันโลหิตสูง โรคไตเรื้อรัง และไขมันในเลือดผิดปกติ",
            FamilyHistory = "มารดาเป็นโรคไตเรื้อรังร่วมกับโรคความดันโลหิตสูง",
            BehaviorAndSocial = "อาชีพทำสวน รับประทานอาหารหมักดองบ่อย เคยสูบบุหรี่ (เลิกแล้ว) ภรรยาช่วยดูแลเรื่องยา",
            CurrentMedications = "ยาลดความดันโลหิตและยาสำหรับดูแลโรคไต",
            PhysicalExamAndLabs = "ส่วนสูง: 170 cm  |  น้ำหนัก: 72 kg  |  BMI: 24.9 (น้ำหนักเกิน)\nความดันโลหิต (เฉลี่ย): 158/96 mmHg",
            CorrectColor = PingPongJarTrigger.JarColor.Black
        },

        // ================= Dyslipidemia Cases (DL01 - DL10) =================
        new PatientRecord
        {
            Code = "DL01",
            FullName = "นายกฤตภาส วงศ์สวัสดิ์",
            Gender = "ชาย",
            AgeText = "32 ปี",
            ChiefComplaint = "ตรวจสุขภาพประจำปี ไม่มีอาการผิดปกติ",
            PresentIllness = "ไม่เคยได้รับแจ้งว่ามีคอเลสเตอรอลสูง ออกกำลังกายสม่ำเสมอ และไม่สูบบุหรี่",
            MedicalHistory = "ไม่มีโรคเบาหวาน ความดันโลหิตสูง หรือโรคหัวใจและหลอดเลือด",
            FamilyHistory = "ไม่มีญาติสายตรงเป็นโรคหัวใจก่อนวัยอันควร",
            BehaviorAndSocial = "อาชีพวิศวกร วิ่งสัปดาห์ละ 3-4 วัน รับประทานอาหารหลากหลาย ดื่มแอลกอฮอล์นาน ๆ ครั้ง",
            CurrentMedications = "ไม่มียาที่ใช้ประจำ",
            PhysicalExamAndLabs = "ส่วนสูง: 175 cm  |  น้ำหนัก: 66 kg  |  BMI: 21.6 kg/m² (ปกติ)\nความดันโลหิต (เฉลี่ย): 113/73 mmHg\nระดับไขมันในเลือด: TC 165 | LDL-C 88 (คำนวณ) | HDL-C 55 | TG 110 | Non-HDL-C 110 mg/dL",
            CorrectColor = PingPongJarTrigger.JarColor.White
        },
        new PatientRecord
        {
            Code = "DL02",
            FullName = "นางสาวพิมพ์ชนก จันทร์เพ็ญ",
            Gender = "หญิง",
            AgeText = "37 ปี",
            ChiefComplaint = "ตรวจสุขภาพก่อนเข้าทำงาน น้ำหนักเพิ่มขึ้นเล็กน้อยในช่วง 2 ปี",
            PresentIllness = "ไม่มีอาการเฉพาะ นั่งทำงานเป็นเวลานาน และดื่มเครื่องดื่มรสหวานหลายวันต่อสัปดาห์",
            MedicalHistory = "ไม่เคยได้รับการวินิจฉัยว่ามีไขมันในเลือดผิดปกติ",
            FamilyHistory = "มารดาเป็นเบาหวานชนิดที่ 2 และไขมันในเลือดสูง",
            BehaviorAndSocial = "ทำงานสำนักงานหน้าคอมพิวเตอร์ ไม่ค่อยออกกำลังกาย ไม่สูบบุหรี่",
            CurrentMedications = "ไม่มียาลดไขมันในเลือด",
            PhysicalExamAndLabs = "ส่วนสูง: 160 cm  |  น้ำหนัก: 59 kg  |  BMI: 23.0 kg/m² (น้ำหนักเกิน)\nความดันโลหิต (เฉลี่ย): 125/81 mmHg\nระดับไขมันในเลือด: TC 208 | LDL-C 124 (คำนวณ) | HDL-C 47 | TG 185 | Non-HDL-C 161 mg/dL",
            CorrectColor = PingPongJarTrigger.JarColor.LightGreen
        },
        new PatientRecord
        {
            Code = "DL03",
            FullName = "นายธนกร สุขใจ",
            Gender = "ชาย",
            AgeText = "48 ปี",
            ChiefComplaint = "มาตรวจติดตามภาวะไขมันในเลือดผิดปกติตามนัด ไม่มีอาการ",
            PresentIllness = "ได้รับการวินิจฉัยภาวะไขมันในเลือดผิดปกติเมื่อ 3 ปีก่อน รับประทานยาสม่ำเสมอ",
            MedicalHistory = "ภาวะไขมันในเลือดผิดปกติ ไม่มีโรคหัวใจและหลอดเลือด",
            FamilyHistory = "พี่ชายมีไขมันในเลือดสูง",
            BehaviorAndSocial = "ปั่นจักรยานวันละ 30 นาที สัปดาห์ละ 5 วัน เคยสูบบุหรี่ (เลิกแล้ว)",
            CurrentMedications = "ยาลดไขมันในเลือดตามแพทย์สั่ง",
            PhysicalExamAndLabs = "ส่วนสูง: 172 cm  |  น้ำหนัก: 71 kg  |  BMI: 24.0 kg/m² (น้ำหนักเกิน)\nความดันโลหิต (เฉลี่ย): 117/75 mmHg\nระดับไขมันในเลือด: TC 150 | LDL-C 76 (คำนวณ) | HDL-C 50 | TG 120 | Non-HDL-C 100 mg/dL",
            CorrectColor = PingPongJarTrigger.JarColor.DarkGreen
        },
        new PatientRecord
        {
            Code = "DL04",
            FullName = "นางอรทัย แก้วกาญจน์",
            Gender = "หญิง",
            AgeText = "45 ปี",
            ChiefComplaint = "มาตรวจหลังน้ำหนักเพิ่มขึ้นและรู้สึกเหนื่อยง่าย",
            PresentIllness = "เคยได้รับแจ้งว่ามีคอเลสเตอรอลสูง แต่ไม่ได้มาตรวจติดตาม",
            MedicalHistory = "ไม่มีโรคหัวใจและหลอดเลือดที่ทราบ",
            FamilyHistory = "มารดามีไขมันในเลือดสูง",
            BehaviorAndSocial = "อาชีพแม่ค้าขายอาหาร ชิมอาหารทอดและอาหารใส่กะทิบ่อย ไม่ค่อยออกกำลังกาย",
            CurrentMedications = "ไม่มี",
            PhysicalExamAndLabs = "ส่วนสูง: 160 cm  |  น้ำหนัก: 69 kg  |  BMI: 27.0 kg/m² (อ้วนระดับ 1)\nความดันโลหิต (เฉลี่ย): 133/85 mmHg\nระดับไขมันในเลือด: TC 232 | LDL-C 152 (คำนวณ) | HDL-C 44 | TG 180 | Non-HDL-C 188 mg/dL",
            CorrectColor = PingPongJarTrigger.JarColor.Yellow
        },
        new PatientRecord
        {
            Code = "DL05",
            FullName = "นายบรรพต ตั้งตรง",
            Gender = "ชาย",
            AgeText = "55 ปี",
            ChiefComplaint = "มาตรวจติดตามหลังขาดนัดหลายเดือน",
            PresentIllness = "ทราบว่ามีคอเลสเตอรอลสูง แต่รับประทานยาไม่สม่ำเสมอเพราะทำงานเป็นกะ",
            MedicalHistory = "ภาวะไขมันในเลือดผิดปกติและโรคอ้วน ยังไม่ยืนยันภาวะแทรกซ้อน",
            FamilyHistory = "บิดาเป็นโรคหลอดเลือดสมองเมื่ออายุ 62 ปี",
            BehaviorAndSocial = "รับประทานอาหารสะดวกซื้อ อาหารแปรรูป และของทอด สูบบุหรี่วันละ 8-10 มวน",
            CurrentMedications = "ยาลดไขมันในเลือดตามแพทย์สั่ง แต่ใช้ไม่สม่ำเสมอ",
            PhysicalExamAndLabs = "ส่วนสูง: 168 cm  |  น้ำหนัก: 88 kg  |  BMI: 31.2 kg/m² (อ้วนระดับ 2)\nความดันโลหิต (เฉลี่ย): 148/95 mmHg\nระดับไขมันในเลือด: TC 265 | LDL-C 178 (คำนวณ) | HDL-C 38 | TG 245 | Non-HDL-C 227 mg/dL",
            CorrectColor = PingPongJarTrigger.JarColor.Orange
        },
        new PatientRecord
        {
            Code = "DL06",
            FullName = "นางมาลี รุ่งเรือง",
            Gender = "หญิง",
            AgeText = "61 ปี",
            ChiefComplaint = "มาตรวจติดตามระดับไขมันหลังหยุดยาเป็นช่วง ๆ",
            PresentIllness = "ไม่มีอาการปวดท้อง แต่รับประทานขนมหวานและแกงกะทิบ่อย",
            MedicalHistory = "ภาวะไขมันในเลือดผิดปกติและโรคอ้วน ยังไม่ยืนยันโรคหัวใจ โรคหลอดเลือดสมอง หรือตับอ่อนอักเสบ",
            FamilyHistory = "มารดามีประวัติเป็นโรคหลอดเลือดสมอง",
            BehaviorAndSocial = "ไม่ออกกำลังกาย ไม่สูบบุหรี่ ดื่มแอลกอฮอล์นาน ๆ ครั้ง",
            CurrentMedications = "ยาลดไขมันในเลือดตามแพทย์สั่ง หยุดยาเองเป็นช่วง ๆ",
            PhysicalExamAndLabs = "ส่วนสูง: 155 cm  |  น้ำหนัก: 79 kg  |  BMI: 32.9 kg/m² (อ้วนระดับ 2)\nความดันโลหิต (เฉลี่ย): 150/93 mmHg\nระดับไขมันในเลือด: TC 345 | LDL-C 215 (วัดโดยตรง) | HDL-C 32 | TG 500 | Non-HDL-C 313 mg/dL",
            CorrectColor = PingPongJarTrigger.JarColor.Red
        },
        new PatientRecord
        {
            Code = "DL07",
            FullName = "นายชาญณรงค์ บุญมี",
            Gender = "ชาย",
            AgeText = "68 ปี",
            ChiefComplaint = "มาตรวจติดตามหลังเป็นโรคหลอดเลือดสมองตีบ",
            PresentIllness = "เป็นโรคหลอดเลือดสมองตีบเมื่อ 8 เดือนก่อน ปัจจุบันมีผู้ดูแลช่วยจัดยาให้",
            MedicalHistory = "ภาวะไขมันในเลือดผิดปกติ โรคความดันโลหิตสูง และโรคหลอดเลือดสมองตีบ",
            FamilyHistory = "บิดาเสียชีวิตจากโรคหัวใจ",
            BehaviorAndSocial = "เลิกสูบบุหรี่หลังเป็นโรคหลอดเลือดสมอง และพยายามลดอาหารเค็มและอาหารมัน",
            CurrentMedications = "ยาลดไขมันในเลือดและยาป้องกันโรคหลอดเลือดตามแพทย์สั่ง",
            PhysicalExamAndLabs = "ส่วนสูง: 165 cm  |  น้ำหนัก: 75 kg  |  BMI: 27.5 kg/m² (อ้วนระดับ 1)\nความดันโลหิต (เฉลี่ย): 132/81 mmHg\nระดับไขมันในเลือด: TC 188 | LDL-C 108 (คำนวณ) | HDL-C 38 | TG 210 | Non-HDL-C 150 mg/dL",
            CorrectColor = PingPongJarTrigger.JarColor.Black
        },
        new PatientRecord
        {
            Code = "DL08",
            FullName = "นางสาวณิชาภัทร แสงดาว",
            Gender = "หญิง",
            AgeText = "32 ปี",
            ChiefComplaint = "ตรวจสุขภาพประจำปี น้ำหนักเพิ่มขึ้น 6 กก. ใน 1 ปี",
            PresentIllness = "ทำงานดึกและรับประทานอาหารเดลิเวอรีเกือบทุกวัน",
            MedicalHistory = "ไม่เคยได้รับการวินิจฉัยว่ามีไขมันในเลือดผิดปกติ",
            FamilyHistory = "บิดามีไขมันในเลือดสูง",
            BehaviorAndSocial = "ใช้หน้าจอเป็นเวลานาน ดื่มกาแฟใส่น้ำตาลทุกวัน ไม่สูบบุหรี่",
            CurrentMedications = "ไม่มี",
            PhysicalExamAndLabs = "ส่วนสูง: 162 cm  |  น้ำหนัก: 72 kg  |  BMI: 27.4 kg/m² (อ้วนระดับ 1)\nความดันโลหิต (เฉลี่ย): 124/79 mmHg\nระดับไขมันในเลือด: TC 205 | LDL-C 128 (คำนวณ) | HDL-C 44 | TG 165 | Non-HDL-C 161 mg/dL",
            CorrectColor = PingPongJarTrigger.JarColor.LightGreen
        },
        new PatientRecord
        {
            Code = "DL09",
            FullName = "นางวรรณา ศรีสุข",
            Gender = "หญิง",
            AgeText = "57 ปี",
            ChiefComplaint = "มาตรวจติดตามหลังปรับอาหารและรับประทานยาสม่ำเสมอมา 3 เดือน",
            PresentIllness = "จดบันทึกการรับประทานอาหารและออกกำลังกายสม่ำเสมอ",
            MedicalHistory = "ภาวะไขมันในเลือดผิดปกติและเบาหวานชนิดที่ 2 ยังไม่ยืนยันโรคหัวใจและหลอดเลือดจากหลอดเลือดแดงแข็ง (ASCVD)",
            FamilyHistory = "พี่สาวเป็นเบาหวานและมีไขมันในเลือดสูง",
            BehaviorAndSocial = "เดินทุกเช้า ทำอาหารรับประทานเองที่บ้าน ไม่สูบบุหรี่ ไม่ดื่มแอลกอฮอล์",
            CurrentMedications = "ยาลดไขมันในเลือดและยาเบาหวานตามแพทย์สั่ง",
            PhysicalExamAndLabs = "ส่วนสูง: 160 cm  |  น้ำหนัก: 64 kg  |  BMI: 25.0 kg/m² (อ้วนระดับ 1)\nความดันโลหิต (เฉลี่ย): 119/75 mmHg\nระดับไขมันในเลือด: TC 135 | LDL-C 62 (คำนวณ) | HDL-C 54 | TG 95 | Non-HDL-C 81 mg/dL",
            CorrectColor = PingPongJarTrigger.JarColor.DarkGreen
        },
        new PatientRecord
        {
            Code = "DL10",
            FullName = "นายประเสริฐ อินทอง",
            Gender = "ชาย",
            AgeText = "67 ปี",
            ChiefComplaint = "มาตรวจติดตามหลังเคยเป็นกล้ามเนื้อหัวใจตาย",
            PresentIllness = "เคยนอนโรงพยาบาลด้วยภาวะกล้ามเนื้อหัวใจตายเมื่อ 2 ปีก่อน",
            MedicalHistory = "ภาวะไขมันในเลือดผิดปกติ โรคหลอดเลือดหัวใจ และโรคไตเรื้อรัง",
            FamilyHistory = "มารดาเป็นโรคหัวใจและเบาหวาน",
            BehaviorAndSocial = "เคยสูบบุหรี่ (เลิกแล้ว) ภรรยาช่วยจัดยาให้",
            CurrentMedications = "ยาลดไขมันในเลือดและยาโรคหัวใจตามแพทย์สั่ง",
            PhysicalExamAndLabs = "ส่วนสูง: 170 cm  |  น้ำหนัก: 76 kg  |  BMI: 26.3 kg/m² (อ้วนระดับ 1)\nความดันโลหิต (เฉลี่ย): 127/77 mmHg\nระดับไขมันในเลือด: TC 182 | LDL-C 96 (คำนวณ) | HDL-C 36 | TG 250 | Non-HDL-C 146 mg/dL",
            CorrectColor = PingPongJarTrigger.JarColor.Black
        },

        // ================= Diabetes Cases (P01 - P10) =================
        new PatientRecord
        {
            Code = "P01",
            FullName = "เด็กชายกฤตภัทร เวณุ",
            Gender = "ชาย",
            AgeText = "11 ปี",
            ChiefComplaint = "ตรวจสุขภาพประจำปีของโรงเรียน",
            PresentIllness = "สุขภาพแข็งแรงดี ไม่มีอาการกระหายน้ำมาก ปัสสาวะบ่อย น้ำหนักลด หรืออ่อนเพลีย",
            MedicalHistory = "ไม่มีโรคประจำตัว ไม่มีประวัติแพ้ยา และไม่มีโรคเรื้อรัง",
            FamilyHistory = "บิดาเป็นเบาหวานชนิดที่ 2 เมื่ออายุ 45 ปี มารดาสุขภาพแข็งแรง ปู่เป็นโรคความดันโลหิตสูง",
            BehaviorAndSocial = "รับประทานอาหารครบ 3 มื้อ มีขนมและน้ำอัดลมเป็นบางครั้ง เล่นกับเพื่อนที่โรงเรียนอย่างกระฉับกระเฉงทุกวัน",
            CurrentMedications = "ไม่มียาที่ใช้ประจำ",
            PhysicalExamAndLabs = "ส่วนสูง: 140 cm  |  น้ำหนัก: 34 kg  |  BMI: 17.3 (เด็ก - ประเมินตามอายุและเพศ)\nความดันโลหิต: 110/70 mmHg  |  FBS: 80 mg/dL  |  HbA1c: 4.5%",
            CorrectColor = PingPongJarTrigger.JarColor.White
        },
        new PatientRecord
        {
            Code = "P02",
            FullName = "เด็กหญิงมิรันยา ศุภเวช",
            Gender = "หญิง",
            AgeText = "12 ปี",
            ChiefComplaint = "มาตรวจติดตามโรคเบาหวานชนิดที่ 1",
            PresentIllness = "ได้รับการวินิจฉัยเบาหวานชนิดที่ 1 เมื่ออายุ 10 ปี หลังมีอาการปัสสาวะบ่อย กระหายน้ำมาก และน้ำหนักลด ปัจจุบันฉีดอินซูลินแบบ basal-bolus สม่ำเสมอ เจาะน้ำตาลปลายนิ้วตามแผน และไม่มีภาวะน้ำตาลในเลือดต่ำรุนแรงในช่วงนี้",
            MedicalHistory = "เบาหวานชนิดที่ 1 มา 2 ปี ไม่มีภาวะเลือดเป็นกรดจากคีโตน (DKA) ซ้ำ หรือประวัติน้ำตาลในเลือดต่ำรุนแรง",
            FamilyHistory = "ไม่มีคนในครอบครัวเป็นเบาหวานชนิดที่ 1 ยายเป็นเบาหวานชนิดที่ 2",
            BehaviorAndSocial = "อาศัยอยู่กับมารดา รับประทานอาหารตามแผนของนักกำหนดอาหาร ว่ายน้ำสัปดาห์ละ 3 ครั้ง เจาะน้ำตาลปลายนิ้ววันละ 4 ครั้ง",
            CurrentMedications = "อินซูลินกลาร์จีน (glargine) และอินซูลินแอสพาร์ท (aspart) ตามแพทย์สั่ง",
            PhysicalExamAndLabs = "ส่วนสูง: 150 cm  |  น้ำหนัก: 43 kg  |  BMI: 19.1 (เด็ก - ประเมินตามอายุและเพศ)\nความดันโลหิต: 128/84 mmHg (ใช้เกณฑ์ของเด็ก)  |  FBS: 115 mg/dL  |  HbA1c: 5.9%",
            CorrectColor = PingPongJarTrigger.JarColor.DarkGreen
        },
        new PatientRecord
        {
            Code = "P03",
            FullName = "นายธนวินท์ กาลิสร",
            Gender = "ชาย",
            AgeText = "22 ปี",
            ChiefComplaint = "มาตรวจติดตามหลังเป็นโรคหลอดเลือดสมอง ระดับน้ำตาลและความดันโลหิตควบคุมไม่ได้",
            PresentIllness = "เป็นเบาหวานชนิดที่ 2 ตั้งแต่อายุ 17 ปี และความดันโลหิตสูงตั้งแต่อายุ 19 ปี ขาดนัดและรับประทานยาไม่สม่ำเสมอ เป็นโรคหลอดเลือดสมองตีบบริเวณหลอดเลือด MCA ด้านซ้ายเมื่อ 1 ปีก่อน ปัจจุบันแขนขาขวาอ่อนแรงเล็กน้อย (MRC 4) และพูดลำบากเล็กน้อย (expressive aphasia)",
            MedicalHistory = "เบาหวานชนิดที่ 2 ความดันโลหิตสูง โรคหลอดเลือดสมองตีบ โรคไตเรื้อรังระยะที่ 3 ไขมันในเลือดผิดปกติ และโรคอ้วนระดับ 2",
            FamilyHistory = "บิดาเสียชีวิตจากกล้ามเนื้อหัวใจตายเมื่ออายุ 50 ปี มารดาเป็นเบาหวานและความดันโลหิตสูง",
            BehaviorAndSocial = "สูบบุหรี่วันละประมาณ 1 ซองตั้งแต่อายุ 15 ปี ดื่มแอลกอฮอล์เป็นครั้งคราว อาชีพพนักงานโรงงาน ไม่ออกกำลังกาย",
            CurrentMedications = "Metformin, insulin glargine, enalapril, amlodipine, atorvastatin และ aspirin ตามแพทย์สั่ง",
            PhysicalExamAndLabs = "ส่วนสูง: 170 cm  |  น้ำหนัก: 88 kg  |  BMI: 30.4\nความดันโลหิต: 190/115 mmHg  |  FBS: 210 mg/dL  |  HbA1c: 8.1%",
            CorrectColor = PingPongJarTrigger.JarColor.Black
        },
        new PatientRecord
        {
            Code = "P04",
            FullName = "นางสาวพิมพ์รดา วรานนท์",
            Gender = "หญิง",
            AgeText = "23 ปี",
            ChiefComplaint = "ตรวจพบน้ำตาลในเลือดสูงจากการตรวจสุขภาพประจำปี",
            PresentIllness = "ไม่มีอาการ และยังไม่ได้เริ่มรับประทานยาใด ๆ มาตรวจติดตามหลังตรวจสุขภาพประจำปี",
            MedicalHistory = "ไม่มีโรคประจำตัว และไม่เคยนอนโรงพยาบาล",
            FamilyHistory = "มารดาและน้าสาวเป็นเบาหวานชนิดที่ 2",
            BehaviorAndSocial = "พนักงานออฟฟิศ นั่งทำงานเป็นส่วนใหญ่ ออกกำลังกายไม่สม่ำเสมอ รับประทานอาหารนอกบ้านบ่อย ดื่มแอลกอฮอล์ตามโอกาสเดือนละ 1-2 ครั้ง ไม่สูบบุหรี่",
            CurrentMedications = "ไม่มี",
            PhysicalExamAndLabs = "ส่วนสูง: 160 cm  |  น้ำหนัก: 56 kg  |  BMI: 21.9\nความดันโลหิต: 130/85 mmHg  |  FBS: 120 mg/dL  |  HbA1c: 6.3%",
            CorrectColor = PingPongJarTrigger.JarColor.LightGreen
        },
        new PatientRecord
        {
            Code = "P05",
            FullName = "นายอคิราเมศ นฤภัทร",
            Gender = "ชาย",
            AgeText = "31 ปี",
            ChiefComplaint = "มาตรวจตามนัด เบาหวานและความดันโลหิตสูงควบคุมไม่ได้",
            PresentIllness = "เป็นเบาหวานชนิดที่ 2 มา 3 ปี และความดันโลหิตสูงมา 2 ปี รับประทานยาไม่สม่ำเสมอ หยุดยาเมื่อรู้สึกสบายดี รับประทานอาหารที่มีแป้งและน้ำตาลสูง ดื่มเบียร์วันละ 2-3 กระป๋อง สัปดาห์ละ 3-4 วัน",
            MedicalHistory = "เบาหวานและความดันโลหิตสูงที่ควบคุมได้ไม่ดี ไขมันในเลือดผิดปกติ โรคอ้วนระดับ 2 และสงสัยภาวะหยุดหายใจขณะหลับจากการอุดกั้น (ยังไม่ยืนยัน)",
            FamilyHistory = "บิดาเป็นเบาหวาน ความดันโลหิตสูง และโรคไตเรื้อรัง ก่อนเสียชีวิตจากไตวายระยะสุดท้ายเมื่ออายุ 60 ปี",
            BehaviorAndSocial = "อาชีพขับรถบรรทุก นั่งเกือบทั้งวัน รับประทานอาหารริมทาง ไม่ออกกำลังกาย สูบบุหรี่วันละประมาณครึ่งซอง",
            CurrentMedications = "Metformin, glibenclamide, enalapril, hydrochlorothiazide และ simvastatin ตามแพทย์สั่ง",
            PhysicalExamAndLabs = "ส่วนสูง: 172 cm  |  น้ำหนัก: 89 kg  |  BMI: 30.1\nความดันโลหิต: 185/105 mmHg  |  FBS: 190 mg/dL  |  HbA1c: 7.8%",
            CorrectColor = PingPongJarTrigger.JarColor.Red
        },
        new PatientRecord
        {
            Code = "P06",
            FullName = "นางสาวรินทิรา จันทรเวณ",
            Gender = "หญิง",
            AgeText = "29 ปี",
            ChiefComplaint = "มาตรวจติดตามโรคเบาหวาน ระดับน้ำตาลยังสูงกว่าเป้าหมาย",
            PresentIllness = "เป็นเบาหวานชนิดที่ 2 มา 2 ปี และความดันโลหิตสูงมา 1 ปี รับประทานยาเกือบทุกวันแต่ลืมบ้างบางครั้ง รับประทานข้าวปริมาณมาก และออกกำลังกายน้อยเพราะทำงานเป็นกะ",
            MedicalHistory = "เบาหวานชนิดที่ 2 ความดันโลหิตสูง และโรคอ้วนระดับ 1",
            FamilyHistory = "มารดาเป็นเบาหวานและความดันโลหิตสูง พี่สาวเป็นเบาหวานเมื่ออายุ 35 ปี",
            BehaviorAndSocial = "พนักงานโรงงานทำงานเป็นกะ (สลับกะเช้าและกะดึก) อาหารหลักคือข้าวราดแกง ไม่สูบบุหรี่ ไม่ดื่มแอลกอฮอล์",
            CurrentMedications = "Metformin, glipizide และ enalapril ตามแพทย์สั่ง",
            PhysicalExamAndLabs = "ส่วนสูง: 165 cm  |  น้ำหนัก: 77 kg  |  BMI: 28.3\nความดันโลหิต: 170/102 mmHg  |  FBS: 170 mg/dL  |  HbA1c: 7.6%",
            CorrectColor = PingPongJarTrigger.JarColor.Orange
        },
        new PatientRecord
        {
            Code = "P07",
            FullName = "นางศศิธารา วรายุ",
            Gender = "หญิง",
            AgeText = "41 ปี",
            ChiefComplaint = "มาตรวจติดตามโรคเบาหวานและความดันโลหิตสูงหลังเริ่มการรักษา",
            PresentIllness = "เป็นเบาหวานชนิดที่ 2 มา 1 ปี และความดันโลหิตสูงมา 6 เดือน น้ำหนักลดลง 3 กก. ใน 6 เดือนหลังเริ่มยาและปรับอาหาร ควบคุมโรคได้ดีขึ้น",
            MedicalHistory = "เบาหวานชนิดที่ 2 ความดันโลหิตสูง และโรคอ้วนระดับ 1",
            FamilyHistory = "มารดาเป็นเบาหวานและความดันโลหิตสูง พี่ชายเป็นเบาหวาน",
            BehaviorAndSocial = "ทำอาหารรับประทานเองโดยลดหวาน มัน เค็ม เดินวันละ 30 นาที สัปดาห์ละ 4-5 วัน มีแรงจูงใจในการดูแลตนเอง",
            CurrentMedications = "Metformin และ amlodipine ตามแพทย์สั่ง",
            PhysicalExamAndLabs = "ส่วนสูง: 158 cm  |  น้ำหนัก: 66 kg  |  BMI: 26.4\nความดันโลหิต: 150/95 mmHg  |  FBS: 145 mg/dL  |  HbA1c: 6.8%",
            CorrectColor = PingPongJarTrigger.JarColor.Yellow
        },
        new PatientRecord
        {
            Code = "P08",
            FullName = "นายชนาธิป รัตนเวทย์",
            Gender = "ชาย",
            AgeText = "35 ปี",
            ChiefComplaint = "ตรวจพบน้ำตาลในเลือดและความดันโลหิตสูงจากการตรวจสุขภาพของบริษัท",
            PresentIllness = "มาตรวจติดตามหลังตรวจสุขภาพของบริษัท ไม่มีอาการผิดปกติ",
            MedicalHistory = "ไม่มีโรคเรื้อรังที่ทราบ",
            FamilyHistory = "บิดาเสียชีวิตจากกล้ามเนื้อหัวใจตายเมื่ออายุ 55 ปี มารดาเป็นความดันโลหิตสูง พี่สาวเป็นเบาหวานชนิดที่ 2",
            BehaviorAndSocial = "อาชีพนักบัญชี นั่งทำงานวันละ 8-10 ชั่วโมง ดื่มกาแฟใส่น้ำตาลทุกเช้า ไม่ออกกำลังกาย ไม่สูบบุหรี่ ดื่มเบียร์สัปดาห์ละ 1-2 ครั้ง",
            CurrentMedications = "ไม่มี",
            PhysicalExamAndLabs = "ส่วนสูง: 175 cm  |  น้ำหนัก: 73 kg  |  BMI: 23.8\nความดันโลหิต: 135/85 mmHg  |  FBS: 118 mg/dL  |  HbA1c: 6.1%",
            CorrectColor = PingPongJarTrigger.JarColor.LightGreen
        },
        new PatientRecord
        {
            Code = "P09",
            FullName = "นางอรมนัส ศิรวดี",
            Gender = "หญิง",
            AgeText = "45 ปี",
            ChiefComplaint = "เบาหวานและความดันโลหิตสูงควบคุมไม่ได้ ร่วมกับตามัวมากขึ้น",
            PresentIllness = "เป็นเบาหวานชนิดที่ 2 มา 8 ปี และความดันโลหิตสูงมา 10 ปี ขาดนัดและรับประทานยาไม่สม่ำเสมอ ได้รับการวินิจฉัยภาวะเบาหวานขึ้นจอประสาทตาชนิดไม่มีหลอดเลือดงอกใหม่ทั้งสองข้าง และมีโปรตีนอัลบูมินรั่วในปัสสาวะเล็กน้อย (microalbuminuria)",
            MedicalHistory = "เบาหวานและความดันโลหิตสูงที่ควบคุมได้ไม่ดี เบาหวานขึ้นจอประสาทตา โรคไตจากเบาหวานระยะเริ่มต้น โรคอ้วนระดับ 2 และไขมันในเลือดผิดปกติ",
            FamilyHistory = "มารดาเสียชีวิตจากไตวายระยะสุดท้ายจากเบาหวาน",
            BehaviorAndSocial = "อาชีพแม่ค้าอาหารตามสั่ง ชิมอาหารตลอดวัน (มัน หวาน และเค็มจัด) ไม่มีเวลาออกกำลังกาย ไม่สูบบุหรี่ ไม่ดื่มแอลกอฮอล์",
            CurrentMedications = "Metformin, insulin glargine, enalapril, amlodipine และ atorvastatin ตามแพทย์สั่ง",
            PhysicalExamAndLabs = "ส่วนสูง: 160 cm  |  น้ำหนัก: 79 kg  |  BMI: 30.9\nความดันโลหิต: 182/108 mmHg  |  FBS: 200 mg/dL  |  HbA1c: 8.2%",
            CorrectColor = PingPongJarTrigger.JarColor.Black
        },
        new PatientRecord
        {
            Code = "P10",
            FullName = "เด็กหญิงลลินธารา เวชวรินทร์",
            Gender = "หญิง",
            AgeText = "10 ปี",
            ChiefComplaint = "มาตรวจติดตามโรคอ้วนในเด็ก น้ำตาลในเลือดสูง และความดันโลหิตสูงในเด็ก",
            PresentIllness = "โรคอ้วนในเด็ก มีผิวหนังบริเวณคอและข้อพับดำหนา (acanthosis nigricans) และมีอาการกระหายน้ำมากและปัสสาวะบ่อย",
            MedicalHistory = "โรคอ้วนในเด็ก เบาหวานชนิดที่ 2 ระยะเริ่มต้น ความดันโลหิตสูงในเด็ก ผิวหนังดำหนา (acanthosis nigricans) และไขมันในเลือดผิดปกติ",
            FamilyHistory = "บิดาเป็นเบาหวานชนิดที่ 2 ความดันโลหิตสูง และโรคอ้วน มารดาเป็นความดันโลหิตสูงและน้ำหนักเกิน",
            BehaviorAndSocial = "ครอบครัวรับประทานอาหารที่มีไขมัน น้ำตาล และแป้งสูง ดื่มน้ำอัดลมวันละ 1-2 กระป๋อง ไม่ออกกำลังกาย ใช้หน้าจอวันละ 4-5 ชั่วโมง",
            CurrentMedications = "Metformin และ amlodipine ตามแผนการรักษาของกุมารแพทย์",
            PhysicalExamAndLabs = "ส่วนสูง: 145 cm  |  น้ำหนัก: 49 kg  |  BMI: 23.3 (เด็ก - ประเมินตามอายุและเพศ)\nความดันโลหิต: 148/96 mmHg (ใช้เกณฑ์ของเด็ก)  |  FBS: 140 mg/dL  |  HbA1c: 6.5%",
            CorrectColor = PingPongJarTrigger.JarColor.Yellow
        }
    };

    /// <summary>
    /// Selects and stores one random patient from all 30 cases.
    /// </summary>
    public static PatientRecord SelectRandomPatient()
    {
        if (CaseRound.Active)   // a 10-case round is running: always its current case
        {
            CaseRound.SelectCurrent();
            if (CurrentPatient != null && CurrentPatient.Code == CaseRound.CurrentCode) return CurrentPatient;
        }
        int index = Random.Range(0, AllPatients.Length);
        CurrentPatient = AllPatients[index];
        return CurrentPatient;
    }

    /// <summary>
    /// Returns CurrentPatient, or selects one randomly if none has been chosen yet.
    /// </summary>
    /// <summary>Finds a patient by case code (e.g. "HT05"), or null.</summary>
    public static PatientRecord FindByCode(string code)
    {
        foreach (var p in AllPatients) if (p.Code == code) return p;
        return null;
    }

    /// <summary>Makes the given patient the current case.</summary>
    public static void SelectPatient(PatientRecord p)
    {
        if (p != null) CurrentPatient = p;
    }

    /// <summary>Random patient that is not the given case (used by "ผู้ป่วยรายถัดไป").</summary>
    public static PatientRecord SelectRandomPatientExcept(string code)
    {
        if (AllPatients.Length < 2) return SelectRandomPatient();
        PatientRecord p;
        do { p = AllPatients[Random.Range(0, AllPatients.Length)]; } while (p.Code == code);
        CurrentPatient = p;
        return p;
    }

    public static PatientRecord GetOrSelectCurrentPatient()
    {
        if (CaseRound.Active && (CurrentPatient == null || CurrentPatient.Code != CaseRound.CurrentCode))
            CaseRound.SelectCurrent();
        if (CurrentPatient == null)
        {
            SelectRandomPatient();
        }
        return CurrentPatient;
    }
}
