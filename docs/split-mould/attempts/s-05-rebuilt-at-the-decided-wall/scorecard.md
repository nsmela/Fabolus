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
| chin | 1 / 1 | 151 | 57.5 / 13.5 | 20.1 / 5.2 | 38.8 | 67 | 0.01 / 0.24 | 0 | 0.53 | 0 | 0 | 12.8 | 12.6 | 1 / 0 / 76 / 17.8 (all loops) |
| ear | 1 / 1 | 137 | 54.8 / 16.3 | 18.3 / 2.9 | 6.7 | 18 | 0.01 / 0.14 | 0 | 0.54 | 0 | 0 | 0 | 0 | 0 / 0 / 18 / 0 (all loops) |
| eye | 1 / 1 | 89 | 52.6 / 15.4 | 36 / 7.2 | 15.5 | 45 | 0.02 / 0.27 | 2.2 | 0.49 | 0 | 0 | 0 | 7 | 0 / 0 / 52 / 3.4 (all loops) |
| larynx_large | 2 / 2 | 473 | 55.5 / 13.9 | 23.2 / 4 | 106.8 | 89 | 0.02 / 0.34 | 0.6 | 0.33 | 331 | 1 | 181.4 | 14.9 | 147 / 8 / 85 / 205.2 (all loops) |
| ↳ loop 1 | 2 / 2 | 92 | 30.6 / 11.2 | 17.9 / 5.6 | 19.3 | 70 | 0.02 / 0.35 | 5.4 | 0.29 | 0 | 0 | 16.7 |  |  |
| larynx_small | 2 / 2 | 222 | 61.2 / 12.4 | 15.2 / 4 | 46 | 69 | 0.03 / 0.44 | 0.9 | 0.51 | 0 | 0 | 71.7 | 11 | 0 / 0 / 73 / 96.2 (all loops) |
| ↳ loop 1 | 2 / 2 | 148 | 38.9 / 11.2 | 11.6 / 3.6 | 14.5 | 53 | 0.03 / 0.22 | 0 | 0.69 | 0 | 0 | 3 |  |  |
| nose | 1 / 1 | 80 | 33.1 / 13.5 | 15.3 / 4.8 | 14.2 | 41 | 0.02 / 0.1 | 0 | 0.5 | 0 | 0 | 0 | 0 | 0 / 0 / 41 / 0 (all loops) |
| scalp | 1 / 1 | 223 | 47.8 / 6.6 | 6.4 / 2.1 | 68 | 50 | 0.01 / 0.05 | 0 | 0.58 | 0 | 0 | 18.4 | 10.3 | 0 / 0 / 59 / 76.8 (all loops) |
| test_bolus_standard | 1 / 1 | 251 | 30.6 / 9.1 | 7.4 / 2.1 | 12.9 | 24 | 0.01 / 0.06 | 0 | 0.6 | 0 | 0 | 0 | 0 | 0 / 0 / 24 / 0 (all loops) |

## Line consistency: median / max distance from the first trace, mm

| body | run twice | opened again | saved and reopened | turned 30° | turned 60° | turned 90° |
|---|---|---|---|---|---|---|
| chin | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.027 / 1.036 | 0.000 / 0.001 | 0.000 / 0.000 |
| ear | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.042 / 0.423 | 0.038 / 0.821 | 0.000 / 0.000 |
| eye | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.086 / 4.780 | 0.086 / 4.780 | 0.000 / 0.000 |
| larynx_large | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.028 / 0.849 | 0.028 / 0.849 | 0.000 / 0.000 |
| larynx_small | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.066 / 4.814 | 0.001 / 0.085 | 0.000 / 0.000 |
| nose | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.015 / 0.525 | 0.015 / 0.525 | 0.000 / 0.000 |
| scalp | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.002 / 0.040 | 0.000 / 0.001 | 0.000 / 0.000 |
| test_bolus_standard | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.001 | 0.000 / 0.000 | 0.000 / 0.000 |

## Flange flatness (whole flange in brackets)

| body | sweep | median ° | p90 ° | max ° | % area past 45° | steep area by cause, mm² |
|---|---|---|---|---|---|---|
| chin | Field | 26.7 (26.6) | 34.7 (46.4) | 79.2 (83.4) | 3.2 (11.1) | line climb 246.6, neither 66.6 |
| ear | Field | 3.5 (4.3) | 6.8 (16.7) | 40.1 (40.1) | 0 (0) |  |
| eye | Field | 6.7 (5.8) | 15.6 (19.1) | 61.6 (65.4) | 0.3 (0.3) | line climb 6.4, neither 9.1 |
| larynx_large | Field | 26 (25.5) | 57.8 (60.4) | 87.6 (87.6) | 19.5 (19.1) | line climb 3501, neither 2204.1 |
| larynx_small | Field | 24.2 (24.5) | 42.1 (54.4) | 76.6 (79.3) | 7.7 (16.3) | line climb 530.2, neither 324.9 |
| nose | Field | 8.8 (10.2) | 19.5 (49.8) | 48.3 (61.6) | 0 (14.3) | neither 0.2 |
| scalp | Field | 22.9 (26.4) | 35.6 (60.5) | 66.4 (80.4) | 3.4 (19.8) | line climb 418.2, neither 83.3 |
| test_bolus_standard | Field | 4.3 (7.2) | 9.4 (30.1) | 28.4 (47.7) | 0 (0) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Field | 0.2 / 15.2 / 54 | 0.3 / 20.3 / 67.5 |
| ear | Field | 0.1 / 5 / 36.5 | 0.1 / 5.6 / 46.4 |
| eye | Field | 0.4 / 9.8 / 49.6 | 0.3 / 12.1 / 41.6 |
| larynx_large | Field | 0.7 / 25.9 / 119.3 | 0.6 / 25.2 / 138.6 |
| larynx_small | Field | 0.8 / 17.1 / 75.9 | 0.9 / 24.3 / 107.8 |
| nose | Field | 0.5 / 7.8 / 25.2 | 0.5 / 8.6 / 24.9 |
| scalp | Field | 0.5 / 10.4 / 51 | 0.5 / 14.4 / 57.8 |
| test_bolus_standard | Field | 0.1 / 4.5 / 15.8 | 0.1 / 4.4 / 21 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | 2 (50.1 / 49.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.1 / 49.7 |
| ear | Field | 2 (50.8 / 49.1) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.8 / 49.1 |
| eye | Field | 2 (50.9 / 48.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.9 / 48.9 |
| larynx_large | Field | 2 (51.3 / 48.7) | 2 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51.3 / 48.7 |
| larynx_small | Field | 2 (51.3 / 48.6) | 4 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51.3 / 48.6 |
| nose | Field | 2 (58.2 / 41.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 58.2 / 41.7 |
| scalp | Field | 2 (55.3 / 44.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.3 / 44.7 |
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
| chin | Field | 16.4 / 16.4 (13.2%) rebuilt | 5.4 (6.66) | 15.3; 19.0 / 25.3 (0) | 22 (2.2) | **0.24**, 3.8 | 0.28, 2.1 | **54** | 0.08, 0.20 | **1030** (709, 0.26) | 0 | 50; **43** (9); 0 | 0.95 (15.6) / **0.57** (9.3); 26 | **8.8**; **5.8**, -1.6 | noisy line, sharp lip, thin flap, knife edge, thin end, curved line, curved face |
| ear | Field | 16.2 / 16.2 (14.4%) rebuilt | 11.9 (13.41) | 14.8; 16.7 / 19.1 (0) | 12 (4.3) | **0.25**, **7.3** | 0.31, 0.9 | 0 | 0.02, 0.11 | 6 (5, 0.28) | 0 | 88; 0 (0); 0 | 1.07 (17.3) / 0.92 (14.9); 3 | 1.8; 0.8, -0.2 | noisy line |
| eye | Field | 15.88 / 15.88 (17.5%) rebuilt | 14.4 (13.11) | 18.3; 16.6 / 20.0 (0) | 13 (3.7) | **0.29**, **5.2** | 0.35, 1.2 | 5 | 0.05, 0.14 | **176** (71, 0.35) | 0 | 77; 0 (0); 0 | 0.99 (15.7) / 1.14 (18); 0 | 3.5; 0.0, -1.3 | noisy line, thin flap |
| larynx_large | Field | 18.44 / 18.44 (6.9%) rebuilt | 5.9 (15.64) | 7.4; 19.6 / 30.4 (0) | 29 (1.8) | **0.28**, **6.2** | 0.34, **6.2** | 8 | **0.12**, **0.32** | **1043** (497, 0.28) | 0 | 57; **50** (6); 0 | 0.82 (15.1) / 0.84 (15.4); 22 | **21.4**; 0.5, -0.8 | noisy line, off the line, rough, thin flap, knife edge, curved line |
| larynx_small | Field | 16.37 / 16.37 (13.2%) rebuilt | 13.2 (16.38) | 14.5; 18.1 / 22.6 (0) | 17 (3.1) | **0.28**, **8.2** | 0.30, 2.3 | **11** | **0.10**, **0.20** | **508** (179, 0.47) | 0 | 59; **3** (1); 0 | 1.22 (20) / 0.94 (15.4); 4 | **12.1**; 1.6, -1.5 | noisy line, sharp lip, rough, thin flap, knife edge, curved line |
| nose | Field | 15.79 / 15.79 (18.8%) rebuilt | 17.9 (15.03) | 18.9; 15.9 / 16.6 (0) | 13 (3.5) | **0.24**, **6.5** | 0.25, 0.4 | 0 | 0.03, 0.07 | 10 (5, 0.34) | 0 | 80; 0 (0); 0 | 1.05 (16.6) / 1.23 (19.4); 3 | 4.1; 0.0, -1.5 | noisy line |
| scalp | Field | 17.27 / 17.27 (9.3%) rebuilt | 9.3 (17.25) | 9.9; 18.4 / 22.2 (0) | 21 (2.5) | 0.12, 0.4 | 0.13, 1.3 | **34** | 0.05, 0.13 | **982** (946, 0.22) | 0 | 65; 0 (0); 0 | 0.95 (16.3) / 0.97 (16.7); 4 | **17.1**; 1.0, -3.4 | sharp lip, thin flap, curved line |
| test_bolus_standard | Field | 17.02 / 17.02 (10.1%) rebuilt | 10.1 (17.07) | 10.9; 18.3 / 24.1 (0) | **9** (5.5) | 0.17, 3.2 | 0.16, 0.4 | 0 | 0.02, 0.06 | 12 (9, 0.24) | 0 | 85; 0 (0); 0 | 1.03 (17.6) / 1.08 (18.4); 1 | 3.7; 0.1, -1.1 | would tip |

## Height field: where the body is really parted

Every other sweep's flange starts at the traced line, so it parts the body on it. A height field parts the body
where its surface meets the skin, which is the traced line only where the surface was held to it. The rim wall
is the strip between the rim's two creases, about a millimetre wide; the traced line's own figure beside it is
what the test makes of a line known to be in the wall.

| body | slope limit ° | held to the line (within mm) | cell mm | parted along mm (traced mm) | off the traced line: mean / p90 / max mm | % of its length past 1 mm | % past 3 mm | % outside the rim wall (the traced line by the same test) |
|---|---|---|---|---|---|---|---|---|
| chin | 90 | yes (its range in a cell) | 1 | 304 (291) | 0.11 / 0.23 / 2.2 | 2.7 | 0 | 8.5 (4.5) |
| ear | 90 | yes (its range in a cell) | 1 | 265 (260) | 0.06 / 0.18 / 0.9 | 0 | 0 | 14.9 (8.9) |
| eye | 90 | yes (its range in a cell) | 1 | 177 (174) | 0.08 / 0.16 / 1.1 | 0.2 | 0 | 17.4 (14.6) |
| larynx_large | 90 | yes (its range in a cell) | 1 | 1036 (964) | 0.71 / 2.93 / 6.2 | 19.9 | 9.9 | 5 (3.4) |
| larynx_small | 90 | yes (its range in a cell) | 1 | 520 (489) | 0.22 / 0.88 / 2.2 | 7 | 0 | 60.9 (57.5) |
| nose | 90 | yes (its range in a cell) | 1 | 170 (169) | 0.05 / 0.13 / 0.5 | 0 | 0 | 6.5 (6) |
| scalp | 90 | yes (its range in a cell) | 1 | 504 (500) | 0.03 / 0.05 / 1.4 | 0.5 | 0 | 11.5 (11.1) |
| test_bolus_standard | 90 | yes (its range in a cell) | 1 | 414 (413) | 0.02 / 0.05 / 0.4 | 0 | 0 | 14.7 (14.5) |

## Height field: the axis it is built on, and the line along it

A height field through the line is at least as steep as the line climbs, and cannot follow two stretches of
line that lie one over the other. Both are the line seen along the axis, so this is the floor under the sweep.

| body | axis chosen for | off the line's fitted normal ° | footprint crossings (one loop over another) | line past 45° mm | steepest climb ° | height range mm | least skin held wrong over this axis, % of body |
|---|---|---|---|---|---|---|---|
| chin | the line's plane | 0 | 0 (0) | 17.8 | 75.7 | 29.8 | 0.2 |
| ear | the line's plane | 0 | 0 (0) | 0 | 18.3 | 6.7 | 0 |
| eye | the line's plane | 0 | 0 (0) | 3.4 | 52 | 12.2 | 0.1 |
| larynx_large | the line's plane | 0 | 8 (0) | 205.2 | 84.5 | 84.9 | 2 |
| larynx_small | the line's plane | 0 | 0 (0) | 96.2 | 72.6 | 42.9 | 0.3 |
| nose | the line's plane | 0 | 0 (0) | 0 | 40.5 | 14.2 | 0.1 |
| scalp | the line's plane | 0 | 0 (0) | 76.8 | 58.7 | 54.6 | 0 |
| test_bolus_standard | the line's plane | 0 | 0 (0) | 0 | 23.8 | 12.9 | 0.1 |

## Cavity: the body's own skin a half holds the wrong way round

Skin facing down the axis in the half that lifts off up it, or up in the half that comes away down: the cast has
to be flexed out of it whatever the flange does. The last column is the least any height field over this axis
could leave, so the part of the figure that belongs to the body and the axis rather than to the split.

| body | sweep | body skin mm² | held, upper / lower half mm² | % of body | held past 10° mm² | % of body | least possible over this axis mm² (% of body), past 10° mm² (%) |
|---|---|---|---|---|---|---|---|
| chin | Field | 13313 | 167 / 603 | 5.8 | 714 | 5.4 | 8 (0.1), 5 (0) |
| ear | Field | 11035 | 132 / 143 | 2.5 | 95 | 0.9 | 5 (0), 5 (0) |
| eye | Field | 4711 | 143 / 190 | 7.1 | 208 | 4.4 | 0 (0), 0 (0) |
| larynx_large | Field | 44343 | 2288 / 1732 | 9.1 | 3208 | 7.2 | 659 (1.5), 250 (0.6) |
| larynx_small | Field | 13617 | 691 / 174 | 6.4 | 520 | 3.8 | 18 (0.1), 5 (0) |
| nose | Field | 5950 | 35 / 105 | 2.3 | 37 | 0.6 | 4 (0.1), 0 (0) |
| scalp | Field | 41998 | 1205 / 1 | 2.9 | 1062 | 2.5 | 27 (0.1), 0 (0) |
| test_bolus_standard | Field | 32727 | 581 / 626 | 3.7 | 390 | 1.2 | 39 (0.1), 0 (0) |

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
| chin | 0 | 291 | 0.236 / 0.56 / 0.99 | (-43.4, 17.5, -18.6) | 11 (3.8) | 119 | 386 | 8.8 / 16 |
| ear | 0 | 260 | 0.254 / 0.51 / 1.1 | (0.9, 27.9, 0.4) | 19 (7.3) | 278 | 488 | 1.8 / 4.1 |
| eye | 0 | 174 | 0.286 / 0.64 / 0.96 | (22.6, -6.1, -12.7) | 9 (5.2) | 160 | 503 | 3.5 / 7.1 |
| larynx_large | 0 | 852 | 0.274 / 0.58 / 1.12 | (46.3, -1.5, 24.9) | 51 (6) | 211 | 489 |  |
| ↳ | 1 | 112 | 0.349 / 0.73 / 0.92 | (18, -7.2, -46.8) | 9 (8) | 189 | 617 |  |
| ↳ | all | 964 | 0.284 / 0.6 / 1.12 | (46.3, -1.5, 24.9) | 60 (6.2) | 208 | 504 | 21.4 / 42.3 |
| larynx_small | 0 | 335 | 0.256 / 0.5 / 1.01 | (-32.4, -4.6, -6.2) | 24 (7.2) | 199 | 502 |  |
| ↳ | 1 | 155 | 0.316 / 0.59 / 0.88 | (4.4, 9, -23.7) | 16 (10.3) | 264 | 643 |  |
| ↳ | all | 489 | 0.276 / 0.52 / 1.01 | (-32.4, -4.6, -6.2) | 40 (8.2) | 220 | 546 | 12.1 / 26.4 |
| nose | 0 | 169 | 0.236 / 0.44 / 0.64 | (-19.8, 5.8, 13.3) | 11 (6.5) | 131 | 454 | 4.1 / 7.5 |
| scalp | 0 | 500 | 0.118 / 0.12 / 0.92 | (-72.7, -54.8, -24.1) | 2 (0.4) | 34 | 140 | 17.1 / 33.6 |
| test_bolus_standard | 0 | 413 | 0.167 / 0.36 / 0.66 | (32.1, 4.4, 59.5) | 13 (3.2) | 175 | 336 | 3.7 / 7.8 |

### The line as cut: the edge where the mating face meets the cavity

| body | sweep | half | length mm (pieces) | fragments (mm) | wobble RMS / p95 / max mm | sharp turns per 100 mm | zigzag ° per 100 mm | off the traced line: mean / max mm | furthest off at | lip angle: p10 / median ° | % of edge with a lip under 30° / 45° |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 309 (2) | 2 (4) | 0.271 / 0.65 / 1.37 | 5.5 | 290 | 0.17 / 2.1 | (-44.7, 17.2, -20.5) | 24 / 150 | 15 / 18 |
| chin | Field | lower | 304 (1) | 2 (6) | 0.276 / 0.68 / 1.35 | 5.9 | 293 | 0.18 / 2.1 | (-44.8, 17.2, -20.5) | 20 / 29 | 54 / 66 |
| ear | Field | upper | 223 (5) | 12 (19) | 0.283 / 0.57 / 1.14 | 11.2 | 393 | 0.1 / 0.9 | (-2.4, 37, -10.7) | 77 / 98 | 0 / 0 |
| ear | Field | lower | 236 (4) | 3 (4) | 0.305 / 0.61 / 1.14 | 10.6 | 414 | 0.1 / 0.8 | (-2.3, 37, -11) | 69 / 86 | 0 / 0 |
| eye | Field | upper | 176 (2) | 3 (5) | 0.348 / 0.78 / 1.33 | 8.5 | 279 | 0.12 / 1.2 | (-15.3, -2.9, 18.2) | 65 / 104 | 5 / 7 |
| eye | Field | lower | 175 (1) | 0 (0) | 0.334 / 0.74 / 1.07 | 9.2 | 292 | 0.12 / 1.1 | (8.9, -1.9, 29.3) | 55 / 81 | 0 / 5 |
| larynx_large | Field | upper | 1036 (7) | 7 (4) | 0.333 / 0.63 / 1.44 | 10.3 | 429 | 0.72 / 6.2 | (46.3, -28.6, 40.1) | 34 / 85 | 8 / 21 |
| larynx_large | Field | lower | 1030 (8) | 12 (11) | 0.338 / 0.64 / 1.37 | 10.1 | 411 | 0.73 / 6.2 | (46.3, -28.6, 40.1) | 48 / 101 | 2 / 8 |
| larynx_small | Field | upper | 501 (7) | 3 (1) | 0.301 / 0.56 / 1.38 | 11.8 | 364 | 0.25 / 2.3 | (-34.7, -6.7, 15.8) | 26 / 85 | 11 / 15 |
| larynx_small | Field | lower | 503 (10) | 10 (9) | 0.295 / 0.54 / 1.38 | 10.3 | 370 | 0.25 / 2.2 | (-34.8, -6.7, 16) | 51 / 111 | 3 / 7 |
| nose | Field | upper | 148 (4) | 8 (17) | 0.240 / 0.48 / 0.74 | 6.8 | 183 | 0.07 / 0.4 | (-3.4, 9.3, -22.8) | 73 / 101 | 0 / 0 |
| nose | Field | lower | 168 (2) | 1 (0) | 0.246 / 0.47 / 0.74 | 8.4 | 199 | 0.08 / 0.4 | (-2.9, 9.3, -23) | 69 / 86 | 0 / 1 |
| scalp | Field | upper | 500 (1) | 3 (8) | 0.129 / 0.14 / 1.16 | 0.4 | 101 | 0.09 / 1.3 | (74.4, -54.6, -25.4) | 25 / 35 | 34 / 69 |
| scalp | Field | lower | 547 (10) | 14 (30) | 0.119 / 0.16 / 1.22 | 1.8 | 345 | 0.07 / 1.2 | (74.4, -54.8, -24.8) | 127 / 150 | 0 / 0 |
| test_bolus_standard | Field | upper | 394 (5) | 4 (11) | 0.160 / 0.32 / 0.65 | 4.8 | 187 | 0.06 / 0.4 | (-54.7, 10, -33.6) | 76 / 97 | 0 / 0 |
| test_bolus_standard | Field | lower | 393 (3) | 2 (9) | 0.158 / 0.33 / 0.63 | 4.3 | 191 | 0.06 / 0.2 | (-37.5, 3.7, 51.2) | 73 / 88 | 0 / 1 |

### Mating face roughness

| body | sweep | half | mating face mm² | RMS / p99 / max mm | along the axis: RMS / p99 mm | roughest 2 mm patch RMS mm | at | % not measured |
|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 9707 | 0.017 / 0.08 / 0.48 | 0.025 / 0.09 | 0.16 | (-24.3, -14.9, -28.3) | 0 |
| chin | Field | lower | 9673 | 0.018 / 0.07 / 0.79 | 0.025 / 0.09 | 0.2 | (-45.5, 17.8, -20.4) | 0 |
| ear | Field | upper | 6681 | 0.007 / 0.02 / 0.32 | 0.007 / 0.02 | 0.11 | (1.4, 30.4, 6.7) | 0 |
| ear | Field | lower | 6678 | 0.006 / 0.02 / 0.31 | 0.007 / 0.02 | 0.1 | (1.5, 30.4, 5.6) | 0 |
| eye | Field | upper | 5259 | 0.010 / 0.05 / 0.3 | 0.011 / 0.05 | 0.12 | (11.9, 2.2, -22.7) | 0 |
| eye | Field | lower | 5254 | 0.011 / 0.05 / 0.3 | 0.012 / 0.05 | 0.14 | (11.7, 2.3, -22.7) | 0 |
| larynx_large | Field | upper | 29345 | 0.025 / 0.12 / 0.84 | 0.110 / 0.36 | 0.31 | (-48.4, -18.8, 45.5) | 0 |
| larynx_large | Field | lower | 29371 | 0.026 / 0.12 / 0.79 | 0.110 / 0.36 | 0.32 | (-48.4, -18.8, 45.5) | 0 |
| larynx_small | Field | upper | 11170 | 0.022 / 0.1 / 0.51 | 0.033 / 0.16 | 0.2 | (32.1, -13.9, -29) | 0 |
| larynx_small | Field | lower | 11197 | 0.023 / 0.1 / 0.72 | 0.033 / 0.16 | 0.2 | (32, -13.9, -29) | 0 |
| nose | Field | upper | 4215 | 0.007 / 0.03 / 0.2 | 0.007 / 0.03 | 0.07 | (20.2, 2.7, -5.6) | 0 |
| nose | Field | lower | 4215 | 0.007 / 0.03 / 0.21 | 0.007 / 0.03 | 0.07 | (11.9, 13.8, 25.3) | 0 |
| scalp | Field | upper | 14604 | 0.011 / 0.05 / 0.33 | 0.014 / 0.07 | 0.13 | (73.9, -54.2, -25.7) | 0 |
| scalp | Field | lower | 14670 | 0.012 / 0.05 / 0.39 | 0.015 / 0.07 | 0.13 | (74.6, -55, -24.6) | 0 |
| test_bolus_standard | Field | upper | 14577 | 0.004 / 0.02 / 0.15 | 0.004 / 0.02 | 0.06 | (-61.1, 14.7, -15.4) | 0 |
| test_bolus_standard | Field | lower | 14573 | 0.004 / 0.02 / 0.14 | 0.004 / 0.02 | 0.06 | (-61.3, 14.5, -15.8) | 0 |

### Thin parts

The uncut mould's own row comes first for each body: what was thin before the split.

| body | sweep | half | skin mm² | under 1 mm: mm² (%) | of it made by the cut: mm² (%) | that against cavity / outer wall / channel / more mating face mm² | under 2 mm: mm² (%) | of it made by the cut: mm² (%) | patches the cut made | largest: mm², median mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | uncut mould | - | 61483 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| chin | Field | upper | 38451 | 230.5 (0.6) | 230.5 (0.6) | 231 / 0 / 0 / 0 | 325.6 (0.85) | 325.6 (0.85) | 1 | 230.5, 0.25 | (1.2, -16.1, -22.5) |
| chin | Field | lower | 42307 | 799.1 (1.89) | 799 (1.89) | 752 / 46 / 1 / 0 | 1014.7 (2.4) | 1014.7 (2.4) | 4 | 709.3, 0.26 | (-15.5, 15.2, 26.8) |
| ear | uncut mould | - | 49749 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| ear | Field | upper | 31495 | 0.1 (0) | 0.1 (0) | 0 / 0 / 0 / 0 | 0.4 (0) | 0.4 (0) | 0 | - | - |
| ear | Field | lower | 31547 | 5.6 (0.02) | 5.6 (0.02) | 6 / 0 / 0 / 0 | 8.9 (0.03) | 8.9 (0.03) | 1 | 5, 0.28 | (-5.3, 34.1, -25.8) |
| eye | uncut mould | - | 30717 | 0.1 (0) | - | - | 0.1 (0) | - | - | - | - |
| eye | Field | upper | 19879 | 70.8 (0.36) | 70.8 (0.36) | 71 / 0 / 0 / 0 | 94.9 (0.48) | 94.9 (0.48) | 1 | 70.8, 0.35 | (16.9, -4, -18.1) |
| eye | Field | lower | 21289 | 104.9 (0.49) | 104.8 (0.49) | 37 / 0 / 68 / 0 | 158.2 (0.74) | 158.2 (0.74) | 7 | 35.8, 0.15 | (-20, -2, 35.8) |
| larynx_large | uncut mould | - | 191788 | 1.9 (0) | - | - | 1.9 (0) | - | - | - | - |
| larynx_large | Field | upper | 128020 | 797.3 (0.62) | 795.4 (0.62) | 713 / 64 / 17 / 2 | 1683 (1.31) | 1681.1 (1.31) | 26 | 496.7, 0.28 | (11.8, -28, -8.9) |
| larynx_large | Field | lower | 122297 | 247.3 (0.2) | 247.3 (0.2) | 215 / 0 / 30 / 3 | 498.9 (0.41) | 498.9 (0.41) | 19 | 34.8, 0.2 | (-2, -6.3, -47.5) |
| larynx_small | uncut mould | - | 72186 | 15.1 (0.02) | - | - | 22.3 (0.03) | - | - | - | - |
| larynx_small | Field | upper | 46008 | 411.9 (0.9) | 407.5 (0.89) | 297 / 4 / 107 / 0 | 778.3 (1.69) | 771.4 (1.68) | 12 | 178.5, 0.47 | (-32.9, -4.9, 6) |
| larynx_small | Field | lower | 48441 | 109.7 (0.23) | 100.6 (0.21) | 80 / 0 / 21 / 0 | 173.3 (0.36) | 160.6 (0.33) | 8 | 23.6, 0.14 | (33.1, -20, -24) |
| nose | uncut mould | - | 31934 | 0.2 (0) | - | - | 0.2 (0) | - | - | - | - |
| nose | Field | upper | 18188 | 4.3 (0.02) | 4.3 (0.02) | 4 / 0 / 0 / 0 | 5.5 (0.03) | 5.5 (0.03) | 1 | 4, 0.45 | (-20.4, -2.3, 2.9) |
| nose | Field | lower | 22123 | 5.8 (0.03) | 5.6 (0.03) | 6 / 0 / 0 / 0 | 8.1 (0.04) | 7.9 (0.04) | 1 | 4.6, 0.34 | (-18, 6.6, 15.2) |
| scalp | uncut mould | - | 152711 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| scalp | Field | upper | 89114 | 982.3 (1.1) | 982.3 (1.1) | 981 / 2 / 0 / 0 | 1376.3 (1.54) | 1376.3 (1.54) | 6 | 946, 0.22 | (-2.9, -5.9, 59.2) |
| scalp | Field | lower | 92739 | 0 (0) | 0 (0) | 0 / 0 / 0 / 0 | 0 (0) | 0 (0) | 0 | - | - |
| test_bolus_standard | uncut mould | - | 120197 | 0.1 (0) | - | - | 0.1 (0) | - | - | - | - |
| test_bolus_standard | Field | upper | 71893 | 0.1 (0) | 0 (0) | 0 / 0 / 0 / 0 | 0.1 (0) | 0 (0) | 0 | - | - |
| test_bolus_standard | Field | lower | 77336 | 11.7 (0.02) | 11.7 (0.02) | 12 / 0 / 0 / 0 | 16.9 (0.02) | 16.9 (0.02) | 1 | 8.8, 0.24 | (-62.1, 14, -12.3) |

### Land: from the traced line to the outer wall, across the mating face

| body | sweep | half | least mm | at | p10 mm | median mm | % of line under 1 mm | % under 2 mm | % enclosed | % off the face |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 17.68 | (28.3, -11.5, -35.4) | 19 | 25.3 | 0 | 0 | 0 | 0 |
| chin | Field | lower | 17.67 | (28.3, -11.5, -35.4) | 19 | 25.3 | 0 | 0 | 0 | 0 |
| ear | Field | upper | 15.99 | (-4.2, -36.9, 8.9) | 16.7 | 19.1 | 0 | 0 | 0.4 | 9.2 |
| ear | Field | lower | 15.99 | (-4.2, -36.9, 8.9) | 16.7 | 19.1 | 0 | 0 | 0.8 | 9.2 |
| eye | Field | upper | 15.67 | (23.1, -6.1, -10.8) | 16.6 | 20 | 0 | 0 | 0.6 | 0 |
| eye | Field | lower | 15.67 | (23.1, -6.1, -10.8) | 16.6 | 20.1 | 0 | 0 | 0 | 0 |
| larynx_large | Field | upper | 18.66 | (113.6, 15, -30.4) | 19.6 | 30.4 | 0 | 0 | 12.2 | 8.2 |
| larynx_large | Field | lower | 18.66 | (113.6, 15, -30.4) | 19.6 | 30.5 | 0 | 0 | 11.8 | 8 |
| larynx_small | Field | upper | 17.11 | (-4.6, 16.1, 44.8) | 18.1 | 22.6 | 0 | 0 | 32.2 | 0 |
| larynx_small | Field | lower | 17.12 | (-4.6, 16.1, 44.8) | 18.1 | 22.6 | 0 | 0 | 32 | 0 |
| nose | Field | upper | 15.64 | (20.7, 8.8, 17.5) | 15.9 | 16.6 | 0 | 0 | 1.2 | 0 |
| nose | Field | lower | 15.65 | (20.7, 8.8, 17.5) | 15.9 | 16.6 | 0 | 0 | 0.6 | 0 |
| scalp | Field | upper | 17.61 | (-2.6, 1.9, -59.4) | 18.4 | 22.2 | 0 | 0 | 0.2 | 0 |
| scalp | Field | lower | 17.62 | (-2.6, 1.9, -59.4) | 18.4 | 22.2 | 0 | 0 | 1.2 | 0 |
| test_bolus_standard | Field | upper | 16.8 | (-65.1, 12.4, -0) | 18.4 | 24.1 | 0 | 0 | 0.5 | 0 |
| test_bolus_standard | Field | lower | 16.81 | (-65.1, 12.4, -0) | 18.3 | 24.2 | 0 | 0 | 0.2 | 0 |

### Thin for its size: each half's thinnest section against its own longest side

| body | sweep | half | half, mm | longest side mm | thinnest section mm | % of the longest side | at | that stretch mm² | half the wall is under mm | % of the longest side | land p10 mm | % of the longest side |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 124.2 × 50 × 105.7 | 124.2 | 14.44 | 11.6 | (56, 17.3, 13.1) | 562 | 31.57 | 25.4 | 19 | 15.3 |
| chin | Field | lower | 124.2 × 50.3 × 105.7 | 124.2 | 6.66 | 5.4 | (-12.5, 15, 28.9) | 1170 | 23.53 | 18.9 | 19 | 15.3 |
| ear | Field | upper | 27.5 × 106 × 112.5 | 112.5 | 16.11 | 14.3 | (-4.4, -47.6, 1.8) | 656 | 20.39 | 18.1 | 16.7 | 14.9 |
| ear | Field | lower | 31.2 × 106 × 112.5 | 112.5 | 13.41 | 11.9 | (2.2, 46.2, 17.4) | 693 | 19.09 | 17 | 16.7 | 14.8 |
| eye | Field | upper | 78.5 × 30.4 × 90.7 | 90.7 | 13.11 | 14.4 | (-34.1, -4.9, 8) | 501 | 21.45 | 23.6 | 16.6 | 18.3 |
| eye | Field | lower | 78.5 × 30.7 × 90.7 | 90.7 | 14.12 | 15.6 | (34.2, -7.6, 6.6) | 323 | 21.36 | 23.5 | 16.6 | 18.3 |
| larynx_large | Field | upper | 265.8 × 97.1 × 147.3 | 265.8 | 15.64 | 5.9 | (-121.5, 26.6, 20.5) | 2335 | 36.8 | 13.8 | 19.6 | 7.4 |
| larynx_large | Field | lower | 265.8 × 97 × 147.3 | 265.8 | 17.59 | 6.6 | (119, -15.9, -65.3) | 1074 | 45.87 | 17.3 | 19.6 | 7.4 |
| larynx_small | Field | upper | 115 × 75.4 × 124.4 | 124.4 | 16.71 | 13.4 | (-34.4, -5.9, 4.7) | 422 | 29.09 | 23.4 | 18.1 | 14.5 |
| larynx_small | Field | lower | 114.8 × 67.3 × 124.4 | 124.4 | 16.38 | 13.2 | (-50.9, -15.4, 5.9) | 454 | 32.25 | 25.9 | 18.1 | 14.5 |
| nose | Field | upper | 72.7 × 43.8 × 84 | 84 | 15.03 | 17.9 | (-29.4, 5.7, 28) | 230 | 21.08 | 25.1 | 15.9 | 19 |
| nose | Field | lower | 72.7 × 46.7 × 84 | 84 | 15.73 | 18.7 | (33, -8.5, 1.4) | 190 | 32.91 | 39.2 | 15.9 | 18.9 |
| scalp | Field | upper | 184.5 × 96.2 × 155.1 | 184.5 | 17.25 | 9.3 | (4.5, -5.8, 59.1) | 1878 | 23.98 | 13 | 18.4 | 10 |
| scalp | Field | lower | 185.3 × 90 × 155.1 | 185.3 | 18.42 | 9.9 | (2.9, -6.6, 67.6) | 1448 | 38.1 | 20.6 | 18.4 | 9.9 |
| test_bolus_standard | Field | upper | 162.4 × 51.5 × 169 | 169 | 17.65 | 10.4 | (-72.7, 12.2, -1.7) | 972 | 25 | 14.8 | 18.4 | 10.9 |
| test_bolus_standard | Field | lower | 162.4 × 61.5 × 169 | 169 | 17.07 | 10.1 | (73.6, 7.5, -13) | 1230 | 25.92 | 15.3 | 18.3 | 10.9 |

### Standing: each half on the mould's two flat ends

| body | sweep | half | stands better on | tips at ° | height ÷ narrowest footprint | height mm | narrowest footprint mm | base: contact mm², tips at °, slenderness | top: contact mm², tips at °, slenderness | centre of mass |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | base | 21.5 | 2.2 | 105.7 | 48.3 | 4818, 21.5, 2.2 | 1916, 0.8, 5.9 | (-0.4, 16.6, -9.6) |
| chin | Field | lower | top | 27.1 | 2.2 | 105.7 | 48.5 | 1788, 9, 3.3 | 4607, 27.1, 2.2 | (1.1, -9.5, 8.8) |
| ear | Field | upper | top | 12.4 | 4.3 | 112.5 | 26 | 1870, 8.5, 5.4 | 2182, 12.4, 4.3 | (-11, 1.8, 1.6) |
| ear | Field | lower | base | 14.1 | 3.9 | 112.5 | 29.2 | 2337, 14.1, 3.9 | 1926, 10.6, 4.1 | (10.7, -2.2, -2.4) |
| eye | Field | upper | base | 12.7 | 3.7 | 90.7 | 24.5 | 1394, 12.7, 3.7 | 1354, 12.2, 3.7 | (1.7, 6.1, 1) |
| eye | Field | lower | top | 15.5 | 3.4 | 90.7 | 26.9 | 1709, 15.4, 3.5 | 1694, 15.5, 3.4 | (-1.2, -15.5, 1.3) |
| larynx_large | Field | upper | base | 30.2 | 1.8 | 147.3 | 83 | 15072, 30.2, 1.8 | 9286, 25.6, 1.8 | (1.8, 21.8, -14.2) |
| larynx_large | Field | lower | top | 28.9 | 1.8 | 147.3 | 81.1 | 6791, 9.8, 2.9 | 12516, 28.9, 1.8 | (0.2, -17.9, 0.8) |
| larynx_small | Field | upper | base | 17.2 | 3.1 | 124.4 | 40.6 | 3039, 17.2, 3.1 | 2710, 12.5, 3.2 | (11.5, 20, -2.5) |
| larynx_small | Field | lower | top | 22 | 2.3 | 124.4 | 53.8 | 3806, 21, 2.5 | 4051, 22, 2.3 | (4.8, -10.6, 1.1) |
| nose | Field | upper | base | 12.8 | 3.5 | 84 | 24.3 | 1305, 12.8, 3.5 | 1151, 10.1, 3.7 | (0.2, 16.6, -1) |
| nose | Field | lower | top | 26.4 | 1.9 | 84 | 43.1 | 2271, 24, 2 | 2372, 26.4, 1.9 | (-0.2, -10, 0.4) |
| scalp | Field | upper | base | 21.3 | 2.5 | 155.1 | 62.4 | 5894, 21.3, 2.5 | 6416, 19.6, 2.6 | (1.4, 9.1, 1.9) |
| scalp | Field | lower | base | 21.7 | 2.1 | 155.1 | 72.9 | 6603, 21.7, 2.1 | 5998, 16.2, 2.4 | (0.5, -29.6, -0.3) |
| test_bolus_standard | Field | upper | base | 9.1 | 5.5 | 169 | 30.8 | 3990, 9.1, 5.5 | 3670, 7.9, 5.7 | (0, 15.1, -2.6) |
| test_bolus_standard | Field | lower | top | 16.2 | 3.2 | 169 | 53.5 | 5289, 14.4, 3.3 | 5541, 16.2, 3.2 | (-1.7, -17.4, 0.3) |

### Holes through the mating face

| body | sweep | half | holes | rim in all mm | largest: rim mm | at | nearest to the cavity's edge mm | at | channels up through the land |
|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 0 | 0 | - | - | - | - | 0 |
| chin | Field | lower | 0 | 0 | - | - | - | - | 0 |
| ear | Field | upper | 0 | 0 | - | - | - | - | 0 |
| ear | Field | lower | 0 | 0 | - | - | - | - | 0 |
| eye | Field | upper | 0 | 0 | - | - | - | - | 0 |
| eye | Field | lower | 0 | 0 | - | - | - | - | 0 |
| larynx_large | Field | upper | 0 | 0 | - | - | - | - | 2 |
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
| chin | Field | upper | 447 | 82 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| chin | Field | lower | 454 | 50 | 90 | 0 (0) | 0 (0) | 42.6 (9.4) | 0 / 0 | 0, 0 | - | 4, **20.3** | (-56.4, 1.7, -43.4) |
| ear | Field | upper | 396 | 88 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| ear | Field | lower | 376 | 72 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| eye | Field | upper | 336 | 77 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| eye | Field | lower | 333 | 88 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| larynx_large | Field | upper | 852 | 57 | 90 | 0 (0) | 0 (0) | 50.3 (5.9) | 0 / 0 | 0, 0 | - | 3, **43.5** | (-126.7, 26.3, 23.7) |
| larynx_large | Field | lower | 843 | 73 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| larynx_small | Field | upper | 469 | 59 | 89 | 0 (0) | 0 (0) | 2.7 (0.6) | 0 / 0 | 0, 0 | - | 1, **2.7** | (-48.5, 11.2, -30.7) |
| larynx_small | Field | lower | 452 | 84 | 91 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| nose | Field | upper | 303 | 80 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| nose | Field | lower | 301 | 86 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| scalp | Field | upper | 682 | 65 | 88 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| scalp | Field | lower | 653 | 83 | 91 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| test_bolus_standard | Field | upper | 635 | 85 | 91 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| test_bolus_standard | Field | lower | 646 | 76 | 89 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |

### Thin end: how thick each half is along the pull where it is thinnest

| body | sweep | half | pull off square ° | a face square to the pull would leave, of the wall | wall mm | thin end: of the wall (mm) | where | mating face's lean there ° | at the top: of the wall (mm; median across the width mm) | at the base: of the wall (mm; median mm) | between the ends: of the wall (mm) | at | the mould's own wall behind the cavity, along the pull: of the wall (mm) | by area: thin end mm² ÷ thick end mm² |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 26.1 | 0.51 | 16.4 | 0.95 (15.6) | at the top | 0 | 0.95 (15.6; 15.9) | 2.2 (36.1; 44.1) | 0.95 (15.6) | (1.2, 9.3, 52.4) | 0.99 (16.2) | top 1916 ÷ 4818 = 0.40 |
| chin | Field | lower | 26.1 | 0.51 | 16.4 | **0.57** (9.3) | at the base | 12 | 1.67 (27.3; 46.6) | 0.57 (9.3; 18.2) | 0.57 (9.4) | (-46, -7.5, -52.8) | 0.99 (16.2) | base 1788 ÷ 4607 = 0.39 |
| ear | Field | upper | 2.7 | 0.95 | 16.2 | 1.07 (17.3) | between the ends | -1 | 1.23 (19.9; 24.4) | 1.11 (17.9; 18.9) | 1.07 (17.3) | (-7.9, 36.4, -24.6) | 0.98 (15.9) | base 1870 ÷ 2182 = 0.86 |
| ear | Field | lower | 2.7 | 0.95 | 16.2 | 0.92 (14.9) | at the top | 0 | 0.92 (14.9; 19.4) | 1.24 (20.1; 25.3) | 0.92 (14.9) | (11.4, 36.6, 55.8) | 0.99 (16) | top 1926 ÷ 2337 = 0.82 |
| eye | Field | upper | 0.3 | 0.99 | 15.88 | 0.99 (15.7) | between the ends | -1 | 0.99 (15.7; 20.8) | 1.14 (18.1; 21.4) | 0.99 (15.7) | (-23.5, 6.2, 44.6) | 0.98 (15.6) | top 1354 ÷ 1394 = 0.97 |
| eye | Field | lower | 0.3 | 0.99 | 15.88 | 1.14 (18) | between the ends | -2 | 1.39 (22.1; 25.2) | 1.39 (22.1; 24.9) | 1.14 (18) | (23, -13.3, 5.8) | 0.99 (15.7) | top 1694 ÷ 1709 = 0.99 |
| larynx_large | Field | upper | 21.9 | 0.60 | 18.44 | 0.82 (15.1) | between the ends | -3 | 0.96 (17.6; 37.9) | 1.83 (33.8; 64.7) | 0.82 (15.1) | (-113.8, 10.8, 15.8) | 1 (18.4) | top 9286 ÷ 15072 = 0.62 |
| larynx_large | Field | lower | 21.9 | 0.60 | 18.44 | 0.84 (15.4) | at the base | 4 | 1.79 (33; 50) | 0.84 (15.4; 31.4) | 0.84 (15.4) | (114.7, -4.1, -80.5) | 1 (18.4) | base 6791 ÷ 12516 = 0.54 |
| larynx_small | Field | upper | 3.9 | 0.93 | 16.37 | 1.22 (20) | between the ends | -7 | 1.37 (22.5; 29.2) | 1.23 (20.1; 29.9) | 1.22 (20) | (30.6, 5, 32.9) | 1 (16.3) | top 2710 ÷ 3039 = 0.89 |
| larynx_small | Field | lower | 3.9 | 0.93 | 16.37 | 0.94 (15.4) | between the ends | -8 | 1.41 (23.2; 33.9) | 1.34 (22; 37.8) | 0.94 (15.4) | (39.3, -15.5, -12.9) | 0.97 (15.8) | base 3806 ÷ 4051 = 0.94 |
| nose | Field | upper | 2.5 | 0.96 | 15.79 | 1.05 (16.6) | at the top | 2 | 1.05 (16.6; 19.2) | 1.13 (17.9; 21.1) | 1.05 (16.6) | (-21.1, 8.8, 41.7) | 0.99 (15.6) | top 1151 ÷ 1305 = 0.88 |
| nose | Field | lower | 2.5 | 0.96 | 15.79 | 1.23 (19.4) | between the ends | 1 | 1.86 (29.3; 38.2) | 1.71 (27.1; 38.5) | 1.23 (19.4) | (21.9, -8.1, 0.4) | 0.98 (15.5) | base 2271 ÷ 2372 = 0.96 |
| scalp | Field | upper | 4 | 0.93 | 17.27 | 0.95 (16.3) | at the top | -4 | 0.95 (16.3; 44.9) | 1.11 (19.3; 39.7) | 0.95 (16.4) | (-75.5, -7.3, 77.8) | 1 (17.2) | base 5894 ÷ 6416 = 0.92 |
| scalp | Field | lower | 4 | 0.93 | 17.27 | 0.97 (16.7) | between the ends | 4 | 0.97 (16.8; 21.8) | 1.39 (24; 27.9) | 0.97 (16.7) | (-73.6, -27, -24.3) | 0.98 (17) | top 5998 ÷ 6603 = 0.91 |
| test_bolus_standard | Field | upper | 0.6 | 0.99 | 17.02 | 1.03 (17.6) | between the ends | 4 | 1.26 (21.4; 22.9) | 1.34 (22.8; 24.5) | 1.03 (17.6) | (-61.4, 8.2, -14.6) | 0.99 (16.9) | top 3670 ÷ 3990 = 0.92 |
| test_bolus_standard | Field | lower | 0.6 | 0.99 | 17.02 | 1.08 (18.4) | at the base | 1 | 1.25 (21.3; 40.7) | 1.08 (18.4; 39.6) | 1.08 (18.4) | (63.5, -17.4, -85.1) | 0.99 (16.9) | base 5289 ÷ 5541 = 0.95 |

### Curving: the mating face against its line

| body | sweep | height range along the axis: face mm (line mm) | overshoot mm | off flat RMS / max: face mm | line mm | face − line RMS mm | bend ° over 10 mm: face mean / p90 (line's climb) |
|---|---|---|---|---|---|---|---|
| chin | Field | 35.5 (29.8) | 5.8 | 7.2 / 16.9 | 8.8 / 16 | -1.6 | 8.2 / 19.7 (14.4) |
| ear | Field | 7.5 (6.7) | 0.8 | 1.6 / 4.5 | 1.8 / 4.1 | -0.2 | 2.2 / 4.3 (5.3) |
| eye | Field | 12.2 (12.2) | 0 | 2.2 / 7.2 | 3.5 / 7.1 | -1.3 | 6.7 / 13.5 (15.3) |
| larynx_large | Field | 85.4 (84.9) | 0.5 | 20.6 / 43.4 | 21.4 / 42.3 | -0.8 | 10.6 / 21.9 (18.9) |
| larynx_small | Field | 44.5 (42.9) | 1.6 | 10.7 / 26.9 | 12.1 / 26.4 | -1.5 | 12.8 / 22.4 (19.9) |
| nose | Field | 14.2 (14.2) | 0 | 2.5 / 8.6 | 4.1 / 7.5 | -1.5 | 8.4 / 17.6 (17.8) |
| scalp | Field | 55.7 (54.6) | 1 | 13.8 / 33.9 | 17.1 / 33.6 | -3.4 | 8 / 14 (7.3) |
| test_bolus_standard | Field | 13 (12.9) | 0.1 | 2.6 / 8.2 | 3.7 / 7.8 | -1.1 | 2.6 / 5.6 (7.4) |

### What the quality measures cost, ms

| body | line and uncut mould | Loft halves | Field halves |
|---|---|---|---|
| chin | 56 | - | 2045 |
| ear | 41 | - | 1013 |
| eye | 28 | - | 916 |
| larynx_large | 166 | - | 12575 |
| larynx_small | 56 | - | 2373 |
| nose | 26 | - | 826 |
| scalp | 404 | - | 4969 |
| test_bolus_standard | 80 | - | 3940 |

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Bisector, solid surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|---|
| chin | 306 | - / - | - / - | - / - | - / - | 696 / 311 |
| ear | 269 | - / - | - / - | - / - | - / - | 495 / 228 |
| eye | 135 | - / - | - / - | - / - | - / - | 152 / 160 |
| larynx_large | 3897 | - / - | - / - | - / - | - / - | 1906 / 1309 |
| larynx_small | 910 | - / - | - / - | - / - | - / - | 645 / 506 |
| nose | 127 | - / - | - / - | - / - | - / - | 132 / 135 |
| scalp | 1141 | - / - | - / - | - / - | - / - | 1441 / 529 |
| test_bolus_standard | 1276 | - / - | - / - | - / - | - / - | 606 / 443 |
