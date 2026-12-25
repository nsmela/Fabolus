# Parting split scorecard: before → after

A cell shows one number where nothing moved. ▼ is better, ▲ is worse.

## Gates and flange

| body | sweep | verdict | Apply returns | slope median ° | slope p90 ° | slope max ° | % past 45° | ripple p99 ° | bend p99 ° | turned over mm² | doubled over mm² | overlap when pulled mm³ | cutter crossings |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | WARN | split 55.5 / 44.3, 1 warning(s) | 21 | 38.1 | 82.9 | 6.9 | 23.5 | 14.2 | 7.3 | 1 | 0.4 | 0 |
| chin | Sweep | REFUSE | refused: Split.CutterCrossesItself | 57.3 | 78.8 | 88.6 | 92.2 | 50.1 | 19.3 | 44.9 | 5.3 | 4 | 6 |
| chin | Bisector | REFUSE | refused: Split.CutterNotSolid | 70.5 | 87.7 | 90 | 97.4 | 35.8 | 37.8 | 309.6 | 45.3 | 72 | 0 |
| chin | Bisector, solid | REFUSE → WARN | split 51.7 / 48.3, 2 warning(s) | 70.5 | 87.7 | 90 | 97.4 | 35.8 | 37.8 | 309.6 | 45.3 | 87.1 | 0 |
| chin | Membrane | REFUSE → PASS | split 55.4 / 44.5 | 21 | 39.8 | 77.8 | 6.5 | 21.5 | 33.7 | 0 | 0 | 0 | 0 |
| ear | Loft | PASS | split 56.1 / 43.7 | 5.2 | 9.8 | 49.6 | 0.2 | 21.5 | 3.1 | 0 | 0 | 0 | 0 |
| ear | Sweep | PASS | split 54.8 / 45 | 11.7 | 18.8 | 41.8 | 0 | 43.7 | 40.5 | 0 | 0 | 0 | 0 |
| ear | Bisector | REFUSE | refused: Split.CutterNotSolid | 16.9 | 30 | 81.9 | 2.2 | 39 | 16.3 | 0 | 0 | 0 | 0 |
| ear | Bisector, solid | REFUSE → PASS | split 55.6 / 44.4 | 16.9 | 30 | 81.9 | 2.2 | 39 | 16.3 | 0 | 0 | 0 | 0 |
| ear | Membrane | REFUSE → PASS | split 56.1 / 43.7 | 4.3 | 8.5 | 24.9 | 0 | 8.3 | 8.5 | 0 | 0 | 0 | 0 |
| eye | Loft | PASS | split 53.3 / 46.4 | 13.2 | 29.8 | 72.8 | 3.2 | 50.3 | 6 | 0 | 0 | 0 | 0 |
| eye | Sweep | PASS | split 53.4 / 46.3 | 23.5 | 71.6 | 86.2 | 22.1 | 65.6 | 60.8 | 0 | 0 | 0 | 0 |
| eye | Bisector | REFUSE | refused: Split.CutterNotSolid | 27.6 | 81.9 | 90 | 31 | 23.5 | 15.9 | 108.2 | 14.5 | 55.1 | 0 |
| eye | Bisector, solid | REFUSE → WARN | split 54.6 / 45.4, 2 warning(s) | 27.6 | 81.9 | 90 | 31 | 23.5 | 15.9 | 108.2 | 14.5 | 65 | 0 |
| eye | Membrane | REFUSE → PASS | split 51.9 / 47.8 | 13.1 | 24.4 | 77.7 | 1.6 | 22.4 | 23.4 | 0 | 0 | 0 | 0 |
| larynx_large | Loft | REFUSE | refused: Split.CutterCrossesItself | 31.8 | 80.5 | 90 | 37.9 | 55.4 | 63.9 | 6868.5 | 5559.3 | 881.6 | 4066 |
| larynx_large | Sweep | REFUSE | refused: Split.SealBreached | 63.7 | 82.9 | 89.9 | 75.1 | 79.2 | 94.5 | 1948.6 | 436.3 | - | 1329 |
| larynx_large | Bisector | REFUSE | refused: Split.CutterCrossesItself | 55.4 | 87.1 | 90 | 68.6 | 40.4 | 41.9 | 2189.5 | 303.3 | 2172.9 | 41 |
| larynx_large | Bisector, solid | REFUSE → WARN | split 57.5 / 42.5, 2 warning(s) | 55.4 | 87.1 | 90 | 68.6 | 40.4 | 41.9 | 2189.5 | 303.3 | 2340.4 | 0 |
| larynx_large | Membrane | REFUSE → PASS | split 59.7 / 40.2 | 34.3 | 83.7 | 89.2 | 36.5 | 46.5 | 56.5 | 0 | 0 | 0 | 0 |
| larynx_small | Loft | REFUSE | refused: Split.SealBreached | 26.2 | 51 | 89.9 | 15.7 | 25.8 | 49.2 | 7.9 | 0.5 | 0 | 75 |
| larynx_small | Sweep | REFUSE | refused: Split.SealBreached | 41.5 | 77.6 | 89.9 | 47.5 | 49.9 | 65.4 | 288.1 | 25.5 | 229.6 | 48 |
| larynx_small | Bisector | REFUSE | refused: Split.CutterNotSolid | 49.4 | 82.8 | 90 | 54 | 49.6 | 44 | 1122.3 | 260.8 | 1000.5 | 260 |
| larynx_small | Bisector, solid | REFUSE → WARN | split 56.5 / 43.5, 2 warning(s) | 49.4 | 82.8 | 90 | 54 | 49.6 | 44 | 1122.3 | 260.8 | 1071.6 | 0 |
| larynx_small | Membrane | REFUSE → PASS | split 52.4 / 47.4 | 28.4 | 45.9 | 82.4 | 11.1 | 28.9 | 39.6 | 0 | 0 | 0 | 0 |
| nose | Loft | PASS | split 56.7 / 43.2 | 16.5 | 30.6 | 44.2 | 0 | 20.4 | 3.5 | 0 | 0 | 0 | 0 |
| nose | Sweep | PASS | split 58.1 / 41.7 | 23.4 | 32.1 | 37 | 0 | 13.4 | 1.6 | 0 | 0 | 0 | 0 |
| nose | Bisector | REFUSE | refused: Split.CutterNotSolid | 20.3 | 39.5 | 73.6 | 5.8 | 30.6 | 17.4 | 0 | 0 | 0 | 11 |
| nose | Bisector, solid | REFUSE → PASS | split 57.5 / 42.5 | 20.3 | 39.5 | 73.6 | 5.8 | 30.6 | 17.4 | 0 | 0 | 0 | 0 |
| nose | Membrane | REFUSE → PASS | split 56.7 / 43.1 | 13.6 | 29.3 | 51.6 | 0.4 | 13.6 | 25.2 | 0 | 0 | 0 | 0 |
| scalp | Loft | PASS | split 62.6 / 37.4 | 28.3 | 44.2 | 59.4 | 9.5 | 8.4 | 2.8 | 0 | 0 | 0 | 0 |
| scalp | Sweep | PASS | split 50.5 / 49.4 | 68.4 | 76.8 | 83.4 | 85.9 | 6.8 | 5.5 | 0 | 0 | 0 | 0 |
| scalp | Bisector | REFUSE | refused: Split.CutterNotSolid | 71.6 | 85.9 | 90 | 92.8 | 20.9 | 22.1 | 313.7 | 39.8 | 27.2 | 19 |
| scalp | Bisector, solid | REFUSE → WARN | split 50.7 / 49.3, 2 warning(s) | 71.6 | 85.9 | 90 | 92.8 | 20.9 | 22.1 | 313.7 | 39.8 | 46 | 0 |
| scalp | Membrane | REFUSE → PASS | split 61.9 / 38 | 27.2 | 41.5 | 65.5 | 7.5 | 15.5 | 25.1 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Loft | PASS | split 52.7 / 47.1 | 7.5 | 15.3 | 36.1 | 0 | 11.5 | 1.3 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Sweep | REFUSE | refused: Split.CutterCrossesItself | 18.2 | 29.2 | 70.1 | 0.7 | 21.2 | 7.6 | 0 | 0 | 0 | 88 |
| test_bolus_standard | Bisector | PASS | split 52.9 / 47 | 14.9 | 28.5 | 75 | 4.1 | 32.3 | 12.2 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Bisector, solid | REFUSE → PASS | split 53 / 47 | 14.9 | 28.5 | 75 | 4.1 | 32.3 | 12.2 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Membrane | REFUSE → PASS | split 53.1 / 46.8 | 6.3 | 12.5 | 36.9 | 0 | 7.3 | 10 | 0 | 0 | 0 | 0 |

## Parting line

| body | loop | points | steer max ° | steer RMS ° | turn RMS ° | height range mm | off-centre max | back-steps | footprint crossings | turned 30° max mm | turned 60° max mm |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | 0 | 151 | 42 | 8.5 | 16.3 | 29.4 | 0.3 | 1 | 1 | 0.9 | 0 |
| ear | 0 | 137 | 41.7 | 6 | 18.2 | 6.7 | 0.1 | 0 | 0 | 0.8 | 0.8 |
| eye | 0 | 89 | 67.7 | 10.1 | 18.5 | 12.4 | 0.2 | 0 | 0 | 4.6 | 4.6 |
| larynx_large | 0 | 473 | 84.7 | 8.3 | 17.2 | 84.9 | 0.3 | 322 | 8 | 1 | 1 |
| larynx_large | 1 | 92 | 98 | 15.7 | 19.2 | 18.9 | 0.4 | 2 | 1 |  |  |
| larynx_small | 0 | 222 | 65.3 | 9.6 | 16.3 | 43.1 | 0.3 | 2 | 0 | 5.2 | 0.1 |
| larynx_small | 1 | 148 | 35.6 | 9.2 | 15.1 | 19.9 | 0.1 | 0 | 0 |  |  |
| nose | 0 | 80 | 20.2 | 6.8 | 15.1 | 14.5 | 0.1 | 0 | 0 | 0.3 | 0.3 |
| scalp | 0 | 223 | 14.9 | 2.6 | 6.8 | 54.3 | 0 | 0 | 0 | 0 | 0 |
| test_bolus_standard | 0 | 251 | 20.6 | 4.4 | 10.2 | 13.2 | 0.1 | 0 | 0 | 0 | 0 |

0 cell(s) better, 0 worse.
