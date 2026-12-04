# Fix5 play test (end)

- station end buttons: 5 (Station3_Blood_Panel, Station4_Analyzer_Panel, Station2_BP_Panel, Station5_EMR_Panel, Station1_Panel)
- wall board: (1.46, -1.75, 8.60), follows gaze: False
- Ask → confirm page True; text: <b>สิ้นสุดการตรวจร่างกาย?</b> / <color=#E05A38>ยังไม่ได้ตรวจ:</color> น้ำหนัก/ส่วนสูง, ความดันโลหิต / <size=85%>ระบบจะนำไปวิเคราะห์เฉพาะข้อมูลที่บันทึกไว้จริง รายการที่ยังไม่ได้ตรวจจะแสดงว่า "ไม่ได้ตรวจ"</size>
- immediate confirm ignored: EndedEarly=False
- cancel → page False, EndedEarly=False
- confirm → EndedEarly=True Finished=True analysis open=False
