# Parting split scorecard: before → after

A cell shows one number where nothing moved. ▼ is better, ▲ is worse.

## Gates and flange

| body | sweep | verdict | Apply returns | slope median ° | slope p90 ° | slope max ° | % past 45° | ripple p99 ° | bend p99 ° | turned over mm² | doubled over mm² | overlap when pulled mm³ | cutter crossings |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | PASS | split 55.5 / 44.4 | 25.1 → 25 ▼ | 37.4 → 37.3 ▼ | 89.9 | 5.3 | 25.6 → 26.3 ▲ | 10.5 | 0 | 0 | 0 | 0 |
| chin | Sweep | WARN | split 52.3 / 47.6, 2 warning(s) | 61.1 → 61 ▼ | 76.9 → 76.8 ▼ | 89.7 | 92.8 → 92.3 ▼ | 50.1 | 19.3 | 8.2 | 2 → 3 ▲ | 2.3 → 3.7 ▲ | 0 |
| chin | Bisector | REFUSE | refused: Split.CutterNotSolid | 70.5 → 70.8 ▲ | 87.7 | 90 | 97.4 → 97.2 ▼ | 35.8 → 37.7 ▲ | 37.8 → 36.5 ▼ | 309.6 → 341.6 ▲ | 45.3 → 48 ▲ | 72 → 94.1 ▲ | 0 → 12 ▲ |
| chin | Bisector, solid | WARN | split 51.7 / 48.3, 2 warning(s) → split 51.6 / 48.4, 2 warning(s) | 70.5 → 70.8 ▲ | 87.7 | 90 | 97.4 → 97.2 ▼ | 35.8 → 37.7 ▲ | 37.8 → 36.5 ▼ | 309.6 → 341.6 ▲ | 45.3 → 48 ▲ | 87.1 → 109.3 ▲ | 0 |
| chin | Field | PASS | split 55.1 / 44.8 | 23.3 | 42.8 → 43.1 ▲ | 73.2 → 79 ▲ | 8.4 | 28.8 → 29.8 ▲ | 35.8 → 39.6 ▲ | 0 | 0 | 0 | 0 |
| ear | Loft | PASS | split 56.1 / 43.7 → split 56 / 43.8 | 5.2 | 9.8 | 49.6 → 49.5 ▼ | 0.2 | 21.5 → 22.9 ▲ | 3.1 | 0 | 0 | 0 | 0 |
| ear | Sweep | PASS | split 54.8 / 45 → split 54.6 / 45.2 | 11.7 → 11.8 ▲ | 18.8 | 41.8 | 0 | 43.7 | 40.5 | 0 | 0 | 0 | 0 |
| ear | Bisector | REFUSE | refused: Split.CutterNotSolid | 16.9 → 17 ▲ | 30 → 30.3 ▲ | 81.9 → 88.7 ▲ | 2.2 → 2.9 ▲ | 39 → 37.6 ▼ | 16.3 → 16.2 ▼ | 0 | 0 | 0 | 0 |
| ear | Bisector, solid | PASS | split 55.6 / 44.4 → split 55.4 / 44.6 | 16.9 → 17 ▲ | 30 → 30.3 ▲ | 81.9 → 88.7 ▲ | 2.2 → 2.9 ▲ | 39 → 37.6 ▼ | 16.3 → 16.2 ▼ | 0 | 0 | 0 | 0 |
| ear | Field | PASS | split 56.1 / 43.7 → split 56 / 43.8 | 4.6 → 4.7 ▲ | 9.7 | 48.8 → 46.9 ▼ | 0.1 → 0 ▼ | 24 → 23.1 ▼ | 22.3 → 21.4 ▼ | 0 | 0 | 0 | 0 |
| eye | Loft | PASS | split 53.3 / 46.4 → split 54.3 / 45.4 | 13.1 | 29.8 → 29.3 ▼ | 72.8 | 3.2 → 3 ▼ | 50.3 → 47.4 ▼ | 6 | 0 | 0 | 0 | 0 |
| eye | Sweep | PASS | split 53.4 / 46.3 → split 54 / 45.6 | 23.5 | 71.6 → 69.4 ▼ | 86.2 | 22.1 → 21.5 ▼ | 65.6 → 61.9 ▼ | 60.8 | 0 | 0 | 0 | 0 |
| eye | Bisector | REFUSE | refused: Split.CutterNotSolid | 27.6 → 27.9 ▲ | 81.9 → 81.5 ▼ | 90 | 31 → 31.7 ▲ | 23.5 → 23.2 ▼ | 15.9 → 16.9 ▲ | 108.2 → 109.9 ▲ | 14.5 → 15.3 ▲ | 55.1 → 57 ▲ | 0 |
| eye | Bisector, solid | WARN | split 54.6 / 45.4, 2 warning(s) → split 55.2 / 44.8, 2 warning(s) | 27.6 → 27.9 ▲ | 81.9 → 81.5 ▼ | 90 | 31 → 31.7 ▲ | 23.5 → 23.2 ▼ | 15.9 → 16.9 ▲ | 108.2 → 109.9 ▲ | 14.5 → 15.3 ▲ | 65 → 67.2 ▲ | 0 |
| eye | Field | PASS | split 51.8 / 47.9 → split 52.7 / 47 | 13.6 → 13.4 ▼ | 25.1 → 24.1 ▼ | 68.3 → 68.6 ▲ | 2.1 → 1.8 ▼ | 22.1 → 24.7 ▲ | 35.2 → 34.2 ▼ | 0 | 0 | 0 | 0 |
| larynx_large | Loft | REFUSE | refused: Split.CutterCrossesItself | 28.5 | 77.8 → 77.9 ▲ | 90 | 35 → 35.1 ▲ | 62.1 → 68.5 ▲ | 63.1 | 7553.3 → 7558.8 ▲ | 9005.5 → 8840.5 ▼ | - | 3730 → 3724 ▼ |
| larynx_large | Sweep | REFUSE | refused: Split.SealBreached | 56 → 56.3 ▲ | 86.3 | 90 | 72 → 72.4 ▲ | 81.2 | 92.8 | 2007.7 → 2000.4 ▼ | 316 → 316.8 ▲ | - | 1206 |
| larynx_large | Bisector | REFUSE | refused: Split.CutterCrossesItself | 55.4 → 55.5 ▲ | 87 | 90 | 68.6 → 68.3 ▼ | 40.4 → 42 ▲ | 41.9 → 42.3 ▲ | 2189.5 → 2220.9 ▲ | 303.3 → 303.5 ▲ | 2172.9 → 2197.9 ▲ | 30 → 36 ▲ |
| larynx_large | Bisector, solid | WARN → REFUSE | split 57.5 / 42.5, 2 warning(s) → refused: Split.Specks | 55.4 → 55.5 ▲ | 87 | 90 | 68.6 → 68.3 ▼ | 40.4 → 42 ▲ | 41.9 → 42.3 ▲ | 2189.5 → 2220.9 ▲ | 303.3 → 303.5 ▲ | 2340.4 → 2367.5 ▲ | 0 |
| larynx_large | Field | PASS → REFUSE | split 60 / 39.9 → refused: Split.Specks | 32.1 → 32.3 ▲ | 67.7 → 68.2 ▲ | 87.6 | 33.1 → 33.2 ▲ | 34.7 → 36.4 ▲ | 41.5 → 41.4 ▼ | 0 | 0 | 0 | 0 |
| larynx_small | Loft | PASS → REFUSE | split 52.8 / 47 → refused: Split.Specks | 29.2 | 49.4 | 89.8 | 13.7 → 14 ▲ | 25.7 → 37.2 ▲ | 52.6 | 0 | 0 | 0 | 0 |
| larynx_small | Sweep | REFUSE | refused: Split.SealBreached | 40.4 | 77.6 | 89.8 | 46 → 45.8 ▼ | 54.5 → 51.5 ▼ | 69.7 | 314.8 → 308.3 ▼ | 22.3 → 21.3 ▼ | 220.3 → 235.7 ▲ | 8 |
| larynx_small | Bisector | REFUSE | refused: Split.CutterNotSolid | 49.4 → 49.6 ▲ | 82.7 | 90 | 54 → 54.3 ▲ | 49.6 → 49.9 ▲ | 44 → 44.4 ▲ | 1122.3 → 1164.2 ▲ | 260.8 → 269.3 ▲ | 1000.5 → 1062.5 ▲ | 225 → 151 ▼ |
| larynx_small | Bisector, solid | WARN → REFUSE | split 56.5 / 43.5, 2 warning(s) → refused: Split.Specks | 49.4 → 49.6 ▲ | 82.7 | 90 | 54 → 54.3 ▲ | 49.6 → 49.9 ▲ | 44 → 44.4 ▲ | 1122.3 → 1164.2 ▲ | 260.8 → 269.3 ▲ | 1071.6 → 1136.7 ▲ | 0 |
| larynx_small | Field | PASS → REFUSE | split 52.6 / 47.2 → refused: Split.Specks | 28.1 → 27.9 ▼ | 49.1 → 49.2 ▲ | 77.5 → 77.7 ▲ | 14.8 → 14.6 ▼ | 30.7 | 47.6 → 45.2 ▼ | 0 | 0 | 0 | 0 |
| nose | Loft | PASS | split 56.7 / 43.2 → split 55.7 / 44.2 | 16.5 → 16.4 ▼ | 30.6 → 30.5 ▼ | 44.2 | 0 | 20.3 | 3.5 | 0 | 0 | 0 | 0 |
| nose | Sweep | PASS | split 58.1 / 41.7 → split 57.2 / 42.7 | 23.4 | 32.1 → 33.9 ▲ | 37 → 45.6 ▲ | 0 → 1.3 ▲ | 13.4 | 1.6 | 0 | 0 | 0 | 0 |
| nose | Bisector | REFUSE | refused: Split.CutterNotSolid | 20.3 → 20.6 ▲ | 39.5 → 39.8 ▲ | 73.6 → 72.5 ▼ | 5.8 → 5.4 ▼ | 30.6 → 30.1 ▼ | 17.3 | 0 | 0 | 0 | 11 → 0 ▼ |
| nose | Bisector, solid | PASS | split 57.5 / 42.5 → split 56.5 / 43.5 | 20.3 → 20.6 ▲ | 39.5 → 39.8 ▲ | 73.6 → 72.5 ▼ | 5.8 → 5.4 ▼ | 30.6 → 30.1 ▼ | 17.3 | 0 | 0 | 0 | 0 |
| nose | Field | PASS | split 56.7 / 43.1 → split 55.8 / 44.1 | 14 | 30.2 → 29.9 ▼ | 51.6 → 51 ▼ | 0.4 | 26.2 → 24.9 ▼ | 29.4 → 28.3 ▼ | 0 | 0 | 0 | 0 |
| scalp | Loft | PASS | split 62.3 / 37.6 → split 62.6 / 37.3 | 31.5 → 31.1 ▼ | 42 → 41.9 ▼ | 50.2 | 1.4 | 7.2 → 7.8 ▲ | 3.3 | 0 | 0 | 0 | 0 |
| scalp | Sweep | PASS | split 50.5 / 49.4 → split 50.6 / 49.2 | 67.4 → 67.2 ▼ | 77 → 76.8 ▼ | 82.6 | 89 → 87.5 ▼ | 7.1 | 5.3 → 5.4 ▲ | 0 | 0 | 0 | 0 |
| scalp | Bisector | REFUSE | refused: Split.CutterNotSolid | 71.6 | 85.9 → 85.8 ▼ | 90 | 92.8 → 92.4 ▼ | 20.9 → 20.6 ▼ | 22.1 → 21 ▼ | 313.7 → 349.4 ▲ | 39.8 → 44.8 ▲ | 27.2 → 32.3 ▲ | 19 → 47 ▲ |
| scalp | Bisector, solid | WARN | split 50.7 / 49.3, 2 warning(s) → split 50.6 / 49.4, 2 warning(s) | 71.6 | 85.9 → 85.8 ▼ | 90 | 92.8 → 92.4 ▼ | 20.9 → 20.6 ▼ | 22.1 → 21 ▼ | 313.7 → 349.4 ▲ | 39.8 → 44.8 ▲ | 46 → 53.3 ▲ | 0 |
| scalp | Field | PASS | split 61.5 / 38.4 → split 61.8 / 38.2 | 28.3 | 44.1 → 44.2 ▲ | 70.8 → 70.5 ▼ | 9.2 → 9.4 ▲ | 21 | 37.4 → 37.3 ▼ | 0 | 0 | 0 | 0 |
| test_bolus_standard | Loft | PASS | split 52.7 / 47.1 → split 52.5 / 47.4 | 7.5 | 15.3 → 15.2 ▼ | 36.1 | 0 | 11.5 | 1.3 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Sweep | REFUSE | refused: Split.CutterCrossesItself | 18.2 → 18.3 ▲ | 29.2 → 29.9 ▲ | 70.1 | 0.7 | 21.2 | 7.6 | 0 | 0 | 0 | 77 |
| test_bolus_standard | Bisector | PASS | split 52.9 / 47 → split 52.6 / 47.2 | 14.9 | 28.5 → 28.6 ▲ | 75 → 78.3 ▲ | 4.1 → 4.2 ▲ | 32.3 → 32.5 ▲ | 12.1 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Bisector, solid | PASS | split 53 / 47 → split 52.7 / 47.3 | 14.9 | 28.5 → 28.6 ▲ | 75 → 78.3 ▲ | 4.1 → 4.2 ▲ | 32.3 → 32.5 ▲ | 12.1 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Field | PASS | split 53 / 46.9 → split 52.7 / 47.1 | 6.4 → 6.3 ▼ | 12.6 | 42.1 → 39.3 ▼ | 0 | 10.7 → 11.3 ▲ | 10.2 → 10.5 ▲ | 0 | 0 | 0 | 0 |

## Parting line

| body | loop | points | steer max ° | steer RMS ° | turn RMS ° | height range mm | off-centre max | back-steps | footprint crossings | turned 30° max mm | turned 60° max mm | steepest climb ° | length past 45° mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | 0 | 151 | 42 | 8.5 | 16.3 | 33.8 | 0.3 | 0 | 0 | 0.9 | 0 | 79.8 | 11.1 |
| ear | 0 | 137 | 41.7 | 6 | 18.2 | 6.7 | 0.1 | 0 | 0 | 0.8 | 0.8 | 25 | 0 |
| eye | 0 | 89 | 67.7 | 10.1 | 18.5 | 12.4 | 0.2 | 0 | 0 | 4.6 | 4.6 | 63.9 | 4.4 |
| larynx_large | 0 | 473 | 84.7 | 8.3 | 17.2 | 105.2 | 0.3 | 327 | 1 | 1 | 1 | 89.2 | 173.3 |
| larynx_large | 1 | 92 | 98 | 15.7 | 19.2 | 19.2 | 0.4 | 2 | 0 |  |  | 79.9 | 17 |
| larynx_small | 0 | 222 | 65.3 | 9.6 | 16.3 | 42.7 | 0.3 | 0 | 0 | 5.2 | 0.1 | 82.9 | 73.4 |
| larynx_small | 1 | 148 | 35.6 | 9.2 | 15.1 | 22 | 0.1 | 0 | 0 |  |  | 73.6 | 12.2 |
| nose | 0 | 80 | 20.2 | 6.8 | 15.1 | 14.5 | 0.1 | 0 | 0 | 0.3 | 0.3 | 43.8 | 0 |
| scalp | 0 | 223 | 14.9 | 2.6 | 6.8 | 67.9 | 0 | 0 | 0 | 0 | 0 | 50 | 20 |
| test_bolus_standard | 0 | 251 | 20.6 | 4.4 | 10.2 | 13.2 | 0.1 | 0 | 0 | 0 | 0 | 35.3 | 0 |

77 cell(s) better, 116 worse.

## Quality

Two halves are given as their worse one, except the thin area, which is the two added. A change under a
twentieth of the figure, or under 0.005, is left as noise. More is better for the land, the thinnest section,
the tipping angle, the sharpest angle of a knife edge and the thin end; less is better for
everything else.

| body | sweep | quality | mould wall / base mm (wall as % of the mould's longest side) | thinnest section, % of the half's longest side | thinnest section mm | tips at ° | height ÷ narrowest footprint | land p10 mm | land median mm | % of line with land under 2 mm | line wobble RMS mm | sharp turns per 100 mm | zigzag ° per 100 mm | as cut: wobble RMS mm | off the traced max mm | lip under 30° % of edge | face p99 mm | roughest patch mm | under 1 mm by the cut mm² | under 2 mm by the cut mm² | holes | knife edge: sharpest ° | under 60° mm, both halves | under 45° mm, both halves | thin end, of the wall | overshoot mm | off flat face − line mm | face bend ° over 10 mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line → thin for its size, narrow land, noisy line, off the line, sharp lip, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (2.1%) → 2 / 2 (2.1%) rebuilt | 1.08 → 1.02 ▲ | 1.02 → 0.97 ▲ | 26.9 | 2.07 | 2.99 | 5.13 | 1.4 → 0.7 ▼ | 0.25 | 5.13 | 151 | 0.28 → 0.32 ▲ | 2.93 → 3.31 ▲ | 18 → 46.1 ▲ | 0.1 → 0.11 ▲ | 0.17 → 0.27 ▲ | 1591 → 1693 ▲ | 2886 | 0 | 12.6 → 13.4 ▼ | 228 | 151 | 0 | 0.1 | -1.55 | 11.1 |
| chin | Field | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, hole, knife edge, thin end, curved line → thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (2.1%) → 2 / 2 (2.1%) rebuilt | 0.85 → 0.76 ▲ | 0.8 → 0.73 ▲ | 26.9 | 2.08 | 3.39 → 3.73 ▼ | 5.67 → 6.08 ▼ | 0 | 0.25 | 5.13 | 151 | 0.26 → 0.29 ▲ | 2.07 → 2.26 ▲ | 24.5 | 0.15 → 0.16 ▲ | 0.17 → 0.18 ▲ | 2084 → 2312 ▲ | 3685 → 3979 ▲ | 2 → 0 ▼ | 1.4 → 12.3 ▼ | 277 | 210 | 0 | 1.7 → 1.6 ▼ | -0.59 | 13.7 → 14.8 ▲ |
| ear | Loft | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end | 2 / 2 (2.4%) → 2 / 2 (2.4%) rebuilt | 2.42 | 2.04 | 7.6 | 6.63 | 2.15 → 2.47 ▼ | 4.38 → 4.64 ▼ | 6.9 → 1.9 ▼ | 0.25 | 6.54 | 310 | 0.27 → 0.32 ▲ | 0.49 → 1.06 ▲ | 0 | 0.1 | 0.11 | 88.9 → 120 ▲ | 243 → 289 ▲ | 0 | 30.1 | 48.4 | 34.5 → 41.6 ▲ | 0 | 0.1 | 0.16 | 3 |
| ear | Field | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end | 2 / 2 (2.4%) → 2 / 2 (2.4%) rebuilt | 2.42 | 2.03 | 7.6 | 6.78 | 2.16 → 2.5 ▼ | 4.37 → 4.69 ▼ | 6.5 → 1.9 ▼ | 0.25 | 6.54 | 310 | 0.27 → 0.32 ▲ | 0.5 → 0.97 ▲ | 0 | 0.1 | 0.16 → 0.14 ▼ | 93.6 | 275 → 307 ▲ | 0 | 30.5 → 32.2 ▼ | 47.2 | 41.6 → 37.6 ▼ | 0 | 0.5 → 0.3 ▼ | 0.07 → 0.05 ▼ | 3.7 |
| eye | Loft | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end → thin for its size, would tip, noisy line, off the line, rough, thin flap, knife edge, thin end | 2 / 2 (3.2%) → 2 / 2 (3.2%) rebuilt | 2.66 → 3.06 ▼ | 1.66 → 1.93 ▼ | 9 | 4.75 | 2.37 → 2.62 ▼ | 5.29 → 5.59 ▼ | 5.1 → 2.3 ▼ | 0.3 | 7.42 | 196 | 0.35 → 0.38 ▲ | 2.28 → 3.08 ▲ | 6 → 8.5 ▲ | 0.11 | 0.1 → 0.11 ▲ | 216 → 202 ▼ | 431 → 372 ▼ | 0 | 38.5 → 31.2 ▲ | 59.7 → 47.1 ▼ | 20.8 → 18.4 ▼ | 0 | 0.1 | -0.08 → -0.07 ▲ | 13.4 |
| eye | Field | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end → thin for its size, would tip, noisy line, rough, thin flap, knife edge, thin end | 2 / 2 (3.2%) → 2 / 2 (3.2%) rebuilt | 2.03 → 3.07 ▼ | 1.27 → 1.93 ▼ | 6 | 6.33 | 2.39 → 2.64 ▼ | 5.52 → 5.98 ▼ | 4.6 → 2.3 ▼ | 0.3 | 7.42 | 196 | 0.32 → 0.36 ▲ | 1.33 → 1.69 ▲ | 3.5 | 0.13 → 0.12 ▼ | 0.16 | 243 → 193 ▼ | 484 | 0 | 20.6 | 37.1 → 34 ▼ | 21 → 10.1 ▼ | 0 | 0 | -0.59 | 14.1 |
| larynx_large | Loft | - | 2 / 2 (0.9%) → 2 / 2 (0.9%) rebuilt | - | - | - | - | - | - | - | 0.3 | 7.72 | 289 | - | - | - | - | - | - | - | - | - | - | - | - | - | - | - |
| larynx_large | Field | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line, curved face | 2 / 2 (0.9%) → 2 / 2 (0.9%) rebuilt | 0.95 | 2.34 → 2.22 ▲ | 32.7 | 1.68 | 3.06 | 8.76 | 0.3 → 0.1 ▼ | 0.3 | 7.72 | 289 | 0.35 | 6.37 | 4.5 → 3.9 ▼ | 0.17 | 0.32 → 0.3 ▼ | 1815 → 2058 ▲ | 4192 → 4469 ▲ | 0 | 18.7 → 17.7 ▲ | 272 → 292 ▲ | 177 → 196 ▲ | 0 | 0.9 → 0.6 ▼ | 1.74 → 1.62 ▼ | 17 |
| larynx_small | Loft | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (2.1%) → 2 / 2 (2.1%) rebuilt | 2.56 | 2.45 | 16.7 | 3.36 | 3.08 → 3.38 ▼ | 9.17 | 0 | 0.32 | 10.2 | 338 | 0.3 → 0.37 ▲ | 7 | 2.8 → 5 ▲ | 0.14 | 0.21 | 413 → 387 ▼ | 701 → 662 ▼ | 0 | 16.7 → 19.4 ▼ | 81.3 → 74.2 ▼ | 29.2 | 0 | 0 | -1.85 | 11.9 |
| larynx_small | Field | thin for its size, narrow land, noisy line, rough, thin flap, knife edge, thin end, curved line → thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (2.1%) → 2 / 2 (2.1%) rebuilt | 2.43 | 2.32 | 16.6 | 3.51 | 2.97 → 3.15 ▼ | 7.8 | 0 | 0.32 | 10.2 | 338 | 0.3 → 0.34 ▲ | 2.89 → 3.16 ▲ | 5.6 → 5.3 ▼ | 0.17 | 0.28 → 0.26 ▼ | 392 → 453 ▲ | 1171 | 0 | 20 → 24.7 ▼ | 67.8 → 73.4 ▲ | 21.7 → 20.4 ▼ | 0 | 1.7 | -1.66 | 13.7 |
| nose | Loft | thin for its size, narrow land, would tip, noisy line, knife edge, thin end → thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end | 2 / 2 (3.6%) → 2 / 2 (3.5%) rebuilt | 3.41 | 1.92 | 2.1 → 2.6 ▼ | 5.37 | 1.98 | 2.66 | 23.7 → 13 ▼ | 0.25 | 7.08 | 171 | 0.24 → 0.26 ▲ | 0.25 → 0.48 ▲ | 0 | 0.07 | 0.05 | 20.5 → 28.5 ▲ | 72.3 → 90.6 ▲ | 0 | 42.1 → 47.1 ▼ | 14 → 16.5 ▲ | 3.5 → 0 ▼ | 0.16 → 0.28 ▼ | 0.1 | -0.96 | 12.5 |
| nose | Field | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end | 2 / 2 (3.6%) → 2 / 2 (3.5%) rebuilt | 3.37 | 1.9 | 2.6 → 2.3 ▲ | 5.42 | 2.09 | 2.64 | 8.3 → 5.3 ▼ | 0.25 | 7.08 | 171 | 0.24 → 0.27 ▲ | 0.64 → 0.72 ▲ | 0 | 0.11 → 0.1 ▼ | 0.14 | 42.6 | 109 | 0 | 44.3 → 51.1 ▼ | 22.1 → 23.5 ▲ | 1.6 → 0 ▼ | 0.53 → 0.4 ▲ | 0 | -1.11 | 13.8 |
| scalp | Loft | thin for its size, narrow land, sharp lip, thin flap, knife edge, thin end, curved line | 2 / 2 (1.3%) → 2 / 2 (1.3%) rebuilt | 1.27 | 1.97 | 14.6 | 2.78 | 2.87 → 3.1 ▼ | 6.51 | 0 | 0.12 | 0.8 | 41.1 | 0.16 | 2.46 | 28 → 49.2 ▲ | 0.03 → 0.03 ▼ | 0.11 | 1435 | 2032 | 0 | 47.6 | 134 | 0 | 0 | 0.1 | -4.29 | 5.2 |
| scalp | Field | thin for its size, narrow land, rough, thin flap, hole, knife edge, thin end, curved line → thin for its size, narrow land, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (1.3%) → 2 / 2 (1.3%) rebuilt | 1.28 | 1.98 | 14.1 | 2.72 | 2.77 → 3.01 ▼ | 6.61 | 0 | 0.12 | 0.8 | 41.1 | 0.13 | 1.36 → 1.61 ▲ | 1.3 → 1.1 ▼ | 0.12 | 0.15 → 0.16 ▲ | 750 → 904 ▲ | 1495 → 1639 ▲ | 1 → 0 ▼ | 9 → 19.4 ▼ | 119 | 17.7 | 0 | 1.3 | -4.26 | 8.5 |
| test_bolus_standard | Loft | thin for its size, narrow land, would tip, thin flap, knife edge, thin end | 2 / 2 (1.4%) → 2 / 2 (1.4%) rebuilt | 1.61 | 2.24 | 3.9 | 7.9 | 3.21 | 9.08 | 1.2 → 1 ▼ | 0.18 | 4.1 | 212 | 0.16 → 0.18 ▲ | 0.23 → 0.44 ▲ | 0 → 0.1 ▲ | 0.03 | 0.03 | 92.6 → 101 ▲ | 276 → 254 ▼ | 0 | 36 → 47 ▼ | 48.3 → 41.2 ▼ | 6.1 → 0 ▼ | 0 | 0.1 | -0.8 | 5.4 |
| test_bolus_standard | Field | thin for its size, narrow land, would tip, thin flap, knife edge, thin end | 2 / 2 (1.4%) → 2 / 2 (1.4%) rebuilt | 1.61 | 2.24 | 3 | 8.72 | 3.25 | 9.08 | 1 | 0.18 | 4.1 | 212 | 0.16 → 0.17 ▲ | 0.43 → 0.36 ▼ | 0.7 → 0 ▼ | 0.04 | 0.1 → 0.12 ▲ | 76.7 | 269 | 0 | 44.7 | 33.8 → 39.5 ▲ | 10.4 | 0 | 0.2 → 0.3 ▲ | -1.16 | 4.2 |

Quality: 73 cell(s) better, 68 worse.
