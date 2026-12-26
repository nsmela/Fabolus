# Parting split scorecard: before → after

A cell shows one number where nothing moved. ▼ is better, ▲ is worse.

## Gates and flange

| body | sweep | verdict | Apply returns | slope median ° | slope p90 ° | slope max ° | % past 45° | ripple p99 ° | bend p99 ° | turned over mm² | doubled over mm² | overlap when pulled mm³ | cutter crossings |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | PASS | split 56.3 / 43.5 → split 56.1 / 43.7 | 27 | 36.6 → 38.1 ▲ | 77 → 77.7 ▲ | 5.6 → 7.5 ▲ | 25.8 → 21.4 ▼ | 27.9 → 24 ▼ | 0 | 0 | 0 | 0 |
| ear | Field | PASS | split 56 / 43.8 → split 55.9 / 43.8 | 4.3 → 4.1 ▼ | 9.3 → 9.1 ▼ | 35.8 → 43.2 ▲ | 0 | 11.6 → 10.6 ▼ | 11.8 → 9.7 ▼ | 0 | 0 | 0 | 0 |
| eye | Field | PASS | split 53.2 / 46.5 → split 53.1 / 46.6 | 12.4 | 24 → 23.8 ▼ | 58.6 → 59.3 ▲ | 0.9 | 16.9 | 20.6 → 15.6 ▼ | 0 | 0 | 0 | 0 |
| larynx_large | Field | PASS | split 57 / 42.9 → split 56.8 / 43.1 | 33.4 → 33.2 ▼ | 68.1 | 88.2 | 31.9 → 31.7 ▼ | 35.4 | 33.6 → 32.5 ▼ | 0 | 0 | 0 | 0 |
| larynx_small | Field | PASS | split 53 / 46.8 → split 53.1 / 46.7 | 27.4 → 26.9 ▼ | 50.2 → 50.7 ▲ | 77.7 | 16.1 → 15.6 ▼ | 22.3 → 22.8 ▲ | 35.5 → 36.8 ▲ | 0 | 0 | 0 | 0 |
| nose | Field | PASS | split 55.9 / 44 → split 55.8 / 44 | 11.8 → 11.6 ▼ | 27.3 | 44.8 | 0 | 11.6 | 10.3 → 11.7 ▲ | 0 | 0 | 0 | 0 |
| scalp | Field | PASS | split 62.4 / 37.5 → split 62.1 / 37.8 | 28.2 → 29.3 ▲ | 43.7 → 46.7 ▲ | 67.1 → 75.8 ▲ | 9.1 → 11.8 ▲ | 14.4 → 15 ▲ | 17.4 → 21.6 ▲ | 0 | 0 | 0 | 0 |
| test_bolus_standard | Field | PASS | split 52.7 / 47.1 | 6.1 | 12.3 → 12.2 ▼ | 26.3 → 24.5 ▼ | 0 | 5.7 → 3.8 ▼ | 6 → 3.1 ▼ | 0 | 0 | 0 | 0 |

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

18 cell(s) better, 15 worse.

## Quality

Two halves are given as their worse one, except the thin area, which is the two added. A change under a
twentieth of the figure, or under 0.005, is left as noise. More is better for the land, the thinnest section,
the tipping angle, the sharpest angle of a knife edge and the thin end; less is better for
everything else.

| body | sweep | quality | mould wall / base mm (wall as % of the mould's longest side) | thinnest section, % of the half's longest side | thinnest section mm | tips at ° | height ÷ narrowest footprint | land p10 mm | land median mm | % of line with land under 2 mm | line wobble RMS mm | sharp turns per 100 mm | zigzag ° per 100 mm | as cut: wobble RMS mm | off the traced max mm | lip under 30° % of edge | face p99 mm | roughest patch mm | under 1 mm by the cut mm² | under 2 mm by the cut mm² | holes | knife edge: sharpest ° | under 60° mm, both halves | under 45° mm, both halves | thin end, of the wall | overshoot mm | off flat face − line mm | face bend ° over 10 mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | thin for its size, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (2.1%) rebuilt | 1.03 → 1.15 ▼ | 0.98 → 1.09 ▼ | 24.8 | 2.26 | 4.35 | 9.39 → 10.1 ▼ | 0 | 0.24 | 3.44 | 122 | 0.26 | 2.06 → 1.88 ▼ | 54.4 → 48.3 ▼ | 0.11 → 0.1 ▼ | 0.25 → 0.27 ▲ | 1360 | 5468 | 0 | 11.9 → 13.8 ▼ | 119 → 111 ▼ | 79.2 → 71.5 ▼ | 0 | 1.5 | -1.48 → -1.37 ▲ | 8.2 → 8.7 ▲ |
| ear | Field | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end | 2 / 2 (2.4%) rebuilt | 2.43 | 2.04 | 7.6 | 7.01 | 2.51 | 4.75 | 1.9 | 0.25 | 7.32 | 278 | 0.31 | 0.88 | 0 | 0.05 → 0.04 ▼ | 0.1 | 105 | 280 | 0 | 33 | 48.7 | 38.2 | 0 | 0.3 → 0.4 ▲ | 0.14 | 3.6 |
| eye | Field | thin for its size, would tip, noisy line, thin flap, knife edge, thin end | 2 / 2 (3.2%) rebuilt | 3.05 | 1.92 | 6.6 | 6.13 | 2.59 | 5.81 | 1.7 | 0.29 | 5.18 | 161 | 0.35 | 1.22 | 4.6 → 2.9 ▼ | 0.09 → 0.08 ▼ | 0.12 → 0.13 ▲ | 220 → 198 ▼ | 501 | 0 | 23.5 | 32.7 | 8.5 | 0 | 0 | -0.49 → -0.52 ▼ | 13 |
| larynx_large | Field | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line, curved face | 2 / 2 (0.9%) rebuilt | 1.07 → 1.14 ▼ | 2.5 → 2.66 ▼ | 31.6 | 1.68 | 3.02 | 11.4 | 0.2 | 0.28 | 6.53 | 200 | 0.34 | 6.03 | 6.8 → 3.6 ▼ | 0.15 | 0.31 | 1845 → 1505 ▼ | 4178 → 3635 ▼ | 0 | 11.8 | 210 | 134 | 0 | 0.5 | 2.79 | 14 |
| larynx_small | Field | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line → thin for its size, narrow land, noisy line, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (2.1%) rebuilt | 2.44 | 2.33 | 15.5 | 3.5 | 3.11 | 8.08 | 0 | 0.28 | 7.56 | 223 | 0.3 | 2.29 | 11 → 8.2 ▼ | 0.15 → 0.14 ▼ | 0.2 | 484 | 1166 | 0 | 27.3 | 37.5 | 15.6 | 0 | 1.6 | -1.55 | 13.9 |
| nose | Field | thin for its size, narrow land, would tip, noisy line, knife edge, thin end | 2 / 2 (3.5%) rebuilt | 3.41 | 1.92 | 1 | 5.78 | 1.94 | 2.56 | 17.2 | 0.24 | 6.53 | 131 | 0.25 | 0.48 → 0.4 ▼ | 0 | 0.04 | 0.04 | 16 | 53 | 0 | 58.8 | 4.8 → 5.1 ▲ | 0 | 0.44 | 0 | -0.99 | 12.6 |
| scalp | Field | thin for its size, narrow land, sharp lip, thin flap, knife edge, thin end, curved line → thin for its size, narrow land, thin flap, knife edge, thin end, curved line | 2 / 2 (1.3%) rebuilt | 1.28 | 1.99 | 13.9 | 3 | 3.05 | 6.73 | 0 | 0.12 | 0.4 | 33.6 | 0.13 | 1.33 | 35.7 → 2.7 ▼ | 0.08 | 0.13 | 1149 → 803 ▼ | 1568 → 1174 ▼ | 0 | 42.8 | 38.8 → 15.8 ▼ | 1.5 → 2.5 ▲ | 0 | 0.9 | -3.95 | 8.4 → 10.5 ▲ |
| test_bolus_standard | Field | thin for its size, narrow land, would tip, thin flap, knife edge, thin end | 2 / 2 (1.4%) rebuilt | 1.61 | 2.24 | 3 | 8.63 | 3.17 | 9.03 | 1 | 0.17 | 3.15 | 175 | 0.16 | 0.33 | 0 | 0.03 → 0.01 ▼ | 0.04 | 75.4 | 254 | 0 | 45.6 | 40.9 | 0 | 0 | 0.1 | -1.16 | 3.9 |

Quality: 27 cell(s) better, 8 worse.
