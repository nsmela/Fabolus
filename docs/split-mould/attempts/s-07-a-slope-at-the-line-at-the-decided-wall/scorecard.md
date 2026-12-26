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
| chin | Field | 27.7 (27.3) | 38 (46.2) | 77.9 (77.9) | 4 (11.2) | line climb 263.6, neither 134.8 |
| ear | Field | 3.6 (4.3) | 6.8 (16) | 43.2 (69.1) | 0 (0) |  |
| eye | Field | 6.7 (5.8) | 15.8 (18.9) | 59.4 (60.1) | 0.3 (0.3) | line climb 4.6, neither 9.6 |
| larynx_large | Field | 26.8 (25.7) | 57.4 (59.6) | 88.2 (88.2) | 19.4 (18.9) | line climb 3616.8, neither 2080.1 |
| larynx_small | Field | 24.1 (24.3) | 41.8 (54.4) | 77.7 (79.6) | 7.4 (15.9) | line climb 516.9, neither 313 |
| nose | Field | 8.8 (10.2) | 19.3 (48.4) | 44.3 (61.3) | 0 (12.7) |  |
| scalp | Field | 23.6 (26.5) | 39 (60.5) | 75.8 (80.8) | 5 (20.5) | line climb 424.1, neither 309.6 |
| test_bolus_standard | Field | 4.3 (7.3) | 9.4 (29.9) | 25 (41.1) | 0 (0) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Field | 0.4 / 13.3 / 124.5 | 0.6 / 22.4 / 68 |
| ear | Field | 0.1 / 3.3 / 34.5 | 0.1 / 3.9 / 27.3 |
| eye | Field | 0.4 / 5.6 / 55 | 0.4 / 8.6 / 29.4 |
| larynx_large | Field | 0.6 / 19.9 / 116 | 0.7 / 19.4 / 138.6 |
| larynx_small | Field | 0.7 / 12.9 / 69.1 | 0.9 / 19.9 / 107.6 |
| nose | Field | 0.4 / 5.7 / 20.8 | 0.5 / 5.3 / 18.4 |
| scalp | Field | 0.4 / 7.6 / 52.4 | 0.5 / 16 / 55.6 |
| test_bolus_standard | Field | 0.1 / 2.3 / 10.3 | 0.1 / 2.3 / 8.9 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | 2 (50.3 / 49.5) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.3 / 49.5 |
| ear | Field | 2 (50.8 / 49.1) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.8 / 49.1 |
| eye | Field | 2 (51 / 48.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51 / 48.8 |
| larynx_large | Field | 2 (51.2 / 48.7) | 1 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51.2 / 48.7 |
| larynx_small | Field | 2 (51.2 / 48.6) | 5 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51.2 / 48.6 |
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
| chin | Field | 16.4 / 16.4 (13.2%) rebuilt | 6.5 (8.1) | 15.3; 19.0 / 25.3 (0) | 22 (2.2) | **0.24**, 3.4 | 0.26, 1.5 | 4 | 0.08, **0.24** | **476** (172, 0.29) | 0 | 50; **43** (10); 0 | 0.87 (14.2) / **0.55** (9.1); 26 | **8.8**; **5.7**, -1.4 | noisy line, rough, thin flap, knife edge, thin end, curved line, curved face |
| ear | Field | 16.2 / 16.2 (14.4%) rebuilt | 11.9 (13.42) | 14.8; 16.7 / 19.1 (0) | 12 (4.3) | **0.25**, **7.3** | 0.31, 0.8 | 0 | 0.01, 0.10 | 6 (5, 0.32) | 0 | 88; 0 (0); 0 | 1.07 (17.3) / 0.92 (14.9); 3 | 1.8; 0.8, -0.2 | noisy line |
| eye | Field | 15.88 / 15.88 (17.5%) rebuilt | 14.2 (12.84) | 18.3; 16.6 / 20.0 (0) | 13 (3.7) | **0.29**, **5.2** | 0.31, 1.1 | 2 | 0.03, 0.12 | **165** (53, 0.19) | 0 | 77; 0 (0); 0 | 0.98 (15.6) / 1.14 (18.1); 0 | 3.5; 0.0, -1.3 | noisy line, thin flap |
| larynx_large | Field | 18.44 / 18.44 (6.9%) rebuilt | 6.0 (15.86) | 7.4; 19.7 / 30.6 (0) | 29 (1.8) | **0.28**, **6.5** | 0.33, **6.0** | 3 | 0.09, **0.27** | **776** (184, 0.37) | 0 | 57; **47** (6); 0 | 0.82 (15.1) / 0.84 (15.4); 22 | **21.4**; 0.5, -0.8 | noisy line, off the line, rough, thin flap, knife edge, curved line |
| larynx_small | Field | 16.37 / 16.37 (13.2%) rebuilt | 13.2 (16.37) | 14.5; 18.1 / 22.7 (0) | 17 (3.1) | **0.28**, **7.6** | 0.29, 2.3 | 8 | 0.09, 0.19 | **483** (184, 0.48) | 0 | 59; 2 (0); 0 | 1.23 (20.1) / 0.94 (15.3); 4 | **12.1**; 1.6, -1.5 | noisy line, thin flap, curved line |
| nose | Field | 15.79 / 15.79 (18.8%) rebuilt | 17.8 (14.99) | 18.9; 15.9 / 16.6 (0) | 13 (3.5) | **0.24**, **6.5** | 0.24, 0.4 | 0 | 0.01, 0.02 | 5 (4, 0.33) | 0 | 80; 0 (0); 0 | 1.05 (16.6) / 1.24 (19.6); 3 | 4.1; 0.0, -1.5 | noisy line |
| scalp | Field | 17.27 / 17.27 (9.3%) rebuilt | 9.4 (17.26) | 9.9; 18.4 / 22.2 (0) | 21 (2.5) | 0.12, 0.4 | 0.13, 1.1 | 1 | 0.05, 0.11 | **407** (199, 0.31) | 0 | 64; 0 (0); 0 | 0.95 (16.4) / 0.93 (16.1); 4 | **17.1**; 0.9, -3.4 | thin flap, curved line |
| test_bolus_standard | Field | 17.02 / 17.02 (10.1%) rebuilt | 10.1 (17.07) | 10.8; 18.3 / 24.1 (0) | **9** (5.5) | 0.17, 3.2 | 0.16, 0.2 | 0 | 0.01, 0.02 | 6 (3, 0.23) | 0 | 85; 0 (0); 0 | 1.02 (17.4) / 1.08 (18.4); 1 | 3.7; 0.1, -1.1 | would tip |

## Height field: where the body is really parted

Every other sweep's flange starts at the traced line, so it parts the body on it. A height field parts the body
where its surface meets the skin, which is the traced line only where the surface was held to it. The rim wall
is the strip between the rim's two creases, about a millimetre wide; the traced line's own figure beside it is
what the test makes of a line known to be in the wall.

| body | slope limit ° | held to the line (within mm) | cell mm | parted along mm (traced mm) | off the traced line: mean / p90 / max mm | % of its length past 1 mm | % past 3 mm | % outside the rim wall (the traced line by the same test) |
|---|---|---|---|---|---|---|---|---|
| chin | 90 | yes (its range in a cell) | 1 | 298 (291) | 0.08 / 0.2 / 1.6 | 1.6 | 0 | 8.8 (4.4) |
| ear | 90 | yes (its range in a cell) | 1 | 265 (260) | 0.06 / 0.18 / 1 | 0 | 0 | 15 (8.9) |
| eye | 90 | yes (its range in a cell) | 1 | 177 (174) | 0.07 / 0.21 / 1.1 | 0.3 | 0 | 17.3 (14.6) |
| larynx_large | 90 | yes (its range in a cell) | 1 | 1027 (965) | 0.67 / 2.56 / 6 | 19.5 | 8.9 | 4.6 (3.4) |
| larynx_small | 90 | yes (its range in a cell) | 1 | 521 (489) | 0.22 / 0.91 / 2.3 | 7.8 | 0 | 62.2 (57.5) |
| nose | 90 | yes (its range in a cell) | 1 | 170 (169) | 0.05 / 0.13 / 0.5 | 0 | 0 | 6.5 (6) |
| scalp | 90 | yes (its range in a cell) | 1 | 503 (500) | 0.02 / 0.03 / 1.2 | 0.3 | 0 | 11.3 (11.1) |
| test_bolus_standard | 90 | yes (its range in a cell) | 1 | 414 (413) | 0.02 / 0.05 / 0.3 | 0 | 0 | 14.7 (14.5) |

## Height field: the axis it is built on, and the line along it

A height field through the line is at least as steep as the line climbs, and cannot follow two stretches of
line that lie one over the other. Both are the line seen along the axis, so this is the floor under the sweep.

| body | axis chosen for | off the line's fitted normal ° | footprint crossings (one loop over another) | line past 45° mm | steepest climb ° | height range mm | least skin held wrong over this axis, % of body |
|---|---|---|---|---|---|---|---|
| chin | the line's plane | 0 | 0 (0) | 16.7 | 78.4 | 29.8 | 0.1 |
| ear | the line's plane | 0 | 0 (0) | 0 | 18.3 | 6.7 | 0 |
| eye | the line's plane | 0 | 0 (0) | 3.4 | 49.6 | 12.1 | 0.1 |
| larynx_large | the line's plane | 0 | 4 (0) | 208.3 | 84.4 | 84.9 | 2 |
| larynx_small | the line's plane | 0 | 0 (0) | 95.3 | 72.5 | 42.9 | 0.1 |
| nose | the line's plane | 0 | 0 (0) | 0 | 40.5 | 14.2 | 0.1 |
| scalp | the line's plane | 0 | 0 (0) | 76.8 | 58.7 | 54.6 | 0 |
| test_bolus_standard | the line's plane | 0 | 0 (0) | 0 | 23.8 | 12.9 | 0.1 |

## Cavity: the body's own skin a half holds the wrong way round

Skin facing down the axis in the half that lifts off up it, or up in the half that comes away down: the cast has
to be flexed out of it whatever the flange does. The last column is the least any height field over this axis
could leave, so the part of the figure that belongs to the body and the axis rather than to the split.

| body | sweep | body skin mm² | held, upper / lower half mm² | % of body | held past 10° mm² | % of body | least possible over this axis mm² (% of body), past 10° mm² (%) |
|---|---|---|---|---|---|---|---|
| chin | Field | 13313 | 172 / 609 | 5.9 | 724 | 5.4 | 9 (0.1), 0 (0) |
| ear | Field | 11035 | 133 / 145 | 2.5 | 96 | 0.9 | 5 (0), 5 (0) |
| eye | Field | 4711 | 144 / 191 | 7.1 | 210 | 4.5 | 7 (0.1), 0 (0) |
| larynx_large | Field | 44343 | 2312 / 1721 | 9.1 | 3211 | 7.2 | 871 (2), 562 (1.3) |
| larynx_small | Field | 13617 | 699 / 175 | 6.4 | 527 | 3.9 | 20 (0.1), 7 (0) |
| nose | Field | 5950 | 35 / 105 | 2.4 | 38 | 0.6 | 4 (0.1), 0 (0) |
| scalp | Field | 41998 | 1216 / 1 | 2.9 | 1072 | 2.6 | 5 (0), 0 (0) |
| test_bolus_standard | Field | 32727 | 581 / 626 | 3.7 | 389 | 1.2 | 39 (0.1), 0 (0) |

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
| chin | Field | upper | 301 (2) | 3 (1) | 0.261 / 0.48 / 1.37 | 4.3 | 218 | 0.11 / 1.5 | (-43.9, 17, -20.5) | 52 / 115 | 1 / 5 |
| chin | Field | lower | 303 (1) | 2 (6) | 0.261 / 0.6 / 1.38 | 4.6 | 254 | 0.11 / 1.5 | (-43.9, 17, -20.5) | 37 / 58 | 4 / 21 |
| ear | Field | upper | 214 (5) | 14 (27) | 0.278 / 0.56 / 1.12 | 10.7 | 393 | 0.09 / 0.7 | (-2.3, 36.8, -10.5) | 77 / 98 | 0 / 0 |
| ear | Field | lower | 236 (3) | 2 (2) | 0.309 / 0.65 / 1.14 | 10.6 | 450 | 0.1 / 0.8 | (-2.2, 37, -11.1) | 72 / 87 | 0 / 0 |
| eye | Field | upper | 164 (2) | 5 (14) | 0.307 / 0.7 / 1.07 | 5.5 | 242 | 0.11 / 1.1 | (21.6, -6.3, -14.1) | 60 / 102 | 2 / 6 |
| eye | Field | lower | 173 (2) | 1 (0) | 0.293 / 0.64 / 1.08 | 8.1 | 232 | 0.11 / 1 | (21.3, -6.4, -14) | 66 / 87 | 0 / 2 |
| larynx_large | Field | upper | 1022 (9) | 14 (8) | 0.332 / 0.64 / 1.42 | 9.4 | 405 | 0.69 / 6 | (46.2, -30, 39.4) | 42 / 88 | 3 / 12 |
| larynx_large | Field | lower | 1022 (10) | 12 (10) | 0.335 / 0.63 / 1.48 | 9.6 | 402 | 0.69 / 6 | (46.4, -29.4, 39.8) | 56 / 100 | 1 / 6 |
| larynx_small | Field | upper | 500 (7) | 5 (4) | 0.295 / 0.56 / 1.41 | 11.4 | 356 | 0.25 / 2.3 | (-30.9, -3, 6.5) | 39 / 88 | 8 / 13 |
| larynx_small | Field | lower | 451 (8) | 29 (58) | 0.274 / 0.52 / 1.08 | 10.6 | 349 | 0.25 / 2.2 | (-30.8, -3, 6.7) | 50 / 110 | 2 / 9 |
| nose | Field | upper | 136 (3) | 11 (29) | 0.234 / 0.48 / 0.67 | 7.4 | 200 | 0.07 / 0.4 | (-2.9, 9.3, -23) | 74 / 99 | 0 / 0 |
| nose | Field | lower | 155 (3) | 6 (12) | 0.241 / 0.47 / 0.72 | 8.4 | 207 | 0.08 / 0.4 | (0.5, 12.1, 25.9) | 69 / 86 | 0 / 0 |
| scalp | Field | upper | 503 (1) | 0 (0) | 0.127 / 0.13 / 1.18 | 0.4 | 79 | 0.06 / 1.1 | (-73.7, -55.1, -25.1) | 42 / 66 | 1 / 15 |
| scalp | Field | lower | 550 (9) | 13 (30) | 0.117 / 0.12 / 1.22 | 2 | 421 | 0.05 / 0.9 | (74, -54.8, -25.4) | 105 / 131 | 0 / 0 |
| test_bolus_standard | Field | upper | 385 (6) | 13 (18) | 0.157 / 0.32 / 0.65 | 4.4 | 191 | 0.06 / 0.2 | (-54.4, 9.9, -33.7) | 75 / 97 | 0 / 0 |
| test_bolus_standard | Field | lower | 392 (4) | 3 (10) | 0.158 / 0.32 / 0.59 | 4.3 | 197 | 0.06 / 0.2 | (-54.9, 10, -33.2) | 71 / 89 | 0 / 0 |

### Mating face roughness

| body | sweep | half | mating face mm² | RMS / p99 / max mm | along the axis: RMS / p99 mm | roughest 2 mm patch RMS mm | at | % not measured |
|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 9874 | 0.020 / 0.08 / 0.72 | 0.028 / 0.09 | 0.24 | (-24.3, -12.6, -27.4) | 0 |
| chin | Field | lower | 9854 | 0.021 / 0.08 / 0.82 | 0.028 / 0.09 | 0.23 | (-24.3, -13, -27.4) | 0 |
| ear | Field | upper | 6681 | 0.005 / 0.01 / 0.24 | 0.005 / 0.01 | 0.1 | (-0.2, 32.6, -2) | 0 |
| ear | Field | lower | 6678 | 0.005 / 0.01 / 0.22 | 0.005 / 0.01 | 0.1 | (0.8, 32.3, -1.2) | 0 |
| eye | Field | upper | 5281 | 0.007 / 0.03 / 0.25 | 0.009 / 0.03 | 0.12 | (11.9, 2, -22.7) | 0 |
| eye | Field | lower | 5274 | 0.007 / 0.03 / 0.28 | 0.009 / 0.03 | 0.12 | (11.8, 2, -22.6) | 0 |
| larynx_large | Field | upper | 29362 | 0.021 / 0.09 / 0.81 | 0.108 / 0.34 | 0.27 | (-97, 31.6, -6.3) | 0 |
| larynx_large | Field | lower | 29380 | 0.021 / 0.09 / 0.77 | 0.108 / 0.35 | 0.27 | (-97.6, 32.8, -6.5) | 0 |
| larynx_small | Field | upper | 11184 | 0.019 / 0.09 / 0.36 | 0.029 / 0.14 | 0.15 | (35.2, -28.2, -12.6) | 0 |
| larynx_small | Field | lower | 11206 | 0.019 / 0.09 / 0.72 | 0.029 / 0.14 | 0.19 | (34.1, -26.5, -18) | 0 |
| nose | Field | upper | 4214 | 0.003 / 0.01 / 0.11 | 0.003 / 0.01 | 0.02 | (-19.7, 6.2, 13.9) | 0 |
| nose | Field | lower | 4214 | 0.003 / 0.01 / 0.1 | 0.003 / 0.01 | 0.02 | (-20, 5.5, 13.1) | 0 |
| scalp | Field | upper | 14755 | 0.013 / 0.05 / 0.26 | 0.016 / 0.06 | 0.11 | (74.6, -55.1, -24.6) | 0 |
| scalp | Field | lower | 14802 | 0.013 / 0.05 / 0.27 | 0.016 / 0.06 | 0.11 | (74.5, -55.2, -24.6) | 0 |
| test_bolus_standard | Field | upper | 14576 | 0.002 / 0.01 / 0.08 | 0.002 / 0.01 | 0.02 | (63.3, 11.5, 9.3) | 0 |
| test_bolus_standard | Field | lower | 14572 | 0.002 / 0.01 / 0.08 | 0.002 / 0.01 | 0.02 | (-31.5, 1.6, -50.2) | 0 |

### Thin parts

The uncut mould's own row comes first for each body: what was thin before the split.

| body | sweep | half | skin mm² | under 1 mm: mm² (%) | of it made by the cut: mm² (%) | that against cavity / outer wall / channel / more mating face mm² | under 2 mm: mm² (%) | of it made by the cut: mm² (%) | patches the cut made | largest: mm², median mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | uncut mould | - | 61483 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| chin | Field | upper | 38643 | 75.6 (0.2) | 75.6 (0.2) | 75 / 0 / 0 / 1 | 205.3 (0.53) | 205.3 (0.53) | 2 | 42.2, 0.34 | (21.8, -14.9, -30.6) |
| chin | Field | lower | 42497 | 400.4 (0.94) | 400.4 (0.94) | 327 / 73 / 0 / 0 | 634.2 (1.49) | 634.2 (1.49) | 9 | 172.1, 0.29 | (-41.4, 16.9, -4.7) |
| ear | uncut mould | - | 49749 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| ear | Field | upper | 31495 | 0.3 (0) | 0.3 (0) | 0 / 0 / 0 / 0 | 0.5 (0) | 0.5 (0) | 0 | - | - |
| ear | Field | lower | 31546 | 5.4 (0.02) | 5.4 (0.02) | 5 / 0 / 0 / 0 | 6.9 (0.02) | 6.9 (0.02) | 1 | 5.1, 0.32 | (-5.1, 34.6, -25.3) |
| eye | uncut mould | - | 30717 | 0.1 (0) | - | - | 0.1 (0) | - | - | - | - |
| eye | Field | upper | 19874 | 41.2 (0.21) | 41.2 (0.21) | 41 / 0 / 0 / 0 | 100.3 (0.5) | 100.3 (0.5) | 1 | 38.9, 0.26 | (16.5, -3.2, -17.3) |
| eye | Field | lower | 21337 | 124.1 (0.58) | 124.1 (0.58) | 23 / 0 / 101 / 0 | 165.8 (0.78) | 165.7 (0.78) | 6 | 52.6, 0.19 | (-20.1, -2.2, 31.1) |
| larynx_large | uncut mould | - | 191788 | 1.9 (0) | - | - | 1.9 (0) | - | - | - | - |
| larynx_large | Field | upper | 128113 | 588 (0.46) | 586.1 (0.46) | 508 / 55 / 20 / 3 | 1420.5 (1.11) | 1418.6 (1.11) | 27 | 184, 0.37 | (41.4, -25.7, 22.4) |
| larynx_large | Field | lower | 122250 | 190 (0.16) | 190 (0.16) | 157 / 0 / 30 / 3 | 389.3 (0.32) | 389.3 (0.32) | 18 | 34.8, 0.18 | (-1.3, -6.3, -47.5) |
| larynx_small | uncut mould | - | 72186 | 15.1 (0.02) | - | - | 22.3 (0.03) | - | - | - | - |
| larynx_small | Field | upper | 46046 | 383.6 (0.83) | 379.3 (0.82) | 265 / 4 / 110 / 0 | 742.4 (1.61) | 735.5 (1.6) | 12 | 184.1, 0.48 | (-32.9, -4.9, 6) |
| larynx_small | Field | lower | 48432 | 112.3 (0.23) | 104.1 (0.21) | 85 / 0 / 19 / 0 | 158.6 (0.33) | 147.1 (0.3) | 8 | 24.1, 0.13 | (33, -19.1, -24.6) |
| nose | uncut mould | - | 31934 | 0.2 (0) | - | - | 0.2 (0) | - | - | - | - |
| nose | Field | upper | 18186 | 0 (0) | 0 (0) | 0 / 0 / 0 / 0 | 0 (0) | 0 (0) | 0 | - | - |
| nose | Field | lower | 22123 | 5.4 (0.02) | 5.2 (0.02) | 5 / 0 / 0 / 0 | 6.4 (0.03) | 6.2 (0.03) | 1 | 3.7, 0.33 | (-18, 6.6, 15.2) |
| scalp | uncut mould | - | 152711 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| scalp | Field | upper | 89314 | 406.8 (0.46) | 406.8 (0.46) | 403 / 4 / 0 / 0 | 656.4 (0.74) | 656.4 (0.74) | 3 | 198.9, 0.31 | (-69.3, -41.7, -1.4) |
| scalp | Field | lower | 92849 | 0 (0) | 0 (0) | 0 / 0 / 0 / 0 | 0 (0) | 0 (0) | 0 | - | - |
| test_bolus_standard | uncut mould | - | 120197 | 0.1 (0) | - | - | 0.1 (0) | - | - | - | - |
| test_bolus_standard | Field | upper | 71888 | 0.6 (0) | 0.5 (0) | 1 / 0 / 0 / 0 | 0.6 (0) | 0.5 (0) | 0 | - | - |
| test_bolus_standard | Field | lower | 77338 | 5.4 (0.01) | 5.4 (0.01) | 5 / 0 / 0 / 0 | 7 (0.01) | 7 (0.01) | 2 | 2.5, 0.23 | (-61.8, 14.4, -13.4) |

### Land: from the traced line to the outer wall, across the mating face

| body | sweep | half | least mm | at | p10 mm | median mm | % of line under 1 mm | % under 2 mm | % enclosed | % off the face |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 17.67 | (28.4, -11.5, -35.4) | 19 | 25.3 | 0 | 0 | 0.3 | 0 |
| chin | Field | lower | 17.67 | (28.4, -11.5, -35.4) | 19 | 25.3 | 0 | 0 | 0.3 | 0 |
| ear | Field | upper | 15.99 | (-4.2, -36.9, 8.9) | 16.7 | 19.2 | 0 | 0 | 0.8 | 9.2 |
| ear | Field | lower | 15.99 | (-4.2, -36.9, 8.9) | 16.7 | 19.1 | 0 | 0 | 0.8 | 9.2 |
| eye | Field | upper | 15.66 | (23.1, -6.1, -10.8) | 16.6 | 20 | 0 | 0 | 0.6 | 0 |
| eye | Field | lower | 15.66 | (23.1, -6.1, -10.8) | 16.6 | 20.1 | 0 | 0 | 0.6 | 0 |
| larynx_large | Field | upper | 18.65 | (113.6, 15.1, -30.3) | 19.7 | 30.6 | 0 | 0 | 12 | 6.8 |
| larynx_large | Field | lower | 18.66 | (113.6, 15.1, -30.3) | 19.7 | 30.9 | 0 | 0 | 12.1 | 6.8 |
| larynx_small | Field | upper | 17.12 | (-4.6, 16.1, 44.8) | 18.1 | 22.7 | 0 | 0 | 32.2 | 0 |
| larynx_small | Field | lower | 17.13 | (-4.6, 16.1, 44.8) | 18.1 | 22.7 | 0 | 0 | 32.7 | 0 |
| nose | Field | upper | 15.64 | (20.7, 8.8, 17.5) | 15.9 | 16.6 | 0 | 0 | 2.4 | 0 |
| nose | Field | lower | 15.65 | (20.7, 8.8, 17.5) | 15.9 | 16.6 | 0 | 0 | 1.8 | 0 |
| scalp | Field | upper | 17.61 | (-2.6, 1.9, -59.4) | 18.4 | 22.2 | 0 | 0 | 0 | 0 |
| scalp | Field | lower | 17.62 | (-2.6, 1.9, -59.4) | 18.4 | 22.2 | 0 | 0 | 1.4 | 0 |
| test_bolus_standard | Field | upper | 16.8 | (-65.1, 12.4, -0) | 18.3 | 24.1 | 0 | 0 | 1 | 0 |
| test_bolus_standard | Field | lower | 16.81 | (-65.1, 12.4, -0) | 18.3 | 24.1 | 0 | 0 | 0.2 | 0 |

### Thin for its size: each half's thinnest section against its own longest side

| body | sweep | half | half, mm | longest side mm | thinnest section mm | % of the longest side | at | that stretch mm² | half the wall is under mm | % of the longest side | land p10 mm | % of the longest side |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 124.2 × 51.5 × 105.7 | 124.2 | 14.15 | 11.4 | (55.9, 17.4, 12.3) | 555 | 31.14 | 25.1 | 19 | 15.3 |
| chin | Field | lower | 124.2 × 50.6 × 105.7 | 124.2 | 8.1 | 6.5 | (-26.4, 15.8, 17.8) | 556 | 23.73 | 19.1 | 19 | 15.3 |
| ear | Field | upper | 27.5 × 106 × 112.5 | 112.5 | 16.1 | 14.3 | (-4.4, -47.6, 1.8) | 655 | 20.37 | 18.1 | 16.7 | 14.9 |
| ear | Field | lower | 31.2 × 106 × 112.5 | 112.5 | 13.42 | 11.9 | (2.2, 46.2, 17.4) | 694 | 19.08 | 17 | 16.7 | 14.8 |
| eye | Field | upper | 78.5 × 30.4 × 90.7 | 90.7 | 12.84 | 14.2 | (-34.1, -4.8, 8) | 485 | 21.4 | 23.6 | 16.6 | 18.3 |
| eye | Field | lower | 78.5 × 30.6 × 90.7 | 90.7 | 14.07 | 15.5 | (33.8, -7.6, 5.9) | 318 | 21.38 | 23.6 | 16.6 | 18.3 |
| larynx_large | Field | upper | 265.8 × 97.1 × 147.3 | 265.8 | 15.86 | 6 | (-121.5, 26.6, 19.4) | 2412 | 36.87 | 13.9 | 19.7 | 7.4 |
| larynx_large | Field | lower | 265.8 × 96.7 × 147.3 | 265.8 | 17.52 | 6.6 | (118.9, -15.9, -64.3) | 1144 | 45.9 | 17.3 | 19.7 | 7.4 |
| larynx_small | Field | upper | 115 × 75.4 × 124.4 | 124.4 | 16.72 | 13.4 | (-34.4, -5.9, 4.7) | 431 | 29.12 | 23.4 | 18.1 | 14.5 |
| larynx_small | Field | lower | 114.8 × 67.1 × 124.4 | 124.4 | 16.37 | 13.2 | (-50.9, -15.4, 5.9) | 463 | 32.26 | 25.9 | 18.1 | 14.5 |
| nose | Field | upper | 72.7 × 43.8 × 84 | 84 | 14.99 | 17.8 | (-29.7, 5.7, 27.4) | 233 | 21.09 | 25.1 | 15.9 | 19 |
| nose | Field | lower | 72.7 × 46.7 × 84 | 84 | 15.73 | 18.7 | (33, -8.5, 1.4) | 189 | 32.91 | 39.2 | 15.9 | 18.9 |
| scalp | Field | upper | 184.5 × 96.2 × 155.1 | 184.5 | 17.26 | 9.4 | (0.9, -6.2, 59.7) | 1450 | 24.16 | 13.1 | 18.4 | 10 |
| scalp | Field | lower | 185.3 × 90 × 155.1 | 185.3 | 18.42 | 9.9 | (2.9, -7.2, 68.6) | 1290 | 37.96 | 20.5 | 18.4 | 9.9 |
| test_bolus_standard | Field | upper | 162.4 × 51.5 × 169 | 169 | 17.65 | 10.4 | (-73, 12.2, -1.7) | 971 | 24.99 | 14.8 | 18.3 | 10.8 |
| test_bolus_standard | Field | lower | 162.4 × 61.5 × 169 | 169 | 17.07 | 10.1 | (73.6, 7.4, -13) | 1232 | 25.93 | 15.3 | 18.3 | 10.9 |

### Standing: each half on the mould's two flat ends

| body | sweep | half | stands better on | tips at ° | height ÷ narrowest footprint | height mm | narrowest footprint mm | base: contact mm², tips at °, slenderness | top: contact mm², tips at °, slenderness | centre of mass |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | base | 21.7 | 2.2 | 105.7 | 48.3 | 4826, 21.7, 2.2 | 1907, 0.6, 5.9 | (-0.4, 16.6, -9.8) |
| chin | Field | lower | top | 27.4 | 2.2 | 105.7 | 48.5 | 1781, 8.7, 3.3 | 4616, 27.4, 2.2 | (1.2, -9.3, 9) |
| ear | Field | upper | top | 12.4 | 4.3 | 112.5 | 26 | 1869, 8.5, 5.4 | 2182, 12.4, 4.3 | (-11, 1.8, 1.7) |
| ear | Field | lower | base | 14.1 | 3.9 | 112.5 | 29.2 | 2338, 14.1, 3.9 | 1926, 10.6, 4.1 | (10.7, -2.2, -2.4) |
| eye | Field | upper | base | 12.7 | 3.7 | 90.7 | 24.5 | 1395, 12.7, 3.7 | 1351, 12.2, 3.7 | (1.8, 6.1, 1) |
| eye | Field | lower | base | 15.5 | 3.5 | 90.7 | 26.3 | 1708, 15.5, 3.5 | 1697, 15.5, 3.4 | (-1.2, -15.5, 1.3) |
| larynx_large | Field | upper | base | 30.2 | 1.8 | 147.3 | 83.2 | 15086, 30.2, 1.8 | 9296, 25.6, 1.8 | (1.8, 21.8, -14.2) |
| larynx_large | Field | lower | top | 28.9 | 1.8 | 147.3 | 81.1 | 6777, 9.8, 2.9 | 12506, 28.9, 1.8 | (0.1, -17.8, 0.9) |
| larynx_small | Field | upper | base | 17.2 | 3.1 | 124.4 | 40.6 | 3041, 17.2, 3.1 | 2710, 12.4, 3.2 | (11.5, 20, -2.6) |
| larynx_small | Field | lower | top | 22 | 2.3 | 124.4 | 53.7 | 3803, 21, 2.5 | 4051, 22, 2.3 | (4.8, -10.7, 1.1) |
| nose | Field | upper | base | 12.8 | 3.5 | 84 | 24.3 | 1305, 12.8, 3.5 | 1151, 10.1, 3.7 | (0.2, 16.6, -1) |
| nose | Field | lower | top | 26.4 | 1.9 | 84 | 43.1 | 2271, 24, 2 | 2372, 26.4, 1.9 | (-0.2, -10, 0.4) |
| scalp | Field | upper | base | 21.2 | 2.5 | 155.1 | 62.4 | 5901, 21.2, 2.5 | 6429, 19.5, 2.6 | (1.4, 9, 2) |
| scalp | Field | lower | base | 21.8 | 2.1 | 155.1 | 72.9 | 6596, 21.8, 2.1 | 5985, 16.1, 2.4 | (0.5, -29.6, -0.4) |
| test_bolus_standard | Field | upper | base | 9.1 | 5.5 | 169 | 30.8 | 3990, 9.1, 5.5 | 3669, 7.9, 5.7 | (0, 15.1, -2.6) |
| test_bolus_standard | Field | lower | top | 16.2 | 3.2 | 169 | 53.5 | 5289, 14.4, 3.3 | 5542, 16.2, 3.2 | (-1.7, -17.4, 0.3) |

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
| chin | Field | lower | 451 | 50 | 90 | 0 (0) | 0 (0) | 42.6 (9.5) | 0 / 0 | 0, 0 | - | 2, **23.9** | (-56.6, 1.8, -41.7) |
| ear | Field | upper | 396 | 88 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| ear | Field | lower | 374 | 72 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| eye | Field | upper | 336 | 77 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| eye | Field | lower | 332 | 88 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| larynx_large | Field | upper | 848 | 57 | 90 | 0 (0) | 0 (0) | 46.9 (5.5) | 0 / 0 | 0, 0 | - | 2, **44.7** | (-126.7, 26.4, 19.9) |
| larynx_large | Field | lower | 847 | 74 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| larynx_small | Field | upper | 470 | 59 | 89 | 0 (0) | 0 (0) | 1.8 (0.4) | 0 / 0 | 0, 0 | - | 1, 1.8 | (-48.4, 11.3, -31.2) |
| larynx_small | Field | lower | 454 | 84 | 91 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| nose | Field | upper | 303 | 80 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| nose | Field | lower | 302 | 86 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| scalp | Field | upper | 678 | 64 | 88 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| scalp | Field | lower | 654 | 84 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| test_bolus_standard | Field | upper | 635 | 85 | 91 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| test_bolus_standard | Field | lower | 646 | 76 | 89 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |

### Thin end: how thick each half is along the pull where it is thinnest

| body | sweep | half | pull off square ° | a face square to the pull would leave, of the wall | wall mm | thin end: of the wall (mm) | where | mating face's lean there ° | at the top: of the wall (mm; median across the width mm) | at the base: of the wall (mm; median mm) | between the ends: of the wall (mm) | at | the mould's own wall behind the cavity, along the pull: of the wall (mm) | by area: thin end mm² ÷ thick end mm² |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 26.2 | 0.51 | 16.4 | 0.87 (14.2) | between the ends | -2 | 0.94 (15.4; 15.8) | 2.2 (36.1; 44.3) | 0.87 (14.2) | (1, 8.5, 36.7) | 0.99 (16.2) | top 1907 ÷ 4826 = 0.40 |
| chin | Field | lower | 26.2 | 0.51 | 16.4 | **0.55** (9.1) | at the base | 12 | 1.67 (27.3; 46.7) | 0.55 (9.1; 18.1) | 0.55 (9.1) | (-46, -7.4, -52.8) | 0.99 (16.2) | base 1781 ÷ 4616 = 0.39 |
| ear | Field | upper | 2.7 | 0.95 | 16.2 | 1.07 (17.3) | between the ends | -1 | 1.23 (19.9; 24.4) | 1.1 (17.9; 18.9) | 1.07 (17.3) | (-7.9, 37.4, -25.6) | 0.98 (15.9) | base 1869 ÷ 2182 = 0.86 |
| ear | Field | lower | 2.7 | 0.95 | 16.2 | 0.92 (14.9) | at the top | 0 | 0.92 (14.9; 19.4) | 1.24 (20.1; 25.3) | 0.92 (14.9) | (11.5, 36.6, 55.8) | 0.99 (16) | top 1926 ÷ 2338 = 0.82 |
| eye | Field | upper | 0.3 | 0.99 | 15.88 | 0.98 (15.6) | between the ends | -1 | 0.98 (15.6; 20.7) | 1.14 (18.1; 21.4) | 0.98 (15.6) | (-23.5, 6.2, 44.6) | 0.98 (15.6) | top 1351 ÷ 1395 = 0.97 |
| eye | Field | lower | 0.3 | 0.99 | 15.88 | 1.14 (18.1) | between the ends | -2 | 1.4 (22.2; 25.2) | 1.39 (22; 24.9) | 1.14 (18.1) | (23, -13.4, 4.8) | 0.99 (15.7) | top 1697 ÷ 1708 = 0.99 |
| larynx_large | Field | upper | 21.8 | 0.60 | 18.44 | 0.82 (15.1) | between the ends | -3 | 0.96 (17.6; 38) | 1.84 (33.9; 64.7) | 0.82 (15.1) | (-113.7, 10.9, 15.8) | 1 (18.4) | top 9296 ÷ 15086 = 0.62 |
| larynx_large | Field | lower | 21.8 | 0.60 | 18.44 | 0.84 (15.4) | at the base | 3 | 1.79 (33; 49.9) | 0.84 (15.4; 31.3) | 0.84 (15.4) | (114.7, -4.2, -80.5) | 1 (18.4) | base 6777 ÷ 12506 = 0.54 |
| larynx_small | Field | upper | 3.9 | 0.93 | 16.37 | 1.23 (20.1) | at the base | -5 | 1.37 (22.5; 29.2) | 1.23 (20.1; 29.9) | 1.23 (20.1) | (-33.2, 19.3, -62.4) | 1 (16.3) | top 2710 ÷ 3041 = 0.89 |
| larynx_small | Field | lower | 3.9 | 0.93 | 16.37 | 0.94 (15.3) | between the ends | -8 | 1.42 (23.2; 33.9) | 1.34 (21.9; 37.8) | 0.94 (15.3) | (39.3, -15.6, -12.9) | 0.97 (15.8) | base 3803 ÷ 4051 = 0.94 |
| nose | Field | upper | 2.5 | 0.96 | 15.79 | 1.05 (16.6) | at the top | 2 | 1.05 (16.6; 19.2) | 1.13 (17.9; 21.1) | 1.05 (16.6) | (-21.1, 8.8, 41.7) | 0.99 (15.6) | top 1151 ÷ 1305 = 0.88 |
| nose | Field | lower | 2.5 | 0.96 | 15.79 | 1.24 (19.6) | between the ends | 1 | 1.86 (29.3; 38.2) | 1.71 (27.1; 38.5) | 1.24 (19.6) | (21.9, -8.1, 0.4) | 0.98 (15.5) | base 2271 ÷ 2372 = 0.96 |
| scalp | Field | upper | 4 | 0.93 | 17.27 | 0.95 (16.4) | at the top | -4 | 0.95 (16.4; 44.9) | 1.12 (19.3; 39.8) | 0.95 (16.4) | (-75.5, -7.3, 77.8) | 1 (17.2) | base 5901 ÷ 6429 = 0.92 |
| scalp | Field | lower | 4 | 0.93 | 17.27 | 0.93 (16.1) | between the ends | 0 | 0.96 (16.6; 21.7) | 1.38 (23.9; 27.8) | 0.93 (16.1) | (-5.8, -26.9, 62.1) | 0.98 (16.9) | top 5985 ÷ 6596 = 0.91 |
| test_bolus_standard | Field | upper | 0.6 | 0.99 | 17.02 | 1.02 (17.4) | between the ends | 5 | 1.26 (21.4; 22.9) | 1.34 (22.8; 24.5) | 1.02 (17.4) | (-63.4, 8.3, -14.6) | 0.99 (16.9) | top 3669 ÷ 3990 = 0.92 |
| test_bolus_standard | Field | lower | 0.6 | 0.99 | 17.02 | 1.08 (18.4) | at the base | 1 | 1.25 (21.3; 40.7) | 1.08 (18.4; 39.6) | 1.08 (18.4) | (63.5, -17.4, -85.1) | 0.99 (16.9) | base 5289 ÷ 5542 = 0.95 |

### Curving: the mating face against its line

| body | sweep | height range along the axis: face mm (line mm) | overshoot mm | off flat RMS / max: face mm | line mm | face − line RMS mm | bend ° over 10 mm: face mean / p90 (line's climb) |
|---|---|---|---|---|---|---|---|
| chin | Field | 35.5 (29.8) | 5.7 | 7.4 / 18.2 | 8.8 / 16 | -1.4 | 10 / 24.7 (14.7) |
| ear | Field | 7.5 (6.7) | 0.8 | 1.6 / 4.5 | 1.8 / 4.1 | -0.2 | 2.2 / 4.4 (5.3) |
| eye | Field | 12.1 (12.1) | 0 | 2.2 / 7.1 | 3.5 / 7 | -1.3 | 6.9 / 14 (15.3) |
| larynx_large | Field | 85.4 (84.9) | 0.5 | 20.7 / 43.4 | 21.4 / 42.1 | -0.8 | 10.9 / 22.1 (19.1) |
| larynx_small | Field | 44.5 (42.9) | 1.6 | 10.7 / 26.9 | 12.1 / 26.4 | -1.5 | 12.8 / 23.6 (19.8) |
| nose | Field | 14.2 (14.2) | 0 | 2.5 / 8.6 | 4.1 / 7.5 | -1.5 | 8.4 / 17.8 (17.8) |
| scalp | Field | 55.5 (54.6) | 0.9 | 13.7 / 33.6 | 17.1 / 33.6 | -3.4 | 9.1 / 20 (7.3) |
| test_bolus_standard | Field | 13 (12.9) | 0.1 | 2.6 / 8.2 | 3.7 / 7.8 | -1.1 | 2.5 / 5.4 (7.4) |

### What the quality measures cost, ms

| body | line and uncut mould | Loft halves | Field halves |
|---|---|---|---|
| chin | 69 | - | 2459 |
| ear | 40 | - | 1260 |
| eye | 28 | - | 1121 |
| larynx_large | 212 | - | 15439 |
| larynx_small | 70 | - | 2986 |
| nose | 29 | - | 1016 |
| scalp | 575 | - | 6118 |
| test_bolus_standard | 100 | - | 4978 |

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Bisector, solid surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|---|
| chin | 424 | - / - | - / - | - / - | - / - | 1115 / 425 |
| ear | 364 | - / - | - / - | - / - | - / - | 749 / 269 |
| eye | 179 | - / - | - / - | - / - | - / - | 267 / 211 |
| larynx_large | 5111 | - / - | - / - | - / - | - / - | 2928 / 1658 |
| larynx_small | 1198 | - / - | - / - | - / - | - / - | 1014 / 674 |
| nose | 166 | - / - | - / - | - / - | - / - | 221 / 165 |
| scalp | 1369 | - / - | - / - | - / - | - / - | 2162 / 717 |
| test_bolus_standard | 1564 | - / - | - / - | - / - | - / - | 953 / 597 |
