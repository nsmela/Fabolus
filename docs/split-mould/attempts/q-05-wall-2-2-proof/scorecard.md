# Parting split scorecard

Every body in tests/files/3mf against each sweep the view offers, under the view's own recipe.
Slopes and dihedrals are over the mating face: the flange outside the body and inside the mould.

**Moulds: rebuilt for this run at wall 2 mm, base 2 mm, top 2 mm (FABOLUS_SCORECARD_WALL=2,2); the fixture holds wall 2 mm, base 2 mm, top 2 mm.** The wall is the land round the cavity; see Quality.

| body | body, mm | mould, mm | wall mm | base / top mm | wall, % of the body's longest side | wall, % of the mould's longest side |
|---|---|---|---|---|---|---|
| chin | 93.4 × 33.2 × 72.9 | 95.4 × 37 × 76.9 | 2 | 2 / 2 | 2.1 | 2.1 |
| ear | 17 × 74.3 × 80.1 | 20.5 × 77.6 × 84.1 | 2 | 2 / 2 | 2.5 | 2.4 |
| eye | 47.6 × 17.6 × 59 | 50.8 × 20.9 × 63 | 2 | 2 / 2 | 3.4 | 3.2 |
| larynx_large | 229.4 × 78.9 × 110.4 | 232.9 × 82.5 × 114.4 | 2 | 2 / 2 | 0.9 | 0.9 |
| larynx_small | 83.3 × 58.8 × 91.6 | 86.7 × 61.6 × 95.6 | 2 | 2 / 2 | 2.2 | 2.1 |
| nose | 41.5 × 34 × 52.4 | 45.2 × 37.3 × 56.4 | 2 | 2 / 2 | 3.8 | 3.5 |
| scalp | 151.3 × 78.8 × 120.5 | 154.8 × 82.2 × 124.5 | 2 | 2 / 2 | 1.3 | 1.3 |
| test_bolus_standard | 129.1 × 46 × 135 | 132.4 × 49.6 × 139 | 2 | 2 / 2 | 1.5 | 1.4 |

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
| chin | Loft | 25 (19.5) | 37.3 (46.9) | 89.9 (89.9) | 5.3 (10.7) | line climb 50.6, neither 42.3 |
| chin | Sweep | 61 (58.2) | 76.8 (74) | 89.7 (89.9) | 92.3 (86.9) | neither 1118.3, line climb 132.5 |
| chin | Bisector | 70.8 (66.8) | 87.7 (85.8) | 90 (90) | 97.2 (93) | neither 1380.8, line climb 128.6 |
| chin | Bisector, solid | 70.8 (66.8) | 87.7 (85.8) | 90 (90) | 97.2 (93) | neither 1380.8, line climb 128.6 |
| chin | Field | 23.3 (24.9) | 43.1 (52) | 79 (81.9) | 8.4 (19.7) | line climb 84.6, neither 79.9 |
| ear | Loft | 5.2 (4.9) | 9.8 (10.6) | 49.5 (49.5) | 0.2 (0) | neither 2.4 |
| ear | Sweep | 11.8 (11.2) | 18.8 (18.2) | 41.8 (68.1) | 0 (0.3) |  |
| ear | Bisector | 17 (16.1) | 30.3 (32.7) | 88.7 (88.7) | 2.9 (3.8) | neither 43.5 |
| ear | Bisector, solid | 17 (16.1) | 30.3 (32.7) | 88.7 (88.7) | 2.9 (3.8) | neither 43.5 |
| ear | Field | 4.7 (6.3) | 9.7 (21.6) | 46.9 (46.9) | 0 (0) | neither 0.7 |
| eye | Loft | 13.1 (11.4) | 29.3 (27.7) | 72.8 (76.5) | 3 (2.6) | line climb 34.3, neither 3.9 |
| eye | Sweep | 23.5 (27.2) | 69.4 (54.1) | 86.2 (90) | 21.5 (17.4) | line climb 130.9, neither 143.7 |
| eye | Bisector | 27.9 (29.4) | 81.5 (75.7) | 90 (90) | 31.7 (32.9) | neither 297.2, line climb 117.6 |
| eye | Bisector, solid | 27.9 (29.4) | 81.5 (75.7) | 90 (90) | 31.7 (32.9) | neither 297.2, line climb 117.6 |
| eye | Field | 13.4 (10.9) | 24.1 (23.7) | 68.6 (68.6) | 1.8 (1) | line climb 19.3, neither 4 |
| larynx_large | Loft | 28.5 (33.7) | 77.9 (82.7) | 90 (90) | 35.1 (40.5) | line climb 7684.5, neither 7024.5 |
| larynx_large | Sweep | 56.3 (54.4) | 86.3 (84.8) | 90 (90) | 72.4 (65.9) | neither 3452.4, line climb 3332.4 |
| larynx_large | Bisector | 55.5 (49.6) | 87 (86.2) | 90 (90) | 68.3 (59.2) | neither 3424.6, line climb 2544.9 |
| larynx_large | Bisector, solid | 55.5 (49.6) | 87 (86.2) | 90 (90) | 68.3 (59.2) | neither 3424.6, line climb 2544.9 |
| larynx_large | Field | 32.3 (26.3) | 68.2 (69.2) | 87.6 (87.6) | 33.2 (28) | line climb 2710.7, neither 2138.1 |
| larynx_small | Loft | 29.2 (27.9) | 49.4 (53.9) | 89.8 (90) | 14 (17) | line climb 369, neither 276.5 |
| larynx_small | Sweep | 40.4 (61.8) | 77.6 (83.2) | 89.8 (90) | 45.8 (64.5) | neither 1712.8, line climb 735.5 |
| larynx_small | Bisector | 49.6 (58.9) | 82.7 (83.3) | 90 (90) | 54.3 (63.3) | neither 2012.2, line climb 1361.1 |
| larynx_small | Bisector, solid | 49.6 (58.9) | 82.7 (83.3) | 90 (90) | 54.3 (63.3) | neither 2012.2, line climb 1361.1 |
| larynx_small | Field | 27.9 (31) | 49.2 (64.5) | 77.7 (77.7) | 14.6 (25.9) | neither 327.2, line climb 353.2 |
| nose | Loft | 16.4 (13.9) | 30.5 (30.8) | 44.2 (50.5) | 0 (0.3) |  |
| nose | Sweep | 23.4 (23.1) | 33.9 (33.9) | 45.6 (50.5) | 1.3 (0.4) | neither 7.9 |
| nose | Bisector | 20.6 (23.2) | 39.8 (45.9) | 72.5 (84.9) | 5.4 (11) | neither 39.5 |
| nose | Bisector, solid | 20.6 (23.2) | 39.8 (45.9) | 72.5 (84.9) | 5.4 (11) | neither 39.5 |
| nose | Field | 14 (16.7) | 29.9 (52.3) | 51 (64.6) | 0.4 (21.2) | neither 3 |
| scalp | Loft | 31.1 (27.7) | 41.9 (41.8) | 50.2 (87.9) | 1.4 (5.9) | line climb 36.4, neither 26.2 |
| scalp | Sweep | 67.2 (64.7) | 76.8 (77.7) | 82.6 (88.1) | 87.5 (76.9) | neither 5275.4, line climb 442.9 |
| scalp | Bisector | 71.6 (68) | 85.8 (84.2) | 90 (90) | 92.4 (84.2) | neither 3020, line climb 1715.9 |
| scalp | Bisector, solid | 71.6 (68) | 85.8 (84.2) | 90 (90) | 92.4 (84.2) | neither 3020, line climb 1715.9 |
| scalp | Field | 28.3 (29.6) | 44.2 (64.4) | 70.5 (80) | 9.4 (25.4) | line climb 313.2, neither 126.6 |
| test_bolus_standard | Loft | 7.5 (7.1) | 15.2 (16.2) | 36.1 (55.4) | 0 (0.1) |  |
| test_bolus_standard | Sweep | 18.3 (19) | 29.9 (36.6) | 70.1 (79.7) | 0.7 (2.3) | neither 41.3 |
| test_bolus_standard | Bisector | 14.9 (15.1) | 28.6 (30.8) | 78.3 (83.7) | 4.2 (5.6) | neither 244.5 |
| test_bolus_standard | Bisector, solid | 14.9 (15.1) | 28.6 (30.8) | 78.3 (83.7) | 4.2 (5.6) | neither 244.5 |
| test_bolus_standard | Field | 6.3 (14.5) | 12.6 (31.4) | 39.3 (49.8) | 0 (0) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Loft | 1.5 / 26.3 / 77.4 | 1.1 / 10.5 / 32.5 |
| chin | Sweep | 5.6 / 50.1 / 50.1 | 3.3 / 19.3 / 30.9 |
| chin | Bisector | 2.2 / 37.7 / 98.4 | 2.7 / 36.5 / 114.4 |
| chin | Bisector, solid | 2.2 / 37.7 / 98.4 | 2.7 / 36.5 / 114.4 |
| chin | Field | 1.6 / 29.8 / 60.9 | 1.7 / 39.6 / 57.9 |
| ear | Loft | 1.4 / 22.9 / 47.7 | 0.3 / 3.1 / 45.4 |
| ear | Sweep | 2.5 / 43.7 / 47.2 | 0.8 / 40.5 / 40.5 |
| ear | Bisector | 3 / 37.6 / 77 | 3.1 / 16.2 / 56.6 |
| ear | Bisector, solid | 3 / 37.6 / 77 | 3.1 / 16.2 / 56.6 |
| ear | Field | 0.4 / 23.1 / 36.9 | 0.4 / 21.4 / 37.5 |
| eye | Loft | 2.5 / 47.4 / 61.8 | 1 / 6 / 43.4 |
| eye | Sweep | 3.6 / 61.9 / 65.6 | 5.5 / 60.8 / 60.8 |
| eye | Bisector | 2.7 / 23.2 / 88 | 2.7 / 16.9 / 37.8 |
| eye | Bisector, solid | 2.7 / 23.2 / 88 | 2.7 / 16.9 / 37.8 |
| eye | Field | 1.2 / 24.7 / 50.6 | 1.5 / 34.2 / 82.6 |
| larynx_large | Loft | 3.9 / 68.5 / 177.9 | 4.9 / 63.1 / 177.5 |
| larynx_large | Sweep | 3.8 / 81.2 / 128.5 | 7.3 / 92.8 / 153.1 |
| larynx_large | Bisector | 3.3 / 42 / 111.4 | 2.9 / 42.3 / 122.5 |
| larynx_large | Bisector, solid | 3.3 / 42 / 111.4 | 2.9 / 42.3 / 122.5 |
| larynx_large | Field | 1.2 / 36.4 / 118.4 | 1.3 / 41.4 / 138.8 |
| larynx_small | Loft | 1.5 / 37.2 / 46.8 | 1 / 52.6 / 75.9 |
| larynx_small | Sweep | 7.7 / 51.5 / 70.6 | 9.9 / 69.7 / 75.9 |
| larynx_small | Bisector | 2.6 / 49.9 / 139.5 | 2.4 / 44.4 / 172.1 |
| larynx_small | Bisector, solid | 2.6 / 49.9 / 139.5 | 2.4 / 44.4 / 172.1 |
| larynx_small | Field | 1.3 / 30.7 / 65.3 | 1.6 / 45.2 / 97.1 |
| nose | Loft | 4.4 / 20.3 / 24.8 | 1.5 / 3.5 / 3.6 |
| nose | Sweep | 4.4 / 13.4 / 13.4 | 1.3 / 1.6 / 1.6 |
| nose | Bisector | 2.7 / 30.1 / 51.4 | 2.6 / 17.3 / 34.9 |
| nose | Bisector, solid | 2.7 / 30.1 / 51.4 | 2.6 / 17.3 / 34.9 |
| nose | Field | 1.5 / 24.9 / 41.2 | 1.8 / 28.3 / 42.9 |
| scalp | Loft | 1.2 / 7.8 / 40.8 | 0.8 / 3.3 / 3.8 |
| scalp | Sweep | 1.8 / 7.1 / 8.4 | 1.4 / 5.4 / 7.9 |
| scalp | Bisector | 2.7 / 20.6 / 63.4 | 2.4 / 21 / 76.7 |
| scalp | Bisector, solid | 2.7 / 20.6 / 63.4 | 2.4 / 21 / 76.7 |
| scalp | Field | 0.7 / 21 / 90.7 | 0.8 / 37.3 / 79.5 |
| test_bolus_standard | Loft | 1 / 11.5 / 15.5 | 0.3 / 1.3 / 1.6 |
| test_bolus_standard | Sweep | 1.9 / 21.2 / 89.1 | 0.5 / 7.6 / 10.4 |
| test_bolus_standard | Bisector | 1.8 / 32.5 / 85 | 1.2 / 12.1 / 75.3 |
| test_bolus_standard | Bisector, solid | 1.8 / 32.5 / 85 | 1.2 / 12.1 / 75.3 |
| test_bolus_standard | Field | 0.3 / 11.3 / 28 | 0.3 / 10.5 / 38.9 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | 2 (55.5 / 44.4) | 1 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.5 / 44.4 |
| chin | Sweep | 2 (52.3 / 47.6) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 8.2 | 3 | 3.7 | WARN | split 52.3 / 47.6, 2 warning(s) |
| chin | Bisector | 2 (51.6 / 48.3) | 0 → 0 | yes | n/a | 12 | NO | 0 | yes | 341.6 | 48 | 94.1 | REFUSE | refused: Split.CutterNotSolid |
| chin | Bisector, solid | 2 (51.6 / 48.4) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 341.6 | 48 | 109.3 | WARN | split 51.6 / 48.4, 2 warning(s) |
| chin | Field | 2 (55.1 / 44.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.1 / 44.8 |
| ear | Loft | 2 (56 / 43.8) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56 / 43.8 |
| ear | Sweep | 2 (54.6 / 45.2) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 54.6 / 45.2 |
| ear | Bisector | 2 (55.3 / 44.5) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterNotSolid |
| ear | Bisector, solid | 2 (55.4 / 44.6) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.4 / 44.6 |
| ear | Field | 2 (56 / 43.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56 / 43.8 |
| eye | Loft | 2 (54.3 / 45.4) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 54.3 / 45.4 |
| eye | Sweep | 2 (54 / 45.6) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 54 / 45.6 |
| eye | Bisector | 2 (55.1 / 44.6) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 109.9 | 15.3 | 57 | REFUSE | refused: Split.CutterNotSolid |
| eye | Bisector, solid | 2 (55.2 / 44.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 109.9 | 15.3 | 67.2 | WARN | split 55.2 / 44.8, 2 warning(s) |
| eye | Field | 2 (52.7 / 47) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.7 / 47 |
| larynx_large | Loft | 1 (99.6) | 98 → 98 | yes | 0 | 3724 | yes | -0.32 | yes | 7558.8 | 8840.5 | fewer than two pieces | REFUSE | refused: Split.CutterCrossesItself |
| larynx_large | Sweep | 1 (99.9) | 2 → 2 | yes | 19 | 1206 | yes | -0.43 | yes | 2000.4 | 316.8 | fewer than two pieces | REFUSE | refused: Split.SealBreached |
| larynx_large | Bisector | 2 (57.3 / 42.7) | 1 → 1 | yes | n/a | 36 | yes | 0 | yes | 2220.9 | 303.5 | 2197.9 | REFUSE | refused: Split.CutterCrossesItself |
| larynx_large | Bisector, solid | 2 (57.3 / 42.7) | 1 → 1 | yes | n/a | 0 | yes | 0 | yes | 2220.9 | 303.5 | 2367.5 | REFUSE | refused: Split.Specks |
| larynx_large | Field | 2 (60 / 39.9) | 1 → 1 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.Specks |
| larynx_small | Loft | 2 (52.9 / 46.9) | 6 → 1 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.Specks |
| larynx_small | Sweep | 2 (57.6 / 42.2) | 1 → 1 | yes | 18 | 8 | yes | 0 | yes | 308.3 | 21.3 | 235.7 | REFUSE | refused: Split.SealBreached |
| larynx_small | Bisector | 2 (56.5 / 43.2) | 1 → 1 | yes | n/a | 151 | NO | 0 | yes | 1164.2 | 269.3 | 1062.5 | REFUSE | refused: Split.CutterNotSolid |
| larynx_small | Bisector, solid | 2 (56.7 / 43.3) | 1 → 1 | yes | n/a | 0 | yes | 0 | yes | 1164.2 | 269.3 | 1136.7 | REFUSE | refused: Split.Specks |
| larynx_small | Field | 2 (52.8 / 47) | 2 → 2 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.Specks |
| nose | Loft | 2 (55.7 / 44.2) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.7 / 44.2 |
| nose | Sweep | 2 (57.2 / 42.7) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 57.2 / 42.7 |
| nose | Bisector | 2 (56.4 / 43.4) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterNotSolid |
| nose | Bisector, solid | 2 (56.5 / 43.5) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.5 / 43.5 |
| nose | Field | 2 (55.8 / 44.1) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.8 / 44.1 |
| scalp | Loft | 2 (62.6 / 37.3) | 1 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 62.6 / 37.3 |
| scalp | Sweep | 2 (50.6 / 49.2) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.6 / 49.2 |
| scalp | Bisector | 2 (50.5 / 49.4) | 0 → 0 | yes | n/a | 47 | NO | 0 | yes | 349.4 | 44.8 | 32.3 | REFUSE | refused: Split.CutterNotSolid |
| scalp | Bisector, solid | 2 (50.6 / 49.4) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 349.4 | 44.8 | 53.3 | WARN | split 50.6 / 49.4, 2 warning(s) |
| scalp | Field | 2 (61.8 / 38.2) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 61.8 / 38.2 |
| test_bolus_standard | Loft | 2 (52.5 / 47.4) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.5 / 47.4 |
| test_bolus_standard | Sweep | 2 (56.2 / 43.6) | 0 → 0 | yes | 0 | 77 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterCrossesItself |
| test_bolus_standard | Bisector | 2 (52.6 / 47.2) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.6 / 47.2 |
| test_bolus_standard | Bisector, solid | 2 (52.7 / 47.3) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.7 / 47.3 |
| test_bolus_standard | Field | 2 (52.7 / 47.1) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.7 / 47.1 |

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
| chin | Loft | 2 / 2 (2.1%) rebuilt | **1.0** (0.97) | **3.1**; 3.0 / 5.1 (0.7) | 27 (2.1) | **0.25**, **5.1** | 0.32, **3.3** | **46** | **0.11**, **0.27** | **1693** (696, 0.5) | 0 | 13; **134** (43); 113 | **0.00** (0) / **0.00** (0); 31 | **8.7**; 0.1, -1.5 | thin for its size, narrow land, noisy line, off the line, sharp lip, rough, thin flap, knife edge, thin end, curved line |
| chin | Field | 2 / 2 (2.1%) rebuilt | **0.8** (0.73) | **3.9**; 3.7 / 6.1 (0) | 27 (2) | **0.25**, **5.1** | 0.29, 2.3 | **25** | **0.16**, 0.18 | **2312** (843, 0.34) | 0 | 12; **179** (59); 141 | **0.00** (0) / **0.00** (0); 26 | **8.7**; 1.6, -0.6 | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line |
| ear | Loft | 2 / 2 (2.4%) rebuilt | **2.4** (2.04) | **2.9**; 2.5 / 4.6 (1.9) | **8** (6.6) | **0.25**, **6.5** | 0.32, 1.1 | 0 | 0.10, 0.11 | **120** (106, 0.45) | 0 | 30; **46** (16); 42 | **0.73** (1.5) / **0.00** (0); 3 | 1.8; 0.1, 0.2 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end |
| ear | Field | 2 / 2 (2.4%) rebuilt | **2.4** (2.03) | **3.0**; 2.5 / 4.7 (1.9) | **8** (6.8) | **0.25**, **6.5** | 0.32, 1.0 | 0 | **0.10**, 0.14 | **94** (83, 0.33) | 0 | 32; **46** (16); 38 | 1.00 (2) / **0.00** (0); 3 | 1.8; 0.3, 0.1 | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end |
| eye | Loft | 2 / 2 (3.2%) rebuilt | **3.1** (1.93) | 4.2; 2.6 / 5.6 (2.3) | **9** (3.8) | **0.30**, **7.4** | 0.38, **3.1** | 9 | **0.11**, 0.11 | **202** (62, 0.13) | 0 | 43; **29** (13); 8 | **0.00** (0) / **0.00** (0); 0 | 3.6; 0.1, -0.1 | thin for its size, would tip, noisy line, off the line, rough, thin flap, knife edge, thin end |
| eye | Field | 2 / 2 (3.2%) rebuilt | **3.1** (1.93) | 4.2; 2.6 / 6.0 (2.3) | **6** (6.3) | **0.30**, **7.4** | 0.36, 1.7 | 4 | **0.12**, 0.16 | **193** (60, 0.47) | 0 | 21; **21** (9); 10 | **0.00** (0) / **0.59** (1.2); 0 | 3.6; 0.0, -0.6 | thin for its size, would tip, noisy line, rough, thin flap, knife edge, thin end |
| larynx_large | Loft | 2 / 2 (0.9%) rebuilt | - | - | - | - | - | - | - | - | - | - | - | - | not measured: 1 piece(s) |
| larynx_large | Field | 2 / 2 (0.9%) rebuilt | **1.0** (2.22) | **1.3**; 3.1 / 8.8 (0.1) | 33 (1.5) | **0.30**, **7.7** | 0.35, **6.4** | 4 | **0.17**, **0.30** | **2058** (483, 0.28) | 0 | 18; **119** (17); 71 | **0.00** (0) / **0.00** (0); 22 | **21.4**; 0.6, **1.6** | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line, curved face |
| larynx_small | Loft | 2 / 2 (2.1%) rebuilt | **2.6** (2.45) | **3.5**; 3.4 / 9.2 (0) | 17 (3.4) | **0.32**, **10.2** | 0.37, **7.0** | 5 | **0.14**, **0.21** | **387** (122, 0.5) | 0 | 19; **41** (10); 29 | **0.00** (0) / **0.00** (0); 2 | **12.2**; 0.0, -1.8 | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line |
| larynx_small | Field | 2 / 2 (2.1%) rebuilt | **2.4** (2.32) | **3.3**; 3.1 / 7.8 (0) | 17 (3.5) | **0.32**, **10.2** | 0.34, **3.2** | 5 | **0.17**, **0.26** | **453** (164, 0.45) | 0 | 25; **35** (9); 20 | **0.00** (0) / **0.08** (0.2); 4 | **12.2**; 1.7, -1.7 | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line |
| nose | Loft | 2 / 2 (3.5%) rebuilt | **3.4** (1.92) | **3.5**; 2.0 / 2.7 (13) | **3** (5.4) | **0.25**, **7.1** | 0.26, 0.5 | 0 | 0.07, 0.05 | **29** (11, 0.54) | 0 | 47; **17** (8); 0 | **0.28** (0.6) / 1.42 (2.8); 3 | 4.1; 0.1, -1.0 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end |
| nose | Field | 2 / 2 (3.5%) rebuilt | **3.4** (1.9) | **3.7**; 2.1 / 2.6 (5.3) | **2** (5.4) | **0.25**, **7.1** | 0.27, 0.7 | 0 | **0.10**, 0.14 | **43** (16, 0.43) | 0 | 51; **14** (7); 0 | **0.40** (0.8) / 1.43 (2.9); 3 | 4.1; 0.0, -1.1 | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end |
| scalp | Loft | 2 / 2 (1.3%) rebuilt | **1.3** (1.97) | **2.0**; 3.1 / 6.5 (0) | 15 (2.1) | 0.12, 0.8 | 0.16, 2.5 | **49** | 0.03, 0.11 | **1435** (744, 0.23) | 0 | 48; **125** (22); 0 | **0.00** (0) / 0.84 (1.7); 14 | **17.1**; 0.1, -4.3 | thin for its size, narrow land, sharp lip, thin flap, knife edge, thin end, curved line |
| scalp | Field | 2 / 2 (1.3%) rebuilt | **1.3** (1.98) | **1.9**; 3.0 / 6.6 (0) | 14 (2.1) | 0.12, 0.8 | 0.13, 1.6 | 1 | **0.12**, 0.16 | **904** (565, 0.22) | 0 | 45; **99** (17); 5 | **0.00** (0) / **0.65** (1.3); 4 | **17.1**; 1.3, -4.3 | thin for its size, narrow land, rough, thin flap, knife edge, thin end, curved line |
| test_bolus_standard | Loft | 2 / 2 (1.4%) rebuilt | **1.6** (2.24) | **2.3**; 3.2 / 9.1 (1) | **4** (7.9) | 0.18, 4.1 | 0.18, 0.4 | 0 | 0.03, 0.03 | **101** (49, 0.47) | 0 | 47; **31** (6); 0 | **0.27** (0.5) / **0.00** (0); 1 | 3.8; 0.1, -0.8 | thin for its size, narrow land, would tip, thin flap, knife edge, thin end |
| test_bolus_standard | Field | 2 / 2 (1.4%) rebuilt | **1.6** (2.24) | **2.3**; 3.2 / 9.1 (1) | **3** (8.7) | 0.18, 4.1 | 0.17, 0.4 | 0 | 0.04, 0.12 | **77** (38, 0.42) | 0 | 45; **33** (7); 10 | **0.63** (1.3) / **0.00** (0); 1 | 3.8; 0.3, -1.2 | thin for its size, narrow land, would tip, thin flap, knife edge, thin end |

## Height field: where the body is really parted

Every other sweep's flange starts at the traced line, so it parts the body on it. A height field parts the body
where its surface meets the skin, which is the traced line only where the surface was held to it. The rim wall
is the strip between the rim's two creases, about a millimetre wide; the traced line's own figure beside it is
what the test makes of a line known to be in the wall.

| body | slope limit ° | held to the line (within mm) | cell mm | parted along mm (traced mm) | off the traced line: mean / p90 / max mm | % of its length past 1 mm | % past 3 mm | % outside the rim wall (the traced line by the same test) |
|---|---|---|---|---|---|---|---|---|
| chin | 90 | yes (its range in a cell) | 1 | 302 (292) | 0.24 / 0.5 / 2.4 | 4.9 | 0 | 8.5 (3.5) |
| ear | 90 | yes (its range in a cell) | 1 | 266 (260) | 0.11 / 0.31 / 1.1 | 0.1 | 0 | 15.1 (8) |
| eye | 90 | yes (its range in a cell) | 1 | 179 (175) | 0.19 / 0.45 / 1.8 | 3.1 | 0 | 17.5 (14.5) |
| larynx_large | 90 | yes (its range in a cell) | 1 | 1032 (972) | 0.8 / 3 / 6.4 | 20.2 | 10 | 5.8 (3.7) |
| larynx_small | 90 | yes (its range in a cell) | 1 | 524 (499) | 0.39 / 0.94 / 3.1 | 7.9 | 0.3 | 60.7 (57.8) |
| nose | 90 | yes (its range in a cell) | 1 | 170 (170) | 0.18 / 0.4 / 0.7 | 0 | 0 | 6.4 (6.2) |
| scalp | 90 | yes (its range in a cell) | 1 | 504 (500) | 0.17 / 0.35 / 1.6 | 1.1 | 0 | 11 (10.1) |
| test_bolus_standard | 90 | yes (its range in a cell) | 1 | 415 (415) | 0.07 / 0.15 / 0.4 | 0 | 0 | 14.5 (15.1) |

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
| chin | Loft | 13313 | 156 / 540 | 5.2 | 650 | 4.9 | 5 (0), 5 (0) |
| chin | Sweep | 13313 | 156 / 610 | 5.8 | 720 | 5.4 | 5 (0), 5 (0) |
| chin | Bisector | 13313 | 176 / 615 | 5.9 | 734 | 5.5 | 5 (0), 5 (0) |
| chin | Bisector, solid | 13313 | 176 / 615 | 5.9 | 734 | 5.5 | 5 (0), 5 (0) |
| chin | Field | 13313 | 161 / 600 | 5.7 | 706 | 5.3 | 5 (0), 5 (0) |
| ear | Loft | 11035 | 143 / 142 | 2.6 | 102 | 0.9 | 5 (0), 5 (0) |
| ear | Sweep | 11035 | 142 / 144 | 2.6 | 102 | 0.9 | 5 (0), 5 (0) |
| ear | Bisector | 11035 | 144 / 143 | 2.6 | 104 | 0.9 | 5 (0), 5 (0) |
| ear | Bisector, solid | 11035 | 144 / 143 | 2.6 | 104 | 0.9 | 5 (0), 5 (0) |
| ear | Field | 11035 | 140 / 143 | 2.6 | 101 | 0.9 | 5 (0), 5 (0) |
| eye | Loft | 4711 | 126 / 200 | 6.9 | 199 | 4.2 | 7 (0.1), 0 (0) |
| eye | Sweep | 4711 | 139 / 202 | 7.2 | 214 | 4.5 | 7 (0.1), 0 (0) |
| eye | Bisector | 4711 | 138 / 201 | 7.2 | 212 | 4.5 | 7 (0.1), 0 (0) |
| eye | Bisector, solid | 4711 | 138 / 201 | 7.2 | 212 | 4.5 | 7 (0.1), 0 (0) |
| eye | Field | 4711 | 128 / 194 | 6.8 | 193 | 4.1 | 7 (0.1), 0 (0) |
| larynx_large | Loft | - | not two halves | - | - | - | 595 (1.3), 253 (0.6) |
| larynx_large | Sweep | - | not two halves | - | - | - | 595 (1.3), 253 (0.6) |
| larynx_large | Bisector | 44343 | 2393 / 1895 | 9.7 | 3481 | 7.9 | 595 (1.3), 253 (0.6) |
| larynx_large | Bisector, solid | 44343 | 2393 / 1894 | 9.7 | 3482 | 7.9 | 595 (1.3), 253 (0.6) |
| larynx_large | Field | 44343 | 2264 / 1712 | 9 | 3173 | 7.2 | 595 (1.3), 253 (0.6) |
| larynx_small | Loft | 13617 | 386 / 206 | 4.3 | 250 | 1.8 | 23 (0.2), 3 (0) |
| larynx_small | Sweep | 13617 | 720 / 170 | 6.5 | 513 | 3.8 | 23 (0.2), 3 (0) |
| larynx_small | Bisector | 13617 | 777 / 176 | 7 | 607 | 4.5 | 23 (0.2), 3 (0) |
| larynx_small | Bisector, solid | 13617 | 778 / 176 | 7 | 608 | 4.5 | 23 (0.2), 3 (0) |
| larynx_small | Field | 13617 | 661 / 187 | 6.2 | 496 | 3.6 | 23 (0.2), 3 (0) |
| nose | Loft | 5950 | 38 / 106 | 2.4 | 42 | 0.7 | 4 (0.1), 0 (0) |
| nose | Sweep | 5950 | 38 / 108 | 2.4 | 44 | 0.7 | 4 (0.1), 0 (0) |
| nose | Bisector | 5950 | 38 / 108 | 2.4 | 43 | 0.7 | 4 (0.1), 0 (0) |
| nose | Bisector, solid | 5950 | 38 / 108 | 2.4 | 43 | 0.7 | 4 (0.1), 0 (0) |
| nose | Field | 5950 | 30 / 104 | 2.3 | 39 | 0.7 | 4 (0.1), 0 (0) |
| scalp | Loft | 41998 | 1163 / 1 | 2.8 | 1035 | 2.5 | 12 (0), 0 (0) |
| scalp | Sweep | 41998 | 1248 / 1 | 3 | 1120 | 2.7 | 12 (0), 0 (0) |
| scalp | Bisector | 41998 | 1223 / 1 | 2.9 | 1073 | 2.6 | 12 (0), 0 (0) |
| scalp | Bisector, solid | 41998 | 1223 / 1 | 2.9 | 1073 | 2.6 | 12 (0), 0 (0) |
| scalp | Field | 41998 | 1142 / 1 | 2.7 | 992 | 2.4 | 12 (0), 0 (0) |
| test_bolus_standard | Loft | 32727 | 580 / 607 | 3.6 | 372 | 1.1 | 35 (0.1), 0 (0) |
| test_bolus_standard | Sweep | 32727 | 578 / 611 | 3.6 | 376 | 1.1 | 35 (0.1), 0 (0) |
| test_bolus_standard | Bisector | 32727 | 582 / 630 | 3.7 | 392 | 1.2 | 35 (0.1), 0 (0) |
| test_bolus_standard | Bisector, solid | 32727 | 582 / 630 | 3.7 | 392 | 1.2 | 35 (0.1), 0 (0) |
| test_bolus_standard | Field | 32727 | 582 / 617 | 3.7 | 376 | 1.1 | 35 (0.1), 0 (0) |

## Where the verdict and what Apply returns disagree, and why each fails

- **chin / Sweep** - WARN: flange doubles back; halves foul when pulled. Apply: split 52.3 / 47.6, 2 warning(s). Best other direction leaves 0 mm² facing away, 27.9° off the axis.
- **chin / Bisector** - REFUSE: cutter crosses itself; cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 278.9 mm² facing away, 13.9° off the axis.
- **chin / Bisector, solid** - WARN: flange doubles back; halves foul when pulled. Apply: split 51.6 / 48.4, 2 warning(s). Best other direction leaves 278.9 mm² facing away, 13.9° off the axis.
- **ear / Bisector** - REFUSE: cutter not a clean solid. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **eye / Bisector** - REFUSE: cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 19.6° off the axis.
- **eye / Bisector, solid** - WARN: flange doubles back; halves foul when pulled. Apply: split 55.2 / 44.8, 2 warning(s). Best other direction leaves 0 mm² facing away, 19.6° off the axis.
- **larynx_large / Loft** - REFUSE: 1 piece(s); specks; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 6047.7 mm² facing away, 21° off the axis.
- **larynx_large / Sweep** - REFUSE: 1 piece(s); specks; seal breached; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.SealBreached. Best other direction leaves 1096.9 mm² facing away, 42° off the axis.
- **larynx_large / Bisector** - REFUSE: specks; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 1168.4 mm² facing away, 46° off the axis.
- **larynx_large / Bisector, solid** - REFUSE: specks; flange doubles back; halves foul when pulled. Apply: refused: Split.Specks. Best other direction leaves 1168.4 mm² facing away, 46° off the axis.
- **larynx_large / Field** - REFUSE: specks. Apply: refused: Split.Specks. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **larynx_small / Loft** - REFUSE: specks. Apply: refused: Split.Specks. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **larynx_small / Sweep** - REFUSE: specks; seal breached; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.SealBreached. Best other direction leaves 248.7 mm² facing away, 7.4° off the axis.
- **larynx_small / Bisector** - REFUSE: specks; cutter crosses itself; cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 841.8 mm² facing away, 23.7° off the axis.
- **larynx_small / Bisector, solid** - REFUSE: specks; flange doubles back; halves foul when pulled. Apply: refused: Split.Specks. Best other direction leaves 841.8 mm² facing away, 23.7° off the axis.
- **larynx_small / Field** - REFUSE: specks. Apply: refused: Split.Specks. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **nose / Bisector** - REFUSE: cutter not a clean solid. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **scalp / Bisector** - REFUSE: cutter crosses itself; cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 206.2 mm² facing away, 38.4° off the axis.
- **scalp / Bisector, solid** - WARN: flange doubles back; halves foul when pulled. Apply: split 50.6 / 49.4, 2 warning(s). Best other direction leaves 206.2 mm² facing away, 38.4° off the axis.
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
| chin | Loft | upper | 329 (6) | 11 (20) | 0.324 / 0.59 / 1.7 | 6.7 | 376 | 0.28 / 3.2 | (-46.5, 17, -18.7) | 47 / 118 | 0 / 8 |
| chin | Loft | lower | 311 (2) | 3 (5) | 0.306 / 0.67 / 1.29 | 7.4 | 391 | 0.39 / 3.3 | (-46.6, 16.6, -18.9) | 8 / 34 | 46 / 59 |
| chin | Field | upper | 303 (1) | 0 (0) | 0.293 / 0.73 / 1.5 | 6.9 | 317 | 0.25 / 2.1 | (-24.7, -13.9, -28.5) | 32 / 143 | 9 / 18 |
| chin | Field | lower | 302 (1) | 1 (3) | 0.291 / 0.73 / 1.39 | 6.6 | 321 | 0.27 / 2.3 | (-44.8, 17.4, -20.3) | 25 / 38 | 25 / 62 |
| ear | Loft | upper | 223 (6) | 16 (21) | 0.289 / 0.57 / 1.12 | 11.2 | 447 | 0.1 / 1.1 | (-1.9, 37, -10.9) | 73 / 90 | 0 / 0 |
| ear | Loft | lower | 231 (1) | 2 (5) | 0.318 / 0.68 / 1.14 | 11.3 | 482 | 0.11 / 0.9 | (-1.8, 36.7, -10.6) | 70 / 92 | 0 / 0 |
| ear | Field | upper | 236 (1) | 0 (0) | 0.322 / 0.69 / 1.15 | 11.4 | 493 | 0.14 / 1 | (-1.9, 36.9, -10.7) | 78 / 94 | 0 / 0 |
| ear | Field | lower | 236 (1) | 0 (0) | 0.323 / 0.7 / 1.16 | 11.4 | 495 | 0.14 / 0.9 | (-1.8, 36.8, -10.7) | 70 / 88 | 0 / 0 |
| eye | Loft | upper | 181 (2) | 4 (11) | 0.377 / 0.89 / 1.4 | 8.8 | 381 | 0.22 / 3.1 | (19.6, -4.3, -17.3) | 48 / 96 | 9 / 9 |
| eye | Loft | lower | 182 (3) | 3 (7) | 0.378 / 0.81 / 1.36 | 9.3 | 367 | 0.19 / 2.5 | (19.9, -4.8, -16.6) | 62 / 88 | 0 / 3 |
| eye | Field | upper | 175 (1) | 0 (0) | 0.342 / 0.77 / 1.07 | 8 | 303 | 0.21 / 1.7 | (14.7, -0.6, -21.8) | 69 / 98 | 4 / 7 |
| eye | Field | lower | 176 (1) | 0 (0) | 0.356 / 0.81 / 1.07 | 9.1 | 319 | 0.2 / 1.6 | (14.6, -0.5, -21.8) | 61 / 83 | 0 / 2 |
| larynx_large | Field | upper | 1026 (4) | 2 (4) | 0.351 / 0.7 / 1.52 | 11.4 | 468 | 0.81 / 6.4 | (45.9, -30, 38.9) | 39 / 87 | 4 / 17 |
| larynx_large | Field | lower | 1028 (2) | 0 (0) | 0.351 / 0.74 / 1.56 | 11.5 | 483 | 0.8 / 6.4 | (45.9, -30.1, 38.8) | 53 / 96 | 1 / 4 |
| larynx_small | Loft | upper | 495 (6) | 4 (11) | 0.304 / 0.56 / 1.08 | 11.7 | 410 | 0.6 / 6.9 | (-36.2, 0.3, 8) | 40 / 88 | 5 / 13 |
| larynx_small | Loft | lower | 555 (8) | 19 (48) | 0.372 / 0.66 / 1.96 | 11.9 | 497 | 0.52 / 7 | (-36.2, 0.2, 7.1) | 64 / 105 | 0 / 3 |
| larynx_small | Field | upper | 510 (4) | 0 (0) | 0.336 / 0.64 / 1.41 | 12.7 | 464 | 0.39 / 3.1 | (-34.2, -6.2, -2.5) | 48 / 84 | 5 / 9 |
| larynx_small | Field | lower | 511 (6) | 7 (6) | 0.336 / 0.65 / 1.37 | 13.3 | 458 | 0.4 / 3.2 | (-33.9, -6.4, -2.1) | 63 / 98 | 1 / 5 |
| nose | Loft | upper | 164 (6) | 4 (3) | 0.248 / 0.46 / 0.75 | 9.1 | 191 | 0.08 / 0.5 | (0.7, 12.4, 26) | 82 / 97 | 0 / 0 |
| nose | Loft | lower | 164 (2) | 0 (0) | 0.264 / 0.48 / 0.74 | 9.1 | 228 | 0.09 / 0.5 | (0.7, 12.3, 26) | 72 / 90 | 0 / 0 |
| nose | Field | upper | 163 (2) | 0 (0) | 0.266 / 0.51 / 0.76 | 9.8 | 233 | 0.19 / 0.6 | (-20.5, -0.3, -5.3) | 82 / 95 | 0 / 0 |
| nose | Field | lower | 163 (2) | 0 (0) | 0.265 / 0.52 / 0.75 | 9.8 | 232 | 0.19 / 0.7 | (0.1, 11.7, 25.6) | 74 / 87 | 0 / 0 |
| scalp | Loft | upper | 512 (1) | 0 (0) | 0.146 / 0.29 / 0.82 | 2.7 | 186 | 0.24 / 2.5 | (-75.3, -54.1, -24.1) | 10 / 30 | 49 / 78 |
| scalp | Loft | lower | 532 (12) | 28 (50) | 0.159 / 0.25 / 1.13 | 2.3 | 265 | 0.12 / 2.4 | (-75.2, -54.1, -24.6) | 98 / 180 | 0 / 0 |
| scalp | Field | upper | 507 (1) | 0 (0) | 0.133 / 0.17 / 1.11 | 0.4 | 126 | 0.21 / 1.6 | (74.7, -54.7, -25) | 35 / 44 | 1 / 52 |
| scalp | Field | lower | 507 (1) | 0 (0) | 0.134 / 0.17 / 1.15 | 0.4 | 126 | 0.16 / 1.5 | (74.6, -54.8, -25) | 119 / 139 | 0 / 0 |
| test_bolus_standard | Loft | upper | 393 (3) | 4 (14) | 0.180 / 0.35 / 0.69 | 5.1 | 245 | 0.06 / 0.4 | (-54.9, 10.4, -33.6) | 76 / 87 | 0 / 0 |
| test_bolus_standard | Loft | lower | 393 (4) | 3 (12) | 0.178 / 0.34 / 0.61 | 5.3 | 225 | 0.06 / 0.3 | (-54.6, 10.3, -33.7) | 76 / 136 | 0 / 1 |
| test_bolus_standard | Field | upper | 393 (2) | 1 (9) | 0.174 / 0.35 / 0.69 | 4.8 | 225 | 0.09 / 0.3 | (-63.3, 10, 8.2) | 78 / 92 | 0 / 0 |
| test_bolus_standard | Field | lower | 392 (2) | 1 (9) | 0.173 / 0.35 / 0.68 | 5.4 | 223 | 0.08 / 0.4 | (34.5, 3, -49.5) | 75 / 89 | 0 / 1 |

### Mating face roughness

| body | sweep | half | mating face mm² | RMS / p99 / max mm | along the axis: RMS / p99 mm | roughest 2 mm patch RMS mm | at | % not measured |
|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 1770 | 0.029 / 0.11 / 0.96 | 0.046 / 0.19 | 0.27 | (-47.8, 16.4, -19.4) | 0 |
| chin | Loft | lower | 1730 | 0.025 / 0.1 / 0.82 | 0.043 / 0.2 | 0.16 | (-25.4, -13.8, -29.1) | 0 |
| chin | Field | upper | 1959 | 0.039 / 0.16 / 0.35 | 0.051 / 0.2 | 0.16 | (-24.2, -14.7, -28.5) | 0 |
| chin | Field | lower | 1945 | 0.038 / 0.15 / 0.42 | 0.051 / 0.2 | 0.18 | (-24.2, -14.8, -28.5) | 0 |
| ear | Loft | upper | 1560 | 0.021 / 0.1 / 0.2 | 0.021 / 0.1 | 0.11 | (0, 31, -0.5) | 0 |
| ear | Loft | lower | 1553 | 0.021 / 0.09 / 0.19 | 0.021 / 0.1 | 0.11 | (0.1, 31.1, -0.6) | 0 |
| ear | Field | upper | 1574 | 0.022 / 0.1 / 0.41 | 0.023 / 0.1 | 0.14 | (2.4, 15.5, 38.9) | 0 |
| ear | Field | lower | 1566 | 0.023 / 0.1 / 0.46 | 0.023 / 0.1 | 0.14 | (2.5, 15.6, 38.5) | 0 |
| eye | Loft | upper | 1282 | 0.023 / 0.1 / 0.24 | 0.029 / 0.14 | 0.1 | (18.5, 1.6, -30.1) | 0 |
| eye | Loft | lower | 1285 | 0.023 / 0.11 / 0.26 | 0.029 / 0.14 | 0.11 | (14.2, 1.4, -21.9) | 0 |
| eye | Field | upper | 1306 | 0.028 / 0.12 / 0.39 | 0.031 / 0.13 | 0.16 | (12.6, 2.4, -22.3) | 0 |
| eye | Field | lower | 1304 | 0.028 / 0.12 / 0.44 | 0.032 / 0.13 | 0.16 | (13.1, 1.8, -22.2) | 0 |
| larynx_large | Field | upper | 14639 | 0.037 / 0.17 / 0.75 | 0.160 / 0.64 | 0.29 | (-40.8, -18.1, 15.2) | 0 |
| larynx_large | Field | lower | 14651 | 0.037 / 0.17 / 0.82 | 0.159 / 0.64 | 0.3 | (-40.7, -18.3, 15.6) | 0 |
| larynx_small | Loft | upper | 4410 | 0.033 / 0.13 / 0.43 | 0.043 / 0.18 | 0.2 | (-34.8, -3.5, 18.4) | 0 |
| larynx_small | Loft | lower | 4431 | 0.034 / 0.14 / 0.39 | 0.044 / 0.18 | 0.21 | (-35.2, -4.2, 17.1) | 0 |
| larynx_small | Field | upper | 4636 | 0.038 / 0.17 / 0.65 | 0.053 / 0.24 | 0.25 | (-35.2, -4.9, 16.7) | 0 |
| larynx_small | Field | lower | 4650 | 0.039 / 0.17 / 1.01 | 0.056 / 0.25 | 0.26 | (-35.3, -5.3, 16.6) | 0 |
| nose | Loft | upper | 739 | 0.016 / 0.06 / 0.13 | 0.017 / 0.07 | 0.05 | (-1.5, 9.9, -24.9) | 0 |
| nose | Loft | lower | 738 | 0.016 / 0.07 / 0.13 | 0.017 / 0.07 | 0.05 | (-1.3, 9.9, -25.6) | 0 |
| nose | Field | upper | 743 | 0.026 / 0.1 / 0.31 | 0.028 / 0.11 | 0.12 | (-0.2, 11.8, 25.4) | 0 |
| nose | Field | lower | 743 | 0.028 / 0.1 / 0.47 | 0.029 / 0.12 | 0.14 | (-22.4, 4.3, -14.1) | 0 |
| scalp | Loft | upper | 4530 | 0.009 / 0.02 / 0.18 | 0.010 / 0.03 | 0.1 | (-76.7, -53.7, -25.1) | 0 |
| scalp | Loft | lower | 4635 | 0.009 / 0.03 / 0.31 | 0.010 / 0.03 | 0.11 | (73.5, -54.4, -23.1) | 0 |
| scalp | Field | upper | 4660 | 0.027 / 0.12 / 0.56 | 0.035 / 0.15 | 0.16 | (74.3, -53.9, -25.9) | 0 |
| scalp | Field | lower | 4719 | 0.027 / 0.12 / 0.49 | 0.035 / 0.16 | 0.15 | (-73.3, -54.5, -26.2) | 0 |
| test_bolus_standard | Loft | upper | 5729 | 0.007 / 0.03 / 0.08 | 0.008 / 0.03 | 0.03 | (-30.7, 1.4, -50.8) | 0 |
| test_bolus_standard | Loft | lower | 5723 | 0.007 / 0.03 / 0.08 | 0.007 / 0.03 | 0.03 | (-55.9, 11.1, -32.1) | 0 |
| test_bolus_standard | Field | upper | 5676 | 0.010 / 0.04 / 0.33 | 0.010 / 0.04 | 0.1 | (-60.3, 14.7, -17.1) | 0 |
| test_bolus_standard | Field | lower | 5669 | 0.010 / 0.04 / 0.33 | 0.011 / 0.04 | 0.12 | (-60.4, 14.5, -17.3) | 0 |

### Thin parts

The uncut mould's own row comes first for each body: what was thin before the split.

| body | sweep | half | skin mm² | under 1 mm: mm² (%) | of it made by the cut: mm² (%) | that against cavity / outer wall / channel / more mating face mm² | under 2 mm: mm² (%) | of it made by the cut: mm² (%) | patches the cut made | largest: mm², median mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | uncut mould | - | 36558 | 6.9 (0.02) | - | - | 731.2 (2) | - | - | - | - |
| chin | Loft | upper | 18167 | 800 (4.4) | 799.6 (4.4) | 94 / 706 / 0 / 0 | 1794.4 (9.88) | 1690.5 (9.31) | 4 | 696.4, 0.5 | (-9.1, 16.3, 33.2) |
| chin | Loft | lower | 21764 | 901.3 (4.14) | 893.6 (4.11) | 641 / 253 / 0 / 0 | 1623.3 (7.46) | 1195.7 (5.49) | 6 | 471.2, 0.25 | (-12.9, 15.1, 28.5) |
| chin | Field | upper | 17875 | 1003.8 (5.62) | 1003.8 (5.62) | 158 / 845 / 0 / 0 | 2145.2 (12) | 2110 (11.8) | 3 | 842.9, 0.34 | (-7.2, 17, 34) |
| chin | Field | lower | 22474 | 1317.8 (5.86) | 1307.7 (5.82) | 571 / 737 / 0 / 1 | 2297.8 (10.22) | 1868.8 (8.32) | 7 | 656.9, 0.47 | (-4.4, -17.5, -27.7) |
| ear | uncut mould | - | 27767 | 0.4 (0) | - | - | 492.9 (1.78) | - | - | - | - |
| ear | Loft | upper | 15336 | 4.9 (0.03) | 4.4 (0.03) | 0 / 4 / 0 / 0 | 151.2 (0.99) | 23 (0.15) | 1 | 4.3, 0.45 | (-5, 38, -25.7) |
| ear | Loft | lower | 15487 | 115.5 (0.75) | 115.5 (0.75) | 8 / 107 / 0 / 0 | 613.7 (3.96) | 266.1 (1.72) | 2 | 106.4, 0.45 | (2.9, 34.2, 22.2) |
| ear | Field | upper | 15353 | 9.1 (0.06) | 8.7 (0.06) | 1 / 8 / 0 / 0 | 168.4 (1.1) | 35.9 (0.23) | 1 | 8.1, 0.63 | (-4.4, 38.4, -26.7) |
| ear | Field | lower | 15497 | 84.9 (0.55) | 84.9 (0.55) | 2 / 83 / 0 / 0 | 626.5 (4.04) | 271.4 (1.75) | 1 | 83.3, 0.33 | (2.8, 34.1, 23) |
| eye | uncut mould | - | 14386 | 0.1 (0) | - | - | 384.6 (2.67) | - | - | - | - |
| eye | Loft | upper | 8266 | 108.3 (1.31) | 108.3 (1.31) | 62 / 47 / 0 / 0 | 259.8 (3.14) | 185.2 (2.24) | 3 | 61.8, 0.13 | (16.9, -2.9, -18.6) |
| eye | Loft | lower | 8634 | 94 (1.09) | 94 (1.09) | 33 / 57 / 4 / 0 | 480.2 (5.56) | 186.3 (2.16) | 8 | 53.1, 0.49 | (22.8, -10.1, 10.2) |
| eye | Field | upper | 8118 | 111.8 (1.38) | 111.8 (1.38) | 63 / 49 / 0 / 0 | 404.6 (4.98) | 304.1 (3.75) | 3 | 60, 0.47 | (17, -4, -18.7) |
| eye | Field | lower | 8831 | 81.1 (0.92) | 81 (0.92) | 21 / 32 / 27 / 0 | 477 (5.4) | 179.8 (2.04) | 7 | 32.3, 0.44 | (23.8, -8.6, 5) |
| larynx_large | uncut mould | - | 135440 | 1.9 (0) | - | - | 264.3 (0.2) | - | - | - | - |
| larynx_large | Field | upper | 82010 | 1177.2 (1.44) | 1176 (1.43) | 662 / 491 / 18 / 5 | 2815.1 (3.43) | 2709.6 (3.3) | 25 | 482.8, 0.28 | (11.1, -28.4, -9.1) |
| larynx_large | Field | lower | 82533 | 881.5 (1.07) | 881.5 (1.07) | 170 / 698 / 11 / 3 | 1866.9 (2.26) | 1759.6 (2.13) | 24 | 243.7, 0.26 | (-93.3, -14.3, -57.5) |
| larynx_small | uncut mould | - | 43973 | 21.3 (0.05) | - | - | 281.4 (0.64) | - | - | - | - |
| larynx_small | Loft | upper | 25756 | 164 (0.64) | 159.9 (0.62) | 111 / 49 / 0 / 0 | 332.7 (1.29) | 218.9 (0.85) | 12 | 43.6, 0.26 | (28.2, -2.4, -37.8) |
| larynx_small | Loft | lower | 26936 | 244 (0.91) | 227.5 (0.84) | 64 / 133 / 30 / 0 | 615 (2.28) | 442.7 (1.64) | 8 | 122, 0.5 | (13.9, 5.7, -17.6) |
| larynx_small | Field | upper | 26289 | 292.1 (1.11) | 282.8 (1.08) | 234 / 48 / 1 / 0 | 788.4 (3) | 585.7 (2.23) | 11 | 164, 0.45 | (-32.1, -5.3, 7.5) |
| larynx_small | Field | lower | 26883 | 177.4 (0.66) | 170 (0.63) | 44 / 111 / 15 / 0 | 657.8 (2.45) | 585.7 (2.18) | 8 | 64.5, 0.38 | (-37.7, -8.5, 3.7) |
| nose | uncut mould | - | 15813 | 0.2 (0) | - | - | 750.3 (4.74) | - | - | - | - |
| nose | Loft | upper | 7393 | 22.7 (0.31) | 22.7 (0.31) | 0 / 23 / 0 / 0 | 198.9 (2.69) | 84.8 (1.15) | 2 | 11.4, 0.54 | (-21.3, 7.3, 21.8) |
| nose | Loft | lower | 9859 | 6 (0.06) | 5.8 (0.06) | 6 / 0 / 0 / 0 | 578.7 (5.87) | 5.8 (0.06) | 1 | 2.6, 0.46 | (-17.5, 6.7, 15.6) |
| nose | Field | upper | 7351 | 17.1 (0.23) | 17.1 (0.23) | 2 / 15 / 0 / 0 | 153.4 (2.09) | 63.3 (0.86) | 3 | 8.5, 0.45 | (-21.7, 6.9, 22.6) |
| nose | Field | lower | 9911 | 25.6 (0.26) | 25.5 (0.26) | 2 / 24 / 0 / 0 | 636 (6.42) | 45.7 (0.46) | 2 | 16.1, 0.43 | (-22.1, -2.1, 0.1) |
| scalp | uncut mould | - | 108040 | 0.5 (0) | - | - | 1800.8 (1.67) | - | - | - | - |
| scalp | Loft | upper | 58178 | 1412 (2.43) | 1410.6 (2.42) | 1166 / 245 / 0 / 0 | 3681.2 (6.33) | 1845.7 (3.17) | 9 | 743.6, 0.23 | (0.2, -5.8, 59.2) |
| scalp | Loft | lower | 58861 | 24.3 (0.04) | 24.3 (0.04) | 0 / 24 / 0 / 0 | 238 (0.4) | 186.2 (0.32) | 3 | 11.5, 0.43 | (64.3, -9.2, -61.8) |
| scalp | Field | upper | 59082 | 814.2 (1.38) | 813.7 (1.38) | 694 / 120 / 0 / 0 | 3449.7 (5.84) | 1389.5 (2.35) | 17 | 565.2, 0.22 | (0.9, -5.8, 59.2) |
| scalp | Field | lower | 58222 | 90.3 (0.16) | 90.3 (0.16) | 0 / 90 / 0 / 0 | 289.8 (0.5) | 249.9 (0.43) | 2 | 45.4, 0.33 | (-76.6, -54, -22.8) |
| test_bolus_standard | uncut mould | - | 83661 | 0.1 (0) | - | - | 820.2 (0.98) | - | - | - | - |
| test_bolus_standard | Loft | upper | 44946 | 50.7 (0.11) | 50.6 (0.11) | 0 / 50 / 1 / 0 | 258.7 (0.58) | 100.8 (0.22) | 1 | 49.3, 0.47 | (-65.7, 14.9, -14.8) |
| test_bolus_standard | Loft | lower | 50067 | 50.1 (0.1) | 50.1 (0.1) | 7 / 43 / 0 / 0 | 802.3 (1.6) | 153.6 (0.31) | 3 | 30.8, 0.55 | (64.1, 4.6, -57.2) |
| test_bolus_standard | Field | upper | 44837 | 22.6 (0.05) | 22.5 (0.05) | 0 / 23 / 0 / 0 | 283.4 (0.63) | 109.7 (0.24) | 1 | 21.6, 0.57 | (-66.2, 14, -14) |
| test_bolus_standard | Field | lower | 50069 | 54.2 (0.11) | 54.2 (0.11) | 7 / 48 / 0 / 0 | 833.5 (1.66) | 159 (0.32) | 4 | 38.3, 0.42 | (63.7, 4, -54.8) |

### Land: from the traced line to the outer wall, across the mating face

| body | sweep | half | least mm | at | p10 mm | median mm | % of line under 1 mm | % under 2 mm | % enclosed | % off the face |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 2.01 | (25.4, -14.8, -33) | 3.1 | 5.1 | 0 | 0 | 3.4 | 0 |
| chin | Loft | lower | 1.96 | (25.4, -14.8, -33) | 3 | 5.1 | 0 | 0.7 | 1 | 0 |
| chin | Field | upper | 3.2 | (43.7, 17.4, -17.6) | 3.7 | 6.3 | 0 | 0 | 0 | 0 |
| chin | Field | lower | 3.28 | (43.7, 17.4, -17.6) | 3.9 | 6.1 | 0 | 0 | 0 | 0 |
| ear | Loft | upper | 1.84 | (-4.5, -36.8, 9.2) | 2.5 | 4.6 | 0 | 1.9 | 1.5 | 9.2 |
| ear | Loft | lower | 1.86 | (-4.5, -36.8, 9.2) | 2.5 | 4.6 | 0 | 1.9 | 0.4 | 8.8 |
| ear | Field | upper | 1.89 | (-4.5, -36.8, 9.2) | 2.5 | 4.7 | 0 | 1.9 | 0 | 9.2 |
| ear | Field | lower | 1.91 | (-4.5, -36.8, 9.2) | 2.5 | 4.7 | 0 | 1.9 | 0 | 9.2 |
| eye | Loft | upper | 1.85 | (23.1, -5.5, -11) | 2.6 | 5.6 | 0 | 2.3 | 2.3 | 0 |
| eye | Loft | lower | 1.87 | (23.1, -5.5, -11) | 2.6 | 5.6 | 0 | 1.7 | 0 | 0 |
| eye | Field | upper | 1.86 | (23.1, -5.5, -11) | 2.6 | 6.1 | 0 | 2.3 | 0 | 0 |
| eye | Field | lower | 1.88 | (23.1, -5.5, -11) | 2.7 | 6 | 0 | 2.3 | 0 | 0 |
| larynx_large | Field | upper | 1.98 | (114.4, 3.9, -43.5) | 3.1 | 8.8 | 0 | 0.1 | 12.3 | 8.1 |
| larynx_large | Field | lower | 1.99 | (114.4, 3.9, -43.5) | 3.1 | 8.8 | 0 | 0.1 | 11.9 | 8.1 |
| larynx_small | Loft | upper | 2.48 | (37.8, -26, 0.3) | 3.4 | 9.2 | 0 | 0 | 0.4 | 4.2 |
| larynx_small | Loft | lower | 2.5 | (38, -25.5, 1.1) | 3.5 | 9.7 | 0 | 0 | 10.2 | 0 |
| larynx_small | Field | upper | 2.46 | (37.2, -27, -2.4) | 3.2 | 7.9 | 0 | 0 | 32 | 0 |
| larynx_small | Field | lower | 2.4 | (37.2, -27, -2.4) | 3.1 | 7.8 | 0 | 0 | 32.6 | 0 |
| nose | Loft | upper | 1.81 | (-20.4, -3, -2) | 2 | 2.7 | 0 | 13 | 2.4 | 0 |
| nose | Loft | lower | 1.8 | (-20.4, -3, -2) | 2 | 2.7 | 0 | 11.8 | 0 | 0 |
| nose | Field | upper | 1.82 | (20.6, 9.4, 18.3) | 2.1 | 2.6 | 0 | 5.3 | 0 | 0 |
| nose | Field | lower | 1.85 | (20.6, 9.4, 18.3) | 2.1 | 2.7 | 0 | 5.3 | 0 | 0 |
| scalp | Loft | upper | 2.4 | (-2.8, 1.9, -59.4) | 3.1 | 6.5 | 0 | 0 | 0 | 0 |
| scalp | Loft | lower | 2.38 | (-2.8, 1.9, -59.4) | 3.1 | 6.6 | 0 | 0 | 3.2 | 0 |
| scalp | Field | upper | 2.33 | (-2.8, 1.9, -59.4) | 3 | 6.6 | 0 | 0 | 0 | 0 |
| scalp | Field | lower | 2.32 | (-2.8, 1.9, -59.4) | 3 | 6.6 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Loft | upper | 1.63 | (-65.2, 12.6, -0.3) | 3.2 | 9.2 | 0 | 1 | 0.5 | 0 |
| test_bolus_standard | Loft | lower | 1.65 | (-65.2, 12.6, -0.3) | 3.2 | 9.1 | 0 | 1 | 0.2 | 0 |
| test_bolus_standard | Field | upper | 1.67 | (-65.2, 12.6, -0.3) | 3.2 | 9.1 | 0 | 1 | 0 | 0 |
| test_bolus_standard | Field | lower | 1.7 | (-65.2, 12.6, -0.3) | 3.2 | 9.1 | 0 | 1 | 0 | 0 |

### Thin for its size: each half's thinnest section against its own longest side

| body | sweep | half | half, mm | longest side mm | thinnest section mm | % of the longest side | at | that stretch mm² | half the wall is under mm | % of the longest side | land p10 mm | % of the longest side |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 95.4 × 37 × 76.2 | 95.4 | 0.97 | 1 | (-9.1, 16.3, 33.2) | 676 | 17.04 | 17.9 | 3.1 | 3.3 |
| chin | Loft | lower | 95.4 × 37 × 76.4 | 95.4 | 1.17 | 1.2 | (-12.9, 15.1, 28.5) | 499 | 8.42 | 8.8 | 3 | 3.1 |
| chin | Field | upper | 95.4 × 37 × 75.5 | 95.4 | 0.73 | 0.8 | (-11.5, 17.1, 32.2) | 637 | 17.15 | 18 | 3.7 | 3.9 |
| chin | Field | lower | 95.4 × 37 × 76.9 | 95.4 | 0.78 | 0.8 | (-5, -17.5, -27.8) | 515 | 8.21 | 8.6 | 3.9 | 4 |
| ear | Loft | upper | 13.4 × 77.6 × 84.1 | 84.1 | 2.4 | 2.9 | (-5.6, -36.7, 3.4) | 150 | 6.39 | 7.6 | 2.5 | 2.9 |
| ear | Loft | lower | 16.9 × 77.6 × 84.1 | 84.1 | 2.04 | 2.4 | (2.8, 33, 21.6) | 228 | 3.82 | 4.5 | 2.5 | 2.9 |
| ear | Field | upper | 13.4 × 77.6 × 84.1 | 84.1 | 2.39 | 2.8 | (-5.8, -36.5, 2.2) | 140 | 6.36 | 7.6 | 2.5 | 3 |
| ear | Field | lower | 17.1 × 77.6 × 84.1 | 84.1 | 2.03 | 2.4 | (2.7, 33.2, 20.8) | 267 | 3.82 | 4.5 | 2.5 | 3 |
| eye | Loft | upper | 50.8 × 16.7 × 63 | 63 | 2.04 | 3.2 | (-23.2, -3.7, 18.9) | 132 | 7.2 | 11.4 | 2.6 | 4.2 |
| eye | Loft | lower | 50.8 × 16.9 × 63 | 63 | 1.93 | 3.1 | (22.4, -10, 12) | 128 | 5.12 | 8.1 | 2.6 | 4.2 |
| eye | Field | upper | 50.8 × 16.6 × 63 | 63 | 1.95 | 3.1 | (-22, -2.5, 24) | 100 | 7.09 | 11.3 | 2.6 | 4.2 |
| eye | Field | lower | 50.8 × 16.7 × 63 | 63 | 1.93 | 3.1 | (23.8, -8.6, 7) | 100 | 5.27 | 8.4 | 2.7 | 4.2 |
| larynx_large | Field | upper | 232.9 × 81 × 114.4 | 232.9 | 2.22 | 1 | (-3, -28.1, -6) | 1710 | 13.21 | 5.7 | 3.1 | 1.3 |
| larynx_large | Field | lower | 232.9 × 81.4 × 114.4 | 232.9 | 2.94 | 1.3 | (-95.4, -11.5, -52.6) | 985 | 25.67 | 11 | 3.1 | 1.3 |
| larynx_small | Loft | upper | 86.7 × 59.7 × 95.6 | 95.6 | 2.71 | 2.8 | (42.1, -6.3, 15.7) | 212 | 11.99 | 12.5 | 3.4 | 3.5 |
| larynx_small | Loft | lower | 86.7 × 52.4 × 95.6 | 95.6 | 2.45 | 2.6 | (14.8, 5.3, -17.3) | 317 | 9.64 | 10.1 | 3.5 | 3.6 |
| larynx_small | Field | upper | 86.7 × 61.1 × 95.6 | 95.6 | 2.32 | 2.4 | (-34.6, -6.1, 6) | 467 | 11.61 | 12.1 | 3.2 | 3.3 |
| larynx_small | Field | lower | 86.7 × 53.6 × 95.6 | 95.6 | 2.33 | 2.4 | (33.9, -26.4, -15.7) | 475 | 10.3 | 10.8 | 3.1 | 3.3 |
| nose | Loft | upper | 45.2 × 30 × 56.4 | 56.4 | 2.05 | 3.6 | (21.2, 10.5, 21) | 72 | 7.55 | 13.4 | 2 | 3.5 |
| nose | Loft | lower | 45.2 × 33.2 × 56.4 | 56.4 | 1.92 | 3.4 | (4.4, -14.5, -0.3) | 105 | 9.13 | 16.2 | 2 | 3.5 |
| nose | Field | upper | 45.2 × 30 × 56.4 | 56.4 | 2.12 | 3.8 | (-13.7, 12.9, 25.6) | 65 | 8.38 | 14.8 | 2.1 | 3.7 |
| nose | Field | lower | 45.2 × 33.2 × 56.4 | 56.4 | 1.9 | 3.4 | (-20.2, -5.2, -0.3) | 121 | 8.79 | 15.6 | 2.1 | 3.7 |
| scalp | Loft | upper | 154.8 × 79.8 × 124.5 | 154.8 | 1.97 | 1.3 | (-4, -5.9, 59.2) | 908 | 5.63 | 3.6 | 3.1 | 2 |
| scalp | Loft | lower | 154.8 × 74.8 × 124.5 | 154.8 | 3.47 | 2.2 | (5, -8.7, 57.3) | 655 | 12.3 | 7.9 | 3.1 | 2 |
| scalp | Field | upper | 154.8 × 81.1 × 124.5 | 154.8 | 1.98 | 1.3 | (-7.2, -6, 58.8) | 1202 | 5.7 | 3.7 | 3 | 1.9 |
| scalp | Field | lower | 154.8 × 74.8 × 124.5 | 154.8 | 3.4 | 2.2 | (6, -8.7, 58.3) | 677 | 11.98 | 7.7 | 3 | 1.9 |
| test_bolus_standard | Loft | upper | 132.4 × 36.5 × 139 | 139 | 2.76 | 2 | (-58.7, 15, 5.9) | 923 | 9.5 | 6.8 | 3.2 | 2.3 |
| test_bolus_standard | Loft | lower | 132.4 × 46.6 × 139 | 139 | 2.24 | 1.6 | (-23.9, -22.4, 1.5) | 505 | 8.75 | 6.3 | 3.2 | 2.3 |
| test_bolus_standard | Field | upper | 132.4 × 36.5 × 139 | 139 | 2.74 | 2 | (-59.7, 14.9, 5.4) | 951 | 9.33 | 6.7 | 3.2 | 2.3 |
| test_bolus_standard | Field | lower | 132.4 × 46.8 × 139 | 139 | 2.24 | 1.6 | (-23.9, -22.4, 1.5) | 495 | 8.75 | 6.3 | 3.2 | 2.3 |

### Standing: each half on the mould's two flat ends

| body | sweep | half | stands better on | tips at ° | height ÷ narrowest footprint | height mm | narrowest footprint mm | base: contact mm², tips at °, slenderness | top: contact mm², tips at °, slenderness | centre of mass |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | base | 26.9 | 2.1 | 76.2 | 36.9 | 2652, 26.9, 2.1 | 0, nothing flat | (0.3, 6.3, -12.9) |
| chin | Loft | lower | top | 33.6 | 2.1 | 76.4 | 36.9 | 0, nothing flat | 2567, 33.6, 2.1 | (0.8, -2.2, 15.1) |
| chin | Field | upper | base | 26.9 | 2 | 75.5 | 36.9 | 2642, 26.9, 2 | 0, nothing flat | (0.1, 6.3, -12.9) |
| chin | Field | lower | top | 33.5 | 2.1 | 76.9 | 36.9 | 10, 0, 40.2 | 2567, 33.5, 2.1 | (1.1, -2.1, 14.9) |
| ear | Loft | upper | top | 7.6 | 6.6 | 84.1 | 12.7 | 337, 1.6, 12.2 | 581, 7.6, 6.6 | (-3.7, 3, 3.5) |
| ear | Loft | lower | base | 8.4 | 5.6 | 84.1 | 15.1 | 794, 8.4, 5.6 | 453, 5.3, 6.7 | (4.7, -3.5, -4.5) |
| ear | Field | upper | top | 7.6 | 6.8 | 84.1 | 12.4 | 327, 1.5, 12.4 | 579, 7.6, 6.8 | (-3.7, 3, 3.5) |
| ear | Field | lower | base | 8.4 | 5.5 | 84.1 | 15.3 | 805, 8.4, 5.5 | 455, 5.4, 6.7 | (4.7, -3.5, -4.6) |
| eye | Loft | upper | top | 9.8 | 4.7 | 63 | 13.3 | 238, 6.1, 6.2 | 265, 9.8, 4.7 | (3, -0.5, 2.1) |
| eye | Loft | lower | base | 9 | 3.8 | 63 | 16.4 | 576, 9, 3.8 | 495, 8.5, 4 | (-0.6, -9.4, 0.3) |
| eye | Field | upper | base | 6 | 6.3 | 63 | 9.9 | 267, 6, 6.3 | 236, 5.9, 5.9 | (3, -0.3, 1.4) |
| eye | Field | lower | base | 8.8 | 4.4 | 63 | 14.3 | 547, 8.8, 4.4 | 523, 8.7, 4.2 | (-0.5, -9.3, 1.1) |
| larynx_large | Field | upper | base | 34.9 | 1.7 | 114.4 | 68.1 | 9429, 34.9, 1.7 | 2629, 17.5, 2.1 | (1.5, 11.8, -18.1) |
| larynx_large | Field | lower | top | 32.7 | 1.5 | 114.4 | 78.3 | 1984, 0, 5.4 | 8718, 32.7, 1.5 | (0.5, -7.4, 2.9) |
| larynx_small | Loft | upper | base | 16.7 | 3.4 | 95.6 | 28.5 | 985, 16.7, 3.4 | 856, 7.1, 3.6 | (10.8, 14, -4.7) |
| larynx_small | Loft | lower | top | 22.9 | 2.2 | 95.6 | 43.3 | 1482, 21.1, 2.3 | 1529, 22.9, 2.2 | (6.9, -0.9, 2.8) |
| larynx_small | Field | upper | base | 16.6 | 3.5 | 95.6 | 27.3 | 1093, 16.6, 3.5 | 811, 5.9, 4 | (10.9, 14.1, -4.9) |
| larynx_small | Field | lower | top | 22.4 | 2.3 | 95.6 | 42.2 | 1376, 19.5, 2.4 | 1575, 22.4, 2.3 | (6.8, -1, 3) |
| nose | Loft | upper | base | 2.6 | 5.4 | 56.4 | 10.5 | 253, 2.6, 5.4 | 133, 0, 7.9 | (0.6, 8.4, -1.3) |
| nose | Loft | lower | top | 25.2 | 1.9 | 56.4 | 30.4 | 936, 24.4, 2 | 1006, 25.2, 1.9 | (-1.3, -4.5, 0.4) |
| nose | Field | upper | base | 2.3 | 5.4 | 56.4 | 10.4 | 263, 2.3, 5.4 | 143, 0, 7.4 | (0.6, 8.4, -1.3) |
| nose | Field | lower | top | 25.2 | 1.9 | 56.4 | 30.1 | 926, 24.5, 2 | 996, 25.2, 1.9 | (-1.3, -4.5, 0.4) |
| scalp | Loft | upper | top | 20 | 2.8 | 124.5 | 44.8 | 2268, 12, 3.6 | 3417, 20, 2.8 | (2.4, 5.7, 8.5) |
| scalp | Loft | lower | base | 14.6 | 2.1 | 124.5 | 59.1 | 2631, 14.6, 2.1 | 1398, 5.3, 2.5 | (1.4, -12.9, -3) |
| scalp | Field | upper | top | 20.2 | 2.7 | 124.5 | 45.8 | 2677, 16.2, 2.7 | 3504, 20.2, 2.7 | (2.5, 5.3, 7.8) |
| scalp | Field | lower | base | 14.1 | 2.1 | 124.5 | 58.6 | 2222, 14.1, 2.1 | 1311, 5.5, 2.5 | (1.3, -12.8, -2.7) |
| test_bolus_standard | Loft | upper | base | 3.9 | 7.9 | 139 | 17.6 | 1431, 3.9, 7.9 | 1166, 2.3, 8.9 | (-0.4, 5.1, -5) |
| test_bolus_standard | Loft | lower | top | 15.6 | 3.6 | 139 | 38.2 | 2543, 12.8, 3.9 | 2740, 15.6, 3.6 | (-1.9, -12.2, 1.7) |
| test_bolus_standard | Field | upper | base | 3 | 8.7 | 139 | 15.9 | 1320, 3, 8.7 | 1097, 1.9, 9.3 | (-0.2, 5.1, -4.7) |
| test_bolus_standard | Field | lower | top | 15.4 | 3.7 | 139 | 38 | 2654, 13, 3.9 | 2809, 15.4, 3.7 | (-2.2, -12.2, 1.5) |

### Holes through the mating face

| body | sweep | half | holes | rim in all mm | largest: rim mm | at | nearest to the cavity's edge mm | at | channels up through the land |
|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 0 | 0 | - | - | - | - | 0 |
| chin | Loft | lower | 0 | 0 | - | - | - | - | 0 |
| chin | Field | upper | 0 | 0 | - | - | - | - | 0 |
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
| scalp | Field | lower | 0 | 0 | - | - | - | - | 0 |
| test_bolus_standard | Loft | upper | 0 | 0 | - | - | - | - | 0 |
| test_bolus_standard | Loft | lower | 0 | 0 | - | - | - | - | 0 |
| test_bolus_standard | Field | upper | 0 | 0 | - | - | - | - | 0 |
| test_bolus_standard | Field | lower | 0 | 0 | - | - | - | - | 0 |

### Knife edges: the edge each half has where its mating face leaves the mould

| body | sweep | half | exit curve mm | sharpest ° (over 1 mm of it) | median ° | under 30°: mm (%) | under 45°: mm (%) | under 60°: mm (%) | under 45°: on the side wall / on the top or base mm | stretches under 45°: number, longest mm | at | stretches under 60°: number, longest mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 313 | 13 | 76 | 81.7 (26.1) | 113.3 (36.2) | 133.5 (42.7) | 113.3 / 0 | 3, 77.2 | (-0.8, 16.9, 37.1) | 4, **77.2** | (-0.8, 16.9, 37.1) |
| chin | Loft | lower | 312 | 31 | 98 | 0 (0) | 37.7 (12.1) | 94.2 (30.2) | 37.7 / 0 | 2, 30.9 | (-2.1, -17.5, -24.2) | 4, **52.8** | (-3.6, -17.5, -24.3) |
| chin | Field | upper | 304 | 12 | 47 | 68.8 (22.6) | 141.2 (46.4) | 178.8 (58.8) | 141.2 / 0 | 8, 46 | (16, 17.2, 32.7) | 4, **78.2** | (-0.6, 16.9, 36.7) |
| chin | Field | lower | 307 | 15 | 125 | 63 (20.6) | 68.8 (22.5) | 98.6 (32.2) | 68.8 / 0 | 2, 67.3 | (-7, -17.5, -28.2) | 2, **78.0** | (-10.8, -17.4, -29.3) |
| ear | Loft | upper | 288 | 55 | 92 | 0 (0) | 0 (0) | 2.2 (0.7) | 0 / 0 | 0, 0 | - | 1, **2.2** | (-4.8, 38.6, -25.6) |
| ear | Loft | lower | 287 | 30 | 88 | 0.7 (0.2) | 41.6 (14.5) | 46.2 (16.1) | 41.6 / 0 | 1, 41.6 | (2.7, 34.7, 20.9) | 1, **46.2** | (2.6, 35, 19) |
| ear | Field | upper | 280 | 59 | 93 | 0 (0) | 0 (0) | 1.4 (0.5) | 0 / 0 | 0, 0 | - | 1, 1.4 | (-4.4, 38.8, -27.1) |
| ear | Field | lower | 289 | 32 | 86 | 0 (0) | 37.6 (13) | 45.8 (15.9) | 37.6 / 0 | 1, 37.6 | (2.8, 34.5, 23) | 1, **45.8** | (2.5, 35, 19) |
| eye | Loft | upper | 225 | 31 | 93 | 0 (0) | 10 (4.4) | 18.3 (8.1) | 10 / 0 | 1, 10 | (-24.1, -3, 27.6) | 1, **18.1** | (-24.3, -3.2, 23.5) |
| eye | Loft | lower | 221 | 43 | 87 | 0 (0) | 8.4 (3.8) | 28.8 (13) | 8.4 / 0 | 1, 8.4 | (22.9, -10.1, 7.2) | 2, **27.0** | (22.9, -10.1, 9.5) |
| eye | Field | upper | 219 | 21 | 90 | 2.7 (1.2) | 10.1 (4.6) | 20.7 (9.4) | 10.1 / 0 | 1, 10.1 | (-23.4, -2.6, 23.7) | 1, **20.7** | (-23.6, -2.7, 22.7) |
| eye | Field | lower | 217 | 48 | 90 | 0 (0) | 0 (0) | 13.3 (6.2) | 0 / 0 | 0, 0 | - | 1, **13.3** | (24.1, -8.6, 6) |
| larynx_large | Field | upper | 707 | 18 | 86 | 29.9 (4.2) | 70.7 (10) | 118.6 (16.8) | 70.7 / 0 | 5, 53.9 | (-96.4, 35.4, 11.7) | 4, **75.1** | (-96.3, 35.4, 13.9) |
| larynx_large | Field | lower | 704 | 20 | 89 | 68.4 (9.7) | 125.7 (17.9) | 173.3 (24.6) | 81.3 / 44.4 | 4, 43.8 | (96.8, -6.7, -54.9) | 4, **45.7** | (97.3, -6.5, -54.7) |
| larynx_small | Loft | upper | 413 | 51 | 89 | 0 (0) | 0 (0) | 33.3 (8.1) | 0 / 0 | 0, 0 | - | 6, **8.9** | (-34, 6.4, -16.4) |
| larynx_small | Loft | lower | 411 | 19 | 89 | 16.5 (4) | 29.2 (7.1) | 40.9 (9.9) | 29.2 / 0 | 2, 18.6 | (14.2, 5.5, -17.6) | 2, **31.2** | (14.1, 5.6, -24.6) |
| larynx_small | Field | upper | 373 | 54 | 87 | 0 (0) | 0 (0) | 38.1 (10.2) | 0 / 0 | 0, 0 | - | 4, **17.7** | (-33.3, 7.4, -22.6) |
| larynx_small | Field | lower | 380 | 25 | 93 | 4.4 (1.2) | 20.4 (5.4) | 35.3 (9.3) | 20.4 / 0 | 2, 10.5 | (-37.8, -8.5, 3.7) | 2, **20.8** | (-39.1, -7.3, 5.8) |
| nose | Loft | upper | 201 | 47 | 87 | 0 (0) | 0 (0) | 16.5 (8.2) | 0 / 0 | 0, 0 | - | 4, **7.0** | (-21.9, 7.1, 20.4) |
| nose | Loft | lower | 191 | 77 | 92 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| nose | Field | upper | 197 | 51 | 88 | 0 (0) | 0 (0) | 14.1 (7.2) | 0 / 0 | 0, 0 | - | 2, **8.7** | (-22, 7, 23.7) |
| nose | Field | lower | 197 | 52 | 92 | 0 (0) | 0 (0) | 9.4 (4.8) | 0 / 0 | 0, 0 | - | 2, **5.4** | (-22.3, -1.9, 0.6) |
| scalp | Loft | upper | 578 | 48 | 78 | 0 (0) | 0 (0) | 124.8 (21.6) | 0 / 0 | 0, 0 | - | 4, **45.3** | (-69.6, -24.2, 41) |
| scalp | Loft | lower | 674 | 58 | 95 | 0 (0) | 0 (0) | 8.8 (1.3) | 0 / 0 | 0, 0 | - | 2, **4.7** | (62.9, -8.6, -61.8) |
| scalp | Field | upper | 581 | 45 | 82 | 0 (0) | 4.6 (0.8) | 99.4 (17.1) | 4.6 / 0 | 1, 4.6 | (-68.1, -20.5, -59.7) | 4, **27.8** | (-68.5, -21.3, 49) |
| scalp | Field | lower | 687 | 19 | 93 | 5.2 (0.8) | 13.1 (1.9) | 19.8 (2.9) | 13.1 / 0 | 2, 7.1 | (77.2, -53.8, -23.5) | 2, **10.3** | (77.2, -53.8, -23.5) |
| test_bolus_standard | Loft | upper | 511 | 49 | 90 | 0 (0) | 0 (0) | 10.3 (2) | 0 / 0 | 0, 0 | - | 1, **10.3** | (-65.7, 14.9, -15.5) |
| test_bolus_standard | Loft | lower | 520 | 47 | 90 | 0 (0) | 0 (0) | 30.9 (5.9) | 0 / 0 | 0, 0 | - | 2, **24.6** | (64.3, 4.5, -58.1) |
| test_bolus_standard | Field | upper | 507 | 50 | 91 | 0 (0) | 0 (0) | 6.5 (1.3) | 0 / 0 | 0, 0 | - | 1, **6.5** | (-66.5, 13.9, -14.9) |
| test_bolus_standard | Field | lower | 512 | 45 | 88 | 0 (0) | 10.4 (2) | 33 (6.5) | 10.4 / 0 | 1, 10.4 | (63.4, 3.4, -65.3) | 1, **33.0** | (64, 4.1, -54.1) |

### Thin end: how thick each half is along the pull where it is thinnest

| body | sweep | half | pull off square ° | a face square to the pull would leave, of the wall | wall mm | thin end: of the wall (mm) | where | mating face's lean there ° | at the top: of the wall (mm; median across the width mm) | at the base: of the wall (mm; median mm) | between the ends: of the wall (mm) | at | the mould's own wall behind the cavity, along the pull: of the wall (mm) | by area: thin end mm² ÷ thick end mm² |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 31.2 | 0.39 | 2 | **0.00** (0) | at the top | 12 | 0 (0; 0) | 2.53 (5.1; 34.6) | 0 (0) | (44.8, -2.2, 38) | 0.7 (1.4) | top 0 ÷ 2652 = 0.00 |
| chin | Loft | lower | 31.2 | 0.39 | 2 | **0.00** (0) | at the base | 50 | 2.53 (5.1; 33) | 0 (0; 0) | 0 (0) | (44.7, -2.2, -38.4) | 0.68 (1.4) | base 0 ÷ 2567 = 0.00 |
| chin | Field | upper | 26.1 | 0.51 | 2 | **0.00** (0) | at the top | 14 | 0 (0; 0) | 4.69 (9.4; 34.4) | 0 (0) | (44.8, 2.3, 38) | 0.9 (1.8) | top 0 ÷ 2642 = 0.00 |
| chin | Field | lower | 26.1 | 0.51 | 2 | **0.00** (0) | at the base | 51 | 2.52 (5; 32.8) | 0 (0; 0) | 0 (0) | (47.1, 2.4, -38.4) | 0.85 (1.7) | base 10 ÷ 2567 = 0.00 |
| ear | Loft | upper | 2.7 | 0.95 | 2 | **0.73** (1.5) | between the ends | -6 | 2.3 (4.6; 10.4) | 1.1 (2.2; 4.3) | 0.73 (1.5) | (-0.7, 37.1, -27.4) | 0.86 (1.7) | base 337 ÷ 581 = 0.58 |
| ear | Loft | lower | 2.7 | 0.95 | 2 | **0.00** (0) | at the top | 2 | 0 (0; 4.3) | 1.45 (2.9; 10.8) | 0 (0) | (4.5, 36.9, 41.6) | 0.93 (1.9) | top 453 ÷ 794 = 0.57 |
| ear | Field | upper | 2.7 | 0.95 | 2 | 1.00 (2) | between the ends | 0 | 2.46 (4.9; 10.1) | 1.16 (2.3; 4.1) | 1 (2) | (-0.7, 37.1, -26.4) | 0.86 (1.7) | base 327 ÷ 579 = 0.56 |
| ear | Field | lower | 2.7 | 0.95 | 2 | **0.00** (0) | at the top | 2 | 0 (0; 4.5) | 1.57 (3.1; 11) | 0 (0) | (4.4, 36.8, 41.6) | 0.93 (1.9) | top 455 ÷ 805 = 0.56 |
| eye | Loft | upper | 0.4 | 0.99 | 2 | **0.00** (0) | at the top | -3 | 0 (0; 4.3) | 1.01 (2; 4.9) | 0 (0) | (-23.7, -0.8, 32.5) | 0.75 (1.5) | base 238 ÷ 265 = 0.90 |
| eye | Loft | lower | 0.4 | 0.99 | 2 | **0.00** (0) | between the ends | 7 | 0.84 (1.7; 11.9) | 2.39 (4.8; 11.1) | 0 (0) | (23.2, -6.3, 4.8) | 0.88 (1.8) | top 495 ÷ 576 = 0.86 |
| eye | Field | upper | 0.4 | 0.99 | 2 | **0.00** (0) | at the top | -4 | 0 (0; 4.8) | 1.05 (2.1; 5.8) | 0 (0) | (-22.8, -0.8, 32.5) | 0.7 (1.4) | top 236 ÷ 267 = 0.88 |
| eye | Field | lower | 0.4 | 0.99 | 2 | **0.59** (1.2) | between the ends | -1 | 2.37 (4.7; 11.6) | 3.02 (6; 11) | 0.59 (1.2) | (23.2, -6.4, 5.8) | 0.88 (1.8) | top 523 ÷ 547 = 0.96 |
| larynx_large | Field | upper | 21.9 | 0.60 | 2 | **0.00** (0) | at the top | 11 | 0 (0; 9.2) | 8.94 (17.9; 43.8) | 0 (0) | (114.6, 6.6, 49.9) | 0.94 (1.9) | top 2629 ÷ 9429 = 0.28 |
| larynx_large | Field | lower | 21.9 | 0.60 | 2 | **0.00** (0) | at the base | 34 | 9.09 (18.2; 38.9) | 0 (0; 13.3) | 0 (0) | (114.6, 4.6, -64.1) | 0.96 (1.9) | base 1984 ÷ 8718 = 0.23 |
| larynx_small | Loft | upper | 1.6 | 0.97 | 2 | **0.00** (0) | at the top | 4 | 0 (0; 8.8) | 0 (0; 11.2) | 0 (0) | (43.7, -4.1, 47.1) | 0.91 (1.8) | top 856 ÷ 985 = 0.87 |
| larynx_small | Loft | lower | 1.6 | 0.97 | 2 | **0.00** (0) | between the ends | 34 | 4.38 (8.8; 15.6) | 5.06 (10.1; 17.9) | 0 (0) | (15.6, -3, -24.3) | 0.7 (1.4) | base 1482 ÷ 1529 = 0.97 |
| larynx_small | Field | upper | 3.9 | 0.93 | 2 | **0.00** (0) | at the top | 5 | 0 (0; 8.7) | 0 (0; 12.8) | 0 (0) | (43.6, -5.3, 47.1) | 0.84 (1.7) | top 811 ÷ 1093 = 0.74 |
| larynx_small | Field | lower | 3.9 | 0.93 | 2 | **0.08** (0.2) | between the ends | 4 | 5.35 (10.7; 16.1) | 5.16 (10.3; 15.8) | 0.08 (0.2) | (42.9, -8.7, -10.4) | 0.65 (1.3) | base 1376 ÷ 1575 = 0.87 |
| nose | Loft | upper | 2.6 | 0.95 | 2 | **0.28** (0.6) | at the top | 4 | 0.28 (0.6; 3.7) | 1.53 (3.1; 5.9) | 0.31 (0.6) | (-20.7, 1.9, 27.9) | 0.92 (1.8) | top 133 ÷ 253 = 0.53 |
| nose | Loft | lower | 2.6 | 0.95 | 2 | 1.42 (2.8) | between the ends | -4 | 6.92 (13.8; 22) | 5.16 (10.3; 22.6) | 1.42 (2.8) | (21.4, -1.2, -0.6) | 0.87 (1.7) | base 936 ÷ 1006 = 0.93 |
| nose | Field | upper | 2.6 | 0.95 | 2 | **0.40** (0.8) | at the top | 6 | 0.4 (0.8; 3.7) | 1.4 (2.8; 6) | 0.44 (0.9) | (-20.7, 1.9, 27.9) | 0.92 (1.8) | top 143 ÷ 263 = 0.55 |
| nose | Field | lower | 2.6 | 0.95 | 2 | 1.43 (2.9) | between the ends | -1 | 6.64 (13.3; 21.9) | 5.1 (10.2; 22.2) | 1.43 (2.9) | (21.4, -1.2, 0.4) | 0.87 (1.7) | base 926 ÷ 996 = 0.93 |
| scalp | Loft | upper | 13.5 | 0.76 | 2 | **0.00** (0) | at the top | -4 | 0 (0; 26.9) | 0 (0; 19.2) | 0 (0) | (74.9, -13.4, 62.5) | 0.98 (2) | base 2268 ÷ 3417 = 0.66 |
| scalp | Loft | lower | 13.5 | 0.76 | 2 | 0.84 (1.7) | at the top | 13 | 0.84 (1.7; 4.4) | 5.42 (10.8; 13.6) | 0.88 (1.8) | (-18.1, -20.5, 62.5) | 0.82 (1.6) | top 1398 ÷ 2631 = 0.53 |
| scalp | Field | upper | 4 | 0.93 | 2 | **0.00** (0) | at the top | -1 | 0 (0; 28.2) | 0 (0; 21.6) | 0 (0) | (75.8, -15, 62.5) | 0.98 (2) | base 2677 ÷ 3504 = 0.76 |
| scalp | Field | lower | 4 | 0.93 | 2 | **0.65** (1.3) | between the ends | 11 | 0.79 (1.6; 3.4) | 4.91 (9.8; 11.2) | 0.65 (1.3) | (-73.9, -19.3, -25.9) | 0.8 (1.6) | top 1311 ÷ 2222 = 0.59 |
| test_bolus_standard | Loft | upper | 0.6 | 0.99 | 2 | **0.27** (0.5) | between the ends | 2 | 3.41 (6.8; 8.7) | 3.9 (7.8; 10.8) | 0.27 (0.5) | (-65.5, 0.8, -15.3) | 0.93 (1.9) | top 1166 ÷ 1431 = 0.81 |
| test_bolus_standard | Loft | lower | 0.6 | 0.99 | 2 | **0.00** (0) | at the base | - | 0.76 (1.5; 21.3) | 0 (0; 20.3) | 0 (0) | (63.6, -9.8, -70.1) | 0.91 (1.8) | base 2543 ÷ 2740 = 0.93 |
| test_bolus_standard | Field | upper | 0.6 | 0.99 | 2 | **0.63** (1.3) | between the ends | 0 | 3.41 (6.8; 7.7) | 3.96 (7.9; 9.2) | 0.63 (1.3) | (-65.5, 0.8, -14.3) | 0.93 (1.9) | top 1097 ÷ 1320 = 0.83 |
| test_bolus_standard | Field | lower | 0.6 | 0.99 | 2 | **0.00** (0) | at the base | - | 0.8 (1.6; 23.1) | 0 (0; 22) | 0 (0) | (63.6, -9.7, -70.1) | 0.91 (1.8) | base 2654 ÷ 2809 = 0.95 |

### Curving: the mating face against its line

| body | sweep | height range along the axis: face mm (line mm) | overshoot mm | off flat RMS / max: face mm | line mm | face − line RMS mm | bend ° over 10 mm: face mean / p90 (line's climb) |
|---|---|---|---|---|---|---|---|
| chin | Loft | 33.9 (33.8) | 0.1 | 7.2 / 15.5 | 8.7 / 15.8 | -1.5 | 11.1 / 27.4 (15.5) |
| chin | Field | 31.1 (29.4) | 1.6 | 8.1 / 17 | 8.7 / 15.8 | -0.6 | 14.8 / 40.1 (14.7) |
| ear | Loft | 6.8 (6.7) | 0.1 | 2 / 4 | 1.8 / 4 | 0.2 | 3 / 6.4 (4.3) |
| ear | Field | 7 (6.7) | 0.3 | 1.9 / 4 | 1.8 / 4 | 0.1 | 3.7 / 7.5 (4.3) |
| eye | Loft | 12.4 (12.4) | 0.1 | 3.5 / 7.2 | 3.6 / 7 | -0.1 | 13.4 / 25.9 (17) |
| eye | Field | 12.2 (12.4) | 0 | 3 / 7.2 | 3.6 / 7 | -0.6 | 14.1 / 30.3 (17) |
| larynx_large | Field | 85.5 (84.9) | 0.6 | 23 / 45.8 | 21.4 / 42.7 | 1.6 | 17 / 29.6 (19.4) |
| larynx_small | Loft | 42.7 (43.3) | 0 | 10.3 / 28.8 | 12.2 / 26.4 | -1.8 | 11.9 / 29.2 (21.6) |
| larynx_small | Field | 44.6 (43.1) | 1.7 | 10.5 / 30.6 | 12.2 / 26.4 | -1.7 | 13.7 / 26.9 (21.6) |
| nose | Loft | 14.6 (14.5) | 0.1 | 3.2 / 9.3 | 4.1 / 7.8 | -1 | 12.5 / 24.6 (19.4) |
| nose | Field | 14.5 (14.5) | 0 | 3 / 9.2 | 4.1 / 7.8 | -1.1 | 13.8 / 26.4 (19.4) |
| scalp | Loft | 68 (67.9) | 0.1 | 12.8 / 34.2 | 17.1 / 33.2 | -4.3 | 5.2 / 7.3 (7.5) |
| scalp | Field | 55.6 (54.3) | 1.3 | 12.8 / 33.1 | 17.1 / 33.2 | -4.3 | 8.5 / 11.5 (7.5) |
| test_bolus_standard | Loft | 13.2 (13.2) | 0.1 | 3 / 9.2 | 3.8 / 8 | -0.8 | 5.4 / 13 (10.1) |
| test_bolus_standard | Field | 13.4 (13.2) | 0.3 | 2.6 / 9 | 3.8 / 8 | -1.2 | 4.2 / 8.2 (10.1) |

### What the quality measures cost, ms

| body | line and uncut mould | Loft halves | Field halves |
|---|---|---|---|
| chin | 37 | 685 | 773 |
| ear | 31 | 441 | 516 |
| eye | 14 | 417 | 438 |
| larynx_large | 138 | - | 5011 |
| larynx_small | 38 | 827 | 1208 |
| nose | 19 | 400 | 411 |
| scalp | 337 | 2477 | 1744 |
| test_bolus_standard | 68 | 861 | 1352 |

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Bisector, solid surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|---|
| chin | 281 | 3 / 183 | 1 / 60 | 878 / 466 | 848 / 1149 | 163 / 181 |
| ear | 244 | 2 / 76 | 1 / 50 | 379 / 337 | 363 / 615 | 96 / 159 |
| eye | 114 | 1 / 57 | 0 / 37 | 196 / 226 | 193 / 428 | 32 / 99 |
| larynx_large | 4047 | 33 / 548 | 23 / 273 | 6917 / 5576 | 2353 / 3188 | 651 / 677 |
| larynx_small | 849 | 40 / 413 | 5 / 485 | 1167 / 4660 | 1100 / 1606 | 143 / 188 |
| nose | 107 | 1 / 60 | 0 / 36 | 241 / 159 | 236 / 349 | 54 / 95 |
| scalp | 1031 | 35 / 325 | 13 / 119 | 3885 / 1219 | 3859 / 4534 | 617 / 436 |
| test_bolus_standard | 1261 | 6 / 119 | 4 / 268 | 1243 / 2462 | 1240 / 1619 | 278 / 341 |
