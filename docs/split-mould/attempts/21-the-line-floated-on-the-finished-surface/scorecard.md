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
| chin | 1 / 1 | 151 | 37.3 / 9.5 | 14.5 / 4.7 | 29.8 | 78 | 0.01 / 0.27 | 1.3 | 0.54 | 0 | 0 | 15.3 | 0 | 0 / 0 / 78 / 15.3 (all loops) |
| ear | 1 / 1 | 137 | 45.2 / 10.1 | 5.5 / 1.9 | 6.7 | 16 | 0.01 / 0.1 | 0 | 0.56 | 0 | 0 | 0 | 0 | 0 / 0 / 16 / 0 (all loops) |
| eye | 1 / 1 | 89 | 40.1 / 12.1 | 32.2 / 7.1 | 12.4 | 50 | 0.02 / 0.25 | 0 | 0.52 | 0 | 0 | 3.4 | 0 | 0 / 0 / 50 / 3.4 (all loops) |
| larynx_large | 2 / 2 | 473 | 42.1 / 9.8 | 18.8 / 3.3 | 85.1 | 84 | 0.02 / 0.25 | 0 | 0.34 | 150 | 4 | 162.1 | 0 | 150 / 4 / 84 / 185 (all loops) |
| ↳ loop 1 | 2 / 2 | 92 | 23.2 / 8.4 | 19.5 / 4.8 | 18.9 | 74 | 0.04 / 0.37 | 7.6 | 0.29 | 0 | 0 | 22.9 |  |  |
| larynx_small | 2 / 2 | 222 | 56 / 9.2 | 25 / 4.6 | 42.8 | 74 | 0.03 / 0.45 | 1.8 | 0.52 | 0 | 0 | 79.8 | 0 | 0 / 0 / 74 / 87.2 (all loops) |
| ↳ loop 1 | 2 / 2 | 148 | 24 / 6.7 | 9.5 / 3.5 | 18.8 | 54 | 0.02 / 0.23 | 0 | 0.72 | 0 | 0 | 7.4 |  |  |
| nose | 1 / 1 | 80 | 24.2 / 8.9 | 15.2 / 4.7 | 14.1 | 41 | 0.02 / 0.09 | 0 | 0.52 | 0 | 0 | 0 | 0 | 0 / 0 / 41 / 0 (all loops) |
| scalp | 1 / 1 | 223 | 34.3 / 5.1 | 6.3 / 2.1 | 54.5 | 59 | 0.01 / 0.05 | 0 | 0.58 | 0 | 0 | 72.4 | 0 | 0 / 0 / 59 / 72.4 (all loops) |
| test_bolus_standard | 1 / 1 | 251 | 23.9 / 4.8 | 6.5 / 2.1 | 12.9 | 23 | 0.01 / 0.06 | 0 | 0.61 | 0 | 0 | 0 | 0 | 0 / 0 / 24 / 0 (all loops) |

## Line consistency: median / max distance from the first trace, mm

| body | run twice | opened again | saved and reopened | turned 30° | turned 60° | turned 90° |
|---|---|---|---|---|---|---|
| chin | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.021 / 0.789 | 0.000 / 0.000 | 0.000 / 0.000 |
| ear | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.052 / 0.295 | 0.038 / 0.383 | 0.000 / 0.000 |
| eye | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.071 / 5.401 | 0.071 / 5.401 | 0.000 / 0.000 |
| larynx_large | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.025 / 0.737 | 0.025 / 0.737 | 0.000 / 0.000 |
| larynx_small | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.049 / 4.985 | 0.001 / 0.061 | 0.000 / 0.000 |
| nose | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.015 / 0.219 | 0.015 / 0.219 | 0.000 / 0.000 |
| scalp | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.002 / 0.005 | 0.000 / 0.001 | 0.000 / 0.000 |
| test_bolus_standard | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.001 | 0.000 / 0.000 | 0.000 / 0.000 |

## Flange flatness (whole flange in brackets)

| body | sweep | median ° | p90 ° | max ° | % area past 45° | steep area by cause, mm² |
|---|---|---|---|---|---|---|
| chin | Field | 27.9 (27.4) | 38 (46.3) | 80.7 (80.7) | 3.9 (11.2) | line climb 255.1, neither 133.4 |
| ear | Field | 3.6 (4.3) | 6.7 (15.9) | 53.5 (73) | 0 (0) | neither 0.6 |
| eye | Field | 6.8 (5.9) | 16 (18.9) | 64.7 (64.7) | 0.4 (0.3) | line climb 8.4, neither 10.9 |
| larynx_large | Field | 26.8 (25.7) | 57.3 (59.6) | 88.2 (88.2) | 19.6 (19.1) | line climb 3272.6, neither 2465.9 |
| larynx_small | Field | 24.1 (24.4) | 41.9 (54.4) | 82 (82) | 7.7 (16) | line climb 516.2, neither 346.6 |
| nose | Field | 8.9 (10.3) | 19.5 (48.2) | 41.2 (61) | 0 (12.6) |  |
| scalp | Field | 23.6 (26.4) | 38.9 (60.6) | 70 (80.9) | 4.9 (20.5) | line climb 417.2, neither 304.1 |
| test_bolus_standard | Field | 4.4 (7.4) | 9.4 (29.9) | 28.9 (41.4) | 0 (0) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Field | 0.4 / 12.7 / 47.9 | 0.6 / 23.3 / 74.1 |
| ear | Field | 0.1 / 2.6 / 42.1 | 0.1 / 3.8 / 51.5 |
| eye | Field | 0.4 / 5.5 / 42 | 0.4 / 10.7 / 42.8 |
| larynx_large | Field | 0.6 / 22.4 / 119.4 | 0.7 / 19.9 / 121.9 |
| larynx_small | Field | 0.7 / 12.2 / 64.4 | 0.9 / 24.3 / 105 |
| nose | Field | 0.4 / 5.1 / 14.6 | 0.5 / 5.8 / 19.5 |
| scalp | Field | 0.4 / 7.4 / 51.7 | 0.5 / 15.8 / 71.1 |
| test_bolus_standard | Field | 0.1 / 2.1 / 10.4 | 0.1 / 2.5 / 30.8 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | 2 (50.4 / 49.5) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.4 / 49.5 |
| ear | Field | 2 (50.8 / 49.1) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.8 / 49.1 |
| eye | Field | 2 (51.2 / 48.6) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51.2 / 48.6 |
| larynx_large | Field | 2 (51.2 / 48.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51.2 / 48.7 |
| larynx_small | Field | 2 (51.3 / 48.6) | 4 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51.3 / 48.6 |
| nose | Field | 2 (58.2 / 41.6) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 58.2 / 41.6 |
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
| chin | Field | 16.4 / 16.4 (13.2%) rebuilt | 6.3 (7.87) | 15.2; 18.9 / 25.2 (0) | 22 (2.2) | **0.22**, 2.8 | 0.27, 1.4 | 2 | 0.08, 0.18 | **470** (124, 0.41) | 0 | 50; **44** (10); 0 | 0.86 (14.2) / **0.56** (9.2); 26 | **8.9**; **5.8**, -1.4 | noisy line, thin flap, knife edge, thin end, curved line, curved face |
| ear | Field | 16.2 / 16.2 (14.4%) rebuilt | 11.9 (13.34) | 14.7; 16.5 / 18.8 (0) | 12 (4.3) | **0.20**, 2.3 | 0.31, 1.0 | 0 | 0.01, 0.11 | 8 (7, 0.41) | 0 | 88; 0 (0); 0 | 1.07 (17.4) / 0.92 (14.8); 3 | 1.8; 0.8, -0.2 | noisy line |
| eye | Field | 15.88 / 15.88 (17.5%) rebuilt | 14.0 (12.67) | 18.1; 16.4 / 20.0 (0) | 13 (3.7) | **0.27**, 4.0 | 0.31, 1.1 | 3 | 0.03, 0.12 | **224** (71, 0.46) | 0 | 75; 0 (0); 0 | 0.97 (15.4) / 1.14 (18.1); 0 | 3.5; 0.1, -1.3 | noisy line, thin flap |
| larynx_large | Field | 18.44 / 18.44 (6.9%) rebuilt | 5.9 (15.64) | 7.3; 19.5 / 30.4 (0) | 29 (1.8) | **0.25**, 2.9 | 0.34, **6.0** | 3 | 0.09, **0.27** | **801** (199, 0.37) | 0 | 57; **50** (6); 0 | 0.81 (14.9) / 0.83 (15.4); 22 | **21.5**; 0.4, -0.8 | noisy line, off the line, rough, thin flap, knife edge, curved line |
| larynx_small | Field | 16.37 / 16.37 (13.2%) rebuilt | 13.2 (16.39) | 14.4; 17.9 / 22.6 (0) | 17 (3.1) | **0.25**, 2.3 | 0.31, 2.3 | 7 | 0.09, **0.23** | **505** (199, 0.5) | 0 | 60; 2 (0); 0 | 1.22 (20) / 0.94 (15.3); 4 | **12.2**; 1.6, -1.5 | noisy line, rough, thin flap, curved line |
| nose | Field | 15.79 / 15.79 (18.8%) rebuilt | 17.8 (14.95) | 18.6; 15.7 / 16.5 (0) | 13 (3.5) | **0.21**, 0.6 | 0.24, 0.9 | 0 | 0.01, 0.02 | 5 (2, 0.58) | 0 | 80; 0 (0); 0 | 1.05 (16.6) / 1.24 (19.6); 3 | 4.1; 0.1, -1.5 | noisy line |
| scalp | Field | 17.27 / 17.27 (9.3%) rebuilt | 9.4 (17.26) | 9.9; 18.3 / 22.2 (0) | 21 (2.5) | 0.11, 0.6 | 0.13, 1.1 | 0 | 0.05, 0.13 | **398** (203, 0.32) | 0 | 65; 0 (0); 0 | 0.95 (16.4) / 0.93 (16.1); 4 | **17.2**; 1.2, -3.4 | thin flap, curved line |
| test_bolus_standard | Field | 17.02 / 17.02 (10.1%) rebuilt | 10.1 (17.07) | 10.7; 18.1 / 24.0 (0) | **9** (5.5) | 0.13, 0.5 | 0.16, 0.6 | 0 | 0.01, 0.03 | 4 (3, 0.35) | 0 | 85; 0 (0); 0 | 1.01 (17.3) / 1.08 (18.3); 1 | 3.8; 0.1, -1.1 | would tip |

## Height field: where the body is really parted

Every other sweep's flange starts at the traced line, so it parts the body on it. A height field parts the body
where its surface meets the skin, which is the traced line only where the surface was held to it. The rim wall
is the strip between the rim's two creases, about a millimetre wide; the traced line's own figure beside it is
what the test makes of a line known to be in the wall.

| body | slope limit ° | held to the line (within mm) | cell mm | parted along mm (traced mm) | off the traced line: mean / p90 / max mm | % of its length past 1 mm | % past 3 mm | % outside the rim wall (the traced line by the same test) |
|---|---|---|---|---|---|---|---|---|
| chin | 90 | yes (its range in a cell) | 1 | 303 (290) | 0.2 / 0.52 / 1.5 | 1.3 | 0 | 8.6 (10.6) |
| ear | 90 | yes (its range in a cell) | 1 | 266 (257) | 0.23 / 0.51 / 1 | 0.2 | 0 | 14.4 (21.5) |
| eye | 90 | yes (its range in a cell) | 1 | 177 (174) | 0.24 / 0.51 / 1.1 | 0.5 | 0 | 18.1 (21.6) |
| larynx_large | 90 | yes (its range in a cell) | 1 | 1027 (953) | 0.77 / 2.56 / 6.1 | 20.3 | 9 | 4.5 (4.3) |
| larynx_small | 90 | yes (its range in a cell) | 1 | 521 (485) | 0.36 / 0.9 / 2.3 | 7.6 | 0 | 63.2 (64.2) |
| nose | 90 | yes (its range in a cell) | 1 | 170 (168) | 0.19 / 0.41 / 0.9 | 0 | 0 | 6.5 (10.9) |
| scalp | 90 | yes (its range in a cell) | 1 | 503 (500) | 0.08 / 0.18 / 1.1 | 0.1 | 0 | 11.2 (13.1) |
| test_bolus_standard | 90 | yes (its range in a cell) | 1 | 414 (411) | 0.15 / 0.38 / 0.7 | 0 | 0 | 14.6 (14.5) |

## Height field: the axis it is built on, and the line along it

A height field through the line is at least as steep as the line climbs, and cannot follow two stretches of
line that lie one over the other. Both are the line seen along the axis, so this is the floor under the sweep.

| body | axis chosen for | off the line's fitted normal ° | footprint crossings (one loop over another) | line past 45° mm | steepest climb ° | height range mm | least skin held wrong over this axis, % of body |
|---|---|---|---|---|---|---|---|
| chin | the line's plane | 0 | 0 (0) | 15.3 | 78.2 | 29.8 | 0.1 |
| ear | the line's plane | 0 | 0 (0) | 0 | 16 | 6.7 | 0 |
| eye | the line's plane | 0 | 0 (0) | 3.4 | 50.3 | 12.4 | 0 |
| larynx_large | the line's plane | 0 | 4 (0) | 185 | 83.9 | 85.1 | 1.9 |
| larynx_small | the line's plane | 0 | 0 (0) | 87.2 | 73.6 | 42.8 | 0.4 |
| nose | the line's plane | 0 | 0 (0) | 0 | 41.2 | 14.1 | 0.1 |
| scalp | the line's plane | 0 | 0 (0) | 72.4 | 58.6 | 54.5 | 0 |
| test_bolus_standard | the line's plane | 0 | 0 (0) | 0 | 23.5 | 12.9 | 0.1 |

## Cavity: the body's own skin a half holds the wrong way round

Skin facing down the axis in the half that lifts off up it, or up in the half that comes away down: the cast has
to be flexed out of it whatever the flange does. The last column is the least any height field over this axis
could leave, so the part of the figure that belongs to the body and the axis rather than to the split.

| body | sweep | body skin mm² | held, upper / lower half mm² | % of body | held past 10° mm² | % of body | least possible over this axis mm² (% of body), past 10° mm² (%) |
|---|---|---|---|---|---|---|---|
| chin | Field | 13313 | 183 / 619 | 6 | 744 | 5.6 | 8 (0.1), 0 (0) |
| ear | Field | 11035 | 142 / 147 | 2.6 | 99 | 0.9 | 5 (0), 5 (0) |
| eye | Field | 4711 | 138 / 200 | 7.2 | 210 | 4.4 | 0 (0), 0 (0) |
| larynx_large | Field | 44343 | 2312 / 1738 | 9.1 | 3231 | 7.3 | 839 (1.9), 569 (1.3) |
| larynx_small | Field | 13617 | 735 / 177 | 6.7 | 560 | 4.1 | 48 (0.4), 6 (0) |
| nose | Field | 5950 | 38 / 110 | 2.5 | 40 | 0.7 | 4 (0.1), 0 (0) |
| scalp | Field | 41998 | 1233 / 1 | 2.9 | 1084 | 2.6 | 0 (0), 0 (0) |
| test_bolus_standard | Field | 32727 | 587 / 637 | 3.7 | 405 | 1.2 | 39 (0.1), 0 (0) |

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
| chin | 0 | 290 | 0.216 / 0.51 / 0.88 | (28.1, -12.9, -35.3) | 8 (2.8) | 47 | 311 | 8.9 / 16 |
| ear | 0 | 257 | 0.202 / 0.39 / 0.93 | (0.8, 28.6, 0.7) | 6 (2.3) | 126 | 321 | 1.8 / 4.1 |
| eye | 0 | 174 | 0.272 / 0.55 / 1.07 | (23.5, -5.9, -11.9) | 7 (4) | 84 | 429 | 3.5 / 7.2 |
| larynx_large | 0 | 844 | 0.240 / 0.52 / 0.98 | (46.6, -0.6, 24.7) | 22 (2.6) | 104 | 370 |  |
| ↳ | 1 | 110 | 0.327 / 0.65 / 0.84 | (17.7, -7, -46.3) | 6 (5.5) | 100 | 530 |  |
| ↳ | all | 953 | 0.251 / 0.54 / 0.98 | (46.6, -0.6, 24.7) | 28 (2.9) | 104 | 388 | 21.5 / 42.2 |
| larynx_small | 0 | 334 | 0.232 / 0.4 / 1.04 | (-32.4, -4.3, -6.8) | 5 (1.5) | 89 | 391 |  |
| ↳ | 1 | 151 | 0.281 / 0.51 / 0.71 | (4.6, 9, -23.7) | 6 (4) | 141 | 515 |  |
| ↳ | all | 485 | 0.248 / 0.43 / 1.04 | (-32.4, -4.3, -6.8) | 11 (2.3) | 105 | 430 | 12.2 / 26.4 |
| nose | 0 | 168 | 0.209 / 0.36 / 0.51 | (-19.9, 5.8, 13.3) | 1 (0.6) | 44 | 360 | 4.1 / 7.5 |
| scalp | 0 | 500 | 0.107 / 0.14 / 0.73 | (73.4, -54.6, -23.6) | 3 (0.6) | 8 | 114 | 17.2 / 33.4 |
| test_bolus_standard | 0 | 411 | 0.127 / 0.25 / 0.52 | (32.3, 4.4, 59.3) | 2 (0.5) | 54 | 211 | 3.8 / 7.8 |

### The line as cut: the edge where the mating face meets the cavity

| body | sweep | half | length mm (pieces) | fragments (mm) | wobble RMS / p95 / max mm | sharp turns per 100 mm | zigzag ° per 100 mm | off the traced line: mean / max mm | furthest off at | lip angle: p10 / median ° | % of edge with a lip under 30° / 45° |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 302 (1) | 1 (2) | 0.272 / 0.64 / 1.36 | 6 | 297 | 0.22 / 1.4 | (-43.9, 17.1, -20.5) | 64 / 114 | 1 / 4 |
| chin | Field | lower | 302 (1) | 1 (3) | 0.270 / 0.64 / 1.38 | 6.3 | 301 | 0.21 / 1.4 | (-44, 17.1, -20.5) | 40 / 65 | 2 / 14 |
| ear | Field | upper | 238 (3) | 2 (1) | 0.307 / 0.63 / 1.13 | 11.7 | 487 | 0.25 / 1 | (0.6, 27.4, 1.5) | 77 / 95 | 0 / 0 |
| ear | Field | lower | 237 (1) | 0 (0) | 0.313 / 0.68 / 1.08 | 11.8 | 483 | 0.25 / 1 | (0.7, 27.5, 1.3) | 72 / 88 | 0 / 1 |
| eye | Field | upper | 166 (2) | 3 (9) | 0.309 / 0.71 / 1.11 | 7.8 | 241 | 0.26 / 1.1 | (21.2, -6.2, -14.2) | 65 / 97 | 3 / 7 |
| eye | Field | lower | 175 (2) | 2 (2) | 0.289 / 0.62 / 1.1 | 9.1 | 335 | 0.25 / 1 | (22, -6.3, -13.9) | 71 / 85 | 0 / 0 |
| larynx_large | Field | upper | 1024 (5) | 8 (10) | 0.341 / 0.68 / 1.49 | 10.9 | 454 | 0.77 / 6 | (46.2, -29.9, 39.4) | 44 / 90 | 3 / 11 |
| larynx_large | Field | lower | 1024 (4) | 4 (7) | 0.340 / 0.65 / 1.5 | 10.2 | 434 | 0.78 / 6 | (46.3, -29.4, 39.8) | 61 / 94 | 1 / 4 |
| larynx_small | Field | upper | 508 (5) | 1 (0) | 0.310 / 0.59 / 1.45 | 12.2 | 437 | 0.36 / 2.3 | (-31.4, -3.7, 1.9) | 41 / 85 | 7 / 11 |
| larynx_small | Field | lower | 505 (8) | 8 (12) | 0.305 / 0.57 / 1.17 | 11.7 | 421 | 0.36 / 2.3 | (-31.4, -3.8, 1.7) | 61 / 98 | 3 / 6 |
| nose | Field | upper | 149 (3) | 5 (15) | 0.235 / 0.45 / 0.67 | 7.4 | 147 | 0.19 / 0.6 | (-13.1, 6.5, -17.4) | 80 / 93 | 0 / 0 |
| nose | Field | lower | 158 (3) | 3 (9) | 0.243 / 0.48 / 0.73 | 9.5 | 219 | 0.2 / 0.9 | (-2.8, 9.4, -23) | 74 / 88 | 0 / 0 |
| scalp | Field | upper | 503 (1) | 0 (0) | 0.128 / 0.14 / 1.23 | 0.4 | 77 | 0.09 / 1.1 | (-73.5, -55.1, -25.4) | 45 / 67 | 0 / 10 |
| scalp | Field | lower | 522 (1) | 0 (0) | 0.125 / 0.14 / 1.25 | 1.2 | 238 | 0.1 / 1.1 | (-73.5, -55.1, -25.5) | 102 / 118 | 0 / 0 |
| test_bolus_standard | Field | upper | 392 (4) | 3 (9) | 0.161 / 0.34 / 0.61 | 5.1 | 204 | 0.16 / 0.6 | (52.6, 9.2, 29.8) | 77 / 91 | 0 / 0 |
| test_bolus_standard | Field | lower | 392 (2) | 1 (9) | 0.162 / 0.34 / 0.6 | 4.8 | 202 | 0.16 / 0.6 | (-8.6, 1.6, -65.8) | 76 / 89 | 0 / 0 |

### Mating face roughness

| body | sweep | half | mating face mm² | RMS / p99 / max mm | along the axis: RMS / p99 mm | roughest 2 mm patch RMS mm | at | % not measured |
|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 9895 | 0.020 / 0.08 / 0.36 | 0.026 / 0.09 | 0.16 | (25.7, -14.8, -33.3) | 0 |
| chin | Field | lower | 9876 | 0.021 / 0.08 / 0.8 | 0.026 / 0.09 | 0.18 | (-47.3, 17.8, -20.6) | 0 |
| ear | Field | upper | 6683 | 0.005 / 0.01 / 0.25 | 0.005 / 0.01 | 0.11 | (0.7, 32.3, -1.2) | 0 |
| ear | Field | lower | 6679 | 0.005 / 0.01 / 0.24 | 0.006 / 0.01 | 0.11 | (0.4, 31.6, -1) | 0 |
| eye | Field | upper | 5315 | 0.009 / 0.03 / 0.25 | 0.010 / 0.04 | 0.12 | (11.8, 2.2, -23) | 0 |
| eye | Field | lower | 5300 | 0.009 / 0.03 / 0.39 | 0.010 / 0.04 | 0.12 | (11.2, 2.3, -23.2) | 0 |
| larynx_large | Field | upper | 29376 | 0.021 / 0.09 / 0.64 | 0.111 / 0.37 | 0.25 | (-40.9, -18.5, 15.6) | 0 |
| larynx_large | Field | lower | 29394 | 0.021 / 0.09 / 0.77 | 0.112 / 0.37 | 0.27 | (-49.5, -21.6, 44.9) | 0 |
| larynx_small | Field | upper | 11204 | 0.020 / 0.09 / 0.59 | 0.034 / 0.15 | 0.21 | (33, -19.5, -24.8) | 0 |
| larynx_small | Field | lower | 11227 | 0.021 / 0.09 / 0.71 | 0.035 / 0.15 | 0.23 | (32.9, -19.5, -24.8) | 0 |
| nose | Field | upper | 4217 | 0.003 / 0.01 / 0.09 | 0.003 / 0.01 | 0.02 | (-19.9, 5.8, 13.4) | 0 |
| nose | Field | lower | 4216 | 0.003 / 0.01 / 0.08 | 0.003 / 0.01 | 0.02 | (-19.9, 5.7, 13.4) | 0 |
| scalp | Field | upper | 14768 | 0.013 / 0.05 / 0.3 | 0.016 / 0.06 | 0.13 | (-73.1, -53.9, -26.2) | 0 |
| scalp | Field | lower | 14816 | 0.013 / 0.05 / 0.32 | 0.016 / 0.06 | 0.13 | (-73.5, -55.3, -25.1) | 0 |
| test_bolus_standard | Field | upper | 14578 | 0.002 / 0.01 / 0.1 | 0.002 / 0.01 | 0.03 | (-29.5, 1.6, -51.6) | 0 |
| test_bolus_standard | Field | lower | 14574 | 0.002 / 0.01 / 0.09 | 0.002 / 0.01 | 0.03 | (-29.5, 1.5, -51.6) | 0 |

### Thin parts

The uncut mould's own row comes first for each body: what was thin before the split.

| body | sweep | half | skin mm² | under 1 mm: mm² (%) | of it made by the cut: mm² (%) | that against cavity / outer wall / channel / more mating face mm² | under 2 mm: mm² (%) | of it made by the cut: mm² (%) | patches the cut made | largest: mm², median mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | uncut mould | - | 61483 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| chin | Field | upper | 38644 | 71.8 (0.19) | 71.8 (0.19) | 72 / 0 / 0 / 0 | 190 (0.49) | 190 (0.49) | 2 | 42.4, 0.4 | (21.8, -14.9, -30.6) |
| chin | Field | lower | 42541 | 398.6 (0.94) | 398.6 (0.94) | 338 / 61 / 0 / 0 | 654.5 (1.54) | 654.4 (1.54) | 10 | 124.2, 0.41 | (-39, 16.6, 1.3) |
| ear | uncut mould | - | 49749 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| ear | Field | upper | 31503 | 0.2 (0) | 0.2 (0) | 0 / 0 / 0 / 0 | 0.5 (0) | 0.5 (0) | 0 | - | - |
| ear | Field | lower | 31540 | 8 (0.03) | 8 (0.03) | 8 / 0 / 0 / 0 | 10.5 (0.03) | 10.5 (0.03) | 1 | 6.5, 0.41 | (-4.9, 34.2, -25.9) |
| eye | uncut mould | - | 30717 | 0.1 (0) | - | - | 0.1 (0) | - | - | - | - |
| eye | Field | upper | 19854 | 72.5 (0.37) | 72.5 (0.37) | 73 / 0 / 0 / 0 | 109.4 (0.55) | 109.4 (0.55) | 1 | 71.4, 0.46 | (17, -4.2, -17.7) |
| eye | Field | lower | 21408 | 151 (0.71) | 151 (0.71) | 17 / 0 / 134 / 0 | 179.5 (0.84) | 179.4 (0.84) | 4 | 69.1, 0.15 | (-20, -2, 32.2) |
| larynx_large | uncut mould | - | 191788 | 1.9 (0) | - | - | 1.9 (0) | - | - | - | - |
| larynx_large | Field | upper | 128073 | 608.8 (0.48) | 608 (0.47) | 544 / 41 / 20 / 3 | 1458.7 (1.14) | 1457.9 (1.14) | 24 | 198.8, 0.37 | (41.2, -24.2, 21) |
| larynx_large | Field | lower | 122319 | 193.3 (0.16) | 192.6 (0.16) | 160 / 0 / 31 / 2 | 395.3 (0.32) | 394.6 (0.32) | 17 | 36.6, 0.18 | (0.5, -6.3, -47.5) |
| larynx_small | uncut mould | - | 72186 | 15.1 (0.02) | - | - | 22.3 (0.03) | - | - | - | - |
| larynx_small | Field | upper | 46046 | 419.7 (0.91) | 415.2 (0.9) | 283 / 4 / 128 / 0 | 776.2 (1.69) | 769.1 (1.67) | 12 | 199.3, 0.5 | (-31, -4.4, 5.9) |
| larynx_small | Field | lower | 48473 | 97.7 (0.2) | 90.1 (0.19) | 74 / 0 / 16 / 0 | 139 (0.29) | 128 (0.26) | 9 | 15.8, 0.11 | (33.4, -22.7, -22) |
| nose | uncut mould | - | 31934 | 0.2 (0) | - | - | 0.2 (0) | - | - | - | - |
| nose | Field | upper | 18173 | 0.4 (0) | 0.3 (0) | 0 / 0 / 0 / 0 | 0.4 (0) | 0.3 (0) | 0 | - | - |
| nose | Field | lower | 22141 | 4.5 (0.02) | 4.4 (0.02) | 4 / 0 / 0 / 0 | 5.1 (0.02) | 4.9 (0.02) | 1 | 2.3, 0.58 | (-17.7, 6.6, 15.4) |
| scalp | uncut mould | - | 152711 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| scalp | Field | upper | 89334 | 398.4 (0.45) | 398.4 (0.45) | 396 / 3 / 0 / 0 | 663.5 (0.74) | 663.5 (0.74) | 3 | 202.6, 0.32 | (70, -42.9, -3.6) |
| scalp | Field | lower | 92856 | 0 (0) | 0 (0) | 0 / 0 / 0 / 0 | 0 (0) | 0 (0) | 0 | - | - |
| test_bolus_standard | uncut mould | - | 120197 | 0.1 (0) | - | - | 0.1 (0) | - | - | - | - |
| test_bolus_standard | Field | upper | 71895 | 0.4 (0) | 0.2 (0) | 0 / 0 / 0 / 0 | 0.4 (0) | 0.2 (0) | 0 | - | - |
| test_bolus_standard | Field | lower | 77336 | 4 (0.01) | 4 (0.01) | 4 / 0 / 0 / 0 | 5.1 (0.01) | 5.1 (0.01) | 1 | 3, 0.35 | (-61.7, 14.6, -13.5) |

### Land: from the traced line to the outer wall, across the mating face

| body | sweep | half | least mm | at | p10 mm | median mm | % of line under 1 mm | % under 2 mm | % enclosed | % off the face |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 17.74 | (28.3, -11.9, -35.3) | 18.9 | 25.2 | 0 | 0 | 0 | 0 |
| chin | Field | lower | 17.74 | (28.3, -11.9, -35.3) | 18.9 | 25.2 | 0 | 0 | 0 | 0 |
| ear | Field | upper | 15.81 | (-4.4, -37.1, 6.6) | 16.5 | 18.8 | 0 | 0 | 0 | 9.3 |
| ear | Field | lower | 15.82 | (-4.4, -37.1, 6.6) | 16.5 | 18.8 | 0 | 0 | 0 | 9.3 |
| eye | Field | upper | 15.2 | (23.6, -6, -10.9) | 16.4 | 20 | 0 | 0 | 0.6 | 0 |
| eye | Field | lower | 15.19 | (23.6, -6, -10.9) | 16.4 | 20 | 0 | 0 | 1.7 | 0 |
| larynx_large | Field | upper | 18.58 | (114.5, 5.2, -42.1) | 19.5 | 30.4 | 0 | 0 | 11.6 | 6.7 |
| larynx_large | Field | lower | 18.57 | (114.5, 5.2, -42.1) | 19.5 | 30.5 | 0 | 0 | 11.6 | 6.8 |
| larynx_small | Field | upper | 16.92 | (-3, 16.5, 45) | 17.9 | 22.6 | 0 | 0 | 31.1 | 0 |
| larynx_small | Field | lower | 16.93 | (-3, 16.5, 45) | 17.9 | 22.6 | 0 | 0 | 31.5 | 0 |
| nose | Field | upper | 15.42 | (20.9, 8.1, 16.5) | 15.7 | 16.6 | 0 | 0 | 0 | 0 |
| nose | Field | lower | 15.42 | (20.9, 8.1, 16.5) | 15.7 | 16.5 | 0 | 0 | 1.2 | 0 |
| scalp | Field | upper | 17.58 | (8.4, 1.8, -59.5) | 18.3 | 22.2 | 0 | 0 | 0 | 0 |
| scalp | Field | lower | 17.59 | (8.4, 1.8, -59.5) | 18.4 | 22.2 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Field | upper | 16.79 | (-65.1, 12.4, 0.2) | 18.1 | 24 | 0 | 0 | 0.5 | 0 |
| test_bolus_standard | Field | lower | 16.8 | (-65.1, 12.4, 0.2) | 18.1 | 24.1 | 0 | 0 | 0 | 0 |

### Thin for its size: each half's thinnest section against its own longest side

| body | sweep | half | half, mm | longest side mm | thinnest section mm | % of the longest side | at | that stretch mm² | half the wall is under mm | % of the longest side | land p10 mm | % of the longest side |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 124.2 × 51.5 × 105.7 | 124.2 | 14.1 | 11.4 | (55.9, 17.4, 12.2) | 556 | 31.17 | 25.1 | 18.9 | 15.2 |
| chin | Field | lower | 124.2 × 50.6 × 105.7 | 124.2 | 7.87 | 6.3 | (-26.3, 15.9, 17.9) | 558 | 23.73 | 19.1 | 18.9 | 15.2 |
| ear | Field | upper | 27.5 × 106 × 112.5 | 112.5 | 16.11 | 14.3 | (-4.5, -47.6, 1.8) | 656 | 20.32 | 18.1 | 16.5 | 14.7 |
| ear | Field | lower | 31.2 × 106 × 112.5 | 112.5 | 13.34 | 11.9 | (2.3, 46.2, 17.4) | 698 | 19.09 | 17 | 16.5 | 14.7 |
| eye | Field | upper | 78.5 × 30.4 × 90.7 | 90.7 | 12.67 | 14 | (-34.1, -4.6, 9) | 477 | 21.37 | 23.6 | 16.4 | 18.1 |
| eye | Field | lower | 78.5 × 30.7 × 90.7 | 90.7 | 13.9 | 15.3 | (34.2, -7.6, 6.6) | 298 | 21.38 | 23.6 | 16.4 | 18.1 |
| larynx_large | Field | upper | 265.8 × 97.1 × 147.3 | 265.8 | 15.64 | 5.9 | (-121.5, 26.8, 19.3) | 2382 | 36.85 | 13.9 | 19.5 | 7.3 |
| larynx_large | Field | lower | 265.8 × 96.7 × 147.3 | 265.8 | 17.5 | 6.6 | (118.9, -15.9, -64.3) | 1134 | 45.98 | 17.3 | 19.5 | 7.3 |
| larynx_small | Field | upper | 115 × 75.4 × 124.4 | 124.4 | 16.71 | 13.4 | (-34.4, -5.9, 4.7) | 468 | 29.08 | 23.4 | 17.9 | 14.4 |
| larynx_small | Field | lower | 114.8 × 67.1 × 124.4 | 124.4 | 16.39 | 13.2 | (-50.9, -15.4, 5.9) | 467 | 32.25 | 25.9 | 17.9 | 14.4 |
| nose | Field | upper | 72.7 × 43.8 × 84 | 84 | 14.95 | 17.8 | (-29.7, 5.7, 27.4) | 233 | 21.07 | 25.1 | 15.7 | 18.6 |
| nose | Field | lower | 72.7 × 46.8 × 84 | 84 | 15.73 | 18.7 | (33, -8.5, 1.4) | 189 | 33.01 | 39.3 | 15.7 | 18.6 |
| scalp | Field | upper | 184.5 × 96.5 × 155.1 | 184.5 | 17.26 | 9.4 | (0.3, -6.3, 59.9) | 1462 | 24.16 | 13.1 | 18.3 | 9.9 |
| scalp | Field | lower | 185.3 × 90 × 155.1 | 185.3 | 18.4 | 9.9 | (2.9, -7.2, 68.6) | 1290 | 37.94 | 20.5 | 18.4 | 9.9 |
| test_bolus_standard | Field | upper | 162.4 × 51.5 × 169 | 169 | 17.65 | 10.4 | (-73, 12.2, -1.7) | 970 | 25 | 14.8 | 18.1 | 10.7 |
| test_bolus_standard | Field | lower | 162.4 × 61.5 × 169 | 169 | 17.07 | 10.1 | (73.6, 7.5, -13) | 1225 | 25.93 | 15.3 | 18.1 | 10.7 |

### Standing: each half on the mould's two flat ends

| body | sweep | half | stands better on | tips at ° | height ÷ narrowest footprint | height mm | narrowest footprint mm | base: contact mm², tips at °, slenderness | top: contact mm², tips at °, slenderness | centre of mass |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | base | 21.7 | 2.2 | 105.7 | 48.3 | 4822, 21.7, 2.2 | 1907, 0.6, 5.9 | (-0.4, 16.6, -9.8) |
| chin | Field | lower | top | 27.4 | 2.2 | 105.7 | 48.5 | 1784, 8.8, 3.3 | 4616, 27.4, 2.2 | (1.2, -9.3, 8.9) |
| ear | Field | upper | top | 12.4 | 4.3 | 112.5 | 26 | 1867, 8.4, 5.4 | 2183, 12.4, 4.3 | (-11, 1.9, 1.7) |
| ear | Field | lower | base | 14.2 | 3.8 | 112.5 | 29.2 | 2340, 14.2, 3.8 | 1925, 10.6, 4.1 | (10.7, -2.3, -2.4) |
| eye | Field | upper | base | 12.8 | 3.7 | 90.7 | 24.6 | 1396, 12.8, 3.7 | 1335, 11.9, 3.7 | (1.8, 6.1, 0.9) |
| eye | Field | lower | top | 15.5 | 3.3 | 90.7 | 27.2 | 1707, 15.5, 3.5 | 1713, 15.5, 3.3 | (-1.3, -15.5, 1.4) |
| larynx_large | Field | upper | base | 30.3 | 1.8 | 147.3 | 83.2 | 15093, 30.3, 1.8 | 9275, 25.6, 1.8 | (1.8, 21.8, -14.3) |
| larynx_large | Field | lower | top | 28.9 | 1.8 | 147.3 | 81.3 | 6770, 9.8, 2.9 | 12527, 28.9, 1.8 | (0.1, -17.8, 0.9) |
| larynx_small | Field | upper | base | 17.2 | 3.1 | 124.4 | 40.7 | 3044, 17.2, 3.1 | 2694, 12.3, 3.2 | (11.5, 20, -2.6) |
| larynx_small | Field | lower | top | 22 | 2.3 | 124.4 | 54 | 3801, 21, 2.5 | 4068, 22, 2.3 | (4.8, -10.6, 1.1) |
| nose | Field | upper | base | 12.7 | 3.5 | 84 | 24.3 | 1303, 12.7, 3.5 | 1147, 10, 3.7 | (0.1, 16.6, -1) |
| nose | Field | lower | top | 26.5 | 1.9 | 84 | 43.2 | 2274, 24.1, 2 | 2375, 26.5, 1.9 | (-0.2, -9.9, 0.4) |
| scalp | Field | upper | base | 21.2 | 2.5 | 155.1 | 62.4 | 5896, 21.2, 2.5 | 6432, 19.5, 2.6 | (1.4, 9, 2) |
| scalp | Field | lower | base | 21.8 | 2.1 | 155.1 | 72.9 | 6601, 21.8, 2.1 | 5983, 16, 2.4 | (0.5, -29.6, -0.4) |
| test_bolus_standard | Field | upper | base | 9.1 | 5.5 | 169 | 30.9 | 3997, 9.1, 5.5 | 3669, 7.9, 5.7 | (0, 15.1, -2.6) |
| test_bolus_standard | Field | lower | top | 16.2 | 3.2 | 169 | 53.5 | 5282, 14.4, 3.3 | 5542, 16.2, 3.2 | (-1.6, -17.4, 0.3) |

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
| chin | Field | upper | 450 | 82 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| chin | Field | lower | 453 | 50 | 90 | 0 (0) | 0 (0) | 43.6 (9.6) | 0 / 0 | 0, 0 | - | 3, **23.9** | (-56.6, 1.9, -41.8) |
| ear | Field | upper | 396 | 88 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| ear | Field | lower | 379 | 72 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| eye | Field | upper | 338 | 75 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| eye | Field | lower | 334 | 88 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| larynx_large | Field | upper | 847 | 57 | 90 | 0 (0) | 0 (0) | 49.5 (5.8) | 0 / 0 | 0, 0 | - | 2, **47.4** | (-126.6, 26.6, 20.4) |
| larynx_large | Field | lower | 846 | 74 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| larynx_small | Field | upper | 476 | 60 | 89 | 0 (0) | 0 (0) | 1.9 (0.4) | 0 / 0 | 0, 0 | - | 1, 1.9 | (-48.4, 11.3, -31.2) |
| larynx_small | Field | lower | 443 | 85 | 91 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| nose | Field | upper | 302 | 80 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| nose | Field | lower | 303 | 86 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| scalp | Field | upper | 678 | 65 | 88 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| scalp | Field | lower | 656 | 84 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| test_bolus_standard | Field | upper | 635 | 85 | 91 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| test_bolus_standard | Field | lower | 646 | 76 | 89 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |

### Thin end: how thick each half is along the pull where it is thinnest

| body | sweep | half | pull off square ° | a face square to the pull would leave, of the wall | wall mm | thin end: of the wall (mm) | where | mating face's lean there ° | at the top: of the wall (mm; median across the width mm) | at the base: of the wall (mm; median mm) | between the ends: of the wall (mm) | at | the mould's own wall behind the cavity, along the pull: of the wall (mm) | by area: thin end mm² ÷ thick end mm² |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 26.3 | 0.51 | 16.4 | 0.86 (14.2) | between the ends | -2 | 0.94 (15.4; 15.9) | 2.18 (35.8; 44.2) | 0.86 (14.2) | (0.7, 8.5, 36.7) | 0.99 (16.2) | top 1907 ÷ 4822 = 0.40 |
| chin | Field | lower | 26.3 | 0.51 | 16.4 | **0.56** (9.2) | at the base | 13 | 1.67 (27.4; 46.7) | 0.56 (9.2; 18.1) | 0.56 (9.2) | (-46, -7.4, -52.8) | 0.99 (16.2) | base 1784 ÷ 4616 = 0.39 |
| ear | Field | upper | 2.8 | 0.95 | 16.2 | 1.07 (17.4) | between the ends | -1 | 1.23 (19.9; 24.4) | 1.1 (17.9; 18.9) | 1.07 (17.4) | (-7.9, 37.4, -25.6) | 0.98 (15.9) | base 1867 ÷ 2183 = 0.85 |
| ear | Field | lower | 2.8 | 0.95 | 16.2 | 0.92 (14.8) | at the top | 0 | 0.92 (14.8; 19.3) | 1.24 (20.1; 25.3) | 0.92 (14.8) | (11.5, 36.5, 55.8) | 0.99 (16) | top 1925 ÷ 2340 = 0.82 |
| eye | Field | upper | 0 | 1.00 | 15.88 | 0.97 (15.4) | at the top | -1 | 0.97 (15.4; 20.5) | 1.14 (18.1; 21.4) | 0.97 (15.4) | (-23.5, 6.3, 46.4) | 0.98 (15.6) | top 1335 ÷ 1396 = 0.96 |
| eye | Field | lower | 0 | 1.00 | 15.88 | 1.14 (18.1) | between the ends | -2 | 1.4 (22.3; 25.4) | 1.39 (22; 24.9) | 1.14 (18.1) | (23, -13.4, 4.8) | 0.99 (15.7) | base 1707 ÷ 1713 = 1.00 |
| larynx_large | Field | upper | 21.9 | 0.60 | 18.44 | 0.81 (14.9) | between the ends | -3 | 0.95 (17.5; 37.9) | 1.84 (33.9; 64.8) | 0.81 (14.9) | (-113.7, 10.9, 14.8) | 1 (18.4) | top 9275 ÷ 15093 = 0.61 |
| larynx_large | Field | lower | 21.9 | 0.60 | 18.44 | 0.83 (15.4) | at the base | 3 | 1.79 (33.1; 50) | 0.83 (15.4; 31.3) | 0.83 (15.4) | (114.7, -4.3, -80.5) | 1 (18.4) | base 6770 ÷ 12527 = 0.54 |
| larynx_small | Field | upper | 3.9 | 0.93 | 16.37 | 1.22 (20) | between the ends | -6 | 1.36 (22.3; 29.1) | 1.23 (20.1; 29.9) | 1.22 (20) | (31.6, 4.8, 32.9) | 1 (16.3) | top 2694 ÷ 3044 = 0.89 |
| larynx_small | Field | lower | 3.9 | 0.93 | 16.37 | 0.94 (15.3) | between the ends | -9 | 1.42 (23.3; 34.1) | 1.34 (21.9; 37.8) | 0.94 (15.3) | (39.3, -15.4, -12.9) | 0.97 (15.8) | base 3801 ÷ 4068 = 0.93 |
| nose | Field | upper | 2.6 | 0.95 | 15.79 | 1.05 (16.6) | at the top | 2 | 1.05 (16.6; 19.1) | 1.13 (17.9; 21) | 1.05 (16.6) | (-21.1, 8.8, 41.7) | 0.99 (15.6) | top 1147 ÷ 1303 = 0.88 |
| nose | Field | lower | 2.6 | 0.95 | 15.79 | 1.24 (19.6) | between the ends | 1 | 1.86 (29.4; 38.2) | 1.71 (27.1; 38.6) | 1.24 (19.6) | (21.9, -8.1, 0.4) | 0.98 (15.5) | base 2274 ÷ 2375 = 0.96 |
| scalp | Field | upper | 4 | 0.93 | 17.27 | 0.95 (16.4) | at the top | -4 | 0.95 (16.4; 44.9) | 1.11 (19.2; 39.7) | 0.95 (16.4) | (-75.5, -7.4, 77.8) | 1 (17.2) | base 5896 ÷ 6432 = 0.92 |
| scalp | Field | lower | 4 | 0.93 | 17.27 | 0.93 (16.1) | between the ends | 0 | 0.96 (16.6; 21.6) | 1.39 (23.9; 27.8) | 0.93 (16.1) | (-7.7, -26.9, 62.1) | 0.98 (16.9) | top 5983 ÷ 6601 = 0.91 |
| test_bolus_standard | Field | upper | 0.6 | 0.99 | 17.02 | 1.01 (17.3) | between the ends | 3 | 1.26 (21.4; 22.9) | 1.34 (22.8; 24.6) | 1.01 (17.3) | (-65.3, 8.3, -12.5) | 0.99 (16.9) | top 3669 ÷ 3997 = 0.92 |
| test_bolus_standard | Field | lower | 0.6 | 0.99 | 17.02 | 1.08 (18.3) | at the base | 1 | 1.25 (21.3; 40.7) | 1.08 (18.3; 39.6) | 1.08 (18.4) | (63.5, -17.4, -85.1) | 0.99 (16.9) | base 5282 ÷ 5542 = 0.95 |

### Curving: the mating face against its line

| body | sweep | height range along the axis: face mm (line mm) | overshoot mm | off flat RMS / max: face mm | line mm | face − line RMS mm | bend ° over 10 mm: face mean / p90 (line's climb) |
|---|---|---|---|---|---|---|---|
| chin | Field | 35.6 (29.8) | 5.8 | 7.4 / 18.3 | 8.9 / 16 | -1.4 | 10.1 / 25.1 (14.6) |
| ear | Field | 7.5 (6.7) | 0.8 | 1.6 / 4.4 | 1.8 / 4.1 | -0.2 | 2.2 / 4.2 (4.1) |
| eye | Field | 12.4 (12.4) | 0.1 | 2.2 / 7.2 | 3.5 / 7.2 | -1.3 | 7.2 / 14.4 (15.7) |
| larynx_large | Field | 85.5 (85.1) | 0.4 | 20.7 / 43.4 | 21.5 / 42.2 | -0.8 | 10.9 / 21.9 (18.4) |
| larynx_small | Field | 44.4 (42.8) | 1.6 | 10.7 / 26.9 | 12.2 / 26.4 | -1.5 | 12.9 / 23.7 (19.5) |
| nose | Field | 14.2 (14.1) | 0.1 | 2.6 / 8.6 | 4.1 / 7.5 | -1.5 | 8.6 / 18.2 (17.7) |
| scalp | Field | 55.7 (54.5) | 1.2 | 13.7 / 33.8 | 17.2 / 33.4 | -3.4 | 9.2 / 20.4 (7.5) |
| test_bolus_standard | Field | 13 (12.9) | 0.1 | 2.6 / 8.2 | 3.8 / 7.8 | -1.1 | 2.6 / 5.5 (7.3) |

### What the quality measures cost, ms

| body | line and uncut mould | Loft halves | Field halves |
|---|---|---|---|
| chin | 76 | - | 2636 |
| ear | 53 | - | 1380 |
| eye | 29 | - | 1171 |
| larynx_large | 224 | - | 16213 |
| larynx_small | 72 | - | 2922 |
| nose | 37 | - | 1081 |
| scalp | 383 | - | 6435 |
| test_bolus_standard | 137 | - | 5197 |

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Bisector, solid surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|---|
| chin | 446 | - / - | - / - | - / - | - / - | 1256 / 432 |
| ear | 393 | - / - | - / - | - / - | - / - | 824 / 322 |
| eye | 190 | - / - | - / - | - / - | - / - | 371 / 224 |
| larynx_large | 5010 | - / - | - / - | - / - | - / - | 3312 / 1298 |
| larynx_small | 1316 | - / - | - / - | - / - | - / - | 1051 / 858 |
| nose | 161 | - / - | - / - | - / - | - / - | 227 / 163 |
| scalp | 1320 | - / - | - / - | - / - | - / - | 2236 / 833 |
| test_bolus_standard | 1623 | - / - | - / - | - / - | - / - | 1120 / 565 |
