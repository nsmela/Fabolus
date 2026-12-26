# Parting split scorecard: before → after

A cell shows one number where nothing moved. ▼ is better, ▲ is worse.

## Gates and flange

| body | sweep | verdict | Apply returns | slope median ° | slope p90 ° | slope max ° | % past 45° | ripple p99 ° | bend p99 ° | turned over mm² | doubled over mm² | overlap when pulled mm³ | cutter crossings |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | PASS | split 56.2 / 43.6 → split 56 / 43.8 | 26.9 → 27 ▲ | 36.5 → 38.1 ▲ | 78.2 → 78 ▼ | 5.7 → 7.7 ▲ | 22.4 → 21.4 ▼ | 23.4 → 25.4 ▲ | 0 | 0 | 0 | 0 |
| ear | Field | PASS | split 56.1 / 43.7 | 4.2 | 9.3 | 34 | 0 | 12.3 → 11.8 ▼ | 11.3 → 8.8 ▼ | 0 | 0 | 0 | 0 |
| eye | Field | PASS | split 52.2 / 47.5 → split 52.1 / 47.5 | 12.9 | 24.2 | 56.1 → 56.2 ▲ | 1.2 | 19.7 → 19.1 ▼ | 21.2 → 18 ▼ | 0 | 0 | 0 | 0 |
| larynx_large | Field | PASS | split 56.9 / 43 → split 56.8 / 43.1 | 33.2 | 67.9 | 88.2 | 31.8 → 31.6 ▼ | 34.1 → 34.7 ▲ | 36.8 → 33.3 ▼ | 0 | 0 | 0 | 0 |
| larynx_small | Field | PASS | split 52.9 / 46.9 → split 53 / 46.8 | 27.3 → 26.9 ▼ | 49.9 → 50.4 ▲ | 77.7 | 16 → 15.6 ▼ | 23.8 → 22.6 ▼ | 36.4 → 40.9 ▲ | 0 | 0 | 0 | 0 |
| nose | Field | PASS | split 56.9 / 43 → split 56.8 / 43 | 11.8 → 11.7 ▼ | 27.1 | 43.8 | 0 | 11.1 | 13.5 → 13.3 ▼ | 0 | 0 | 0 | 0 |
| scalp | Field | PASS | split 62.2 / 37.8 → split 61.8 / 38.1 | 28.2 → 29.3 ▲ | 43.7 → 46.8 ▲ | 66.1 → 75 ▲ | 9.1 → 11.8 ▲ | 14.8 → 16.3 ▲ | 17.6 → 20.5 ▲ | 0 | 0 | 0 | 0 |
| test_bolus_standard | Field | PASS | split 53 / 46.9 | 6.1 → 6.2 ▲ | 12.3 → 12.1 ▼ | 25.3 → 24.5 ▼ | 0 | 6 → 4 ▼ | 6.1 → 3.3 ▼ | 0 | 0 | 0 | 0 |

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

17 cell(s) better, 15 worse.

## Quality

Two halves are given as their worse one, except the thin area, which is the two added. A change under a
twentieth of the figure, or under 0.005, is left as noise. More is better for the land, the thinnest section,
the tipping angle, the sharpest angle of a knife edge and the thin end; less is better for
everything else.

| body | sweep | quality | mould wall / base mm (wall as % of the mould's longest side) | thinnest section, % of the half's longest side | thinnest section mm | tips at ° | height ÷ narrowest footprint | land p10 mm | land median mm | % of line with land under 2 mm | line wobble RMS mm | sharp turns per 100 mm | zigzag ° per 100 mm | as cut: wobble RMS mm | off the traced max mm | lip under 30° % of edge | face p99 mm | roughest patch mm | under 1 mm by the cut mm² | under 2 mm by the cut mm² | holes | knife edge: sharpest ° | under 60° mm, both halves | under 45° mm, both halves | thin end, of the wall | overshoot mm | off flat face − line mm | face bend ° over 10 mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | thin for its size, narrow land, noisy line, sharp lip, thin flap, knife edge, thin end, curved line → thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, hole, knife edge, thin end, curved line | 2 / 2 (2.1%) | 1.07 → 1.15 ▼ | 1.01 → 1.09 ▼ | 24.9 | 2.24 | 3.78 | 9.15 | 0.3 | 0.24 | 3.44 | 122 | 0.24 | 1.77 | 39.4 → 35.3 ▼ | 0.1 → 0.11 ▲ | 0.2 → 0.24 ▲ | 1412 → 1332 ▼ | 5744 | 0 → 3 ▲ | 11.3 → 12.5 ▼ | 128 | 86.7 → 74.9 ▼ | 0 | 1.4 | -1.49 → -1.38 ▲ | 8.3 → 8.9 ▲ |
| ear | Field | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end | 2 / 2 (2.4%) | 2.38 | 1.99 | 7.4 | 7.14 | 2.11 | 4.45 | 6.9 | 0.25 | 7.32 | 278 | 0.27 | 0.37 | 0 | 0.05 → 0.04 ▼ | 0.08 → 0.06 ▼ | 101 | 285 | 0 | 33.3 | 50.1 | 42 → 38.6 ▼ | 0 | 0.3 | 0.14 | 3.6 |
| eye | Field | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end | 2 / 2 (3.2%) | 2.2 | 1.38 | 6.3 | 6.32 | 2.29 | 5.42 | 4.6 | 0.29 | 5.18 | 161 | 0.32 | 1.07 → 0.87 ▼ | 5.1 → 1.7 ▼ | 0.09 → 0.09 ▼ | 0.12 | 241 | 498 | 0 | 23.6 | 35.8 | 8.3 | 0 | 0.1 | -0.49 | 13.4 |
| larynx_large | Field | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line, curved face | 2 / 2 (0.9%) | 1.18 | 2.75 | 31.4 | 1.67 | 3.17 | 11.5 | 0.3 | 0.28 | 6.53 | 200 | 0.33 | 6.04 | 5.9 → 3.8 ▼ | 0.15 | 0.27 | 1672 → 1352 ▼ | 3782 → 3301 ▼ | 0 | 12 | 182 | 143 → 132 ▼ | 0 | 0.6 | 2.87 | 14.3 |
| larynx_small | Field | thin for its size, narrow land, noisy line, rough, thin flap, knife edge, thin end, curved line | 2 / 2 (2.1%) | 2.34 | 2.22 | 15.5 | 3.51 | 2.96 | 7.99 | 0 | 0.28 | 7.56 | 223 | 0.27 | 2.27 | 9.5 → 7 ▼ | 0.14 | 0.16 → 0.17 ▲ | 430 | 1161 | 0 | 24.6 → 23.2 ▲ | 30.5 | 12.6 → 11.7 ▼ | 0 | 1.6 | -1.48 | 13.9 |
| nose | Field | thin for its size, narrow land, would tip, noisy line, knife edge, thin end | 2 / 2 (3.6%) | 3.45 | 1.94 | 0.6 | 5.97 | 1.9 | 2.45 | 24.9 | 0.24 | 6.53 | 131 | 0.22 | 0.29 | 0 | 0.04 | 0.04 | 21.5 | 61.5 | 0 | 55.1 | 8.9 | 0 | 0.31 | 0.1 | -0.97 | 13 |
| scalp | Field | thin for its size, narrow land, sharp lip, thin flap, knife edge, thin end, curved line → thin for its size, narrow land, thin flap, knife edge, thin end, curved line | 2 / 2 (1.3%) | 1.28 | 1.98 | 13.7 | 2.98 | 2.75 | 6.65 | 0 | 0.12 | 0.4 | 33.6 | 0.12 | 0.78 | 29.1 → 5.4 ▼ | 0.08 | 0.15 | 950 → 676 ▼ | 1335 → 929 ▼ | 0 | 33.6 | 40.6 → 18.3 ▼ | 5 | 0 | 0.9 | -4 | 8.4 → 10.6 ▲ |
| test_bolus_standard | Field | thin for its size, narrow land, would tip, thin flap, knife edge, thin end | 2 / 2 (1.4%) | 1.61 | 2.23 | 2.9 | 8.68 | 3.21 | 9.04 | 1.2 | 0.17 | 3.15 | 175 | 0.14 | 0.24 | 0.1 | 0.03 → 0.01 ▼ | 0.04 → 0.03 ▼ | 73.2 | 237 | 0 | 44.9 | 33.2 | 10.4 | 0 | 0.1 | -1.16 | 3.9 |

Quality: 24 cell(s) better, 8 worse.
