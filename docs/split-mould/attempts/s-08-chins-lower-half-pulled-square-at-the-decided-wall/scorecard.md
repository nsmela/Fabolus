# Parting split scorecard

Every body in tests/files/3mf against each sweep the view offers, under the view's own recipe.
Slopes and dihedrals are over the mating face: the flange outside the body and inside the mould.

**Moulds: rebuilt for this run with a wall, base and top of 1.5% of the longest side of the body each is built round and 15 mm more, and never under 2.5 mm (FABOLUS_SCORECARD_WALL=1.5%+15); the fixture holds wall 2 mm, base 2 mm, top 2 mm.** The wall is the land round the cavity; see Quality.

| body | body, mm | mould, mm | wall mm | base / top mm | wall, % of the body's longest side | wall, % of the mould's longest side |
|---|---|---|---|---|---|---|
| chin | 93.4 × 33.2 × 72.9 | 124.2 × 65.8 × 105.7 | 16.4 | 16.4 / 16.4 | 17.6 | 13.2 |
| ear | 17 × 74.3 × 80.1 | 48.8 × 106 × 112.5 | 16.2 | 16.2 / 16.2 | 20.2 | 14.4 |
| eye | 47.6 × 17.6 × 59 | 78.5 × 48.6 × 90.7 | 15.88 | 15.88 / 15.88 | 26.9 | 17.5 |
| larynx_large | 229.4 × 78.9 × 110.4 | 265.8 × 115.4 × 147.3 | 18.44 | 18.44 / 18.44 | 8 | 6.9 |
| larynx_small | 83.3 × 58.8 × 91.6 | 115.4 × 90.4 × 124.4 | 16.37 | 16.37 / 16.37 | 17.9 | 13.2 |
| nose | 41.5 × 34 × 52.4 | 72.7 × 64.8 × 84 | 15.79 | 15.79 / 15.79 | 30.1 | 18.8 |
| scalp | 151.3 × 78.8 × 120.5 | 185.3 × 112.8 × 155.1 | 17.27 | 17.27 / 17.27 | 11.4 | 9.3 |
| test_bolus_standard | 129.1 × 46 × 135 | 162.4 × 79.6 × 169 | 17.02 | 17.02 / 17.02 | 12.6 | 10.1 |

Air channels: on 8 of 8 the fixture's channels were carried up to end 2 mm above the rebuilt mould, as the app's mould view does when the wall is changed. Saved and built lengths are under `mould.channels` in the body's file.

## Parting line

| body | loops / wall rims | points | turn max / RMS ° | steer max / RMS ° | height range mm | steepest climb ° | off-centre median / max | % past 0.25 | crease-to-line ÷ wall | back-steps | footprint crossings | length past 45° mm | axis off the fitted ° | along the fitted axis: back-steps / crossings / steepest ° / past 45° mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | 1 / 1 | 151 | 57.5 / 13.4 | 24.2 / 5.3 | 29.8 | 78 | 0.01 / 0.27 | 1.3 | 0.52 | 0 | 0 | 16.7 | 0 | 0 / 0 / 78 / 16.7 (all loops) |
| ear | 1 / 1 | 137 | 54.8 / 16.3 | 18.3 / 2.9 | 6.7 | 18 | 0.01 / 0.14 | 0 | 0.54 | 0 | 0 | 0 | 0 | 0 / 0 / 18 / 0 (all loops) |
| eye | 1 / 1 | 89 | 61.6 / 15.8 | 46.1 / 8.3 | 12.1 | 50 | 0.02 / 0.25 | 0 | 0.5 | 0 | 0 | 3.4 | 0 | 0 / 0 / 50 / 3.4 (all loops) |
| larynx_large | 2 / 2 | 473 | 55.5 / 13.8 | 23.2 / 3.8 | 84.9 | 84 | 0.02 / 0.26 | 0.2 | 0.33 | 149 | 4 | 186.2 | 0 | 149 / 4 / 84 / 208.3 (all loops) |
| ↳ loop 1 | 2 / 2 | 92 | 30.6 / 10.9 | 19.1 / 4.9 | 19 | 74 | 0.02 / 0.36 | 7.6 | 0.29 | 0 | 0 | 22.1 |  |  |
| larynx_small | 2 / 2 | 222 | 74.1 / 13.1 | 37.8 / 5.1 | 42.9 | 73 | 0.03 / 0.45 | 1.8 | 0.51 | 0 | 0 | 86.7 | 0 | 0 / 0 / 73 / 95.3 (all loops) |
| ↳ loop 1 | 2 / 2 | 148 | 38.9 / 11.1 | 11.3 / 3.5 | 18.9 | 57 | 0.03 / 0.22 | 0 | 0.69 | 0 | 0 | 8.6 |  |  |
| nose | 1 / 1 | 80 | 33.1 / 13.5 | 15.3 / 4.8 | 14.2 | 41 | 0.02 / 0.1 | 0 | 0.5 | 0 | 0 | 0 | 0 | 0 / 0 / 41 / 0 (all loops) |
| scalp | 1 / 1 | 223 | 47.8 / 6.6 | 6.4 / 2.1 | 54.6 | 59 | 0.01 / 0.05 | 0 | 0.58 | 0 | 0 | 76.8 | 0 | 0 / 0 / 59 / 76.8 (all loops) |
| test_bolus_standard | 1 / 1 | 251 | 30.6 / 9.1 | 7.4 / 2.1 | 12.9 | 24 | 0.01 / 0.06 | 0 | 0.6 | 0 | 0 | 0 | 0 | 0 / 0 / 24 / 0 (all loops) |

## Line consistency: median / max distance from the first trace, mm

| body | run twice | opened again | saved and reopened | turned 30° | turned 60° | turned 90° |
|---|---|---|---|---|---|---|
| chin | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.030 / 1.036 | 0.000 / 0.000 | 0.000 / 0.000 |
| ear | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.042 / 0.423 | 0.038 / 0.821 | 0.000 / 0.000 |
| eye | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.082 / 5.108 | 0.082 / 5.108 | 0.000 / 0.000 |
| larynx_large | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.028 / 0.849 | 0.028 / 0.849 | 0.000 / 0.000 |
| larynx_small | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.064 / 4.599 | 0.001 / 0.060 | 0.000 / 0.000 |
| nose | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.015 / 0.525 | 0.015 / 0.525 | 0.000 / 0.000 |
| scalp | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.002 / 0.040 | 0.000 / 0.001 | 0.000 / 0.000 |
| test_bolus_standard | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.001 | 0.000 / 0.000 | 0.000 / 0.000 |

## Flange flatness (whole flange in brackets)

| body | sweep | median ° | p90 ° | max ° | % area past 45° | steep area by cause, mm² |
|---|---|---|---|---|---|---|
| chin | Field | 12.6 (14.9) | 36.5 (53.9) | 78.6 (83.9) | 5.2 (15.2) | line climb 311.7, neither 199.6 |
| ear | Field | 5.1 (7.3) | 13.2 (20.7) | 51.2 (64.6) | 0 (0) | neither 1.4 |
| eye | Field | 7.7 (6.7) | 17.3 (21.6) | 71.2 (74.2) | 0.1 (0.2) | neither 5.5 |
| larynx_large | Field | 19.6 (30.1) | 46.6 (57.2) | 87.3 (88.2) | 11.4 (20.5) | line climb 1978.4, neither 1374.2 |
| larynx_small | Field | 20.4 (20.9) | 44 (53.8) | 81.1 (87.1) | 8.8 (14.8) | line climb 669.6, neither 332.3 |
| nose | Field | 8.3 (9.6) | 19.7 (48.3) | 48 (62.3) | 0 (13.2) | neither 1 |
| scalp | Field | 20.8 (25.5) | 40.2 (58.8) | 77.6 (87.9) | 5.7 (20.4) | line climb 588.1, neither 264.9 |
| test_bolus_standard | Field | 6.1 (9) | 10.5 (32.5) | 29.4 (47.3) | 0 (0.1) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Field | 0.3 / 12.8 / 54.8 | 0.5 / 18.8 / 102.7 |
| ear | Field | 0.2 / 4.3 / 37.7 | 0.2 / 4.8 / 42.6 |
| eye | Field | 0.4 / 5.8 / 34.8 | 0.5 / 8.3 / 60.2 |
| larynx_large | Field | 0.6 / 17.7 / 123.6 | 0.7 / 18.3 / 112.9 |
| larynx_small | Field | 0.6 / 16.9 / 94.5 | 0.8 / 28.4 / 134.6 |
| nose | Field | 0.4 / 6.6 / 54.3 | 0.5 / 6.8 / 44.5 |
| scalp | Field | 0.5 / 7.5 / 59.3 | 0.5 / 15.8 / 82.4 |
| test_bolus_standard | Field | 0.2 / 2.4 / 16.9 | 0.2 / 2.6 / 16.9 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | 2 (50.9 / 49) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.9 / 49 |
| ear | Field | 2 (51 / 48.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51 / 48.8 |
| eye | Field | 2 (51 / 48.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51 / 48.8 |
| larynx_large | Field | 2 (50.7 / 49.2) | 1 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.7 / 49.2 |
| larynx_small | Field | 2 (51.2 / 48.6) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51.2 / 48.6 |
| nose | Field | 2 (58.2 / 41.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 58.2 / 41.7 |
| scalp | Field | 2 (55 / 44.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55 / 44.9 |
| test_bolus_standard | Field | 2 (53.4 / 46.5) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.4 / 46.5 |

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
| chin | Field | 16.4 / 16.4 (13.2%) rebuilt | 7.1 (8.82) | 15.3; 19.0 / 25.3 (0) | 21 (2.3) | **0.24**, 3.4 | 0.27, 2.2 | 10 | 0.07, **0.21** | **623** (379, 0.3) | 0 | 54; **34** (8); 0 | 0.89 (14.5) / **0.72** (11.9); 7 | **8.8**; **2.3**, -1.4 | noisy line, rough, thin flap, knife edge, thin end, curved line, curved face |
| ear | Field | 16.2 / 16.2 (14.4%) rebuilt | 11.7 (13.19) | 14.9; 16.7 / 19.1 (0) | 13 (3.8) | **0.25**, **7.3** | 0.31, 1.0 | 0 | 0.02, 0.10 | 11 (10, 0.25) | 0 | 88; 0 (0); 0 | 1.06 (17.1) / 0.85 (13.8); 0 | 1.8; 0.1, 0.1 | noisy line |
| eye | Field | 15.88 / 15.88 (17.5%) rebuilt | 13.7 (12.43) | 18.3; 16.6 / 19.8 (0) | 13 (3.5) | **0.29**, **5.2** | 0.31, 0.9 | 0 | 0.03, 0.07 | **109** (56, 0.3) | 0 | 68; 0 (0); 0 | 0.87 (13.8) / 1.15 (18.3); 0 | 3.5; 0.1, -1.1 | noisy line, thin flap |
| larynx_large | Field | 18.44 / 18.44 (6.9%) rebuilt | 6.6 (17.67) | 7.4; 19.6 / 32.3 (0) | 27 (2) | **0.28**, **6.5** | 0.31, **4.0** | 2 | 0.08, **0.30** | **931** (169, 0.45) | 0 | 59; **8** (1); 0 | 0.95 (17.5) / 0.85 (15.7); 2 | **21.4**; 0.8, -1.0 | noisy line, off the line, rough, thin flap, knife edge, curved line |
| larynx_small | Field | 16.37 / 16.37 (13.2%) rebuilt | 10.7 (13.37) | 14.6; 18.1 / 23.2 (0) | 17 (3) | **0.28**, **7.6** | 0.31, 1.7 | 6 | **0.10**, **0.22** | **484** (236, 0.65) | 0 | 57; **20** (4); 0 | 1.02 (16.6) / 0.96 (15.6); 0 | **12.1**; 1.8, -1.8 | noisy line, rough, thin flap, knife edge, curved line |
| nose | Field | 15.79 / 15.79 (18.8%) rebuilt | 17.8 (14.92) | 18.9; 15.9 / 16.6 (0) | 13 (3.5) | **0.24**, **6.5** | 0.26, 0.8 | 0 | 0.02, 0.13 | 6 (4, 0.25) | 0 | 83; 0 (0); 0 | 1.05 (16.6) / 1.22 (19.3); 0 | 4.1; 0.0, -1.5 | noisy line |
| scalp | Field | 17.27 / 17.27 (9.3%) rebuilt | 8.8 (16.22) | 9.9; 18.4 / 22.6 (0) | 22 (2.1) | 0.12, 0.4 | 0.13, 1.5 | 2 | 0.05, 0.18 | **442** (235, 0.32) | 0 | 57; **61** (9); 0 | **0.50** (8.7) / 0.93 (16); 0 | **17.1**; 0.9, -3.4 | thin flap, knife edge, thin end, curved line |
| test_bolus_standard | Field | 17.02 / 17.02 (10.1%) rebuilt | 10.1 (17.01) | 10.9; 18.4 / 24.1 (0) | **9** (5) | 0.17, 3.2 | 0.16, 0.3 | 0 | 0.01, 0.02 | **97** (85, 0.18) | 0 | 85; 0 (0); 0 | 1.04 (17.7) / 1.04 (17.7); 0 | 3.7; 0.0, -0.9 | would tip, thin flap |

## Height field: where the body is really parted

Every other sweep's flange starts at the traced line, so it parts the body on it. A height field parts the body
where its surface meets the skin, which is the traced line only where the surface was held to it. The rim wall
is the strip between the rim's two creases, about a millimetre wide; the traced line's own figure beside it is
what the test makes of a line known to be in the wall.

| body | slope limit ° | held to the line (within mm) | cell mm | parted along mm (traced mm) | off the traced line: mean / p90 / max mm | % of its length past 1 mm | % past 3 mm | % outside the rim wall (the traced line by the same test) |
|---|---|---|---|---|---|---|---|---|
| chin | 90 | yes (its range in a cell) | 1 | 302 (291) | 0.15 / 0.6 / 2.2 | 3.6 | 0 | 8.6 (4.4) |
| ear | 90 | yes (its range in a cell) | 1 | 266 (260) | 0.07 / 0.18 / 1 | 0 | 0 | 14.8 (8.9) |
| eye | 90 | yes (its range in a cell) | 1 | 177 (174) | 0.07 / 0.15 / 1 | 0 | 0 | 17.4 (14.6) |
| larynx_large | 90 | yes (its range in a cell) | 1 | 1011 (965) | 0.39 / 1.32 / 4 | 12.9 | 2.9 | 4.5 (3.4) |
| larynx_small | 90 | yes (its range in a cell) | 1 | 509 (489) | 0.26 / 0.95 / 1.8 | 7.8 | 0 | 57.7 (57.5) |
| nose | 90 | yes (its range in a cell) | 1 | 171 (169) | 0.06 / 0.16 / 0.8 | 0 | 0 | 6.7 (6) |
| scalp | 90 | yes (its range in a cell) | 1 | 503 (500) | 0.04 / 0.04 / 1.6 | 0.9 | 0 | 11.4 (11.1) |
| test_bolus_standard | 90 | yes (its range in a cell) | 1 | 413 (413) | 0.02 / 0.05 / 0.3 | 0 | 0 | 14.6 (14.5) |

## Height field: the axis it is built on, and the line along it

A height field through the line is at least as steep as the line climbs, and cannot follow two stretches of
line that lie one over the other. Both are the line seen along the axis, so this is the floor under the sweep.

| body | axis chosen for | off the line's fitted normal ° | footprint crossings (one loop over another) | line past 45° mm | steepest climb ° | height range mm | least skin held wrong over this axis, % of body |
|---|---|---|---|---|---|---|---|
| chin | a height field, square to the mould | 20 | 2 (0) | 41.6 | 82 | 35.1 | 0.1 |
| ear | a height field, square to the mould | 10.9 | 0 (0) | 0 | 25.3 | 18.6 | 0 |
| eye | a height field, square to the mould | 10.5 | 0 (0) | 3.4 | 45.2 | 17 | 0.1 |
| larynx_large | a height field, square to the mould | 20 | 2 (0) | 216.3 | 83.9 | 78.5 | 1 |
| larynx_small | a height field, square to the mould | 14.8 | 0 (0) | 103.2 | 83.9 | 47 | 0.2 |
| nose | a height field, square to the mould | 2.6 | 0 (0) | 0 | 42.9 | 15.1 | 0.1 |
| scalp | a height field, square to the mould | 13.1 | 0 (0) | 79 | 64 | 75.6 | 0.6 |
| test_bolus_standard | a height field, square to the mould | 8 | 0 (0) | 0 | 29.4 | 24.4 | 0 |

## Cavity: the body's own skin a half holds the wrong way round

Skin facing down the axis in the half that lifts off up it, or up in the half that comes away down: the cast has
to be flexed out of it whatever the flange does. The last column is the least any height field over this axis
could leave, so the part of the figure that belongs to the body and the axis rather than to the split.

| body | sweep | body skin mm² | held, upper / lower half mm² | % of body | held past 10° mm² | % of body | least possible over this axis mm² (% of body), past 10° mm² (%) |
|---|---|---|---|---|---|---|---|
| chin | Field | 13313 | 185 / 599 | 5.9 | 722 | 5.4 | 9 (0.1), 0 (0) |
| ear | Field | 11035 | 159 / 165 | 2.9 | 189 | 1.7 | 5 (0), 5 (0) |
| eye | Field | 4711 | 87 / 150 | 5 | 147 | 3.1 | 7 (0.1), 0 (0) |
| larynx_large | Field | 44343 | 2057 / 1785 | 8.7 | 2867 | 6.5 | 871 (2), 562 (1.3) |
| larynx_small | Field | 13617 | 890 / 294 | 8.7 | 404 | 3 | 20 (0.1), 7 (0) |
| nose | Field | 5950 | 42 / 104 | 2.5 | 34 | 0.6 | 4 (0.1), 0 (0) |
| scalp | Field | 41998 | 1391 / 200 | 3.8 | 1074 | 2.6 | 5 (0), 0 (0) |
| test_bolus_standard | Field | 32727 | 649 / 711 | 4.2 | 883 | 2.7 | 39 (0.1), 0 (0) |

## Where the verdict and what Apply returns disagree, and why each fails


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
| chin | 0 | 291 | 0.237 / 0.56 / 1 | (-43.4, 17.5, -18.6) | 10 (3.4) | 122 | 389 | 8.8 / 16 |
| ear | 0 | 260 | 0.254 / 0.51 / 1.1 | (0.9, 27.9, 0.4) | 19 (7.3) | 278 | 488 | 1.8 / 4.1 |
| eye | 0 | 174 | 0.289 / 0.64 / 1.08 | (22.7, -6, -12.7) | 9 (5.2) | 161 | 506 | 3.5 / 7 |
| larynx_large | 0 | 853 | 0.274 / 0.59 / 1.15 | (46.3, -1.5, 24.8) | 55 (6.4) | 206 | 485 |  |
| ↳ | 1 | 112 | 0.345 / 0.73 / 0.9 | (17.8, -7.2, -47) | 8 (7.1) | 158 | 586 |  |
| ↳ | all | 965 | 0.283 / 0.6 / 1.15 | (46.3, -1.5, 24.8) | 63 (6.5) | 200 | 497 | 21.4 / 42.1 |
| larynx_small | 0 | 335 | 0.259 / 0.51 / 1.06 | (-31.8, -4.4, -6.7) | 21 (6.3) | 204 | 507 |  |
| ↳ | 1 | 155 | 0.316 / 0.58 / 0.89 | (4.4, 9, -23.7) | 16 (10.4) | 265 | 643 |  |
| ↳ | all | 489 | 0.278 / 0.53 / 1.06 | (-31.8, -4.4, -6.7) | 37 (7.6) | 223 | 550 | 12.1 / 26.4 |
| nose | 0 | 169 | 0.236 / 0.44 / 0.64 | (-19.8, 5.8, 13.3) | 11 (6.5) | 131 | 454 | 4.1 / 7.5 |
| scalp | 0 | 500 | 0.118 / 0.12 / 0.92 | (-72.7, -54.8, -24.1) | 2 (0.4) | 34 | 140 | 17.1 / 33.6 |
| test_bolus_standard | 0 | 413 | 0.167 / 0.36 / 0.66 | (32.1, 4.4, 59.5) | 13 (3.2) | 175 | 336 | 3.7 / 7.8 |

### The line as cut: the edge where the mating face meets the cavity

| body | sweep | half | length mm (pieces) | fragments (mm) | wobble RMS / p95 / max mm | sharp turns per 100 mm | zigzag ° per 100 mm | off the traced line: mean / max mm | furthest off at | lip angle: p10 / median ° | % of edge with a lip under 30° / 45° |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 301 (1) | 1 (4) | 0.270 / 0.68 / 1.39 | 5 | 253 | 0.18 / 2.2 | (-24.7, -13.8, -29.2) | 40 / 127 | 2 / 12 |
| chin | Field | lower | 303 (1) | 2 (3) | 0.271 / 0.68 / 1.27 | 6 | 248 | 0.19 / 2.2 | (-24.8, -13.8, -29.2) | 31 / 49 | 10 / 37 |
| ear | Field | upper | 225 (6) | 11 (14) | 0.277 / 0.58 / 1.12 | 10.2 | 390 | 0.1 / 1 | (-2, 37.1, -10.9) | 73 / 95 | 0 / 0 |
| ear | Field | lower | 237 (1) | 0 (0) | 0.313 / 0.66 / 1.14 | 12.2 | 477 | 0.1 / 0.9 | (-2, 36.9, -11.2) | 69 / 89 | 0 / 1 |
| eye | Field | upper | 174 (4) | 3 (2) | 0.295 / 0.63 / 1.08 | 5.7 | 237 | 0.1 / 0.9 | (9.2, -1.8, 29.1) | 71 / 93 | 0 / 2 |
| eye | Field | lower | 173 (3) | 2 (0) | 0.308 / 0.65 / 1.07 | 6.4 | 234 | 0.1 / 0.9 | (9.2, -1.9, 29.1) | 63 / 90 | 0 / 4 |
| larynx_large | Field | upper | 1008 (9) | 19 (11) | 0.301 / 0.59 / 1.23 | 9.2 | 341 | 0.41 / 4 | (47.5, -32.7, 38.8) | 44 / 89 | 2 / 11 |
| larynx_large | Field | lower | 997 (8) | 24 (36) | 0.312 / 0.59 / 1.24 | 9.2 | 370 | 0.42 / 4 | (47.7, -32.4, 39.2) | 53 / 99 | 2 / 7 |
| larynx_small | Field | upper | 483 (10) | 17 (20) | 0.303 / 0.57 / 1.31 | 12.6 | 396 | 0.29 / 1.7 | (-30.7, -2.9, 3.7) | 40 / 93 | 6 / 13 |
| larynx_small | Field | lower | 480 (5) | 10 (24) | 0.305 / 0.57 / 1.19 | 12.7 | 420 | 0.29 / 1.6 | (-30.7, -2.9, 3.7) | 44 / 99 | 2 / 10 |
| nose | Field | upper | 149 (4) | 10 (19) | 0.260 / 0.49 / 0.81 | 8.7 | 200 | 0.09 / 0.7 | (10.4, 13.3, 25.9) | 73 / 98 | 0 / 0 |
| nose | Field | lower | 164 (5) | 7 (5) | 0.248 / 0.49 / 0.83 | 7.9 | 193 | 0.09 / 0.8 | (10.5, 13.3, 25.9) | 70 / 87 | 0 / 0 |
| scalp | Field | upper | 503 (1) | 0 (0) | 0.126 / 0.14 / 1.24 | 0.6 | 80 | 0.08 / 1.5 | (74.7, -54.7, -24.8) | 40 / 66 | 2 / 17 |
| scalp | Field | lower | 541 (4) | 9 (22) | 0.121 / 0.14 / 1.25 | 1.7 | 278 | 0.07 / 1.5 | (74.7, -54.7, -24.8) | 104 / 131 | 0 / 0 |
| test_bolus_standard | Field | upper | 383 (5) | 12 (20) | 0.159 / 0.32 / 0.62 | 4.4 | 196 | 0.06 / 0.3 | (-54.7, 10, -33.6) | 71 / 94 | 0 / 0 |
| test_bolus_standard | Field | lower | 393 (4) | 3 (10) | 0.156 / 0.32 / 0.63 | 4.6 | 192 | 0.06 / 0.2 | (-37.5, 3.8, 51.1) | 67 / 89 | 0 / 0 |

### Mating face roughness

| body | sweep | half | mating face mm² | RMS / p99 / max mm | along the axis: RMS / p99 mm | roughest 2 mm patch RMS mm | at | % not measured |
|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 9810 | 0.019 / 0.07 / 0.57 | 0.026 / 0.08 | 0.21 | (27.6, -13.1, -35.8) | 0 |
| chin | Field | lower | 9789 | 0.019 / 0.07 / 0.81 | 0.027 / 0.09 | 0.2 | (27.1, -13.8, -35.7) | 0 |
| ear | Field | upper | 6593 | 0.006 / 0.02 / 0.28 | 0.006 / 0.02 | 0.1 | (-0.3, 32.6, -2.1) | 0 |
| ear | Field | lower | 6590 | 0.006 / 0.02 / 0.22 | 0.006 / 0.02 | 0.1 | (0.6, 31.7, -1.1) | 0 |
| eye | Field | upper | 5303 | 0.007 / 0.03 / 0.23 | 0.007 / 0.03 | 0.07 | (-4.3, 1.2, 29) | 0 |
| eye | Field | lower | 5301 | 0.007 / 0.03 / 0.28 | 0.008 / 0.03 | 0.07 | (-4, 1.1, 29.7) | 0 |
| larynx_large | Field | upper | 29499 | 0.021 / 0.08 / 0.98 | 0.110 / 0.22 | 0.29 | (-98.1, 33.2, -5.8) | 0 |
| larynx_large | Field | lower | 29507 | 0.021 / 0.08 / 0.75 | 0.111 / 0.22 | 0.3 | (-98.1, 33, -5.8) | 0 |
| larynx_small | Field | upper | 11374 | 0.022 / 0.1 / 0.67 | 0.042 / 0.18 | 0.22 | (32.7, -17.6, -26.1) | 0 |
| larynx_small | Field | lower | 11392 | 0.023 / 0.1 / 0.82 | 0.042 / 0.18 | 0.21 | (33.1, -18.4, -25.1) | 0 |
| nose | Field | upper | 4217 | 0.009 / 0.02 / 0.28 | 0.010 / 0.02 | 0.13 | (-0.9, 10.8, -26.1) | 0 |
| nose | Field | lower | 4217 | 0.009 / 0.02 / 0.29 | 0.010 / 0.02 | 0.13 | (-0.9, 10.7, -26.1) | 0 |
| scalp | Field | upper | 14994 | 0.013 / 0.05 / 0.45 | 0.018 / 0.06 | 0.18 | (75, -55, -25.8) | 0 |
| scalp | Field | lower | 15041 | 0.013 / 0.05 / 0.47 | 0.018 / 0.06 | 0.18 | (75, -55.2, -25.8) | 0 |
| test_bolus_standard | Field | upper | 14631 | 0.002 / 0.01 / 0.08 | 0.002 / 0.01 | 0.02 | (63, 11.6, 10.1) | 0 |
| test_bolus_standard | Field | lower | 14640 | 0.002 / 0.01 / 0.08 | 0.002 / 0.01 | 0.02 | (63.1, 11.4, 9.1) | 0 |

### Thin parts

The uncut mould's own row comes first for each body: what was thin before the split.

| body | sweep | half | skin mm² | under 1 mm: mm² (%) | of it made by the cut: mm² (%) | that against cavity / outer wall / channel / more mating face mm² | under 2 mm: mm² (%) | of it made by the cut: mm² (%) | patches the cut made | largest: mm², median mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | uncut mould | - | 61483 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| chin | Field | upper | 38254 | 157.3 (0.41) | 157.3 (0.41) | 157 / 0 / 0 / 0 | 272.5 (0.71) | 272.5 (0.71) | 1 | 155.8, 0.34 | (0.3, -15.4, -21.5) |
| chin | Field | lower | 42749 | 465.2 (1.09) | 465.2 (1.09) | 439 / 26 / 0 / 0 | 736.5 (1.72) | 736.5 (1.72) | 7 | 379, 0.3 | (22.6, 15.3, 22.7) |
| ear | uncut mould | - | 49749 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| ear | Field | upper | 31496 | 0.6 (0) | 0.6 (0) | 1 / 0 / 0 / 0 | 0.9 (0) | 0.9 (0) | 0 | - | - |
| ear | Field | lower | 31370 | 10.2 (0.03) | 10.2 (0.03) | 10 / 0 / 0 / 0 | 12.5 (0.04) | 12.5 (0.04) | 1 | 9.7, 0.25 | (-4.9, 34.2, -26) |
| eye | uncut mould | - | 30717 | 0.1 (0) | - | - | 0.1 (0) | - | - | - | - |
| eye | Field | upper | 19800 | 25.1 (0.13) | 25.1 (0.13) | 25 / 0 / 0 / 0 | 86.8 (0.44) | 86.8 (0.44) | 1 | 25.1, 0.36 | (16.1, -4.1, -16.7) |
| eye | Field | lower | 21467 | 83.9 (0.39) | 83.9 (0.39) | 28 / 0 / 56 / 0 | 258.1 (1.2) | 258 (1.2) | 4 | 56, 0.3 | (-18.2, -1.2, 22.1) |
| larynx_large | uncut mould | - | 191788 | 1.9 (0) | - | - | 1.9 (0) | - | - | - | - |
| larynx_large | Field | upper | 130714 | 490.7 (0.38) | 488.8 (0.37) | 456 / 8 / 24 / 1 | 1232.1 (0.94) | 1230.2 (0.94) | 23 | 157.2, 0.48 | (40.9, -26.2, 22.6) |
| larynx_large | Field | lower | 119901 | 442.3 (0.37) | 442.3 (0.37) | 230 / 0 / 209 / 4 | 850.6 (0.71) | 850.6 (0.71) | 16 | 169.4, 0.45 | (-1.2, -25, 28.2) |
| larynx_small | uncut mould | - | 72186 | 15.1 (0.02) | - | - | 22.3 (0.03) | - | - | - | - |
| larynx_small | Field | upper | 46010 | 360.3 (0.78) | 356 (0.77) | 305 / 13 / 33 / 5 | 595.5 (1.29) | 588.2 (1.28) | 13 | 235.6, 0.65 | (-32.9, -4.9, 6) |
| larynx_small | Field | lower | 48842 | 136 (0.28) | 128.3 (0.26) | 109 / 1 / 19 / 0 | 198.9 (0.41) | 186.7 (0.38) | 8 | 32.8, 0.17 | (33.5, -22.2, -21.8) |
| nose | uncut mould | - | 31934 | 0.2 (0) | - | - | 0.2 (0) | - | - | - | - |
| nose | Field | upper | 18204 | 0.1 (0) | 0.1 (0) | 0 / 0 / 0 / 0 | 0.1 (0) | 0.1 (0) | 0 | - | - |
| nose | Field | lower | 22112 | 6.2 (0.03) | 6 (0.03) | 6 / 0 / 0 / 0 | 9.9 (0.04) | 9.7 (0.04) | 1 | 3.7, 0.25 | (-18, 6.6, 15.2) |
| scalp | uncut mould | - | 152711 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| scalp | Field | upper | 89658 | 442.3 (0.49) | 442.3 (0.49) | 397 / 46 / 0 / 0 | 803 (0.9) | 803 (0.9) | 14 | 235.4, 0.32 | (65.6, -34.7, 10.3) |
| scalp | Field | lower | 92982 | 0 (0) | 0 (0) | 0 / 0 / 0 / 0 | 0 (0) | 0 (0) | 0 | - | - |
| test_bolus_standard | uncut mould | - | 120197 | 0.1 (0) | - | - | 0.1 (0) | - | - | - | - |
| test_bolus_standard | Field | upper | 72071 | 87.9 (0.12) | 87.7 (0.12) | 3 / 0 / 85 / 0 | 101.6 (0.14) | 101.5 (0.14) | 2 | 85.2, 0.18 | (42.2, 3.4, 75.3) |
| test_bolus_standard | Field | lower | 77271 | 9.7 (0.01) | 9.7 (0.01) | 10 / 0 / 0 / 0 | 20.6 (0.03) | 20.6 (0.03) | 1 | 7.3, 0.27 | (62.9, 11.3, 10.4) |

### Land: from the traced line to the outer wall, across the mating face

| body | sweep | half | least mm | at | p10 mm | median mm | % of line under 1 mm | % under 2 mm | % enclosed | % off the face |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 17.82 | (28.4, -11.5, -35.4) | 19 | 25.3 | 0 | 0 | 0 | 0 |
| chin | Field | lower | 17.81 | (28.4, -11.5, -35.4) | 19 | 25.3 | 0 | 0 | 0 | 0 |
| ear | Field | upper | 16.01 | (-4.2, -36.9, 8.9) | 16.7 | 19.1 | 0 | 0 | 1.2 | 9.2 |
| ear | Field | lower | 16.01 | (-4.2, -36.9, 8.9) | 16.7 | 19.1 | 0 | 0 | 0 | 9.2 |
| eye | Field | upper | 15.7 | (23.1, -6.1, -10.8) | 16.6 | 19.9 | 0 | 0 | 1.1 | 0 |
| eye | Field | lower | 15.7 | (23.1, -6.1, -10.8) | 16.6 | 19.8 | 0 | 0 | 1.1 | 0 |
| larynx_large | Field | upper | 18.67 | (113.6, 15.1, -30.3) | 19.6 | 32.3 | 0 | 0 | 11.7 | 2.8 |
| larynx_large | Field | lower | 18.67 | (113.6, 15.1, -30.3) | 19.6 | 32.4 | 0 | 0 | 12 | 2.8 |
| larynx_small | Field | upper | 17.29 | (-4.6, 16.1, 44.8) | 18.1 | 23.4 | 0 | 0 | 32.7 | 0 |
| larynx_small | Field | lower | 17.31 | (-4.6, 16.1, 44.8) | 18.1 | 23.2 | 0 | 0 | 32 | 0 |
| nose | Field | upper | 15.63 | (20.7, 8.8, 17.5) | 15.9 | 16.6 | 0 | 0 | 1.8 | 0 |
| nose | Field | lower | 15.64 | (20.7, 8.8, 17.5) | 15.9 | 16.6 | 0 | 0 | 1.8 | 0 |
| scalp | Field | upper | 17.62 | (-2.6, 1.9, -59.4) | 18.4 | 22.6 | 0 | 0 | 0 | 0 |
| scalp | Field | lower | 17.63 | (-2.6, 1.9, -59.4) | 18.4 | 22.6 | 0 | 0 | 1 | 0 |
| test_bolus_standard | Field | upper | 16.73 | (-65.1, 12.4, -0) | 18.4 | 24.1 | 0 | 0 | 0.5 | 0 |
| test_bolus_standard | Field | lower | 16.73 | (-65.1, 12.4, -0) | 18.4 | 24.2 | 0 | 0 | 0.2 | 0 |

### Thin for its size: each half's thinnest section against its own longest side

| body | sweep | half | half, mm | longest side mm | thinnest section mm | % of the longest side | at | that stretch mm² | half the wall is under mm | % of the longest side | land p10 mm | % of the longest side |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 124.2 × 51 × 105.7 | 124.2 | 14.27 | 11.5 | (-55.8, 17.7, 12.7) | 560 | 31.13 | 25.1 | 19 | 15.3 |
| chin | Field | lower | 124.2 × 50.6 × 105.7 | 124.2 | 8.82 | 7.1 | (1, 14.8, 34) | 1003 | 23.56 | 19 | 19 | 15.3 |
| ear | Field | upper | 32 × 105.6 × 112.5 | 112.5 | 16.07 | 14.3 | (-6.7, -47.1, 2.5) | 748 | 20.53 | 18.3 | 16.7 | 14.9 |
| ear | Field | lower | 34.7 × 105.5 × 112.5 | 112.5 | 13.19 | 11.7 | (5.4, 43.9, 18.8) | 670 | 19.26 | 17.1 | 16.7 | 14.9 |
| eye | Field | upper | 77.8 × 32.3 × 90.7 | 90.7 | 12.79 | 14.1 | (-32.8, -1.7, 11) | 479 | 21.83 | 24.1 | 16.6 | 18.3 |
| eye | Field | lower | 78.3 × 31.3 × 90.7 | 90.7 | 12.43 | 13.7 | (-16.7, -1.4, 31.7) | 327 | 21.37 | 23.6 | 16.6 | 18.3 |
| larynx_large | Field | upper | 265.8 × 97.5 × 147.3 | 265.8 | 18.05 | 6.8 | (-120.7, 24.2, 7.9) | 2386 | 39.36 | 14.8 | 19.6 | 7.4 |
| larynx_large | Field | lower | 265.8 × 96.7 × 147.3 | 265.8 | 17.67 | 6.6 | (120.1, -15.3, -64.3) | 1101 | 41.99 | 15.8 | 19.6 | 7.4 |
| larynx_small | Field | upper | 115.4 × 75.2 × 124.4 | 124.4 | 13.37 | 10.7 | (-47.1, 6.1, -41.1) | 888 | 28.91 | 23.2 | 18.1 | 14.6 |
| larynx_small | Field | lower | 115.4 × 67.1 × 124.4 | 124.4 | 15.81 | 12.7 | (54.1, -30.8, -7.7) | 512 | 30.37 | 24.4 | 18.1 | 14.6 |
| nose | Field | upper | 72.7 × 43.8 × 84 | 84 | 14.92 | 17.8 | (-29.8, 5.5, 27.6) | 234 | 20.93 | 24.9 | 15.9 | 18.9 |
| nose | Field | lower | 72.7 × 46.7 × 84 | 84 | 15.74 | 18.7 | (33.2, -8.1, 1.4) | 193 | 32.78 | 39 | 15.9 | 18.9 |
| scalp | Field | upper | 184 × 96.5 × 155.1 | 184 | 16.22 | 8.8 | (-83, -29.3, 48.2) | 1174 | 23.87 | 13 | 18.4 | 10 |
| scalp | Field | lower | 185.3 × 90 × 155.1 | 185.3 | 18.34 | 9.9 | (-1.4, -7.2, 68.9) | 1269 | 37.18 | 20.1 | 18.4 | 9.9 |
| test_bolus_standard | Field | upper | 162.4 × 51.5 × 169 | 169 | 17.56 | 10.4 | (-75.3, 14.2, -3.5) | 1079 | 24.62 | 14.6 | 18.4 | 10.9 |
| test_bolus_standard | Field | lower | 162.3 × 62.3 × 169 | 169 | 17.01 | 10.1 | (72.8, 5.8, -9.2) | 1390 | 26.33 | 15.6 | 18.4 | 10.9 |

### Standing: each half on the mould's two flat ends

| body | sweep | half | stands better on | tips at ° | height ÷ narrowest footprint | height mm | narrowest footprint mm | base: contact mm², tips at °, slenderness | top: contact mm², tips at °, slenderness | centre of mass |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | base | 21 | 2.3 | 105.7 | 46.9 | 4561, 21, 2.3 | 1940, 1.2, 5.5 | (0.9, 16.9, -9.1) |
| chin | Field | lower | top | 26.9 | 2.2 | 105.7 | 48.3 | 2044, 11, 3 | 4581, 26.9, 2.2 | (-0.2, -9.4, 8.1) |
| ear | Field | upper | top | 12.7 | 3.8 | 112.5 | 29.3 | 1878, 9.2, 4.7 | 2196, 12.7, 3.8 | (-10.8, 4.2, 1.7) |
| ear | Field | lower | base | 14.6 | 3.6 | 112.5 | 31.2 | 2329, 14.6, 3.6 | 1912, 10.7, 3.9 | (10.5, -4.7, -2.5) |
| eye | Field | upper | base | 13.3 | 3.5 | 90.7 | 26 | 1399, 13.3, 3.5 | 1346, 12.4, 3.5 | (4.1, 5.9, 1) |
| eye | Field | lower | top | 15.7 | 3.2 | 90.7 | 28.6 | 1704, 15.6, 3.4 | 1702, 15.7, 3.2 | (-3.5, -15.3, 1.3) |
| larynx_large | Field | upper | base | 29.6 | 1.8 | 147.3 | 82.7 | 14945, 29.6, 1.8 | 11209, 26.6, 1.8 | (2.1, 21.4, -11.7) |
| larynx_large | Field | lower | top | 27.4 | 2 | 147.3 | 75.4 | 6917, 11.2, 2.9 | 10592, 27.4, 2 | (-0.2, -19.1, -1.1) |
| larynx_small | Field | upper | base | 16.6 | 3 | 124.4 | 42.1 | 3004, 16.6, 3 | 2771, 12.3, 3 | (8, 20.4, -2.3) |
| larynx_small | Field | lower | top | 22.3 | 2.1 | 124.4 | 58.2 | 3841, 21.5, 2.5 | 3990, 22.3, 2.1 | (8.1, -11.1, 0.8) |
| nose | Field | upper | base | 12.6 | 3.5 | 84 | 24.2 | 1297, 12.6, 3.5 | 1160, 10.2, 3.7 | (0.1, 16.6, -1) |
| nose | Field | lower | top | 26.2 | 2 | 84 | 42.9 | 2279, 24.2, 2 | 2363, 26.2, 2 | (-0.2, -10, 0.3) |
| scalp | Field | upper | base | 21.9 | 2.4 | 155.1 | 64.1 | 5988, 21.9, 2.4 | 6414, 19.6, 2.6 | (-2.2, 8.9, 1.8) |
| scalp | Field | lower | base | 21.5 | 2.1 | 155.1 | 72.7 | 6509, 21.5, 2.1 | 6001, 16, 2.4 | (3.5, -29.6, -0.2) |
| test_bolus_standard | Field | upper | base | 9.1 | 5 | 169 | 33.5 | 3927, 9.1, 5 | 3698, 8, 5.4 | (2.9, 15, -2.4) |
| test_bolus_standard | Field | lower | top | 16.2 | 3.2 | 169 | 53.3 | 5352, 15, 3.3 | 5512, 16.2, 3.2 | (-4.1, -17.3, 0.1) |

### Holes through the mating face

| body | sweep | half | holes | rim in all mm | largest: rim mm | at | nearest to the cavity's edge mm | at | channels up through the land |
|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 0 | 0 | - | - | - | - | 0 |
| chin | Field | lower | 0 | 0 | - | - | - | - | 0 |
| ear | Field | upper | 0 | 0 | - | - | - | - | 0 |
| ear | Field | lower | 0 | 0 | - | - | - | - | 0 |
| eye | Field | upper | 0 | 0 | - | - | - | - | 0 |
| eye | Field | lower | 0 | 0 | - | - | - | - | 0 |
| larynx_large | Field | upper | 0 | 0 | - | - | - | - | 3 |
| larynx_large | Field | lower | 0 | 0 | - | - | - | - | 2 |
| larynx_small | Field | upper | 0 | 0 | - | - | - | - | 0 |
| larynx_small | Field | lower | 0 | 0 | - | - | - | - | 0 |
| nose | Field | upper | 0 | 0 | - | - | - | - | 0 |
| nose | Field | lower | 0 | 0 | - | - | - | - | 0 |
| scalp | Field | upper | 0 | 0 | - | - | - | - | 0 |
| scalp | Field | lower | 0 | 0 | - | - | - | - | 0 |
| test_bolus_standard | Field | upper | 0 | 0 | - | - | - | - | 0 |
| test_bolus_standard | Field | lower | 0 | 0 | - | - | - | - | 0 |

### Knife edges: the edge each half has where its mating face leaves the mould

| body | sweep | half | exit curve mm | sharpest ° (over 1 mm of it) | median ° | under 30°: mm (%) | under 45°: mm (%) | under 60°: mm (%) | under 45°: on the side wall / on the top or base mm | stretches under 45°: number, longest mm | at | stretches under 60°: number, longest mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 437 | 83 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| chin | Field | lower | 458 | 54 | 90 | 0 (0) | 0 (0) | 34.4 (7.5) | 0 / 0 | 0, 0 | - | 4, **14.3** | (-59.3, 6.2, -46.1) |
| ear | Field | upper | 398 | 88 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| ear | Field | lower | 404 | 63 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| eye | Field | upper | 336 | 68 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| eye | Field | lower | 332 | 85 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| larynx_large | Field | upper | 845 | 59 | 90 | 0 (0) | 0 (0) | 8.4 (1) | 0 / 0 | 0, 0 | - | 2, **5.6** | (-128.1, 23.8, 10.2) |
| larynx_large | Field | lower | 835 | 75 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| larynx_small | Field | upper | 480 | 57 | 90 | 0 (0) | 0 (0) | 19.7 (4.1) | 0 / 0 | 0, 0 | - | 1, **19.7** | (-51.3, 7.3, -52.7) |
| larynx_small | Field | lower | 484 | 69 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| nose | Field | upper | 242 | 83 | 88 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| nose | Field | lower | 228 | 85 | 92 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| scalp | Field | upper | 686 | 57 | 90 | 0 (0) | 0 (0) | 60.6 (8.8) | 0 / 0 | 0, 0 | - | 12, **25.9** | (-87, -27.9, 65.3) |
| scalp | Field | lower | 666 | 86 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| test_bolus_standard | Field | upper | 642 | 85 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| test_bolus_standard | Field | lower | 651 | 70 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |

### Thin end: how thick each half is along the pull where it is thinnest

| body | sweep | half | pull off square ° | a face square to the pull would leave, of the wall | wall mm | thin end: of the wall (mm) | where | mating face's lean there ° | at the top: of the wall (mm; median across the width mm) | at the base: of the wall (mm; median mm) | between the ends: of the wall (mm) | at | the mould's own wall behind the cavity, along the pull: of the wall (mm) | by area: thin end mm² ÷ thick end mm² |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 6.6 | 0.88 | 16.4 | 0.89 (14.5) | between the ends | -1 | 0.95 (15.6; 16.1) | 1.91 (31.4; 42) | 0.89 (14.5) | (-14.8, 10, 30.7) | 0.99 (16.2) | top 1940 ÷ 4561 = 0.43 |
| chin | Field | lower | 6.6 | 0.88 | 16.4 | **0.72** (11.9) | at the base | 10 | 1.59 (26.1; 46.3) | 0.72 (11.9; 20.1) | 0.72 (11.9) | (-47.7, -3.6, -52.8) | 0.99 (16.3) | base 2044 ÷ 4581 = 0.45 |
| ear | Field | upper | 0 | 1.00 | 16.2 | 1.06 (17.1) | between the ends | 4 | 1.11 (17.9; 25.9) | 1.11 (17.9; 18.9) | 1.06 (17.1) | (-2.8, 36.3, -24.6) | 0.99 (16) | base 1878 ÷ 2196 = 0.86 |
| ear | Field | lower | 0 | 1.00 | 16.2 | 0.85 (13.8) | at the top | -2 | 0.85 (13.8; 19.8) | 1.28 (20.7; 26) | 0.85 (13.8) | (16.1, 32.9, 55.8) | 0.99 (16) | top 1912 ÷ 2329 = 0.82 |
| eye | Field | upper | 0 | 1.00 | 15.88 | 0.87 (13.8) | at the top | 2 | 0.87 (13.8; 21.7) | 1.07 (17; 22.2) | 0.87 (13.8) | (-20.6, 9.6, 46.4) | 0.99 (15.7) | top 1346 ÷ 1399 = 0.96 |
| eye | Field | lower | 0 | 1.00 | 15.88 | 1.15 (18.3) | between the ends | 1 | 1.33 (21.1; 26.7) | 1.45 (23; 25.3) | 1.15 (18.3) | (20.8, -17.9, 7.7) | 0.99 (15.7) | top 1702 ÷ 1704 = 1.00 |
| larynx_large | Field | upper | 1.9 | 0.97 | 18.44 | 0.95 (17.5) | between the ends | -4 | 1.27 (23.5; 45.2) | 1.82 (33.5; 64.3) | 0.95 (17.5) | (-113.6, 11.6, 7.8) | 1 (18.4) | top 11209 ÷ 14945 = 0.75 |
| larynx_large | Field | lower | 1.9 | 0.97 | 18.44 | 0.85 (15.7) | at the base | 3 | 1.61 (29.6; 42.1) | 0.85 (15.7; 31.8) | 0.85 (15.7) | (114.6, -5.9, -80.5) | 1 (18.4) | base 6917 ÷ 10592 = 0.65 |
| larynx_small | Field | upper | 0 | 1.00 | 16.37 | 1.02 (16.6) | at the base | -3 | 1.27 (20.7; 29.5) | 1.02 (16.6; 29.9) | 1.02 (16.7) | (-38.7, 6.8, -62.4) | 0.98 (16) | top 2771 ÷ 3004 = 0.92 |
| larynx_small | Field | lower | 0 | 1.00 | 16.37 | 0.96 (15.6) | between the ends | -7 | 1.37 (22.4; 28.2) | 1.37 (22.4; 33.7) | 0.96 (15.6) | (36.8, -10.3, -10.9) | 0.97 (15.9) | base 3841 ÷ 3990 = 0.96 |
| nose | Field | upper | 0 | 1.00 | 15.79 | 1.05 (16.6) | at the top | -2 | 1.05 (16.6; 19.3) | 1.12 (17.7; 21) | 1.05 (16.6) | (-21.2, 8.5, 41.7) | 0.99 (15.6) | top 1160 ÷ 1297 = 0.89 |
| nose | Field | lower | 0 | 1.00 | 15.79 | 1.22 (19.3) | between the ends | -1 | 1.82 (28.8; 38.2) | 1.7 (26.9; 38.5) | 1.22 (19.3) | (22, -7.9, 0.4) | 0.98 (15.5) | base 2279 ÷ 2363 = 0.96 |
| scalp | Field | upper | 0 | 1.00 | 17.27 | **0.50** (8.7) | at the top | 3 | 0.5 (8.7; 44.7) | 0.74 (12.7; 39.6) | 0.5 (8.7) | (-80.3, -31.7, 77.8) | 1 (17.2) | base 5988 ÷ 6414 = 0.93 |
| scalp | Field | lower | 0 | 1.00 | 17.27 | 0.93 (16) | between the ends | 0 | 0.93 (16; 21.1) | 1.34 (23.2; 25.7) | 0.93 (16) | (-19.8, -38.5, 77.1) | 0.98 (16.9) | top 6001 ÷ 6509 = 0.92 |
| test_bolus_standard | Field | upper | 0 | 1.00 | 17.02 | 1.04 (17.7) | between the ends | -3 | 1.25 (21.3; 23.1) | 1.28 (21.9; 24) | 1.04 (17.7) | (-64, 21.2, -14.6) | 0.99 (16.8) | top 3698 ÷ 3927 = 0.94 |
| test_bolus_standard | Field | lower | 0 | 1.00 | 17.02 | 1.04 (17.7) | at the base | -2 | 1.18 (20; 39.8) | 1.04 (17.7; 40.5) | 1.04 (17.7) | (59.2, -22.2, -85.1) | 0.99 (16.8) | base 5352 ÷ 5512 = 0.97 |

### Curving: the mating face against its line

| body | sweep | height range along the axis: face mm (line mm) | overshoot mm | off flat RMS / max: face mm | line mm | face − line RMS mm | bend ° over 10 mm: face mean / p90 (line's climb) |
|---|---|---|---|---|---|---|---|
| chin | Field | 37.4 (35.1) | 2.3 | 7.3 / 18.7 | 8.8 / 16 | -1.4 | 11.2 / 25.2 (14.3) |
| ear | Field | 18.7 (18.6) | 0.1 | 1.9 / 6.6 | 1.8 / 4.1 | 0.1 | 3 / 5.8 (6.3) |
| eye | Field | 17.1 (17) | 0.1 | 2.4 / 8.1 | 3.5 / 7 | -1.1 | 7.6 / 14.6 (15.9) |
| larynx_large | Field | 79.4 (78.5) | 0.8 | 20.4 / 40.7 | 21.4 / 42.1 | -1 | 11 / 21.9 (21) |
| larynx_small | Field | 53.1 (51.3) | 1.8 | 10.3 / 29.9 | 12.1 / 26.4 | -1.8 | 12.7 / 22.2 (19.7) |
| nose | Field | 15.1 (15.1) | 0 | 2.5 / 8.5 | 4.1 / 7.5 | -1.5 | 8.7 / 18.2 (17.8) |
| scalp | Field | 76.5 (75.6) | 0.9 | 13.8 / 37.3 | 17.1 / 33.6 | -3.4 | 9.4 / 19.8 (7.2) |
| test_bolus_standard | Field | 24.4 (24.4) | 0 | 2.8 / 8.9 | 3.7 / 7.8 | -0.9 | 2.6 / 5.4 (7.6) |

### What the quality measures cost, ms

| body | line and uncut mould | Loft halves | Field halves |
|---|---|---|---|
| chin | 64 | - | 2202 |
| ear | 43 | - | 1210 |
| eye | 27 | - | 1019 |
| larynx_large | 175 | - | 16927 |
| larynx_small | 68 | - | 2796 |
| nose | 36 | - | 909 |
| scalp | 474 | - | 6177 |
| test_bolus_standard | 120 | - | 4893 |

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Bisector, solid surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|---|
| chin | 397 | - / - | - / - | - / - | - / - | 815 / 329 |
| ear | 344 | - / - | - / - | - / - | - / - | 699 / 253 |
| eye | 174 | - / - | - / - | - / - | - / - | 299 / 193 |
| larynx_large | 5197 | - / - | - / - | - / - | - / - | 2176 / 1474 |
| larynx_small | 1280 | - / - | - / - | - / - | - / - | 1008 / 412 |
| nose | 150 | - / - | - / - | - / - | - / - | 190 / 154 |
| scalp | 1307 | - / - | - / - | - / - | - / - | 2144 / 750 |
| test_bolus_standard | 1694 | - / - | - / - | - / - | - / - | 1591 / 539 |
