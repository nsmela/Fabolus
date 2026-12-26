# Parting split scorecard

Every body in tests/files/3mf against each sweep the view offers, under the view's own recipe.
Slopes and dihedrals are over the mating face: the flange outside the body and inside the mould.

**Moulds: rebuilt for this run at wall 2 mm, base 2 mm, top 2 mm (FABOLUS_SCORECARD_WALL=2,2); the fixture holds wall 2 mm, base 2 mm, top 2 mm.** The wall is the land round the cavity; see Quality.

| body | body, mm | mould, mm | wall mm | base / top mm | wall, % of the body's longest side | wall, % of the mould's longest side |
|---|---|---|---|---|---|---|
| chin | 93.4 × 33.2 × 72.9 | 95.4 × 37 × 76.9 | 2 | 2 / 2 | 2.1 | 2.1 |
| ear | 17 × 74.3 × 80.1 | 20.5 × 77.6 × 84.1 | 2 | 2 / 2 | 2.5 | 2.4 |
| eye | 47.6 × 17.6 × 59 | 50.8 × 20.9 × 63 | 2 | 2 / 2 | 3.4 | 3.2 |
| larynx_large | 229.4 × 78.9 × 110.4 | 232.9 × 82.5 × 114.4 | 2 | 2 / 2 | 0.9 | 0.9 |
| larynx_small | 83.3 × 58.8 × 91.6 | 86.7 × 61.6 × 95.6 | 2 | 2 / 2 | 2.2 | 2.1 |
| nose | 41.5 × 34 × 52.4 | 45.2 × 37.3 × 56.4 | 2 | 2 / 2 | 3.8 | 3.5 |
| scalp | 151.3 × 78.8 × 120.5 | 154.8 × 82.2 × 124.5 | 2 | 2 / 2 | 1.3 | 1.3 |
| test_bolus_standard | 129.1 × 46 × 135 | 132.4 × 49.6 × 139 | 2 | 2 / 2 | 1.5 | 1.4 |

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
| chin | Field | 8.6 (21.2) | 48.5 (61.7) | 78.5 (82.9) | 13.4 (25.2) | line climb 287.5, neither 195.3 |
| ear | Field | 6.6 (11) | 16.4 (23.8) | 51.2 (64.8) | 0.1 (0) | neither 1.1 |
| eye | Field | 13.3 (13.6) | 24.1 (27.4) | 71.3 (74.4) | 0.4 (0.3) | neither 4.9 |
| larynx_large | Field | 23.7 (35.6) | 57.9 (65.1) | 87.3 (88.2) | 19.1 (28.3) | line climb 1639.4, neither 1173.9 |
| larynx_small | Field | 32.5 (30.6) | 49.9 (64.8) | 81.1 (87.1) | 16.5 (24.1) | line climb 499.2, neither 280.7 |
| nose | Field | 11.8 (24.5) | 30 (53.3) | 47.5 (64.8) | 0.1 (24) | neither 1.1 |
| scalp | Field | 25.6 (31.1) | 47.4 (64.6) | 77.6 (87.9) | 12 (28.1) | line climb 427.7, neither 126.8 |
| test_bolus_standard | Field | 7.1 (14.5) | 12.8 (34.9) | 29.4 (47.3) | 0 (0.1) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Field | 0.2 / 24.5 / 62.6 | 0.3 / 24.2 / 102.1 |
| ear | Field | 0.5 / 16.1 / 31 | 0.4 / 13.3 / 43.3 |
| eye | Field | 1.3 / 14.7 / 35.8 | 1.3 / 13.4 / 56 |
| larynx_large | Field | 1 / 30.6 / 120.5 | 1 / 30.8 / 112.8 |
| larynx_small | Field | 1 / 29.2 / 91.9 | 1.2 / 44.3 / 121.9 |
| nose | Field | 1.1 / 21.4 / 31.9 | 1.1 / 15.3 / 47.2 |
| scalp | Field | 0.8 / 16.8 / 46.2 | 0.9 / 23.2 / 82.4 |
| test_bolus_standard | Field | 0.3 / 4.4 / 16.7 | 0.3 / 3.6 / 16.8 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | 2 (56 / 43.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56 / 43.8 |
| ear | Field | 2 (56.1 / 43.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.7 |
| eye | Field | 2 (53.3 / 46.4) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.3 / 46.4 |
| larynx_large | Field | 2 (55 / 44.9) | 2 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55 / 44.9 |
| larynx_small | Field | 2 (53.5 / 46.3) | 1 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.5 / 46.3 |
| nose | Field | 2 (55.8 / 44) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.8 / 44 |
| scalp | Field | 2 (62.1 / 37.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 62.1 / 37.8 |
| test_bolus_standard | Field | 2 (52.8 / 47.1) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.8 / 47.1 |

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
| chin | Field | 2 / 2 (2.1%) rebuilt | **1.5** (1.45) | 4.6; 4.4 / 10.6 (0) | 24 (2.2) | **0.24**, 3.4 | 0.28, 2.2 | **49** | 0.10, 0.17 | **1202** (636, 0.16) | 0 | 19; **52** (15); 40 | **0.76** (1.5) / **0.00** (0); 7 | **8.8**; 0.9, -1.4 | thin for its size, noisy line, sharp lip, thin flap, knife edge, thin end, curved line |
| ear | Field | 2 / 2 (2.4%) rebuilt | **2.5** (2.07) | **3.0**; 2.5 / 4.6 (1.9) | **8** (6.1) | **0.25**, **7.3** | 0.29, 1.0 | 0 | 0.06, 0.10 | **85** (66, 0.32) | 0 | 37; **45** (16); 34 | **0.79** (1.6) / **0.00** (0); 0 | 1.8; 0.1, 0.2 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end |
| eye | Field | 2 / 2 (3.2%) rebuilt | **2.9** (1.82) | 4.2; 2.6 / 5.5 (1.7) | **7** (5.6) | **0.29**, **5.2** | 0.30, 1.2 | 1 | 0.07, 0.08 | **287** (132, 0.44) | 0 | 51; **20** (9); 0 | **0.00** (0) / **0.00** (0); 0 | 3.5; 0.1, -0.4 | thin for its size, would tip, noisy line, thin flap, knife edge, thin end |
| larynx_large | Field | 2 / 2 (0.9%) rebuilt | **1.2** (2.75) | **1.3**; 2.9 / 12.2 (0.1) | 30 (1.8) | **0.28**, **6.5** | 0.31, **4.1** | 6 | **0.14**, **0.32** | **1319** (209, 0.45) | 0 | 26; **113** (15); 58 | **0.00** (0) / **0.00** (0); 2 | **21.4**; 0.9, **2.5** | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line, curved face |
| larynx_small | Field | 2 / 2 (2.1%) rebuilt | **2.3** (2.23) | **3.1**; 3.0 / 8.1 (0) | 15 (3.7) | **0.28**, **7.6** | 0.31, 1.7 | 7 | **0.17**, **0.23** | **636** (233, 0.64) | 0 | 43; **37** (10); 7 | **0.00** (0) / **0.00** (0); 0 | **12.1**; 1.8, -1.7 | thin for its size, narrow land, noisy line, rough, thin flap, knife edge, thin end, curved line |
| nose | Field | 2 / 2 (3.5%) rebuilt | **3.4** (1.92) | **3.4**; 1.9 / 2.6 (17.2) | **1** (5.9) | **0.24**, **6.5** | 0.25, 0.4 | 0 | 0.08, 0.11 | 17 (7, 0.55) | 0 | 60; 4 (2); 0 | **0.43** (0.9) / 1.43 (2.9); 0 | 4.1; 0.0, -1.0 | thin for its size, narrow land, would tip, noisy line, thin end |
| scalp | Field | 2 / 2 (1.3%) rebuilt | **1.3** (1.99) | **1.9**; 3.0 / 6.9 (0) | 14 (2.1) | 0.12, 0.4 | 0.13, 1.5 | 5 | 0.09, 0.16 | **948** (652, 0.28) | 0 | 45; **109** (19); 1 | **0.00** (0) / **0.49** (1); 0 | **17.1**; 1.0, -4.0 | thin for its size, narrow land, thin flap, knife edge, thin end, curved line |
| test_bolus_standard | Field | 2 / 2 (1.4%) rebuilt | **1.6** (2.24) | **2.3**; 3.2 / 9.0 (1) | **3** (8.2) | 0.17, 3.2 | 0.16, 0.2 | 0 | 0.02, 0.04 | **120** (49, 0.35) | 0 | 43; **53** (10); 10 | **0.43** (0.9) / **0.00** (0); 0 | 3.7; 0.0, -1.0 | thin for its size, narrow land, would tip, thin flap, knife edge, thin end |

## Height field: where the body is really parted

Every other sweep's flange starts at the traced line, so it parts the body on it. A height field parts the body
where its surface meets the skin, which is the traced line only where the surface was held to it. The rim wall
is the strip between the rim's two creases, about a millimetre wide; the traced line's own figure beside it is
what the test makes of a line known to be in the wall.

| body | slope limit ° | held to the line (within mm) | cell mm | parted along mm (traced mm) | off the traced line: mean / p90 / max mm | % of its length past 1 mm | % past 3 mm | % outside the rim wall (the traced line by the same test) |
|---|---|---|---|---|---|---|---|---|
| chin | 90 | yes (its range in a cell) | 1 | 306 (291) | 0.18 / 0.63 / 2.2 | 4.5 | 0 | 8.8 (4.4) |
| ear | 90 | yes (its range in a cell) | 1 | 265 (260) | 0.07 / 0.17 / 1 | 0 | 0 | 14.9 (8.9) |
| eye | 90 | yes (its range in a cell) | 1 | 178 (174) | 0.08 / 0.18 / 1.2 | 1.3 | 0 | 17.1 (14.6) |
| larynx_large | 90 | yes (its range in a cell) | 1 | 1018 (965) | 0.4 / 1.32 / 4 | 12.7 | 2.9 | 4.7 (3.4) |
| larynx_small | 90 | yes (its range in a cell) | 1 | 512 (489) | 0.27 / 0.96 / 1.8 | 8.3 | 0 | 57.9 (57.5) |
| nose | 90 | yes (its range in a cell) | 1 | 170 (169) | 0.05 / 0.14 / 0.4 | 0 | 0 | 6.4 (6) |
| scalp | 90 | yes (its range in a cell) | 1 | 503 (500) | 0.05 / 0.04 / 1.5 | 1 | 0 | 11.5 (11.1) |
| test_bolus_standard | 90 | yes (its range in a cell) | 1 | 414 (413) | 0.02 / 0.05 / 0.3 | 0 | 0 | 14.5 (14.5) |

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
| chin | Field | 13313 | 177 / 574 | 5.6 | 690 | 5.2 | 9 (0.1), 0 (0) |
| ear | Field | 11035 | 159 / 164 | 2.9 | 190 | 1.7 | 5 (0), 5 (0) |
| eye | Field | 4711 | 83 / 149 | 4.9 | 142 | 3 | 7 (0.1), 0 (0) |
| larynx_large | Field | 44343 | 2069 / 1778 | 8.7 | 2872 | 6.5 | 871 (2), 562 (1.3) |
| larynx_small | Field | 13617 | 888 / 292 | 8.7 | 402 | 3 | 20 (0.1), 7 (0) |
| nose | Field | 5950 | 39 / 106 | 2.4 | 34 | 0.6 | 4 (0.1), 0 (0) |
| scalp | Field | 41998 | 1385 / 200 | 3.8 | 1069 | 2.5 | 5 (0), 0 (0) |
| test_bolus_standard | Field | 32727 | 649 / 712 | 4.2 | 883 | 2.7 | 39 (0.1), 0 (0) |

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
| chin | Field | upper | 307 (1) | 1 (4) | 0.281 / 0.67 / 1.26 | 7.5 | 384 | 0.31 / 2.2 | (-24.6, -14, -29.2) | 15 / 159 | 16 / 17 |
| chin | Field | lower | 308 (1) | 2 (7) | 0.284 / 0.69 / 1.37 | 8.1 | 381 | 0.33 / 2.2 | (-24.4, -14.2, -29.2) | 10 / 35 | 49 / 53 |
| ear | Field | upper | 215 (3) | 12 (23) | 0.279 / 0.6 / 1.1 | 10.2 | 404 | 0.1 / 0.9 | (-2.2, 37, -10.8) | 73 / 98 | 0 / 0 |
| ear | Field | lower | 236 (2) | 1 (0) | 0.292 / 0.63 / 1.1 | 11.8 | 436 | 0.1 / 1 | (-2.1, 37.1, -10.8) | 65 / 87 | 0 / 1 |
| eye | Field | upper | 176 (4) | 3 (0) | 0.298 / 0.65 / 1.09 | 6.3 | 269 | 0.11 / 1.2 | (21.8, -6.2, -14.2) | 71 / 95 | 1 / 6 |
| eye | Field | lower | 165 (4) | 5 (9) | 0.292 / 0.6 / 1.03 | 7.9 | 237 | 0.11 / 1.1 | (21.3, -6.3, -14.1) | 55 / 88 | 0 / 6 |
| larynx_large | Field | upper | 1016 (5) | 14 (14) | 0.306 / 0.6 / 1.23 | 9.6 | 373 | 0.42 / 4.1 | (47.5, -32.6, 38.9) | 38 / 87 | 6 / 14 |
| larynx_large | Field | lower | 1017 (10) | 24 (24) | 0.313 / 0.58 / 1.24 | 9.9 | 389 | 0.42 / 4 | (47.7, -32.4, 39.2) | 49 / 103 | 3 / 8 |
| larynx_small | Field | upper | 482 (9) | 16 (20) | 0.308 / 0.57 / 1.3 | 12.4 | 404 | 0.31 / 1.7 | (-30.8, -2.9, 3.6) | 40 / 91 | 7 / 13 |
| larynx_small | Field | lower | 483 (6) | 12 (27) | 0.307 / 0.57 / 1.25 | 12.6 | 424 | 0.3 / 1.7 | (-30.7, -2.9, 3.5) | 46 / 101 | 2 / 10 |
| nose | Field | upper | 130 (2) | 12 (36) | 0.249 / 0.49 / 0.72 | 6.2 | 168 | 0.07 / 0.4 | (-0.3, 10.4, -26.2) | 80 / 99 | 0 / 0 |
| nose | Field | lower | 168 (3) | 1 (1) | 0.245 / 0.47 / 0.72 | 7.7 | 172 | 0.08 / 0.4 | (-3.1, 9.2, -22.8) | 68 / 87 | 0 / 0 |
| scalp | Field | upper | 504 (1) | 0 (0) | 0.127 / 0.15 / 1.17 | 0.6 | 89 | 0.09 / 1.5 | (74.7, -54.7, -24.8) | 32 / 48 | 5 / 45 |
| scalp | Field | lower | 532 (6) | 11 (27) | 0.123 / 0.16 / 1.14 | 1.5 | 285 | 0.08 / 1.5 | (74.7, -54.7, -25.2) | 111 / 145 | 0 / 0 |
| test_bolus_standard | Field | upper | 365 (5) | 20 (40) | 0.161 / 0.32 / 0.62 | 4.7 | 186 | 0.06 / 0.2 | (-54.9, 10.2, -33.2) | 71 / 98 | 0 / 0 |
| test_bolus_standard | Field | lower | 393 (3) | 2 (10) | 0.158 / 0.33 / 0.62 | 4.8 | 196 | 0.06 / 0.2 | (-54.4, 9.8, -33.7) | 67 / 88 | 0 / 0 |

### Mating face roughness

| body | sweep | half | mating face mm² | RMS / p99 / max mm | along the axis: RMS / p99 mm | roughest 2 mm patch RMS mm | at | % not measured |
|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 3634 | 0.024 / 0.1 / 0.39 | 0.036 / 0.16 | 0.14 | (27.1, -13.7, -35.7) | 0 |
| chin | Field | lower | 3582 | 0.024 / 0.1 / 0.43 | 0.037 / 0.15 | 0.17 | (-25.2, -15, -29.5) | 0 |
| ear | Field | upper | 1505 | 0.013 / 0.06 / 0.28 | 0.014 / 0.06 | 0.1 | (0.1, 32.7, -1.8) | 0 |
| ear | Field | lower | 1499 | 0.013 / 0.06 / 0.21 | 0.013 / 0.06 | 0.09 | (-1.6, 38.4, -10.8) | 0 |
| eye | Field | upper | 1267 | 0.015 / 0.07 / 0.19 | 0.016 / 0.08 | 0.08 | (2.9, 0.2, -26.5) | 0 |
| eye | Field | lower | 1268 | 0.016 / 0.07 / 0.24 | 0.017 / 0.08 | 0.08 | (2.9, 0.1, -26.6) | 0 |
| larynx_large | Field | upper | 14762 | 0.030 / 0.14 / 0.66 | 0.156 / 0.45 | 0.29 | (-98.1, 32.7, -6.4) | 0 |
| larynx_large | Field | lower | 14783 | 0.030 / 0.14 / 0.8 | 0.157 / 0.45 | 0.32 | (-98.2, 33.1, -5.8) | 0 |
| larynx_small | Field | upper | 4688 | 0.038 / 0.17 / 0.76 | 0.074 / 0.32 | 0.23 | (43, -15.4, 12.9) | 0 |
| larynx_small | Field | lower | 4698 | 0.038 / 0.17 / 0.87 | 0.078 / 0.32 | 0.23 | (34.5, -25.4, -18) | 0 |
| nose | Field | upper | 728 | 0.018 / 0.08 / 0.32 | 0.019 / 0.09 | 0.11 | (9.1, 13.4, 28) | 0 |
| nose | Field | lower | 728 | 0.019 / 0.08 / 0.3 | 0.020 / 0.09 | 0.11 | (9.6, 13.9, 26) | 0 |
| scalp | Field | upper | 4672 | 0.021 / 0.09 / 0.4 | 0.031 / 0.13 | 0.16 | (74.3, -53.6, -26.2) | 0 |
| scalp | Field | lower | 4725 | 0.021 / 0.09 / 0.4 | 0.031 / 0.13 | 0.15 | (74.3, -53.5, -26.2) | 0 |
| test_bolus_standard | Field | upper | 5603 | 0.003 / 0.02 / 0.1 | 0.004 / 0.02 | 0.04 | (-60.6, 14.4, -17.1) | 0 |
| test_bolus_standard | Field | lower | 5597 | 0.003 / 0.02 / 0.08 | 0.004 / 0.02 | 0.04 | (-61, 14.5, -16.6) | 0 |

### Thin parts

The uncut mould's own row comes first for each body: what was thin before the split.

| body | sweep | half | skin mm² | under 1 mm: mm² (%) | of it made by the cut: mm² (%) | that against cavity / outer wall / channel / more mating face mm² | under 2 mm: mm² (%) | of it made by the cut: mm² (%) | patches the cut made | largest: mm², median mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | uncut mould | - | 36558 | 6.9 (0.02) | - | - | 731.2 (2) | - | - | - | - |
| chin | Field | upper | 20225 | 365.9 (1.81) | 365.9 (1.81) | 234 / 132 / 0 / 0 | 2275 (11.25) | 2245.8 (11.1) | 5 | 232, 0.18 | (-1.6, -15.7, -22.8) |
| chin | Field | lower | 23404 | 843.5 (3.6) | 835.6 (3.57) | 678 / 155 / 2 / 1 | 2892.5 (12.36) | 2471 (10.56) | 6 | 636.1, 0.16 | (16.6, 14.8, 27.9) |
| ear | uncut mould | - | 27767 | 0.4 (0) | - | - | 492.9 (1.78) | - | - | - | - |
| ear | Field | upper | 15332 | 6.9 (0.05) | 6.5 (0.04) | 2 / 5 / 0 / 0 | 183.1 (1.19) | 52.8 (0.34) | 1 | 4.8, 0.63 | (-4.2, 38.5, -23.9) |
| ear | Field | lower | 15385 | 78.5 (0.51) | 78.5 (0.51) | 12 / 66 / 0 / 0 | 527.1 (3.43) | 178.3 (1.16) | 2 | 66.2, 0.32 | (3.9, 31.9, 24.8) |
| eye | uncut mould | - | 14386 | 0.1 (0) | - | - | 384.6 (2.67) | - | - | - | - |
| eye | Field | upper | 8070 | 186.2 (2.31) | 186.2 (2.31) | 46 / 141 / 0 / 0 | 438.8 (5.44) | 362.9 (4.5) | 4 | 132.4, 0.44 | (-16.7, 0.7, 29.3) |
| eye | Field | lower | 8804 | 100.6 (1.14) | 100.5 (1.14) | 32 / 30 / 39 / 0 | 521.8 (5.93) | 225.7 (2.56) | 4 | 42.1, 0.32 | (-17.3, -1.3, 23) |
| larynx_large | uncut mould | - | 135440 | 1.9 (0) | - | - | 264.3 (0.2) | - | - | - | - |
| larynx_large | Field | upper | 85812 | 785.2 (0.92) | 783.2 (0.91) | 513 / 233 / 36 / 1 | 1930.8 (2.25) | 1818.6 (2.12) | 29 | 182.6, 0.3 | (-98.9, 33.6, 9.5) |
| larynx_large | Field | lower | 78983 | 535.6 (0.68) | 535.6 (0.68) | 240 / 282 / 10 / 3 | 1572.9 (1.99) | 1450.8 (1.84) | 21 | 209.2, 0.45 | (107.3, -2.3, -56.3) |
| larynx_small | uncut mould | - | 43973 | 21.3 (0.05) | - | - | 281.4 (0.64) | - | - | - | - |
| larynx_small | Field | upper | 26471 | 385.9 (1.46) | 374.7 (1.42) | 319 / 53 / 0 / 2 | 849 (3.21) | 612.6 (2.31) | 11 | 233.2, 0.64 | (-32.9, -4.9, 6) |
| larynx_small | Field | lower | 26804 | 269.5 (1.01) | 260.8 (0.97) | 103 / 99 / 59 / 0 | 775.1 (2.89) | 699 (2.61) | 9 | 109.2, 0.21 | (36.9, -27.6, -7.2) |
| nose | uncut mould | - | 15813 | 0.2 (0) | - | - | 750.3 (4.74) | - | - | - | - |
| nose | Field | upper | 7339 | 9 (0.12) | 9 (0.12) | 0 / 9 / 0 / 0 | 144.6 (1.97) | 44.3 (0.6) | 2 | 6.6, 0.55 | (-21.6, 7.2, 21.9) |
| nose | Field | lower | 9893 | 7.7 (0.08) | 7.5 (0.08) | 8 / 0 / 0 / 0 | 601 (6.08) | 9.2 (0.09) | 1 | 4.9, 0.4 | (-18.5, 6.4, 14.9) |
| scalp | uncut mould | - | 108040 | 0.5 (0) | - | - | 1800.8 (1.67) | - | - | - | - |
| scalp | Field | upper | 58795 | 906.4 (1.54) | 905.9 (1.54) | 727 / 179 / 0 / 0 | 3235.1 (5.5) | 1394.5 (2.37) | 12 | 652.1, 0.28 | (11.8, -5.9, 58.6) |
| scalp | Field | lower | 58536 | 41.7 (0.07) | 41.7 (0.07) | 0 / 42 / 0 / 0 | 97.4 (0.17) | 59.3 (0.1) | 2 | 25.3, 0.39 | (76.7, -54.7, -24.1) |
| test_bolus_standard | uncut mould | - | 83661 | 0.1 (0) | - | - | 820.2 (0.98) | - | - | - | - |
| test_bolus_standard | Field | upper | 44814 | 15.5 (0.03) | 15.4 (0.03) | 1 / 13 / 1 / 0 | 227.5 (0.51) | 69.4 (0.15) | 1 | 13.2, 0.35 | (-65.3, 14.9, -15.1) |
| test_bolus_standard | Field | lower | 49948 | 104.7 (0.21) | 104.7 (0.21) | 9 / 96 / 0 / 0 | 814.3 (1.63) | 209.2 (0.42) | 5 | 49, 0.35 | (60.9, 1.3, -55.1) |

### Land: from the traced line to the outer wall, across the mating face

| body | sweep | half | least mm | at | p10 mm | median mm | % of line under 1 mm | % under 2 mm | % enclosed | % off the face |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 3.34 | (28.2, -12.5, -35.4) | 4.4 | 10.6 | 0 | 0 | 0 | 0 |
| chin | Field | lower | 3.35 | (28.2, -12.5, -35.4) | 4.4 | 10.6 | 0 | 0 | 0 | 0 |
| ear | Field | upper | 1.81 | (-4.2, -36.9, 8.9) | 2.5 | 4.7 | 0 | 1.9 | 0.4 | 9.2 |
| ear | Field | lower | 1.82 | (-4.2, -36.9, 8.9) | 2.5 | 4.6 | 0 | 1.9 | 0.4 | 9.2 |
| eye | Field | upper | 1.86 | (-23.8, -5.8, 5.1) | 2.6 | 5.5 | 0 | 1.7 | 1.7 | 0 |
| eye | Field | lower | 1.81 | (23.1, -6.1, -10.8) | 2.6 | 5.5 | 0 | 1.7 | 1.7 | 0 |
| larynx_large | Field | upper | 1.98 | (114.4, 4.1, -42.9) | 2.9 | 12.2 | 0 | 0.1 | 12.2 | 2.8 |
| larynx_large | Field | lower | 1.98 | (114.4, 4.1, -42.9) | 2.9 | 12.3 | 0 | 0.1 | 12.3 | 2.8 |
| larynx_small | Field | upper | 2.58 | (37.6, -26, 0) | 3 | 8.2 | 0 | 0 | 32.7 | 0 |
| larynx_small | Field | lower | 2.57 | (37.6, -26, 0) | 3 | 8.1 | 0 | 0 | 32 | 0 |
| nose | Field | upper | 1.8 | (20.6, 9.4, 18.3) | 2 | 2.6 | 0 | 16 | 1.8 | 0 |
| nose | Field | lower | 1.81 | (20.6, 9.4, 18.3) | 1.9 | 2.6 | 0 | 17.2 | 0 | 0 |
| scalp | Field | upper | 2.32 | (10.4, 1.6, -59.4) | 3 | 6.9 | 0 | 0 | 0 | 0 |
| scalp | Field | lower | 2.32 | (10.4, 1.6, -59.4) | 3.1 | 7 | 0 | 0 | 1.4 | 0 |
| test_bolus_standard | Field | upper | 1.71 | (-65.1, 12.4, -0) | 3.2 | 9 | 0 | 1 | 0.7 | 0 |
| test_bolus_standard | Field | lower | 1.71 | (-65.1, 12.4, -0) | 3.2 | 9 | 0 | 1 | 0 | 0 |

### Thin for its size: each half's thinnest section against its own longest side

| body | sweep | half | half, mm | longest side mm | thinnest section mm | % of the longest side | at | that stretch mm² | half the wall is under mm | % of the longest side | land p10 mm | % of the longest side |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 95.4 × 35.4 × 76.9 | 95.4 | 1.57 | 1.6 | (-1.6, -15.7, -22.8) | 278 | 14.38 | 15.1 | 4.4 | 4.6 |
| chin | Field | lower | 95.4 × 35.6 × 76.9 | 95.4 | 1.45 | 1.5 | (16.6, 14.8, 27.9) | 706 | 7.56 | 7.9 | 4.4 | 4.6 |
| ear | Field | upper | 13.9 × 77.6 × 84.1 | 84.1 | 2.38 | 2.8 | (-5.8, -36.5, 2.2) | 141 | 6.32 | 7.5 | 2.5 | 3 |
| ear | Field | lower | 17.4 × 77.6 × 84.1 | 84.1 | 2.07 | 2.5 | (3.8, 31.6, 24.4) | 158 | 3.83 | 4.6 | 2.5 | 3 |
| eye | Field | upper | 50.7 × 17.2 × 63 | 63 | 1.82 | 2.9 | (-16.2, -0.3, 27) | 236 | 7.17 | 11.4 | 2.6 | 4.2 |
| eye | Field | lower | 50.8 × 16.7 × 63 | 63 | 1.91 | 3 | (-17.3, -1.3, 26.1) | 100 | 5.24 | 8.3 | 2.6 | 4.2 |
| larynx_large | Field | upper | 232.9 × 81.1 × 114.4 | 232.9 | 2.75 | 1.2 | (-98.9, 33.6, 9.5) | 680 | 17.03 | 7.3 | 2.9 | 1.3 |
| larynx_large | Field | lower | 232.9 × 80.3 × 114.4 | 232.9 | 2.94 | 1.3 | (98.7, -3.9, -53.6) | 1183 | 25.89 | 11.1 | 2.9 | 1.3 |
| larynx_small | Field | upper | 86.7 × 60.8 × 95.6 | 95.6 | 2.3 | 2.4 | (-33.9, -5.6, 5.5) | 421 | 11.66 | 12.2 | 3 | 3.1 |
| larynx_small | Field | lower | 86.7 × 52.8 × 95.6 | 95.6 | 2.23 | 2.3 | (13.3, 6, -17.8) | 370 | 9.74 | 10.2 | 3 | 3.1 |
| nose | Field | upper | 45.2 × 30 × 56.4 | 56.4 | 2.12 | 3.8 | (-13.7, 12.9, 25.6) | 65 | 8.09 | 14.3 | 2 | 3.5 |
| nose | Field | lower | 45.2 × 33 × 56.4 | 56.4 | 1.92 | 3.4 | (5, -14.1, -0.2) | 94 | 8.93 | 15.8 | 1.9 | 3.4 |
| scalp | Field | upper | 154.8 × 81.2 × 124.5 | 154.8 | 1.99 | 1.3 | (17.6, -6.6, 58) | 1206 | 5.71 | 3.7 | 3 | 1.9 |
| scalp | Field | lower | 154.8 × 74.8 × 124.5 | 154.8 | 3.48 | 2.2 | (5, -8.7, 57.3) | 648 | 12.14 | 7.8 | 3.1 | 2 |
| test_bolus_standard | Field | upper | 132.4 × 36.5 × 139 | 139 | 2.75 | 2 | (-58.7, 15, 5.9) | 921 | 9.1 | 6.5 | 3.2 | 2.3 |
| test_bolus_standard | Field | lower | 132.4 × 46.6 × 139 | 139 | 2.24 | 1.6 | (-23.9, -22.4, 1.5) | 496 | 8.95 | 6.4 | 3.2 | 2.3 |

### Standing: each half on the mould's two flat ends

| body | sweep | half | stands better on | tips at ° | height ÷ narrowest footprint | height mm | narrowest footprint mm | base: contact mm², tips at °, slenderness | top: contact mm², tips at °, slenderness | centre of mass |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | base | 24.3 | 2.2 | 76.9 | 35 | 2490, 24.3, 2.2 | 196, 0, 18.1 | (0.5, 7, -11.2) |
| chin | Field | lower | top | 29.9 | 2.3 | 76.9 | 33.8 | 155, 0, 5 | 2362, 29.9, 2.3 | (0.6, -3.2, 13.2) |
| ear | Field | upper | top | 7.6 | 6.1 | 84.1 | 13.8 | 354, 2.3, 12 | 562, 7.6, 6.1 | (-3.6, 3.7, 3.3) |
| ear | Field | lower | base | 8.5 | 5.3 | 84.1 | 15.9 | 778, 8.5, 5.3 | 471, 6.3, 6 | (4.6, -4.4, -4.3) |
| eye | Field | upper | base | 7.2 | 5.6 | 63 | 11.1 | 273, 7.2, 5.6 | 243, 6.6, 5.3 | (3.9, -0.4, 1.5) |
| eye | Field | lower | base | 8.9 | 4.2 | 63 | 14.9 | 541, 8.9, 4.2 | 517, 8.7, 4.1 | (-1.6, -9.3, 1) |
| larynx_large | Field | upper | base | 31.7 | 1.7 | 114.4 | 67.1 | 9077, 31.7, 1.7 | 5878, 28.3, 1.6 | (2.5, 10.7, -11.7) |
| larynx_large | Field | lower | top | 30.2 | 1.8 | 114.4 | 64.9 | 2332, 1.7, 3.7 | 5471, 30.2, 1.8 | (-0.4, -8.3, -0.3) |
| larynx_small | Field | upper | base | 14.8 | 3.7 | 95.6 | 25.6 | 1034, 14.8, 3.7 | 918, 7.4, 3.5 | (9.6, 14.1, -4.4) |
| larynx_small | Field | lower | top | 22.9 | 2.1 | 95.6 | 45 | 1434, 20.7, 2.3 | 1468, 22.9, 2.1 | (8.3, -1.3, 2.5) |
| nose | Field | upper | base | 0.8 | 5.9 | 56.4 | 9.6 | 242, 0.8, 5.9 | 149, 0, 7.6 | (0.6, 8.4, -1.2) |
| nose | Field | lower | top | 25.2 | 1.9 | 56.4 | 30.3 | 947, 24.5, 2 | 991, 25.2, 1.9 | (-1.3, -4.5, 0.3) |
| scalp | Field | upper | top | 19.9 | 3 | 124.5 | 42 | 2693, 16.3, 2.8 | 3299, 19.9, 3 | (1, 5.4, 7.2) |
| scalp | Field | lower | base | 13.9 | 2.1 | 124.5 | 58.5 | 2206, 13.9, 2.1 | 1516, 6, 2.5 | (2.2, -12.8, -2.2) |
| test_bolus_standard | Field | upper | base | 3.2 | 8.2 | 139 | 16.9 | 1298, 3.2, 8.2 | 1102, 1.9, 9.1 | (1.4, 5.1, -4.6) |
| test_bolus_standard | Field | lower | top | 15.6 | 3.6 | 139 | 38.2 | 2677, 13.5, 3.8 | 2805, 15.6, 3.6 | (-3.6, -12.1, 1.4) |

### Holes through the mating face

| body | sweep | half | holes | rim in all mm | largest: rim mm | at | nearest to the cavity's edge mm | at | channels up through the land |
|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 0 | 0 | - | - | - | - | 0 |
| chin | Field | lower | 0 | 0 | - | - | - | - | 0 |
| ear | Field | upper | 0 | 0 | - | - | - | - | 0 |
| ear | Field | lower | 0 | 0 | - | - | - | - | 0 |
| eye | Field | upper | 0 | 0 | - | - | - | - | 0 |
| eye | Field | lower | 0 | 0 | - | - | - | - | 0 |
| larynx_large | Field | upper | 0 | 0 | - | - | - | - | 1 |
| larynx_large | Field | lower | 0 | 0 | - | - | - | - | 1 |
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
| chin | Field | upper | 349 | 44 | 90 | 0 (0) | 4.1 (1.2) | 27.4 (7.8) | 4.1 / 0 | 1, 4.1 | (-47.1, 18.1, -17.8) | 2, **18.1** | (-47.2, 18, -12.4) |
| chin | Field | lower | 354 | 19 | 90 | 9.1 (2.6) | 40.3 (11.4) | 51.8 (14.6) | 40.3 / 0 | 4, 19.7 | (38.9, 1.8, -33.9) | 3, **26.9** | (40.6, 4.2, -32.8) |
| ear | Field | upper | 249 | 69 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| ear | Field | lower | 279 | 37 | 89 | 0 (0) | 33.9 (12.1) | 44.9 (16.1) | 33.9 / 0 | 1, 33.9 | (4.1, 32.4, 24.9) | 1, **44.9** | (3.6, 33.3, 19.8) |
| eye | Field | upper | 231 | 15 | 90 | 9.8 (4.3) | 23.7 (10.3) | 28.9 (12.5) | 23.7 / 0 | 3, 12 | (-13.2, 0.1, 29.4) | 3, **12.0** | (-13.2, 0.1, 29.4) |
| eye | Field | lower | 230 | 51 | 90 | 0 (0) | 0 (0) | 20.4 (8.9) | 0 / 0 | 0, 0 | - | 1, **20.4** | (22.4, -10.6, 9.9) |
| larynx_large | Field | upper | 732 | 26 | 90 | 14.8 (2) | 57.7 (7.9) | 112.7 (15.4) | 57.7 / 0 | 4, 48.6 | (-98.5, 34, 1.7) | 4, **88.9** | (-100.1, 32.8, 12.3) |
| larynx_large | Field | lower | 746 | 14 | 90 | 27.7 (3.7) | 36.9 (5) | 42.5 (5.7) | 36.9 / 0 | 2, 22.7 | (110.7, -1.5, -55.5) | 2, **23.8** | (111, -1.4, -55) |
| larynx_small | Field | upper | 387 | 43 | 90 | 0 (0) | 6.6 (1.7) | 37.3 (9.6) | 6.6 / 0 | 1, 5.8 | (-36.6, 3.1, -20.5) | 1, **37.3** | (-33.2, 7.5, -30.2) |
| larynx_small | Field | lower | 392 | 38 | 90 | 0 (0) | 14.6 (3.7) | 31.8 (8.1) | 14.6 / 0 | 4, 5.7 | (-38.5, -7.8, 8.5) | 2, **17.5** | (-38.3, -8, 6.4) |
| nose | Field | upper | 199 | 60 | 91 | 0 (0) | 0 (0) | 3.7 (1.8) | 0 / 0 | 0, 0 | - | 2, 1.9 | (21.5, 12.3, 25.9) |
| nose | Field | lower | 196 | 78 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| scalp | Field | upper | 581 | 45 | 90 | 0 (0) | 1.4 (0.2) | 109.2 (18.8) | 1.4 / 0 | 0, 0 | - | 7, **48.4** | (-69.9, -25, 39.2) |
| scalp | Field | lower | 696 | 29 | 90 | 1.7 (0.2) | 6.6 (0.9) | 14.2 (2) | 6.6 / 0 | 2, 4.9 | (76.8, -54.6, -24.1) | 2, **9.2** | (76.8, -54.5, -23) |
| test_bolus_standard | Field | upper | 512 | 56 | 90 | 0 (0) | 0 (0) | 13.2 (2.6) | 0 / 0 | 0, 0 | - | 1, **13.2** | (-65.7, 14.9, -14.8) |
| test_bolus_standard | Field | lower | 516 | 43 | 90 | 0 (0) | 10.1 (1.9) | 53 (10.3) | 10.1 / 0 | 1, 10.1 | (60, 0.5, -65.1) | 2, **35.2** | (61.4, 1.5, -53) |

### Thin end: how thick each half is along the pull where it is thinnest

| body | sweep | half | pull off square ° | a face square to the pull would leave, of the wall | wall mm | thin end: of the wall (mm) | where | mating face's lean there ° | at the top: of the wall (mm; median across the width mm) | at the base: of the wall (mm; median mm) | between the ends: of the wall (mm) | at | the mould's own wall behind the cavity, along the pull: of the wall (mm) | by area: thin end mm² ÷ thick end mm² |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 6.6 | 0.88 | 2 | **0.76** (1.5) | at the top | 0 | 0.76 (1.5; 1.8) | 4.53 (9.1; 32.3) | 0.76 (1.5) | (-15.4, 3.2, 38) | 0.93 (1.9) | top 196 ÷ 2490 = 0.08 |
| chin | Field | lower | 6.6 | 0.88 | 2 | **0.00** (0) | at the base | 36 | 1.18 (2.4; 30.6) | 0 (0; 1.8) | 0 (0) | (45.8, -1.2, -38.4) | 0.83 (1.7) | base 155 ÷ 2362 = 0.07 |
| ear | Field | upper | 0 | 1.00 | 2 | **0.79** (1.6) | between the ends | 1 | 1.32 (2.6; 9.7) | 1.88 (3.8; 4.5) | 0.79 (1.6) | (4.3, 35.6, -24.4) | 0.9 (1.8) | base 354 ÷ 562 = 0.63 |
| ear | Field | lower | 0 | 1.00 | 2 | **0.00** (0) | at the top | -2 | 0 (0; 4.6) | 1.76 (3.5; 11.1) | 0 (0) | (9.2, 34.5, 41.6) | 0.92 (1.8) | top 471 ÷ 778 = 0.61 |
| eye | Field | upper | 0 | 1.00 | 2 | **0.00** (0) | at the top | 7 | 0 (0; 4.6) | 0.73 (1.5; 6) | 0 (0) | (-12.4, 0.8, 32.5) | 0.84 (1.7) | top 243 ÷ 273 = 0.89 |
| eye | Field | lower | 0 | 1.00 | 2 | **0.00** (0) | between the ends | 0 | 1.34 (2.7; 12.3) | 3.17 (6.3; 11.3) | 0 (0) | (22.2, -11.1, 7.8) | 0.89 (1.8) | top 517 ÷ 541 = 0.95 |
| larynx_large | Field | upper | 1.9 | 0.97 | 2 | **0.00** (0) | at the top | -1 | 0 (0; 26) | 8.15 (16.3; 42.4) | 0 (0) | (114.6, 4.3, 49.9) | 0.85 (1.7) | top 5878 ÷ 9077 = 0.65 |
| larynx_large | Field | lower | 1.9 | 0.97 | 2 | **0.00** (0) | at the base | 11 | 3.98 (8; 29.1) | 0 (0; 14.2) | 0 (0) | (114.6, 2.3, -64.1) | 0.96 (1.9) | base 2332 ÷ 5471 = 0.43 |
| larynx_small | Field | upper | 0 | 1.00 | 2 | **0.00** (0) | at the base | -1 | 0.91 (1.8; 11.1) | 0 (0; 12.2) | 0 (0) | (-31.5, -0.2, -48) | 0.84 (1.7) | top 918 ÷ 1034 = 0.89 |
| larynx_small | Field | lower | 0 | 1.00 | 2 | **0.00** (0) | between the ends | -33 | 4.33 (8.7; 12.3) | 2.76 (5.5; 16.7) | 0 (0) | (43.6, -2.9, -33.3) | 0.63 (1.3) | base 1434 ÷ 1468 = 0.98 |
| nose | Field | upper | 0 | 1.00 | 2 | **0.43** (0.9) | at the top | -1 | 0.43 (0.9; 4) | 1.11 (2.2; 5.5) | 0.43 (0.9) | (-20.7, 1.7, 27.9) | 0.91 (1.8) | top 149 ÷ 242 = 0.62 |
| nose | Field | lower | 0 | 1.00 | 2 | 1.43 (2.9) | between the ends | 3 | 6.69 (13.4; 21.1) | 5.37 (10.7; 22.5) | 1.43 (2.9) | (21.5, -1.1, -0.6) | 0.86 (1.7) | base 947 ÷ 991 = 0.96 |
| scalp | Field | upper | 0 | 1.00 | 2 | **0.00** (0) | at the top | 2 | 0 (0; 26.4) | 0 (0; 21.7) | 0 (0) | (66.7, -7, 62.5) | 0.96 (1.9) | base 2693 ÷ 3299 = 0.82 |
| scalp | Field | lower | 0 | 1.00 | 2 | **0.49** (1) | between the ends | 0 | 1.28 (2.6; 4.5) | 5.1 (10.2; 10.9) | 0.49 (1) | (65.3, -11.8, -23.9) | 0.79 (1.6) | top 1516 ÷ 2206 = 0.69 |
| test_bolus_standard | Field | upper | 0 | 1.00 | 2 | **0.43** (0.9) | between the ends | 1 | 2.95 (5.9; 8.1) | 3.23 (6.5; 8.9) | 0.43 (0.9) | (-65.2, 13.8, -14.3) | 0.9 (1.8) | top 1102 ÷ 1298 = 0.85 |
| test_bolus_standard | Field | lower | 0 | 1.00 | 2 | **0.00** (0) | at the top | - | 0 (0; 22.5) | 0 (0; 22.1) | 0 (0) | (60.4, -14.8, 68.4) | 0.89 (1.8) | base 2677 ÷ 2805 = 0.95 |

### Curving: the mating face against its line

| body | sweep | height range along the axis: face mm (line mm) | overshoot mm | off flat RMS / max: face mm | line mm | face − line RMS mm | bend ° over 10 mm: face mean / p90 (line's climb) |
|---|---|---|---|---|---|---|---|
| chin | Field | 36 (35.1) | 0.9 | 7.4 / 19 | 8.8 / 16 | -1.4 | 8.8 / 25.5 (14.3) |
| ear | Field | 18.7 (18.6) | 0.1 | 2 / 4.7 | 1.8 / 4.1 | 0.2 | 5.1 / 9.3 (6.3) |
| eye | Field | 17.1 (17) | 0.1 | 3.1 / 7.7 | 3.5 / 7 | -0.4 | 13.2 / 22.6 (15.9) |
| larynx_large | Field | 79.4 (78.5) | 0.9 | 23.9 / 44.1 | 21.4 / 42.1 | 2.5 | 13.9 / 27 (21) |
| larynx_small | Field | 53 (51.3) | 1.8 | 10.4 / 31.3 | 12.1 / 26.4 | -1.7 | 12.9 / 25.1 (19.7) |
| nose | Field | 15.1 (15.1) | 0 | 3.1 / 9 | 4.1 / 7.5 | -1 | 13.1 / 25.8 (17.8) |
| scalp | Field | 76.6 (75.6) | 1 | 13.1 / 33.8 | 17.1 / 33.6 | -4 | 10.7 / 19.5 (7.2) |
| test_bolus_standard | Field | 24.5 (24.4) | 0 | 2.7 / 7.9 | 3.7 / 7.8 | -1 | 4 / 6.9 (7.6) |

### What the quality measures cost, ms

| body | line and uncut mould | Loft halves | Field halves |
|---|---|---|---|
| chin | 42 | - | 1149 |
| ear | 38 | - | 638 |
| eye | 18 | - | 526 |
| larynx_large | 148 | - | 6545 |
| larynx_small | 46 | - | 1102 |
| nose | 21 | - | 416 |
| scalp | 392 | - | 2424 |
| test_bolus_standard | 76 | - | 1701 |

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Bisector, solid surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|---|
| chin | 405 | - / - | - / - | - / - | - / - | 609 / 234 |
| ear | 356 | - / - | - / - | - / - | - / - | 513 / 187 |
| eye | 195 | - / - | - / - | - / - | - / - | 280 / 123 |
| larynx_large | 4750 | - / - | - / - | - / - | - / - | 1793 / 1107 |
| larynx_small | 1138 | - / - | - / - | - / - | - / - | 635 / 416 |
| nose | 149 | - / - | - / - | - / - | - / - | 120 / 99 |
| scalp | 1343 | - / - | - / - | - / - | - / - | 1527 / 492 |
| test_bolus_standard | 1656 | - / - | - / - | - / - | - / - | 1247 / 426 |
