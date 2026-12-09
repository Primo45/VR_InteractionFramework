# Gloves test

- case HT09, needs blood False; history saved False
- gloves Tool_Gloves active True, grabbable True, used False, gloves on False
- grabbed: held False, hand holds nothing
- 1.5 s later: gloves on True, gloves object active False, blood steps []
- blood status "<color=#E0901F><b>เคสนี้ไม่ต้องเจาะเลือด</b></color> — ในเวชระเบียนไม่มีผลตรวจเลือดของผู้ป่วยรายนี้ / ข้ามไปตรวจรายการอื่นได้เลย"
- errors: none
- PASS the gloves go on when picked up
