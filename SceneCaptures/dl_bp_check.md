# DL blood-pressure data check

| Code | HasBP | Sys/Dia (parsed) | CorrectColor |
|---|---|---|---|
| DL01 | YES | 113/73 | White |
| DL02 | YES | 125/81 | LightGreen |
| DL03 | YES | 117/75 | DarkGreen |
| DL04 | YES | 133/85 | Yellow |
| DL05 | YES | 148/95 | Orange |
| DL06 | YES | 150/93 | Red |
| DL07 | YES | 132/81 | Black |
| DL08 | YES | 124/79 | LightGreen |
| DL09 | YES | 119/75 | DarkGreen |
| DL10 | YES | 127/77 | Black |

RESULT: PASS - all DL01-DL10 now carry parsed blood-pressure data, so ExamSession.NeedsBP will be true for every DL case and the BP station will no longer be skipped. CorrectColor values are untouched (read directly from the database, independent of BP).
