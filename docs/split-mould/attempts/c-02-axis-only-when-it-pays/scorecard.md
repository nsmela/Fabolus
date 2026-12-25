# Parting split scorecard

Every body in tests/files/3mf against each sweep the view offers, under the view's own recipe.
Slopes and dihedrals are over the mating face: the flange outside the body and inside the mould.

## Parting line

| body | loops / wall rims | points | turn max / RMS ° | steer max / RMS ° | height range mm | steepest climb ° | off-centre median / max | % past 0.25 | crease-to-line ÷ wall | back-steps | footprint crossings | length past 45° mm | axis off the fitted ° | along the fitted axis: back-steps / crossings / steepest ° / past 45° mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | 1 / 1 | 151 | 77.1 / 16.3 | 42 / 8.5 | 33.7 | 80 | 0.01 / 0.32 | 0.7 | 0.54 | 1 | 0 | 11.1 | 8 | 1 / 1 / 80 / 13.7 (all loops) |
| ear | 1 / 1 | 137 | 71.5 / 18.2 | 41.7 / 6 | 6.7 | 25 | 0 / 0.08 | 0 | 0.55 | 0 | 0 | 0 | 0 | 0 / 0 / 25 / 0 (all loops) |
| eye | 1 / 1 | 89 | 69.6 / 18.5 | 67.7 / 10.1 | 12.4 | 64 | 0.01 / 0.23 | 0 | 0.52 | 0 | 0 | 4.4 | 0 | 0 / 0 / 64 / 4.4 (all loops) |
| larynx_large | 2 / 2 | 473 | 84.7 / 17.2 | 84.7 / 8.3 | 105.2 | 89 | 0.01 / 0.32 | 0.6 | 0.34 | 327 | 1 | 173.3 | 14.6 | 322 / 9 / 86 / 202 (all loops) |
| ↳ loop 1 | 2 / 2 | 92 | 98.3 / 19.2 | 98 / 15.7 | 19.2 | 80 | 0.01 / 0.36 | 2.2 | 0.31 | 2 | 0 | 17 |  |  |
| larynx_small | 2 / 2 | 222 | 75.1 / 16.3 | 65.3 / 9.6 | 42.3 | 83 | 0.01 / 0.33 | 1.8 | 0.54 | 1 | 0 | 73.5 | 5.3 | 2 / 0 / 88 / 91.6 (all loops) |
| ↳ loop 1 | 2 / 2 | 148 | 50.2 / 15.1 | 35.6 / 9.2 | 21.1 | 75 | 0 / 0.07 | 0 | 0.73 | 0 | 0 | 12.2 |  |  |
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
| chin | Loft | 25 (19.5) | 37.5 (47.1) | 89.9 (90) | 5.2 (10.8) | line climb 48, neither 40.9, seal 1.8 |
| chin | Sweep | 61 (58.3) | 77 (74) | 89.5 (89.8) | 92.8 (87) | neither 1041.1, line climb 125.1 |
| chin | Bisector | 71.5 (65.9) | 86.6 (85.4) | 90 (90) | 98.8 (91.7) | neither 1337.8, line climb 113.3, seal 17.9 |
| ear | Loft | 5.2 (4.9) | 9.8 (10.6) | 49.6 (49.6) | 0.2 (0) | neither 2.3 |
| ear | Sweep | 11.7 (11.2) | 18.8 (18.2) | 41.8 (68.1) | 0 (0.3) |  |
| ear | Bisector | 16.9 (16.1) | 30 (32.4) | 81.9 (89.8) | 2.2 (3.6) | neither 31.4 |
| eye | Loft | 13.2 (11.5) | 29.8 (27.9) | 72.8 (76.5) | 3.2 (2.7) | line climb 33.8, neither 3.8, seal 2.5 |
| eye | Sweep | 23.5 (27.2) | 71.6 (54.1) | 86.2 (90) | 22.1 (17.4) | line climb 130.9, neither 124.3 |
| eye | Bisector | 27.6 (29.4) | 81.9 (76) | 90 (90) | 31 (32.8) | neither 255.9, line climb 114.9, seal 1.3 |
| larynx_large | Loft | 28.5 (33.7) | 77.8 (82.7) | 90 (90) | 35 (40.5) | line climb 7658.7, neither 7110.7, seal 6.9 |
| larynx_large | Sweep | 56 (54.4) | 86.3 (84.8) | 90 (90) | 72 (65.9) | neither 3481, line climb 3354.6 |
| larynx_large | Bisector | 52.5 (49.2) | 83.7 (82) | 90 (90) | 60.9 (56.6) | neither 3269.3, line climb 2037, seal 8.7 |
| larynx_small | Loft | 28 (28) | 49.2 (53.5) | 89.8 (90) | 14 (17.2) | line climb 378.5, neither 253.6, seal 7.5 |
| larynx_small | Sweep | 41.3 (61.4) | 77.4 (82.7) | 89.9 (90) | 46.4 (64.9) | neither 1692.9, line climb 737.3, seal 15.5 |
| larynx_small | Bisector | 48.3 (60.5) | 82.5 (84.7) | 90 (90) | 53.6 (62.9) | neither 2058.3, line climb 1202.5, seal 10.6 |
| nose | Loft | 16.5 (13.9) | 30.6 (30.9) | 44.2 (50.5) | 0 (0.3) |  |
| nose | Sweep | 23.4 (23.1) | 32.1 (33.9) | 37 (50.5) | 0 (0.4) |  |
| nose | Bisector | 20.3 (23.4) | 39.5 (46.2) | 73.6 (74.2) | 5.8 (11.2) | neither 40.6 |
| scalp | Loft | 31.5 (27.8) | 42 (41.8) | 50.2 (87.9) | 1.4 (6) | line climb 36.1, seal 5, neither 25 |
| scalp | Sweep | 67.4 (64.7) | 77 (77.7) | 82.6 (88.1) | 89 (76.9) | neither 5112.6, line climb 442.9 |
| scalp | Bisector | 71.5 (66.6) | 85.3 (83.2) | 90 (90) | 95.4 (85.2) | neither 4262.3, line climb 447.8, seal 14.8 |
| test_bolus_standard | Loft | 7.5 (7.1) | 15.3 (16.2) | 36.1 (55.4) | 0 (0.1) |  |
| test_bolus_standard | Sweep | 18.2 (19) | 29.2 (36.6) | 70.1 (79.7) | 0.7 (2.3) | neither 41.3 |
| test_bolus_standard | Bisector | 14.9 (15.1) | 28.5 (30.7) | 75 (87.8) | 4.1 (5.5) | neither 236.3, seal 0.7 |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Loft | 1.5 / 25.6 / 77.3 | 1.1 / 10.6 / 32.5 |
| chin | Sweep | 5.4 / 50.1 / 50.1 | 3.2 / 19.3 / 30.9 |
| chin | Bisector | 2 / 40.9 / 82 | 2.8 / 35 / 105.2 |
| ear | Loft | 1.4 / 21.5 / 47.7 | 0.3 / 3.1 / 45.4 |
| ear | Sweep | 2.6 / 43.7 / 47.2 | 0.8 / 40.5 / 40.5 |
| ear | Bisector | 3.1 / 39 / 72.2 | 3.2 / 16.3 / 51.8 |
| eye | Loft | 2.6 / 50.3 / 61.8 | 1 / 6 / 43.4 |
| eye | Sweep | 3.9 / 65.6 / 65.6 | 5.5 / 60.8 / 60.8 |
| eye | Bisector | 2.9 / 23.5 / 87.5 | 2.8 / 15.9 / 36.9 |
| larynx_large | Loft | 3.9 / 62.1 / 177.8 | 4.9 / 63.1 / 177.4 |
| larynx_large | Sweep | 3.8 / 81.2 / 128.5 | 7.5 / 92.8 / 153.1 |
| larynx_large | Bisector | 3.3 / 42.7 / 115.2 | 2.9 / 39.4 / 109.8 |
| larynx_small | Loft | 1.5 / 25.4 / 43.3 | 1 / 52.6 / 75.9 |
| larynx_small | Sweep | 7.6 / 54.5 / 70.6 | 9.7 / 69.7 / 75.9 |
| larynx_small | Bisector | 2.6 / 50 / 139.3 | 2.4 / 43.3 / 141.5 |
| nose | Loft | 4.4 / 20.4 / 24.8 | 1.5 / 3.5 / 3.6 |
| nose | Sweep | 4.4 / 13.4 / 13.4 | 1.3 / 1.6 / 1.6 |
| nose | Bisector | 2.7 / 30.6 / 48.4 | 2.7 / 17.4 / 30.1 |
| scalp | Loft | 1.2 / 7.2 / 40.8 | 0.8 / 3.3 / 3.9 |
| scalp | Sweep | 1.7 / 7.1 / 8.4 | 1.4 / 5.3 / 7.4 |
| scalp | Bisector | 2.6 / 21.5 / 71.9 | 2.4 / 22 / 57 |
| test_bolus_standard | Loft | 1 / 11.5 / 15.5 | 0.3 / 1.3 / 1.6 |
| test_bolus_standard | Sweep | 2 / 21.2 / 89.1 | 0.4 / 7.6 / 10.4 |
| test_bolus_standard | Bisector | 1.8 / 32.3 / 103 | 1.2 / 12.2 / 64 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | 2 (55.5 / 44.4) | 3 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.5 / 44.4 |
| chin | Sweep | 2 (52.3 / 47.6) | 0 → 0 | yes | 0 | 6 | yes | 0 | yes | 8.2 | 2.3 | 2.3 | REFUSE | refused: Split.CutterCrossesItself |
| chin | Bisector | 2 (51.7 / 48.3) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 282 | 46.3 | 68.1 | REFUSE | refused: Split.CutterNotSolid |
| ear | Loft | 2 (56.1 / 43.7) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.7 |
| ear | Sweep | 2 (54.8 / 45) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 54.8 / 45 |
| ear | Bisector | 2 (55.4 / 44.3) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterNotSolid |
| eye | Loft | 2 (53.3 / 46.4) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.3 / 46.4 |
| eye | Sweep | 2 (53.4 / 46.3) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.4 / 46.3 |
| eye | Bisector | 2 (54.4 / 45.3) | 0 → 0 | yes | n/a | 0 | NO | 0 | yes | 108.2 | 14.5 | 55.1 | REFUSE | refused: Split.CutterNotSolid |
| larynx_large | Loft | 1 (99.6) | 36 → 36 | yes | 0 | 5474 | yes | -0.29 | yes | 7553.3 | 9005.5 | fewer than two pieces | REFUSE | refused: Split.CutterCrossesItself |
| larynx_large | Sweep | 1 (99.9) | 1 → 1 | yes | 19 | 1320 | yes | -0.01 | yes | 2007.7 | 316 | fewer than two pieces | REFUSE | refused: Split.SealBreached |
| larynx_large | Bisector | 2 (57.5 / 42.5) | 0 → 0 | yes | n/a | 41 | yes | 0 | yes | 2060.4 | 196 | 3062.6 | REFUSE | refused: Split.CutterCrossesItself |
| larynx_small | Loft | 2 (52.8 / 47) | 2 → 0 | yes | 2 | 71 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.SealBreached |
| larynx_small | Sweep | 2 (57.5 / 42.2) | 0 → 0 | yes | 18 | 44 | yes | 0 | yes | 321.7 | 24 | 236.6 | REFUSE | refused: Split.SealBreached |
| larynx_small | Bisector | 2 (56.3 / 43.4) | 0 → 0 | yes | n/a | 260 | NO | 0 | yes | 1215 | 277.5 | 1057.4 | REFUSE | refused: Split.CutterNotSolid |
| nose | Loft | 2 (56.7 / 43.2) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.7 / 43.2 |
| nose | Sweep | 2 (58.1 / 41.7) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 58.1 / 41.7 |
| nose | Bisector | 2 (57.4 / 42.5) | 0 → 0 | yes | n/a | 11 | NO | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterNotSolid |
| scalp | Loft | 2 (62.3 / 37.6) | 3 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 62.3 / 37.6 |
| scalp | Sweep | 2 (50.5 / 49.4) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.5 / 49.4 |
| scalp | Bisector | 2 (50.6 / 49.3) | 0 → 0 | yes | n/a | 19 | NO | 0 | yes | 331.8 | 36.5 | 30.4 | REFUSE | refused: Split.CutterNotSolid |
| test_bolus_standard | Loft | 2 (52.7 / 47.1) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.7 / 47.1 |
| test_bolus_standard | Sweep | 2 (56.5 / 43.3) | 0 → 0 | yes | 0 | 88 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.CutterCrossesItself |
| test_bolus_standard | Bisector | 2 (52.9 / 47) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.9 / 47 |

## Where the verdict and what Apply returns disagree, and why each fails

- **chin / Sweep** - REFUSE: cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 0 mm² facing away, 27.9° off the axis.
- **chin / Bisector** - REFUSE: cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 257.4 mm² facing away, 6.2° off the axis.
- **ear / Bisector** - REFUSE: cutter not a clean solid. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **eye / Bisector** - REFUSE: cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 19.6° off the axis.
- **larynx_large / Loft** - REFUSE: 1 piece(s); specks; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 6047.5 mm² facing away, 21° off the axis.
- **larynx_large / Sweep** - REFUSE: 1 piece(s); specks; seal breached; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.SealBreached. Best other direction leaves 1103.7 mm² facing away, 42° off the axis.
- **larynx_large / Bisector** - REFUSE: cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 1161.2 mm² facing away, 40.9° off the axis.
- **larynx_small / Loft** - REFUSE: seal breached; cutter crosses itself. Apply: refused: Split.SealBreached. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **larynx_small / Sweep** - REFUSE: seal breached; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.SealBreached. Best other direction leaves 249.4 mm² facing away, 10.5° off the axis.
- **larynx_small / Bisector** - REFUSE: cutter crosses itself; cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 800.5 mm² facing away, 25.6° off the axis.
- **nose / Bisector** - REFUSE: cutter crosses itself; cutter not a clean solid. Apply: refused: Split.CutterNotSolid. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **scalp / Bisector** - REFUSE: cutter crosses itself; cutter not a clean solid; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterNotSolid. Best other direction leaves 196.3 mm² facing away, 30.2° off the axis.
- **test_bolus_standard / Sweep** - REFUSE: cutter crosses itself. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 0 mm² facing away, 0.9° off the axis.

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates |
|---|---|---|---|---|
| chin | 637 | 21 / 343 | 2 / 195 | 959 / 453 |
| ear | 342 | 2 / 117 | 3 / 79 | 625 / 562 |
| eye | 186 | 1 / 110 | 1 / 71 | 679 / 446 |
| larynx_large | 5205 | 38 / 673 | 31 / 345 | 3514 / 2293 |
| larynx_small | 1327 | 47 / 586 | 5 / 164 | 1391 / 1936 |
| nose | 231 | 1 / 140 | 0 / 90 | 569 / 673 |
| scalp | 1443 | 66 / 630 | 23 / 197 | 6668 / 2489 |
| test_bolus_standard | 3262 | 10 / 374 | 16 / 979 | 3672 / 1620 |
