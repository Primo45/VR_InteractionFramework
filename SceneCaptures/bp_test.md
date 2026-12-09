# BP station test

- case at start DL06, needs BP False
- test case HT01, needs BP True, correct cuff M
- after the patient sat down: LCD "--- / ---" | status "ซักประวัติให้ครบ 6 หัวข้อก่อน แล้วจึงเริ่มตรวจร่างกาย" | readings 0, cuff on False (), rested False, positioned False, on chair True, moving False
- BP canvas open True
- after pressing 'วัดความดัน' first, before anything else: LCD "--- / ---" | status "พันผ้าพันแขนที่ต้นแขนผู้ป่วยก่อน" | readings 0, cuff on False (), rested False, positioned False, on chair True, moving False
- after 'นั่งพัก': LCD "--- / ---" | status "ผู้ป่วยนั่งพัก ไม่พูดคุย งดกาแฟ/บุหรี่ก่อนวัด… <b>4:29</b> นาที" | readings 0, cuff on False (), rested False, positioned False, on chair True, moving False
- after the rest time: LCD "--- / ---" | status "พักครบ 5 นาทีแล้ว" | readings 0, cuff on False (), rested True, positioned False, on chair True, moving False
- after 'จัดท่า': LCD "--- / ---" | status "จัดท่าแล้ว: นั่งพิงพนัก เท้าวางราบ ไม่ไขว่ห้าง แขนวางระดับหัวใจ" | readings 0, cuff on False (), rested True, positioned True, on chair True, moving False
- after wrapping cuff M on the arm: LCD "--- / ---" | status "พันผ้าขนาด M ที่ต้นแขนซ้ายเหนือข้อพับ ~2-3 ซม. แล้ว — กดปุ่ม START ที่เครื่องวัด" | readings 0, cuff on True (M), rested True, positioned True, on chair True, moving False
- after 'วัดความดัน' (1) +0.5 s: LCD "<size=55%>กำลังบีบลม</size> / 29 mmHg" | status "กำลังวัดครั้งที่ 1… ให้ผู้ป่วยอยู่นิ่ง ไม่พูด" | readings 0, cuff on True (M), rested True, positioned True, on chair True, moving False
- after 'วัดความดัน' (1) +7 s: LCD "<size=55%>SYS</size> <b>114</b>   <size=55%>DIA</size> <b>73</b>  <size=50%>mmHg</size> / <size=50%>ครั้งที่ 1</size>" | status "ได้ค่าครั้งที่ 1 แล้ว — เว้น 1-2 นาทีแล้ววัดซ้ำครั้งที่ 2" | readings 1, cuff on True (M), rested True, positioned True, on chair True, moving False
- after 'วัดความดัน' (2) +7 s: LCD "<size=55%>SYS</size> <b>110</b>   <size=55%>DIA</size> <b>71</b>  <size=50%>mmHg</size> / <size=50%>ครั้งที่ 2</size>" | status "ได้ 2 ครั้งแล้ว ค่าเฉลี่ย 112/72 mmHg — กดบันทึก" | readings 2, cuff on True (M), rested True, positioned True, on chair True, moving False
- after 'บันทึกค่าเฉลี่ย': LCD "<size=55%>เฉลี่ย</size> <b>112/72</b> <size=50%>mmHg</size>" | status "<color=#28A862>บันทึกความดันแล้ว</color> ค่าเฉลี่ย 112/72 mmHg / <b>ถอดผ้าพันแขนออกจากแขนผู้ป่วย แล้วนำไปวางคืนที่เดิมข้างเครื่องวัด</b>" | readings 2, cuff on True (M), rested True, positioned True, on chair True, moving False
- BP saved True; errors: none
