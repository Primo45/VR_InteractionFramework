# Scene 04 dump

Directional Light [Light] n=0
XR Rig Advanced [InputBridge,VRUtils,VREmulator] c=(-0.01,-1.81,4.30) s=(1.33,4.07,8.62) prefab=Assets/BNG Framework/Prefabs/Player/XR Rig Advanced.prefab n=5
  PlayerController [BNGPlayerController,CharacterController,LocomotionManager,SmoothLocomotion,PlayerTeleport,PlayerRotation,PlayerGravity,TimeController,AudioSource,HandModelSelector,PlayerClimbing,PlayerMovingPlatformSupport,CapsuleCollider] c=(0.00,-1.43,4.30) s=(0.96,3.31,8.62) n=1
    CameraRig [] c=(0.00,-1.43,4.30) s=(0.96,3.31,8.62) n=1
  Locomotion [] c=(0.00,-3.18,7.65) s=(0.65,1.02,1.35) n=1
    TeleportMarker [CapsuleCollider] c=(0.00,-3.18,7.65) s=(0.65,1.02,1.35) mesh=unity default resources n=4
  HeadCollision [SphereCollider,Rigidbody,FixedJoint,HeadCollisionFade,IgnoreColliders,HeadCollisionMove] mesh=unity default resources n=0
  Inventory [RotateWithHMD] n=5
    AmmoDispenser [AmmoDispenser] n=1
    HolsterLeft [SphereCollider,SnapZone,GrabbablesInTrigger,Grabbable,GrabAction] n=1
    HolsterRight [SphereCollider,SnapZone,GrabbablesInTrigger,Grabbable,GrabAction] n=1
    LeftShoulder [SphereCollider,SnapZone,GrabbablesInTrigger,Grabbable,GrabAction] n=0
    RightShoulder [SphereCollider,SnapZone,GrabbablesInTrigger,Grabbable,GrabAction] n=0
  BodyIK (off) [Animator,CharacterIK,RotateWithHMD] c=(-0.01,-2.88,8.03) s=(1.33,1.94,0.69) n=5
    Robot2 [SkinnedMeshRenderer] c=(0.00,-2.88,8.03) s=(1.30,1.94,0.63) n=0
    Root [] n=2
    ShoulderLeft [] n=2
    ShoulderRight [] n=0
    BodyOnly [] c=(-0.01,-2.87,8.03) s=(1.33,1.94,0.69) n=2
Spot Light (off) [Light] n=0
EventSystem [EventSystem,StandaloneInputModule] n=0
SoundManager [AudioSource,AudioListener] prefab=Assets/SoundManager.prefab n=0
SceneManager [SceneLoader] n=0
exam_room [] c=(0.00,-1.80,6.06) s=(5.40,2.90,4.80) prefab=Assets/Model/exam_room.fbx n=111
  Bed_Band [] c=(-1.55,-2.64,4.71) s=(1.92,0.06,0.70) mesh=exam_room.fbx n=0
  Bed_Blanket [] c=(-1.10,-2.50,4.76) s=(0.60,0.01,0.70) mesh=exam_room.fbx n=0
  Bed_Blanket_Drape [] c=(-1.10,-2.65,5.07) s=(0.60,0.30,0.01) mesh=exam_room.fbx n=0
  Bed_Crossbar [] c=(-1.55,-3.08,4.99) s=(1.80,0.03,0.03) mesh=exam_room.fbx n=0
  Bed_Frame [] c=(-1.55,-2.70,4.71) s=(1.90,0.08,0.68) mesh=exam_room.fbx n=0
  Bed_Leg_1 [] c=(-0.67,-2.97,4.99) s=(0.05,0.46,0.05) mesh=exam_room.fbx n=0
  Bed_Leg_2 [] c=(-2.43,-2.97,4.99) s=(0.05,0.46,0.05) mesh=exam_room.fbx n=0
  Bed_Leg_3 [] c=(-0.67,-2.97,4.43) s=(0.05,0.46,0.05) mesh=exam_room.fbx n=0
  Bed_Leg_4 [] c=(-2.43,-2.97,4.43) s=(0.05,0.46,0.05) mesh=exam_room.fbx n=0
  Bed_Mattress [] c=(-1.55,-2.56,4.71) s=(1.88,0.10,0.66) mesh=exam_room.fbx n=0
  Bed_Pillow [] c=(-2.25,-2.48,4.71) s=(0.30,0.07,0.45) mesh=exam_room.fbx n=0
  Ceiling [] c=(0.00,-0.37,6.11) s=(5.20,0.05,4.70) mesh=exam_room.fbx n=0
  Clipboard_1 [] c=(0.35,-1.37,4.03) s=(0.25,0.42,0.01) mesh=exam_room.fbx n=0
  Clipboard_1_Clip [] c=(0.35,-1.17,4.04) s=(0.08,0.03,0.01) mesh=exam_room.fbx n=0
  Clipboard_1_Paper [] c=(0.35,-1.39,4.03) s=(0.22,0.36,0.00) mesh=exam_room.fbx n=0
  Clipboard_2 [] c=(-0.02,-1.37,4.03) s=(0.25,0.42,0.01) mesh=exam_room.fbx n=0
  Clipboard_2_Clip [] c=(-0.02,-1.17,4.04) s=(0.08,0.03,0.01) mesh=exam_room.fbx n=0
  Clipboard_2_Paper [] c=(-0.02,-1.39,4.03) s=(0.22,0.36,0.00) mesh=exam_room.fbx n=0
  Credenza [] c=(1.25,-2.84,4.26) s=(1.90,0.72,0.45) mesh=exam_room.fbx n=0
  Credenza_Plinth [] c=(1.25,-3.17,4.26) s=(1.86,0.06,0.41) mesh=exam_room.fbx n=0
  Curtain_Pleat_1 [] c=(-0.42,-1.78,4.01) s=(0.05,2.70,0.13) mesh=exam_room.fbx n=0
  Curtain_Pleat_2 [] c=(-0.47,-1.78,4.13) s=(0.05,2.70,0.13) mesh=exam_room.fbx n=0
  Curtain_Pleat_3 [] c=(-0.42,-1.78,4.25) s=(0.05,2.70,0.13) mesh=exam_room.fbx n=0
  Curtain_Pleat_4 [] c=(-0.47,-1.78,4.37) s=(0.05,2.70,0.13) mesh=exam_room.fbx n=0
  Curtain_Pleat_5 [] c=(-0.42,-1.78,4.49) s=(0.05,2.70,0.13) mesh=exam_room.fbx n=0
  Curtain_Pleat_6 [] c=(-0.47,-1.78,4.61) s=(0.05,2.70,0.13) mesh=exam_room.fbx n=0
  Curtain_Pleat_7 [] c=(-0.42,-1.78,4.73) s=(0.05,2.70,0.13) mesh=exam_room.fbx n=0
  Curtain_Rail [] c=(-0.45,-0.42,4.66) s=(0.03,0.03,1.80) mesh=exam_room.fbx n=0
  Desk_Foot_1 [] c=(0.95,-3.18,5.21) s=(0.06,0.03,0.72) mesh=exam_room.fbx n=0
  Desk_Foot_2 [] c=(-0.15,-3.18,5.21) s=(0.06,0.03,0.72) mesh=exam_room.fbx n=0
  Desk_Leg_1 [] c=(0.95,-2.84,5.21) s=(0.05,0.71,0.05) mesh=exam_room.fbx n=0
  Desk_Leg_2 [] c=(-0.15,-2.84,5.21) s=(0.05,0.71,0.05) mesh=exam_room.fbx n=0
  Desk_Pedestal [] c=(1.00,-2.87,4.96) s=(0.45,0.62,0.55) mesh=exam_room.fbx n=0
  Desk_Rail [] c=(0.40,-3.14,5.21) s=(1.10,0.04,0.04) mesh=exam_room.fbx n=0
  Desk_Top [] c=(0.45,-2.47,5.21) s=(1.60,0.04,0.80) mesh=exam_room.fbx n=0
  Desk_Top_Bend [] c=(-0.36,-2.56,5.21) s=(0.04,0.20,0.80) mesh=exam_room.fbx n=0
  DocChair_Arm_L [] c=(0.37,-2.57,4.41) s=(0.05,0.04,0.35) mesh=exam_room.fbx n=0
  DocChair_Arm_R [] c=(-0.17,-2.57,4.41) s=(0.05,0.04,0.35) mesh=exam_room.fbx n=0
  DocChair_Back [] c=(0.10,-2.35,4.21) s=(0.50,0.71,0.19) mesh=exam_room.fbx n=0
  DocChair_Column [] c=(0.10,-2.99,4.46) s=(0.05,0.42,0.05) mesh=exam_room.fbx n=0
  DocChair_Headrest [] c=(0.10,-1.93,4.16) s=(0.36,0.16,0.08) mesh=exam_room.fbx n=0
  DocChair_Leg_1 [] c=(-0.09,-3.16,4.40) s=(0.39,0.03,0.15) mesh=exam_room.fbx n=0
  DocChair_Leg_2 [] c=(0.10,-3.16,4.26) s=(0.04,0.03,0.40) mesh=exam_room.fbx n=0
  DocChair_Leg_3 [] c=(0.29,-3.16,4.39) s=(0.39,0.03,0.16) mesh=exam_room.fbx n=0
  DocChair_Leg_4 [] c=(0.22,-3.16,4.62) s=(0.27,0.03,0.34) mesh=exam_room.fbx n=0
  DocChair_Leg_5 [] c=(-0.02,-3.16,4.62) s=(0.26,0.03,0.35) mesh=exam_room.fbx n=0
  DocChair_Seat [] c=(0.10,-2.73,4.46) s=(0.52,0.10,0.50) mesh=exam_room.fbx n=0
  DocChair_Wheel_1 [] c=(-0.26,-3.17,4.35) s=(0.05,0.05,0.03) mesh=exam_room.fbx n=0
  DocChair_Wheel_2 [] c=(0.09,-3.17,4.08) s=(0.02,0.05,0.05) mesh=exam_room.fbx n=0
  DocChair_Wheel_3 [] c=(0.46,-3.17,4.34) s=(0.05,0.05,0.04) mesh=exam_room.fbx n=0
  DocChair_Wheel_4 [] c=(0.33,-3.17,4.76) s=(0.05,0.05,0.05) mesh=exam_room.fbx n=0
  DocChair_Wheel_5 [] c=(-0.12,-3.17,4.77) s=(0.05,0.05,0.05) mesh=exam_room.fbx n=0
  Feature_Groove_1 [] c=(1.15,-2.15,4.02) s=(2.90,0.01,0.00) mesh=exam_room.fbx n=0
  Feature_Groove_2 [] c=(1.15,-1.58,4.02) s=(2.90,0.01,0.00) mesh=exam_room.fbx n=0
  Feature_Groove_3 [] c=(1.15,-0.98,4.02) s=(2.90,0.01,0.00) mesh=exam_room.fbx n=0
  Feature_Panel [] c=(1.15,-1.80,3.96) s=(2.90,2.80,0.12) mesh=exam_room.fbx n=0
  Feature_Panel_Side [] c=(-0.32,-1.80,4.06) s=(0.04,2.80,0.32) mesh=exam_room.fbx n=0
  Floor [] c=(0.00,-3.22,6.11) s=(5.20,0.05,4.70) mesh=exam_room.fbx n=0
  Keyboard [] c=(0.55,-2.44,5.06) s=(0.42,0.01,0.13) mesh=exam_room.fbx n=0
  Monitor_Body [] c=(0.60,-2.07,5.26) s=(0.62,0.50,0.03) mesh=exam_room.fbx n=0
  Monitor_Foot [] c=(0.60,-2.44,5.30) s=(0.18,0.01,0.20) mesh=exam_room.fbx n=0
  Monitor_Screen [] c=(0.60,-2.04,5.24) s=(0.57,0.33,0.00) mesh=exam_room.fbx n=0
  Monitor_Stand [] c=(0.60,-2.30,5.32) s=(0.16,0.29,0.09) mesh=exam_room.fbx n=0
  Mouse [] c=(0.20,-2.44,5.06) s=(0.06,0.03,0.10) mesh=exam_room.fbx n=0
  Patient Chair 1_Arm_L [] c=(1.74,-2.60,6.21) s=(0.05,0.20,0.40) mesh=exam_room.fbx n=0
  Patient Chair 1_Arm_R [] c=(1.16,-2.60,6.21) s=(0.05,0.20,0.40) mesh=exam_room.fbx n=0
  Patient Chair 1_Back [] c=(1.45,-2.48,6.40) s=(0.56,0.51,0.17) mesh=exam_room.fbx n=0
  Patient Chair 1_Back_Wood [] c=(1.45,-2.50,6.45) s=(0.50,0.44,0.10) mesh=exam_room.fbx n=0
  Patient Chair 1_Seat [] c=(1.45,-2.73,6.16) s=(0.54,0.08,0.50) mesh=exam_room.fbx n=0
  Patient Chair 2_Arm_L [] c=(0.99,-2.60,6.26) s=(0.05,0.20,0.40) mesh=exam_room.fbx n=0
  Patient Chair 2_Arm_R [] c=(0.41,-2.60,6.26) s=(0.05,0.20,0.40) mesh=exam_room.fbx n=0
  Patient Chair 2_Back [] c=(0.70,-2.48,6.45) s=(0.56,0.51,0.17) mesh=exam_room.fbx n=0
  Patient Chair 2_Back_Wood [] c=(0.70,-2.50,6.50) s=(0.50,0.44,0.10) mesh=exam_room.fbx n=0
  Patient Chair 2_Seat [] c=(0.70,-2.73,6.21) s=(0.54,0.08,0.50) mesh=exam_room.fbx n=0
  PatientChair1_Column [] c=(1.45,-2.98,6.16) s=(0.05,0.44,0.05) mesh=exam_room.fbx n=0
  PatientChair1_Leg_1 [] c=(1.26,-3.16,6.10) s=(0.39,0.03,0.15) mesh=exam_room.fbx n=0
  PatientChair1_Leg_2 [] c=(1.51,-3.16,5.97) s=(0.15,0.03,0.39) mesh=exam_room.fbx n=0
  PatientChair1_Leg_3 [] c=(1.64,-3.16,6.22) s=(0.39,0.03,0.15) mesh=exam_room.fbx n=0
  PatientChair1_Leg_4 [] c=(1.39,-3.16,6.35) s=(0.15,0.03,0.39) mesh=exam_room.fbx n=0
  PatientChair2_Column [] c=(0.70,-2.98,6.21) s=(0.05,0.44,0.05) mesh=exam_room.fbx n=0
  PatientChair2_Leg_1 [] c=(0.51,-3.16,6.15) s=(0.39,0.03,0.15) mesh=exam_room.fbx n=0
  PatientChair2_Leg_2 [] c=(0.76,-3.16,6.02) s=(0.15,0.03,0.39) mesh=exam_room.fbx n=0
  PatientChair2_Leg_3 [] c=(0.89,-3.16,6.27) s=(0.39,0.03,0.15) mesh=exam_room.fbx n=0
  PatientChair2_Leg_4 [] c=(0.64,-3.16,6.40) s=(0.15,0.03,0.39) mesh=exam_room.fbx n=0
  Pedestal_Line_1 [] c=(1.00,-3.05,5.24) s=(0.44,0.01,0.00) mesh=exam_room.fbx n=0
  Pedestal_Line_2 [] c=(1.00,-2.85,5.24) s=(0.44,0.01,0.00) mesh=exam_room.fbx n=0
  Pedestal_Line_3 [] c=(1.00,-2.65,5.24) s=(0.44,0.01,0.00) mesh=exam_room.fbx n=0
  Sheer_Curtain_1 [] c=(-0.90,-1.80,3.96) s=(0.36,2.75,0.02) mesh=exam_room.fbx n=0
  Sheer_Curtain_2 [] c=(-1.28,-1.80,3.99) s=(0.36,2.75,0.02) mesh=exam_room.fbx n=0
  Sheer_Curtain_3 [] c=(-1.66,-1.80,3.96) s=(0.36,2.75,0.02) mesh=exam_room.fbx n=0
  Sheer_Curtain_4 [] c=(-2.04,-1.80,3.99) s=(0.36,2.75,0.02) mesh=exam_room.fbx n=0
  Sheer_Curtain_5 [] c=(-2.42,-1.80,3.96) s=(0.36,2.75,0.02) mesh=exam_room.fbx n=0
  Stool_Back [] c=(-0.94,-2.35,5.76) s=(0.09,0.30,0.36) mesh=exam_room.fbx n=0
  Stool_Base [] c=(-0.75,-3.19,5.76) s=(0.40,0.02,0.40) mesh=exam_room.fbx n=0
  Stool_Column [] c=(-0.75,-2.87,5.76) s=(0.05,0.62,0.05) mesh=exam_room.fbx n=0
  Stool_Footrest [] c=(-0.60,-2.90,5.76) s=(0.04,0.03,0.30) mesh=exam_room.fbx n=0
  Stool_Seat [] c=(-0.75,-2.54,5.76) s=(0.40,0.03,0.38) mesh=exam_room.fbx n=0
  Wall_Back [] c=(0.00,-1.80,3.71) s=(5.20,2.80,0.10) mesh=exam_room.fbx n=0
  Wall_Left [] c=(2.65,-1.80,6.11) s=(0.10,2.80,4.70) mesh=exam_room.fbx n=0
  Wall_Left_Cap [] c=(2.57,-2.19,6.11) s=(0.04,0.03,4.70) mesh=exam_room.fbx n=0
  Wall_Left_Skirting [] c=(2.57,-3.16,6.11) s=(0.01,0.08,4.70) mesh=exam_room.fbx n=0
  Wall_Left_Wainscot [] c=(2.59,-2.70,6.11) s=(0.03,1.00,4.70) mesh=exam_room.fbx n=0
  Wall_Right [] c=(-2.65,-1.80,6.11) s=(0.10,2.80,4.70) mesh=exam_room.fbx n=0
  Wall_Right_WoodPanel [] c=(-2.59,-1.80,5.86) s=(0.03,2.80,1.60) mesh=exam_room.fbx n=0
  Window_Frame [] c=(-1.65,-1.60,3.78) s=(1.70,1.50,0.06) mesh=exam_room.fbx n=0
  Window_Glass [] c=(-1.65,-1.60,3.79) s=(1.60,1.40,0.01) mesh=exam_room.fbx n=0
  Window_Mullion [] c=(-1.65,-1.60,3.80) s=(0.04,1.40,0.03) mesh=exam_room.fbx n=0
  Window_Outside [] c=(-1.65,-1.60,3.76) s=(1.60,1.40,0.01) mesh=exam_room.fbx n=0
  Window_Sill [] c=(-1.65,-2.35,3.86) s=(1.75,0.04,0.18) mesh=exam_room.fbx n=0
  XRay_Film [] c=(0.95,-1.28,4.04) s=(0.46,0.54,0.00) mesh=exam_room.fbx n=0
  XRay_Viewer_Frame [] c=(0.95,-1.28,4.03) s=(0.50,0.58,0.02) mesh=exam_room.fbx n=0
Medical_Equipment [] c=(0.02,-2.15,6.53) s=(5.10,2.10,3.03) n=3
  Station_1_Weight_Height [] c=(2.29,-2.15,7.52) s=(0.56,2.10,1.05) n=2
    Stadiometer [] c=(2.33,-2.15,7.16) s=(0.48,2.10,0.33) n=29
      Stadio_FootPlate [] c=(2.29,-3.19,7.16) s=(0.40,0.02,0.33) mesh=02_Stadiometer.fbx n=0
      Stadio_HeadBoard [] c=(2.33,-1.47,7.16) s=(0.28,0.02,0.06) mesh=02_Stadiometer.fbx n=0
      Stadio_Pointer [] c=(2.46,-1.48,7.16) s=(0.00,0.00,0.03) mesh=02_Stadiometer.fbx n=0
      Stadio_ReadWindow [] c=(2.46,-1.48,7.16) s=(0.00,0.02,0.04) mesh=02_Stadiometer.fbx n=0
      Stadio_RearFoot [] c=(2.54,-3.18,7.16) s=(0.06,0.03,0.30) mesh=02_Stadiometer.fbx n=0
      Stadio_Rod [] c=(2.49,-2.14,7.16) s=(0.03,2.05,0.05) mesh=02_Stadiometer.fbx n=0
      Stadio_ScaleStrip [] c=(2.47,-2.14,7.16) s=(0.00,1.95,0.02) mesh=02_Stadiometer.fbx n=0
      Stadio_Slider [] c=(2.49,-1.48,7.16) s=(0.06,0.07,0.07) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_0 [] c=(2.47,-3.10,7.16) s=(0.00,0.00,0.02) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_1 [] c=(2.47,-3.00,7.16) s=(0.00,0.00,0.01) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_2 [] c=(2.47,-2.90,7.16) s=(0.00,0.00,0.01) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_3 [] c=(2.47,-2.80,7.16) s=(0.00,0.00,0.01) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_4 [] c=(2.47,-2.70,7.16) s=(0.00,0.00,0.01) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_5 [] c=(2.47,-2.60,7.16) s=(0.00,0.00,0.02) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_6 [] c=(2.47,-2.50,7.16) s=(0.00,0.00,0.01) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_7 [] c=(2.47,-2.40,7.16) s=(0.00,0.00,0.01) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_8 [] c=(2.47,-2.30,7.16) s=(0.00,0.00,0.01) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_9 [] c=(2.47,-2.20,7.16) s=(0.00,0.00,0.01) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_10 [] c=(2.47,-2.10,7.16) s=(0.00,0.00,0.02) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_11 [] c=(2.47,-2.00,7.16) s=(0.00,0.00,0.01) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_12 [] c=(2.47,-1.90,7.16) s=(0.00,0.00,0.01) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_13 [] c=(2.47,-1.80,7.16) s=(0.00,0.00,0.01) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_14 [] c=(2.47,-1.70,7.16) s=(0.00,0.00,0.01) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_15 [] c=(2.47,-1.60,7.16) s=(0.00,0.00,0.02) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_16 [] c=(2.47,-1.50,7.16) s=(0.00,0.00,0.01) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_17 [] c=(2.47,-1.40,7.16) s=(0.00,0.00,0.01) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_18 [] c=(2.47,-1.30,7.16) s=(0.00,0.00,0.01) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_19 [] c=(2.47,-1.20,7.16) s=(0.00,0.00,0.01) mesh=02_Stadiometer.fbx n=0
      Stadio_Tick_20 [] c=(2.47,-1.10,7.16) s=(0.00,0.00,0.02) mesh=02_Stadiometer.fbx n=0
    Digital_Scale [] c=(2.28,-3.17,7.81) s=(0.54,0.06,0.47) n=12
      Scale_Base [] c=(2.31,-3.17,7.81) s=(0.47,0.04,0.47) mesh=01_Digital_Scale.fbx n=0
      Scale_ButtonRing [] c=(2.18,-3.14,7.81) s=(0.05,0.00,0.05) mesh=01_Digital_Scale.fbx n=0
      Scale_DisplayPanel [] c=(2.05,-3.16,7.81) s=(0.07,0.00,0.28) mesh=01_Digital_Scale.fbx n=0
      Scale_DisplayPod [] c=(2.05,-3.18,7.81) s=(0.07,0.03,0.30) mesh=01_Digital_Scale.fbx n=0
      Scale_Foot_1 [] c=(2.51,-3.19,7.61) s=(0.03,0.01,0.03) mesh=01_Digital_Scale.fbx n=0
      Scale_Foot_2 [] c=(2.51,-3.19,8.01) s=(0.03,0.01,0.03) mesh=01_Digital_Scale.fbx n=0
      Scale_Foot_3 [] c=(2.11,-3.19,7.61) s=(0.03,0.01,0.03) mesh=01_Digital_Scale.fbx n=0
      Scale_Foot_4 [] c=(2.11,-3.19,8.01) s=(0.03,0.01,0.03) mesh=01_Digital_Scale.fbx n=0
      Scale_LevelButton [] c=(2.18,-3.14,7.81) s=(0.04,0.00,0.04) mesh=01_Digital_Scale.fbx n=0
      Scale_PodNeck [] c=(2.08,-3.19,7.81) s=(0.02,0.01,0.20) mesh=01_Digital_Scale.fbx n=0
      Scale_RubberMat [] c=(2.32,-3.15,7.81) s=(0.41,0.00,0.40) mesh=01_Digital_Scale.fbx n=0
      Scale_SideSwitch [] c=(2.05,-3.18,7.96) s=(0.02,0.01,0.01) mesh=01_Digital_Scale.fbx n=0
  Station_2_BP_EMR_Desk [] c=(0.43,-2.36,5.30) s=(1.50,0.18,0.57) n=2
    BP_Monitor_Cuffs [] c=(-0.05,-2.36,5.38) s=(0.54,0.18,0.40) n=28
      BP_AirPort [] c=(-0.17,-2.40,5.27) s=(0.02,0.02,0.02) mesh=03_BP_Monitor_Cuffs.fbx n=0
      BP_Body [] c=(-0.07,-2.37,5.25) s=(0.20,0.16,0.14) mesh=03_BP_Monitor_Cuffs.fbx n=0
      BP_Btn_Power [] c=(-0.01,-2.41,5.32) s=(0.01,0.01,0.01) mesh=03_BP_Monitor_Cuffs.fbx n=0
      BP_Btn_Start [] c=(-0.11,-2.41,5.32) s=(0.02,0.02,0.01) mesh=03_BP_Monitor_Cuffs.fbx n=0
      BP_Btn_Stop [] c=(-0.08,-2.41,5.32) s=(0.02,0.02,0.01) mesh=03_BP_Monitor_Cuffs.fbx n=0
      BP_FrontPanel [] c=(-0.07,-2.35,5.32) s=(0.17,0.10,0.00) mesh=03_BP_Monitor_Cuffs.fbx n=0
      BP_Handle [] c=(-0.07,-2.27,5.22) s=(0.12,0.01,0.02) mesh=03_BP_Monitor_Cuffs.fbx n=0
      BP_Handle_L [] c=(-0.01,-2.28,5.22) s=(0.01,0.02,0.02) mesh=03_BP_Monitor_Cuffs.fbx n=0
      BP_Handle_R [] c=(-0.13,-2.28,5.22) s=(0.01,0.02,0.02) mesh=03_BP_Monitor_Cuffs.fbx n=0
      BP_Hose [] c=(-0.20,-2.41,5.37) s=(0.15,0.04,0.21) mesh=03_BP_Monitor_Cuffs.fbx n=0
      BP_Labels [] c=(-0.02,-2.33,5.32) s=(0.01,0.01,0.00) mesh=03_BP_Monitor_Cuffs.fbx n=0
      BP_LCD [] c=(-0.07,-2.34,5.32) s=(0.13,0.07,0.00) mesh=03_BP_Monitor_Cuffs.fbx n=0
      BP_LED [] c=(-0.04,-2.41,5.32) s=(0.01,0.01,0.00) mesh=03_BP_Monitor_Cuffs.fbx n=0
      BP_Text_DIA [] c=(-0.06,-2.35,5.32) s=(0.02,0.01,0.00) mesh=03_BP_Monitor_Cuffs.fbx n=0
      BP_Text_PUL [] c=(-0.12,-2.36,5.32) s=(0.01,0.01,0.00) mesh=03_BP_Monitor_Cuffs.fbx n=0
      BP_Text_SYS [] c=(-0.06,-2.32,5.32) s=(0.03,0.02,0.00) mesh=03_BP_Monitor_Cuffs.fbx n=0
      Cuff_L [] c=(-0.05,-2.42,5.50) s=(0.46,0.01,0.15) mesh=03_BP_Monitor_Cuffs.fbx n=0
      Cuff_L_Ring [] c=(-0.26,-2.42,5.49) s=(0.01,0.01,0.08) mesh=03_BP_Monitor_Cuffs.fbx n=0
      Cuff_L_Tag [] c=(0.13,-2.41,5.51) s=(0.05,0.00,0.03) mesh=03_BP_Monitor_Cuffs.fbx n=0
      Cuff_M [] c=(-0.05,-2.43,5.49) s=(0.38,0.01,0.14) mesh=03_BP_Monitor_Cuffs.fbx n=0
      Cuff_M_Ring [] c=(-0.22,-2.43,5.49) s=(0.01,0.01,0.08) mesh=03_BP_Monitor_Cuffs.fbx n=0
      Cuff_M_Tag [] c=(0.09,-2.43,5.50) s=(0.05,0.00,0.03) mesh=03_BP_Monitor_Cuffs.fbx n=0
      Cuff_S [] c=(-0.05,-2.44,5.49) s=(0.30,0.01,0.13) mesh=03_BP_Monitor_Cuffs.fbx n=0
      Cuff_S_Ring [] c=(-0.18,-2.44,5.49) s=(0.01,0.01,0.08) mesh=03_BP_Monitor_Cuffs.fbx n=0
      Cuff_S_Tag [] c=(0.05,-2.44,5.50) s=(0.05,0.00,0.03) mesh=03_BP_Monitor_Cuffs.fbx n=0
      Cuff_XL [] c=(-0.05,-2.41,5.50) s=(0.54,0.01,0.16) mesh=03_BP_Monitor_Cuffs.fbx n=0
      Cuff_XL_Ring [] c=(-0.30,-2.41,5.49) s=(0.01,0.01,0.08) mesh=03_BP_Monitor_Cuffs.fbx n=0
      Cuff_XL_Tag [] c=(0.17,-2.40,5.51) s=(0.05,0.00,0.03) mesh=03_BP_Monitor_Cuffs.fbx n=0
    07_EMR_Tablet_BMI [] c=(1.05,-2.37,5.08) s=(0.26,0.15,0.13) n=11
      BMI_Header [] c=(1.05,-2.32,5.08) s=(0.12,0.01,0.00) mesh=06_07_EMR_Tablet_BMI.fbx n=0
      BMI_HeaderBar [] c=(1.05,-2.32,5.08) s=(0.23,0.02,0.01) mesh=06_07_EMR_Tablet_BMI.fbx n=0
      BMI_Result [] c=(1.11,-2.36,5.06) s=(0.07,0.01,0.01) mesh=06_07_EMR_Tablet_BMI.fbx n=0
      BMI_SaveButton [] c=(1.12,-2.41,5.03) s=(0.06,0.01,0.01) mesh=06_07_EMR_Tablet_BMI.fbx n=0
      BMI_SaveText [] c=(1.12,-2.41,5.03) s=(0.02,0.00,0.00) mesh=06_07_EMR_Tablet_BMI.fbx n=0
      BMI_Unit [] c=(1.11,-2.39,5.04) s=(0.05,0.01,0.00) mesh=06_07_EMR_Tablet_BMI.fbx n=0
      BMI_Values [] c=(1.00,-2.37,5.06) s=(0.07,0.02,0.01) mesh=06_07_EMR_Tablet_BMI.fbx n=0
      Tablet_Body [] c=(1.05,-2.37,5.06) s=(0.26,0.15,0.09) mesh=06_07_EMR_Tablet_BMI.fbx n=0
      Tablet_Camera [] c=(1.05,-2.30,5.09) s=(0.00,0.00,0.00) mesh=06_07_EMR_Tablet_BMI.fbx n=0
      Tablet_Screen [] c=(1.05,-2.37,5.05) s=(0.23,0.12,0.07) mesh=06_07_EMR_Tablet_BMI.fbx n=0
      Tablet_Stand [] c=(1.05,-2.41,5.12) s=(0.12,0.08,0.06) mesh=06_07_EMR_Tablet_BMI.fbx n=0
  Station_3_Blood_Draw [] c=(-2.18,-2.69,6.33) s=(0.70,1.01,1.94) n=5
    Exam_Table [] c=(-2.18,-2.81,6.11) s=(0.70,0.77,1.50) n=6
      Table_Leg_1 [] c=(-1.87,-2.83,5.40) s=(0.04,0.73,0.03) mesh=00_Exam_Table.fbx n=0
      Table_Leg_2 [] c=(-1.87,-2.83,6.82) s=(0.04,0.73,0.03) mesh=00_Exam_Table.fbx n=0
      Table_Leg_3 [] c=(-2.49,-2.83,5.40) s=(0.04,0.73,0.03) mesh=00_Exam_Table.fbx n=0
      Table_Leg_4 [] c=(-2.49,-2.83,6.82) s=(0.04,0.73,0.03) mesh=00_Exam_Table.fbx n=0
      Table_Shelf [] c=(-2.18,-3.02,6.11) s=(0.64,0.02,1.45) mesh=00_Exam_Table.fbx n=0
      Table_Top [] c=(-2.18,-2.45,6.11) s=(0.70,0.04,1.50) mesh=00_Exam_Table.fbx n=0
    Blood_Collection_Set [] c=(-2.15,-2.36,5.71) s=(0.60,0.13,0.38) n=51
      Alcohol_Swab_1 [] c=(-2.34,-2.42,5.85) s=(0.05,0.00,0.05) mesh=04_Blood_Collection_Set.fbx n=0
      Alcohol_Swab_2 [] c=(-2.34,-2.41,5.85) s=(0.06,0.00,0.06) mesh=04_Blood_Collection_Set.fbx n=0
      Alcohol_Swab_3 [] c=(-2.34,-2.41,5.85) s=(0.06,0.00,0.06) mesh=04_Blood_Collection_Set.fbx n=0
      Butterfly_Body [] c=(-2.29,-2.41,5.64) s=(0.01,0.01,0.03) mesh=04_Blood_Collection_Set.fbx n=0
      Butterfly_Cap [] c=(-2.29,-2.41,5.61) s=(0.00,0.00,0.03) mesh=04_Blood_Collection_Set.fbx n=0
      Butterfly_Luer [] c=(-2.28,-2.41,5.84) s=(0.01,0.01,0.02) mesh=04_Blood_Collection_Set.fbx n=0
      Butterfly_Needle [] c=(-2.29,-2.41,5.61) s=(0.00,0.00,0.03) mesh=04_Blood_Collection_Set.fbx n=0
      Butterfly_Tubing [] c=(-2.28,-2.42,5.74) s=(0.05,0.01,0.18) mesh=04_Blood_Collection_Set.fbx n=0
      Butterfly_Wing_L [] c=(-2.30,-2.42,5.64) s=(0.02,0.00,0.02) mesh=04_Blood_Collection_Set.fbx n=0
      Butterfly_Wing_R [] c=(-2.28,-2.42,5.64) s=(0.02,0.00,0.02) mesh=04_Blood_Collection_Set.fbx n=0
      Glove_1_Cuff [] c=(-1.88,-2.42,5.56) s=(0.06,0.01,0.07) mesh=04_Blood_Collection_Set.fbx n=0
      Glove_1_Finger_1 [] c=(-2.04,-2.42,5.53) s=(0.07,0.02,0.02) mesh=04_Blood_Collection_Set.fbx n=0
      Glove_1_Finger_2 [] c=(-2.04,-2.42,5.55) s=(0.08,0.02,0.02) mesh=04_Blood_Collection_Set.fbx n=0
      Glove_1_Finger_3 [] c=(-2.04,-2.42,5.57) s=(0.07,0.02,0.02) mesh=04_Blood_Collection_Set.fbx n=0
      Glove_1_Finger_4 [] c=(-2.03,-2.42,5.58) s=(0.06,0.02,0.02) mesh=04_Blood_Collection_Set.fbx n=0
      Glove_1_Palm [] c=(-1.96,-2.42,5.56) s=(0.09,0.01,0.07) mesh=04_Blood_Collection_Set.fbx n=0
      Glove_1_Thumb [] c=(-1.96,-2.42,5.61) s=(0.05,0.02,0.05) mesh=04_Blood_Collection_Set.fbx n=0
      Glove_2_Cuff [] c=(-1.88,-2.42,5.66) s=(0.06,0.01,0.07) mesh=04_Blood_Collection_Set.fbx n=0
      Glove_2_Finger_1 [] c=(-2.04,-2.42,5.63) s=(0.07,0.02,0.02) mesh=04_Blood_Collection_Set.fbx n=0
      Glove_2_Finger_2 [] c=(-2.04,-2.42,5.65) s=(0.08,0.02,0.02) mesh=04_Blood_Collection_Set.fbx n=0
      Glove_2_Finger_3 [] c=(-2.04,-2.42,5.67) s=(0.07,0.02,0.02) mesh=04_Blood_Collection_Set.fbx n=0
      Glove_2_Finger_4 [] c=(-2.03,-2.42,5.68) s=(0.06,0.02,0.02) mesh=04_Blood_Collection_Set.fbx n=0
      Glove_2_Palm [] c=(-1.96,-2.42,5.66) s=(0.09,0.01,0.07) mesh=04_Blood_Collection_Set.fbx n=0
      Glove_2_Thumb [] c=(-1.96,-2.42,5.71) s=(0.05,0.02,0.05) mesh=04_Blood_Collection_Set.fbx n=0
      Holder_Barrel [] c=(-2.37,-2.41,5.68) s=(0.02,0.02,0.06) mesh=04_Blood_Collection_Set.fbx n=0
      Holder_Flange [] c=(-2.37,-2.41,5.71) s=(0.04,0.04,0.00) mesh=04_Blood_Collection_Set.fbx n=0
      Holder_Hub [] c=(-2.37,-2.41,5.64) s=(0.01,0.01,0.01) mesh=04_Blood_Collection_Set.fbx n=0
      Patient_Label_Sheet [] c=(-2.41,-2.42,5.63) s=(0.04,0.00,0.06) mesh=04_Blood_Collection_Set.fbx n=0
      Tourniquet [] c=(-2.25,-2.41,5.72) s=(0.03,0.00,0.26) mesh=04_Blood_Collection_Set.fbx n=0
      Tray_Base [] c=(-2.34,-2.42,5.74) s=(0.22,0.01,0.32) mesh=04_Blood_Collection_Set.fbx n=0
      Tray_Wall_B [] c=(-2.44,-2.40,5.74) s=(0.01,0.04,0.32) mesh=04_Blood_Collection_Set.fbx n=0
      Tray_Wall_F [] c=(-2.23,-2.40,5.74) s=(0.01,0.04,0.32) mesh=04_Blood_Collection_Set.fbx n=0
      Tray_Wall_L [] c=(-2.34,-2.40,5.58) s=(0.22,0.04,0.01) mesh=04_Blood_Collection_Set.fbx n=0
      Tray_Wall_R [] c=(-2.34,-2.40,5.90) s=(0.22,0.04,0.01) mesh=04_Blood_Collection_Set.fbx n=0
      Tube_1 [] c=(-2.40,-2.36,5.76) s=(0.01,0.10,0.01) mesh=04_Blood_Collection_Set.fbx n=0
      Tube_1_Blood [] c=(-2.40,-2.38,5.76) s=(0.01,0.05,0.01) mesh=04_Blood_Collection_Set.fbx n=0
      Tube_1_Cap [] c=(-2.40,-2.31,5.76) s=(0.02,0.02,0.01) mesh=04_Blood_Collection_Set.fbx n=0
      Tube_1_Label [] c=(-2.39,-2.35,5.76) s=(0.00,0.03,0.01) mesh=04_Blood_Collection_Set.fbx n=0
      Tube_2 [] c=(-2.40,-2.36,5.79) s=(0.01,0.10,0.01) mesh=04_Blood_Collection_Set.fbx n=0
      Tube_2_Blood [] c=(-2.40,-2.38,5.79) s=(0.01,0.05,0.01) mesh=04_Blood_Collection_Set.fbx n=0
      Tube_2_Cap [] c=(-2.40,-2.31,5.79) s=(0.02,0.02,0.01) mesh=04_Blood_Collection_Set.fbx n=0
      Tube_2_Label [] c=(-2.39,-2.35,5.79) s=(0.00,0.03,0.01) mesh=04_Blood_Collection_Set.fbx n=0
      Tube_3 [] c=(-2.40,-2.36,5.82) s=(0.01,0.10,0.01) mesh=04_Blood_Collection_Set.fbx n=0
      Tube_3_Blood [] c=(-2.40,-2.38,5.82) s=(0.01,0.05,0.01) mesh=04_Blood_Collection_Set.fbx n=0
      Tube_3_Cap [] c=(-2.40,-2.31,5.82) s=(0.02,0.02,0.01) mesh=04_Blood_Collection_Set.fbx n=0
      Tube_3_Label [] c=(-2.39,-2.35,5.82) s=(0.00,0.03,0.01) mesh=04_Blood_Collection_Set.fbx n=0
      Tube_4 [] c=(-2.40,-2.36,5.85) s=(0.01,0.10,0.01) mesh=04_Blood_Collection_Set.fbx n=0
      Tube_4_Blood [] c=(-2.40,-2.38,5.85) s=(0.01,0.05,0.01) mesh=04_Blood_Collection_Set.fbx n=0
      Tube_4_Cap [] c=(-2.40,-2.31,5.85) s=(0.02,0.02,0.01) mesh=04_Blood_Collection_Set.fbx n=0
      Tube_4_Label [] c=(-2.39,-2.35,5.85) s=(0.00,0.03,0.01) mesh=04_Blood_Collection_Set.fbx n=0
      Tube_Rack [] c=(-2.40,-2.39,5.81) s=(0.04,0.05,0.13) mesh=04_Blood_Collection_Set.fbx n=0
    Blood_Analyzer [] c=(-2.20,-2.32,6.31) s=(0.30,0.21,0.30) n=11
      Analyzer_Battery [] c=(-2.26,-2.39,6.42) s=(0.14,0.08,0.08) mesh=05_Blood_Analyzer.fbx n=0
      Analyzer_Body [] c=(-2.21,-2.33,6.26) s=(0.28,0.20,0.19) mesh=05_Blood_Analyzer.fbx n=0
      Analyzer_Cartridge [] c=(-2.09,-2.41,6.40) s=(0.07,0.02,0.02) mesh=05_Blood_Analyzer.fbx n=0
      Analyzer_Cartridge_Label [] c=(-2.09,-2.40,6.40) s=(0.04,0.00,0.02) mesh=05_Blood_Analyzer.fbx n=0
      Analyzer_CartridgeSlot [] c=(-2.07,-2.37,6.26) s=(0.00,0.03,0.06) mesh=05_Blood_Analyzer.fbx n=0
      Analyzer_Lid [] c=(-2.16,-2.36,6.26) s=(0.02,0.06,0.10) mesh=05_Blood_Analyzer.fbx n=0
      Analyzer_PowerLED [] c=(-2.07,-2.40,6.32) s=(0.00,0.01,0.01) mesh=05_Blood_Analyzer.fbx n=0
      Analyzer_Screen [] c=(-2.07,-2.27,6.26) s=(0.03,0.08,0.13) mesh=05_Blood_Analyzer.fbx n=0
      Analyzer_Screen_Bezel [] c=(-2.08,-2.28,6.26) s=(0.05,0.10,0.15) mesh=05_Blood_Analyzer.fbx n=0
      Analyzer_Text [] c=(-2.06,-2.27,6.26) s=(0.00,0.01,0.07) mesh=05_Blood_Analyzer.fbx n=0
      Analyzer_TopShell [] c=(-2.23,-2.22,6.26) s=(0.22,0.02,0.17) mesh=05_Blood_Analyzer.fbx n=0
    Sharps_Container [] c=(-2.30,-2.31,6.68) s=(0.17,0.24,0.17) n=7
      Sharps_Body [] c=(-2.30,-2.33,6.68) s=(0.17,0.20,0.17) mesh=08a_Sharps_Container.fbx n=0
      Sharps_FillLine [] c=(-2.22,-2.26,6.68) s=(0.00,0.00,0.12) mesh=08a_Sharps_Container.fbx n=0
      Sharps_Flap [] c=(-2.34,-2.19,6.68) s=(0.02,0.01,0.05) mesh=08a_Sharps_Container.fbx n=0
      Sharps_Label [] c=(-2.22,-2.33,6.68) s=(0.01,0.08,0.07) mesh=08a_Sharps_Container.fbx n=0
      Sharps_Lid [] c=(-2.30,-2.22,6.68) s=(0.16,0.03,0.16) mesh=08a_Sharps_Container.fbx n=0
      Sharps_LidTop [] c=(-2.30,-2.20,6.68) s=(0.14,0.01,0.14) mesh=08a_Sharps_Container.fbx n=0
      Sharps_Opening [] c=(-2.28,-2.19,6.68) s=(0.03,0.00,0.05) mesh=08a_Sharps_Container.fbx n=0
    Medical_Waste_Bin [] c=(-2.28,-2.96,7.14) s=(0.37,0.47,0.31) n=7
      WasteBin_BagRim [] c=(-2.30,-2.76,7.14) s=(0.29,0.00,0.29) mesh=08b_Medical_Waste_Bin.fbx n=0
      WasteBin_Body [] c=(-2.30,-2.98,7.14) s=(0.30,0.44,0.30) mesh=08b_Medical_Waste_Bin.fbx n=0
      WasteBin_Label [] c=(-2.15,-2.92,7.14) s=(0.00,0.12,0.14) mesh=08b_Medical_Waste_Bin.fbx n=0
      WasteBin_LabelText [] c=(-2.14,-2.92,7.14) s=(0.00,0.05,0.11) mesh=08b_Medical_Waste_Bin.fbx n=0
      WasteBin_Lid [] c=(-2.30,-2.74,7.14) s=(0.31,0.03,0.31) mesh=08b_Medical_Waste_Bin.fbx n=0
      WasteBin_LidHinge [] c=(-2.45,-2.76,7.14) s=(0.02,0.02,0.20) mesh=08b_Medical_Waste_Bin.fbx n=0
      WasteBin_Pedal [] c=(-2.13,-3.17,7.14) s=(0.06,0.02,0.12) mesh=08b_Medical_Waste_Bin.fbx n=0
Lighting_Rig [] c=(0.00,-0.42,6.16) s=(3.32,0.02,2.92) n=5
  Ceiling_Panels [] c=(0.00,-0.42,6.16) s=(3.32,0.02,2.92) n=8
    CeilingPanel_1 [] c=(1.35,-0.42,7.31) s=(0.62,0.02,0.62) mesh=unity default resources n=0
    AreaLight_1 [Light] n=0
    CeilingPanel_2 [] c=(-1.35,-0.42,7.31) s=(0.62,0.02,0.62) mesh=unity default resources n=0
    AreaLight_2 [Light] n=0
    CeilingPanel_3 [] c=(1.35,-0.42,5.01) s=(0.62,0.02,0.62) mesh=unity default resources n=0
    AreaLight_3 [Light] n=0
    CeilingPanel_4 [] c=(-1.35,-0.42,5.01) s=(0.62,0.02,0.62) mesh=unity default resources n=0
    AreaLight_4 [Light] n=0
  Task_Lights [] n=3
    Task_Desk_BP [Light] n=0
    Task_BloodDraw_Table [Light] n=0
    Task_Weight_Height [Light] n=0
  ReflectionProbe_Room [ReflectionProbe] n=0
  LightProbes_Room [LightProbeGroup] n=0
  Realtime_Fill [] n=2
    Fill_Point [Light] n=0
    Fill_Point [Light] n=0
ExamRoom_FloorCollider [BoxCollider] n=0
NextPanel [Canvas,CanvasScaler,GraphicRaycaster,CanvasFollowCamera] n=2
  Background_Image [CanvasRenderer,Image] n=0
  Tutorial_Panel [CanvasRenderer,Image] n=2
    Title_Text [ThaiTextNurse,CanvasRenderer,TextMeshProUGUI] n=0
    Btn_Start [CanvasRenderer,Image,Button] n=1
