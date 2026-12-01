# Perf audit 12/1/2026 2:09:18 PM
build target StandaloneWindows64, static batching(android) ?, colorSpace Linear
quality levels: 0:PCVR, 1:Quest  current 0
default quality for Android: 1
default quality for Standalone: 0
  Q0 PCVR: pixelLights 2, shadows 1, shadowRes 3, shadowDist 25, msaa 2, lodBias 0.7, maxLOD 0, realtimeReflProbes False, softParticles False
  Q1 Quest: pixelLights 1, shadows 0, shadowRes 0, shadowDist 5, msaa 2, lodBias 0.7, maxLOD 0, realtimeReflProbes False, softParticles False
batching Standalone: static True dynamic False
batching tvOS: static True dynamic False
batching Android: static True dynamic True
batching iPhone: static True dynamic False
batching WebGL: static False dynamic False

## Scene_00_Launcher
- renderers 480 (skinned 424), batching-static 0, materials 255, tris (all LODs) 1353k, LODGroups 15
- shaders: Standard x106, Claude/CC_Apparel x57, Claude/Invisible x43, Claude/CC_Skin x30, Claude/CC_Hair x17, Mobile/Particles/Additive x1, Custom/ColumnGlow x1
- light Directional Light Directional mode=Realtime shadows=Soft render=Auto range=10.0 int=0.75
- light Point light Point mode=Baked shadows=Soft render=Auto range=2.5 int=2.00
- light Point light Point mode=Baked shadows=Soft render=Auto range=2.5 int=2.00
- light Fill_0 Point mode=Realtime shadows=None render=Auto range=7.5 int=0.85
- light Fill_1 Point mode=Realtime shadows=None render=Auto range=7.5 int=0.85
- light Fill_2 Point mode=Realtime shadows=None render=Auto range=7.5 int=0.85
- light Fill_3 Point mode=Realtime shadows=None render=Auto range=7.5 int=0.85
- light Desk_Light Point mode=Realtime shadows=None render=Auto range=4.5 int=0.70
- reflection probe Lobby_ReflectionProbe mode=Baked refresh=OnAwake res=128
  - big mesh 31k tris: LobbyCrowd/People/NPC_P01/Hair_Afro_Curl_01(Clone)/Hair_Afro_Curl_01/Hair_Afro_Curl_01_LOD0
  - big mesh 18k tris: LobbyCrowd/People/NPC_P01/Hair_Afro_Curl_01(Clone)/Hair_Afro_Curl_01/Hair_Afro_Curl_01_LOD1
  - big mesh 11k tris: LobbyCrowd/People/NPC_P08/CC_Male/LOD0/CC_Body_Male_LOD0
  - big mesh 11k tris: LobbyCrowd/People/NPC_DL 05/CC_Male/LOD0/CC_Body_Male_LOD0
  - big mesh 11k tris: LobbyCrowd/People/NPC_DL 02/CC_Female/LOD0/CC_Body_Female_LOD0
  - big mesh 11k tris: LobbyCrowd/People/NPC_DL 01/CC_Male/LOD0/CC_Body_Male_LOD0
  - big mesh 11k tris: LobbyCrowd/People/NPC_HT10/CC_Male/LOD0/CC_Body_Male_LOD0
  - big mesh 11k tris: LobbyCrowd/People/NPC_DL 06/CC_Female/LOD0/CC_Body_Female_LOD0
- lightmaps 0, fog False

## Scene_01_Login
- renderers 58 (skinned 2), batching-static 0, materials 57, tris (all LODs) 20k, LODGroups 0
- shaders: Standard x55, Mobile/Particles/Additive x1, Custom/ColumnGlow x1
- light Directional Light Directional mode=Realtime shadows=Soft render=Auto range=10.0 int=0.75
- light Directional Light (1) Directional mode=Realtime shadows=Soft render=Auto range=10.0 int=1.00
- light Point light Point mode=Baked shadows=Soft render=Auto range=2.5 int=2.00
- light Point light Point mode=Baked shadows=Soft render=Auto range=2.5 int=2.00
- light Fill_0 Point mode=Realtime shadows=None render=Auto range=7.5 int=0.85
- light Fill_1 Point mode=Realtime shadows=None render=Auto range=7.5 int=0.85
- light Fill_2 Point mode=Realtime shadows=None render=Auto range=7.5 int=0.85
- light Fill_3 Point mode=Realtime shadows=None render=Auto range=7.5 int=0.85
- light Desk_Light Point mode=Realtime shadows=None render=Auto range=4.5 int=0.70
- reflection probe Lobby_ReflectionProbe mode=Baked refresh=OnAwake res=128
  - big mesh 3k tris: XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/Green Gloves Left/Green Gloves Left/fully_gloved
  - big mesh 3k tris: XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/RightHandAnchor/RightControllerAnchor/RightController/ModelsRight/Green Gloves Right/fully_gloved
  - big mesh 1k tris: MedicalReception/Signage_Decor/Neon_Cross
  - big mesh 0k tris: MedicalReception/Plants/Plant_Ficus_BackLeft
  - big mesh 0k tris: MedicalReception/Plants/Plant_Ficus_Entrance
  - big mesh 0k tris: MedicalReception/Plants/Plant_Dracaena_BackRight
  - big mesh 0k tris: MedicalReception/Plants/Plant_Dracaena_FrontLeft
  - big mesh 0k tris: MedicalReception/Entrance/Entrance_GlassDoors
- lightmaps 0, fog False

## Scene_02_Register
- renderers 58 (skinned 2), batching-static 0, materials 57, tris (all LODs) 20k, LODGroups 0
- shaders: Standard x55, Mobile/Particles/Additive x1, Custom/ColumnGlow x1
- light Directional Light Directional mode=Realtime shadows=Soft render=Auto range=10.0 int=0.75
- light Point light Point mode=Baked shadows=Soft render=Auto range=2.5 int=2.00
- light Point light Point mode=Baked shadows=Soft render=Auto range=2.5 int=2.00
- light Fill_0 Point mode=Realtime shadows=None render=Auto range=7.5 int=0.85
- light Fill_1 Point mode=Realtime shadows=None render=Auto range=7.5 int=0.85
- light Fill_2 Point mode=Realtime shadows=None render=Auto range=7.5 int=0.85
- light Fill_3 Point mode=Realtime shadows=None render=Auto range=7.5 int=0.85
- light Desk_Light Point mode=Realtime shadows=None render=Auto range=4.5 int=0.70
- reflection probe Lobby_ReflectionProbe mode=Baked refresh=OnAwake res=128
  - big mesh 3k tris: XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/Green Gloves Left/Green Gloves Left/fully_gloved
  - big mesh 3k tris: XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/RightHandAnchor/RightControllerAnchor/RightController/ModelsRight/Green Gloves Right/fully_gloved
  - big mesh 1k tris: MedicalReception/Signage_Decor/Neon_Cross
  - big mesh 0k tris: MedicalReception/Plants/Plant_Ficus_BackLeft
  - big mesh 0k tris: MedicalReception/Plants/Plant_Ficus_Entrance
  - big mesh 0k tris: MedicalReception/Plants/Plant_Dracaena_BackRight
  - big mesh 0k tris: MedicalReception/Plants/Plant_Dracaena_FrontLeft
  - big mesh 0k tris: MedicalReception/Entrance/Entrance_GlassDoors
- lightmaps 0, fog False

## Scene_03_Tutorial
- renderers 285 (skinned 2), batching-static 170, materials 86, tris (all LODs) 17k, LODGroups 0
- shaders: Standard x84, Mobile/Particles/Additive x1, Custom/ColumnGlow x1
- light Directional Light Directional mode=Realtime shadows=Soft render=Auto range=10.0 int=0.90
- light Point light Point mode=Baked shadows=Soft render=Auto range=2.5 int=2.00
- light Point light Point mode=Baked shadows=Soft render=Auto range=2.5 int=2.00
- light AreaLight_1 Rectangle mode=Baked shadows=Soft render=Auto range=6.8 int=3.20
- light AreaLight_2 Rectangle mode=Baked shadows=Soft render=Auto range=6.8 int=3.20
- light AreaLight_3 Rectangle mode=Baked shadows=Soft render=Auto range=6.8 int=3.20
- light AreaLight_4 Rectangle mode=Baked shadows=Soft render=Auto range=6.8 int=3.20
- light Task_Desk_BP Spot mode=Realtime shadows=None render=ForcePixel range=3.0 int=1.60
- light Task_BloodDraw_Table Spot mode=Realtime shadows=None render=ForcePixel range=3.0 int=2.00
- light Task_Weight_Height Spot mode=Realtime shadows=None render=ForcePixel range=3.8 int=1.40
- light Fill_Point Point mode=Realtime shadows=None render=Auto range=4.2 int=0.90
- light Fill_Point Point mode=Realtime shadows=None render=Auto range=4.2 int=0.90
- reflection probe ReflectionProbe_Room mode=Realtime refresh=OnAwake res=128
  - big mesh 3k tris: XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/Green Gloves Left/Green Gloves Left/fully_gloved
  - big mesh 3k tris: XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/RightHandAnchor/RightControllerAnchor/RightController/ModelsRight/Green Gloves Right/fully_gloved
  - big mesh 0k tris: Medical_Equipment/Station_2_BP_EMR_Desk/07_EMR_Tablet_BMI/BMI_Values
  - big mesh 0k tris: Medical_Equipment/Station_2_BP_EMR_Desk/07_EMR_Tablet_BMI/BMI_Header
  - big mesh 0k tris: Medical_Equipment/Station_3_Blood_Draw/Medical_Waste_Bin/WasteBin_LabelText
  - big mesh 0k tris: Medical_Equipment/Station_2_BP_EMR_Desk/07_EMR_Tablet_BMI/BMI_Unit
  - big mesh 0k tris: XR Rig Advanced/Locomotion/TeleportMarker/Cylinder
  - big mesh 0k tris: Medical_Equipment/Station_1_Weight_Height/Digital_Scale/Scale_LevelButton
- lightmaps 0, fog False

## Scene_04_PhysicalExam
- renderers 284 (skinned 2), batching-static 169, materials 86, tris (all LODs) 17k, LODGroups 0
- shaders: Standard x84, Mobile/Particles/Additive x1, Custom/ColumnGlow x1
- light Directional Light Directional mode=Realtime shadows=Soft render=Auto range=10.0 int=0.90
- light Point light Point mode=Baked shadows=Soft render=Auto range=2.5 int=2.00
- light Point light Point mode=Baked shadows=Soft render=Auto range=2.5 int=2.00
- light Spot Light Spot mode=Realtime shadows=None render=Auto range=5.7 int=5.00
- light AreaLight_1 Rectangle mode=Baked shadows=Soft render=Auto range=6.8 int=3.20
- light AreaLight_2 Rectangle mode=Baked shadows=Soft render=Auto range=6.8 int=3.20
- light AreaLight_3 Rectangle mode=Baked shadows=Soft render=Auto range=6.8 int=3.20
- light AreaLight_4 Rectangle mode=Baked shadows=Soft render=Auto range=6.8 int=3.20
- light Task_Desk_BP Spot mode=Realtime shadows=None render=ForcePixel range=3.0 int=1.60
- light Task_BloodDraw_Table Spot mode=Realtime shadows=None render=ForcePixel range=3.0 int=2.00
- light Task_Weight_Height Spot mode=Realtime shadows=None render=ForcePixel range=3.8 int=1.40
- light Fill_Point Point mode=Realtime shadows=None render=Auto range=4.2 int=0.90
- light Fill_Point Point mode=Realtime shadows=None render=Auto range=4.2 int=0.90
- reflection probe ReflectionProbe_Room mode=Realtime refresh=OnAwake res=128
  - big mesh 3k tris: XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/Green Gloves Left/Green Gloves Left/fully_gloved
  - big mesh 3k tris: XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/RightHandAnchor/RightControllerAnchor/RightController/ModelsRight/Green Gloves Right/fully_gloved
  - big mesh 0k tris: Medical_Equipment/Station_2_BP_EMR_Desk/07_EMR_Tablet_BMI/BMI_Values
  - big mesh 0k tris: Medical_Equipment/Station_2_BP_EMR_Desk/07_EMR_Tablet_BMI/BMI_Header
  - big mesh 0k tris: Medical_Equipment/Station_3_Blood_Draw/Medical_Waste_Bin/WasteBin_LabelText
  - big mesh 0k tris: Medical_Equipment/Station_2_BP_EMR_Desk/07_EMR_Tablet_BMI/BMI_Unit
  - big mesh 0k tris: XR Rig Advanced/Locomotion/TeleportMarker/Cylinder
  - big mesh 0k tris: Medical_Equipment/Station_1_Weight_Height/Digital_Scale/Scale_LevelButton
- lightmaps 0, fog False

## Scene_05_SelectPingPong
- renderers 505 (skinned 2), batching-static 20, materials 83, tris (all LODs) 98k, LODGroups 0
- shaders: Standard x73, Unlit/Transparent x7, Mobile/Particles/Additive x1, Custom/ColumnGlow x1, Unlit/Texture x1
- light Spot Light Spot mode=Realtime shadows=None render=Auto range=5.7 int=5.00
- light Directional Light Directional mode=Realtime shadows=Soft render=Auto range=10.0 int=0.90
- light Point light Point mode=Baked shadows=Soft render=Auto range=2.5 int=2.00
- light Point light Point mode=Baked shadows=Soft render=Auto range=2.5 int=2.00
- light Fill_Left Point mode=Realtime shadows=None render=Auto range=6.0 int=0.55
- light Fill_Right Point mode=Realtime shadows=None render=Auto range=6.0 int=0.55
- light Pendant_Warm Point mode=Realtime shadows=None render=Auto range=4.5 int=0.70
- light FloorLamp_Warm Point mode=Realtime shadows=None render=Auto range=3.0 int=0.50
- light Window_Bounce Point mode=Realtime shadows=None render=Auto range=4.0 int=0.45
- light Point Point mode=Realtime shadows=None render=Auto range=5.5 int=0.90
- light Point Point mode=Realtime shadows=None render=Auto range=5.5 int=0.90
- light Point Point mode=Realtime shadows=None render=Auto range=5.5 int=0.90
- light Point Point mode=Realtime shadows=None render=Auto range=5.5 int=0.90
- light Point Point mode=Realtime shadows=None render=Auto range=5.5 int=0.90
- light Point Point mode=Realtime shadows=None render=Auto range=5.5 int=0.90
- light Point Point mode=Realtime shadows=None render=Auto range=5.5 int=0.90
- light Point Point mode=Realtime shadows=None render=Auto range=5.5 int=0.90
- reflection probe CozyRoom_ReflectionProbe mode=Baked refresh=OnAwake res=128
  - big mesh 4k tris: BrightCozyRoom/Furniture/Wardrobe_Shelving
  - big mesh 3k tris: XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/Green Gloves Left/Green Gloves Left/fully_gloved
  - big mesh 3k tris: XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/RightHandAnchor/RightControllerAnchor/RightController/ModelsRight/Green Gloves Right/fully_gloved
  - big mesh 2k tris: BrightCozyRoom/Furniture/Dresser
  - big mesh 1k tris: BrightCozyRoom/Window/Radiator
  - big mesh 1k tris: BrightCozyRoom/Lighting_Fixtures/Cloud_Lamp_1
  - big mesh 1k tris: BrightCozyRoom/Lighting_Fixtures/Cloud_Lamp_2
  - big mesh 1k tris: BrightCozyRoom/Lighting_Fixtures/Cloud_Lamp_3
- lightmaps 0, fog False

## Scene_06_Result
- renderers 241 (skinned 2), batching-static 153, materials 75, tris (all LODs) 18k, LODGroups 0
- shaders: Standard x71, Mobile/Particles/Additive x1, Custom/ColumnGlow x1, Unlit/Transparent x1, TextMeshPro/Distance Field x1
- light Directional Light Directional mode=Realtime shadows=Soft render=Auto range=10.0 int=0.90
- light Point light Point mode=Baked shadows=Soft render=Auto range=2.5 int=2.00
- light Point light Point mode=Baked shadows=Soft render=Auto range=2.5 int=2.00
- light AreaLight_1 Rectangle mode=Baked shadows=Soft render=Auto range=6.8 int=3.20
- light AreaLight_2 Rectangle mode=Baked shadows=Soft render=Auto range=6.8 int=3.20
- light AreaLight_3 Rectangle mode=Baked shadows=Soft render=Auto range=6.8 int=3.20
- light AreaLight_4 Rectangle mode=Baked shadows=Soft render=Auto range=6.8 int=3.20
- light Task_Desk_BP Spot mode=Realtime shadows=None render=ForcePixel range=3.0 int=1.60
- light Task_BloodDraw_Table Spot mode=Realtime shadows=None render=ForcePixel range=3.0 int=2.00
- light Task_Weight_Height Spot mode=Realtime shadows=None render=ForcePixel range=3.8 int=1.40
- light Fill_Point Point mode=Realtime shadows=None render=Auto range=4.2 int=0.90
- light Fill_Point Point mode=Realtime shadows=None render=Auto range=4.2 int=0.90
- reflection probe ReflectionProbe_Room mode=Realtime refresh=OnAwake res=128
  - big mesh 3k tris: XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/Green Gloves Left/Green Gloves Left/fully_gloved
  - big mesh 3k tris: XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/RightHandAnchor/RightControllerAnchor/RightController/ModelsRight/Green Gloves Right/fully_gloved
  - big mesh 0k tris: PatientSpot/PatientPlaceholder/Capsule
  - big mesh 0k tris: PatientSpot/PatientPlaceholder/Capsule
  - big mesh 0k tris: PatientSpot/PatientPlaceholder/Capsule
  - big mesh 0k tris: PatientSpot/PatientPlaceholder/Sphere
  - big mesh 0k tris: Medical_Equipment/Station_3_Blood_Draw/Medical_Waste_Bin/WasteBin_LabelText
  - big mesh 0k tris: ResultTablet/Body
- lightmaps 0, fog False
