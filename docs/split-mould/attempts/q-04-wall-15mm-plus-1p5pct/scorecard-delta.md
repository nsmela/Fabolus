# Parting split scorecard: before → after

A cell shows one number where nothing moved. ▼ is better, ▲ is worse.

## Gates and flange

| body | sweep | verdict | Apply returns | slope median ° | slope p90 ° | slope max ° | % past 45° | ripple p99 ° | bend p99 ° | turned over mm² | doubled over mm² | overlap when pulled mm³ | cutter crossings |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | PASS | split 55.5 / 44.4 → split 50.4 / 49.4 | 25.1 → 16.9 ▼ | 37.4 → 31.7 ▼ | 89.9 | 5.2 → 3.8 ▼ | 25.6 → 30.8 ▲ | 10.5 → 9.6 ▼ | 0 | 0 | 0 | 0 |
| chin | Sweep | WARN → REFUSE | split 52.3 / 47.6, 2 warning(s) → - | 61.1 → - | 76.9 → - | 89.7 → - | 92.8 → - | 50.1 → - | 19.3 → - | 8.2 → - | 2 → - | 2.3 → - | 0 → - |
| chin | Bisector | REFUSE | refused: Split.CutterNotSolid → - | 70.5 → - | 87.7 → - | 90 → - | 97.4 → - | 35.8 → - | 37.8 → - | 309.6 → - | 45.3 → - | 72 → - | 0 → - |
| chin | Bisector, solid | WARN → REFUSE | split 51.7 / 48.3, 2 warning(s) → - | 70.5 → - | 87.7 → - | 90 → - | 97.4 → - | 35.8 → - | 37.8 → - | 309.6 → - | 45.3 → - | 87.1 → - | 0 → - |
| chin | Field | PASS | split 55.1 / 44.8 → split 52.6 / 47.3 | 23.3 → 14.9 ▼ | 42.8 → 29.5 ▼ | 73.2 → 79 ▲ | 8.4 → 2 ▼ | 28.8 → 18.5 ▼ | 35.8 → 25.2 ▼ | 0 | 0 | 0 | 0 |
| ear | Loft | PASS | split 56.1 / 43.7 → split 50.8 / 49 | 5.2 → 4.1 ▼ | 9.8 → 8 ▼ | 49.6 → 49.7 ▲ | 0.2 → 0 ▼ | 21.5 → 20 ▼ | 3.1 → 1.9 ▼ | 0 | 0 | 0 | 0 |
| ear | Sweep | PASS → REFUSE | split 54.8 / 45 → - | 11.7 → - | 18.8 → - | 41.8 → - | 0 → - | 43.7 → - | 40.5 → - | 0 → - | 0 → - | 0 → - | 0 → - |
| ear | Bisector | REFUSE | refused: Split.CutterNotSolid → - | 16.9 → - | 30 → - | 81.9 → - | 2.2 → - | 39 → - | 16.3 → - | 0 → - | 0 → - | 0 → - | 0 → - |
| ear | Bisector, solid | PASS → REFUSE | split 55.6 / 44.4 → - | 16.9 → - | 30 → - | 81.9 → - | 2.2 → - | 39 → - | 16.3 → - | 0 → - | 0 → - | 0 → - | 0 → - |
| ear | Field | PASS | split 56.1 / 43.7 → split 50.8 / 49 | 4.6 → 3.2 ▼ | 9.7 → 6.3 ▼ | 48.8 → 47.2 ▼ | 0.1 → 0 ▼ | 24 → 10.2 ▼ | 22.3 → 9 ▼ | 0 | 0 | 0 | 0 |
| eye | Loft | PASS | split 53.3 / 46.4 → split 49.9 / 49.9 | 13.2 → 9.5 ▼ | 29.8 → 22.2 ▼ | 72.8 → 73.5 ▲ | 3.2 → 1.6 ▼ | 50.3 → 39.8 ▼ | 6 → 4.7 ▼ | 0 | 0 | 0 | 0 |
| eye | Sweep | PASS → REFUSE | split 53.4 / 46.3 → - | 23.5 → - | 71.6 → - | 86.2 → - | 22.1 → - | 65.6 → - | 60.8 → - | 0 → - | 0 → - | 0 → - | 0 → - |
| eye | Bisector | REFUSE | refused: Split.CutterNotSolid → - | 27.6 → - | 81.9 → - | 90 → - | 31 → - | 23.5 → - | 15.9 → - | 108.2 → - | 14.5 → - | 55.1 → - | 0 → - |
| eye | Bisector, solid | WARN → REFUSE | split 54.6 / 45.4, 2 warning(s) → - | 27.6 → - | 81.9 → - | 90 → - | 31 → - | 23.5 → - | 15.9 → - | 108.2 → - | 14.5 → - | 65 → - | 0 → - |
| eye | Field | PASS | split 51.8 / 47.9 → split 51.2 / 48.6 | 13.6 → 6.3 ▼ | 25.1 → 16 ▼ | 68.3 → 68.9 ▲ | 2.1 → 0.4 ▼ | 22.1 → 13 ▼ | 35.2 → 18.4 ▼ | 0 | 0 | 0 | 0 |
| larynx_large | Loft | REFUSE | refused: Split.CutterCrossesItself | 28.5 → 29.4 ▲ | 77.8 → 80.2 ▲ | 90 | 35 → 38 ▲ | 62.1 → 66.7 ▲ | 63.1 → 73.9 ▲ | 7553.3 → 15136.2 ▲ | 9005.5 → 14347.5 ▲ | - | 3730 → 3891 ▲ |
| larynx_large | Sweep | REFUSE | refused: Split.SealBreached → - | 56 → - | 86.3 → - | 90 → - | 72 → - | 81.2 → - | 92.8 → - | 2007.7 → - | 316 → - | - | 1206 → - |
| larynx_large | Bisector | REFUSE | refused: Split.CutterCrossesItself → - | 55.4 → - | 87.1 → - | 90 → - | 68.6 → - | 40.4 → - | 41.9 → - | 2189.5 → - | 303.3 → - | 2172.9 → - | 30 → - |
| larynx_large | Bisector, solid | WARN → REFUSE | split 57.5 / 42.5, 2 warning(s) → - | 55.4 → - | 87.1 → - | 90 → - | 68.6 → - | 40.4 → - | 41.9 → - | 2189.5 → - | 303.3 → - | 2340.4 → - | 0 → - |
| larynx_large | Field | PASS → REFUSE | split 60 / 39.9 → refused: Split.Specks | 32.1 → 18.4 ▼ | 67.7 → 57 ▼ | 87.6 | 33.1 → 17.2 ▼ | 34.7 → 25.5 ▼ | 41.5 → 27.6 ▼ | 0 | 0 | 0 | 0 |
| larynx_small | Loft | PASS → REFUSE | split 52.8 / 47 → refused: Split.Specks | 29.2 → 25.1 ▼ | 49.4 | 89.8 | 13.7 → 13.4 ▼ | 25.7 → 26.2 ▲ | 52.6 → 49.2 ▼ | 0 | 0 | 0 | 0 |
| larynx_small | Sweep | REFUSE | refused: Split.SealBreached → - | 40.4 → - | 77.5 → - | 89.8 → - | 46 → - | 54.5 → - | 69.7 → - | 314.8 → - | 22.3 → - | 220.3 → - | 8 → - |
| larynx_small | Bisector | REFUSE | refused: Split.CutterNotSolid → - | 49.4 → - | 82.8 → - | 90 → - | 54 → - | 49.6 → - | 44 → - | 1122.3 → - | 260.8 → - | 1000.5 → - | 225 → - |
| larynx_small | Bisector, solid | WARN → REFUSE | split 56.5 / 43.5, 2 warning(s) → - | 49.4 → - | 82.8 → - | 90 → - | 54 → - | 49.6 → - | 44 → - | 1122.3 → - | 260.8 → - | 1071.6 → - | 0 → - |
| larynx_small | Field | PASS → REFUSE | split 52.6 / 47.2 → refused: Split.Specks | 28.1 → 23.3 ▼ | 49.1 → 42.3 ▼ | 77.5 → 77.7 ▲ | 14.8 → 7.6 ▼ | 30.7 → 22.9 ▼ | 47.6 → 30.5 ▼ | 0 | 0 | 0 | 0 |
| nose | Loft | PASS | split 56.7 / 43.2 → split 57.7 / 42.1 | 16.5 → 12.3 ▼ | 30.6 → 27.4 ▼ | 44.2 | 0 | 20.4 → 16.7 ▼ | 3.5 → 2.9 ▼ | 0 | 0 | 0 | 0 |
| nose | Sweep | PASS → REFUSE | split 58.1 / 41.7 → - | 23.4 → - | 32.1 → - | 37 → - | 0 → - | 13.4 → - | 1.6 → - | 0 → - | 0 → - | 0 → - | 0 → - |
| nose | Bisector | REFUSE | refused: Split.CutterNotSolid → - | 20.3 → - | 39.5 → - | 73.6 → - | 5.8 → - | 30.6 → - | 17.4 → - | 0 → - | 0 → - | 0 → - | 11 → - |
| nose | Bisector, solid | PASS → REFUSE | split 57.5 / 42.5 → - | 20.3 → - | 39.5 → - | 73.6 → - | 5.8 → - | 30.6 → - | 17.4 → - | 0 → - | 0 → - | 0 → - | 0 → - |
| nose | Field | PASS | split 56.7 / 43.1 → split 58.2 / 41.6 | 14 → 8 ▼ | 30.2 → 19.7 ▼ | 51.6 → 50.4 ▼ | 0.4 → 0.1 ▼ | 26.2 → 10.7 ▼ | 29.4 → 16.1 ▼ | 0 | 0 | 0 | 0 |
| scalp | Loft | PASS | split 62.3 / 37.6 → split 56 / 43.9 | 31.5 → 27.1 ▼ | 42 → 39.9 ▼ | 50.2 | 1.4 → 0.7 ▼ | 7.2 → 7.9 ▲ | 3.3 → 2.2 ▼ | 0 | 0 | 0 | 0 |
| scalp | Sweep | PASS → REFUSE | split 50.5 / 49.4 → - | 67.4 → - | 77 → - | 82.6 → - | 89 → - | 7.1 → - | 5.3 → - | 0 → - | 0 → - | 0 → - | 0 → - |
| scalp | Bisector | REFUSE | refused: Split.CutterNotSolid → - | 71.6 → - | 85.9 → - | 90 → - | 92.8 → - | 20.9 → - | 22.1 → - | 313.7 → - | 39.8 → - | 27.2 → - | 19 → - |
| scalp | Bisector, solid | WARN → REFUSE | split 50.7 / 49.3, 2 warning(s) → - | 71.6 → - | 85.9 → - | 90 → - | 92.8 → - | 20.9 → - | 22.1 → - | 313.7 → - | 39.8 → - | 46 → - | 0 → - |
| scalp | Field | PASS | split 61.5 / 38.4 → split 55 / 44.9 | 28.4 → 21.7 ▼ | 44.1 → 36.5 ▼ | 70.8 → 70.5 ▼ | 9.2 → 4.2 ▼ | 21 → 13.8 ▼ | 37.4 → 20.1 ▼ | 0 | 0 | 0 | 0 |
| test_bolus_standard | Loft | PASS | split 52.7 / 47.1 → split 53.2 / 46.7 | 7.5 → 6.2 ▼ | 15.3 → 13.8 ▼ | 36.1 | 0 | 11.5 → 10.3 ▼ | 1.3 → 1 ▼ | 0 | 0 | 0 | 0 |
| test_bolus_standard | Sweep | REFUSE | refused: Split.CutterCrossesItself → - | 18.2 → - | 29.2 → - | 70.1 → - | 0.7 → - | 21.2 → - | 7.6 → - | 0 → - | 0 → - | 0 → - | 77 → - |
| test_bolus_standard | Bisector | PASS → REFUSE | split 52.9 / 47 → - | 14.9 → - | 28.5 → - | 75 → - | 4.1 → - | 32.3 → - | 12.2 → - | 0 → - | 0 → - | 0 → - | 0 → - |
| test_bolus_standard | Bisector, solid | PASS → REFUSE | split 53 / 47 → - | 14.9 → - | 28.5 → - | 75 → - | 4.1 → - | 32.3 → - | 12.2 → - | 0 → - | 0 → - | 0 → - | 0 → - |
| test_bolus_standard | Field | PASS | split 53 / 46.9 → split 53.4 / 46.5 | 6.4 → 4.3 ▼ | 12.5 → 9.4 ▼ | 42.1 → 38.9 ▼ | 0 | 10.7 → 6.8 ▼ | 10.2 → 6.9 ▼ | 0 | 0 | 0 | 0 |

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

72 cell(s) better, 16 worse.

## Quality

Two halves are given as their worse one, except the thin area, which is the two added. A change under a
twentieth of the figure, or under 0.005, is left as noise. More is better for the land, the thinnest section,
the tipping angle, the sharpest angle of a knife edge and the thin end; less is better for
everything else.

| body | sweep | quality | mould wall / base mm (wall as % of the mould's longest side) | thinnest section, % of the half's longest side | thinnest section mm | tips at ° | height ÷ narrowest footprint | land p10 mm | land median mm | % of line with land under 2 mm | line wobble RMS mm | sharp turns per 100 mm | zigzag ° per 100 mm | as cut: wobble RMS mm | off the traced max mm | lip under 30° % of edge | face p99 mm | roughest patch mm | under 1 mm by the cut mm² | under 2 mm by the cut mm² | holes | knife edge: sharpest ° | under 60° mm, both halves | under 45° mm, both halves | thin end, of the wall | overshoot mm | off flat face − line mm | face bend ° over 10 mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line → thin for its size, noisy line, off the line, sharp lip, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (2.1%) → 16.4 / 16.4 (13.2%) rebuilt | 1.08 → 2.02 ▼ | 1.02 → 2.51 ▼ | 26.9 → 29.6 ▼ | 2.07 → 1.61 ▼ | 2.85 → 19.5 ▼ | 4.91 → 25.1 ▼ | 1.4 → 0 ▼ | 0.25 | 5.13 | 151 | 0.28 → 0.31 ▲ | 2.93 → 3.22 ▲ | 18 → 47.6 ▲ | 0.1 → 0.09 ▼ | 0.17 → 0.24 ▲ | 1591 → 1344 ▼ | 2842 → 1985 ▼ | 0 | 12.6 → 27.5 ▼ | 228 → 214 ▼ | 149 → 107 ▼ | 0 | 0.1 | -1.6 → -0.52 ▲ | 11.1 → 8.2 ▼ |
| chin | Field | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, hole, knife edge, thin end, curved line → thin for its size, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (2.1%) → 16.4 / 16.4 (13.2%) rebuilt | 0.85 → 3.03 ▼ | 0.8 → 3.77 ▼ | 27.2 | 2.07 → 1.85 ▼ | 3.39 → 19.3 ▼ | 5.67 → 25.9 ▼ | 0 | 0.25 | 5.13 | 151 | 0.26 → 0.29 ▲ | 2.07 → 2.33 ▲ | 25.6 → 23.9 ▼ | 0.15 → 0.09 ▼ | 0.17 → 0.2 ▲ | 2084 → 1064 ▼ | 3685 → 1817 ▼ | 2 → 0 ▼ | 1.4 → 27.3 ▼ | 279 → 113 ▼ | 214 → 22.8 ▼ | 0 | 1.7 → 1.6 ▼ | -0.58 → -2.44 ▼ | 13.7 → 9.5 ▼ |
| ear | Loft | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end → noisy line | 2 / 2 (2.4%) → 16.2 / 16.2 (14.4%) rebuilt | 2.4 → 11.5 ▼ | 2 → 12.9 ▼ | 7.4 → 12.7 ▼ | 6.76 → 4.08 ▼ | 2.15 → 16.7 ▼ | 4.38 → 18.9 ▼ | 6.9 → 0 ▼ | 0.25 | 6.54 | 310 | 0.27 → 0.32 ▲ | 0.49 → 1.07 ▲ | 0 | 0.09 → 0.07 ▼ | 0.11 | 88.9 → 7.7 ▼ | 243 → 11.1 ▼ | 0 | 29.2 → 68.7 ▼ | 48.1 → 0 ▼ | 34.5 → 0 ▼ | 0 → 0.82 ▼ | 0.1 | 0.17 → 0.08 ▼ | 3 → 2.2 ▼ |
| ear | Field | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end → noisy line | 2 / 2 (2.4%) → 16.2 / 16.2 (14.4%) rebuilt | 2.39 → 11.5 ▼ | 2 → 12.9 ▼ | 7.4 → 12.6 ▼ | 6.94 → 4.18 ▼ | 2.16 → 16.7 ▼ | 4.37 → 19 ▼ | 6.5 → 0 ▼ | 0.25 | 6.54 | 310 | 0.27 → 0.32 ▲ | 0.5 → 0.96 ▲ | 0 | 0.1 → 0.04 ▼ | 0.16 → 0.14 ▼ | 93 → 2.1 ▼ | 275 → 5.9 ▼ | 0 | 30.5 → 69.4 ▼ | 45.1 → 0 ▼ | 41.6 → 0 ▼ | 0 → 0.86 ▼ | 0.5 → 0.2 ▼ | 0.07 → -0.41 ▼ | 3.6 → 2.1 ▼ |
| eye | Loft | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end → noisy line, off the line, thin flap | 2 / 2 (3.2%) → 15.88 / 15.88 (17.5%) rebuilt | 2.66 → 14.7 ▼ | 1.66 → 13.3 ▼ | 9 → 14.7 ▼ | 4.83 → 3.33 ▼ | 2.37 → 16.5 ▼ | 5.29 → 19.9 ▼ | 5.1 → 0 ▼ | 0.3 | 7.42 | 196 | 0.35 → 0.4 ▲ | 2.28 → 3.1 ▲ | 6 → 8.2 ▲ | 0.11 → 0.07 ▼ | 0.1 → 0.1 ▼ | 216 → 101 ▼ | 431 → 109 ▼ | 0 | 38.5 → 67.4 ▼ | 59.7 → 0 ▼ | 20.8 → 0 ▼ | 0 → 0.96 ▼ | 0.1 | -0.08 → -0.09 ▼ | 13.8 → 8.3 ▼ |
| eye | Field | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end → noisy line, thin flap | 2 / 2 (3.2%) → 15.88 / 15.88 (17.5%) rebuilt | 2.03 → 14.5 ▼ | 1.27 → 13.2 ▼ | 5.8 → 12.4 ▼ | 6.47 → 3.74 ▼ | 2.39 → 16.6 ▼ | 5.52 → 20.1 ▼ | 4.6 → 0 ▼ | 0.3 | 7.42 | 196 | 0.32 → 0.36 ▲ | 1.33 → 1.69 ▲ | 3.5 | 0.13 → 0.06 ▼ | 0.17 | 243 → 109 ▼ | 506 → 152 ▼ | 0 | 21.3 → 77 ▼ | 37.1 → 0 ▼ | 21 → 0 ▼ | 0 → 1 ▼ | 0 | -0.57 → -1.49 ▼ | 14.3 → 7 ▼ |
| larynx_large | Loft | - | 2 / 2 (0.9%) → 18.44 / 18.44 (6.9%) rebuilt | - | - | - | - | - | - | - | 0.3 | 7.72 | 289 | - | - | - | - | - | - | - | - | - | - | - | - | - | - | - |
| larynx_large | Field | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line, curved face → noisy line, off the line, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (0.9%) → 18.44 / 18.44 (6.9%) rebuilt | 1 → 4.07 ▼ | 2.34 → 10.8 ▼ | 31.9 | 1.64 | 3.15 → 20.3 ▼ | 9.18 → 33.7 ▼ | 0.3 → 0 ▼ | 0.3 | 7.72 | 289 | 0.35 | 6.37 | 4.5 → 3.9 ▼ | 0.17 → 0.12 ▼ | 0.3 | 1815 → 1315 ▼ | 4192 → 2885 ▼ | 0 | 18.7 → 32.5 ▼ | 272 → 219 ▼ | 177 → 17.8 ▼ | 0 → 0.08 ▼ | 0.9 → 0.6 ▼ | 1.74 → -1.69 ▼ | 17.2 → 12 ▼ |
| larynx_small | Loft | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line → noisy line, off the line, rough, thin flap, knife edge, curved line | 2 / 2 (2.1%) → 16.37 / 16.37 (13.2%) rebuilt | 2.51 → 13.2 ▼ | 2.39 → 16.4 ▼ | 16.7 → 17.8 ▼ | 3.39 → 2.92 ▼ | 3.08 → 17.5 ▼ | 9.03 → 21.8 ▼ | 0 | 0.32 | 10.2 | 338 | 0.3 → 0.37 ▲ | 6.95 | 2.8 → 4.8 ▲ | 0.14 → 0.12 ▼ | 0.21 → 0.22 ▲ | 413 → 303 ▼ | 701 → 473 ▼ | 0 | 16.7 → 56.9 ▼ | 81.3 → 43.1 ▼ | 28.7 → 0 ▼ | 0 → 0.9 ▼ | 0 | -1.84 → -0.11 ▲ | 11.4 |
| larynx_small | Field | thin for its size, narrow land, noisy line, rough, thin flap, knife edge, thin end, curved line → noisy line, off the line, rough, thin flap, knife edge, curved line | 2 / 2 (2.1%) → 16.37 / 16.37 (13.2%) rebuilt | 2.36 → 13.2 ▼ | 2.24 → 16.4 ▼ | 16.6 → 19.5 ▼ | 3.54 → 2.93 ▼ | 2.97 → 18.5 ▼ | 7.78 → 22.7 ▼ | 0 | 0.32 | 10.2 | 338 | 0.3 → 0.34 ▲ | 2.89 → 3.06 ▲ | 5.6 → 5.3 ▼ | 0.17 → 0.12 ▼ | 0.28 → 0.26 ▼ | 392 → 369 ▼ | 1154 → 747 ▼ | 0 | 20 → 58.9 ▼ | 67.8 → 25.1 ▼ | 21.7 → 0 ▼ | 0 → 0.93 ▼ | 1.7 | -1.64 → -1.98 ▼ | 13.6 |
| nose | Loft | thin for its size, narrow land, would tip, noisy line, knife edge, thin end → noisy line | 2 / 2 (3.6%) → 15.79 / 15.79 (18.8%) rebuilt | 3.44 → 16.1 ▼ | 1.93 → 13.5 ▼ | 2.1 → 13.9 ▼ | 5.53 → 3.31 ▼ | 1.91 → 15.8 ▼ | 2.53 → 16.5 ▼ | 23.7 → 0 ▼ | 0.25 | 7.08 | 171 | 0.24 → 0.26 ▲ | 0.25 → 0.48 ▲ | 0 | 0.07 → 0.04 ▼ | 0.05 | 20.5 → 5.7 ▼ | 72.3 → 5.7 ▼ | 0 | 42.1 → 71.2 ▼ | 14 → 0 ▼ | 3.5 → 0 ▼ | 0.16 → 0.95 ▼ | 0.1 | -0.94 → -0.37 ▲ | 12.8 → 9 ▼ |
| nose | Field | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end → noisy line | 2 / 2 (3.6%) → 15.79 / 15.79 (18.8%) rebuilt | 3.41 → 17.2 ▼ | 1.91 → 14.4 ▼ | 2.6 → 14.2 ▼ | 5.43 → 3.32 ▼ | 2.02 → 15.9 ▼ | 2.57 → 16.7 ▼ | 8.3 → 0 ▼ | 0.25 | 7.08 | 171 | 0.24 → 0.27 ▲ | 0.64 → 0.73 ▲ | 0 | 0.11 → 0.05 ▼ | 0.14 | 44.7 → 5.6 ▼ | 112 → 13.5 ▼ | 0 | 44.3 → 79.1 ▼ | 22.1 → 0 ▼ | 1.6 → 0 ▼ | 0.53 → 0.98 ▼ | 0 | -1.11 → -1.71 ▼ | 13.5 → 8.5 ▼ |
| scalp | Loft | thin for its size, narrow land, sharp lip, thin flap, knife edge, thin end, curved line → sharp lip, thin flap, knife edge, thin end, curved line | 2 / 2 (1.3%) → 17.27 / 17.27 (9.3%) rebuilt | 1.27 → 6.26 ▼ | 1.96 → 11.6 ▼ | 14.4 → 23.3 ▼ | 2.77 → 2.42 ▼ | 2.87 → 18.9 ▼ | 6.4 → 22.7 ▼ | 0 | 0.12 | 0.8 | 41.1 | 0.16 → 0.15 ▼ | 2.37 | 28 → 49.9 ▲ | 0.04 | 0.1 | 1342 | 2099 → 1763 ▼ | 0 | 47.9 → 52.5 ▼ | 137 → 116 ▼ | 0 | 0 → 0.13 ▼ | 0.1 | -4.21 → -1.87 ▲ | 5.3 → 5 ▼ |
| scalp | Field | thin for its size, narrow land, rough, thin flap, hole, knife edge, thin end, curved line → thin flap, curved line | 2 / 2 (1.3%) → 17.27 / 17.27 (9.3%) rebuilt | 1.28 → 9.39 ▼ | 1.97 → 17.2 ▼ | 13.9 → 21.9 ▼ | 2.71 → 2.49 ▼ | 2.77 → 18.4 ▼ | 6.48 → 22.1 ▼ | 0 | 0.12 | 0.8 | 41.1 | 0.13 | 1.36 → 1.51 ▲ | 1.3 → 1.1 ▼ | 0.12 → 0.08 ▼ | 0.15 → 0.17 ▲ | 750 → 686 ▼ | 1495 → 1164 ▼ | 1 → 0 ▼ | 9 → 61.8 ▼ | 121 → 0 ▼ | 17 → 0 ▼ | 0 → 0.82 ▼ | 1.3 | -4.34 → -3.72 ▲ | 8.4 |
| test_bolus_standard | Loft | thin for its size, narrow land, would tip, thin flap, knife edge, thin end → would tip | 2 / 2 (1.4%) → 17.02 / 17.02 (10.1%) rebuilt | 1.6 → 10.1 ▼ | 2.23 → 17 ▼ | 3.8 → 9.9 ▼ | 7.99 → 5.15 ▼ | 3.13 → 18.3 ▼ | 9.06 → 24.1 ▼ | 1.2 → 0 ▼ | 0.18 | 4.1 | 212 | 0.16 → 0.18 ▲ | 0.23 → 0.34 ▲ | 0 | 0.03 → 0.03 ▼ | 0.03 | 92.6 → 9.7 ▼ | 276 → 9.7 ▼ | 0 | 36 → 70.3 ▼ | 48.3 → 0 ▼ | 6.1 → 0 ▼ | 0 → 0.98 ▼ | 0.1 | -0.8 → -0.42 ▲ | 5.4 → 4.5 ▼ |
| test_bolus_standard | Field | thin for its size, narrow land, would tip, thin flap, knife edge, thin end → would tip | 2 / 2 (1.4%) → 17.02 / 17.02 (10.1%) rebuilt | 1.61 → 10.1 ▼ | 2.23 → 17.1 ▼ | 2.9 → 9 ▼ | 8.78 → 5.5 ▼ | 3.17 → 18.3 ▼ | 9.07 → 24.1 ▼ | 1 → 0 ▼ | 0.18 | 4.1 | 212 | 0.16 → 0.17 ▲ | 0.43 → 0.36 ▼ | 0.7 → 0 ▼ | 0.04 → 0.03 ▼ | 0.1 → 0.12 ▲ | 74.7 → 8 ▼ | 268 → 22.5 ▼ | 0 | 44 → 75.1 ▼ | 33.8 → 0 ▼ | 10.7 → 0 ▼ | 0 → 1.02 ▼ | 0.2 → 0.3 ▲ | -1.17 | 4.2 → 2.6 ▼ |

Quality: 232 cell(s) better, 39 worse.
