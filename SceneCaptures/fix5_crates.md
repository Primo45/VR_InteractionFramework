# Fix5: two crates (Scene 05)

- centre table children: Table_00_Center_Crate_Table, AF_Crate, AF_CrateColliders, AF_Button_ConfirmCrate, AF_Dialog_Crate, AF_AnswerFlow_HealthChoice
- crate body 0.48 (across) x 0.36 (deep) x 0.38 (high); inner 0.43 x 0.31 x 0.33
- table across 1.35 m, along 1.34 m, top -0.62; two crates need 1.35
- aisle on the left: 0.66 m (to Table_02_FruitVeg_Fat)
- aisle on the right: 0.65 m (to Table_04_Drink_Diet)
- crate ควรทำ at (-0.20, -0.62, -4.30), crate ไม่ควรทำ at (-0.93, -0.62, -4.24) (gap 0.26)
- answer flow wired: True
- signs: front face (big, coloured) + header above the back rim of each crate
  - room sign line 'Body' was: หยิบ Post-it บนกระดาน และสิ่งของบนโต๊ะ / ที่<color=#B8FFD0>ควรทำ</color> ใส่ลังสีเขียว  ที่<color=#FFC9C0>ไม่ควรทำ</color> ใส่ลังสีแดง / แล้วกดยืนยันคำตอบ
- room sign texts updated: 1
- capture fix5_crates_player.png
- capture fix5_crates_top.png
- room sign 'AF_Sign_RoomIntro' at (-0.74, 0.57, -3.84) (was hidden: True)
- capture fix5_room_sign_a.png
- capture fix5_room_sign_b.png
