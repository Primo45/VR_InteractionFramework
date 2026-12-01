# Game test report  2026-12-01 14:32
quality level: Quest (render numbers approximate Quest settings)

## Scene_00_Launcher
- player start (0.00,-1.50,0.00) after 6 s (0.00,-1.50,0.00)  | eye 0.73 m above floor, under a ceiling
- audio listeners 1, event systems 1, cameras 1, missing scripts 0
- player view (est.): ~197 draw calls (83 skinned meshes, ~24 UI), 128k tris
- load: 0 errors/falls, 1 distinct warnings
  - WARN: No subsystems detected. Unable to set Tracking Origin to Floor  (x2)
- buttons: 2
  - (hidden) [Rigidbody Player] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Rigidbody Player calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [Vehicle Example (Disabled)] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Vehicle Example calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [XR Demo] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Load XR Demo Scene Button calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [Physics Hands] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Physics Hands calls: SceneLoader.LoadScene(DebugMenu)
  - [สมัครสมาชิก] (Btn_GoRegister) -> **Scene_02_Register**  calls: SceneLoader.GoToRegister
  - [เข้าสู่ระบบ] (Btn_Login) -> **Scene_01_Login**  calls: SceneLoader.GoToLogin

## Scene_01_Login
- player start (0.00,-1.50,0.00) after 6 s (0.00,-1.50,0.00)  | eye 0.73 m above floor, under a ceiling
- audio listeners 1, event systems 1, cameras 1, missing scripts 0
- player view (est.): ~72 draw calls (2 skinned meshes, ~24 UI), 7k tris
- load: 0 errors/falls, 1 distinct warnings
  - WARN: No subsystems detected. Unable to set Tracking Origin to Floor
- buttons: 2
  - (hidden) [Vehicle Example (Disabled)] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Vehicle Example calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [Rigidbody Player] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Rigidbody Player calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [Physics Hands] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Physics Hands calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [XR Demo] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Load XR Demo Scene Button calls: SceneLoader.LoadScene(DebugMenu)
  - [ย้อนกลับ] (Btn_Back) -> **Scene_00_Launcher**  calls: SceneLoader.LoadSceneByName
  - [ยืนยัน] (Btn_Submit) -> **Scene_03_Tutorial**  calls: SceneLoader.LoadSceneByName

## Scene_02_Register
- player start (0.00,-1.50,0.00) after 6 s (0.00,-1.50,0.00)  | eye 0.73 m above floor, under a ceiling
- audio listeners 1, event systems 1, cameras 1, missing scripts 0
- player view (est.): ~72 draw calls (2 skinned meshes, ~24 UI), 7k tris
- load: 0 errors/falls, 1 distinct warnings
  - WARN: No subsystems detected. Unable to set Tracking Origin to Floor
- buttons: 2
  - (hidden) [Vehicle Example (Disabled)] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Vehicle Example calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [Rigidbody Player] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Rigidbody Player calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [Physics Hands] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Physics Hands calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [XR Demo] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Load XR Demo Scene Button calls: SceneLoader.LoadScene(DebugMenu)
  - [ย้อนกลับ] (Btn_Back) -> **Scene_00_Launcher**  calls: SceneLoader.LoadSceneByName
  - [ยืนยัน] (Btn_Submit) -> **Scene_03_Tutorial**  calls: SceneLoader.LoadSceneByName

## Scene_03_Tutorial
- player start (0.60,-2.70,4.46) after 6 s (0.60,-2.70,4.46)  | eye 0.72 m above floor, under a ceiling
- audio listeners 1, event systems 1, cameras 1, missing scripts 0
- player view (est.): ~60 draw calls (2 skinned meshes, ~12 UI), 7k tris
- load: 0 errors/falls, 1 distinct warnings
  - WARN: No subsystems detected. Unable to set Tracking Origin to Floor
- buttons: 1
  - (hidden) [Vehicle Example (Disabled)] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Vehicle Example calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [Rigidbody Player] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Rigidbody Player calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [Physics Hands] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Physics Hands calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [XR Demo] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Load XR Demo Scene Button calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [ย้อนกลับ] Canvas/Tutorial_Panel/Btn_Back calls: SceneLoader.LoadSceneByName(SceneManager)
  - [เริ่มเล่น] (Btn_Start) -> **Scene_04_PhysicalExam**  calls: SceneLoader.LoadSceneByName

## Scene_04_PhysicalExam
- player start (0.00,-2.70,8.00) after 6 s (0.00,-2.70,8.00)  | eye 0.72 m above floor, under a ceiling
- audio listeners 1, event systems 1, cameras 1, missing scripts 0
- player view (est.): ~62 draw calls (2 skinned meshes, ~12 UI), 7k tris
- load: 0 errors/falls, 1 distinct warnings
  - WARN: No subsystems detected. Unable to set Tracking Origin to Floor
- buttons: 1
  - (hidden) [Vehicle Example (Disabled)] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Vehicle Example calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [Rigidbody Player] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Rigidbody Player calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [Physics Hands] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Physics Hands calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [XR Demo] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Load XR Demo Scene Button calls: SceneLoader.LoadScene(DebugMenu)
  - [ไปเลือกลูกปิงปอง] (Btn_Start) -> **Scene_05_SelectPingPong**  calls: SceneLoader.LoadSceneByName

## Scene_05_SelectPingPong
- player start (0.00,-0.88,1.19) after 6 s (0.00,-0.88,1.19)  | eye 0.73 m above floor, under a ceiling
- audio listeners 1, event systems 1, cameras 1, missing scripts 0
- player view (est.): ~171 draw calls (2 skinned meshes, ~12 UI), 51k tris
- load: 0 errors/falls, 1 distinct warnings
  - WARN: No subsystems detected. Unable to set Tracking Origin to Floor
- buttons: 1
  - (hidden) [Vehicle Example (Disabled)] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Vehicle Example calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [Rigidbody Player] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Rigidbody Player calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [Physics Hands] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Physics Hands calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [XR Demo] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Load XR Demo Scene Button calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [ย้อนกลับ] Canvas/Background/Btn_Back calls: SceneLoader.LoadSceneByName(SceneManager)
  - (hidden) [ถัดไป] Canvas/Background/Btn_Next calls: SceneLoader.LoadSceneByName(SceneManager)
  - (hidden) [สีขาว] Canvas/Background/ColorCardGroup/Card_01_White calls: 
  - (hidden) [สีขาว] Canvas/Background/Btn_White calls: 
  - (hidden) [Circle_White] Canvas/Background/ColorCardGroup/Circle_White calls: PingPongSelector.PickWhite(SceneManager)
  - (hidden) [Circle_LightGreen] Canvas/Background/ColorCardGroup/Circle_LightGreen calls: PingPongSelector.PickLightGreen(SceneManager)
  - (hidden) [Circle_DarkGreen] Canvas/Background/ColorCardGroup/Circle_DarkGreen calls: PingPongSelector.PickDarkGreen(SceneManager)
  - (hidden) [Circle_Yellow] Canvas/Background/ColorCardGroup/Circle_Yellow calls: PingPongSelector.PickYellow(SceneManager)
  - (hidden) [Circle_Orange] Canvas/Background/ColorCardGroup/Circle_Orange calls: PingPongSelector.PickOrange(SceneManager)
  - (hidden) [Circle_Red] Canvas/Background/ColorCardGroup/Circle_Red calls: PingPongSelector.PickRed(SceneManager)
  - (hidden) [Circle_Black] Canvas/Background/ColorCardGroup/Circle_Black calls: PingPongSelector.PickBlack(SceneManager)
  - [Btn_PickAgain] (Btn_PickAgain) -> stays  calls: PingPongJarController.ResetJar
- ping-pong flow:
  - jar collider PingPongTable_Setup/Jar_Clear BoxCollider trigger=True enabled=True layer=Default bounds c(0.00, -0.54, 1.89) s(0.14, 0.16, 0.14)
  - jar collider PingPongTable_Setup/Jar_Clear/Jar_Colliders/Bottom BoxCollider trigger=False enabled=True layer=Default bounds c(0.00, -0.62, 1.89) s(0.19, 0.01, 0.19)
  - jar collider PingPongTable_Setup/Jar_Clear/Jar_Colliders/Wall_0 BoxCollider trigger=False enabled=True layer=Default bounds c(0.00, -0.53, 1.99) s(0.05, 0.19, 0.01)
  - jar collider PingPongTable_Setup/Jar_Clear/Jar_Colliders/Wall_1 BoxCollider trigger=False enabled=True layer=Default bounds c(0.04, -0.53, 1.99) s(0.05, 0.19, 0.03)
  - jar collider PingPongTable_Setup/Jar_Clear/Jar_Colliders/Wall_2 BoxCollider trigger=False enabled=True layer=Default bounds c(0.07, -0.53, 1.96) s(0.04, 0.19, 0.04)
  - jar collider PingPongTable_Setup/Jar_Clear/Jar_Colliders/Wall_3 BoxCollider trigger=False enabled=True layer=Default bounds c(0.09, -0.53, 1.93) s(0.03, 0.19, 0.05)
  - jar collider PingPongTable_Setup/Jar_Clear/Jar_Colliders/Wall_4 BoxCollider trigger=False enabled=True layer=Default bounds c(0.10, -0.53, 1.89) s(0.01, 0.19, 0.05)
  - jar collider PingPongTable_Setup/Jar_Clear/Jar_Colliders/Wall_5 BoxCollider trigger=False enabled=True layer=Default bounds c(0.09, -0.53, 1.85) s(0.03, 0.19, 0.05)
  - jar collider PingPongTable_Setup/Jar_Clear/Jar_Colliders/Wall_6 BoxCollider trigger=False enabled=True layer=Default bounds c(0.07, -0.53, 1.82) s(0.04, 0.19, 0.04)
  - jar collider PingPongTable_Setup/Jar_Clear/Jar_Colliders/Wall_7 BoxCollider trigger=False enabled=True layer=Default bounds c(0.04, -0.53, 1.80) s(0.05, 0.19, 0.03)
  - jar collider PingPongTable_Setup/Jar_Clear/Jar_Colliders/Wall_8 BoxCollider trigger=False enabled=True layer=Default bounds c(0.00, -0.53, 1.79) s(0.05, 0.19, 0.01)
  - jar collider PingPongTable_Setup/Jar_Clear/Jar_Colliders/Wall_9 BoxCollider trigger=False enabled=True layer=Default bounds c(-0.04, -0.53, 1.79) s(0.05, 0.19, 0.03)
  - jar collider PingPongTable_Setup/Jar_Clear/Jar_Colliders/Wall_10 BoxCollider trigger=False enabled=True layer=Default bounds c(-0.07, -0.53, 1.82) s(0.04, 0.19, 0.04)
  - jar collider PingPongTable_Setup/Jar_Clear/Jar_Colliders/Wall_11 BoxCollider trigger=False enabled=True layer=Default bounds c(-0.10, -0.53, 1.85) s(0.03, 0.19, 0.05)
  - jar collider PingPongTable_Setup/Jar_Clear/Jar_Colliders/Wall_12 BoxCollider trigger=False enabled=True layer=Default bounds c(-0.10, -0.53, 1.89) s(0.01, 0.19, 0.05)
  - jar collider PingPongTable_Setup/Jar_Clear/Jar_Colliders/Wall_13 BoxCollider trigger=False enabled=True layer=Default bounds c(-0.10, -0.53, 1.93) s(0.03, 0.19, 0.05)
  - jar collider PingPongTable_Setup/Jar_Clear/Jar_Colliders/Wall_14 BoxCollider trigger=False enabled=True layer=Default bounds c(-0.07, -0.53, 1.96) s(0.04, 0.19, 0.04)
  - jar collider PingPongTable_Setup/Jar_Clear/Jar_Colliders/Wall_15 BoxCollider trigger=False enabled=True layer=Default bounds c(-0.04, -0.53, 1.98) s(0.05, 0.19, 0.03)
  - ball collider SphereCollider trigger=False layer=Grabbable size(0.04, 0.04, 0.04) rb kinematic=True
  - ball placed at (0.00, -0.50, 1.89)
  - ball now at (0.00, -0.60, 1.89)
  - drop White ball into jar -> jar saw: White, balls in jar 1, active scene Scene_05_SelectPingPong
  - pick White -> Scene_06_Result (tablet texts 28, empty 1, คะแนน)
  - pick LightGreen -> Scene_06_Result (tablet texts 28, empty 1, คะแนน)
  - pick DarkGreen -> Scene_06_Result (tablet texts 28, empty 1, ยอดเยี่ยม! ประเมินได้ถูกต้อง 100%)
  - pick Yellow -> Scene_06_Result (tablet texts 28, empty 1, คะแนน)
  - pick Orange -> Scene_06_Result (tablet texts 28, empty 1, คะแนน)
  - pick Red -> Scene_06_Result (tablet texts 28, empty 1, คะแนน)
  - pick Black -> Scene_06_Result (tablet texts 28, empty 1, คะแนน)

## Scene_06_Result
- player start (0.60,-2.70,4.46) after 6 s (0.60,-2.70,4.46)  | eye 0.28 m above floor, under a ceiling
- audio listeners 1, event systems 1, cameras 1, missing scripts 0
- player view (est.): ~65 draw calls (2 skinned meshes, ~12 UI), 11k tris
- load: 0 errors/falls, 1 distinct warnings
  - WARN: No subsystems detected. Unable to set Tracking Origin to Floor
- buttons: 1
  - (hidden) [Vehicle Example (Disabled)] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Vehicle Example calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [Rigidbody Player] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Rigidbody Player calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [Physics Hands] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Physics Hands calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [XR Demo] XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/LoadSceneButtons/Load XR Demo Scene Button calls: SceneLoader.LoadScene(DebugMenu)
  - (hidden) [ออกจากเกม] Canvas/Result_Panel/Btn_Exit calls: SceneLoader.QuitGame(SceneManager)
  - (hidden) [วิธีการเล่น] Canvas/Result_Panel/Btn_Back calls: SceneLoader.GoToTutorial(SceneManager)
  - (hidden) [เริ่มเกมใหม่] Canvas/Result_Panel/Btn_start calls: SceneLoader.GoToTutorial(SceneManager)
  - [<b>ผู้ป่วยรายถัดไป  →</b>] (Btn_NextPatient) -> **Scene_04_PhysicalExam**  calls: (code listeners only)

_done_
