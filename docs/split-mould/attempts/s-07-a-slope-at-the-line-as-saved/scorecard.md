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
| chin | Field | 27 (28) | 38.1 (52.7) | 78 (79.4) | 7.7 (21) | line climb 172.7, neither 96.6, seal 2.5 |
| ear | Field | 4.2 (6.9) | 9.3 (21.1) | 34 (34.7) | 0 (0) |  |
| eye | Field | 12.9 (11.6) | 24.2 (23.7) | 56.2 (57.2) | 1.2 (0.5) | line climb 7.4, neither 7 |
| larynx_large | Field | 33.2 (27.9) | 67.9 (67.5) | 88.2 (88.2) | 31.6 (28.8) | line climb 2873.3, neither 1699.4, seal 2.2 |
| larynx_small | Field | 26.9 (30.7) | 50.4 (64.4) | 77.7 (80.6) | 15.6 (26.5) | neither 261.2, line climb 448.8, seal 7.9 |
| nose | Field | 11.7 (24.1) | 27.1 (53) | 43.8 (61.3) | 0 (23.7) |  |
| scalp | Field | 29.3 (30.7) | 46.8 (64.6) | 75 (80.2) | 11.8 (26.3) | line climb 396, neither 140, seal 1.6 |
| test_bolus_standard | Field | 6.2 (14.3) | 12.1 (31.3) | 24.5 (47.4) | 0 (0) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Field | 0.2 / 21.4 / 94 | 0.3 / 25.4 / 72.5 |
| ear | Field | 0.4 / 11.8 / 22.8 | 0.4 / 8.8 / 22.6 |
| eye | Field | 1.2 / 19.1 / 42.5 | 1.3 / 18 / 51.6 |
| larynx_large | Field | 1.1 / 34.7 / 118.7 | 1.1 / 33.3 / 129.8 |
| larynx_small | Field | 1.2 / 22.6 / 66.8 | 1.4 / 40.9 / 94.2 |
| nose | Field | 1 / 11.1 / 21.3 | 1.1 / 13.3 / 19.1 |
| scalp | Field | 0.8 / 16.3 / 52.6 | 1.1 / 20.5 / 57.9 |
| test_bolus_standard | Field | 0.3 / 4 / 13.1 | 0.3 / 3.3 / 12.4 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | 2 (56 / 43.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56 / 43.8 |
| ear | Field | 2 (56.1 / 43.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.7 |
| eye | Field | 2 (52.1 / 47.5) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.1 / 47.5 |
| larynx_large | Field | 2 (56.8 / 43.1) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.8 / 43.1 |
| larynx_small | Field | 2 (53 / 46.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53 / 46.8 |
| nose | Field | 2 (56.8 / 43) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.8 / 43 |
| scalp | Field | 2 (61.8 / 38.1) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 61.8 / 38.1 |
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
| chin | Field | 2 / 2 (2.1%) | **1.2** (1.09) | **4.0**; 3.8 / 9.2 (0.3) | 25 (2.2) | **0.24**, 3.4 | 0.24, 1.8 | **35** | **0.11**, **0.24** | **1332** (549, 0.2) | **3** (1.2) | 13; **84** (23); 63 | **0.62** (1.2) / **0.00** (0); 26 | **8.8**; 1.4, -1.4 | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, hole, knife edge, thin end, curved line |
| ear | Field | 2 / 2 (2.4%) | **2.4** (1.99) | **2.5**; 2.1 / 4.5 (6.9) | **7** (7.1) | **0.25**, **7.3** | 0.27, 0.4 | 0 | 0.04, 0.06 | **101** (86, 0.41) | 0 | 33; **43** (15); 39 | **0.68** (1.4) / **0.00** (0); 3 | 1.8; 0.3, 0.1 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end |
| eye | Field | 2 / 2 (3.2%) | **2.2** (1.38) | **3.7**; 2.3 / 5.4 (4.6) | **6** (6.3) | **0.29**, **5.2** | 0.32, 0.9 | 2 | 0.09, 0.12 | **241** (66, 0.67) | 0 | 49; **20** (9); 0 | **0.00** (0) / **0.00** (0); 0 | 3.5; 0.1, -0.5 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end |
| larynx_large | Field | 2 / 2 (0.9%) | **1.2** (2.75) | **1.4**; 3.2 / 11.5 (0.3) | 31 (1.6) | **0.28**, **6.5** | 0.33, **6.0** | 4 | **0.15**, **0.27** | **1352** (217, 0.41) | 0 | 25; **91** (13); 73 | **0.00** (0) / **0.00** (0); 22 | **21.4**; 0.6, **2.9** | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line, curved face |
| larynx_small | Field | 2 / 2 (2.1%) | **2.3** (2.22) | **3.1**; 3.0 / 8.0 (0) | 16 (3.5) | **0.28**, **7.6** | 0.27, 2.3 | 7 | **0.14**, 0.17 | **430** (127, 0.32) | 0 | 23; **25** (7); 12 | **0.00** (0) / **0.00** (0); 4 | **12.1**; 1.6, -1.5 | thin for its size, narrow land, noisy line, rough, thin flap, knife edge, thin end, curved line |
| nose | Field | 2 / 2 (3.6%) | **3.4** (1.94) | **3.4**; 1.9 / 2.5 (24.9) | **1** (6) | **0.24**, **6.5** | 0.22, 0.3 | 0 | 0.04, 0.04 | 22 (10, 0.4) | 0 | 55; **9** (5); 0 | **0.31** (0.6) / 1.25 (2.5); 3 | 4.1; 0.1, -1.0 | thin for its size, narrow land, would tip, noisy line, knife edge, thin end |
| scalp | Field | 2 / 2 (1.3%) | **1.3** (1.98) | **1.8**; 2.8 / 6.6 (0) | 14 (2.1) | 0.12, 0.4 | 0.12, 0.8 | 5 | 0.08, 0.15 | **676** (574, 0.22) | 0 | 34; **15** (3); 5 | **0.00** (0) / **0.65** (1.3); 4 | **17.1**; 0.9, -4.0 | thin for its size, narrow land, thin flap, knife edge, thin end, curved line |
| test_bolus_standard | Field | 2 / 2 (1.4%) | **1.6** (2.23) | **2.3**; 3.2 / 9.0 (1.2) | **3** (8.7) | 0.17, 3.2 | 0.14, 0.2 | 0 | 0.01, 0.03 | **73** (46, 0.43) | 0 | 45; **29** (6); 10 | **0.36** (0.7) / **0.00** (0); 1 | 3.7; 0.1, -1.2 | thin for its size, narrow land, would tip, thin flap, knife edge, thin end |

## Height field: where the body is really parted

Every other sweep's flange starts at the traced line, so it parts the body on it. A height field parts the body
where its surface meets the skin, which is the traced line only where the surface was held to it. The rim wall
is the strip between the rim's two creases, about a millimetre wide; the traced line's own figure beside it is
what the test makes of a line known to be in the wall.

| body | slope limit ° | held to the line (within mm) | cell mm | parted along mm (traced mm) | off the traced line: mean / p90 / max mm | % of its length past 1 mm | % past 3 mm | % outside the rim wall (the traced line by the same test) |
|---|---|---|---|---|---|---|---|---|
| chin | 90 | yes (its range in a cell) | 1 | 300 (291) | 0.09 / 0.19 / 2 | 1.8 | 0 | 8.7 (4.4) |
| ear | 90 | yes (its range in a cell) | 1 | 265 (260) | 0.06 / 0.18 / 0.9 | 0 | 0 | 14.7 (8.9) |
| eye | 90 | yes (its range in a cell) | 1 | 178 (174) | 0.08 / 0.22 / 1.2 | 0.9 | 0 | 17.2 (14.6) |
| larynx_large | 90 | yes (its range in a cell) | 1 | 1031 (965) | 0.67 / 2.56 / 6 | 19.8 | 9 | 4.8 (3.4) |
| larynx_small | 90 | yes (its range in a cell) | 1 | 518 (489) | 0.22 / 0.92 / 2.2 | 7.7 | 0 | 61.9 (57.5) |
| nose | 90 | yes (its range in a cell) | 1 | 170 (169) | 0.05 / 0.13 / 0.5 | 0 | 0 | 6.3 (6) |
| scalp | 90 | yes (its range in a cell) | 1 | 504 (500) | 0.03 / 0.04 / 1.4 | 0.5 | 0 | 11.6 (11.1) |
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
| chin | Field | 13313 | 174 / 603 | 5.8 | 720 | 5.4 | 9 (0.1), 0 (0) |
| ear | Field | 11035 | 132 / 145 | 2.5 | 96 | 0.9 | 5 (0), 5 (0) |
| eye | Field | 4711 | 140 / 190 | 7 | 205 | 4.3 | 7 (0.1), 0 (0) |
| larynx_large | Field | 44343 | 2296 / 1705 | 9 | 3185 | 7.2 | 871 (2), 562 (1.3) |
| larynx_small | Field | 13617 | 701 / 167 | 6.4 | 525 | 3.9 | 20 (0.1), 7 (0) |
| nose | Field | 5950 | 35 / 105 | 2.4 | 38 | 0.6 | 4 (0.1), 0 (0) |
| scalp | Field | 41998 | 1219 / 1 | 2.9 | 1076 | 2.6 | 5 (0), 0 (0) |
| test_bolus_standard | Field | 32727 | 579 / 623 | 3.7 | 384 | 1.2 | 39 (0.1), 0 (0) |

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
| chin | Field | upper | 298 (1) | 1 (2) | 0.240 / 0.53 / 1.33 | 2.4 | 174 | 0.18 / 1.5 | (-44.2, 16.9, -20.3) | 27 / 146 | 15 / 19 |
| chin | Field | lower | 297 (1) | 0 (0) | 0.235 / 0.54 / 1.3 | 2.7 | 174 | 0.15 / 1.8 | (-44.5, 17.2, -20.3) | 23 / 37 | 35 / 53 |
| ear | Field | upper | 232 (1) | 0 (0) | 0.267 / 0.56 / 1.05 | 8.2 | 321 | 0.1 / 0.3 | (-2.5, 36.5, -10.9) | 77 / 93 | 0 / 0 |
| ear | Field | lower | 230 (4) | 5 (4) | 0.261 / 0.58 / 1.05 | 8.3 | 284 | 0.1 / 0.4 | (-2.5, 36.6, -11.1) | 68 / 90 | 0 / 0 |
| eye | Field | upper | 175 (2) | 1 (2) | 0.306 / 0.66 / 1.38 | 5.7 | 288 | 0.14 / 0.8 | (21.8, -6.1, -13.8) | 68 / 103 | 2 / 7 |
| eye | Field | lower | 173 (1) | 0 (0) | 0.320 / 0.71 / 1.29 | 6.4 | 177 | 0.13 / 0.9 | (-20.2, -4.3, 13.6) | 54 / 81 | 0 / 4 |
| larynx_large | Field | upper | 981 (7) | 11 (25) | 0.328 / 0.65 / 1.41 | 9.6 | 387 | 0.75 / 6 | (46.4, -28.4, 40.3) | 44 / 85 | 4 / 11 |
| larynx_large | Field | lower | 988 (6) | 6 (17) | 0.330 / 0.67 / 1.48 | 9.6 | 381 | 0.75 / 6 | (46.4, -29.1, 39.9) | 59 / 101 | 2 / 4 |
| larynx_small | Field | upper | 477 (5) | 5 (10) | 0.271 / 0.52 / 0.96 | 6.9 | 229 | 0.25 / 2.3 | (-30.9, -3, 7) | 40 / 85 | 7 / 10 |
| larynx_small | Field | lower | 492 (6) | 2 (2) | 0.266 / 0.49 / 0.93 | 5.9 | 274 | 0.24 / 2.1 | (-30.8, -2.9, 7.2) | 46 / 100 | 0 / 9 |
| nose | Field | upper | 165 (3) | 1 (1) | 0.220 / 0.43 / 0.64 | 6.1 | 92 | 0.09 / 0.3 | (-3.4, 9.2, -22.8) | 87 / 96 | 0 / 0 |
| nose | Field | lower | 162 (3) | 1 (2) | 0.220 / 0.44 / 0.65 | 4.9 | 92 | 0.09 / 0.3 | (-3, 9.2, -23.1) | 74 / 86 | 0 / 0 |
| scalp | Field | upper | 503 (1) | 0 (0) | 0.120 / 0.13 / 1.03 | 0.4 | 69 | 0.07 / 0.8 | (74, -54.5, -25.1) | 33 / 49 | 5 / 38 |
| scalp | Field | lower | 508 (1) | 1 (5) | 0.120 / 0.13 / 1.06 | 0.6 | 75 | 0.1 / 0.5 | (-73.1, -54.5, -25.9) | 109 / 132 | 0 / 0 |
| test_bolus_standard | Field | upper | 387 (5) | 6 (17) | 0.139 / 0.28 / 0.44 | 1.3 | 130 | 0.06 / 0.2 | (-60.8, 14.7, -15) | 77 / 93 | 0 / 0 |
| test_bolus_standard | Field | lower | 388 (3) | 4 (18) | 0.140 / 0.29 / 0.47 | 1.8 | 131 | 0.06 / 0.2 | (53.1, 9.2, 29.6) | 74 / 89 | 0 / 1 |

### Mating face roughness

| body | sweep | half | mating face mm² | RMS / p99 / max mm | along the axis: RMS / p99 mm | roughest 2 mm patch RMS mm | at | % not measured |
|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 3559 | 0.027 / 0.11 / 0.49 | 0.042 / 0.16 | 0.24 | (-27.8, -11.5, -38.1) | 0 |
| chin | Field | lower | 3531 | 0.026 / 0.1 / 0.6 | 0.040 / 0.15 | 0.22 | (-28.1, -11.3, -38) | 0 |
| ear | Field | upper | 1491 | 0.009 / 0.04 / 0.2 | 0.009 / 0.04 | 0.06 | (-4.5, 34.8, -20.7) | 0 |
| ear | Field | lower | 1484 | 0.009 / 0.04 / 0.13 | 0.009 / 0.04 | 0.06 | (-4.4, 34.7, -20.6) | 0 |
| eye | Field | upper | 1232 | 0.019 / 0.09 / 0.31 | 0.021 / 0.1 | 0.12 | (11.8, 2.1, -22.7) | 0 |
| eye | Field | lower | 1229 | 0.019 / 0.08 / 0.33 | 0.021 / 0.09 | 0.12 | (11.7, 2.2, -22.7) | 0 |
| larynx_large | Field | upper | 14563 | 0.031 / 0.15 / 0.66 | 0.161 / 0.69 | 0.26 | (-49.4, -22.6, 44.4) | 0 |
| larynx_large | Field | lower | 14579 | 0.032 / 0.15 / 0.69 | 0.161 / 0.7 | 0.27 | (-48.5, -23.9, 43.4) | 0 |
| larynx_small | Field | upper | 4569 | 0.031 / 0.14 / 0.59 | 0.045 / 0.22 | 0.17 | (39.6, -27.6, -0.9) | 0 |
| larynx_small | Field | lower | 4583 | 0.030 / 0.14 / 0.4 | 0.046 / 0.22 | 0.16 | (35.2, -28.8, -12.8) | 0 |
| nose | Field | upper | 716 | 0.010 / 0.04 / 0.12 | 0.011 / 0.04 | 0.04 | (20.1, 3.5, -8.1) | 0 |
| nose | Field | lower | 716 | 0.010 / 0.04 / 0.15 | 0.011 / 0.04 | 0.04 | (22.3, 3.5, -7.5) | 0 |
| scalp | Field | upper | 4534 | 0.020 / 0.08 / 0.4 | 0.026 / 0.1 | 0.14 | (74, -54.5, -25.1) | 0 |
| scalp | Field | lower | 4590 | 0.020 / 0.08 / 0.48 | 0.026 / 0.11 | 0.15 | (76.6, -54.2, -25.8) | 0 |
| test_bolus_standard | Field | upper | 5624 | 0.003 / 0.01 / 0.08 | 0.003 / 0.01 | 0.02 | (-63.6, 10.4, 6.7) | 0 |
| test_bolus_standard | Field | lower | 5618 | 0.003 / 0.01 / 0.08 | 0.003 / 0.01 | 0.03 | (-66.5, 10.4, 7.6) | 0 |

### Thin parts

The uncut mould's own row comes first for each body: what was thin before the split.

| body | sweep | half | skin mm² | under 1 mm: mm² (%) | of it made by the cut: mm² (%) | that against cavity / outer wall / channel / more mating face mm² | under 2 mm: mm² (%) | of it made by the cut: mm² (%) | patches the cut made | largest: mm², median mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | uncut mould | - | 36075 | 4.4 (0.01) | - | - | 820 (2.27) | - | - | - | - |
| chin | Field | upper | 20022 | 389.3 (1.94) | 389.3 (1.94) | 196 / 193 / 0 / 0 | 3076.7 (15.37) | 3041.8 (15.19) | 7 | 196.1, 0.18 | (1.3, -16, -22.3) |
| chin | Field | lower | 23055 | 947.5 (4.11) | 942.8 (4.09) | 585 / 356 / 1 / 1 | 3079.5 (13.36) | 2702.5 (11.72) | 7 | 549, 0.2 | (18.2, 15.1, 26.5) |
| ear | uncut mould | - | 27305 | 0 (0) | - | - | 585.3 (2.14) | - | - | - | - |
| ear | Field | upper | 15020 | 14.5 (0.1) | 14.5 (0.1) | 1 / 14 / 0 / 0 | 178.3 (1.19) | 51.6 (0.34) | 1 | 13.9, 0.22 | (-4.9, 38.1, -28.2) |
| ear | Field | lower | 15204 | 86.9 (0.57) | 86.9 (0.57) | 1 / 86 / 0 / 0 | 729.6 (4.8) | 233.1 (1.53) | 1 | 85.7, 0.41 | (2.9, 33.4, 24.1) |
| eye | uncut mould | - | 13925 | 141.6 (1.02) | - | - | 638.8 (4.59) | - | - | - | - |
| eye | Field | upper | 7822 | 270.4 (3.46) | 147.7 (1.89) | 41 / 76 / 31 / 0 | 621.2 (7.94) | 313.9 (4.01) | 3 | 65.9, 0.67 | (-14.4, -0.5, 29.5) |
| eye | Field | lower | 8515 | 94.2 (1.11) | 93.2 (1.09) | 34 / 34 / 26 / 0 | 478.7 (5.62) | 184.5 (2.17) | 7 | 33.8, 0.35 | (22.5, -9.5, 5.3) |
| larynx_large | uncut mould | - | 135742 | 0 (0) | - | - | 344.9 (0.25) | - | - | - | - |
| larynx_large | Field | upper | 84459 | 771.9 (0.91) | 771.9 (0.91) | 490 / 232 / 49 / 0 | 1919 (2.27) | 1706.5 (2.02) | 21 | 216.7, 0.41 | (-97.4, 34.9, 12.4) |
| larynx_large | Field | lower | 80250 | 580.5 (0.72) | 580.5 (0.72) | 152 / 383 / 42 / 3 | 1684.6 (2.1) | 1594.6 (1.99) | 22 | 185.4, 0.51 | (106.5, -2.7, -56.9) |
| larynx_small | uncut mould | - | 43450 | 1.3 (0) | - | - | 392.1 (0.9) | - | - | - | - |
| larynx_small | Field | upper | 26001 | 250.6 (0.96) | 250.1 (0.96) | 237 / 13 / 0 / 0 | 832.3 (3.2) | 529.2 (2.04) | 13 | 126.8, 0.32 | (-31.8, -4.6, 6.9) |
| larynx_small | Field | lower | 26515 | 180.6 (0.68) | 179.7 (0.68) | 84 / 73 / 23 / 0 | 711.4 (2.68) | 632.2 (2.38) | 7 | 56.5, 0.14 | (36.5, -28, -8.2) |
| nose | uncut mould | - | 15505 | 18.1 (0.12) | - | - | 715.2 (4.61) | - | - | - | - |
| nose | Field | upper | 7118 | 37.5 (0.53) | 19.4 (0.27) | 0 / 19 / 0 / 0 | 189.7 (2.66) | 59.2 (0.83) | 2 | 10.3, 0.4 | (20.9, 12.4, 25.6) |
| nose | Field | lower | 9782 | 2.1 (0.02) | 2.1 (0.02) | 2 / 0 / 0 / 0 | 535.8 (5.48) | 2.3 (0.02) | 0 | - | - |
| scalp | uncut mould | - | 107356 | 1.4 (0) | - | - | 2616.3 (2.44) | - | - | - | - |
| scalp | Field | upper | 58443 | 642.1 (1.1) | 641.5 (1.1) | 583 / 59 / 0 / 0 | 3679.3 (6.3) | 870.4 (1.49) | 10 | 574.2, 0.22 | (-3.2, -5.9, 59) |
| scalp | Field | lower | 57931 | 34.8 (0.06) | 34.8 (0.06) | 0 / 35 / 0 / 0 | 91.7 (0.16) | 58.6 (0.1) | 2 | 21.5, 0.4 | (-75.5, -55.3, -24.7) |
| test_bolus_standard | uncut mould | - | 83284 | 0 (0) | - | - | 940.4 (1.13) | - | - | - | - |
| test_bolus_standard | Field | upper | 44532 | 19.3 (0.04) | 19.3 (0.04) | 2 / 18 / 0 / 0 | 393.2 (0.88) | 85.6 (0.19) | 1 | 17.7, 0.51 | (-65.7, 14.3, -13.7) |
| test_bolus_standard | Field | lower | 49896 | 53.9 (0.11) | 53.9 (0.11) | 8 / 46 / 0 / 0 | 767.2 (1.54) | 151.2 (0.3) | 2 | 46.1, 0.43 | (63.4, 3.8, -57.2) |

### Land: from the traced line to the outer wall, across the mating face

| body | sweep | half | least mm | at | p10 mm | median mm | % of line under 1 mm | % under 2 mm | % enclosed | % off the face |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 2.02 | (-23.6, -13.7, -27.2) | 3.8 | 9.2 | 0 | 0 | 0 | 0 |
| chin | Field | lower | 1.96 | (-23.6, -13.7, -27.2) | 3.8 | 9.2 | 0 | 0.3 | 0 | 0 |
| ear | Field | upper | 1.61 | (-4.2, -36.9, 8.9) | 2.1 | 4.5 | 0 | 6.5 | 0 | 9.2 |
| ear | Field | lower | 1.6 | (-4.2, -36.9, 8.9) | 2.1 | 4.5 | 0 | 6.9 | 0 | 9.2 |
| eye | Field | upper | 1.39 | (23.1, -6.1, -10.8) | 2.3 | 5.5 | 0 | 4.6 | 0 | 0 |
| eye | Field | lower | 1.37 | (23.1, -6.1, -10.8) | 2.3 | 5.4 | 0 | 4.6 | 0 | 0 |
| larynx_large | Field | upper | 1.86 | (114.3, 3.3, -43.5) | 3.2 | 11.5 | 0 | 0.2 | 11.9 | 6.8 |
| larynx_large | Field | lower | 1.82 | (114.3, 3.3, -43.5) | 3.2 | 11.6 | 0 | 0.3 | 11.7 | 6.8 |
| larynx_small | Field | upper | 2.4 | (16, 18, -45.4) | 3 | 8 | 0 | 0 | 31.6 | 0 |
| larynx_small | Field | lower | 2.41 | (16, 18, -45.4) | 3 | 8 | 0 | 0 | 31.8 | 0 |
| nose | Field | upper | 1.77 | (20.6, 9.4, 18.3) | 1.9 | 2.5 | 0 | 24.9 | 0 | 0 |
| nose | Field | lower | 1.77 | (20.7, 8.8, 17.5) | 1.9 | 2.5 | 0 | 24.9 | 0 | 0 |
| scalp | Field | upper | 2.1 | (10.4, 1.6, -59.4) | 2.8 | 6.6 | 0 | 0 | 0 | 0 |
| scalp | Field | lower | 2.1 | (10.4, 1.6, -59.4) | 2.8 | 6.7 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Field | upper | 1.79 | (-65.1, 12.4, -0) | 3.2 | 9 | 0 | 1.2 | 0.5 | 0 |
| test_bolus_standard | Field | lower | 1.79 | (-65.1, 12.4, -0) | 3.2 | 9 | 0 | 1.2 | 0 | 0 |

### Thin for its size: each half's thinnest section against its own longest side

| body | sweep | half | half, mm | longest side mm | thinnest section mm | % of the longest side | at | that stretch mm² | half the wall is under mm | % of the longest side | land p10 mm | % of the longest side |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 95 × 35.4 × 76.2 | 95 | 1.32 | 1.4 | (-0.8, -16, -22.9) | 273 | 14.06 | 14.8 | 3.8 | 4 |
| chin | Field | lower | 95 × 35.8 × 76.2 | 95 | 1.09 | 1.2 | (-8.7, 14.9, 31) | 619 | 7.49 | 7.9 | 3.8 | 4 |
| ear | Field | upper | 13.2 × 77 × 83.5 | 83.5 | 2.39 | 2.9 | (-6.1, 26.5, -28.5) | 165 | 6.3 | 7.5 | 2.1 | 2.5 |
| ear | Field | lower | 17 × 77 × 83.5 | 83.5 | 1.99 | 2.4 | (2.8, 32.4, 23.1) | 217 | 3.63 | 4.3 | 2.1 | 2.5 |
| eye | Field | upper | 50.2 × 16.2 × 62.5 | 62.5 | 1.38 | 2.2 | (-16.9, -1.4, 24.5) | 288 | 6.58 | 10.5 | 2.3 | 3.7 |
| eye | Field | lower | 50.2 × 16.7 × 62.5 | 62.5 | 1.95 | 3.1 | (22.1, -9.5, 5.6) | 110 | 5.01 | 8 | 2.3 | 3.7 |
| larynx_large | Field | upper | 233.4 × 81.9 × 114.2 | 233.4 | 2.75 | 1.2 | (-97.3, 34.9, 12.1) | 719 | 14.93 | 6.4 | 3.2 | 1.4 |
| larynx_large | Field | lower | 233.4 × 81 × 114.2 | 233.4 | 3.2 | 1.4 | (98.2, -4.3, -53.4) | 1196 | 26.81 | 11.5 | 3.2 | 1.4 |
| larynx_small | Field | upper | 86.5 × 61.2 × 95.1 | 95.1 | 2.28 | 2.4 | (-34.1, -5.8, 5.3) | 476 | 11.49 | 12.1 | 3 | 3.1 |
| larynx_small | Field | lower | 86.5 × 53 × 95.1 | 95.1 | 2.22 | 2.3 | (33.8, -26.3, -15.6) | 436 | 9.99 | 10.5 | 3 | 3.1 |
| nose | Field | upper | 45 × 29.3 × 56.2 | 56.2 | 2.15 | 3.8 | (-12.5, 11.1, 24.5) | 58 | 9.1 | 16.2 | 1.9 | 3.4 |
| nose | Field | lower | 45 × 32.8 × 56.2 | 56.2 | 1.94 | 3.4 | (21.5, -0.2, 2.5) | 116 | 8.92 | 15.9 | 1.9 | 3.4 |
| scalp | Field | upper | 154.6 × 80.9 × 124 | 154.6 | 1.98 | 1.3 | (-4.9, -5.9, 58.9) | 927 | 5.82 | 3.8 | 2.8 | 1.8 |
| scalp | Field | lower | 154.6 × 74.4 × 124 | 154.6 | 3.31 | 2.1 | (1.9, -6.4, 57.2) | 653 | 11.95 | 7.7 | 2.8 | 1.8 |
| test_bolus_standard | Field | upper | 132.3 × 36.4 × 138.8 | 138.8 | 2.73 | 2 | (-59.1, 14.9, 6.1) | 855 | 9.2 | 6.6 | 3.2 | 2.3 |
| test_bolus_standard | Field | lower | 132.3 × 46.4 × 138.8 | 138.8 | 2.23 | 1.6 | (-14.3, -27.2, 1.3) | 698 | 8.8 | 6.3 | 3.2 | 2.3 |

### Standing: each half on the mould's two flat ends

| body | sweep | half | stands better on | tips at ° | height ÷ narrowest footprint | height mm | narrowest footprint mm | base: contact mm², tips at °, slenderness | top: contact mm², tips at °, slenderness | centre of mass |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | base | 24.9 | 2.2 | 76.2 | 35.3 | 2538, 24.9, 2.2 | 161, 0, 19.6 | (-0, 6.8, -11.2) |
| chin | Field | lower | top | 31 | 2.2 | 76.2 | 34 | 83, 0, 6.7 | 2371, 31, 2.2 | (1.6, -2.8, 13.7) |
| ear | Field | upper | top | 7.4 | 7.1 | 83.5 | 11.7 | 340, 1.8, 12.2 | 552, 7.4, 7.1 | (-3.6, 2.5, 3.3) |
| ear | Field | lower | base | 8.3 | 5.7 | 83.5 | 14.6 | 772, 8.3, 5.7 | 462, 6.2, 6.4 | (4.7, -3.5, -4.3) |
| eye | Field | upper | base | 6.3 | 6.3 | 62.5 | 9.9 | 247, 6.3, 6.3 | 216, 6.1, 5.8 | (3.7, -0.5, 1.3) |
| eye | Field | lower | base | 8.8 | 4.2 | 62.5 | 15 | 533, 8.8, 4.2 | 509, 8.8, 4.1 | (-1, -9.3, 1.2) |
| larynx_large | Field | upper | base | 33.7 | 1.7 | 114.2 | 68.5 | 9302, 33.7, 1.7 | 4744, 28, 1.6 | (2.4, 10.9, -13.8) |
| larynx_large | Field | lower | top | 31.4 | 1.6 | 114.2 | 69.3 | 2211, 0.5, 3.7 | 6708, 31.4, 1.6 | (-0.1, -7.5, 1) |
| larynx_small | Field | upper | base | 15.5 | 3.5 | 95.1 | 27.1 | 1036, 15.5, 3.5 | 835, 6.9, 3.7 | (10.5, 13.8, -4.6) |
| larynx_small | Field | lower | top | 22.8 | 2.2 | 95.1 | 42.7 | 1382, 20.3, 2.3 | 1501, 22.8, 2.2 | (6.9, -1, 3.1) |
| nose | Field | upper | base | 0.6 | 6 | 56.2 | 9.4 | 228, 0.6, 6 | 127, 0, 7.9 | (0.7, 8.2, -1.3) |
| nose | Field | lower | top | 25.6 | 1.9 | 56.2 | 30.2 | 941, 25, 2 | 993, 25.6, 1.9 | (-1.3, -4.5, 0.3) |
| scalp | Field | upper | top | 19.9 | 3 | 124 | 41.6 | 2683, 16.3, 2.9 | 3306, 19.9, 3 | (2.5, 5.4, 7.2) |
| scalp | Field | lower | base | 13.7 | 2.1 | 124 | 58.2 | 2165, 13.7, 2.1 | 1459, 5.9, 2.5 | (1.7, -12.6, -2.3) |
| test_bolus_standard | Field | upper | base | 2.9 | 8.7 | 138.8 | 16 | 1309, 2.9, 8.7 | 1077, 1.8, 9.3 | (-0.4, 5, -4.8) |
| test_bolus_standard | Field | lower | top | 15.6 | 3.6 | 138.8 | 38.2 | 2644, 12.9, 3.9 | 2809, 15.6, 3.6 | (-2, -12.2, 1.5) |

### Holes through the mating face

| body | sweep | half | holes | rim in all mm | largest: rim mm | at | nearest to the cavity's edge mm | at | channels up through the land |
|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 1 | 9.6 | 9.6 | (-24.8, -15.1, -29.3) | 1.24 | (-24.4, -15.4, -28.3) | 0 |
| chin | Field | lower | 2 | 13.7 | 10.9 | (-24.6, -15.2, -29.3) | 1.3 | (-24.4, -15.4, -28.1) | 0 |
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
| chin | Field | upper | 374 | 39 | 90 | 0 (0) | 12 (3.2) | 43.6 (11.7) | 10 / 2 | 4, 4.5 | (46.7, 18.1, -11.4) | 9, **20.0** | (46.7, 18.2, -12.5) |
| chin | Field | lower | 375 | 13 | 90 | 24.8 (6.6) | 62.9 (16.8) | 84.3 (22.5) | 62.9 / 0 | 9, 23.9 | (-34.6, -1.9, -36) | 5, **26.3** | (40.9, 4.5, -33.4) |
| ear | Field | upper | 283 | 54 | 90 | 0 (0) | 0 (0) | 6.7 (2.4) | 0 / 0 | 0, 0 | - | 1, **6.7** | (-5.1, 38, -25.9) |
| ear | Field | lower | 288 | 33 | 90 | 0 (0) | 38.6 (13.4) | 43.4 (15.1) | 38.6 / 0 | 2, 35 | (2.9, 33.8, 24.3) | 1, **43.4** | (2.7, 34.1, 20) |
| eye | Field | upper | 213 | 24 | 91 | 2.9 (1.4) | 8.3 (3.9) | 16.3 (7.7) | 8.3 / 0 | 1, 8.3 | (-22.8, -2.3, 23.6) | 2, **14.8** | (-23.6, -2.8, 20.5) |
| eye | Field | lower | 210 | 49 | 89 | 0 (0) | 0 (0) | 19.5 (9.3) | 0 / 0 | 0, 0 | - | 1, **19.5** | (22.6, -9.5, 6.8) |
| larynx_large | Field | upper | 731 | 25 | 90 | 15 (2) | 72.6 (9.9) | 91.2 (12.5) | 72.6 / 0 | 2, 69.1 | (-99, 33.7, 17.7) | 5, **84.1** | (-98, 34.5, 14.1) |
| larynx_large | Field | lower | 728 | 12 | 90 | 31.8 (4.4) | 59.8 (8.2) | 90.7 (12.5) | 38 / 21.8 | 5, 22.9 | (110.7, -1.6, -55.3) | 6, **24.7** | (111, -1.5, -54.8) |
| larynx_small | Field | upper | 383 | 58 | 89 | 0 (0) | 0 (0) | 5.4 (1.4) | 0 / 0 | 0, 0 | - | 2, **2.2** | (-36, 4, -16.5) |
| larynx_small | Field | lower | 375 | 23 | 90 | 5.2 (1.4) | 11.7 (3.1) | 25.1 (6.7) | 11.7 / 0 | 2, 8.5 | (-37.7, -8.5, 2.9) | 2, **17.9** | (-38.8, -7.7, 5.8) |
| nose | Field | upper | 199 | 55 | 90 | 0 (0) | 0 (0) | 8.9 (4.5) | 0 / 0 | 0, 0 | - | 2, **4.9** | (21.2, 12.4, 25.6) |
| nose | Field | lower | 195 | 72 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| scalp | Field | upper | 583 | 60 | 89 | 0 (0) | 0 (0) | 3.8 (0.7) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| scalp | Field | lower | 574 | 34 | 91 | 0.1 (0) | 5 (0.9) | 14.5 (2.5) | 5 / 0 | 2, 3.2 | (-75.9, -55.2, -25.1) | 3, **7.5** | (-75.8, -55.3, -23.9) |
| test_bolus_standard | Field | upper | 510 | 54 | 90 | 0 (0) | 0 (0) | 4.3 (0.8) | 0 / 0 | 0, 0 | - | 1, **4.3** | (-66.2, 14.3, -13.8) |
| test_bolus_standard | Field | lower | 515 | 45 | 90 | 0 (0) | 10.4 (2) | 28.9 (5.6) | 10.4 / 0 | 1, 9.8 | (63.5, 3.4, -65.3) | 1, **28.9** | (63.9, 3.9, -55.9) |

### Thin end: how thick each half is along the pull where it is thinnest

| body | sweep | half | pull off square ° | a face square to the pull would leave, of the wall | wall mm | thin end: of the wall (mm) | where | mating face's lean there ° | at the top: of the wall (mm; median across the width mm) | at the base: of the wall (mm; median mm) | between the ends: of the wall (mm) | at | the mould's own wall behind the cavity, along the pull: of the wall (mm) | by area: thin end mm² ÷ thick end mm² |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 26.2 | 0.51 | 2 | **0.62** (1.2) | between the ends | 1 | 0.63 (1.3; 1.4) | 4.87 (9.7; 32.8) | 0.62 (1.2) | (8.9, 2.2, 36.1) | 0.93 (1.9) | top 161 ÷ 2538 = 0.06 |
| chin | Field | lower | 26.2 | 0.51 | 2 | **0.00** (0) | at the base | 34 | 1.92 (3.8; 30.6) | 0 (0; 1.3) | 0 (0) | (46.6, 2, -37.9) | 0.84 (1.7) | base 83 ÷ 2371 = 0.04 |
| ear | Field | upper | 2.7 | 0.95 | 2 | **0.68** (1.4) | between the ends | -1 | 2.17 (4.3; 10.2) | 1.2 (2.4; 4.2) | 0.68 (1.4) | (-0.7, 36.7, -25) | 0.9 (1.8) | base 340 ÷ 552 = 0.62 |
| ear | Field | lower | 2.7 | 0.95 | 2 | **0.00** (0) | at the top | 0 | 0 (0; 4.3) | 1.19 (2.4; 10.8) | 0 (0) | (4.3, 36.6, 41.3) | 0.89 (1.8) | top 462 ÷ 772 = 0.60 |
| eye | Field | upper | 0.3 | 0.99 | 2 | **0.00** (0) | at the top | -3 | 0 (0; 4.6) | 1.17 (2.3; 5.4) | 0 (0) | (-20.5, -1, 32.2) | 0.81 (1.6) | top 216 ÷ 247 = 0.88 |
| eye | Field | lower | 0.3 | 0.99 | 2 | **0.00** (0) | between the ends | 10 | 1.71 (3.4; 12.1) | 2.8 (5.6; 10.7) | 0 (0) | (22.9, -6.5, 1.7) | 0.91 (1.8) | top 509 ÷ 533 = 0.95 |
| larynx_large | Field | upper | 21.8 | 0.60 | 2 | **0.00** (0) | at the top | -1 | 0 (0; 23.2) | 8.45 (16.9; 43.1) | 0 (0) | (114.8, 6.7, 49.9) | 0.96 (1.9) | top 4744 ÷ 9302 = 0.51 |
| larynx_large | Field | lower | 21.8 | 0.60 | 2 | **0.00** (0) | at the base | 11 | 4.52 (9; 33.8) | 0 (0; 13.6) | 0 (0) | (115.1, 4.2, -63.9) | 0.94 (1.9) | base 2211 ÷ 6708 = 0.33 |
| larynx_small | Field | upper | 3.9 | 0.93 | 2 | **0.00** (0) | at the top | 1 | 0 (0; 8.4) | 0 (0; 11.9) | 0 (0) | (43.5, -5.3, 47.1) | 0.87 (1.7) | top 835 ÷ 1036 = 0.81 |
| larynx_small | Field | lower | 3.9 | 0.93 | 2 | **0.00** (0) | between the ends | - | 5.25 (10.5; 14.5) | 5.4 (10.8; 16.1) | 0 (0) | (42.6, -9.1, -12.1) | 0.62 (1.2) | base 1382 ÷ 1501 = 0.92 |
| nose | Field | upper | 2.5 | 0.96 | 2 | **0.31** (0.6) | at the top | 1 | 0.31 (0.6; 3.7) | 1.03 (2.1; 5.4) | 0.32 (0.6) | (-20.6, 1.8, 27.8) | 0.88 (1.8) | top 127 ÷ 228 = 0.56 |
| nose | Field | lower | 2.5 | 0.96 | 2 | 1.25 (2.5) | between the ends | 0 | 6.53 (13.1; 21.5) | 5.13 (10.3; 22.7) | 1.25 (2.5) | (21.3, -1.2, 0.4) | 0.87 (1.7) | base 941 ÷ 993 = 0.95 |
| scalp | Field | upper | 4 | 0.93 | 2 | **0.00** (0) | at the top | -1 | 0 (0; 26.9) | 0 (0; 21.7) | 0 (0) | (75.7, -14.9, 62.2) | 0.97 (1.9) | base 2683 ÷ 3306 = 0.81 |
| scalp | Field | lower | 4 | 0.93 | 2 | **0.65** (1.3) | between the ends | -11 | 1.21 (2.4; 3.9) | 4.77 (9.5; 10.5) | 0.65 (1.3) | (-73.2, -19.1, -23.8) | 0.81 (1.6) | top 1459 ÷ 2165 = 0.67 |
| test_bolus_standard | Field | upper | 0.6 | 0.99 | 2 | **0.36** (0.7) | between the ends | -3 | 3.47 (6.9; 7.8) | 3.93 (7.9; 9.2) | 0.36 (0.7) | (-65.6, 0.7, -13.3) | 0.72 (1.4) | top 1077 ÷ 1309 = 0.82 |
| test_bolus_standard | Field | lower | 0.6 | 0.99 | 2 | **0.00** (0) | at the base | - | 0.64 (1.3; 23.2) | 0 (0; 21.8) | 0 (0) | (63.5, -9.9, -70) | 0.93 (1.9) | base 2644 ÷ 2809 = 0.94 |

### Curving: the mating face against its line

| body | sweep | height range along the axis: face mm (line mm) | overshoot mm | off flat RMS / max: face mm | line mm | face − line RMS mm | bend ° over 10 mm: face mean / p90 (line's climb) |
|---|---|---|---|---|---|---|---|
| chin | Field | 31.2 (29.8) | 1.4 | 7.4 / 18.7 | 8.8 / 16 | -1.4 | 8.9 / 24.7 (14.7) |
| ear | Field | 7.1 (6.7) | 0.3 | 2 / 4.2 | 1.8 / 4.1 | 0.1 | 3.6 / 7.4 (5.3) |
| eye | Field | 12.2 (12.1) | 0.1 | 3 / 7.4 | 3.5 / 7 | -0.5 | 13.4 / 25.9 (15.3) |
| larynx_large | Field | 85.5 (84.9) | 0.6 | 24.3 / 44.8 | 21.4 / 42.1 | 2.9 | 14.3 / 27.9 (19.1) |
| larynx_small | Field | 44.5 (42.9) | 1.6 | 10.6 / 30.6 | 12.1 / 26.4 | -1.5 | 13.9 / 25.5 (19.8) |
| nose | Field | 14.3 (14.2) | 0.1 | 3.1 / 9 | 4.1 / 7.5 | -1 | 13 / 24.6 (17.8) |
| scalp | Field | 55.5 (54.6) | 0.9 | 13.1 / 32.3 | 17.1 / 33.6 | -4 | 10.6 / 18.6 (7.3) |
| test_bolus_standard | Field | 13 (12.9) | 0.1 | 2.6 / 8.7 | 3.7 / 7.8 | -1.2 | 3.9 / 7.1 (7.4) |

### What the quality measures cost, ms

| body | line and uncut mould | Loft halves | Field halves |
|---|---|---|---|
| chin | 39 | - | 882 |
| ear | 37 | - | 865 |
| eye | 22 | - | 487 |
| larynx_large | 160 | - | 5684 |
| larynx_small | 48 | - | 1441 |
| nose | 22 | - | 373 |
| scalp | 518 | - | 2650 |
| test_bolus_standard | 82 | - | 2708 |

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Bisector, solid surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|---|
| chin | 403 | - / - | - / - | - / - | - / - | 567 / 208 |
| ear | 328 | - / - | - / - | - / - | - / - | 436 / 174 |
| eye | 172 | - / - | - / - | - / - | - / - | 267 / 114 |
| larynx_large | 4734 | - / - | - / - | - / - | - / - | 1948 / 705 |
| larynx_small | 1147 | - / - | - / - | - / - | - / - | 599 / 234 |
| nose | 147 | - / - | - / - | - / - | - / - | 195 / 97 |
| scalp | 1380 | - / - | - / - | - / - | - / - | 1576 / 545 |
| test_bolus_standard | 1558 | - / - | - / - | - / - | - / - | 1078 / 409 |
