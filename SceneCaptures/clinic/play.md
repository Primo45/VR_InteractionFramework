# Clinic play test

- case DL03: needs BP False, blood True; station radius 1.3 m

## panels
- at the BP spot: shown none, panel 1.62 m from the eyes
- at the weight/height spot: shown anthro
- at the blood spot (beside the bed): shown blood
- blood panel centre (1.98, -1.55, 6.62)
- 1.1 m away from the blood spot: shown blood, panel centre (1.95, -1.55, 6.64) (slides ≤ 0.2 m)
- walked to the middle of the room by the desk: shown none (the blood panel should be hidden)

## scale
- console key 23×7 cm, normal (0.00, 1.00, 0.00) (up = laser from above hits it)
- after the laser click on the console: scale zeroed True, LCD "<b>0.0</b> kg  <size=60%>พร้อมชั่ง</size>"
- patient walking to the scale: moving True; pressing 'วัดส่วนสูง' now
  status: <color=#2B6CB0>รับคำสั่งแล้ว</color> — รอผู้ป่วยหยุดนิ่งสักครู่ ระบบจะทำต่อให้ทันที
- weight measured True; the queued height press ran: patient at the column = False
  status: อ่านน้ำหนักแล้ว — เชิญผู้ป่วยยืนชิดเสาวัดส่วนสูง

## stadiometer
- plate y -1.195, slider block y -1.195, active True, head top -1.359
- grabbed at the slider block: held True
- hand 25 cm down: plate y -1.359, slider block y -1.359
- hand pushed below the head: plate stops at -1.359 (head -1.359); height measured True; LCD 71.0 kg   |   <b>172.0</b> cm  <size=55%>แตะศีรษะ</size>
- saved: True; status: <color=#28A862>บันทึกแล้ว</color> น้ำหนัก 71.0 kg · ส่วนสูง 172 cm — ผู้ป่วยกลับไปนั่ง
<b><color=#2B6CB0>ตรวจสอบค่า BMI ได้ที่หน้าจอแท็บเล็ต</color></b> บนโต๊ะแพทย์; BMI line: <b><color=#2B6CB0>ตรวจสอบค่า BMI ได้ที่หน้าจอแท็บเล็ต</color></b> บนโต๊ะแพทย์ (มีลูกศรชี้)

## blood draw by hand
- at the bed True, gloves True
- tourniquet held True; panel: <color=#2B6CB0><b>กำลังถือ: สายรัดแขน</b></color>
นำไปแตะที่<b>ต้นแขนขวา</b>ของผู้ป่วย เหนือข้อพับประมาณ 8 ซม. เพื่อรัด
- hand lifted in front of the eyes: tourniquet 0.060 m from the hand (was 0.060) → it moves with the hand; label shown True "กำลังถือ: สายรัดแขน"
  label at (1.412, -1.739, 5.112) (hand (1.453, -1.829, 5.090), eyes (1.055, -1.569, 5.300)), scale 0.00055, canvas True
    renderer Tourniquet on True centre (1.453, -1.889, 5.090) size (0.025, 0.002, 0.260) dist-to-hand 0.06
    renderer fully_gloved on True centre (1.469, -1.829, 5.079) size (0.275, 0.213, 0.220) dist-to-hand 0.02
    renderer Golves_low on False centre (1.444, -1.825, 5.085) size (0.224, 0.194, 0.184) dist-to-hand 0.01
    renderer Rhand on False centre (1.460, -1.821, 5.088) size (0.303, 0.301, 0.233) dist-to-hand 0.01
    renderer hands:Rhand on False centre (1.458, -1.823, 5.088) size (0.306, 0.306, 0.238) dist-to-hand 0.01
    renderer hands:Rhand on False centre (1.458, -1.823, 5.088) size (0.306, 0.306, 0.238) dist-to-hand 0.01
    renderer hands:Rhand on False centre (1.458, -1.823, 5.088) size (0.306, 0.306, 0.238) dist-to-hand 0.01
    renderer Robot2 on False centre (1.199, -1.937, 5.228) size (0.000, 0.000, 0.000) dist-to-hand 0.31
    renderer Sphere on False centre (1.378, -1.820, 5.107) size (0.031, 0.025, 0.031) dist-to-hand 0.08
    renderer Cube on False centre (1.378, -1.820, 5.107) size (0.122, 0.057, 0.103) dist-to-hand 0.08
    renderer Robot2 on False centre (1.042, -1.918, 5.489) size (0.000, 0.000, 0.000) dist-to-hand 0.58
    renderer Sphere on False centre (1.160, -1.950, 5.286) size (0.034, 0.032, 0.029) dist-to-hand 0.37
    renderer hands:Rhand on False centre (1.458, -1.823, 5.088) size (0.306, 0.306, 0.238) dist-to-hand 0.01
    renderer Robot2 on False centre (1.199, -1.937, 5.228) size (0.000, 0.000, 0.000) dist-to-hand 0.31
    renderer Sphere on False centre (1.378, -1.820, 5.107) size (0.031, 0.025, 0.031) dist-to-hand 0.08
    renderer Cube on False centre (1.378, -1.820, 5.107) size (0.122, 0.057, 0.103) dist-to-hand 0.08
    renderer Robot2 on False centre (1.042, -1.918, 5.489) size (0.000, 0.000, 0.000) dist-to-hand 0.58
    renderer Sphere on False centre (1.160, -1.950, 5.286) size (0.034, 0.032, 0.029) dist-to-hand 0.37
    renderer hands:Rhand on False centre (1.458, -1.823, 5.088) size (0.306, 0.306, 0.238) dist-to-hand 0.01
    renderer hands:Rhand on False centre (1.458, -1.823, 5.088) size (0.306, 0.306, 0.238) dist-to-hand 0.01
    renderer r_controller_ply on False centre (1.485, -1.798, 5.092) size (0.140, 0.135, 0.132) dist-to-hand 0.04
    renderer r_rainier_mesh on False centre (1.491, -1.802, 5.109) size (0.144, 0.137, 0.135) dist-to-hand 0.05
    renderer RightPhysicalHand on False centre (0.000, 0.000, 0.500) size (0.010, 0.010, 1.010) dist-to-hand 5.15
    renderer hands:Rhand on False centre (1.458, -1.823, 5.088) size (0.306, 0.306, 0.238) dist-to-hand 0.01
    renderer Capsule on False centre (3.030, -2.033, 4.661) size (2.893, 0.424, 0.827) dist-to-hand 1.65
    renderer hands:Rhand on False centre (1.458, -1.823, 5.088) size (0.306, 0.306, 0.238) dist-to-hand 0.01
- strap brought to the upper arm: tourniquet step True, band on the arm True
- cotton held True; panel: <color=#2B6CB0><b>กำลังถือ: สำลี</b></color>
นำสำลีไป<b>จุ่มแอลกอฮอล์ในถาดสแตนเลส</b> แล้วเช็ดวนที่จุดเจาะ
- cotton dipped in the stainless tray: Wet; panel: <color=#2E9E5B><b>OK</b></color> จุ่มสำลีในถาดแอลกอฮอล์ 70% แล้ว — เช็ดวนเป็นวงกลมที่วงเป้าหมายบนแขน จากจุดเจาะออกด้านนอก
- needle held True; panel: <color=#2B6CB0><b>กำลังถือ: เข็มเจาะเลือด</b></color>
เล็งเลเซอร์จากเข็มไปที่<b>วงเป้าหมายบนแขน</b> แล้วปล่อยเข็ม (หรือแตะเข็มที่จุดเจาะ)
- needle in front of the eyes, 0.026 m from the hand; label "กำลังถือ: เข็มเจาะเลือด"
    renderer Butterfly_Body on True centre (1.492, -1.809, 5.147) size (0.030, 0.008, 0.008)
    renderer Butterfly_Cap on True centre (1.522, -1.809, 5.147) size (0.034, 0.004, 0.004)
    renderer Butterfly_Luer on True centre (1.292, -1.809, 5.157) size (0.020, 0.010, 0.010)
    renderer Butterfly_Needle on True centre (1.522, -1.809, 5.147) size (0.030, 0.001, 0.001)
    renderer Butterfly_Tubing on True centre (1.389, -1.810, 5.152) size (0.177, 0.005, 0.053)
    renderer Butterfly_Wing_L on True centre (1.492, -1.811, 5.137) size (0.023, 0.002, 0.024)
    renderer Butterfly_Wing_R on True centre (1.492, -1.811, 5.157) size (0.023, 0.002, 0.024)
    renderer Holder_Barrel on True centre (1.452, -1.803, 5.067) size (0.065, 0.024, 0.024)
    renderer Holder_Flange on True centre (1.417, -1.803, 5.067) size (0.004, 0.036, 0.036)
    renderer Holder_Hub on True centre (1.489, -1.803, 5.067) size (0.012, 0.010, 0.010)
    renderer fully_gloved on True centre (1.426, -1.778, 5.102) size (0.275, 0.213, 0.220)
    renderer Golves_low on False centre (1.401, -1.774, 5.108) size (0.224, 0.194, 0.184)
    renderer Rhand on False centre (1.417, -1.770, 5.112) size (0.303, 0.301, 0.233)
    renderer hands:Rhand on False centre (1.415, -1.772, 5.111) size (0.306, 0.306, 0.238)
    renderer hands:Rhand on False centre (1.415, -1.772, 5.111) size (0.306, 0.306, 0.238)
    renderer hands:Rhand on False centre (1.415, -1.772, 5.111) size (0.306, 0.306, 0.238)
    renderer Robot2 on False centre (1.156, -1.886, 5.251) size (0.000, 0.000, 0.000)
    renderer Sphere on False centre (1.335, -1.769, 5.130) size (0.031, 0.025, 0.031)
    renderer Cube on False centre (1.335, -1.769, 5.130) size (0.122, 0.057, 0.103)
    renderer Robot2 on False centre (0.999, -1.867, 5.512) size (0.000, 0.000, 0.000)
    renderer Sphere on False centre (1.117, -1.899, 5.309) size (0.034, 0.032, 0.029)
    renderer hands:Rhand on False centre (1.415, -1.772, 5.111) size (0.306, 0.306, 0.238)
    renderer Robot2 on False centre (1.156, -1.886, 5.251) size (0.000, 0.000, 0.000)
    renderer Sphere on False centre (1.335, -1.769, 5.130) size (0.031, 0.025, 0.031)
    renderer Cube on False centre (1.335, -1.769, 5.130) size (0.122, 0.057, 0.103)
    renderer Robot2 on False centre (0.999, -1.867, 5.512) size (0.000, 0.000, 0.000)
    renderer Sphere on False centre (1.117, -1.899, 5.309) size (0.034, 0.032, 0.029)
    renderer hands:Rhand on False centre (1.415, -1.772, 5.111) size (0.306, 0.306, 0.238)
    renderer hands:Rhand on False centre (1.415, -1.772, 5.111) size (0.306, 0.306, 0.238)
    renderer r_controller_ply on False centre (1.442, -1.747, 5.115) size (0.140, 0.135, 0.132)
    renderer r_rainier_mesh on False centre (1.448, -1.751, 5.132) size (0.144, 0.137, 0.135)
    renderer RightPhysicalHand on False centre (0.000, 0.000, 0.500) size (0.010, 0.010, 1.010)
    renderer hands:Rhand on False centre (1.415, -1.772, 5.111) size (0.306, 0.306, 0.238)
    renderer Capsule on False centre (2.987, -1.982, 4.685) size (2.893, 0.424, 0.827)
    renderer hands:Rhand on False centre (1.415, -1.772, 5.111) size (0.306, 0.306, 0.238)
