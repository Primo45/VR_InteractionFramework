# Answer flow play test

- UITriggers (fingertips): 2, poke buttons: 7, glow comps: 222
- door open at start: False
- empty jar → dialog open=True title='ยังไม่มีคำตอบ'
- after lock: Locked=True guide=False ballsStillGrabbable=0 jarEnabled=False pickAgainVisible=False
- door open after lock: True
- dropped 11 items into the crate; items total 117
  - scale: local x -0.23..-0.10 y 0.00..0.04 z -0.17..-0.01 scale 0.45
  - soda: local x -0.02..0.02 y 0.00..0.18 z -0.12..-0.06 scale 0.63
  - broccoli: local x 0.12..0.21 y 0.00..0.17 z -0.14..-0.04 scale 1.00
  - steamed_fish: local x -0.21..-0.13 y 0.00..0.05 z 0.01..0.17 scale 0.52
  - postit_bike: local x -0.06..0.06 y 0.00..0.01 z 0.01..0.17 scale 0.54
  - brown_rice: local x 0.10..0.23 y 0.00..0.12 z 0.02..0.17 scale 1.00
  - postit_late_eating: local x -0.22..-0.11 y 0.20..0.21 z -0.17..-0.01 scale 0.54
  - water: local x -0.02..0.02 y 0.20..0.38 z -0.12..-0.06 scale 0.65
  - dumbbell: local x 0.10..0.24 y 0.20..0.30 z -0.13..-0.05 scale 0.88
  - yoga_mat: local x -0.24..-0.10 y 0.20..0.24 z 0.06..0.12 scale 0.24
  - fried_chicken: local x -0.07..0.07 y 0.20..0.28 z 0.01..0.17 scale 0.74
  crate inner w 0.50 d 0.36 h 0.39
- crate items: scale, soda, broccoli, steamed_fish, postit_bike, brown_rice, postit_late_eating, water, dumbbell, yoga_mat, fried_chicken
- crate confirm → dialog 'คำเตือน:' body starts 'หากกดยืนยันแล้วจะไม่สามารถเปลี…'
- confirmed: session=True [scale,soda,broccoli,steamed_fish,postit_bike,brown_rice,postit_late_eating,water,dumbbell,yoga_mat,fried_chicken], items still grabbable=0
- active scene now: Scene_06_Result
- tablet txtExtra:
```
<b>ผลการเลือกสิ่งของ 3อ. 3ส.</b>  <color=#E05A38><b>29%</b></color>  (เหมาะสม 8 / ควรหลีกเลี่ยง 3)
<color=#28A862><b>เหมาะสม:</b></color> เครื่องชั่งน้ำหนัก, บรอกโคลี, ปลานึ่ง, ปั่นจักรยาน, ข้าวกล้อง, น้ำเปล่า, ดัมเบล, เสื่อโยคะ
<color=#E05A38><b>ควรหลีกเลี่ยง:</b></color> น้ำอัดลม, กินดึก, ไก่ทอด
<color=#E0901F><b>หมวดที่ยังไม่มีของที่เหมาะสม:</b></color> อารมณ์, บุหรี่, สุรา
```
