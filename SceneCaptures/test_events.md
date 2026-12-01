
## Scene_00_Launcher
- component HandModelSelector on XR Rig Advanced/PlayerController active=True
- XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/CenterEyeAnchor/HeadInventorySlot [GrabAction.OnGrabEvent] -> SnapZone(HeadInventorySlot).GrabEquipped  active=True
- XR Rig Advanced/Inventory/AmmoDispenser/AmmoHolster [GrabAction.OnGrabEvent] -> AmmoDispenser(AmmoDispenser).GrabAmmo  active=True
- XR Rig Advanced/Inventory/HolsterLeft [GrabAction.OnGrabEvent] -> SnapZone(HolsterLeft).GrabEquipped  active=True
- XR Rig Advanced/Inventory/HolsterRight [GrabAction.OnGrabEvent] -> SnapZone(HolsterRight).GrabEquipped  active=True
- XR Rig Advanced/Inventory/LeftShoulder [GrabAction.OnGrabEvent] -> SnapZone(LeftShoulder).GrabEquipped  active=True
- XR Rig Advanced/Inventory/RightShoulder [GrabAction.OnGrabEvent] -> SnapZone(RightShoulder).GrabEquipped  active=True
- Canvas/Login_Panel/Btn_Login [Button.m_OnClick] -> SceneLoader(SceneManager).GoToLogin  active=True
- Canvas/Login_Panel/Btn_GoRegister [Button.m_OnClick] -> SceneLoader(SceneManager).GoToRegister  active=True
- component SceneLoader on SceneManager active=True

## Scene_01_Login
- Canvas/Btn_Submit [Button.m_OnClick] -> SceneLoader(SceneManager).LoadSceneByName("Scene_03_Tutorial")  active=True
- Canvas/Btn_Back [Button.m_OnClick] -> SceneLoader(SceneManager).LoadSceneByName("Scene_00_Launcher")  active=True
- component SceneLoader on SceneManager active=True
- component HandModelSelector on XR Rig Advanced/PlayerController active=True
- XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/CenterEyeAnchor/HeadInventorySlot [GrabAction.OnGrabEvent] -> SnapZone(HeadInventorySlot).GrabEquipped  active=True
- XR Rig Advanced/Inventory/AmmoDispenser/AmmoHolster [GrabAction.OnGrabEvent] -> AmmoDispenser(AmmoDispenser).GrabAmmo  active=True
- XR Rig Advanced/Inventory/HolsterLeft [GrabAction.OnGrabEvent] -> SnapZone(HolsterLeft).GrabEquipped  active=True
- XR Rig Advanced/Inventory/HolsterRight [GrabAction.OnGrabEvent] -> SnapZone(HolsterRight).GrabEquipped  active=True
- XR Rig Advanced/Inventory/LeftShoulder [GrabAction.OnGrabEvent] -> SnapZone(LeftShoulder).GrabEquipped  active=True
- XR Rig Advanced/Inventory/RightShoulder [GrabAction.OnGrabEvent] -> SnapZone(RightShoulder).GrabEquipped  active=True

## Scene_02_Register
- component HandModelSelector on XR Rig Advanced/PlayerController active=True
- XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/CenterEyeAnchor/HeadInventorySlot [GrabAction.OnGrabEvent] -> SnapZone(HeadInventorySlot).GrabEquipped  active=True
- XR Rig Advanced/Inventory/AmmoDispenser/AmmoHolster [GrabAction.OnGrabEvent] -> AmmoDispenser(AmmoDispenser).GrabAmmo  active=True
- XR Rig Advanced/Inventory/HolsterLeft [GrabAction.OnGrabEvent] -> SnapZone(HolsterLeft).GrabEquipped  active=True
- XR Rig Advanced/Inventory/HolsterRight [GrabAction.OnGrabEvent] -> SnapZone(HolsterRight).GrabEquipped  active=True
- XR Rig Advanced/Inventory/LeftShoulder [GrabAction.OnGrabEvent] -> SnapZone(LeftShoulder).GrabEquipped  active=True
- XR Rig Advanced/Inventory/RightShoulder [GrabAction.OnGrabEvent] -> SnapZone(RightShoulder).GrabEquipped  active=True
- Canvas/Btn_Submit [Button.m_OnClick] -> SceneLoader(SceneManager).LoadSceneByName("Scene_03_Tutorial")  active=True
- Canvas/Btn_Back [Button.m_OnClick] -> SceneLoader(SceneManager).LoadSceneByName("Scene_00_Launcher")  active=True
- component SceneLoader on SceneManager active=True

## Scene_03_Tutorial
- component HandModelSelector on XR Rig Advanced/PlayerController active=True
- XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/CenterEyeAnchor/HeadInventorySlot [GrabAction.OnGrabEvent] -> SnapZone(HeadInventorySlot).GrabEquipped  active=True
- XR Rig Advanced/Inventory/AmmoDispenser/AmmoHolster [GrabAction.OnGrabEvent] -> AmmoDispenser(AmmoDispenser).GrabAmmo  active=True
- XR Rig Advanced/Inventory/HolsterLeft [GrabAction.OnGrabEvent] -> SnapZone(HolsterLeft).GrabEquipped  active=True
- XR Rig Advanced/Inventory/HolsterRight [GrabAction.OnGrabEvent] -> SnapZone(HolsterRight).GrabEquipped  active=True
- XR Rig Advanced/Inventory/LeftShoulder [GrabAction.OnGrabEvent] -> SnapZone(LeftShoulder).GrabEquipped  active=True
- XR Rig Advanced/Inventory/RightShoulder [GrabAction.OnGrabEvent] -> SnapZone(RightShoulder).GrabEquipped  active=True
- Canvas/Tutorial_Panel/Btn_Start [Button.m_OnClick] -> SceneLoader(SceneManager).LoadSceneByName("Scene_04_PhysicalExam")  active=True
- Canvas/Tutorial_Panel/Btn_Back [Button.m_OnClick] -> SceneLoader(SceneManager).LoadSceneByName("Scene_01_Login")  active=False
- component SceneLoader on SceneManager active=True

## Scene_04_PhysicalExam
- component HandModelSelector on XR Rig Advanced/PlayerController active=True
- XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/CenterEyeAnchor/HeadInventorySlot [GrabAction.OnGrabEvent] -> SnapZone(HeadInventorySlot).GrabEquipped  active=True
- XR Rig Advanced/Inventory/AmmoDispenser/AmmoHolster [GrabAction.OnGrabEvent] -> AmmoDispenser(AmmoDispenser).GrabAmmo  active=True
- XR Rig Advanced/Inventory/HolsterLeft [GrabAction.OnGrabEvent] -> SnapZone(HolsterLeft).GrabEquipped  active=True
- XR Rig Advanced/Inventory/HolsterRight [GrabAction.OnGrabEvent] -> SnapZone(HolsterRight).GrabEquipped  active=True
- XR Rig Advanced/Inventory/LeftShoulder [GrabAction.OnGrabEvent] -> SnapZone(LeftShoulder).GrabEquipped  active=True
- XR Rig Advanced/Inventory/RightShoulder [GrabAction.OnGrabEvent] -> SnapZone(RightShoulder).GrabEquipped  active=True
- component SceneLoader on SceneManager active=True

## Scene_05_SelectPingPong
- component HandModelSelector on XR Rig Advanced/PlayerController active=True
- XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/CenterEyeAnchor/HeadInventorySlot [GrabAction.OnGrabEvent] -> SnapZone(HeadInventorySlot).GrabEquipped  active=True
- XR Rig Advanced/Inventory/AmmoDispenser/AmmoHolster [GrabAction.OnGrabEvent] -> AmmoDispenser(AmmoDispenser).GrabAmmo  active=True
- XR Rig Advanced/Inventory/HolsterLeft [GrabAction.OnGrabEvent] -> SnapZone(HolsterLeft).GrabEquipped  active=True
- XR Rig Advanced/Inventory/HolsterRight [GrabAction.OnGrabEvent] -> SnapZone(HolsterRight).GrabEquipped  active=True
- XR Rig Advanced/Inventory/LeftShoulder [GrabAction.OnGrabEvent] -> SnapZone(LeftShoulder).GrabEquipped  active=True
- XR Rig Advanced/Inventory/RightShoulder [GrabAction.OnGrabEvent] -> SnapZone(RightShoulder).GrabEquipped  active=True
- Canvas/Background/Btn_Next [Button.m_OnClick] -> SceneLoader(SceneManager).LoadSceneByName("Scene_06_Result")  active=False
- Canvas/Background/Btn_Back [Button.m_OnClick] -> SceneLoader(SceneManager).LoadSceneByName("Scene_04_PhysicalExam")  active=False
- Canvas/Background/ColorCardGroup/Circle_White [Button.m_OnClick] -> PingPongSelector(SceneManager).PickWhite  active=False
- Canvas/Background/ColorCardGroup/Circle_LightGreen [Button.m_OnClick] -> PingPongSelector(SceneManager).PickLightGreen  active=False
- Canvas/Background/ColorCardGroup/Circle_DarkGreen [Button.m_OnClick] -> PingPongSelector(SceneManager).PickDarkGreen  active=False
- Canvas/Background/ColorCardGroup/Circle_Yellow [Button.m_OnClick] -> PingPongSelector(SceneManager).PickYellow  active=False
- Canvas/Background/ColorCardGroup/Circle_Orange [Button.m_OnClick] -> PingPongSelector(SceneManager).PickOrange  active=False
- Canvas/Background/ColorCardGroup/Circle_Red [Button.m_OnClick] -> PingPongSelector(SceneManager).PickRed  active=False
- Canvas/Background/ColorCardGroup/Circle_Black [Button.m_OnClick] -> PingPongSelector(SceneManager).PickBlack  active=False
- component SceneLoader on SceneManager active=True
- component PingPongSelector on SceneManager active=True
- PingPongTable_Setup/Button_PickAgain/Canvas_PickAgain/Btn_PickAgain [Button.m_OnClick] -> PingPongJarController(Jar_Clear).ResetJar  active=True

## Scene_06_Result
- Canvas/Result_Panel/Btn_Back [Button.m_OnClick] -> SceneLoader(SceneManager).GoToTutorial  active=False
- Canvas/Result_Panel/Btn_start [Button.m_OnClick] -> SceneLoader(SceneManager).GoToTutorial  active=False
- Canvas/Result_Panel/Btn_Exit [Button.m_OnClick] -> SceneLoader(SceneManager).QuitGame  active=False
- component SceneLoader on SceneManager active=True
- component HandModelSelector on XR Rig Advanced/PlayerController active=True
- XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/CenterEyeAnchor/HeadInventorySlot [GrabAction.OnGrabEvent] -> SnapZone(HeadInventorySlot).GrabEquipped  active=True
- XR Rig Advanced/Inventory/AmmoDispenser/AmmoHolster [GrabAction.OnGrabEvent] -> AmmoDispenser(AmmoDispenser).GrabAmmo  active=True
- XR Rig Advanced/Inventory/HolsterLeft [GrabAction.OnGrabEvent] -> SnapZone(HolsterLeft).GrabEquipped  active=True
- XR Rig Advanced/Inventory/HolsterRight [GrabAction.OnGrabEvent] -> SnapZone(HolsterRight).GrabEquipped  active=True
- XR Rig Advanced/Inventory/LeftShoulder [GrabAction.OnGrabEvent] -> SnapZone(LeftShoulder).GrabEquipped  active=True
- XR Rig Advanced/Inventory/RightShoulder [GrabAction.OnGrabEvent] -> SnapZone(RightShoulder).GrabEquipped  active=True
- component ResultCaseController on ResultController active=True
- component CasePatientSwitcher on PatientSpot active=True
