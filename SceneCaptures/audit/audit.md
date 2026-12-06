# Scene 04 room audit

## Controller fields
spawner=CasePatient; nextPanel=NextPanel; scaleSpot=ScaleSpot; stadiometerSpot=StadiometerSpot; bedSeat=BedSeat; bedFeet=BedFeet; headPlate=Stadiometer_HeadPlate; headPlateTopY=-1.195; cuffVisual=BP_Cuff_OnArm; tubeVisual=BloodTube; tourniquetVisual=Tourniquet_OnArm; tubeAtSet=TubeAtSet; tubeAtAnalyzer=TubeAtAnalyzer; arrowAnthro=Arrow_Station_1_Weight_Height; arrowBP=Arrow_BP_Monitor_Cuffs; arrowBlood=Arrow_Blood_Collection_Set; arrowAnalyzer=Arrow_Blood_Analyzer; arrowEMR=Arrow_07_EMR_Tablet_BMI; txtScaleLcd=Text; txtAnthroStatus=Status; btnStepOn=Btn_StepOn; btnHeight=Btn_Height; btnSaveAnthro=Btn_SaveAnthro; btnBackToChair=Btn_BackToChair; btnBackToChairOther=UnityEngine.UI.Button[]; txtBPLcd=Text; txtBPStatus=Status; btnCuffS=Btn_CuffS; btnCuffM=Btn_CuffM; btnCuffL=Btn_CuffL; btnCuffXL=Btn_CuffXL; btnRest=Btn_Rest; btnPosition=Btn_Position; btnWrap=Btn_Wrap; btnStartBP=Btn_StartBP; btnSaveBP=Btn_SaveBP; txtBloodStatus=Status; btnGloves=Btn_Gloves; btnTourniquet=Btn_Tourniquet; btnAlcohol=Btn_Alcohol; btnDraw=Btn_Draw; btnRelease=Btn_Release; btnDispose=Btn_Dispose; btnGoBed=Btn_GoBed; btnLabels=UnityEngine.UI.Button[]; txtLabels=TMPro.TextMeshProUGUI[]; txtAnalyzerLcd=Text; txtAnalyzerStatus=Status; btnLoadTube=Btn_LoadTube; btnTestGlucose=Btn_TestGlucose; btnTestLipid=Btn_TestLipid; btnRunTest=Btn_RunTest; btnSaveBlood=Btn_SaveBlood; txtEMR=EMR; txtTabletBMI=Value; bmiPointer=BMI_Pointer; sharpsPoint=Sharps_Opening; wastePoint=WastePoint; heightSlider=Stadiometer_HeadPlate; tubeTool=BloodTube; cuffTools=BloodTool[]; wipeGuide=WipeGuide; wipeProgress=Progress; wipeTurns=1.5; gloveMaterial=NitrileGlove; alcoholBottleTop=Mouth; needleLaser=NeedleLaser; aimReticle=ArmTargetReticle; aimReticleImage=Ring; cuffHomeMarker=CuffHomeMarker; toolbar=ExamToolbar; panelAnthro=Station1_Panel; panelBP=Station2_BP_Panel; panelBlood=Station3_Blood_Panel; panelAnalyzer=Station4_Analyzer_Panel; panelEMR=Station5_EMR_Panel; anchorAnthro=Anchor_Anthro; anchorBP=BP_Monitor_Cuffs; anchorBlood=Anchor_Blood; anchorAnalyzer=Blood_Analyzer; stationRadius=1.6; analysisPanel=CaseAnalysis; restSeconds=5; rollSeconds=3.4; 

## Anchors / places
- anchorAnthro: ExamStations/Anchor_Anthro (1.73, -2.66, 8.25)
- anchorBP: Medical_Equipment/Station_2_BP_EMR_Desk/BP_Monitor_Cuffs (-2.00, -2.44, 4.70)
- anchorBlood: ExamStations/Anchor_Blood (2.17, -2.30, 6.83)
- anchorAnalyzer: Medical_Equipment/Station_3_Blood_Draw/Blood_Analyzer (2.53, -2.42, 7.38)
- scaleSpot: ExamStations/ScaleSpot (1.41, -3.14, 8.23)
- stadiometerSpot: ExamStations/StadiometerSpot (2.06, -3.20, 8.16)
- bedSeat: ExamStations/BedSeat (1.85, -2.23, 5.68)
- bedFeet: ExamStations/BedFeet (1.50, -3.20, 5.68)
- headPlate: ExamStations/Stadiometer_HeadPlate (2.06, -1.20, 8.16)
- alcoholBottleTop: Medical_Equipment/Station_3_Blood_Draw/Blood_Collection_Set/Alcohol_Bottle/Mouth (2.53, -2.27, 7.68)
- wastePoint: ExamStations/WastePoint (1.95, -2.69, 6.95)
- sharpsPoint: Medical_Equipment/Station_3_Blood_Draw/Sharps_Container/Sharps_Opening (2.61, -2.19, 7.01)
- spawner: seatPoint=SeatPoint; sit=True; sitState=Sit; spawnOnStart=True; driveRound=True; caseLabel=Text; labelRoot=CaseLabel; labelHeight=1.02; labelAsIntro=True; 
  - spawner.seatPoint (-0.62, -2.65, 5.57) rot(0, 275, 0)
  - spawner.labelRoot (-0.62, -1.63, 5.57) rot(0, 95, 0)

## Station panels
- panelAnthro: ExamStations/Station1_Panel pos(0.56, -1.70, 8.57) rot(0, 0, 0) scale0.0009 size (900, 820) [Canvas,CanvasScaler,GraphicRaycaster,VRCanvas,FaceViewer,EndExamButton]
  - FaceViewer on Station1_Panel: maxPitch=12; smooth=6; maxDistance=1.05; pullIn=0.3; 
- panelBP: ExamStations/Station2_BP_Panel pos(-2.66, -1.65, 4.31) rot(0, 157, 0) scale0.0009 size (1000, 1000) [Canvas,CanvasScaler,GraphicRaycaster,VRCanvas,FaceViewer,EndExamButton]
  - FaceViewer on Station2_BP_Panel: maxPitch=12; smooth=6; maxDistance=1.05; pullIn=0.3; 
- panelBlood: ExamStations/Station3_Blood_Panel pos(1.40, -1.60, 4.57) rot(0, 150, 0) scale0.0009 size (1000, 1060) [Canvas,CanvasScaler,GraphicRaycaster,VRCanvas,FaceViewer,EndExamButton]
  - FaceViewer on Station3_Blood_Panel: maxPitch=12; smooth=6; maxDistance=1.05; pullIn=0.3; 
- panelAnalyzer: ExamStations/Station4_Analyzer_Panel pos(2.76, -1.58, 6.71) rot(0, 90, 0) scale0.0009 size (800, 1000) [Canvas,CanvasScaler,GraphicRaycaster,VRCanvas,FaceViewer,EndExamButton]
  - FaceViewer on Station4_Analyzer_Panel: maxPitch=12; smooth=6; maxDistance=1.05; pullIn=0.3; 
- panelEMR: ExamStations/Station5_EMR_Panel pos(-1.32, -1.86, 6.56) rot(0, 63, 0) scale0.0009 size (800, 520) [Canvas,CanvasScaler,GraphicRaycaster,VRCanvas,FaceViewer,EndExamButton]
  - FaceViewer on Station5_EMR_Panel: maxPitch=12; smooth=6; maxDistance=1.05; pullIn=0.3; 

## All FaceViewer / GazeFollowPanel / CanvasFollowCamera in the scene
- FaceViewer ExamStations/Station5_EMR_Panel pos(-1.32, -1.86, 6.56) active True: maxPitch=12; smooth=6; maxDistance=1.05; pullIn=0.3; 
- FaceViewer ExamStations/Station3_Blood_Panel pos(1.40, -1.60, 4.57) active True: maxPitch=12; smooth=6; maxDistance=1.05; pullIn=0.3; 
- GazeFollowPanel HistoryFolder pos(-1.05, -1.85, 4.58) active True: distance=1.3; heightOffset=-0.12; followAngle=40; sideOffset=12; keepClear=SeatPoint; clearAngle=36; smooth=4; follow=True; avoidWalls=True; minDistance=0.45; minZoom=0.7; maxZoom=1.7; zoomStep=0.15; 
- FaceViewer ExamStations/Scale_ControlBox/Scale_ZeroKey pos(1.59, -2.08, 7.83) active True: maxPitch=35; smooth=6; maxDistance=0; pullIn=0; 
- FaceViewer ExamStations/Station4_Analyzer_Panel pos(2.76, -1.58, 6.71) active True: maxPitch=12; smooth=6; maxDistance=1.05; pullIn=0.3; 
- GazeFollowPanel CaseAnalysis pos(-1.29, -1.75, 6.24) active False: distance=1.25; heightOffset=-0.1; followAngle=40; sideOffset=12; keepClear=null; clearAngle=30; smooth=4; follow=True; avoidWalls=True; minDistance=0.45; minZoom=0.7; maxZoom=1.7; zoomStep=0.15; 
- FaceViewer CasePatient/CaseLabel pos(-0.62, -1.63, 5.57) active True: maxPitch=12; smooth=6; maxDistance=0; pullIn=0; 
- FaceViewer ExamStations/Station2_BP_Panel pos(-2.66, -1.65, 4.31) active True: maxPitch=12; smooth=6; maxDistance=1.05; pullIn=0.3; 
- FaceViewer ExamStations/Station1_Panel pos(0.56, -1.70, 8.57) active True: maxPitch=12; smooth=6; maxDistance=1.05; pullIn=0.3; 
- CanvasFollowCamera NextPanel pos(-1.12, -2.22, 5.83) active True: targetCamera=null; followDistance=2; heightOffset=-0.18; positionLerpSpeed=5; rotationLerpSpeed=5; followYawOnly=True; 

## Medical_Equipment
- Medical_Equipment pos(0.00, -2.22, 6.12) rot(0, 0, 0) mesh c(0.15, -2.14, 6.50) s(5.43, 2.10, 4.04) (y -3.20..-1.09) []
  - Station_1_Weight_Height pos(3.10, -2.22, 5.95) rot(0, 270, 0) mesh c(1.70, -2.14, 8.24) s(1.05, 2.10, 0.56) (y -3.20..-1.09) []
    - Stadiometer pos(2.06, -3.20, 8.28) rot(0, 180, 0) mesh c(2.06, -2.14, 8.28) s(0.33, 2.10, 0.48) (y -3.20..-1.09) []
      - Stadio_FootPlate pos(2.06, -3.18, 8.24) rot(270, 180, 0) mesh c(2.06, -3.18, 8.24) s(0.33, 0.02, 0.40) (y -3.20..-3.17) [MeshFilter,MeshRenderer]
      - Stadio_HeadBoard pos(2.06, -1.47, 8.28) rot(270, 180, 0) mesh c(2.06, -1.47, 8.28) s(0.06, 0.02, 0.28) (y -1.47..-1.46) [MeshFilter,MeshRenderer]
      - Stadio_Pointer pos(2.06, -1.48, 8.41) rot(270, 180, 0) mesh c(2.06, -1.48, 8.41) s(0.03, 0.00, 0.00) (y -1.48..-1.47) [MeshFilter,MeshRenderer]
      - Stadio_ReadWindow pos(2.06, -1.48, 8.41) rot(270, 180, 0) mesh c(2.06, -1.48, 8.41) s(0.04, 0.02, 0.00) (y -1.49..-1.47) [MeshFilter,MeshRenderer]
      - Stadio_RearFoot pos(2.06, -3.18, 8.49) rot(270, 180, 0) mesh c(2.06, -3.18, 8.49) s(0.30, 0.03, 0.06) (y -3.20..-3.17) [MeshFilter,MeshRenderer]
      - Stadio_Rod pos(2.06, -2.14, 8.44) rot(270, 180, 0) mesh c(2.06, -2.14, 8.44) s(0.05, 2.05, 0.03) (y -3.16..-1.11) [MeshFilter,MeshRenderer]
      - Stadio_ScaleStrip pos(2.06, -2.14, 8.42) rot(270, 180, 0) mesh c(2.06, -2.14, 8.42) s(0.02, 1.95, 0.00) (y -3.11..-1.16) [MeshFilter,MeshRenderer]
      - Stadio_Slider pos(2.06, -1.48, 8.44) rot(270, 180, 0) mesh c(2.06, -1.48, 8.44) s(0.08, 0.07, 0.06) (y -1.51..-1.44) [MeshFilter,MeshRenderer]
      - Stadio_Tick_0 pos(2.06, -3.10, 8.42) rot(270, 180, 0) mesh c(2.06, -3.10, 8.42) s(0.02, 0.00, 0.00) (y -3.10..-3.09) [MeshFilter,MeshRenderer]
      - Stadio_Tick_1 pos(2.06, -3.00, 8.42) rot(270, 180, 0) mesh c(2.06, -3.00, 8.42) s(0.01, 0.00, 0.00) (y -3.00..-2.99) [MeshFilter,MeshRenderer]
      - Stadio_Tick_2 pos(2.06, -2.90, 8.42) rot(270, 180, 0) mesh c(2.06, -2.90, 8.42) s(0.01, 0.00, 0.00) (y -2.90..-2.89) [MeshFilter,MeshRenderer]
      - Stadio_Tick_3 pos(2.06, -2.80, 8.42) rot(270, 180, 0) mesh c(2.06, -2.80, 8.42) s(0.01, 0.00, 0.00) (y -2.80..-2.79) [MeshFilter,MeshRenderer]
      - Stadio_Tick_4 pos(2.06, -2.70, 8.42) rot(270, 180, 0) mesh c(2.06, -2.70, 8.42) s(0.01, 0.00, 0.00) (y -2.70..-2.69) [MeshFilter,MeshRenderer]
      - Stadio_Tick_5 pos(2.06, -2.60, 8.42) rot(270, 180, 0) mesh c(2.06, -2.60, 8.42) s(0.02, 0.00, 0.00) (y -2.60..-2.59) [MeshFilter,MeshRenderer]
      - Stadio_Tick_6 pos(2.06, -2.50, 8.42) rot(270, 180, 0) mesh c(2.06, -2.50, 8.42) s(0.01, 0.00, 0.00) (y -2.50..-2.49) [MeshFilter,MeshRenderer]
      - Stadio_Tick_7 pos(2.06, -2.40, 8.42) rot(270, 180, 0) mesh c(2.06, -2.40, 8.42) s(0.01, 0.00, 0.00) (y -2.40..-2.39) [MeshFilter,MeshRenderer]
      - Stadio_Tick_8 pos(2.06, -2.30, 8.42) rot(270, 180, 0) mesh c(2.06, -2.30, 8.42) s(0.01, 0.00, 0.00) (y -2.30..-2.29) [MeshFilter,MeshRenderer]
      - Stadio_Tick_9 pos(2.06, -2.20, 8.42) rot(270, 180, 0) mesh c(2.06, -2.20, 8.42) s(0.01, 0.00, 0.00) (y -2.20..-2.19) [MeshFilter,MeshRenderer]
      - Stadio_Tick_10 pos(2.06, -2.10, 8.42) rot(270, 180, 0) mesh c(2.06, -2.10, 8.42) s(0.02, 0.00, 0.00) (y -2.10..-2.09) [MeshFilter,MeshRenderer]
      - Stadio_Tick_11 pos(2.06, -2.00, 8.42) rot(270, 180, 0) mesh c(2.06, -2.00, 8.42) s(0.01, 0.00, 0.00) (y -2.00..-1.99) [MeshFilter,MeshRenderer]
      - Stadio_Tick_12 pos(2.06, -1.90, 8.42) rot(270, 180, 0) mesh c(2.06, -1.90, 8.42) s(0.01, 0.00, 0.00) (y -1.90..-1.89) [MeshFilter,MeshRenderer]
      - Stadio_Tick_13 pos(2.06, -1.80, 8.42) rot(270, 180, 0) mesh c(2.06, -1.80, 8.42) s(0.01, 0.00, 0.00) (y -1.80..-1.79) [MeshFilter,MeshRenderer]
      - Stadio_Tick_14 pos(2.06, -1.70, 8.42) rot(270, 180, 0) mesh c(2.06, -1.70, 8.42) s(0.01, 0.00, 0.00) (y -1.70..-1.69) [MeshFilter,MeshRenderer]
      - Stadio_Tick_15 pos(2.06, -1.60, 8.42) rot(270, 180, 0) mesh c(2.06, -1.60, 8.42) s(0.02, 0.00, 0.00) (y -1.60..-1.59) [MeshFilter,MeshRenderer]
      - Stadio_Tick_16 pos(2.06, -1.50, 8.42) rot(270, 180, 0) mesh c(2.06, -1.50, 8.42) s(0.01, 0.00, 0.00) (y -1.50..-1.49) [MeshFilter,MeshRenderer]
      - Stadio_Tick_17 pos(2.06, -1.40, 8.42) rot(270, 180, 0) mesh c(2.06, -1.40, 8.42) s(0.01, 0.00, 0.00) (y -1.40..-1.39) [MeshFilter,MeshRenderer]
      - Stadio_Tick_18 pos(2.06, -1.30, 8.42) rot(270, 180, 0) mesh c(2.06, -1.30, 8.42) s(0.01, 0.00, 0.00) (y -1.30..-1.29) [MeshFilter,MeshRenderer]
      - Stadio_Tick_19 pos(2.06, -1.20, 8.42) rot(270, 180, 0) mesh c(2.06, -1.20, 8.42) s(0.01, 0.00, 0.00) (y -1.20..-1.19) [MeshFilter,MeshRenderer]
      - Stadio_Tick_20 pos(2.06, -1.10, 8.42) rot(270, 180, 0) mesh c(2.06, -1.10, 8.42) s(0.02, 0.00, 0.00) (y -1.10..-1.09) [MeshFilter,MeshRenderer]
    - Digital_Scale pos(1.41, -3.20, 8.23) rot(0, 180, 0) mesh c(1.41, -3.17, 8.23) s(0.47, 0.06, 0.54) (y -3.20..-3.14) []
      - Scale_Base pos(1.41, -3.20, 8.26) rot(270, 180, 0) mesh c(1.41, -3.17, 8.26) s(0.47, 0.04, 0.47) (y -3.19..-3.15) [MeshFilter,MeshRenderer]
      - Scale_ButtonRing pos(1.41, -3.20, 8.26) rot(270, 180, 0) mesh c(1.41, -3.14, 8.13) s(0.05, 0.00, 0.05) (y -3.14..-3.14) [MeshFilter,MeshRenderer]
      - Scale_DisplayPanel pos(1.41, -3.20, 8.26) rot(270, 180, 0) mesh c(1.41, -3.16, 8.00) s(0.28, 0.00, 0.07) (y -3.16..-3.16) [MeshFilter,MeshRenderer]
      - Scale_DisplayPod pos(1.41, -3.20, 8.26) rot(270, 180, 0) mesh c(1.41, -3.17, 8.00) s(0.30, 0.03, 0.07) (y -3.19..-3.16) [MeshFilter,MeshRenderer]
      - Scale_Foot_1 pos(1.41, -3.20, 8.26) rot(270, 180, 0) mesh c(1.61, -3.19, 8.46) s(0.03, 0.01, 0.03) (y -3.20..-3.19) [MeshFilter,MeshRenderer]
      - Scale_Foot_2 pos(1.41, -3.20, 8.26) rot(270, 180, 0) mesh c(1.21, -3.19, 8.46) s(0.03, 0.01, 0.03) (y -3.20..-3.19) [MeshFilter,MeshRenderer]
      - Scale_Foot_3 pos(1.41, -3.20, 8.26) rot(270, 180, 0) mesh c(1.61, -3.19, 8.06) s(0.03, 0.01, 0.03) (y -3.20..-3.19) [MeshFilter,MeshRenderer]
      - Scale_Foot_4 pos(1.41, -3.20, 8.26) rot(270, 180, 0) mesh c(1.21, -3.19, 8.06) s(0.03, 0.01, 0.03) (y -3.20..-3.19) [MeshFilter,MeshRenderer]
      - Scale_LevelButton pos(1.41, -3.20, 8.26) rot(270, 180, 0) mesh c(1.41, -3.14, 8.13) s(0.04, 0.00, 0.04) (y -3.14..-3.14) [MeshFilter,MeshRenderer]
      - Scale_PodNeck pos(1.41, -3.20, 8.26) rot(270, 180, 0) mesh c(1.41, -3.18, 8.03) s(0.20, 0.01, 0.02) (y -3.19..-3.18) [MeshFilter,MeshRenderer]
      - Scale_RubberMat pos(1.41, -3.20, 8.26) rot(270, 180, 0) mesh c(1.41, -3.14, 8.27) s(0.41, 0.00, 0.41) (y -3.15..-3.14) [MeshFilter,MeshRenderer]
      - Scale_SideSwitch pos(1.41, -3.20, 8.26) rot(270, 180, 0) mesh c(1.26, -3.17, 8.00) s(0.01, 0.01, 0.02) (y -3.18..-3.17) [MeshFilter,MeshRenderer]
  - Station_2_BP_EMR_Desk pos(0.00, -2.22, 6.12) rot(0, 0, 0) mesh c(-1.91, -2.35, 5.48) s(1.32, 0.18, 2.01) (y -2.45..-2.26) []
    - BP_Monitor_Cuffs pos(-2.00, -2.44, 4.70) rot(0, 90, 0) mesh c(-2.12, -2.35, 4.71) s(0.91, 0.18, 0.46) (y -2.45..-2.26) []
      - BP_AirPort pos(-2.22, -2.40, 4.57) rot(0, 270, 90) mesh c(-2.22, -2.40, 4.57) s(0.02, 0.02, 0.02) (y -2.40..-2.39) [MeshFilter,MeshRenderer]
      - BP_Body pos(-2.12, -2.37, 4.55) rot(270, 0, 0) mesh c(-2.12, -2.37, 4.55) s(0.20, 0.16, 0.14) (y -2.45..-2.29) [MeshFilter,MeshRenderer]
      - BP_Btn_Power pos(-2.07, -2.41, 4.62) rot(0, 0, 0) mesh c(-2.07, -2.41, 4.62) s(0.01, 0.01, 0.01) (y -2.41..-2.40) [MeshFilter,MeshRenderer]
      - BP_Btn_Start pos(-2.16, -2.41, 4.62) rot(0, 0, 0) mesh c(-2.16, -2.41, 4.62) s(0.02, 0.02, 0.01) (y -2.42..-2.39) [MeshFilter,MeshRenderer,TouchButton3D]
      - BP_Btn_Stop pos(-2.13, -2.41, 4.62) rot(0, 0, 0) mesh c(-2.13, -2.41, 4.62) s(0.02, 0.02, 0.01) (y -2.41..-2.40) [MeshFilter,MeshRenderer]
      - BP_FrontPanel pos(-2.12, -2.35, 4.62) rot(270, 0, 0) mesh c(-2.12, -2.35, 4.62) s(0.17, 0.10, 0.00) (y -2.40..-2.30) [MeshFilter,MeshRenderer]
      - BP_Handle pos(-2.12, -2.27, 4.52) rot(270, 0, 0) mesh c(-2.12, -2.27, 4.52) s(0.12, 0.01, 0.02) (y -2.28..-2.26) [MeshFilter,MeshRenderer]
      - BP_Handle_L pos(-2.07, -2.28, 4.52) rot(270, 0, 0) mesh c(-2.07, -2.28, 4.52) s(0.01, 0.02, 0.02) (y -2.29..-2.27) [MeshFilter,MeshRenderer]
      - BP_Handle_R pos(-2.17, -2.28, 4.52) rot(270, 0, 0) mesh c(-2.17, -2.28, 4.52) s(0.01, 0.02, 0.02) (y -2.29..-2.27) [MeshFilter,MeshRenderer]
      - BP_Hose [off] pos(-1.17, -3.22, 4.70) rot(270, 0, 0) mesh c(-2.25, -2.41, 4.67) s(0.15, 0.04, 0.21) (y -2.43..-2.39) [MeshFilter,MeshRenderer]
      - BP_Labels pos(-2.07, -2.33, 4.62) rot(0, 0, 0) mesh c(-2.07, -2.33, 4.62) s(0.01, 0.01, 0.00) (y -2.34..-2.32) [MeshFilter,MeshRenderer]
      - BP_LCD pos(-2.12, -2.34, 4.62) rot(270, 0, 0) mesh c(-2.12, -2.34, 4.62) s(0.13, 0.07, 0.00) (y -2.37..-2.30) [MeshFilter,MeshRenderer]
      - BP_LED pos(-2.09, -2.41, 4.62) rot(0, 0, 0) mesh c(-2.09, -2.41, 4.62) s(0.01, 0.01, 0.00) (y -2.41..-2.40) [MeshFilter,MeshRenderer]
      - BP_Text_DIA pos(-2.11, -2.35, 4.62) rot(0, 0, 0) mesh c(-2.11, -2.34, 4.62) s(0.02, 0.01, 0.00) (y -2.35..-2.34) [MeshFilter,MeshRenderer]
      - BP_Text_PUL pos(-2.17, -2.36, 4.62) rot(0, 0, 0) mesh c(-2.17, -2.36, 4.62) s(0.01, 0.01, 0.00) (y -2.36..-2.35) [MeshFilter,MeshRenderer]
      - BP_Text_SYS pos(-2.11, -2.32, 4.62) rot(0, 0, 0) mesh c(-2.11, -2.32, 4.62) s(0.03, 0.02, 0.00) (y -2.33..-2.31) [MeshFilter,MeshRenderer]
      - Tool_Cuff_S pos(-2.51, -2.44, 4.85) rot(0, 0, 0) mesh c(-2.51, -2.44, 4.85) s(0.13, 0.01, 0.17) (y -2.44..-2.43) [BoxCollider(c(-2.51, -2.44, 4.85) s(0.15, 0.04, 0.19)),Rigidbody,Grabbable,GrabGlow,BloodTool]
        … 4 children
      - Tool_Cuff_M pos(-2.25, -2.44, 4.83) rot(0, 0, 0) mesh c(-2.25, -2.44, 4.83) s(0.14, 0.01, 0.21) (y -2.44..-2.43) [BoxCollider(c(-2.25, -2.44, 4.83) s(0.16, 0.04, 0.23)),Rigidbody,Grabbable,GrabGlow,BloodTool]
        … 4 children
      - Tool_Cuff_L pos(-2.00, -2.44, 4.81) rot(0, 0, 0) mesh c(-2.00, -2.44, 4.81) s(0.15, 0.01, 0.25) (y -2.44..-2.43) [BoxCollider(c(-2.00, -2.44, 4.81) s(0.17, 0.04, 0.27)),Rigidbody,Grabbable,GrabGlow,BloodTool]
        … 4 children
      - Tool_Cuff_XL pos(-1.75, -2.44, 4.79) rot(0, 0, 0) mesh c(-1.75, -2.44, 4.79) s(0.16, 0.01, 0.30) (y -2.44..-2.43) [BoxCollider(c(-1.75, -2.44, 4.79) s(0.18, 0.04, 0.32)),Rigidbody,Grabbable,GrabGlow,BloodTool]
        … 4 children
      - BP_StartKey pos(-2.16, -2.40, 4.63) rot(0, 180, 0) no mesh [Canvas,CanvasScaler,GraphicRaycaster,VRCanvas]
        … 2 children
    - 07_EMR_Tablet_BMI pos(-1.32, -2.43, 6.36) rot(0, 270, 0) mesh c(-1.32, -2.36, 6.36) s(0.13, 0.15, 0.26) (y -2.43..-2.28) []
      - BMI_Header pos(-1.31, -2.30, 6.36) rot(330, 270, 0) mesh c(-1.31, -2.30, 6.36) s(0.00, 0.01, 0.12) (y -2.30..-2.30) [MeshFilter,MeshRenderer]
      - BMI_HeaderBar pos(-1.31, -2.30, 6.36) rot(330, 270, 0) mesh c(-1.31, -2.30, 6.36) s(0.01, 0.02, 0.23) (y -2.31..-2.29) [MeshFilter,MeshRenderer]
      - BMI_Result pos(-1.34, -2.34, 6.30) rot(330, 270, 0) mesh c(-1.34, -2.34, 6.30) s(0.01, 0.01, 0.07) (y -2.35..-2.34) [MeshFilter,MeshRenderer]
      - BMI_SaveButton pos(-1.37, -2.40, 6.29) rot(330, 270, 0) mesh c(-1.37, -2.40, 6.29) s(0.01, 0.01, 0.06) (y -2.40..-2.39) [MeshFilter,MeshRenderer]
      - BMI_SaveText pos(-1.37, -2.39, 6.29) rot(330, 270, 0) mesh c(-1.37, -2.39, 6.29) s(0.00, 0.00, 0.02) (y -2.40..-2.39) [MeshFilter,MeshRenderer]
      - BMI_Unit pos(-1.35, -2.37, 6.30) rot(330, 270, 0) mesh c(-1.35, -2.37, 6.30) s(0.00, 0.01, 0.05) (y -2.37..-2.37) [MeshFilter,MeshRenderer]
      - BMI_Values pos(-1.34, -2.35, 6.42) rot(330, 270, 0) mesh c(-1.34, -2.35, 6.41) s(0.01, 0.02, 0.07) (y -2.36..-2.34) [MeshFilter,MeshRenderer]
      - Tablet_Body pos(-1.34, -2.36, 6.36) rot(330, 270, 0) mesh c(-1.34, -2.36, 6.36) s(0.09, 0.15, 0.26) (y -2.43..-2.28) [MeshFilter,MeshRenderer]
      - Tablet_Camera pos(-1.30, -2.29, 6.36) rot(330, 270, 0) mesh c(-1.30, -2.29, 6.36) s(0.00, 0.00, 0.00) (y -2.29..-2.29) [MeshFilter,MeshRenderer]
      - Tablet_Screen pos(-1.34, -2.35, 6.36) rot(330, 270, 0) mesh c(-1.34, -2.35, 6.36) s(0.07, 0.12, 0.23) (y -2.41..-2.29) [MeshFilter,MeshRenderer]
      - Tablet_Stand pos(-1.28, -2.39, 6.36) rot(300, 90, 180) mesh c(-1.28, -2.39, 6.36) s(0.06, 0.08, 0.12) (y -2.43..-2.35) [MeshFilter,MeshRenderer]
      - EMR_LiveBMI pos(-1.34, -2.35, 6.36) rot(30, 90, 0) no mesh [Canvas,CanvasScaler]
        … 3 children
  - Station_3_Blood_Draw pos(0.33, -2.22, 7.57) rot(0, 180, 0) mesh c(2.31, -2.69, 7.56) s(1.09, 1.01, 1.54) (y -3.20..-2.18) []
    - Exam_Table pos(2.51, -3.20, 7.58) rot(0, 270, 0) mesh c(2.51, -2.81, 7.58) s(0.70, 0.77, 1.50) (y -3.20..-2.43) []
      - Table_Leg_1 pos(2.20, -2.83, 8.29) rot(270, 270, 0) mesh c(2.20, -2.83, 8.29) s(0.04, 0.73, 0.03) (y -3.20..-2.47) [MeshFilter,MeshRenderer]
      - Table_Leg_2 pos(2.20, -2.83, 6.87) rot(270, 270, 0) mesh c(2.20, -2.83, 6.87) s(0.04, 0.73, 0.03) (y -3.20..-2.47) [MeshFilter,MeshRenderer]
      - Table_Leg_3 pos(2.82, -2.83, 8.29) rot(270, 270, 0) mesh c(2.82, -2.83, 8.29) s(0.04, 0.73, 0.03) (y -3.20..-2.47) [MeshFilter,MeshRenderer]
      - Table_Leg_4 pos(2.82, -2.83, 6.87) rot(270, 270, 0) mesh c(2.82, -2.83, 6.87) s(0.04, 0.73, 0.03) (y -3.20..-2.47) [MeshFilter,MeshRenderer]
      - Table_Shelf pos(2.51, -3.02, 7.58) rot(270, 270, 0) mesh c(2.51, -3.02, 7.58) s(0.64, 0.02, 1.45) (y -3.03..-3.01) [MeshFilter,MeshRenderer]
      - Table_Top pos(2.51, -2.45, 7.58) rot(270, 270, 0) mesh c(2.51, -2.45, 7.58) s(0.70, 0.04, 1.50) (y -2.47..-2.43) [MeshFilter,MeshRenderer]
    - Blood_Collection_Set pos(2.48, -2.42, 7.98) rot(0, 270, 0) mesh c(2.49, -2.35, 7.93) s(0.57, 0.15, 0.62) (y -2.43..-2.28) []
      - Patient_Label_Sheet pos(2.74, -2.41, 8.06) rot(270, 270, 0) mesh c(2.74, -2.41, 8.06) s(0.04, 0.00, 0.06) (y -2.41..-2.41) [MeshFilter,MeshRenderer]
      - Tray_Base pos(2.67, -2.42, 7.95) rot(270, 270, 0) mesh c(2.67, -2.42, 7.95) s(0.22, 0.01, 0.32) (y -2.42..-2.42) [MeshFilter,MeshRenderer]
      - Tray_Wall_B pos(2.77, -2.40, 7.95) rot(270, 270, 0) mesh c(2.77, -2.40, 7.95) s(0.01, 0.04, 0.32) (y -2.42..-2.38) [MeshFilter,MeshRenderer]
      - Tray_Wall_F pos(2.56, -2.40, 7.95) rot(270, 270, 0) mesh c(2.56, -2.40, 7.95) s(0.01, 0.04, 0.32) (y -2.42..-2.38) [MeshFilter,MeshRenderer]
      - Tray_Wall_L pos(2.67, -2.40, 8.11) rot(270, 270, 0) mesh c(2.67, -2.40, 8.11) s(0.22, 0.04, 0.01) (y -2.42..-2.38) [MeshFilter,MeshRenderer]
      - Tray_Wall_R pos(2.67, -2.40, 7.79) rot(270, 270, 0) mesh c(2.67, -2.40, 7.79) s(0.22, 0.04, 0.01) (y -2.42..-2.38) [MeshFilter,MeshRenderer]
      - Tube_1 pos(2.73, -2.36, 7.93) rot(270, 270, 0) mesh c(2.73, -2.36, 7.93) s(0.01, 0.10, 0.01) (y -2.41..-2.31) [MeshFilter,MeshRenderer]
      - Tube_1_Blood pos(2.73, -2.38, 7.93) rot(270, 270, 0) mesh c(2.73, -2.38, 7.93) s(0.01, 0.05, 0.01) (y -2.41..-2.35) [MeshFilter,MeshRenderer]
      - Tube_1_Cap pos(2.73, -2.30, 7.93) rot(270, 270, 0) mesh c(2.73, -2.30, 7.93) s(0.02, 0.02, 0.01) (y -2.31..-2.30) [MeshFilter,MeshRenderer]
      - Tube_1_Label pos(2.72, -2.35, 7.93) rot(270, 270, 0) mesh c(2.72, -2.35, 7.93) s(0.00, 0.03, 0.01) (y -2.37..-2.34) [MeshFilter,MeshRenderer]
      - Tube_2 pos(2.73, -2.36, 7.90) rot(270, 270, 0) mesh c(2.73, -2.36, 7.90) s(0.01, 0.10, 0.01) (y -2.41..-2.31) [MeshFilter,MeshRenderer]
      - Tube_2_Blood pos(2.73, -2.38, 7.90) rot(270, 270, 0) mesh c(2.73, -2.38, 7.90) s(0.01, 0.05, 0.01) (y -2.41..-2.35) [MeshFilter,MeshRenderer]
      - Tube_2_Cap pos(2.73, -2.30, 7.90) rot(270, 270, 0) mesh c(2.73, -2.30, 7.90) s(0.02, 0.02, 0.01) (y -2.31..-2.30) [MeshFilter,MeshRenderer]
      - Tube_2_Label pos(2.72, -2.35, 7.90) rot(270, 270, 0) mesh c(2.72, -2.35, 7.90) s(0.00, 0.03, 0.01) (y -2.37..-2.34) [MeshFilter,MeshRenderer]
      - Tube_3 pos(2.73, -2.36, 7.87) rot(270, 270, 0) mesh c(2.73, -2.36, 7.87) s(0.01, 0.10, 0.01) (y -2.41..-2.31) [MeshFilter,MeshRenderer]
      - Tube_3_Blood pos(2.73, -2.38, 7.87) rot(270, 270, 0) mesh c(2.73, -2.38, 7.87) s(0.01, 0.05, 0.01) (y -2.41..-2.35) [MeshFilter,MeshRenderer]
      - Tube_3_Cap pos(2.73, -2.30, 7.87) rot(270, 270, 0) mesh c(2.73, -2.30, 7.87) s(0.02, 0.02, 0.01) (y -2.31..-2.30) [MeshFilter,MeshRenderer]
      - Tube_3_Label pos(2.72, -2.35, 7.87) rot(270, 270, 0) mesh c(2.72, -2.35, 7.87) s(0.00, 0.03, 0.01) (y -2.37..-2.34) [MeshFilter,MeshRenderer]
      - Tube_4 pos(2.73, -2.36, 7.84) rot(270, 270, 0) mesh c(2.73, -2.36, 7.84) s(0.01, 0.10, 0.01) (y -2.41..-2.31) [MeshFilter,MeshRenderer]
      - Tube_4_Blood pos(2.73, -2.38, 7.84) rot(270, 270, 0) mesh c(2.73, -2.38, 7.84) s(0.01, 0.05, 0.01) (y -2.41..-2.35) [MeshFilter,MeshRenderer]
      - Tube_4_Cap pos(2.73, -2.30, 7.84) rot(270, 270, 0) mesh c(2.73, -2.30, 7.84) s(0.02, 0.02, 0.01) (y -2.31..-2.30) [MeshFilter,MeshRenderer]
      - Tube_4_Label pos(2.72, -2.35, 7.84) rot(270, 270, 0) mesh c(2.72, -2.35, 7.84) s(0.00, 0.03, 0.01) (y -2.37..-2.34) [MeshFilter,MeshRenderer]
      - Tube_Rack pos(2.73, -2.39, 7.88) rot(270, 270, 0) mesh c(2.73, -2.39, 7.88) s(0.04, 0.05, 0.13) (y -2.42..-2.37) [MeshFilter,MeshRenderer]
        … 1 children
      - Tool_Gloves pos(2.32, -2.41, 8.13) rot(0, 0, 0) mesh c(2.32, -2.41, 8.13) s(0.23, 0.02, 0.21) (y -2.42..-2.41) [BoxCollider(c(2.32, -2.41, 8.13) s(0.25, 0.06, 0.23)),Rigidbody,Grabbable,BloodTool,GrabGlow]
        … 15 children
      - Tool_Tourniquet pos(2.34, -2.42, 7.88) rot(0, 90, 0) mesh c(2.34, -2.42, 7.88) s(0.26, 0.00, 0.02) (y -2.42..-2.42) [BoxCollider(c(2.34, -2.39, 7.88) s(0.31, 0.10, 0.11)),Rigidbody,Grabbable,BloodTool,GrabGlow]
        … 2 children
      - Tool_AlcoholSwab [off] pos(2.67, -2.41, 7.84) rot(0, 0, 0) mesh c(2.67, -2.41, 7.84) s(0.06, 0.01, 0.06) (y -2.41..-2.41) [BoxCollider(c(2.67, -2.41, 7.84) s(0.00, 0.00, 0.00)),Rigidbody,Grabbable,BloodTool,GrabGlow]
        … 4 children
      - Tool_Needle pos(2.65, -2.41, 7.97) rot(0, 0, 0) mesh c(2.65, -2.41, 7.97) s(0.13, 0.04, 0.26) (y -2.42..-2.39) [BoxCollider(c(2.65, -2.41, 7.97) s(0.16, 0.07, 0.28)),Rigidbody,Grabbable,BloodTool,GrabGlow]
        … 11 children
      - Tool_Cotton [off] pos(2.60, -2.39, 7.84) rot(0, 0, 0) mesh c(2.60, -2.39, 7.84) s(0.03, 0.03, 0.03) (y -2.41..-2.38) [BoxCollider(c(2.60, -2.39, 7.84) s(0.00, 0.00, 0.00)),Rigidbody,Grabbable,BloodTool,GrabGlow]
        … 2 children
      - Cotton_Jar pos(2.29, -2.43, 7.66) rot(0, 0, 0) mesh c(2.29, -2.38, 7.66) s(0.09, 0.10, 0.09) (y -2.43..-2.33) []
        … 8 children
      - Alcohol_Bottle pos(2.53, -2.43, 7.68) rot(0, 0, 0) mesh c(2.53, -2.35, 7.68) s(0.06, 0.15, 0.06) (y -2.43..-2.28) []
        … 6 children
    - Blood_Analyzer pos(2.53, -2.42, 7.38) rot(0, 270, 0) mesh c(2.53, -2.32, 7.38) s(0.30, 0.21, 0.30) (y -2.42..-2.21) []
      - Analyzer_Battery pos(2.59, -2.38, 7.27) rot(270, 270, 0) mesh c(2.59, -2.38, 7.27) s(0.14, 0.08, 0.08) (y -2.42..-2.34) [MeshFilter,MeshRenderer]
      - Analyzer_Body pos(2.54, -2.32, 7.43) rot(270, 270, 0) mesh c(2.54, -2.32, 7.43) s(0.28, 0.20, 0.19) (y -2.42..-2.22) [MeshFilter,MeshRenderer]
      - Analyzer_Cartridge pos(2.42, -2.41, 7.29) rot(270, 270, 0) mesh c(2.42, -2.41, 7.29) s(0.07, 0.02, 0.02) (y -2.42..-2.40) [MeshFilter,MeshRenderer]
      - Analyzer_Cartridge_Label pos(2.42, -2.40, 7.29) rot(270, 270, 0) mesh c(2.42, -2.40, 7.29) s(0.04, 0.00, 0.02) (y -2.40..-2.40) [MeshFilter,MeshRenderer]
      - Analyzer_CartridgeSlot pos(2.40, -2.36, 7.43) rot(270, 270, 0) mesh c(2.40, -2.36, 7.43) s(0.00, 0.03, 0.06) (y -2.38..-2.35) [MeshFilter,MeshRenderer]
      - Analyzer_Lid pos(2.49, -2.35, 7.43) rot(270, 270, 0) mesh c(2.49, -2.35, 7.43) s(0.02, 0.06, 0.10) (y -2.38..-2.32) [MeshFilter,MeshRenderer]
      - Analyzer_PowerLED pos(2.40, -2.39, 7.37) rot(0, 270, 0) mesh c(2.40, -2.39, 7.37) s(0.00, 0.01, 0.01) (y -2.40..-2.39) [MeshFilter,MeshRenderer]
      - Analyzer_Screen pos(2.40, -2.27, 7.43) rot(290, 90, 180) mesh c(2.40, -2.27, 7.43) s(0.03, 0.08, 0.13) (y -2.31..-2.23) [MeshFilter,MeshRenderer]
      - Analyzer_Screen_Bezel pos(2.41, -2.27, 7.43) rot(290, 90, 180) mesh c(2.41, -2.27, 7.43) s(0.05, 0.10, 0.15) (y -2.33..-2.22) [MeshFilter,MeshRenderer]
      - Analyzer_Text pos(2.39, -2.27, 7.43) rot(340, 270, 0) mesh c(2.39, -2.27, 7.43) s(0.00, 0.01, 0.07) (y -2.27..-2.27) [MeshFilter,MeshRenderer]
      - Analyzer_TopShell pos(2.56, -2.22, 7.43) rot(270, 270, 0) mesh c(2.56, -2.22, 7.43) s(0.22, 0.02, 0.17) (y -2.23..-2.21) [MeshFilter,MeshRenderer]
    - Sharps_Container pos(2.63, -2.42, 7.01) rot(0, 270, 0) mesh c(2.63, -2.30, 7.01) s(0.17, 0.24, 0.17) (y -2.42..-2.18) []
      - Sharps_Body pos(2.63, -2.32, 7.01) rot(270, 270, 0) mesh c(2.63, -2.32, 7.01) s(0.17, 0.20, 0.17) (y -2.42..-2.22) [MeshFilter,MeshRenderer]
      - Sharps_FillLine pos(2.55, -2.26, 7.01) rot(276, 270, 0) mesh c(2.55, -2.26, 7.01) s(0.00, 0.00, 0.12) (y -2.26..-2.26) [MeshFilter,MeshRenderer]
      - Sharps_Flap pos(2.67, -2.18, 7.01) rot(270, 270, 0) mesh c(2.67, -2.18, 7.01) s(0.02, 0.01, 0.05) (y -2.19..-2.18) [MeshFilter,MeshRenderer]
      - Sharps_Label pos(2.55, -2.32, 7.01) rot(276, 270, 0) mesh c(2.55, -2.32, 7.01) s(0.01, 0.08, 0.07) (y -2.36..-2.28) [MeshFilter,MeshRenderer]
      - Sharps_Lid pos(2.63, -2.21, 7.01) rot(270, 270, 0) mesh c(2.63, -2.21, 7.01) s(0.16, 0.03, 0.16) (y -2.23..-2.20) [MeshFilter,MeshRenderer]
      - Sharps_LidTop pos(2.63, -2.20, 7.01) rot(270, 270, 0) mesh c(2.63, -2.20, 7.01) s(0.14, 0.01, 0.14) (y -2.20..-2.19) [MeshFilter,MeshRenderer]
      - Sharps_Opening pos(2.61, -2.19, 7.01) rot(270, 270, 0) mesh c(2.61, -2.19, 7.01) s(0.03, 0.00, 0.05) (y -2.19..-2.19) [MeshFilter,MeshRenderer]
    - Medical_Waste_Bin pos(1.95, -3.20, 6.95) rot(0, 270, 0) mesh c(1.95, -2.96, 6.95) s(0.37, 0.47, 0.31) (y -3.20..-2.72) []
      - WasteBin_BagRim pos(1.97, -2.75, 6.95) rot(270, 270, 0) mesh c(1.97, -2.75, 6.95) s(0.29, 0.00, 0.29) (y -2.76..-2.75) [MeshFilter,MeshRenderer]
      - WasteBin_Body pos(1.97, -2.98, 6.95) rot(270, 270, 0) mesh c(1.97, -2.98, 6.95) s(0.30, 0.44, 0.30) (y -3.20..-2.76) [MeshFilter,MeshRenderer]
      - WasteBin_Label pos(1.82, -2.92, 6.95) rot(270, 270, 0) mesh c(1.82, -2.92, 6.95) s(0.00, 0.12, 0.14) (y -2.98..-2.86) [MeshFilter,MeshRenderer]
      - WasteBin_LabelText pos(1.81, -2.92, 6.95) rot(0, 270, 0) mesh c(1.81, -2.91, 6.95) s(0.00, 0.05, 0.11) (y -2.94..-2.89) [MeshFilter,MeshRenderer]
      - WasteBin_Lid pos(1.97, -2.74, 6.95) rot(270, 270, 0) mesh c(1.97, -2.74, 6.95) s(0.31, 0.03, 0.31) (y -2.76..-2.73) [MeshFilter,MeshRenderer]
      - WasteBin_LidHinge pos(2.12, -2.76, 6.95) rot(270, 270, 0) mesh c(2.12, -2.76, 6.95) s(0.02, 0.02, 0.20) (y -2.77..-2.75) [MeshFilter,MeshRenderer]
      - WasteBin_Pedal pos(1.80, -3.17, 6.95) rot(270, 270, 0) mesh c(1.80, -3.17, 6.95) s(0.06, 0.02, 0.12) (y -3.18..-3.16) [MeshFilter,MeshRenderer]

## ExamStations
- ExamStations pos(0.00, 0.00, 0.00) rot(0, 0, 0) mesh c(1.06, -1.56, 4.11) s(2.22, 3.26, 8.31) (y -3.19..0.07) [ExamStationsController]
  - ScaleSpot pos(1.41, -3.14, 8.23) rot(0, 180, 0) no mesh []
  - StadiometerSpot pos(2.06, -3.20, 8.16) rot(0, 180, 0) no mesh []
  - BedSeat pos(1.85, -2.23, 5.68) rot(0, 270, 0) no mesh []
  - BedFeet pos(1.50, -3.20, 5.68) rot(0, 270, 0) no mesh []
  - Stadiometer_HeadPlate pos(2.06, -1.20, 8.16) rot(0, 0, 0) mesh c(2.06, -1.20, 8.16) s(0.22, 0.02, 0.20) (y -1.20..-1.19) [MeshFilter,MeshRenderer,HeightSlider]
  - BP_Cuff_OnArm pos(0.00, 0.00, 0.00) rot(0, 0, 0) mesh c(0.00, 0.00, 0.00) s(0.10, 0.14, 0.10) (y -0.07..0.07) [MeshFilter,MeshRenderer]
  - Tourniquet_OnArm pos(0.00, 0.00, 0.00) rot(0, 0, 0) mesh c(0.00, 0.00, 0.00) s(0.10, 0.14, 0.10) (y -0.07..0.07) [MeshFilter,MeshRenderer]
  - BloodTube pos(0.00, 0.00, 0.00) rot(0, 0, 0) mesh c(0.00, 0.01, 0.00) s(0.02, 0.11, 0.02) (y -0.05..0.06) [MeshFilter,MeshRenderer,BoxCollider(c(0.00, 0.00, 0.00) s(0.05, 0.12, 0.05)),Rigidbody,Grabbable,GrabGlow,BloodTool]
    - Cap pos(0.00, 0.05, 0.00) rot(0, 0, 0) mesh c(0.00, 0.05, 0.00) s(0.02, 0.02, 0.02) (y 0.04..0.06) [MeshFilter,MeshRenderer]
  - TubeAtSet pos(2.38, -2.25, 7.98) rot(0, 0, 0) no mesh []
  - TubeAtAnalyzer pos(2.41, -2.16, 7.38) rot(0, 0, 0) no mesh []
  - Station1_Panel pos(0.56, -1.70, 8.57) rot(0, 0, 0) no mesh [Canvas,CanvasScaler,GraphicRaycaster,VRCanvas,FaceViewer,EndExamButton]
    - Bg pos(0.15, -1.33, 8.57) rot(0, 0, 0) no mesh [CanvasRenderer,Image]
    - Header pos(0.15, -1.33, 8.57) rot(0, 0, 0) no mesh [CanvasRenderer,Image]
      … 1 children
    - LCD pos(0.19, -1.43, 8.57) rot(0, 0, 0) no mesh [CanvasRenderer,Image]
      … 1 children
    - Glow_Btn_StepOn pos(0.17, -1.59, 8.57) rot(0, 0, 0) no mesh [CanvasRenderer,Image]
    - Btn_StepOn pos(0.19, -1.61, 8.57) rot(0, 0, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_Height pos(0.55, -1.59, 8.57) rot(0, 0, 0) no mesh [CanvasRenderer,Image]
    - Btn_Height pos(0.56, -1.61, 8.57) rot(0, 0, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_SaveAnthro pos(0.17, -1.71, 8.57) rot(0, 0, 0) no mesh [CanvasRenderer,Image]
    - Btn_SaveAnthro pos(0.19, -1.72, 8.57) rot(0, 0, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_BackToChair pos(0.55, -1.71, 8.57) rot(0, 0, 0) no mesh [CanvasRenderer,Image]
    - Btn_BackToChair pos(0.56, -1.72, 8.57) rot(0, 0, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Status pos(0.19, -1.89, 8.57) rot(0, 0, 0) no mesh [ThaiTextNurse,CanvasRenderer,TextMeshProUGUI]
    - HandHint pos(0.19, -1.83, 8.57) rot(0, 0, 0) no mesh [ThaiTextNurse,CanvasRenderer,TextMeshProUGUI]
    - EndExamBar pos(0.36, -2.08, 8.57) rot(0, 0, 0) no mesh []
      … 2 children
    - EndExamConfirm [off] pos(0.15, -1.33, 8.57) rot(0, 0, 0) no mesh []
      … 6 children
  - Station2_BP_Panel pos(-2.66, -1.65, 4.31) rot(0, 157, 0) no mesh [Canvas,CanvasScaler,GraphicRaycaster,VRCanvas,FaceViewer,EndExamButton]
    - Bg pos(-2.25, -1.20, 4.49) rot(0, 157, 0) no mesh [CanvasRenderer,Image]
    - Header pos(-2.25, -1.20, 4.49) rot(0, 157, 0) no mesh [CanvasRenderer,Image]
      … 1 children
    - LCD pos(-2.28, -1.29, 4.48) rot(0, 157, 0) no mesh [CanvasRenderer,Image]
      … 1 children
    - CuffLabel [off] pos(-2.28, -1.48, 4.48) rot(0, 157, 0) no mesh [ThaiTextNurse,CanvasRenderer,TextMeshProUGUI]
    - Glow_Btn_CuffS [off] pos(-2.27, -1.52, 4.48) rot(0, 157, 0) no mesh [CanvasRenderer,Image]
    - Btn_CuffS [off] pos(-2.28, -1.53, 4.48) rot(0, 157, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_CuffM [off] pos(-2.47, -1.52, 4.40) rot(0, 157, 0) no mesh [CanvasRenderer,Image]
    - Btn_CuffM [off] pos(-2.48, -1.53, 4.39) rot(0, 157, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_CuffL [off] pos(-2.66, -1.52, 4.31) rot(0, 157, 0) no mesh [CanvasRenderer,Image]
    - Btn_CuffL [off] pos(-2.67, -1.53, 4.31) rot(0, 157, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_CuffXL [off] pos(-2.85, -1.52, 4.23) rot(0, 157, 0) no mesh [CanvasRenderer,Image]
    - Btn_CuffXL [off] pos(-2.87, -1.53, 4.23) rot(0, 157, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_Rest pos(-2.27, -1.62, 4.48) rot(0, 157, 0) no mesh [CanvasRenderer,Image]
    - Btn_Rest pos(-2.28, -1.63, 4.48) rot(0, 157, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_Position pos(-2.66, -1.62, 4.31) rot(0, 157, 0) no mesh [CanvasRenderer,Image]
    - Btn_Position pos(-2.67, -1.63, 4.31) rot(0, 157, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_Wrap [off] pos(-2.27, -1.72, 4.48) rot(0, 157, 0) no mesh [CanvasRenderer,Image]
    - Btn_Wrap [off] pos(-2.28, -1.73, 4.48) rot(0, 157, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_StartBP [off] pos(-2.66, -1.72, 4.31) rot(0, 157, 0) no mesh [CanvasRenderer,Image]
    - Btn_StartBP [off] pos(-2.67, -1.73, 4.31) rot(0, 157, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_SaveBP pos(-2.27, -1.82, 4.48) rot(0, 157, 0) no mesh [CanvasRenderer,Image]
    - Btn_SaveBP pos(-2.28, -1.83, 4.48) rot(0, 157, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_BackToChair2 pos(-2.66, -1.82, 4.31) rot(0, 157, 0) no mesh [CanvasRenderer,Image]
    - Btn_BackToChair2 pos(-2.67, -1.83, 4.31) rot(0, 157, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Status pos(-2.28, -1.93, 4.48) rot(0, 157, 0) no mesh [ThaiTextNurse,CanvasRenderer,TextMeshProUGUI]
    - HandHint pos(-2.28, -1.48, 4.48) rot(0, 157, 0) no mesh [ThaiTextNurse,CanvasRenderer,TextMeshProUGUI]
    - EndExamBar pos(-2.29, -2.00, 4.47) rot(0, 157, 0) no mesh []
      … 2 children
    - SaveExamBar pos(-2.68, -2.00, 4.31) rot(0, 157, 0) no mesh [SaveExamButton]
      … 3 children
    - EndExamConfirm [off] pos(-2.25, -1.20, 4.49) rot(0, 157, 0) no mesh []
      … 6 children
  - Station3_Blood_Panel pos(1.40, -1.60, 4.57) rot(0, 150, 0) no mesh [Canvas,CanvasScaler,GraphicRaycaster,VRCanvas,FaceViewer,EndExamButton]
    - Bg pos(1.79, -1.12, 4.80) rot(0, 150, 0) no mesh [CanvasRenderer,Image]
    - Header pos(1.79, -1.12, 4.80) rot(0, 150, 0) no mesh [CanvasRenderer,Image]
      … 1 children
    - Glow_Btn_GoBed pos(1.77, -1.20, 4.79) rot(0, 150, 0) no mesh [CanvasRenderer,Image]
    - Btn_GoBed pos(1.76, -1.22, 4.78) rot(0, 150, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_BackToChair3 pos(1.40, -1.20, 4.58) rot(0, 150, 0) no mesh [CanvasRenderer,Image]
    - Btn_BackToChair3 pos(1.39, -1.22, 4.57) rot(0, 150, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_Gloves [off] pos(1.77, -1.30, 4.79) rot(0, 150, 0) no mesh [CanvasRenderer,Image]
    - Btn_Gloves [off] pos(1.76, -1.32, 4.78) rot(0, 150, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_Tourniquet [off] pos(1.52, -1.30, 4.65) rot(0, 150, 0) no mesh [CanvasRenderer,Image]
    - Btn_Tourniquet [off] pos(1.51, -1.32, 4.64) rot(0, 150, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_Alcohol [off] pos(1.28, -1.30, 4.50) rot(0, 150, 0) no mesh [CanvasRenderer,Image]
    - Btn_Alcohol [off] pos(1.27, -1.32, 4.50) rot(0, 150, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_Draw [off] pos(1.77, -1.40, 4.79) rot(0, 150, 0) no mesh [CanvasRenderer,Image]
    - Btn_Draw [off] pos(1.76, -1.42, 4.78) rot(0, 150, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_Release [off] pos(1.52, -1.40, 4.65) rot(0, 150, 0) no mesh [CanvasRenderer,Image]
    - Btn_Release [off] pos(1.51, -1.42, 4.64) rot(0, 150, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_Dispose [off] pos(1.28, -1.40, 4.50) rot(0, 150, 0) no mesh [CanvasRenderer,Image]
    - Btn_Dispose [off] pos(1.27, -1.42, 4.50) rot(0, 150, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - LabelTitle pos(1.76, -1.51, 4.78) rot(0, 150, 0) no mesh [ThaiTextNurse,CanvasRenderer,TextMeshProUGUI]
    - Glow_Btn_Label0 pos(1.77, -1.55, 4.79) rot(0, 150, 0) no mesh [CanvasRenderer,Image]
    - Btn_Label0 pos(1.76, -1.56, 4.78) rot(0, 150, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_Label1 pos(1.52, -1.55, 4.65) rot(0, 150, 0) no mesh [CanvasRenderer,Image]
    - Btn_Label1 pos(1.51, -1.56, 4.64) rot(0, 150, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_Label2 pos(1.28, -1.55, 4.50) rot(0, 150, 0) no mesh [CanvasRenderer,Image]
    - Btn_Label2 pos(1.27, -1.56, 4.50) rot(0, 150, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Status pos(1.76, -1.69, 4.78) rot(0, 150, 0) no mesh [ThaiTextNurse,CanvasRenderer,TextMeshProUGUI]
    - HandToolsHint pos(1.76, -1.32, 4.78) rot(0, 150, 0) no mesh [ThaiTextNurse,CanvasRenderer,TextMeshProUGUI]
    - EndExamBar pos(1.57, -2.09, 4.67) rot(0, 150, 0) no mesh []
      … 2 children
    - EndExamConfirm [off] pos(1.79, -1.12, 4.80) rot(0, 150, 0) no mesh []
      … 6 children
  - Station4_Analyzer_Panel pos(2.76, -1.58, 6.71) rot(0, 90, 0) no mesh [Canvas,CanvasScaler,GraphicRaycaster,VRCanvas,FaceViewer,EndExamButton]
    - Bg pos(2.76, -1.13, 7.07) rot(0, 90, 0) no mesh [CanvasRenderer,Image]
    - Header pos(2.76, -1.13, 7.07) rot(0, 90, 0) no mesh [CanvasRenderer,Image]
      … 1 children
    - LCD pos(2.76, -1.22, 7.03) rot(0, 90, 0) no mesh [CanvasRenderer,Image]
      … 1 children
    - Glow_Btn_LoadTube [off] pos(2.76, -1.53, 7.04) rot(0, 90, 0) no mesh [CanvasRenderer,Image]
    - Btn_LoadTube [off] pos(2.76, -1.54, 7.03) rot(0, 90, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_TestGlucose pos(2.76, -1.53, 7.04) rot(0, 90, 0) no mesh [CanvasRenderer,Image]
    - Btn_TestGlucose pos(2.76, -1.54, 7.03) rot(0, 90, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_TestLipid pos(2.76, -1.53, 6.71) rot(0, 90, 0) no mesh [CanvasRenderer,Image]
    - Btn_TestLipid pos(2.76, -1.54, 6.70) rot(0, 90, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Glow_Btn_RunTest pos(2.76, -1.63, 7.04) rot(0, 90, 0) no mesh [CanvasRenderer,Image]
    - Btn_RunTest pos(2.76, -1.64, 7.03) rot(0, 90, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - Status pos(2.76, -1.84, 7.03) rot(0, 90, 0) no mesh [ThaiTextNurse,CanvasRenderer,TextMeshProUGUI]
    - Glow_Btn_SaveBlood pos(2.76, -1.72, 7.04) rot(0, 90, 0) no mesh [CanvasRenderer,Image]
    - Btn_SaveBlood pos(2.76, -1.74, 7.03) rot(0, 90, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton]
      … 2 children
    - HandHint pos(2.76, -1.52, 7.03) rot(0, 90, 0) no mesh [ThaiTextNurse,CanvasRenderer,TextMeshProUGUI]
    - TubeHint pos(2.76, -1.92, 7.03) rot(0, 90, 0) no mesh [ThaiTextNurse,CanvasRenderer,TextMeshProUGUI]
    - EndExamBar pos(2.76, -2.04, 6.91) rot(0, 90, 0) no mesh []
      … 2 children
    - EndExamConfirm [off] pos(2.76, -1.13, 7.07) rot(0, 90, 0) no mesh []
      … 6 children
  - Station5_EMR_Panel pos(-1.32, -1.86, 6.56) rot(0, 63, 0) no mesh [Canvas,CanvasScaler,GraphicRaycaster,VRCanvas,FaceViewer,EndExamButton]
    - Bg pos(-1.48, -1.63, 6.88) rot(0, 63, 0) no mesh [CanvasRenderer,Image]
    - Header pos(-1.48, -1.63, 6.88) rot(0, 63, 0) no mesh [CanvasRenderer,Image]
      … 1 children
    - EMR pos(-1.47, -1.72, 6.85) rot(0, 63, 0) no mesh [ThaiTextNurse,CanvasRenderer,TextMeshProUGUI]
    - EndExamBar pos(-1.41, -2.11, 6.74) rot(0, 63, 0) no mesh []
      … 2 children
    - EndExamConfirm [off] pos(-1.48, -1.63, 6.88) rot(0, 63, 0) no mesh []
      … 6 children
  - Anchor_Anthro pos(1.73, -2.66, 8.25) rot(0, 0, 0) no mesh []
  - Anchor_Blood pos(2.17, -2.30, 6.83) rot(0, 0, 0) no mesh []
  - Scale_ControlBox pos(1.59, -2.20, 7.83) rot(0, 60, 0) mesh c(1.59, -2.66, 7.83) s(0.14, 1.05, 0.19) (y -3.19..-2.14) [MeshFilter,MeshRenderer]
    - Scale_ControlPole pos(1.59, -2.73, 7.83) rot(0, 0, 0) mesh c(1.59, -2.73, 7.83) s(0.02, 0.92, 0.04) (y -3.19..-2.26) [MeshFilter,MeshRenderer]
    - ZeroButton pos(1.56, -2.20, 7.81) rot(0, 240, 0) mesh c(1.55, -2.20, 7.83) s(0.06, 0.03, 0.09) (y -2.21..-2.18) [TouchButton3D]
      … 3 children
    - Scale_ZeroKey pos(1.59, -2.08, 7.83) rot(0, 0, 0) no mesh [Canvas,CanvasScaler,GraphicRaycaster,VRCanvas,FaceViewer]
      … 2 children
  - HeadPlate_Handle pos(2.06, -1.18, 8.16) rot(0, 0, 0) mesh c(2.06, -1.18, 8.16) s(0.05, 0.06, 0.05) (y -1.21..-1.15) [MeshFilter,MeshRenderer,BoxCollider(c(2.06, -1.18, 8.16) s(0.12, 0.08, 0.12)),Rigidbody,Grabbable,GrabGlow]
    - NameTag pos(2.06, -1.07, 8.16) rot(0, 0, 0) no mesh [Canvas,CanvasScaler,GuideArrow]
      … 1 children
  - WastePoint pos(1.95, -2.69, 6.95) rot(0, 0, 0) no mesh []
  - WipeGuide [off] pos(0.00, 0.00, 0.00) rot(0, 0, 0) no mesh [Canvas,CanvasScaler]
    - Ring pos(-0.05, 0.05, 0.00) rot(0, 0, 0) no mesh [CanvasRenderer,Image]
    - Progress pos(-0.05, 0.05, 0.00) rot(0, 0, 0) no mesh [CanvasRenderer,Image]
    - Arrow0 pos(0.05, 0.00, 0.00) rot(0, 0, 180) no mesh [CanvasRenderer,Image]
    - Arrow1 pos(0.00, 0.05, 0.00) rot(0, 0, 270) no mesh [CanvasRenderer,Image]
    - Arrow2 pos(-0.05, 0.00, 0.00) rot(0, 0, 0) no mesh [CanvasRenderer,Image]
    - Arrow3 pos(0.00, -0.05, 0.00) rot(0, 0, 90) no mesh [CanvasRenderer,Image]
    - Site pos(0.00, 0.00, 0.00) rot(0, 0, 0) no mesh [CanvasRenderer,Image]
    - Hint pos(-0.12, 0.10, 0.00) rot(0, 0, 0) no mesh [ThaiTextNurse,CanvasRenderer,TextMeshProUGUI]
  - ArmTargetReticle [off] pos(0.00, 0.00, 0.00) rot(0, 0, 0) no mesh [Canvas,CanvasScaler]
    - Ring pos(-0.03, 0.03, 0.00) rot(0, 0, 0) no mesh [CanvasRenderer,Image]
    - Dot pos(0.00, 0.00, 0.00) rot(0, 0, 0) no mesh [CanvasRenderer,Image]
  - NeedleLaser pos(0.00, 0.00, 0.00) rot(0, 0, 0) no mesh [LineRenderer]

## NewDoc_Room (furniture)
- NewDoc_Room pos(0.00, -3.20, 6.12) rot(270, 0, 0) mesh c(0.00, -5.82, 6.11) s(6.06, 10.86, 5.03) (y -11.25..-0.39) []
  - Chairs [off] pos(0.00, -3.20, 6.12) rot(270, 0, 0) mesh c(-1.99, -2.61, 5.85) s(2.04, 1.17, 1.18) (y -3.20..-2.02) [MeshFilter,MeshRenderer,MeshCollider(c(0.00, -3.20, 6.12) s(0.00, 0.00, 0.00))]
  - Doctor_Desk pos(0.71, -3.20, 6.12) rot(270, 0, 0) mesh c(-1.29, -2.60, 5.92) s(0.80, 1.19, 1.60) (y -3.20..-2.00) [MeshFilter,MeshRenderer,MeshCollider(c(-1.29, -2.60, 5.92) s(0.80, 1.19, 1.60))]
  - Door pos(0.00, -3.20, 6.12) rot(270, 0, 0) mesh c(-2.93, -2.12, 7.74) s(0.14, 2.15, 1.53) (y -3.19..-1.04) [MeshFilter,MeshRenderer,MeshCollider(c(-2.93, -2.12, 7.74) s(0.14, 2.15, 1.53))]
  - ExamBed pos(0.00, -3.20, 6.12) rot(270, 0, 0) mesh c(2.20, -2.76, 5.53) s(1.10, 0.87, 2.01) (y -3.20..-2.32) [MeshFilter,MeshRenderer,MeshCollider(c(2.20, -2.76, 5.53) s(1.10, 0.87, 2.01))]
  - Room_Shell pos(0.00, -3.20, 6.12) rot(270, 0, 0) mesh c(0.00, -1.80, 6.11) s(6.06, 2.80, 5.03) (y -3.20..-0.39) [MeshFilter,MeshRenderer,MeshCollider(c(0.00, -1.80, 6.11) s(6.06, 2.80, 5.03))]
  - Sink_Cabinet pos(0.00, -3.20, 6.12) rot(270, 0, 0) mesh c(-0.90, -2.05, 3.95) s(1.34, 2.30, 0.63) (y -3.20..-0.90) [MeshFilter,MeshRenderer,MeshCollider(c(-0.90, -2.05, 3.95) s(1.34, 2.30, 0.63))]
  - Supply_Shelf pos(0.00, -3.20, 6.12) rot(270, 0, 0) mesh c(0.60, -2.30, 3.78) s(0.90, 1.80, 0.32) (y -3.20..-1.40) [MeshFilter,MeshRenderer,MeshCollider(c(0.60, -2.30, 3.78) s(0.90, 1.80, 0.32))]
  - Wall_Decor_Equipment pos(0.00, -3.20, 6.12) rot(270, 0, 0) mesh c(-0.03, -5.90, 5.11) s(5.94, 10.71, 2.98) (y -11.25..-0.55) [MeshFilter,MeshRenderer,MeshCollider(c(-0.03, -5.90, 5.11) s(5.94, 10.71, 2.98))]
  - Window_Blinds pos(0.00, -3.20, 6.12) rot(270, 0, 0) mesh c(2.91, -1.55, 7.32) s(0.16, 1.22, 1.55) (y -2.16..-0.93) [MeshFilter,MeshRenderer,MeshCollider(c(2.91, -1.55, 7.32) s(0.16, 1.22, 1.55))]
- NewDoc_FrontWall pos(0.00, 0.00, 0.00) rot(0, 0, 0) mesh c(0.00, -1.80, 8.67) s(6.10, 2.80, 0.15) (y -3.20..-0.40) []
  - Wall_Upper pos(0.00, -1.32, 8.69) rot(0, 0, 0) mesh c(0.00, -1.32, 8.69) s(6.10, 1.85, 0.12) (y -2.25..-0.40) [MeshFilter,BoxCollider(c(0.00, -1.32, 8.69) s(6.10, 1.85, 0.12)),MeshRenderer]
  - Wall_Wainscot pos(0.00, -2.72, 8.69) rot(0, 0, 0) mesh c(0.00, -2.72, 8.69) s(6.10, 0.95, 0.12) (y -3.20..-2.25) [MeshFilter,BoxCollider(c(0.00, -2.72, 8.69) s(6.10, 0.95, 0.12)),MeshRenderer]
  - Rail pos(0.00, -2.27, 8.62) rot(0, 0, 0) mesh c(0.00, -2.27, 8.62) s(6.10, 0.04, 0.03) (y -2.29..-2.25) [MeshFilter,BoxCollider(c(0.00, -2.27, 8.62) s(6.10, 0.04, 0.03)),MeshRenderer]
  - Skirting pos(0.00, -3.14, 8.62) rot(0, 0, 0) mesh c(0.00, -3.14, 8.62) s(6.10, 0.11, 0.02) (y -3.20..-3.09) [MeshFilter,BoxCollider(c(0.00, -3.14, 8.62) s(6.10, 0.11, 0.02)),MeshRenderer]
- NewDoc_BP_SideTable pos(-2.00, -3.20, 4.70) rot(0, 0, 0) mesh c(-2.13, -2.82, 4.70) s(1.00, 0.75, 0.55) (y -3.20..-2.45) []
  - Top pos(-2.13, -2.46, 4.70) rot(0, 0, 0) mesh c(-2.13, -2.46, 4.70) s(1.00, 0.03, 0.55) (y -2.48..-2.45) [MeshFilter,BoxCollider(c(-2.13, -2.46, 4.70) s(1.00, 0.03, 0.55)),MeshRenderer]
  - Shelf pos(-2.00, -2.95, 4.70) rot(0, 0, 0) mesh c(-2.00, -2.95, 4.70) s(0.70, 0.02, 0.50) (y -2.96..-2.94) [MeshFilter,BoxCollider(c(-2.00, -2.95, 4.70) s(0.70, 0.02, 0.50)),MeshRenderer]
  - Leg_0 pos(-2.59, -2.84, 4.46) rot(0, 0, 0) mesh c(-2.59, -2.84, 4.46) s(0.03, 0.72, 0.03) (y -3.20..-2.48) [MeshFilter,CapsuleCollider(c(-2.59, -2.84, 4.46) s(0.03, 0.72, 0.03)),MeshRenderer]
  - Leg_1 pos(-1.66, -2.84, 4.46) rot(0, 0, 0) mesh c(-1.66, -2.84, 4.46) s(0.03, 0.72, 0.03) (y -3.20..-2.48) [MeshFilter,CapsuleCollider(c(-1.66, -2.84, 4.46) s(0.03, 0.72, 0.03)),MeshRenderer]
  - Leg_2 pos(-2.59, -2.84, 4.94) rot(0, 0, 0) mesh c(-2.59, -2.84, 4.94) s(0.03, 0.72, 0.03) (y -3.20..-2.48) [MeshFilter,CapsuleCollider(c(-2.59, -2.84, 4.94) s(0.03, 0.72, 0.03)),MeshRenderer]
  - Leg_3 pos(-1.66, -2.84, 4.94) rot(0, 0, 0) mesh c(-1.66, -2.84, 4.94) s(0.03, 0.72, 0.03) (y -3.20..-2.48) [MeshFilter,CapsuleCollider(c(-1.66, -2.84, 4.94) s(0.03, 0.72, 0.03)),MeshRenderer]
- NewDoc_Chairs pos(0.00, 0.00, 0.00) rot(0, 0, 0) mesh c(-1.68, -2.61, 5.92) s(2.65, 1.17, 1.26) (y -3.20..-2.02) []
  - Chair_Doctor pos(-2.65, -3.20, 5.91) rot(270, 180, 0) mesh c(-2.65, -2.61, 5.91) s(0.71, 1.17, 0.62) (y -3.20..-2.02) [MeshFilter,MeshRenderer,MeshCollider(c(-2.65, -2.61, 5.91) s(0.71, 1.17, 0.62))]
  - Chair_Patient_1 pos(-0.64, -3.20, 5.57) rot(270, 176, 0) mesh c(-0.64, -2.75, 5.57) s(0.58, 0.90, 0.57) (y -3.20..-2.30) [MeshFilter,MeshRenderer,MeshCollider(c(-0.64, -2.75, 5.57) s(0.58, 0.90, 0.57))]
  - Chair_Patient_2 pos(-0.64, -3.20, 6.27) rot(270, 182, 0) mesh c(-0.64, -2.75, 6.27) s(0.56, 0.90, 0.55) (y -3.20..-2.30) [MeshFilter,MeshRenderer,MeshCollider(c(-0.64, -2.75, 6.27) s(0.56, 0.90, 0.55))]
- CasePatient pos(-0.62, -3.20, 5.57) rot(0, 275, 0) no mesh [CasePatientSpawner]
  - SeatPoint pos(-0.62, -2.65, 5.57) rot(0, 275, 0) no mesh []
  - CaseLabel pos(-0.62, -1.63, 5.57) rot(0, 95, 0) no mesh [Canvas,CanvasScaler,FaceViewer]
    … 2 children
  - PatientSpeech [off] pos(-0.62, -1.67, 5.57) rot(0, 95, 0) no mesh [Canvas,CanvasScaler,GraphicRaycaster,VRCanvas,GuideArrow]
    … 2 children
- HistoryFolder pos(-1.05, -1.85, 4.58) rot(0, 131, 0) no mesh [Canvas,CanvasScaler,GraphicRaycaster,VRCanvas,HistoryTakingPanel,GazeFollowPanel]
  - Tab pos(-0.63, -1.38, 5.06) rot(0, 131, 0) no mesh [CanvasRenderer,Image]
  - Folder pos(-0.61, -1.39, 5.09) rot(0, 131, 0) no mesh [CanvasRenderer,Image]
    … 4 children
- InstrumentArrows [off] pos(0.00, 0.00, 0.00) rot(0, 0, 0) no mesh []
  - Arrow_Station_1_Weight_Height pos(1.70, -1.12, 8.24) rot(0, 0, 0) no mesh [GuideArrow]
    … 1 children
  - Arrow_BP_Monitor_Cuffs pos(-2.13, -1.91, 4.55) rot(0, 0, 0) no mesh [GuideArrow]
    … 1 children
  - Arrow_Blood_Collection_Set pos(2.48, -1.95, 7.98) rot(0, 0, 0) no mesh [GuideArrow]
    … 1 children
  - Arrow_Blood_Analyzer pos(2.53, -1.86, 7.38) rot(0, 0, 0) no mesh [GuideArrow]
    … 1 children
  - Arrow_07_EMR_Tablet_BMI pos(-1.32, -1.93, 6.36) rot(0, 0, 0) no mesh [GuideArrow]
    … 1 children
- BMI_Pointer [off] pos(-1.24, -2.36, 6.06) rot(0, 70, 0) no mesh [Canvas,CanvasScaler,GuideArrow]
  - Arrow pos(-1.30, -2.33, 6.24) rot(0, 70, 90) no mesh [CanvasRenderer,Image]
  - Label pos(-1.27, -2.33, 6.16) rot(0, 70, 0) no mesh [CanvasRenderer,Image]
    … 1 children
- CuffHomeMarker [off] pos(-2.00, -2.44, 4.70) rot(0, 0, 0) no mesh [Canvas,CanvasScaler,GuideArrow]
  - Bg pos(-2.09, -2.41, 4.70) rot(0, 0, 0) no mesh [CanvasRenderer,Image]
    … 1 children
- ExamToolbar pos(-1.69, -1.58, 8.60) rot(0, 0, 0) no mesh [Canvas,CanvasScaler,GraphicRaycaster,VRCanvas,ExamToolbar]
  - Content [off] pos(-2.39, -1.20, 8.60) rot(0, 0, 0) no mesh []
    … 4 children
- NextPanel pos(-1.12, -2.22, 5.83) rot(0, 90, 0) no mesh [Canvas,CanvasScaler,GraphicRaycaster,CanvasFollowCamera(disabled)]
  - Background_Image pos(-1.12, -2.22, 5.83) rot(0, 90, 0) no mesh [CanvasRenderer,Image]
  - Tutorial_Panel pos(-1.12, -2.22, 5.83) rot(0, 90, 0) no mesh [CanvasRenderer,Image]
    … 2 children

## Scale / stadiometer / buttons (detail)
- XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/Green Gloves Left pos(-1.950, -2.269, 6.074) rot(355, 90, 90) mesh c(-1.94, -2.30, 6.11) s(0.24, 0.21, 0.15) (y -2.41..-2.20) [HandCollision]
- XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/Green Gloves Left/Green Gloves Left pos(-1.950, -2.269, 6.074) rot(355, 90, 90) mesh c(-1.94, -2.30, 6.11) s(0.24, 0.21, 0.15) (y -2.41..-2.20) [Animator(disabled),HandPoser,AutoPoser,SkeletonVisualizer]
- XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/CustomHandLeftGreen [off] pos(-1.950, -2.269, 6.074) rot(355, 90, 90) mesh c(-1.95, -2.30, 6.11) s(0.29, 0.31, 0.24) (y -2.45..-2.14) [Rigidbody,HandCollision,DamageCollider,HandPoser,AutoPoser]
- XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/CustomHandLeftIKBones/l_hand_skeletal_lowres/hands:l_hand_world/DynamicWristHolder/UpperWrist/Bone/Anchor/ScaleBetween [off] pos(-2.087, -2.273, 6.133) rot(356, 260, 355) mesh c(-2.09, -2.27, 6.13) s(0.10, 0.02, 0.03) (y -2.28..-2.26) [ScaleBetweenPoints]
- XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/CustomHandLeftIKBones/l_hand_skeletal_lowres/hands:l_hand_world/DynamicWristHolder/LowerWrist/Bone/Anchor/ScaleBetween [off] pos(-2.094, -2.306, 6.129) rot(356, 260, 355) mesh c(-2.09, -2.31, 6.13) s(0.10, 0.02, 0.03) (y -2.32..-2.30) [ScaleBetweenPoints]
- XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/CustomHandLeftIKBones/LowerArm/UpperArm/Bones/UpperJoint/Bone/Anchor/ScaleBetween [off] pos(-2.344, -2.207, 6.087) rot(302, 266, 335) mesh c(-2.34, -2.21, 6.09) s(0.07, 0.09, 0.02) (y -2.25..-2.16) [ScaleBetweenPoints]
- XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/CustomHandLeftIKBones/LowerArm/UpperArm/Bones/LowerJoint/Bone/Anchor/ScaleBetween [off] pos(-2.371, -2.225, 6.070) rot(302, 266, 335) mesh c(-2.37, -2.22, 6.07) s(0.07, 0.09, 0.02) (y -2.27..-2.18) [ScaleBetweenPoints]
- XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/Scroll View/Scrollbar Horizontal/Sliding Area/Handle [off] pos(-1.763, -2.335, 6.040) rot(7, 13, 333) no mesh [CanvasRenderer]
- XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu/Scroll View/Scrollbar Vertical/Sliding Area/Handle [off] pos(-1.573, -2.302, 6.002) rot(7, 13, 333) no mesh [CanvasRenderer,Image]
- XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/RightHandAnchor/RightControllerAnchor/RightController/ModelsRight/Green Gloves Right pos(-1.950, -2.269, 5.686) rot(355, 90, 270) mesh c(-1.94, -2.30, 5.65) s(0.24, 0.21, 0.15) (y -2.41..-2.20) [Animator(disabled),HandPoser,AutoPoser,SkeletonVisualizer,HandCollision]
- XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/RightHandAnchor/RightControllerAnchor/RightController/ModelsRight/CustomHandRightGreen [off] pos(-1.950, -2.269, 5.686) rot(355, 90, 270) mesh c(-1.95, -2.30, 5.65) s(0.29, 0.31, 0.24) (y -2.45..-2.14) [Rigidbody,HandCollision,DamageCollider,HandPoser,AutoPoser]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer pos(2.060, -3.195, 8.280) rot(0, 180, 0) mesh c(2.06, -2.14, 8.28) s(0.33, 2.10, 0.48) (y -3.20..-1.09) []
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_FootPlate pos(2.060, -3.183, 8.240) rot(270, 180, 0) mesh c(2.06, -3.18, 8.24) s(0.33, 0.02, 0.40) (y -3.20..-3.17) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_HeadBoard pos(2.060, -1.465, 8.280) rot(270, 180, 0) mesh c(2.06, -1.47, 8.28) s(0.06, 0.02, 0.28) (y -1.47..-1.46) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Pointer pos(2.060, -1.475, 8.406) rot(270, 180, 0) mesh c(2.06, -1.48, 8.41) s(0.03, 0.00, 0.00) (y -1.48..-1.47) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_ReadWindow pos(2.060, -1.475, 8.408) rot(270, 180, 0) mesh c(2.06, -1.48, 8.41) s(0.04, 0.02, 0.00) (y -1.49..-1.47) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_RearFoot pos(2.060, -3.180, 8.490) rot(270, 180, 0) mesh c(2.06, -3.18, 8.49) s(0.30, 0.03, 0.06) (y -3.20..-3.17) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Rod pos(2.060, -2.135, 8.440) rot(270, 180, 0) mesh c(2.06, -2.14, 8.44) s(0.05, 2.05, 0.03) (y -3.16..-1.11) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_ScaleStrip pos(2.060, -2.135, 8.425) rot(270, 180, 0) mesh c(2.06, -2.14, 8.42) s(0.02, 1.95, 0.00) (y -3.11..-1.16) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Slider pos(2.060, -1.475, 8.440) rot(270, 180, 0) mesh c(2.06, -1.48, 8.44) s(0.08, 0.07, 0.06) (y -1.51..-1.44) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_0 pos(2.056, -3.095, 8.423) rot(270, 180, 0) mesh c(2.06, -3.10, 8.42) s(0.02, 0.00, 0.00) (y -3.10..-3.09) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_1 pos(2.056, -2.995, 8.423) rot(270, 180, 0) mesh c(2.06, -3.00, 8.42) s(0.01, 0.00, 0.00) (y -3.00..-2.99) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_2 pos(2.056, -2.895, 8.423) rot(270, 180, 0) mesh c(2.06, -2.90, 8.42) s(0.01, 0.00, 0.00) (y -2.90..-2.89) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_3 pos(2.056, -2.795, 8.423) rot(270, 180, 0) mesh c(2.06, -2.80, 8.42) s(0.01, 0.00, 0.00) (y -2.80..-2.79) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_4 pos(2.056, -2.695, 8.423) rot(270, 180, 0) mesh c(2.06, -2.70, 8.42) s(0.01, 0.00, 0.00) (y -2.70..-2.69) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_5 pos(2.056, -2.595, 8.423) rot(270, 180, 0) mesh c(2.06, -2.60, 8.42) s(0.02, 0.00, 0.00) (y -2.60..-2.59) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_6 pos(2.056, -2.495, 8.423) rot(270, 180, 0) mesh c(2.06, -2.50, 8.42) s(0.01, 0.00, 0.00) (y -2.50..-2.49) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_7 pos(2.056, -2.395, 8.423) rot(270, 180, 0) mesh c(2.06, -2.40, 8.42) s(0.01, 0.00, 0.00) (y -2.40..-2.39) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_8 pos(2.056, -2.295, 8.423) rot(270, 180, 0) mesh c(2.06, -2.30, 8.42) s(0.01, 0.00, 0.00) (y -2.30..-2.29) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_9 pos(2.056, -2.195, 8.423) rot(270, 180, 0) mesh c(2.06, -2.20, 8.42) s(0.01, 0.00, 0.00) (y -2.20..-2.19) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_10 pos(2.056, -2.095, 8.423) rot(270, 180, 0) mesh c(2.06, -2.10, 8.42) s(0.02, 0.00, 0.00) (y -2.10..-2.09) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_11 pos(2.056, -1.995, 8.423) rot(270, 180, 0) mesh c(2.06, -2.00, 8.42) s(0.01, 0.00, 0.00) (y -2.00..-1.99) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_12 pos(2.056, -1.895, 8.423) rot(270, 180, 0) mesh c(2.06, -1.90, 8.42) s(0.01, 0.00, 0.00) (y -1.90..-1.89) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_13 pos(2.056, -1.795, 8.423) rot(270, 180, 0) mesh c(2.06, -1.80, 8.42) s(0.01, 0.00, 0.00) (y -1.80..-1.79) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_14 pos(2.056, -1.695, 8.423) rot(270, 180, 0) mesh c(2.06, -1.70, 8.42) s(0.01, 0.00, 0.00) (y -1.70..-1.69) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_15 pos(2.056, -1.595, 8.423) rot(270, 180, 0) mesh c(2.06, -1.60, 8.42) s(0.02, 0.00, 0.00) (y -1.60..-1.59) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_16 pos(2.056, -1.495, 8.423) rot(270, 180, 0) mesh c(2.06, -1.50, 8.42) s(0.01, 0.00, 0.00) (y -1.50..-1.49) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_17 pos(2.056, -1.395, 8.423) rot(270, 180, 0) mesh c(2.06, -1.40, 8.42) s(0.01, 0.00, 0.00) (y -1.40..-1.39) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_18 pos(2.056, -1.295, 8.423) rot(270, 180, 0) mesh c(2.06, -1.30, 8.42) s(0.01, 0.00, 0.00) (y -1.30..-1.29) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_19 pos(2.056, -1.195, 8.423) rot(270, 180, 0) mesh c(2.06, -1.20, 8.42) s(0.01, 0.00, 0.00) (y -1.20..-1.19) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Stadiometer/Stadio_Tick_20 pos(2.056, -1.095, 8.423) rot(270, 180, 0) mesh c(2.06, -1.10, 8.42) s(0.02, 0.00, 0.00) (y -1.10..-1.09) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Digital_Scale pos(1.410, -3.195, 8.230) rot(0, 180, 0) mesh c(1.41, -3.17, 8.23) s(0.47, 0.06, 0.54) (y -3.20..-3.14) []
- Medical_Equipment/Station_1_Weight_Height/Digital_Scale/Scale_Base pos(1.410, -3.195, 8.262) rot(270, 180, 0) mesh c(1.41, -3.17, 8.26) s(0.47, 0.04, 0.47) (y -3.19..-3.15) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Digital_Scale/Scale_ButtonRing pos(1.410, -3.195, 8.262) rot(270, 180, 0) mesh c(1.41, -3.14, 8.13) s(0.05, 0.00, 0.05) (y -3.14..-3.14) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Digital_Scale/Scale_DisplayPanel pos(1.410, -3.195, 8.262) rot(270, 180, 0) mesh c(1.41, -3.16, 8.00) s(0.28, 0.00, 0.07) (y -3.16..-3.16) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Digital_Scale/Scale_DisplayPod pos(1.410, -3.195, 8.262) rot(270, 180, 0) mesh c(1.41, -3.17, 8.00) s(0.30, 0.03, 0.07) (y -3.19..-3.16) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Digital_Scale/Scale_Foot_1 pos(1.410, -3.195, 8.262) rot(270, 180, 0) mesh c(1.61, -3.19, 8.46) s(0.03, 0.01, 0.03) (y -3.20..-3.19) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Digital_Scale/Scale_Foot_2 pos(1.410, -3.195, 8.262) rot(270, 180, 0) mesh c(1.21, -3.19, 8.46) s(0.03, 0.01, 0.03) (y -3.20..-3.19) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Digital_Scale/Scale_Foot_3 pos(1.410, -3.195, 8.262) rot(270, 180, 0) mesh c(1.61, -3.19, 8.06) s(0.03, 0.01, 0.03) (y -3.20..-3.19) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Digital_Scale/Scale_Foot_4 pos(1.410, -3.195, 8.262) rot(270, 180, 0) mesh c(1.21, -3.19, 8.06) s(0.03, 0.01, 0.03) (y -3.20..-3.19) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Digital_Scale/Scale_LevelButton pos(1.410, -3.195, 8.262) rot(270, 180, 0) mesh c(1.41, -3.14, 8.13) s(0.04, 0.00, 0.04) (y -3.14..-3.14) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Digital_Scale/Scale_PodNeck pos(1.410, -3.195, 8.262) rot(270, 180, 0) mesh c(1.41, -3.18, 8.03) s(0.20, 0.01, 0.02) (y -3.19..-3.18) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Digital_Scale/Scale_RubberMat pos(1.410, -3.195, 8.262) rot(270, 180, 0) mesh c(1.41, -3.14, 8.27) s(0.41, 0.00, 0.41) (y -3.15..-3.14) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_1_Weight_Height/Digital_Scale/Scale_SideSwitch pos(1.410, -3.195, 8.262) rot(270, 180, 0) mesh c(1.26, -3.17, 8.00) s(0.01, 0.01, 0.02) (y -3.18..-3.17) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_2_BP_EMR_Desk/BP_Monitor_Cuffs/BP_Handle pos(-2.120, -2.270, 4.515) rot(270, 0, 0) mesh c(-2.12, -2.27, 4.52) s(0.12, 0.01, 0.02) (y -2.28..-2.26) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_2_BP_EMR_Desk/BP_Monitor_Cuffs/BP_Handle_L pos(-2.065, -2.280, 4.515) rot(270, 0, 0) mesh c(-2.07, -2.28, 4.52) s(0.01, 0.02, 0.02) (y -2.29..-2.27) [MeshFilter,MeshRenderer]
- Medical_Equipment/Station_2_BP_EMR_Desk/BP_Monitor_Cuffs/BP_Handle_R pos(-2.175, -2.280, 4.515) rot(270, 0, 0) mesh c(-2.17, -2.28, 4.52) s(0.01, 0.02, 0.02) (y -2.29..-2.27) [MeshFilter,MeshRenderer]
- ExamStations/ScaleSpot pos(1.410, -3.139, 8.230) rot(0, 180, 0) no mesh []
- ExamStations/StadiometerSpot pos(2.060, -3.195, 8.160) rot(0, 180, 0) no mesh []
- ExamStations/Stadiometer_HeadPlate pos(2.060, -1.195, 8.160) rot(0, 0, 0) mesh c(2.06, -1.20, 8.16) s(0.22, 0.02, 0.20) (y -1.20..-1.19) [MeshFilter,MeshRenderer,HeightSlider]
- ExamStations/Scale_ControlBox pos(1.586, -2.195, 7.830) rot(0, 60, 0) mesh c(1.59, -2.66, 7.83) s(0.14, 1.05, 0.19) (y -3.19..-2.14) [MeshFilter,MeshRenderer]
- ExamStations/Scale_ControlBox/Scale_ControlPole pos(1.586, -2.725, 7.830) rot(0, 0, 0) mesh c(1.59, -2.73, 7.83) s(0.02, 0.92, 0.04) (y -3.19..-2.26) [MeshFilter,MeshRenderer]
- ExamStations/Scale_ControlBox/ZeroButton pos(1.558, -2.195, 7.813) rot(0, 240, 0) mesh c(1.55, -2.20, 7.83) s(0.06, 0.03, 0.09) (y -2.21..-2.18) [TouchButton3D]
- ExamStations/Scale_ControlBox/Scale_ZeroKey pos(1.586, -2.080, 7.830) rot(0, 0, 0) no mesh [Canvas,CanvasScaler,GraphicRaycaster,VRCanvas,FaceViewer]
- ExamStations/Scale_ControlBox/Scale_ZeroKey/Glow_Btn_Zero pos(1.556, -2.052, 7.846) rot(0, 0, 0) no mesh [CanvasRenderer,Image]
- ExamStations/Scale_ControlBox/Scale_ZeroKey/Btn_Zero pos(1.558, -2.057, 7.845) rot(0, 0, 0) no mesh [CanvasRenderer,Image,Button,VRPokeButton,UseToolButton]
- ExamStations/HeadPlate_Handle pos(2.060, -1.175, 8.160) rot(0, 0, 0) mesh c(2.06, -1.18, 8.16) s(0.05, 0.06, 0.05) (y -1.21..-1.15) [MeshFilter,MeshRenderer,BoxCollider(c(2.06, -1.18, 8.16) s(0.12, 0.08, 0.12)),Rigidbody,Grabbable,GrabGlow]
- TouchButton3D Medical_Equipment/Station_2_BP_EMR_Desk/BP_Monitor_Cuffs/BP_Btn_Start action bp_start radius 0.045 cap -
- TouchButton3D ExamStations/Scale_ControlBox/ZeroButton action scale_zero radius 0.035 cap Cap
- HeightSlider ExamStations/Stadiometer_HeadPlate topY -1.195 handle ExamStations/HeadPlate_Handle MeshFilter,MeshRenderer,BoxCollider(c(2.06, -1.18, 8.16) s(0.12, 0.08, 0.12)),Rigidbody,Grabbable,GrabGlow

## Blood tools (BloodTool)
- tourniquet Medical_Equipment/Station_3_Blood_Draw/Blood_Collection_Set/Tool_Tourniquet pos(2.340, -2.422, 7.880) mesh c(2.34, -2.42, 7.88) s(0.26, 0.00, 0.02) (y -2.42..-2.42) [BoxCollider(c(2.34, -2.39, 7.88) s(0.31, 0.10, 0.11)),Rigidbody,Grabbable,BloodTool,GrabGlow]
  grab: type Inherit/Inherit physics Kinematic mech Precise parentToHands False snapHand True remote True points 0
  fields: tool=tourniquet; reach=0.17; tipRadius=0.012; debugHeld=False; debugAimed=False; cotton=Dry; 
- cuff_XL Medical_Equipment/Station_2_BP_EMR_Desk/BP_Monitor_Cuffs/Tool_Cuff_XL pos(-1.745, -2.437, 4.787) mesh c(-1.75, -2.44, 4.79) s(0.16, 0.01, 0.30) (y -2.44..-2.43) [BoxCollider(c(-1.75, -2.44, 4.79) s(0.18, 0.04, 0.32)),Rigidbody,Grabbable,GrabGlow,BloodTool]
  grab: type Inherit/Inherit physics Kinematic mech Precise parentToHands False snapHand True remote True points 0
  fields: tool=cuff_XL; reach=0.17; tipRadius=0.012; debugHeld=False; debugAimed=False; cotton=Dry; 
- cotton Medical_Equipment/Station_3_Blood_Draw/Blood_Collection_Set/Cotton_Jar/Cotton_Ball_3 pos(2.280, -2.406, 7.643) mesh c(2.28, -2.41, 7.64) s(0.03, 0.03, 0.03) (y -2.42..-2.39) [BoxCollider(c(2.28, -2.41, 7.64) s(0.04, 0.04, 0.04)),Rigidbody,Grabbable,GrabGlow,BloodTool]
  grab: type Inherit/Inherit physics Kinematic mech Precise parentToHands False snapHand True remote True points 0
  fields: tool=cotton; reach=0.12; tipRadius=0.015; debugHeld=False; debugAimed=False; cotton=Dry; 
- cotton Medical_Equipment/Station_3_Blood_Draw/Blood_Collection_Set/Cotton_Jar/Cotton_Ball_4 pos(2.298, -2.342, 7.666) mesh c(2.30, -2.34, 7.67) s(0.03, 0.03, 0.03) (y -2.36..-2.33) [BoxCollider(c(2.30, -2.34, 7.67) s(0.04, 0.04, 0.04)),Rigidbody,Grabbable,GrabGlow,BloodTool]
  grab: type Inherit/Inherit physics Kinematic mech Precise parentToHands False snapHand True remote True points 0
  fields: tool=cotton; reach=0.12; tipRadius=0.015; debugHeld=False; debugAimed=False; cotton=Dry; 
- cotton Medical_Equipment/Station_3_Blood_Draw/Blood_Collection_Set/Cotton_Jar/Cotton_Ball_1 pos(2.309, -2.406, 7.660) mesh c(2.31, -2.41, 7.66) s(0.03, 0.03, 0.03) (y -2.42..-2.39) [BoxCollider(c(2.31, -2.41, 7.66) s(0.04, 0.04, 0.04)),Rigidbody,Grabbable,GrabGlow,BloodTool]
  grab: type Inherit/Inherit physics Kinematic mech Precise parentToHands False snapHand True remote True points 0
  fields: tool=cotton; reach=0.12; tipRadius=0.015; debugHeld=False; debugAimed=False; cotton=Dry; 
- needle Medical_Equipment/Station_3_Blood_Draw/Blood_Collection_Set/Tool_Needle pos(2.651, -2.406, 7.970) mesh c(2.65, -2.41, 7.97) s(0.13, 0.04, 0.26) (y -2.42..-2.39) [BoxCollider(c(2.65, -2.41, 7.97) s(0.16, 0.07, 0.28)),Rigidbody,Grabbable,BloodTool,GrabGlow]
  grab: type Inherit/Inherit physics Kinematic mech Precise parentToHands False snapHand True remote True points 0
  fields: tool=needle; reach=0.17; tipRadius=0.012; debugHeld=False; debugAimed=False; cotton=Dry; 
- cotton Medical_Equipment/Station_3_Blood_Draw/Blood_Collection_Set/Tool_Cotton [off] pos(2.600, -2.395, 7.841) mesh c(2.60, -2.39, 7.84) s(0.03, 0.03, 0.03) (y -2.41..-2.38) [BoxCollider(c(2.60, -2.39, 7.84) s(0.00, 0.00, 0.00)),Rigidbody,Grabbable,BloodTool,GrabGlow]
  grab: type Inherit/Inherit physics Kinematic mech Precise parentToHands False snapHand True remote True points 0
  fields: tool=cotton; reach=0.17; tipRadius=0.012; debugHeld=False; debugAimed=False; cotton=Dry; 
- cuff_L Medical_Equipment/Station_2_BP_EMR_Desk/BP_Monitor_Cuffs/Tool_Cuff_L pos(-1.998, -2.437, 4.809) mesh c(-2.00, -2.44, 4.81) s(0.15, 0.01, 0.25) (y -2.44..-2.43) [BoxCollider(c(-2.00, -2.44, 4.81) s(0.17, 0.04, 0.27)),Rigidbody,Grabbable,GrabGlow,BloodTool]
  grab: type Inherit/Inherit physics Kinematic mech Precise parentToHands False snapHand True remote True points 0
  fields: tool=cuff_L; reach=0.17; tipRadius=0.012; debugHeld=False; debugAimed=False; cotton=Dry; 
- cuff_M Medical_Equipment/Station_2_BP_EMR_Desk/BP_Monitor_Cuffs/Tool_Cuff_M pos(-2.252, -2.437, 4.831) mesh c(-2.25, -2.44, 4.83) s(0.14, 0.01, 0.21) (y -2.44..-2.43) [BoxCollider(c(-2.25, -2.44, 4.83) s(0.16, 0.04, 0.23)),Rigidbody,Grabbable,GrabGlow,BloodTool]
  grab: type Inherit/Inherit physics Kinematic mech Precise parentToHands False snapHand True remote True points 0
  fields: tool=cuff_M; reach=0.17; tipRadius=0.012; debugHeld=False; debugAimed=False; cotton=Dry; 
- tube ExamStations/BloodTube pos(0.000, 0.000, 0.000) mesh c(0.00, 0.01, 0.00) s(0.02, 0.11, 0.02) (y -0.05..0.06) [MeshFilter,MeshRenderer,BoxCollider(c(0.00, 0.00, 0.00) s(0.05, 0.12, 0.05)),Rigidbody,Grabbable,GrabGlow,BloodTool]
  grab: type Inherit/Inherit physics Kinematic mech Precise parentToHands False snapHand True remote True points 0
  fields: tool=tube; reach=0.17; tipRadius=0.012; debugHeld=False; debugAimed=False; cotton=Dry; 
- cuff_S Medical_Equipment/Station_2_BP_EMR_Desk/BP_Monitor_Cuffs/Tool_Cuff_S pos(-2.505, -2.437, 4.853) mesh c(-2.51, -2.44, 4.85) s(0.13, 0.01, 0.17) (y -2.44..-2.43) [BoxCollider(c(-2.51, -2.44, 4.85) s(0.15, 0.04, 0.19)),Rigidbody,Grabbable,GrabGlow,BloodTool]
  grab: type Inherit/Inherit physics Kinematic mech Precise parentToHands False snapHand True remote True points 0
  fields: tool=cuff_S; reach=0.17; tipRadius=0.012; debugHeld=False; debugAimed=False; cotton=Dry; 
- alcohol Medical_Equipment/Station_3_Blood_Draw/Blood_Collection_Set/Tool_AlcoholSwab [off] pos(2.668, -2.414, 7.841) mesh c(2.67, -2.41, 7.84) s(0.06, 0.01, 0.06) (y -2.41..-2.41) [BoxCollider(c(2.67, -2.41, 7.84) s(0.00, 0.00, 0.00)),Rigidbody,Grabbable,BloodTool,GrabGlow]
  grab: type Inherit/Inherit physics Kinematic mech Precise parentToHands False snapHand True remote True points 0
  fields: tool=alcohol; reach=0.17; tipRadius=0.012; debugHeld=False; debugAimed=False; cotton=Dry; 
- cotton Medical_Equipment/Station_3_Blood_Draw/Blood_Collection_Set/Cotton_Jar/Cotton_Ball_2 pos(2.280, -2.406, 7.677) mesh c(2.28, -2.41, 7.68) s(0.03, 0.03, 0.03) (y -2.42..-2.39) [BoxCollider(c(2.28, -2.41, 7.68) s(0.04, 0.04, 0.04)),Rigidbody,Grabbable,GrabGlow,BloodTool]
  grab: type Inherit/Inherit physics Kinematic mech Precise parentToHands False snapHand True remote True points 0
  fields: tool=cotton; reach=0.12; tipRadius=0.015; debugHeld=False; debugAimed=False; cotton=Dry; 
- cotton Medical_Equipment/Station_3_Blood_Draw/Blood_Collection_Set/Cotton_Jar/Cotton_Ball_5 pos(2.278, -2.347, 7.650) mesh c(2.28, -2.35, 7.65) s(0.03, 0.03, 0.03) (y -2.36..-2.33) [BoxCollider(c(2.28, -2.35, 7.65) s(0.04, 0.04, 0.04)),Rigidbody,Grabbable,GrabGlow,BloodTool]
  grab: type Inherit/Inherit physics Kinematic mech Precise parentToHands False snapHand True remote True points 0
  fields: tool=cotton; reach=0.12; tipRadius=0.015; debugHeld=False; debugAimed=False; cotton=Dry; 
- gloves Medical_Equipment/Station_3_Blood_Draw/Blood_Collection_Set/Tool_Gloves pos(2.320, -2.414, 8.130) mesh c(2.32, -2.41, 8.13) s(0.23, 0.02, 0.21) (y -2.42..-2.41) [BoxCollider(c(2.32, -2.41, 8.13) s(0.25, 0.06, 0.23)),Rigidbody,Grabbable,BloodTool,GrabGlow]
  grab: type Inherit/Inherit physics Kinematic mech Precise parentToHands False snapHand True remote True points 0
  fields: tool=gloves; reach=0.17; tipRadius=0.012; debugHeld=False; debugAimed=False; cotton=Dry; 

## Laser pointer / UI input
- GraphicRaycaster NextPanel active True enabled True: 
- UITrigger XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/CustomHandLeftGreen/r_hand_skeletal_lowres/hands:r_hand_world/hands:b_r_hand/hands:b_r_index1/hands:b_r_index2/hands:b_r_index3/UI Trigger active False enabled True: 
- UITrigger XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/LeftPhysicalHand/GhostHandHolder/GhostHand/r_hand_skeletal_lowres/hands:r_hand_world/hands:b_r_hand/hands:b_r_index1/hands:b_r_index2/hands:b_r_index3/UI Trigger active False enabled True: 
- UITrigger XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/RightHandAnchor/RightControllerAnchor/RightController/ModelsRight/Green Gloves Right/hands:r_hand_world/hands:b_r_hand/hands:b_r_index1/hands:b_r_index2/hands:b_r_index3/UI Trigger (1) active True enabled True: 
- UITrigger XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/LeftPhysicalHand/HandCollisionHolder/HandCollision/r_hand_skeletal_lowres/hands:r_hand_world/hands:b_r_hand/hands:b_r_index1/hands:b_r_index2/hands:b_r_index3/UI Trigger active False enabled True: 
- UITrigger XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/Green Gloves Left/Green Gloves Left/hands:r_hand_world/hands:b_r_hand/hands:b_r_index1/hands:b_r_index2/hands:b_r_index3/UI Trigger active True enabled True: 
- GraphicRaycaster ExamToolbar active True enabled True: 
- GraphicRaycaster ExamStations/Station4_Analyzer_Panel active True enabled True: 
- UITrigger XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/CustomHandLeftBlackNew/hands_r_gloves_mat06/hands:r_hand_world/hands:b_r_hand/hands:b_r_index1/hands:b_r_index2/hands:b_r_index3/UI Trigger active False enabled True: 
- UITrigger XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/CustomHandLeftIK/r_hand_skeletal_lowres/hands:r_hand_world/hands:b_r_hand/hands:b_r_index1/hands:b_r_index2/hands:b_r_index3/UI Trigger active False enabled True: 
- UIPointer XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/RightHandAnchor/RightControllerAnchor/RightController/RightHandPointer active True enabled True: ControllerSide=Right; AutoUpdateUITransforms=True; cursor=UICursor; HidePointerIfNoObjectsFound=False; FixedPointerLength=10; CursorScaling=True; CursorMinScale=0.6; CursorMaxScale=6; LineDistanceModifier=1; lineRenderer=RightHandPointer; 
- UITrigger XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/CustomHandLeftBlack/r_hand_skeletal_lowres/hands:r_hand_world/hands:b_r_hand/hands:b_r_index1/hands:b_r_index2/hands:b_r_index3/UI Trigger active False enabled True: 
- GraphicRaycaster ExamStations/Station2_BP_Panel active True enabled True: 
- UITrigger XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/RightHandAnchor/RightControllerAnchor/RightController/ModelsRight/CustomHandRightBlackNew/hands_r_gloves_mat06/hands:r_hand_world/hands:b_r_hand/hands:b_r_index1/hands:b_r_index2/hands:b_r_index3/UI Trigger active False enabled True: 
- UITrigger XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/CustomHandLeftRealisticLight/r_hand_skeletal_lowres/hands:r_hand_world/hands:b_r_hand/hands:b_r_index1/hands:b_r_index2/hands:b_r_index3/UI Trigger active False enabled True: 
- GraphicRaycaster InstrumentArrows/Arrow_Station_1_Weight_Height/Sign active False enabled True: 
- GraphicRaycaster CasePatient/PatientSpeech active False enabled True: 
- GraphicRaycaster ExamStations/Station3_Blood_Panel active True enabled True: 
- GraphicRaycaster InstrumentArrows/Arrow_Blood_Collection_Set/Sign active False enabled True: 
- UITrigger XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/RightHandAnchor/RightControllerAnchor/RightController/ModelsRight/CustomHandRightRealisticLight/r_hand_skeletal_lowres/hands:r_hand_world/hands:b_r_hand/hands:b_r_index1/hands:b_r_index2/hands:b_r_index3/UI Trigger active False enabled True: 
- UITrigger XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/RightHandAnchor/RightControllerAnchor/RightController/ModelsRight/CustomHandRightBlack/r_hand_skeletal_lowres/hands:r_hand_world/hands:b_r_hand/hands:b_r_index1/hands:b_r_index2/hands:b_r_index3/UI Trigger active False enabled True: 
- GraphicRaycaster ExamStations/Station5_EMR_Panel active True enabled True: 
- GraphicRaycaster InstrumentArrows/Arrow_BP_Monitor_Cuffs/Sign active False enabled True: 
- GraphicRaycaster XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/MenuHolder/DebugMenu active False enabled True: 
- GraphicRaycaster HistoryReadyBanner active False enabled True: 
- GraphicRaycaster InstrumentArrows/Arrow_Blood_Analyzer/Sign active False enabled True: 
- UIPointer XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/LeftHandPointer active False enabled True: ControllerSide=Left; AutoUpdateUITransforms=True; cursor=UICursor; HidePointerIfNoObjectsFound=True; FixedPointerLength=0.5; CursorScaling=True; CursorMinScale=0.6; CursorMaxScale=6; LineDistanceModifier=0.8; lineRenderer=LeftHandPointer; 
- GraphicRaycaster InstrumentArrows/Arrow_07_EMR_Tablet_BMI/Sign active False enabled True: 
- GraphicRaycaster ExamStations/Scale_ControlBox/Scale_ZeroKey active True enabled True: 
- UITrigger XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/RightHandAnchor/RightControllerAnchor/RightController/ModelsRight/CustomHandRightGreen/r_hand_skeletal_lowres/hands:r_hand_world/hands:b_r_hand/hands:b_r_index1/hands:b_r_index2/hands:b_r_index3/UI Trigger active False enabled True: 
- GraphicRaycaster CaseAnalysis active False enabled True: 
- GraphicRaycaster Medical_Equipment/Station_2_BP_EMR_Desk/BP_Monitor_Cuffs/BP_StartKey active True enabled True: 
- UITrigger XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/RightHandAnchor/RightControllerAnchor/RightController/ModelsRight/CustomHandRightRealisticDark/r_hand_skeletal_lowres/hands:r_hand_world/hands:b_r_hand/hands:b_r_index1/hands:b_r_index2/hands:b_r_index3/UI Trigger active False enabled True: 
- GraphicRaycaster ExamStations/Station1_Panel active True enabled True: 
- GraphicRaycaster XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/CenterEyeAnchor/Canvas active False enabled True: 
- UITrigger XR Rig Advanced/PlayerController/CameraRig/TrackingSpace/LeftHandAnchor/LeftControllerAnchor/LeftController/ModelsLeft/CustomHandLeftRealisticDark/r_hand_skeletal_lowres/hands:r_hand_world/hands:b_r_hand/hands:b_r_index1/hands:b_r_index2/hands:b_r_index3/UI Trigger active False enabled True: 
- GraphicRaycaster HistoryFolder active True enabled True: 

## Player rig start
- XR Rig Advanced (-1.91, -2.27, 5.88) rot(1, 90, 0)
- room bounds (0.00, -5.82, 6.11) (6.06, 10.86, 5.03)
