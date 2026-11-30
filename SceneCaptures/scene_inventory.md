# Scene inventory

## Scene_00_Launcher

- Directional Light  [Light]
- XR Rig Advanced  [InputBridge, VRUtils, VREmulator]
  - PlayerController  [BNGPlayerController, CharacterController, LocomotionManager, SmoothLocomotion, PlayerTeleport, PlayerRotation]
  - Locomotion
  - HeadCollision  [SphereCollider, Rigidbody, FixedJoint, HeadCollisionFade, IgnoreColliders, HeadCollisionMove]
  - Inventory  [RotateWithHMD]
  - (off) BodyIK  [Animator, CharacterIK, RotateWithHMD]
- Canvas  [Canvas, CanvasScaler, GraphicRaycaster, CanvasFollowCamera]
  - Background_Image  [Image]
  - Login_Panel  [Image]
- EventSystem  [EventSystem, StandaloneInputModule]
- SceneManager  [SceneLoader]
- Plane  [MeshRenderer, MeshCollider]
- SoundManager  [AudioSource, AudioListener, PersistentSoundManager]
- BGM_Manager  [AudioSource, DontDestroyBGM]
- GlobalSoundManager  [AudioSource, GlobalSoundManager]
- MedicalReception
  - Architecture
  - Ceiling_Fixtures
  - Entrance
  - Exterior_Backdrop
  - Plants
  - Reception_Desk
  - Signage_Decor
  - Waiting_Area
- Lobby_Interior_Lights

UI text: PingPong 7 Colors Disease Risk Assessment System | Log in | Create Account | O | AMMO | o | Vehicle Example (Disabled) | Rigidbody Player | Physics Hands | XR Demo | Load Scene : | Output text here by using VRUtils.Log("Message Here"); | 72 FPS
Buttons: Vehicle Example -> LoadScene | Rigidbody Player -> LoadScene | Physics Hands -> LoadScene | Load XR Demo Scene Button -> LoadScene | Btn_Login -> GoToLogin | Btn_GoRegister -> GoToRegister
Grabbables: 6, Lights: 8, floor y 0.35, rig (0.00, 0.00, 0.00)

## Scene_01_Login

- Main Camera  [Camera, AudioListener]
- Directional Light  [Light]
- EventSystem  [EventSystem, StandaloneInputModule]
- Plane  [MeshRenderer, MeshCollider]
- Canvas  [Canvas, CanvasScaler, GraphicRaycaster, CanvasFollowCamera]
  - Login_Panel  [Image]
  - Login  [TextMeshProUGUI]
  - Input_Username  [Image, TMP_InputField]
  - Input_Password  [Image, TMP_InputField]
  - Btn_Submit  [Image, Button]
  - Btn_Back  [Image, Button]
- SceneManager  [SceneLoader]
- Directional Light (1)  [Light]
- SoundManager  [AudioSource, AudioListener]
- XR Rig Advanced  [InputBridge, VRUtils, VREmulator]
  - PlayerController  [BNGPlayerController, CharacterController, LocomotionManager, SmoothLocomotion, PlayerTeleport, PlayerRotation]
  - Locomotion
  - HeadCollision  [SphereCollider, Rigidbody, FixedJoint, HeadCollisionFade, IgnoreColliders, HeadCollisionMove]
  - Inventory  [RotateWithHMD]
  - (off) BodyIK  [Animator, CharacterIK, RotateWithHMD]

UI text: Back | ​ | Input Password... | Input Username... | Submit | Login | O | AMMO | o | Vehicle Example (Disabled) | Rigidbody Player | Physics Hands | XR Demo | Load Scene : | Output text here by using VRUtils.Log("Message Here"); | 72 FPS
Buttons: Vehicle Example -> LoadScene | Rigidbody Player -> LoadScene | Physics Hands -> LoadScene | Load XR Demo Scene Button -> LoadScene | Btn_Back -> LoadSceneByName | Btn_Submit -> LoadSceneByName
Grabbables: 6, Lights: 4, floor y 0.35, rig (0.00, 0.00, 0.00)

## Scene_02_Register

- Directional Light  [Light]
- XR Rig Advanced  [InputBridge, VRUtils, VREmulator]
  - PlayerController  [BNGPlayerController, CharacterController, LocomotionManager, SmoothLocomotion, PlayerTeleport, PlayerRotation]
  - Locomotion
  - HeadCollision  [SphereCollider, Rigidbody, FixedJoint, HeadCollisionFade, IgnoreColliders, HeadCollisionMove]
  - Inventory  [RotateWithHMD]
  - (off) BodyIK  [Animator, CharacterIK, RotateWithHMD]
- Canvas  [Canvas, CanvasScaler, GraphicRaycaster, CanvasFollowCamera]
  - Register_Panel  [Image]
  - Register  [TextMeshProUGUI]
  - Input_Username  [Image, TMP_InputField]
  - Input_Password  [Image, TMP_InputField]
  - Btn_Submit  [Image, Button]
  - Btn_Back  [Image, Button]
- EventSystem  [EventSystem, StandaloneInputModule]
- Plane  [MeshRenderer, MeshCollider]
- SceneManager  [SceneLoader]
- SoundManager  [AudioSource, AudioListener]

UI text: Create Username... | Register | Back | Create Password... | Submit | ​ | O | AMMO | o | Vehicle Example (Disabled) | Rigidbody Player | Physics Hands | XR Demo | Load Scene : | Output text here by using VRUtils.Log("Message Here"); | 72 FPS
Buttons: Vehicle Example -> LoadScene | Rigidbody Player -> LoadScene | Physics Hands -> LoadScene | Load XR Demo Scene Button -> LoadScene | Btn_Back -> LoadSceneByName | Btn_Submit -> LoadSceneByName
Grabbables: 6, Lights: 3, floor y 0.35, rig (0.00, 0.00, 0.00)

## Scene_03_Tutorial

- Directional Light  [Light]
- XR Rig Advanced  [InputBridge, VRUtils, VREmulator]
  - PlayerController  [BNGPlayerController, CharacterController, LocomotionManager, SmoothLocomotion, PlayerTeleport, PlayerRotation]
  - Locomotion
  - HeadCollision  [SphereCollider, Rigidbody, FixedJoint, HeadCollisionFade, IgnoreColliders, HeadCollisionMove]
  - Inventory  [RotateWithHMD]
  - (off) BodyIK  [Animator, CharacterIK, RotateWithHMD]
- Canvas  [Canvas, CanvasScaler, GraphicRaycaster, CanvasFollowCamera]
  - Background_Image  [Image]
  - Tutorial_Panel  [Image]
- Plane  [MeshRenderer, MeshCollider]
- SceneManager  [SceneLoader]
- EventSystem  [EventSystem, StandaloneInputModule]

UI text: Tutorial | Back | Start | O | AMMO | o | Vehicle Example (Disabled) | Rigidbody Player | Physics Hands | XR Demo | Load Scene : | Output text here by using VRUtils.Log("Message Here"); | 72 FPS
Buttons: Vehicle Example -> LoadScene | Rigidbody Player -> LoadScene | Physics Hands -> LoadScene | Load XR Demo Scene Button -> LoadScene | Btn_Back -> LoadSceneByName | Btn_Start -> LoadSceneByName
Grabbables: 6, Lights: 3, floor y 0.35, rig (0.00, 0.00, 0.00)

## Scene_04_PatientInfo

- Lighting_Rig
  - Ceiling_Panels
  - Task_Lights
  - Realtime_Fill
- Directional Light  [Light]
- SceneManager  [SceneLoader]
- (off) Spot Light  [Light]
- Medical_Equipment
  - Station_1_Weight_Height
  - Station_2_BP_EMR_Desk
  - Station_3_Blood_Draw
- EventSystem  [EventSystem, StandaloneInputModule]
- exam_room
  - Bed_Band  [MeshRenderer]
  - Bed_Blanket  [MeshRenderer]
  - Bed_Blanket_Drape  [MeshRenderer]
  - Bed_Crossbar  [MeshRenderer]
  - Bed_Frame  [MeshRenderer]
  - Bed_Leg_1  [MeshRenderer]
  - Bed_Leg_2  [MeshRenderer]
  - Bed_Leg_3  [MeshRenderer]
  - Bed_Leg_4  [MeshRenderer]
  - Bed_Mattress  [MeshRenderer]
  - Bed_Pillow  [MeshRenderer]
  - Ceiling  [MeshRenderer]
  - Clipboard_1  [MeshRenderer]
  - Clipboard_1_Clip  [MeshRenderer]
  - Clipboard_1_Paper  [MeshRenderer]
  - Clipboard_2  [MeshRenderer]
  - Clipboard_2_Clip  [MeshRenderer]
  - Clipboard_2_Paper  [MeshRenderer]
  - Credenza  [MeshRenderer]
  - Credenza_Plinth  [MeshRenderer]
  - Curtain_Pleat_1  [MeshRenderer]
  - Curtain_Pleat_2  [MeshRenderer]
  - Curtain_Pleat_3  [MeshRenderer]
  - Curtain_Pleat_4  [MeshRenderer]
  - Curtain_Pleat_5  [MeshRenderer]
  - Curtain_Pleat_6  [MeshRenderer]
  - Curtain_Pleat_7  [MeshRenderer]
  - Curtain_Rail  [MeshRenderer]
  - Desk_Foot_1  [MeshRenderer]
  - Desk_Foot_2  [MeshRenderer]
  - Desk_Leg_1  [MeshRenderer]
  - Desk_Leg_2  [MeshRenderer]
  - Desk_Pedestal  [MeshRenderer]
  - Desk_Rail  [MeshRenderer]
  - Desk_Top  [MeshRenderer]
  - Desk_Top_Bend  [MeshRenderer]
  - DocChair_Arm_L  [MeshRenderer]
  - DocChair_Arm_R  [MeshRenderer]
  - DocChair_Back  [MeshRenderer]
  - DocChair_Column  [MeshRenderer]
  - DocChair_Headrest  [MeshRenderer]
  - DocChair_Leg_1  [MeshRenderer]
  - DocChair_Leg_2  [MeshRenderer]
  - DocChair_Leg_3  [MeshRenderer]
  - DocChair_Leg_4  [MeshRenderer]
  - DocChair_Leg_5  [MeshRenderer]
  - DocChair_Seat  [MeshRenderer]
  - DocChair_Wheel_1  [MeshRenderer]
  - DocChair_Wheel_2  [MeshRenderer]
  - DocChair_Wheel_3  [MeshRenderer]
  - DocChair_Wheel_4  [MeshRenderer]
  - DocChair_Wheel_5  [MeshRenderer]
  - Feature_Groove_1  [MeshRenderer]
  - Feature_Groove_2  [MeshRenderer]
  - Feature_Groove_3  [MeshRenderer]
  - Feature_Panel  [MeshRenderer]
  - Feature_Panel_Side  [MeshRenderer]
  - Floor  [MeshRenderer]
  - Keyboard  [MeshRenderer]
  - Monitor_Body  [MeshRenderer]
  - Monitor_Foot  [MeshRenderer]
  - Monitor_Screen  [MeshRenderer]
  - Monitor_Stand  [MeshRenderer]
  - Mouse  [MeshRenderer]
  - Patient Chair 1_Arm_L  [MeshRenderer]
  - Patient Chair 1_Arm_R  [MeshRenderer]
  - Patient Chair 1_Back  [MeshRenderer]
  - Patient Chair 1_Back_Wood  [MeshRenderer]
  - Patient Chair 1_Seat  [MeshRenderer]
  - Patient Chair 2_Arm_L  [MeshRenderer]
  - Patient Chair 2_Arm_R  [MeshRenderer]
  - Patient Chair 2_Back  [MeshRenderer]
  - Patient Chair 2_Back_Wood  [MeshRenderer]
  - Patient Chair 2_Seat  [MeshRenderer]
  - PatientChair1_Column  [MeshRenderer]
  - PatientChair1_Leg_1  [MeshRenderer]
  - PatientChair1_Leg_2  [MeshRenderer]
  - PatientChair1_Leg_3  [MeshRenderer]
  - PatientChair1_Leg_4  [MeshRenderer]
  - PatientChair2_Column  [MeshRenderer]
  - PatientChair2_Leg_1  [MeshRenderer]
  - PatientChair2_Leg_2  [MeshRenderer]
  - PatientChair2_Leg_3  [MeshRenderer]
  - PatientChair2_Leg_4  [MeshRenderer]
  - Pedestal_Line_1  [MeshRenderer]
  - Pedestal_Line_2  [MeshRenderer]
  - Pedestal_Line_3  [MeshRenderer]
  - Sheer_Curtain_1  [MeshRenderer]
  - Sheer_Curtain_2  [MeshRenderer]
  - Sheer_Curtain_3  [MeshRenderer]
  - Sheer_Curtain_4  [MeshRenderer]
  - Sheer_Curtain_5  [MeshRenderer]
  - Stool_Back  [MeshRenderer]
  - Stool_Base  [MeshRenderer]
  - Stool_Column  [MeshRenderer]
  - Stool_Footrest  [MeshRenderer]
  - Stool_Seat  [MeshRenderer]
  - Wall_Back  [MeshRenderer]
  - Wall_Left  [MeshRenderer]
  - Wall_Left_Cap  [MeshRenderer]
  - Wall_Left_Skirting  [MeshRenderer]
  - Wall_Left_Wainscot  [MeshRenderer]
  - Wall_Right  [MeshRenderer]
  - Wall_Right_WoodPanel  [MeshRenderer]
  - Window_Frame  [MeshRenderer]
  - Window_Glass  [MeshRenderer]
  - Window_Mullion  [MeshRenderer]
  - Window_Outside  [MeshRenderer]
  - Window_Sill  [MeshRenderer]
  - XRay_Film  [MeshRenderer]
  - XRay_Viewer_Frame  [MeshRenderer]
- XR Rig Advanced  [InputBridge, VRUtils, VREmulator]
  - PlayerController  [BNGPlayerController, CharacterController, LocomotionManager, SmoothLocomotion, PlayerTeleport, PlayerRotation]
  - Locomotion
  - HeadCollision  [SphereCollider, Rigidbody, FixedJoint, HeadCollisionFade, IgnoreColliders, HeadCollisionMove]
  - Inventory  [RotateWithHMD]
  - (off) BodyIK  [Animator, CharacterIK, RotateWithHMD]
- SoundManager  [AudioSource, AudioListener]

UI text: O | AMMO | o | Vehicle Example (Disabled) | Rigidbody Player | Physics Hands | XR Demo | Load Scene : | Output text here by using VRUtils.Log("Message Here"); | 72 FPS
Buttons: Vehicle Example -> LoadScene | Rigidbody Player -> LoadScene | Physics Hands -> LoadScene | Load XR Demo Scene Button -> LoadScene
Grabbables: 6, Lights: 12, floor y 0.35, rig (0.00, 0.00, 8.80)

## Scene_05_PhysicalExam

- Directional Light  [Light]
- XR Rig Advanced  [InputBridge, VRUtils, VREmulator]
  - PlayerController  [BNGPlayerController, CharacterController, LocomotionManager, SmoothLocomotion, PlayerTeleport, PlayerRotation]
  - Locomotion
  - HeadCollision  [SphereCollider, Rigidbody, FixedJoint, HeadCollisionFade, IgnoreColliders, HeadCollisionMove]
  - Inventory  [RotateWithHMD]
  - (off) BodyIK  [Animator, CharacterIK, RotateWithHMD]
- (off) Spot Light  [Light]
- EventSystem  [EventSystem, StandaloneInputModule]
- SoundManager  [AudioSource, AudioListener]
- SceneManager  [SceneLoader]
- exam_room
  - Bed_Band  [MeshRenderer]
  - Bed_Blanket  [MeshRenderer]
  - Bed_Blanket_Drape  [MeshRenderer]
  - Bed_Crossbar  [MeshRenderer]
  - Bed_Frame  [MeshRenderer]
  - Bed_Leg_1  [MeshRenderer]
  - Bed_Leg_2  [MeshRenderer]
  - Bed_Leg_3  [MeshRenderer]
  - Bed_Leg_4  [MeshRenderer]
  - Bed_Mattress  [MeshRenderer]
  - Bed_Pillow  [MeshRenderer]
  - Ceiling  [MeshRenderer]
  - Clipboard_1  [MeshRenderer]
  - Clipboard_1_Clip  [MeshRenderer]
  - Clipboard_1_Paper  [MeshRenderer]
  - Clipboard_2  [MeshRenderer]
  - Clipboard_2_Clip  [MeshRenderer]
  - Clipboard_2_Paper  [MeshRenderer]
  - Credenza  [MeshRenderer]
  - Credenza_Plinth  [MeshRenderer]
  - Curtain_Pleat_1  [MeshRenderer]
  - Curtain_Pleat_2  [MeshRenderer]
  - Curtain_Pleat_3  [MeshRenderer]
  - Curtain_Pleat_4  [MeshRenderer]
  - Curtain_Pleat_5  [MeshRenderer]
  - Curtain_Pleat_6  [MeshRenderer]
  - Curtain_Pleat_7  [MeshRenderer]
  - Curtain_Rail  [MeshRenderer]
  - Desk_Foot_1  [MeshRenderer]
  - Desk_Foot_2  [MeshRenderer]
  - Desk_Leg_1  [MeshRenderer]
  - Desk_Leg_2  [MeshRenderer]
  - Desk_Pedestal  [MeshRenderer]
  - Desk_Rail  [MeshRenderer]
  - Desk_Top  [MeshRenderer]
  - Desk_Top_Bend  [MeshRenderer]
  - DocChair_Arm_L  [MeshRenderer]
  - DocChair_Arm_R  [MeshRenderer]
  - DocChair_Back  [MeshRenderer]
  - DocChair_Column  [MeshRenderer]
  - DocChair_Headrest  [MeshRenderer]
  - DocChair_Leg_1  [MeshRenderer]
  - DocChair_Leg_2  [MeshRenderer]
  - DocChair_Leg_3  [MeshRenderer]
  - DocChair_Leg_4  [MeshRenderer]
  - DocChair_Leg_5  [MeshRenderer]
  - DocChair_Seat  [MeshRenderer]
  - DocChair_Wheel_1  [MeshRenderer]
  - DocChair_Wheel_2  [MeshRenderer]
  - DocChair_Wheel_3  [MeshRenderer]
  - DocChair_Wheel_4  [MeshRenderer]
  - DocChair_Wheel_5  [MeshRenderer]
  - Feature_Groove_1  [MeshRenderer]
  - Feature_Groove_2  [MeshRenderer]
  - Feature_Groove_3  [MeshRenderer]
  - Feature_Panel  [MeshRenderer]
  - Feature_Panel_Side  [MeshRenderer]
  - Floor  [MeshRenderer]
  - Keyboard  [MeshRenderer]
  - Monitor_Body  [MeshRenderer]
  - Monitor_Foot  [MeshRenderer]
  - Monitor_Screen  [MeshRenderer]
  - Monitor_Stand  [MeshRenderer]
  - Mouse  [MeshRenderer]
  - Patient Chair 1_Arm_L  [MeshRenderer]
  - Patient Chair 1_Arm_R  [MeshRenderer]
  - Patient Chair 1_Back  [MeshRenderer]
  - Patient Chair 1_Back_Wood  [MeshRenderer]
  - Patient Chair 1_Seat  [MeshRenderer]
  - Patient Chair 2_Arm_L  [MeshRenderer]
  - Patient Chair 2_Arm_R  [MeshRenderer]
  - Patient Chair 2_Back  [MeshRenderer]
  - Patient Chair 2_Back_Wood  [MeshRenderer]
  - Patient Chair 2_Seat  [MeshRenderer]
  - PatientChair1_Column  [MeshRenderer]
  - PatientChair1_Leg_1  [MeshRenderer]
  - PatientChair1_Leg_2  [MeshRenderer]
  - PatientChair1_Leg_3  [MeshRenderer]
  - PatientChair1_Leg_4  [MeshRenderer]
  - PatientChair2_Column  [MeshRenderer]
  - PatientChair2_Leg_1  [MeshRenderer]
  - PatientChair2_Leg_2  [MeshRenderer]
  - PatientChair2_Leg_3  [MeshRenderer]
  - PatientChair2_Leg_4  [MeshRenderer]
  - Pedestal_Line_1  [MeshRenderer]
  - Pedestal_Line_2  [MeshRenderer]
  - Pedestal_Line_3  [MeshRenderer]
  - Sheer_Curtain_1  [MeshRenderer]
  - Sheer_Curtain_2  [MeshRenderer]
  - Sheer_Curtain_3  [MeshRenderer]
  - Sheer_Curtain_4  [MeshRenderer]
  - Sheer_Curtain_5  [MeshRenderer]
  - Stool_Back  [MeshRenderer]
  - Stool_Base  [MeshRenderer]
  - Stool_Column  [MeshRenderer]
  - Stool_Footrest  [MeshRenderer]
  - Stool_Seat  [MeshRenderer]
  - Wall_Back  [MeshRenderer]
  - Wall_Left  [MeshRenderer]
  - Wall_Left_Cap  [MeshRenderer]
  - Wall_Left_Skirting  [MeshRenderer]
  - Wall_Left_Wainscot  [MeshRenderer]
  - Wall_Right  [MeshRenderer]
  - Wall_Right_WoodPanel  [MeshRenderer]
  - Window_Frame  [MeshRenderer]
  - Window_Glass  [MeshRenderer]
  - Window_Mullion  [MeshRenderer]
  - Window_Outside  [MeshRenderer]
  - Window_Sill  [MeshRenderer]
  - XRay_Film  [MeshRenderer]
  - XRay_Viewer_Frame  [MeshRenderer]
- Medical_Equipment
  - Station_1_Weight_Height
  - Station_2_BP_EMR_Desk
  - Station_3_Blood_Draw
- Lighting_Rig
  - Ceiling_Panels
  - Task_Lights
  - Realtime_Fill

UI text: O | AMMO | o | Vehicle Example (Disabled) | Rigidbody Player | Physics Hands | XR Demo | Load Scene : | Output text here by using VRUtils.Log("Message Here"); | 72 FPS
Buttons: Vehicle Example -> LoadScene | Rigidbody Player -> LoadScene | Physics Hands -> LoadScene | Load XR Demo Scene Button -> LoadScene
Grabbables: 6, Lights: 12, floor y 0.35, rig (0.00, 0.00, 8.80)

## Scene_06_SelectPingPong

- (off) room
  - Plane  [MeshRenderer, MeshCollider]
  - cube  [MeshRenderer, BoxCollider]
  - cube (4)  [MeshRenderer, BoxCollider]
  - cube (8)  [MeshRenderer, BoxCollider]
  - cube (9)  [MeshRenderer, BoxCollider]
  - cube (7)  [MeshRenderer, BoxCollider]
  - cube (5)  [MeshRenderer, BoxCollider]
  - cube (6)  [MeshRenderer, BoxCollider]
  - cube (2)  [MeshRenderer, BoxCollider]
- Spot Light  [Light]
- (off) Main Camera  [Camera, AudioListener]
- Directional Light  [Light]
- EventSystem  [EventSystem, InputSystemUIInputModule]
- XR Rig Advanced  [InputBridge, VRUtils, VREmulator, Grabbable]
  - PlayerController  [BNGPlayerController, CharacterController, LocomotionManager, SmoothLocomotion, PlayerTeleport, PlayerRotation]
  - Locomotion
  - HeadCollision  [SphereCollider, Rigidbody, FixedJoint, HeadCollisionFade, IgnoreColliders, HeadCollisionMove]
  - Inventory  [RotateWithHMD]
  - (off) BodyIK  [Animator, CharacterIK, RotateWithHMD]
- (off) Canvas  [Canvas, CanvasScaler, GraphicRaycaster, CanvasFollowCamera]
  - Background  [Image]
- SceneManager  [SceneLoader, PingPongSelector]
- (off) PatientInfoCanvas  [Canvas, CanvasScaler, GraphicRaycaster, CanvasFollowCamera]
  - Background  [Image]
- (off) ClipboardDeskCollider  [BoxCollider]
- BrightCozyRoom
  - Architecture
  - Decor
  - Exterior_Backdrop
  - Furniture
  - Lighting_Fixtures
  - Plants
  - Window
- CozyRoom_FloorCollider  [BoxCollider]
- CozyRoom_Lights
- PingPong7Colors_Props
  - CardboardBoxes_x3
  - GlassVase_Clear
  - PingPongBalls_7Colors_x105
- PingPongTable_Setup
  - Table
  - ColorPiles
  - Jar_Clear  [BoxCollider, PingPongJarController]
  - Button_PickAgain
- CozyRoom_WindowSky  [MeshRenderer]

UI text: Button | Back | Next | "Select the Patient's Ping Pong Color Category" | <color=#AAAAAA><b>[ SELECT A COLOR BALL ]</b></color> | Click on any color ball above to view its category criteria, clinical status, an… | [ PATIENT MEDICAL HISTORY ] | O | AMMO | o | Vehicle Example (Disabled) | Rigidbody Player | Physics Hands | XR Demo | Load Scene : | Output text here by using VRUtils.Log("Message Here"); | 72 FPS
Buttons: Vehicle Example -> LoadScene | Rigidbody Player -> LoadScene | Physics Hands -> LoadScene | Load XR Demo Scene Button -> LoadScene | Btn_Back -> LoadSceneByName | Btn_Next -> LoadSceneByName | Btn_PickAgain -> ResetJar | Card_01_White ->  | Btn_White ->  | Circle_White -> PickWhite | Circle_LightGreen -> PickLightGreen | Circle_DarkGreen -> PickDarkGreen | Circle_Yellow -> PickYellow | Circle_Orange -> PickOrange | Circle_Red -> PickRed | Circle_Black -> PickBlack
Grabbables: 112, Lights: 9, floor y 0.35, rig (0.00, 0.00, 1.19)

## Scene_07_HealthAdvice

- room
  - Plane  [MeshRenderer, MeshCollider]
  - cube  [MeshRenderer, BoxCollider]
  - cube (1)  [MeshRenderer, BoxCollider]
  - cube (2)  [MeshRenderer, BoxCollider]
  - cube (3)  [MeshRenderer, BoxCollider]
- Spot Light  [Light]
- DoctorsOffice2  [MeshRenderer]
  - Bed  [MeshRenderer]
  - Chair  [MeshRenderer]
  - Chair2  [MeshRenderer]
  - Clipboard  [MeshRenderer]
  - Counter  [MeshRenderer]
  - Cupboards  [MeshRenderer]
  - GloveDispenser  [MeshRenderer]
  - Lights  [MeshRenderer]
  - PenPot  [MeshRenderer]
  - Poster  [MeshRenderer]
  - Scale  [MeshRenderer]
  - Soap  [MeshRenderer]
  - Stool  [MeshRenderer]
  - Table  [MeshRenderer]
- (off) Main Camera  [Camera, AudioListener]
- Directional Light  [Light]
- EventSystem  [EventSystem, StandaloneInputModule]
- XR Rig Advanced  [InputBridge, VRUtils, VREmulator]
  - PlayerController  [BNGPlayerController, CharacterController, LocomotionManager, SmoothLocomotion, PlayerTeleport, PlayerRotation]
  - Locomotion
  - HeadCollision  [SphereCollider, Rigidbody, FixedJoint, HeadCollisionFade, IgnoreColliders, HeadCollisionMove]
  - Inventory  [RotateWithHMD]
  - (off) BodyIK  [Animator, CharacterIK, RotateWithHMD]
- Canvas  [Canvas, CanvasScaler, GraphicRaycaster, CanvasFollowCamera]
  - Background  [Image]
- SceneManager  [SceneLoader]

UI text: Button | Back | Next | [ 3E 3R HEALTH ADVICE ]   <color=#4CAF50>3E (Healthy Behaviors):</color> - <b>Ea… | O | AMMO | o | Vehicle Example (Disabled) | Rigidbody Player | Physics Hands | XR Demo | Load Scene : | Output text here by using VRUtils.Log("Message Here"); | 72 FPS
Buttons: Vehicle Example -> LoadScene | Rigidbody Player -> LoadScene | Physics Hands -> LoadScene | Load XR Demo Scene Button -> LoadScene | Btn_Back -> LoadSceneByName | Btn_Next -> LoadSceneByName | Card_01_White ->  | Btn_White ->  | Circle_White ->  | Circle_LightGreen ->  | Circle_DarkGreen ->  | Circle_Yellow ->  | Circle_Orange ->  | Circle_Red ->  | Circle_Black -> 
Grabbables: 6, Lights: 4, floor y 0.35, rig (0.00, 0.00, 0.00)

## Scene_08_ResultFail

- Directional Light  [Light]
- Plane  [MeshRenderer, MeshCollider]
- Canvas  [Canvas, CanvasScaler, GraphicRaycaster, CanvasFollowCamera]
  - Background_Image  [Image]
  - Result_Panel  [Image]
- EventSystem  [EventSystem, StandaloneInputModule]
- SceneManager  [SceneLoader]
- SoundManager  [AudioSource, AudioListener, PersistentSoundManager]
- XR Rig Advanced  [InputBridge, VRUtils, VREmulator]
  - PlayerController  [BNGPlayerController, CharacterController, LocomotionManager, SmoothLocomotion, PlayerTeleport, PlayerRotation]
  - Locomotion
  - HeadCollision  [SphereCollider, Rigidbody, FixedJoint, HeadCollisionFade, IgnoreColliders, HeadCollisionMove]
  - Inventory  [RotateWithHMD]
  - (off) BodyIK  [Animator, CharacterIK, RotateWithHMD]

UI text: Note : Incorrect "3E 3R" health advice provided to the patient | Tutorial | Exit | Start New Game | 89% | Assessment Failed | O | AMMO | o | Vehicle Example (Disabled) | Rigidbody Player | Physics Hands | XR Demo | Load Scene : | Output text here by using VRUtils.Log("Message Here"); | 72 FPS
Buttons: Vehicle Example -> LoadScene | Rigidbody Player -> LoadScene | Physics Hands -> LoadScene | Load XR Demo Scene Button -> LoadScene | Btn_Exit -> QuitGame | Btn_Back -> GoToTutorial | Btn_start -> GoToTutorial
Grabbables: 6, Lights: 3, floor y 0.35, rig (0.00, 0.00, 0.00)

## Scene_09_ResultSuccess

- Directional Light  [Light]
- EventSystem  [EventSystem, StandaloneInputModule]
- Plane  [MeshRenderer, MeshCollider]
- Canvas  [Canvas, CanvasScaler, GraphicRaycaster, CanvasFollowCamera]
  - Background_Image  [Image]
  - Result_Panel  [Image]
- SoundManager  [AudioSource, AudioListener, PersistentSoundManager]
- XR Rig Advanced  [InputBridge, VRUtils, VREmulator]
  - PlayerController  [BNGPlayerController, CharacterController, LocomotionManager, SmoothLocomotion, PlayerTeleport, PlayerRotation]
  - Locomotion
  - HeadCollision  [SphereCollider, Rigidbody, FixedJoint, HeadCollisionFade, IgnoreColliders, HeadCollisionMove]
  - Inventory  [RotateWithHMD]
  - (off) BodyIK  [Animator, CharacterIK, RotateWithHMD]
- SceneManager  [SceneLoader]

UI text: Next Stage | Exit | Assessment Passed | 100% | Tutorial | Start New Game | O | AMMO | o | Vehicle Example (Disabled) | Rigidbody Player | Physics Hands | XR Demo | Load Scene : | Output text here by using VRUtils.Log("Message Here"); | 72 FPS
Buttons: Vehicle Example -> LoadScene | Rigidbody Player -> LoadScene | Physics Hands -> LoadScene | Load XR Demo Scene Button -> LoadScene | Btn_Back -> GoToTutorial | Btn_Exit -> QuitGame | Btn_NextStage -> GoToTutorial | Btn_Start -> GoToTutorial
Grabbables: 6, Lights: 3, floor y 0.35, rig (0.00, 0.00, 0.00)

