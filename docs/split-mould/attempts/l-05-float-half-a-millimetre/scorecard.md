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
| chin | 1 / 1 | 151 | 41.7 / 9.8 | 18.2 / 5 | 29.3 | 74 | 0.01 / 0.25 | 0.7 | 0.54 | 0 | 0 | 11.9 | 3 | 0 / 0 / 76 / 15.4 (all loops) |
| ear | 1 / 1 | 137 | 45.2 / 10.1 | 5.5 / 1.9 | 6.7 | 16 | 0.01 / 0.1 | 0 | 0.56 | 0 | 0 | 0 | 0 | 0 / 0 / 16 / 0 (all loops) |
| eye | 1 / 1 | 89 | 40.4 / 11.9 | 28.4 / 6.5 | 16 | 45 | 0.02 / 0.26 | 2.2 | 0.52 | 0 | 0 | 0 | 7.5 | 0 / 0 / 53 / 3.4 (all loops) |
| larynx_large | 2 / 2 | 473 | 42.1 / 9.9 | 21.4 / 3.5 | 106.9 | 85 | 0.02 / 0.46 | 0.8 | 0.33 | 330 | 1 | 179.3 | 14.4 | 323 / 8 / 84 / 184.9 (all loops) |
| ↳ loop 1 | 2 / 2 | 92 | 23.2 / 8.8 | 19.1 / 5.5 | 19.4 | 71 | 0.03 / 0.35 | 5.4 | 0.29 | 0 | 0 | 17.6 |  |  |
| larynx_small | 2 / 2 | 222 | 37.1 / 8.1 | 11.4 / 3.8 | 43.6 | 66 | 0.03 / 0.45 | 0.9 | 0.53 | 0 | 0 | 67.4 | 8.9 | 0 / 0 / 74 / 88.5 (all loops) |
| ↳ loop 1 | 2 / 2 | 148 | 24 / 6.8 | 10.8 / 3.6 | 15.9 | 51 | 0.02 / 0.23 | 0 | 0.72 | 0 | 0 | 4.8 |  |  |
| nose | 1 / 1 | 80 | 24.2 / 8.9 | 15.2 / 4.7 | 14.1 | 41 | 0.02 / 0.09 | 0 | 0.52 | 0 | 0 | 0 | 0 | 0 / 0 / 41 / 0 (all loops) |
| scalp | 1 / 1 | 223 | 34.3 / 5.1 | 6.3 / 2.1 | 67.6 | 49 | 0.01 / 0.05 | 0 | 0.58 | 0 | 0 | 28.1 | 10 | 0 / 0 / 59 / 72.4 (all loops) |
| test_bolus_standard | 1 / 1 | 251 | 23.9 / 4.8 | 6.5 / 2.1 | 12.9 | 23 | 0.01 / 0.06 | 0 | 0.61 | 0 | 0 | 0 | 0 | 0 / 0 / 24 / 0 (all loops) |

## Line consistency: median / max distance from the first trace, mm

| body | run twice | opened again | saved and reopened | turned 30° | turned 60° | turned 90° |
|---|---|---|---|---|---|---|
| chin | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.020 / 0.789 | 0.000 / 0.000 | 0.000 / 0.000 |
| ear | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.052 / 0.295 | 0.038 / 0.383 | 0.000 / 0.000 |
| eye | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.073 / 5.052 | 0.073 / 5.052 | 0.000 / 0.000 |
| larynx_large | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.025 / 0.737 | 0.024 / 0.737 | 0.000 / 0.000 |
| larynx_small | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.051 / 5.207 | 0.001 / 0.094 | 0.000 / 0.000 |
| nose | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.015 / 0.219 | 0.015 / 0.219 | 0.000 / 0.000 |
| scalp | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.002 / 0.005 | 0.000 / 0.001 | 0.000 / 0.000 |
| test_bolus_standard | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.001 | 0.000 / 0.000 | 0.000 / 0.000 |

## Flange flatness (whole flange in brackets)

| body | sweep | median ° | p90 ° | max ° | % area past 45° | steep area by cause, mm² |
|---|---|---|---|---|---|---|
| chin | Loft | 23.2 (18.5) | 37.1 (49) | 79 (79) | 5.1 (11.2) | line climb 79.1, neither 10.7, seal 3.7 |
| chin | Field | 23.3 (25) | 42.8 (51.8) | 72 (83) | 8 (19.8) | line climb 85.9, neither 60.9, seal 4.3 |
| ear | Loft | 4.3 (4.7) | 8.7 (9.8) | 28.3 (28.3) | 0 (0) |  |
| ear | Field | 4.4 (6.4) | 9.1 (21.4) | 44 (51) | 0 (0) |  |
| eye | Loft | 14 (12) | 34.1 (30.1) | 51.6 (80.3) | 1.8 (2.7) | neither 20.7 |
| eye | Field | 13.6 (10.8) | 25.2 (23.8) | 64 (64) | 1.1 (0.6) | line climb 6.2, neither 7.4 |
| larynx_large | Loft | 28.7 (33.5) | 75.9 (82.1) | 90 (90) | 33.7 (39.6) | neither 7499.8, line climb 6807.6, seal 9.7 |
| larynx_large | Field | 32 (24.6) | 68.3 (67.9) | 87.6 (87.6) | 33 (26.6) | line climb 2742.7, neither 2088.1, seal 1.3 |
| larynx_small | Loft | 25.6 (26.4) | 47 (53.4) | 74.9 (89.9) | 11.8 (16.2) | line climb 361.4, neither 166.3, seal 2.1 |
| larynx_small | Field | 27.8 (30.8) | 49.5 (64.1) | 76.8 (77.6) | 15.1 (25.9) | line climb 402.8, neither 289.4, seal 16.9 |
| nose | Loft | 12.9 (12.7) | 30.3 (29.8) | 42.6 (45.8) | 0 (0.2) |  |
| nose | Field | 13.6 (22.7) | 27.5 (52.9) | 43.6 (61.1) | 0 (25.4) |  |
| scalp | Loft | 31.7 (27.7) | 42.3 (42.2) | 49.4 (86.3) | 2.7 (6.4) | line climb 117.2, neither 6.4 |
| scalp | Field | 28.4 (29.5) | 44.1 (64.4) | 70.4 (80) | 9.1 (25.3) | line climb 303.7, neither 115.2, seal 9.9 |
| test_bolus_standard | Loft | 7.7 (7.1) | 14.7 (15.3) | 24.1 (49) | 0 (0.1) |  |
| test_bolus_standard | Field | 6.3 (14.4) | 12.2 (31.3) | 31.5 (47.5) | 0 (0) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Loft | 1.2 / 14.5 / 41.4 | 1.1 / 9.3 / 16.5 |
| chin | Field | 1.6 / 25.5 / 60.4 | 1.8 / 36.2 / 59.9 |
| ear | Loft | 0.5 / 8.4 / 15.4 | 0.3 / 1.5 / 13.7 |
| ear | Field | 0.3 / 18.1 / 36.9 | 0.4 / 16.5 / 34 |
| eye | Loft | 2.2 / 22 / 27.5 | 1.1 / 6 / 6.4 |
| eye | Field | 1.3 / 22.3 / 41.2 | 1.3 / 26.3 / 67.8 |
| larynx_large | Loft | 3.3 / 52.9 / 179.6 | 4.1 / 54.7 / 176.4 |
| larynx_large | Field | 1.1 / 31.1 / 118 | 1.3 / 40.9 / 136 |
| larynx_small | Loft | 1.2 / 12.7 / 42.7 | 1 / 47.6 / 54 |
| larynx_small | Field | 1.2 / 30 / 65 | 1.5 / 45.5 / 106.2 |
| nose | Loft | 2.9 / 14.1 / 15.3 | 1.4 / 3.3 / 3.4 |
| nose | Field | 1.1 / 12.9 / 24 | 1.5 / 23.2 / 39.3 |
| scalp | Loft | 1.1 / 5.5 / 31 | 0.8 / 2.5 / 2.8 |
| scalp | Field | 0.7 / 20.8 / 53.3 | 0.8 / 36.7 / 78.1 |
| test_bolus_standard | Loft | 0.7 / 5.2 / 6.3 | 0.2 / 0.7 / 0.9 |
| test_bolus_standard | Field | 0.3 / 8.7 / 21.8 | 0.3 / 8.8 / 34.1 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | 2 (55.5 / 44.4) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.5 / 44.4 |
| chin | Field | 2 (55.2 / 44.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.2 / 44.8 |
| ear | Loft | 2 (56.1 / 43.7) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.7 |
| ear | Field | 2 (56.1 / 43.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.7 |
| eye | Loft | 2 (53.5 / 46.2) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.5 / 46.2 |
| eye | Field | 2 (51.8 / 47.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51.8 / 47.9 |
| larynx_large | Loft | 1 (99.6) | 40 → 40 | yes | 0 | 3577 | yes | -1.17 | yes | 7171.7 | 8815.3 | fewer than two pieces | REFUSE | refused: Split.CutterCrossesItself |
| larynx_large | Field | 2 (60 / 39.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 60 / 39.9 |
| larynx_small | Loft | 2 (53 / 46.8) | 6 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53 / 46.8 |
| larynx_small | Field | 2 (52.9 / 46.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.9 / 46.9 |
| nose | Loft | 2 (56.7 / 43.1) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.7 / 43.1 |
| nose | Field | 2 (56.7 / 43.2) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.7 / 43.2 |
| scalp | Loft | 2 (62.2 / 37.7) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 62.2 / 37.7 |
| scalp | Field | 2 (61.5 / 38.4) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 61.5 / 38.4 |
| test_bolus_standard | Loft | 2 (52.7 / 47.1) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.7 / 47.1 |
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
| chin | Loft | 2 / 2 (2.1%) | **0.9** (0.86) | **2.9**; 2.7 / 5.0 (2.4) | 27 (2.1) | **0.22**, 2.1 | 0.29, 3.0 | 3 | **0.11**, 0.12 | **1824** (784, 0.49) | 0 | 13; **114** (37) | 29; **0.00** / **0.00** | **8.9**; 0.1, -1.5 | thin for its size, narrow land, noisy line, rough, thin flap, knife edge, wedge, curved line |
| chin | Field | 2 / 2 (2.1%) | **0.7** (0.7) | **3.4**; 3.3 / 5.5 (0.7) | 27 (2) | **0.22**, 2.1 | 0.26, 1.7 | **24** | **0.14**, 0.19 | **2213** (882, 0.38) | 0 | 12; **139** (45) | 26; **0.00** / **0.00** | **8.9**; 1.4, -0.7 | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, knife edge, wedge, curved line |
| ear | Loft | 2 / 2 (2.4%) | **2.4** (2.01) | **2.5**; 2.1 / 4.2 (8.2) | **7** (6.8) | **0.20**, 2.3 | 0.27, 0.8 | 0 | 0.04, 0.04 | **89** (77, 0.46) | 0 | 31; **32** (11) | 3; 0.57 / 0.57 | 1.8; 0.1, 0.2 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge |
| ear | Field | 2 / 2 (2.4%) | **2.4** (2) | **2.5**; 2.1 / 4.3 (8.2) | **7** (6.9) | **0.20**, 2.3 | 0.27, 0.8 | 0 | 0.07, 0.13 | **96** (87, 0.35) | 0 | 31; **42** (15) | 3; 0.55 / 0.56 | 1.8; 0.5, 0.1 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge |
| eye | Loft | 2 / 2 (3.2%) | **2.5** (1.59) | **3.5**; 2.2 / 5.1 (6.9) | **9** (3.7) | **0.27**, 4.0 | 0.32, 1.0 | 3 | 0.07, 0.08 | **224** (88, 0.25) | 0 | 44; **12** (5) | 7; 0.68 / 0.76 | 3.5; 0.1, -0.1 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge |
| eye | Field | 2 / 2 (3.2%) | **2.1** (1.29) | **3.5**; 2.2 / 5.5 (6.9) | **6** (6.3) | **0.27**, 4.0 | 0.31, 0.7 | 3 | **0.12**, 0.17 | **257** (69, 0.63) | 0 | 42; **12** (6) | 0; 0.83 / 0.98 | 3.5; 0.0, -0.6 | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge |
| larynx_large | Loft | 2 / 2 (0.9%) | - | - | - | - | - | - | - | - | - | - | - | - | not measured: 1 piece(s) |
| larynx_large | Field | 2 / 2 (0.9%) | **1.0** (2.32) | **1.3**; 3.0 / 9.0 (0.2) | 33 (1.4) | **0.25**, 3.5 | 0.33, **6.1** | 5 | **0.16**, **0.29** | **1872** (415, 0.33) | 0 | 19; **54** (8) | 22; **0.28** / **0.23** | **21.5**; 0.7, **1.6** | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, wedge, curved line, curved face |
| larynx_small | Loft | 2 / 2 (2.1%) | **2.5** (2.39) | **3.1**; 2.9 / 8.9 (0) | 17 (3.2) | **0.25**, 2.3 | 0.30, **6.8** | 4 | **0.12**, 0.14 | **385** (133, 0.51) | 0 | 19; **27** (7) | 1; 0.83 / 0.94 | **12.2**; 0.0, -1.8 | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, curved line |
| larynx_small | Field | 2 / 2 (2.1%) | **2.3** (2.2) | **3.0**; 2.9 / 7.8 (0) | 17 (3.5) | **0.25**, 2.3 | 0.27, 1.6 | 6 | **0.16**, 0.19 | **395** (125, 0.33) | 0 | 20; **23** (6) | 4; 0.74 / 0.87 | **12.2**; 1.6, -1.6 | thin for its size, narrow land, noisy line, rough, thin flap, knife edge, curved line |
| nose | Loft | 2 / 2 (3.6%) | **3.5** (1.94) | **3.1**; 1.7 / 2.4 (29.8) | **2** (5.6) | **0.21**, 0.6 | 0.23, 0.8 | 0 | 0.05, 0.04 | **40** (28, 0.41) | 0 | 43; **5** (2) | 3; 0.50 / 0.93 | 4.1; 0.1, -0.9 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge |
| nose | Field | 2 / 2 (3.6%) | **3.4** (1.92) | **3.1**; 1.8 / 2.5 (17.9) | **3** (5.4) | **0.21**, 0.6 | 0.23, 0.7 | 0 | 0.07, 0.07 | **35** (15, 0.38) | 0 | 45; 1 (1) | 3; 0.52 / 0.93 | 4.1; 0.0, -1.1 | thin for its size, narrow land, would tip, noisy line, thin flap |
| scalp | Loft | 2 / 2 (1.3%) | **1.3** (1.96) | **1.9**; 2.9 / 6.3 (0) | 14 (2.1) | 0.11, 0.6 | 0.14, 2.3 | **10** | 0.05, 0.09 | **1460** (1151, 0.29) | 0 | 49; 0 (0) | 14; 0.66 / 0.52 | **17.2**; 0.1, -4.0 | thin for its size, narrow land, sharp lip, thin flap, curved line |
| scalp | Field | 2 / 2 (1.3%) | **1.3** (1.97) | **1.8**; 2.7 / 6.5 (0) | 14 (2.1) | 0.11, 0.6 | 0.13, 1.0 | 2 | **0.12**, 0.13 | **760** (462, 0.18) | **1** (2.6) | 9; **17** (3) | 4; 0.77 / 0.58 | **17.2**; 1.1, -4.4 | thin for its size, narrow land, rough, thin flap, hole, knife edge, curved line |
| test_bolus_standard | Loft | 2 / 2 (1.4%) | **1.6** (2.23) | **2.1**; 2.9 / 9.0 (1.9) | **4** (8.1) | 0.13, 0.5 | 0.15, 0.7 | 0 | 0.02, 0.04 | **84** (27, 0.44) | 0 | 40; **5** (1) | 1; 0.81 / 0.93 | 3.8; 0.1, -0.8 | thin for its size, narrow land, would tip, thin flap, knife edge |
| test_bolus_standard | Field | 2 / 2 (1.4%) | **1.6** (2.24) | **2.2**; 3.0 / 9.0 (1.2) | **3** (8.8) | 0.13, 0.5 | 0.14, 0.6 | 0 | 0.04, 0.09 | **68** (46, 0.4) | 0 | 44; **11** (2) | 1; 0.83 / 0.94 | 3.8; 0.2, -1.2 | thin for its size, narrow land, would tip, thin flap, knife edge |

## Height field: where the body is really parted

Every other sweep's flange starts at the traced line, so it parts the body on it. A height field parts the body
where its surface meets the skin, which is the traced line only where the surface was held to it. The rim wall
is the strip between the rim's two creases, about a millimetre wide; the traced line's own figure beside it is
what the test makes of a line known to be in the wall.

| body | slope limit ° | held to the line (within mm) | cell mm | parted along mm (traced mm) | off the traced line: mean / p90 / max mm | % of its length past 1 mm | % past 3 mm | % outside the rim wall (the traced line by the same test) |
|---|---|---|---|---|---|---|---|---|
| chin | 90 | yes (its range in a cell) | 1 | 301 (290) | 0.3 / 0.6 / 1.9 | 2.6 | 0 | 8.7 (10.6) |
| ear | 90 | yes (its range in a cell) | 1 | 265 (257) | 0.24 / 0.52 / 1 | 0.1 | 0 | 15.1 (21.5) |
| eye | 90 | yes (its range in a cell) | 1 | 177 (174) | 0.25 / 0.51 / 0.9 | 0 | 0 | 17.1 (22.7) |
| larynx_large | 90 | yes (its range in a cell) | 1 | 1030 (952) | 0.87 / 3.11 / 6.1 | 21.4 | 10.5 | 5.3 (4.3) |
| larynx_small | 90 | yes (its range in a cell) | 1 | 517 (485) | 0.42 / 0.85 / 2.2 | 5.8 | 0 | 64.2 (63.7) |
| nose | 90 | yes (its range in a cell) | 1 | 170 (168) | 0.29 / 0.49 / 0.9 | 0 | 0 | 6.6 (10.9) |
| scalp | 90 | yes (its range in a cell) | 1 | 504 (500) | 0.2 / 0.39 / 1.3 | 0.5 | 0 | 11.2 (13.1) |
| test_bolus_standard | 90 | yes (its range in a cell) | 1 | 414 (411) | 0.17 / 0.4 / 0.8 | 0 | 0 | 14.4 (14.5) |

## Height field: the axis it is built on, and the line along it

A height field through the line is at least as steep as the line climbs, and cannot follow two stretches of
line that lie one over the other. Both are the line seen along the axis, so this is the floor under the sweep.

| body | axis chosen for | off the line's fitted normal ° | footprint crossings (one loop over another) | line past 45° mm | steepest climb ° | height range mm | least skin held wrong over this axis, % of body |
|---|---|---|---|---|---|---|---|
| chin | the line's plane | 0 | 0 (0) | 15.4 | 75.7 | 29.8 | 0.1 |
| ear | the line's plane | 0 | 0 (0) | 0 | 16 | 6.7 | 0 |
| eye | the line's plane | 0 | 0 (0) | 3.4 | 52.5 | 12.5 | 0 |
| larynx_large | the line's plane | 0 | 8 (0) | 184.9 | 83.9 | 85.1 | 1.9 |
| larynx_small | the line's plane | 0 | 0 (0) | 88.5 | 73.6 | 42.9 | 0.2 |
| nose | the line's plane | 0 | 0 (0) | 0 | 41.2 | 14.1 | 0.1 |
| scalp | the line's plane | 0 | 0 (0) | 72.4 | 58.6 | 54.5 | 0 |
| test_bolus_standard | the line's plane | 0 | 0 (0) | 0 | 23.5 | 12.9 | 0.1 |

## Cavity: the body's own skin a half holds the wrong way round

Skin facing down the axis in the half that lifts off up it, or up in the half that comes away down: the cast has
to be flexed out of it whatever the flange does. The last column is the least any height field over this axis
could leave, so the part of the figure that belongs to the body and the axis rather than to the split.

| body | sweep | body skin mm² | held, upper / lower half mm² | % of body | held past 10° mm² | % of body | least possible over this axis mm² (% of body), past 10° mm² (%) |
|---|---|---|---|---|---|---|---|
| chin | Loft | 13313 | 167 / 600 | 5.8 | 718 | 5.4 | 2 (0), 2 (0) |
| chin | Field | 13313 | 173 / 609 | 5.9 | 726 | 5.5 | 2 (0), 2 (0) |
| ear | Loft | 11035 | 142 / 146 | 2.6 | 98 | 0.9 | 5 (0), 5 (0) |
| ear | Field | 11035 | 142 / 145 | 2.6 | 102 | 0.9 | 5 (0), 5 (0) |
| eye | Loft | 4711 | 121 / 179 | 6.4 | 176 | 3.7 | 8 (0.2), 0 (0) |
| eye | Field | 4711 | 138 / 194 | 7 | 206 | 4.4 | 8 (0.2), 0 (0) |
| larynx_large | Loft | - | not two halves | - | - | - | 726 (1.6), 268 (0.6) |
| larynx_large | Field | 44343 | 2286 / 1725 | 9 | 3204 | 7.2 | 726 (1.6), 268 (0.6) |
| larynx_small | Loft | 13617 | 439 / 206 | 4.7 | 373 | 2.7 | 41 (0.3), 12 (0.1) |
| larynx_small | Field | 13617 | 714 / 167 | 6.5 | 530 | 3.9 | 41 (0.3), 12 (0.1) |
| nose | Loft | 5950 | 39 / 107 | 2.5 | 38 | 0.6 | 4 (0.1), 0 (0) |
| nose | Field | 5950 | 27 / 108 | 2.3 | 41 | 0.7 | 4 (0.1), 0 (0) |
| scalp | Loft | 41998 | 1234 / 1 | 2.9 | 1116 | 2.7 | 11 (0), 0 (0) |
| scalp | Field | 41998 | 1153 / 1 | 2.7 | 1004 | 2.4 | 11 (0), 0 (0) |
| test_bolus_standard | Loft | 32727 | 587 / 617 | 3.7 | 385 | 1.2 | 39 (0.1), 0 (0) |
| test_bolus_standard | Field | 32727 | 587 / 635 | 3.7 | 399 | 1.2 | 39 (0.1), 0 (0) |

## Where the verdict and what Apply returns disagree, and why each fails

- **larynx_large / Loft** - REFUSE: 1 piece(s); specks; cutter crosses itself; volume not conserved; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 5908.3 mm² facing away, 23.1° off the axis.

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
| chin | 0 | 290 | 0.218 / 0.52 / 0.88 | (28.2, -12.8, -35.3) | 6 (2.1) | 48 | 312 | 8.9 / 16 |
| ear | 0 | 257 | 0.202 / 0.39 / 0.93 | (0.8, 28.6, 0.7) | 6 (2.3) | 126 | 321 | 1.8 / 4.1 |
| eye | 0 | 174 | 0.270 / 0.55 / 1.03 | (23.5, -6, -11.9) | 7 (4) | 83 | 427 | 3.5 / 7.2 |
| larynx_large | 0 | 843 | 0.240 / 0.53 / 1 | (46.6, -0.7, 24.8) | 25 (3) | 109 | 373 |  |
| ↳ | 1 | 110 | 0.336 / 0.63 / 0.84 | (17.8, -7, -46.3) | 8 (7.3) | 137 | 565 |  |
| ↳ | all | 952 | 0.253 / 0.54 / 1 | (46.6, -0.7, 24.8) | 33 (3.5) | 112 | 395 | 21.5 / 42.3 |
| larynx_small | 0 | 334 | 0.229 / 0.4 / 1.03 | (-32.8, -4.2, -6.9) | 5 (1.5) | 84 | 385 |  |
| ↳ | 1 | 151 | 0.282 / 0.51 / 0.71 | (4.6, 9, -23.7) | 6 (4) | 142 | 516 |  |
| ↳ | all | 485 | 0.247 / 0.43 / 1.03 | (-32.8, -4.2, -6.9) | 11 (2.3) | 102 | 426 | 12.2 / 26.4 |
| nose | 0 | 168 | 0.209 / 0.36 / 0.51 | (-19.9, 5.8, 13.3) | 1 (0.6) | 44 | 360 | 4.1 / 7.5 |
| scalp | 0 | 500 | 0.107 / 0.14 / 0.73 | (73.4, -54.6, -23.6) | 3 (0.6) | 8 | 114 | 17.2 / 33.4 |
| test_bolus_standard | 0 | 411 | 0.127 / 0.25 / 0.52 | (32.3, 4.4, 59.3) | 2 (0.5) | 54 | 211 | 3.8 / 7.8 |

### The line as cut: the edge where the mating face meets the cavity

| body | sweep | half | length mm (pieces) | fragments (mm) | wobble RMS / p95 / max mm | sharp turns per 100 mm | zigzag ° per 100 mm | off the traced line: mean / max mm | furthest off at | lip angle: p10 / median ° | % of edge with a lip under 30° / 45° |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 304 (1) | 0 (0) | 0.291 / 0.72 / 1.4 | 3.6 | 244 | 0.29 / 2.9 | (46.1, 17.2, -20.4) | 78 / 106 | 1 / 2 |
| chin | Loft | lower | 304 (1) | 0 (0) | 0.292 / 0.72 / 1.3 | 3.9 | 238 | 0.27 / 3 | (46.1, 17, -20.4) | 61 / 76 | 3 / 4 |
| chin | Field | upper | 297 (1) | 0 (0) | 0.259 / 0.67 / 1.33 | 3.7 | 221 | 0.33 / 1.6 | (-44.5, 17.1, -20.3) | 32 / 144 | 7 / 18 |
| chin | Field | lower | 297 (1) | 0 (0) | 0.259 / 0.65 / 1.35 | 5.1 | 218 | 0.3 / 1.7 | (-44.5, 17.1, -20.3) | 26 / 37 | 24 / 62 |
| ear | Loft | upper | 230 (1) | 0 (0) | 0.267 / 0.56 / 1.06 | 7.8 | 323 | 0.27 / 0.8 | (-1.8, -20.7, -36.1) | 72 / 87 | 0 / 0 |
| ear | Loft | lower | 230 (1) | 0 (0) | 0.267 / 0.58 / 1.01 | 7.8 | 324 | 0.27 / 0.7 | (-1.7, -20.4, -36.3) | 81 / 95 | 0 / 0 |
| ear | Field | upper | 230 (1) | 0 (0) | 0.270 / 0.56 / 1.04 | 8.7 | 340 | 0.28 / 0.8 | (-1.8, -20.4, -36.3) | 77 / 91 | 0 / 0 |
| ear | Field | lower | 230 (1) | 0 (0) | 0.269 / 0.57 / 1.03 | 9.1 | 340 | 0.29 / 0.8 | (-1.7, -20.4, -36.3) | 71 / 90 | 0 / 0 |
| eye | Loft | upper | 172 (1) | 0 (0) | 0.298 / 0.65 / 0.91 | 6.4 | 156 | 0.26 / 0.9 | (14, -0.3, -21.6) | 75 / 92 | 3 / 4 |
| eye | Loft | lower | 172 (1) | 0 (0) | 0.321 / 0.69 / 1.4 | 5.2 | 164 | 0.25 / 1 | (-15.2, -3, 18.1) | 72 / 89 | 0 / 1 |
| eye | Field | upper | 171 (1) | 0 (0) | 0.304 / 0.67 / 1 | 6.5 | 172 | 0.28 / 0.7 | (22.9, -6.1, -11.1) | 68 / 100 | 3 / 7 |
| eye | Field | lower | 171 (1) | 0 (0) | 0.308 / 0.67 / 1.13 | 6.4 | 169 | 0.27 / 0.7 | (22.8, -6.2, -11.1) | 57 / 81 | 0 / 2 |
| larynx_large | Field | upper | 985 (7) | 6 (12) | 0.334 / 0.67 / 1.4 | 9.7 | 389 | 0.88 / 6.1 | (46.3, -29.3, 39.8) | 41 / 84 | 5 / 15 |
| larynx_large | Field | lower | 984 (6) | 3 (11) | 0.333 / 0.67 / 1.47 | 10.5 | 391 | 0.88 / 6 | (46.4, -29.2, 39.9) | 57 / 99 | 1 / 3 |
| larynx_small | Loft | upper | 493 (4) | 1 (2) | 0.267 / 0.49 / 1.25 | 6.3 | 315 | 0.69 / 6.8 | (-35.9, -0.2, 2.5) | 46 / 88 | 4 / 10 |
| larynx_small | Loft | lower | 498 (4) | 6 (37) | 0.300 / 0.52 / 1.7 | 6.4 | 301 | 0.68 / 6.8 | (-36, -0.2, 2.5) | 59 / 97 | 0 / 1 |
| larynx_small | Field | upper | 482 (5) | 3 (2) | 0.274 / 0.5 / 1.12 | 7.1 | 257 | 0.41 / 1.6 | (35.4, -28.7, -11.8) | 42 / 86 | 6 / 11 |
| larynx_small | Field | lower | 483 (5) | 1 (0) | 0.272 / 0.5 / 1.07 | 7.5 | 253 | 0.4 / 1.6 | (35.3, -28.7, -11.9) | 49 / 97 | 0 / 8 |
| nose | Loft | upper | 161 (2) | 0 (0) | 0.230 / 0.46 / 0.65 | 6.8 | 97 | 0.23 / 0.8 | (-3, 9.2, -23.1) | 73 / 84 | 0 / 0 |
| nose | Loft | lower | 163 (2) | 0 (0) | 0.222 / 0.42 / 0.6 | 6.7 | 99 | 0.24 / 0.8 | (-3.1, 9.1, -23.1) | 85 / 97 | 0 / 0 |
| nose | Field | upper | 161 (2) | 0 (0) | 0.233 / 0.48 / 0.62 | 6.9 | 116 | 0.32 / 0.7 | (-3.5, 9.4, -22.8) | 86 / 96 | 0 / 0 |
| nose | Field | lower | 160 (2) | 0 (0) | 0.232 / 0.47 / 0.61 | 6.2 | 116 | 0.31 / 0.7 | (-3.5, 9.3, -22.8) | 76 / 86 | 0 / 0 |
| scalp | Loft | upper | 509 (1) | 0 (0) | 0.142 / 0.16 / 1.28 | 0.8 | 115 | 0.14 / 2.3 | (-75.1, -54.2, -24.9) | 30 / 77 | 10 / 16 |
| scalp | Loft | lower | 516 (1) | 0 (0) | 0.144 / 0.14 / 1.41 | 0.8 | 175 | 0.14 / 2.3 | (-75.1, -54.3, -24.8) | 92 / 103 | 0 / 0 |
| scalp | Field | upper | 503 (1) | 0 (0) | 0.127 / 0.16 / 1.02 | 0.4 | 106 | 0.22 / 1 | (74.4, -54.6, -25) | 35 / 44 | 2 / 52 |
| scalp | Field | lower | 503 (1) | 0 (0) | 0.127 / 0.16 / 0.99 | 0.4 | 112 | 0.2 / 0.7 | (74.1, -54.4, -25.2) | 118 / 139 | 0 / 0 |
| test_bolus_standard | Loft | upper | 390 (2) | 1 (9) | 0.145 / 0.31 / 0.5 | 1.8 | 142 | 0.15 / 0.6 | (-56.3, 11.3, -29.1) | 67 / 79 | 0 / 1 |
| test_bolus_standard | Loft | lower | 383 (2) | 3 (19) | 0.145 / 0.31 / 0.51 | 1.8 | 144 | 0.17 / 0.7 | (-56.4, 11.2, -28.6) | 89 / 103 | 0 / 0 |
| test_bolus_standard | Field | upper | 390 (2) | 1 (9) | 0.143 / 0.3 / 0.45 | 1.5 | 152 | 0.17 / 0.6 | (61, 11.7, 14.5) | 78 / 92 | 0 / 0 |
| test_bolus_standard | Field | lower | 390 (3) | 2 (9) | 0.142 / 0.3 / 0.47 | 1.8 | 145 | 0.16 / 0.6 | (-64, 13, -3.9) | 75 / 88 | 0 / 1 |

### Mating face roughness

| body | sweep | half | mating face mm² | RMS / p99 / max mm | along the axis: RMS / p99 mm | roughest 2 mm patch RMS mm | at | % not measured |
|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 1817 | 0.023 / 0.11 / 0.32 | 0.029 / 0.13 | 0.12 | (-43.4, 17.6, -17.9) | 0 |
| chin | Loft | lower | 1816 | 0.021 / 0.1 / 0.4 | 0.027 / 0.13 | 0.12 | (43.2, 17.5, -20.1) | 0 |
| chin | Field | upper | 1862 | 0.035 / 0.14 / 0.48 | 0.042 / 0.17 | 0.19 | (-24.5, -15.3, -28.2) | 0 |
| chin | Field | lower | 1843 | 0.034 / 0.13 / 0.71 | 0.041 / 0.17 | 0.17 | (-24.3, -15.5, -28.1) | 0 |
| ear | Loft | upper | 1476 | 0.007 / 0.04 / 0.09 | 0.008 / 0.04 | 0.04 | (0.2, 31.4, -0.9) | 0 |
| ear | Loft | lower | 1469 | 0.007 / 0.03 / 0.09 | 0.008 / 0.04 | 0.04 | (0.3, 31.3, -0.9) | 0 |
| ear | Field | upper | 1493 | 0.016 / 0.07 / 0.37 | 0.017 / 0.07 | 0.11 | (0.2, 32.4, -1.4) | 0 |
| ear | Field | lower | 1485 | 0.017 / 0.07 / 0.43 | 0.018 / 0.07 | 0.13 | (0.4, 32.1, -1.1) | 0 |
| eye | Loft | upper | 1203 | 0.016 / 0.07 / 0.26 | 0.017 / 0.08 | 0.08 | (24.4, -6.1, -11.6) | 0 |
| eye | Loft | lower | 1200 | 0.015 / 0.07 / 0.24 | 0.017 / 0.08 | 0.08 | (23, -5.8, -11) | 0 |
| eye | Field | upper | 1252 | 0.027 / 0.12 / 0.52 | 0.030 / 0.13 | 0.17 | (11.6, 2, -22.7) | 0 |
| eye | Field | lower | 1250 | 0.027 / 0.11 / 0.38 | 0.030 / 0.13 | 0.16 | (11.7, 1.8, -22.7) | 0 |
| larynx_large | Field | upper | 14721 | 0.034 / 0.16 / 0.8 | 0.154 / 0.61 | 0.29 | (-48.5, -18.4, 46.1) | 0 |
| larynx_large | Field | lower | 14738 | 0.034 / 0.16 / 0.71 | 0.153 / 0.62 | 0.27 | (-48.4, -18.4, 45.7) | 0 |
| larynx_small | Loft | upper | 4346 | 0.025 / 0.12 / 0.38 | 0.031 / 0.13 | 0.14 | (5.2, 10.1, -24.3) | 0 |
| larynx_small | Loft | lower | 4360 | 0.024 / 0.11 / 0.38 | 0.030 / 0.13 | 0.13 | (5.3, 10.2, -24.6) | 0 |
| larynx_small | Field | upper | 4627 | 0.035 / 0.16 / 0.53 | 0.051 / 0.24 | 0.19 | (25.2, 11.9, -45) | 0 |
| larynx_small | Field | lower | 4639 | 0.034 / 0.16 / 0.61 | 0.051 / 0.23 | 0.18 | (25.2, 11.9, -45) | 0 |
| nose | Loft | upper | 726 | 0.012 / 0.04 / 0.1 | 0.013 / 0.05 | 0.04 | (-4.2, 9.1, -22.7) | 0 |
| nose | Loft | lower | 725 | 0.012 / 0.05 / 0.1 | 0.013 / 0.05 | 0.04 | (-4.2, 9.1, -22.8) | 0 |
| nose | Field | upper | 735 | 0.018 / 0.07 / 0.26 | 0.019 / 0.07 | 0.07 | (9.6, 11.1, -28.2) | 0 |
| nose | Field | lower | 734 | 0.018 / 0.07 / 0.25 | 0.019 / 0.07 | 0.07 | (9.7, 11.3, -25.4) | 0 |
| scalp | Loft | upper | 4563 | 0.008 / 0.03 / 0.48 | 0.011 / 0.04 | 0.08 | (73, -50.3, -28.3) | 0 |
| scalp | Loft | lower | 4627 | 0.010 / 0.05 / 0.42 | 0.013 / 0.06 | 0.09 | (73.2, -53, -26.5) | 0 |
| scalp | Field | upper | 4597 | 0.026 / 0.12 / 0.38 | 0.034 / 0.15 | 0.13 | (75.2, -55.2, -26) | 0 |
| scalp | Field | lower | 4654 | 0.026 / 0.12 / 0.36 | 0.034 / 0.16 | 0.12 | (-73.2, -54.7, -24.9) | 0 |
| test_bolus_standard | Loft | upper | 5683 | 0.004 / 0.02 / 0.15 | 0.004 / 0.02 | 0.04 | (-56.7, 11.5, -28.3) | 0 |
| test_bolus_standard | Loft | lower | 5679 | 0.004 / 0.02 / 0.11 | 0.005 / 0.02 | 0.04 | (-56.7, 11.3, -28.4) | 0 |
| test_bolus_standard | Field | upper | 5638 | 0.008 / 0.04 / 0.25 | 0.008 / 0.04 | 0.09 | (-61.4, 14.7, -14.2) | 0 |
| test_bolus_standard | Field | lower | 5631 | 0.008 / 0.04 / 0.26 | 0.008 / 0.04 | 0.08 | (-61.4, 14.6, -14.3) | 0 |

### Thin parts

The uncut mould's own row comes first for each body: what was thin before the split.

| body | sweep | half | skin mm² | under 1 mm: mm² (%) | of it made by the cut: mm² (%) | that against cavity / outer wall / channel / more mating face mm² | under 2 mm: mm² (%) | of it made by the cut: mm² (%) | patches the cut made | largest: mm², median mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | uncut mould | - | 36075 | 4.4 (0.01) | - | - | 820 (2.27) | - | - | - | - |
| chin | Loft | upper | 17952 | 883 (4.92) | 883 (4.92) | 88 / 795 / 0 / 0 | 2055.8 (11.45) | 1964.1 (10.94) | 3 | 784.2, 0.49 | (-1.2, 16.8, 35.8) |
| chin | Loft | lower | 21665 | 945.4 (4.36) | 941 (4.34) | 680 / 261 / 0 / 0 | 1692.6 (7.81) | 1287.1 (5.94) | 5 | 544.1, 0.32 | (17.1, 15.1, 27.8) |
| chin | Field | upper | 17570 | 1026.2 (5.84) | 1026.2 (5.84) | 139 / 887 / 0 / 0 | 2132.7 (12.14) | 2081.5 (11.85) | 3 | 882.1, 0.38 | (-8, 16.9, 33.3) |
| chin | Field | lower | 22095 | 1191.4 (5.39) | 1187 (5.37) | 512 / 675 / 0 / 0 | 2189.8 (9.91) | 1792.8 (8.11) | 5 | 562.7, 0.33 | (-0.9, -17.5, -27) |
| ear | uncut mould | - | 27305 | 0 (0) | - | - | 585.3 (2.14) | - | - | - | - |
| ear | Loft | upper | 15025 | 11 (0.07) | 11 (0.07) | 1 / 11 / 0 / 0 | 160.6 (1.07) | 34.5 (0.23) | 1 | 10.5, 0.42 | (-5.2, 37.8, -25.1) |
| ear | Loft | lower | 15168 | 78 (0.51) | 78 (0.51) | 1 / 77 / 0 / 0 | 670 (4.42) | 208.6 (1.37) | 1 | 77.3, 0.46 | (3, 33, 23.1) |
| ear | Field | upper | 15038 | 7.9 (0.05) | 7.9 (0.05) | 1 / 7 / 0 / 0 | 177.3 (1.18) | 50.3 (0.33) | 1 | 6.3, 0.2 | (-4.7, 38.2, -25.8) |
| ear | Field | lower | 15189 | 87.6 (0.58) | 87.6 (0.58) | 1 / 87 / 0 / 0 | 702.1 (4.62) | 226.7 (1.49) | 1 | 87.1, 0.35 | (2.9, 33.4, 24.1) |
| eye | uncut mould | - | 13925 | 141.6 (1.02) | - | - | 638.8 (4.59) | - | - | - | - |
| eye | Loft | upper | 7978 | 277.1 (3.47) | 136.6 (1.71) | 88 / 48 / 0 / 0 | 569.8 (7.14) | 260.9 (3.27) | 4 | 88.3, 0.25 | (17.3, -3.6, -18.4) |
| eye | Loft | lower | 8302 | 87.9 (1.06) | 87 (1.05) | 35 / 53 / 0 / 0 | 469.7 (5.66) | 180.6 (2.18) | 4 | 52.5, 0.45 | (21, -10.6, 14.2) |
| eye | Field | upper | 7813 | 288.2 (3.69) | 166.1 (2.13) | 50 / 83 / 33 / 0 | 634.7 (8.12) | 331.4 (4.24) | 3 | 69.4, 0.63 | (-14.4, -0.5, 29.5) |
| eye | Field | lower | 8565 | 91.8 (1.07) | 90.8 (1.06) | 22 / 41 / 28 / 0 | 491.4 (5.74) | 203.1 (2.37) | 7 | 40, 0.32 | (23.1, -8.8, 5.6) |
| larynx_large | uncut mould | - | 135742 | 0 (0) | - | - | 344.9 (0.25) | - | - | - | - |
| larynx_large | Field | upper | 82340 | 963.7 (1.17) | 963.7 (1.17) | 651 / 205 / 103 / 5 | 2793.6 (3.39) | 2577.7 (3.13) | 26 | 414.9, 0.33 | (18.8, -24.6, -7.8) |
| larynx_large | Field | lower | 82681 | 907.9 (1.1) | 907.9 (1.1) | 145 / 738 / 24 / 2 | 1893.1 (2.29) | 1778.6 (2.15) | 21 | 263.3, 0.26 | (-98.4, -12.5, -56.2) |
| larynx_small | uncut mould | - | 43450 | 1.3 (0) | - | - | 392.1 (0.9) | - | - | - | - |
| larynx_small | Loft | upper | 25424 | 160.1 (0.63) | 159.5 (0.63) | 109 / 50 / 0 / 0 | 487.1 (1.92) | 273.5 (1.08) | 9 | 40.1, 0.04 | (42.1, -0.6, 19.8) |
| larynx_small | Loft | lower | 26618 | 226.3 (0.85) | 225.1 (0.85) | 65 / 135 / 25 / 0 | 645.1 (2.42) | 465.9 (1.75) | 8 | 133, 0.51 | (14.6, 5.4, -15.2) |
| larynx_small | Field | upper | 26059 | 240.8 (0.92) | 240.3 (0.92) | 197 / 37 / 7 / 0 | 900.1 (3.45) | 603.4 (2.32) | 13 | 124.9, 0.33 | (-31, -4.3, 6.6) |
| larynx_small | Field | lower | 26570 | 155.1 (0.58) | 154.2 (0.58) | 43 / 99 / 12 / 0 | 743.5 (2.8) | 643.5 (2.42) | 6 | 60.3, 0.34 | (-37.7, -8.5, 3.8) |
| nose | uncut mould | - | 15505 | 18.1 (0.12) | - | - | 715.2 (4.61) | - | - | - | - |
| nose | Loft | upper | 7169 | 57.6 (0.8) | 39.5 (0.55) | 0 / 40 / 0 / 0 | 238.2 (3.32) | 93.8 (1.31) | 2 | 28.2, 0.41 | (21.8, 10.8, 22.2) |
| nose | Loft | lower | 9748 | 0 (0) | 0 (0) | 0 / 0 / 0 / 0 | 529.4 (5.43) | 0.2 (0) | 0 | - | - |
| nose | Field | upper | 7157 | 31.8 (0.45) | 13.7 (0.19) | 0 / 13 / 0 / 0 | 187.9 (2.62) | 54.9 (0.77) | 2 | 8, 0.57 | (-21.5, 6.6, 21.9) |
| nose | Field | lower | 9781 | 21.1 (0.22) | 21.1 (0.22) | 0 / 21 / 0 / 0 | 589.7 (6.03) | 39.5 (0.4) | 2 | 14.6, 0.38 | (22.3, 2.3, 0.2) |
| scalp | uncut mould | - | 107356 | 1.4 (0) | - | - | 2616.3 (2.44) | - | - | - | - |
| scalp | Loft | upper | 58111 | 1421.3 (2.45) | 1419.9 (2.44) | 1165 / 255 / 0 / 0 | 4427.3 (7.62) | 1881.4 (3.24) | 6 | 1151, 0.29 | (2.2, 2, -59.5) |
| scalp | Loft | lower | 58319 | 40.4 (0.07) | 40.4 (0.07) | 0 / 40 / 0 / 0 | 374.4 (0.64) | 334 (0.57) | 4 | 20.3, 0.36 | (-76.5, -54.3, -24.7) |
| scalp | Field | upper | 58804 | 687.4 (1.17) | 686.8 (1.17) | 566 / 121 / 0 / 0 | 3890 (6.62) | 1191.7 (2.03) | 13 | 461.7, 0.18 | (0.2, -5.8, 59.1) |
| scalp | Field | lower | 57687 | 73.5 (0.13) | 73.5 (0.13) | 0 / 74 / 0 / 0 | 384.2 (0.67) | 346.4 (0.6) | 2 | 41.8, 0.2 | (76.6, -54.4, -22.5) |
| test_bolus_standard | uncut mould | - | 83284 | 0 (0) | - | - | 940.4 (1.13) | - | - | - | - |
| test_bolus_standard | Loft | upper | 44647 | 32.3 (0.07) | 32.3 (0.07) | 5 / 27 / 0 / 0 | 413.6 (0.93) | 106.6 (0.24) | 2 | 26.5, 0.44 | (-65.6, 14.7, -14.8) |
| test_bolus_standard | Loft | lower | 49898 | 51.2 (0.1) | 51.2 (0.1) | 4 / 47 / 0 / 0 | 820.2 (1.64) | 164.2 (0.33) | 4 | 26.1, 0.56 | (64.2, 4.7, -56.1) |
| test_bolus_standard | Field | upper | 44544 | 14.2 (0.03) | 14.2 (0.03) | 0 / 14 / 0 / 0 | 397.4 (0.89) | 88.8 (0.2) | 1 | 13.3, 0.57 | (-66, 14, -12.8) |
| test_bolus_standard | Field | lower | 49908 | 54 (0.11) | 54 (0.11) | 6 / 49 / 0 / 0 | 758.6 (1.52) | 151.7 (0.3) | 3 | 46.4, 0.4 | (63.5, 3.9, -57.3) |

### Land: from the traced line to the outer wall, across the mating face

| body | sweep | half | least mm | at | p10 mm | median mm | % of line under 1 mm | % under 2 mm | % enclosed | % off the face |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 1.81 | (25.5, -14.9, -33.1) | 2.9 | 5 | 0 | 2.1 | 0 | 0 |
| chin | Loft | lower | 1.76 | (25.5, -14.9, -33.1) | 2.7 | 5.1 | 0 | 2.4 | 0 | 0 |
| chin | Field | upper | 2.02 | (-22.4, -14.8, -27.6) | 3.3 | 5.6 | 0 | 0 | 0 | 0 |
| chin | Field | lower | 1.93 | (-23.1, -14.1, -27.4) | 3.4 | 5.5 | 0 | 0.7 | 0 | 0 |
| ear | Loft | upper | 1.46 | (-4.4, -37.1, 6.6) | 2.1 | 4.2 | 0 | 7.8 | 0 | 9.3 |
| ear | Loft | lower | 1.45 | (-4.4, -37.1, 6.6) | 2.1 | 4.2 | 0 | 8.2 | 0 | 9.3 |
| ear | Field | upper | 1.45 | (-4.4, -37.1, 6.6) | 2.1 | 4.3 | 0 | 8.2 | 0 | 9.3 |
| ear | Field | lower | 1.44 | (-4.4, -37.1, 6.6) | 2.1 | 4.3 | 0 | 7.8 | 0 | 9.3 |
| eye | Loft | upper | 0.94 | (23.6, -6.1, -10.9) | 2.2 | 5.1 | 0.6 | 6.9 | 0 | 0 |
| eye | Loft | lower | 0.92 | (23.6, -6.1, -10.9) | 2.2 | 5.1 | 1.1 | 6.9 | 0 | 0 |
| eye | Field | upper | 0.94 | (23.6, -6.1, -10.9) | 2.2 | 5.6 | 0.6 | 6.9 | 0 | 0 |
| eye | Field | lower | 0.92 | (23.6, -6.1, -10.9) | 2.2 | 5.5 | 1.1 | 6.9 | 0 | 0 |
| larynx_large | Field | upper | 2.01 | (114.2, 3.1, -43.8) | 3 | 9 | 0 | 0 | 11.6 | 7.9 |
| larynx_large | Field | lower | 1.95 | (114.2, 3.1, -43.8) | 3 | 9 | 0 | 0.2 | 11.6 | 7.9 |
| larynx_small | Loft | upper | 2.35 | (16.2, 18.1, -45.5) | 2.9 | 8.9 | 0 | 0 | 0 | 4.5 |
| larynx_small | Loft | lower | 2.33 | (16.2, 18.1, -45.5) | 2.9 | 9.1 | 0 | 0 | 4.7 | 4.3 |
| larynx_small | Field | upper | 2.43 | (-3, 16.5, 45) | 2.9 | 7.8 | 0 | 0 | 31.3 | 0 |
| larynx_small | Field | lower | 2.44 | (-3, 16.5, 45) | 2.9 | 7.8 | 0 | 0 | 31.1 | 0 |
| nose | Loft | upper | 1.63 | (4.8, 11.3, -26.6) | 1.7 | 2.4 | 0 | 29.8 | 0 | 0 |
| nose | Loft | lower | 1.64 | (4.8, 11.3, -26.6) | 1.8 | 2.4 | 0 | 29.8 | 0 | 0 |
| nose | Field | upper | 1.57 | (20.9, 8.1, 16.5) | 1.8 | 2.5 | 0 | 17.9 | 0 | 0 |
| nose | Field | lower | 1.57 | (20.9, 8.1, 16.5) | 1.8 | 2.5 | 0 | 17.9 | 0 | 0 |
| scalp | Loft | upper | 2.14 | (8.4, 1.8, -59.5) | 2.9 | 6.3 | 0 | 0 | 0 | 0 |
| scalp | Loft | lower | 2.11 | (8.4, 1.8, -59.5) | 2.9 | 6.4 | 0 | 0 | 0 | 0 |
| scalp | Field | upper | 2.06 | (8.4, 1.8, -59.5) | 2.7 | 6.5 | 0 | 0 | 0 | 0 |
| scalp | Field | lower | 2.06 | (8.4, 1.8, -59.5) | 2.7 | 6.5 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Loft | upper | 1.77 | (-65.1, 12.6, -0.8) | 2.9 | 9 | 0 | 1.9 | 0 | 0 |
| test_bolus_standard | Loft | lower | 1.78 | (-65.1, 12.4, 0.2) | 2.9 | 9 | 0 | 1.7 | 0.2 | 0 |
| test_bolus_standard | Field | upper | 1.79 | (-65.1, 12.4, 0.2) | 3 | 9 | 0 | 1.2 | 0 | 0 |
| test_bolus_standard | Field | lower | 1.8 | (-65.1, 12.4, 0.2) | 3 | 9 | 0 | 1.2 | 0 | 0 |

### Thin for its size: each half's thinnest section against its own longest side

| body | sweep | half | half, mm | longest side mm | thinnest section mm | % of the longest side | at | that stretch mm² | half the wall is under mm | % of the longest side | land p10 mm | % of the longest side |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 95 × 36.8 × 75.6 | 95 | 0.86 | 0.9 | (-1.2, 16.8, 35.8) | 679 | 16.96 | 17.8 | 2.9 | 3 |
| chin | Loft | lower | 95 × 36.8 × 76.2 | 95 | 1.06 | 1.1 | (-11.3, 14.9, 29.7) | 555 | 8.12 | 8.5 | 2.7 | 2.9 |
| chin | Field | upper | 95 × 36.8 × 74.7 | 95 | 0.7 | 0.7 | (-3.5, 16.4, 35.3) | 633 | 17.14 | 18 | 3.3 | 3.4 |
| chin | Field | lower | 95 × 36.8 × 76.2 | 95 | 0.82 | 0.9 | (-1.7, -17.5, -27) | 467 | 7.98 | 8.4 | 3.4 | 3.5 |
| ear | Loft | upper | 13.2 × 77 × 83.5 | 83.5 | 2.4 | 2.9 | (-6.3, 27.1, -28.1) | 163 | 6.29 | 7.5 | 2.1 | 2.5 |
| ear | Loft | lower | 16.9 × 77 × 83.5 | 83.5 | 2.01 | 2.4 | (2.9, 32, 22.6) | 202 | 3.63 | 4.3 | 2.1 | 2.5 |
| ear | Field | upper | 13.2 × 77 × 83.5 | 83.5 | 2.4 | 2.9 | (-6.3, 28, -27.7) | 177 | 6.25 | 7.5 | 2.1 | 2.5 |
| ear | Field | lower | 17.3 × 77 × 83.5 | 83.5 | 2 | 2.4 | (2.8, 32.4, 22.8) | 217 | 3.62 | 4.3 | 2.1 | 2.5 |
| eye | Loft | upper | 50.2 × 17 × 62.5 | 62.5 | 1.59 | 2.5 | (-18.2, -1.2, 23) | 174 | 6.65 | 10.6 | 2.2 | 3.5 |
| eye | Loft | lower | 50.2 × 17.3 × 62.5 | 62.5 | 1.94 | 3.1 | (20.6, -10.6, 13.6) | 133 | 4.94 | 7.9 | 2.2 | 3.5 |
| eye | Field | upper | 50.2 × 16.2 × 62.5 | 62.5 | 1.29 | 2.1 | (-17.4, -1, 24.5) | 284 | 6.6 | 10.6 | 2.2 | 3.5 |
| eye | Field | lower | 50.2 × 16.7 × 62.5 | 62.5 | 1.94 | 3.1 | (22.9, -8.8, 6) | 127 | 5 | 8 | 2.2 | 3.5 |
| larynx_large | Field | upper | 233.4 × 81.9 × 114.2 | 233.4 | 2.32 | 1 | (-3, -28.2, -5.9) | 1786 | 13.13 | 5.6 | 3 | 1.3 |
| larynx_large | Field | lower | 233.4 × 82.6 × 114.2 | 233.4 | 3.05 | 1.3 | (-99.4, -10.1, -51.8) | 1004 | 25.89 | 11.1 | 3 | 1.3 |
| larynx_small | Loft | upper | 86.4 × 60.3 × 95.1 | 95.1 | 2.55 | 2.7 | (41.9, -2.9, 18.3) | 432 | 11.65 | 12.2 | 2.9 | 3.1 |
| larynx_small | Loft | lower | 86.5 × 52.4 × 95.1 | 95.1 | 2.39 | 2.5 | (14.8, 5.3, -15.1) | 342 | 9.4 | 9.9 | 2.9 | 3.1 |
| larynx_small | Field | upper | 86.5 × 61 × 95.1 | 95.1 | 2.2 | 2.3 | (-34.1, -5.8, 5.3) | 494 | 11.3 | 11.9 | 2.9 | 3 |
| larynx_small | Field | lower | 86.5 × 53 × 95.1 | 95.1 | 2.23 | 2.3 | (34, -26.5, -14.7) | 445 | 10.09 | 10.6 | 2.9 | 3 |
| nose | Loft | upper | 45 × 29.3 × 56.2 | 56.2 | 2.07 | 3.7 | (20.8, 10.4, 20.4) | 86 | 8.4 | 14.9 | 1.7 | 3.1 |
| nose | Loft | lower | 45 × 33 × 56.2 | 56.2 | 1.94 | 3.5 | (21.5, -0.2, 1.5) | 108 | 8.95 | 15.9 | 1.8 | 3.1 |
| nose | Field | upper | 45 × 29.3 × 56.2 | 56.2 | 2.16 | 3.8 | (20.7, 10.5, 20.8) | 59 | 9.1 | 16.2 | 1.8 | 3.1 |
| nose | Field | lower | 45 × 32.9 × 56.2 | 56.2 | 1.92 | 3.4 | (20.3, 1.3, 2.1) | 133 | 8.67 | 15.4 | 1.8 | 3.2 |
| scalp | Loft | upper | 154.6 × 80.2 × 124 | 154.6 | 1.96 | 1.3 | (2.2, 2, -59.5) | 1509 | 5.62 | 3.6 | 2.9 | 1.9 |
| scalp | Loft | lower | 154.6 × 74.4 × 124 | 154.6 | 3.2 | 2.1 | (1.1, -8.4, 57.9) | 1266 | 12.11 | 7.8 | 2.9 | 1.9 |
| scalp | Field | upper | 154.6 × 81.1 × 124 | 154.6 | 1.97 | 1.3 | (-2.1, -5.9, 59) | 992 | 5.71 | 3.7 | 2.7 | 1.8 |
| scalp | Field | lower | 154.6 × 74.4 × 124 | 154.6 | 3.23 | 2.1 | (1.1, -8.4, 57.9) | 1340 | 11.83 | 7.7 | 2.7 | 1.8 |
| test_bolus_standard | Loft | upper | 132.3 × 36.4 × 138.8 | 138.8 | 2.72 | 2 | (-59.1, 14.9, 6.1) | 860 | 9.36 | 6.7 | 2.9 | 2.1 |
| test_bolus_standard | Loft | lower | 132.3 × 46.4 × 138.8 | 138.8 | 2.23 | 1.6 | (-14.3, -27.2, 1.3) | 689 | 8.68 | 6.3 | 2.9 | 2.1 |
| test_bolus_standard | Field | upper | 132.3 × 36.4 × 138.8 | 138.8 | 2.73 | 2 | (-59.1, 14.9, 6.1) | 855 | 9.21 | 6.6 | 3 | 2.2 |
| test_bolus_standard | Field | lower | 132.3 × 46.6 × 138.8 | 138.8 | 2.24 | 1.6 | (-14.3, -27.2, 1.3) | 704 | 8.79 | 6.3 | 3 | 2.2 |

### Standing: each half on the mould's two flat ends

| body | sweep | half | stands better on | tips at ° | height ÷ narrowest footprint | height mm | narrowest footprint mm | base: contact mm², tips at °, slenderness | top: contact mm², tips at °, slenderness | centre of mass |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | base | 26.9 | 2.1 | 75.6 | 36.8 | 2626, 26.9, 2.1 | 0, nothing flat | (0.2, 6.3, -12.6) |
| chin | Loft | lower | top | 33.7 | 2.1 | 76.2 | 36.8 | 0.3, nothing flat | 2541, 33.7, 2.1 | (1.4, -2.1, 15) |
| chin | Field | upper | base | 27 | 2 | 74.7 | 36.8 | 2618, 27, 2 | 0, nothing flat | (0.1, 6.3, -12.7) |
| chin | Field | lower | top | 33.8 | 2.1 | 76.2 | 36.8 | 8, 0, 40.3 | 2541, 33.8, 2.1 | (1.5, -2, 14.9) |
| ear | Loft | upper | top | 7.4 | 6.8 | 83.5 | 12.3 | 326, 1.6, 12.5 | 569, 7.4, 6.8 | (-3.6, 2.6, 3.5) |
| ear | Loft | lower | base | 8.4 | 5.5 | 83.5 | 15.1 | 785, 8.4, 5.5 | 445, 5.5, 6.6 | (4.7, -3.7, -4.5) |
| ear | Field | upper | top | 7.4 | 6.9 | 83.5 | 12.1 | 316, 1.5, 12.6 | 571, 7.4, 6.9 | (-3.6, 2.5, 3.6) |
| ear | Field | lower | base | 8.4 | 5.5 | 83.5 | 15.2 | 796, 8.4, 5.5 | 442, 5.4, 6.7 | (4.7, -3.6, -4.6) |
| eye | Loft | upper | top | 12.5 | 4.2 | 62.5 | 14.7 | 185, 3.5, 7.2 | 273, 12.5, 4.2 | (3.9, -0.7, 2.6) |
| eye | Loft | lower | base | 9.2 | 3.7 | 62.5 | 17.1 | 595, 9.2, 3.7 | 452, 8.4, 4.1 | (-1.4, -9.3, -0.3) |
| eye | Field | upper | base | 6.1 | 6.3 | 62.5 | 9.9 | 249, 6.1, 6.3 | 207, 5.4, 6.1 | (3.7, -0.4, 1.3) |
| eye | Field | lower | top | 8.8 | 4.1 | 62.5 | 15.2 | 531, 8.8, 4.4 | 517, 8.8, 4.1 | (-1, -9.3, 1.2) |
| larynx_large | Field | upper | base | 35.2 | 1.7 | 114.2 | 68.7 | 9503, 35.2, 1.7 | 2642, 17.8, 2.1 | (1.9, 12.2, -17.9) |
| larynx_large | Field | lower | top | 32.6 | 1.4 | 114.2 | 79.2 | 2013, 0, 5.3 | 8808, 32.6, 1.4 | (0.3, -7.4, 3) |
| larynx_small | Loft | upper | base | 16.7 | 3.2 | 95.1 | 29.7 | 972, 16.7, 3.2 | 804, 6.7, 3.7 | (11, 13.7, -4.7) |
| larynx_small | Loft | lower | top | 23.1 | 2.2 | 95.1 | 42.3 | 1445, 20.9, 2.3 | 1531, 23.1, 2.2 | (6.4, -0.9, 3.2) |
| larynx_small | Field | upper | base | 16.7 | 3.5 | 95.1 | 27 | 1066, 16.7, 3.5 | 787, 5.7, 4 | (10.6, 13.9, -4.9) |
| larynx_small | Field | lower | top | 22.6 | 2.3 | 95.1 | 42.2 | 1352, 19.5, 2.4 | 1549, 22.6, 2.3 | (6.9, -1, 3.4) |
| nose | Loft | upper | base | 1.8 | 5.6 | 56.2 | 10 | 231, 1.8, 5.6 | 116, 0, 8.4 | (0.7, 8.2, -1.3) |
| nose | Loft | lower | top | 25.7 | 1.9 | 56.2 | 30.3 | 938, 24.9, 2 | 1004, 25.7, 1.9 | (-1.3, -4.5, 0.4) |
| nose | Field | upper | base | 2.8 | 5.4 | 56.2 | 10.4 | 247, 2.8, 5.4 | 127, 0, 7.4 | (0.7, 8.2, -1.3) |
| nose | Field | lower | top | 25.6 | 1.9 | 56.2 | 29.9 | 922, 24.8, 2 | 993, 25.6, 1.9 | (-1.3, -4.6, 0.4) |
| scalp | Loft | upper | top | 20.1 | 2.8 | 124 | 45 | 2273, 12.1, 3.6 | 3421, 20.1, 2.8 | (2.5, 5.7, 8.5) |
| scalp | Loft | lower | base | 14.4 | 2.1 | 124 | 58.7 | 2575, 14.4, 2.1 | 1342, 5.2, 2.5 | (1.7, -12.6, -3) |
| scalp | Field | upper | top | 20.3 | 2.7 | 124 | 45.7 | 2676, 16.2, 2.7 | 3498, 20.3, 2.7 | (2.5, 5.3, 7.8) |
| scalp | Field | lower | base | 13.9 | 2.1 | 124 | 58.2 | 2172, 13.9, 2.1 | 1266, 5.3, 2.5 | (1.7, -12.6, -2.7) |
| test_bolus_standard | Loft | upper | base | 3.7 | 8.1 | 138.8 | 17.2 | 1415, 3.7, 8.1 | 1147, 2.1, 9 | (-0.6, 5, -5.1) |
| test_bolus_standard | Loft | lower | top | 15.6 | 3.6 | 138.8 | 38.2 | 2538, 12.8, 3.9 | 2739, 15.6, 3.6 | (-1.8, -12.2, 1.7) |
| test_bolus_standard | Field | upper | base | 2.9 | 8.8 | 138.8 | 15.8 | 1306, 2.9, 8.8 | 1080, 1.8, 9.4 | (-0.4, 5, -4.8) |
| test_bolus_standard | Field | lower | top | 15.4 | 3.7 | 138.8 | 38 | 2647, 13, 3.9 | 2806, 15.4, 3.7 | (-2.1, -12.2, 1.5) |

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
| scalp | Field | lower | 1 | 0.3 | 0.3 | (-75.8, -55.3, -23.4) | 2.63 | (-75.8, -55.3, -23.3) | 0 |
| test_bolus_standard | Loft | upper | 0 | 0 | - | - | - | - | 0 |
| test_bolus_standard | Loft | lower | 0 | 0 | - | - | - | - | 0 |
| test_bolus_standard | Field | upper | 0 | 0 | - | - | - | - | 0 |
| test_bolus_standard | Field | lower | 0 | 0 | - | - | - | - | 0 |

### Knife edges: the edge each half has where its mating face leaves the mould

| body | sweep | half | exit curve mm | sharpest ° (over 1 mm of it) | median ° | under 30°: mm (%) | under 45°: mm (%) | under 60°: mm (%) | under 45°: on the side wall / on the top or base mm | stretches under 45° | longest mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 311 | 13 | 61 | 105.2 (33.8) | 114.1 (36.7) | 152 (48.9) | 110.6 / 3.5 | 3 | **108.5** | (-1.4, 16.8, 37.2) |
| chin | Loft | lower | 310 | 28 | 112 | 11.3 (3.7) | 43.8 (14.1) | 108.6 (35.1) | 43.8 / 0 | 1 | **43.8** | (-4.9, -17.4, -24.4) |
| chin | Field | upper | 310 | 12 | 49 | 67.5 (21.8) | 139.4 (45) | 171.6 (55.3) | 139.4 / 0 | 4 | **112.1** | (-1.5, 16.8, 36.2) |
| chin | Field | lower | 316 | 5 | 122 | 64.6 (20.5) | 72.8 (23.1) | 104.4 (33.1) | 72.8 / 0 | 3 | **60.1** | (-3.3, -17.4, -27.2) |
| ear | Loft | upper | 283 | 53 | 93 | 0 (0) | 0 (0) | 4.2 (1.5) | 0 / 0 | 0 | 0.0 | - |
| ear | Loft | lower | 286 | 31 | 87 | 0 (0) | 32 (11.2) | 44.9 (15.7) | 32 / 0 | 1 | **32.0** | (3.2, 33.4, 25.5) |
| ear | Field | upper | 269 | 51 | 95 | 0 (0) | 0 (0) | 6.7 (2.5) | 0 / 0 | 0 | 0.0 | - |
| ear | Field | lower | 286 | 31 | 85 | 0 (0) | 42 (14.7) | 43.8 (15.3) | 42 / 0 | 1 | **42.0** | (2.6, 34.1, 20.5) |
| eye | Loft | upper | 222 | 44 | 94 | 0 (0) | 11.7 (5.3) | 24.2 (10.9) | 11.7 / 0 | 1 | **10.7** | (-24.4, -3.7, 23.2) |
| eye | Loft | lower | 219 | 42 | 85 | 0 (0) | 6.8 (3.1) | 36.6 (16.7) | 6.8 / 0 | 1 | **6.8** | (21.6, -10.4, 6.8) |
| eye | Field | upper | 216 | 22 | 91 | 7.2 (3.4) | 9.4 (4.4) | 19.1 (8.9) | 9.4 / 0 | 1 | **9.4** | (-22.8, -2.3, 24.6) |
| eye | Field | lower | 210 | 42 | 88 | 0 (0) | 12 (5.7) | 17.8 (8.5) | 12 / 0 | 1 | **12.0** | (23.2, -8.7, 5.6) |
| larynx_large | Field | upper | 638 | 19 | 92 | 24.4 (3.8) | 53.5 (8.4) | 100.2 (15.7) | 53.5 / 0 | 2 | **50.2** | (-96.9, 35.3, 10.1) |
| larynx_large | Field | lower | 652 | 19 | 83 | 73.4 (11.3) | 127.9 (19.6) | 172.7 (26.5) | 80.6 / 47.3 | 5 | **36.7** | (-98.3, -12.9, -57.1) |
| larynx_small | Loft | upper | 422 | 53 | 89 | 0 (0) | 0 (0) | 44.2 (10.5) | 0 / 0 | 0 | 0.0 | - |
| larynx_small | Loft | lower | 417 | 19 | 90 | 21.1 (5.1) | 27.2 (6.5) | 36.8 (8.8) | 27.2 / 0 | 1 | **27.2** | (15.3, 4.9, -15.2) |
| larynx_small | Field | upper | 375 | 49 | 85 | 0 (0) | 0 (0) | 40.3 (10.8) | 0 / 0 | 0 | 0.0 | - |
| larynx_small | Field | lower | 374 | 20 | 94 | 6.2 (1.7) | 22.7 (6.1) | 31.9 (8.5) | 22.7 / 0 | 2 | **15.0** | (-38.8, -7.7, 4.8) |
| nose | Loft | upper | 197 | 43 | 88 | 0 (0) | 4.5 (2.3) | 17 (8.6) | 4.5 / 0 | 1 | **3.9** | (21.3, 12.3, 26.1) |
| nose | Loft | lower | 195 | 73 | 92 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| nose | Field | upper | 196 | 45 | 88 | 0 (0) | 1.2 (0.6) | 8 (4.1) | 1.2 / 0 | 1 | 1.2 | (21.5, 11.9, 27.3) |
| nose | Field | lower | 194 | 52 | 92 | 0 (0) | 0 (0) | 9.9 (5.1) | 0 / 0 | 0 | 0.0 | - |
| scalp | Loft | upper | 581 | 49 | 78 | 0 (0) | 0 (0) | 124.6 (21.4) | 0 / 0 | 0 | 0.0 | - |
| scalp | Loft | lower | 563 | 52 | 102 | 0 (0) | 0 (0) | 17.2 (3.1) | 0 / 0 | 0 | 0.0 | - |
| scalp | Field | upper | 575 | 45 | 82 | 0 (0) | 0 (0) | 95.7 (16.6) | 0 / 0 | 0 | 0.0 | - |
| scalp | Field | lower | 569 | 9 | 98 | 8.5 (1.5) | 17.2 (3) | 25.3 (4.5) | 17.2 / 0 | 3 | **6.6** | (-76.6, -54, -23) |
| test_bolus_standard | Loft | upper | 520 | 40 | 90 | 0 (0) | 4.5 (0.9) | 9.8 (1.9) | 4.5 / 0 | 1 | **4.5** | (-65.8, 14.7, -15.3) |
| test_bolus_standard | Loft | lower | 519 | 47 | 90 | 0 (0) | 0 (0) | 38.9 (7.5) | 0 / 0 | 0 | 0.0 | - |
| test_bolus_standard | Field | upper | 514 | 58 | 91 | 0 (0) | 0 (0) | 4 (0.8) | 0 / 0 | 0 | 0.0 | - |
| test_bolus_standard | Field | lower | 519 | 44 | 89 | 0 (0) | 10.6 (2) | 28.7 (5.5) | 10.6 / 0 | 1 | **10.6** | (63.5, 3.5, -64.8) |

### Wedge: how far the pull leans from square to the mould, and each half's thin end against its thick end

| body | sweep | pull off square ° | upper half: thin end, mm² of the mould's flat end ÷ thick end mm² = ratio | lower half |
|---|---|---|---|---|
| chin | Loft | 28.6 | top 0 ÷ 2626 = **0.00** | base 0 ÷ 2541 = **0.00** |
| chin | Field | 26.2 | top 0 ÷ 2618 = **0.00** | base 8 ÷ 2541 = **0.00** |
| ear | Loft | 2.8 | base 326 ÷ 569 = 0.57 | top 445 ÷ 785 = 0.57 |
| ear | Field | 2.8 | base 316 ÷ 571 = 0.55 | top 442 ÷ 796 = 0.56 |
| eye | Loft | 7.3 | base 185 ÷ 273 = 0.68 | top 452 ÷ 595 = 0.76 |
| eye | Field | 0.1 | top 207 ÷ 249 = 0.83 | top 517 ÷ 531 = 0.98 |
| larynx_large | Field | 22 | top 2642 ÷ 9503 = **0.28** | base 2013 ÷ 8808 = **0.23** |
| larynx_small | Loft | 0.5 | top 804 ÷ 972 = 0.83 | base 1445 ÷ 1531 = 0.94 |
| larynx_small | Field | 3.9 | top 787 ÷ 1066 = 0.74 | base 1352 ÷ 1549 = 0.87 |
| nose | Loft | 2.6 | top 116 ÷ 231 = 0.50 | base 938 ÷ 1004 = 0.93 |
| nose | Field | 2.6 | top 127 ÷ 247 = 0.52 | base 922 ÷ 993 = 0.93 |
| scalp | Loft | 14 | base 2273 ÷ 3421 = 0.66 | top 1342 ÷ 2575 = 0.52 |
| scalp | Field | 4 | base 2676 ÷ 3498 = 0.77 | top 1266 ÷ 2172 = 0.58 |
| test_bolus_standard | Loft | 0.6 | top 1147 ÷ 1415 = 0.81 | base 2538 ÷ 2739 = 0.93 |
| test_bolus_standard | Field | 0.6 | top 1080 ÷ 1306 = 0.83 | base 2647 ÷ 2806 = 0.94 |

### Curving: the mating face against its line

| body | sweep | height range along the axis: face mm (line mm) | overshoot mm | off flat RMS / max: face mm | line mm | face − line RMS mm | bend ° over 10 mm: face mean / p90 (line's climb) |
|---|---|---|---|---|---|---|---|
| chin | Loft | 29.3 (29.3) | 0.1 | 7.4 / 16.3 | 8.9 / 16 | -1.5 | 10.9 / 26.6 (14.7) |
| chin | Field | 31.2 (29.8) | 1.4 | 8.2 / 16.8 | 8.9 / 16 | -0.7 | 13.7 / 35.8 (14.4) |
| ear | Loft | 6.8 (6.7) | 0.1 | 2 / 4.1 | 1.8 / 4.1 | 0.2 | 2.9 / 6.2 (4.1) |
| ear | Field | 7.2 (6.7) | 0.5 | 1.9 / 4.2 | 1.8 / 4.1 | 0.1 | 3.6 / 7.9 (4.1) |
| eye | Loft | 16 (16) | 0.1 | 3.4 / 7.4 | 3.5 / 7.2 | -0.1 | 13.2 / 23.5 (16.4) |
| eye | Field | 12.3 (12.5) | 0 | 2.9 / 7.4 | 3.5 / 7.2 | -0.6 | 13.8 / 28.2 (15.6) |
| larynx_large | Field | 85.8 (85.1) | 0.7 | 23.2 / 45.7 | 21.5 / 42.3 | 1.6 | 16.9 / 30.3 (18.2) |
| larynx_small | Loft | 43.6 (43.6) | 0 | 10.4 / 28.5 | 12.2 / 26.4 | -1.8 | 11.7 / 26.8 (19.8) |
| larynx_small | Field | 44.4 (42.9) | 1.6 | 10.6 / 30.4 | 12.2 / 26.4 | -1.6 | 13.6 / 26.4 (19.7) |
| nose | Loft | 14.2 (14.1) | 0.1 | 3.2 / 9 | 4.1 / 7.5 | -0.9 | 11.2 / 23.6 (17.7) |
| nose | Field | 14.1 (14.1) | 0 | 3 / 8.7 | 4.1 / 7.5 | -1.1 | 12.7 / 26.2 (17.7) |
| scalp | Loft | 67.7 (67.6) | 0.1 | 13.1 / 33.7 | 17.2 / 33.4 | -4 | 5.5 / 7.3 (7.5) |
| scalp | Field | 55.7 (54.5) | 1.1 | 12.8 / 32.9 | 17.2 / 33.4 | -4.4 | 8.5 / 11.7 (7.5) |
| test_bolus_standard | Loft | 13 (12.9) | 0.1 | 2.9 / 9.1 | 3.8 / 7.8 | -0.8 | 4.2 / 9.4 (7.3) |
| test_bolus_standard | Field | 13.2 (12.9) | 0.2 | 2.6 / 8.9 | 3.8 / 7.8 | -1.2 | 3.9 / 7.3 (7.3) |

### What the quality measures cost, ms

| body | line and uncut mould | Loft halves | Field halves |
|---|---|---|---|
| chin | 34 | 453 | 544 |
| ear | 30 | 541 | 707 |
| eye | 14 | 537 | 375 |
| larynx_large | 143 | - | 4529 |
| larynx_small | 41 | 719 | 992 |
| nose | 19 | 313 | 333 |
| scalp | 403 | 1461 | 1589 |
| test_bolus_standard | 68 | 1339 | 2169 |

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Bisector, solid surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|---|
| chin | 308 | 2 / 79 | - / - | - / - | - / - | 150 / 160 |
| ear | 260 | 2 / 71 | - / - | - / - | - / - | 80 / 148 |
| eye | 142 | 1 / 55 | - / - | - / - | - / - | 56 / 91 |
| larynx_large | 3761 | 21 / 499 | - / - | - / - | - / - | 632 / 552 |
| larynx_small | 895 | 33 / 255 | - / - | - / - | - / - | 133 / 184 |
| nose | 119 | 1 / 48 | - / - | - / - | - / - | 32 / 94 |
| scalp | 1115 | 33 / 163 | - / - | - / - | - / - | 621 / 400 |
| test_bolus_standard | 1258 | 5 / 117 | - / - | - / - | - / - | 282 / 310 |
