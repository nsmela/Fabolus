# Parting split scorecard: before → after

A cell shows one number where nothing moved. ▼ is better, ▲ is worse.

## Gates and flange

| body | sweep | verdict | Apply returns | slope median ° | slope p90 ° | slope max ° | % past 45° | ripple p99 ° | bend p99 ° | turned over mm² | doubled over mm² | overlap when pulled mm³ | cutter crossings |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | WARN → PASS | split 55.5 / 44.3, 1 warning(s) → split 55.5 / 44.4 | 21 → 25.1 ▲ | 38.1 → 37.4 ▼ | 82.9 → 89.9 ▲ | 6.9 → 5.2 ▼ | 23.5 → 25.6 ▲ | 14.2 → 10.5 ▼ | 7.3 → 0 ▼ | 1 → 0 ▼ | 0.4 → 0 ▼ | 0 |
| chin | Sweep | REFUSE → WARN | refused: Split.CutterCrossesItself → split 52.3 / 47.6, 2 warning(s) | 57.3 → 61.1 ▲ | 78.8 → 76.9 ▼ | 88.6 → 89.7 ▲ | 92.2 → 92.8 ▲ | 50.1 | 19.3 | 44.9 → 8.2 ▼ | 5.3 → 2 ▼ | 4 → 2.3 ▼ | 6 → 0 ▼ |
| chin | Bisector | REFUSE | refused: Split.CutterNotSolid | 70.5 | 87.7 | 90 | 97.4 | 35.8 | 37.8 | 309.6 | 45.3 | 72 | 0 |
| chin | Bisector, solid | REFUSE → WARN | split 51.7 / 48.3, 2 warning(s) | 70.5 | 87.7 | 90 | 97.4 | 35.8 | 37.8 | 309.6 | 45.3 | 87.1 | 0 |
| chin | Field | REFUSE → PASS | split 55.1 / 44.8 | 23.3 | 42.8 | 73.2 | 8.4 | 28.8 | 35.8 | 0 | 0 | 0 | 0 |
| ear | Loft | PASS | split 56.1 / 43.7 | 5.2 | 9.8 | 49.6 | 0.2 | 21.5 | 3.1 | 0 | 0 | 0 | 0 |
| ear | Sweep | PASS | split 54.8 / 45 | 11.7 | 18.8 | 41.8 | 0 | 43.7 | 40.5 | 0 | 0 | 0 | 0 |
| ear | Bisector | REFUSE | refused: Split.CutterNotSolid | 16.9 | 30 | 81.9 | 2.2 | 39 | 16.3 | 0 | 0 | 0 | 0 |
| ear | Bisector, solid | REFUSE → PASS | split 55.6 / 44.4 | 16.9 | 30 | 81.9 | 2.2 | 39 | 16.3 | 0 | 0 | 0 | 0 |
| ear | Field | REFUSE → PASS | split 56.1 / 43.7 | 4.6 | 9.7 | 48.8 | 0.1 | 24 | 22.3 | 0 | 0 | 0 | 0 |
| eye | Loft | PASS | split 53.3 / 46.4 | 13.2 | 29.8 | 72.8 | 3.2 | 50.3 | 6 | 0 | 0 | 0 | 0 |
| eye | Sweep | PASS | split 53.4 / 46.3 | 23.5 | 71.6 | 86.2 | 22.1 | 65.6 | 60.8 | 0 | 0 | 0 | 0 |
| eye | Bisector | REFUSE | refused: Split.CutterNotSolid | 27.6 | 81.9 | 90 | 31 | 23.5 | 15.9 | 108.2 | 14.5 | 55.1 | 0 |
| eye | Bisector, solid | REFUSE → WARN | split 54.6 / 45.4, 2 warning(s) | 27.6 | 81.9 | 90 | 31 | 23.5 | 15.9 | 108.2 | 14.5 | 65 | 0 |
| eye | Field | REFUSE → PASS | split 51.8 / 47.9 | 13.6 | 25.1 | 68.3 | 2.1 | 22.1 | 35.2 | 0 | 0 | 0 | 0 |
| larynx_large | Loft | REFUSE | refused: Split.CutterCrossesItself | 31.8 → 28.5 ▼ | 80.5 → 77.8 ▼ | 90 | 37.9 → 35 ▼ | 55.4 → 62.1 ▲ | 63.9 → 63.1 ▼ | 6868.5 → 7553.3 ▲ | 5559.3 → 9005.5 ▲ | 881.6 → - | 4066 → 3730 ▼ |
| larynx_large | Sweep | REFUSE | refused: Split.SealBreached | 63.7 → 56 ▼ | 82.9 → 86.3 ▲ | 90 | 75.1 → 72 ▼ | 79.2 → 81.2 ▲ | 94.5 → 92.8 ▼ | 1948.6 → 2007.7 ▲ | 436.3 → 316 ▼ | - | 1329 → 1206 ▼ |
| larynx_large | Bisector | REFUSE | refused: Split.CutterCrossesItself | 55.4 | 87.1 | 90 | 68.6 | 40.4 | 41.9 | 2189.5 | 303.3 | 2172.9 | 41 → 30 ▼ |
| larynx_large | Bisector, solid | REFUSE → WARN | split 57.5 / 42.5, 2 warning(s) | 55.4 | 87.1 | 90 | 68.6 | 40.4 | 41.9 | 2189.5 | 303.3 | 2340.4 | 0 |
| larynx_large | Field | REFUSE → PASS | split 60 / 39.9 | 32.1 | 67.7 | 87.6 | 33.1 | 34.7 | 41.5 | 0 | 0 | 0 | 0 |
| larynx_small | Loft | REFUSE → PASS | refused: Split.SealBreached → split 52.8 / 47 | 26.2 → 29.2 ▲ | 51 → 49.4 ▼ | 89.9 → 89.8 ▼ | 15.7 → 13.7 ▼ | 25.8 → 25.7 ▼ | 49.2 → 52.6 ▲ | 7.9 → 0 ▼ | 0.5 → 0 ▼ | 0 | 75 → 0 ▼ |
| larynx_small | Sweep | REFUSE | refused: Split.SealBreached | 41.5 → 40.4 ▼ | 77.5 | 89.9 → 89.8 ▼ | 47.5 → 46 ▼ | 49.9 → 54.5 ▲ | 65.4 → 69.7 ▲ | 288.1 → 314.8 ▲ | 25.5 → 22.3 ▼ | 229.6 → 220.3 ▼ | 48 → 8 ▼ |
| larynx_small | Bisector | REFUSE | refused: Split.CutterNotSolid | 49.4 | 82.8 | 90 | 54 | 49.6 | 44 | 1122.3 | 260.8 | 1000.5 | 260 → 225 ▼ |
| larynx_small | Bisector, solid | REFUSE → WARN | split 56.5 / 43.5, 2 warning(s) | 49.4 | 82.8 | 90 | 54 | 49.6 | 44 | 1122.3 | 260.8 | 1071.6 | 0 |
| larynx_small | Field | REFUSE → PASS | split 52.6 / 47.2 | 28.1 | 49.1 | 77.5 | 14.8 | 30.7 | 47.6 | 0 | 0 | 0 | 0 |
| nose | Loft | PASS | split 56.7 / 43.2 | 16.5 | 30.6 | 44.2 | 0 | 20.4 | 3.5 | 0 | 0 | 0 | 0 |
| nose | Sweep | PASS | split 58.1 / 41.7 | 23.4 | 32.1 | 37 | 0 | 13.4 | 1.6 | 0 | 0 | 0 | 0 |
| nose | Bisector | REFUSE | refused: Split.CutterNotSolid | 20.3 | 39.5 | 73.6 | 5.8 | 30.6 | 17.4 | 0 | 0 | 0 | 11 |
| nose | Bisector, solid | REFUSE → PASS | split 57.5 / 42.5 | 20.3 | 39.5 | 73.6 | 5.8 | 30.6 | 17.4 | 0 | 0 | 0 | 0 |
| nose | Field | REFUSE → PASS | split 56.7 / 43.1 | 14 | 30.2 | 51.6 | 0.4 | 26.2 | 29.4 | 0 | 0 | 0 | 0 |
| scalp | Loft | PASS | split 62.6 / 37.4 → split 62.3 / 37.6 | 28.3 → 31.5 ▲ | 44.2 → 42 ▼ | 59.4 → 50.2 ▼ | 9.5 → 1.4 ▼ | 8.4 → 7.2 ▼ | 2.8 → 3.3 ▲ | 0 | 0 | 0 | 0 |
| scalp | Sweep | PASS | split 50.5 / 49.4 | 68.4 → 67.4 ▼ | 76.8 → 77 ▲ | 83.4 → 82.6 ▼ | 85.9 → 89 ▲ | 6.8 → 7.1 ▲ | 5.5 → 5.3 ▼ | 0 | 0 | 0 | 0 |
| scalp | Bisector | REFUSE | refused: Split.CutterNotSolid | 71.6 | 85.9 | 90 | 92.8 | 20.9 | 22.1 | 313.7 | 39.8 | 27.2 | 19 |
| scalp | Bisector, solid | REFUSE → WARN | split 50.7 / 49.3, 2 warning(s) | 71.6 | 85.9 | 90 | 92.8 | 20.9 | 22.1 | 313.7 | 39.8 | 46 | 0 |
| scalp | Field | REFUSE → PASS | split 61.5 / 38.4 | 28.4 | 44.1 | 70.8 | 9.2 | 21 | 37.4 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Loft | PASS | split 52.7 / 47.1 | 7.5 | 15.3 | 36.1 | 0 | 11.5 | 1.3 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Sweep | REFUSE | refused: Split.CutterCrossesItself | 18.2 | 29.2 | 70.1 | 0.7 | 21.2 | 7.6 | 0 | 0 | 0 | 88 → 77 ▼ |
| test_bolus_standard | Bisector | PASS | split 52.9 / 47 | 14.9 | 28.5 | 75 | 4.1 | 32.3 | 12.2 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Bisector, solid | REFUSE → PASS | split 53 / 47 | 14.9 | 28.5 | 75 | 4.1 | 32.3 | 12.2 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Field | REFUSE → PASS | split 53 / 46.9 | 6.4 | 12.5 | 42.1 | 0 | 10.7 | 10.2 | 0 | 0 | 0 | 0 |

## Parting line

| body | loop | points | steer max ° | steer RMS ° | turn RMS ° | height range mm | off-centre max | back-steps | footprint crossings | turned 30° max mm | turned 60° max mm | steepest climb ° | length past 45° mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | 0 | 151 | 42 | 8.5 | 16.3 | 29.4 → 33.8 ▲ | 0.3 | 1 → 0 ▼ | 1 → 0 ▼ | 0.9 | 0 | 79.8 | 11.1 |
| ear | 0 | 137 | 41.7 | 6 | 18.2 | 6.7 | 0.1 | 0 | 0 | 0.8 | 0.8 | 25 | 0 |
| eye | 0 | 89 | 67.7 | 10.1 | 18.5 | 12.4 | 0.2 | 0 | 0 | 4.6 | 4.6 | 63.9 | 4.4 |
| larynx_large | 0 | 473 | 84.7 | 8.3 | 17.2 | 84.9 → 105.2 ▲ | 0.3 | 322 → 327 ▲ | 8 → 1 ▼ | 1 | 1 | 84.7 → 89.2 ▲ | 173.3 |
| larynx_large | 1 | 92 | 98 | 15.7 | 19.2 | 18.9 → 19.2 ▲ | 0.4 | 2 | 1 → 0 ▼ |  |  | 85.8 → 79.9 ▼ | 17 |
| larynx_small | 0 | 222 | 65.3 | 9.6 | 16.3 | 43.1 → 42.7 ▼ | 0.3 | 2 → 0 ▼ | 0 | 5.2 | 0.1 | 88.4 → 82.9 ▼ | 73.4 |
| larynx_small | 1 | 148 | 35.6 | 9.2 | 15.1 | 19.9 → 22 ▲ | 0.1 | 0 | 0 |  |  | 78.1 → 73.6 ▼ | 12.2 |
| nose | 0 | 80 | 20.2 | 6.8 | 15.1 | 14.5 | 0.1 | 0 | 0 | 0.3 | 0.3 | 43.8 | 0 |
| scalp | 0 | 223 | 14.9 | 2.6 | 6.8 | 54.3 → 67.9 ▲ | 0 | 0 | 0 | 0 | 0 | 59.3 → 50 ▼ | 20 |
| test_bolus_standard | 0 | 251 | 20.6 | 4.4 | 10.2 | 13.2 | 0.1 | 0 | 0 | 0 | 0 | 35.3 | 0 |

54 cell(s) better, 29 worse.
