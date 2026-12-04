# Tourniquet grab fix

- child Tourniquet renderers 1
- child NameTag renderers 0
- found Medical_Equipment/Station_3_Blood_Draw/Blood_Collection_Set/Tool_Tourniquet active True pos (2.249, -2.432, 8.123) renderer - mesh -
- found Medical_Equipment/Station_3_Blood_Draw/Blood_Collection_Set/Tool_Tourniquet/Tourniquet active True pos (2.340, -2.422, 7.880) renderer (0.260, 0.002, 0.025) mesh Tourniquet
- found ExamStations/Tourniquet_OnArm active True pos (0.000, 0.000, 0.000) renderer (0.100, 0.140, 0.100) mesh Cylinder
- found ExamStations/Station3_Blood_Panel/Glow_Btn_Tourniquet active False pos (1.523, -1.303, 4.646) renderer - mesh -
- found ExamStations/Station3_Blood_Panel/Btn_Tourniquet active False pos (1.512, -1.316, 4.640) renderer - mesh -
- strap mesh: Tourniquet
- before: pivot (2.249, -2.432, 8.123), strap centre (2.340, -2.422, 7.880) (26 cm apart); gloves pivot (2.343, -2.421, 8.197) (12 cm from the tourniquet pivot)
- after: pivot (2.340, -2.422, 7.880) (on the strap), grab box centre (0.000, 0.000, 0.000) size (0.070, 0.050, 0.290); strap mesh stays at (2.340, -2.422, 7.880)
- gloves pivot now 32 cm from the tourniquet pivot
