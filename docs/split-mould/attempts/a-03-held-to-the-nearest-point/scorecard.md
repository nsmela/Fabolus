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
| chin | Field | 23 (24.9) | 45.7 (52.8) | 80.3 (83.1) | 10.6 (20.6) | line climb 77.3, neither 121.5, seal 1.4 |
| ear | Field | 4.7 (6.4) | 9.7 (21.4) | 59 (59) | 0.4 (0.1) | neither 5.6 |
| eye | Field | 13.9 (11) | 25 (24) | 74.8 (75.5) | 2.2 (1.3) | line climb 18.1, neither 8.5 |
| larynx_large | Field | 34.6 (26.4) | 82.9 (81.2) | 89.2 (89.2) | 37.3 (30.3) | line climb 3222.9, neither 2583.9, seal 41.3 |
| larynx_small | Field | 28.3 (31.2) | 50.4 (67.1) | 83.1 (83.5) | 15.8 (26.3) | neither 344.6, line climb 389.6, seal 29.3 |
| nose | Field | 14.2 (23.4) | 32.9 (53.3) | 57.5 (63.7) | 0.7 (25.2) | neither 4.8 |
| scalp | Field | 28.6 (29.6) | 46.9 (64.9) | 70.5 (80.7) | 11.4 (25.8) | line climb 315.9, neither 214.2, seal 18 |
| test_bolus_standard | Field | 6.4 (14.6) | 12.8 (31.4) | 37.3 (52.4) | 0 (0) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Field | 1.5 / 40.7 / 146 | 1.7 / 48.3 / 70.5 |
| ear | Field | 0.4 / 28.8 / 65.9 | 0.4 / 26.5 / 45.2 |
| eye | Field | 1.2 / 22 / 47.5 | 1.5 / 36.3 / 62.8 |
| larynx_large | Field | 1.3 / 55.7 / 159 | 1.3 / 52.4 / 142.9 |
| larynx_small | Field | 1.3 / 43.2 / 96.2 | 1.6 / 54.8 / 105.9 |
| nose | Field | 1.6 / 33.6 / 54.4 | 1.5 / 32.2 / 56.5 |
| scalp | Field | 0.7 / 43.9 / 111.3 | 0.8 / 48.3 / 93 |
| test_bolus_standard | Field | 0.3 / 9.4 / 33.8 | 0.3 / 9.4 / 33 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | 2 (55.1 / 44.8) | 2 → 2 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.Specks |
| ear | Field | 2 (56.1 / 43.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.7 |
| eye | Field | 2 (51.7 / 48) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51.7 / 48 |
| larynx_large | Field | 2 (59.9 / 40) | 24 → 24 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.Specks |
| larynx_small | Field | 2 (52.6 / 47.2) | 5 → 5 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.Specks |
| nose | Field | 2 (56.7 / 43.2) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.7 / 43.2 |
| scalp | Field | 2 (61.5 / 38.4) | 6 → 6 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.Specks |
| test_bolus_standard | Field | 2 (53 / 46.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53 / 46.9 |

## Height field: where the body is really parted

Every other sweep's flange starts at the traced line, so it parts the body on it. A height field parts the body
where its surface meets the skin, which is the traced line only where the surface was held to it. The rim wall
is the strip between the rim's two creases, about a millimetre wide; the traced line's own figure beside it is
what the test makes of a line known to be in the wall.

| body | slope limit ° | held to the line (within mm) | cell mm | parted along mm (traced mm) | off the traced line: mean / p90 / max mm | % of its length past 1 mm | % past 3 mm | % outside the rim wall (the traced line by the same test) |
|---|---|---|---|---|---|---|---|---|
| chin | 90 | yes (0) | 1 | 328 (292) | 0.2 / 0.61 / 2.3 | 5.1 | 0 | 9.4 (3.5) |
| ear | 90 | yes (0) | 1 | 266 (260) | 0.07 / 0.2 / 1.1 | 0.2 | 0 | 15 (8) |
| eye | 90 | yes (0) | 1 | 182 (175) | 0.14 / 0.36 / 2.4 | 4.6 | 0 | 19 (14.5) |
| larynx_large | 90 | yes (0) | 1 | 1606 (972) | 2.14 / 8.32 / 14.5 | 35 | 23.2 | 15.7 (3.7) |
| larynx_small | 90 | yes (0) | 1 | 785 (499) | 0.44 / 1.32 / 3.7 | 17 | 0.5 | 50.4 (57.8) |
| nose | 90 | yes (0) | 1 | 171 (170) | 0.05 / 0.14 / 0.5 | 0 | 0 | 6.4 (6.2) |
| scalp | 90 | yes (0) | 1 | 521 (500) | 0.08 / 0.14 / 1.7 | 1.8 | 0 | 12 (10.1) |
| test_bolus_standard | 90 | yes (0) | 1 | 416 (415) | 0.02 / 0.06 / 0.4 | 0 | 0 | 14.9 (15.1) |

## Cavity: the body's own skin a half holds the wrong way round

Skin facing down the axis in the half that lifts off up it, or up in the half that comes away down: the cast has
to be flexed out of it whatever the flange does. The last column is the least any height field over this axis
could leave, so the part of the figure that belongs to the body and the axis rather than to the split.

| body | sweep | body skin mm² | held, upper / lower half mm² | % of body | held past 10° mm² | % of body | least possible over this axis mm² (% of body), past 10° mm² (%) |
|---|---|---|---|---|---|---|---|
| chin | Field | 13313 | 163 / 580 | 5.6 | 688 | 5.2 | 13 (0.1), 6 (0) |
| ear | Field | 11035 | 143 / 143 | 2.6 | 101 | 0.9 | 5 (0), 5 (0) |
| eye | Field | 4711 | 125 / 206 | 7 | 203 | 4.3 | 7 (0.1), 0 (0) |
| larynx_large | Field | 44343 | 2292 / 1647 | 8.9 | 3086 | 7 | 892 (2), 580 (1.3) |
| larynx_small | Field | 13617 | 675 / 188 | 6.3 | 512 | 3.8 | 32 (0.2), 7 (0) |
| nose | Field | 5950 | 38 / 106 | 2.4 | 41 | 0.7 | 4 (0.1), 0 (0) |
| scalp | Field | 41998 | 1197 / 1 | 2.9 | 1047 | 2.5 | 14 (0), 0 (0) |
| test_bolus_standard | Field | 32727 | 580 / 613 | 3.6 | 378 | 1.2 | 35 (0.1), 0 (0) |

## Where the verdict and what Apply returns disagree, and why each fails

- **chin / Field** - REFUSE: specks. Apply: refused: Split.Specks. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **larynx_large / Field** - REFUSE: specks. Apply: refused: Split.Specks. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **larynx_small / Field** - REFUSE: specks. Apply: refused: Split.Specks. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **scalp / Field** - REFUSE: specks. Apply: refused: Split.Specks. Best other direction leaves 0 mm² facing away, 0.9° off the axis.

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|
| chin | 406 | - / - | - / - | - / - | 174 / 213 |
| ear | 265 | - / - | - / - | - / - | 101 / 168 |
| eye | 172 | - / - | - / - | - / - | 51 / 147 |
| larynx_large | 7435 | - / - | - / - | - / - | 858 / 1001 |
| larynx_small | 1620 | - / - | - / - | - / - | 331 / 369 |
| nose | 147 | - / - | - / - | - / - | 40 / 128 |
| scalp | 1694 | - / - | - / - | - / - | 1039 / 1578 |
| test_bolus_standard | 1727 | - / - | - / - | - / - | 420 / 491 |
