# Parting split scorecard

Every body in tests/files/3mf against each sweep the view offers, under the view's own recipe.
Slopes and dihedrals are over the mating face: the flange outside the body and inside the mould.

## Parting line

| body | loops / wall rims | points | turn max / RMS ° | steer max / RMS ° | height range mm | steepest climb ° | off-centre median / max | % past 0.25 | crease-to-line ÷ wall | back-steps | footprint crossings |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | 1 / 1 | 151 | 77.1 / 16.3 | 42 / 8.5 | 29.4 | 80 | 0.01 / 0.32 | 0.7 | 0.54 | 1 | 1 |
| ear | 1 / 1 | 137 | 71.5 / 18.2 | 41.7 / 6 | 6.7 | 25 | 0 / 0.08 | 0 | 0.55 | 0 | 0 |
| eye | 1 / 1 | 89 | 69.6 / 18.5 | 67.7 / 10.1 | 12.4 | 64 | 0.01 / 0.23 | 0 | 0.52 | 0 | 0 |
| larynx_large | 2 / 2 | 473 | 84.7 / 17.2 | 84.7 / 8.3 | 84.9 | 85 | 0.01 / 0.32 | 0.6 | 0.34 | 322 | 8 |
| ↳ loop 1 | 2 / 2 | 92 | 98.3 / 19.2 | 98 / 15.7 | 18.9 | 86 | 0.01 / 0.36 | 2.2 | 0.31 | 2 | 1 |
| larynx_small | 2 / 2 | 222 | 75.1 / 16.3 | 65.3 / 9.6 | 43.1 | 88 | 0.01 / 0.33 | 1.8 | 0.54 | 2 | 0 |
| ↳ loop 1 | 2 / 2 | 148 | 50.2 / 15.1 | 35.6 / 9.2 | 19.9 | 78 | 0 / 0.07 | 0 | 0.73 | 0 | 0 |
| nose | 1 / 1 | 80 | 36.6 / 15.1 | 20.2 / 6.8 | 14.5 | 44 | 0.01 / 0.07 | 0 | 0.52 | 0 | 0 |
| scalp | 1 / 1 | 223 | 47.3 / 6.8 | 14.9 / 2.6 | 54.3 | 59 | 0 / 0.04 | 0 | 0.58 | 0 | 0 |
| test_bolus_standard | 1 / 1 | 251 | 36.6 / 10.2 | 20.6 / 4.4 | 13.2 | 35 | 0 / 0.05 | 0 | 0.61 | 0 | 0 |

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
| chin | Loft | 21 (17.8) | 38.1 (48.4) | 82.9 (90) | 6.9 (12) | line climb 86.7, neither 42.1, seal 1.9 |
| chin | Sweep | 57.3 (58) | 78.8 (73.6) | 88.6 (90) | 92.2 (91) | neither 1041.1, line climb 117.9 |
| chin | Bisector | 70.5 (66.8) | 87.7 (85.7) | 90 (90) | 97.4 (92.9) | neither 1318.5, line climb 111.7, seal 18 |
| chin | Bisector, solid | 70.5 (66.8) | 87.7 (85.7) | 90 (90) | 97.4 (92.9) | neither 1318.5, line climb 111.7, seal 18 |
| chin | Membrane | 21 (26.7) | 39.8 (52) | 77.8 (79.5) | 6.5 (21.6) | line climb 62.2, neither 65.7, seal 4.5 |
| ear | Loft | 5.2 (4.9) | 9.8 (10.6) | 49.6 (49.6) | 0.2 (0) | neither 2.3 |
| ear | Sweep | 11.7 (11.2) | 18.8 (18.2) | 41.8 (68.1) | 0 (0.3) |  |
| ear | Bisector | 16.9 (16.1) | 30 (32.4) | 81.9 (89.8) | 2.2 (3.6) | neither 31.4 |
| ear | Bisector, solid | 16.9 (16.1) | 30 (32.4) | 81.9 (89.8) | 2.2 (3.6) | neither 31.4 |
| ear | Membrane | 4.3 (7) | 8.5 (20.4) | 24.9 (35.5) | 0 (0) |  |
| eye | Loft | 13.2 (11.5) | 29.8 (27.9) | 72.8 (76.5) | 3.2 (2.7) | line climb 33.8, neither 3.8, seal 2.5 |
| eye | Sweep | 23.5 (27.2) | 71.6 (54.1) | 86.2 (90) | 22.1 (17.4) | line climb 130.9, neither 124.3 |
| eye | Bisector | 27.6 (29.4) | 81.9 (76) | 90 (90) | 31 (32.8) | neither 255.9, line climb 114.9, seal 1.3 |
| eye | Bisector, solid | 27.6 (29.4) | 81.9 (76) | 90 (90) | 31 (32.8) | neither 255.9, line climb 114.9, seal 1.3 |
| eye | Membrane | 13.1 (12.9) | 24.4 (24.5) | 77.7 (77.7) | 1.6 (1) | line climb 17.6, neither 2.2 |
| larynx_large | Loft | 31.8 (26.3) | 80.5 (81.9) | 90 (90) | 37.9 (36.2) | line climb 5947.7, neither 5307.2, seal 6.7 |
| larynx_large | Sweep | 63.7 (55.7) | 82.9 (80.2) | 89.9 (90) | 75.1 (58.9) | neither 3415, line climb 3699 |
| larynx_large | Bisector | 55.4 (49.7) | 87.1 (86.2) | 90 (90) | 68.6 (59.6) | neither 3466.4, line climb 2510.9, seal 9.2 |
| larynx_large | Bisector, solid | 55.4 (49.7) | 87.1 (86.2) | 90 (90) | 68.6 (59.6) | neither 3466.4, line climb 2510.9, seal 9.2 |
| larynx_large | Membrane | 34.3 (27.1) | 83.7 (80.9) | 89.2 (89.2) | 36.5 (30.8) | line climb 3036.7, neither 2630.9, seal 4.4 |
| larynx_small | Loft | 26.2 (26.2) | 51 (53.5) | 89.9 (90) | 15.7 (17.4) | neither 272.4, line climb 441.6, seal 7.4 |
| larynx_small | Sweep | 41.5 (60.1) | 77.6 (82.8) | 89.9 (90) | 47.5 (65.9) | line climb 1073.2, neither 1417.3, seal 15.5 |
| larynx_small | Bisector | 49.4 (59.1) | 82.8 (83.3) | 90 (90) | 54 (63.4) | neither 1963.5, line climb 1319.5, seal 10.5 |
| larynx_small | Bisector, solid | 49.4 (59.1) | 82.8 (83.3) | 90 (90) | 54 (63.4) | neither 1963.5, line climb 1319.5, seal 10.5 |
| larynx_small | Membrane | 28.4 (28.1) | 45.9 (59.4) | 82.4 (82.9) | 11.1 (20.4) | line climb 280.8, neither 228.5, seal 18.2 |
| nose | Loft | 16.5 (13.9) | 30.6 (30.9) | 44.2 (50.5) | 0 (0.3) |  |
| nose | Sweep | 23.4 (23.1) | 32.1 (33.9) | 37 (50.5) | 0 (0.4) |  |
| nose | Bisector | 20.3 (23.4) | 39.5 (46.2) | 73.6 (74.2) | 5.8 (11.2) | neither 40.6 |
| nose | Bisector, solid | 20.3 (23.4) | 39.5 (46.2) | 73.6 (74.2) | 5.8 (11.2) | neither 40.6 |
| nose | Membrane | 13.6 (28.5) | 29.3 (51.1) | 51.6 (61.3) | 0.4 (24.4) | neither 3 |
| scalp | Loft | 28.3 (26.7) | 44.2 (48.2) | 59.4 (87.9) | 9.5 (13.3) | line climb 409.3, neither 9.8 |
| scalp | Sweep | 68.4 (65.1) | 76.8 (77.9) | 83.4 (88.9) | 85.9 (73.3) | neither 3664.5, line climb 1703 |
| scalp | Bisector | 71.6 (68) | 85.9 (84.2) | 90 (90) | 92.8 (84.1) | neither 2907.9, line climb 1674.9, seal 13.7 |
| scalp | Bisector, solid | 71.6 (68) | 85.9 (84.2) | 90 (90) | 92.8 (84.1) | neither 2907.9, line climb 1674.9, seal 13.7 |
| scalp | Membrane | 27.2 (30.7) | 41.5 (65.6) | 65.5 (78.1) | 7.5 (28.5) | line climb 301.6, neither 33.5, seal 11.3 |
| test_bolus_standard | Loft | 7.5 (7.1) | 15.3 (16.2) | 36.1 (55.4) | 0 (0.1) |  |
| test_bolus_standard | Sweep | 18.2 (19) | 29.2 (36.6) | 70.1 (79.7) | 0.7 (2.3) | neither 41.3 |
| test_bolus_standard | Bisector | 14.9 (15.1) | 28.5 (30.7) | 75 (87.8) | 4.1 (5.5) | neither 236.3, seal 0.7 |
| test_bolus_standard | Bisector, solid | 14.9 (15.1) | 28.5 (30.7) | 75 (87.8) | 4.1 (5.5) | neither 236.3, seal 0.7 |
| test_bolus_standard | Membrane | 6.3 (17.4) | 12.5 (31) | 36.9 (51.5) | 0 (0) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Loft | 1.4 / 23.5 / 78.4 | 1 / 14.2 / 29.3 |
| chin | Sweep | 5.2 / 50.1 / 50.1 | 3.8 / 19.3 / 30.9 |
| chin | Bisector | 2.3 / 35.8 / 72.8 | 2.7 / 37.8 / 105.2 |
| chin | Bisector, solid | 2.3 / 35.8 / 72.8 | 2.7 / 37.8 / 105.2 |
| chin | Membrane | 0.8 / 21.5 / 55.4 | 1.1 / 33.7 / 62.8 |
| ear | Loft | 1.4 / 21.5 / 47.7 | 0.3 / 3.1 / 45.4 |
| ear | Sweep | 2.6 / 43.7 / 47.2 | 0.8 / 40.5 / 40.5 |
| ear | Bisector | 3.1 / 39 / 72.2 | 3.2 / 16.3 / 51.8 |
| ear | Bisector, solid | 3.1 / 39 / 72.2 | 3.2 / 16.3 / 51.8 |
| ear | Membrane | 0.3 / 8.3 / 22.3 | 0.4 / 8.5 / 19.5 |
| eye | Loft | 2.6 / 50.3 / 61.8 | 1 / 6 / 43.4 |
| eye | Sweep | 3.9 / 65.6 / 65.6 | 5.5 / 60.8 / 60.8 |
| eye | Bisector | 2.9 / 23.5 / 87.5 | 2.8 / 15.9 / 36.9 |
| eye | Bisector, solid | 2.9 / 23.5 / 87.5 | 2.8 / 15.9 / 36.9 |
| eye | Membrane | 1.4 / 22.4 / 44.2 | 1.2 / 23.4 / 59.3 |
| larynx_large | Loft | 4 / 55.4 / 151.2 | 5.3 / 63.9 / 162 |
| larynx_large | Sweep | 3.6 / 79.2 / 128.5 | 7.2 / 94.5 / 153.1 |
| larynx_large | Bisector | 3.3 / 40.4 / 115.2 | 2.9 / 41.9 / 109.8 |
| larynx_large | Bisector, solid | 3.3 / 40.4 / 115.2 | 2.9 / 41.9 / 109.8 |
| larynx_large | Membrane | 1 / 46.5 / 158.7 | 1.3 / 56.5 / 164 |
| larynx_small | Loft | 1.5 / 25.8 / 38.7 | 1 / 49.2 / 56 |
| larynx_small | Sweep | 7.6 / 49.9 / 70.6 | 10.3 / 65.4 / 71.8 |
| larynx_small | Bisector | 2.6 / 49.6 / 139.3 | 2.4 / 44 / 141.5 |
| larynx_small | Bisector, solid | 2.6 / 49.6 / 139.3 | 2.4 / 44 / 141.5 |
| larynx_small | Membrane | 1.3 / 28.9 / 71.2 | 1.4 / 39.6 / 97.5 |
| nose | Loft | 4.4 / 20.4 / 24.8 | 1.5 / 3.5 / 3.6 |
| nose | Sweep | 4.4 / 13.4 / 13.4 | 1.3 / 1.6 / 1.6 |
| nose | Bisector | 2.7 / 30.6 / 48.4 | 2.7 / 17.4 / 30.1 |
| nose | Bisector, solid | 2.7 / 30.6 / 48.4 | 2.7 / 17.4 / 30.1 |
| nose | Membrane | 1.4 / 13.6 / 21.6 | 1.7 / 25.2 / 36 |
| scalp | Loft | 1.1 / 8.4 / 42.6 | 0.8 / 2.8 / 4.1 |
| scalp | Sweep | 1.7 / 6.8 / 8.4 | 1.4 / 5.5 / 7.4 |
| scalp | Bisector | 2.6 / 20.9 / 71.9 | 2.4 / 22.1 / 57 |
| scalp | Bisector, solid | 2.6 / 20.9 / 71.9 | 2.4 / 22.1 / 57 |
| scalp | Membrane | 0.7 / 15.5 / 31.5 | 0.7 / 25.1 / 45.1 |
| test_bolus_standard | Loft | 1 / 11.5 / 15.5 | 0.3 / 1.3 / 1.6 |
| test_bolus_standard | Sweep | 2 / 21.2 / 89.1 | 0.4 / 7.6 / 10.4 |
| test_bolus_standard | Bisector | 1.8 / 32.3 / 103 | 1.2 / 12.2 / 64 |
| test_bolus_standard | Bisector, solid | 1.8 / 32.3 / 103 | 1.2 / 12.2 / 64 |
| test_bolus_standard | Membrane | 0.3 / 7.3 / 23.8 | 0.3 / 10 / 33.5 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | 2 (55.5 / 44.3) | 2 → 0 | yes | 0 | 0 | yes | 0 | yes | 7.3 | 1 | 0.4 | WARN | split 55.5 / 44.3, 1 warning(s) |
| chin | Sweep | 2 (52.3 / 47.6) | 0 → 0 | yes | 0 | 6 | yes | 0 | yes | 44.9 | 5.3 | 4 | REFUSE | refused: Split.CutterCrossesItself |
| chin | Bisector | 2 (51.7 / 48.3) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 309.6 | 45.3 | 72 | REFUSE | refused: Split.CutterNotSolid |
| chin | Bisector, solid | 2 (51.7 / 48.3) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 309.6 | 45.3 | 87.1 | WARN | split 51.7 / 48.3, 2 warning(s) |
| chin | Membrane | 2 (55.4 / 44.5) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.4 / 44.5 |
| ear | Loft | 2 (56.1 / 43.7) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.7 |
| ear | Sweep | 2 (54.8 / 45) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 54.8 / 45 |
| ear | Bisector | 2 (55.4 / 44.3) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterNotSolid |
| ear | Bisector, solid | 2 (55.6 / 44.4) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.6 / 44.4 |
| ear | Membrane | 2 (56.1 / 43.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.7 |
| eye | Loft | 2 (53.3 / 46.4) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.3 / 46.4 |
| eye | Sweep | 2 (53.4 / 46.3) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.4 / 46.3 |
| eye | Bisector | 2 (54.4 / 45.3) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 108.2 | 14.5 | 55.1 | REFUSE | refused: Split.CutterNotSolid |
| eye | Bisector, solid | 2 (54.6 / 45.4) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 108.2 | 14.5 | 65 | WARN | split 54.6 / 45.4, 2 warning(s) |
| eye | Membrane | 2 (51.9 / 47.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51.9 / 47.8 |
| larynx_large | Loft | 2 (99.6 / 0.1) | 28 → 2 | yes | 0 | 4066 | yes | -0.58 | yes | 6868.5 | 5559.3 | 881.6 | REFUSE | refused: Split.CutterCrossesItself |
| larynx_large | Sweep | 1 (99.9) | 1 → 1 | yes | 30 | 1329 | yes | -0.01 | yes | 1948.6 | 436.3 | fewer than two pieces | REFUSE | refused: Split.SealBreached |
| larynx_large | Bisector | 2 (57.5 / 42.5) | 0 → 0 | yes | n/a | 41 | yes | 0 | yes | 2189.5 | 303.3 | 2172.9 | REFUSE | refused: Split.CutterCrossesItself |
| larynx_large | Bisector, solid | 2 (57.5 / 42.5) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 2189.5 | 303.3 | 2340.4 | WARN | split 57.5 / 42.5, 2 warning(s) |
| larynx_large | Membrane | 2 (59.7 / 40.2) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 59.7 / 40.2 |
| larynx_small | Loft | 2 (52.9 / 46.9) | 2 → 0 | yes | 2 | 75 | yes | 0 | yes | 7.9 | 0.5 | 0 | REFUSE | refused: Split.SealBreached |
| larynx_small | Sweep | 2 (57.6 / 42.2) | 0 → 0 | yes | 18 | 48 | yes | 0 | yes | 288.1 | 25.5 | 229.6 | REFUSE | refused: Split.SealBreached |
| larynx_small | Bisector | 2 (56.3 / 43.4) | 0 → 0 | yes | n/a | 260 | NO | 0 | yes | 1122.3 | 260.8 | 1000.5 | REFUSE | refused: Split.CutterNotSolid |
| larynx_small | Bisector, solid | 2 (56.5 / 43.5) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 1122.3 | 260.8 | 1071.6 | WARN | split 56.5 / 43.5, 2 warning(s) |
| larynx_small | Membrane | 2 (52.4 / 47.4) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.4 / 47.4 |
| nose | Loft | 2 (56.7 / 43.2) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.7 / 43.2 |
| nose | Sweep | 2 (58.1 / 41.7) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 58.1 / 41.7 |
| nose | Bisector | 2 (57.4 / 42.5) | 0 → 0 | yes | n/a | 11 | NO | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterNotSolid |
| nose | Bisector, solid | 2 (57.5 / 42.5) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 57.5 / 42.5 |
| nose | Membrane | 2 (56.7 / 43.1) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.7 / 43.1 |
| scalp | Loft | 2 (62.6 / 37.4) | 4 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 62.6 / 37.4 |
| scalp | Sweep | 2 (50.5 / 49.4) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.5 / 49.4 |
| scalp | Bisector | 2 (50.6 / 49.3) | 0 → 0 | yes | n/a | 19 | NO | 0 | yes | 313.7 | 39.8 | 27.2 | REFUSE | refused: Split.CutterNotSolid |
| scalp | Bisector, solid | 2 (50.7 / 49.3) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 313.7 | 39.8 | 46 | WARN | split 50.7 / 49.3, 2 warning(s) |
| scalp | Membrane | 2 (61.9 / 38) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 61.9 / 38 |
| test_bolus_standard | Loft | 2 (52.7 / 47.1) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.7 / 47.1 |
| test_bolus_standard | Sweep | 2 (56.5 / 43.3) | 0 → 0 | yes | 0 | 88 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterCrossesItself |
| test_bolus_standard | Bisector | 2 (52.9 / 47) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.9 / 47 |
| test_bolus_standard | Bisector, solid | 2 (53 / 47) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53 / 47 |
| test_bolus_standard | Membrane | 2 (53.1 / 46.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.1 / 46.8 |

## Skin membrane: what a height field over the axis could not follow

| body | cell mm | columns undercut along the axis (footprint mm², worst mm) | line strands over one column, mm apart | line off the sheet by more than 0.5 mm (mm of line / of its length, worst mm) | skin on the wrong side of the sheet (mm² / of the skins, deepest mm) | points moved past slivers after the first cut (furthest mm) |
|---|---|---|---|---|---|---|
| chin | 1 | 0 (0, 0) | 7 | 10.2 / 292, 2.8 | 0 / 12112, 1 | 12 (0.8) |
| ear | 1 | 0 (0, 0) | 0.7 | 0 / 260, 0.1 | 0 / 9947, 0 | 0 (0) |
| eye | 1 | 0 (0, 0) | 2.9 | 0 / 175, 0.5 | 0 / 3987, 0 | 0 (0) |
| larynx_large | 1 | 63 (63, 51.3) | 58.6 | 147.6 / 972, 31.9 | 602 / 40230, 48.7 | 161 (16.6) |
| larynx_small | 1 | 11 (11, 4.5) | 5.8 | 5 / 499, 1.2 | 5 / 11454, 2.3 | 149 (3.4) |
| nose | 1 | 0 (0, 0) | 1.7 | 0 / 169, 0.1 | 0 / 5257, 0 | 0 (0) |
| scalp | 1 | 0 (0, 0) | 3.1 | 0 / 500, 0.3 | 0 / 39936, 0 | 0 (0) |
| test_bolus_standard | 1 | 0 (0, 0) | 1.4 | 0 / 415, 0.1 | 0 / 31058, 0 | 0 (0) |

## Where the verdict and what Apply returns disagree, and why each fails

- **chin / Loft** - WARN: flange doubles back. Apply: split 55.5 / 44.3, 1 warning(s). Best other direction leaves 0 mm² facing away, 7.4° off the axis.
- **chin / Sweep** - REFUSE: cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 0 mm² facing away, 30.2° off the axis.
- **chin / Bisector** - REFUSE: cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 255.7 mm² facing away, 10.1° off the axis.
- **chin / Bisector, solid** - WARN: flange doubles back; halves foul when pulled. Apply: split 51.7 / 48.3, 2 warning(s). Best other direction leaves 255.7 mm² facing away, 10.1° off the axis.
- **ear / Bisector** - REFUSE: cutter not a clean solid. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **eye / Bisector** - REFUSE: cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 19.6° off the axis.
- **eye / Bisector, solid** - WARN: flange doubles back; halves foul when pulled. Apply: split 54.6 / 45.4, 2 warning(s). Best other direction leaves 0 mm² facing away, 19.6° off the axis.
- **larynx_large / Loft** - REFUSE: a half is 0.1% of the mould; specks; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 5325.5 mm² facing away, 56° off the axis.
- **larynx_large / Sweep** - REFUSE: 1 piece(s); specks; seal breached; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.SealBreached. Best other direction leaves 1099.2 mm² facing away, 48.8° off the axis.
- **larynx_large / Bisector** - REFUSE: cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 1161 mm² facing away, 46° off the axis.
- **larynx_large / Bisector, solid** - WARN: flange doubles back; halves foul when pulled. Apply: split 57.5 / 42.5, 2 warning(s). Best other direction leaves 1161 mm² facing away, 46° off the axis.
- **larynx_small / Loft** - REFUSE: seal breached; cutter crosses itself; flange doubles back. Apply: refused: Split.SealBreached. Best other direction leaves 0 mm² facing away, 3° off the axis.
- **larynx_small / Sweep** - REFUSE: seal breached; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.SealBreached. Best other direction leaves 247.4 mm² facing away, 15° off the axis.
- **larynx_small / Bisector** - REFUSE: cutter crosses itself; cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 801.3 mm² facing away, 24.9° off the axis.
- **larynx_small / Bisector, solid** - WARN: flange doubles back; halves foul when pulled. Apply: split 56.5 / 43.5, 2 warning(s). Best other direction leaves 801.3 mm² facing away, 24.9° off the axis.
- **nose / Bisector** - REFUSE: cutter crosses itself; cutter not a clean solid. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **scalp / Bisector** - REFUSE: cutter crosses itself; cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 190.4 mm² facing away, 38.4° off the axis.
- **scalp / Bisector, solid** - WARN: flange doubles back; halves foul when pulled. Apply: split 50.7 / 49.3, 2 warning(s). Best other direction leaves 190.4 mm² facing away, 38.4° off the axis.
- **test_bolus_standard / Sweep** - REFUSE: cutter crosses itself. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 0 mm² facing away, 0.9° off the axis.

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Bisector, solid surface / cut and gates | Membrane surface / cut and gates |
|---|---|---|---|---|---|---|
| chin | 316 | 2 / 198 | 3 / 139 | 962 / 341 | 777 / 1092 | 170 / 175 |
| ear | 263 | 1 / 85 | 3 / 52 | 455 / 360 | 447 / 560 | 96 / 140 |
| eye | 128 | 0 / 62 | 0 / 39 | 254 / 228 | 270 / 362 | 48 / 87 |
| larynx_large | 3673 | 18 / 2007 | 22 / 318 | 2580 / 1587 | 2561 / 3163 | 918 / 597 |
| larynx_small | 942 | 32 / 441 | 4 / 140 | 1239 / 1349 | 1245 / 1625 | 288 / 220 |
| nose | 103 | 0 / 50 | 0 / 32 | 242 / 198 | 233 / 342 | 43 / 77 |
| scalp | 1147 | 32 / 364 | 23 / 168 | 3986 / 1178 | 4130 / 4361 | 365 / 413 |
| test_bolus_standard | 1430 | 5 / 142 | 4 / 287 | 1811 / 579 | 1126 / 1954 | 225 / 277 |
