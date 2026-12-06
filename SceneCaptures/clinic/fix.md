# Scene 04 clinic fix (9 points)

- already applied (ExamStations/ClinicFix9_Done exists): layout steps skipped

## 2/8 station panels
- Station1_Panel: centre (-0.05, -1.62, 8.50), pivot (-0.05, -1.62, 8.50) (0.00 m from the centre), 0.81×0.74 m, 1.52 m from the standing point; turns to the player, slides ≤ 20 cm, never follows
- Station2_BP_Panel: centre (-2.62, -1.50, 4.70), pivot (-2.62, -1.50, 4.70) (0.00 m from the centre), 0.90×0.90 m, 1.62 m from the standing point; turns to the player, slides ≤ 20 cm, never follows
- Station3_Blood_Panel: centre (2.10, -1.55, 6.78), pivot (2.10, -1.55, 6.78) (0.00 m from the centre), 0.90×0.95 m, 1.81 m from the standing point; turns to the player, slides ≤ 20 cm, never follows
- Station4_Analyzer_Panel: centre (2.10, -1.55, 6.78), pivot (2.10, -1.55, 6.78) (0.00 m from the centre), 0.72×0.90 m, 0.58 m from the standing point; turns to the player, slides ≤ 20 cm, never follows

## 3 scale console
- big key over the top of the console: 23×8 cm at (1.086, -2.136, 7.830) (laser stops on it, trigger = ON/ZERO)
- fingertip ON/ZERO radius 6.5 cm (was 3.5 cm) at (1.058, -2.195, 7.813)

## 4 stadiometer
- the measuring arm of the model moves with the plate: Stadio_Slider, Stadio_HeadBoard, Stadio_Pointer, Stadio_ReadWindow
- grab box (0.24, 0.14, 0.40) at (1.560, -1.195, 8.300) (was 12×8×12 cm on the plate only)

## 6 instruments: grab boxes
- Tool_Cuff_M: already enlarged
- Tool_Cuff_L: already enlarged
- Cotton_Ball_4: already enlarged
- Cotton_Ball_2: already enlarged
- Cotton_Ball_5: already enlarged
- ExamStations/BloodTube: world box (0.060, 0.130, 0.060)
- Tool_Cuff_S: already enlarged
- Tool_Needle: already enlarged
- Tool_Cuff_XL: already enlarged
- Cotton_Ball_1: already enlarged
- Cotton_Ball_3: already enlarged

## 9 BMI hint
- line under the hand hint: (40.00, -761.00) (hand hint (40.00, -560.00), h 60)
  - Bg pos (0.00, 0.00) size (900.00, 820.00)
  - Header pos (0.00, 0.00) size (900.00, 88.00)
  - LCD pos (40.00, -110.00) size (820.00, 170.00)
  - Glow_Btn_StepOn pos (26.00, -296.00) size (428.00, 138.00)
  - Btn_StepOn pos (40.00, -310.00) size (400.00, 110.00)
  - Glow_Btn_Height pos (446.00, -296.00) size (428.00, 138.00)
  - Btn_Height pos (460.00, -310.00) size (400.00, 110.00)
  - Glow_Btn_SaveAnthro pos (26.00, -426.00) size (428.00, 138.00)
  - Btn_SaveAnthro pos (40.00, -440.00) size (400.00, 110.00)
  - Glow_Btn_BackToChair pos (446.00, -426.00) size (428.00, 138.00)
  - Btn_BackToChair pos (460.00, -440.00) size (400.00, 110.00)
  - Status pos (40.00, -625.00) size (820.00, 132.00)
  - HandHint pos (40.00, -560.00) size (820.00, 60.00)
  - EndExamBar pos (227.78, -835.56) size (444.44, 80.00)
  - EndExamConfirm [off] pos (0.00, 0.00) size (900.00, 915.56)
  - BmiHint pos (40.00, -761.00) size (820.00, 52.00)

## 6 instruments: not static (so the mesh moves with the hand)
- note: static parent Stadiometer above Stadio_Slider
- note: static parent Stadiometer above Stadio_HeadBoard
- note: static parent Stadiometer above Stadio_Pointer
- note: static parent Stadiometer above Stadio_ReadWindow
- 27 movable objects, 32 game objects made non-static
- bottle tag text now: ขวดแอลกอฮอล์ 70% (เทใส่ถาดแล้ว)

- Scene 04 saved
