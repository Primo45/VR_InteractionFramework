# Fix5 play test (crates)

- crates in scene: 2 (Bad AF_CrateColliders_NotDo, Good AF_CrateColliders)
- placed 11, caught 11
- ควรทำ: meditation_cushion, soda, water, yoga_mat, postit_sleep, brown_rice
- ไม่ควรทำ: cigarette, fried_chicken, broccoli, beer_can, postit_late_eating
- broccoli moved from ไม่ควรทำ to ควรทำ: True (now in Good)
- flow crate Good / crateBad Bad
- stored ควรทำ [meditation_cushion,soda,water,yoga_mat,postit_sleep,brown_rice,broccoli] ไม่ควรทำ [cigarette,fried_chicken,beer_can,postit_late_eating]
- score 91% (correct 10, wrong 1, precision 91%, groups 5/5 missing [])
  ควรทำ ✓ เบาะนั่งสมาธิ, น้ำเปล่า, เสื่อโยคะ, นอนหลับให้เพียงพอ, ข้าวกล้อง, บรอกโคลี | ✗ น้ำอัดลม
  ไม่ควรทำ ✓ บุหรี่, ไก่ทอด, เบียร์กระป๋อง, กินดึก | ✗ 
- active scene now: Scene_06_Result
- result tablet extra text:
```
<b>เพิ่มเติมสำหรับผู้ป่วยรายนี้</b>
• ลดหรืองดเครื่องดื่มแอลกอฮอล์

<b>ผลการจัดสิ่งของ 3อ. 3ส.</b>  <color=#28A862><b>91%</b></color>  (จัดถูก 10 / จัดผิด 1)
<color=#28A862><b>จัดลงลังควรทำถูก:</b></color> เบาะนั่งสมาธิ, น้ำเปล่า, เสื่อโยคะ, นอนหลับให้เพียงพอ, ข้าวกล้อง, บรอกโคลี
<color=#28A862><b>จัดลงลังไม่ควรทำถูก:</b></color> บุหรี่, ไก่ทอด, เบียร์กระป๋อง, กินดึก
<color=#E05A38><b>ใส่ลังควรทำ แต่ควรหลีกเลี่ยง:</b></color> น้ำอัดลม
```
