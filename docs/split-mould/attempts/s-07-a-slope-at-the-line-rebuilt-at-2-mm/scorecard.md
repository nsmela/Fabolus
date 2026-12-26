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
| chin | Field | 27 (28.1) | 38.1 (52.7) | 77.7 (82.3) | 7.5 (21.1) | line climb 163.9, neither 105.7 |
| ear | Field | 4.1 (6.9) | 9.1 (21.1) | 43.2 (68.9) | 0 (0) |  |
| eye | Field | 12.4 (11.5) | 23.8 (23.8) | 59.3 (62.5) | 0.9 (0.5) | line climb 5.3, neither 6.7 |
| larynx_large | Field | 33.2 (29.1) | 68.1 (68.6) | 88.2 (88.2) | 31.7 (30.3) | line climb 2901.6, neither 1707.9 |
| larynx_small | Field | 26.9 (30.6) | 50.7 (64.4) | 77.7 (79.6) | 15.6 (26.4) | line climb 457.4, neither 263.1 |
| nose | Field | 11.6 (18.4) | 27.3 (51.7) | 44.8 (61.3) | 0 (19.3) |  |
| scalp | Field | 29.3 (30.8) | 46.7 (64.6) | 75.8 (80.2) | 11.8 (26.3) | line climb 402.1, neither 141 |
| test_bolus_standard | Field | 6.1 (14.3) | 12.2 (31.3) | 24.5 (47.7) | 0 (0) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Field | 0.2 / 21.4 / 81.5 | 0.3 / 24 / 64.1 |
| ear | Field | 0.3 / 10.6 / 33.3 | 0.3 / 9.7 / 26.9 |
| eye | Field | 1.2 / 16.9 / 55.6 | 1.2 / 15.6 / 44.7 |
| larynx_large | Field | 1.1 / 35.4 / 116 | 1.1 / 32.5 / 138.4 |
| larynx_small | Field | 1.2 / 22.8 / 69.3 | 1.4 / 36.8 / 95.1 |
| nose | Field | 0.9 / 11.6 / 21.5 | 1 / 11.7 / 21.4 |
| scalp | Field | 0.8 / 15 / 51 | 1.1 / 21.6 / 57.9 |
| test_bolus_standard | Field | 0.3 / 3.8 / 13.5 | 0.3 / 3.1 / 14.2 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | 2 (56.1 / 43.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.7 |
| ear | Field | 2 (55.9 / 43.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.9 / 43.8 |
| eye | Field | 2 (53.1 / 46.6) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.1 / 46.6 |
| larynx_large | Field | 2 (56.8 / 43.1) | 2 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.8 / 43.1 |
| larynx_small | Field | 2 (53.1 / 46.7) | 5 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.1 / 46.7 |
| nose | Field | 2 (55.8 / 44) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.8 / 44 |
| scalp | Field | 2 (62.1 / 37.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 62.1 / 37.8 |
| test_bolus_standard | Field | 2 (52.7 / 47.1) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.7 / 47.1 |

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
| chin | Field | 2 / 2 (2.1%) rebuilt | **1.1** (1.09) | 4.6; 4.4 / 10.1 (0) | 25 (2.2) | **0.24**, 3.4 | 0.26, 1.9 | **48** | 0.10, **0.27** | **1360** (634, 0.28) | 0 | 14; **73** (20); 57 | **0.65** (1.3) / **0.00** (0); 26 | **8.8**; 1.5, -1.4 | thin for its size, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line |
| ear | Field | 2 / 2 (2.4%) rebuilt | **2.4** (2.04) | **3.0**; 2.5 / 4.8 (1.9) | **8** (7) | **0.25**, **7.3** | 0.31, 0.9 | 0 | 0.04, 0.10 | **105** (100, 0.34) | 0 | 33; **46** (16); 38 | **0.78** (1.6) / **0.00** (0); 3 | 1.8; 0.4, 0.1 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end |
| eye | Field | 2 / 2 (3.2%) rebuilt | **3.1** (1.92) | 4.1; 2.6 / 5.8 (1.7) | **7** (6.1) | **0.29**, **5.2** | 0.35, 1.2 | 3 | 0.08, 0.13 | **198** (54, 0.3) | 0 | 56; **18** (8); 0 | **0.00** (0) / **0.30** (0.6); 0 | 3.5; 0.0, -0.5 | thin for its size, would tip, noisy line, thin flap, knife edge, thin end |
| larynx_large | Field | 2 / 2 (0.9%) rebuilt | **1.1** (2.66) | **1.3**; 3.0 / 11.4 (0.2) | 32 (1.7) | **0.28**, **6.5** | 0.34, **6.0** | 4 | **0.15**, **0.31** | **1505** (263, 0.42) | 0 | 22; **111** (15); 76 | **0.00** (0) / **0.00** (0); 22 | **21.4**; 0.5, **2.8** | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line, curved face |
| larynx_small | Field | 2 / 2 (2.1%) rebuilt | **2.4** (2.33) | **3.2**; 3.1 / 8.1 (0) | 16 (3.5) | **0.28**, **7.6** | 0.30, 2.3 | 8 | **0.14**, 0.20 | **484** (177, 0.45) | 0 | 27; **25** (7); 16 | **0.00** (0) / **0.00** (0); 4 | **12.1**; 1.6, -1.6 | thin for its size, narrow land, noisy line, rough, thin flap, knife edge, thin end, curved line |
| nose | Field | 2 / 2 (3.5%) rebuilt | **3.4** (1.92) | **3.4**; 1.9 / 2.6 (17.2) | **1** (5.8) | **0.24**, **6.5** | 0.25, 0.4 | 0 | 0.04, 0.04 | 16 (8, 0.56) | 0 | 59; **5** (3); 0 | **0.44** (0.9) / 1.48 (3); 3 | 4.1; 0.0, -1.0 | thin for its size, narrow land, would tip, noisy line, knife edge, thin end |
| scalp | Field | 2 / 2 (1.3%) rebuilt | **1.3** (1.99) | **2.0**; 3.1 / 6.7 (0) | 14 (2.1) | 0.12, 0.4 | 0.13, 1.3 | 3 | 0.08, 0.13 | **803** (689, 0.27) | 0 | 43; **13** (2); 3 | **0.00** (0) / **0.73** (1.5); 4 | **17.1**; 0.9, -4.0 | thin for its size, narrow land, thin flap, knife edge, thin end, curved line |
| test_bolus_standard | Field | 2 / 2 (1.4%) rebuilt | **1.6** (2.24) | **2.3**; 3.2 / 9.0 (1) | **3** (8.6) | 0.17, 3.2 | 0.16, 0.3 | 0 | 0.01, 0.04 | **75** (38, 0.45) | 0 | 46; **33** (6); 0 | **0.53** (1.1) / **0.00** (0); 1 | 3.7; 0.1, -1.2 | thin for its size, narrow land, would tip, thin flap, knife edge, thin end |

## Height field: where the body is really parted

Every other sweep's flange starts at the traced line, so it parts the body on it. A height field parts the body
where its surface meets the skin, which is the traced line only where the surface was held to it. The rim wall
is the strip between the rim's two creases, about a millimetre wide; the traced line's own figure beside it is
what the test makes of a line known to be in the wall.

| body | slope limit ° | held to the line (within mm) | cell mm | parted along mm (traced mm) | off the traced line: mean / p90 / max mm | % of its length past 1 mm | % past 3 mm | % outside the rim wall (the traced line by the same test) |
|---|---|---|---|---|---|---|---|---|
| chin | 90 | yes (its range in a cell) | 1 | 301 (291) | 0.09 / 0.2 / 1.9 | 2 | 0 | 7.8 (4.4) |
| ear | 90 | yes (its range in a cell) | 1 | 265 (260) | 0.06 / 0.18 / 0.9 | 0 | 0 | 14.9 (8.9) |
| eye | 90 | yes (its range in a cell) | 1 | 178 (174) | 0.08 / 0.23 / 1.2 | 0.8 | 0 | 17.7 (14.6) |
| larynx_large | 90 | yes (its range in a cell) | 1 | 1026 (965) | 0.68 / 2.56 / 6 | 19.5 | 8.9 | 4.7 (3.4) |
| larynx_small | 90 | yes (its range in a cell) | 1 | 521 (489) | 0.23 / 0.93 / 2.3 | 8.1 | 0 | 62.1 (57.5) |
| nose | 90 | yes (its range in a cell) | 1 | 170 (169) | 0.05 / 0.13 / 0.5 | 0 | 0 | 6.5 (6) |
| scalp | 90 | yes (its range in a cell) | 1 | 504 (500) | 0.03 / 0.04 / 1.4 | 0.5 | 0 | 11.4 (11.1) |
| test_bolus_standard | 90 | yes (its range in a cell) | 1 | 413 (413) | 0.02 / 0.05 / 0.4 | 0 | 0 | 14.7 (14.5) |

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
| chin | Field | 13313 | 174 / 604 | 5.8 | 721 | 5.4 | 9 (0.1), 0 (0) |
| ear | Field | 11035 | 133 / 144 | 2.5 | 96 | 0.9 | 5 (0), 5 (0) |
| eye | Field | 4711 | 140 / 190 | 7 | 205 | 4.4 | 7 (0.1), 0 (0) |
| larynx_large | Field | 44343 | 2315 / 1724 | 9.1 | 3215 | 7.2 | 871 (2), 562 (1.3) |
| larynx_small | Field | 13617 | 699 / 175 | 6.4 | 524 | 3.8 | 20 (0.1), 7 (0) |
| nose | Field | 5950 | 35 / 105 | 2.4 | 38 | 0.6 | 4 (0.1), 0 (0) |
| scalp | Field | 41998 | 1213 / 1 | 2.9 | 1070 | 2.5 | 5 (0), 0 (0) |
| test_bolus_standard | Field | 32727 | 581 / 627 | 3.7 | 390 | 1.2 | 39 (0.1), 0 (0) |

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
| chin | Field | upper | 304 (2) | 3 (4) | 0.261 / 0.51 / 1.31 | 4.6 | 266 | 0.15 / 1.6 | (-44.4, 17.4, -20.1) | 24 / 148 | 15 / 19 |
| chin | Field | lower | 303 (1) | 1 (3) | 0.265 / 0.63 / 1.37 | 5.6 | 300 | 0.17 / 1.9 | (-44.4, 17.4, -20.4) | 21 / 32 | 48 / 56 |
| ear | Field | upper | 214 (5) | 14 (27) | 0.280 / 0.57 / 1.14 | 10.7 | 374 | 0.09 / 0.9 | (-2.4, 37, -10.7) | 77 / 97 | 0 / 0 |
| ear | Field | lower | 236 (3) | 2 (4) | 0.308 / 0.65 / 1.13 | 11 | 434 | 0.1 / 0.8 | (-2.3, 37, -11) | 68 / 86 | 0 / 0 |
| eye | Field | upper | 175 (3) | 2 (3) | 0.303 / 0.64 / 1.08 | 7.4 | 261 | 0.12 / 1.2 | (21.2, -6.2, -14.3) | 63 / 103 | 3 / 6 |
| eye | Field | lower | 175 (2) | 1 (2) | 0.346 / 0.75 / 1.27 | 8 | 282 | 0.13 / 1.1 | (-15.2, -2.9, 18.1) | 55 / 84 | 0 / 5 |
| larynx_large | Field | upper | 1029 (5) | 4 (1) | 0.334 / 0.66 / 1.46 | 9.9 | 419 | 0.68 / 6 | (46.4, -28.8, 40.2) | 43 / 88 | 4 / 12 |
| larynx_large | Field | lower | 1018 (9) | 16 (17) | 0.336 / 0.64 / 1.42 | 10 | 406 | 0.69 / 6 | (46.3, -29.5, 39.8) | 52 / 101 | 2 / 7 |
| larynx_small | Field | upper | 499 (7) | 5 (4) | 0.296 / 0.56 / 1.35 | 10.6 | 362 | 0.26 / 2.3 | (-30.9, -3, 6.3) | 36 / 86 | 8 / 13 |
| larynx_small | Field | lower | 491 (9) | 14 (20) | 0.291 / 0.56 / 1.43 | 9.8 | 359 | 0.25 / 2.2 | (-30.8, -3, 6.8) | 51 / 113 | 3 / 9 |
| nose | Field | upper | 139 (3) | 11 (27) | 0.243 / 0.49 / 0.75 | 6.5 | 190 | 0.07 / 0.4 | (-3.4, 9.2, -22.8) | 81 / 98 | 0 / 0 |
| nose | Field | lower | 168 (2) | 0 (0) | 0.246 / 0.48 / 0.74 | 8.4 | 197 | 0.08 / 0.4 | (-2.9, 9.2, -23) | 70 / 87 | 0 / 0 |
| scalp | Field | upper | 499 (1) | 3 (8) | 0.128 / 0.14 / 1.18 | 0.4 | 87 | 0.07 / 1.3 | (74.5, -54.8, -24.9) | 33 / 49 | 3 / 40 |
| scalp | Field | lower | 547 (10) | 14 (30) | 0.119 / 0.16 / 1.21 | 1.8 | 382 | 0.06 / 1.2 | (74.4, -54.8, -24.8) | 113 / 148 | 0 / 0 |
| test_bolus_standard | Field | upper | 384 (6) | 14 (20) | 0.158 / 0.32 / 0.62 | 4.2 | 192 | 0.06 / 0.3 | (-62, 14.2, -10.8) | 76 / 98 | 0 / 0 |
| test_bolus_standard | Field | lower | 392 (4) | 3 (10) | 0.159 / 0.31 / 0.59 | 4.3 | 195 | 0.06 / 0.2 | (-54.9, 10, -33.2) | 73 / 88 | 0 / 1 |

### Mating face roughness

| body | sweep | half | mating face mm² | RMS / p99 / max mm | along the axis: RMS / p99 mm | roughest 2 mm patch RMS mm | at | % not measured |
|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 3607 | 0.026 / 0.1 / 0.87 | 0.039 / 0.14 | 0.26 | (-24.1, -13, -27.2) | 0 |
| chin | Field | lower | 3579 | 0.025 / 0.1 / 0.74 | 0.037 / 0.14 | 0.27 | (-23.8, -13.4, -27.2) | 0 |
| ear | Field | upper | 1567 | 0.010 / 0.04 / 0.24 | 0.010 / 0.04 | 0.1 | (-0.2, 32.6, -2) | 0 |
| ear | Field | lower | 1560 | 0.010 / 0.04 / 0.23 | 0.010 / 0.04 | 0.1 | (0.5, 31.5, -1) | 0 |
| eye | Field | upper | 1300 | 0.017 / 0.08 / 0.31 | 0.019 / 0.09 | 0.12 | (11.9, 2, -22.7) | 0 |
| eye | Field | lower | 1298 | 0.018 / 0.08 / 0.32 | 0.020 / 0.09 | 0.13 | (11.8, 2, -22.6) | 0 |
| larynx_large | Field | upper | 14573 | 0.032 / 0.14 / 0.81 | 0.152 / 0.58 | 0.31 | (-97.4, 33.1, -6.4) | 0 |
| larynx_large | Field | lower | 14583 | 0.032 / 0.15 / 0.79 | 0.152 / 0.59 | 0.3 | (-97.6, 32.8, -6.5) | 0 |
| larynx_small | Field | upper | 4597 | 0.029 / 0.14 / 0.49 | 0.043 / 0.21 | 0.17 | (34.5, -26.5, -17.3) | 0 |
| larynx_small | Field | lower | 4612 | 0.030 / 0.14 / 0.56 | 0.045 / 0.22 | 0.2 | (34.5, -26.5, -17.3) | 0 |
| nose | Field | upper | 726 | 0.009 / 0.04 / 0.12 | 0.010 / 0.04 | 0.03 | (12.8, 13.6, 24.8) | 0 |
| nose | Field | lower | 725 | 0.009 / 0.04 / 0.15 | 0.010 / 0.04 | 0.04 | (11.9, 13.8, 25.3) | 0 |
| scalp | Field | upper | 4599 | 0.019 / 0.08 / 0.3 | 0.026 / 0.11 | 0.13 | (73.7, -54, -25.9) | 0 |
| scalp | Field | lower | 4653 | 0.020 / 0.08 / 0.38 | 0.026 / 0.1 | 0.11 | (74.2, -54.4, -25.8) | 0 |
| test_bolus_standard | Field | upper | 5656 | 0.003 / 0.01 / 0.1 | 0.003 / 0.01 | 0.04 | (-60.4, 14.3, -17.4) | 0 |
| test_bolus_standard | Field | lower | 5650 | 0.003 / 0.01 / 0.1 | 0.003 / 0.01 | 0.04 | (-60.6, 14.3, -17.1) | 0 |

### Thin parts

The uncut mould's own row comes first for each body: what was thin before the split.

| body | sweep | half | skin mm² | under 1 mm: mm² (%) | of it made by the cut: mm² (%) | that against cavity / outer wall / channel / more mating face mm² | under 2 mm: mm² (%) | of it made by the cut: mm² (%) | patches the cut made | largest: mm², median mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | uncut mould | - | 36558 | 6.9 (0.02) | - | - | 731.2 (2) | - | - | - | - |
| chin | Field | upper | 20322 | 378.2 (1.86) | 378.2 (1.86) | 237 / 141 / 0 / 0 | 2739.3 (13.48) | 2710.8 (13.34) | 4 | 236.3, 0.24 | (0.1, -16.1, -22.4) |
| chin | Field | lower | 23328 | 990 (4.24) | 981.7 (4.21) | 686 / 293 / 2 / 0 | 3198 (13.71) | 2757.3 (11.82) | 5 | 633.9, 0.28 | (16.6, 14.9, 27.9) |
| ear | uncut mould | - | 27767 | 0.4 (0) | - | - | 492.9 (1.78) | - | - | - | - |
| ear | Field | upper | 15337 | 1.2 (0.01) | 0.8 (0.01) | 0 / 1 / 0 / 0 | 151 (0.98) | 19.6 (0.13) | 0 | - | - |
| ear | Field | lower | 15501 | 104.4 (0.67) | 104.4 (0.67) | 5 / 100 / 0 / 0 | 608.3 (3.92) | 260.2 (1.68) | 2 | 99.8, 0.34 | (2.9, 34.2, 24.6) |
| eye | uncut mould | - | 14386 | 0.1 (0) | - | - | 384.6 (2.67) | - | - | - | - |
| eye | Field | upper | 8163 | 104.4 (1.28) | 104.4 (1.28) | 54 / 50 / 0 / 0 | 393.9 (4.82) | 317.2 (3.89) | 3 | 54.2, 0.3 | (16.5, -3.2, -17.3) |
| eye | Field | lower | 8774 | 93.6 (1.07) | 93.5 (1.07) | 35 / 32 / 27 / 0 | 489.8 (5.58) | 183.8 (2.09) | 7 | 31.7, 0.5 | (23.6, -9.3, 7.3) |
| larynx_large | uncut mould | - | 135440 | 1.9 (0) | - | - | 264.3 (0.2) | - | - | - | - |
| larynx_large | Field | upper | 84135 | 853 (1.01) | 851.1 (1.01) | 506 / 320 / 26 / 0 | 1979.4 (2.35) | 1882.6 (2.24) | 34 | 262.7, 0.42 | (-96.4, 35.4, 10.1) |
| larynx_large | Field | lower | 80282 | 654.3 (0.82) | 654.3 (0.82) | 168 / 444 / 40 / 3 | 1858.7 (2.32) | 1752.4 (2.18) | 22 | 215.7, 0.52 | (107.1, -2.3, -55.9) |
| larynx_small | uncut mould | - | 43973 | 21.3 (0.05) | - | - | 281.4 (0.64) | - | - | - | - |
| larynx_small | Field | upper | 26348 | 308.6 (1.17) | 299.9 (1.14) | 284 / 16 / 0 / 0 | 784.2 (2.98) | 557.1 (2.11) | 12 | 177.2, 0.45 | (-32.9, -4.9, 6) |
| larynx_small | Field | lower | 26748 | 192.1 (0.72) | 183.8 (0.69) | 80 / 89 / 15 / 0 | 682.2 (2.55) | 608.9 (2.28) | 11 | 57.2, 0.39 | (-37.7, -8.5, 3.7) |
| nose | uncut mould | - | 15813 | 0.2 (0) | - | - | 750.3 (4.74) | - | - | - | - |
| nose | Field | upper | 7336 | 10.6 (0.14) | 10.6 (0.14) | 0 / 11 / 0 / 0 | 141.8 (1.93) | 46.1 (0.63) | 2 | 7.6, 0.56 | (-21.4, 7.4, 23.3) |
| nose | Field | lower | 9891 | 5.6 (0.06) | 5.4 (0.05) | 5 / 0 / 0 / 0 | 586.7 (5.93) | 6.9 (0.07) | 1 | 4.3, 0.3 | (-18, 6.6, 15.2) |
| scalp | uncut mould | - | 108040 | 0.5 (0) | - | - | 1800.8 (1.67) | - | - | - | - |
| scalp | Field | upper | 58730 | 773.8 (1.32) | 773.2 (1.32) | 707 / 67 / 0 / 0 | 3149.6 (5.36) | 1125.1 (1.92) | 9 | 688.7, 0.27 | (0.1, -5.8, 59.2) |
| scalp | Field | lower | 58456 | 29.9 (0.05) | 29.9 (0.05) | 0 / 30 / 0 / 0 | 86 (0.15) | 48.6 (0.08) | 2 | 20.6, 0.34 | (-76, -55.3, -23.4) |
| test_bolus_standard | uncut mould | - | 83661 | 0.1 (0) | - | - | 820.2 (0.98) | - | - | - | - |
| test_bolus_standard | Field | upper | 44826 | 13.3 (0.03) | 13.2 (0.03) | 1 / 13 / 0 / 0 | 265 (0.59) | 97 (0.22) | 1 | 12.7, 0.45 | (-65.9, 14.4, -13.3) |
| test_bolus_standard | Field | lower | 50042 | 62.2 (0.12) | 62.2 (0.12) | 6 / 56 / 0 / 0 | 830.6 (1.66) | 157.1 (0.31) | 4 | 37.9, 0.45 | (63.6, 4, -54.2) |

### Land: from the traced line to the outer wall, across the mating face

| body | sweep | half | least mm | at | p10 mm | median mm | % of line under 1 mm | % under 2 mm | % enclosed | % off the face |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 3.43 | (43.5, 17.4, -16.6) | 4.4 | 10.2 | 0 | 0 | 0.3 | 0 |
| chin | Field | lower | 3.48 | (28.2, -12.5, -35.4) | 4.4 | 10.1 | 0 | 0 | 0 | 0 |
| ear | Field | upper | 1.81 | (-4.2, -36.9, 8.9) | 2.5 | 4.8 | 0 | 1.9 | 0.4 | 9.2 |
| ear | Field | lower | 1.8 | (-4.2, -36.9, 8.9) | 2.5 | 4.8 | 0 | 1.9 | 0.4 | 9.2 |
| eye | Field | upper | 1.8 | (23.1, -6.1, -10.8) | 2.7 | 5.8 | 0 | 1.1 | 1.1 | 0 |
| eye | Field | lower | 1.8 | (23.1, -6.1, -10.8) | 2.6 | 5.8 | 0 | 1.7 | 0 | 0 |
| larynx_large | Field | upper | 1.98 | (114.4, 4.1, -42.9) | 3 | 11.4 | 0 | 0.2 | 11.8 | 6.8 |
| larynx_large | Field | lower | 1.96 | (114.3, 3.3, -43.5) | 3.1 | 11.4 | 0 | 0.2 | 12.1 | 6.8 |
| larynx_small | Field | upper | 2.57 | (37.1, -26.7, -1.8) | 3.1 | 8.1 | 0 | 0 | 32.4 | 0 |
| larynx_small | Field | lower | 2.55 | (37.1, -26.7, -1.8) | 3.1 | 8.1 | 0 | 0 | 31.8 | 0 |
| nose | Field | upper | 1.79 | (20.6, 9.4, 18.3) | 2 | 2.6 | 0 | 15.4 | 1.2 | 0 |
| nose | Field | lower | 1.8 | (20.6, 9.4, 18.3) | 1.9 | 2.6 | 0 | 17.2 | 0 | 0 |
| scalp | Field | upper | 2.32 | (10.4, 1.6, -59.4) | 3.1 | 6.7 | 0 | 0 | 0.2 | 0 |
| scalp | Field | lower | 2.32 | (10.4, 1.6, -59.4) | 3.1 | 6.8 | 0 | 0 | 1.6 | 0 |
| test_bolus_standard | Field | upper | 1.73 | (-65.1, 12.4, -0) | 3.2 | 9 | 0 | 1 | 1 | 0 |
| test_bolus_standard | Field | lower | 1.75 | (-65.1, 12.4, -0) | 3.3 | 9.2 | 0 | 1 | 0.2 | 0 |

### Thin for its size: each half's thinnest section against its own longest side

| body | sweep | half | half, mm | longest side mm | thinnest section mm | % of the longest side | at | that stretch mm² | half the wall is under mm | % of the longest side | land p10 mm | % of the longest side |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 95.4 × 35.6 × 76.9 | 95.4 | 1.4 | 1.5 | (-1.5, -16, -22.7) | 290 | 14.2 | 14.9 | 4.4 | 4.6 |
| chin | Field | lower | 95.4 × 35.9 × 76.9 | 95.4 | 1.09 | 1.1 | (16.6, 14.9, 27.9) | 670 | 7.57 | 7.9 | 4.4 | 4.6 |
| ear | Field | upper | 13.4 × 77.6 × 84.1 | 84.1 | 2.4 | 2.9 | (-5.8, -36.5, 2.2) | 149 | 6.39 | 7.6 | 2.5 | 3 |
| ear | Field | lower | 17 × 77.6 × 84.1 | 84.1 | 2.04 | 2.4 | (2.8, 33.6, 22.1) | 256 | 3.83 | 4.6 | 2.5 | 3 |
| eye | Field | upper | 50.8 × 16.5 × 63 | 63 | 1.98 | 3.1 | (-22, -2.2, 24) | 113 | 7.06 | 11.2 | 2.7 | 4.2 |
| eye | Field | lower | 50.8 × 16.7 × 63 | 63 | 1.92 | 3.1 | (23.2, -9.3, 7.6) | 87 | 5.29 | 8.4 | 2.6 | 4.1 |
| larynx_large | Field | upper | 232.9 × 80.7 × 114.4 | 232.9 | 2.66 | 1.1 | (-96.4, 35.3, 10.4) | 769 | 14.97 | 6.4 | 3 | 1.3 |
| larynx_large | Field | lower | 232.9 × 80.6 × 114.4 | 232.9 | 2.96 | 1.3 | (-98.4, -10.8, -54) | 1197 | 26.45 | 11.4 | 3.1 | 1.3 |
| larynx_small | Field | upper | 86.7 × 61.1 × 95.6 | 95.6 | 2.33 | 2.4 | (-34.4, -5.9, 4.7) | 497 | 11.67 | 12.2 | 3.1 | 3.3 |
| larynx_small | Field | lower | 86.7 × 52.8 × 95.6 | 95.6 | 2.34 | 2.5 | (33.6, -25.7, -16.2) | 431 | 10.17 | 10.6 | 3.1 | 3.2 |
| nose | Field | upper | 45.2 × 30 × 56.4 | 56.4 | 2.13 | 3.8 | (-13.7, 12.9, 25.6) | 66 | 8.14 | 14.4 | 2 | 3.5 |
| nose | Field | lower | 45.2 × 33 × 56.4 | 56.4 | 1.92 | 3.4 | (4.4, -14.5, -0.3) | 105 | 9 | 16 | 1.9 | 3.4 |
| scalp | Field | upper | 154.8 × 81 × 124.5 | 154.8 | 1.99 | 1.3 | (-6.2, -5.9, 58.9) | 1159 | 5.75 | 3.7 | 3.1 | 2 |
| scalp | Field | lower | 154.8 × 74.8 × 124.5 | 154.8 | 3.46 | 2.2 | (6, -8.7, 57.3) | 656 | 12.12 | 7.8 | 3.1 | 2 |
| test_bolus_standard | Field | upper | 132.4 × 36.5 × 139 | 139 | 2.75 | 2 | (-58.7, 15, 5.9) | 941 | 9.33 | 6.7 | 3.2 | 2.3 |
| test_bolus_standard | Field | lower | 132.4 × 46.4 × 139 | 139 | 2.24 | 1.6 | (-23.9, -22.4, 1.5) | 496 | 8.76 | 6.3 | 3.3 | 2.4 |

### Standing: each half on the mould's two flat ends

| body | sweep | half | stands better on | tips at ° | height ÷ narrowest footprint | height mm | narrowest footprint mm | base: contact mm², tips at °, slenderness | top: contact mm², tips at °, slenderness | centre of mass |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | base | 24.8 | 2.2 | 76.9 | 35.4 | 2556, 24.8, 2.2 | 172, 0, 19.2 | (-0, 6.9, -11.5) |
| chin | Field | lower | top | 30.6 | 2.3 | 76.9 | 34.1 | 91, 0, 8.8 | 2387, 30.6, 2.3 | (1.2, -3, 13.6) |
| ear | Field | upper | top | 7.6 | 7 | 84.1 | 12 | 349, 1.9, 12 | 564, 7.6, 7 | (-3.7, 2.9, 3.4) |
| ear | Field | lower | base | 8.3 | 5.7 | 84.1 | 14.7 | 782, 8.3, 5.7 | 469, 6.1, 6.4 | (4.7, -3.4, -4.4) |
| eye | Field | upper | base | 6.6 | 6.1 | 63 | 10.3 | 272, 6.6, 6.1 | 242, 6.4, 5.7 | (3.1, -0.4, 1.3) |
| eye | Field | lower | top | 8.7 | 4.1 | 63 | 15.3 | 542, 8.7, 4.2 | 518, 8.7, 4.1 | (-0.6, -9.4, 1.2) |
| larynx_large | Field | upper | base | 33.5 | 1.7 | 114.4 | 68.1 | 9240, 33.5, 1.7 | 4690, 27.7, 1.6 | (2, 10.5, -14) |
| larynx_large | Field | lower | top | 31.6 | 1.7 | 114.4 | 69.1 | 2171, 0.4, 3.7 | 6659, 31.6, 1.7 | (0.1, -7.5, 1) |
| larynx_small | Field | upper | base | 15.5 | 3.5 | 95.6 | 27.3 | 1065, 15.5, 3.5 | 860, 7.1, 3.7 | (10.9, 14, -4.7) |
| larynx_small | Field | lower | top | 22.6 | 2.3 | 95.6 | 42.5 | 1403, 20.2, 2.3 | 1526, 22.6, 2.3 | (6.9, -1, 2.8) |
| nose | Field | upper | base | 1 | 5.8 | 56.4 | 9.8 | 247, 1, 5.8 | 145, 0, 7.5 | (0.6, 8.4, -1.2) |
| nose | Field | lower | top | 25.2 | 1.9 | 56.4 | 30.3 | 943, 24.5, 2 | 995, 25.2, 1.9 | (-1.3, -4.5, 0.4) |
| scalp | Field | upper | top | 19.9 | 3 | 124.5 | 41.5 | 2684, 16.2, 2.9 | 3311, 19.9, 3 | (2.5, 5.4, 7.2) |
| scalp | Field | lower | base | 13.9 | 2.1 | 124.5 | 58.6 | 2215, 13.9, 2.1 | 1505, 6.1, 2.5 | (1.3, -12.8, -2.3) |
| test_bolus_standard | Field | upper | base | 3 | 8.6 | 139 | 16.1 | 1327, 3, 8.6 | 1095, 1.9, 9.2 | (-0.2, 5.1, -4.8) |
| test_bolus_standard | Field | lower | top | 15.6 | 3.6 | 139 | 38.3 | 2647, 12.9, 3.9 | 2811, 15.6, 3.6 | (-2.1, -12.2, 1.5) |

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
| chin | Field | upper | 357 | 39 | 90 | 0 (0) | 14.8 (4.2) | 37.4 (10.5) | 14.8 / 0 | 3, 8.1 | (-47.1, 18.1, -12.7) | 2, **19.5** | (-47.2, 18, -10.9) |
| chin | Field | lower | 361 | 14 | 90 | 22.9 (6.3) | 56.7 (15.7) | 73.3 (20.3) | 56.7 / 0 | 6, 31.1 | (-34.7, -2.4, -34.3) | 4, **32.9** | (-34.9, -2.1, -34.3) |
| ear | Field | upper | 284 | 59 | 90 | 0 (0) | 0 (0) | 3.1 (1.1) | 0 / 0 | 0, 0 | - | 1, **3.1** | (-5.1, 38.5, -25.3) |
| ear | Field | lower | 287 | 33 | 90 | 0 (0) | 38.2 (13.3) | 45.6 (15.9) | 38.2 / 0 | 1, 38.2 | (2.8, 34.5, 22.6) | 1, **45.6** | (2.6, 34.9, 19.1) |
| eye | Field | upper | 222 | 24 | 90 | 2 (0.9) | 8.5 (3.9) | 14.5 (6.6) | 8.5 / 0 | 1, 8.5 | (-23.5, -2.6, 21.8) | 1, **14.3** | (-24.2, -3, 18.9) |
| eye | Field | lower | 220 | 56 | 90 | 0 (0) | 0 (0) | 18.2 (8.3) | 0 / 0 | 0, 0 | - | 1, **18.2** | (23.7, -9.3, 6.8) |
| larynx_large | Field | upper | 747 | 22 | 90 | 24.5 (3.3) | 75.5 (10.1) | 111.4 (14.9) | 75.5 / 0 | 2, 74.4 | (-98.3, 34.1, 16) | 3, **91.5** | (-97.3, 34.8, 12.6) |
| larynx_large | Field | lower | 749 | 12 | 90 | 38.7 (5.2) | 58.7 (7.8) | 98.6 (13.2) | 39.7 / 19.1 | 4, 23.7 | (110.5, -1.6, -55.4) | 4, **27.8** | (-48.5, -7.4, 50.1) |
| larynx_small | Field | upper | 385 | 56 | 90 | 0 (0) | 0 (0) | 12.4 (3.2) | 0 / 0 | 0, 0 | - | 4, **3.8** | (-34.3, 6, -19.8) |
| larynx_small | Field | lower | 384 | 27 | 90 | 4.2 (1.1) | 15.6 (4.1) | 25.1 (6.5) | 15.6 / 0 | 3, 9.8 | (-37.8, -8.5, 3.7) | 2, **13.5** | (-38.1, -8.2, 5) |
| nose | Field | upper | 200 | 59 | 90 | 0 (0) | 0 (0) | 5.1 (2.6) | 0 / 0 | 0, 0 | - | 2, **3.0** | (21.6, 12.1, 24.9) |
| nose | Field | lower | 198 | 78 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| scalp | Field | upper | 578 | 58 | 89 | 0 (0) | 0 (0) | 3 (0.5) | 0 / 0 | 0, 0 | - | 1, **2.2** | (-69.5, -24.1, -50.1) |
| scalp | Field | lower | 700 | 43 | 90 | 0 (0) | 2.5 (0.4) | 12.8 (1.8) | 2.5 / 0 | 1, 1.6 | (-76.5, -54.8, -25.7) | 2, **6.7** | (-76.1, -55.3, -24) |
| test_bolus_standard | Field | upper | 506 | 49 | 90 | 0 (0) | 0 (0) | 8 (1.6) | 0 / 0 | 0, 0 | - | 1, **7.5** | (-66.2, 14.4, -13.3) |
| test_bolus_standard | Field | lower | 514 | 46 | 90 | 0 (0) | 0 (0) | 32.9 (6.4) | 0 / 0 | 0, 0 | - | 1, **32.9** | (64, 4, -53.9) |

### Thin end: how thick each half is along the pull where it is thinnest

| body | sweep | half | pull off square ° | a face square to the pull would leave, of the wall | wall mm | thin end: of the wall (mm) | where | mating face's lean there ° | at the top: of the wall (mm; median across the width mm) | at the base: of the wall (mm; median mm) | between the ends: of the wall (mm) | at | the mould's own wall behind the cavity, along the pull: of the wall (mm) | by area: thin end mm² ÷ thick end mm² |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 26.2 | 0.51 | 2 | **0.65** (1.3) | between the ends | 1 | 0.66 (1.3; 1.5) | 4.98 (10; 32.9) | 0.65 (1.3) | (22.4, 2.6, 26.3) | 0.93 (1.9) | top 172 ÷ 2556 = 0.07 |
| chin | Field | lower | 26.2 | 0.51 | 2 | **0.00** (0) | at the base | 33 | 1.61 (3.2; 31) | 0 (0; 1.4) | 0 (0) | (47.1, 2, -38.4) | 0.85 (1.7) | base 91 ÷ 2387 = 0.04 |
| ear | Field | upper | 2.7 | 0.95 | 2 | **0.78** (1.6) | between the ends | -3 | 2.11 (4.2; 10.4) | 1.31 (2.6; 4.2) | 0.78 (1.6) | (-0.8, 37.1, -25.4) | 0.86 (1.7) | base 349 ÷ 564 = 0.62 |
| ear | Field | lower | 2.7 | 0.95 | 2 | **0.00** (0) | at the top | 0 | 0 (0; 4.3) | 1.19 (2.4; 10.8) | 0 (0) | (4.3, 36.9, 41.6) | 0.93 (1.9) | top 469 ÷ 782 = 0.60 |
| eye | Field | upper | 0.3 | 0.99 | 2 | **0.00** (0) | at the top | -2 | 0 (0; 4.5) | 1.37 (2.7; 5.8) | 0 (0) | (-22.7, -0.8, 32.5) | 0.75 (1.5) | top 242 ÷ 272 = 0.89 |
| eye | Field | lower | 0.3 | 0.99 | 2 | **0.30** (0.6) | between the ends | 0 | 2.03 (4.1; 11.7) | 2.71 (5.4; 10.7) | 0.3 (0.6) | (23.2, -6.4, 5.8) | 0.88 (1.8) | top 518 ÷ 542 = 0.96 |
| larynx_large | Field | upper | 21.8 | 0.60 | 2 | **0.00** (0) | at the top | -1 | 0 (0; 23.1) | 8.54 (17.1; 43.3) | 0 (0) | (114.6, 6.4, 49.9) | 0.9 (1.8) | top 4690 ÷ 9240 = 0.51 |
| larynx_large | Field | lower | 21.8 | 0.60 | 2 | **0.00** (0) | at the base | 10 | 4.77 (9.5; 35.4) | 0 (0; 13.2) | 0 (0) | (114.6, 4.3, -64.1) | 0.96 (1.9) | base 2171 ÷ 6659 = 0.33 |
| larynx_small | Field | upper | 3.9 | 0.93 | 2 | **0.00** (0) | at the top | 1 | 0 (0; 8.7) | 0 (0; 12.3) | 0 (0) | (43.6, -5.3, 47.1) | 0.86 (1.7) | top 860 ÷ 1065 = 0.81 |
| larynx_small | Field | lower | 3.9 | 0.93 | 2 | **0.00** (0) | between the ends | 10 | 5.49 (11; 14.6) | 5.61 (11.2; 15.9) | 0 (0) | (42.8, -9, -13.4) | 0.66 (1.3) | base 1403 ÷ 1526 = 0.92 |
| nose | Field | upper | 2.5 | 0.96 | 2 | **0.44** (0.9) | at the top | 1 | 0.44 (0.9; 4) | 1.16 (2.3; 5.7) | 0.44 (0.9) | (-20.7, 1.9, 27.9) | 0.92 (1.8) | top 145 ÷ 247 = 0.59 |
| nose | Field | lower | 2.5 | 0.96 | 2 | 1.48 (3) | between the ends | 1 | 6.72 (13.4; 21.6) | 5.34 (10.7; 22.6) | 1.48 (3) | (21.4, -1.3, 0.4) | 0.87 (1.7) | base 943 ÷ 995 = 0.95 |
| scalp | Field | upper | 4 | 0.93 | 2 | **0.00** (0) | at the top | -2 | 0 (0; 27) | 0 (0; 21.8) | 0 (0) | (75.8, -14.9, 62.5) | 0.98 (2) | base 2684 ÷ 3311 = 0.81 |
| scalp | Field | lower | 4 | 0.93 | 2 | **0.73** (1.5) | between the ends | 3 | 1.31 (2.6; 4.4) | 4.89 (9.8; 11) | 0.73 (1.5) | (-73.6, -19.3, -24.9) | 0.8 (1.6) | top 1505 ÷ 2215 = 0.68 |
| test_bolus_standard | Field | upper | 0.6 | 0.99 | 2 | **0.53** (1.1) | between the ends | 1 | 3.45 (6.9; 7.9) | 3.96 (7.9; 9.4) | 0.53 (1.1) | (-65.5, 0.8, -14.3) | 0.93 (1.9) | top 1095 ÷ 1327 = 0.83 |
| test_bolus_standard | Field | lower | 0.6 | 0.99 | 2 | **0.00** (0) | at the base | - | 0.9 (1.8; 22.8) | 0 (0; 21.8) | 0 (0) | (63.6, -9.9, -70.1) | 0.91 (1.8) | base 2647 ÷ 2811 = 0.94 |

### Curving: the mating face against its line

| body | sweep | height range along the axis: face mm (line mm) | overshoot mm | off flat RMS / max: face mm | line mm | face − line RMS mm | bend ° over 10 mm: face mean / p90 (line's climb) |
|---|---|---|---|---|---|---|---|
| chin | Field | 31.3 (29.8) | 1.5 | 7.4 / 18.7 | 8.8 / 16 | -1.4 | 8.7 / 23.5 (14.7) |
| ear | Field | 7.1 (6.7) | 0.4 | 2 / 4.2 | 1.8 / 4.1 | 0.1 | 3.6 / 7.6 (5.3) |
| eye | Field | 12.1 (12.1) | 0 | 3 / 7.4 | 3.5 / 7 | -0.5 | 13 / 24.9 (15.3) |
| larynx_large | Field | 85.4 (84.9) | 0.5 | 24.2 / 44.4 | 21.4 / 42.1 | 2.8 | 14 / 27.5 (19.1) |
| larynx_small | Field | 44.5 (42.9) | 1.6 | 10.6 / 30.7 | 12.1 / 26.4 | -1.6 | 13.9 / 25.6 (19.8) |
| nose | Field | 14.2 (14.2) | 0 | 3.1 / 9 | 4.1 / 7.5 | -1 | 12.6 / 24.5 (17.8) |
| scalp | Field | 55.6 (54.6) | 0.9 | 13.2 / 32.5 | 17.1 / 33.6 | -4 | 10.5 / 18.5 (7.3) |
| test_bolus_standard | Field | 13 (12.9) | 0.1 | 2.6 / 8.8 | 3.7 / 7.8 | -1.2 | 3.9 / 7.1 (7.4) |

### What the quality measures cost, ms

| body | line and uncut mould | Loft halves | Field halves |
|---|---|---|---|
| chin | 37 | - | 1071 |
| ear | 31 | - | 580 |
| eye | 16 | - | 490 |
| larynx_large | 147 | - | 6046 |
| larynx_small | 45 | - | 1448 |
| nose | 21 | - | 474 |
| scalp | 425 | - | 2792 |
| test_bolus_standard | 75 | - | 1728 |

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Bisector, solid surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|---|
| chin | 392 | - / - | - / - | - / - | - / - | 546 / 206 |
| ear | 336 | - / - | - / - | - / - | - / - | 404 / 188 |
| eye | 175 | - / - | - / - | - / - | - / - | 240 / 108 |
| larynx_large | 4901 | - / - | - / - | - / - | - / - | 1959 / 1680 |
| larynx_small | 1236 | - / - | - / - | - / - | - / - | 588 / 439 |
| nose | 153 | - / - | - / - | - / - | - / - | 150 / 110 |
| scalp | 1346 | - / - | - / - | - / - | - / - | 1752 / 487 |
| test_bolus_standard | 1700 | - / - | - / - | - / - | - / - | 1166 / 420 |
