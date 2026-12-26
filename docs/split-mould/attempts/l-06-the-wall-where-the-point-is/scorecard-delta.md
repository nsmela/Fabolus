# Parting split scorecard: before → after

A cell shows one number where nothing moved. ▼ is better, ▲ is worse.

## Gates and flange

| body | sweep | verdict | Apply returns | slope median ° | slope p90 ° | slope max ° | % past 45° | ripple p99 ° | bend p99 ° | turned over mm² | doubled over mm² | overlap when pulled mm³ | cutter crossings |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | PASS | split 55.5 / 44.4 | 27.5 → 28.1 ▲ | 38.6 → 38.8 ▲ | 90 | 5.1 → 4.9 ▼ | 24.5 | 8.1 → 7.8 ▼ | 0 | 0 | 0 | 0 |
| chin | Sweep | REFUSE | refused: Split.SealBreached | 62.7 | 77.8 → 78.3 ▲ | 89.4 → 88.5 ▼ | 94.3 → 93.7 ▼ | 49.9 → 50.4 ▲ | 25.5 → 25.7 ▲ | 16.6 | 5.3 → 2.5 ▼ | 3.8 → 3.6 ▼ | 0 |
| chin | Bisector | REFUSE | refused: Split.CutterNotSolid | 71.1 | 87.6 | 90 | 96.4 | 25.6 → 25.4 ▼ | 32.4 → 32.2 ▼ | 309.6 → 315 ▲ | 36 → 38 ▲ | 95.4 → 97.4 ▲ | 12 |
| chin | Bisector, solid | WARN | split 51.7 / 48.3, 2 warning(s) | 71.1 | 87.6 | 90 | 96.4 | 25.6 → 25.4 ▼ | 32.4 → 32.2 ▼ | 309.6 → 315 ▲ | 36 → 38 ▲ | 109.9 → 112.1 ▲ | 0 |
| chin | Field | PASS | split 55.1 / 44.8 → split 55.2 / 44.7 | 23.5 | 42.8 → 43.3 ▲ | 73.7 → 72.3 ▼ | 8.1 → 8.4 ▲ | 30.7 → 28.3 ▼ | 35.4 → 35.6 ▲ | 0 | 0 | 0 | 0 |
| ear | Loft | PASS | split 56.1 / 43.7 | 4.8 | 9.5 | 34.3 | 0 | 12 | 2.2 | 0 | 0 | 0 | 0 |
| ear | Sweep | PASS | split 54.9 / 44.9 | 11.5 | 19.6 | 38.4 | 0 | 30.9 | 16.5 | 0 | 0 | 0 | 0 |
| ear | Bisector | REFUSE | refused: Split.CutterNotSolid | 16.8 | 29.7 | 69.1 | 2.5 | 37 | 16.4 | 0 | 0 | 0 | 0 |
| ear | Bisector, solid | PASS | split 55.6 / 44.4 | 16.8 | 29.7 | 69.1 | 2.5 | 37 | 16.4 | 0 | 0 | 0 | 0 |
| ear | Field | PASS | split 56.1 / 43.7 | 4.6 | 10.3 | 47.7 | 0.1 | 23.1 | 23.3 | 0 | 0 | 0 | 0 |
| eye | Loft | PASS | split 53.5 / 46.2 | 14.2 → 14.3 ▲ | 33.6 → 31.7 ▼ | 52.3 → 51.5 ▼ | 2.8 → 2.1 ▼ | 24.2 → 22.9 ▼ | 6.5 | 0 | 0 | 0 | 0 |
| eye | Sweep | PASS | split 53.4 / 46.3 → split 53.5 / 46.2 | 28.6 → 27.6 ▼ | 66.5 → 67.8 ▲ | 77.4 → 78.7 ▲ | 22.7 → 23 ▲ | 68.9 → 54 ▼ | 9.3 → 10.6 ▲ | 0 | 0 | 0 | 0 |
| eye | Bisector | REFUSE | refused: Split.CutterNotSolid | 28.7 | 82 | 89.9 | 32.3 → 32.4 ▲ | 19.4 → 19.6 ▲ | 13 → 13.6 ▲ | 97.2 → 98.4 ▲ | 12.3 | 46.1 → 44.8 ▼ | 0 |
| eye | Bisector, solid | WARN | split 54.6 / 45.4, 2 warning(s) | 28.7 | 82 | 89.9 | 32.3 → 32.4 ▲ | 19.4 → 19.6 ▲ | 13 → 13.6 ▲ | 97.2 → 98.4 ▲ | 12.3 | 54.8 → 53.3 ▼ | 0 |
| eye | Field | PASS | split 51.9 / 47.8 | 13.4 | 25.7 | 57.4 → 57.1 ▼ | 1.4 | 21.2 → 20.6 ▼ | 29.9 → 27 ▼ | 0 | 0 | 0 | 0 |
| larynx_large | Loft | REFUSE | refused: Split.CutterCrossesItself → refused: Split.SealBreached | 29.3 → 40.6 ▲ | 76.7 → 82.3 ▲ | 90 | 34.3 → 46.7 ▲ | 61.6 → 58.5 ▼ | 63.5 → 55.5 ▼ | 7438.1 → 8063.6 ▲ | 8893.3 → 8215 ▼ | 1652 | 3775 → 3871 ▲ |
| larynx_large | Sweep | REFUSE | refused: Split.SealBreached | 55.7 → 60 ▲ | 85.8 → 82.9 ▼ | 89.9 | 73.8 → 75.3 ▲ | 82.7 → 97.7 ▲ | 119.6 → 125.8 ▲ | 1919.7 → 1777 ▼ | 311.8 → 368 ▲ | - | 1208 → 1039 ▼ |
| larynx_large | Bisector | REFUSE | refused: Split.CutterNotSolid | 53.5 → 55.5 ▲ | 86.4 → 87.2 ▲ | 90 | 66.7 → 68 ▲ | 39.5 → 39.3 ▼ | 41.3 → 39.6 ▼ | 2175.5 → 1922.4 ▼ | 298.5 → 287 ▼ | 2156.4 → 1595.6 ▼ | 78 → 49 ▼ |
| larynx_large | Bisector, solid | WARN | split 57.3 / 42.7, 2 warning(s) → split 57.2 / 42.8, 2 warning(s) | 53.5 → 55.5 ▲ | 86.4 → 87.2 ▲ | 90 | 66.7 → 68 ▲ | 39.5 → 39.3 ▼ | 41.3 → 39.6 ▼ | 2175.5 → 1922.4 ▼ | 298.5 → 287 ▼ | 2322.7 → 1744.8 ▼ | 0 |
| larynx_large | Field | PASS | split 60 / 39.9 → split 59.9 / 40 | 32 | 68 → 67.8 ▼ | 87.6 → 88.2 ▲ | 33 → 32.9 ▼ | 36.9 → 35.8 ▼ | 39.4 → 41.1 ▲ | 0 | 0 | 0 | 0 |
| larynx_small | Loft | PASS | split 52.8 / 46.9 | 27.1 → 26.3 ▼ | 46.8 | 86.8 → 86.2 ▼ | 11.7 → 11.2 ▼ | 14.2 → 15.2 ▲ | 73.9 | 0 | 0 | 0 | 0 |
| larynx_small | Sweep | REFUSE | refused: Split.SealBreached | 42 → 40.8 ▼ | 73.1 → 72.2 ▼ | 89.7 → 90 ▲ | 45.5 | 34 → 33.3 ▼ | 75.1 | 440.7 → 455.3 ▲ | 48.3 → 69 ▲ | 433.1 → 490.2 ▲ | 72 → 55 ▼ |
| larynx_small | Bisector | REFUSE | refused: Split.CutterCrossesItself | 49.8 → 49.9 ▲ | 84.2 | 90 | 55.1 → 54.9 ▼ | 45.2 | 38.2 → 38.1 ▼ | 984.3 → 1011.7 ▲ | 157 → 166.3 ▲ | 780 → 818.9 ▲ | 169 → 177 ▲ |
| larynx_small | Bisector, solid | WARN | split 57.2 / 42.9, 2 warning(s) → split 57.3 / 42.7, 2 warning(s) | 49.8 → 49.9 ▲ | 84.2 | 90 | 55.1 → 54.9 ▼ | 45.2 | 38.2 → 38.1 ▼ | 984.3 → 1011.7 ▲ | 157 → 166.3 ▲ | 839.9 → 880.9 ▲ | 0 |
| larynx_small | Field | PASS | split 52.9 / 46.9 | 27.8 | 49 → 49.2 ▲ | 77.7 | 15 | 29.2 → 29.3 ▲ | 47.5 → 46.3 ▼ | 0 | 0 | 0 | 0 |
| nose | Loft | PASS | split 56.7 / 43.2 | 13.1 | 30.2 | 43.7 | 0 | 14.9 | 3.4 | 0 | 0 | 0 | 0 |
| nose | Sweep | PASS | split 58.2 / 41.7 | 24.8 | 29.5 | 34.5 | 0 | 8.6 | 1.5 | 0 | 0 | 0 | 0 |
| nose | Bisector | REFUSE | refused: Split.CutterNotSolid | 18.8 | 37.4 | 64 | 3.9 | 36.1 | 16.2 | 0 | 0 | 0 | 0 |
| nose | Bisector, solid | PASS | split 57.5 / 42.5 | 18.8 | 37.4 | 64 | 3.9 | 36.1 | 16.2 | 0 | 0 | 0 | 0 |
| nose | Field | PASS | split 56.7 / 43.2 | 13.3 | 27.8 | 42.1 | 0 | 17.1 | 23.1 | 0 | 0 | 0 | 0 |
| scalp | Loft | PASS | split 62.3 / 37.6 | 31.6 | 42.3 | 49.4 | 1.4 | 6.4 | 3.2 | 0 | 0 | 0 | 0 |
| scalp | Sweep | PASS | split 50.5 / 49.4 | 67.9 | 76.3 | 83.4 | 88.3 | 7.1 | 5.5 | 0 | 0 | 0 | 0 |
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
| chin | 0 | 151 | 20.1 → 16.7 ▼ | 5.2 → 5 ▼ | 13.5 → 13.3 ▼ | 38.8 → 39.3 ▲ | 0.3 | 0 | 0 | 1 | 0 | 66.6 → 66.3 ▼ | 12.8 → 10.7 ▼ |
| ear | 0 | 137 | 18.3 | 2.9 | 16.3 | 6.7 | 0.1 | 0 | 0 | 0.4 | 0.8 | 18.3 | 0 |
| eye | 0 | 89 | 36 → 46.1 ▲ | 7.2 → 8.3 ▲ | 15.4 → 15.8 ▲ | 15.5 → 13.7 ▼ | 0.2 | 0 | 0 | 4.8 → 5.1 ▲ | 4.8 → 5.1 ▲ | 44.9 | 0 |
| larynx_large | 0 | 473 | 23.2 | 4 → 3.8 ▼ | 13.8 | 106.8 → 91.5 ▼ | 0.3 | 331 → 327 ▼ | 1 | 0.8 | 0.8 | 88.8 → 86.2 ▼ | 181.4 → 200 ▲ |
| larynx_large | 1 | 92 | 17.9 → 19.1 ▲ | 5.6 → 4.9 ▼ | 11.2 → 10.9 ▼ | 19.3 → 14.1 ▼ | 0.4 | 0 | 0 |  |  | 70 → 54.5 ▼ | 16.7 → 7.4 ▼ |
| larynx_small | 0 | 222 | 15.2 → 37.8 ▲ | 4 → 5.1 ▲ | 12.4 → 13.1 ▲ | 46 → 44.8 ▼ | 0.4 | 0 | 0 | 4.8 → 4.6 ▼ | 0.1 | 69.2 → 68.6 ▼ | 71.7 → 70.7 ▼ |
| larynx_small | 1 | 148 | 11.6 → 11.3 ▼ | 3.5 | 11.1 | 14.5 → 15.2 ▲ | 0.2 | 0 | 0 |  |  | 53.2 → 53 ▼ | 3 |
| nose | 0 | 80 | 15.3 | 4.8 | 13.5 | 14.2 | 0.1 | 0 | 0 | 0.5 | 0.5 | 40.5 | 0 |
| scalp | 0 | 223 | 6.4 | 2.1 | 6.6 | 68 | 0.1 | 0 | 0 | 0 | 0 | 49.5 | 18.4 |
| test_bolus_standard | 0 | 251 | 7.4 | 2.1 | 9.1 | 12.9 | 0.1 | 0 | 0 | 0 | 0 | 23.8 | 0 |

76 cell(s) better, 73 worse.

## Quality

Two halves are given as their worse one, except the thin area, which is the two added. A change under a
twentieth of the figure, or under 0.005, is left as noise. More is better for the land, the thinnest section,
the tipping angle, the sharpest angle of a knife edge and the thin end; less is better for
everything else.

| body | sweep | quality | mould wall / base mm (wall as % of the mould's longest side) | thinnest section, % of the half's longest side | thinnest section mm | tips at ° | height ÷ narrowest footprint | land p10 mm | land median mm | % of line with land under 2 mm | line wobble RMS mm | sharp turns per 100 mm | zigzag ° per 100 mm | as cut: wobble RMS mm | off the traced max mm | lip under 30° % of edge | face p99 mm | roughest patch mm | under 1 mm by the cut mm² | under 2 mm by the cut mm² | holes | knife edge: sharpest ° | under 60° mm, both halves | under 45° mm, both halves | thin end, of the wall | overshoot mm | off flat face − line mm | face bend ° over 10 mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | thin for its size, narrow land, noisy line, off the line, sharp lip, rough, thin flap, knife edge, curved line → thin for its size, narrow land, noisy line, off the line, sharp lip, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (2.1%) | 1.1 | 1.04 | 27 | 2.05 | 2.75 | 4.72 | 1.7 → 2.1 ▲ | 0.24 | 3.78 | 116 | 0.29 | 3.26 | 16.9 → 15.5 ▼ | 0.1 | 0.15 → 0.17 ▲ | 1515 | 2663 | 0 | 13.2 | 218 | 147 | 0 | 0.1 | -1.53 | 12.2 |
| chin | Field | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, hole, knife edge, curved line → thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (2.1%) | 0.8 | 0.76 | 27 | 2.07 | 3.36 | 5.6 | 1 → 0.3 ▼ | 0.24 | 3.78 | 116 | 0.25 | 1.63 → 1.76 ▲ | 24.1 | 0.14 | 0.19 → 0.16 ▼ | 2114 | 3794 | 1 → 0 ▼ | 6.1 → 5.6 ▲ | 278 | 213 | 0 | 1.4 | -0.56 | 13.7 |
| ear | Loft | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge → thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end | 2 / 2 (2.4%) | 2.4 | 2.01 | 7.4 | 6.85 | 2.17 | 4.46 | 6.5 | 0.25 | 7.32 | 278 | 0.27 | 0.35 | 0 | 0.04 | 0.05 | 96.3 | 245 | 0 | 30.1 | 49 | 31.8 | 0 | 0.1 | 0.16 | 3.3 |
| ear | Field | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge → thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end | 2 / 2 (2.4%) | 2.39 | 2 | 7.4 | 6.92 | 2.11 | 4.46 | 7.3 | 0.25 | 7.32 | 278 | 0.27 | 0.49 | 0 | 0.09 | 0.16 | 96.1 | 277 | 0 | 30.5 | 48.5 | 41.3 | 0 | 0.3 | 0.07 | 3.6 |
| eye | Loft | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge → thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end | 2 / 2 (3.2%) | 2.64 | 1.65 | 9.1 | 4.44 | 2.32 | 5.29 | 4.6 | 0.29 | 5.18 | 161 | 0.32 | 2.71 → 2.53 ▼ | 9.1 → 7.2 ▼ | 0.07 | 0.06 → 0.07 ▲ | 189 → 215 ▲ | 395 | 0 | 41.1 | 60.8 → 53.7 ▼ | 15.2 → 20.1 ▲ | 0 | 0.1 | -0.07 → -0.09 ▼ | 12.5 |
| eye | Field | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge → thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end | 2 / 2 (3.2%) | 2.05 | 1.28 | 6.1 | 6.32 | 2.32 | 5.58 | 4.6 | 0.29 | 5.18 | 161 | 0.3 | 1.29 → 1.09 ▼ | 4.3 → 4.7 ▲ | 0.12 | 0.13 | 242 | 514 | 0 | 21.4 | 36 | 21.3 | 0 | 0 | -0.59 | 13.5 |
| larynx_large | Loft | thin for its size, narrow land, would tip, noisy line, off the line, sharp lip, rough, thin flap, hole, knife edge, thin end, curved line | 2 / 2 (0.9%) | 0.42 | 0.28 | 34.4 | 1.38 | 5.41 | 13.8 | 0 | 0.28 | 6.43 | 201 | 0.44 | 34.2 | 17 | 0.7 | 3.05 | 9597 | 18292 | 1 | 0 | 531 | 401 | 0 | 0 | -4.52 | 73.2 |
| larynx_large | Field | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, curved line, curved face → thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line, curved face | 2 / 2 (0.9%) | 1 | 2.33 | 32.5 | 1.66 | 3.22 | 9.76 | 0.1 → 0.2 ▲ | 0.28 | 6.43 | 201 | 0.33 | 6.01 | 4.7 → 5.2 ▲ | 0.16 | 0.29 → 0.27 ▼ | 1892 | 4289 | 0 | 18.8 | 272 | 177 | 0 | 0.9 | 1.73 | 16.9 |
| larynx_small | Loft | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, curved line → thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (2.1%) | 2.51 | 2.39 | 16.7 | 3.17 | 3.14 | 8.99 | 0 | 0.28 | 8.17 → 7.56 ▼ | 223 | 0.29 → 0.31 ▲ | 6.29 | 2.6 | 0.13 → 0.13 ▲ | 0.18 | 412 | 753 | 0 | 14.1 | 78.3 | 30.8 | 0 | 0 | -1.77 | 12.1 |
| larynx_small | Field | thin for its size, narrow land, noisy line, rough, thin flap, knife edge, curved line → thin for its size, narrow land, noisy line, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (2.1%) | 2.32 | 2.21 | 16.7 | 3.52 | 3.01 | 7.91 | 0 | 0.28 | 8.17 → 7.56 ▼ | 223 | 0.27 | 1.68 → 2.27 ▲ | 6.6 | 0.16 | 0.21 | 407 | 1217 | 0 | 20 | 70.7 | 22.5 | 0 | 1.6 | -1.59 | 13.4 |
| nose | Loft | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge → thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end | 2 / 2 (3.6%) | 3.45 | 1.94 | 2 | 5.56 | 1.92 | 2.55 | 22.5 | 0.24 | 6.53 | 131 | 0.23 | 0.29 | 0 | 0.04 | 0.04 | 26.6 | 83.9 | 0 | 44.2 | 16.1 | 3.9 | 0.13 | 0.1 | -0.92 | 11.1 |
| nose | Field | thin for its size, narrow land, would tip, noisy line, thin flap → thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end | 2 / 2 (3.6%) | 3.41 | 1.92 | 2.8 | 5.39 | 2.02 | 2.53 | 7.7 | 0.24 | 6.53 | 131 | 0.23 | 0.61 | 0 | 0.08 | 0.07 | 36.7 | 99.6 | 0 | 46.6 | 18.9 | 0.9 | 0.53 | 0 | -1.1 | 12.5 |
| scalp | Loft | thin for its size, narrow land, sharp lip, thin flap, curved line → thin for its size, narrow land, sharp lip, thin flap, knife edge, thin end, curved line | 2 / 2 (1.3%) | 1.27 | 1.96 | 14.5 | 2.75 | 2.88 | 6.32 | 0 | 0.12 | 0.4 | 33.6 | 0.14 | 2.35 | 27.2 | 0.03 | 0.09 | 1426 | 2135 | 0 | 48.8 | 140 | 0 | 0 | 0.1 | -4.23 | 5.3 |
| scalp | Field | thin for its size, narrow land, rough, thin flap, hole, knife edge, curved line → thin for its size, narrow land, rough, thin flap, hole, knife edge, thin end, curved line | 2 / 2 (1.3%) | 1.28 | 1.97 | 13.9 | 2.71 | 2.74 | 6.48 | 0 | 0.12 | 0.4 | 33.6 | 0.13 | 1.18 | 1.5 | 0.12 | 0.13 | 750 | 1516 | 1 | 8.8 | 122 | 17.2 | 0 | 1 | -4.34 | 8.5 |
| test_bolus_standard | Loft | thin for its size, narrow land, would tip, thin flap, knife edge → thin for its size, narrow land, would tip, thin flap, knife edge, thin end | 2 / 2 (1.4%) | 1.61 | 2.23 | 3.7 | 8.05 | 3.17 | 9.06 | 1.2 | 0.17 | 3.15 | 175 | 0.14 | 0.2 | 0 | 0.02 | 0.03 | 80.9 | 266 | 0 | 39.8 | 47.7 | 3.5 | 0 | 0.1 | -0.8 | 4.2 |
| test_bolus_standard | Field | thin for its size, narrow land, would tip, thin flap, knife edge → thin for its size, narrow land, would tip, thin flap, knife edge, thin end | 2 / 2 (1.4%) | 1.61 | 2.24 | 2.8 | 8.8 | 3.21 | 9.05 | 1 | 0.17 | 3.15 | 175 | 0.14 | 0.27 | 0 | 0.04 | 0.09 | 67.6 | 241 | 0 | 44 | 33.5 | 10.7 | 0 | 0.2 | -1.15 | 3.9 |

Quality: 12 cell(s) better, 13 worse.
