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
| chin | Field | 23.3 (24.9) | 42.8 (51.9) | 73.2 (83.1) | 8.4 (19.7) | line climb 73, neither 81.4, seal 3.4 |
| ear | Loft | 5.2 (4.9) | 9.8 (10.6) | 49.6 (49.6) | 0.2 (0) | neither 2.3 |
| ear | Sweep | 11.7 (11.2) | 18.8 (18.2) | 41.8 (68.1) | 0 (0.3) |  |
| ear | Bisector | 16.9 (16.1) | 30 (32.4) | 81.9 (89.8) | 2.2 (3.6) | neither 31.4 |
| ear | Field | 4.6 (6.3) | 9.7 (21.3) | 48.8 (48.8) | 0.1 (0) | neither 0.8 |
| eye | Loft | 13.2 (11.5) | 29.8 (27.9) | 72.8 (76.5) | 3.2 (2.7) | line climb 33.8, neither 3.8, seal 2.5 |
| eye | Sweep | 23.5 (27.2) | 71.6 (54.1) | 86.2 (90) | 22.1 (17.4) | line climb 130.9, neither 124.3 |
| eye | Bisector | 27.6 (29.4) | 81.9 (76) | 90 (90) | 31 (32.8) | neither 255.9, line climb 114.9, seal 1.3 |
| eye | Field | 13.6 (10.9) | 25.1 (23.8) | 68.3 (68.3) | 2.1 (1) | line climb 20.1, neither 4.7 |
| larynx_large | Loft | 31.8 (26.3) | 80.5 (81.9) | 90 (90) | 37.9 (36.2) | line climb 5947.7, neither 5307.2, seal 6.7 |
| larynx_large | Sweep | 63.7 (55.7) | 82.9 (80.2) | 89.9 (90) | 75.1 (58.9) | neither 3415, line climb 3699 |
| larynx_large | Bisector | 55.4 (49.7) | 87.1 (86.2) | 90 (90) | 68.6 (59.6) | neither 3466.4, line climb 2510.9, seal 9.2 |
| larynx_large | Field | 32.1 (24.7) | 67.7 (67.9) | 87.6 (87.6) | 33.1 (26.6) | line climb 2677.9, neither 2159.7 |
| larynx_small | Loft | 26.2 (26.2) | 51 (53.5) | 89.9 (90) | 15.7 (17.4) | neither 272.4, line climb 441.6, seal 7.4 |
| larynx_small | Sweep | 41.5 (60.1) | 77.6 (82.8) | 89.9 (90) | 47.5 (65.9) | line climb 1073.2, neither 1417.3, seal 15.5 |
| larynx_small | Bisector | 49.4 (59.1) | 82.8 (83.3) | 90 (90) | 54 (63.4) | neither 1963.5, line climb 1319.5, seal 10.5 |
| larynx_small | Field | 28.1 (31.1) | 49.1 (64.4) | 77.5 (77.5) | 14.8 (26.1) | neither 333.8, line climb 339.3, seal 17.8 |
| nose | Loft | 16.5 (13.9) | 30.6 (30.9) | 44.2 (50.5) | 0 (0.3) |  |
| nose | Sweep | 23.4 (23.1) | 32.1 (33.9) | 37 (50.5) | 0 (0.4) |  |
| nose | Bisector | 20.3 (23.4) | 39.5 (46.2) | 73.6 (74.2) | 5.8 (11.2) | neither 40.6 |
| nose | Field | 14 (23.1) | 30.2 (53.3) | 51.6 (64.1) | 0.4 (25.4) | neither 2.9 |
| scalp | Loft | 28.3 (26.7) | 44.2 (48.2) | 59.4 (87.9) | 9.5 (13.3) | line climb 409.3, neither 9.8 |
| scalp | Sweep | 68.4 (65.1) | 76.8 (77.9) | 83.4 (88.9) | 85.9 (73.3) | neither 3664.5, line climb 1703 |
| scalp | Bisector | 71.6 (68) | 85.9 (84.2) | 90 (90) | 92.8 (84.1) | neither 2907.9, line climb 1674.9, seal 13.7 |
| scalp | Field | 28.4 (29.5) | 44.1 (64.3) | 70.8 (80) | 9.2 (25.3) | line climb 298.7, neither 122.7, seal 12.4 |
| test_bolus_standard | Loft | 7.5 (7.1) | 15.3 (16.2) | 36.1 (55.4) | 0 (0.1) |  |
| test_bolus_standard | Sweep | 18.2 (19) | 29.2 (36.6) | 70.1 (79.7) | 0.7 (2.3) | neither 41.3 |
| test_bolus_standard | Bisector | 14.9 (15.1) | 28.5 (30.7) | 75 (87.8) | 4.1 (5.5) | neither 236.3, seal 0.7 |
| test_bolus_standard | Field | 6.4 (14.5) | 12.5 (31.4) | 42.1 (49.9) | 0 (0) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Loft | 1.4 / 23.5 / 78.4 | 1 / 14.2 / 29.3 |
| chin | Sweep | 5.2 / 50.1 / 50.1 | 3.8 / 19.3 / 30.9 |
| chin | Bisector | 2.3 / 35.8 / 72.8 | 2.7 / 37.8 / 105.2 |
| chin | Field | 1.7 / 28.8 / 64.5 | 1.8 / 35.8 / 60.3 |
| ear | Loft | 1.4 / 21.5 / 47.7 | 0.3 / 3.1 / 45.4 |
| ear | Sweep | 2.6 / 43.7 / 47.2 | 0.8 / 40.5 / 40.5 |
| ear | Bisector | 3.1 / 39 / 72.2 | 3.2 / 16.3 / 51.8 |
| ear | Field | 0.4 / 24 / 38.6 | 0.4 / 22.3 / 37.8 |
| eye | Loft | 2.6 / 50.3 / 61.8 | 1 / 6 / 43.4 |
| eye | Sweep | 3.9 / 65.6 / 65.6 | 5.5 / 60.8 / 60.8 |
| eye | Bisector | 2.9 / 23.5 / 87.5 | 2.8 / 15.9 / 36.9 |
| eye | Field | 1.3 / 22.1 / 48.1 | 1.5 / 35.2 / 80.2 |
| larynx_large | Loft | 4 / 55.4 / 151.2 | 5.3 / 63.9 / 162 |
| larynx_large | Sweep | 3.6 / 79.2 / 128.5 | 7.2 / 94.5 / 153.1 |
| larynx_large | Bisector | 3.3 / 40.4 / 115.2 | 2.9 / 41.9 / 109.8 |
| larynx_large | Field | 1.2 / 34.7 / 118 | 1.3 / 41.5 / 136.6 |
| larynx_small | Loft | 1.5 / 25.8 / 38.7 | 1 / 49.2 / 56 |
| larynx_small | Sweep | 7.6 / 49.9 / 70.6 | 10.3 / 65.4 / 71.8 |
| larynx_small | Bisector | 2.6 / 49.6 / 139.3 | 2.4 / 44 / 141.5 |
| larynx_small | Field | 1.2 / 30.7 / 67.3 | 1.6 / 47.6 / 105.7 |
| nose | Loft | 4.4 / 20.4 / 24.8 | 1.5 / 3.5 / 3.6 |
| nose | Sweep | 4.4 / 13.4 / 13.4 | 1.3 / 1.6 / 1.6 |
| nose | Bisector | 2.7 / 30.6 / 48.4 | 2.7 / 17.4 / 30.1 |
| nose | Field | 1.6 / 26.2 / 42.2 | 1.8 / 29.4 / 44.6 |
| scalp | Loft | 1.1 / 8.4 / 42.6 | 0.8 / 2.8 / 4.1 |
| scalp | Sweep | 1.7 / 6.8 / 8.4 | 1.4 / 5.5 / 7.4 |
| scalp | Bisector | 2.6 / 20.9 / 71.9 | 2.4 / 22.1 / 57 |
| scalp | Field | 0.7 / 21 / 92.6 | 0.8 / 37.4 / 79.7 |
| test_bolus_standard | Loft | 1 / 11.5 / 15.5 | 0.3 / 1.3 / 1.6 |
| test_bolus_standard | Sweep | 2 / 21.2 / 89.1 | 0.4 / 7.6 / 10.4 |
| test_bolus_standard | Bisector | 1.8 / 32.3 / 103 | 1.2 / 12.2 / 64 |
| test_bolus_standard | Field | 0.3 / 10.7 / 23 | 0.3 / 10.2 / 35 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | 2 (55.5 / 44.3) | 2 → 0 | yes | 0 | 0 | yes | 0 | yes | 7.3 | 1 | 0.4 | WARN | split 55.5 / 44.3, 1 warning(s) |
| chin | Sweep | 2 (52.3 / 47.6) | 0 → 0 | yes | 0 | 6 | yes | 0 | yes | 44.9 | 5.3 | 4 | REFUSE | refused: Split.CutterCrossesItself |
| chin | Bisector | 2 (51.7 / 48.3) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 309.6 | 45.3 | 72 | REFUSE | refused: Split.CutterNotSolid |
| chin | Field | 2 (55.1 / 44.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.1 / 44.8 |
| ear | Loft | 2 (56.1 / 43.7) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.7 |
| ear | Sweep | 2 (54.8 / 45) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 54.8 / 45 |
| ear | Bisector | 2 (55.4 / 44.3) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterNotSolid |
| ear | Field | 2 (56.1 / 43.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.7 |
| eye | Loft | 2 (53.3 / 46.4) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.3 / 46.4 |
| eye | Sweep | 2 (53.4 / 46.3) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.4 / 46.3 |
| eye | Bisector | 2 (54.4 / 45.3) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 108.2 | 14.5 | 55.1 | REFUSE | refused: Split.CutterNotSolid |
| eye | Field | 2 (51.8 / 47.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51.8 / 47.9 |
| larynx_large | Loft | 2 (99.6 / 0.1) | 28 → 2 | yes | 0 | 4066 | yes | -0.58 | yes | 6868.5 | 5559.3 | 881.6 | REFUSE | refused: Split.CutterCrossesItself |
| larynx_large | Sweep | 1 (99.9) | 1 → 1 | yes | 30 | 1329 | yes | -0.01 | yes | 1948.6 | 436.3 | fewer than two pieces | REFUSE | refused: Split.SealBreached |
| larynx_large | Bisector | 2 (57.5 / 42.5) | 0 → 0 | yes | n/a | 41 | yes | 0 | yes | 2189.5 | 303.3 | 2172.9 | REFUSE | refused: Split.CutterCrossesItself |
| larynx_large | Field | 2 (60 / 39.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 60 / 39.9 |
| larynx_small | Loft | 2 (52.9 / 46.9) | 2 → 0 | yes | 2 | 75 | yes | 0 | yes | 7.9 | 0.5 | 0 | REFUSE | refused: Split.SealBreached |
| larynx_small | Sweep | 2 (57.6 / 42.2) | 0 → 0 | yes | 18 | 48 | yes | 0 | yes | 288.1 | 25.5 | 229.6 | REFUSE | refused: Split.SealBreached |
| larynx_small | Bisector | 2 (56.3 / 43.4) | 0 → 0 | yes | n/a | 260 | NO | 0 | yes | 1122.3 | 260.8 | 1000.5 | REFUSE | refused: Split.CutterNotSolid |
| larynx_small | Field | 2 (52.6 / 47.2) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.6 / 47.2 |
| nose | Loft | 2 (56.7 / 43.2) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.7 / 43.2 |
| nose | Sweep | 2 (58.1 / 41.7) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 58.1 / 41.7 |
| nose | Bisector | 2 (57.4 / 42.5) | 0 → 0 | yes | n/a | 11 | NO | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterNotSolid |
| nose | Field | 2 (56.7 / 43.1) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.7 / 43.1 |
| scalp | Loft | 2 (62.6 / 37.4) | 4 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 62.6 / 37.4 |
| scalp | Sweep | 2 (50.5 / 49.4) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.5 / 49.4 |
| scalp | Bisector | 2 (50.6 / 49.3) | 0 → 0 | yes | n/a | 19 | NO | 0 | yes | 313.7 | 39.8 | 27.2 | REFUSE | refused: Split.CutterNotSolid |
| scalp | Field | 2 (61.5 / 38.4) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 61.5 / 38.4 |
| test_bolus_standard | Loft | 2 (52.7 / 47.1) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.7 / 47.1 |
| test_bolus_standard | Sweep | 2 (56.5 / 43.3) | 0 → 0 | yes | 0 | 88 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterCrossesItself |
| test_bolus_standard | Bisector | 2 (52.9 / 47) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.9 / 47 |
| test_bolus_standard | Field | 2 (53 / 46.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53 / 46.9 |

## Height field: where the body is really parted

Every other sweep's flange starts at the traced line, so it parts the body on it. A height field parts the body
where its surface meets the skin, which is the traced line only where the surface was held to it.

| body | slope limit ° | cell mm | parted along mm (traced mm) | off the traced line: mean / p90 / max mm | % of its length past 1 mm | % past 3 mm | % outside the rim wall |
|---|---|---|---|---|---|---|---|
| chin | 90 | 1 | 302 (292) | 0.24 / 0.52 / 2.2 | 4.1 | 0 | 8.1 |
| ear | 90 | 1 | 266 (260) | 0.11 / 0.27 / 1.1 | 0.1 | 0 | 15.1 |
| eye | 90 | 1 | 178 (175) | 0.19 / 0.45 / 1.7 | 3.1 | 0 | 16.8 |
| larynx_large | 90 | 1 | 1029 (972) | 0.81 / 3.04 / 6.5 | 20.3 | 10.5 | 5.8 |
| larynx_small | 90 | 1 | 520 (499) | 0.38 / 0.94 / 3.3 | 8.2 | 0.2 | 61.9 |
| nose | 90 | 1 | 170 (170) | 0.19 / 0.41 / 0.7 | 0 | 0 | 6.5 |
| scalp | 90 | 1 | 504 (500) | 0.17 / 0.35 / 1.6 | 1.1 | 0 | 11.3 |
| test_bolus_standard | 90 | 1 | 415 (415) | 0.07 / 0.16 / 0.4 | 0 | 0 | 14.6 |

## Cavity: the body's own skin a half holds the wrong way round

Skin facing down the axis in the half that lifts off up it, or up in the half that comes away down: the cast has
to be flexed out of it whatever the flange does. The last column is the least any height field over this axis
could leave, so the part of the figure that belongs to the body and the axis rather than to the split.

| body | sweep | body skin mm² | held, upper / lower half mm² | % of body | held past 10° mm² | % of body | least possible over this axis mm² (% of body), past 10° mm² (%) |
|---|---|---|---|---|---|---|---|
| chin | Loft | 13313 | 162 / 551 | 5.4 | 662 | 5 | 13 (0.1), 6 (0) |
| chin | Sweep | 13313 | 163 / 606 | 5.8 | 715 | 5.4 | 13 (0.1), 6 (0) |
| chin | Bisector | 13313 | 176 / 614 | 5.9 | 733 | 5.5 | 13 (0.1), 6 (0) |
| chin | Field | 13313 | 168 / 605 | 5.8 | 719 | 5.4 | 13 (0.1), 6 (0) |
| ear | Loft | 11035 | 143 / 142 | 2.6 | 102 | 0.9 | 5 (0), 5 (0) |
| ear | Sweep | 11035 | 142 / 144 | 2.6 | 102 | 0.9 | 5 (0), 5 (0) |
| ear | Bisector | 11035 | 144 / 145 | 2.6 | 104 | 0.9 | 5 (0), 5 (0) |
| ear | Field | 11035 | 140 / 145 | 2.6 | 103 | 0.9 | 5 (0), 5 (0) |
| eye | Loft | 4711 | 121 / 200 | 6.8 | 194 | 4.1 | 7 (0.1), 0 (0) |
| eye | Sweep | 4711 | 137 / 202 | 7.2 | 212 | 4.5 | 7 (0.1), 0 (0) |
| eye | Bisector | 4711 | 138 / 201 | 7.2 | 212 | 4.5 | 7 (0.1), 0 (0) |
| eye | Field | 4711 | 124 / 191 | 6.7 | 187 | 4 | 7 (0.1), 0 (0) |
| larynx_large | Loft | 44343 | 405 / 21790 | 50.1 | 21120 | 47.6 | 892 (2), 580 (1.3) |
| larynx_large | Sweep | - | not two halves | - | - | - | 892 (2), 580 (1.3) |
| larynx_large | Bisector | 44343 | 2391 / 1901 | 9.7 | 3479 | 7.8 | 892 (2), 580 (1.3) |
| larynx_large | Field | 44343 | 2254 / 1716 | 9 | 3174 | 7.2 | 892 (2), 580 (1.3) |
| larynx_small | Loft | 13617 | 399 / 199 | 4.4 | 295 | 2.2 | 32 (0.2), 7 (0) |
| larynx_small | Sweep | 13617 | 733 / 153 | 6.5 | 555 | 4.1 | 32 (0.2), 7 (0) |
| larynx_small | Bisector | 13617 | 775 / 176 | 7 | 605 | 4.4 | 32 (0.2), 7 (0) |
| larynx_small | Field | 13617 | 653 / 190 | 6.2 | 493 | 3.6 | 32 (0.2), 7 (0) |
| nose | Loft | 5950 | 38 / 106 | 2.4 | 42 | 0.7 | 4 (0.1), 0 (0) |
| nose | Sweep | 5950 | 38 / 108 | 2.5 | 44 | 0.7 | 4 (0.1), 0 (0) |
| nose | Bisector | 5950 | 38 / 108 | 2.5 | 43 | 0.7 | 4 (0.1), 0 (0) |
| nose | Field | 5950 | 22 / 106 | 2.2 | 42 | 0.7 | 4 (0.1), 0 (0) |
| scalp | Loft | 41998 | 1144 / 1 | 2.7 | 994 | 2.4 | 14 (0), 0 (0) |
| scalp | Sweep | 41998 | 1219 / 1 | 2.9 | 1069 | 2.5 | 14 (0), 0 (0) |
| scalp | Bisector | 41998 | 1223 / 1 | 2.9 | 1073 | 2.6 | 14 (0), 0 (0) |
| scalp | Field | 41998 | 1145 / 1 | 2.7 | 995 | 2.4 | 14 (0), 0 (0) |
| test_bolus_standard | Loft | 32727 | 580 / 607 | 3.6 | 372 | 1.1 | 35 (0.1), 0 (0) |
| test_bolus_standard | Sweep | 32727 | 576 / 611 | 3.6 | 374 | 1.1 | 35 (0.1), 0 (0) |
| test_bolus_standard | Bisector | 32727 | 582 / 630 | 3.7 | 392 | 1.2 | 35 (0.1), 0 (0) |
| test_bolus_standard | Field | 32727 | 580 / 616 | 3.7 | 375 | 1.1 | 35 (0.1), 0 (0) |

## Where the verdict and what Apply returns disagree, and why each fails

- **chin / Loft** - WARN: flange doubles back. Apply: split 55.5 / 44.3, 1 warning(s). Best other direction leaves 0 mm² facing away, 7.4° off the axis.
- **chin / Sweep** - REFUSE: cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 0 mm² facing away, 30.2° off the axis.
- **chin / Bisector** - REFUSE: cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 255.7 mm² facing away, 10.1° off the axis.
- **ear / Bisector** - REFUSE: cutter not a clean solid. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **eye / Bisector** - REFUSE: cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 19.6° off the axis.
- **larynx_large / Loft** - REFUSE: a half is 0.1% of the mould; specks; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 5325.5 mm² facing away, 56° off the axis.
- **larynx_large / Sweep** - REFUSE: 1 piece(s); specks; seal breached; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.SealBreached. Best other direction leaves 1099.2 mm² facing away, 48.8° off the axis.
- **larynx_large / Bisector** - REFUSE: cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 1161 mm² facing away, 46° off the axis.
- **larynx_small / Loft** - REFUSE: seal breached; cutter crosses itself; flange doubles back. Apply: refused: Split.SealBreached. Best other direction leaves 0 mm² facing away, 3° off the axis.
- **larynx_small / Sweep** - REFUSE: seal breached; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.SealBreached. Best other direction leaves 247.4 mm² facing away, 15° off the axis.
- **larynx_small / Bisector** - REFUSE: cutter crosses itself; cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 801.3 mm² facing away, 24.9° off the axis.
- **nose / Bisector** - REFUSE: cutter crosses itself; cutter not a clean solid. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **scalp / Bisector** - REFUSE: cutter crosses itself; cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 190.4 mm² facing away, 38.4° off the axis.
- **test_bolus_standard / Sweep** - REFUSE: cutter crosses itself. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 0 mm² facing away, 0.9° off the axis.

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|
| chin | 337 | 4 / 325 | 7 / 181 | 1131 / 409 | 204 / 224 |
| ear | 331 | 3 / 86 | 1 / 57 | 476 / 1050 | 177 / 444 |
| eye | 132 | 1 / 67 | 0 / 37 | 213 / 225 | 49 / 104 |
| larynx_large | 6109 | 25 / 3969 | 34 / 445 | 3574 / 2429 | 840 / 706 |
| larynx_small | 1522 | 52 / 691 | 7 / 234 | 1487 / 1919 | 258 / 511 |
| nose | 193 | 1 / 84 | 0 / 61 | 385 / 363 | 59 / 139 |
| scalp | 1314 | 75 / 1035 | 24 / 432 | 7648 / 1826 | 1443 / 916 |
| test_bolus_standard | 2642 | 12 / 162 | 8 / 427 | 1690 / 865 | 450 / 561 |
