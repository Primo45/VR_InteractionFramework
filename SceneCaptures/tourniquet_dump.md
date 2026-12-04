# Tourniquet dump

scene: Assets/_Scenes/Scene_04_PhysicalExam.unity

## Medical_Equipment/Station_3_Blood_Draw/Blood_Collection_Set/Tool_Tourniquet  active True layer Grabbable pos (2.249, -2.432, 8.123) rot (0, 90, 0) lossy (1.000, 1.000, 1.000)
  - Transform
  - BoxCollider center (0.243, 0.010, 0.091) size (0.065, 0.042, 0.290) trigger False enabled True world (0.065, 0.042, 0.290)
  - Rigidbody kinematic True gravity False
  - Grabbable enabled True grabButton Inherit grabPhysics Kinematic grabMechanic Precise remote True remoteDist 1.5
  - BloodTool tool tourniquet reach 0.17 tip 0.012 enabled True
  - GrabGlow

## Medical_Equipment/Station_3_Blood_Draw/Blood_Collection_Set/Tool_Tourniquet/Tourniquet  active True layer Default pos (2.340, -2.422, 7.880) rot (270, 0, 0) lossy (1.000, 1.000, 1.000)
  - Transform
  - MeshFilter mesh Tourniquet (0.260, 0.025, 0.002)
  - MeshRenderer bounds (0.260, 0.002, 0.025) mat Med_ButtonBlue

## ExamStations/Tourniquet_OnArm  active True layer Default pos (0.000, 0.000, 0.000) rot (0, 0, 0) lossy (0.100, 0.070, 0.100)
  - Transform
  - MeshFilter mesh Cylinder (1.000, 2.000, 1.000)
  - MeshRenderer bounds (0.100, 0.140, 0.100) mat Tourniquet

## ExamStations/Station3_Blood_Panel/Glow_Btn_Tourniquet  active False layer UI pos (1.523, -1.303, 4.646) rot (0, 150, 0) lossy (0.001, 0.001, 0.001)
  - RectTransform
  - CanvasRenderer
  - Image

## ExamStations/Station3_Blood_Panel/Btn_Tourniquet  active False layer UI pos (1.512, -1.316, 4.640) rot (0, 150, 0) lossy (0.001, 0.001, 0.001)
  - RectTransform
  - CanvasRenderer
  - Image
  - Button
  - VRPokeButton

## controller.tourniquetVisual = ExamStations/Tourniquet_OnArm
  - Transform
  - MeshFilter
  - MeshRenderer mat Tourniquet

reference grabbable XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/CenterEyeAnchor/HeadInventorySlot layer Ignore Raycast button Grip physics None remote False

reference grabbable XR Rig Advanced/Inventory/AmmoDispenser/AmmoHolster layer Ignore Raycast button Grip physics PhysicsJoint remote False

reference grabbable XR Rig Advanced/Inventory/HolsterLeft layer Ignore Raycast button Grip physics None remote False

reference grabbable XR Rig Advanced/Inventory/HolsterRight layer Ignore Raycast button Grip physics None remote False

reference grabbable XR Rig Advanced/Inventory/LeftShoulder layer Ignore Raycast button Grip physics None remote False

reference grabbable XR Rig Advanced/Inventory/RightShoulder layer Ignore Raycast button Grip physics None remote False
grabber XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/Grabber
grabber XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/RightHandAnchor/RightControllerAnchor/RightController/ModelsRight/RightPhysicalHand/Grabber
grabber XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/LeftPhysicalHand/Grabber
grabber XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/RightHandAnchor/RightControllerAnchor/RightController/Grabber
