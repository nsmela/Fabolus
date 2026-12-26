# Parting split scorecard: before → after

A cell shows one number where nothing moved. ▼ is better, ▲ is worse.

## Gates and flange

| body | sweep | verdict | Apply returns | slope median ° | slope p90 ° | slope max ° | % past 45° | ripple p99 ° | bend p99 ° | turned over mm² | doubled over mm² | overlap when pulled mm³ | cutter crossings |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | PASS | split 50.1 / 49.7 → split 50.3 / 49.5 | 26.5 → 27.7 ▲ | 34.9 → 38 ▲ | 77.1 → 77.9 ▲ | 3.4 → 4 ▲ | 14.8 → 13.3 ▼ | 18.6 → 22.4 ▲ | 0 | 0 | 0 | 0 |
| ear | Field | PASS | split 50.8 / 49.1 | 3.5 → 3.6 ▲ | 6.8 | 39 → 43.2 ▲ | 0 | 5 → 3.3 ▼ | 4.8 → 3.9 ▼ | 0 | 0 | 0 | 0 |
| eye | Field | PASS | split 51 / 48.9 → split 51 / 48.8 | 6.7 | 15.6 → 15.8 ▲ | 59.4 | 0.3 | 9.3 → 5.6 ▼ | 11.3 → 8.6 ▼ | 0 | 0 | 0 | 0 |
| larynx_large | Field | PASS | split 51.2 / 48.7 | 25.8 → 26.8 ▲ | 58 → 57.4 ▼ | 88.2 | 19.5 → 19.4 ▼ | 25.3 → 19.9 ▼ | 22.9 → 19.4 ▼ | 0 | 0 | 0 | 0 |
| larynx_small | Field | PASS | split 51.3 / 48.6 → split 51.2 / 48.6 | 24.3 → 24.1 ▼ | 42.1 → 41.8 ▼ | 77.7 | 7.6 → 7.4 ▼ | 15.9 → 12.9 ▼ | 23.5 → 19.9 ▼ | 0 | 0 | 0 | 0 |
| nose | Field | PASS | split 58.2 / 41.7 | 8.8 | 19.3 | 45.1 → 44.3 ▼ | 0 | 7.3 → 5.7 ▼ | 7.2 → 5.3 ▼ | 0 | 0 | 0 | 0 |
| scalp | Field | PASS | split 55.3 / 44.7 → split 55 / 44.9 | 22.9 → 23.6 ▲ | 35.6 → 39 ▲ | 67.3 → 75.8 ▲ | 3.4 → 5 ▲ | 10.1 → 7.6 ▼ | 14 → 16 ▲ | 0 | 0 | 0 | 0 |
| test_bolus_standard | Field | PASS | split 53.4 / 46.5 | 4.4 → 4.3 ▼ | 9.4 | 28.4 → 25 ▼ | 0 | 4 → 2.3 ▼ | 3.9 → 2.3 ▼ | 0 | 0 | 0 | 0 |

## Parting line

| body | loop | points | steer max ° | steer RMS ° | turn RMS ° | height range mm | off-centre max | back-steps | footprint crossings | turned 30° max mm | turned 60° max mm | steepest climb ° | length past 45° mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | 0 | 151 | 24.2 | 5.3 | 13.4 | 29.8 | 0.3 | 0 | 0 | 1 | 0 | 78.4 | 16.7 |
| ear | 0 | 137 | 18.3 | 2.9 | 16.3 | 6.7 | 0.1 | 0 | 0 | 0.4 | 0.8 | 18.3 | 0 |
| eye | 0 | 89 | 46.1 | 8.3 | 15.8 | 12.1 | 0.2 | 0 | 0 | 5.1 | 5.1 | 49.6 | 3.4 |
| larynx_large | 0 | 473 | 23.2 | 3.8 | 13.8 | 84.9 | 0.3 | 149 | 4 | 0.8 | 0.8 | 84.4 | 186.2 |
| larynx_large | 1 | 92 | 19.1 | 4.9 | 10.9 | 19 | 0.4 | 0 | 0 |  |  | 74 | 22.1 |
| larynx_small | 0 | 222 | 37.8 | 5.1 | 13.1 | 42.9 | 0.4 | 0 | 0 | 4.6 | 0.1 | 72.5 | 86.7 |
| larynx_small | 1 | 148 | 11.3 | 3.5 | 11.1 | 18.9 | 0.2 | 0 | 0 |  |  | 56.5 | 8.6 |
| nose | 0 | 80 | 15.3 | 4.8 | 13.5 | 14.2 | 0.1 | 0 | 0 | 0.5 | 0.5 | 40.5 | 0 |
| scalp | 0 | 223 | 6.4 | 2.1 | 6.6 | 54.6 | 0.1 | 0 | 0 | 0 | 0 | 58.7 | 76.8 |
| test_bolus_standard | 0 | 251 | 7.4 | 2.1 | 9.1 | 12.9 | 0.1 | 0 | 0 | 0 | 0 | 23.8 | 0 |

22 cell(s) better, 14 worse.

## Quality

Two halves are given as their worse one, except the thin area, which is the two added. A change under a
twentieth of the figure, or under 0.005, is left as noise. More is better for the land, the thinnest section,
the tipping angle, the sharpest angle of a knife edge and the thin end; less is better for
everything else.

| body | sweep | quality | mould wall / base mm (wall as % of the mould's longest side) | thinnest section, % of the half's longest side | thinnest section mm | tips at ° | height ÷ narrowest footprint | land p10 mm | land median mm | % of line with land under 2 mm | line wobble RMS mm | sharp turns per 100 mm | zigzag ° per 100 mm | as cut: wobble RMS mm | off the traced max mm | lip under 30° % of edge | face p99 mm | roughest patch mm | under 1 mm by the cut mm² | under 2 mm by the cut mm² | holes | knife edge: sharpest ° | under 60° mm, both halves | under 45° mm, both halves | thin end, of the wall | overshoot mm | off flat face − line mm | face bend ° over 10 mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line, curved face → noisy line, rough, thin flap, knife edge, thin end, curved line, curved face | 16.4 / 16.4 (13.2%) rebuilt | 5.07 → 6.52 ▼ | 6.29 → 8.1 ▼ | 21.7 | 2.19 | 19 | 25.3 | 0 | 0.24 | 3.44 | 122 | 0.26 | 2.24 → 1.52 ▼ | 52.1 → 4 ▼ | 0.07 → 0.08 ▲ | 0.26 → 0.24 ▼ | 1041 → 476 ▼ | 1374 → 840 ▼ | 0 | 50.4 | 42.6 | 0 | 0.55 | 5.7 | -1.58 → -1.35 ▲ | 8.4 → 10 ▲ |
| ear | Field | noisy line | 16.2 / 16.2 (14.4%) rebuilt | 11.9 | 13.4 | 12.4 | 4.33 | 16.7 | 19.1 | 0 | 0.25 | 7.32 | 278 | 0.31 | 0.89 → 0.82 ▼ | 0 | 0.02 → 0.01 ▼ | 0.11 → 0.1 ▼ | 6.3 → 5.7 ▼ | 10.1 → 7.4 ▼ | 0 | 72.3 | 0 | 0 | 0.92 | 0.7 → 0.8 ▲ | -0.21 | 2.2 |
| eye | Field | noisy line, thin flap | 15.88 / 15.88 (17.5%) rebuilt | 14.2 | 12.8 | 12.7 | 3.7 | 16.6 | 20 | 0 | 0.29 | 5.18 | 161 | 0.35 → 0.31 ▼ | 1.24 → 1.13 ▼ | 4.6 → 1.5 ▼ | 0.05 → 0.03 ▼ | 0.12 | 182 → 165 ▼ | 266 | 0 | 76.6 | 0 | 0 | 0.98 | 0 | -1.33 | 6.9 |
| larynx_large | Field | noisy line, off the line, rough, thin flap, knife edge, curved line | 18.44 / 18.44 (6.9%) rebuilt | 5.97 | 15.9 | 28.9 | 1.82 | 19.7 | 30.6 | 0 | 0.28 | 6.53 | 200 | 0.33 | 5.99 | 6.9 → 3.1 ▼ | 0.1 → 0.09 ▼ | 0.27 | 1031 → 776 ▼ | 2202 → 1808 ▼ | 0 | 57.2 | 50.1 → 46.9 ▼ | 0 | 0.82 | 0.5 | -0.76 | 10.9 |
| larynx_small | Field | noisy line, sharp lip, rough, thin flap, curved line → noisy line, thin flap, curved line | 16.37 / 16.37 (13.2%) rebuilt | 13.2 | 16.4 | 17.2 | 3.06 | 18.1 | 22.7 | 0 | 0.28 | 7.56 | 223 | 0.29 | 2.3 | 11.1 → 8 ▼ | 0.1 → 0.09 ▼ | 0.19 | 520 → 483 ▼ | 883 | 0 | 59.3 | 0.4 → 1.8 ▲ | 0 | 0.94 | 1.6 | -1.47 | 12.8 |
| nose | Field | noisy line | 15.79 / 15.79 (18.8%) rebuilt | 17.8 | 15 | 12.8 | 3.46 | 15.9 | 16.6 | 0 | 0.24 | 6.53 | 131 | 0.24 | 0.47 → 0.43 ▼ | 0 | 0.03 → 0.01 ▼ | 0.07 → 0.02 ▼ | 5.9 → 5.2 ▼ | 6.9 → 6.2 ▼ | 0 | 80.1 | 0 | 0 | 1.05 | 0 | -1.53 | 8.4 |
| scalp | Field | sharp lip, thin flap, curved line → thin flap, curved line | 17.27 / 17.27 (9.3%) rebuilt | 9.36 | 17.3 | 21.2 | 2.48 | 18.4 | 22.2 | 0 | 0.12 | 0.4 | 33.6 | 0.13 | 1.13 | 32.5 → 0.6 ▼ | 0.05 | 0.13 → 0.11 ▼ | 992 → 407 ▼ | 1385 → 656 ▼ | 0 | 63.7 | 0 | 0 | 0.93 | 0.9 | -3.4 | 7.9 → 9.1 ▲ |
| test_bolus_standard | Field | would tip | 17.02 / 17.02 (10.1%) rebuilt | 10.1 | 17.1 | 9.1 | 5.48 | 18.3 | 24.1 | 0 | 0.17 | 3.15 | 175 | 0.16 | 0.35 → 0.22 ▼ | 0.1 → 0 ▼ | 0.01 → 0.01 ▼ | 0.05 → 0.02 ▼ | 10 → 5.9 ▼ | 14.1 → 7.5 ▼ | 0 | 75.7 | 0 | 0 | 1.02 | 0.1 | -1.11 | 2.5 |

Quality: 40 cell(s) better, 6 worse.
