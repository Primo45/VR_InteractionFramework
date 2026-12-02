# 10-case round build

- sit controller: Assets/LobbyCrowd/LobbyNPC.controller
- patient variants in Assets/Resources/Patients: 30
  - chair bounds (-0.64, -2.75, 5.57) size (0.58, 0.90, 0.55), seat top 0.46 m above floor (0 pts)
- Scene 04: patient seat (-0.62, -2.65, 5.57) facing (-1.00, 0.00, 0.08) (doctor chair (-2.57, -3.20, 5.91))
  - preview HT05: model bounds min (-1.13, -3.51, 5.23) max (-0.38, -1.71, 5.98), hips (-0.62, -2.65, 5.57)
  - preview DL10: model bounds min (-1.13, -3.51, 5.23) max (-0.11, -1.65, 7.39), hips (-0.62, -2.65, 5.57)
  - preview P01: model bounds min (-1.13, -3.51, 5.23) max (-0.38, -1.71, 5.98), hips (-0.62, -2.65, 5.57)
  - chair bounds (0.28, -2.94, 5.46) size (0.68, 0.51, 0.68), seat top 0.46 m above floor (0 pts)
- Scene 06: seat (0.27, -2.65, 5.48) from Patient Chair 1_Seat, PatientChair1_Leg_1, PatientChair1_Leg_2, PatientChair1_Column, PatientChair1_Leg_3, PatientChair1_Leg_4
- Scene 06 preview case 3: P08, spawned Patient_P08
  - posed: clip Sit, avatar CC_MaleAvatar (human), hips (0.27, -2.65, 5.48), foot (0.55, -3.12, 5.13), seat (0.27, -2.65, 5.48)
- summary pass check: False (expected False for 6/10)
