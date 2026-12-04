# Fix5 play test (save button)

- save buttons: 1; patient P10, needs BP True, needs blood True
- nothing measured → 'ยังไม่มีข้อมูลที่วัดแล้วให้บันทึก / <color=#E05A38>ยังไม่มีค่าให้บันทึก:</color> น้ำหนัก/ส่วนสูง, ความดันโลหิต, ผลตรวจเลือด', AnthroSaved=False
- weight+height measured → '<color=#28A862><b>บันทึกแล้ว:</b></color> น้ำหนัก/ส่วนสูง / <color=#E05A38>ยังไม่มีค่าให้บันทึก:</color> ความดันโลหิต, ผลตรวจเลือด', AnthroSaved=True
- pressed again → '<color=#6B7685>บันทึกไว้ก่อนแล้ว:</color> น้ำหนัก/ส่วนสูง / <color=#E05A38>ยังไม่มีค่าให้บันทึก:</color> ความดันโลหิต, ผลตรวจเลือด'
