# Parting split scorecard

Every body in tests/files/3mf against each sweep the view offers, under the view's own recipe.
Slopes and dihedrals are over the mating face: the flange outside the body and inside the mould.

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
| chin | Bisector | 71.5 (65.9) | 86.5 (85.4) | 90 (90) | 98.8 (91.7) | neither 1338.1, line climb 113.3, seal 17.9 |
| chin | Field | 23.3 (24.9) | 42.8 (51.9) | 73.2 (83.1) | 8.4 (19.7) | line climb 73, neither 81.4, seal 3.4 |
| ear | Loft | 5.2 (4.9) | 9.8 (10.6) | 49.6 (49.6) | 0.2 (0) | neither 2.3 |
| ear | Sweep | 11.7 (11.2) | 18.8 (18.2) | 41.8 (68.1) | 0 (0.3) |  |
| ear | Bisector | 16.9 (16.1) | 30 (32.4) | 81.9 (89.8) | 2.2 (3.6) | neither 31.4 |
| ear | Field | 4.6 (6.3) | 9.7 (21.3) | 48.8 (48.8) | 0.1 (0) | neither 0.8 |
| eye | Loft | 13.2 (11.5) | 29.8 (27.9) | 72.8 (76.5) | 3.2 (2.7) | line climb 33.8, neither 3.8, seal 2.5 |
| eye | Sweep | 23.5 (27.2) | 71.6 (54.1) | 86.2 (90) | 22.1 (17.4) | line climb 130.9, neither 124.3 |
| eye | Bisector | 27.6 (29.4) | 81.9 (76) | 90 (90) | 31 (32.8) | neither 255.9, line climb 114.9, seal 1.3 |
| eye | Field | 13.6 (10.9) | 25.1 (23.8) | 68.3 (68.3) | 2.1 (1) | line climb 20.1, neither 4.7 |
| larynx_large | Loft | 36.6 (36.2) | 78.4 (82.8) | 90 (90) | 38.7 (41.1) | neither 3533.1, line climb 3370.9, seal 10.3 |
| larynx_large | Sweep | 56 (54.4) | 86.3 (84.8) | 90 (90) | 72 (65.9) | neither 3481, line climb 3354.6 |
| larynx_large | Bisector | 52.5 (49.2) | 83.7 (82) | 90 (90) | 60.9 (56.6) | neither 3269.3, line climb 2037, seal 8.7 |
| larynx_large | Field | 32.1 (24.7) | 67.7 (67.9) | 87.6 (87.6) | 33.1 (26.6) | line climb 2677.9, neither 2159.7 |
| larynx_small | Loft | 29.2 (28) | 49.4 (53.9) | 89.8 (90) | 13.7 (17) | line climb 344, neither 273.7, seal 7.2 |
| larynx_small | Sweep | 40.4 (61.8) | 77.5 (83.2) | 89.8 (90) | 46 (64.5) | neither 1697.2, line climb 709.5, seal 15.5 |
| larynx_small | Bisector | 48.2 (60.9) | 82.8 (84.7) | 90 (90) | 53.7 (63) | neither 2068.8, line climb 1196.3, seal 10.4 |
| larynx_small | Field | 28.1 (31.1) | 49.1 (64.4) | 77.5 (77.5) | 14.8 (26.1) | neither 333.8, line climb 339.3, seal 17.8 |
| nose | Loft | 16.5 (13.9) | 30.6 (30.9) | 44.2 (50.5) | 0 (0.3) |  |
| nose | Sweep | 23.4 (23.1) | 32.1 (33.9) | 37 (50.5) | 0 (0.4) |  |
| nose | Bisector | 20.3 (23.4) | 39.5 (46.2) | 73.6 (74.2) | 5.8 (11.2) | neither 40.6 |
| nose | Field | 14 (23.1) | 30.2 (53.3) | 51.6 (64.1) | 0.4 (25.4) | neither 2.9 |
| scalp | Loft | 31.5 (27.8) | 42 (41.8) | 50.2 (87.9) | 1.4 (6) | line climb 36.1, seal 5, neither 25 |
| scalp | Sweep | 67.4 (64.7) | 77 (77.7) | 82.6 (88.1) | 89 (76.9) | neither 5112.6, line climb 442.9 |
| scalp | Bisector | 71.5 (66.6) | 85.3 (83.2) | 90 (90) | 95.4 (85.2) | neither 4262.3, line climb 447.8, seal 14.8 |
| scalp | Field | 28.4 (29.5) | 44.1 (64.3) | 70.8 (80) | 9.2 (25.3) | line climb 298.7, neither 122.7, seal 12.4 |
| test_bolus_standard | Loft | 7.5 (7.1) | 15.3 (16.2) | 36.1 (55.4) | 0 (0.1) |  |
| test_bolus_standard | Sweep | 18.2 (19) | 29.2 (36.6) | 70.1 (79.7) | 0.7 (2.3) | neither 41.3 |
| test_bolus_standard | Bisector | 14.9 (15.1) | 28.5 (30.7) | 75 (87.8) | 4.1 (5.5) | neither 236.3, seal 0.7 |
| test_bolus_standard | Field | 6.4 (14.5) | 12.5 (31.4) | 42.1 (49.9) | 0 (0) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Loft | 1.5 / 25.6 / 77.3 | 1.1 / 10.5 / 32.6 |
| chin | Sweep | 5.4 / 50.1 / 50.1 | 3.2 / 19.3 / 30.9 |
| chin | Bisector | 2.1 / 40.9 / 82 | 2.8 / 35 / 105.2 |
| chin | Field | 1.7 / 28.8 / 64.5 | 1.8 / 35.8 / 60.3 |
| ear | Loft | 1.4 / 21.5 / 47.7 | 0.3 / 3.1 / 45.4 |
| ear | Sweep | 2.6 / 43.7 / 47.2 | 0.8 / 40.5 / 40.5 |
| ear | Bisector | 3.1 / 39 / 72.2 | 3.2 / 16.3 / 51.8 |
| ear | Field | 0.4 / 24 / 38.6 | 0.4 / 22.3 / 37.8 |
| eye | Loft | 2.6 / 50.3 / 61.8 | 1 / 6 / 43.4 |
| eye | Sweep | 3.9 / 65.6 / 65.6 | 5.5 / 60.8 / 60.8 |
| eye | Bisector | 2.9 / 23.5 / 87.5 | 2.8 / 15.9 / 36.9 |
| eye | Field | 1.3 / 22.1 / 48.1 | 1.5 / 35.2 / 80.2 |
| larynx_large | Loft | 2.6 / 63.8 / 180 | 2.2 / 69.2 / 178 |
| larynx_large | Sweep | 3.8 / 81.2 / 128.5 | 7.5 / 92.8 / 153.1 |
| larynx_large | Bisector | 3.3 / 42.7 / 115.2 | 2.9 / 39.4 / 109.8 |
| larynx_large | Field | 1.2 / 34.7 / 118 | 1.3 / 41.5 / 136.6 |
| larynx_small | Loft | 1.5 / 25.7 / 45.3 | 1 / 52.6 / 75.9 |
| larynx_small | Sweep | 7.7 / 54.5 / 70.6 | 10.1 / 69.7 / 75.9 |
| larynx_small | Bisector | 2.6 / 50 / 139.3 | 2.4 / 43.2 / 141.5 |
| larynx_small | Field | 1.2 / 30.7 / 67.3 | 1.6 / 47.6 / 105.7 |
| nose | Loft | 4.4 / 20.4 / 24.8 | 1.5 / 3.5 / 3.6 |
| nose | Sweep | 4.4 / 13.4 / 13.4 | 1.3 / 1.6 / 1.6 |
| nose | Bisector | 2.7 / 30.6 / 48.4 | 2.7 / 17.4 / 30.1 |
| nose | Field | 1.6 / 26.2 / 42.2 | 1.8 / 29.4 / 44.6 |
| scalp | Loft | 1.2 / 7.2 / 40.8 | 0.8 / 3.3 / 3.9 |
| scalp | Sweep | 1.7 / 7.1 / 8.4 | 1.4 / 5.3 / 7.4 |
| scalp | Bisector | 2.6 / 21.5 / 71.9 | 2.4 / 22 / 57 |
| scalp | Field | 0.7 / 21 / 92.6 | 0.8 / 37.4 / 79.7 |
| test_bolus_standard | Loft | 1 / 11.5 / 15.5 | 0.3 / 1.3 / 1.6 |
| test_bolus_standard | Sweep | 2 / 21.2 / 89.1 | 0.4 / 7.6 / 10.4 |
| test_bolus_standard | Bisector | 1.8 / 32.3 / 103 | 1.2 / 12.2 / 64 |
| test_bolus_standard | Field | 0.3 / 10.7 / 23 | 0.3 / 10.2 / 35 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | 2 (55.5 / 44.4) | 3 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.5 / 44.4 |
| chin | Sweep | 2 (52.3 / 47.6) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 8.2 | 2 | 2.3 | WARN | split 52.3 / 47.6, 2 warning(s) |
| chin | Bisector | 2 (51.7 / 48.3) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 282.9 | 46.3 | 68.3 | REFUSE | refused: Split.CutterNotSolid |
| chin | Field | 2 (55.1 / 44.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.1 / 44.8 |
| ear | Loft | 2 (56.1 / 43.7) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.7 |
| ear | Sweep | 2 (54.8 / 45) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 54.8 / 45 |
| ear | Bisector | 2 (55.4 / 44.3) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterNotSolid |
| ear | Field | 2 (56.1 / 43.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.7 |
| eye | Loft | 2 (53.3 / 46.4) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.3 / 46.4 |
| eye | Sweep | 2 (53.4 / 46.3) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.4 / 46.3 |
| eye | Bisector | 2 (54.4 / 45.3) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 108.2 | 14.5 | 55.1 | REFUSE | refused: Split.CutterNotSolid |
| eye | Field | 2 (51.8 / 47.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51.8 / 47.9 |
| larynx_large | Loft | 1 (99.8) | 18 → 18 | yes | 0 | 918 | yes | -0.02 | yes | 2421.9 | 974.8 | fewer than two pieces | REFUSE | refused: Split.CutterCrossesItself |
| larynx_large | Sweep | 1 (99.9) | 1 → 1 | yes | 19 | 1206 | yes | 0.04 | yes | 2007.7 | 316 | fewer than two pieces | REFUSE | refused: Split.SealBreached |
| larynx_large | Bisector | 2 (57.5 / 42.5) | 0 → 0 | yes | n/a | 30 | yes | 0 | yes | 2060.4 | 196 | 3062.7 | REFUSE | refused: Split.CutterCrossesItself |
| larynx_large | Field | 2 (60 / 39.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 60 / 39.9 |
| larynx_small | Loft | 2 (52.8 / 47) | 2 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.8 / 47 |
| larynx_small | Sweep | 2 (57.5 / 42.2) | 0 → 0 | yes | 18 | 8 | yes | 0 | yes | 314.8 | 22.3 | 220.3 | REFUSE | refused: Split.SealBreached |
| larynx_small | Bisector | 2 (56.3 / 43.4) | 0 → 0 | yes | n/a | 225 | NO | 0 | yes | 1234.3 | 282.8 | 1098.6 | REFUSE | refused: Split.CutterNotSolid |
| larynx_small | Field | 2 (52.6 / 47.2) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.6 / 47.2 |
| nose | Loft | 2 (56.7 / 43.2) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.7 / 43.2 |
| nose | Sweep | 2 (58.1 / 41.7) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 58.1 / 41.7 |
| nose | Bisector | 2 (57.4 / 42.5) | 0 → 0 | yes | n/a | 11 | NO | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterNotSolid |
| nose | Field | 2 (56.7 / 43.1) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.7 / 43.1 |
| scalp | Loft | 2 (62.3 / 37.6) | 1 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 62.3 / 37.6 |
| scalp | Sweep | 2 (50.5 / 49.4) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.5 / 49.4 |
| scalp | Bisector | 2 (50.6 / 49.3) | 0 → 0 | yes | n/a | 19 | NO | 0 | yes | 331.8 | 36.5 | 30.4 | REFUSE | refused: Split.CutterNotSolid |
| scalp | Field | 2 (61.5 / 38.4) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 61.5 / 38.4 |
| test_bolus_standard | Loft | 2 (52.7 / 47.1) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.7 / 47.1 |
| test_bolus_standard | Sweep | 2 (56.5 / 43.3) | 0 → 0 | yes | 0 | 77 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterCrossesItself |
| test_bolus_standard | Bisector | 2 (52.9 / 47) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.9 / 47 |
| test_bolus_standard | Field | 2 (53 / 46.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53 / 46.9 |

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
| chin | Bisector | 13313 | 169 / 615 | 5.9 | 738 | 5.5 | 5 (0), 5 (0) |
| chin | Field | 13313 | 168 / 605 | 5.8 | 719 | 5.4 | 5 (0), 5 (0) |
| ear | Loft | 11035 | 143 / 142 | 2.6 | 102 | 0.9 | 5 (0), 5 (0) |
| ear | Sweep | 11035 | 142 / 144 | 2.6 | 102 | 0.9 | 5 (0), 5 (0) |
| ear | Bisector | 11035 | 144 / 145 | 2.6 | 104 | 0.9 | 5 (0), 5 (0) |
| ear | Field | 11035 | 140 / 145 | 2.6 | 103 | 0.9 | 5 (0), 5 (0) |
| eye | Loft | 4711 | 121 / 200 | 6.8 | 194 | 4.1 | 7 (0.1), 0 (0) |
| eye | Sweep | 4711 | 137 / 202 | 7.2 | 212 | 4.5 | 7 (0.1), 0 (0) |
| eye | Bisector | 4711 | 138 / 201 | 7.2 | 212 | 4.5 | 7 (0.1), 0 (0) |
| eye | Field | 4711 | 124 / 191 | 6.7 | 187 | 4 | 7 (0.1), 0 (0) |
| larynx_large | Loft | - | not two halves | - | - | - | 595 (1.3), 253 (0.6) |
| larynx_large | Sweep | - | not two halves | - | - | - | 595 (1.3), 253 (0.6) |
| larynx_large | Bisector | 44343 | 2283 / 1905 | 9.4 | 3100 | 7 | 595 (1.3), 253 (0.6) |
| larynx_large | Field | 44343 | 2254 / 1716 | 9 | 3174 | 7.2 | 595 (1.3), 253 (0.6) |
| larynx_small | Loft | 13617 | 381 / 208 | 4.3 | 246 | 1.8 | 23 (0.2), 3 (0) |
| larynx_small | Sweep | 13617 | 715 / 170 | 6.5 | 509 | 3.7 | 23 (0.2), 3 (0) |
| larynx_small | Bisector | 13617 | 757 / 192 | 7 | 555 | 4.1 | 23 (0.2), 3 (0) |
| larynx_small | Field | 13617 | 653 / 190 | 6.2 | 493 | 3.6 | 23 (0.2), 3 (0) |
| nose | Loft | 5950 | 38 / 106 | 2.4 | 42 | 0.7 | 4 (0.1), 0 (0) |
| nose | Sweep | 5950 | 38 / 108 | 2.5 | 44 | 0.7 | 4 (0.1), 0 (0) |
| nose | Bisector | 5950 | 38 / 108 | 2.5 | 43 | 0.7 | 4 (0.1), 0 (0) |
| nose | Field | 5950 | 22 / 106 | 2.2 | 42 | 0.7 | 4 (0.1), 0 (0) |
| scalp | Loft | 41998 | 1186 / 1 | 2.8 | 1059 | 2.5 | 12 (0), 0 (0) |
| scalp | Sweep | 41998 | 1247 / 1 | 3 | 1119 | 2.7 | 12 (0), 0 (0) |
| scalp | Bisector | 41998 | 1250 / 1 | 3 | 1123 | 2.7 | 12 (0), 0 (0) |
| scalp | Field | 41998 | 1145 / 1 | 2.7 | 995 | 2.4 | 12 (0), 0 (0) |
| test_bolus_standard | Loft | 32727 | 580 / 607 | 3.6 | 372 | 1.1 | 35 (0.1), 0 (0) |
| test_bolus_standard | Sweep | 32727 | 576 / 611 | 3.6 | 374 | 1.1 | 35 (0.1), 0 (0) |
| test_bolus_standard | Bisector | 32727 | 582 / 630 | 3.7 | 392 | 1.2 | 35 (0.1), 0 (0) |
| test_bolus_standard | Field | 32727 | 580 / 616 | 3.7 | 375 | 1.1 | 35 (0.1), 0 (0) |

## Where the verdict and what Apply returns disagree, and why each fails

- **chin / Sweep** - WARN: flange doubles back; halves foul when pulled. Apply: split 52.3 / 47.6, 2 warning(s). Best other direction leaves 0 mm² facing away, 27.9° off the axis.
- **chin / Bisector** - REFUSE: cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 259.2 mm² facing away, 4.2° off the axis.
- **ear / Bisector** - REFUSE: cutter not a clean solid. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **eye / Bisector** - REFUSE: cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 19.6° off the axis.
- **larynx_large / Loft** - REFUSE: 1 piece(s); specks; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 1741.8 mm² facing away, 57.3° off the axis.
- **larynx_large / Sweep** - REFUSE: 1 piece(s); specks; seal breached; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.SealBreached. Best other direction leaves 1103.7 mm² facing away, 42° off the axis.
- **larynx_large / Bisector** - REFUSE: cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 1161.2 mm² facing away, 40.9° off the axis.
- **larynx_small / Sweep** - REFUSE: seal breached; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.SealBreached. Best other direction leaves 245.4 mm² facing away, 19.3° off the axis.
- **larynx_small / Bisector** - REFUSE: cutter crosses itself; cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 801.9 mm² facing away, 24.4° off the axis.
- **nose / Bisector** - REFUSE: cutter crosses itself; cutter not a clean solid. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **scalp / Bisector** - REFUSE: cutter crosses itself; cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 196.3 mm² facing away, 30.2° off the axis.
- **test_bolus_standard / Sweep** - REFUSE: cutter crosses itself. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 0 mm² facing away, 0.9° off the axis.

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|
| chin | 322 | 2 / 197 | 6 / 74 | 950 / 413 | 209 / 223 |
| ear | 281 | 2 / 97 | 1 / 56 | 523 / 415 | 117 / 174 |
| eye | 133 | 1 / 66 | 0 / 43 | 242 / 270 | 54 / 125 |
| larynx_large | 5142 | 111 / 481 | 29 / 387 | 3432 / 1454 | 724 / 735 |
| larynx_small | 1065 | 44 / 348 | 4 / 173 | 1649 / 1619 | 186 / 245 |
| nose | 126 | 1 / 66 | 0 / 44 | 279 / 247 | 40 / 98 |
| scalp | 1051 | 43 / 396 | 17 / 114 | 4503 / 1266 | 814 / 501 |
| test_bolus_standard | 1693 | 9 / 158 | 6 / 367 | 1725 / 640 | 385 / 440 |
