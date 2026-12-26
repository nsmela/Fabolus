# Parting split scorecard: before → after

A cell shows one number where nothing moved. ▼ is better, ▲ is worse.

## Gates and flange

| body | sweep | verdict | Apply returns | slope median ° | slope p90 ° | slope max ° | % past 45° | ripple p99 ° | bend p99 ° | turned over mm² | doubled over mm² | overlap when pulled mm³ | cutter crossings |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | PASS | split 55.5 / 44.4 → split 55.6 / 44.3 | 28.1 → 21.3 ▼ | 38.8 → 38.9 ▲ | 90 → 89.2 ▼ | 4.9 → 7 ▲ | 24.5 → 24 ▼ | 7.8 → 10.7 ▲ | 0 | 0 | 0 | 0 |
| chin | Sweep | REFUSE → WARN | refused: Split.SealBreached → split 52.4 / 47.6, 2 warning(s) | 62.7 → 59.5 ▼ | 78.3 → 73.6 ▼ | 88.5 → 89.7 ▲ | 93.7 → 94.3 ▲ | 50.4 → 51.2 ▲ | 25.7 → 27.1 ▲ | 16.6 → 49.2 ▲ | 2.5 → 3.3 ▲ | 3.6 → 11.6 ▲ | 0 |
| chin | Bisector | REFUSE | refused: Split.CutterNotSolid | 71 | 87.6 | 90 | 96.4 | 25.4 → 25.5 ▲ | 32.2 | 315 → 320.3 ▲ | 38 → 39 ▲ | 97.4 → 101.6 ▲ | 12 |
| chin | Bisector, solid | WARN | split 51.7 / 48.3, 2 warning(s) | 71 | 87.6 | 90 | 96.4 | 25.4 → 25.5 ▲ | 32.2 | 315 → 320.3 ▲ | 38 → 39 ▲ | 112.1 → 116.5 ▲ | 0 |
| chin | Field | PASS | split 55.2 / 44.7 | 23.5 → 23.4 ▼ | 43.3 → 43.1 ▼ | 72.3 → 74.8 ▲ | 8.4 | 28.3 → 29 ▲ | 35.6 → 36.9 ▲ | 0 | 0 | 0 | 0 |
| ear | Loft | PASS | split 56.1 / 43.7 | 4.8 | 9.5 | 34.3 | 0 | 12 | 2.2 | 0 | 0 | 0 | 0 |
| ear | Sweep | PASS | split 54.9 / 44.9 | 11.5 | 19.6 | 38.4 | 0 | 30.9 | 16.5 | 0 | 0 | 0 | 0 |
| ear | Bisector | REFUSE | refused: Split.CutterNotSolid | 16.8 | 29.7 | 69.1 | 2.5 | 37 | 16.4 | 0 | 0 | 0 | 0 |
| ear | Bisector, solid | PASS | split 55.6 / 44.4 | 16.8 | 29.7 | 69.1 | 2.5 | 37 | 16.4 | 0 | 0 | 0 | 0 |
| ear | Field | PASS | split 56.1 / 43.7 | 4.6 | 10.3 | 47.7 | 0.1 | 23.1 | 23.3 | 0 | 0 | 0 | 0 |
| eye | Loft | PASS | split 53.5 / 46.2 → split 53.4 / 46.3 | 14.3 → 13.8 ▼ | 31.7 → 28.5 ▼ | 51.5 → 54.5 ▲ | 2.1 → 2 ▼ | 22.9 → 23.1 ▲ | 6.6 | 0 | 0 | 0 | 0 |
| eye | Sweep | PASS | split 53.5 / 46.2 | 27.6 → 25.8 ▼ | 67.8 → 70.8 ▲ | 78.7 → 81.8 ▲ | 23 | 54 | 10.6 | 0 | 0 | 0 | 0 |
| eye | Bisector | REFUSE | refused: Split.CutterNotSolid | 28.7 | 82 | 89.9 | 32.4 | 19.6 | 13.6 | 98.4 | 12.3 | 44.8 | 0 |
| eye | Bisector, solid | WARN | split 54.6 / 45.4, 2 warning(s) | 28.7 | 82 | 89.9 | 32.4 | 19.6 | 13.6 | 98.4 | 12.3 | 53.3 | 0 |
| eye | Field | PASS | split 51.9 / 47.8 | 13.4 | 25.7 | 57.1 | 1.4 | 20.6 | 27 | 0 | 0 | 0 | 0 |
| larynx_large | Loft | REFUSE | refused: Split.SealBreached → refused: Split.CutterCrossesItself | 40.6 → 36.2 ▼ | 82.3 → 76.5 ▼ | 90 | 46.7 → 41.1 ▼ | 58.5 → 53.8 ▼ | 55.5 → 67.2 ▲ | 8063.6 → 2337.7 ▼ | 8215 → 968.3 ▼ | 1652 → 2675.1 ▲ | 3871 → 681 ▼ |
| larynx_large | Sweep | REFUSE | refused: Split.SealBreached | 60 → 64.4 ▲ | 82.9 → 82.7 ▼ | 89.9 | 75.3 → 74.8 ▼ | 97.7 → 96.8 ▼ | 125.8 → 121.5 ▼ | 1777 → 1864 ▲ | 368 → 433.5 ▲ | - | 1039 → 1048 ▲ |
| larynx_large | Bisector | REFUSE | refused: Split.CutterNotSolid | 55.5 | 87.2 | 90 | 68 | 39.3 | 39.6 | 1922.4 → 1922.6 ▲ | 287 → 286.5 ▼ | 1595.6 → 1595.5 ▼ | 49 |
| larynx_large | Bisector, solid | WARN | split 57.2 / 42.8, 2 warning(s) | 55.5 | 87.2 | 90 | 68 | 39.3 | 39.6 | 1922.4 → 1922.6 ▲ | 287 → 286.5 ▼ | 1744.8 → 1744.7 ▼ | 0 |
| larynx_large | Field | PASS | split 59.9 / 40 | 32 | 67.8 | 88.2 | 32.9 | 35.8 → 35.6 ▼ | 41.1 | 0 | 0 | 0 | 0 |
| larynx_small | Loft | PASS | split 52.8 / 46.9 → split 53.6 / 46.2 | 26.3 → 29.4 ▲ | 46.8 → 50.4 ▲ | 86.2 → 87.1 ▲ | 11.2 → 18 ▲ | 15.2 → 16.6 ▲ | 73.9 → 64.2 ▼ | 0 | 0 | 0 | 0 |
| larynx_small | Sweep | REFUSE | refused: Split.SealBreached | 40.8 → 42.2 ▲ | 72.2 → 77.2 ▲ | 90 → 89.8 ▼ | 45.5 → 47.9 ▲ | 33.3 | 75.1 → 74.1 ▼ | 455.3 → 366.5 ▼ | 69 → 53 ▼ | 490.2 → 326.8 ▼ | 55 |
| larynx_small | Bisector | REFUSE | refused: Split.CutterCrossesItself | 49.9 | 84.2 | 90 | 54.9 | 45.2 | 38.1 | 1011.7 | 166.3 | 818.9 | 177 |
| larynx_small | Bisector, solid | WARN | split 57.3 / 42.7, 2 warning(s) | 49.9 | 84.2 | 90 | 54.9 | 45.2 | 38.1 | 1011.7 | 166.3 | 880.9 | 0 |
| larynx_small | Field | PASS | split 52.9 / 46.9 | 27.8 | 49.2 | 77.7 | 15 | 29.3 | 46.3 | 0 | 0 | 0 | 0 |
| nose | Loft | PASS | split 56.7 / 43.2 | 13.1 | 30.2 | 43.7 | 0 | 14.9 | 3.4 | 0 | 0 | 0 | 0 |
| nose | Sweep | PASS | split 58.2 / 41.7 | 24.8 | 29.5 | 34.5 | 0 | 8.6 | 1.5 | 0 | 0 | 0 | 0 |
| nose | Bisector | REFUSE | refused: Split.CutterNotSolid | 18.8 | 37.4 | 64 | 3.9 | 36.1 | 16.2 | 0 | 0 | 0 | 0 |
| nose | Bisector, solid | PASS | split 57.5 / 42.5 | 18.8 | 37.4 | 64 | 3.9 | 36.1 | 16.2 | 0 | 0 | 0 | 0 |
| nose | Field | PASS | split 56.7 / 43.2 | 13.3 | 27.8 | 42.1 | 0 | 17.1 | 23.1 | 0 | 0 | 0 | 0 |
| scalp | Loft | PASS | split 62.3 / 37.6 → split 62.6 / 37.4 | 31.6 → 28.3 ▼ | 42.3 → 44.5 ▲ | 49.4 → 59 ▲ | 1.4 → 9.6 ▲ | 6.4 → 7.1 ▲ | 3.2 → 2.7 ▼ | 0 | 0 | 0 | 0 |
| scalp | Sweep | PASS | split 50.5 / 49.4 | 67.9 → 68.6 ▲ | 76.3 → 76.5 ▲ | 83.4 → 83.2 ▼ | 88.3 → 85.7 ▼ | 7 | 5.5 | 0 | 0 | 0 | 0 |
| scalp | Bisector | REFUSE | refused: Split.CutterNotSolid | 71.9 | 85.9 | 90 | 93.1 | 20.1 | 21.7 | 337.1 | 38 | 37.1 | 24 |
| scalp | Bisector, solid | WARN | split 50.7 / 49.3, 2 warning(s) | 71.9 | 85.9 | 90 | 93.1 | 20.1 | 21.7 | 337.1 | 38 | 53.2 | 0 |
| scalp | Field | PASS | split 61.5 / 38.4 | 28.5 | 44.1 | 70.3 | 9.3 | 20.9 | 37.9 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Loft | PASS | split 52.7 / 47.1 | 7.6 | 14.8 | 24.2 | 0 | 6.7 | 0.8 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Sweep | REFUSE | refused: Split.CutterCrossesItself | 18.5 | 26.7 | 68.3 | 0.3 | 14.6 | 5.1 | 0 | 0 | 0 | 71 |
| test_bolus_standard | Bisector | REFUSE | refused: Split.CutterCrossesItself | 14.7 | 27.3 | 76.6 | 3.3 | 31.3 | 11.3 | 0 | 0 | 0 | 33 |
| test_bolus_standard | Bisector, solid | PASS | split 53 / 47 | 14.7 | 27.3 | 76.6 | 3.3 | 31.3 | 11.3 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Field | PASS | split 53 / 46.9 | 6.3 | 12.4 | 31.4 | 0 | 8.9 | 9.3 | 0 | 0 | 0 | 0 |

## Parting line

| body | loop | points | steer max ° | steer RMS ° | turn RMS ° | height range mm | off-centre max | back-steps | footprint crossings | turned 30° max mm | turned 60° max mm | steepest climb ° | length past 45° mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | 0 | 151 | 16.7 → 24.2 ▲ | 5 → 5.3 ▲ | 13.3 → 13.4 ▲ | 39.3 → 29.8 ▼ | 0.3 | 0 | 0 | 1 | 0 | 66.3 → 78.4 ▲ | 10.7 → 16.7 ▲ |
| ear | 0 | 137 | 18.3 | 2.9 | 16.3 | 6.7 | 0.1 | 0 | 0 | 0.4 | 0.8 | 18.3 | 0 |
| eye | 0 | 89 | 46.1 | 8.3 | 15.8 | 13.7 → 12.1 ▼ | 0.2 | 0 | 0 | 5.1 | 5.1 | 44.9 → 49.6 ▲ | 0 → 3.4 ▲ |
| larynx_large | 0 | 473 | 23.2 | 3.8 | 13.8 | 91.5 → 84.9 ▼ | 0.3 | 327 → 149 ▼ | 1 → 4 ▲ | 0.8 | 0.8 | 86.2 → 84.4 ▼ | 200 → 186.2 ▼ |
| larynx_large | 1 | 92 | 19.1 | 4.9 | 10.9 | 14.1 → 19 ▲ | 0.4 | 0 | 0 |  |  | 54.5 → 74 ▲ | 7.4 → 22.1 ▲ |
| larynx_small | 0 | 222 | 37.8 | 5.1 | 13.1 | 44.8 → 42.9 ▼ | 0.4 | 0 | 0 | 4.6 | 0.1 | 68.6 → 72.5 ▲ | 70.7 → 86.7 ▲ |
| larynx_small | 1 | 148 | 11.3 | 3.5 | 11.1 | 15.2 → 18.9 ▲ | 0.2 | 0 | 0 |  |  | 53 → 56.5 ▲ | 3 → 8.6 ▲ |
| nose | 0 | 80 | 15.3 | 4.8 | 13.5 | 14.2 | 0.1 | 0 | 0 | 0.5 | 0.5 | 40.5 | 0 |
| scalp | 0 | 223 | 6.4 | 2.1 | 6.6 | 68 → 54.6 ▼ | 0.1 | 0 | 0 | 0 | 0 | 49.5 → 58.7 ▲ | 18.4 → 76.8 ▲ |
| test_bolus_standard | 0 | 251 | 7.4 | 2.1 | 9.1 | 12.9 | 0.1 | 0 | 0 | 0 | 0 | 23.8 | 0 |

45 cell(s) better, 65 worse.

## Quality

Two halves are given as their worse one, except the thin area, which is the two added. A change under a
twentieth of the figure, or under 0.005, is left as noise. More is better for the land, the thinnest section,
the tipping angle, the sharpest angle of a knife edge and the thin end; less is better for
everything else.

| body | sweep | quality | mould wall / base mm (wall as % of the mould's longest side) | thinnest section, % of the half's longest side | thinnest section mm | tips at ° | height ÷ narrowest footprint | land p10 mm | land median mm | % of line with land under 2 mm | line wobble RMS mm | sharp turns per 100 mm | zigzag ° per 100 mm | as cut: wobble RMS mm | off the traced max mm | lip under 30° % of edge | face p99 mm | roughest patch mm | under 1 mm by the cut mm² | under 2 mm by the cut mm² | holes | knife edge: sharpest ° | under 60° mm, both halves | under 45° mm, both halves | thin end, of the wall | overshoot mm | off flat face − line mm | face bend ° over 10 mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | thin for its size, narrow land, noisy line, off the line, sharp lip, rough, thin flap, knife edge, thin end, curved line → thin for its size, narrow land, noisy line, off the line, sharp lip, thin flap, knife edge, thin end, curved line | 2 / 2 (2.1%) | 1.1 → 0.92 ▲ | 1.04 → 0.87 ▲ | 26.8 | 2.07 | 2.75 → 3.12 ▼ | 4.72 → 5.26 ▼ | 2.1 → 0.3 ▼ | 0.24 | 3.78 → 3.44 ▼ | 122 | 0.28 | 3.15 | 15.5 → 19.9 ▲ | 0.1 → 0.08 ▼ | 0.17 → 0.09 ▼ | 1515 → 1850 ▲ | 2663 → 3304 ▲ | 0 | 12.6 | 218 → 242 ▲ | 147 → 160 ▲ | 0 | 0.1 → 0 ▼ | -1.55 | 12.2 → 10.2 ▼ |
| chin | Field | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (2.1%) | 0.81 | 0.77 | 27 | 2.07 | 3.35 | 5.58 | 0.3 → 0.7 ▲ | 0.24 | 3.78 → 3.44 ▼ | 122 | 0.25 | 1.82 | 24.2 | 0.15 | 0.16 → 0.19 ▲ | 2157 | 3828 | 0 | 5.6 → 5 ▲ | 275 | 213 | 0 | 1.4 | -0.56 | 13.9 |
| ear | Loft | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end | 2 / 2 (2.4%) | 2.4 | 2.01 | 7.4 | 6.85 | 2.17 | 4.46 | 6.5 | 0.25 | 7.32 | 278 | 0.27 | 0.35 | 0 | 0.04 | 0.05 | 96.3 | 245 | 0 | 30.1 | 49 | 31.8 | 0 | 0.1 | 0.16 | 3.3 |
| ear | Field | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end | 2 / 2 (2.4%) | 2.39 | 2 | 7.4 | 6.92 | 2.11 | 4.46 | 7.3 | 0.25 | 7.32 | 278 | 0.27 | 0.49 | 0 | 0.09 | 0.16 | 96.1 | 277 | 0 | 30.5 | 48.5 | 41.3 | 0 | 0.3 | 0.07 | 3.6 |
| eye | Loft | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end | 2 / 2 (3.2%) | 2.64 | 1.65 | 9 | 4.44 → 4.86 ▲ | 2.29 | 5.32 | 4.6 | 0.29 | 5.18 | 161 | 0.32 | 2.53 → 2.15 ▼ | 7.1 | 0.06 | 0.07 | 215 → 243 ▲ | 395 → 452 ▲ | 0 | 41.1 → 27.1 ▲ | 53.7 → 59.7 ▲ | 20.1 → 23.5 ▲ | 0 | 0.1 | -0.09 → -0.11 ▼ | 12.2 |
| eye | Field | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end | 2 / 2 (3.2%) | 2.05 | 1.28 | 6.1 | 6.32 | 2.32 | 5.58 | 4.6 | 0.29 | 5.18 | 161 | 0.3 | 1.09 | 4.7 | 0.12 | 0.13 | 242 | 514 | 0 | 21.4 | 36 | 21.3 | 0 | 0 | -0.59 | 13.5 |
| larynx_large | Loft | thin for its size, narrow land, would tip, noisy line, off the line, sharp lip, rough, thin flap, hole, knife edge, thin end, curved line → thin for its size, narrow land, noisy line, off the line, sharp lip, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (0.9%) | 0.42 → 0.97 ▼ | 0.28 → 2.26 ▼ | 34 | 1.38 → 1.66 ▲ | 5.41 → 3.19 ▲ | 13.8 → 7.93 ▲ | 0 → 0.1 ▲ | 0.28 | 6.53 | 200 | 0.44 → 0.35 ▼ | 34.2 → 14.4 ▼ | 17 → 11.8 ▼ | 0.7 → 0.19 ▼ | 3.05 → 0.49 ▼ | 9597 → 2945 ▼ | 18292 → 5343 ▼ | 1 → 0 ▼ | 0 → 4.2 ▼ | 531 → 584 ▲ | 401 → 334 ▼ | 0 | 0 | -4.52 → -0.98 ▲ | 73.2 → 31.9 ▼ |
| larynx_large | Field | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line, curved face | 2 / 2 (0.9%) | 1 | 2.32 | 32.5 | 1.66 | 3.22 | 9.76 | 0.2 | 0.28 | 6.53 | 200 | 0.33 | 6.01 | 5.2 | 0.16 | 0.27 | 1894 | 4292 | 0 | 18.8 | 272 | 177 | 0 | 0.9 | 1.73 | 17.1 |
| larynx_small | Loft | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (2.1%) | 2.44 | 2.32 | 17 | 3.17 | 3.12 | 9.2 | 0 | 0.28 | 7.56 | 223 | 0.3 | 6.29 → 6.95 ▲ | 2.6 → 2.4 ▼ | 0.13 → 0.12 ▼ | 0.18 → 0.17 ▼ | 412 → 486 ▲ | 753 → 819 ▲ | 0 | 13.9 | 78.3 → 116 ▲ | 30.8 → 47.1 ▲ | 0 | 0 → 0.1 ▲ | -1.82 | 11.5 |
| larynx_small | Field | thin for its size, narrow land, noisy line, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (2.1%) | 2.32 | 2.21 | 16.7 | 3.52 | 3.01 | 7.91 | 0 | 0.28 | 7.56 | 223 | 0.27 | 2.27 | 6.6 | 0.16 | 0.21 | 407 | 1217 | 0 | 20 | 70.7 | 22.5 | 0 | 1.6 | -1.59 | 13.4 |
| nose | Loft | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end | 2 / 2 (3.6%) | 3.45 | 1.94 | 2 | 5.56 | 1.92 | 2.55 | 22.5 | 0.24 | 6.53 | 131 | 0.23 | 0.29 | 0 | 0.04 | 0.04 | 26.6 | 83.9 | 0 | 44.2 | 16.1 | 3.9 | 0.13 | 0.1 | -0.92 | 11.1 |
| nose | Field | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end | 2 / 2 (3.6%) | 3.41 | 1.92 | 2.8 | 5.39 | 2.02 | 2.53 | 7.7 | 0.24 | 6.53 | 131 | 0.23 | 0.61 | 0 | 0.08 | 0.07 | 36.7 | 99.6 | 0 | 46.6 | 18.9 | 0.9 | 0.53 | 0 | -1.1 | 12.5 |
| scalp | Loft | thin for its size, narrow land, sharp lip, thin flap, knife edge, thin end, curved line | 2 / 2 (1.3%) | 1.26 | 1.95 | 14 | 2.75 → 2.98 ▲ | 2.79 | 6.3 | 0 | 0.12 | 0.4 | 33.6 | 0.14 → 0.13 ▼ | 2.35 → 2.06 ▼ | 27.2 → 33.9 ▲ | 0.03 | 0.09 → 0.1 ▲ | 1463 | 2135 → 1957 ▼ | 0 | 48.8 → 46.1 ▲ | 140 → 127 ▼ | 0 | 0 | 0.1 | -4.24 | 5.3 → 4.9 ▼ |
| scalp | Field | thin for its size, narrow land, rough, thin flap, hole, knife edge, thin end, curved line | 2 / 2 (1.3%) | 1.28 | 1.97 | 13.9 | 2.71 | 2.74 | 6.48 | 0 | 0.12 | 0.4 | 33.6 | 0.13 | 1.18 | 1.5 | 0.12 | 0.13 | 750 | 1516 | 1 | 8.8 | 122 | 17.2 | 0 | 1 | -4.34 | 8.5 |
| test_bolus_standard | Loft | thin for its size, narrow land, would tip, thin flap, knife edge, thin end | 2 / 2 (1.4%) | 1.61 | 2.23 | 3.7 | 8.05 | 3.17 | 9.06 | 1.2 | 0.17 | 3.15 | 175 | 0.14 | 0.2 | 0 | 0.02 | 0.03 | 80.9 | 266 | 0 | 39.8 | 47.7 | 3.5 | 0 | 0.1 | -0.8 | 4.2 |
| test_bolus_standard | Field | thin for its size, narrow land, would tip, thin flap, knife edge, thin end | 2 / 2 (1.4%) | 1.61 | 2.24 | 2.8 | 8.8 | 3.21 | 9.05 | 1 | 0.17 | 3.15 | 175 | 0.14 | 0.27 | 0 | 0.04 | 0.09 | 67.6 | 241 | 0 | 44 | 33.5 | 10.7 | 0 | 0.2 | -1.15 | 3.9 |

Quality: 32 cell(s) better, 32 worse.
