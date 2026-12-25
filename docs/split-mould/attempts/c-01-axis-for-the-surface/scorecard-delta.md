# Parting split scorecard: before → after

A cell shows one number where nothing moved. ▼ is better, ▲ is worse.

## Gates and flange

| body | sweep | verdict | Apply returns | slope median ° | slope p90 ° | slope max ° | % past 45° | ripple p99 ° | bend p99 ° | turned over mm² | doubled over mm² | overlap when pulled mm³ | cutter crossings |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | WARN → PASS | split 55.5 / 44.3, 1 warning(s) → split 55.5 / 44.4 | 21 → 24.9 ▲ | 38.1 → 38.2 ▲ | 82.9 → 89.9 ▲ | 6.9 → 5.9 ▼ | 23.5 → 26.2 ▲ | 14.2 → 10.5 ▼ | 7.3 → 0 ▼ | 1 → 0 ▼ | 0.4 → 0 ▼ | 0 |
| chin | Sweep | REFUSE | refused: Split.CutterCrossesItself | 57.3 → 60.9 ▲ | 78.8 → 77.7 ▼ | 88.6 → 89.7 ▲ | 92.2 → 93.4 ▲ | 50.1 | 19.3 | 44.9 → 8.2 ▼ | 5.3 → 2.3 ▼ | 4 → 2.5 ▼ | 6 |
| chin | Bisector | REFUSE | refused: Split.CutterNotSolid | 70.5 → 71.4 ▲ | 87.7 → 86 ▼ | 90 | 97.4 → 98.7 ▲ | 35.8 → 40.9 ▲ | 37.8 → 35 ▼ | 309.6 → 297.5 ▼ | 45.3 → 47.8 ▲ | 72 → 70.5 ▼ | 0 |
| ear | Loft | PASS | split 56.1 / 43.7 → split 56 / 43.7 | 5.2 | 9.8 → 9.2 ▼ | 49.6 → 44.1 ▼ | 0.2 → 0 ▼ | 21.5 → 23.1 ▲ | 3.1 → 3.4 ▲ | 0 | 0 | 0 | 0 |
| ear | Sweep | PASS | split 54.8 / 45 | 11.7 → 13.2 ▲ | 18.8 → 19 ▲ | 41.8 → 39.4 ▼ | 0 | 43.7 | 40.5 | 0 | 0 | 0 | 0 |
| ear | Bisector | REFUSE | refused: Split.CutterNotSolid | 16.9 → 15.8 ▼ | 30 → 30.2 ▲ | 81.9 → 79.3 ▼ | 2.2 | 39 → 38.9 ▼ | 16.3 | 0 | 0 | 0 | 0 |
| eye | Loft | PASS | split 53.3 / 46.4 → split 53.6 / 46.1 | 13.2 → 16.3 ▲ | 29.8 → 42.1 ▲ | 72.8 → 58.9 ▼ | 3.2 → 7.7 ▲ | 50.3 → 39.1 ▼ | 6 → 8 ▲ | 0 | 0 | 0 | 0 |
| eye | Sweep | PASS | split 53.4 / 46.3 | 23.5 → 35.3 ▲ | 71.6 → 69.2 ▼ | 86.2 → 76.2 ▼ | 22.1 → 32 ▲ | 65.6 | 60.8 | 0 | 0 | 0 | 0 |
| eye | Bisector | REFUSE | refused: Split.CutterNotSolid | 27.6 → 36 ▲ | 81.9 → 86.4 ▲ | 90 | 31 → 37.9 ▲ | 23.5 → 19.7 ▼ | 15.9 → 18.9 ▲ | 108.2 → 87.9 ▼ | 14.5 → 4.3 ▼ | 55.1 → 9.8 ▼ | 0 |
| larynx_large | Loft | REFUSE | refused: Split.CutterCrossesItself | 31.8 → 28.5 ▼ | 80.5 → 77.8 ▼ | 90 | 37.9 → 35 ▼ | 55.4 → 62.1 ▲ | 63.9 → 63.1 ▼ | 6868.5 → 7553.3 ▲ | 5559.3 → 9005.5 ▲ | 881.6 → - | 4066 → 5474 ▲ |
| larynx_large | Sweep | REFUSE | refused: Split.SealBreached | 63.7 → 56 ▼ | 82.9 → 86.3 ▲ | 90 | 75.1 → 72 ▼ | 79.2 → 81.2 ▲ | 94.5 → 92.8 ▼ | 1948.6 → 2007.7 ▲ | 436.3 → 316 ▼ | - | 1329 → 1320 ▼ |
| larynx_large | Bisector | REFUSE | refused: Split.CutterCrossesItself | 55.4 → 52.5 ▼ | 87.1 → 83.7 ▼ | 90 | 68.6 → 60.9 ▼ | 40.4 → 42.7 ▲ | 41.9 → 39.4 ▼ | 2189.5 → 2060.4 ▼ | 303.3 → 196 ▼ | 2172.9 → 3062.6 ▲ | 41 |
| larynx_small | Loft | REFUSE | refused: Split.SealBreached | 26.2 → 28 ▲ | 51 → 49.2 ▼ | 89.9 → 89.8 ▼ | 15.7 → 14 ▼ | 25.8 → 25.4 ▼ | 49.2 → 52.6 ▲ | 7.9 → 0 ▼ | 0.5 → 0 ▼ | 0 | 75 → 71 ▼ |
| larynx_small | Sweep | REFUSE | refused: Split.SealBreached | 41.5 → 41.3 ▼ | 77.6 → 77.4 ▼ | 89.9 | 47.5 → 46.4 ▼ | 49.9 → 54.5 ▲ | 65.4 → 69.7 ▲ | 288.1 → 321.7 ▲ | 25.5 → 24 ▼ | 229.6 → 236.6 ▲ | 48 → 44 ▼ |
| larynx_small | Bisector | REFUSE | refused: Split.CutterNotSolid | 49.4 → 48.3 ▼ | 82.8 → 82.5 ▼ | 90 | 54 → 53.6 ▼ | 49.6 → 50 ▲ | 44 → 43.3 ▼ | 1122.3 → 1215 ▲ | 260.8 → 277.5 ▲ | 1000.5 → 1057.4 ▲ | 260 |
| nose | Loft | PASS | split 56.7 / 43.2 → split 56.4 / 43.4 | 16.5 → 10.8 ▼ | 30.6 → 32.9 ▲ | 44.2 → 44.8 ▲ | 0 | 20.4 → 21.4 ▲ | 3.5 → 3.4 ▼ | 0 | 0 | 0 | 0 |
| nose | Sweep | PASS | split 58.1 / 41.7 | 23.4 → 27.6 ▲ | 32.1 → 32.9 ▲ | 37 → 40 ▲ | 0 | 13.4 | 1.6 | 0 | 0 | 0 | 0 |
| nose | Bisector | REFUSE | refused: Split.CutterNotSolid | 20.3 → 24.5 ▲ | 39.5 → 42.2 ▲ | 73.6 → 65.3 ▼ | 5.8 → 7.3 ▲ | 30.6 | 17.4 → 18.2 ▲ | 0 | 0 | 0 | 11 |
| scalp | Loft | PASS | split 62.6 / 37.4 → split 62.3 / 37.6 | 28.3 → 31.5 ▲ | 44.2 → 42 ▼ | 59.4 → 50.2 ▼ | 9.5 → 1.4 ▼ | 8.4 → 7.2 ▼ | 2.8 → 3.3 ▲ | 0 | 0 | 0 | 0 |
| scalp | Sweep | PASS | split 50.5 / 49.4 | 68.4 → 67.4 ▼ | 76.8 → 77 ▲ | 83.4 → 82.6 ▼ | 85.9 → 89 ▲ | 6.8 → 7.1 ▲ | 5.5 → 5.3 ▼ | 0 | 0 | 0 | 0 |
| scalp | Bisector | REFUSE | refused: Split.CutterNotSolid | 71.5 | 85.9 → 85.3 ▼ | 90 | 92.8 → 95.4 ▲ | 20.9 → 21.5 ▲ | 22.1 → 22 ▼ | 313.7 → 331.8 ▲ | 39.8 → 36.5 ▼ | 27.2 → 30.4 ▲ | 19 |
| test_bolus_standard | Loft | PASS | split 52.7 / 47.1 → split 52.7 / 47.2 | 7.5 → 8 ▲ | 15.3 → 15.9 ▲ | 36.1 → 33.6 ▼ | 0 | 11.5 → 11.9 ▲ | 1.3 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Sweep | REFUSE | refused: Split.CutterCrossesItself | 18.2 → 19.6 ▲ | 29.2 → 30.2 ▲ | 70.1 → 72.4 ▲ | 0.7 | 21.2 | 7.6 | 0 | 0 | 0 | 88 |
| test_bolus_standard | Bisector | PASS | split 52.9 / 47 | 14.9 → 16.1 ▲ | 28.5 → 29.2 ▲ | 75.1 | 4.1 → 3.8 ▼ | 32.3 | 12.2 → 12.3 ▲ | 0 | 0 | 0 | 0 |

## Parting line

| body | loop | points | steer max ° | steer RMS ° | turn RMS ° | height range mm | off-centre max | back-steps | footprint crossings | turned 30° max mm | turned 60° max mm | steepest climb ° | length past 45° mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | 0 | 151 | 42 | 8.5 | 16.3 | 29.4 → 33.8 ▲ | 0.3 | 1 → 0 ▼ | 1 → 0 ▼ | 0.9 | 0 | 79.9 → 78.9 ▼ | 11.1 |
| ear | 0 | 137 | 41.7 | 6 | 18.2 | 6.7 → 8.3 ▲ | 0.1 | 0 | 0 | 0.8 | 0.8 | 25 → 21.4 ▼ | 0 |
| eye | 0 | 89 | 67.7 | 10.1 | 18.5 | 12.4 → 22.8 ▲ | 0.2 | 0 | 0 | 4.6 | 4.6 | 63.9 → 47.7 ▼ | 6.2 |
| larynx_large | 0 | 473 | 84.7 | 8.3 | 17.2 | 84.9 → 105.2 ▲ | 0.3 | 322 → 327 ▲ | 8 → 1 ▼ | 1 | 1 | 84.7 → 89.2 ▲ | 173.3 |
| larynx_large | 1 | 92 | 98 | 15.7 | 19.2 | 18.9 → 19.2 ▲ | 0.4 | 2 | 1 → 0 ▼ |  |  | 85.8 → 79.9 ▼ | 17 |
| larynx_small | 0 | 222 | 65.3 | 9.6 | 16.3 | 43.1 → 42.3 ▼ | 0.3 | 2 → 1 ▼ | 0 | 5.2 | 0.1 | 88.4 → 83.3 ▼ | 73.5 |
| larynx_small | 1 | 148 | 35.6 | 9.2 | 15.1 | 19.9 → 21.1 ▲ | 0.1 | 0 | 0 |  |  | 78.1 → 74.6 ▼ | 12.2 |
| nose | 0 | 80 | 20.2 | 6.8 | 15.1 | 14.5 → 14.4 ▼ | 0.1 | 0 | 0 | 0.3 | 0.3 | 43.8 → 41.5 ▼ | 0 |
| scalp | 0 | 223 | 14.9 | 2.6 | 6.8 | 54.3 → 67.9 ▲ | 0 | 0 | 0 | 0 | 0 | 59.3 → 50 ▼ | 20 |
| test_bolus_standard | 0 | 251 | 20.6 | 4.4 | 10.2 | 13.2 → 18.5 ▲ | 0.1 | 0 | 0 | 0 | 0 | 35.3 → 31.1 ▼ | 0 |

90 cell(s) better, 83 worse.
