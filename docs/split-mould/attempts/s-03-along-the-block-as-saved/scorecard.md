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
| chin | Field | 26.9 (28) | 35.5 (52.7) | 75.3 (82.5) | 5.2 (20.7) | line climb 139.2, neither 40.5, seal 2.3 |
| ear | Field | 4.2 (6.8) | 9.2 (21.3) | 37.4 (37.4) | 0 (0) |  |
| eye | Field | 13 (11.6) | 24.3 (23.5) | 58.1 (58.1) | 1.4 (0.7) | line climb 7.5, neither 9.3 |
| larynx_large | Field | 33.5 (27.7) | 68.2 (67.6) | 87.6 (87.6) | 32 (28.5) | line climb 2796.6, neither 1843.1, seal 1.1 |
| larynx_small | Field | 27.4 (31.1) | 49.8 (64.5) | 77.8 (77.8) | 16.1 (27) | line climb 458.4, neither 269.3, seal 11 |
| nose | Field | 11.7 (23.9) | 27.1 (53.3) | 43.8 (61.5) | 0 (24.8) |  |
| scalp | Field | 28.3 (30.5) | 43.2 (64.6) | 67.3 (80.4) | 9 (25.7) | line climb 368, neither 30, seal 1.3 |
| test_bolus_standard | Field | 6.2 (14.4) | 12.3 (31.4) | 27.4 (47.4) | 0 (0) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Field | 0.2 / 20.2 / 36.4 | 0.3 / 22.4 / 64.5 |
| ear | Field | 0.4 / 12.4 / 33.1 | 0.4 / 11.2 / 39.5 |
| eye | Field | 1.2 / 17.9 / 47.4 | 1.5 / 23.4 / 49.7 |
| larynx_large | Field | 1.2 / 36.6 / 118.3 | 1 / 37.5 / 121.3 |
| larynx_small | Field | 1.3 / 25.7 / 59 | 1.5 / 38.5 / 94.3 |
| nose | Field | 1.1 / 11.2 / 21.3 | 1.2 / 13.5 / 19.1 |
| scalp | Field | 0.7 / 15.8 / 52.6 | 0.9 / 19.6 / 58.5 |
| test_bolus_standard | Field | 0.3 / 7 / 17.2 | 0.3 / 6.4 / 20 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | 2 (56.1 / 43.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.7 |
| ear | Field | 2 (56.1 / 43.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.7 |
| eye | Field | 2 (52.2 / 47.5) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.2 / 47.5 |
| larynx_large | Field | 2 (56.9 / 43) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.9 / 43 |
| larynx_small | Field | 2 (52.9 / 46.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.9 / 46.9 |
| nose | Field | 2 (56.9 / 43) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.9 / 43 |
| scalp | Field | 2 (62.1 / 37.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 62.1 / 37.8 |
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
| chin | Field | 2 / 2 (2.1%) | **1.1** (1.06) | **3.9**; 3.7 / 8.9 (1) | 25 (2.2) | **0.24**, 3.8 | 0.25, 1.9 | **38** | 0.10, 0.19 | **1365** (609, 0.19) | **2** (1.0) | 10; **82** (23); 66 | **0.62** (1.2) / **0.00** (0); 26 | **8.8**; 1.4, -1.5 | thin for its size, narrow land, noisy line, sharp lip, thin flap, hole, knife edge, thin end, curved line |
| ear | Field | 2 / 2 (2.4%) | **2.4** (1.99) | **2.5**; 2.1 / 4.5 (6.9) | **7** (7.1) | **0.25**, **7.3** | 0.27, 0.4 | 0 | 0.05, 0.08 | **103** (87, 0.41) | 0 | 33; **44** (15); 42 | **0.68** (1.4) / **0.00** (0); 3 | 1.8; 0.3, 0.1 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end |
| eye | Field | 2 / 2 (3.2%) | **2.3** (1.42) | **3.7**; 2.3 / 5.4 (4.6) | **6** (6.3) | **0.29**, **5.2** | 0.32, 1.1 | 6 | 0.10, 0.12 | **233** (63, 0.67) | 0 | 49; **20** (9); 0 | **0.00** (0) / **0.00** (0); 0 | 3.5; 0.1, -0.5 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end |
| larynx_large | Field | 2 / 2 (0.9%) | **1.1** (2.68) | **1.3**; 3.1 / 11.5 (0.3) | 31 (1.6) | **0.28**, **6.2** | 0.33, **6.0** | 6 | **0.16**, **0.26** | **1578** (575, 0.33) | 0 | 18; **91** (13); 74 | **0.00** (0) / **0.00** (0); 22 | **21.4**; 0.6, **2.9** | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line, curved face |
| larynx_small | Field | 2 / 2 (2.1%) | **2.3** (2.22) | **3.1**; 3.0 / 7.8 (0) | 16 (3.5) | **0.28**, **8.2** | 0.27, 1.7 | 9 | **0.15**, 0.18 | **441** (122, 0.31) | 0 | 24; **25** (7); 13 | **0.00** (0) / **0.00** (0); 4 | **12.1**; 1.6, -1.5 | thin for its size, narrow land, noisy line, rough, thin flap, knife edge, thin end, curved line |
| nose | Field | 2 / 2 (3.6%) | **3.4** (1.94) | **3.4**; 1.9 / 2.5 (24.9) | **1** (6) | **0.24**, **6.5** | 0.22, 0.3 | 0 | 0.04, 0.04 | 23 (12, 0.38) | 0 | 54; **9** (5); 0 | **0.31** (0.6) / 1.25 (2.5); 3 | 4.1; 0.1, -1.0 | thin for its size, narrow land, would tip, noisy line, knife edge, thin end |
| scalp | Field | 2 / 2 (1.3%) | **1.3** (1.97) | **1.8**; 2.8 / 6.4 (0) | 14 (2.1) | 0.12, 0.4 | 0.12, 0.8 | **29** | 0.08, 0.15 | **949** (841, 0.16) | 0 | 33; **15** (3); 5 | **0.00** (0) / **0.65** (1.3); 4 | **17.1**; 0.9, -4.0 | thin for its size, narrow land, sharp lip, thin flap, knife edge, thin end, curved line |
| test_bolus_standard | Field | 2 / 2 (1.4%) | **1.6** (2.23) | **2.3**; 3.2 / 9.1 (1.2) | **3** (8.7) | 0.17, 3.2 | 0.14, 0.2 | 0 | 0.03, 0.05 | **72** (46, 0.43) | 0 | 45; **29** (6); 10 | **0.36** (0.7) / **0.00** (0); 1 | 3.7; 0.1, -1.1 | thin for its size, narrow land, would tip, thin flap, knife edge, thin end |

## Height field: where the body is really parted

Every other sweep's flange starts at the traced line, so it parts the body on it. A height field parts the body
where its surface meets the skin, which is the traced line only where the surface was held to it. The rim wall
is the strip between the rim's two creases, about a millimetre wide; the traced line's own figure beside it is
what the test makes of a line known to be in the wall.

| body | slope limit ° | held to the line (within mm) | cell mm | parted along mm (traced mm) | off the traced line: mean / p90 / max mm | % of its length past 1 mm | % past 3 mm | % outside the rim wall (the traced line by the same test) |
|---|---|---|---|---|---|---|---|---|
| chin | 90 | yes (its range in a cell) | 1 | 303 (291) | 0.1 / 0.23 / 2 | 2.8 | 0 | 8.6 (4.5) |
| ear | 90 | yes (its range in a cell) | 1 | 265 (260) | 0.06 / 0.18 / 0.9 | 0 | 0 | 14.7 (8.9) |
| eye | 90 | yes (its range in a cell) | 1 | 177 (174) | 0.08 / 0.17 / 1.1 | 0.6 | 0 | 17.1 (14.6) |
| larynx_large | 90 | yes (its range in a cell) | 1 | 1036 (964) | 0.72 / 3.03 / 6 | 20.2 | 10.2 | 5 (3.4) |
| larynx_small | 90 | yes (its range in a cell) | 1 | 520 (489) | 0.21 / 0.87 / 2.2 | 6.7 | 0 | 61.7 (57.5) |
| nose | 90 | yes (its range in a cell) | 1 | 170 (169) | 0.05 / 0.13 / 0.5 | 0 | 0 | 6.4 (6) |
| scalp | 90 | yes (its range in a cell) | 1 | 504 (500) | 0.03 / 0.05 / 1.4 | 0.5 | 0 | 11.6 (11.1) |
| test_bolus_standard | 90 | yes (its range in a cell) | 1 | 413 (413) | 0.02 / 0.05 / 0.3 | 0 | 0 | 14.7 (14.5) |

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
| chin | Field | 13313 | 168 / 603 | 5.8 | 715 | 5.4 | 8 (0.1), 5 (0) |
| ear | Field | 11035 | 132 / 145 | 2.5 | 96 | 0.9 | 5 (0), 5 (0) |
| eye | Field | 4711 | 141 / 190 | 7 | 205 | 4.4 | 0 (0), 0 (0) |
| larynx_large | Field | 44343 | 2273 / 1714 | 9 | 3183 | 7.2 | 659 (1.5), 250 (0.6) |
| larynx_small | Field | 13617 | 693 / 165 | 6.3 | 520 | 3.8 | 18 (0.1), 5 (0) |
| nose | Field | 5950 | 35 / 105 | 2.4 | 38 | 0.6 | 4 (0.1), 0 (0) |
| scalp | Field | 41998 | 1213 / 1 | 2.9 | 1071 | 2.6 | 27 (0.1), 0 (0) |
| test_bolus_standard | Field | 32727 | 579 / 622 | 3.7 | 384 | 1.2 | 39 (0.1), 0 (0) |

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
| chin | Field | upper | 298 (1) | 0 (0) | 0.248 / 0.59 / 1.36 | 3.7 | 197 | 0.2 / 1.8 | (-44.5, 17.1, -20.3) | 27 / 148 | 15 / 18 |
| chin | Field | lower | 298 (1) | 0 (0) | 0.242 / 0.56 / 1.35 | 3 | 195 | 0.16 / 1.9 | (-44.6, 17.3, -20.2) | 22 / 33 | 38 / 63 |
| ear | Field | upper | 232 (1) | 0 (0) | 0.266 / 0.56 / 1.04 | 8.2 | 321 | 0.1 / 0.3 | (-2.1, -22.3, 34.3) | 77 / 93 | 0 / 0 |
| ear | Field | lower | 230 (3) | 4 (4) | 0.264 / 0.59 / 1.05 | 8.3 | 288 | 0.1 / 0.4 | (-2.5, 36.6, -11.1) | 69 / 90 | 0 / 0 |
| eye | Field | upper | 175 (2) | 1 (2) | 0.295 / 0.67 / 1.04 | 5.7 | 317 | 0.15 / 1.1 | (18.1, -4.5, -15.7) | 69 / 103 | 6 / 7 |
| eye | Field | lower | 173 (1) | 0 (0) | 0.325 / 0.72 / 1.4 | 5.2 | 181 | 0.13 / 0.9 | (-20.2, -4.3, 13.6) | 54 / 79 | 0 / 4 |
| larynx_large | Field | upper | 992 (6) | 5 (13) | 0.331 / 0.64 / 1.49 | 10.2 | 389 | 0.79 / 6 | (46.3, -29.6, 39.6) | 37 / 83 | 6 / 20 |
| larynx_large | Field | lower | 988 (7) | 6 (17) | 0.332 / 0.63 / 1.5 | 9.8 | 386 | 0.8 / 6 | (46.4, -29.2, 39.9) | 57 / 101 | 1 / 4 |
| larynx_small | Field | upper | 485 (5) | 3 (2) | 0.273 / 0.51 / 1.11 | 7.2 | 237 | 0.24 / 1.7 | (-30.7, -2.8, 4.3) | 33 / 86 | 9 / 14 |
| larynx_small | Field | lower | 491 (5) | 1 (1) | 0.271 / 0.5 / 1.06 | 6.7 | 272 | 0.23 / 1.7 | (35.3, -28.7, -12) | 46 / 97 | 1 / 10 |
| nose | Field | upper | 165 (3) | 1 (1) | 0.220 / 0.43 / 0.64 | 6.1 | 92 | 0.09 / 0.3 | (-3.5, 9.3, -22.8) | 87 / 96 | 0 / 0 |
| nose | Field | lower | 162 (3) | 1 (2) | 0.220 / 0.44 / 0.65 | 4.9 | 92 | 0.09 / 0.3 | (-3, 9.2, -23.1) | 75 / 87 | 0 / 0 |
| scalp | Field | upper | 503 (1) | 0 (0) | 0.121 / 0.14 / 0.99 | 0.4 | 81 | 0.07 / 0.8 | (74, -54.5, -25.1) | 25 / 38 | 29 / 61 |
| scalp | Field | lower | 507 (1) | 1 (5) | 0.121 / 0.14 / 1.08 | 0.6 | 76 | 0.11 / 0.5 | (73.7, -54.5, -25.1) | 120 / 140 | 0 / 0 |
| test_bolus_standard | Field | upper | 388 (3) | 4 (16) | 0.139 / 0.29 / 0.44 | 1.5 | 135 | 0.06 / 0.2 | (-60.8, 14.7, -15) | 79 / 94 | 0 / 0 |
| test_bolus_standard | Field | lower | 395 (5) | 4 (12) | 0.136 / 0.28 / 0.46 | 1.5 | 128 | 0.06 / 0.2 | (53.1, 9.2, 29.6) | 75 / 88 | 0 / 1 |

### Mating face roughness

| body | sweep | half | mating face mm² | RMS / p99 / max mm | along the axis: RMS / p99 mm | roughest 2 mm patch RMS mm | at | % not measured |
|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 3496 | 0.024 / 0.1 / 0.4 | 0.032 / 0.14 | 0.19 | (-24.5, -15.4, -28.2) | 0 |
| chin | Field | lower | 3464 | 0.023 / 0.09 / 0.61 | 0.032 / 0.14 | 0.18 | (-24.5, -15.4, -28.1) | 0 |
| ear | Field | upper | 1491 | 0.011 / 0.05 / 0.29 | 0.012 / 0.05 | 0.08 | (0.1, 32.3, -1.3) | 0 |
| ear | Field | lower | 1483 | 0.011 / 0.05 / 0.28 | 0.011 / 0.05 | 0.08 | (0.2, 32.1, -1.1) | 0 |
| eye | Field | upper | 1228 | 0.022 / 0.1 / 0.31 | 0.024 / 0.11 | 0.12 | (11.6, 2.4, -22.7) | 0 |
| eye | Field | lower | 1227 | 0.023 / 0.1 / 0.33 | 0.025 / 0.11 | 0.12 | (11.7, 2.3, -22.7) | 0 |
| larynx_large | Field | upper | 14556 | 0.035 / 0.16 / 0.68 | 0.159 / 0.7 | 0.26 | (-52.6, -6.9, 42.7) | 0 |
| larynx_large | Field | lower | 14579 | 0.035 / 0.16 / 0.74 | 0.158 / 0.7 | 0.26 | (-48.4, -18.5, 45.7) | 0 |
| larynx_small | Field | upper | 4566 | 0.033 / 0.15 / 0.5 | 0.048 / 0.23 | 0.18 | (31.8, -14.3, -28.7) | 0 |
| larynx_small | Field | lower | 4580 | 0.033 / 0.15 / 0.43 | 0.048 / 0.23 | 0.18 | (31.7, -14.3, -29) | 0 |
| nose | Field | upper | 716 | 0.011 / 0.04 / 0.12 | 0.012 / 0.05 | 0.04 | (20.1, 3.5, -8.1) | 0 |
| nose | Field | lower | 716 | 0.011 / 0.04 / 0.15 | 0.012 / 0.05 | 0.04 | (22.3, 3.5, -7.5) | 0 |
| scalp | Field | upper | 4428 | 0.019 / 0.08 / 0.4 | 0.024 / 0.11 | 0.14 | (74, -54.5, -25.1) | 0 |
| scalp | Field | lower | 4492 | 0.019 / 0.08 / 0.48 | 0.025 / 0.11 | 0.15 | (73.6, -54.3, -25.5) | 0 |
| test_bolus_standard | Field | upper | 5626 | 0.006 / 0.03 / 0.14 | 0.006 / 0.03 | 0.05 | (25.2, 0.2, -53.5) | 0 |
| test_bolus_standard | Field | lower | 5620 | 0.006 / 0.03 / 0.14 | 0.006 / 0.03 | 0.05 | (25.3, 0.1, -53.1) | 0 |

### Thin parts

The uncut mould's own row comes first for each body: what was thin before the split.

| body | sweep | half | skin mm² | under 1 mm: mm² (%) | of it made by the cut: mm² (%) | that against cavity / outer wall / channel / more mating face mm² | under 2 mm: mm² (%) | of it made by the cut: mm² (%) | patches the cut made | largest: mm², median mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | uncut mould | - | 36075 | 4.4 (0.01) | - | - | 820 (2.27) | - | - | - | - |
| chin | Field | upper | 19997 | 376.8 (1.88) | 376.8 (1.88) | 185 / 192 / 0 / 0 | 3051.3 (15.26) | 3017.4 (15.09) | 6 | 184.3, 0.16 | (2.3, -16, -22.4) |
| chin | Field | lower | 22946 | 992.1 (4.32) | 988.2 (4.31) | 646 / 341 / 1 / 0 | 3129.8 (13.64) | 2735.5 (11.92) | 4 | 609, 0.19 | (-15.4, 15.1, 26.6) |
| ear | uncut mould | - | 27305 | 0 (0) | - | - | 585.3 (2.14) | - | - | - | - |
| ear | Field | upper | 15022 | 14.5 (0.1) | 14.5 (0.1) | 1 / 14 / 0 / 0 | 176.8 (1.18) | 51.6 (0.34) | 1 | 13.9, 0.22 | (-4.9, 38.1, -28.2) |
| ear | Field | lower | 15201 | 88 (0.58) | 88 (0.58) | 1 / 87 / 0 / 0 | 737.2 (4.85) | 235.1 (1.55) | 1 | 86.8, 0.41 | (2.9, 33.8, 23.5) |
| eye | uncut mould | - | 13925 | 141.6 (1.02) | - | - | 638.8 (4.59) | - | - | - | - |
| eye | Field | upper | 7818 | 269.2 (3.44) | 145.1 (1.86) | 41 / 74 / 30 / 0 | 612.1 (7.83) | 303.3 (3.88) | 3 | 62.6, 0.67 | (-14.4, -0.5, 29.5) |
| eye | Field | lower | 8512 | 88.9 (1.04) | 87.9 (1.03) | 29 / 34 / 25 / 0 | 478.8 (5.63) | 185.4 (2.18) | 7 | 34, 0.38 | (22.5, -9.5, 5.6) |
| larynx_large | uncut mould | - | 135742 | 0 (0) | - | - | 344.9 (0.25) | - | - | - | - |
| larynx_large | Field | upper | 84287 | 940.8 (1.12) | 940.8 (1.12) | 675 / 222 / 44 / 0 | 2119.3 (2.51) | 1906.1 (2.26) | 25 | 575.2, 0.33 | (-4.5, -30.4, -9.9) |
| larynx_large | Field | lower | 80403 | 637.1 (0.79) | 637.1 (0.79) | 164 / 428 / 44 / 1 | 1793.1 (2.23) | 1694.9 (2.11) | 23 | 208.4, 0.52 | (106.5, -2.7, -56.9) |
| larynx_small | uncut mould | - | 43450 | 1.3 (0) | - | - | 392.1 (0.9) | - | - | - | - |
| larynx_small | Field | upper | 25979 | 282.6 (1.09) | 282.1 (1.09) | 267 / 15 / 0 / 0 | 885.6 (3.41) | 564.6 (2.17) | 14 | 121.7, 0.31 | (-31.5, -4.6, 6.4) |
| larynx_small | Field | lower | 26530 | 159.6 (0.6) | 158.7 (0.6) | 64 / 77 / 18 / 0 | 685.2 (2.58) | 606 (2.28) | 5 | 59.1, 0.39 | (-37.5, -8.6, 3.4) |
| nose | uncut mould | - | 15505 | 18.1 (0.12) | - | - | 715.2 (4.61) | - | - | - | - |
| nose | Field | upper | 7117 | 38.8 (0.55) | 20.7 (0.29) | 0 / 21 / 0 / 0 | 189.3 (2.66) | 60.7 (0.85) | 2 | 11.6, 0.38 | (21, 12.4, 25.2) |
| nose | Field | lower | 9784 | 2.1 (0.02) | 2.1 (0.02) | 2 / 0 / 0 / 0 | 535.8 (5.48) | 2.4 (0.02) | 0 | - | - |
| scalp | uncut mould | - | 107356 | 1.4 (0) | - | - | 2616.3 (2.44) | - | - | - | - |
| scalp | Field | upper | 58166 | 920.4 (1.58) | 919.8 (1.58) | 860 / 60 / 0 / 0 | 4155.1 (7.14) | 1286.3 (2.21) | 13 | 841.3, 0.16 | (-2.2, -5.8, 59) |
| scalp | Field | lower | 57992 | 29.4 (0.05) | 29.4 (0.05) | 0 / 29 / 0 / 0 | 87.5 (0.15) | 54.3 (0.09) | 2 | 16.1, 0.35 | (-75.1, -55.4, -23.9) |
| test_bolus_standard | uncut mould | - | 83284 | 0 (0) | - | - | 940.4 (1.13) | - | - | - | - |
| test_bolus_standard | Field | upper | 44535 | 18.5 (0.04) | 18.5 (0.04) | 0 / 19 / 0 / 0 | 394.9 (0.89) | 87.3 (0.2) | 1 | 18.5, 0.53 | (-66, 14.3, -13.3) |
| test_bolus_standard | Field | lower | 49896 | 53.7 (0.11) | 53.7 (0.11) | 8 / 46 / 0 / 0 | 765.8 (1.53) | 150.3 (0.3) | 2 | 45.9, 0.43 | (63.4, 3.8, -57.2) |

### Land: from the traced line to the outer wall, across the mating face

| body | sweep | half | least mm | at | p10 mm | median mm | % of line under 1 mm | % under 2 mm | % enclosed | % off the face |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 1.88 | (-22.8, -14.5, -27.6) | 3.8 | 8.9 | 0 | 0.7 | 0 | 0 |
| chin | Field | lower | 1.78 | (-22.8, -14.5, -27.6) | 3.7 | 8.9 | 0 | 1 | 0 | 0 |
| ear | Field | upper | 1.61 | (-4.2, -36.9, 8.9) | 2.1 | 4.5 | 0 | 6.5 | 0 | 9.2 |
| ear | Field | lower | 1.6 | (-4.2, -36.9, 8.9) | 2.1 | 4.5 | 0 | 6.9 | 0 | 9.2 |
| eye | Field | upper | 1.35 | (23.1, -6.1, -10.8) | 2.3 | 5.4 | 0 | 4.6 | 0 | 0 |
| eye | Field | lower | 1.36 | (23.1, -6.1, -10.8) | 2.3 | 5.4 | 0 | 4.6 | 0 | 0 |
| larynx_large | Field | upper | 1.87 | (114.3, 3.2, -43.6) | 3.1 | 11.5 | 0 | 0.2 | 11.8 | 7.9 |
| larynx_large | Field | lower | 1.83 | (114.3, 3.2, -43.6) | 3.2 | 11.6 | 0 | 0.3 | 11.7 | 7.9 |
| larynx_small | Field | upper | 2.4 | (16.1, 18, -45.4) | 3 | 7.8 | 0 | 0 | 31.6 | 0 |
| larynx_small | Field | lower | 2.41 | (16.1, 18, -45.4) | 3 | 7.9 | 0 | 0 | 31.8 | 0 |
| nose | Field | upper | 1.76 | (20.6, 9.4, 18.3) | 1.9 | 2.5 | 0 | 24.9 | 0 | 0 |
| nose | Field | lower | 1.77 | (20.7, 8.8, 17.5) | 1.9 | 2.5 | 0 | 24.9 | 0 | 0 |
| scalp | Field | upper | 2.1 | (10.4, 1.6, -59.4) | 2.8 | 6.4 | 0 | 0 | 0 | 0 |
| scalp | Field | lower | 2.1 | (10.4, 1.6, -59.4) | 2.8 | 6.4 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Field | upper | 1.79 | (-65.1, 12.4, -0) | 3.2 | 9.1 | 0 | 1.2 | 0.2 | 0 |
| test_bolus_standard | Field | lower | 1.79 | (-65.1, 12.4, -0) | 3.2 | 9.1 | 0 | 1.2 | 0.2 | 0 |

### Thin for its size: each half's thinnest section against its own longest side

| body | sweep | half | half, mm | longest side mm | thinnest section mm | % of the longest side | at | that stretch mm² | half the wall is under mm | % of the longest side | land p10 mm | % of the longest side |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 95 × 35.5 × 76.2 | 95 | 1.32 | 1.4 | (1.3, -14.9, -22.8) | 260 | 14.26 | 15 | 3.8 | 4 |
| chin | Field | lower | 95 × 35.8 × 76.2 | 95 | 1.06 | 1.1 | (-14.6, 15.1, 27.2) | 651 | 7.51 | 7.9 | 3.7 | 3.9 |
| ear | Field | upper | 13.2 × 77 × 83.5 | 83.5 | 2.39 | 2.9 | (-6.1, 26.5, -28.5) | 165 | 6.32 | 7.6 | 2.1 | 2.5 |
| ear | Field | lower | 17 × 77 × 83.5 | 83.5 | 1.99 | 2.4 | (2.8, 33, 22.4) | 219 | 3.63 | 4.4 | 2.1 | 2.5 |
| eye | Field | upper | 50.2 × 16.2 × 62.5 | 62.5 | 1.42 | 2.3 | (-17.4, -1, 24.5) | 290 | 6.6 | 10.6 | 2.3 | 3.7 |
| eye | Field | lower | 50.2 × 16.8 × 62.5 | 62.5 | 1.95 | 3.1 | (22.1, -9.5, 6.6) | 112 | 5.02 | 8 | 2.3 | 3.7 |
| larynx_large | Field | upper | 233.4 × 81.9 × 114.2 | 233.4 | 2.68 | 1.1 | (-3, -28, -4.6) | 1435 | 14.95 | 6.4 | 3.1 | 1.3 |
| larynx_large | Field | lower | 233.4 × 81 × 114.2 | 233.4 | 3.1 | 1.3 | (98.2, -4.4, -53.8) | 1167 | 26.75 | 11.5 | 3.2 | 1.4 |
| larynx_small | Field | upper | 86.5 × 61.1 × 95.1 | 95.1 | 2.23 | 2.3 | (-34.1, -5.8, 5.3) | 477 | 11.46 | 12 | 3 | 3.1 |
| larynx_small | Field | lower | 86.5 × 53.2 × 95.1 | 95.1 | 2.22 | 2.3 | (33.8, -26.3, -15.6) | 435 | 10.01 | 10.5 | 3 | 3.1 |
| nose | Field | upper | 45 × 29.3 × 56.2 | 56.2 | 2.15 | 3.8 | (20.7, 11, 21.1) | 61 | 9.11 | 16.2 | 1.9 | 3.4 |
| nose | Field | lower | 45 × 32.8 × 56.2 | 56.2 | 1.94 | 3.4 | (21.5, -0.2, 2.5) | 116 | 8.92 | 15.9 | 1.9 | 3.4 |
| scalp | Field | upper | 154.6 × 80.9 × 124 | 154.6 | 1.97 | 1.3 | (-4.9, -5.9, 58.9) | 1313 | 5.71 | 3.7 | 2.8 | 1.8 |
| scalp | Field | lower | 154.6 × 74.4 × 124 | 154.6 | 3.32 | 2.1 | (1.9, -6.4, 57.2) | 650 | 12.04 | 7.8 | 2.8 | 1.8 |
| test_bolus_standard | Field | upper | 132.3 × 36.4 × 138.8 | 138.8 | 2.72 | 2 | (-59.1, 14.9, 6.1) | 854 | 9.21 | 6.6 | 3.2 | 2.3 |
| test_bolus_standard | Field | lower | 132.3 × 46.4 × 138.8 | 138.8 | 2.23 | 1.6 | (-14.3, -27.2, 1.3) | 698 | 8.8 | 6.3 | 3.2 | 2.3 |

### Standing: each half on the mould's two flat ends

| body | sweep | half | stands better on | tips at ° | height ÷ narrowest footprint | height mm | narrowest footprint mm | base: contact mm², tips at °, slenderness | top: contact mm², tips at °, slenderness | centre of mass |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | base | 24.9 | 2.2 | 76.2 | 35.3 | 2539, 24.9, 2.2 | 161, 0, 19.6 | (0, 6.8, -11.3) |
| chin | Field | lower | top | 31.1 | 2.2 | 76.2 | 34 | 82, 0, 8.4 | 2371, 31.1, 2.2 | (1.6, -2.9, 13.8) |
| ear | Field | upper | top | 7.4 | 7.1 | 83.5 | 11.7 | 340, 1.8, 12.2 | 552, 7.4, 7.1 | (-3.6, 2.5, 3.3) |
| ear | Field | lower | base | 8.3 | 5.7 | 83.5 | 14.6 | 771, 8.3, 5.7 | 461, 6.2, 6.4 | (4.7, -3.6, -4.3) |
| eye | Field | upper | base | 6.2 | 6.3 | 62.5 | 9.9 | 246, 6.2, 6.3 | 217, 6.1, 5.8 | (3.7, -0.5, 1.3) |
| eye | Field | lower | base | 8.8 | 4.2 | 62.5 | 15 | 533, 8.8, 4.2 | 508, 8.8, 4.1 | (-1, -9.3, 1.1) |
| larynx_large | Field | upper | base | 33.1 | 1.7 | 114.2 | 67.9 | 9182, 33.1, 1.7 | 4738, 27.9, 1.6 | (2.5, 10.9, -13.8) |
| larynx_large | Field | lower | top | 31.4 | 1.6 | 114.2 | 69.3 | 2331, 0.6, 3.7 | 6714, 31.4, 1.6 | (-0.2, -7.5, 1) |
| larynx_small | Field | upper | base | 15.5 | 3.5 | 95.1 | 27 | 1031, 15.5, 3.5 | 834, 6.9, 3.7 | (10.5, 13.8, -4.6) |
| larynx_small | Field | lower | top | 22.8 | 2.2 | 95.1 | 42.7 | 1387, 20.4, 2.3 | 1502, 22.8, 2.2 | (7, -1, 3.1) |
| nose | Field | upper | base | 0.5 | 6 | 56.2 | 9.4 | 228, 0.5, 6 | 127, 0, 7.9 | (0.7, 8.2, -1.3) |
| nose | Field | lower | top | 25.6 | 1.9 | 56.2 | 30.2 | 941, 25, 2 | 993, 25.6, 1.9 | (-1.3, -4.5, 0.3) |
| scalp | Field | upper | top | 19.8 | 3 | 124 | 41.6 | 2643, 16, 2.9 | 3300, 19.8, 3 | (2.5, 5.7, 7.3) |
| scalp | Field | lower | base | 13.8 | 2.1 | 124 | 58.2 | 2206, 13.8, 2.1 | 1464, 5.9, 2.5 | (1.7, -12.7, -2.3) |
| test_bolus_standard | Field | upper | base | 2.9 | 8.7 | 138.8 | 16 | 1310, 2.9, 8.7 | 1078, 1.9, 9.3 | (-0.4, 5, -4.8) |
| test_bolus_standard | Field | lower | top | 15.6 | 3.6 | 138.8 | 38.2 | 2643, 12.9, 3.9 | 2807, 15.6, 3.6 | (-2, -12.2, 1.5) |

### Holes through the mating face

| body | sweep | half | holes | rim in all mm | largest: rim mm | at | nearest to the cavity's edge mm | at | channels up through the land |
|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 1 | 9.1 | 9.1 | (-24.7, -15.1, -29.3) | 0.99 | (-24.4, -15.4, -28.3) | 0 |
| chin | Field | lower | 1 | 10.3 | 10.3 | (-24.5, -15.2, -29.4) | 1 | (-24.4, -15.4, -28.1) | 0 |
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
| chin | Field | upper | 363 | 39 | 90 | 0 (0) | 10.7 (2.9) | 36.9 (10.2) | 10.7 / 0 | 3, 5.2 | (46.7, 18.2, -11.9) | 6, **19.9** | (46.7, 18.2, -12.5) |
| chin | Field | lower | 366 | 10 | 90 | 24.6 (6.7) | 66.4 (18.2) | 82.3 (22.5) | 66.4 / 0 | 4, 40.8 | (-34.4, -2.3, -34.7) | 3, **46.8** | (-36, -0.3, -34.2) |
| ear | Field | upper | 281 | 54 | 90 | 0 (0) | 0 (0) | 6.7 (2.4) | 0 / 0 | 0, 0 | - | 1, **6.7** | (-5.1, 38, -25.9) |
| ear | Field | lower | 288 | 33 | 90 | 0 (0) | 42 (14.6) | 43.7 (15.2) | 42 / 0 | 1, 42 | (2.7, 34.1, 20.5) | 1, **43.7** | (2.7, 34.1, 20) |
| eye | Field | upper | 214 | 17 | 91 | 3.2 (1.5) | 8.9 (4.2) | 16.9 (7.9) | 8.9 / 0 | 1, 8.9 | (-22.7, -2.2, 24.1) | 2, **15.5** | (-23.5, -2.7, 21) |
| eye | Field | lower | 213 | 49 | 89 | 0 (0) | 0 (0) | 19.7 (9.2) | 0 / 0 | 0, 0 | - | 1, **19.7** | (22.6, -9.5, 6.8) |
| larynx_large | Field | upper | 727 | 18 | 90 | 13.9 (1.9) | 73.7 (10.1) | 91 (12.5) | 73.7 / 0 | 2, 70.8 | (-98.9, 33.8, 18.3) | 3, **87.8** | (-97.2, 35.1, 11.6) |
| larynx_large | Field | lower | 734 | 13 | 90 | 30.7 (4.2) | 64.2 (8.8) | 97.6 (13.3) | 39 / 25.2 | 4, 22.7 | (110.7, -1.6, -55.4) | 4, **28.4** | (49.8, -8.2, 50.1) |
| larynx_small | Field | upper | 384 | 58 | 90 | 0 (0) | 0 (0) | 6.4 (1.7) | 0 / 0 | 0, 0 | - | 3, **2.2** | (-35.9, 4.1, -16.4) |
| larynx_small | Field | lower | 381 | 24 | 90 | 5.4 (1.4) | 12.5 (3.3) | 25.2 (6.6) | 12.5 / 0 | 2, 9.3 | (-38.3, -8.1, 2) | 2, **18.0** | (-38.8, -7.7, 5.9) |
| nose | Field | upper | 199 | 54 | 90 | 0 (0) | 0 (0) | 9.3 (4.7) | 0 / 0 | 0, 0 | - | 2, **5.2** | (21.1, 12.5, 25.6) |
| nose | Field | lower | 193 | 72 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| scalp | Field | upper | 585 | 57 | 89 | 0 (0) | 0 (0) | 19 (3.3) | 0 / 0 | 0, 0 | - | 7, **3.9** | (71.8, -25.3, -47.6) |
| scalp | Field | lower | 575 | 33 | 91 | 0.1 (0) | 4.8 (0.8) | 14.7 (2.6) | 4.8 / 0 | 2, 3.1 | (-75.9, -55.2, -25.4) | 3, **7.6** | (-75.8, -55.3, -24) |
| test_bolus_standard | Field | upper | 511 | 55 | 90 | 0 (0) | 0 (0) | 4.4 (0.9) | 0 / 0 | 0, 0 | - | 1, **4.4** | (-66.2, 14.3, -13.8) |
| test_bolus_standard | Field | lower | 516 | 45 | 90 | 0 (0) | 10.4 (2) | 28.8 (5.6) | 10.4 / 0 | 1, 9.8 | (63.5, 3.4, -65.3) | 1, **28.8** | (63.9, 3.9, -55.9) |

### Thin end: how thick each half is along the pull where it is thinnest

| body | sweep | half | pull off square ° | a face square to the pull would leave, of the wall | wall mm | thin end: of the wall (mm) | where | mating face's lean there ° | at the top: of the wall (mm; median across the width mm) | at the base: of the wall (mm; median mm) | between the ends: of the wall (mm) | at | the mould's own wall behind the cavity, along the pull: of the wall (mm) | by area: thin end mm² ÷ thick end mm² |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 26.1 | 0.51 | 2 | **0.62** (1.2) | between the ends | 1 | 0.63 (1.3; 1.4) | 4.77 (9.5; 32.8) | 0.62 (1.2) | (8.8, 2.2, 36.1) | 0.93 (1.9) | top 161 ÷ 2539 = 0.06 |
| chin | Field | lower | 26.1 | 0.51 | 2 | **0.00** (0) | at the base | 34 | 1.92 (3.8; 30.6) | 0 (0; 1.3) | 0 (0) | (46.6, 2, -37.9) | 0.61 (1.2) | base 82 ÷ 2371 = 0.03 |
| ear | Field | upper | 2.7 | 0.95 | 2 | **0.68** (1.4) | between the ends | -1 | 2.17 (4.3; 10.2) | 1.2 (2.4; 4.2) | 0.68 (1.4) | (-0.7, 36.7, -25) | 0.9 (1.8) | base 340 ÷ 552 = 0.62 |
| ear | Field | lower | 2.7 | 0.95 | 2 | **0.00** (0) | at the top | 0 | 0 (0; 4.3) | 1.18 (2.4; 10.7) | 0 (0) | (4.3, 36.6, 41.3) | 0.89 (1.8) | top 461 ÷ 771 = 0.60 |
| eye | Field | upper | 0.3 | 0.99 | 2 | **0.00** (0) | at the top | -3 | 0 (0; 4.6) | 1.16 (2.3; 5.4) | 0 (0) | (-20.5, -1, 32.2) | 0.81 (1.6) | top 217 ÷ 246 = 0.88 |
| eye | Field | lower | 0.3 | 0.99 | 2 | **0.00** (0) | between the ends | 10 | 1.71 (3.4; 12.1) | 2.8 (5.6; 10.7) | 0 (0) | (22.9, -6.4, 1.7) | 0.91 (1.8) | top 508 ÷ 533 = 0.95 |
| larynx_large | Field | upper | 21.9 | 0.60 | 2 | **0.00** (0) | at the top | -1 | 0 (0; 23.2) | 8.04 (16.1; 42.7) | 0 (0) | (114.8, 6.8, 49.9) | 0.96 (1.9) | top 4738 ÷ 9182 = 0.52 |
| larynx_large | Field | lower | 21.9 | 0.60 | 2 | **0.00** (0) | at the base | 10 | 4.53 (9.1; 33.9) | 0 (0; 14.2) | 0 (0) | (115.1, 4.5, -63.9) | 0.95 (1.9) | base 2331 ÷ 6714 = 0.35 |
| larynx_small | Field | upper | 3.9 | 0.93 | 2 | **0.00** (0) | at the top | 1 | 0 (0; 8.3) | 0 (0; 11.9) | 0 (0) | (43.5, -5.3, 47.1) | 0.87 (1.7) | top 834 ÷ 1031 = 0.81 |
| larynx_small | Field | lower | 3.9 | 0.93 | 2 | **0.00** (0) | between the ends | - | 5.24 (10.5; 14.5) | 5.4 (10.8; 16.1) | 0 (0) | (42.6, -9, -11.1) | 0.6 (1.2) | base 1387 ÷ 1502 = 0.92 |
| nose | Field | upper | 2.5 | 0.96 | 2 | **0.31** (0.6) | at the top | 1 | 0.31 (0.6; 3.7) | 1.03 (2.1; 5.4) | 0.32 (0.6) | (-20.6, 1.8, 27.8) | 0.88 (1.8) | top 127 ÷ 228 = 0.56 |
| nose | Field | lower | 2.5 | 0.96 | 2 | 1.25 (2.5) | between the ends | 0 | 6.55 (13.1; 21.5) | 5.14 (10.3; 22.7) | 1.25 (2.5) | (21.3, -1.2, 0.4) | 0.87 (1.7) | base 941 ÷ 993 = 0.95 |
| scalp | Field | upper | 4 | 0.93 | 2 | **0.00** (0) | at the top | -1 | 0 (0; 26.7) | 0 (0; 21.4) | 0 (0) | (75.7, -14.9, 62.2) | 0.97 (1.9) | base 2643 ÷ 3300 = 0.80 |
| scalp | Field | lower | 4 | 0.93 | 2 | **0.65** (1.3) | between the ends | -11 | 1.21 (2.4; 4) | 5.03 (10.1; 10.6) | 0.65 (1.3) | (-73.2, -19.1, -23.8) | 0.81 (1.6) | top 1464 ÷ 2206 = 0.66 |
| test_bolus_standard | Field | upper | 0.6 | 0.99 | 2 | **0.36** (0.7) | between the ends | 2 | 3.48 (7; 7.8) | 3.93 (7.9; 9.2) | 0.36 (0.7) | (-65.6, 0.7, -14.3) | 0.72 (1.4) | top 1078 ÷ 1310 = 0.82 |
| test_bolus_standard | Field | lower | 0.6 | 0.99 | 2 | **0.00** (0) | at the base | - | 0.64 (1.3; 23.2) | 0 (0; 21.8) | 0 (0) | (63.5, -9.9, -70) | 0.93 (1.9) | base 2643 ÷ 2807 = 0.94 |

### Curving: the mating face against its line

| body | sweep | height range along the axis: face mm (line mm) | overshoot mm | off flat RMS / max: face mm | line mm | face − line RMS mm | bend ° over 10 mm: face mean / p90 (line's climb) |
|---|---|---|---|---|---|---|---|
| chin | Field | 31.2 (29.8) | 1.4 | 7.3 / 18.7 | 8.8 / 16 | -1.5 | 7.7 / 18.6 (14.4) |
| ear | Field | 7.1 (6.7) | 0.3 | 2 / 4.2 | 1.8 / 4.1 | 0.1 | 3.7 / 8.1 (5.3) |
| eye | Field | 12.3 (12.2) | 0.1 | 3 / 7.4 | 3.5 / 7.1 | -0.5 | 13.3 / 25.3 (15.3) |
| larynx_large | Field | 85.5 (84.9) | 0.6 | 24.3 / 44.5 | 21.4 / 42.3 | 2.9 | 14.3 / 28.2 (18.9) |
| larynx_small | Field | 44.5 (42.9) | 1.6 | 10.7 / 30.6 | 12.1 / 26.4 | -1.5 | 14 / 25.2 (19.9) |
| nose | Field | 14.3 (14.2) | 0.1 | 3.1 / 9 | 4.1 / 7.5 | -1 | 12.5 / 24.2 (17.8) |
| scalp | Field | 55.5 (54.6) | 0.9 | 13.1 / 33 | 17.1 / 33.6 | -4 | 8.5 / 14.9 (7.3) |
| test_bolus_standard | Field | 13 (12.9) | 0.1 | 2.6 / 8.7 | 3.7 / 7.8 | -1.1 | 4.1 / 7.4 (7.4) |

### What the quality measures cost, ms

| body | line and uncut mould | Loft halves | Field halves |
|---|---|---|---|
| chin | 35 | - | 752 |
| ear | 32 | - | 749 |
| eye | 15 | - | 418 |
| larynx_large | 139 | - | 4644 |
| larynx_small | 40 | - | 1220 |
| nose | 74 | - | 344 |
| scalp | 384 | - | 1899 |
| test_bolus_standard | 69 | - | 2327 |

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Bisector, solid surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|---|
| chin | 323 | - / - | - / - | - / - | - / - | 387 / 176 |
| ear | 269 | - / - | - / - | - / - | - / - | 297 / 147 |
| eye | 148 | - / - | - / - | - / - | - / - | 185 / 93 |
| larynx_large | 3760 | - / - | - / - | - / - | - / - | 1324 / 555 |
| larynx_small | 959 | - / - | - / - | - / - | - / - | 519 / 206 |
| nose | 127 | - / - | - / - | - / - | - / - | 266 / 93 |
| scalp | 1133 | - / - | - / - | - / - | - / - | 1184 / 424 |
| test_bolus_standard | 1285 | - / - | - / - | - / - | - / - | 729 / 352 |
