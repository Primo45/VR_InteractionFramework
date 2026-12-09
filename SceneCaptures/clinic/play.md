# Clinic play test

- case DL03: needs BP False, blood True; station radius 1.3 m

## panels
- at the BP spot: shown bp, panel 1.42 m from the eyes
- at the weight/height spot: shown anthro
- at the blood spot (beside the bed): shown blood
- blood panel centre (0.50, -1.52, 3.64)
- 1.1 m away from the blood spot: shown bp, panel centre (0.50, -1.52, 3.64) (slides ≤ 0.2 m)
- walked to the middle of the room by the desk: shown bp (the blood panel should be hidden)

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
  label at (1.014, -1.739, 4.849) (hand (1.060, -1.829, 4.851), eyes (0.611, -1.569, 4.835)), scale 0.00055, canvas True
    renderer Tourniquet on True centre (1.060, -1.889, 4.851) size (0.025, 0.002, 0.260) dist-to-hand 0.06
    renderer fully_gloved on True centre (1.079, -1.829, 4.849) size (0.241, 0.213, 0.152) dist-to-hand 0.02
    renderer Golves_low on False centre (1.055, -1.825, 4.841) size (0.190, 0.194, 0.137) dist-to-hand 0.01
    renderer Rhand on False centre (1.067, -1.821, 4.853) size (0.294, 0.301, 0.234) dist-to-hand 0.01
    renderer hands:Rhand on False centre (1.065, -1.823, 4.852) size (0.298, 0.306, 0.239) dist-to-hand 0.01
    renderer hands:Rhand on False centre (1.065, -1.823, 4.852) size (0.298, 0.306, 0.239) dist-to-hand 0.01
    renderer hands:Rhand on False centre (1.065, -1.823, 4.852) size (0.298, 0.306, 0.239) dist-to-hand 0.01
    renderer Robot2 on False centre (0.771, -1.937, 4.845) size (0.000, 0.000, 0.000) dist-to-hand 0.31
    renderer Sphere on False centre (0.987, -1.820, 4.828) size (0.027, 0.025, 0.024) dist-to-hand 0.08
    renderer Cube on False centre (0.987, -1.820, 4.828) size (0.142, 0.057, 0.042) dist-to-hand 0.08
    renderer Robot2 on False centre (0.506, -1.918, 4.993) size (0.000, 0.000, 0.000) dist-to-hand 0.58
    renderer Sphere on False centre (0.709, -1.950, 4.875) size (0.031, 0.032, 0.030) dist-to-hand 0.37
    renderer hands:Rhand on False centre (1.065, -1.823, 4.852) size (0.298, 0.306, 0.239) dist-to-hand 0.01
    renderer Robot2 on False centre (0.771, -1.937, 4.845) size (0.000, 0.000, 0.000) dist-to-hand 0.31
    renderer Sphere on False centre (0.987, -1.820, 4.828) size (0.027, 0.025, 0.024) dist-to-hand 0.08
    renderer Cube on False centre (0.987, -1.820, 4.828) size (0.142, 0.057, 0.042) dist-to-hand 0.08
    renderer Robot2 on False centre (0.506, -1.918, 4.993) size (0.000, 0.000, 0.000) dist-to-hand 0.58
    renderer Sphere on False centre (0.709, -1.950, 4.875) size (0.031, 0.032, 0.030) dist-to-hand 0.37
    renderer hands:Rhand on False centre (1.065, -1.823, 4.852) size (0.298, 0.306, 0.239) dist-to-hand 0.01
    renderer hands:Rhand on False centre (1.065, -1.823, 4.852) size (0.298, 0.306, 0.239) dist-to-hand 0.01
    renderer r_controller_ply on False centre (1.087, -1.798, 4.868) size (0.113, 0.135, 0.094) dist-to-hand 0.04
    renderer r_rainier_mesh on False centre (1.084, -1.802, 4.886) size (0.118, 0.137, 0.096) dist-to-hand 0.05
    renderer RightPhysicalHand on False centre (0.000, 0.000, 0.500) size (0.010, 0.010, 1.010) dist-to-hand 4.84
    renderer hands:Rhand on False centre (1.065, -1.823, 4.852) size (0.298, 0.306, 0.239) dist-to-hand 0.01
    renderer Capsule on False centre (2.642, -2.033, 5.261) size (2.899, 0.424, 0.802) dist-to-hand 1.65
    renderer hands:Rhand on False centre (1.065, -1.823, 4.852) size (0.298, 0.306, 0.239) dist-to-hand 0.01
- strap brought to the upper arm: tourniquet step True, band on the arm True
- cotton held True; panel: <color=#2B6CB0><b>กำลังถือ: สำลี</b></color>
นำสำลีไป<b>จุ่มแอลกอฮอล์ในถาดสแตนเลส</b> แล้วเช็ดวนที่จุดเจาะ
- cotton dipped in the stainless tray: Wet; panel: <color=#2E9E5B><b>OK</b></color> จุ่มสำลีในถาดแอลกอฮอล์ 70% แล้ว — เช็ดวนเป็นวงกลมที่วงเป้าหมายบนแขน จากจุดเจาะออกด้านนอก
- needle held True; panel: <color=#2B6CB0><b>กำลังถือ: เข็มเจาะเลือด</b></color>
เล็งเลเซอร์จากเข็มไปที่<b>วงเป้าหมายบนแขน</b> แล้วปล่อยเข็ม (หรือแตะเข็มที่จุดเจาะ)
- needle in front of the eyes, 0.142 m from the hand; label "กำลังถือ: เข็มเจาะเลือด"
    renderer Syringe_Barrel on True centre (0.915, -1.798, 4.849) size (0.090, 0.017, 0.017)
    renderer Syringe_Flange on True centre (0.871, -1.798, 4.849) size (0.002, 0.022, 0.034)
    renderer Syringe_HubRib0 on True centre (0.964, -1.798, 4.853) size (0.009, 0.001, 0.001)
    renderer Syringe_HubRib1 on True centre (0.964, -1.794, 4.849) size (0.009, 0.001, 0.001)
    renderer Syringe_HubRib2 on True centre (0.964, -1.798, 4.846) size (0.009, 0.001, 0.001)
    renderer Syringe_HubRib3 on True centre (0.964, -1.801, 4.849) size (0.009, 0.001, 0.001)
    renderer Syringe_Label_2 on True centre (0.932, -1.806, 4.851) size (0.003, 0.000, 0.002)
    renderer Syringe_Label_4 on True centre (0.920, -1.806, 4.851) size (0.003, 0.000, 0.002)
    renderer Syringe_Label_6 on True centre (0.907, -1.806, 4.851) size (0.003, 0.000, 0.002)
    renderer Syringe_Label_8 on True centre (0.895, -1.806, 4.851) size (0.003, 0.000, 0.002)
    renderer Syringe_Label_10 on True centre (0.883, -1.806, 4.854) size (0.003, 0.000, 0.007)
    renderer Syringe_Needle on True centre (0.991, -1.798, 4.849) size (0.035, 0.001, 0.001)
    renderer Syringe_NeedleHub on True centre (0.965, -1.798, 4.849) size (0.016, 0.009, 0.009)
    renderer Syringe_NeedleTip on True centre (1.010, -1.798, 4.849) size (0.003, 0.001, 0.001)
    renderer Syringe_PlungerRodA on True centre (0.897, -1.798, 4.849) size (0.078, 0.001, 0.012)
    renderer Syringe_PlungerRodB on True centre (0.897, -1.798, 4.849) size (0.078, 0.012, 0.001)
    renderer Syringe_PlungerSeat on True centre (0.936, -1.798, 4.849) size (0.001, 0.013, 0.013)
    renderer Syringe_PlungerThumb on True centre (0.858, -1.798, 4.849) size (0.002, 0.016, 0.016)
    renderer Syringe_Scale on True centre (0.913, -1.806, 4.847) size (0.062, 0.000, 0.004)
    renderer Syringe_Stopper on True centre (0.941, -1.798, 4.849) size (0.009, 0.016, 0.016)
    renderer Blood on False centre (0.945, -1.798, 4.849) size (0.001, 0.015, 0.015)
    renderer fully_gloved on True centre (1.030, -1.778, 4.847) size (0.241, 0.213, 0.152)
    renderer Golves_low on False centre (1.006, -1.774, 4.840) size (0.190, 0.194, 0.137)
    renderer Rhand on False centre (1.018, -1.769, 4.851) size (0.294, 0.301, 0.234)
    renderer hands:Rhand on False centre (1.017, -1.772, 4.850) size (0.298, 0.306, 0.239)
    renderer hands:Rhand on False centre (1.017, -1.772, 4.850) size (0.298, 0.306, 0.239)
    renderer hands:Rhand on False centre (1.017, -1.772, 4.850) size (0.298, 0.306, 0.239)
    renderer Robot2 on False centre (0.723, -1.886, 4.843) size (0.000, 0.000, 0.000)
    renderer Sphere on False centre (0.938, -1.769, 4.826) size (0.027, 0.025, 0.024)
    renderer Cube on False centre (0.938, -1.769, 4.826) size (0.142, 0.057, 0.042)
    renderer Robot2 on False centre (0.457, -1.867, 4.991) size (0.000, 0.000, 0.000)
    renderer Sphere on False centre (0.660, -1.899, 4.873) size (0.031, 0.032, 0.030)
    renderer hands:Rhand on False centre (1.017, -1.772, 4.850) size (0.298, 0.306, 0.239)
    renderer Robot2 on False centre (0.723, -1.886, 4.843) size (0.000, 0.000, 0.000)
    renderer Sphere on False centre (0.938, -1.769, 4.826) size (0.027, 0.025, 0.024)
    renderer Cube on False centre (0.938, -1.769, 4.826) size (0.142, 0.057, 0.042)
    renderer Robot2 on False centre (0.457, -1.867, 4.991) size (0.000, 0.000, 0.000)
    renderer Sphere on False centre (0.660, -1.899, 4.873) size (0.031, 0.032, 0.030)
    renderer hands:Rhand on False centre (1.017, -1.772, 4.850) size (0.298, 0.306, 0.239)
    renderer hands:Rhand on False centre (1.017, -1.772, 4.850) size (0.298, 0.306, 0.239)
    renderer r_controller_ply on False centre (1.038, -1.746, 4.867) size (0.113, 0.135, 0.094)
    renderer r_rainier_mesh on False centre (1.035, -1.751, 4.884) size (0.118, 0.137, 0.096)
    renderer RightPhysicalHand on False centre (0.000, 0.000, 0.500) size (0.010, 0.010, 1.010)
    renderer hands:Rhand on False centre (1.017, -1.772, 4.850) size (0.298, 0.306, 0.239)
    renderer Capsule on False centre (2.593, -1.982, 5.260) size (2.899, 0.424, 0.802)
    renderer hands:Rhand on False centre (1.017, -1.772, 4.850) size (0.298, 0.306, 0.239)
