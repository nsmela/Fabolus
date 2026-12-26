# Parting split scorecard

Every body in tests/files/3mf against each sweep the view offers, under the view's own recipe.
Slopes and dihedrals are over the mating face: the flange outside the body and inside the mould.

**Moulds: as saved in the fixture, wall 2 mm, base 2 mm, top 2 mm.** The wall is the land round the cavity; see Quality.

| body | body, mm | mould, mm | wall mm | base / top mm | wall, % of the body's longest side | wall, % of the mould's longest side |
|---|---|---|---|---|---|---|
| chin | 93.4 × 33.2 × 72.9 | 95 × 36.8 × 76.2 | 2 | 2 / 2 | 2.1 | 2.1 |
| ear | 17 × 74.3 × 80.1 | 20.3 × 77 × 83.5 | 2 | 2 / 2 | 2.5 | 2.4 |
| eye | 47.6 × 17.6 × 59 | 50.2 × 20.6 × 62.5 | 2 | 2 / 2 | 3.4 | 3.2 |
| larynx_large | 229.4 × 78.9 × 110.4 | 233.4 × 83.6 × 114.2 | 2 | 2 / 2 | 0.9 | 0.9 |
| larynx_small | 83.3 × 58.8 × 91.6 | 86.5 × 61.9 × 95.1 | 2 | 2 / 2 | 2.2 | 2.1 |
| nose | 41.5 × 34 × 52.4 | 45 × 36.7 × 56.2 | 2 | 2 / 2 | 3.8 | 3.6 |
| scalp | 151.3 × 78.8 × 120.5 | 154.6 × 81.8 × 124 | 2 | 2 / 2 | 1.3 | 1.3 |
| test_bolus_standard | 129.1 × 46 × 135 | 132.3 × 49.5 × 138.8 | 2 | 2 / 2 | 1.5 | 1.4 |

## Parting line

| body | loops / wall rims | points | turn max / RMS ° | steer max / RMS ° | height range mm | steepest climb ° | off-centre median / max | % past 0.25 | crease-to-line ÷ wall | back-steps | footprint crossings | length past 45° mm | axis off the fitted ° | along the fitted axis: back-steps / crossings / steepest ° / past 45° mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | 1 / 1 | 151 | 57.5 / 13.5 | 20.1 / 5.2 | 38.8 | 67 | 0.01 / 0.24 | 0 | 0.53 | 0 | 0 | 12.8 | 12.6 | 1 / 0 / 76 / 17.8 (all loops) |
| ear | 1 / 1 | 137 | 54.8 / 16.3 | 18.3 / 2.9 | 6.7 | 18 | 0.01 / 0.14 | 0 | 0.54 | 0 | 0 | 0 | 0 | 0 / 0 / 18 / 0 (all loops) |
| eye | 1 / 1 | 89 | 52.6 / 15.4 | 36 / 7.2 | 15.5 | 45 | 0.02 / 0.27 | 2.2 | 0.49 | 0 | 0 | 0 | 7 | 0 / 0 / 52 / 3.4 (all loops) |
| larynx_large | 2 / 2 | 473 | 55.5 / 13.9 | 23.2 / 4 | 106.8 | 89 | 0.02 / 0.34 | 0.6 | 0.33 | 331 | 1 | 181.4 | 14.9 | 147 / 8 / 85 / 205.2 (all loops) |
| ↳ loop 1 | 2 / 2 | 92 | 30.6 / 11.2 | 17.9 / 5.6 | 19.3 | 70 | 0.02 / 0.35 | 5.4 | 0.29 | 0 | 0 | 16.7 |  |  |
| larynx_small | 2 / 2 | 222 | 61.2 / 12.4 | 15.2 / 4 | 46 | 69 | 0.03 / 0.44 | 0.9 | 0.51 | 0 | 0 | 71.7 | 11 | 0 / 0 / 73 / 96.2 (all loops) |
| ↳ loop 1 | 2 / 2 | 148 | 38.9 / 11.2 | 11.6 / 3.6 | 14.5 | 53 | 0.03 / 0.22 | 0 | 0.69 | 0 | 0 | 3 |  |  |
| nose | 1 / 1 | 80 | 33.1 / 13.5 | 15.3 / 4.8 | 14.2 | 41 | 0.02 / 0.1 | 0 | 0.5 | 0 | 0 | 0 | 0 | 0 / 0 / 41 / 0 (all loops) |
| scalp | 1 / 1 | 223 | 47.8 / 6.6 | 6.4 / 2.1 | 68 | 50 | 0.01 / 0.05 | 0 | 0.58 | 0 | 0 | 18.4 | 10.3 | 0 / 0 / 59 / 76.8 (all loops) |
| test_bolus_standard | 1 / 1 | 251 | 30.6 / 9.1 | 7.4 / 2.1 | 12.9 | 24 | 0.01 / 0.06 | 0 | 0.6 | 0 | 0 | 0 | 0 | 0 / 0 / 24 / 0 (all loops) |

## Line consistency: median / max distance from the first trace, mm

| body | run twice | opened again | saved and reopened | turned 30° | turned 60° | turned 90° |
|---|---|---|---|---|---|---|
| chin | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.027 / 1.036 | 0.000 / 0.001 | 0.000 / 0.000 |
| ear | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.042 / 0.423 | 0.038 / 0.821 | 0.000 / 0.000 |
| eye | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.086 / 4.780 | 0.086 / 4.780 | 0.000 / 0.000 |
| larynx_large | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.028 / 0.849 | 0.028 / 0.849 | 0.000 / 0.000 |
| larynx_small | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.066 / 4.814 | 0.001 / 0.085 | 0.000 / 0.000 |
| nose | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.015 / 0.525 | 0.015 / 0.525 | 0.000 / 0.000 |
| scalp | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.002 / 0.040 | 0.000 / 0.001 | 0.000 / 0.000 |
| test_bolus_standard | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.001 | 0.000 / 0.000 | 0.000 / 0.000 |

## Flange flatness (whole flange in brackets)

| body | sweep | median ° | p90 ° | max ° | % area past 45° | steep area by cause, mm² |
|---|---|---|---|---|---|---|
| chin | Loft | 27.5 (20.9) | 38.6 (45.8) | 90 (90) | 5.1 (10.4) | line climb 40.5, neither 42, seal 4.8 |
| chin | Sweep | 62.8 (56.3) | 77.8 (79.5) | 89.4 (89.9) | 94.3 (77.6) | neither 1093.6, line climb 66.6 |
| chin | Bisector | 71 (66.8) | 87.6 (85.6) | 90 (90) | 96.4 (93.3) | neither 1266.7, line climb 146.5, seal 19.2 |
| chin | Bisector, solid | 71 (66.8) | 87.6 (85.6) | 90 (90) | 96.4 (93.3) | neither 1266.7, line climb 146.5, seal 19.2 |
| chin | Field | 23.5 (25) | 42.8 (51.9) | 73.7 (82) | 8.1 (19.8) | line climb 91.8, neither 56.9, seal 2.2 |
| ear | Loft | 4.8 (4.7) | 9.5 (10.4) | 34.3 (55.1) | 0 (0) |  |
| ear | Sweep | 11.5 (10.5) | 19.6 (19.2) | 38.4 (83.4) | 0 (1.2) |  |
| ear | Bisector | 16.8 (15.8) | 29.7 (32.5) | 69.1 (88.3) | 2.5 (3.4) | neither 35 |
| ear | Bisector, solid | 16.8 (15.8) | 29.7 (32.5) | 69.1 (88.3) | 2.5 (3.4) | neither 35 |
| ear | Field | 4.6 (6.3) | 10.3 (21.4) | 47.7 (47.7) | 0.1 (0) | neither 0.7 |
| eye | Loft | 14.2 (12) | 33.6 (29.3) | 52.3 (80) | 2.8 (2.6) | neither 32 |
| eye | Sweep | 28.6 (31.3) | 66.5 (60.8) | 77.4 (86.2) | 22.7 (24.1) | neither 256.1 |
| eye | Bisector | 28.7 (30.1) | 81.9 (76.6) | 90 (90) | 32.3 (34.1) | neither 343.4, line climb 44.3, seal 1 |
| eye | Bisector, solid | 28.7 (30.1) | 81.9 (76.6) | 90 (90) | 32.3 (34.1) | neither 343.4, line climb 44.3, seal 1 |
| eye | Field | 13.4 (10.7) | 25.6 (23.5) | 57.4 (57.6) | 1.4 (0.7) | line climb 7.3, neither 9.4, seal 0.8 |
| larynx_large | Loft | 29.3 (34.3) | 76.7 (82.7) | 90 (90) | 34.3 (40.2) | line climb 7366.6, neither 7244.8, seal 10.8 |
| larynx_large | Sweep | 55.7 (54.1) | 85.8 (85.8) | 90 (90) | 73.8 (65.9) | neither 3609.8, line climb 3496.8 |
| larynx_large | Bisector | 53.5 (51.4) | 86.4 (85.8) | 90 (90) | 66.7 (61.7) | neither 3630.7, line climb 2693.9, seal 10.3 |
| larynx_large | Bisector, solid | 53.5 (51.4) | 86.4 (85.8) | 90 (90) | 66.7 (61.7) | neither 3630.7, line climb 2693.9, seal 10.3 |
| larynx_large | Field | 32 (24.6) | 68 (67.9) | 87.6 (87.6) | 33 (26.6) | line climb 3012.4, neither 1813.1 |
| larynx_small | Loft | 27.1 (27.7) | 46.8 (52.9) | 86.8 (87.7) | 11.7 (16.2) | line climb 363, neither 167.3, seal 3 |
| larynx_small | Sweep | 42 (54.6) | 73.1 (78.3) | 89.7 (90) | 45.5 (66.5) | neither 1625.3, line climb 733.6 |
| larynx_small | Bisector | 49.8 (59.9) | 84.2 (83.6) | 90 (90) | 55.1 (65.1) | neither 1913.1, line climb 1318.9, seal 8.8 |
| larynx_small | Bisector, solid | 49.8 (59.9) | 84.2 (83.6) | 90 (90) | 55.1 (65.1) | neither 1913.1, line climb 1318.9, seal 8.8 |
| larynx_small | Field | 27.9 (30.7) | 49 (64.4) | 77.8 (77.8) | 15 (26.1) | line climb 398.9, neither 288.4, seal 15.8 |
| nose | Loft | 13.1 (13.1) | 30.2 (30.2) | 43.7 (45.9) | 0 (0.2) |  |
| nose | Sweep | 24.8 (23.3) | 29.5 (30.9) | 34.5 (45.9) | 0 (0.2) |  |
| nose | Bisector | 18.8 (22) | 37.4 (44.4) | 64 (72.1) | 3.9 (9.4) | neither 27.2 |
| nose | Bisector, solid | 18.8 (22) | 37.4 (44.4) | 64 (72.1) | 3.9 (9.4) | neither 27.2 |
| nose | Field | 13.3 (22.4) | 27.8 (53.3) | 42.1 (61.8) | 0 (25.3) |  |
| scalp | Loft | 31.6 (27.7) | 42.3 (42) | 49.4 (85.2) | 1.4 (5.9) | line climb 31.5, neither 29.7, seal 4.4 |
| scalp | Sweep | 67.9 (65.8) | 76.3 (77.9) | 83.4 (89.2) | 88.3 (76.8) | neither 5277.8, line climb 207.5 |
| scalp | Bisector | 71.9 (68.1) | 85.9 (84.1) | 90 (90) | 93.1 (84.1) | neither 2893.1, line climb 1687.9, seal 14.1 |
| scalp | Bisector, solid | 71.9 (68.1) | 85.9 (84.1) | 90 (90) | 93.1 (84.1) | neither 2893.1, line climb 1687.9, seal 14.1 |
| scalp | Field | 28.5 (29.6) | 44.1 (64.4) | 70.3 (80) | 9.3 (25.3) | line climb 301.7, neither 125, seal 10 |
| test_bolus_standard | Loft | 7.6 (7) | 14.8 (15.2) | 24.2 (49.4) | 0 (0.1) |  |
| test_bolus_standard | Sweep | 18.5 (19) | 26.7 (35.4) | 68.3 (84.4) | 0.3 (1.3) | neither 15 |
| test_bolus_standard | Bisector | 14.7 (14.9) | 27.3 (29.5) | 76.6 (84.7) | 3.3 (4.5) | neither 187.8, seal 0.1 |
| test_bolus_standard | Bisector, solid | 14.7 (14.9) | 27.3 (29.5) | 76.6 (84.7) | 3.3 (4.5) | neither 187.8, seal 0.1 |
| test_bolus_standard | Field | 6.3 (14.3) | 12.4 (31.3) | 31.4 (48.6) | 0 (0) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Loft | 1.5 / 24.5 / 45.2 | 1.2 / 8.1 / 27.3 |
| chin | Sweep | 6.7 / 49.9 / 49.9 | 4 / 25.5 / 36.8 |
| chin | Bisector | 2.2 / 25.6 / 88.8 | 2.8 / 32.4 / 118.1 |
| chin | Bisector, solid | 2.2 / 25.6 / 88.8 | 2.8 / 32.4 / 118.1 |
| chin | Field | 1.6 / 30.7 / 65.5 | 1.8 / 35.4 / 61.2 |
| ear | Loft | 1.2 / 12 / 19.7 | 0.3 / 2.2 / 16 |
| ear | Sweep | 2 / 30.9 / 40.1 | 0.8 / 16.5 / 16.5 |
| ear | Bisector | 3.1 / 37 / 65.7 | 3.2 / 16.4 / 37.9 |
| ear | Bisector, solid | 3.1 / 37 / 65.7 | 3.2 / 16.4 / 37.9 |
| ear | Field | 0.4 / 23.1 / 38.9 | 0.4 / 23.3 / 35.5 |
| eye | Loft | 2.5 / 24.2 / 27 | 1.1 / 6.6 / 9.2 |
| eye | Sweep | 4.4 / 68.9 / 68.9 | 6.1 / 9.3 / 9.3 |
| eye | Bisector | 2.9 / 19.4 / 49.1 | 2.8 / 13 / 26.5 |
| eye | Bisector, solid | 2.9 / 19.4 / 49.1 | 2.8 / 13 / 26.5 |
| eye | Field | 1.2 / 21.2 / 40.8 | 1.4 / 29.9 / 55.2 |
| larynx_large | Loft | 3.8 / 61.6 / 177.8 | 4.7 / 63.5 / 178.7 |
| larynx_large | Sweep | 3 / 82.7 / 158.6 | 6.4 / 119.6 / 166.2 |
| larynx_large | Bisector | 3.1 / 39.5 / 123.8 | 2.8 / 41.3 / 140.3 |
| larynx_large | Bisector, solid | 3.1 / 39.5 / 123.8 | 2.8 / 41.3 / 140.3 |
| larynx_large | Field | 1.2 / 36.9 / 118.3 | 1.3 / 39.4 / 124.7 |
| larynx_small | Loft | 1.3 / 14.2 / 52.7 | 1 / 73.9 / 81.1 |
| larynx_small | Sweep | 6.6 / 34 / 46.7 | 10.9 / 75.1 / 81.1 |
| larynx_small | Bisector | 2.6 / 45.2 / 126.4 | 2.7 / 38.2 / 140.9 |
| larynx_small | Bisector, solid | 2.6 / 45.2 / 126.4 | 2.7 / 38.2 / 140.9 |
| larynx_small | Field | 1.1 / 29.2 / 59 | 1.5 / 47.5 / 107.6 |
| nose | Loft | 3.2 / 14.9 / 16.1 | 1.4 / 3.4 / 3.5 |
| nose | Sweep | 3.8 / 8.6 / 8.6 | 0.5 / 1.5 / 1.5 |
| nose | Bisector | 2.6 / 36.1 / 46.4 | 2.3 / 16.2 / 26.9 |
| nose | Bisector, solid | 2.6 / 36.1 / 46.4 | 2.3 / 16.2 / 26.9 |
| nose | Field | 1.1 / 17.1 / 22.9 | 1.5 / 23.1 / 40 |
| scalp | Loft | 1.2 / 6.4 / 41.1 | 0.8 / 3.2 / 3.6 |
| scalp | Sweep | 1.8 / 7.1 / 8.8 | 1.3 / 5.5 / 6 |
| scalp | Bisector | 2.7 / 20.1 / 73.1 | 2.3 / 21.7 / 62.1 |
| scalp | Bisector, solid | 2.7 / 20.1 / 73.1 | 2.3 / 21.7 / 62.1 |
| scalp | Field | 0.7 / 20.9 / 53.1 | 0.8 / 37.9 / 77 |
| test_bolus_standard | Loft | 0.6 / 6.7 / 10.3 | 0.2 / 0.8 / 1.3 |
| test_bolus_standard | Sweep | 1.6 / 14.6 / 71.5 | 0.5 / 5.1 / 7.9 |
| test_bolus_standard | Bisector | 1.7 / 31.3 / 87.2 | 1.2 / 11.3 / 56.5 |
| test_bolus_standard | Bisector, solid | 1.7 / 31.3 / 87.2 | 1.2 / 11.3 / 56.5 |
| test_bolus_standard | Field | 0.3 / 8.9 / 27.8 | 0.3 / 9.3 / 34 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | 2 (55.5 / 44.4) | 2 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.5 / 44.4 |
| chin | Sweep | 2 (52.4 / 47.5) | 0 → 0 | yes | 1 | 0 | yes | 0 | yes | 16.6 | 5.3 | 3.8 | REFUSE | refused: Split.SealBreached |
| chin | Bisector | 2 (51.7 / 48.2) | 0 → 0 | yes | n/a | 12 | NO | 0 | yes | 309.6 | 36 | 95.4 | REFUSE | refused: Split.CutterNotSolid |
| chin | Bisector, solid | 2 (51.7 / 48.3) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 309.6 | 36 | 109.9 | WARN | split 51.7 / 48.3, 2 warning(s) |
| chin | Field | 2 (55.1 / 44.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.1 / 44.8 |
| ear | Loft | 2 (56.1 / 43.7) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.7 |
| ear | Sweep | 2 (54.9 / 44.9) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 54.9 / 44.9 |
| ear | Bisector | 2 (55.5 / 44.3) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterNotSolid |
| ear | Bisector, solid | 2 (55.6 / 44.4) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.6 / 44.4 |
| ear | Field | 2 (56.1 / 43.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.7 |
| eye | Loft | 2 (53.5 / 46.2) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.5 / 46.2 |
| eye | Sweep | 2 (53.4 / 46.3) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.4 / 46.3 |
| eye | Bisector | 2 (54.4 / 45.3) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 97.2 | 12.3 | 46.1 | REFUSE | refused: Split.CutterNotSolid |
| eye | Bisector, solid | 2 (54.6 / 45.4) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 97.2 | 12.3 | 54.8 | WARN | split 54.6 / 45.4, 2 warning(s) |
| eye | Field | 2 (51.9 / 47.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51.9 / 47.8 |
| larynx_large | Loft | 1 (99.6) | 54 → 54 | yes | 0 | 3775 | yes | -0.39 | yes | 7438.1 | 8893.3 | fewer than two pieces | REFUSE | refused: Split.CutterCrossesItself |
| larynx_large | Sweep | 1 (99.9) | 0 → 0 | yes | 21 | 1208 | yes | -0.39 | yes | 1919.7 | 311.8 | fewer than two pieces | REFUSE | refused: Split.SealBreached |
| larynx_large | Bisector | 2 (57.3 / 42.6) | 0 → 0 | yes | n/a | 78 | NO | 0 | yes | 2175.5 | 298.5 | 2156.4 | REFUSE | refused: Split.CutterNotSolid |
| larynx_large | Bisector, solid | 2 (57.3 / 42.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 2175.5 | 298.5 | 2322.7 | WARN | split 57.3 / 42.7, 2 warning(s) |
| larynx_large | Field | 2 (60 / 39.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 60 / 39.9 |
| larynx_small | Loft | 2 (52.8 / 46.9) | 2 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.8 / 46.9 |
| larynx_small | Sweep | 2 (57.9 / 41.9) | 0 → 0 | yes | 22 | 72 | yes | 0 | yes | 440.7 | 48.3 | 433.1 | REFUSE | refused: Split.SealBreached |
| larynx_small | Bisector | 2 (57 / 42.7) | 0 → 0 | yes | n/a | 169 | yes | 0 | yes | 984.3 | 157 | 780 | REFUSE | refused: Split.CutterCrossesItself |
| larynx_small | Bisector, solid | 2 (57.2 / 42.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 984.3 | 157 | 839.9 | WARN | split 57.2 / 42.9, 2 warning(s) |
| larynx_small | Field | 2 (52.9 / 46.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.9 / 46.9 |
| nose | Loft | 2 (56.7 / 43.2) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.7 / 43.2 |
| nose | Sweep | 2 (58.2 / 41.7) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 58.2 / 41.7 |
| nose | Bisector | 2 (57.4 / 42.5) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterNotSolid |
| nose | Bisector, solid | 2 (57.5 / 42.5) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 57.5 / 42.5 |
| nose | Field | 2 (56.7 / 43.2) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.7 / 43.2 |
| scalp | Loft | 2 (62.3 / 37.6) | 2 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 62.3 / 37.6 |
| scalp | Sweep | 2 (50.5 / 49.4) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.5 / 49.4 |
| scalp | Bisector | 2 (50.7 / 49.2) | 0 → 0 | yes | n/a | 24 | NO | 0 | yes | 337.1 | 38 | 37.1 | REFUSE | refused: Split.CutterNotSolid |
| scalp | Bisector, solid | 2 (50.7 / 49.3) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 337.1 | 38 | 53.2 | WARN | split 50.7 / 49.3, 2 warning(s) |
| scalp | Field | 2 (61.5 / 38.4) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 61.5 / 38.4 |
| test_bolus_standard | Loft | 2 (52.7 / 47.1) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.7 / 47.1 |
| test_bolus_standard | Sweep | 2 (56.6 / 43.3) | 0 → 0 | yes | 0 | 71 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterCrossesItself |
| test_bolus_standard | Bisector | 2 (52.9 / 47) | 0 → 0 | yes | n/a | 33 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterCrossesItself |
| test_bolus_standard | Bisector, solid | 2 (53 / 47) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53 / 47 |
| test_bolus_standard | Field | 2 (53 / 46.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53 / 46.9 |

## Quality verdict (proposed thresholds)

A split can pass every gate above and still be a mould nobody would cast in. This is the other question: is the
land round the cavity wide enough, is the line clean, is the mating face smooth, did the cut leave anything thin.
It is asked of the finished halves of the two parting meshes the app would use. The land comes first because it
is what makes a mould look thin: it is the mould's own wall seen across the mating face, so it is set by the wall
the mould was built with, given beside it, and no parting mesh can widen it. The word is `clean` or the list of
what is wrong; a figure in **bold** is past its threshold. The thresholds are proposals and no gate reads them.
Thin is a proportion: a wall is thin or thick for the size of the piece it is on, so the three figures that say
whether a mould looks thin are given against a longest side, with the millimetres beside them.
A half is thin for its size if its thinnest section is under 4% of its own longest side; a land is narrow
under 4% of the mould's longest side along a tenth of the line, or under 2.5 mm whatever the size; a half would
tip if, stood on the better of the mould's two flat ends, it falls over at a tilt of under 10°, or has nothing
flat to stand on. Those three numbers are placeholders until a wall has been chosen from the wall ladder. A traced line is noisy past
0.2 mm RMS wobble or 5 sharp turns per 100 mm; the line as cut is off the line past 3 mm from the traced one;
a half has a sharp lip if it meets its cavity at under 30° along more than 10% of that edge;
a mating face is rough past 0.1 mm at its worst hundredth or 0.2 mm RMS over its roughest 2 mm; a split has a thin flap with
more than 25 mm² under 1 mm thick that the cut made, and a hole if the mating face of either half has any
ring of edge beside its rim and its cavity that the mould's own channels do not account for; a half has a knife
edge if, where its mating face runs out of the mould, 2 mm or more of that edge in one stretch is under 45° inside
the half, and is a wedge if it has under 0.33 of one flat end of the mould for what it has of the other, which
no wall cures: both come of the halves pulling apart at a slant to the way the mould was carried up;
a line is curved if it lies more than 5 mm (RMS)
from the plane that fits it best, which is the shape of the body and of where the line was traced, so every
split through that line curves as much and only a different line would not; a
face is curved if it leaves the line's own range of heights by more than 2 mm or lies more than 1 mm (RMS)
further from flat than its line does, which is bending the line did not ask for. Every figure is defined
under Quality below, and drawn in `<body>-halves.jpg`, `<body>-standing.jpg` and `<body>-halves-detail.jpg`.

| body | sweep | mould wall / base mm (wall as % of the mould's longest side) | thinnest section of the thinner half: % of its longest side (mm) | land: p10 as % of the mould's longest side; p10 / median mm (% of line under 2 mm) | standing, the worse half: tips at ° (height ÷ narrowest footprint) | traced line: wobble RMS mm, sharp turns per 100 mm | line as cut: wobble RMS mm, furthest off the traced mm | lip under 30°, % of the worse half's edge | mating face: p99 mm, roughest 2 mm patch RMS mm | under 1 mm made by the cut, mm² (largest patch mm², its median mm) | holes through the mating face (nearest to the cavity mm) | knife edge, the worse half: sharpest ° ; under 45° mm (% of the exit curve) | wedge: pull off square °; thin end ÷ thick end, upper / lower | curving: line off flat RMS mm; face past the line: overshoot mm, off flat RMS face − line mm | quality |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | 2 / 2 (2.1%) | **1.1** (1.09) | **2.8**; 2.7 / 4.8 (1.7) | 27 (2) | **0.24**, 3.8 | 0.29, **3.3** | **17** | **0.10**, 0.15 | **1484** (603, 0.49) | 0 | 13; **112** (36) | 34; **0.00** / **0.00** | **8.8**; 0.1, -1.5 | thin for its size, narrow land, noisy line, off the line, sharp lip, rough, thin flap, knife edge, wedge, curved line |
| chin | Field | 2 / 2 (2.1%) | **0.8** (0.76) | **3.5**; 3.4 / 5.6 (1) | 27 (2) | **0.24**, 3.8 | 0.25, 1.6 | **24** | **0.15**, 0.19 | **2136** (855, 0.39) | **1** (1.0) | 12; **139** (45) | 26; **0.00** / **0.00** | **8.8**; 1.4, -0.6 | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, hole, knife edge, wedge, curved line |
| ear | Loft | 2 / 2 (2.4%) | **2.4** (2.01) | **2.6**; 2.2 / 4.5 (6.5) | **7** (6.9) | **0.25**, **7.3** | 0.27, 0.3 | 0 | 0.04, 0.05 | **96** (85, 0.48) | 0 | 30; **32** (11) | 3; 0.58 / 0.57 | 1.8; 0.1, 0.2 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge |
| ear | Field | 2 / 2 (2.4%) | **2.4** (2) | **2.5**; 2.1 / 4.5 (7.3) | **7** (6.9) | **0.25**, **7.3** | 0.27, 0.5 | 0 | 0.09, 0.16 | **96** (84, 0.35) | 0 | 31; **41** (14) | 3; 0.56 / 0.56 | 1.8; 0.3, 0.1 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge |
| eye | Loft | 2 / 2 (3.2%) | **2.8** (1.72) | **3.7**; 2.3 / 5.2 (4.6) | **9** (3.7) | **0.29**, **5.2** | 0.33, 2.7 | 9 | 0.07, 0.06 | **189** (52, 0.46) | 0 | 42; **7** (3) | 7; 0.68 / 0.76 | 3.5; 0.1, -0.1 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge |
| eye | Field | 2 / 2 (3.2%) | **2.1** (1.31) | **3.8**; 2.4 / 5.6 (4.6) | **6** (6.3) | **0.29**, **5.2** | 0.31, 1.3 | 4 | **0.12**, 0.13 | **241** (58, 0.71) | 0 | 42; **11** (5) | 0; 0.85 / 0.97 | 3.5; 0.0, -0.6 | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge |
| larynx_large | Loft | 2 / 2 (0.9%) | - | - | - | - | - | - | - | - | - | - | - | - | not measured: 1 piece(s) |
| larynx_large | Field | 2 / 2 (0.9%) | **1.0** (2.34) | **1.4**; 3.2 / 9.3 (0.1) | 33 (1.4) | **0.28**, **6.2** | 0.33, **6.0** | 5 | **0.17**, **0.29** | **1857** (583, 0.35) | 0 | 20; **53** (8) | 22; **0.28** / **0.23** | **21.4**; 0.9, **1.7** | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, wedge, curved line, curved face |
| larynx_small | Loft | 2 / 2 (2.1%) | **2.5** (2.38) | **3.3**; 3.1 / 9.0 (0) | 17 (3.1) | **0.28**, **8.2** | 0.29, **6.2** | 3 | **0.13**, 0.18 | **421** (150, 0.52) | 0 | 14; **31** (7) | 0; 0.82 / 0.94 | **12.1**; 0.0, -1.8 | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, curved line |
| larynx_small | Field | 2 / 2 (2.1%) | **2.3** (2.21) | **3.2**; 3.0 / 7.8 (0) | 17 (3.5) | **0.28**, **8.2** | 0.27, 1.7 | 7 | **0.16**, **0.21** | **419** (121, 0.31) | 0 | 20; **23** (6) | 4; 0.74 / 0.87 | **12.1**; 1.6, -1.6 | thin for its size, narrow land, noisy line, rough, thin flap, knife edge, curved line |
| nose | Loft | 2 / 2 (3.6%) | **3.5** (1.94) | **3.4**; 1.9 / 2.6 (22.5) | **2** (5.6) | **0.24**, **6.5** | 0.23, 0.3 | 0 | 0.04, 0.04 | **27** (13, 0.4) | 0 | 44; **4** (2) | 3; 0.51 / 0.94 | 4.1; 0.1, -0.9 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge |
| nose | Field | 2 / 2 (3.6%) | **3.4** (1.92) | **3.6**; 2.0 / 2.5 (7.7) | **3** (5.4) | **0.24**, **6.5** | 0.23, 0.6 | 0 | 0.08, 0.07 | **37** (14, 0.35) | 0 | 47; 1 (1) | 3; 0.52 / 0.93 | 4.1; 0.0, -1.1 | thin for its size, narrow land, would tip, noisy line, thin flap |
| scalp | Loft | 2 / 2 (1.3%) | **1.3** (1.96) | **1.9**; 2.9 / 6.3 (0) | 15 (2.1) | 0.12, 0.4 | 0.14, 2.3 | **27** | 0.03, 0.09 | **1426** (1140, 0.24) | 0 | 49; 0 (0) | 14; 0.66 / 0.52 | **17.1**; 0.1, -4.2 | thin for its size, narrow land, sharp lip, thin flap, curved line |
| scalp | Field | 2 / 2 (1.3%) | **1.3** (1.97) | **1.8**; 2.7 / 6.5 (0) | 14 (2.1) | 0.12, 0.4 | 0.13, 1.2 | 2 | **0.12**, 0.13 | **750** (451, 0.18) | **1** (2.8) | 9; **17** (3) | 4; 0.77 / 0.58 | **17.1**; 1.0, -4.3 | thin for its size, narrow land, rough, thin flap, hole, knife edge, curved line |
| test_bolus_standard | Loft | 2 / 2 (1.4%) | **1.6** (2.23) | **2.3**; 3.2 / 9.1 (1.2) | **4** (8.1) | 0.17, 3.2 | 0.14, 0.2 | 0 | 0.02, 0.03 | **81** (27, 0.53) | 0 | 40; **4** (1) | 1; 0.81 / 0.93 | 3.7; 0.1, -0.8 | thin for its size, narrow land, would tip, thin flap, knife edge |
| test_bolus_standard | Field | 2 / 2 (1.4%) | **1.6** (2.24) | **2.3**; 3.2 / 9.1 (1) | **3** (8.8) | 0.17, 3.2 | 0.14, 0.3 | 0 | 0.04, 0.09 | **68** (47, 0.39) | 0 | 44; **11** (2) | 1; 0.83 / 0.94 | 3.7; 0.2, -1.2 | thin for its size, narrow land, would tip, thin flap, knife edge |

## Height field: where the body is really parted

Every other sweep's flange starts at the traced line, so it parts the body on it. A height field parts the body
where its surface meets the skin, which is the traced line only where the surface was held to it. The rim wall
is the strip between the rim's two creases, about a millimetre wide; the traced line's own figure beside it is
what the test makes of a line known to be in the wall.

| body | slope limit ° | held to the line (within mm) | cell mm | parted along mm (traced mm) | off the traced line: mean / p90 / max mm | % of its length past 1 mm | % past 3 mm | % outside the rim wall (the traced line by the same test) |
|---|---|---|---|---|---|---|---|---|
| chin | 90 | yes (its range in a cell) | 1 | 301 (291) | 0.21 / 0.45 / 2 | 2.9 | 0 | 8.7 (4.5) |
| ear | 90 | yes (its range in a cell) | 1 | 265 (260) | 0.1 / 0.21 / 1 | 0 | 0 | 15.1 (8.9) |
| eye | 90 | yes (its range in a cell) | 1 | 176 (174) | 0.15 / 0.3 / 1 | 0 | 0 | 17.2 (14.6) |
| larynx_large | 90 | yes (its range in a cell) | 1 | 1027 (964) | 0.78 / 3.05 / 6 | 20.2 | 10.3 | 5.2 (3.4) |
| larynx_small | 90 | yes (its range in a cell) | 1 | 511 (489) | 0.34 / 0.88 / 2.2 | 7.1 | 0 | 62.2 (57.5) |
| nose | 90 | yes (its range in a cell) | 1 | 170 (169) | 0.19 / 0.41 / 0.6 | 0 | 0 | 6.5 (6) |
| scalp | 90 | yes (its range in a cell) | 1 | 504 (500) | 0.17 / 0.35 / 1.5 | 0.7 | 0 | 11.2 (11.1) |
| test_bolus_standard | 90 | yes (its range in a cell) | 1 | 414 (413) | 0.06 / 0.12 / 0.3 | 0 | 0 | 14.5 (14.5) |

## Height field: the axis it is built on, and the line along it

A height field through the line is at least as steep as the line climbs, and cannot follow two stretches of
line that lie one over the other. Both are the line seen along the axis, so this is the floor under the sweep.

| body | axis chosen for | off the line's fitted normal ° | footprint crossings (one loop over another) | line past 45° mm | steepest climb ° | height range mm | least skin held wrong over this axis, % of body |
|---|---|---|---|---|---|---|---|
| chin | the line's plane | 0 | 0 (0) | 17.8 | 75.7 | 29.8 | 0.2 |
| ear | the line's plane | 0 | 0 (0) | 0 | 18.3 | 6.7 | 0 |
| eye | the line's plane | 0 | 0 (0) | 3.4 | 52 | 12.2 | 0.1 |
| larynx_large | the line's plane | 0 | 8 (0) | 205.2 | 84.5 | 84.9 | 2 |
| larynx_small | the line's plane | 0 | 0 (0) | 96.2 | 72.6 | 42.9 | 0.3 |
| nose | the line's plane | 0 | 0 (0) | 0 | 40.5 | 14.2 | 0.1 |
| scalp | the line's plane | 0 | 0 (0) | 76.8 | 58.7 | 54.6 | 0 |
| test_bolus_standard | the line's plane | 0 | 0 (0) | 0 | 23.8 | 12.9 | 0.1 |

## Cavity: the body's own skin a half holds the wrong way round

Skin facing down the axis in the half that lifts off up it, or up in the half that comes away down: the cast has
to be flexed out of it whatever the flange does. The last column is the least any height field over this axis
could leave, so the part of the figure that belongs to the body and the axis rather than to the split.

| body | sweep | body skin mm² | held, upper / lower half mm² | % of body | held past 10° mm² | % of body | least possible over this axis mm² (% of body), past 10° mm² (%) |
|---|---|---|---|---|---|---|---|
| chin | Loft | 13313 | 161 / 543 | 5.3 | 653 | 4.9 | 8 (0.1), 5 (0) |
| chin | Sweep | 13313 | 161 / 614 | 5.8 | 724 | 5.4 | 8 (0.1), 5 (0) |
| chin | Bisector | 13313 | 172 / 613 | 5.9 | 728 | 5.5 | 8 (0.1), 5 (0) |
| chin | Bisector, solid | 13313 | 172 / 606 | 5.8 | 720 | 5.4 | 8 (0.1), 5 (0) |
| chin | Field | 13313 | 169 / 593 | 5.7 | 706 | 5.3 | 8 (0.1), 5 (0) |
| ear | Loft | 11035 | 132 / 145 | 2.5 | 97 | 0.9 | 5 (0), 5 (0) |
| ear | Sweep | 11035 | 132 / 146 | 2.5 | 97 | 0.9 | 5 (0), 5 (0) |
| ear | Bisector | 11035 | 132 / 146 | 2.5 | 97 | 0.9 | 5 (0), 5 (0) |
| ear | Bisector, solid | 11035 | 150 / 141 | 2.6 | 99 | 0.9 | 5 (0), 5 (0) |
| ear | Field | 11035 | 142 / 148 | 2.6 | 100 | 0.9 | 5 (0), 5 (0) |
| eye | Loft | 4711 | 91 / 168 | 5.5 | 137 | 2.9 | 0 (0), 0 (0) |
| eye | Sweep | 4711 | 127 / 170 | 6.3 | 174 | 3.7 | 0 (0), 0 (0) |
| eye | Bisector | 4711 | 144 / 191 | 7.1 | 210 | 4.5 | 0 (0), 0 (0) |
| eye | Bisector, solid | 4711 | 148 / 190 | 7.2 | 213 | 4.5 | 0 (0), 0 (0) |
| eye | Field | 4711 | 134 / 191 | 6.9 | 199 | 4.2 | 0 (0), 0 (0) |
| larynx_large | Loft | - | not two halves | - | - | - | 659 (1.5), 250 (0.6) |
| larynx_large | Sweep | - | not two halves | - | - | - | 659 (1.5), 250 (0.6) |
| larynx_large | Bisector | 44343 | 2416 / 1903 | 9.7 | 3495 | 7.9 | 659 (1.5), 250 (0.6) |
| larynx_large | Bisector, solid | 44343 | 2426 / 1894 | 9.7 | 3498 | 7.9 | 659 (1.5), 250 (0.6) |
| larynx_large | Field | 44343 | 2270 / 1719 | 9 | 3190 | 7.2 | 659 (1.5), 250 (0.6) |
| larynx_small | Loft | 13617 | 494 / 215 | 5.2 | 422 | 3.1 | 18 (0.1), 5 (0) |
| larynx_small | Sweep | 13617 | 850 / 171 | 7.5 | 729 | 5.4 | 18 (0.1), 5 (0) |
| larynx_small | Bisector | 13617 | 806 / 158 | 7.1 | 622 | 4.6 | 18 (0.1), 5 (0) |
| larynx_small | Bisector, solid | 13617 | 826 / 156 | 7.2 | 627 | 4.6 | 18 (0.1), 5 (0) |
| larynx_small | Field | 13617 | 684 / 169 | 6.3 | 512 | 3.8 | 18 (0.1), 5 (0) |
| nose | Loft | 5950 | 35 / 105 | 2.4 | 38 | 0.6 | 4 (0.1), 0 (0) |
| nose | Sweep | 5950 | 35 / 107 | 2.4 | 39 | 0.7 | 4 (0.1), 0 (0) |
| nose | Bisector | 5950 | 35 / 106 | 2.4 | 39 | 0.7 | 4 (0.1), 0 (0) |
| nose | Bisector, solid | 5950 | 31 / 99 | 2.2 | 36 | 0.6 | 4 (0.1), 0 (0) |
| nose | Field | 5950 | 22 / 99 | 2 | 35 | 0.6 | 4 (0.1), 0 (0) |
| scalp | Loft | 41998 | 1188 / 1 | 2.8 | 1078 | 2.6 | 27 (0.1), 0 (0) |
| scalp | Sweep | 41998 | 1253 / 1 | 3 | 1144 | 2.7 | 27 (0.1), 0 (0) |
| scalp | Bisector | 41998 | 1225 / 1 | 2.9 | 1082 | 2.6 | 27 (0.1), 0 (0) |
| scalp | Bisector, solid | 41998 | 1239 / 1 | 3 | 1097 | 2.6 | 27 (0.1), 0 (0) |
| scalp | Field | 41998 | 1146 / 1 | 2.7 | 1004 | 2.4 | 27 (0.1), 0 (0) |
| test_bolus_standard | Loft | 32727 | 579 / 620 | 3.7 | 381 | 1.2 | 39 (0.1), 0 (0) |
| test_bolus_standard | Sweep | 32727 | 576 / 624 | 3.7 | 381 | 1.2 | 39 (0.1), 0 (0) |
| test_bolus_standard | Bisector | 32727 | 579 / 639 | 3.7 | 402 | 1.2 | 39 (0.1), 0 (0) |
| test_bolus_standard | Bisector, solid | 32727 | 580 / 637 | 3.7 | 399 | 1.2 | 39 (0.1), 0 (0) |
| test_bolus_standard | Field | 32727 | 583 / 633 | 3.7 | 394 | 1.2 | 39 (0.1), 0 (0) |

## Where the verdict and what Apply returns disagree, and why each fails

- **chin / Sweep** - REFUSE: seal breached; flange doubles back; halves foul when pulled. Apply: refused: Split.SealBreached. Best other direction leaves 0 mm² facing away, 23.3° off the axis.
- **chin / Bisector** - REFUSE: cutter crosses itself; cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 267.5 mm² facing away, 8.3° off the axis.
- **chin / Bisector, solid** - WARN: flange doubles back; halves foul when pulled. Apply: split 51.7 / 48.3, 2 warning(s). Best other direction leaves 267.5 mm² facing away, 8.3° off the axis.
- **ear / Bisector** - REFUSE: cutter not a clean solid. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **eye / Bisector** - REFUSE: cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 18.7° off the axis.
- **eye / Bisector, solid** - WARN: flange doubles back; halves foul when pulled. Apply: split 54.6 / 45.4, 2 warning(s). Best other direction leaves 0 mm² facing away, 18.7° off the axis.
- **larynx_large / Loft** - REFUSE: 1 piece(s); specks; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 5972.2 mm² facing away, 26.1° off the axis.
- **larynx_large / Sweep** - REFUSE: 1 piece(s); seal breached; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.SealBreached. Best other direction leaves 1182 mm² facing away, 43.9° off the axis.
- **larynx_large / Bisector** - REFUSE: cutter crosses itself; cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 1201.8 mm² facing away, 47.7° off the axis.
- **larynx_large / Bisector, solid** - WARN: flange doubles back; halves foul when pulled. Apply: split 57.3 / 42.7, 2 warning(s). Best other direction leaves 1201.8 mm² facing away, 47.7° off the axis.
- **larynx_small / Sweep** - REFUSE: seal breached; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.SealBreached. Best other direction leaves 265.9 mm² facing away, 18.5° off the axis.
- **larynx_small / Bisector** - REFUSE: cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 597.2 mm² facing away, 30.2° off the axis.
- **larynx_small / Bisector, solid** - WARN: flange doubles back; halves foul when pulled. Apply: split 57.2 / 42.9, 2 warning(s). Best other direction leaves 597.2 mm² facing away, 30.2° off the axis.
- **nose / Bisector** - REFUSE: cutter not a clean solid. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **scalp / Bisector** - REFUSE: cutter crosses itself; cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 188.8 mm² facing away, 43.5° off the axis.
- **scalp / Bisector, solid** - WARN: flange doubles back; halves foul when pulled. Apply: split 50.7 / 49.3, 2 warning(s). Best other direction leaves 188.8 mm² facing away, 43.5° off the axis.
- **test_bolus_standard / Sweep** - REFUSE: cutter crosses itself. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **test_bolus_standard / Bisector** - REFUSE: cutter crosses itself. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 0 mm² facing away, 0.9° off the axis.

## Quality

What each figure is. All of it is measured on the finished halves, not on the parting mesh, so it is what a
person holding the two halves would see. A half's faces are sorted four ways: **mating face**, anything further
than 0.01 mm from the uncut mould's surface or facing against it, so made by the cut; **cavity**, a face lying on a face of the uncut
mould whose three corners are within 1 mm of the body; **outer wall**, a face of the uncut mould within 1 mm of
the mould's shell and facing the way the shell does there (the shell is the mould before the body and its pouring
and vent channels were taken out, built again from the fixture's mould definition); **channel**, the rest.
Samples are spread evenly over the faces, one every 0.25 mm² on the mating face and one every 1 mm² elsewhere, so
every area below is a count of samples and good to about that grain.

- **Line noise.** The line is walked in 0.5 mm steps and low-passed along its own length with a Gaussian of
  σ = 2.5 mm, which takes out anything shorter than about 10 mm and leaves the shape. *Wobble* is how far each
  step lies from the smoothed line: RMS, 95th percentile, furthest. An honest corner of the body costs under a
  millimetre once and nothing along the rest, so it moves the furthest figure and hardly the RMS. A *sharp turn*
  is a place where two 2 mm chords either side of a point meet at more than 20°, counted once a peak and given
  per 100 mm of line. *Zigzag* is turning that is undone again within 10 mm, in degrees per 100 mm: the sum of the
  turn angles in each 10 mm window less the turn the window makes as a whole. A smooth bend scores none however
  tight; a line stepping from side to side scores all of it. *Turning* is the plain sum, for scale.
- **Line as cut.** The same figures for the edge where the mating face meets the cavity, which is the parting line
  the mould really has, and how far that edge lies from the traced line. Pieces of edge shorter than 10 mm are
  counted as fragments and left out of the noise. The *lip angle* is the angle the half's own material makes
  along that edge, between its mating face and its cavity, by length of edge: 90° is a square shoulder, a few
  degrees is a feather that will not print and will not last. The two halves' angles at one place add to about
  a half turn, so a sharp lip on one half means the line sits off the body's outline as the cut sees it.
- **Roughness.** Each sample of the mating face is compared with a smooth surface fitted to the samples round it:
  a quadric, weighted by a Gaussian of σ = 1.5 mm out to 3.75 mm, the sample itself left out. The departure is
  measured square to the fitted surface: RMS, 99th percentile, furthest. Ripples, steps and creases shorter than a
  few millimetres show; a face that is smooth but curved does not. *Roughest patch* is the largest RMS over any
  2 mm of face. *Along the axis* is the same departure measured up and down the parting axis instead.
- **Thin parts.** From every sample a ray goes straight into the half to the next face of the same half. A sample
  is thin if that is under 1 mm (or 2 mm) and the face it reaches is back to back with the one it left, within
  60°, so the inside of a square edge does not count. It is *made by the cut* if either end of the ray is on the
  mating face, and it is sorted by what the mating face is thin against: the *cavity* (a lip along the parting
  line, where the mating face meets the body's skin at a shallow angle), the *outer wall* (a feather where the
  mating face runs out of the mould, or a sheet where it runs along close under the mould's top or base, which is
  the mould's wall again), a *channel*, or *more mating face* (a flap between two sheets of the cut). The same is
  done to the uncut mould, which is the thinness the mould had before anybody split it.
  Thin samples made by the cut within 1.5 mm of one another are one patch; patches under 2 mm² are dropped; the
  largest is given with its median thickness and where it is.
- **Holes.** A patch of mating face has a rim, where it runs out of the mould, and an edge on the cavity. Any
  other closed ring of edge where it stops against the outer wall is a hole through the half: the cut came out
  through the far side of it. Counted, with the length of rim and how near the nearest comes to the cavity's
  edge, which is how much mould is left between the casting and the open air. A ring that is mostly channel is a
  channel coming up through the land; the mould was given that, and it is counted apart.
- **Land.** From every millimetre of the traced line, the straight distance to the nearest edge where the patch of
  mating face it sits on meets the outer wall. This is the mould's own wall as the parting sees it: a mould is an
  outline grown by its wall and given a base and a top, so the land is about the wall where the line runs along
  the side of the body and about the base or the top where it runs over one end, and wider only where the mating
  face crosses it at a slant. A channel is not outer wall, so the land beside a channel is measured past it to
  the outside. *Enclosed* is line whose patch never reaches the outside (the web across a hole through the
  body); *off the face* is line with no mating face within 3 mm of it, which is what a channel's mouth leaves.
- **Thin for its size.** A wall is thin or thick for the size of the piece it is part of: two millimetres is a
  tenth of a small mould's thickness and a hundredth of a large one's length. Three figures are proportions, each
  with its millimetres beside it. The *wall* the mould was built with, as a share of the mould's longest side (and
  of the body's, which is what `FABOLUS_SCORECARD_WALL=5%` sets; `5%+8` is that and 8 mm more). The *land*, as a share of the mould's longest
  side. And each half's *thinnest section* as a share of that half's own longest side: the thickness, measured as
  the thin parts are, that a twentieth of the half's wall by area is thinner than, with the middle of the largest
  stretch of wall at or under it. The very least thickness of a half is always a feather edge and says nothing
  of the piece; a twentieth is enough wall to be the thing a person sees. Beside it, the thickness half the wall
  is under.
- **Standing.** A mould is an outline carried straight up, so it has two flat ends: the planes of its least and
  greatest z. Each half is stood on each in turn. It rests on the part of its surface lying in that plane (within
  0.02 mm), and what holds it up is the convex hull of that part. The *tipping angle* is the least tilt, about any
  edge of the hull, that carries the half's centre of mass past that edge: the angle whose tangent is the
  distance from the centre of mass, seen from above, to the nearest edge of the hull, over the height of the
  centre of mass above the plane. Zero means it is past the edge already and falls on its own. *Slenderness* is
  the half's height above the plane over the narrowest width of the hull. A half is reported on the end it
  stands on better, and flagged if neither end gives it a square millimetre to stand on. Uniform density is
  assumed, and nothing is said of how the piece would be printed: a slicer can lay a half on its back, and a brim
  holds a slender print down. This is the half as an object on a bench.
- **Knife edges.** The mating face leaves the mould along a curve, the *exit curve*: where it meets the side
  wall, the top or the base (a channel is not counted). Along it each half has an edge, and the figure is the
  angle of that edge inside the half's own material: 90° is a square shoulder, 20° is a blade that will not
  print cleanly and will not last. It is taken at every piece of the curve between the outer face that piece is
  an edge of and the lie of the mating face beside it, which is the mating face's normal averaged by area over
  every face of it within 1.5 mm, so one sliver left by the cut does not set it. Given: the smallest angle a
  millimetre of the curve is at or under; the length under 30°, under 45° and under 60°, and as a share of the
  curve; how much of the length under 45° is on the side wall and how much on the top or base; and the longest
  single stretch under 45°, with where it is. Pieces under 45° that share a corner are one stretch, and a stretch
  under 1 mm is not counted as one. A piece at 170° or more is no edge and is left out of the curve: it is a face
  of the outer wall the cut moved by more than a hundredth of a millimetre, lying flush with the wall beside it.
  The angle is of the edge itself. A half that tapers to a narrow flat, or to a point where three faces meet, can
  look as sharp as a blade and have no edge under 45°; the wedge figures below and the thinnest section are what
  say that. The two halves' angles at one place add to a half turn, so a blade on one half is a blunt edge on the
  other at the same place. A thicker wall does not take a knife edge away: the angle is how the mating face lies
  against the outside where it meets it, and more wall is more of the same slant, so the blade is longer.
  The back of a feather lies within a hundredth of a millimetre of the mould's own face; it is told from that
  face by facing the other way, and counted as mating face.
- **Wedge.** A mould is its outline carried straight up z. *Pull off square* is the angle between the parting
  axis and the plane square to that: at 0° the halves pull apart sideways and the mating face stands upright in
  the block; at 20° it leans 20°, runs through the block at a slant, and each half is thick at one end and thin
  at the other. *Thin end ÷ thick end* is, for each half, the area it has of the flat end of the mould it has
  less of over the area it has of the other: 1 is a half as thick at the top as at the base, 0.2 is a wedge.
  A half can be a wedge with no lean at all, where the line itself runs across the body at a slant.
- **Curving.** *Overshoot* is how far the mating face rises above the line's highest point plus how far it dips
  below its lowest, along the parting axis: a face stretched across its line has no need to leave the line's own
  range. *Off flat* is the RMS distance from the one plane that fits best, for the face and for the line; the
  difference is bending the line did not ask for. *Bend* is how far the face turns between two places 10 mm
  apart, mean and 90th percentile over every such pair, the face's direction at a place being that of a plane
  fitted to everything of it within 5 mm so that roughness is not counted as bending; beside it, the line's mean
  change of climb over 10 mm, which is the bending the line forces on any face through it. None of these says
  whether a bend is in a place that matters: a face that is flat everywhere but folds once beside the cavity
  scores well. None tells a face that has to bend, because the body does, from one that need not: the line's own
  off-flat figure is the shape of the body and of where the line was traced, and the split inherits it.

### The traced line

| body | loop | length mm | wobble RMS / p95 / max mm | worst wobble at | sharp turns (per 100 mm) | zigzag ° per 100 mm | turning ° per 100 mm | off flat RMS / max mm |
|---|---|---|---|---|---|---|---|---|
| chin | 0 | 291 | 0.236 / 0.56 / 0.99 | (-43.4, 17.5, -18.6) | 11 (3.8) | 119 | 386 | 8.8 / 16 |
| ear | 0 | 260 | 0.254 / 0.51 / 1.1 | (0.9, 27.9, 0.4) | 19 (7.3) | 278 | 488 | 1.8 / 4.1 |
| eye | 0 | 174 | 0.286 / 0.64 / 0.96 | (22.6, -6.1, -12.7) | 9 (5.2) | 160 | 503 | 3.5 / 7.1 |
| larynx_large | 0 | 852 | 0.274 / 0.58 / 1.12 | (46.3, -1.5, 24.9) | 51 (6) | 211 | 489 |  |
| ↳ | 1 | 112 | 0.349 / 0.73 / 0.92 | (18, -7.2, -46.8) | 9 (8) | 189 | 617 |  |
| ↳ | all | 964 | 0.284 / 0.6 / 1.12 | (46.3, -1.5, 24.9) | 60 (6.2) | 208 | 504 | 21.4 / 42.3 |
| larynx_small | 0 | 335 | 0.256 / 0.5 / 1.01 | (-32.4, -4.6, -6.2) | 24 (7.2) | 199 | 502 |  |
| ↳ | 1 | 155 | 0.316 / 0.59 / 0.88 | (4.4, 9, -23.7) | 16 (10.3) | 264 | 643 |  |
| ↳ | all | 489 | 0.276 / 0.52 / 1.01 | (-32.4, -4.6, -6.2) | 40 (8.2) | 220 | 546 | 12.1 / 26.4 |
| nose | 0 | 169 | 0.236 / 0.44 / 0.64 | (-19.8, 5.8, 13.3) | 11 (6.5) | 131 | 454 | 4.1 / 7.5 |
| scalp | 0 | 500 | 0.118 / 0.12 / 0.92 | (-72.7, -54.8, -24.1) | 2 (0.4) | 34 | 140 | 17.1 / 33.6 |
| test_bolus_standard | 0 | 413 | 0.167 / 0.36 / 0.66 | (32.1, 4.4, 59.5) | 13 (3.2) | 175 | 336 | 3.7 / 7.8 |

### The line as cut: the edge where the mating face meets the cavity

| body | sweep | half | length mm (pieces) | fragments (mm) | wobble RMS / p95 / max mm | sharp turns per 100 mm | zigzag ° per 100 mm | off the traced line: mean / max mm | furthest off at | lip angle: p10 / median ° | % of edge with a lip under 30° / 45° |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 305 (1) | 0 (0) | 0.270 / 0.64 / 1.42 | 4.9 | 231 | 0.26 / 3.2 | (45.9, 16.3, -20.7) | 78 / 106 | 1 / 3 |
| chin | Loft | lower | 314 (1) | 0 (0) | 0.291 / 0.73 / 1.37 | 5.1 | 359 | 0.3 / 3.3 | (46.2, 16.5, -20.2) | 20 / 74 | 17 / 25 |
| chin | Field | upper | 296 (1) | 0 (0) | 0.254 / 0.65 / 1.19 | 4 | 202 | 0.22 / 1.6 | (-44.4, 17.3, -20) | 32 / 144 | 7 / 18 |
| chin | Field | lower | 296 (1) | 0 (0) | 0.255 / 0.66 / 1.32 | 4.1 | 195 | 0.2 / 1.6 | (-44.5, 17.3, -20) | 27 / 37 | 24 / 62 |
| ear | Loft | upper | 231 (2) | 1 (0) | 0.262 / 0.55 / 1.05 | 8.2 | 297 | 0.1 / 0.3 | (-2.6, 36.5, -10.9) | 74 / 89 | 0 / 0 |
| ear | Loft | lower | 230 (3) | 4 (4) | 0.267 / 0.58 / 1.06 | 8.3 | 310 | 0.1 / 0.3 | (-2.5, 36.6, -11) | 79 / 94 | 0 / 0 |
| ear | Field | upper | 230 (1) | 0 (0) | 0.268 / 0.58 / 1.02 | 7.8 | 326 | 0.12 / 0.4 | (-2.4, 36.6, -11.1) | 78 / 92 | 0 / 0 |
| ear | Field | lower | 230 (1) | 0 (0) | 0.267 / 0.58 / 1.02 | 7.8 | 326 | 0.12 / 0.5 | (-2.3, 36.6, -11.1) | 71 / 89 | 0 / 0 |
| eye | Loft | upper | 173 (1) | 2 (8) | 0.292 / 0.66 / 1 | 6.4 | 193 | 0.22 / 2.7 | (18.9, -4, -17.2) | 34 / 92 | 9 / 11 |
| eye | Loft | lower | 174 (1) | 0 (0) | 0.328 / 0.69 / 1.39 | 6.3 | 234 | 0.18 / 1.8 | (19.1, -4.7, -15.9) | 70 / 88 | 0 / 3 |
| eye | Field | upper | 170 (1) | 0 (0) | 0.294 / 0.66 / 1 | 5.3 | 170 | 0.18 / 1.3 | (18.4, -4.6, -15.8) | 70 / 101 | 4 / 7 |
| eye | Field | lower | 170 (1) | 1 (1) | 0.305 / 0.66 / 1.46 | 5.9 | 156 | 0.16 / 1 | (-15.2, -3, 18) | 57 / 80 | 0 / 4 |
| larynx_large | Field | upper | 985 (6) | 3 (10) | 0.333 / 0.64 / 1.5 | 9.5 | 391 | 0.84 / 6 | (46.4, -29.2, 39.9) | 38 / 83 | 5 / 16 |
| larynx_large | Field | lower | 984 (6) | 3 (11) | 0.331 / 0.64 / 1.46 | 9.9 | 384 | 0.83 / 6 | (46.4, -29.1, 39.9) | 57 / 100 | 1 / 2 |
| larynx_small | Loft | upper | 484 (4) | 0 (0) | 0.273 / 0.49 / 1.18 | 6.6 | 236 | 0.61 / 6.2 | (-35.1, 1.1, 8.6) | 51 / 89 | 3 / 7 |
| larynx_small | Loft | lower | 506 (7) | 16 (83) | 0.293 / 0.52 / 1.84 | 6.9 | 241 | 0.58 / 6.2 | (-35.2, 1, 8.7) | 59 / 104 | 0 / 1 |
| larynx_small | Field | upper | 481 (5) | 3 (2) | 0.271 / 0.51 / 1.14 | 6.9 | 237 | 0.34 / 1.7 | (-30.7, -2.8, 4.4) | 43 / 86 | 7 / 10 |
| larynx_small | Field | lower | 481 (4) | 0 (0) | 0.270 / 0.51 / 1.08 | 7.3 | 236 | 0.33 / 1.7 | (35.2, -28.7, -12.2) | 46 / 97 | 0 / 9 |
| nose | Loft | upper | 161 (2) | 0 (0) | 0.229 / 0.46 / 0.64 | 6.2 | 95 | 0.09 / 0.3 | (-3, 9.2, -23.1) | 72 / 85 | 0 / 0 |
| nose | Loft | lower | 165 (3) | 1 (1) | 0.220 / 0.41 / 0.65 | 6.1 | 92 | 0.09 / 0.3 | (-3.2, 9.1, -23) | 80 / 97 | 0 / 0 |
| nose | Field | upper | 161 (2) | 0 (0) | 0.232 / 0.47 / 0.63 | 6.2 | 118 | 0.19 / 0.6 | (-20.2, -0.1, 5.7) | 86 / 96 | 0 / 0 |
| nose | Field | lower | 160 (2) | 0 (0) | 0.233 / 0.46 / 0.63 | 5.6 | 119 | 0.19 / 0.5 | (-20.2, -0.2, 5.7) | 76 / 86 | 0 / 0 |
| scalp | Loft | upper | 511 (1) | 1 (0) | 0.133 / 0.23 / 0.97 | 1.2 | 163 | 0.16 / 2.2 | (-74.9, -54.4, -24.6) | 15 / 68 | 27 / 40 |
| scalp | Loft | lower | 529 (2) | 4 (14) | 0.141 / 0.27 / 1.22 | 1.5 | 232 | 0.12 / 2.3 | (-75, -54.3, -24.8) | 94 / 105 | 0 / 0 |
| scalp | Field | upper | 503 (1) | 0 (0) | 0.128 / 0.16 / 1.03 | 0.4 | 105 | 0.19 / 1.2 | (74.4, -54.6, -24.9) | 35 / 45 | 2 / 51 |
| scalp | Field | lower | 503 (1) | 0 (0) | 0.127 / 0.16 / 1.01 | 0.4 | 109 | 0.16 / 1 | (74.2, -54.4, -25.3) | 118 / 138 | 0 / 0 |
| test_bolus_standard | Loft | upper | 398 (2) | 1 (9) | 0.141 / 0.3 / 0.46 | 2 | 188 | 0.06 / 0.2 | (-63.9, 13.2, -3.9) | 74 / 85 | 0 / 0 |
| test_bolus_standard | Loft | lower | 397 (3) | 2 (12) | 0.138 / 0.28 / 0.44 | 2 | 139 | 0.06 / 0.2 | (53.1, 9.2, 29.6) | 78 / 102 | 0 / 0 |
| test_bolus_standard | Field | upper | 390 (2) | 1 (9) | 0.142 / 0.3 / 0.46 | 1.8 | 146 | 0.08 / 0.3 | (-63.4, 10.2, 7.9) | 78 / 92 | 0 / 0 |
| test_bolus_standard | Field | lower | 390 (2) | 1 (9) | 0.142 / 0.3 / 0.48 | 1.8 | 145 | 0.07 / 0.3 | (34.6, 2.8, -49.6) | 75 / 88 | 0 / 1 |

### Mating face roughness

| body | sweep | half | mating face mm² | RMS / p99 / max mm | along the axis: RMS / p99 mm | roughest 2 mm patch RMS mm | at | % not measured |
|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 1640 | 0.022 / 0.1 / 0.33 | 0.035 / 0.13 | 0.14 | (-43.3, 17.5, -18.7) | 0 |
| chin | Loft | lower | 1627 | 0.021 / 0.1 / 0.45 | 0.034 / 0.13 | 0.15 | (-43.4, 17.4, -18.6) | 0 |
| chin | Field | upper | 1865 | 0.037 / 0.15 / 0.4 | 0.045 / 0.18 | 0.19 | (-24.5, -15.4, -28.2) | 0 |
| chin | Field | lower | 1846 | 0.036 / 0.14 / 0.67 | 0.045 / 0.17 | 0.16 | (-24.5, -15.4, -28.1) | 0 |
| ear | Loft | upper | 1482 | 0.009 / 0.04 / 0.12 | 0.009 / 0.04 | 0.05 | (0.2, 31.6, -0.8) | 0 |
| ear | Loft | lower | 1475 | 0.009 / 0.04 / 0.12 | 0.009 / 0.04 | 0.05 | (0.3, 31.3, -0.9) | 0 |
| ear | Field | upper | 1498 | 0.021 / 0.09 / 0.37 | 0.021 / 0.09 | 0.14 | (-0, 32.5, -1.6) | 0 |
| ear | Field | lower | 1491 | 0.022 / 0.09 / 0.48 | 0.022 / 0.09 | 0.16 | (0.3, 32.3, -1.3) | 0 |
| eye | Loft | upper | 1178 | 0.015 / 0.07 / 0.12 | 0.017 / 0.07 | 0.05 | (20.7, -6, -14) | 0 |
| eye | Loft | lower | 1184 | 0.015 / 0.07 / 0.15 | 0.017 / 0.07 | 0.06 | (20.2, -6.1, -13.8) | 0 |
| eye | Field | upper | 1247 | 0.027 / 0.12 / 0.41 | 0.029 / 0.13 | 0.12 | (-10.9, -3.4, -29.8) | 0 |
| eye | Field | lower | 1245 | 0.028 / 0.12 / 0.34 | 0.030 / 0.14 | 0.13 | (19, -5.3, -14.9) | 0 |
| larynx_large | Field | upper | 14731 | 0.036 / 0.17 / 0.79 | 0.163 / 0.71 | 0.29 | (-48.4, -18.5, 45.7) | 0 |
| larynx_large | Field | lower | 14750 | 0.036 / 0.16 / 0.7 | 0.162 / 0.71 | 0.29 | (-41, -18.4, 14.5) | 0 |
| larynx_small | Loft | upper | 4349 | 0.028 / 0.12 / 0.29 | 0.034 / 0.15 | 0.17 | (5.5, 10.2, -24.3) | 0 |
| larynx_small | Loft | lower | 4366 | 0.028 / 0.13 / 0.29 | 0.035 / 0.15 | 0.18 | (5.4, 10.3, -25.1) | 0 |
| larynx_small | Field | upper | 4618 | 0.037 / 0.16 / 0.61 | 0.053 / 0.24 | 0.21 | (25.2, 11.9, -45) | 0 |
| larynx_small | Field | lower | 4631 | 0.036 / 0.16 / 0.57 | 0.052 / 0.24 | 0.19 | (31.9, -15.1, -28.6) | 0 |
| nose | Loft | upper | 725 | 0.010 / 0.03 / 0.08 | 0.010 / 0.04 | 0.03 | (-1.1, 10, -25.2) | 0 |
| nose | Loft | lower | 724 | 0.010 / 0.04 / 0.1 | 0.011 / 0.04 | 0.04 | (-2.3, 9.4, -24.3) | 0 |
| nose | Field | upper | 734 | 0.020 / 0.08 / 0.25 | 0.021 / 0.09 | 0.07 | (17.1, 9.2, -20.6) | 0 |
| nose | Field | lower | 734 | 0.020 / 0.08 / 0.23 | 0.022 / 0.08 | 0.07 | (10.3, 11, -28.2) | 0 |
| scalp | Loft | upper | 4510 | 0.008 / 0.03 / 0.29 | 0.010 / 0.03 | 0.09 | (-74.5, -54, -25.6) | 0 |
| scalp | Loft | lower | 4590 | 0.009 / 0.03 / 0.18 | 0.010 / 0.04 | 0.09 | (76.6, -53.9, -25.1) | 0 |
| scalp | Field | upper | 4597 | 0.026 / 0.12 / 0.4 | 0.034 / 0.15 | 0.13 | (75.2, -55.2, -26) | 0 |
| scalp | Field | lower | 4654 | 0.026 / 0.12 / 0.36 | 0.034 / 0.16 | 0.12 | (-73.3, -54.7, -25.7) | 0 |
| test_bolus_standard | Loft | upper | 5682 | 0.004 / 0.02 / 0.05 | 0.004 / 0.02 | 0.03 | (54.3, 9.7, 28.7) | 0 |
| test_bolus_standard | Loft | lower | 5677 | 0.004 / 0.02 / 0.06 | 0.004 / 0.02 | 0.03 | (54.3, 9.6, 28.7) | 0 |
| test_bolus_standard | Field | upper | 5637 | 0.009 / 0.04 / 0.31 | 0.009 / 0.04 | 0.09 | (61.1, 11.6, 14.6) | 0 |
| test_bolus_standard | Field | lower | 5630 | 0.009 / 0.04 / 0.32 | 0.009 / 0.04 | 0.09 | (61, 11.5, 14.9) | 0 |

### Thin parts

The uncut mould's own row comes first for each body: what was thin before the split.

| body | sweep | half | skin mm² | under 1 mm: mm² (%) | of it made by the cut: mm² (%) | that against cavity / outer wall / channel / more mating face mm² | under 2 mm: mm² (%) | of it made by the cut: mm² (%) | patches the cut made | largest: mm², median mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | uncut mould | - | 36075 | 4.4 (0.01) | - | - | 820 (2.27) | - | - | - | - |
| chin | Loft | upper | 17783 | 699.2 (3.93) | 699.2 (3.93) | 86 / 613 / 0 / 0 | 1712 (9.63) | 1569.9 (8.83) | 4 | 602.8, 0.49 | (9.7, 16.9, 34.3) |
| chin | Loft | lower | 21466 | 789.4 (3.68) | 785 (3.66) | 601 / 184 / 0 / 0 | 1498.1 (6.98) | 1096.9 (5.11) | 6 | 439.1, 0.26 | (-14.9, 15.2, 27.1) |
| chin | Field | upper | 17561 | 983.9 (5.6) | 983.9 (5.6) | 126 / 858 / 0 / 0 | 2109.3 (12.01) | 2068.8 (11.78) | 3 | 854.6, 0.39 | (-10.2, 17, 32.4) |
| chin | Field | lower | 22111 | 1156.6 (5.23) | 1152.2 (5.21) | 501 / 651 / 0 / 0 | 2148.4 (9.72) | 1745.1 (7.89) | 4 | 606.3, 0.33 | (-1.6, -17.5, -27.1) |
| ear | uncut mould | - | 27305 | 0 (0) | - | - | 585.3 (2.14) | - | - | - | - |
| ear | Loft | upper | 15021 | 9.9 (0.07) | 9.9 (0.07) | 0 / 10 / 0 / 0 | 155.6 (1.04) | 32.2 (0.21) | 1 | 9.6, 0.4 | (-5.2, 38, -25.2) |
| ear | Loft | lower | 15184 | 86.4 (0.57) | 86.4 (0.57) | 1 / 85 / 0 / 0 | 673.2 (4.43) | 212.8 (1.4) | 1 | 85, 0.48 | (3, 33.4, 23.4) |
| ear | Field | upper | 15027 | 10.9 (0.07) | 10.9 (0.07) | 1 / 10 / 0 / 0 | 174.2 (1.16) | 48 (0.32) | 1 | 10.4, 0.22 | (-4.8, 38, -26.2) |
| ear | Field | lower | 15211 | 85.2 (0.56) | 85.2 (0.56) | 1 / 84 / 0 / 0 | 711.4 (4.68) | 229.3 (1.51) | 1 | 83.8, 0.35 | (2.8, 33.4, 24.1) |
| eye | uncut mould | - | 13925 | 141.6 (1.02) | - | - | 638.8 (4.59) | - | - | - | - |
| eye | Loft | upper | 7940 | 235.8 (2.97) | 95.3 (1.2) | 49 / 46 / 0 / 0 | 502.3 (6.33) | 196.5 (2.47) | 4 | 49, 0.09 | (18, -3.3, -18.6) |
| eye | Loft | lower | 8291 | 94.7 (1.14) | 93.8 (1.13) | 42 / 52 / 0 / 0 | 476.2 (5.74) | 190.7 (2.3) | 4 | 51.7, 0.46 | (21, -10.6, 12.6) |
| eye | Field | upper | 7817 | 285.2 (3.65) | 152.8 (1.95) | 40 / 76 / 37 / 0 | 625.4 (8) | 316.3 (4.05) | 3 | 57.9, 0.71 | (-14.4, -0.5, 29.5) |
| eye | Field | lower | 8552 | 89.1 (1.04) | 88.1 (1.03) | 23 / 42 / 24 / 0 | 481.3 (5.63) | 193.7 (2.26) | 7 | 40.1, 0.32 | (23, -8.7, 5.1) |
| larynx_large | uncut mould | - | 135742 | 0 (0) | - | - | 344.9 (0.25) | - | - | - | - |
| larynx_large | Field | upper | 82388 | 965 (1.17) | 965 (1.17) | 652 / 207 / 102 / 4 | 2733.7 (3.32) | 2521.2 (3.06) | 21 | 583.3, 0.35 | (-7.9, -29.4, -9.6) |
| larynx_large | Field | lower | 82653 | 891.6 (1.08) | 891.6 (1.08) | 155 / 716 / 20 / 1 | 1827.7 (2.21) | 1722.5 (2.08) | 23 | 258.6, 0.26 | (-97.7, -12.9, -56.8) |
| larynx_small | uncut mould | - | 43450 | 1.3 (0) | - | - | 392.1 (0.9) | - | - | - | - |
| larynx_small | Loft | upper | 25386 | 180.9 (0.71) | 180.1 (0.71) | 108 / 69 / 3 / 0 | 470.4 (1.85) | 269.2 (1.06) | 10 | 30.8, 0.3 | (28.1, -2, -37.6) |
| larynx_small | Loft | lower | 26662 | 241.4 (0.91) | 240.5 (0.9) | 66 / 152 / 23 / 0 | 655.2 (2.46) | 484.4 (1.82) | 7 | 149.9, 0.52 | (18.2, 2.6, -18.8) |
| larynx_small | Field | upper | 26042 | 251.4 (0.97) | 251 (0.96) | 202 / 36 / 13 / 0 | 879.2 (3.38) | 579.6 (2.23) | 16 | 121.4, 0.31 | (-31.5, -4.6, 6.4) |
| larynx_small | Field | lower | 26570 | 169 (0.64) | 168.1 (0.63) | 50 / 100 / 18 / 0 | 748.5 (2.82) | 648.8 (2.44) | 5 | 78.1, 0.16 | (36.5, -28, -8.2) |
| nose | uncut mould | - | 15505 | 18.1 (0.12) | - | - | 715.2 (4.61) | - | - | - | - |
| nose | Loft | upper | 7172 | 44.3 (0.62) | 26.2 (0.37) | 0 / 26 / 0 / 0 | 229.1 (3.19) | 82.9 (1.16) | 2 | 13.3, 0.4 | (21.4, 11.8, 24.7) |
| nose | Loft | lower | 9744 | 0.4 (0) | 0.4 (0) | 0 / 0 / 0 / 0 | 527.1 (5.41) | 1 (0.01) | 0 | - | - |
| nose | Field | upper | 7161 | 33.6 (0.47) | 15.5 (0.22) | 0 / 15 / 0 / 0 | 182.3 (2.55) | 56.3 (0.79) | 2 | 8.4, 0.58 | (-21.5, 6.6, 21.9) |
| nose | Field | lower | 9775 | 21.2 (0.22) | 21.2 (0.22) | 0 / 21 / 0 / 0 | 593.6 (6.07) | 43.3 (0.44) | 2 | 14.3, 0.35 | (22.2, 2.5, 0.1) |
| scalp | uncut mould | - | 107356 | 1.4 (0) | - | - | 2616.3 (2.44) | - | - | - | - |
| scalp | Loft | upper | 57998 | 1402 (2.42) | 1400.6 (2.41) | 1155 / 246 / 0 / 0 | 4318.3 (7.45) | 1828.8 (3.15) | 6 | 1139.6, 0.24 | (3.2, 2.1, -59.5) |
| scalp | Loft | lower | 58325 | 24.9 (0.04) | 24.9 (0.04) | 0 / 25 / 0 / 0 | 350.5 (0.6) | 306.5 (0.53) | 4 | 8.4, 0.34 | (-76.4, -54.3, -24.2) |
| scalp | Field | upper | 58804 | 675.1 (1.15) | 674.5 (1.15) | 555 / 120 / 0 / 0 | 3869.4 (6.58) | 1183.2 (2.01) | 16 | 451.3, 0.18 | (-1.1, -5.8, 59.1) |
| scalp | Field | lower | 57688 | 75.6 (0.13) | 75.6 (0.13) | 0 / 76 / 0 / 0 | 370.3 (0.64) | 332.7 (0.58) | 2 | 41.7, 0.22 | (76.7, -54.3, -22.5) |
| test_bolus_standard | uncut mould | - | 83284 | 0 (0) | - | - | 940.4 (1.13) | - | - | - | - |
| test_bolus_standard | Loft | upper | 44637 | 27.8 (0.06) | 27.8 (0.06) | 0 / 27 / 1 / 0 | 406 (0.91) | 98.8 (0.22) | 1 | 26.6, 0.53 | (-65.5, 14.7, -14.3) |
| test_bolus_standard | Loft | lower | 49906 | 53.1 (0.11) | 53.1 (0.11) | 5 / 48 / 0 / 0 | 823.1 (1.65) | 167.5 (0.34) | 4 | 26.4, 0.56 | (64.3, 4.7, -55.8) |
| test_bolus_standard | Field | upper | 44540 | 14.4 (0.03) | 14.4 (0.03) | 0 / 14 / 0 / 0 | 397.2 (0.89) | 88.7 (0.2) | 1 | 13.8, 0.58 | (-66, 14, -13.3) |
| test_bolus_standard | Field | lower | 49912 | 53.2 (0.11) | 53.2 (0.11) | 5 / 49 / 0 / 0 | 760.2 (1.52) | 152.4 (0.31) | 3 | 46.5, 0.39 | (63.5, 3.9, -57.3) |

### Land: from the traced line to the outer wall, across the mating face

| body | sweep | half | least mm | at | p10 mm | median mm | % of line under 1 mm | % under 2 mm | % enclosed | % off the face |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 1.74 | (25.8, -14.8, -33.5) | 2.8 | 4.8 | 0 | 1.7 | 0 | 0.3 |
| chin | Loft | lower | 1.71 | (25.8, -14.8, -33.5) | 2.7 | 4.8 | 0 | 1.7 | 0 | 0.3 |
| chin | Field | upper | 1.88 | (-22.8, -14.5, -27.6) | 3.4 | 5.7 | 0 | 0.7 | 0 | 0 |
| chin | Field | lower | 1.78 | (-22.8, -14.5, -27.6) | 3.5 | 5.6 | 0 | 1 | 0 | 0 |
| ear | Loft | upper | 1.61 | (-4.2, -36.9, 8.9) | 2.2 | 4.5 | 0 | 6.2 | 0.4 | 9.2 |
| ear | Loft | lower | 1.6 | (-4.2, -36.9, 8.9) | 2.2 | 4.5 | 0 | 6.5 | 0.4 | 9.2 |
| ear | Field | upper | 1.61 | (-4.2, -36.9, 8.9) | 2.1 | 4.5 | 0 | 6.9 | 0 | 9.2 |
| ear | Field | lower | 1.59 | (-4.2, -36.9, 8.9) | 2.1 | 4.5 | 0 | 7.3 | 0 | 9.2 |
| eye | Loft | upper | 1.37 | (23.1, -6.1, -10.8) | 2.3 | 5.3 | 0 | 4.6 | 0 | 0 |
| eye | Loft | lower | 1.35 | (23.1, -6.1, -10.8) | 2.3 | 5.2 | 0 | 4.6 | 0 | 0 |
| eye | Field | upper | 1.36 | (23.1, -6.1, -10.8) | 2.4 | 5.6 | 0 | 4.6 | 0 | 0 |
| eye | Field | lower | 1.34 | (23.1, -6.1, -10.8) | 2.4 | 5.6 | 0 | 4.6 | 0 | 0 |
| larynx_large | Field | upper | 1.97 | (114.3, 3.2, -43.6) | 3.2 | 9.3 | 0 | 0.1 | 11.6 | 7.9 |
| larynx_large | Field | lower | 1.92 | (114.3, 3.2, -43.6) | 3.2 | 9.4 | 0 | 0.1 | 11.6 | 7.9 |
| larynx_small | Loft | upper | 2.4 | (16.1, 18, -45.4) | 3.1 | 9 | 0 | 0 | 0.4 | 4.5 |
| larynx_small | Loft | lower | 2.4 | (16.1, 18, -45.4) | 3.2 | 9.3 | 0 | 0 | 10.6 | 0 |
| larynx_small | Field | upper | 2.51 | (38.1, -25.1, 1.8) | 3 | 7.9 | 0 | 0 | 31.6 | 0 |
| larynx_small | Field | lower | 2.51 | (38.1, -25.1, 1.8) | 3 | 7.8 | 0 | 0 | 32 | 0 |
| nose | Loft | upper | 1.84 | (-20.4, -2.7, -1.9) | 1.9 | 2.6 | 0 | 22.5 | 0 | 0 |
| nose | Loft | lower | 1.83 | (-20.4, -2.7, -1.9) | 1.9 | 2.6 | 0 | 21.3 | 0 | 0 |
| nose | Field | upper | 1.77 | (20.7, 8.8, 17.5) | 2 | 2.6 | 0 | 6.5 | 0 | 0 |
| nose | Field | lower | 1.78 | (20.7, 8.8, 17.5) | 2 | 2.5 | 0 | 7.7 | 0 | 0 |
| scalp | Loft | upper | 2.18 | (-2.6, 1.9, -59.4) | 2.9 | 6.3 | 0 | 0 | 0.2 | 0 |
| scalp | Loft | lower | 2.16 | (-2.6, 1.9, -59.4) | 2.9 | 6.4 | 0 | 0 | 0.2 | 0 |
| scalp | Field | upper | 2.1 | (10.4, 1.6, -59.4) | 2.8 | 6.5 | 0 | 0 | 0 | 0 |
| scalp | Field | lower | 2.1 | (-2.6, 1.9, -59.4) | 2.7 | 6.5 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Loft | upper | 1.78 | (-65.1, 12.4, -0) | 3.2 | 9.1 | 0 | 1.2 | 0 | 0 |
| test_bolus_standard | Loft | lower | 1.79 | (-65.1, 12.4, -0) | 3.2 | 9.1 | 0 | 1.2 | 0 | 0 |
| test_bolus_standard | Field | upper | 1.79 | (-65.1, 12.4, -0) | 3.2 | 9.1 | 0 | 1 | 0 | 0 |
| test_bolus_standard | Field | lower | 1.81 | (-65.1, 12.4, -0) | 3.2 | 9.1 | 0 | 1 | 0 | 0 |

### Thin for its size: each half's thinnest section against its own longest side

| body | sweep | half | half, mm | longest side mm | thinnest section mm | % of the longest side | at | that stretch mm² | half the wall is under mm | % of the longest side | land p10 mm | % of the longest side |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 95 × 36.8 × 75.1 | 95 | 1.09 | 1.1 | (5.3, 16.8, 35.3) | 661 | 17.13 | 18 | 2.8 | 3 |
| chin | Loft | lower | 95 × 36.8 × 75.6 | 95 | 1.42 | 1.5 | (-14.9, 15.2, 27.1) | 509 | 8.21 | 8.6 | 2.7 | 2.8 |
| chin | Field | upper | 95 × 36.8 × 74.7 | 95 | 0.76 | 0.8 | (-10.1, 16.5, 32.9) | 640 | 17.14 | 18 | 3.4 | 3.5 |
| chin | Field | lower | 95 × 36.8 × 76.2 | 95 | 0.83 | 0.9 | (-2.9, -17.4, -27.1) | 521 | 8.04 | 8.5 | 3.5 | 3.6 |
| ear | Loft | upper | 13.2 × 77 × 83.5 | 83.5 | 2.4 | 2.9 | (-6.1, 26.5, -28.5) | 161 | 6.3 | 7.5 | 2.2 | 2.6 |
| ear | Loft | lower | 16.9 × 77 × 83.5 | 83.5 | 2.01 | 2.4 | (3, 32.4, 23.3) | 205 | 3.63 | 4.3 | 2.2 | 2.6 |
| ear | Field | upper | 13.2 × 77 × 83.5 | 83.5 | 2.4 | 2.9 | (-6.1, 26.5, -28.5) | 159 | 6.28 | 7.5 | 2.1 | 2.5 |
| ear | Field | lower | 17.2 × 76.9 × 83.5 | 83.5 | 2 | 2.4 | (2.8, 32.4, 23.1) | 218 | 3.62 | 4.3 | 2.1 | 2.5 |
| eye | Loft | upper | 50.2 × 17 × 62.5 | 62.5 | 1.72 | 2.8 | (-20.2, -2.3, 23) | 275 | 6.67 | 10.7 | 2.3 | 3.7 |
| eye | Loft | lower | 50.2 × 17.1 × 62.5 | 62.5 | 1.94 | 3.1 | (21, -10.6, 13.1) | 138 | 4.97 | 8 | 2.3 | 3.7 |
| eye | Field | upper | 50.2 × 16.2 × 62.5 | 62.5 | 1.31 | 2.1 | (-17.4, -1, 24.5) | 297 | 6.6 | 10.6 | 2.4 | 3.8 |
| eye | Field | lower | 50.2 × 16.6 × 62.5 | 62.5 | 1.95 | 3.1 | (22.9, -8.8, 6) | 125 | 5 | 8 | 2.4 | 3.8 |
| larynx_large | Field | upper | 233.4 × 81.9 × 114.2 | 233.4 | 2.34 | 1 | (-3, -28.2, -5.9) | 1759 | 13.16 | 5.6 | 3.2 | 1.4 |
| larynx_large | Field | lower | 233.4 × 82.6 × 114.2 | 233.4 | 3.1 | 1.3 | (-99.4, -10.1, -51.8) | 1010 | 25.9 | 11.1 | 3.2 | 1.4 |
| larynx_small | Loft | upper | 86.3 × 60.5 × 95.1 | 95.1 | 2.6 | 2.7 | (42, -3.9, 17.1) | 416 | 11.64 | 12.2 | 3.1 | 3.3 |
| larynx_small | Loft | lower | 86.5 × 52.3 × 95.1 | 95.1 | 2.38 | 2.5 | (15.7, 4.7, -15.7) | 353 | 9.41 | 9.9 | 3.2 | 3.3 |
| larynx_small | Field | upper | 86.5 × 61 × 95.1 | 95.1 | 2.21 | 2.3 | (-34.1, -5.8, 5.3) | 462 | 11.3 | 11.9 | 3 | 3.2 |
| larynx_small | Field | lower | 86.5 × 53.1 × 95.1 | 95.1 | 2.22 | 2.3 | (34, -26.5, -14.7) | 451 | 10.09 | 10.6 | 3 | 3.2 |
| nose | Loft | upper | 45 × 29.3 × 56.2 | 56.2 | 2.09 | 3.7 | (20.4, 10.9, 21.1) | 63 | 8.37 | 14.9 | 1.9 | 3.4 |
| nose | Loft | lower | 45 × 32.9 × 56.2 | 56.2 | 1.94 | 3.5 | (21.5, -0.2, 1.5) | 108 | 8.96 | 15.9 | 1.9 | 3.4 |
| nose | Field | upper | 45 × 29.3 × 56.2 | 56.2 | 2.16 | 3.8 | (20.7, 10.7, 21.1) | 59 | 9.11 | 16.2 | 2 | 3.6 |
| nose | Field | lower | 45 × 32.8 × 56.2 | 56.2 | 1.92 | 3.4 | (20.3, 1.3, 2.1) | 134 | 8.69 | 15.5 | 2 | 3.6 |
| scalp | Loft | upper | 154.6 × 80.1 × 124 | 154.6 | 1.96 | 1.3 | (3.2, 2.1, -59.5) | 1436 | 5.64 | 3.6 | 2.9 | 1.9 |
| scalp | Loft | lower | 154.6 × 74.4 × 124 | 154.6 | 3.34 | 2.2 | (2.5, -8.4, 58) | 1307 | 12.11 | 7.8 | 2.9 | 1.9 |
| scalp | Field | upper | 154.6 × 81.1 × 124 | 154.6 | 1.97 | 1.3 | (-1.1, -5.8, 59.1) | 991 | 5.71 | 3.7 | 2.8 | 1.8 |
| scalp | Field | lower | 154.6 × 74.4 × 124 | 154.6 | 3.23 | 2.1 | (1.1, -8.4, 57.9) | 1337 | 11.84 | 7.7 | 2.7 | 1.8 |
| test_bolus_standard | Loft | upper | 132.3 × 36.4 × 138.8 | 138.8 | 2.72 | 2 | (-59.1, 14.9, 6.1) | 864 | 9.36 | 6.7 | 3.2 | 2.3 |
| test_bolus_standard | Loft | lower | 132.3 × 46.4 × 138.8 | 138.8 | 2.23 | 1.6 | (-14.3, -27.2, 1.3) | 687 | 8.66 | 6.2 | 3.2 | 2.3 |
| test_bolus_standard | Field | upper | 132.3 × 36.4 × 138.8 | 138.8 | 2.73 | 2 | (-59.1, 14.9, 6.1) | 856 | 9.21 | 6.6 | 3.2 | 2.3 |
| test_bolus_standard | Field | lower | 132.3 × 46.6 × 138.8 | 138.8 | 2.24 | 1.6 | (-14.3, -27.2, 1.3) | 700 | 8.78 | 6.3 | 3.2 | 2.3 |

### Standing: each half on the mould's two flat ends

| body | sweep | half | stands better on | tips at ° | height ÷ narrowest footprint | height mm | narrowest footprint mm | base: contact mm², tips at °, slenderness | top: contact mm², tips at °, slenderness | centre of mass |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | base | 27 | 2 | 75.1 | 36.8 | 2627, 27, 2 | 0, nothing flat | (0.4, 6.3, -12.6) |
| chin | Loft | lower | top | 33.9 | 2.1 | 75.6 | 36.8 | 0, nothing flat | 2541, 33.9, 2.1 | (1.1, -2.1, 15.1) |
| chin | Field | upper | base | 27 | 2 | 74.7 | 36.8 | 2617, 27, 2 | 0, nothing flat | (0.1, 6.3, -12.6) |
| chin | Field | lower | top | 33.7 | 2.1 | 76.2 | 36.8 | 9, 0, 38.8 | 2541, 33.7, 2.1 | (1.5, -2, 14.9) |
| ear | Loft | upper | top | 7.4 | 6.9 | 83.5 | 12.2 | 329, 1.7, 12.4 | 568, 7.4, 6.9 | (-3.6, 2.5, 3.5) |
| ear | Loft | lower | base | 8.4 | 5.6 | 83.5 | 14.9 | 783, 8.4, 5.6 | 445, 5.6, 6.6 | (4.7, -3.6, -4.4) |
| ear | Field | upper | top | 7.4 | 6.9 | 83.5 | 12.1 | 318, 1.5, 12.6 | 570, 7.4, 6.9 | (-3.6, 2.5, 3.5) |
| ear | Field | lower | base | 8.4 | 5.5 | 83.5 | 15.2 | 793, 8.4, 5.5 | 443, 5.4, 6.7 | (4.7, -3.5, -4.5) |
| eye | Loft | upper | top | 12.5 | 4.3 | 62.5 | 14.7 | 187, 3.5, 7.2 | 276, 12.5, 4.3 | (3.9, -0.7, 2.6) |
| eye | Loft | lower | base | 9.2 | 3.7 | 62.5 | 16.9 | 592, 9.2, 3.7 | 448, 8.4, 4.1 | (-1.4, -9.3, -0.3) |
| eye | Field | upper | base | 6.1 | 6.3 | 62.5 | 9.9 | 249, 6.1, 6.3 | 213, 5.7, 6 | (3.7, -0.4, 1.3) |
| eye | Field | lower | base | 8.8 | 4.4 | 62.5 | 14.2 | 530, 8.8, 4.4 | 512, 8.8, 4.2 | (-1, -9.3, 1.2) |
| larynx_large | Field | upper | base | 35.2 | 1.7 | 114.2 | 68.6 | 9502, 35.2, 1.7 | 2657, 17.9, 2.1 | (1.9, 12.2, -17.9) |
| larynx_large | Field | lower | top | 32.5 | 1.4 | 114.2 | 79.1 | 2014, 0, 5.4 | 8793, 32.5, 1.4 | (0.4, -7.4, 3) |
| larynx_small | Loft | upper | base | 16.7 | 3.1 | 95.1 | 30.2 | 979, 16.7, 3.1 | 800, 6.8, 3.8 | (11.1, 13.7, -4.7) |
| larynx_small | Loft | lower | top | 23.2 | 2.3 | 95.1 | 41.9 | 1438, 20.9, 2.3 | 1536, 23.2, 2.3 | (6.2, -0.9, 3.3) |
| larynx_small | Field | upper | base | 16.7 | 3.5 | 95.1 | 27 | 1068, 16.7, 3.5 | 792, 5.8, 4 | (10.6, 13.9, -4.8) |
| larynx_small | Field | lower | top | 22.6 | 2.3 | 95.1 | 42.1 | 1351, 19.6, 2.4 | 1544, 22.6, 2.3 | (6.9, -1, 3.4) |
| nose | Loft | upper | base | 2 | 5.6 | 56.2 | 10.1 | 232, 2, 5.6 | 119, 0, 8.2 | (0.7, 8.2, -1.3) |
| nose | Loft | lower | top | 25.7 | 1.9 | 56.2 | 30.4 | 936, 24.9, 2 | 1001, 25.7, 1.9 | (-1.3, -4.6, 0.4) |
| nose | Field | upper | base | 2.8 | 5.4 | 56.2 | 10.4 | 248, 2.8, 5.4 | 130, 0, 7.3 | (0.7, 8.2, -1.3) |
| nose | Field | lower | top | 25.6 | 1.9 | 56.2 | 29.9 | 921, 24.8, 2 | 990, 25.6, 1.9 | (-1.3, -4.6, 0.4) |
| scalp | Loft | upper | top | 20.1 | 2.8 | 124 | 45.1 | 2268, 12, 3.6 | 3425, 20.1, 2.8 | (2.5, 5.7, 8.5) |
| scalp | Loft | lower | base | 14.5 | 2.1 | 124 | 58.7 | 2581, 14.5, 2.1 | 1339, 5.2, 2.5 | (1.7, -12.7, -3.1) |
| scalp | Field | upper | top | 20.3 | 2.7 | 124 | 45.7 | 2679, 16.3, 2.7 | 3495, 20.3, 2.7 | (2.5, 5.3, 7.8) |
| scalp | Field | lower | base | 13.9 | 2.1 | 124 | 58.2 | 2170, 13.9, 2.1 | 1269, 5.3, 2.5 | (1.7, -12.6, -2.7) |
| test_bolus_standard | Loft | upper | base | 3.7 | 8.1 | 138.8 | 17.2 | 1411, 3.7, 8.1 | 1149, 2.1, 9 | (-0.6, 5, -5) |
| test_bolus_standard | Loft | lower | top | 15.6 | 3.6 | 138.8 | 38.1 | 2542, 12.8, 3.9 | 2737, 15.6, 3.6 | (-1.9, -12.2, 1.7) |
| test_bolus_standard | Field | upper | base | 2.8 | 8.8 | 138.8 | 15.8 | 1302, 2.8, 8.8 | 1079, 1.8, 9.4 | (-0.4, 5, -4.8) |
| test_bolus_standard | Field | lower | top | 15.4 | 3.7 | 138.8 | 38 | 2652, 13, 3.9 | 2806, 15.4, 3.7 | (-2.1, -12.2, 1.4) |

### Holes through the mating face

| body | sweep | half | holes | rim in all mm | largest: rim mm | at | nearest to the cavity's edge mm | at | channels up through the land |
|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 0 | 0 | - | - | - | - | 0 |
| chin | Loft | lower | 0 | 0 | - | - | - | - | 0 |
| chin | Field | upper | 1 | 10.7 | 10.7 | (-24.9, -15, -29.6) | 1 | (-24.4, -15.4, -28.3) | 0 |
| chin | Field | lower | 0 | 0 | - | - | - | - | 0 |
| ear | Loft | upper | 0 | 0 | - | - | - | - | 0 |
| ear | Loft | lower | 0 | 0 | - | - | - | - | 0 |
| ear | Field | upper | 0 | 0 | - | - | - | - | 0 |
| ear | Field | lower | 0 | 0 | - | - | - | - | 0 |
| eye | Loft | upper | 0 | 0 | - | - | - | - | 0 |
| eye | Loft | lower | 0 | 0 | - | - | - | - | 0 |
| eye | Field | upper | 0 | 0 | - | - | - | - | 0 |
| eye | Field | lower | 0 | 0 | - | - | - | - | 0 |
| larynx_large | Field | upper | 0 | 0 | - | - | - | - | 2 |
| larynx_large | Field | lower | 0 | 0 | - | - | - | - | 2 |
| larynx_small | Loft | upper | 0 | 0 | - | - | - | - | 0 |
| larynx_small | Loft | lower | 0 | 0 | - | - | - | - | 0 |
| larynx_small | Field | upper | 0 | 0 | - | - | - | - | 0 |
| larynx_small | Field | lower | 0 | 0 | - | - | - | - | 0 |
| nose | Loft | upper | 0 | 0 | - | - | - | - | 0 |
| nose | Loft | lower | 0 | 0 | - | - | - | - | 0 |
| nose | Field | upper | 0 | 0 | - | - | - | - | 0 |
| nose | Field | lower | 0 | 0 | - | - | - | - | 0 |
| scalp | Loft | upper | 0 | 0 | - | - | - | - | 0 |
| scalp | Loft | lower | 0 | 0 | - | - | - | - | 0 |
| scalp | Field | upper | 0 | 0 | - | - | - | - | 0 |
| scalp | Field | lower | 1 | 0.3 | 0.3 | (-75.8, -55.3, -23.4) | 2.82 | (-75.8, -55.3, -23.5) | 0 |
| test_bolus_standard | Loft | upper | 0 | 0 | - | - | - | - | 0 |
| test_bolus_standard | Loft | lower | 0 | 0 | - | - | - | - | 0 |
| test_bolus_standard | Field | upper | 0 | 0 | - | - | - | - | 0 |
| test_bolus_standard | Field | lower | 0 | 0 | - | - | - | - | 0 |

### Knife edges: the edge each half has where its mating face leaves the mould

| body | sweep | half | exit curve mm | sharpest ° (over 1 mm of it) | median ° | under 30°: mm (%) | under 45°: mm (%) | under 60°: mm (%) | under 45°: on the side wall / on the top or base mm | stretches under 45° | longest mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 309 | 13 | 76 | 69.3 (22.5) | 111.9 (36.3) | 133.7 (43.3) | 111.9 / 0 | 1 | **111.2** | (-7, 16.9, 34.9) |
| chin | Loft | lower | 303 | 34 | 100 | 0 (0) | 38.5 (12.7) | 84 (27.7) | 38.5 / 0 | 1 | **38.5** | (-7.8, -17.4, -24.5) |
| chin | Field | upper | 310 | 12 | 48 | 69.6 (22.5) | 139.4 (45) | 172.7 (55.8) | 139.4 / 0 | 4 | **111.8** | (-1.6, 16.8, 36.2) |
| chin | Field | lower | 313 | 6 | 121 | 67.6 (21.6) | 74.3 (23.7) | 106.3 (34) | 74.3 / 0 | 3 | **60.9** | (-3.7, -17.4, -27.3) |
| ear | Loft | upper | 281 | 52 | 93 | 0 (0) | 0 (0) | 4 (1.4) | 0 / 0 | 0 | 0.0 | - |
| ear | Loft | lower | 282 | 30 | 87 | 1 (0.3) | 31.8 (11.3) | 45 (16) | 31.8 / 0 | 2 | **30.7** | (3.1, 33.4, 26.4) |
| ear | Field | upper | 275 | 53 | 94 | 0 (0) | 0 (0) | 5.4 (2) | 0 / 0 | 0 | 0.0 | - |
| ear | Field | lower | 286 | 31 | 86 | 0 (0) | 41.3 (14.4) | 43.1 (15.1) | 41.3 / 0 | 1 | **41.3** | (2.6, 34.2, 21) |
| eye | Loft | upper | 218 | 42 | 94 | 0 (0) | 8.2 (3.8) | 24.1 (11.1) | 8.2 / 0 | 2 | **4.4** | (-24.5, -3.8, 21.3) |
| eye | Loft | lower | 220 | 42 | 85 | 0 (0) | 7 (3.2) | 36.7 (16.7) | 7 / 0 | 1 | **7.0** | (21.6, -10.4, 6.8) |
| eye | Field | upper | 216 | 21 | 91 | 7.9 (3.7) | 10.2 (4.7) | 19 (8.8) | 10.2 / 0 | 1 | **10.2** | (-22.8, -2.3, 25.6) |
| eye | Field | lower | 213 | 42 | 88 | 0 (0) | 11.3 (5.3) | 17.3 (8.2) | 11.3 / 0 | 1 | **11.3** | (23.2, -8.7, 6.1) |
| larynx_large | Field | upper | 643 | 20 | 94 | 24.7 (3.8) | 53.4 (8.3) | 99.8 (15.5) | 53.4 / 0 | 3 | **48.2** | (-97.3, 35, 10) |
| larynx_large | Field | lower | 653 | 19 | 83 | 72.2 (11) | 127.1 (19.5) | 172.7 (26.4) | 80.8 / 46.3 | 5 | **36.7** | (-98.3, -12.9, -57) |
| larynx_small | Loft | upper | 415 | 52 | 89 | 0 (0) | 0 (0) | 45 (10.8) | 0 / 0 | 0 | 0.0 | - |
| larynx_small | Loft | lower | 417 | 14 | 90 | 20.5 (4.9) | 30.8 (7.4) | 34.2 (8.2) | 30.8 / 0 | 1 | **30.8** | (13, 6.3, -16.5) |
| larynx_small | Field | upper | 374 | 49 | 85 | 0 (0) | 0 (0) | 38.4 (10.3) | 0 / 0 | 0 | 0.0 | - |
| larynx_small | Field | lower | 374 | 20 | 93 | 6.2 (1.7) | 22.6 (6) | 33 (8.8) | 22.6 / 0 | 2 | **14.9** | (-38.8, -7.7, 4.8) |
| nose | Loft | upper | 199 | 44 | 88 | 0 (0) | 3.9 (2) | 16.1 (8.1) | 3.9 / 0 | 1 | **3.1** | (21.3, 12.3, 26.6) |
| nose | Loft | lower | 187 | 73 | 91 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| nose | Field | upper | 195 | 47 | 88 | 0 (0) | 0.9 (0.5) | 8.8 (4.5) | 0.9 / 0 | 0 | 0.0 | - |
| nose | Field | lower | 195 | 52 | 92 | 0 (0) | 0 (0) | 10.1 (5.2) | 0 / 0 | 0 | 0.0 | - |
| scalp | Loft | upper | 580 | 49 | 77 | 0 (0) | 0 (0) | 125.4 (21.6) | 0 / 0 | 0 | 0.0 | - |
| scalp | Loft | lower | 557 | 51 | 102 | 0 (0) | 0 (0) | 14.4 (2.6) | 0 / 0 | 0 | 0.0 | - |
| scalp | Field | upper | 575 | 45 | 82 | 0 (0) | 0 (0) | 96.5 (16.8) | 0 / 0 | 0 | 0.0 | - |
| scalp | Field | lower | 572 | 9 | 98 | 8.6 (1.5) | 17.2 (3) | 25.3 (4.4) | 17.2 / 0 | 3 | **6.6** | (-76.7, -54, -23) |
| test_bolus_standard | Loft | upper | 521 | 40 | 90 | 0 (0) | 3.5 (0.7) | 8.7 (1.7) | 3.5 / 0 | 1 | **3.5** | (-65.8, 14.7, -15.4) |
| test_bolus_standard | Loft | lower | 520 | 46 | 90 | 0 (0) | 0 (0) | 39 (7.5) | 0 / 0 | 0 | 0.0 | - |
| test_bolus_standard | Field | upper | 516 | 58 | 91 | 0 (0) | 0 (0) | 4.8 (0.9) | 0 / 0 | 0 | 0.0 | - |
| test_bolus_standard | Field | lower | 517 | 44 | 89 | 0 (0) | 10.7 (2.1) | 28.7 (5.6) | 10.7 / 0 | 1 | **10.7** | (63.5, 3.5, -64.8) |

### Wedge: how far the pull leans from square to the mould, and each half's thin end against its thick end

| body | sweep | pull off square ° | upper half: thin end, mm² of the mould's flat end ÷ thick end mm² = ratio | lower half |
|---|---|---|---|---|
| chin | Loft | 34.2 | top 0 ÷ 2627 = **0.00** | base 0 ÷ 2541 = **0.00** |
| chin | Field | 26.1 | top 0 ÷ 2617 = **0.00** | base 9 ÷ 2541 = **0.00** |
| ear | Loft | 2.7 | base 329 ÷ 568 = 0.58 | top 445 ÷ 783 = 0.57 |
| ear | Field | 2.7 | base 318 ÷ 570 = 0.56 | top 443 ÷ 793 = 0.56 |
| eye | Loft | 6.9 | base 187 ÷ 276 = 0.68 | top 448 ÷ 592 = 0.76 |
| eye | Field | 0.3 | top 213 ÷ 249 = 0.85 | top 512 ÷ 530 = 0.97 |
| larynx_large | Field | 21.9 | top 2657 ÷ 9502 = **0.28** | base 2014 ÷ 8793 = **0.23** |
| larynx_small | Loft | 0.1 | top 800 ÷ 979 = 0.82 | base 1438 ÷ 1536 = 0.94 |
| larynx_small | Field | 3.9 | top 792 ÷ 1068 = 0.74 | base 1351 ÷ 1544 = 0.87 |
| nose | Loft | 2.5 | top 119 ÷ 232 = 0.51 | base 936 ÷ 1001 = 0.94 |
| nose | Field | 2.5 | top 130 ÷ 248 = 0.52 | base 921 ÷ 990 = 0.93 |
| scalp | Loft | 14.3 | base 2268 ÷ 3425 = 0.66 | top 1339 ÷ 2581 = 0.52 |
| scalp | Field | 4 | base 2679 ÷ 3495 = 0.77 | top 1269 ÷ 2170 = 0.58 |
| test_bolus_standard | Loft | 0.6 | top 1149 ÷ 1411 = 0.81 | base 2542 ÷ 2737 = 0.93 |
| test_bolus_standard | Field | 0.6 | top 1079 ÷ 1302 = 0.83 | base 2652 ÷ 2806 = 0.94 |

### Curving: the mating face against its line

| body | sweep | height range along the axis: face mm (line mm) | overshoot mm | off flat RMS / max: face mm | line mm | face − line RMS mm | bend ° over 10 mm: face mean / p90 (line's climb) |
|---|---|---|---|---|---|---|---|
| chin | Loft | 38.6 (38.8) | 0.1 | 7.2 / 16.1 | 8.8 / 16 | -1.5 | 11.8 / 27.3 (15.8) |
| chin | Field | 31.2 (29.8) | 1.4 | 8.2 / 16.8 | 8.8 / 16 | -0.6 | 13.7 / 35.8 (14.4) |
| ear | Loft | 6.8 (6.7) | 0.1 | 2 / 4.1 | 1.8 / 4.1 | 0.2 | 3.3 / 6.5 (5.3) |
| ear | Field | 7 (6.7) | 0.3 | 1.9 / 4.2 | 1.8 / 4.1 | 0.1 | 3.6 / 8.3 (5.3) |
| eye | Loft | 15.6 (15.5) | 0.1 | 3.4 / 7.3 | 3.5 / 7.1 | -0.1 | 12.7 / 23.6 (16.3) |
| eye | Field | 12.1 (12.2) | 0 | 2.9 / 7.3 | 3.5 / 7.1 | -0.6 | 13.5 / 26.9 (15.3) |
| larynx_large | Field | 85.8 (84.9) | 0.9 | 23.2 / 45.6 | 21.4 / 42.3 | 1.7 | 17.1 / 30.6 (18.9) |
| larynx_small | Loft | 46 (46) | 0 | 10.4 / 28.6 | 12.1 / 26.4 | -1.8 | 12.3 / 28.1 (19.9) |
| larynx_small | Field | 44.4 (42.9) | 1.6 | 10.5 / 30.4 | 12.1 / 26.4 | -1.6 | 13.5 / 26.5 (19.9) |
| nose | Loft | 14.3 (14.2) | 0.1 | 3.2 / 9 | 4.1 / 7.5 | -0.9 | 11.1 / 24.5 (17.8) |
| nose | Field | 14.1 (14.2) | 0 | 3 / 8.6 | 4.1 / 7.5 | -1.1 | 12.5 / 25.8 (17.8) |
| scalp | Loft | 67.9 (68) | 0.1 | 12.9 / 34.3 | 17.1 / 33.6 | -4.2 | 5.3 / 7.4 (7.3) |
| scalp | Field | 55.7 (54.6) | 1 | 12.8 / 32.8 | 17.1 / 33.6 | -4.3 | 8.5 / 11.6 (7.3) |
| test_bolus_standard | Loft | 13 (12.9) | 0.1 | 2.9 / 9.1 | 3.7 / 7.8 | -0.8 | 4.2 / 9.4 (7.4) |
| test_bolus_standard | Field | 13.1 (12.9) | 0.2 | 2.6 / 8.8 | 3.7 / 7.8 | -1.2 | 3.9 / 7.3 (7.4) |

### What the quality measures cost, ms

| body | line and uncut mould | Loft halves | Field halves |
|---|---|---|---|
| chin | 35 | 578 | 545 |
| ear | 31 | 556 | 739 |
| eye | 15 | 436 | 404 |
| larynx_large | 151 | - | 4668 |
| larynx_small | 42 | 728 | 1040 |
| nose | 20 | 333 | 343 |
| scalp | 332 | 1505 | 1646 |
| test_bolus_standard | 77 | 1379 | 2232 |

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Bisector, solid surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|---|
| chin | 331 | 2 / 173 | 1 / 58 | 823 / 441 | 772 / 932 | 157 / 166 |
| ear | 273 | 3 / 75 | 1 / 48 | 381 / 314 | 353 / 486 | 83 / 146 |
| eye | 133 | 1 / 56 | 0 / 35 | 186 / 198 | 185 / 383 | 40 / 94 |
| larynx_large | 3926 | 32 / 493 | 23 / 256 | 2198 / 1336 | 1959 / 2936 | 651 / 542 |
| larynx_small | 929 | 31 / 267 | 4 / 119 | 1043 / 1283 | 1127 / 1549 | 134 / 172 |
| nose | 123 | 1 / 58 | 0 / 42 | 247 / 152 | 232 / 343 | 31 / 86 |
| scalp | 1143 | 33 / 337 | 20 / 126 | 3707 / 1111 | 3991 / 23537 | 611 / 391 |
| test_bolus_standard | 1296 | 6 / 113 | 4 / 252 | 1258 / 2484 | 1210 / 1785 | 275 / 350 |
