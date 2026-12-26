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
| chin | 1 / 1 | 151 | 77.1 / 16.3 | 42 / 8.5 | 33.8 | 80 | 0.01 / 0.32 | 0.7 | 0.54 | 0 | 0 | 11.1 | 8.1 | 1 / 1 / 80 / 13.7 (all loops) |
| ear | 1 / 1 | 137 | 71.5 / 18.2 | 41.7 / 6 | 6.7 | 25 | 0 / 0.08 | 0 | 0.55 | 0 | 0 | 0 | 0 | 0 / 0 / 25 / 0 (all loops) |
| eye | 1 / 1 | 89 | 69.6 / 18.5 | 67.7 / 10.1 | 12.4 | 64 | 0.01 / 0.23 | 0 | 0.52 | 0 | 0 | 4.4 | 0 | 0 / 0 / 64 / 4.4 (all loops) |
| larynx_large | 2 / 2 | 473 | 84.7 / 17.2 | 84.7 / 8.3 | 105.2 | 89 | 0.01 / 0.32 | 0.6 | 0.34 | 327 | 1 | 173.3 | 14.6 | 322 / 9 / 86 / 202 (all loops) |
| ↳ loop 1 | 2 / 2 | 92 | 98.3 / 19.2 | 98 / 15.7 | 19.2 | 80 | 0.01 / 0.36 | 2.2 | 0.31 | 2 | 0 | 17 |  |  |
| larynx_small | 2 / 2 | 222 | 75.1 / 16.3 | 65.3 / 9.6 | 42.7 | 83 | 0.01 / 0.33 | 1.8 | 0.54 | 0 | 0 | 73.4 | 5.6 | 2 / 0 / 88 / 91.6 (all loops) |
| ↳ loop 1 | 2 / 2 | 148 | 50.2 / 15.1 | 35.6 / 9.2 | 22 | 74 | 0 / 0.07 | 0 | 0.73 | 0 | 0 | 12.2 |  |  |
| nose | 1 / 1 | 80 | 36.6 / 15.1 | 20.2 / 6.8 | 14.5 | 44 | 0.01 / 0.07 | 0 | 0.52 | 0 | 0 | 0 | 0 | 0 / 0 / 44 / 0 (all loops) |
| scalp | 1 / 1 | 223 | 47.3 / 6.8 | 14.9 / 2.6 | 67.9 | 50 | 0 / 0.04 | 0 | 0.58 | 0 | 0 | 20 | 9.6 | 0 / 0 / 59 / 76 (all loops) |
| test_bolus_standard | 1 / 1 | 251 | 36.6 / 10.2 | 20.6 / 4.4 | 13.2 | 35 | 0 / 0.05 | 0 | 0.61 | 0 | 0 | 0 | 0 | 0 / 0 / 35 / 0 (all loops) |

## Line consistency: median / max distance from the first trace, mm

| body | run twice | opened again | saved and reopened | turned 30° | turned 60° | turned 90° |
|---|---|---|---|---|---|---|
| chin | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.014 / 0.909 | 0.000 / 0.000 | 0.000 / 0.000 |
| ear | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.029 / 0.810 | 0.027 / 0.806 | 0.000 / 0.000 |
| eye | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.042 / 4.618 | 0.042 / 4.617 | 0.000 / 0.000 |
| larynx_large | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.019 / 1.004 | 0.019 / 1.004 | 0.000 / 0.000 |
| larynx_small | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.031 / 5.242 | 0.001 / 0.087 | 0.000 / 0.000 |
| nose | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.013 / 0.294 | 0.013 / 0.294 | 0.000 / 0.000 |
| scalp | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.002 / 0.006 | 0.000 / 0.001 | 0.000 / 0.000 |
| test_bolus_standard | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.001 | 0.000 / 0.000 | 0.000 / 0.000 |

## Flange flatness (whole flange in brackets)

| body | sweep | median ° | p90 ° | max ° | % area past 45° | steep area by cause, mm² |
|---|---|---|---|---|---|---|
| chin | Loft | 25.1 (19.5) | 37.4 (47.1) | 89.9 (89.9) | 5.2 (10.8) | line climb 48, neither 40.9, seal 1.8 |
| chin | Sweep | 61.1 (58.2) | 76.9 (74) | 89.7 (89.9) | 92.8 (86.9) | neither 1041.1, line climb 125.1 |
| chin | Bisector | 70.5 (66.8) | 87.7 (85.7) | 90 (90) | 97.4 (92.9) | neither 1318.5, line climb 111.7, seal 18 |
| chin | Bisector, solid | 70.5 (66.8) | 87.7 (85.7) | 90 (90) | 97.4 (92.9) | neither 1318.5, line climb 111.7, seal 18 |
| chin | Field | 23.3 (24.9) | 42.8 (51.9) | 73.2 (83.1) | 8.4 (19.7) | line climb 73, neither 81.4, seal 3.4 |
| ear | Loft | 5.2 (4.9) | 9.8 (10.6) | 49.6 (49.6) | 0.2 (0) | neither 2.3 |
| ear | Sweep | 11.7 (11.2) | 18.8 (18.2) | 41.8 (68.1) | 0 (0.3) |  |
| ear | Bisector | 16.9 (16.1) | 30 (32.4) | 81.9 (89.8) | 2.2 (3.6) | neither 31.4 |
| ear | Bisector, solid | 16.9 (16.1) | 30 (32.4) | 81.9 (89.8) | 2.2 (3.6) | neither 31.4 |
| ear | Field | 4.6 (6.3) | 9.7 (21.3) | 48.8 (48.8) | 0.1 (0) | neither 0.8 |
| eye | Loft | 13.2 (11.5) | 29.8 (27.9) | 72.8 (76.5) | 3.2 (2.7) | line climb 33.8, neither 3.8, seal 2.5 |
| eye | Sweep | 23.5 (27.2) | 71.6 (54.1) | 86.2 (90) | 22.1 (17.4) | line climb 130.9, neither 124.3 |
| eye | Bisector | 27.6 (29.4) | 81.9 (76) | 90 (90) | 31 (32.8) | neither 255.9, line climb 114.9, seal 1.3 |
| eye | Bisector, solid | 27.6 (29.4) | 81.9 (76) | 90 (90) | 31 (32.8) | neither 255.9, line climb 114.9, seal 1.3 |
| eye | Field | 13.6 (10.9) | 25.1 (23.8) | 68.3 (68.3) | 2.1 (1) | line climb 20.1, neither 4.7 |
| larynx_large | Loft | 28.5 (33.7) | 77.8 (82.7) | 90 (90) | 35 (40.5) | line climb 7658.7, neither 7110.7, seal 6.9 |
| larynx_large | Sweep | 56 (54.4) | 86.3 (84.8) | 90 (90) | 72 (65.9) | neither 3481, line climb 3354.6 |
| larynx_large | Bisector | 55.4 (49.7) | 87.1 (86.2) | 90 (90) | 68.6 (59.6) | neither 3466.4, line climb 2510.9, seal 9.2 |
| larynx_large | Bisector, solid | 55.4 (49.7) | 87.1 (86.2) | 90 (90) | 68.6 (59.6) | neither 3466.4, line climb 2510.9, seal 9.2 |
| larynx_large | Field | 32.1 (24.7) | 67.7 (67.9) | 87.6 (87.6) | 33.1 (26.6) | line climb 2677.9, neither 2159.7 |
| larynx_small | Loft | 29.2 (28) | 49.4 (53.9) | 89.8 (90) | 13.7 (17) | line climb 344, neither 273.7, seal 7.2 |
| larynx_small | Sweep | 40.4 (61.8) | 77.5 (83.2) | 89.8 (90) | 46 (64.5) | neither 1697.2, line climb 709.5, seal 15.5 |
| larynx_small | Bisector | 49.4 (59.1) | 82.8 (83.3) | 90 (90) | 54 (63.4) | neither 1963.5, line climb 1319.5, seal 10.5 |
| larynx_small | Bisector, solid | 49.4 (59.1) | 82.8 (83.3) | 90 (90) | 54 (63.4) | neither 1963.5, line climb 1319.5, seal 10.5 |
| larynx_small | Field | 28.1 (31.1) | 49.1 (64.4) | 77.5 (77.5) | 14.8 (26.1) | neither 333.8, line climb 339.3, seal 17.8 |
| nose | Loft | 16.5 (13.9) | 30.6 (30.9) | 44.2 (50.5) | 0 (0.3) |  |
| nose | Sweep | 23.4 (23.1) | 32.1 (33.9) | 37 (50.5) | 0 (0.4) |  |
| nose | Bisector | 20.3 (23.4) | 39.5 (46.2) | 73.6 (74.2) | 5.8 (11.2) | neither 40.6 |
| nose | Bisector, solid | 20.3 (23.4) | 39.5 (46.2) | 73.6 (74.2) | 5.8 (11.2) | neither 40.6 |
| nose | Field | 14 (23.1) | 30.2 (53.3) | 51.6 (64.1) | 0.4 (25.4) | neither 2.9 |
| scalp | Loft | 31.5 (27.8) | 42 (41.8) | 50.2 (87.9) | 1.4 (6) | line climb 36.1, seal 5, neither 25 |
| scalp | Sweep | 67.4 (64.7) | 77 (77.7) | 82.6 (88.1) | 89 (76.9) | neither 5112.6, line climb 442.9 |
| scalp | Bisector | 71.6 (68) | 85.9 (84.2) | 90 (90) | 92.8 (84.1) | neither 2907.9, line climb 1674.9, seal 13.7 |
| scalp | Bisector, solid | 71.6 (68) | 85.9 (84.2) | 90 (90) | 92.8 (84.1) | neither 2907.9, line climb 1674.9, seal 13.7 |
| scalp | Field | 28.4 (29.5) | 44.1 (64.3) | 70.8 (80) | 9.2 (25.3) | line climb 298.7, neither 122.7, seal 12.4 |
| test_bolus_standard | Loft | 7.5 (7.1) | 15.3 (16.2) | 36.1 (55.4) | 0 (0.1) |  |
| test_bolus_standard | Sweep | 18.2 (19) | 29.2 (36.6) | 70.1 (79.7) | 0.7 (2.3) | neither 41.3 |
| test_bolus_standard | Bisector | 14.9 (15.1) | 28.5 (30.7) | 75 (87.8) | 4.1 (5.5) | neither 236.3, seal 0.7 |
| test_bolus_standard | Bisector, solid | 14.9 (15.1) | 28.5 (30.7) | 75 (87.8) | 4.1 (5.5) | neither 236.3, seal 0.7 |
| test_bolus_standard | Field | 6.4 (14.5) | 12.5 (31.4) | 42.1 (49.9) | 0 (0) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Loft | 1.5 / 25.6 / 77.3 | 1.1 / 10.5 / 32.6 |
| chin | Sweep | 5.4 / 50.1 / 50.1 | 3.2 / 19.3 / 30.9 |
| chin | Bisector | 2.3 / 35.8 / 72.8 | 2.7 / 37.8 / 105.2 |
| chin | Bisector, solid | 2.3 / 35.8 / 72.8 | 2.7 / 37.8 / 105.2 |
| chin | Field | 1.7 / 28.8 / 64.5 | 1.8 / 35.8 / 60.3 |
| ear | Loft | 1.4 / 21.5 / 47.7 | 0.3 / 3.1 / 45.4 |
| ear | Sweep | 2.6 / 43.7 / 47.2 | 0.8 / 40.5 / 40.5 |
| ear | Bisector | 3.1 / 39 / 72.2 | 3.2 / 16.3 / 51.8 |
| ear | Bisector, solid | 3.1 / 39 / 72.2 | 3.2 / 16.3 / 51.8 |
| ear | Field | 0.4 / 24 / 38.6 | 0.4 / 22.3 / 37.8 |
| eye | Loft | 2.6 / 50.3 / 61.8 | 1 / 6 / 43.4 |
| eye | Sweep | 3.9 / 65.6 / 65.6 | 5.5 / 60.8 / 60.8 |
| eye | Bisector | 2.9 / 23.5 / 87.5 | 2.8 / 15.9 / 36.9 |
| eye | Bisector, solid | 2.9 / 23.5 / 87.5 | 2.8 / 15.9 / 36.9 |
| eye | Field | 1.3 / 22.1 / 48.1 | 1.5 / 35.2 / 80.2 |
| larynx_large | Loft | 3.9 / 62.1 / 177.8 | 4.9 / 63.1 / 177.4 |
| larynx_large | Sweep | 3.8 / 81.2 / 128.5 | 7.5 / 92.8 / 153.1 |
| larynx_large | Bisector | 3.3 / 40.4 / 115.2 | 2.9 / 41.9 / 109.8 |
| larynx_large | Bisector, solid | 3.3 / 40.4 / 115.2 | 2.9 / 41.9 / 109.8 |
| larynx_large | Field | 1.2 / 34.7 / 118 | 1.3 / 41.5 / 136.6 |
| larynx_small | Loft | 1.5 / 25.7 / 45.3 | 1 / 52.6 / 75.9 |
| larynx_small | Sweep | 7.7 / 54.5 / 70.6 | 10.1 / 69.7 / 75.9 |
| larynx_small | Bisector | 2.6 / 49.6 / 139.3 | 2.4 / 44 / 141.5 |
| larynx_small | Bisector, solid | 2.6 / 49.6 / 139.3 | 2.4 / 44 / 141.5 |
| larynx_small | Field | 1.2 / 30.7 / 67.3 | 1.6 / 47.6 / 105.7 |
| nose | Loft | 4.4 / 20.4 / 24.8 | 1.5 / 3.5 / 3.6 |
| nose | Sweep | 4.4 / 13.4 / 13.4 | 1.3 / 1.6 / 1.6 |
| nose | Bisector | 2.7 / 30.6 / 48.4 | 2.7 / 17.4 / 30.1 |
| nose | Bisector, solid | 2.7 / 30.6 / 48.4 | 2.7 / 17.4 / 30.1 |
| nose | Field | 1.6 / 26.2 / 42.2 | 1.8 / 29.4 / 44.6 |
| scalp | Loft | 1.2 / 7.2 / 40.8 | 0.8 / 3.3 / 3.9 |
| scalp | Sweep | 1.7 / 7.1 / 8.4 | 1.4 / 5.3 / 7.4 |
| scalp | Bisector | 2.6 / 20.9 / 71.9 | 2.4 / 22.1 / 57 |
| scalp | Bisector, solid | 2.6 / 20.9 / 71.9 | 2.4 / 22.1 / 57 |
| scalp | Field | 0.7 / 21 / 92.6 | 0.8 / 37.4 / 79.7 |
| test_bolus_standard | Loft | 1 / 11.5 / 15.5 | 0.3 / 1.3 / 1.6 |
| test_bolus_standard | Sweep | 2 / 21.2 / 89.1 | 0.4 / 7.6 / 10.4 |
| test_bolus_standard | Bisector | 1.8 / 32.3 / 103 | 1.2 / 12.2 / 64 |
| test_bolus_standard | Bisector, solid | 1.8 / 32.3 / 103 | 1.2 / 12.2 / 64 |
| test_bolus_standard | Field | 0.3 / 10.7 / 23 | 0.3 / 10.2 / 35 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | 2 (55.5 / 44.4) | 3 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.5 / 44.4 |
| chin | Sweep | 2 (52.3 / 47.6) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 8.2 | 2 | 2.3 | WARN | split 52.3 / 47.6, 2 warning(s) |
| chin | Bisector | 2 (51.7 / 48.3) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 309.6 | 45.3 | 72 | REFUSE | refused: Split.CutterNotSolid |
| chin | Bisector, solid | 2 (51.7 / 48.3) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 309.6 | 45.3 | 87.1 | WARN | split 51.7 / 48.3, 2 warning(s) |
| chin | Field | 2 (55.1 / 44.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.1 / 44.8 |
| ear | Loft | 2 (56.1 / 43.7) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.7 |
| ear | Sweep | 2 (54.8 / 45) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 54.8 / 45 |
| ear | Bisector | 2 (55.4 / 44.3) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterNotSolid |
| ear | Bisector, solid | 2 (55.6 / 44.4) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.6 / 44.4 |
| ear | Field | 2 (56.1 / 43.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.7 |
| eye | Loft | 2 (53.3 / 46.4) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.3 / 46.4 |
| eye | Sweep | 2 (53.4 / 46.3) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.4 / 46.3 |
| eye | Bisector | 2 (54.4 / 45.3) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 108.2 | 14.5 | 55.1 | REFUSE | refused: Split.CutterNotSolid |
| eye | Bisector, solid | 2 (54.6 / 45.4) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 108.2 | 14.5 | 65 | WARN | split 54.6 / 45.4, 2 warning(s) |
| eye | Field | 2 (51.8 / 47.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51.8 / 47.9 |
| larynx_large | Loft | 1 (99.6) | 52 → 52 | yes | 0 | 3730 | yes | -0.22 | yes | 7553.3 | 9005.5 | fewer than two pieces | REFUSE | refused: Split.CutterCrossesItself |
| larynx_large | Sweep | 1 (99.9) | 1 → 1 | yes | 19 | 1206 | yes | 0.04 | yes | 2007.7 | 316 | fewer than two pieces | REFUSE | refused: Split.SealBreached |
| larynx_large | Bisector | 2 (57.5 / 42.5) | 0 → 0 | yes | n/a | 30 | yes | 0 | yes | 2189.5 | 303.3 | 2172.9 | REFUSE | refused: Split.CutterCrossesItself |
| larynx_large | Bisector, solid | 2 (57.5 / 42.5) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 2189.5 | 303.3 | 2340.4 | WARN | split 57.5 / 42.5, 2 warning(s) |
| larynx_large | Field | 2 (60 / 39.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 60 / 39.9 |
| larynx_small | Loft | 2 (52.8 / 47) | 2 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.8 / 47 |
| larynx_small | Sweep | 2 (57.5 / 42.2) | 0 → 0 | yes | 18 | 8 | yes | 0 | yes | 314.8 | 22.3 | 220.3 | REFUSE | refused: Split.SealBreached |
| larynx_small | Bisector | 2 (56.3 / 43.4) | 0 → 0 | yes | n/a | 225 | NO | 0 | yes | 1122.3 | 260.8 | 1000.5 | REFUSE | refused: Split.CutterNotSolid |
| larynx_small | Bisector, solid | 2 (56.5 / 43.5) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 1122.3 | 260.8 | 1071.6 | WARN | split 56.5 / 43.5, 2 warning(s) |
| larynx_small | Field | 2 (52.6 / 47.2) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.6 / 47.2 |
| nose | Loft | 2 (56.7 / 43.2) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.7 / 43.2 |
| nose | Sweep | 2 (58.1 / 41.7) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 58.1 / 41.7 |
| nose | Bisector | 2 (57.4 / 42.5) | 0 → 0 | yes | n/a | 11 | NO | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterNotSolid |
| nose | Bisector, solid | 2 (57.5 / 42.5) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 57.5 / 42.5 |
| nose | Field | 2 (56.7 / 43.1) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.7 / 43.1 |
| scalp | Loft | 2 (62.3 / 37.6) | 1 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 62.3 / 37.6 |
| scalp | Sweep | 2 (50.5 / 49.4) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.5 / 49.4 |
| scalp | Bisector | 2 (50.6 / 49.3) | 0 → 0 | yes | n/a | 19 | NO | 0 | yes | 313.7 | 39.8 | 27.2 | REFUSE | refused: Split.CutterNotSolid |
| scalp | Bisector, solid | 2 (50.7 / 49.3) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 313.7 | 39.8 | 46 | WARN | split 50.7 / 49.3, 2 warning(s) |
| scalp | Field | 2 (61.5 / 38.4) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 61.5 / 38.4 |
| test_bolus_standard | Loft | 2 (52.7 / 47.1) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.7 / 47.1 |
| test_bolus_standard | Sweep | 2 (56.5 / 43.3) | 0 → 0 | yes | 0 | 77 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterCrossesItself |
| test_bolus_standard | Bisector | 2 (52.9 / 47) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.9 / 47 |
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
edge if, where its mating face runs out of the mould, 2 mm or more of that edge in one stretch is under 60° inside
the half, and a thin end if along the pull it is anywhere under 0.8 of the mould's wall thick behind its cavity, which
no wall cures: both come of the halves pulling apart at a slant to the way the mould was carried up;
a line is curved if it lies more than 5 mm (RMS)
from the plane that fits it best, which is the shape of the body and of where the line was traced, so every
split through that line curves as much and only a different line would not; a
face is curved if it leaves the line's own range of heights by more than 2 mm or lies more than 1 mm (RMS)
further from flat than its line does, which is bending the line did not ask for. Every figure is defined
under Quality below, and drawn in `<body>-halves.jpg`, `<body>-standing.jpg` and `<body>-halves-detail.jpg`.

| body | sweep | mould wall / base mm (wall as % of the mould's longest side) | thinnest section of the thinner half: % of its longest side (mm) | land: p10 as % of the mould's longest side; p10 / median mm (% of line under 2 mm) | standing, the worse half: tips at ° (height ÷ narrowest footprint) | traced line: wobble RMS mm, sharp turns per 100 mm | line as cut: wobble RMS mm, furthest off the traced mm | lip under 30°, % of the worse half's edge | mating face: p99 mm, roughest 2 mm patch RMS mm | under 1 mm made by the cut, mm² (largest patch mm², its median mm) | holes through the mating face (nearest to the cavity mm) | knife edge, the worse half: sharpest °; under 60° mm (% of the exit curve); under 45° mm | thin end, upper / lower: of the wall (mm); pull off square ° | curving: line off flat RMS mm; face past the line: overshoot mm, off flat RMS face − line mm | quality |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | 2 / 2 (2.1%) | **1.1** (1.02) | **3.0**; 2.8 / 4.9 (1.4) | 27 (2.1) | **0.25**, **5.1** | 0.28, 2.9 | **18** | **0.10**, 0.17 | **1591** (644, 0.49) | 0 | 13; **136** (43); 110 | **0.00** (0) / **0.00** (0); 31 | **8.7**; 0.1, -1.6 | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line |
| chin | Field | 2 / 2 (2.1%) | **0.8** (0.8) | **3.6**; 3.4 / 5.7 (0) | 27 (2) | **0.25**, **5.1** | 0.26, 2.1 | **26** | **0.15**, 0.17 | **2084** (808, 0.39) | **2** (1.0) | 12; **174** (55); 140 | **0.00** (0) / **0.00** (0); 26 | **8.7**; 1.7, -0.6 | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, hole, knife edge, thin end, curved line |
| ear | Loft | 2 / 2 (2.4%) | **2.4** (2) | **2.6**; 2.1 / 4.4 (6.9) | **7** (6.8) | **0.25**, **6.5** | 0.27, 0.5 | 0 | 0.09, 0.11 | **89** (78, 0.47) | 0 | 29; **45** (16); 35 | **0.67** (1.3) / **0.00** (0); 3 | 1.8; 0.1, 0.2 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end |
| ear | Field | 2 / 2 (2.4%) | **2.4** (2) | **2.6**; 2.2 / 4.4 (6.5) | **7** (6.9) | **0.25**, **6.5** | 0.27, 0.5 | 0 | **0.10**, 0.16 | **93** (85, 0.36) | 0 | 31; **44** (15); 42 | 0.86 (1.7) / **0.00** (0); 3 | 1.8; 0.5, 0.1 | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end |
| eye | Loft | 2 / 2 (3.2%) | **2.7** (1.66) | **3.8**; 2.4 / 5.3 (5.1) | **9** (3.9) | **0.30**, **7.4** | 0.35, 2.3 | 6 | **0.11**, 0.10 | **216** (64, 0.5) | 0 | 39; **35** (16); 9 | **0.00** (0) / **0.00** (0); 0 | 3.6; 0.1, -0.1 | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end |
| eye | Field | 2 / 2 (3.2%) | **2.0** (1.27) | **3.8**; 2.4 / 5.5 (4.6) | **6** (6.5) | **0.30**, **7.4** | 0.32, 1.3 | 3 | **0.13**, 0.16 | **243** (65, 0.66) | 0 | 21; **20** (9); 10 | **0.00** (0) / **0.17** (0.3); 0 | 3.6; 0.0, -0.6 | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end |
| larynx_large | Loft | 2 / 2 (0.9%) | - | - | - | - | - | - | - | - | - | - | - | - | not measured: 1 piece(s) |
| larynx_large | Field | 2 / 2 (0.9%) | **1.0** (2.34) | **1.3**; 3.1 / 9.2 (0.3) | 33 (1.4) | **0.30**, **7.7** | 0.34, **6.4** | 5 | **0.17**, **0.32** | **1815** (579, 0.35) | 0 | 20; **99** (15); 53 | **0.00** (0) / **0.00** (0); 22 | **21.4**; 0.9, **1.7** | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line, curved face |
| larynx_small | Loft | 2 / 2 (2.1%) | **2.5** (2.39) | **3.2**; 3.1 / 9.0 (0) | 17 (3.4) | **0.32**, **10.2** | 0.30, **6.9** | 3 | **0.14**, **0.21** | **413** (153, 0.5) | 0 | 17; **34** (8); 29 | **0.00** (0) / **0.00** (0); 2 | **12.2**; 0.0, -1.8 | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line |
| larynx_small | Field | 2 / 2 (2.1%) | **2.4** (2.24) | **3.1**; 3.0 / 7.8 (0) | 17 (3.5) | **0.32**, **10.2** | 0.30, 2.9 | 6 | **0.17**, **0.28** | **392** (120, 0.35) | 0 | 20; **32** (8); 22 | **0.00** (0) / **0.32** (0.6); 4 | **12.2**; 1.7, -1.6 | thin for its size, narrow land, noisy line, rough, thin flap, knife edge, thin end, curved line |
| nose | Loft | 2 / 2 (3.6%) | **3.4** (1.93) | **3.4**; 1.9 / 2.5 (23.7) | **2** (5.5) | **0.25**, **7.1** | 0.24, 0.3 | 0 | 0.07, 0.05 | 21 (11, 0.48) | 0 | 42; **14** (7); 4 | **0.16** (0.3) / 1.20 (2.4); 3 | 4.1; 0.1, -0.9 | thin for its size, narrow land, would tip, noisy line, knife edge, thin end |
| nose | Field | 2 / 2 (3.6%) | **3.4** (1.91) | **3.6**; 2.0 / 2.6 (8.3) | **3** (5.4) | **0.25**, **7.1** | 0.24, 0.6 | 0 | **0.11**, 0.15 | **45** (15, 0.65) | 0 | 49; **11** (6); 0 | **0.53** (1.1) / 1.22 (2.4); 3 | 4.1; 0.0, -1.1 | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end |
| scalp | Loft | 2 / 2 (1.3%) | **1.3** (1.96) | **1.9**; 2.9 / 6.4 (0) | 14 (2.1) | 0.12, 0.8 | 0.16, 2.4 | **28** | 0.03, 0.11 | **1409** (711, 0.21) | 0 | 48; **126** (23); 0 | **0.00** (0) / **0.71** (1.4); 14 | **17.1**; 0.1, -4.2 | thin for its size, narrow land, sharp lip, thin flap, knife edge, thin end, curved line |
| scalp | Field | 2 / 2 (1.3%) | **1.3** (1.97) | **1.8**; 2.8 / 6.5 (0) | 14 (2.1) | 0.12, 0.8 | 0.13, 1.4 | 1 | **0.12**, 0.15 | **750** (444, 0.18) | **1** (2.3) | 45; **96** (17); 0 | **0.00** (0) / **0.60** (1.2); 4 | **17.1**; 1.3, -4.3 | thin for its size, narrow land, rough, thin flap, hole, knife edge, thin end, curved line |
| test_bolus_standard | Loft | 2 / 2 (1.4%) | **1.6** (2.23) | **2.3**; 3.1 / 9.1 (1.2) | **4** (8) | 0.18, 4.1 | 0.16, 0.2 | 0 | 0.03, 0.03 | **93** (32, 0.51) | 0 | 46; **39** (8); 0 | **0.08** (0.2) / **0.00** (0); 1 | 3.8; 0.1, -0.8 | thin for its size, narrow land, would tip, thin flap, knife edge, thin end |
| test_bolus_standard | Field | 2 / 2 (1.4%) | **1.6** (2.23) | **2.3**; 3.2 / 9.1 (1) | **3** (8.8) | 0.18, 4.1 | 0.16, 0.4 | 1 | 0.04, 0.10 | **75** (47, 0.4) | 0 | 44; **29** (6); 11 | **0.46** (0.9) / **0.00** (0); 1 | 3.8; 0.2, -1.2 | thin for its size, narrow land, would tip, thin flap, knife edge, thin end |

## Height field: where the body is really parted

Every other sweep's flange starts at the traced line, so it parts the body on it. A height field parts the body
where its surface meets the skin, which is the traced line only where the surface was held to it. The rim wall
is the strip between the rim's two creases, about a millimetre wide; the traced line's own figure beside it is
what the test makes of a line known to be in the wall.

| body | slope limit ° | held to the line (within mm) | cell mm | parted along mm (traced mm) | off the traced line: mean / p90 / max mm | % of its length past 1 mm | % past 3 mm | % outside the rim wall (the traced line by the same test) |
|---|---|---|---|---|---|---|---|---|
| chin | 90 | yes (its range in a cell) | 1 | 302 (292) | 0.24 / 0.52 / 2.2 | 4.1 | 0 | 8.1 (3.5) |
| ear | 90 | yes (its range in a cell) | 1 | 266 (260) | 0.11 / 0.27 / 1.1 | 0.1 | 0 | 15.1 (8) |
| eye | 90 | yes (its range in a cell) | 1 | 178 (175) | 0.19 / 0.45 / 1.7 | 3.1 | 0 | 16.8 (14.5) |
| larynx_large | 90 | yes (its range in a cell) | 1 | 1029 (972) | 0.81 / 3.04 / 6.5 | 20.3 | 10.5 | 5.8 (3.7) |
| larynx_small | 90 | yes (its range in a cell) | 1 | 520 (499) | 0.38 / 0.94 / 3.3 | 8.2 | 0.2 | 61.9 (57.8) |
| nose | 90 | yes (its range in a cell) | 1 | 170 (170) | 0.19 / 0.41 / 0.7 | 0 | 0 | 6.5 (6.2) |
| scalp | 90 | yes (its range in a cell) | 1 | 504 (500) | 0.17 / 0.35 / 1.6 | 1.1 | 0 | 11.3 (10.1) |
| test_bolus_standard | 90 | yes (its range in a cell) | 1 | 415 (415) | 0.07 / 0.16 / 0.4 | 0 | 0 | 14.6 (15.1) |

## Height field: the axis it is built on, and the line along it

A height field through the line is at least as steep as the line climbs, and cannot follow two stretches of
line that lie one over the other. Both are the line seen along the axis, so this is the floor under the sweep.

| body | axis chosen for | off the line's fitted normal ° | footprint crossings (one loop over another) | line past 45° mm | steepest climb ° | height range mm | least skin held wrong over this axis, % of body |
|---|---|---|---|---|---|---|---|
| chin | the line's plane | 0 | 1 (0) | 13.7 | 79.9 | 29.4 | 0.1 |
| ear | the line's plane | 0 | 0 (0) | 0 | 25 | 6.7 | 0 |
| eye | the line's plane | 0 | 0 (0) | 4.4 | 63.9 | 12.4 | 0.1 |
| larynx_large | the line's plane | 0 | 9 (0) | 202 | 85.8 | 84.9 | 2 |
| larynx_small | the line's plane | 0 | 0 (0) | 91.6 | 88.4 | 43.1 | 0.2 |
| nose | the line's plane | 0 | 0 (0) | 0 | 43.8 | 14.5 | 0.1 |
| scalp | the line's plane | 0 | 0 (0) | 76 | 59.3 | 54.3 | 0 |
| test_bolus_standard | the line's plane | 0 | 0 (0) | 0 | 35.3 | 13.2 | 0.1 |

## Cavity: the body's own skin a half holds the wrong way round

Skin facing down the axis in the half that lifts off up it, or up in the half that comes away down: the cast has
to be flexed out of it whatever the flange does. The last column is the least any height field over this axis
could leave, so the part of the figure that belongs to the body and the axis rather than to the split.

| body | sweep | body skin mm² | held, upper / lower half mm² | % of body | held past 10° mm² | % of body | least possible over this axis mm² (% of body), past 10° mm² (%) |
|---|---|---|---|---|---|---|---|
| chin | Loft | 13313 | 156 / 534 | 5.2 | 643 | 4.8 | 5 (0), 5 (0) |
| chin | Sweep | 13313 | 156 / 608 | 5.7 | 718 | 5.4 | 5 (0), 5 (0) |
| chin | Bisector | 13313 | 176 / 614 | 5.9 | 733 | 5.5 | 5 (0), 5 (0) |
| chin | Bisector, solid | 13313 | 176 / 608 | 5.9 | 727 | 5.5 | 5 (0), 5 (0) |
| chin | Field | 13313 | 168 / 605 | 5.8 | 719 | 5.4 | 5 (0), 5 (0) |
| ear | Loft | 11035 | 143 / 142 | 2.6 | 102 | 0.9 | 5 (0), 5 (0) |
| ear | Sweep | 11035 | 142 / 144 | 2.6 | 102 | 0.9 | 5 (0), 5 (0) |
| ear | Bisector | 11035 | 144 / 145 | 2.6 | 104 | 0.9 | 5 (0), 5 (0) |
| ear | Bisector, solid | 11035 | 157 / 140 | 2.7 | 105 | 0.9 | 5 (0), 5 (0) |
| ear | Field | 11035 | 140 / 145 | 2.6 | 103 | 0.9 | 5 (0), 5 (0) |
| eye | Loft | 4711 | 121 / 200 | 6.8 | 194 | 4.1 | 7 (0.1), 0 (0) |
| eye | Sweep | 4711 | 137 / 202 | 7.2 | 212 | 4.5 | 7 (0.1), 0 (0) |
| eye | Bisector | 4711 | 138 / 201 | 7.2 | 212 | 4.5 | 7 (0.1), 0 (0) |
| eye | Bisector, solid | 4711 | 145 / 193 | 7.2 | 210 | 4.5 | 7 (0.1), 0 (0) |
| eye | Field | 4711 | 124 / 191 | 6.7 | 187 | 4 | 7 (0.1), 0 (0) |
| larynx_large | Loft | - | not two halves | - | - | - | 595 (1.3), 253 (0.6) |
| larynx_large | Sweep | - | not two halves | - | - | - | 595 (1.3), 253 (0.6) |
| larynx_large | Bisector | 44343 | 2391 / 1901 | 9.7 | 3479 | 7.8 | 595 (1.3), 253 (0.6) |
| larynx_large | Bisector, solid | 44343 | 2408 / 1894 | 9.7 | 3489 | 7.9 | 595 (1.3), 253 (0.6) |
| larynx_large | Field | 44343 | 2254 / 1716 | 9 | 3174 | 7.2 | 595 (1.3), 253 (0.6) |
| larynx_small | Loft | 13617 | 381 / 208 | 4.3 | 246 | 1.8 | 23 (0.2), 3 (0) |
| larynx_small | Sweep | 13617 | 715 / 170 | 6.5 | 509 | 3.7 | 23 (0.2), 3 (0) |
| larynx_small | Bisector | 13617 | 775 / 176 | 7 | 605 | 4.4 | 23 (0.2), 3 (0) |
| larynx_small | Bisector, solid | 13617 | 793 / 171 | 7.1 | 615 | 4.5 | 23 (0.2), 3 (0) |
| larynx_small | Field | 13617 | 653 / 190 | 6.2 | 493 | 3.6 | 23 (0.2), 3 (0) |
| nose | Loft | 5950 | 38 / 106 | 2.4 | 42 | 0.7 | 4 (0.1), 0 (0) |
| nose | Sweep | 5950 | 38 / 108 | 2.5 | 44 | 0.7 | 4 (0.1), 0 (0) |
| nose | Bisector | 5950 | 38 / 108 | 2.5 | 43 | 0.7 | 4 (0.1), 0 (0) |
| nose | Bisector, solid | 5950 | 38 / 101 | 2.3 | 38 | 0.6 | 4 (0.1), 0 (0) |
| nose | Field | 5950 | 22 / 106 | 2.2 | 42 | 0.7 | 4 (0.1), 0 (0) |
| scalp | Loft | 41998 | 1186 / 1 | 2.8 | 1059 | 2.5 | 12 (0), 0 (0) |
| scalp | Sweep | 41998 | 1247 / 1 | 3 | 1119 | 2.7 | 12 (0), 0 (0) |
| scalp | Bisector | 41998 | 1223 / 1 | 2.9 | 1073 | 2.6 | 12 (0), 0 (0) |
| scalp | Bisector, solid | 41998 | 1245 / 1 | 3 | 1095 | 2.6 | 12 (0), 0 (0) |
| scalp | Field | 41998 | 1145 / 1 | 2.7 | 995 | 2.4 | 12 (0), 0 (0) |
| test_bolus_standard | Loft | 32727 | 580 / 607 | 3.6 | 372 | 1.1 | 35 (0.1), 0 (0) |
| test_bolus_standard | Sweep | 32727 | 576 / 611 | 3.6 | 374 | 1.1 | 35 (0.1), 0 (0) |
| test_bolus_standard | Bisector | 32727 | 582 / 630 | 3.7 | 392 | 1.2 | 35 (0.1), 0 (0) |
| test_bolus_standard | Bisector, solid | 32727 | 582 / 626 | 3.7 | 389 | 1.2 | 35 (0.1), 0 (0) |
| test_bolus_standard | Field | 32727 | 580 / 616 | 3.7 | 375 | 1.1 | 35 (0.1), 0 (0) |

## Where the verdict and what Apply returns disagree, and why each fails

- **chin / Sweep** - WARN: flange doubles back; halves foul when pulled. Apply: split 52.3 / 47.6, 2 warning(s). Best other direction leaves 0 mm² facing away, 27.9° off the axis.
- **chin / Bisector** - REFUSE: cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 255.7 mm² facing away, 10.1° off the axis.
- **chin / Bisector, solid** - WARN: flange doubles back; halves foul when pulled. Apply: split 51.7 / 48.3, 2 warning(s). Best other direction leaves 255.7 mm² facing away, 10.1° off the axis.
- **ear / Bisector** - REFUSE: cutter not a clean solid. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **eye / Bisector** - REFUSE: cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 19.6° off the axis.
- **eye / Bisector, solid** - WARN: flange doubles back; halves foul when pulled. Apply: split 54.6 / 45.4, 2 warning(s). Best other direction leaves 0 mm² facing away, 19.6° off the axis.
- **larynx_large / Loft** - REFUSE: 1 piece(s); specks; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 6047.5 mm² facing away, 21° off the axis.
- **larynx_large / Sweep** - REFUSE: 1 piece(s); specks; seal breached; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.SealBreached. Best other direction leaves 1103.7 mm² facing away, 42° off the axis.
- **larynx_large / Bisector** - REFUSE: cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 1161 mm² facing away, 46° off the axis.
- **larynx_large / Bisector, solid** - WARN: flange doubles back; halves foul when pulled. Apply: split 57.5 / 42.5, 2 warning(s). Best other direction leaves 1161 mm² facing away, 46° off the axis.
- **larynx_small / Sweep** - REFUSE: seal breached; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.SealBreached. Best other direction leaves 245.4 mm² facing away, 19.3° off the axis.
- **larynx_small / Bisector** - REFUSE: cutter crosses itself; cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 801.3 mm² facing away, 24.9° off the axis.
- **larynx_small / Bisector, solid** - WARN: flange doubles back; halves foul when pulled. Apply: split 56.5 / 43.5, 2 warning(s). Best other direction leaves 801.3 mm² facing away, 24.9° off the axis.
- **nose / Bisector** - REFUSE: cutter crosses itself; cutter not a clean solid. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **scalp / Bisector** - REFUSE: cutter crosses itself; cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 190.4 mm² facing away, 38.4° off the axis.
- **scalp / Bisector, solid** - WARN: flange doubles back; halves foul when pulled. Apply: split 50.7 / 49.3, 2 warning(s). Best other direction leaves 190.4 mm² facing away, 38.4° off the axis.
- **test_bolus_standard / Sweep** - REFUSE: cutter crosses itself. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 0 mm² facing away, 0.9° off the axis.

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
  of the body's, which is what `FABOLUS_SCORECARD_WALL=5%` sets; `1.5%+15` is 1.5% and 15 mm more). The *land*, as a share of the mould's longest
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
  single stretch under 45° and under 60°, with where each is. Pieces under an angle that share a corner are one stretch, and a stretch
  under 1 mm is not counted as one. A piece at 170° or more is no edge and is left out of the curve: it is a face
  of the outer wall the cut moved by more than a hundredth of a millimetre, lying flush with the wall beside it.
  The angle is of the edge itself. A half that tapers to a narrow flat, or to a point where three faces meet, can
  look as sharp as a blade and have no edge under 45°; the thin end, below, is what
  says that. The two halves' angles at one place add to a half turn, so a blade on one half is a blunt edge on the
  other at the same place. A thicker wall does not take a knife edge away: the angle is how the mating face lies
  against the outside where it meets it, and more wall is more of the same slant, so the blade is longer.
  The back of a feather lies within a hundredth of a millimetre of the mould's own face; it is told from that
  face by facing the other way, and counted as mating face.
- **Thin end.** A mould is its outline carried straight up z, with the cavity a wall's width inside it all
  round. *Pull off square* is the angle between the parting axis and the plane square to z: at 0° the halves
  pull apart sideways and the mating face stands upright in the block; at 20° it leans 20°, runs through the block
  at a slant, and each half is thick at one end and thin at the other. The *thin end* is how thick a half is
  along the pull where it is thinnest. The half is crossed by level lines that run the way the pull does as seen
  from above, one a millimetre or so across the width of the cavity it holds and from the mould's base to its
  top; on each, how much of the half the line passes through. A line that passes through the cavity measures the
  wall the mould has behind it, which no parting surface changes: it has a column of its own and is no part of the
  thin end. Of the lines that miss the cavity the least is given three times: a quarter of a
  millimetre inside the mould's top, the same inside its base, and anywhere between, which is where a half whose
  mating face runs out through its own side wall comes to nothing; each in millimetres and as a multiple of the
  wall the mould was built with. A half as thick as the wall behind its cavity that keeps that to both ends
  scores 1 or more; a mating face that stays square to a leaning pull beyond the line leaves about 1 less the
  tangent of the lean at one end; a half that does not reach an end scores 0 there. Only the width of the cavity
  is crossed: every half of a rounded mould narrows to nothing along the pull at its two sides, where its wall
  turns to meet the mating face square, and that is a corner and no thin end. A line thinner than both its
  neighbours across the width is taken as they are, and a line that meets a channel's bore is left out. *Mating
  face's lean there* is how the mating face stands within a wall and a half of the thinnest place: its lean from
  z, the middle one by area. 0° is a face that runs straight up the mould and would keep the whole wall; the pull's
  own lean is a face square to the pull; more is a face leaning further over than square, which is how a half
  comes to a point. Beside it, *thin end ÷ thick end by area*: the area the half has of the flat end of the mould
  it has less of, over the area it has of the other.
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
| chin | 0 | 292 | 0.247 / 0.58 / 1.15 | (-23.5, -13.1, -27) | 15 (5.1) | 151 | 419 | 8.7 / 15.8 |
| ear | 0 | 260 | 0.254 / 0.52 / 1.15 | (0.9, 28.1, 0.3) | 17 (6.5) | 310 | 517 | 1.8 / 4 |
| eye | 0 | 175 | 0.302 / 0.65 / 1.16 | (13.8, 2.3, -21.6) | 13 (7.4) | 196 | 549 | 3.6 / 7 |
| larynx_large | 0 | 856 | 0.285 / 0.61 / 0.97 | (46.4, -0.3, 24.2) | 66 (7.7) | 278 | 561 |  |
| ↳ | 1 | 116 | 0.413 / 0.83 / 1.3 | (-18.2, -10.3, -39.5) | 9 (7.7) | 374 | 813 |  |
| ↳ | all | 972 | 0.303 / 0.63 / 1.3 | (-18.2, -10.3, -39.5) | 75 (7.7) | 289 | 591 | 21.4 / 42.7 |
| larynx_small | 0 | 340 | 0.290 / 0.54 / 1 | (-34.7, -3.6, 18.6) | 31 (9.1) | 306 | 628 |  |
| ↳ | 1 | 160 | 0.369 / 0.66 / 0.92 | (33.5, -3.6, 2.4) | 20 (12.5) | 406 | 831 |  |
| ↳ | all | 499 | 0.318 / 0.58 / 1 | (-34.7, -3.6, 18.6) | 51 (10.2) | 338 | 693 | 12.2 / 26.4 |
| nose | 0 | 170 | 0.247 / 0.44 / 0.65 | (-19.6, 6.1, 13.6) | 12 (7.1) | 171 | 500 | 4.1 / 7.8 |
| scalp | 0 | 500 | 0.116 / 0.16 / 0.84 | (73.4, -54.3, -23) | 4 (0.8) | 41 | 149 | 17.1 / 33.2 |
| test_bolus_standard | 0 | 415 | 0.184 / 0.37 / 0.71 | (32.2, 4.3, 59.4) | 17 (4.1) | 212 | 389 | 3.8 / 8 |

### The line as cut: the edge where the mating face meets the cavity

| body | sweep | half | length mm (pieces) | fragments (mm) | wobble RMS / p95 / max mm | sharp turns per 100 mm | zigzag ° per 100 mm | off the traced line: mean / max mm | furthest off at | lip angle: p10 / median ° | % of edge with a lip under 30° / 45° |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 304 (1) | 0 (0) | 0.266 / 0.63 / 1.18 | 5.9 | 243 | 0.3 / 2.9 | (-46.1, 16.7, -19) | 76 / 105 | 0 / 3 |
| chin | Loft | lower | 310 (1) | 0 (0) | 0.278 / 0.65 / 1.27 | 5.5 | 318 | 0.33 / 2.9 | (-46.1, 16.4, -19.1) | 20 / 75 | 18 / 24 |
| chin | Field | upper | 297 (1) | 0 (0) | 0.263 / 0.68 / 1.3 | 3 | 215 | 0.25 / 1.9 | (-44.4, 17.1, -20.3) | 32 / 144 | 7 / 18 |
| chin | Field | lower | 298 (1) | 0 (0) | 0.262 / 0.64 / 1.41 | 4 | 209 | 0.23 / 2.1 | (-44.6, 17.2, -20.3) | 26 / 37 | 26 / 61 |
| ear | Loft | upper | 231 (2) | 1 (0) | 0.260 / 0.54 / 1.06 | 7.8 | 341 | 0.1 / 0.5 | (-2.1, 36.6, -11.4) | 73 / 88 | 0 / 0 |
| ear | Loft | lower | 232 (1) | 0 (0) | 0.270 / 0.55 / 1.06 | 8.2 | 355 | 0.1 / 0.5 | (-2, 36.6, -11.4) | 79 / 93 | 0 / 0 |
| ear | Field | upper | 230 (1) | 0 (0) | 0.272 / 0.56 / 1.04 | 8.3 | 341 | 0.13 / 0.5 | (-2.1, 36.6, -11.4) | 78 / 92 | 0 / 0 |
| ear | Field | lower | 230 (1) | 0 (0) | 0.272 / 0.55 / 1.04 | 8.3 | 341 | 0.12 / 0.5 | (-2, 36.6, -11.4) | 71 / 89 | 0 / 0 |
| eye | Loft | upper | 175 (2) | 2 (0) | 0.327 / 0.68 / 1.41 | 6.8 | 228 | 0.2 / 2.3 | (19, -4.3, -16.8) | 75 / 93 | 6 / 7 |
| eye | Loft | lower | 177 (2) | 1 (0) | 0.349 / 0.73 / 1.43 | 5.6 | 260 | 0.17 / 1.3 | (18.3, -4.4, -16) | 67 / 87 | 0 / 3 |
| eye | Field | upper | 172 (1) | 0 (0) | 0.325 / 0.69 / 1.41 | 5.8 | 180 | 0.21 / 1.3 | (14.7, -1.2, -20.9) | 71 / 102 | 3 / 6 |
| eye | Field | lower | 172 (1) | 1 (1) | 0.317 / 0.68 / 1.25 | 6.4 | 179 | 0.19 / 1.3 | (14.5, -0.6, -21.4) | 59 / 80 | 0 / 3 |
| larynx_large | Field | upper | 985 (6) | 4 (11) | 0.335 / 0.65 / 1.43 | 9.7 | 388 | 0.85 / 6.4 | (45.8, -30.1, 38.7) | 39 / 85 | 5 / 16 |
| larynx_large | Field | lower | 985 (7) | 5 (13) | 0.334 / 0.65 / 1.46 | 10 | 385 | 0.85 / 6.4 | (45.9, -30, 38.8) | 58 / 99 | 0 / 2 |
| larynx_small | Loft | upper | 487 (4) | 0 (0) | 0.277 / 0.51 / 0.92 | 8.4 | 291 | 0.6 / 6.8 | (-36, 0.3, 6.9) | 50 / 88 | 3 / 8 |
| larynx_small | Loft | lower | 503 (4) | 19 (62) | 0.300 / 0.54 / 1.54 | 8.5 | 401 | 0.58 / 6.9 | (-36.2, -0.2, 3.8) | 57 / 101 | 0 / 2 |
| larynx_small | Field | upper | 491 (5) | 3 (3) | 0.303 / 0.56 / 1.2 | 8.4 | 297 | 0.37 / 2.9 | (-33.9, -6.1, -2.2) | 45 / 86 | 6 / 10 |
| larynx_small | Field | lower | 490 (4) | 0 (0) | 0.304 / 0.56 / 1.2 | 8.8 | 297 | 0.37 / 2.8 | (-33.6, -6.1, -2) | 48 / 95 | 1 / 7 |
| nose | Loft | upper | 163 (3) | 1 (0) | 0.238 / 0.42 / 0.65 | 6.1 | 130 | 0.08 / 0.2 | (11.2, 14.2, 25.1) | 76 / 86 | 0 / 0 |
| nose | Loft | lower | 166 (4) | 2 (2) | 0.228 / 0.41 / 0.66 | 6 | 200 | 0.09 / 0.3 | (11.3, 14.1, 25.1) | 79 / 97 | 0 / 0 |
| nose | Field | upper | 162 (2) | 0 (0) | 0.240 / 0.49 / 0.64 | 6.8 | 124 | 0.2 / 0.6 | (-20.2, 0.5, 6.5) | 85 / 95 | 0 / 0 |
| nose | Field | lower | 161 (2) | 0 (0) | 0.241 / 0.49 / 0.64 | 6.8 | 124 | 0.18 / 0.6 | (-20.2, 0.4, 6.5) | 76 / 87 | 0 / 0 |
| scalp | Loft | upper | 515 (1) | 1 (1) | 0.160 / 0.28 / 1.29 | 1.6 | 188 | 0.16 / 2.4 | (-75.2, -54, -24.7) | 15 / 69 | 28 / 40 |
| scalp | Loft | lower | 525 (4) | 7 (18) | 0.164 / 0.34 / 1.3 | 1.5 | 184 | 0.12 / 2.3 | (-75.1, -54.2, -24.4) | 93 / 105 | 0 / 0 |
| scalp | Field | upper | 503 (1) | 0 (0) | 0.129 / 0.16 / 1.06 | 0.4 | 105 | 0.19 / 1.4 | (74.5, -54.6, -24.9) | 35 / 44 | 1 / 52 |
| scalp | Field | lower | 502 (1) | 0 (0) | 0.129 / 0.16 / 0.97 | 0.4 | 107 | 0.17 / 1.3 | (74.4, -54.6, -24.9) | 117 / 138 | 0 / 0 |
| test_bolus_standard | Loft | upper | 406 (2) | 2 (10) | 0.160 / 0.32 / 0.47 | 3 | 274 | 0.06 / 0.2 | (-63.9, 13.2, -3.9) | 75 / 85 | 0 / 0 |
| test_bolus_standard | Loft | lower | 397 (2) | 1 (9) | 0.161 / 0.32 / 0.47 | 2.5 | 177 | 0.07 / 0.2 | (-54.4, 10.2, -33.7) | 77 / 100 | 0 / 0 |
| test_bolus_standard | Field | upper | 392 (2) | 1 (9) | 0.159 / 0.34 / 0.74 | 2 | 170 | 0.09 / 0.4 | (-60.1, 14.9, -15.6) | 78 / 92 | 0 / 0 |
| test_bolus_standard | Field | lower | 391 (2) | 1 (9) | 0.156 / 0.34 / 0.48 | 2.3 | 164 | 0.09 / 0.3 | (34.5, 3, -49.6) | 75 / 88 | 1 / 2 |

### Mating face roughness

| body | sweep | half | mating face mm² | RMS / p99 / max mm | along the axis: RMS / p99 mm | roughest 2 mm patch RMS mm | at | % not measured |
|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 1711 | 0.024 / 0.1 / 0.42 | 0.043 / 0.18 | 0.16 | (-24.4, -13.5, -28) | 0 |
| chin | Loft | lower | 1699 | 0.024 / 0.1 / 0.4 | 0.044 / 0.19 | 0.17 | (-24.3, -13.6, -27.9) | 0 |
| chin | Field | upper | 1879 | 0.038 / 0.15 / 0.34 | 0.046 / 0.18 | 0.17 | (-24.7, -15, -28.5) | 0 |
| chin | Field | lower | 1860 | 0.037 / 0.15 / 0.36 | 0.045 / 0.17 | 0.17 | (-24.7, -15.1, -28.4) | 0 |
| ear | Loft | upper | 1481 | 0.021 / 0.09 / 0.21 | 0.021 / 0.1 | 0.11 | (-0.1, 31.2, -0.7) | 0 |
| ear | Loft | lower | 1474 | 0.020 / 0.09 / 0.23 | 0.021 / 0.09 | 0.11 | (0.1, 31, -0.7) | 0 |
| ear | Field | upper | 1496 | 0.023 / 0.1 / 0.4 | 0.023 / 0.1 | 0.15 | (-0.1, 32.5, -1.5) | 0 |
| ear | Field | lower | 1488 | 0.024 / 0.1 / 0.51 | 0.024 / 0.1 | 0.16 | (0.1, 32.4, -1.4) | 0 |
| eye | Loft | upper | 1210 | 0.024 / 0.11 / 0.24 | 0.030 / 0.14 | 0.1 | (18.5, 1.6, -29.7) | 0 |
| eye | Loft | lower | 1211 | 0.024 / 0.11 / 0.26 | 0.030 / 0.15 | 0.1 | (17.8, 1.7, -29.7) | 0 |
| eye | Field | upper | 1243 | 0.030 / 0.13 / 0.43 | 0.033 / 0.14 | 0.16 | (12.3, 2.5, -22.3) | 0 |
| eye | Field | lower | 1240 | 0.030 / 0.13 / 0.44 | 0.034 / 0.14 | 0.16 | (12.7, 2.3, -22.3) | 0 |
| larynx_large | Field | upper | 14712 | 0.037 / 0.17 / 1.02 | 0.164 / 0.74 | 0.32 | (-48.3, -18.4, 45.7) | 0 |
| larynx_large | Field | lower | 14730 | 0.037 / 0.17 / 1.02 | 0.163 / 0.73 | 0.31 | (-48.4, -18.5, 45.7) | 0 |
| larynx_small | Loft | upper | 4357 | 0.034 / 0.14 / 0.42 | 0.045 / 0.19 | 0.2 | (-35.2, -3.7, 18) | 0 |
| larynx_small | Loft | lower | 4371 | 0.033 / 0.13 / 0.4 | 0.044 / 0.18 | 0.21 | (-35.2, -4.2, 16.9) | 0 |
| larynx_small | Field | upper | 4606 | 0.038 / 0.17 / 0.61 | 0.053 / 0.24 | 0.28 | (-35.1, -5.4, 16.8) | 0 |
| larynx_small | Field | lower | 4617 | 0.038 / 0.17 / 0.66 | 0.052 / 0.24 | 0.28 | (-35.1, -5.5, 16.8) | 0 |
| nose | Loft | upper | 729 | 0.016 / 0.06 / 0.13 | 0.017 / 0.06 | 0.05 | (-1.5, 9.8, -24.7) | 0 |
| nose | Loft | lower | 729 | 0.016 / 0.07 / 0.11 | 0.017 / 0.07 | 0.05 | (-1.3, 9.8, -25) | 0 |
| nose | Field | upper | 737 | 0.028 / 0.1 / 0.48 | 0.029 / 0.11 | 0.14 | (-19.8, 4.8, -13.6) | 0 |
| nose | Field | lower | 737 | 0.028 / 0.11 / 0.48 | 0.030 / 0.12 | 0.15 | (-22.3, 4.3, -14.1) | 0 |
| scalp | Loft | upper | 4499 | 0.009 / 0.03 / 0.19 | 0.010 / 0.03 | 0.1 | (-75.2, -53.9, -24.9) | 0 |
| scalp | Loft | lower | 4581 | 0.010 / 0.03 / 0.21 | 0.012 / 0.04 | 0.11 | (-75.6, -53.8, -25.4) | 0 |
| scalp | Field | upper | 4595 | 0.026 / 0.12 / 0.47 | 0.035 / 0.16 | 0.15 | (-73.6, -54.6, -25.5) | 0 |
| scalp | Field | lower | 4652 | 0.027 / 0.12 / 0.49 | 0.035 / 0.16 | 0.15 | (-73.4, -54.9, -26) | 0 |
| test_bolus_standard | Loft | upper | 5697 | 0.007 / 0.03 / 0.09 | 0.008 / 0.03 | 0.03 | (-30.1, 1.5, -51.2) | 0 |
| test_bolus_standard | Loft | lower | 5692 | 0.007 / 0.03 / 0.08 | 0.007 / 0.03 | 0.03 | (-55.7, 11, -32.2) | 0 |
| test_bolus_standard | Field | upper | 5643 | 0.010 / 0.04 / 0.3 | 0.010 / 0.04 | 0.1 | (-55.7, 11.3, -31.6) | 0 |
| test_bolus_standard | Field | lower | 5636 | 0.010 / 0.04 / 0.27 | 0.010 / 0.04 | 0.1 | (-55.5, 10.9, -32.2) | 0 |

### Thin parts

The uncut mould's own row comes first for each body: what was thin before the split.

| body | sweep | half | skin mm² | under 1 mm: mm² (%) | of it made by the cut: mm² (%) | that against cavity / outer wall / channel / more mating face mm² | under 2 mm: mm² (%) | of it made by the cut: mm² (%) | patches the cut made | largest: mm², median mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | uncut mould | - | 36075 | 4.4 (0.01) | - | - | 820 (2.27) | - | - | - | - |
| chin | Loft | upper | 17867 | 744.1 (4.16) | 744.1 (4.16) | 84 / 660 / 0 / 0 | 1812.9 (10.15) | 1674.4 (9.37) | 4 | 644, 0.49 | (-0.4, 16.8, 35.5) |
| chin | Loft | lower | 21523 | 851.1 (3.95) | 846.7 (3.93) | 612 / 235 / 0 / 0 | 1589.6 (7.39) | 1168 (5.43) | 6 | 453, 0.26 | (-12.7, 15.1, 28.7) |
| chin | Field | upper | 17563 | 953.8 (5.43) | 953.8 (5.43) | 138 / 816 / 0 / 0 | 2027.2 (11.54) | 1978.6 (11.27) | 3 | 808.1, 0.39 | (-13.9, 16.3, 30.2) |
| chin | Field | lower | 22135 | 1134.3 (5.12) | 1129.9 (5.1) | 497 / 633 / 0 / 0 | 2148 (9.7) | 1706.6 (7.71) | 4 | 601.8, 0.34 | (-3.5, -17.4, -27.2) |
| ear | uncut mould | - | 27305 | 0 (0) | - | - | 585.3 (2.14) | - | - | - | - |
| ear | Loft | upper | 15022 | 8 (0.05) | 8 (0.05) | 1 / 7 / 0 / 0 | 159.4 (1.06) | 28.9 (0.19) | 1 | 7.2, 0.51 | (-5, 37.9, -25.7) |
| ear | Loft | lower | 15181 | 80.9 (0.53) | 80.9 (0.53) | 3 / 78 / 0 / 0 | 692.3 (4.56) | 214.4 (1.41) | 1 | 78.1, 0.47 | (2.9, 33.4, 22.6) |
| ear | Field | upper | 15025 | 7.4 (0.05) | 7.4 (0.05) | 1 / 7 / 0 / 0 | 171.8 (1.14) | 43.3 (0.29) | 1 | 5.9, 0.41 | (-4.6, 37.9, -26.3) |
| ear | Field | lower | 15208 | 85.6 (0.56) | 85.6 (0.56) | 0 / 86 / 0 / 0 | 712.6 (4.69) | 231.3 (1.52) | 1 | 85.3, 0.36 | (2.9, 33.4, 24.1) |
| eye | uncut mould | - | 13925 | 141.6 (1.02) | - | - | 638.8 (4.59) | - | - | - | - |
| eye | Loft | upper | 7925 | 252.3 (3.18) | 111.8 (1.41) | 56 / 55 / 1 / 0 | 545.8 (6.89) | 240.4 (3.03) | 3 | 55.5, 0.16 | (17.3, -3.2, -19) |
| eye | Loft | lower | 8369 | 104.8 (1.25) | 103.8 (1.24) | 34 / 66 / 4 / 0 | 478.9 (5.72) | 190.8 (2.28) | 6 | 64, 0.5 | (21.8, -10, 11.8) |
| eye | Field | upper | 7788 | 296.1 (3.8) | 160.8 (2.06) | 39 / 83 / 39 / 0 | 624.1 (8.01) | 319.2 (4.1) | 4 | 65.2, 0.66 | (-14.4, -0.5, 29.5) |
| eye | Field | lower | 8572 | 83.2 (0.97) | 82.2 (0.96) | 19 / 41 / 23 / 0 | 476.9 (5.56) | 187.1 (2.18) | 6 | 40.6, 0.32 | (23, -8.7, 5.1) |
| larynx_large | uncut mould | - | 135742 | 0 (0) | - | - | 344.9 (0.25) | - | - | - | - |
| larynx_large | Field | upper | 82335 | 963.1 (1.17) | 963.1 (1.17) | 649 / 207 / 101 / 7 | 2705.4 (3.29) | 2494 (3.03) | 22 | 578.9, 0.35 | (-7.8, -29.4, -9.6) |
| larynx_large | Field | lower | 82668 | 851.7 (1.03) | 851.7 (1.03) | 145 / 688 / 17 / 2 | 1802.4 (2.18) | 1697.5 (2.05) | 20 | 202.1, 0.26 | (-96, -13.6, -57.1) |
| larynx_small | uncut mould | - | 43450 | 1.3 (0) | - | - | 392.1 (0.9) | - | - | - | - |
| larynx_small | Loft | upper | 25400 | 160.2 (0.63) | 159.7 (0.63) | 88 / 72 / 0 / 0 | 443.6 (1.75) | 230.9 (0.91) | 10 | 35.3, 0.18 | (27.9, -1.2, -38.4) |
| larynx_small | Loft | lower | 26663 | 253.5 (0.95) | 252.8 (0.95) | 72 / 153 / 28 / 0 | 636.3 (2.39) | 470 (1.76) | 7 | 153.2, 0.5 | (15.2, 5, -17.2) |
| larynx_small | Field | upper | 25904 | 222.3 (0.86) | 221.8 (0.86) | 189 / 33 / 1 / 0 | 842.5 (3.25) | 548.2 (2.12) | 14 | 119.5, 0.35 | (-31, -4.4, 7) |
| larynx_small | Field | lower | 26681 | 171.2 (0.64) | 170.3 (0.64) | 60 / 99 / 11 / 0 | 692.4 (2.6) | 606 (2.27) | 6 | 76.2, 0.17 | (36.7, -28.2, -6.7) |
| nose | uncut mould | - | 15505 | 18.1 (0.12) | - | - | 715.2 (4.61) | - | - | - | - |
| nose | Loft | upper | 7177 | 38.3 (0.53) | 20.2 (0.28) | 0 / 20 / 0 / 0 | 210.8 (2.94) | 71.2 (0.99) | 2 | 10.6, 0.48 | (-21.3, 7.3, 21.8) |
| nose | Loft | lower | 9746 | 0.3 (0) | 0.3 (0) | 0 / 0 / 0 / 0 | 534.1 (5.48) | 1.1 (0.01) | 0 | - | - |
| nose | Field | upper | 7152 | 37.7 (0.53) | 19.6 (0.27) | 1 / 18 / 0 / 0 | 181.3 (2.53) | 62.5 (0.87) | 3 | 8.4, 0.62 | (-21.7, 6.5, 21.6) |
| nose | Field | lower | 9789 | 25.1 (0.26) | 25.1 (0.26) | 0 / 25 / 0 / 0 | 598.8 (6.12) | 49.5 (0.51) | 2 | 14.5, 0.65 | (22.3, 2.3, -0.2) |
| scalp | uncut mould | - | 107356 | 1.4 (0) | - | - | 2616.3 (2.44) | - | - | - | - |
| scalp | Loft | upper | 57962 | 1393.3 (2.4) | 1392.7 (2.4) | 1145 / 247 / 0 / 0 | 4443.8 (7.67) | 1827.7 (3.15) | 7 | 711, 0.21 | (-2.2, -5.9, 59.2) |
| scalp | Loft | lower | 58340 | 16.7 (0.03) | 16.7 (0.03) | 0 / 17 / 0 / 0 | 320.1 (0.55) | 271.4 (0.47) | 4 | 6.6, 0.34 | (63.4, -9.1, -61.5) |
| scalp | Field | upper | 58801 | 681.3 (1.16) | 680.7 (1.16) | 552 / 128 / 0 / 0 | 3877.5 (6.59) | 1164.4 (1.98) | 16 | 444.3, 0.18 | (-1.1, -5.8, 59.1) |
| scalp | Field | lower | 57686 | 68.8 (0.12) | 68.8 (0.12) | 0 / 69 / 0 / 0 | 369.1 (0.64) | 330.1 (0.57) | 2 | 41.2, 0.2 | (76.6, -54.4, -22.5) |
| test_bolus_standard | uncut mould | - | 83284 | 0 (0) | - | - | 940.4 (1.13) | - | - | - | - |
| test_bolus_standard | Loft | upper | 44648 | 33.6 (0.08) | 33.6 (0.08) | 0 / 32 / 1 / 0 | 410 (0.92) | 102.9 (0.23) | 1 | 31.9, 0.51 | (-65.2, 14.9, -15.6) |
| test_bolus_standard | Loft | lower | 49924 | 59 (0.12) | 59 (0.12) | 8 / 51 / 0 / 0 | 820.5 (1.64) | 173.3 (0.35) | 5 | 27.9, 0.57 | (64.2, 4.7, -56.1) |
| test_bolus_standard | Field | upper | 44544 | 15.8 (0.04) | 15.8 (0.04) | 0 / 16 / 0 / 0 | 414.9 (0.93) | 109.2 (0.25) | 1 | 13.7, 0.59 | (-65.7, 14.1, -13.7) |
| test_bolus_standard | Field | lower | 49919 | 58.9 (0.12) | 58.9 (0.12) | 9 / 50 / 0 / 0 | 768.3 (1.54) | 158.4 (0.32) | 3 | 47.2, 0.4 | (63.5, 3.9, -57.3) |

### Land: from the traced line to the outer wall, across the mating face

| body | sweep | half | least mm | at | p10 mm | median mm | % of line under 1 mm | % under 2 mm | % enclosed | % off the face |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 1.87 | (25.4, -14.8, -33) | 3 | 4.9 | 0 | 1.4 | 0 | 0 |
| chin | Loft | lower | 1.82 | (25.4, -14.8, -33) | 2.8 | 4.9 | 0 | 1.4 | 0 | 0 |
| chin | Field | upper | 2.72 | (-23.4, -13.2, -27) | 3.4 | 5.8 | 0 | 0 | 0 | 0 |
| chin | Field | lower | 2.62 | (-22, -14.4, -27.8) | 3.5 | 5.7 | 0 | 0 | 0 | 0 |
| ear | Loft | upper | 1.68 | (-2.7, 36.7, -14.9) | 2.1 | 4.4 | 0 | 6.2 | 0.4 | 8.8 |
| ear | Loft | lower | 1.68 | (-2.7, 36.7, -14.9) | 2.2 | 4.4 | 0 | 6.9 | 0 | 9.2 |
| ear | Field | upper | 1.69 | (-2.7, 36.7, -14.9) | 2.2 | 4.4 | 0 | 6.2 | 0 | 8.8 |
| ear | Field | lower | 1.7 | (-2.7, 36.7, -14.9) | 2.2 | 4.4 | 0 | 6.5 | 0 | 9.2 |
| eye | Loft | upper | 1.49 | (23.1, -5.5, -11) | 2.4 | 5.3 | 0 | 4.6 | 0 | 0 |
| eye | Loft | lower | 1.5 | (23.1, -5.5, -11) | 2.4 | 5.3 | 0 | 5.1 | 0 | 0 |
| eye | Field | upper | 1.5 | (23.1, -5.5, -11) | 2.4 | 5.5 | 0 | 4.6 | 0 | 0 |
| eye | Field | lower | 1.51 | (23.1, -5.5, -11) | 2.4 | 5.5 | 0 | 4.6 | 0 | 0 |
| larynx_large | Field | upper | 1.88 | (114.4, 3.9, -43.5) | 3.2 | 9.2 | 0 | 0.3 | 11.9 | 8.2 |
| larynx_large | Field | lower | 1.86 | (114.4, 3.9, -43.5) | 3.1 | 9.3 | 0 | 0.3 | 11.9 | 8.1 |
| larynx_small | Loft | upper | 2.27 | (17.7, 18, -45.5) | 3.1 | 9 | 0 | 0 | 0 | 4.2 |
| larynx_small | Loft | lower | 2.27 | (17.7, 18, -45.5) | 3.1 | 9.2 | 0 | 0 | 8.6 | 0 |
| larynx_small | Field | upper | 2.46 | (38, -25.5, 1.1) | 3 | 7.8 | 0 | 0 | 32.2 | 0 |
| larynx_small | Field | lower | 2.44 | (38, -25.5, 1.1) | 3 | 7.8 | 0 | 0 | 32 | 0 |
| nose | Loft | upper | 1.83 | (-20.4, -3, -2) | 1.9 | 2.5 | 0 | 23.7 | 1.8 | 0 |
| nose | Loft | lower | 1.82 | (-20.4, -3, -2) | 1.9 | 2.6 | 0 | 21.9 | 1.2 | 0 |
| nose | Field | upper | 1.8 | (20.6, 8.8, 17.5) | 2 | 2.6 | 0 | 7.1 | 0 | 0 |
| nose | Field | lower | 1.81 | (20.6, 8.8, 17.5) | 2 | 2.6 | 0 | 8.3 | 0 | 0 |
| scalp | Loft | upper | 2.17 | (-9.8, 1.9, -59.4) | 2.9 | 6.4 | 0 | 0 | 0 | 0 |
| scalp | Loft | lower | 2.15 | (-2.8, 1.9, -59.4) | 2.9 | 6.4 | 0 | 0 | 0.2 | 0 |
| scalp | Field | upper | 2.1 | (-2.8, 1.9, -59.4) | 2.8 | 6.5 | 0 | 0 | 0 | 0 |
| scalp | Field | lower | 2.1 | (-2.8, 1.9, -59.4) | 2.8 | 6.5 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Loft | upper | 1.69 | (-65.2, 12.6, -0.3) | 3.1 | 9.1 | 0 | 1.2 | 0 | 0 |
| test_bolus_standard | Loft | lower | 1.71 | (-65.2, 12.6, -0.3) | 3.1 | 9.1 | 0 | 1 | 0 | 0 |
| test_bolus_standard | Field | upper | 1.72 | (-65.2, 12.6, -0.3) | 3.2 | 9.1 | 0 | 1 | 0 | 0 |
| test_bolus_standard | Field | lower | 1.75 | (-65.2, 12.6, -0.3) | 3.2 | 9.1 | 0 | 0.7 | 0 | 0 |

### Thin for its size: each half's thinnest section against its own longest side

| body | sweep | half | half, mm | longest side mm | thinnest section mm | % of the longest side | at | that stretch mm² | half the wall is under mm | % of the longest side | land p10 mm | % of the longest side |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 95 × 36.8 × 75.5 | 95 | 1.02 | 1.1 | (-0.4, 16.8, 35.5) | 664 | 17.05 | 17.9 | 3 | 3.1 |
| chin | Loft | lower | 95 × 36.8 × 76.1 | 95 | 1.24 | 1.3 | (-12.7, 15.1, 28.7) | 496 | 8.23 | 8.7 | 2.8 | 3 |
| chin | Field | upper | 95 × 36.8 × 74.8 | 95 | 0.8 | 0.8 | (-12, 17.1, 31.7) | 633 | 17.42 | 18.3 | 3.4 | 3.6 |
| chin | Field | lower | 95 × 36.8 × 76.2 | 95 | 0.86 | 0.9 | (-4, -17.4, -27.2) | 527 | 8 | 8.4 | 3.5 | 3.7 |
| ear | Loft | upper | 13.2 × 77 × 83.5 | 83.5 | 2.4 | 2.9 | (-6.1, 25.4, -27.9) | 159 | 6.28 | 7.5 | 2.1 | 2.6 |
| ear | Loft | lower | 16.8 × 77 × 83.5 | 83.5 | 2 | 2.4 | (2.6, 32.5, 19.5) | 223 | 3.63 | 4.3 | 2.2 | 2.6 |
| ear | Field | upper | 13.2 × 77 × 83.5 | 83.5 | 2.39 | 2.9 | (-6.3, 27.1, -28.1) | 169 | 6.26 | 7.5 | 2.2 | 2.6 |
| ear | Field | lower | 17.2 × 77 × 83.5 | 83.5 | 2 | 2.4 | (2.6, 32.4, 20.8) | 232 | 3.64 | 4.4 | 2.2 | 2.6 |
| eye | Loft | upper | 50.2 × 16.4 × 62.5 | 62.5 | 1.66 | 2.7 | (-19.3, -1.6, 23) | 272 | 6.62 | 10.6 | 2.4 | 3.8 |
| eye | Loft | lower | 50.2 × 16.9 × 62.5 | 62.5 | 1.94 | 3.1 | (21.7, -10, 11) | 136 | 4.97 | 8 | 2.4 | 3.8 |
| eye | Field | upper | 50.2 × 16.3 × 62.5 | 62.5 | 1.27 | 2 | (-17.4, -1, 24.5) | 301 | 6.61 | 10.6 | 2.4 | 3.8 |
| eye | Field | lower | 50.2 × 16.7 × 62.5 | 62.5 | 1.95 | 3.1 | (22.5, -8.8, 5.7) | 127 | 5.01 | 8 | 2.4 | 3.8 |
| larynx_large | Field | upper | 233.4 × 81.9 × 114.2 | 233.4 | 2.34 | 1 | (-3, -28.2, -5.9) | 1762 | 13.17 | 5.6 | 3.2 | 1.4 |
| larynx_large | Field | lower | 233.4 × 82.6 × 114.2 | 233.4 | 3.11 | 1.3 | (-98.7, -10.4, -52.1) | 997 | 26.03 | 11.1 | 3.1 | 1.3 |
| larynx_small | Loft | upper | 86.5 × 59.7 × 95.1 | 95.1 | 2.58 | 2.7 | (41.9, -7, 14.5) | 256 | 11.67 | 12.3 | 3.1 | 3.2 |
| larynx_small | Loft | lower | 86.5 × 52.6 × 95.1 | 95.1 | 2.39 | 2.5 | (15.2, 5, -17.2) | 359 | 9.48 | 10 | 3.1 | 3.2 |
| larynx_small | Field | upper | 86.5 × 61 × 95.1 | 95.1 | 2.24 | 2.4 | (-34.1, -5.8, 5.3) | 454 | 11.32 | 11.9 | 3 | 3.1 |
| larynx_small | Field | lower | 86.5 × 53.9 × 95.1 | 95.1 | 2.25 | 2.4 | (34, -26.5, -14.7) | 448 | 10.12 | 10.6 | 3 | 3.2 |
| nose | Loft | upper | 45 × 29.3 × 56.2 | 56.2 | 2.11 | 3.7 | (21, 10.1, 19.9) | 70 | 8.55 | 15.2 | 1.9 | 3.4 |
| nose | Loft | lower | 45 × 33.1 × 56.2 | 56.2 | 1.93 | 3.4 | (21.5, -0.2, 1.5) | 109 | 8.93 | 15.9 | 1.9 | 3.4 |
| nose | Field | upper | 45 × 29.3 × 56.2 | 56.2 | 2.16 | 3.8 | (20.7, 10.7, 21.1) | 59 | 9.23 | 16.4 | 2 | 3.6 |
| nose | Field | lower | 45 × 33.1 × 56.2 | 56.2 | 1.91 | 3.4 | (21.5, -0.2, 1.5) | 132 | 8.64 | 15.4 | 2 | 3.6 |
| scalp | Loft | upper | 154.6 × 79.9 × 124 | 154.6 | 1.96 | 1.3 | (-59.5, -26.1, 24.9) | 1146 | 5.63 | 3.6 | 2.9 | 1.9 |
| scalp | Loft | lower | 154.6 × 74.4 × 124 | 154.6 | 3.33 | 2.2 | (1.9, -6.4, 57.2) | 665 | 12.12 | 7.8 | 2.9 | 1.9 |
| scalp | Field | upper | 154.6 × 81.1 × 124 | 154.6 | 1.97 | 1.3 | (3.8, -5.8, 59.1) | 973 | 5.71 | 3.7 | 2.8 | 1.8 |
| scalp | Field | lower | 154.6 × 74.4 × 124 | 154.6 | 3.29 | 2.1 | (1.1, -8.4, 57.9) | 1362 | 11.84 | 7.7 | 2.8 | 1.8 |
| test_bolus_standard | Loft | upper | 132.3 × 36.4 × 138.8 | 138.8 | 2.72 | 2 | (-59.1, 14.9, 6.1) | 862 | 9.36 | 6.7 | 3.1 | 2.3 |
| test_bolus_standard | Loft | lower | 132.3 × 46.6 × 138.8 | 138.8 | 2.23 | 1.6 | (-15.6, -26.7, 1.6) | 680 | 8.68 | 6.3 | 3.1 | 2.3 |
| test_bolus_standard | Field | upper | 132.3 × 36.4 × 138.8 | 138.8 | 2.73 | 2 | (-59.1, 14.9, 6.1) | 855 | 9.19 | 6.6 | 3.2 | 2.3 |
| test_bolus_standard | Field | lower | 132.3 × 46.7 × 138.8 | 138.8 | 2.23 | 1.6 | (-14.3, -27.2, 1.3) | 698 | 8.78 | 6.3 | 3.2 | 2.3 |

### Standing: each half on the mould's two flat ends

| body | sweep | half | stands better on | tips at ° | height ÷ narrowest footprint | height mm | narrowest footprint mm | base: contact mm², tips at °, slenderness | top: contact mm², tips at °, slenderness | centre of mass |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | base | 26.9 | 2.1 | 75.5 | 36.8 | 2627, 26.9, 2.1 | 0, nothing flat | (0.3, 6.3, -12.6) |
| chin | Loft | lower | top | 33.8 | 2.1 | 76.1 | 36.8 | 0, nothing flat | 2541, 33.8, 2.1 | (1.2, -2.1, 15.1) |
| chin | Field | upper | base | 26.9 | 2 | 74.8 | 36.8 | 2616, 26.9, 2 | 0, nothing flat | (0.1, 6.3, -12.6) |
| chin | Field | lower | top | 33.7 | 2.1 | 76.2 | 36.8 | 10, 0, 36.3 | 2541, 33.7, 2.1 | (1.5, -2, 14.9) |
| ear | Loft | upper | top | 7.4 | 6.8 | 83.5 | 12.4 | 329, 1.6, 12.3 | 566, 7.4, 6.8 | (-3.6, 2.6, 3.5) |
| ear | Loft | lower | base | 8.4 | 5.6 | 83.5 | 15 | 782, 8.4, 5.6 | 447, 5.5, 6.6 | (4.7, -3.7, -4.4) |
| ear | Field | upper | top | 7.4 | 6.9 | 83.5 | 12 | 319, 1.5, 12.5 | 563, 7.4, 6.9 | (-3.6, 2.6, 3.5) |
| ear | Field | lower | base | 8.4 | 5.5 | 83.5 | 15.2 | 792, 8.4, 5.5 | 450, 5.5, 6.7 | (4.7, -3.7, -4.4) |
| eye | Loft | upper | top | 9.7 | 4.8 | 62.5 | 12.9 | 215, 5.8, 6.3 | 241, 9.7, 4.8 | (3.6, -0.7, 2.1) |
| eye | Loft | lower | base | 9 | 3.9 | 62.5 | 16.2 | 564, 9, 3.9 | 484, 8.5, 4 | (-1, -9.3, 0.3) |
| eye | Field | upper | base | 5.8 | 6.5 | 62.5 | 9.7 | 244, 5.8, 6.5 | 211, 5.7, 6 | (3.7, -0.4, 1.4) |
| eye | Field | lower | base | 8.9 | 4.4 | 62.5 | 14.2 | 536, 8.9, 4.4 | 514, 8.8, 4.2 | (-1, -9.3, 1.1) |
| larynx_large | Field | upper | base | 35.2 | 1.7 | 114.2 | 68.7 | 9490, 35.2, 1.7 | 2655, 17.9, 2.1 | (1.9, 12.2, -17.9) |
| larynx_large | Field | lower | top | 32.6 | 1.4 | 114.2 | 79.1 | 2025, 0, 5.3 | 8796, 32.6, 1.4 | (0.4, -7.4, 3) |
| larynx_small | Loft | upper | base | 16.7 | 3.4 | 95.1 | 28.1 | 961, 16.7, 3.4 | 831, 6.9, 3.6 | (10.5, 13.8, -4.6) |
| larynx_small | Loft | lower | top | 23.1 | 2.2 | 95.1 | 43.5 | 1456, 21.2, 2.3 | 1504, 23.1, 2.2 | (7, -1, 3.1) |
| larynx_small | Field | upper | base | 16.6 | 3.5 | 95.1 | 26.8 | 1054, 16.6, 3.5 | 782, 5.6, 4 | (10.6, 13.9, -4.8) |
| larynx_small | Field | lower | top | 22.6 | 2.2 | 95.1 | 42.4 | 1364, 19.8, 2.4 | 1555, 22.6, 2.2 | (6.9, -1, 3.3) |
| nose | Loft | upper | base | 2.1 | 5.5 | 56.2 | 10.2 | 234, 2.1, 5.5 | 116, 0, 8.3 | (0.7, 8.2, -1.4) |
| nose | Loft | lower | top | 25.6 | 1.9 | 56.2 | 30.3 | 934, 24.9, 2 | 1004, 25.6, 1.9 | (-1.3, -4.6, 0.4) |
| nose | Field | upper | base | 2.6 | 5.4 | 56.2 | 10.4 | 245, 2.6, 5.4 | 128, 0, 7.4 | (0.7, 8.2, -1.3) |
| nose | Field | lower | top | 25.6 | 1.9 | 56.2 | 29.8 | 924, 24.9, 2 | 992, 25.6, 1.9 | (-1.3, -4.6, 0.4) |
| scalp | Loft | upper | top | 20.1 | 2.8 | 124 | 44.8 | 2276, 12.2, 3.6 | 3408, 20.1, 2.8 | (2.4, 5.7, 8.5) |
| scalp | Loft | lower | base | 14.4 | 2.1 | 124 | 58.7 | 2572, 14.4, 2.1 | 1356, 5.2, 2.5 | (1.8, -12.7, -3) |
| scalp | Field | upper | top | 20.3 | 2.7 | 124 | 45.7 | 2677, 16.3, 2.7 | 3497, 20.3, 2.7 | (2.5, 5.3, 7.8) |
| scalp | Field | lower | base | 13.9 | 2.1 | 124 | 58.2 | 2171, 13.9, 2.1 | 1267, 5.3, 2.5 | (1.7, -12.6, -2.7) |
| test_bolus_standard | Loft | upper | base | 3.8 | 8 | 138.8 | 17.4 | 1413, 3.8, 8 | 1148, 2.2, 9 | (-0.6, 5, -5) |
| test_bolus_standard | Loft | lower | top | 15.6 | 3.6 | 138.8 | 38.1 | 2541, 12.8, 3.9 | 2738, 15.6, 3.6 | (-1.9, -12.2, 1.7) |
| test_bolus_standard | Field | upper | base | 2.9 | 8.8 | 138.8 | 15.8 | 1302, 2.9, 8.8 | 1081, 1.8, 9.4 | (-0.3, 5, -4.8) |
| test_bolus_standard | Field | lower | top | 15.4 | 3.7 | 138.8 | 38 | 2652, 13, 3.9 | 2805, 15.4, 3.7 | (-2.1, -12.2, 1.4) |

### Holes through the mating face

| body | sweep | half | holes | rim in all mm | largest: rim mm | at | nearest to the cavity's edge mm | at | channels up through the land |
|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 0 | 0 | - | - | - | - | 0 |
| chin | Loft | lower | 0 | 0 | - | - | - | - | 0 |
| chin | Field | upper | 1 | 9.2 | 9.2 | (-24.9, -15, -29.7) | 1.04 | (-24.8, -15.2, -28.6) | 0 |
| chin | Field | lower | 1 | 11.1 | 11.1 | (-24.9, -15, -29.8) | 1.03 | (-24.8, -15.2, -28.5) | 0 |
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
| scalp | Field | lower | 1 | 0.3 | 0.3 | (-75.8, -55.3, -23.4) | 2.31 | (-75.8, -55.3, -23.5) | 0 |
| test_bolus_standard | Loft | upper | 0 | 0 | - | - | - | - | 0 |
| test_bolus_standard | Loft | lower | 0 | 0 | - | - | - | - | 0 |
| test_bolus_standard | Field | upper | 0 | 0 | - | - | - | - | 0 |
| test_bolus_standard | Field | lower | 0 | 0 | - | - | - | - | 0 |

### Knife edges: the edge each half has where its mating face leaves the mould

| body | sweep | half | exit curve mm | sharpest ° (over 1 mm of it) | median ° | under 30°: mm (%) | under 45°: mm (%) | under 60°: mm (%) | under 45°: on the side wall / on the top or base mm | stretches under 45°: number, longest mm | at | stretches under 60°: number, longest mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 315 | 13 | 76 | 82.3 (26.1) | 110.2 (34.9) | 136.2 (43.2) | 109.9 / 0.2 | 1, 109.9 | (-3.7, 16.9, 36.5) | 2, **120.7** | (-0.6, 16.8, 36.9) |
| chin | Loft | lower | 316 | 31 | 100 | 0 (0) | 38.8 (12.3) | 91.7 (29) | 38.8 / 0 | 2, 32.2 | (-2.5, -17.5, -24.1) | 4, **50.5** | (-3.1, -17.5, -24.2) |
| chin | Field | upper | 317 | 12 | 49 | 70.9 (22.4) | 139.8 (44.2) | 173.5 (54.8) | 139.8 / 0 | 4, 112 | (-1.3, 16.8, 36.3) | 3, **147.3** | (18.9, 17.3, 30.6) |
| chin | Field | lower | 315 | 1 | 123 | 67.4 (21.4) | 74.4 (23.6) | 105.9 (33.6) | 74.4 / 0 | 3, 65.2 | (-6, -17.4, -27.6) | 3, **76.8** | (-10.7, -17.3, -29.1) |
| ear | Loft | upper | 283 | 55 | 92 | 0 (0) | 0 (0) | 3.5 (1.3) | 0 / 0 | 0, 0 | - | 1, **3.5** | (-5.1, 38.1, -26.5) |
| ear | Loft | lower | 284 | 29 | 87 | 3.4 (1.2) | 34.5 (12.2) | 44.6 (15.7) | 34.5 / 0 | 2, 31.1 | (3.3, 33.2, 26.5) | 1, **44.6** | (2.6, 34.2, 19.8) |
| ear | Field | upper | 275 | 60 | 94 | 0 (0) | 0 (0) | 1.6 (0.6) | 0 / 0 | 0, 0 | - | 1, 1.6 | (-4.5, 38.3, -25.7) |
| ear | Field | lower | 287 | 31 | 86 | 0 (0) | 41.6 (14.5) | 43.5 (15.1) | 41.6 / 0 | 1, 41.6 | (2.7, 34.1, 21) | 1, **43.5** | (2.6, 34.2, 20) |
| eye | Loft | upper | 223 | 39 | 93 | 0 (0) | 12.1 (5.4) | 24.6 (11.1) | 12.1 / 0 | 2, 6.2 | (-24.3, -3.5, 20.7) | 3, **19.1** | (-24, -3.2, 23.4) |
| eye | Loft | lower | 220 | 39 | 86 | 0 (0) | 8.7 (4) | 35.1 (16) | 8.7 / 0 | 1, 8.7 | (22, -10.1, 8.4) | 1, **35.1** | (22.1, -10, 13.4) |
| eye | Field | upper | 216 | 21 | 91 | 7.5 (3.5) | 9.8 (4.5) | 19.9 (9.2) | 9.8 / 0 | 1, 9.8 | (-22.8, -2.3, 25.6) | 2, **18.6** | (-23.7, -2.9, 21.1) |
| eye | Field | lower | 214 | 41 | 89 | 0 (0) | 11.2 (5.2) | 17.2 (8.1) | 11.2 / 0 | 1, 11.2 | (23.2, -8.7, 6.1) | 1, **17.2** | (23.2, -8.7, 6.6) |
| larynx_large | Field | upper | 644 | 20 | 94 | 25.3 (3.9) | 53.4 (8.3) | 99.1 (15.4) | 53.4 / 0 | 3, 48.6 | (-97.1, 35.1, 10) | 6, **76.3** | (-96.9, 35.3, 13.3) |
| larynx_large | Field | lower | 656 | 19 | 83 | 74.5 (11.4) | 123.5 (18.8) | 172.8 (26.4) | 77.2 / 46.3 | 5, 35.4 | (-97.9, -13, -57.1) | 5, **44.2** | (-37.4, -9.6, 50.1) |
| larynx_small | Loft | upper | 416 | 52 | 89 | 0 (0) | 0 (0) | 47.8 (11.5) | 0 / 0 | 0, 0 | - | 8, **13.8** | (-30, 12.6, -41.3) |
| larynx_small | Loft | lower | 415 | 17 | 89 | 17.5 (4.2) | 28.7 (6.9) | 33.5 (8.1) | 28.7 / 0 | 2, 20.9 | (15.3, 4.9, -17.3) | 1, **33.5** | (14.7, 5.3, -24.7) |
| larynx_small | Field | upper | 377 | 49 | 86 | 0 (0) | 0 (0) | 35.8 (9.5) | 0 / 0 | 0, 0 | - | 6, **12.3** | (-33.5, 7.5, -22.9) |
| larynx_small | Field | lower | 380 | 20 | 94 | 6.2 (1.6) | 21.7 (5.7) | 32 (8.4) | 21.7 / 0 | 2, 14.2 | (-38.8, -7.7, 4.7) | 2, **17.9** | (-39, -7.6, 5) |
| nose | Loft | upper | 200 | 42 | 87 | 0 (0) | 3.5 (1.8) | 14 (7) | 3.5 / 0 | 1, 3.5 | (21.2, 12.4, 26.6) | 4, **5.6** | (21.5, 11.9, 25.4) |
| nose | Loft | lower | 191 | 73 | 92 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| nose | Field | upper | 197 | 44 | 87 | 0 (0) | 1.6 (0.8) | 10.8 (5.5) | 1.6 / 0 | 1, 1.6 | (21.5, 12, 27.3) | 3, **4.5** | (21.7, 11.7, 25.8) |
| nose | Field | lower | 197 | 49 | 93 | 0 (0) | 0 (0) | 11.3 (5.7) | 0 / 0 | 0, 0 | - | 2, **6.0** | (22.3, 2.5, 0.8) |
| scalp | Loft | upper | 560 | 48 | 77 | 0 (0) | 0 (0) | 126 (22.5) | 0 / 0 | 0, 0 | - | 4, **45.9** | (-69.7, -24.5, 39.8) |
| scalp | Loft | lower | 566 | 53 | 101 | 0 (0) | 0 (0) | 10.6 (1.9) | 0 / 0 | 0, 0 | - | 3, **5.3** | (62.8, -8.7, -61.5) |
| scalp | Field | upper | 575 | 45 | 82 | 0 (0) | 0 (0) | 95.6 (16.6) | 0 / 0 | 0, 0 | - | 4, **28.3** | (-68.5, -21.4, 48.4) |
| scalp | Field | lower | 574 | 9 | 98 | 8.6 (1.5) | 17 (3) | 24.9 (4.3) | 17 / 0 | 3, 6.7 | (-76.6, -54, -23) | 3, **10.4** | (-76.6, -54, -23) |
| test_bolus_standard | Loft | upper | 520 | 36 | 90 | 0 (0) | 6.1 (1.2) | 8.9 (1.7) | 6.1 / 0 | 1, 6.1 | (-65.6, 14.9, -16.4) | 1, **8.9** | (-65.6, 14.9, -15.3) |
| test_bolus_standard | Loft | lower | 525 | 46 | 90 | 0 (0) | 0 (0) | 39.4 (7.5) | 0 / 0 | 0, 0 | - | 2, **21.1** | (64.3, 4.4, -59.5) |
| test_bolus_standard | Field | upper | 512 | 57 | 91 | 0 (0) | 0 (0) | 5 (1) | 0 / 0 | 0, 0 | - | 1, **5.0** | (-66.4, 13.9, -14.4) |
| test_bolus_standard | Field | lower | 516 | 44 | 89 | 0 (0) | 10.7 (2.1) | 28.8 (5.6) | 10.7 / 0 | 1, 10.7 | (63.5, 3.5, -64.8) | 1, **28.8** | (64, 3.9, -56.1) |

### Thin end: how thick each half is along the pull where it is thinnest

| body | sweep | half | pull off square ° | a face square to the pull would leave, of the wall | wall mm | thin end: of the wall (mm) | where | mating face's lean there ° | at the top: of the wall (mm; median across the width mm) | at the base: of the wall (mm; median mm) | between the ends: of the wall (mm) | at | the mould's own wall behind the cavity, along the pull: of the wall (mm) | by area: thin end mm² ÷ thick end mm² |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 31.2 | 0.39 | 2 | **0.00** (0) | at the top | 12 | 0 (0; 0) | 2.85 (5.7; 34.3) | 0 (0) | (44.3, -2.1, 37.8) | 0.82 (1.6) | top 0 ÷ 2627 = 0.00 |
| chin | Loft | lower | 31.2 | 0.39 | 2 | **0.00** (0) | at the base | 50 | 2.82 (5.6; 32.4) | 0 (0; 0) | 0 (0) | (44.4, -2.1, -37.9) | 0.67 (1.3) | base 0 ÷ 2541 = 0.00 |
| chin | Field | upper | 26.1 | 0.51 | 2 | **0.00** (0) | at the top | 15 | 0 (0; 0) | 4.8 (9.6; 34.1) | 0 (0) | (44.7, 2.4, 37.8) | 0.91 (1.8) | top 0 ÷ 2616 = 0.00 |
| chin | Field | lower | 26.1 | 0.51 | 2 | **0.00** (0) | at the base | 50 | 3.02 (6; 32.2) | 0 (0; 0) | 0 (0) | (46.6, 2.4, -37.9) | 0.7 (1.4) | base 10 ÷ 2541 = 0.00 |
| ear | Loft | upper | 2.7 | 0.95 | 2 | **0.67** (1.3) | between the ends | -6 | 2.36 (4.7; 10.2) | 1.04 (2.1; 4.1) | 0.67 (1.3) | (-0.7, 36.8, -27) | 0.9 (1.8) | base 329 ÷ 566 = 0.58 |
| ear | Loft | lower | 2.7 | 0.95 | 2 | **0.00** (0) | at the top | 2 | 0 (0; 4.3) | 1.4 (2.8; 10.8) | 0 (0) | (4.5, 36.5, 41.3) | 0.9 (1.8) | top 447 ÷ 782 = 0.57 |
| ear | Field | upper | 2.7 | 0.95 | 2 | 0.86 (1.7) | between the ends | -3 | 2.49 (5; 10) | 1.09 (2.2; 4) | 0.86 (1.7) | (-0.7, 36.8, -27) | 0.9 (1.8) | base 319 ÷ 563 = 0.57 |
| ear | Field | lower | 2.7 | 0.95 | 2 | **0.00** (0) | at the top | 2 | 0 (0; 4.6) | 1.52 (3; 11) | 0 (0) | (4.2, 36.5, 41.3) | 0.9 (1.8) | top 450 ÷ 792 = 0.57 |
| eye | Loft | upper | 0.4 | 0.99 | 2 | **0.00** (0) | at the top | -3 | 0 (0; 4.4) | 0.88 (1.8; 4.3) | 0.01 (0) | (-23.5, -1, 32.2) | 0.83 (1.7) | base 215 ÷ 241 = 0.89 |
| eye | Loft | lower | 0.4 | 0.99 | 2 | **0.00** (0) | between the ends | 15 | 0.43 (0.9; 12) | 2.48 (5; 11.2) | 0 (0) | (23, -6.3, -0.3) | 0.91 (1.8) | top 484 ÷ 564 = 0.86 |
| eye | Field | upper | 0.4 | 0.99 | 2 | **0.00** (0) | at the top | -5 | 0 (0; 4.7) | 1.08 (2.2; 5.7) | 0 (0) | (-21.5, -1, 32.2) | 0.83 (1.7) | top 211 ÷ 244 = 0.87 |
| eye | Field | lower | 0.4 | 0.99 | 2 | **0.17** (0.3) | between the ends | -1 | 1.96 (3.9; 12.1) | 3.09 (6.2; 10.9) | 0.17 (0.3) | (23, -6.4, 5.7) | 0.91 (1.8) | top 514 ÷ 536 = 0.96 |
| larynx_large | Field | upper | 21.9 | 0.60 | 2 | **0.00** (0) | at the top | 12 | 0 (0; 9.3) | 8.9 (17.8; 44.1) | 0 (0) | (114.8, 6.9, 49.9) | 0.97 (1.9) | top 2655 ÷ 9490 = 0.28 |
| larynx_large | Field | lower | 21.9 | 0.60 | 2 | **0.00** (0) | at the base | 30 | 8.53 (17.1; 32.8) | 0 (0; 13.5) | 0 (0) | (115.1, 4.7, -63.9) | 0.95 (1.9) | base 2025 ÷ 8796 = 0.23 |
| larynx_small | Loft | upper | 1.6 | 0.97 | 2 | **0.00** (0) | at the top | 4 | 0 (0; 9.6) | 0 (0; 11) | 0 (0) | (43.6, -4.1, 47.1) | 0.86 (1.7) | top 831 ÷ 961 = 0.86 |
| larynx_small | Loft | lower | 1.6 | 0.97 | 2 | **0.00** (0) | between the ends | -11 | 4.5 (9; 15.4) | 5.32 (10.6; 17.4) | 0 (0) | (16.1, -3.3, -24) | 0.76 (1.5) | base 1456 ÷ 1504 = 0.97 |
| larynx_small | Field | upper | 3.9 | 0.93 | 2 | **0.00** (0) | at the top | 5 | 0 (0; 8.2) | 0 (0; 12.3) | 0 (0) | (43.5, -5.3, 47.1) | 0.86 (1.7) | top 782 ÷ 1054 = 0.74 |
| larynx_small | Field | lower | 3.9 | 0.93 | 2 | **0.32** (0.6) | between the ends | 2 | 5.11 (10.2; 16) | 5 (10; 15.8) | 0.32 (0.6) | (-32.3, 8.1, 3.7) | 0.67 (1.3) | base 1364 ÷ 1555 = 0.88 |
| nose | Loft | upper | 2.6 | 0.95 | 2 | **0.16** (0.3) | at the top | 4 | 0.16 (0.3; 3.3) | 1.4 (2.8; 5.6) | 0.19 (0.4) | (-20.6, 1.8, 27.8) | 0.88 (1.8) | top 116 ÷ 234 = 0.50 |
| nose | Loft | lower | 2.6 | 0.95 | 2 | 1.20 (2.4) | between the ends | -4 | 6.7 (13.4; 21.9) | 4.95 (9.9; 22.7) | 1.2 (2.4) | (21.3, -1.2, -0.6) | 0.87 (1.7) | base 934 ÷ 1004 = 0.93 |
| nose | Field | upper | 2.6 | 0.95 | 2 | **0.53** (1.1) | at the top | 4 | 0.53 (1.1; 3.5) | 1.51 (3; 5.8) | 0.56 (1.1) | (-20.6, 1.8, 27.8) | 0.88 (1.8) | top 128 ÷ 245 = 0.52 |
| nose | Field | lower | 2.6 | 0.95 | 2 | 1.22 (2.4) | between the ends | -1 | 6.36 (12.7; 21.6) | 4.83 (9.7; 22.4) | 1.22 (2.4) | (21.3, -1.2, 0.4) | 0.87 (1.7) | base 924 ÷ 992 = 0.93 |
| scalp | Loft | upper | 13.5 | 0.76 | 2 | **0.00** (0) | at the top | -4 | 0 (0; 26.9) | 0 (0; 19.3) | 0 (0) | (74.8, -13.4, 62.2) | 0.97 (1.9) | base 2276 ÷ 3408 = 0.67 |
| scalp | Loft | lower | 13.5 | 0.76 | 2 | **0.71** (1.4) | between the ends | -23 | 0.79 (1.6; 4.3) | 5.33 (10.7; 13) | 0.71 (1.4) | (-75.9, -21.6, -23.8) | 0.79 (1.6) | top 1356 ÷ 2572 = 0.53 |
| scalp | Field | upper | 4 | 0.93 | 2 | **0.00** (0) | at the top | -2 | 0 (0; 28.1) | 0 (0; 21.6) | 0 (0) | (75.7, -15, 62.2) | 0.97 (1.9) | base 2677 ÷ 3497 = 0.77 |
| scalp | Field | lower | 4 | 0.93 | 2 | **0.60** (1.2) | between the ends | 13 | 0.68 (1.4; 2.9) | 4.88 (9.8; 10.5) | 0.6 (1.2) | (-73.7, -19.1, -25.8) | 0.77 (1.5) | top 1267 ÷ 2171 = 0.58 |
| test_bolus_standard | Loft | upper | 0.6 | 0.99 | 2 | **0.08** (0.2) | between the ends | 2 | 3.42 (6.8; 8.5) | 3.86 (7.7; 10.6) | 0.08 (0.2) | (-65.6, 0.7, -15.3) | 0.72 (1.4) | top 1148 ÷ 1413 = 0.81 |
| test_bolus_standard | Loft | lower | 0.6 | 0.99 | 2 | **0.00** (0) | at the base | - | 0.51 (1; 21.3) | 0 (0; 20.2) | 0 (0) | (-65.6, -7.9, -70) | 0.93 (1.9) | base 2541 ÷ 2738 = 0.93 |
| test_bolus_standard | Field | upper | 0.6 | 0.99 | 2 | **0.46** (0.9) | between the ends | -1 | 3.44 (6.9; 7.6) | 3.92 (7.8; 9.1) | 0.46 (0.9) | (-65.6, 0.7, -14.3) | 0.71 (1.4) | top 1081 ÷ 1302 = 0.83 |
| test_bolus_standard | Field | lower | 0.6 | 0.99 | 2 | **0.00** (0) | at the base | - | 0.53 (1.1; 23.5) | 0 (0; 22) | 0 (0) | (63.5, -9.7, -70) | 0.93 (1.9) | base 2652 ÷ 2805 = 0.95 |

### Curving: the mating face against its line

| body | sweep | height range along the axis: face mm (line mm) | overshoot mm | off flat RMS / max: face mm | line mm | face − line RMS mm | bend ° over 10 mm: face mean / p90 (line's climb) |
|---|---|---|---|---|---|---|---|
| chin | Loft | 33.7 (33.8) | 0.1 | 7.1 / 15.7 | 8.7 / 15.8 | -1.6 | 11.1 / 27.2 (15.5) |
| chin | Field | 31.1 (29.4) | 1.7 | 8.1 / 16.8 | 8.7 / 15.8 | -0.6 | 13.7 / 36.8 (14.7) |
| ear | Loft | 6.8 (6.7) | 0.1 | 2 / 4 | 1.8 / 4 | 0.2 | 3 / 6.3 (4.3) |
| ear | Field | 7.2 (6.7) | 0.5 | 1.9 / 4.3 | 1.8 / 4 | 0.1 | 3.6 / 7 (4.3) |
| eye | Loft | 12.4 (12.4) | 0.1 | 3.5 / 7.2 | 3.6 / 7 | -0.1 | 13.8 / 27.2 (17) |
| eye | Field | 12.2 (12.4) | 0 | 3 / 7.2 | 3.6 / 7 | -0.6 | 14.3 / 30.7 (17) |
| larynx_large | Field | 85.8 (84.9) | 0.9 | 23.2 / 45.7 | 21.4 / 42.7 | 1.7 | 17.2 / 30.2 (19.4) |
| larynx_small | Loft | 42.7 (43.3) | 0 | 10.3 / 28.9 | 12.2 / 26.4 | -1.8 | 11.7 / 29 (21.6) |
| larynx_small | Field | 44.6 (43.1) | 1.7 | 10.5 / 30.5 | 12.2 / 26.4 | -1.6 | 13.5 / 26.3 (21.6) |
| nose | Loft | 14.6 (14.5) | 0.1 | 3.2 / 9.3 | 4.1 / 7.8 | -0.9 | 12.8 / 24.9 (19.4) |
| nose | Field | 14.5 (14.5) | 0 | 3 / 9.1 | 4.1 / 7.8 | -1.1 | 13.5 / 27 (19.4) |
| scalp | Loft | 68 (67.9) | 0.1 | 12.9 / 33.8 | 17.1 / 33.2 | -4.2 | 5.3 / 7.3 (7.5) |
| scalp | Field | 55.6 (54.3) | 1.3 | 12.7 / 32.9 | 17.1 / 33.2 | -4.3 | 8.5 / 11.5 (7.5) |
| test_bolus_standard | Loft | 13.2 (13.2) | 0.1 | 3 / 9.2 | 3.8 / 8 | -0.8 | 5.4 / 12.9 (10.1) |
| test_bolus_standard | Field | 13.4 (13.2) | 0.2 | 2.6 / 9 | 3.8 / 8 | -1.2 | 4.2 / 8.1 (10.1) |

### What the quality measures cost, ms

| body | line and uncut mould | Loft halves | Field halves |
|---|---|---|---|
| chin | 41 | 578 | 609 |
| ear | 32 | 633 | 846 |
| eye | 16 | 460 | 433 |
| larynx_large | 165 | - | 5192 |
| larynx_small | 41 | 885 | 1292 |
| nose | 21 | 327 | 387 |
| scalp | 476 | 2057 | 1883 |
| test_bolus_standard | 83 | 1647 | 2416 |

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Bisector, solid surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|---|
| chin | 293 | 4 / 180 | 1 / 63 | 696 / 341 | 928 / 1228 | 175 / 220 |
| ear | 235 | 2 / 90 | 1 / 54 | 439 / 367 | 427 / 597 | 100 / 155 |
| eye | 115 | 1 / 56 | 0 / 37 | 185 / 208 | 192 / 351 | 37 / 98 |
| larynx_large | 4015 | 38 / 530 | 23 / 276 | 2790 / 1529 | 2146 / 3263 | 739 / 603 |
| larynx_small | 873 | 34 / 282 | 5 / 141 | 1164 / 1308 | 1052 / 1588 | 144 / 193 |
| nose | 115 | 1 / 63 | 0 / 34 | 271 / 207 | 230 / 341 | 35 / 89 |
| scalp | 1064 | 39 / 417 | 16 / 121 | 5148 / 1281 | 8820 / 4994 | 680 / 463 |
| test_bolus_standard | 1361 | 7 / 136 | 4 / 319 | 1068 / 599 | 1048 / 1836 | 312 / 356 |
