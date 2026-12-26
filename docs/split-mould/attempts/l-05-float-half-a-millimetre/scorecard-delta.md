# Parting split scorecard: before → after

A cell shows one number where nothing moved. ▼ is better, ▲ is worse.

## Gates and flange

| body | sweep | verdict | Apply returns | slope median ° | slope p90 ° | slope max ° | % past 45° | ripple p99 ° | bend p99 ° | turned over mm² | doubled over mm² | overlap when pulled mm³ | cutter crossings |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | PASS | split 55.5 / 44.4 | 25.1 → 23.2 ▼ | 37.4 → 37.1 ▼ | 89.9 → 79 ▼ | 5.2 → 5.1 ▼ | 25.6 → 14.5 ▼ | 10.5 → 9.3 ▼ | 0 | 0 | 0 | 0 |
| chin | Sweep | WARN → REFUSE | split 52.3 / 47.6, 2 warning(s) → - | 61.1 → - | 76.9 → - | 89.7 → - | 92.8 → - | 50.1 → - | 19.3 → - | 8.2 → - | 2 → - | 2.3 → - | 0 → - |
| chin | Bisector | REFUSE | refused: Split.CutterNotSolid → - | 70.5 → - | 87.7 → - | 90 → - | 97.4 → - | 35.8 → - | 37.8 → - | 309.6 → - | 45.3 → - | 72 → - | 0 → - |
| chin | Bisector, solid | WARN → REFUSE | split 51.7 / 48.3, 2 warning(s) → - | 70.5 → - | 87.7 → - | 90 → - | 97.4 → - | 35.8 → - | 37.8 → - | 309.6 → - | 45.3 → - | 87.1 → - | 0 → - |
| chin | Field | PASS | split 55.1 / 44.8 → split 55.2 / 44.8 | 23.3 | 42.8 | 73.2 → 72 ▼ | 8.4 → 8 ▼ | 28.8 → 25.5 ▼ | 35.8 → 36.2 ▲ | 0 | 0 | 0 | 0 |
| ear | Loft | PASS | split 56.1 / 43.7 | 5.2 → 4.3 ▼ | 9.8 → 8.7 ▼ | 49.6 → 28.3 ▼ | 0.2 → 0 ▼ | 21.5 → 8.4 ▼ | 3.1 → 1.5 ▼ | 0 | 0 | 0 | 0 |
| ear | Sweep | PASS → REFUSE | split 54.8 / 45 → - | 11.7 → - | 18.8 → - | 41.8 → - | 0 → - | 43.7 → - | 40.5 → - | 0 → - | 0 → - | 0 → - | 0 → - |
| ear | Bisector | REFUSE | refused: Split.CutterNotSolid → - | 16.9 → - | 30 → - | 81.9 → - | 2.2 → - | 39 → - | 16.3 → - | 0 → - | 0 → - | 0 → - | 0 → - |
| ear | Bisector, solid | PASS → REFUSE | split 55.6 / 44.4 → - | 16.9 → - | 30 → - | 81.9 → - | 2.2 → - | 39 → - | 16.3 → - | 0 → - | 0 → - | 0 → - | 0 → - |
| ear | Field | PASS | split 56.1 / 43.7 | 4.6 → 4.4 ▼ | 9.7 → 9.1 ▼ | 48.8 → 44 ▼ | 0.1 → 0 ▼ | 24 → 18.1 ▼ | 22.3 → 16.5 ▼ | 0 | 0 | 0 | 0 |
| eye | Loft | PASS | split 53.3 / 46.4 → split 53.5 / 46.2 | 13.2 → 14 ▲ | 29.8 → 34.1 ▲ | 72.8 → 51.6 ▼ | 3.2 → 1.8 ▼ | 50.3 → 22 ▼ | 6 | 0 | 0 | 0 | 0 |
| eye | Sweep | PASS → REFUSE | split 53.4 / 46.3 → - | 23.5 → - | 71.6 → - | 86.2 → - | 22.1 → - | 65.6 → - | 60.8 → - | 0 → - | 0 → - | 0 → - | 0 → - |
| eye | Bisector | REFUSE | refused: Split.CutterNotSolid → - | 27.6 → - | 81.9 → - | 90 → - | 31 → - | 23.5 → - | 15.9 → - | 108.2 → - | 14.5 → - | 55.1 → - | 0 → - |
| eye | Bisector, solid | WARN → REFUSE | split 54.6 / 45.4, 2 warning(s) → - | 27.6 → - | 81.9 → - | 90 → - | 31 → - | 23.5 → - | 15.9 → - | 108.2 → - | 14.5 → - | 65 → - | 0 → - |
| eye | Field | PASS | split 51.8 / 47.9 | 13.6 | 25.2 | 68.3 → 64 ▼ | 2.1 → 1.1 ▼ | 22.1 → 22.3 ▲ | 35.2 → 26.3 ▼ | 0 | 0 | 0 | 0 |
| larynx_large | Loft | REFUSE | refused: Split.CutterCrossesItself | 28.5 → 28.7 ▲ | 77.8 → 75.9 ▼ | 90 | 35 → 33.7 ▼ | 62.1 → 52.9 ▼ | 63.1 → 54.7 ▼ | 7553.3 → 7171.7 ▼ | 9005.5 → 8815.3 ▼ | - | 3730 → 3577 ▼ |
| larynx_large | Sweep | REFUSE | refused: Split.SealBreached → - | 56 → - | 86.3 → - | 90 → - | 72 → - | 81.2 → - | 92.8 → - | 2007.7 → - | 316 → - | - | 1206 → - |
| larynx_large | Bisector | REFUSE | refused: Split.CutterCrossesItself → - | 55.4 → - | 87.1 → - | 90 → - | 68.6 → - | 40.4 → - | 41.9 → - | 2189.5 → - | 303.3 → - | 2172.9 → - | 30 → - |
| larynx_large | Bisector, solid | WARN → REFUSE | split 57.5 / 42.5, 2 warning(s) → - | 55.4 → - | 87.1 → - | 90 → - | 68.6 → - | 40.4 → - | 41.9 → - | 2189.5 → - | 303.3 → - | 2340.4 → - | 0 → - |
| larynx_large | Field | PASS | split 60 / 39.9 | 32.1 → 32 ▼ | 67.7 → 68.3 ▲ | 87.6 | 33.1 → 33 ▼ | 34.7 → 31.1 ▼ | 41.5 → 40.9 ▼ | 0 | 0 | 0 | 0 |
| larynx_small | Loft | PASS | split 52.8 / 47 → split 53 / 46.8 | 29.2 → 25.6 ▼ | 49.4 → 47 ▼ | 89.8 → 74.9 ▼ | 13.7 → 11.8 ▼ | 25.7 → 12.7 ▼ | 52.6 → 47.6 ▼ | 0 | 0 | 0 | 0 |
| larynx_small | Sweep | REFUSE | refused: Split.SealBreached → - | 40.4 → - | 77.5 → - | 89.8 → - | 46 → - | 54.5 → - | 69.7 → - | 314.8 → - | 22.3 → - | 220.3 → - | 8 → - |
| larynx_small | Bisector | REFUSE | refused: Split.CutterNotSolid → - | 49.4 → - | 82.8 → - | 90 → - | 54 → - | 49.6 → - | 44 → - | 1122.3 → - | 260.8 → - | 1000.5 → - | 225 → - |
| larynx_small | Bisector, solid | WARN → REFUSE | split 56.5 / 43.5, 2 warning(s) → - | 49.4 → - | 82.8 → - | 90 → - | 54 → - | 49.6 → - | 44 → - | 1122.3 → - | 260.8 → - | 1071.6 → - | 0 → - |
| larynx_small | Field | PASS | split 52.6 / 47.2 → split 52.9 / 46.9 | 28.1 → 27.8 ▼ | 49.1 → 49.5 ▲ | 77.5 → 76.8 ▼ | 14.8 → 15.1 ▲ | 30.7 → 30 ▼ | 47.6 → 45.5 ▼ | 0 | 0 | 0 | 0 |
| nose | Loft | PASS | split 56.7 / 43.2 → split 56.7 / 43.1 | 16.5 → 12.9 ▼ | 30.6 → 30.3 ▼ | 44.2 → 42.6 ▼ | 0 | 20.4 → 14.1 ▼ | 3.5 → 3.3 ▼ | 0 | 0 | 0 | 0 |
| nose | Sweep | PASS → REFUSE | split 58.1 / 41.7 → - | 23.4 → - | 32.1 → - | 37 → - | 0 → - | 13.4 → - | 1.6 → - | 0 → - | 0 → - | 0 → - | 0 → - |
| nose | Bisector | REFUSE | refused: Split.CutterNotSolid → - | 20.3 → - | 39.5 → - | 73.6 → - | 5.8 → - | 30.6 → - | 17.4 → - | 0 → - | 0 → - | 0 → - | 11 → - |
| nose | Bisector, solid | PASS → REFUSE | split 57.5 / 42.5 → - | 20.3 → - | 39.5 → - | 73.6 → - | 5.8 → - | 30.6 → - | 17.4 → - | 0 → - | 0 → - | 0 → - | 0 → - |
| nose | Field | PASS | split 56.7 / 43.1 → split 56.7 / 43.2 | 14 → 13.6 ▼ | 30.2 → 27.5 ▼ | 51.6 → 43.6 ▼ | 0.4 → 0 ▼ | 26.2 → 12.9 ▼ | 29.4 → 23.2 ▼ | 0 | 0 | 0 | 0 |
| scalp | Loft | PASS | split 62.3 / 37.6 → split 62.2 / 37.7 | 31.5 → 31.7 ▲ | 42 → 42.3 ▲ | 50.2 → 49.4 ▼ | 1.4 → 2.7 ▲ | 7.2 → 5.5 ▼ | 3.3 → 2.5 ▼ | 0 | 0 | 0 | 0 |
| scalp | Sweep | PASS → REFUSE | split 50.5 / 49.4 → - | 67.4 → - | 77 → - | 82.6 → - | 89 → - | 7.1 → - | 5.3 → - | 0 → - | 0 → - | 0 → - | 0 → - |
| scalp | Bisector | REFUSE | refused: Split.CutterNotSolid → - | 71.6 → - | 85.9 → - | 90 → - | 92.8 → - | 20.9 → - | 22.1 → - | 313.7 → - | 39.8 → - | 27.2 → - | 19 → - |
| scalp | Bisector, solid | WARN → REFUSE | split 50.7 / 49.3, 2 warning(s) → - | 71.6 → - | 85.9 → - | 90 → - | 92.8 → - | 20.9 → - | 22.1 → - | 313.7 → - | 39.8 → - | 46 → - | 0 → - |
| scalp | Field | PASS | split 61.5 / 38.4 | 28.4 | 44.1 | 70.8 → 70.4 ▼ | 9.1 | 21 → 20.8 ▼ | 37.4 → 36.7 ▼ | 0 | 0 | 0 | 0 |
| test_bolus_standard | Loft | PASS | split 52.7 / 47.1 | 7.5 → 7.7 ▲ | 15.3 → 14.7 ▼ | 36.1 → 24.1 ▼ | 0 | 11.5 → 5.2 ▼ | 1.3 → 0.7 ▼ | 0 | 0 | 0 | 0 |
| test_bolus_standard | Sweep | REFUSE | refused: Split.CutterCrossesItself → - | 18.2 → - | 29.2 → - | 70.1 → - | 0.7 → - | 21.2 → - | 7.6 → - | 0 → - | 0 → - | 0 → - | 77 → - |
| test_bolus_standard | Bisector | PASS → REFUSE | split 52.9 / 47 → - | 14.9 → - | 28.5 → - | 75 → - | 4.1 → - | 32.3 → - | 12.2 → - | 0 → - | 0 → - | 0 → - | 0 → - |
| test_bolus_standard | Bisector, solid | PASS → REFUSE | split 53 / 47 → - | 14.9 → - | 28.5 → - | 75 → - | 4.1 → - | 32.3 → - | 12.2 → - | 0 → - | 0 → - | 0 → - | 0 → - |
| test_bolus_standard | Field | PASS | split 53 / 46.9 | 6.4 → 6.3 ▼ | 12.5 → 12.2 ▼ | 42.1 → 31.5 ▼ | 0 | 10.7 → 8.7 ▼ | 10.2 → 8.8 ▼ | 0 | 0 | 0 | 0 |

## Parting line

| body | loop | points | steer max ° | steer RMS ° | turn RMS ° | height range mm | off-centre max | back-steps | footprint crossings | turned 30° max mm | turned 60° max mm | steepest climb ° | length past 45° mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | 0 | 151 | 42 → 18.2 ▼ | 8.5 → 5 ▼ | 16.3 → 9.8 ▼ | 33.8 → 29.3 ▼ | 0.3 | 0 | 0 | 0.9 → 0.8 ▼ | 0 | 79.8 → 73.5 ▼ | 11.1 → 11.9 ▲ |
| ear | 0 | 137 | 41.7 → 5.5 ▼ | 6 → 1.9 ▼ | 18.2 → 10.1 ▼ | 6.7 | 0.1 | 0 | 0 | 0.8 → 0.3 ▼ | 0.8 → 0.4 ▼ | 25 → 16 ▼ | 0 |
| eye | 0 | 89 | 67.7 → 28.4 ▼ | 10.1 → 6.5 ▼ | 18.5 → 11.9 ▼ | 12.4 → 16 ▲ | 0.3 | 0 | 0 | 4.6 → 5.1 ▲ | 4.6 → 5.1 ▲ | 63.9 → 45 ▼ | 4.4 → 0 ▼ |
| larynx_large | 0 | 473 | 84.7 → 21.4 ▼ | 8.3 → 3.5 ▼ | 17.2 → 9.9 ▼ | 105.2 → 106.9 ▲ | 0.3 → 0.5 ▲ | 327 → 330 ▲ | 1 | 1 → 0.7 ▼ | 1 → 0.7 ▼ | 89.2 → 85.1 ▼ | 173.3 → 179.3 ▲ |
| larynx_large | 1 | 92 | 98 → 19.1 ▼ | 15.7 → 5.5 ▼ | 19.2 → 8.8 ▼ | 19.2 → 19.4 ▲ | 0.3 | 2 → 0 ▼ | 0 |  |  | 79.9 → 71.3 ▼ | 17 → 17.6 ▲ |
| larynx_small | 0 | 222 | 65.3 → 11.4 ▼ | 9.6 → 3.8 ▼ | 16.3 → 8.1 ▼ | 42.7 → 43.6 ▲ | 0.3 → 0.5 ▲ | 0 | 0 | 5.2 | 0.1 | 82.9 → 65.8 ▼ | 73.4 → 67.4 ▼ |
| larynx_small | 1 | 148 | 35.6 → 10.8 ▼ | 9.2 → 3.6 ▼ | 15.1 → 6.8 ▼ | 22 → 15.9 ▼ | 0.1 → 0.2 ▲ | 0 | 0 |  |  | 73.6 → 51.1 ▼ | 12.2 → 4.8 ▼ |
| nose | 0 | 80 | 20.2 → 15.2 ▼ | 6.8 → 4.7 ▼ | 15.1 → 8.9 ▼ | 14.5 → 14.1 ▼ | 0.1 | 0 | 0 | 0.2 | 0.2 | 43.8 → 41.2 ▼ | 0 |
| scalp | 0 | 223 | 14.9 → 6.3 ▼ | 2.6 → 2.1 ▼ | 6.8 → 5.1 ▼ | 67.9 → 67.6 ▼ | 0.1 | 0 | 0 | 0 | 0 | 50 → 49 ▼ | 20 → 28.1 ▲ |
| test_bolus_standard | 0 | 251 | 20.6 → 6.5 ▼ | 4.4 → 2.1 ▼ | 10.2 → 4.8 ▼ | 13.2 → 12.9 ▼ | 0.1 | 0 | 0 | 0 | 0 | 35.3 → 23.5 ▼ | 0 |

128 cell(s) better, 26 worse.

## Quality

Two halves are given as their worse one, except the thin area, which is the two added. A change under a
twentieth of the figure, or under 0.005, is left as noise. More is better for the land, the thinnest section,
the tipping angle, the sharpest angle of a knife edge and the thin end against the thick; less is better for
everything else.

| body | sweep | quality | mould wall / base mm (wall as % of the mould's longest side) | thinnest section, % of the half's longest side | thinnest section mm | tips at ° | height ÷ narrowest footprint | land p10 mm | land median mm | % of line with land under 2 mm | line wobble RMS mm | sharp turns per 100 mm | zigzag ° per 100 mm | as cut: wobble RMS mm | off the traced max mm | lip under 30° % of edge | face p99 mm | roughest patch mm | under 1 mm by the cut mm² | under 2 mm by the cut mm² | holes | knife edge: sharpest ° | under 45° mm, both halves | thin end ÷ thick end | overshoot mm | off flat face − line mm | face bend ° over 10 mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, knife edge, wedge, curved line → thin for its size, narrow land, noisy line, rough, thin flap, knife edge, wedge, curved line | 2 / 2 (2.1%) | 1.08 → 0.9 ▲ | 1.02 → 0.86 ▲ | 26.9 | 2.07 | 2.73 | 5.03 | 1.4 → 2.4 ▲ | 0.25 → 0.22 ▼ | 5.13 → 2.07 ▼ | 151 → 48.3 ▼ | 0.29 | 2.97 | 18 → 2.7 ▼ | 0.1 → 0.11 ▲ | 0.17 → 0.12 ▼ | 1591 → 1824 ▲ | 2842 → 3251 ▲ | 0 | 12.6 → 13.4 ▼ | 149 → 158 ▲ | 0 | 0.1 | -1.6 → -1.46 ▲ | 10.9 |
| chin | Field | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, hole, knife edge, wedge, curved line → thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, knife edge, wedge, curved line | 2 / 2 (2.1%) | 0.85 → 0.74 ▲ | 0.8 → 0.7 ▲ | 27 | 2.07 | 3.25 | 5.51 | 0 → 0.7 ▲ | 0.25 → 0.22 ▼ | 5.13 → 2.07 ▼ | 151 → 48.3 ▼ | 0.26 | 2.07 → 1.71 ▼ | 25.6 → 23.6 ▼ | 0.15 → 0.14 ▼ | 0.17 → 0.19 ▲ | 2084 → 2213 ▲ | 3874 | 2 → 0 ▼ | 1.4 → 5.1 ▼ | 212 | 0 | 1.7 → 1.4 ▼ | -0.58 → -0.65 ▼ | 13.7 |
| ear | Loft | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge | 2 / 2 (2.4%) | 2.4 | 2.01 | 7.4 | 6.79 | 2.05 | 4.38 → 4.15 ▲ | 6.9 → 8.2 ▲ | 0.25 → 0.2 ▼ | 6.54 → 2.34 ▼ | 310 → 126 ▼ | 0.27 | 0.49 → 0.78 ▲ | 0 | 0.09 → 0.04 ▼ | 0.11 → 0.04 ▼ | 89 | 243 | 0 | 30.6 | 34.5 → 32 ▼ | 0.57 | 0.1 | 0.17 | 2.9 |
| ear | Field | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge → thin for its size, narrow land, would tip, noisy line, thin flap, knife edge | 2 / 2 (2.4%) | 2.4 | 2 | 7.4 | 6.88 | 2.06 | 4.28 | 6.5 → 8.2 ▲ | 0.25 → 0.2 ▼ | 6.54 → 2.34 ▼ | 310 → 126 ▼ | 0.27 | 0.5 → 0.75 ▲ | 0 | 0.1 → 0.07 ▼ | 0.16 → 0.13 ▼ | 95.5 | 277 | 0 | 30.5 | 42 | 0.55 | 0.5 | 0.06 | 3.6 |
| eye | Loft | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge → thin for its size, narrow land, would tip, noisy line, thin flap, knife edge | 2 / 2 (3.2%) | 2.55 | 1.59 | 9.2 | 4.83 → 4.24 ▼ | 2.37 → 2.19 ▲ | 5.13 | 5.1 → 6.9 ▲ | 0.3 → 0.27 ▼ | 7.42 → 4.02 ▼ | 196 → 82.7 ▼ | 0.35 → 0.32 ▼ | 2.28 → 0.97 ▼ | 6 → 3 ▼ | 0.11 → 0.07 ▼ | 0.1 → 0.08 ▼ | 224 | 442 | 0 | 38.5 → 42.2 ▼ | 20.8 → 18.5 ▼ | 0.86 → 0.68 ▲ | 0.1 | -0.08 → -0.09 ▼ | 13.2 |
| eye | Field | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge | 2 / 2 (3.2%) | 2.07 | 1.29 | 6.1 | 6.32 | 2.39 → 2.2 ▲ | 5.54 | 4.6 → 6.9 ▲ | 0.3 → 0.27 ▼ | 7.42 → 4.02 ▼ | 196 → 82.7 ▼ | 0.32 → 0.31 ▼ | 1.33 → 0.74 ▼ | 3.4 → 2.7 ▼ | 0.13 → 0.12 ▼ | 0.16 → 0.17 ▲ | 243 → 257 ▲ | 506 → 535 ▲ | 0 | 21.8 | 21.4 | 0.83 | 0 | -0.59 | 13.8 |
| larynx_large | Loft | - | 2 / 2 (0.9%) | - | - | - | - | - | - | - | 0.3 → 0.25 ▼ | 7.72 → 3.47 ▼ | 289 → 112 ▼ | - | - | - | - | - | - | - | - | - | - | - | - | - | - |
| larynx_large | Field | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, wedge, curved line, curved face | 2 / 2 (0.9%) | 0.99 | 2.32 | 32.6 | 1.66 | 3.05 | 9.02 | 0.3 → 0.2 ▼ | 0.3 → 0.25 ▼ | 7.72 → 3.47 ▼ | 289 → 112 ▼ | 0.33 | 6.44 → 6.08 ▼ | 4.5 | 0.17 → 0.16 ▼ | 0.32 → 0.29 ▼ | 1872 | 4356 | 0 | 18.7 | 181 | 0.23 | 0.9 → 0.7 ▼ | 1.74 → 1.64 ▼ | 16.9 |
| larynx_small | Loft | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, curved line | 2 / 2 (2.1%) | 2.52 | 2.39 | 16.7 | 3.39 → 3.21 ▼ | 3.08 → 2.91 ▲ | 8.85 | 0 | 0.32 → 0.25 ▼ | 10.2 → 2.27 ▼ | 338 → 102 ▼ | 0.3 | 6.83 | 2.8 → 4.4 ▲ | 0.14 → 0.12 ▼ | 0.21 → 0.14 ▼ | 413 → 385 ▼ | 701 → 739 ▲ | 0 | 16.7 → 19.3 ▼ | 28.7 → 27.2 ▼ | 0.83 | 0 | -1.81 | 11.7 |
| larynx_small | Field | thin for its size, narrow land, noisy line, rough, thin flap, knife edge, curved line | 2 / 2 (2.1%) | 2.31 | 2.2 | 16.7 | 3.52 | 2.89 | 7.82 | 0 | 0.32 → 0.25 ▼ | 10.2 → 2.27 ▼ | 338 → 102 ▼ | 0.3 → 0.27 ▼ | 2.89 → 1.65 ▼ | 5.6 → 6.4 ▲ | 0.17 → 0.16 ▼ | 0.28 → 0.19 ▼ | 395 | 1154 → 1247 ▲ | 0 | 20.2 | 22.7 | 0.74 | 1.7 → 1.6 ▼ | -1.64 | 13.6 |
| nose | Loft | thin for its size, narrow land, would tip, noisy line, knife edge → thin for its size, narrow land, would tip, noisy line, thin flap, knife edge | 2 / 2 (3.6%) | 3.45 | 1.94 | 2.1 → 1.8 ▲ | 5.6 | 1.91 → 1.74 ▲ | 2.53 → 2.4 ▲ | 23.7 → 29.8 ▲ | 0.25 → 0.21 ▼ | 7.08 → 0.59 ▼ | 171 → 43.6 ▼ | 0.23 | 0.25 → 0.78 ▲ | 0 | 0.07 → 0.05 ▼ | 0.05 → 0.04 ▼ | 20.5 → 39.5 ▲ | 72.3 → 94 ▲ | 0 | 42.5 | 3.5 → 4.5 ▲ | 0.5 | 0.1 | -0.92 | 12.8 → 11.2 ▼ |
| nose | Field | thin for its size, narrow land, would tip, noisy line, rough, thin flap → thin for its size, narrow land, would tip, noisy line, thin flap | 2 / 2 (3.6%) | 3.41 | 1.92 | 2.6 → 2.8 ▼ | 5.39 | 2.02 → 1.77 ▲ | 2.45 | 8.3 → 17.9 ▲ | 0.25 → 0.21 ▼ | 7.08 → 0.59 ▼ | 171 → 43.6 ▼ | 0.23 | 0.64 → 0.73 ▲ | 0 | 0.11 → 0.07 ▼ | 0.15 → 0.07 ▼ | 44.7 → 34.8 ▼ | 112 → 94.4 ▼ | 0 | 44.5 | 1.6 → 1.2 ▼ | 0.52 | 0 | -1.11 | 13.5 → 12.7 ▼ |
| scalp | Loft | thin for its size, narrow land, sharp lip, thin flap, curved line | 2 / 2 (1.3%) | 1.26 | 1.96 | 14.4 | 2.76 | 2.86 | 6.34 | 0 | 0.12 → 0.11 ▼ | 0.8 → 0.6 ▼ | 41.1 → 7.6 ▼ | 0.16 → 0.14 ▼ | 2.34 | 28 → 10.2 ▼ | 0.03 → 0.05 ▲ | 0.11 → 0.09 ▼ | 1460 | 2099 → 2215 ▲ | 0 | 48.7 | 0 | 0.52 | 0.1 | -4.02 | 5.5 |
| scalp | Field | thin for its size, narrow land, rough, thin flap, hole, knife edge, curved line | 2 / 2 (1.3%) | 1.28 | 1.97 | 13.9 | 2.71 | 2.71 | 6.48 | 0 | 0.12 → 0.11 ▼ | 0.8 → 0.6 ▼ | 41.1 → 7.6 ▼ | 0.13 | 1.36 → 1.03 ▼ | 1.3 → 1.7 ▲ | 0.12 | 0.15 → 0.13 ▼ | 760 | 1538 | 1 | 8.8 | 17.2 | 0.58 | 1.3 → 1.1 ▼ | -4.39 | 8.5 |
| test_bolus_standard | Loft | thin for its size, narrow land, would tip, thin flap, knife edge | 2 / 2 (1.4%) | 1.61 | 2.23 | 3.7 | 8.06 | 3.13 → 2.94 ▲ | 8.97 | 1.2 → 1.9 ▲ | 0.18 → 0.13 ▼ | 4.1 → 0.49 ▼ | 212 → 53.7 ▼ | 0.16 → 0.15 ▼ | 0.23 → 0.67 ▲ | 0 | 0.03 → 0.02 ▼ | 0.03 → 0.04 ▲ | 92.6 → 83.5 ▼ | 271 | 0 | 36 → 40.1 ▼ | 6.1 → 4.5 ▼ | 0.81 | 0.1 | -0.81 | 5.4 → 4.2 ▼ |
| test_bolus_standard | Field | thin for its size, narrow land, would tip, thin flap, knife edge | 2 / 2 (1.4%) | 1.61 | 2.24 | 2.9 | 8.76 | 3.17 → 3 ▲ | 8.96 | 1 → 1.2 ▲ | 0.18 → 0.13 ▼ | 4.1 → 0.49 ▼ | 212 → 53.7 ▼ | 0.16 → 0.14 ▼ | 0.43 → 0.57 ▲ | 0.7 → 0 ▼ | 0.04 → 0.04 ▼ | 0.1 → 0.09 ▼ | 74.7 → 68.2 ▼ | 268 → 241 ▼ | 0 | 43.9 | 10.6 | 0.83 | 0.2 | -1.16 | 4.2 → 3.9 ▼ |

Quality: 122 cell(s) better, 52 worse.
