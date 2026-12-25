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
| chin | Field | 23.2 (24.8) | 40.6 (51.5) | 53.8 (79.8) | 5.4 (19) | line climb 61.1, neither 37, seal 3.1 |
| ear | Field | 4.5 (6.3) | 9.2 (21.2) | 31.4 (38.5) | 0 (0) |  |
| eye | Field | 13.5 (10.8) | 24.7 (23.6) | 50.2 (58.5) | 1.2 (0.7) | line climb 12.6, seal 0.8, neither 2.2 |
| larynx_large | Field | 29.2 (21.6) | 52.6 (54.7) | 68.4 (83.1) | 28.2 (21.3) | line climb 1828.4, neither 2084.5, seal 3.3 |
| larynx_small | Field | 27.7 (30.6) | 44.7 (55.5) | 57.8 (83.1) | 9.7 (24.6) | line climb 240.6, neither 181.4, seal 11.2 |
| nose | Field | 14.1 (23) | 28.6 (53.5) | 45.8 (63.3) | 0.1 (28.3) | neither 0.7 |
| scalp | Field | 30.8 (29.4) | 67 (63) | 87 (87) | 29.1 (26.5) | neither 1097.6, line climb 564, seal 13.1 |
| test_bolus_standard | Field | 6.4 (14.5) | 12.5 (31.3) | 35.5 (49.7) | 0 (0) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Field | 1.5 / 22.8 / 37.4 | 1.6 / 33.3 / 39.3 |
| ear | Field | 0.4 / 14.7 / 19.1 | 0.4 / 15.4 / 27.1 |
| eye | Field | 1.3 / 17.2 / 29 | 1.5 / 25 / 40.2 |
| larynx_large | Field | 0.8 / 16.8 / 44.3 | 0.8 / 18.4 / 50.5 |
| larynx_small | Field | 1.1 / 20.7 / 48.6 | 1.4 / 28.9 / 53.9 |
| nose | Field | 1.6 / 16.7 / 26.6 | 1.7 / 23.8 / 39.9 |
| scalp | Field | 0.8 / 83.3 / 131.7 | 0.8 / 78.3 / 87 |
| test_bolus_standard | Field | 0.3 / 10.1 / 19.6 | 0.3 / 10.2 / 32.4 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | 2 (55.1 / 44.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.1 / 44.8 |
| ear | Field | 2 (56.1 / 43.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.7 |
| eye | Field | 2 (51.8 / 47.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51.8 / 47.9 |
| larynx_large | Field | 2 (61.9 / 38) | 1 → 1 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.Specks |
| larynx_small | Field | 2 (51.9 / 47.9) | 1 → 1 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.Specks |
| nose | Field | 2 (56.7 / 43.2) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.7 / 43.2 |
| scalp | Field | 3 (61.4 / 38.3 / 0.2) | 3 → 3 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.Specks |
| test_bolus_standard | Field | 2 (53 / 46.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53 / 46.9 |

## Height field: where the body is really parted

Every other sweep's flange starts at the traced line, so it parts the body on it. A height field parts the body
where its surface meets the skin, which is the traced line only where the surface was held to it.

| body | slope limit ° | held to the line | cell mm | parted along mm (traced mm) | off the traced line: mean / p90 / max mm | % of its length past 1 mm | % past 3 mm | % outside the rim wall |
|---|---|---|---|---|---|---|---|---|
| chin | 45 | no | 1 | 304 (292) | 0.34 / 0.75 / 3.3 | 6.9 | 1.1 | 9.4 |
| ear | 45 | no | 1 | 265 (260) | 0.11 / 0.26 / 1.1 | 0.1 | 0 | 15 |
| eye | 45 | no | 1 | 177 (175) | 0.19 / 0.52 / 1.4 | 3.7 | 0 | 15.8 |
| larynx_large | 45 | no | 1 | 933 (972) | 2.42 / 8.56 / 20.7 | 35.4 | 21.2 | 20.2 |
| larynx_small | 45 | no | 1 | 530 (499) | 1.74 / 3.49 / 20.3 | 30.1 | 10.6 | 70.2 |
| nose | 45 | no | 1 | 170 (170) | 0.19 / 0.4 / 0.7 | 0 | 0 | 6.4 |
| scalp | 45 | no | 1 | 845 (500) | 8.3 / 26.08 / 52.5 | 50.2 | 41.5 | 46.2 |
| test_bolus_standard | 45 | no | 1 | 415 (415) | 0.07 / 0.17 / 0.4 | 0 | 0 | 14.6 |

## Cavity: the body's own skin a half holds the wrong way round

Skin facing down the axis in the half that lifts off up it, or up in the half that comes away down: the cast has
to be flexed out of it whatever the flange does. The last column is the least any height field over this axis
could leave, so the part of the figure that belongs to the body and the axis rather than to the split.

| body | sweep | body skin mm² | held, upper / lower half mm² | % of body | held past 10° mm² | % of body | least possible over this axis mm² (% of body), past 10° mm² (%) |
|---|---|---|---|---|---|---|---|
| chin | Field | 13313 | 144 / 593 | 5.5 | 682 | 5.1 | 13 (0.1), 6 (0) |
| ear | Field | 11035 | 140 / 145 | 2.6 | 103 | 0.9 | 5 (0), 5 (0) |
| eye | Field | 4711 | 129 / 189 | 6.8 | 190 | 4 | 7 (0.1), 0 (0) |
| larynx_large | Field | 44343 | 2368 / 2241 | 10.4 | 3724 | 8.4 | 892 (2), 580 (1.3) |
| larynx_small | Field | 13617 | 404 / 274 | 5 | 284 | 2.1 | 32 (0.2), 7 (0) |
| nose | Field | 5950 | 22 / 104 | 2.1 | 40 | 0.7 | 4 (0.1), 0 (0) |
| scalp | Field | - | not two halves | - | - | - | 14 (0), 0 (0) |
| test_bolus_standard | Field | 32727 | 580 / 616 | 3.7 | 375 | 1.1 | 35 (0.1), 0 (0) |

## Where the verdict and what Apply returns disagree, and why each fails

- **larynx_large / Field** - REFUSE: specks. Apply: refused: Split.Specks. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **larynx_small / Field** - REFUSE: specks. Apply: refused: Split.Specks. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **scalp / Field** - REFUSE: 3 piece(s); specks. Apply: refused: Split.Specks. Best other direction leaves 0 mm² facing away, 0.9° off the axis.

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|
| chin | 539 | - / - | - / - | - / - | 1314 / 410 |
| ear | 533 | - / - | - / - | - / - | 403 / 352 |
| eye | 251 | - / - | - / - | - / - | 113 / 204 |
| larynx_large | 7437 | - / - | - / - | - / - | 3878 / 1440 |
| larynx_small | 1584 | - / - | - / - | - / - | 1288 / 427 |
| nose | 132 | - / - | - / - | - / - | 111 / 129 |
| scalp | 1420 | - / - | - / - | - / - | 3276 / 796 |
| test_bolus_standard | 2428 | - / - | - / - | - / - | 835 / 668 |
