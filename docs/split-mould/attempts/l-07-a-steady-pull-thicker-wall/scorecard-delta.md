# Parting split scorecard: before → after

A cell shows one number where nothing moved. ▼ is better, ▲ is worse.

## Gates and flange

| body | sweep | verdict | Apply returns | slope median ° | slope p90 ° | slope max ° | % past 45° | ripple p99 ° | bend p99 ° | turned over mm² | doubled over mm² | overlap when pulled mm³ | cutter crossings |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | PASS | split 50.5 / 49.4 → split 50.1 / 49.8 | 18.8 → 14.9 ▼ | 34.2 → 32.2 ▼ | 90 → 89.2 ▼ | 4 → 4.6 ▲ | 28.5 → 28.2 ▼ | 7.9 → 11.3 ▲ | 0 | 0 | 0 | 0 |
| chin | Field | PASS | split 52.5 / 47.4 | 14.9 | 30.2 | 79.2 → 77.5 ▼ | 2 → 2.1 ▲ | 18.8 → 19 ▲ | 25 → 24.4 ▼ | 0 | 0 | 0 | 0 |
| ear | Loft | PASS | split 50.8 / 49.1 | 4 | 8.1 | 33.9 | 0 | 10.6 | 1.4 | 0 | 0 | 0 | 0 |
| ear | Field | PASS | split 50.7 / 49.1 | 3.1 | 6.7 | 46.3 | 0 | 10.9 | 8.8 | 0 | 0 | 0 | 0 |
| eye | Loft | PASS | split 50.2 / 49.6 → split 50 / 49.8 | 9.7 | 22.8 → 21.6 ▼ | 51.4 → 53.1 ▲ | 0.6 | 21 → 19.2 ▼ | 5 → 5.3 ▲ | 0 | 0 | 0 | 0 |
| eye | Field | PASS | split 51 / 48.8 | 6.2 | 15.9 | 60.1 | 0.3 | 12.6 | 15.5 | 0 | 0 | 0 | 0 |
| larynx_large | Loft | REFUSE | refused: Split.CutterCrossesItself | 38.8 → 28.2 ▼ | 82.9 → 75.7 ▼ | 90 | 45.2 → 35.3 ▼ | 67.5 → 60 ▼ | 62.3 → 68.2 ▲ | 11762.4 → 3905.3 ▼ | 12971 → 1419 ▼ | 3138.7 → 6054.5 ▲ | 4591 → 707 ▼ |
| larynx_large | Field | REFUSE | refused: Split.Specks | 18.3 | 57 | 88.2 | 17 | 26.1 → 26.3 ▲ | 26.7 | 0 | 0 | 0 | 0 |
| larynx_small | Loft | REFUSE | refused: Split.Specks | 26.1 → 25 ▼ | 47.7 → 48.3 ▲ | 89.9 → 87.1 ▼ | 12.3 → 13.5 ▲ | 20.2 → 22 ▲ | 66.3 → 58.4 ▼ | 0 → 0.2 ▲ | 0 | 0 | 0 |
| larynx_small | Field | REFUSE | refused: Split.Specks | 23.3 | 42.1 | 77.7 | 7.6 | 20.7 | 30.1 | 0 | 0 | 0 | 0 |
| nose | Loft | PASS | split 57.7 / 42.1 | 11.8 | 26.9 | 43.5 | 0 | 13 | 2.8 | 0 | 0 | 0 | 0 |
| nose | Field | PASS | split 58.2 / 41.7 | 8.2 | 19.1 | 44.6 | 0 | 9.3 | 13.7 | 0 | 0 | 0 | 0 |
| scalp | Loft | PASS | split 56 / 43.9 → split 56.3 / 43.6 | 27.2 → 24.8 ▼ | 40.2 → 43.5 ▲ | 49.4 → 59 ▲ | 0.6 → 8.5 ▲ | 6.8 → 8 ▲ | 2 → 1.9 ▼ | 0 | 0 | 0 | 0 |
| scalp | Field | PASS | split 55 / 44.9 | 21.6 | 36.5 | 70.3 | 4.2 | 13.3 | 20 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Loft | PASS | split 53.2 / 46.7 | 6.1 | 13.2 | 24.2 | 0 | 6.1 | 0.7 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Field | PASS | split 53.4 / 46.5 | 4.3 | 9.4 | 37 | 0 | 6.1 | 5.8 | 0 | 0 | 0 | 0 |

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

28 cell(s) better, 35 worse.

## Quality

Two halves are given as their worse one, except the thin area, which is the two added. A change under a
twentieth of the figure, or under 0.005, is left as noise. More is better for the land, the thinnest section,
the tipping angle, the sharpest angle of a knife edge and the thin end; less is better for
everything else.

| body | sweep | quality | mould wall / base mm (wall as % of the mould's longest side) | thinnest section, % of the half's longest side | thinnest section mm | tips at ° | height ÷ narrowest footprint | land p10 mm | land median mm | % of line with land under 2 mm | line wobble RMS mm | sharp turns per 100 mm | zigzag ° per 100 mm | as cut: wobble RMS mm | off the traced max mm | lip under 30° % of edge | face p99 mm | roughest patch mm | under 1 mm by the cut mm² | under 2 mm by the cut mm² | holes | knife edge: sharpest ° | under 60° mm, both halves | under 45° mm, both halves | thin end, of the wall | overshoot mm | off flat face − line mm | face bend ° over 10 mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | thin for its size, noisy line, off the line, sharp lip, thin flap, knife edge, thin end, curved line → thin for its size, noisy line, off the line, sharp lip, rough, thin flap, knife edge, thin end, curved line | 16.4 / 16.4 (13.2%) rebuilt | 2.19 | 2.73 | 30.7 → 28.1 ▲ | 1.67 | 19.7 | 25.5 | 0 | 0.24 | 3.78 → 3.44 ▼ | 122 | 0.35 → 0.31 ▼ | 3.72 → 3.31 ▼ | 39.9 → 52.3 ▲ | 0.08 → 0.07 ▼ | 0.15 → 0.23 ▲ | 1295 → 1211 ▼ | 2005 → 1829 ▼ | 0 | 31.7 | 236 → 136 ▼ | 112 → 21.8 ▼ | 0 | 0.1 → 0.4 ▲ | -0.42 → -0.64 ▼ | 8.5 → 7.7 ▼ |
| chin | Field | thin for its size, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line | 16.4 / 16.4 (13.2%) rebuilt | 2.98 | 3.7 | 27.4 | 1.85 | 19.3 | 25.9 | 0 | 0.24 | 3.78 → 3.44 ▼ | 122 | 0.28 | 2.09 | 28.6 | 0.09 | 0.21 → 0.27 ▲ | 1002 | 1822 | 0 | 26.3 | 116 | 23.7 | 0 | 1.4 | -2.47 | 9.6 |
| ear | Loft | noisy line | 16.2 / 16.2 (14.4%) rebuilt | 11.5 | 13 | 12.6 | 4.09 | 16.7 | 19 | 0 | 0.25 | 7.32 | 278 | 0.32 | 0.81 | 0 | 0.03 | 0.05 | 20.9 | 24.8 | 0 | 68.6 | 0 | 0 | 0.83 | 0.1 | 0.1 | 2.6 |
| ear | Field | noisy line | 16.2 / 16.2 (14.4%) rebuilt | 11.7 | 13.1 | 12.6 | 4.17 | 16.7 | 19.1 | 0 | 0.25 | 7.32 | 278 | 0.31 | 0.84 | 0 | 0.04 | 0.13 | 7.7 | 11.7 | 0 | 69.2 | 0 | 0 | 0.85 | 0.4 | -0.35 | 2.2 |
| eye | Loft | noisy line, off the line, thin flap | 15.88 / 15.88 (17.5%) rebuilt | 14.5 | 13.1 | 15.8 → 14.5 ▲ | 3.05 → 3.34 ▲ | 16.6 | 19.9 | 0 | 0.29 | 5.18 | 161 | 0.37 | 3.51 → 3.32 ▼ | 9.3 | 0.04 | 0.08 → 0.07 ▼ | 102 → 151 ▲ | 116 → 160 ▲ | 0 | 72.7 | 0 | 0 | 0.91 → 1 ▼ | 0.1 | -0.01 → -0.08 ▼ | 7.6 |
| eye | Field | noisy line, thin flap | 15.88 / 15.88 (17.5%) rebuilt | 14.5 | 13.1 | 12.6 | 3.7 | 16.6 | 20.1 | 0 | 0.29 | 5.18 | 161 | 0.34 | 1.12 | 3.6 | 0.06 | 0.13 | 145 | 217 | 0 | 77.1 | 0 | 0 | 1 | 0 | -1.48 | 6.8 |
| larynx_large | Loft | thin for its size, would tip, noisy line, off the line, sharp lip, rough, thin flap, hole, knife edge, thin end, curved line → thin for its size, noisy line, off the line, sharp lip, rough, thin flap, knife edge, thin end, curved line | 18.44 / 18.44 (6.9%) rebuilt | 0.71 → 1.78 ▼ | 0.27 → 4.72 ▼ | 37.3 → 34.8 ▲ | 1.28 → 1.62 ▲ | 22.9 → 20.7 ▲ | 34.4 → 30.1 ▲ | 0 | 0.28 | 6.53 | 200 | 0.42 → 0.35 ▼ | 34.2 → 12.9 ▼ | 20 → 10.4 ▼ | 0.7 → 0.17 ▼ | 2.43 → 2.67 ▲ | 8926 → 2623 ▼ | 15330 → 4710 ▼ | 6 → 0 ▼ | 0.9 → 25.1 ▼ | 306 → 403 ▲ | 53.8 → 165 ▲ | 0 | 0 | -1.17 → -0.07 ▲ | 72.8 → 26.4 ▼ |
| larynx_large | Field | noisy line, off the line, rough, thin flap, knife edge, thin end, curved line | 18.44 / 18.44 (6.9%) rebuilt | 4.03 | 10.7 | 31.9 | 1.64 | 20.3 | 34.5 | 0 | 0.28 | 6.53 | 200 | 0.34 | 6.01 | 3.9 → 4.3 ▲ | 0.11 | 0.26 | 1325 | 2946 | 0 | 32.3 | 218 | 17.5 | 0.07 | 0.6 | -1.73 | 11.6 |
| larynx_small | Loft | noisy line, off the line, thin flap, knife edge, curved line | 16.37 / 16.37 (13.2%) rebuilt | 13.1 | 16.3 | 18.6 → 20.5 ▼ | 2.69 | 17.6 | 22.2 | 0 | 0.28 | 7.56 | 223 | 0.33 | 6.24 → 7.01 ▲ | 4.7 | 0.1 → 0.09 ▼ | 0.17 | 276 → 223 ▼ | 376 → 318 ▼ | 0 | 58.6 → 53.4 ▲ | 9.9 → 41 ▲ | 0 | 0.91 | 0.1 | -0.05 → -0.15 ▼ | 11.2 |
| larynx_small | Field | noisy line, rough, thin flap, knife edge, curved line | 16.37 / 16.37 (13.2%) rebuilt | 13 | 16.2 | 19.6 | 2.92 | 18.3 | 22.7 | 0 | 0.28 | 7.56 | 223 | 0.3 | 2.3 | 5.4 | 0.11 | 0.25 | 411 | 896 | 0 | 58.9 | 28.9 | 0 | 0.94 | 1.6 | -1.94 | 13.9 |
| nose | Loft | noisy line | 15.79 / 15.79 (18.8%) rebuilt | 16.2 | 13.6 | 13.9 | 3.31 | 15.8 | 16.5 | 0 | 0.24 | 6.53 | 131 | 0.25 | 0.39 | 0 | 0.03 | 0.04 | 5.7 | 5.7 | 0 | 70.3 | 0 | 0 | 0.96 | 0.1 | -0.35 | 8.5 |
| nose | Field | noisy line | 15.79 / 15.79 (18.8%) rebuilt | 17.4 | 14.6 | 14.2 | 3.32 | 15.9 | 16.7 | 0 | 0.24 | 6.53 | 131 | 0.26 | 0.61 | 0 | 0.05 | 0.1 | 6 | 9.2 | 0 | 79.1 | 0 | 0 | 0.98 | 0 | -1.68 | 8.4 |
| scalp | Loft | sharp lip, rough, thin flap, knife edge, thin end, curved line → sharp lip, thin flap, knife edge, thin end, curved line | 17.27 / 17.27 (9.3%) rebuilt | 5.38 | 9.97 | 23.3 → 19.9 ▲ | 2.4 → 2.66 ▲ | 18.4 | 22.5 | 0 | 0.12 | 0.4 | 33.6 | 0.17 → 0.18 ▲ | 2.54 | 51.2 | 0.03 | 0.22 → 0.14 ▼ | 1381 | 1750 | 0 | 51.8 | 121 → 111 ▼ | 0 | 0.16 → 0.44 ▼ | 0.1 | -1.95 | 5 |
| scalp | Field | thin flap, curved line | 17.27 / 17.27 (9.3%) rebuilt | 9.39 | 17.2 | 21.9 | 2.49 | 18.4 | 22.1 | 0 | 0.12 | 0.4 | 33.6 | 0.13 | 1.36 | 0.8 | 0.07 | 0.15 | 695 | 1181 | 0 | 61.8 | 0 | 0 | 0.82 | 1 | -3.74 | 8.3 |
| test_bolus_standard | Loft | would tip | 17.02 / 17.02 (10.1%) rebuilt | 10.1 | 17 | 9.9 | 5.17 | 18.3 | 24.2 | 0 | 0.17 | 3.15 | 175 | 0.16 | 0.29 | 0 | 0.01 | 0.03 | 9.4 | 10.4 | 0 | 70.8 | 0 | 0 | 0.99 | 0.1 | -0.41 | 3.4 |
| test_bolus_standard | Field | would tip | 17.02 / 17.02 (10.1%) rebuilt | 10.1 | 17.1 | 9 | 5.5 | 18.4 | 24.1 | 0 | 0.17 | 3.15 | 175 | 0.16 | 0.34 | 0 | 0.02 | 0.1 | 6.9 | 14.4 | 0 | 75.1 | 0 | 0 | 1.03 | 0.3 | -1.17 | 2.5 |

Quality: 34 cell(s) better, 24 worse.
