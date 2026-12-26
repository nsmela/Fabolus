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
| chin | Field | 27 (28) | 36.2 (52.8) | 79.2 (83.4) | 5.3 (20.7) | line climb 140.8, neither 45.1 |
| ear | Field | 4.3 (6.9) | 9.3 (21.2) | 38.7 (38.7) | 0 (0) |  |
| eye | Field | 12.5 (11.6) | 23.9 (23.7) | 59.9 (65.4) | 1.1 (0.6) | line climb 6.4, neither 7.5 |
| larynx_large | Field | 33.6 (28.8) | 68.4 (68.7) | 87.6 (87.6) | 31.9 (30) | line climb 2796.2, neither 1843.4 |
| larynx_small | Field | 27.4 (31) | 49.9 (64.6) | 76.6 (79.3) | 15.7 (26.9) | line climb 462.7, neither 261.2 |
| nose | Field | 11.7 (18.2) | 27.3 (52.4) | 44.8 (61.6) | 0 (20.5) |  |
| scalp | Field | 28.2 (30.5) | 43.1 (64.5) | 64.3 (80.4) | 8.9 (25.8) | line climb 373.3, neither 29 |
| test_bolus_standard | Field | 6.1 (14.4) | 12.3 (31.3) | 29.4 (47.7) | 0 (0) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Field | 0.2 / 20.1 / 54.1 | 0.3 / 28.8 / 67.1 |
| ear | Field | 0.4 / 11.7 / 30.8 | 0.3 / 10.6 / 42.7 |
| eye | Field | 1.2 / 15.3 / 49.2 | 1.4 / 21.2 / 44.9 |
| larynx_large | Field | 1.2 / 37.2 / 119.3 | 1.1 / 34.4 / 138.4 |
| larynx_small | Field | 1.2 / 23.5 / 70 | 1.5 / 37.8 / 95.3 |
| nose | Field | 0.9 / 11.2 / 21.5 | 1.1 / 11.2 / 21.5 |
| scalp | Field | 0.7 / 15.2 / 51 | 0.8 / 19.5 / 57.4 |
| test_bolus_standard | Field | 0.3 / 7.1 / 13.7 | 0.3 / 6 / 19.9 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | 2 (56.2 / 43.6) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.2 / 43.6 |
| ear | Field | 2 (56 / 43.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56 / 43.8 |
| eye | Field | 2 (53.2 / 46.5) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.2 / 46.5 |
| larynx_large | Field | 2 (56.9 / 43) | 2 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.9 / 43 |
| larynx_small | Field | 2 (53 / 46.8) | 4 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53 / 46.8 |
| nose | Field | 2 (55.9 / 44) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55.9 / 44 |
| scalp | Field | 2 (62.4 / 37.5) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 62.4 / 37.5 |
| test_bolus_standard | Field | 2 (52.7 / 47.2) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.7 / 47.2 |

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
| chin | Field | 2 / 2 (2.1%) rebuilt | **1.1** (1.03) | 4.6; 4.4 / 9.7 (0) | 25 (2.2) | **0.24**, 3.8 | 0.28, 2.1 | **54** | **0.11**, 0.17 | **1391** (708, 0.26) | 0 | 11; **77** (22); 63 | **0.62** (1.2) / **0.00** (0); 26 | **8.8**; 1.5, -1.5 | thin for its size, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line |
| ear | Field | 2 / 2 (2.4%) rebuilt | **2.4** (2.04) | **3.0**; 2.5 / 4.8 (1.9) | **8** (7) | **0.25**, **7.3** | 0.31, 0.9 | 0 | 0.05, 0.10 | **105** (99, 0.33) | 0 | 33; **45** (16); 38 | **0.78** (1.6) / **0.00** (0); 3 | 1.8; 0.4, 0.1 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end |
| eye | Field | 2 / 2 (3.2%) rebuilt | **3.1** (1.93) | 4.1; 2.6 / 5.9 (1.7) | **7** (6.1) | **0.29**, **5.2** | 0.35, 1.2 | 5 | 0.09, 0.13 | **213** (71, 0.35) | 0 | 53; **18** (8); 0 | **0.00** (0) / **0.27** (0.5); 0 | 3.5; 0.0, -0.5 | thin for its size, would tip, noisy line, thin flap, knife edge, thin end |
| larynx_large | Field | 2 / 2 (0.9%) rebuilt | **1.1** (2.57) | **1.3**; 3.0 / 11.2 (0.2) | 32 (1.7) | **0.28**, **6.2** | 0.34, **6.2** | 8 | **0.16**, **0.32** | **1788** (491, 0.28) | 0 | 22; **117** (16); 78 | **0.00** (0) / **0.00** (0); 22 | **21.4**; 0.5, **2.8** | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line, curved face |
| larynx_small | Field | 2 / 2 (2.1%) rebuilt | **2.4** (2.33) | **3.2**; 3.1 / 8.1 (0) | 15 (3.5) | **0.28**, **8.2** | 0.30, 2.3 | **11** | **0.15**, **0.20** | **488** (171, 0.46) | 0 | 28; **26** (7); 16 | **0.00** (0) / **0.00** (0); 4 | **12.1**; 1.6, -1.6 | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line |
| nose | Field | 2 / 2 (3.5%) rebuilt | **3.4** (1.92) | **3.4**; 1.9 / 2.6 (17.2) | **1** (5.8) | **0.24**, **6.5** | 0.25, 0.4 | 0 | 0.04, 0.04 | 17 (8, 0.57) | 0 | 58; **5** (3); 0 | **0.44** (0.9) / 1.48 (3); 3 | 4.1; 0.0, -1.0 | thin for its size, narrow land, would tip, noisy line, knife edge, thin end |
| scalp | Field | 2 / 2 (1.3%) rebuilt | **1.3** (1.98) | **2.0**; 3.0 / 6.5 (0) | 14 (2.1) | 0.12, 0.4 | 0.13, 1.3 | **36** | 0.08, 0.13 | **1128** (1002, 0.21) | 0 | 44; **14** (2); 2 | **0.00** (0) / **0.73** (1.5); 4 | **17.1**; 0.9, -4.0 | thin for its size, narrow land, sharp lip, thin flap, knife edge, thin end, curved line |
| test_bolus_standard | Field | 2 / 2 (1.4%) rebuilt | **1.6** (2.24) | **2.3**; 3.2 / 9.1 (1) | **3** (8.6) | 0.17, 3.2 | 0.16, 0.3 | 0 | 0.03, 0.05 | **74** (38, 0.45) | 0 | 46; **33** (6); 0 | **0.53** (1.1) / **0.00** (0); 1 | 3.7; 0.1, -1.1 | thin for its size, narrow land, would tip, thin flap, knife edge, thin end |

## Height field: where the body is really parted

Every other sweep's flange starts at the traced line, so it parts the body on it. A height field parts the body
where its surface meets the skin, which is the traced line only where the surface was held to it. The rim wall
is the strip between the rim's two creases, about a millimetre wide; the traced line's own figure beside it is
what the test makes of a line known to be in the wall.

| body | slope limit ° | held to the line (within mm) | cell mm | parted along mm (traced mm) | off the traced line: mean / p90 / max mm | % of its length past 1 mm | % past 3 mm | % outside the rim wall (the traced line by the same test) |
|---|---|---|---|---|---|---|---|---|
| chin | 90 | yes (its range in a cell) | 1 | 304 (291) | 0.11 / 0.25 / 2.1 | 2.7 | 0 | 8.5 (4.5) |
| ear | 90 | yes (its range in a cell) | 1 | 265 (260) | 0.06 / 0.18 / 0.9 | 0 | 0 | 14.9 (8.9) |
| eye | 90 | yes (its range in a cell) | 1 | 178 (174) | 0.08 / 0.16 / 1.1 | 0.3 | 0 | 17.6 (14.6) |
| larynx_large | 90 | yes (its range in a cell) | 1 | 1036 (964) | 0.71 / 2.91 / 6.2 | 19.9 | 9.9 | 5 (3.4) |
| larynx_small | 90 | yes (its range in a cell) | 1 | 517 (489) | 0.22 / 0.88 / 2.2 | 7 | 0 | 60.7 (57.5) |
| nose | 90 | yes (its range in a cell) | 1 | 170 (169) | 0.05 / 0.13 / 0.5 | 0 | 0 | 6.2 (6) |
| scalp | 90 | yes (its range in a cell) | 1 | 504 (500) | 0.03 / 0.05 / 1.4 | 0.5 | 0 | 11.4 (11.1) |
| test_bolus_standard | 90 | yes (its range in a cell) | 1 | 413 (413) | 0.02 / 0.05 / 0.4 | 0 | 0 | 14.7 (14.5) |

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
| larynx_large | Field | 44343 | 2288 / 1734 | 9.1 | 3210 | 7.2 | 659 (1.5), 250 (0.6) |
| larynx_small | Field | 13617 | 691 / 174 | 6.4 | 520 | 3.8 | 18 (0.1), 5 (0) |
| nose | Field | 5950 | 35 / 105 | 2.4 | 38 | 0.6 | 4 (0.1), 0 (0) |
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
| chin | Field | upper | 309 (1) | 1 (3) | 0.273 / 0.66 / 1.38 | 5.8 | 304 | 0.17 / 2.1 | (-44.7, 17.2, -20.5) | 24 / 150 | 15 / 19 |
| chin | Field | lower | 305 (1) | 2 (6) | 0.276 / 0.67 / 1.37 | 6.2 | 300 | 0.19 / 2.1 | (-44.8, 17.2, -20.5) | 20 / 29 | 54 / 67 |
| ear | Field | upper | 223 (5) | 12 (19) | 0.283 / 0.57 / 1.14 | 11.2 | 393 | 0.1 / 0.9 | (-2.4, 37, -10.7) | 78 / 98 | 0 / 0 |
| ear | Field | lower | 236 (3) | 2 (4) | 0.308 / 0.66 / 1.14 | 11 | 433 | 0.1 / 0.8 | (-2.3, 37, -11) | 68 / 86 | 0 / 0 |
| eye | Field | upper | 176 (2) | 3 (5) | 0.348 / 0.79 / 1.31 | 8.5 | 280 | 0.13 / 1.2 | (-15.3, -2.8, 18.2) | 65 / 105 | 5 / 7 |
| eye | Field | lower | 175 (1) | 0 (0) | 0.334 / 0.73 / 1.07 | 9.2 | 292 | 0.12 / 1.1 | (8.9, -1.9, 29.3) | 56 / 81 | 0 / 4 |
| larynx_large | Field | upper | 1034 (8) | 10 (6) | 0.333 / 0.63 / 1.44 | 10.2 | 422 | 0.72 / 6.2 | (46.3, -28.4, 40.1) | 34 / 86 | 8 / 21 |
| larynx_large | Field | lower | 1029 (8) | 12 (11) | 0.338 / 0.64 / 1.36 | 10 | 410 | 0.73 / 6.2 | (46.3, -28.6, 40.1) | 48 / 100 | 2 / 8 |
| larynx_small | Field | upper | 501 (7) | 3 (1) | 0.302 / 0.56 / 1.39 | 10.8 | 365 | 0.26 / 2.3 | (-30.8, -3, 6.6) | 26 / 85 | 11 / 16 |
| larynx_small | Field | lower | 503 (10) | 10 (9) | 0.295 / 0.55 / 1.38 | 10.5 | 365 | 0.25 / 2.2 | (-34.6, -6.7, 15.8) | 51 / 111 | 3 / 7 |
| nose | Field | upper | 148 (4) | 8 (17) | 0.240 / 0.48 / 0.74 | 6.8 | 181 | 0.07 / 0.4 | (-3.4, 9.3, -22.8) | 81 / 97 | 0 / 0 |
| nose | Field | lower | 168 (2) | 1 (0) | 0.246 / 0.48 / 0.74 | 7.8 | 197 | 0.08 / 0.4 | (-2.9, 9.3, -23) | 71 / 88 | 0 / 0 |
| scalp | Field | upper | 500 (1) | 3 (8) | 0.129 / 0.14 / 1.16 | 0.4 | 102 | 0.09 / 1.3 | (74.4, -54.6, -25.4) | 25 / 33 | 36 / 71 |
| scalp | Field | lower | 547 (10) | 14 (30) | 0.119 / 0.16 / 1.22 | 1.8 | 345 | 0.07 / 1.2 | (74.4, -54.8, -24.8) | 126 / 150 | 0 / 0 |
| test_bolus_standard | Field | upper | 393 (4) | 3 (11) | 0.160 / 0.34 / 0.63 | 4.8 | 190 | 0.06 / 0.3 | (-54.7, 10, -33.6) | 77 / 97 | 0 / 0 |
| test_bolus_standard | Field | lower | 392 (4) | 3 (9) | 0.157 / 0.31 / 0.6 | 4.3 | 188 | 0.06 / 0.2 | (-54.9, 10.1, -33.2) | 73 / 87 | 0 / 1 |

### Mating face roughness

| body | sweep | half | mating face mm² | RMS / p99 / max mm | along the axis: RMS / p99 mm | roughest 2 mm patch RMS mm | at | % not measured |
|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 3551 | 0.026 / 0.11 / 0.47 | 0.039 / 0.16 | 0.17 | (-24.3, -14.9, -28.3) | 0 |
| chin | Field | lower | 3517 | 0.025 / 0.11 / 0.48 | 0.038 / 0.16 | 0.16 | (-24.3, -14.7, -28.2) | 0 |
| ear | Field | upper | 1567 | 0.013 / 0.05 / 0.3 | 0.013 / 0.05 | 0.1 | (1.4, 30.5, 6) | 0 |
| ear | Field | lower | 1560 | 0.012 / 0.05 / 0.29 | 0.012 / 0.05 | 0.09 | (1.5, 30.4, 5.6) | 0 |
| eye | Field | upper | 1298 | 0.020 / 0.09 / 0.3 | 0.022 / 0.1 | 0.12 | (11.9, 2.2, -22.7) | 0 |
| eye | Field | lower | 1297 | 0.020 / 0.08 / 0.33 | 0.022 / 0.09 | 0.13 | (11.8, 2.1, -22.6) | 0 |
| larynx_large | Field | upper | 14572 | 0.036 / 0.16 / 1.02 | 0.155 / 0.63 | 0.32 | (-97.7, 33.2, -6.6) | 0 |
| larynx_large | Field | lower | 14591 | 0.036 / 0.16 / 0.84 | 0.155 / 0.63 | 0.31 | (-48.4, -18.8, 45.5) | 0 |
| larynx_small | Field | upper | 4589 | 0.032 / 0.15 / 0.5 | 0.047 / 0.22 | 0.2 | (32.1, -13.9, -29) | 0 |
| larynx_small | Field | lower | 4606 | 0.032 / 0.15 / 0.56 | 0.048 / 0.22 | 0.2 | (34.3, -25.2, -19) | 0 |
| nose | Field | upper | 725 | 0.010 / 0.04 / 0.12 | 0.011 / 0.04 | 0.03 | (20.3, 6.6, -15.4) | 0 |
| nose | Field | lower | 725 | 0.010 / 0.04 / 0.15 | 0.011 / 0.04 | 0.04 | (20, 6.8, -16) | 0 |
| scalp | Field | upper | 4484 | 0.018 / 0.08 / 0.3 | 0.024 / 0.11 | 0.13 | (73.7, -54, -25.9) | 0 |
| scalp | Field | lower | 4549 | 0.019 / 0.08 / 0.37 | 0.024 / 0.11 | 0.11 | (74.2, -54.4, -25.8) | 0 |
| test_bolus_standard | Field | upper | 5658 | 0.006 / 0.03 / 0.14 | 0.006 / 0.03 | 0.05 | (25.3, 0.2, -53.4) | 0 |
| test_bolus_standard | Field | lower | 5652 | 0.006 / 0.03 / 0.14 | 0.006 / 0.03 | 0.05 | (25.4, 0.1, -53.1) | 0 |

### Thin parts

The uncut mould's own row comes first for each body: what was thin before the split.

| body | sweep | half | skin mm² | under 1 mm: mm² (%) | of it made by the cut: mm² (%) | that against cavity / outer wall / channel / more mating face mm² | under 2 mm: mm² (%) | of it made by the cut: mm² (%) | patches the cut made | largest: mm², median mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | uncut mould | - | 36558 | 6.9 (0.02) | - | - | 731.2 (2) | - | - | - | - |
| chin | Field | upper | 20306 | 360.3 (1.77) | 360.3 (1.77) | 226 / 135 / 0 / 0 | 2707.6 (13.33) | 2678.9 (13.19) | 4 | 225.5, 0.24 | (2.2, -16.1, -22.5) |
| chin | Field | lower | 23221 | 1039 (4.47) | 1030.7 (4.44) | 750 / 278 / 2 / 0 | 3188.1 (13.73) | 2765.7 (11.91) | 4 | 707.5, 0.26 | (-15.5, 15.2, 26.8) |
| ear | uncut mould | - | 27767 | 0.4 (0) | - | - | 492.9 (1.78) | - | - | - | - |
| ear | Field | upper | 15338 | 1.2 (0.01) | 0.8 (0.01) | 0 / 1 / 0 / 0 | 151.2 (0.99) | 20.1 (0.13) | 0 | - | - |
| ear | Field | lower | 15500 | 103.9 (0.67) | 103.9 (0.67) | 4 / 100 / 0 / 0 | 615.8 (3.97) | 264.7 (1.71) | 2 | 99.3, 0.33 | (2.9, 34.2, 24.8) |
| eye | uncut mould | - | 14386 | 0.1 (0) | - | - | 384.6 (2.67) | - | - | - | - |
| eye | Field | upper | 8164 | 118 (1.45) | 118 (1.45) | 71 / 47 / 0 / 0 | 390.2 (4.78) | 311.2 (3.81) | 3 | 71.4, 0.35 | (16.9, -4, -18.1) |
| eye | Field | lower | 8770 | 95.4 (1.09) | 95.4 (1.09) | 32 / 38 / 25 / 0 | 485.1 (5.53) | 178.6 (2.04) | 7 | 38.1, 0.47 | (23.6, -9.3, 7.3) |
| larynx_large | uncut mould | - | 135440 | 1.9 (0) | - | - | 264.3 (0.2) | - | - | - | - |
| larynx_large | Field | upper | 83969 | 1026.1 (1.22) | 1024.1 (1.22) | 695 / 304 / 25 / 0 | 2232.4 (2.66) | 2134.3 (2.54) | 31 | 490.7, 0.28 | (8.5, -29.3, -9.5) |
| larynx_large | Field | lower | 80439 | 763.6 (0.95) | 763.6 (0.95) | 208 / 507 / 46 / 2 | 2017.4 (2.51) | 1915.8 (2.38) | 27 | 250.1, 0.52 | (106.1, -2.7, -56.9) |
| larynx_small | uncut mould | - | 43973 | 21.3 (0.05) | - | - | 281.4 (0.64) | - | - | - | - |
| larynx_small | Field | upper | 26313 | 316.1 (1.2) | 307.4 (1.17) | 295 / 12 / 0 / 0 | 793.1 (3.01) | 565.2 (2.15) | 11 | 171.2, 0.46 | (-32.9, -4.9, 6) |
| larynx_small | Field | lower | 26765 | 189.2 (0.71) | 180.2 (0.67) | 79 / 87 / 14 / 0 | 682 (2.55) | 607.9 (2.27) | 11 | 57, 0.42 | (-37.7, -8.5, 3.7) |
| nose | uncut mould | - | 15813 | 0.2 (0) | - | - | 750.3 (4.74) | - | - | - | - |
| nose | Field | upper | 7333 | 11.9 (0.16) | 11.9 (0.16) | 0 / 12 / 0 / 0 | 146.3 (2) | 50.6 (0.69) | 2 | 8.1, 0.57 | (-21.4, 7.3, 22.8) |
| nose | Field | lower | 9894 | 5.4 (0.05) | 5.2 (0.05) | 5 / 0 / 0 / 0 | 585.7 (5.92) | 6 (0.06) | 1 | 4.3, 0.31 | (-18, 6.6, 15.2) |
| scalp | uncut mould | - | 108040 | 0.5 (0) | - | - | 1800.8 (1.67) | - | - | - | - |
| scalp | Field | upper | 58433 | 1093.7 (1.87) | 1093.2 (1.87) | 1025 / 68 / 0 / 0 | 3524.2 (6.03) | 1484.3 (2.54) | 15 | 1001.7, 0.21 | (-6.2, -5.9, 58.9) |
| scalp | Field | lower | 58519 | 34.7 (0.06) | 34.7 (0.06) | 0 / 35 / 0 / 0 | 93 (0.16) | 55.7 (0.1) | 2 | 23.9, 0.39 | (-76, -55.3, -23.2) |
| test_bolus_standard | uncut mould | - | 83661 | 0.1 (0) | - | - | 820.2 (0.98) | - | - | - | - |
| test_bolus_standard | Field | upper | 44830 | 12.4 (0.03) | 12.2 (0.03) | 0 / 12 / 0 / 0 | 263.8 (0.59) | 95.7 (0.21) | 1 | 12.2, 0.45 | (-65.9, 14.4, -13.3) |
| test_bolus_standard | Field | lower | 50043 | 61.6 (0.12) | 61.6 (0.12) | 6 / 56 / 0 / 0 | 829.7 (1.66) | 156.5 (0.31) | 4 | 37.5, 0.45 | (63.6, 4, -54.2) |

### Land: from the traced line to the outer wall, across the mating face

| body | sweep | half | least mm | at | p10 mm | median mm | % of line under 1 mm | % under 2 mm | % enclosed | % off the face |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 3.42 | (28.2, -12.5, -35.4) | 4.4 | 9.7 | 0 | 0 | 0 | 0 |
| chin | Field | lower | 3.43 | (28.2, -12.5, -35.4) | 4.4 | 9.7 | 0 | 0 | 0 | 0 |
| ear | Field | upper | 1.81 | (-4.2, -36.9, 8.9) | 2.5 | 4.8 | 0 | 1.9 | 0.4 | 9.2 |
| ear | Field | lower | 1.8 | (-4.2, -36.9, 8.9) | 2.5 | 4.8 | 0 | 1.9 | 0.4 | 9.2 |
| eye | Field | upper | 1.81 | (23.1, -6.1, -10.8) | 2.6 | 5.9 | 0 | 1.7 | 0.6 | 0 |
| eye | Field | lower | 1.81 | (23.1, -6.1, -10.8) | 2.6 | 5.9 | 0 | 1.7 | 0 | 0 |
| larynx_large | Field | upper | 1.97 | (114.4, 4, -43) | 3 | 11.2 | 0 | 0.1 | 12.3 | 8.2 |
| larynx_large | Field | lower | 1.96 | (114.4, 4, -43) | 3 | 11.3 | 0 | 0.2 | 11.8 | 8 |
| larynx_small | Field | upper | 2.57 | (37.1, -26.7, -1.8) | 3.1 | 8.1 | 0 | 0 | 32.2 | 0 |
| larynx_small | Field | lower | 2.55 | (37.1, -26.7, -1.8) | 3.1 | 8.1 | 0 | 0 | 32.2 | 0 |
| nose | Field | upper | 1.79 | (20.6, 9.4, 18.3) | 2 | 2.6 | 0 | 15.4 | 1.2 | 0 |
| nose | Field | lower | 1.8 | (20.6, 9.4, 18.3) | 1.9 | 2.6 | 0 | 17.2 | 0.6 | 0 |
| scalp | Field | upper | 2.32 | (10.4, 1.6, -59.4) | 3 | 6.5 | 0 | 0 | 0.2 | 0 |
| scalp | Field | lower | 2.32 | (10.4, 1.6, -59.4) | 3.1 | 6.5 | 0 | 0 | 1.2 | 0 |
| test_bolus_standard | Field | upper | 1.73 | (-65.1, 12.4, -0) | 3.2 | 9.1 | 0 | 1 | 0.2 | 0 |
| test_bolus_standard | Field | lower | 1.75 | (-65.1, 12.4, -0) | 3.3 | 9.2 | 0 | 1 | 0.5 | 0 |

### Thin for its size: each half's thinnest section against its own longest side

| body | sweep | half | half, mm | longest side mm | thinnest section mm | % of the longest side | at | that stretch mm² | half the wall is under mm | % of the longest side | land p10 mm | % of the longest side |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 95.4 × 35.6 × 76.9 | 95.4 | 1.41 | 1.5 | (0.2, -16.1, -22.4) | 272 | 14.4 | 15.1 | 4.4 | 4.6 |
| chin | Field | lower | 95.4 × 35.9 × 76.9 | 95.4 | 1.03 | 1.1 | (-15.5, 15.2, 26.8) | 721 | 7.57 | 7.9 | 4.4 | 4.6 |
| ear | Field | upper | 13.4 × 77.6 × 84.1 | 84.1 | 2.4 | 2.9 | (-5.8, -36.5, 2.2) | 149 | 6.4 | 7.6 | 2.5 | 3 |
| ear | Field | lower | 17 × 77.6 × 84.1 | 84.1 | 2.04 | 2.4 | (2.8, 33.6, 22.1) | 258 | 3.83 | 4.6 | 2.5 | 3 |
| eye | Field | upper | 50.8 × 16.5 × 63 | 63 | 1.98 | 3.1 | (-22, -2.3, 24) | 111 | 7.08 | 11.2 | 2.6 | 4.1 |
| eye | Field | lower | 50.8 × 16.8 × 63 | 63 | 1.93 | 3.1 | (22.8, -9.4, 6.9) | 83 | 5.27 | 8.4 | 2.6 | 4.1 |
| larynx_large | Field | upper | 232.9 × 80.7 × 114.4 | 232.9 | 2.57 | 1.1 | (-3, -28.2, -4) | 1366 | 15.05 | 6.5 | 3 | 1.3 |
| larynx_large | Field | lower | 232.9 × 80.6 × 114.4 | 232.9 | 2.9 | 1.2 | (98.2, -4.3, -54.1) | 1174 | 26.55 | 11.4 | 3 | 1.3 |
| larynx_small | Field | upper | 86.7 × 61.1 × 95.6 | 95.6 | 2.33 | 2.4 | (-34.4, -5.9, 4.7) | 481 | 11.68 | 12.2 | 3.1 | 3.3 |
| larynx_small | Field | lower | 86.7 × 52.9 × 95.6 | 95.6 | 2.34 | 2.4 | (33.6, -25.7, -16.2) | 427 | 10.19 | 10.6 | 3.1 | 3.2 |
| nose | Field | upper | 45.2 × 30 × 56.4 | 56.4 | 2.13 | 3.8 | (-13.7, 12.9, 25.6) | 66 | 8.18 | 14.5 | 2 | 3.5 |
| nose | Field | lower | 45.2 × 33 × 56.4 | 56.4 | 1.92 | 3.4 | (4.4, -14.5, -0.3) | 105 | 9 | 16 | 1.9 | 3.4 |
| scalp | Field | upper | 154.8 × 81 × 124.5 | 154.8 | 1.98 | 1.3 | (-7.2, -6, 58.8) | 1470 | 5.67 | 3.7 | 3 | 2 |
| scalp | Field | lower | 154.8 × 74.8 × 124.5 | 154.8 | 3.46 | 2.2 | (6, -8.7, 57.3) | 647 | 12.19 | 7.9 | 3.1 | 2 |
| test_bolus_standard | Field | upper | 132.4 × 36.5 × 139 | 139 | 2.75 | 2 | (-58.7, 15, 5.9) | 940 | 9.34 | 6.7 | 3.2 | 2.3 |
| test_bolus_standard | Field | lower | 132.4 × 46.4 × 139 | 139 | 2.24 | 1.6 | (-23.9, -22.4, 1.5) | 496 | 8.77 | 6.3 | 3.3 | 2.4 |

### Standing: each half on the mould's two flat ends

| body | sweep | half | stands better on | tips at ° | height ÷ narrowest footprint | height mm | narrowest footprint mm | base: contact mm², tips at °, slenderness | top: contact mm², tips at °, slenderness | centre of mass |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | base | 24.8 | 2.2 | 76.9 | 35.4 | 2557, 24.8, 2.2 | 172, 0, 19.2 | (-0, 6.8, -11.5) |
| chin | Field | lower | top | 30.7 | 2.3 | 76.9 | 34.1 | 90, 0, 10.8 | 2387, 30.7, 2.3 | (1.2, -3, 13.8) |
| ear | Field | upper | top | 7.6 | 7 | 84.1 | 12 | 350, 1.8, 12 | 565, 7.6, 7 | (-3.7, 2.9, 3.4) |
| ear | Field | lower | base | 8.3 | 5.7 | 84.1 | 14.7 | 782, 8.3, 5.7 | 468, 6.1, 6.4 | (4.7, -3.4, -4.4) |
| eye | Field | upper | base | 6.6 | 6.1 | 63 | 10.3 | 271, 6.6, 6.1 | 243, 6.4, 5.6 | (3.1, -0.4, 1.4) |
| eye | Field | lower | top | 8.7 | 4.1 | 63 | 15.3 | 543, 8.7, 4.2 | 517, 8.7, 4.1 | (-0.6, -9.4, 1.2) |
| larynx_large | Field | upper | base | 32.8 | 1.7 | 114.4 | 67.4 | 9115, 32.8, 1.7 | 4681, 27.6, 1.6 | (2.1, 10.5, -14) |
| larynx_large | Field | lower | top | 31.6 | 1.7 | 114.4 | 69.1 | 2295, 0.5, 3.7 | 6668, 31.6, 1.7 | (0.1, -7.5, 1) |
| larynx_small | Field | upper | base | 15.4 | 3.5 | 95.6 | 27.2 | 1057, 15.4, 3.5 | 861, 7.1, 3.7 | (10.9, 14, -4.7) |
| larynx_small | Field | lower | top | 22.6 | 2.3 | 95.6 | 42.5 | 1412, 20.3, 2.3 | 1526, 22.6, 2.3 | (6.9, -1, 2.8) |
| nose | Field | upper | base | 1 | 5.8 | 56.4 | 9.7 | 246, 1, 5.8 | 145, 0, 7.5 | (0.6, 8.4, -1.2) |
| nose | Field | lower | top | 25.2 | 1.9 | 56.4 | 30.3 | 943, 24.5, 2 | 995, 25.2, 1.9 | (-1.3, -4.5, 0.4) |
| scalp | Field | upper | top | 19.7 | 3 | 124.5 | 41.4 | 2644, 16, 2.9 | 3304, 19.7, 3 | (2.5, 5.7, 7.4) |
| scalp | Field | lower | base | 14 | 2.1 | 124.5 | 58.6 | 2255, 14, 2.1 | 1512, 6.1, 2.5 | (1.3, -12.9, -2.3) |
| test_bolus_standard | Field | upper | base | 3 | 8.6 | 139 | 16.1 | 1328, 3, 8.6 | 1096, 1.9, 9.2 | (-0.2, 5.1, -4.8) |
| test_bolus_standard | Field | lower | top | 15.6 | 3.6 | 139 | 38.3 | 2646, 12.9, 3.9 | 2810, 15.6, 3.6 | (-2.1, -12.2, 1.5) |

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
| chin | Field | upper | 364 | 39 | 90 | 0 (0) | 14.8 (4.1) | 37 (10.2) | 14.8 / 0 | 3, 8.2 | (-47.1, 18.1, -12.8) | 2, **19.5** | (-47.2, 18, -10.9) |
| chin | Field | lower | 359 | 11 | 90 | 19.8 (5.5) | 62.8 (17.5) | 77.3 (21.6) | 62.8 / 0 | 5, 37.3 | (-33.4, -4.2, -34.1) | 2, **45.9** | (-36.2, -0.5, -33.5) |
| ear | Field | upper | 279 | 59 | 90 | 0 (0) | 0 (0) | 3.1 (1.1) | 0 / 0 | 0, 0 | - | 1, **3.1** | (-5.1, 38.5, -25.3) |
| ear | Field | lower | 287 | 33 | 90 | 0 (0) | 38.2 (13.3) | 45.2 (15.8) | 38.2 / 0 | 1, 38.2 | (2.8, 34.5, 22.6) | 1, **45.2** | (2.6, 34.9, 19.5) |
| eye | Field | upper | 226 | 24 | 90 | 2.1 (0.9) | 8.4 (3.7) | 14.2 (6.3) | 8.4 / 0 | 1, 8.4 | (-23.5, -2.6, 21.7) | 1, **14.2** | (-24.3, -3.1, 19.3) |
| eye | Field | lower | 220 | 53 | 90 | 0 (0) | 0 (0) | 18.3 (8.3) | 0 / 0 | 0, 0 | - | 1, **18.3** | (23.6, -9.4, 6.8) |
| larynx_large | Field | upper | 751 | 22 | 90 | 25 (3.3) | 77.8 (10.4) | 116.5 (15.5) | 77.8 / 0 | 2, 75.7 | (-98.3, 34.1, 15.9) | 4, **92.5** | (-97.3, 34.8, 12.5) |
| larynx_large | Field | lower | 744 | 12 | 90 | 31.3 (4.2) | 64.2 (8.6) | 98.3 (13.2) | 39.5 / 24.7 | 4, 23.5 | (110.5, -1.6, -55.3) | 5, **28.0** | (-48.6, -7.9, 50.1) |
| larynx_small | Field | upper | 384 | 54 | 90 | 0 (0) | 0 (0) | 13.3 (3.5) | 0 / 0 | 0, 0 | - | 2, **11.0** | (-35.7, 4.3, -17) |
| larynx_small | Field | lower | 384 | 28 | 90 | 3.8 (1) | 15.7 (4.1) | 26 (6.8) | 15.7 / 0 | 3, 9.8 | (-37.8, -8.5, 3.7) | 2, **14.4** | (-38, -8.3, 4.6) |
| nose | Field | upper | 199 | 58 | 90 | 0 (0) | 0 (0) | 4.9 (2.5) | 0 / 0 | 0, 0 | - | 2, **3.8** | (21.6, 12.2, 25.3) |
| nose | Field | lower | 197 | 78 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| scalp | Field | upper | 583 | 58 | 89 | 0 (0) | 0 (0) | 25.2 (4.3) | 0 / 0 | 0, 0 | - | 11, **5.6** | (-70.1, -25.5, -47.2) |
| scalp | Field | lower | 699 | 44 | 90 | 0 (0) | 1.5 (0.2) | 13.5 (1.9) | 1.5 / 0 | 0, 0 | - | 2, **6.9** | (-76.1, -55.3, -24) |
| test_bolus_standard | Field | upper | 507 | 49 | 90 | 0 (0) | 0 (0) | 7.7 (1.5) | 0 / 0 | 0, 0 | - | 1, **7.7** | (-66.2, 14.4, -13.8) |
| test_bolus_standard | Field | lower | 516 | 46 | 90 | 0 (0) | 0 (0) | 32.8 (6.4) | 0 / 0 | 0, 0 | - | 1, **32.8** | (64, 4, -53.9) |

### Thin end: how thick each half is along the pull where it is thinnest

| body | sweep | half | pull off square ° | a face square to the pull would leave, of the wall | wall mm | thin end: of the wall (mm) | where | mating face's lean there ° | at the top: of the wall (mm; median across the width mm) | at the base: of the wall (mm; median mm) | between the ends: of the wall (mm) | at | the mould's own wall behind the cavity, along the pull: of the wall (mm) | by area: thin end mm² ÷ thick end mm² |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 26.1 | 0.51 | 2 | **0.62** (1.2) | between the ends | 0 | 0.66 (1.3; 1.5) | 4.65 (9.3; 32.9) | 0.62 (1.2) | (-44.4, 1, -17.7) | 0.92 (1.8) | top 172 ÷ 2557 = 0.07 |
| chin | Field | lower | 26.1 | 0.51 | 2 | **0.00** (0) | at the base | 33 | 1.61 (3.2; 31) | 0 (0; 1.4) | 0 (0) | (47.1, 2, -38.4) | 0.81 (1.6) | base 90 ÷ 2387 = 0.04 |
| ear | Field | upper | 2.7 | 0.95 | 2 | **0.78** (1.6) | between the ends | -3 | 2.11 (4.2; 10.4) | 1.31 (2.6; 4.3) | 0.78 (1.6) | (-0.8, 37.1, -25.4) | 0.86 (1.7) | base 350 ÷ 565 = 0.62 |
| ear | Field | lower | 2.7 | 0.95 | 2 | **0.00** (0) | at the top | 0 | 0 (0; 4.3) | 1.18 (2.4; 10.8) | 0 (0) | (4.3, 36.9, 41.6) | 0.93 (1.9) | top 468 ÷ 782 = 0.60 |
| eye | Field | upper | 0.3 | 0.99 | 2 | **0.00** (0) | at the top | -2 | 0 (0; 4.5) | 1.35 (2.7; 5.8) | 0 (0) | (-22.7, -0.8, 32.5) | 0.75 (1.5) | top 243 ÷ 271 = 0.90 |
| eye | Field | lower | 0.3 | 0.99 | 2 | **0.27** (0.5) | between the ends | 0 | 2.02 (4; 11.5) | 2.71 (5.4; 10.8) | 0.27 (0.5) | (23.2, -6.4, 5.8) | 0.88 (1.8) | top 517 ÷ 543 = 0.95 |
| larynx_large | Field | upper | 21.9 | 0.60 | 2 | **0.00** (0) | at the top | -1 | 0 (0; 23) | 8.08 (16.2; 43) | 0 (0) | (114.6, 6.5, 49.9) | 0.91 (1.8) | top 4681 ÷ 9115 = 0.51 |
| larynx_large | Field | lower | 21.9 | 0.60 | 2 | **0.00** (0) | at the base | 10 | 4.77 (9.5; 35.5) | 0 (0; 13.9) | 0 (0) | (114.6, 4.1, -64.1) | 0.96 (1.9) | base 2295 ÷ 6668 = 0.34 |
| larynx_small | Field | upper | 3.9 | 0.93 | 2 | **0.00** (0) | at the top | 1 | 0 (0; 8.7) | 0 (0; 12.3) | 0 (0) | (43.6, -5.2, 47.1) | 0.86 (1.7) | top 861 ÷ 1057 = 0.81 |
| larynx_small | Field | lower | 3.9 | 0.93 | 2 | **0.00** (0) | between the ends | 5 | 5.49 (11; 14.6) | 5.62 (11.2; 16.1) | 0 (0) | (42.8, -8.9, -13.4) | 0.66 (1.3) | base 1412 ÷ 1526 = 0.93 |
| nose | Field | upper | 2.5 | 0.96 | 2 | **0.44** (0.9) | at the top | 1 | 0.44 (0.9; 4) | 1.16 (2.3; 5.7) | 0.44 (0.9) | (-20.7, 1.9, 27.9) | 0.92 (1.8) | top 145 ÷ 246 = 0.59 |
| nose | Field | lower | 2.5 | 0.96 | 2 | 1.48 (3) | between the ends | 1 | 6.74 (13.5; 21.6) | 5.37 (10.7; 22.6) | 1.48 (3) | (21.4, -1.3, 0.4) | 0.87 (1.7) | base 943 ÷ 995 = 0.95 |
| scalp | Field | upper | 4 | 0.93 | 2 | **0.00** (0) | at the top | -2 | 0 (0; 26.8) | 0 (0; 21.4) | 0 (0) | (75.8, -14.9, 62.5) | 0.98 (2) | base 2644 ÷ 3304 = 0.80 |
| scalp | Field | lower | 4 | 0.93 | 2 | **0.73** (1.5) | between the ends | 3 | 1.31 (2.6; 4.6) | 5.11 (10.2; 11.5) | 0.73 (1.5) | (-73.6, -19.3, -24.9) | 0.8 (1.6) | top 1512 ÷ 2255 = 0.67 |
| test_bolus_standard | Field | upper | 0.6 | 0.99 | 2 | **0.53** (1.1) | between the ends | 1 | 3.44 (6.9; 7.9) | 3.96 (7.9; 9.4) | 0.53 (1.1) | (-65.5, 0.8, -14.3) | 0.93 (1.9) | top 1096 ÷ 1328 = 0.83 |
| test_bolus_standard | Field | lower | 0.6 | 0.99 | 2 | **0.00** (0) | at the base | - | 0.9 (1.8; 22.8) | 0 (0; 21.8) | 0 (0) | (63.6, -9.9, -70.1) | 0.91 (1.8) | base 2646 ÷ 2810 = 0.94 |

### Curving: the mating face against its line

| body | sweep | height range along the axis: face mm (line mm) | overshoot mm | off flat RMS / max: face mm | line mm | face − line RMS mm | bend ° over 10 mm: face mean / p90 (line's climb) |
|---|---|---|---|---|---|---|---|
| chin | Field | 31.3 (29.8) | 1.5 | 7.3 / 18.8 | 8.8 / 16 | -1.5 | 7.9 / 20 (14.4) |
| ear | Field | 7.1 (6.7) | 0.4 | 2 / 4.2 | 1.8 / 4.1 | 0.1 | 3.7 / 7.9 (5.3) |
| eye | Field | 12.2 (12.2) | 0 | 3 / 7.5 | 3.5 / 7.1 | -0.5 | 13.1 / 24.9 (15.3) |
| larynx_large | Field | 85.4 (84.9) | 0.5 | 24.2 / 44.3 | 21.4 / 42.3 | 2.8 | 14.3 / 28.1 (18.9) |
| larynx_small | Field | 44.5 (42.9) | 1.6 | 10.6 / 30.8 | 12.1 / 26.4 | -1.6 | 14 / 25.2 (19.9) |
| nose | Field | 14.2 (14.2) | 0 | 3.1 / 9 | 4.1 / 7.5 | -1 | 12.2 / 24.1 (17.8) |
| scalp | Field | 55.6 (54.6) | 0.9 | 13.1 / 33.2 | 17.1 / 33.6 | -4 | 8.5 / 15.3 (7.3) |
| test_bolus_standard | Field | 13 (12.9) | 0.1 | 2.6 / 8.8 | 3.7 / 7.8 | -1.1 | 4.1 / 7.4 (7.4) |

### What the quality measures cost, ms

| body | line and uncut mould | Loft halves | Field halves |
|---|---|---|---|
| chin | 34 | - | 944 |
| ear | 31 | - | 464 |
| eye | 14 | - | 435 |
| larynx_large | 126 | - | 4716 |
| larynx_small | 40 | - | 1140 |
| nose | 19 | - | 418 |
| scalp | 323 | - | 2552 |
| test_bolus_standard | 65 | - | 1354 |

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Bisector, solid surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|---|
| chin | 324 | - / - | - / - | - / - | - / - | 389 / 187 |
| ear | 274 | - / - | - / - | - / - | - / - | 295 / 145 |
| eye | 145 | - / - | - / - | - / - | - / - | 163 / 92 |
| larynx_large | 3781 | - / - | - / - | - / - | - / - | 1241 / 860 |
| larynx_small | 908 | - / - | - / - | - / - | - / - | 417 / 347 |
| nose | 127 | - / - | - / - | - / - | - / - | 103 / 107 |
| scalp | 1135 | - / - | - / - | - / - | - / - | 1184 / 442 |
| test_bolus_standard | 1258 | - / - | - / - | - / - | - / - | 726 / 338 |
