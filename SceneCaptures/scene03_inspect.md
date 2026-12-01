# Scene 03 inspect

## RenderSettings
ambientMode Trilight sky RGBA(0.720, 0.750, 0.800, 1.000) eq RGBA(0.560, 0.570, 0.580, 1.000) ground RGBA(0.320, 0.310, 0.300, 1.000) light RGBA(0.720, 0.750, 0.800, 1.000) intensity 1
skybox Default-Skybox sun Directional Light fog False reflMode Skybox reflInt 0.8
lightingSettings: Scene_04_PhysicalExam_Lighting baked=True realtime=False mixed=Subtractive res=6.090193 max=1024 AO=True
lightmaps in scene: 0

## Lights
- Lighting_Rig/Task_Lights/Task_Weight_Height active=True type=Spot mode=Realtime int=1.4 range=3.8 col=RGBA(1.000, 0.960, 0.900, 1.000) shadows=None render=Auto pos=(2.15, -0.60, 7.46) rot=(90.00, 180.00, 0.00)
- Directional Light active=True type=Directional mode=Realtime int=0.9 range=10 col=RGBA(1.000, 0.920, 0.800, 1.000) shadows=Soft render=Auto pos=(0.19, 3.46, -0.33) rot=(36.04, 14.04, 0.00)
- Lighting_Rig/Ceiling_Panels/AreaLight_3 active=True type=Rectangle mode=Baked int=3.2 range=6.424264 col=RGBA(1.000, 0.960, 0.900, 1.000) shadows=Soft render=Auto pos=(1.35, -0.44, 5.01) rot=(90.00, 180.00, 0.00)
- Lighting_Rig/Realtime_Fill/Fill_Point active=True type=Point mode=Realtime int=0.9 range=4.199999 col=RGBA(1.000, 0.960, 0.900, 1.000) shadows=None render=Auto pos=(1.20, -0.80, 6.16) rot=(0.00, 0.00, 0.00)
- Lighting_Rig/Realtime_Fill/Fill_Point active=True type=Point mode=Realtime int=0.9 range=4.199999 col=RGBA(1.000, 0.960, 0.900, 1.000) shadows=None render=Auto pos=(-1.20, -0.80, 6.16) rot=(0.00, 0.00, 0.00)
- Lighting_Rig/Task_Lights/Task_BloodDraw_Table active=True type=Spot mode=Realtime int=2 range=3.03 col=RGBA(1.000, 0.960, 0.900, 1.000) shadows=None render=Auto pos=(-2.15, -0.60, 6.11) rot=(90.00, 180.00, 0.00)
- XR Rig Advanced/Locomotion/TeleportMarker/Cylinder/Point light active=True type=Point mode=Baked int=2.5 range=2.2 col=RGBA(1.000, 1.000, 1.000, 1.000) shadows=Soft render=Auto pos=(0.60, -3.68, 4.46) rot=(0.00, 256.38, 0.00)
- Lighting_Rig/Task_Lights/Task_Desk_BP active=True type=Spot mode=Realtime int=1.6 range=3.049999 col=RGBA(1.000, 0.960, 0.900, 1.000) shadows=None render=Auto pos=(0.45, -0.60, 5.26) rot=(90.00, 180.00, 0.00)
- Lighting_Rig/Ceiling_Panels/AreaLight_1 active=True type=Rectangle mode=Baked int=3.2 range=6.424264 col=RGBA(1.000, 0.960, 0.900, 1.000) shadows=Soft render=Auto pos=(1.35, -0.44, 7.31) rot=(90.00, 180.00, 0.00)
- XR Rig Advanced/Locomotion/TeleportMarker/Point light active=True type=Point mode=Baked int=1.62 range=1.4 col=RGBA(1.000, 1.000, 1.000, 1.000) shadows=Soft render=Auto pos=(0.60, -1.00, 4.82) rot=(0.00, 0.00, 0.00)
- Lighting_Rig/Ceiling_Panels/AreaLight_4 active=True type=Rectangle mode=Baked int=3.2 range=6.424264 col=RGBA(1.000, 0.960, 0.900, 1.000) shadows=Soft render=Auto pos=(-1.35, -0.44, 5.01) rot=(90.00, 180.00, 0.00)
- Lighting_Rig/Ceiling_Panels/AreaLight_2 active=True type=Rectangle mode=Baked int=3.2 range=6.424264 col=RGBA(1.000, 0.960, 0.900, 1.000) shadows=Soft render=Auto pos=(-1.35, -0.44, 7.31) rot=(90.00, 180.00, 0.00)

## Probes
- refl Lighting_Rig/ReflectionProbe_Room mode=Realtime size=(5.20, 2.80, 4.70)
- lpg Lighting_Rig/LightProbes_Room n=100

## Rig (0.60, -2.70, 4.46)
- floor hit at (0.60, -3.20, 4.46) by ExamRoom_FloorCollider mat=no renderer
- floor hit at (1.60, -3.20, 4.46) by ExamRoom_FloorCollider mat=no renderer
- floor hit at (-0.40, -3.20, 5.46) by ExamRoom_FloorCollider mat=no renderer

## Renderers (bounds > 1.5 m)
- Medical_Equipment/Station_3_Blood_Draw/Exam_Table/Table_Top size=(0.70, 0.04, 1.50) c=(-2.18, -2.45, 6.11) GI=True uv2=True mesh=Table_Top (Assets/Model/Medical_Devices_FBX/00_Exam_Table.fbx) mats=Med_TableTop[Standard] col=RGBA(0.798, 0.809, 0.821, 1.000) tex=-
- exam_room/Window_Sill size=(1.75, 0.04, 0.18) c=(-1.65, -2.35, 3.86) GI=True uv2=True mesh=Window_Sill (Assets/Model/exam_room.fbx) mats=Room_WallWhite[Standard] col=RGBA(0.931, 0.926, 0.906, 1.000) tex=-
- exam_room/Desk_Top size=(1.60, 0.04, 0.80) c=(0.45, -2.47, 5.21) GI=True uv2=True mesh=Desk_Top (Assets/Model/exam_room.fbx) mats=Room_Wood[Standard] col=RGBA(1.000, 1.000, 1.000, 1.000) tex=-
- exam_room/Wall_Left_Wainscot size=(0.03, 1.00, 4.70) c=(2.59, -2.70, 6.11) GI=True uv2=True mesh=Wall_Left_Wainscot (Assets/Model/exam_room.fbx) mats=Room_Wood[Standard] col=RGBA(1.000, 1.000, 1.000, 1.000) tex=-
- Medical_Equipment/Station_3_Blood_Draw/Exam_Table/Table_Shelf size=(0.64, 0.02, 1.45) c=(-2.18, -3.02, 6.11) GI=True uv2=True mesh=Table_Shelf (Assets/Model/Medical_Devices_FBX/00_Exam_Table.fbx) mats=Med_TableTop[Standard] col=RGBA(0.798, 0.809, 0.821, 1.000) tex=-
- exam_room/Curtain_Pleat_7 size=(0.05, 2.70, 0.13) c=(-0.42, -1.78, 4.73) GI=True uv2=True mesh=Curtain_Pleat_7 (Assets/Model/exam_room.fbx) mats=Room_Curtain[Standard] col=RGBA(0.916, 0.798, 0.701, 1.000) tex=-
- exam_room/Wall_Back size=(5.20, 2.80, 0.10) c=(0.00, -1.80, 3.71) GI=True uv2=True mesh=Wall_Back (Assets/Model/exam_room.fbx) mats=Room_WallWhite[Standard] col=RGBA(0.931, 0.926, 0.906, 1.000) tex=-
- exam_room/Bed_Frame size=(1.90, 0.08, 0.68) c=(-1.55, -2.70, 4.71) GI=True uv2=True mesh=Bed_Frame (Assets/Model/exam_room.fbx) mats=Room_DarkMetal[Standard] col=RGBA(0.313, 0.313, 0.332, 1.000) tex=-
- exam_room/Feature_Groove_2 size=(2.90, 0.01, 0.00) c=(1.15, -1.58, 4.02) GI=True uv2=True mesh=Feature_Groove_2 (Assets/Model/exam_room.fbx) mats=Room_DarkGroove[Standard] col=RGBA(0.424, 0.396, 0.381, 1.000) tex=-
- exam_room/Curtain_Pleat_5 size=(0.05, 2.70, 0.13) c=(-0.42, -1.78, 4.49) GI=True uv2=True mesh=Curtain_Pleat_5 (Assets/Model/exam_room.fbx) mats=Room_Curtain[Standard] col=RGBA(0.916, 0.798, 0.701, 1.000) tex=-
- exam_room/Curtain_Pleat_1 size=(0.05, 2.70, 0.13) c=(-0.42, -1.78, 4.01) GI=True uv2=True mesh=Curtain_Pleat_1 (Assets/Model/exam_room.fbx) mats=Room_Curtain[Standard] col=RGBA(0.916, 0.798, 0.701, 1.000) tex=-
- exam_room/Sheer_Curtain_4 size=(0.36, 2.75, 0.02) c=(-2.04, -1.80, 3.99) GI=True uv2=True mesh=Sheer_Curtain_4 (Assets/Model/exam_room.fbx) mats=Room_SheerCurtain[Standard] col=RGBA(0.955, 0.955, 0.955, 0.550) tex=-
- exam_room/Curtain_Pleat_6 size=(0.05, 2.70, 0.13) c=(-0.47, -1.78, 4.61) GI=True uv2=True mesh=Curtain_Pleat_6 (Assets/Model/exam_room.fbx) mats=Room_Curtain[Standard] col=RGBA(0.916, 0.798, 0.701, 1.000) tex=-
- exam_room/Feature_Panel_Side size=(0.04, 2.80, 0.32) c=(-0.32, -1.80, 4.06) GI=True uv2=True mesh=Feature_Panel_Side (Assets/Model/exam_room.fbx) mats=Room_Wood[Standard] col=RGBA(1.000, 1.000, 1.000, 1.000) tex=-
- exam_room/Sheer_Curtain_5 size=(0.36, 2.75, 0.02) c=(-2.42, -1.80, 3.96) GI=True uv2=True mesh=Sheer_Curtain_5 (Assets/Model/exam_room.fbx) mats=Room_SheerCurtain[Standard] col=RGBA(0.955, 0.955, 0.955, 0.550) tex=-
- exam_room/Curtain_Rail size=(0.03, 0.03, 1.80) c=(-0.45, -0.42, 4.66) GI=True uv2=True mesh=Curtain_Rail (Assets/Model/exam_room.fbx) mats=Room_GreyMetal[Standard] col=RGBA(0.601, 0.610, 0.618, 1.000) tex=-
- exam_room/Floor size=(5.20, 0.05, 4.70) c=(0.00, -3.22, 6.11) GI=True uv2=True mesh=Floor (Assets/Model/exam_room.fbx) mats=floor[Standard] col=RGBA(0.647, 0.925, 0.920, 1.000) tex=-
- exam_room/Window_Glass size=(1.60, 1.40, 0.01) c=(-1.65, -1.60, 3.79) GI=True uv2=True mesh=Window_Glass (Assets/Model/exam_room.fbx) mats=Room_WindowGlass[Standard] col=RGBA(0.854, 0.931, 0.955, 0.250) tex=-
- exam_room/Credenza size=(1.90, 0.72, 0.45) c=(1.25, -2.84, 4.26) GI=True uv2=True mesh=Credenza (Assets/Model/exam_room.fbx) mats=Room_Wood[Standard] col=RGBA(1.000, 1.000, 1.000, 1.000) tex=-
- exam_room/Feature_Panel size=(2.90, 2.80, 0.12) c=(1.15, -1.80, 3.96) GI=True uv2=True mesh=Feature_Panel (Assets/Model/exam_room.fbx) mats=Room_Wood[Standard] col=RGBA(1.000, 1.000, 1.000, 1.000) tex=-
- exam_room/Bed_Crossbar size=(1.80, 0.03, 0.03) c=(-1.55, -3.08, 4.99) GI=True uv2=True mesh=Bed_Crossbar (Assets/Model/exam_room.fbx) mats=Room_DarkMetal[Standard] col=RGBA(0.313, 0.313, 0.332, 1.000) tex=-
- exam_room/Wall_Front size=(5.20, 2.80, 0.10) c=(0.00, -1.80, 8.51) GI=True uv2=True mesh=Wall_Back (Assets/Model/exam_room.fbx) mats=Room_WallWhite[Standard] col=RGBA(0.931, 0.926, 0.906, 1.000) tex=-
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Rod size=(0.03, 2.05, 0.05) c=(2.49, -2.14, 7.16) GI=True uv2=True mesh=Stadio_Rod (Assets/Model/Medical_Devices_FBX/02_Stadiometer.fbx) mats=Med_White[Standard] col=RGBA(0.931, 0.936, 0.936, 1.000) tex=-
- exam_room/Ceiling size=(5.20, 0.05, 4.70) c=(0.00, -0.37, 6.11) GI=True uv2=True mesh=Ceiling (Assets/Model/exam_room.fbx) mats=Room_Ceiling[Standard] col=RGBA(0.955, 0.955, 0.945, 1.000) tex=-
- exam_room/Credenza_Plinth size=(1.86, 0.06, 0.41) c=(1.25, -3.17, 4.26) GI=True uv2=True mesh=Credenza_Plinth (Assets/Model/exam_room.fbx) mats=Room_DarkGroove[Standard] col=RGBA(0.424, 0.396, 0.381, 1.000) tex=-
- exam_room/Feature_Groove_3 size=(2.90, 0.01, 0.00) c=(1.15, -0.98, 4.02) GI=True uv2=True mesh=Feature_Groove_3 (Assets/Model/exam_room.fbx) mats=Room_DarkGroove[Standard] col=RGBA(0.424, 0.396, 0.381, 1.000) tex=-
- exam_room/Bed_Band size=(1.92, 0.06, 0.70) c=(-1.55, -2.64, 4.71) GI=True uv2=True mesh=Bed_Band (Assets/Model/exam_room.fbx) mats=Room_Orange[Standard] col=RGBA(0.931, 0.680, 0.313, 1.000) tex=-
- exam_room/Bed_Mattress size=(1.88, 0.10, 0.66) c=(-1.55, -2.56, 4.71) GI=True uv2=True mesh=Bed_Mattress (Assets/Model/exam_room.fbx) mats=Room_BeigeFabric[Standard] col=RGBA(0.865, 0.854, 0.821, 1.000) tex=-
- exam_room/Sheer_Curtain_2 size=(0.36, 2.75, 0.02) c=(-1.28, -1.80, 3.99) GI=True uv2=True mesh=Sheer_Curtain_2 (Assets/Model/exam_room.fbx) mats=Room_SheerCurtain[Standard] col=RGBA(0.955, 0.955, 0.955, 0.550) tex=-
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_ScaleStrip size=(0.00, 1.95, 0.02) c=(2.47, -2.14, 7.16) GI=True uv2=True mesh=Stadio_ScaleStrip (Assets/Model/Medical_Devices_FBX/02_Stadiometer.fbx) mats=Med_RulerStrip[Standard] col=RGBA(0.955, 0.955, 0.945, 1.000) tex=-
- exam_room/Wall_Left_Skirting size=(0.01, 0.08, 4.70) c=(2.57, -3.16, 6.11) GI=True uv2=True mesh=Wall_Left_Skirting (Assets/Model/exam_room.fbx) mats=Room_SkirtingTeal[Standard] col=RGBA(0.626, 0.735, 0.748, 1.000) tex=-
- exam_room/Curtain_Pleat_4 size=(0.05, 2.70, 0.13) c=(-0.47, -1.78, 4.37) GI=True uv2=True mesh=Curtain_Pleat_4 (Assets/Model/exam_room.fbx) mats=Room_Curtain[Standard] col=RGBA(0.916, 0.798, 0.701, 1.000) tex=-
- exam_room/Sheer_Curtain_1 size=(0.36, 2.75, 0.02) c=(-0.90, -1.80, 3.96) GI=True uv2=True mesh=Sheer_Curtain_1 (Assets/Model/exam_room.fbx) mats=Room_SheerCurtain[Standard] col=RGBA(0.955, 0.955, 0.955, 0.550) tex=-
- exam_room/Window_Frame size=(1.70, 1.50, 0.06) c=(-1.65, -1.60, 3.78) GI=True uv2=True mesh=Window_Frame (Assets/Model/exam_room.fbx) mats=Room_DarkMetal[Standard] col=RGBA(0.313, 0.313, 0.332, 1.000) tex=-
- exam_room/Window_Outside size=(1.60, 1.40, 0.01) c=(-1.65, -1.60, 3.76) GI=True uv2=True mesh=Window_Outside (Assets/Model/exam_room.fbx) mats=Room_Outside[Standard] col=RGBA(0.931, 0.964, 0.978, 1.000) tex=-
- exam_room/Wall_Left_Cap size=(0.04, 0.03, 4.70) c=(2.57, -2.19, 6.11) GI=True uv2=True mesh=Wall_Left_Cap (Assets/Model/exam_room.fbx) mats=Room_Orange[Standard] col=RGBA(0.931, 0.680, 0.313, 1.000) tex=-
- exam_room/Wall_Left size=(0.10, 2.80, 4.70) c=(2.65, -1.80, 6.11) GI=True uv2=True mesh=Wall_Left (Assets/Model/exam_room.fbx) mats=Room_WallPaint[Standard] col=RGBA(0.896, 0.832, 0.809, 1.000) tex=-
- exam_room/Curtain_Pleat_2 size=(0.05, 2.70, 0.13) c=(-0.47, -1.78, 4.13) GI=True uv2=True mesh=Curtain_Pleat_2 (Assets/Model/exam_room.fbx) mats=Room_Curtain[Standard] col=RGBA(0.916, 0.798, 0.701, 1.000) tex=-
- exam_room/Wall_Right size=(0.10, 2.80, 4.70) c=(-2.65, -1.80, 6.11) GI=True uv2=True mesh=Wall_Right (Assets/Model/exam_room.fbx) mats=Room_WallWhite[Standard] col=RGBA(0.931, 0.926, 0.906, 1.000) tex=-
- exam_room/Feature_Groove_1 size=(2.90, 0.01, 0.00) c=(1.15, -2.15, 4.02) GI=True uv2=True mesh=Feature_Groove_1 (Assets/Model/exam_room.fbx) mats=Room_DarkGroove[Standard] col=RGBA(0.424, 0.396, 0.381, 1.000) tex=-
- exam_room/Wall_Right_WoodPanel size=(0.03, 2.80, 1.60) c=(-2.59, -1.80, 5.86) GI=True uv2=True mesh=Wall_Right_WoodPanel (Assets/Model/exam_room.fbx) mats=Room_Wood[Standard] col=RGBA(1.000, 1.000, 1.000, 1.000) tex=-
- exam_room/Curtain_Pleat_3 size=(0.05, 2.70, 0.13) c=(-0.42, -1.78, 4.25) GI=True uv2=True mesh=Curtain_Pleat_3 (Assets/Model/exam_room.fbx) mats=Room_Curtain[Standard] col=RGBA(0.916, 0.798, 0.701, 1.000) tex=-
- exam_room/Sheer_Curtain_3 size=(0.36, 2.75, 0.02) c=(-1.66, -1.80, 3.96) GI=True uv2=True mesh=Sheer_Curtain_3 (Assets/Model/exam_room.fbx) mats=Room_SheerCurtain[Standard] col=RGBA(0.955, 0.955, 0.955, 0.550) tex=-

static(GI) renderers 170, without uv2 0

## Emissive or 'light' named objects
- Medical_Equipment/Station_2_BP_EMR_Desk/07_EMR_Tablet_BMI/BMI_Header c=(1.05, -2.32, 5.08) size=(0.12, 0.01, 0.00) em=True
- Medical_Equipment/Station_3_Blood_Draw/Blood_Analyzer/Analyzer_PowerLED c=(-2.07, -2.40, 6.32) size=(0.00, 0.01, 0.01) em=True
- Lighting_Rig/Ceiling_Panels/CeilingPanel_4 c=(-1.35, -0.42, 5.01) size=(0.62, 0.02, 0.62) em=True
- exam_room/XRay_Film c=(0.95, -1.28, 4.04) size=(0.46, 0.54, 0.00) em=True
- Lighting_Rig/Ceiling_Panels/CeilingPanel_2 c=(-1.35, -0.42, 7.31) size=(0.62, 0.02, 0.62) em=True
- Medical_Equipment/Station_2_BP_EMR_Desk/BP_Monitor_Cuffs/BP_LED c=(-0.04, -2.41, 5.32) size=(0.01, 0.01, 0.00) em=True
- Medical_Equipment/Station_2_BP_EMR_Desk/07_EMR_Tablet_BMI/BMI_Result c=(1.11, -2.36, 5.06) size=(0.07, 0.01, 0.01) em=True
- Medical_Equipment/Station_2_BP_EMR_Desk/07_EMR_Tablet_BMI/BMI_Unit c=(1.11, -2.39, 5.04) size=(0.05, 0.01, 0.00) em=True
- Medical_Equipment/Station_3_Blood_Draw/Blood_Analyzer/Analyzer_Screen c=(-2.07, -2.27, 6.26) size=(0.03, 0.08, 0.13) em=True
- Medical_Equipment/Station_2_BP_EMR_Desk/07_EMR_Tablet_BMI/Tablet_Screen c=(1.05, -2.37, 5.05) size=(0.24, 0.12, 0.07) em=True
- exam_room/Window_Outside c=(-1.65, -1.60, 3.76) size=(1.60, 1.40, 0.01) em=True
- Medical_Equipment/Station_3_Blood_Draw/Blood_Analyzer/Analyzer_Text c=(-2.06, -2.27, 6.26) size=(0.00, 0.01, 0.07) em=True
- Lighting_Rig/Ceiling_Panels/CeilingPanel_3 c=(1.35, -0.42, 5.01) size=(0.62, 0.02, 0.62) em=True
- Lighting_Rig/Ceiling_Panels/CeilingPanel_1 c=(1.35, -0.42, 7.31) size=(0.62, 0.02, 0.62) em=True
- Medical_Equipment/Station_2_BP_EMR_Desk/07_EMR_Tablet_BMI/BMI_Values c=(1.00, -2.37, 5.06) size=(0.07, 0.02, 0.01) em=True
