Medical Center Reception - ห้องต้อนรับศูนย์การแพทย์ (low-poly + texture ละเอียด)
================================================================
MedicalReception.fbx    : โมเดลทั้งห้อง (ฝัง texture ในไฟล์แล้ว) ~13,000 สามเหลี่ยม, 51 ชิ้น, 53 material
MedicalReception.blend  : ไฟล์ Blender พร้อมไฟ + กล้อง 4 มุม (Cam_Entrance, Cam_BehindDesk, Cam_DeskCloseup, Cam_Overview)
textures\               : texture ทั้งหมด 56 ไฟล์ (basecolor / roughness / normal)
build_in_blender.py     : สคริปต์สร้างห้องใหม่ใน Blender (Scripting > Open > Run Script)
preview\                : ภาพ render ตัวอย่าง

ขนาดจริง: ห้อง 12 x 10 ม. สูง 3.2 ม. (หน่วยเมตร, scale 1)
นำเข้า Unity: ลากไฟล์ FBX เข้า Assets > เลือกไฟล์ > Materials > Extract Textures / Extract Materials
  - ถ้าห้องหมุน -90 องศา ให้ติ๊ก "Bake Axis Conversion" ในแท็บ Model
  - วัสดุใบไม้/ป้ายตัวอักษร/กระจก ให้ตั้ง Rendering Mode เป็น Cutout หรือ Transparent
