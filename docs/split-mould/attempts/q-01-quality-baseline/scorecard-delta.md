# Parting split scorecard: before → after

A cell shows one number where nothing moved. ▼ is better, ▲ is worse.

## Gates and flange

| body | sweep | verdict | Apply returns | slope median ° | slope p90 ° | slope max ° | % past 45° | ripple p99 ° | bend p99 ° | turned over mm² | doubled over mm² | overlap when pulled mm³ | cutter crossings |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | PASS | split 55.5 / 44.4 | 25.1 | 37.4 | 89.9 | 5.2 | 25.6 | 10.5 | 0 | 0 | 0 | 0 |
| chin | Sweep | WARN | split 52.3 / 47.6, 2 warning(s) | 61.1 | 76.9 | 89.7 | 92.8 | 50.1 | 19.3 | 8.2 | 2 | 2.3 | 0 |
| chin | Bisector | REFUSE | refused: Split.CutterNotSolid | 70.5 | 87.7 | 90 | 97.4 | 35.8 | 37.8 | 309.6 | 45.3 | 72 | 0 |
| chin | Bisector, solid | WARN | split 51.7 / 48.3, 2 warning(s) | 70.5 | 87.7 | 90 | 97.4 | 35.8 | 37.8 | 309.6 | 45.3 | 87.1 | 0 |
| chin | Field | PASS | split 55.1 / 44.8 | 23.3 | 42.8 | 73.2 | 8.4 | 28.8 | 35.8 | 0 | 0 | 0 | 0 |
| ear | Loft | PASS | split 56.1 / 43.7 | 5.2 | 9.8 | 49.6 | 0.2 | 21.5 | 3.1 | 0 | 0 | 0 | 0 |
| ear | Sweep | PASS | split 54.8 / 45 | 11.7 | 18.8 | 41.8 | 0 | 43.7 | 40.5 | 0 | 0 | 0 | 0 |
| ear | Bisector | REFUSE | refused: Split.CutterNotSolid | 16.9 | 30 | 81.9 | 2.2 | 39 | 16.3 | 0 | 0 | 0 | 0 |
| ear | Bisector, solid | PASS | split 55.6 / 44.4 | 16.9 | 30 | 81.9 | 2.2 | 39 | 16.3 | 0 | 0 | 0 | 0 |
| ear | Field | PASS | split 56.1 / 43.7 | 4.6 | 9.7 | 48.8 | 0.1 | 24 | 22.3 | 0 | 0 | 0 | 0 |
| eye | Loft | PASS | split 53.3 / 46.4 | 13.2 | 29.8 | 72.8 | 3.2 | 50.3 | 6 | 0 | 0 | 0 | 0 |
| eye | Sweep | PASS | split 53.4 / 46.3 | 23.5 | 71.6 | 86.2 | 22.1 | 65.6 | 60.8 | 0 | 0 | 0 | 0 |
| eye | Bisector | REFUSE | refused: Split.CutterNotSolid | 27.6 | 81.9 | 90 | 31 | 23.5 | 15.9 | 108.2 | 14.5 | 55.1 | 0 |
| eye | Bisector, solid | WARN | split 54.6 / 45.4, 2 warning(s) | 27.6 | 81.9 | 90 | 31 | 23.5 | 15.9 | 108.2 | 14.5 | 65 | 0 |
| eye | Field | PASS | split 51.8 / 47.9 | 13.6 | 25.1 | 68.3 | 2.1 | 22.1 | 35.2 | 0 | 0 | 0 | 0 |
| larynx_large | Loft | REFUSE | refused: Split.CutterCrossesItself | 28.5 | 77.8 | 90 | 35 | 62.1 | 63.1 | 7553.3 | 9005.5 | - | 3730 |
| larynx_large | Sweep | REFUSE | refused: Split.SealBreached | 56 | 86.3 | 90 | 72 | 81.2 | 92.8 | 2007.7 | 316 | - | 1206 |
| larynx_large | Bisector | REFUSE | refused: Split.CutterCrossesItself | 55.4 | 87.1 | 90 | 68.6 | 40.4 | 41.9 | 2189.5 | 303.3 | 2172.9 | 30 |
| larynx_large | Bisector, solid | WARN | split 57.5 / 42.5, 2 warning(s) | 55.4 | 87.1 | 90 | 68.6 | 40.4 | 41.9 | 2189.5 | 303.3 | 2340.4 | 0 |
| larynx_large | Field | PASS | split 60 / 39.9 | 32.1 | 67.7 | 87.6 | 33.1 | 34.7 | 41.5 | 0 | 0 | 0 | 0 |
| larynx_small | Loft | PASS | split 52.8 / 47 | 29.2 | 49.4 | 89.8 | 13.7 | 25.7 | 52.6 | 0 | 0 | 0 | 0 |
| larynx_small | Sweep | REFUSE | refused: Split.SealBreached | 40.4 | 77.5 | 89.8 | 46 | 54.5 | 69.7 | 314.8 | 22.3 | 220.3 | 8 |
| larynx_small | Bisector | REFUSE | refused: Split.CutterNotSolid | 49.4 | 82.8 | 90 | 54 | 49.6 | 44 | 1122.3 | 260.8 | 1000.5 | 225 |
| larynx_small | Bisector, solid | WARN | split 56.5 / 43.5, 2 warning(s) | 49.4 | 82.8 | 90 | 54 | 49.6 | 44 | 1122.3 | 260.8 | 1071.6 | 0 |
| larynx_small | Field | PASS | split 52.6 / 47.2 | 28.1 | 49.1 | 77.5 | 14.8 | 30.7 | 47.6 | 0 | 0 | 0 | 0 |
| nose | Loft | PASS | split 56.7 / 43.2 | 16.5 | 30.6 | 44.2 | 0 | 20.4 | 3.5 | 0 | 0 | 0 | 0 |
| nose | Sweep | PASS | split 58.1 / 41.7 | 23.4 | 32.1 | 37 | 0 | 13.4 | 1.6 | 0 | 0 | 0 | 0 |
| nose | Bisector | REFUSE | refused: Split.CutterNotSolid | 20.3 | 39.5 | 73.6 | 5.8 | 30.6 | 17.4 | 0 | 0 | 0 | 11 |
| nose | Bisector, solid | PASS | split 57.5 / 42.5 | 20.3 | 39.5 | 73.6 | 5.8 | 30.6 | 17.4 | 0 | 0 | 0 | 0 |
| nose | Field | PASS | split 56.7 / 43.1 | 14 | 30.2 | 51.6 | 0.4 | 26.2 | 29.4 | 0 | 0 | 0 | 0 |
| scalp | Loft | PASS | split 62.3 / 37.6 | 31.5 | 42 | 50.2 | 1.4 | 7.2 | 3.3 | 0 | 0 | 0 | 0 |
| scalp | Sweep | PASS | split 50.5 / 49.4 | 67.4 | 77 | 82.6 | 89 | 7.1 | 5.3 | 0 | 0 | 0 | 0 |
| scalp | Bisector | REFUSE | refused: Split.CutterNotSolid | 71.6 | 85.9 | 90 | 92.8 | 20.9 | 22.1 | 313.7 | 39.8 | 27.2 | 19 |
| scalp | Bisector, solid | WARN | split 50.7 / 49.3, 2 warning(s) | 71.6 | 85.9 | 90 | 92.8 | 20.9 | 22.1 | 313.7 | 39.8 | 46 | 0 |
| scalp | Field | PASS | split 61.5 / 38.4 | 28.4 | 44.1 | 70.8 | 9.2 | 21 | 37.4 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Loft | PASS | split 52.7 / 47.1 | 7.5 | 15.3 | 36.1 | 0 | 11.5 | 1.3 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Sweep | REFUSE | refused: Split.CutterCrossesItself | 18.2 | 29.2 | 70.1 | 0.7 | 21.2 | 7.6 | 0 | 0 | 0 | 77 |
| test_bolus_standard | Bisector | PASS | split 52.9 / 47 | 14.9 | 28.5 | 75 | 4.1 | 32.3 | 12.2 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Bisector, solid | PASS | split 53 / 47 | 14.9 | 28.5 | 75 | 4.1 | 32.3 | 12.2 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Field | PASS | split 53 / 46.9 | 6.4 | 12.5 | 42.1 | 0 | 10.7 | 10.2 | 0 | 0 | 0 | 0 |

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

0 cell(s) better, 0 worse.

## Quality

Two halves are given as their worse one, except the thin area, which is the two added. A change under a
twentieth of the figure, or under 0.005, is left as noise. More is better for the land, the thinnest section,
the tipping angle, the sharpest angle of a knife edge and the thin end; less is better for
everything else.

| body | sweep | quality | mould wall / base mm (wall as % of the mould's longest side) | thinnest section, % of the half's longest side | thinnest section mm | tips at ° | height ÷ narrowest footprint | land p10 mm | land median mm | % of line with land under 2 mm | line wobble RMS mm | sharp turns per 100 mm | zigzag ° per 100 mm | as cut: wobble RMS mm | off the traced max mm | lip under 30° % of edge | face p99 mm | roughest patch mm | under 1 mm by the cut mm² | under 2 mm by the cut mm² | holes | knife edge: sharpest ° | under 60° mm, both halves | under 45° mm, both halves | thin end, of the wall | overshoot mm | off flat face − line mm | face bend ° over 10 mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (2.1%) | 1.08 | 1.02 | 26.9 | 2.07 | 2.85 | 4.91 | 1.4 | 0.25 | 5.13 | 151 | 0.28 | 2.93 | 18 | 0.1 | 0.17 | 1591 | 2842 | 0 | 12.6 | 228 | 149 | 0 | 0.1 | -1.6 | 11.1 |
| chin | Field | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, hole, knife edge, thin end, curved line | 2 / 2 (2.1%) | 0.85 | 0.8 | 26.9 | 2.07 | 3.39 | 5.67 | 0 | 0.25 | 5.13 | 151 | 0.26 | 2.07 | 25.6 | 0.15 | 0.17 | 2084 | 3685 | 2 | 1.4 | 279 | 214 | 0 | 1.7 | -0.58 | 13.7 |
| ear | Loft | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end | 2 / 2 (2.4%) | 2.4 | 2 | 7.4 | 6.76 | 2.15 | 4.38 | 6.9 | 0.25 | 6.54 | 310 | 0.27 | 0.49 | 0 | 0.09 | 0.11 | 88.9 | 243 | 0 | 29.2 | 48.1 | 34.5 | 0 | 0.1 | 0.17 | 3 |
| ear | Field | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end | 2 / 2 (2.4%) | 2.39 | 2 | 7.4 | 6.94 | 2.16 | 4.37 | 6.5 | 0.25 | 6.54 | 310 | 0.27 | 0.5 | 0 | 0.1 | 0.16 | 93 | 275 | 0 | 30.5 | 45.1 | 41.6 | 0 | 0.5 | 0.07 | 3.6 |
| eye | Loft | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end | 2 / 2 (3.2%) | 2.66 | 1.66 | 9 | 4.83 | 2.37 | 5.29 | 5.1 | 0.3 | 7.42 | 196 | 0.35 | 2.28 | 6 | 0.11 | 0.1 | 216 | 431 | 0 | 38.5 | 59.7 | 20.8 | 0 | 0.1 | -0.08 | 13.8 |
| eye | Field | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end | 2 / 2 (3.2%) | 2.03 | 1.27 | 5.8 | 6.47 | 2.39 | 5.52 | 4.6 | 0.3 | 7.42 | 196 | 0.32 | 1.33 | 3.4 | 0.13 | 0.16 | 243 | 506 | 0 | 21.3 | 37.1 | 21 | 0 | 0 | -0.57 | 14.3 |
| larynx_large | Loft | - | 2 / 2 (0.9%) | - | - | - | - | - | - | - | 0.3 | 7.72 | 289 | - | - | - | - | - | - | - | - | - | - | - | - | - | - | - |
| larynx_large | Field | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line, curved face | 2 / 2 (0.9%) | 1 | 2.34 | 32.6 | 1.66 | 3.15 | 9.18 | 0.3 | 0.3 | 7.72 | 289 | 0.34 | 6.44 | 4.5 | 0.17 | 0.32 | 1815 | 4192 | 0 | 18.7 | 272 | 177 | 0 | 0.9 | 1.74 | 17.2 |
| larynx_small | Loft | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (2.1%) | 2.51 | 2.39 | 16.7 | 3.39 | 3.08 | 9.03 | 0 | 0.32 | 10.2 | 338 | 0.3 | 6.92 | 2.8 | 0.14 | 0.21 | 413 | 701 | 0 | 16.7 | 81.3 | 28.7 | 0 | 0 | -1.84 | 11.7 |
| larynx_small | Field | thin for its size, narrow land, noisy line, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (2.1%) | 2.36 | 2.24 | 16.6 | 3.54 | 2.97 | 7.78 | 0 | 0.32 | 10.2 | 338 | 0.3 | 2.89 | 5.6 | 0.17 | 0.28 | 392 | 1154 | 0 | 20 | 67.8 | 21.7 | 0 | 1.7 | -1.64 | 13.5 |
| nose | Loft | thin for its size, narrow land, would tip, noisy line, knife edge, thin end | 2 / 2 (3.6%) | 3.44 | 1.93 | 2.1 | 5.53 | 1.91 | 2.53 | 23.7 | 0.25 | 7.08 | 171 | 0.24 | 0.25 | 0 | 0.07 | 0.05 | 20.5 | 72.3 | 0 | 42.1 | 14 | 3.5 | 0.16 | 0.1 | -0.94 | 12.8 |
| nose | Field | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end | 2 / 2 (3.6%) | 3.41 | 1.91 | 2.6 | 5.43 | 2.02 | 2.57 | 8.3 | 0.25 | 7.08 | 171 | 0.24 | 0.64 | 0 | 0.11 | 0.15 | 44.7 | 112 | 0 | 44.3 | 22.1 | 1.6 | 0.53 | 0 | -1.11 | 13.5 |
| scalp | Loft | thin for its size, narrow land, sharp lip, thin flap, knife edge, thin end, curved line | 2 / 2 (1.3%) | 1.27 | 1.96 | 14.4 | 2.77 | 2.87 | 6.4 | 0 | 0.12 | 0.8 | 41.1 | 0.16 | 2.37 | 28 | 0.03 | 0.11 | 1409 | 2099 | 0 | 47.9 | 137 | 0 | 0 | 0.1 | -4.21 | 5.3 |
| scalp | Field | thin for its size, narrow land, rough, thin flap, hole, knife edge, thin end, curved line | 2 / 2 (1.3%) | 1.28 | 1.97 | 13.9 | 2.71 | 2.77 | 6.48 | 0 | 0.12 | 0.8 | 41.1 | 0.13 | 1.36 | 1.3 | 0.12 | 0.15 | 750 | 1495 | 1 | 9 | 121 | 17 | 0 | 1.3 | -4.34 | 8.5 |
| test_bolus_standard | Loft | thin for its size, narrow land, would tip, thin flap, knife edge, thin end | 2 / 2 (1.4%) | 1.6 | 2.23 | 3.8 | 7.99 | 3.13 | 9.06 | 1.2 | 0.18 | 4.1 | 212 | 0.16 | 0.23 | 0 | 0.03 | 0.03 | 92.6 | 276 | 0 | 36 | 48.3 | 6.1 | 0 | 0.1 | -0.8 | 5.4 |
| test_bolus_standard | Field | thin for its size, narrow land, would tip, thin flap, knife edge, thin end | 2 / 2 (1.4%) | 1.61 | 2.23 | 2.9 | 8.78 | 3.17 | 9.07 | 1 | 0.18 | 4.1 | 212 | 0.16 | 0.43 | 0.7 | 0.04 | 0.1 | 74.7 | 268 | 0 | 44 | 33.8 | 10.7 | 0 | 0.2 | -1.17 | 4.2 |

Quality: 0 cell(s) better, 0 worse.
