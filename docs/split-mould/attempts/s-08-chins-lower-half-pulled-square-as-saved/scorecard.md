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
| chin | Field | 8.6 (21.1) | 49.2 (61.7) | 78.5 (83.1) | 13.7 (25.3) | line climb 284.1, neither 199.7, seal 6.8 |
| ear | Field | 6.5 (11) | 16.3 (24.1) | 47.4 (71.1) | 0 (0) | seal 0.7, neither 0.3 |
| eye | Field | 13.8 (13.5) | 25.1 (27.5) | 60.6 (60.6) | 0.7 (0.5) | neither 7.5 |
| larynx_large | Field | 23.7 (35.6) | 58 (64.9) | 87.3 (88.2) | 19 (28.4) | line climb 1635.1, neither 1158.4, seal 10.2 |
| larynx_small | Field | 32.5 (30.5) | 49.2 (64.4) | 81.6 (87) | 16.3 (24.2) | line climb 454.4, neither 297.4, seal 22.2 |
| nose | Field | 11.8 (24.4) | 29.5 (53.5) | 50.9 (65.1) | 0.6 (24.2) | neither 4.5 |
| scalp | Field | 25.5 (31.1) | 47.2 (64.7) | 77.5 (88) | 12 (28.1) | line climb 420.1, neither 132.3, seal 2 |
| test_bolus_standard | Field | 7.1 (14.4) | 12.8 (34.9) | 29.3 (46.9) | 0 (0.1) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Field | 0.3 / 22.8 / 62.7 | 0.3 / 20.3 / 73.4 |
| ear | Field | 0.5 / 13.3 / 36.4 | 0.4 / 12.3 / 26.3 |
| eye | Field | 1.3 / 21.2 / 41.8 | 1.4 / 17.7 / 63.6 |
| larynx_large | Field | 1 / 28.6 / 120 | 1 / 29.1 / 114.3 |
| larynx_small | Field | 1 / 26 / 85.4 | 1.3 / 44.1 / 106.8 |
| nose | Field | 1.2 / 22.6 / 34.3 | 1 / 19 / 44 |
| scalp | Field | 0.8 / 17.7 / 44.5 | 0.9 / 23.1 / 81.8 |
| test_bolus_standard | Field | 0.3 / 3.8 / 16.3 | 0.3 / 3.4 / 16.5 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | 2 (56.1 / 43.8) | 1 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.8 |
| ear | Field | 2 (56.1 / 43.6) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.1 / 43.6 |
| eye | Field | 2 (52.4 / 47.4) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.4 / 47.4 |
| larynx_large | Field | 2 (54.9 / 45) | 1 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 54.9 / 45 |
| larynx_small | Field | 2 (53.4 / 46.4) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.4 / 46.4 |
| nose | Field | 2 (56.8 / 43) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.8 / 43 |
| scalp | Field | 2 (61.9 / 38.1) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 61.9 / 38.1 |
| test_bolus_standard | Field | 2 (53.1 / 46.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.1 / 46.8 |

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
| chin | Field | 2 / 2 (2.1%) | **1.1** (1.09) | 4.3; 4.1 / 9.4 (0) | 24 (2.2) | **0.24**, 3.4 | 0.26, 1.9 | **49** | 0.10, 0.17 | **1351** (697, 0.12) | **2** (1.1) | 16; **56** (16); 46 | **0.73** (1.5) / **0.00** (0); 7 | **8.8**; 0.9, -1.4 | thin for its size, noisy line, sharp lip, thin flap, hole, knife edge, thin end, curved line |
| ear | Field | 2 / 2 (2.4%) | **2.4** (2.01) | **2.6**; 2.2 / 4.3 (5.8) | **7** (6.3) | **0.25**, **7.3** | 0.27, 0.4 | 0 | 0.06, 0.10 | **72** (63, 0.32) | 0 | 36; **47** (16); 25 | **0.73** (1.5) / **0.00** (0); 0 | 1.8; 0.1, 0.2 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end |
| eye | Field | 2 / 2 (3.2%) | **2.5** (1.58) | **3.7**; 2.3 / 5.1 (5.2) | **7** (5.8) | **0.29**, **5.2** | 0.30, 0.8 | 1 | 0.09, 0.12 | **267** (136, 0.27) | 0 | 47; **18** (9); 0 | **0.00** (0) / **0.00** (0); 0 | 3.5; 0.1, -0.4 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end |
| larynx_large | Field | 2 / 2 (0.9%) | **1.2** (2.87) | **1.3**; 3.1 / 12.5 (0.1) | 30 (1.8) | **0.28**, **6.5** | 0.30, **4.1** | 3 | **0.14**, **0.27** | **1149** (199, 0.31) | 0 | 25; **90** (12); 57 | **0.00** (0) / **0.00** (0); 2 | **21.4**; 0.9, **2.5** | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line, curved face |
| larynx_small | Field | 2 / 2 (2.1%) | **2.3** (2.14) | **3.0**; 2.9 / 8.0 (0) | 15 (3.7) | **0.28**, **7.6** | 0.28, 1.9 | 7 | **0.17**, **0.21** | **609** (204, 0.65) | 0 | 46; **37** (10); 0 | **0.00** (0) / **0.00** (0); 0 | **12.1**; 1.8, -1.7 | thin for its size, narrow land, noisy line, rough, thin flap, knife edge, thin end, curved line |
| nose | Field | 2 / 2 (3.6%) | **3.4** (1.94) | **3.4**; 1.9 / 2.5 (24.9) | **0** (6.1) | **0.24**, **6.5** | 0.23, 0.7 | 0 | 0.10, 0.10 | 15 (8, 0.38) | 0 | 54; **5** (3); 0 | **0.32** (0.6) / 1.21 (2.4); 0 | 4.1; 0.1, -1.0 | thin for its size, narrow land, would tip, noisy line, knife edge, thin end |
| scalp | Field | 2 / 2 (1.3%) | **1.3** (1.97) | **1.8**; 2.8 / 6.8 (0) | 14 (2.1) | 0.12, 0.4 | 0.12, 1.3 | 5 | 0.09, 0.16 | **747** (521, 0.23) | 0 | 46; **100** (27); 0 | **0.00** (0) / **0.39** (0.8); 0 | **17.1**; 1.0, -4.1 | thin for its size, narrow land, thin flap, knife edge, thin end, curved line |
| test_bolus_standard | Field | 2 / 2 (1.4%) | **1.6** (2.24) | **2.2**; 3.1 / 8.9 (0.7) | **3** (8.3) | 0.17, 3.2 | 0.14, 0.2 | 0 | 0.01, 0.03 | **113** (46, 0.38) | 0 | 44; **53** (10); 14 | **0.20** (0.4) / **0.00** (0); 0 | 3.7; 0.1, -1.0 | thin for its size, narrow land, would tip, thin flap, knife edge, thin end |

## Height field: where the body is really parted

Every other sweep's flange starts at the traced line, so it parts the body on it. A height field parts the body
where its surface meets the skin, which is the traced line only where the surface was held to it. The rim wall
is the strip between the rim's two creases, about a millimetre wide; the traced line's own figure beside it is
what the test makes of a line known to be in the wall.

| body | slope limit ° | held to the line (within mm) | cell mm | parted along mm (traced mm) | off the traced line: mean / p90 / max mm | % of its length past 1 mm | % past 3 mm | % outside the rim wall (the traced line by the same test) |
|---|---|---|---|---|---|---|---|---|
| chin | 90 | yes (its range in a cell) | 1 | 305 (291) | 0.19 / 0.66 / 2.1 | 4.3 | 0 | 8.8 (4.4) |
| ear | 90 | yes (its range in a cell) | 1 | 265 (260) | 0.07 / 0.17 / 1 | 0 | 0 | 15.2 (8.9) |
| eye | 90 | yes (its range in a cell) | 1 | 178 (174) | 0.08 / 0.15 / 1.2 | 1 | 0 | 17.5 (14.6) |
| larynx_large | 90 | yes (its range in a cell) | 1 | 1019 (965) | 0.4 / 1.34 / 4.1 | 12.9 | 2.9 | 4.7 (3.4) |
| larynx_small | 90 | yes (its range in a cell) | 1 | 510 (489) | 0.27 / 0.97 / 1.9 | 8.7 | 0 | 58.1 (57.5) |
| nose | 90 | yes (its range in a cell) | 1 | 170 (169) | 0.06 / 0.16 / 0.9 | 0 | 0 | 6.7 (6) |
| scalp | 90 | yes (its range in a cell) | 1 | 504 (500) | 0.05 / 0.04 / 1.6 | 1 | 0 | 11.4 (11.1) |
| test_bolus_standard | 90 | yes (its range in a cell) | 1 | 414 (413) | 0.02 / 0.05 / 0.3 | 0 | 0 | 14.6 (14.5) |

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
| chin | Field | 13313 | 186 / 573 | 5.7 | 698 | 5.2 | 9 (0.1), 0 (0) |
| ear | Field | 11035 | 159 / 164 | 2.9 | 189 | 1.7 | 5 (0), 5 (0) |
| eye | Field | 4711 | 83 / 148 | 4.9 | 141 | 3 | 7 (0.1), 0 (0) |
| larynx_large | Field | 44343 | 2039 / 1765 | 8.6 | 2831 | 6.4 | 871 (2), 562 (1.3) |
| larynx_small | Field | 13617 | 888 / 290 | 8.7 | 400 | 2.9 | 20 (0.1), 7 (0) |
| nose | Field | 5950 | 42 / 104 | 2.4 | 33 | 0.6 | 4 (0.1), 0 (0) |
| scalp | Field | 41998 | 1386 / 203 | 3.8 | 1069 | 2.5 | 5 (0), 0 (0) |
| test_bolus_standard | Field | 32727 | 646 / 708 | 4.1 | 877 | 2.7 | 39 (0.1), 0 (0) |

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
| chin | Field | upper | 311 (1) | 1 (1) | 0.259 / 0.52 / 1.34 | 7.4 | 313 | 0.39 / 1.9 | (-24.1, -14.2, -29) | 16 / 156 | 16 / 17 |
| chin | Field | lower | 304 (1) | 0 (0) | 0.261 / 0.59 / 1.24 | 7.2 | 320 | 0.3 / 1.9 | (-24.1, -14.3, -29) | 10 / 36 | 49 / 53 |
| ear | Field | upper | 231 (1) | 0 (0) | 0.268 / 0.56 / 1.03 | 8.2 | 327 | 0.11 / 0.3 | (-2.1, -22.3, 34.3) | 74 / 95 | 0 / 0 |
| ear | Field | lower | 231 (2) | 1 (3) | 0.264 / 0.57 / 1.01 | 7.3 | 309 | 0.1 / 0.4 | (0.4, 32, -1.4) | 67 / 89 | 0 / 1 |
| eye | Field | upper | 172 (5) | 4 (5) | 0.288 / 0.58 / 1 | 5.8 | 144 | 0.14 / 0.8 | (21.7, -6.1, -13.8) | 79 / 97 | 1 / 7 |
| eye | Field | lower | 175 (1) | 0 (0) | 0.297 / 0.65 / 1.03 | 5.2 | 163 | 0.11 / 0.6 | (21.9, -6.2, -13.6) | 56 / 88 | 0 / 3 |
| larynx_large | Field | upper | 993 (9) | 9 (10) | 0.305 / 0.61 / 1.08 | 9.3 | 352 | 0.48 / 4.1 | (47.5, -32.4, 39) | 42 / 86 | 3 / 12 |
| larynx_large | Field | lower | 981 (5) | 9 (19) | 0.305 / 0.62 / 1.07 | 9.3 | 367 | 0.49 / 4 | (47.6, -32.5, 39) | 54 / 98 | 2 / 7 |
| larynx_small | Field | upper | 486 (6) | 2 (2) | 0.282 / 0.5 / 1.11 | 7.4 | 301 | 0.3 / 1.9 | (32.8, -6.3, -8.2) | 39 / 89 | 7 / 12 |
| larynx_small | Field | lower | 488 (4) | 2 (0) | 0.279 / 0.51 / 1.04 | 8.2 | 306 | 0.3 / 1.7 | (32.9, -6.2, -8.1) | 49 / 94 | 0 / 8 |
| nose | Field | upper | 162 (3) | 3 (3) | 0.228 / 0.42 / 0.65 | 6.2 | 109 | 0.1 / 0.6 | (9.9, 13.4, 25.6) | 86 / 95 | 0 / 0 |
| nose | Field | lower | 164 (2) | 0 (0) | 0.229 / 0.42 / 0.65 | 6.7 | 120 | 0.1 / 0.7 | (10.2, 13.3, 25.6) | 73 / 86 | 0 / 0 |
| scalp | Field | upper | 502 (1) | 0 (0) | 0.123 / 0.14 / 0.99 | 0.4 | 75 | 0.09 / 1.3 | (74.5, -54.3, -25.3) | 33 / 49 | 5 / 42 |
| scalp | Field | lower | 511 (1) | 0 (0) | 0.122 / 0.15 / 1.03 | 1 | 127 | 0.12 / 1.2 | (74.4, -54.2, -25.3) | 108 / 133 | 0 / 0 |
| test_bolus_standard | Field | upper | 381 (5) | 10 (23) | 0.140 / 0.28 / 0.44 | 1.6 | 138 | 0.06 / 0.2 | (-63.9, 13.2, -3.9) | 73 / 91 | 0 / 0 |
| test_bolus_standard | Field | lower | 396 (4) | 3 (12) | 0.137 / 0.28 / 0.46 | 1.5 | 134 | 0.06 / 0.2 | (53.2, 9.2, 29.6) | 68 / 91 | 0 / 1 |

### Mating face roughness

| body | sweep | half | mating face mm² | RMS / p99 / max mm | along the axis: RMS / p99 mm | roughest 2 mm patch RMS mm | at | % not measured |
|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 3605 | 0.024 / 0.1 / 0.32 | 0.036 / 0.15 | 0.15 | (-24.5, -13.7, -29) | 0 |
| chin | Field | lower | 3555 | 0.025 / 0.1 / 0.36 | 0.036 / 0.15 | 0.17 | (-24.5, -13.7, -29) | 0 |
| ear | Field | upper | 1438 | 0.014 / 0.06 / 0.26 | 0.014 / 0.07 | 0.1 | (-1.7, 38.1, -10.9) | 0 |
| ear | Field | lower | 1431 | 0.013 / 0.06 / 0.29 | 0.014 / 0.06 | 0.1 | (-2.1, 38.3, -11.9) | 0 |
| eye | Field | upper | 1143 | 0.020 / 0.09 / 0.3 | 0.022 / 0.09 | 0.12 | (11.6, 2.3, -22.7) | 0 |
| eye | Field | lower | 1143 | 0.020 / 0.09 / 0.29 | 0.022 / 0.1 | 0.11 | (11.8, 2.1, -22.6) | 0 |
| larynx_large | Field | upper | 14739 | 0.029 / 0.14 / 0.73 | 0.162 / 0.49 | 0.26 | (-50, -4, 29.4) | 0 |
| larynx_large | Field | lower | 14761 | 0.029 / 0.14 / 0.74 | 0.163 / 0.48 | 0.27 | (-96.9, 31.8, -6.4) | 0 |
| larynx_small | Field | upper | 4651 | 0.037 / 0.17 / 0.64 | 0.070 / 0.3 | 0.21 | (42.6, -15.6, 13.2) | 0 |
| larynx_small | Field | lower | 4661 | 0.037 / 0.17 / 0.66 | 0.069 / 0.3 | 0.21 | (35.8, -28.1, -12.4) | 0 |
| nose | Field | upper | 719 | 0.020 / 0.1 / 0.31 | 0.021 / 0.1 | 0.1 | (-0.5, 10.7, -28.2) | 0 |
| nose | Field | lower | 719 | 0.020 / 0.09 / 0.31 | 0.021 / 0.09 | 0.1 | (-1.2, 10.5, -28.2) | 0 |
| scalp | Field | upper | 4597 | 0.022 / 0.09 / 0.4 | 0.032 / 0.14 | 0.16 | (74.5, -54.3, -25.3) | 0 |
| scalp | Field | lower | 4653 | 0.021 / 0.09 / 0.39 | 0.031 / 0.13 | 0.15 | (76.3, -54.8, -25.5) | 0 |
| test_bolus_standard | Field | upper | 5580 | 0.003 / 0.01 / 0.09 | 0.003 / 0.02 | 0.03 | (-66.8, 12.8, -1.1) | 0 |
| test_bolus_standard | Field | lower | 5574 | 0.003 / 0.01 / 0.09 | 0.004 / 0.02 | 0.03 | (-60.6, 14.5, -16.1) | 0 |

### Thin parts

The uncut mould's own row comes first for each body: what was thin before the split.

| body | sweep | half | skin mm² | under 1 mm: mm² (%) | of it made by the cut: mm² (%) | that against cavity / outer wall / channel / more mating face mm² | under 2 mm: mm² (%) | of it made by the cut: mm² (%) | patches the cut made | largest: mm², median mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | uncut mould | - | 36075 | 4.4 (0.01) | - | - | 820 (2.27) | - | - | - | - |
| chin | Field | upper | 19960 | 357.2 (1.79) | 357.2 (1.79) | 235 / 122 / 0 / 0 | 2477.8 (12.41) | 2450.4 (12.28) | 4 | 232.6, 0.11 | (0.9, -15.8, -22.6) |
| chin | Field | lower | 23140 | 999.2 (4.32) | 993.3 (4.29) | 736 / 255 / 2 / 0 | 3115.9 (13.47) | 2667.4 (11.53) | 7 | 697, 0.12 | (18.6, 15.2, 26.1) |
| ear | uncut mould | - | 27305 | 0 (0) | - | - | 585.3 (2.14) | - | - | - | - |
| ear | Field | upper | 15015 | 2.6 (0.02) | 2.6 (0.02) | 0 / 2 / 0 / 0 | 156.5 (1.04) | 35.1 (0.23) | 1 | 2, 0.78 | (-4.3, 38.1, -24.5) |
| ear | Field | lower | 15104 | 69 (0.46) | 69 (0.46) | 6 / 63 / 0 / 0 | 643.2 (4.26) | 186 (1.23) | 2 | 63.1, 0.32 | (3.6, 31.8, 22.2) |
| eye | uncut mould | - | 13925 | 141.6 (1.02) | - | - | 638.8 (4.59) | - | - | - | - |
| eye | Field | upper | 7642 | 251.6 (3.29) | 184.4 (2.41) | 42 / 92 / 51 / 0 | 512.6 (6.71) | 325.1 (4.25) | 3 | 136.4, 0.27 | (-15.5, -1.2, 23.9) |
| eye | Field | lower | 8521 | 155.1 (1.82) | 82.1 (0.96) | 32 / 37 / 14 / 0 | 517.1 (6.07) | 150.6 (1.77) | 6 | 26.3, 0.4 | (21.2, -10.5, 8.7) |
| larynx_large | uncut mould | - | 135742 | 0 (0) | - | - | 344.9 (0.25) | - | - | - | - |
| larynx_large | Field | upper | 86105 | 742.4 (0.86) | 742.4 (0.86) | 477 / 214 / 50 / 1 | 1863.7 (2.16) | 1647.8 (1.91) | 24 | 198.7, 0.31 | (-99, 33.7, 8.8) |
| larynx_large | Field | lower | 78957 | 406.7 (0.52) | 406.7 (0.52) | 205 / 186 / 13 / 3 | 1336.2 (1.69) | 1236.8 (1.57) | 16 | 126.5, 0.45 | (107.7, -2.3, -56.5) |
| larynx_small | uncut mould | - | 43450 | 1.3 (0) | - | - | 392.1 (0.9) | - | - | - | - |
| larynx_small | Field | upper | 26130 | 340 (1.3) | 339.7 (1.3) | 275 / 65 / 0 / 0 | 942.5 (3.61) | 602.7 (2.31) | 10 | 204.3, 0.65 | (-32.5, -5.8, 6.1) |
| larynx_small | Field | lower | 26548 | 270.3 (1.02) | 269.3 (1.01) | 114 / 98 / 58 / 0 | 864.5 (3.26) | 761.8 (2.87) | 10 | 117, 0.29 | (37.2, -27.2, -6.2) |
| nose | uncut mould | - | 15505 | 18.1 (0.12) | - | - | 715.2 (4.61) | - | - | - | - |
| nose | Field | upper | 7128 | 30.7 (0.43) | 12.6 (0.18) | 0 / 13 / 0 / 0 | 180.2 (2.53) | 51.9 (0.73) | 2 | 7.9, 0.38 | (21.1, 12.5, 26.2) |
| nose | Field | lower | 9778 | 2.6 (0.03) | 2.6 (0.03) | 3 / 0 / 0 / 0 | 542.3 (5.55) | 4.1 (0.04) | 1 | 2.6, 0.21 | (-19.8, 5.6, 13.2) |
| scalp | uncut mould | - | 107356 | 1.4 (0) | - | - | 2616.3 (2.44) | - | - | - | - |
| scalp | Field | upper | 58484 | 720.8 (1.23) | 720.2 (1.23) | 581 / 140 / 0 / 0 | 3795.5 (6.49) | 1130.6 (1.93) | 10 | 520.5, 0.23 | (-1.5, -5.8, 59.1) |
| scalp | Field | lower | 58017 | 27 (0.05) | 27 (0.05) | 0 / 27 / 0 / 0 | 81.9 (0.14) | 44.1 (0.08) | 2 | 16.5, 0.3 | (76.1, -55, -23.8) |
| test_bolus_standard | uncut mould | - | 83284 | 0 (0) | - | - | 940.4 (1.13) | - | - | - | - |
| test_bolus_standard | Field | upper | 44522 | 35.2 (0.08) | 35.2 (0.08) | 1 / 32 / 2 / 0 | 419.2 (0.94) | 111.5 (0.25) | 1 | 32.2, 0.31 | (-65.5, 14.9, -14.3) |
| test_bolus_standard | Field | lower | 49816 | 77.3 (0.16) | 77.3 (0.16) | 10 / 68 / 0 / 0 | 766.5 (1.54) | 175.9 (0.35) | 5 | 45.6, 0.38 | (60.8, 1.4, -54.4) |

### Land: from the traced line to the outer wall, across the mating face

| body | sweep | half | least mm | at | p10 mm | median mm | % of line under 1 mm | % under 2 mm | % enclosed | % off the face |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 2.87 | (-23.6, -13.7, -27.2) | 4.1 | 9.4 | 0 | 0 | 0 | 0 |
| chin | Field | lower | 2.79 | (-22.9, -14.4, -27.2) | 4.1 | 9.4 | 0 | 0 | 0 | 0 |
| ear | Field | upper | 1.67 | (-4.2, -36.9, 8.9) | 2.2 | 4.3 | 0 | 5.8 | 0 | 9.2 |
| ear | Field | lower | 1.65 | (-4.2, -36.9, 8.9) | 2.2 | 4.3 | 0 | 5.8 | 0 | 9.2 |
| eye | Field | upper | 1.35 | (23.1, -6.1, -10.8) | 2.3 | 5.1 | 0 | 5.2 | 0.6 | 0 |
| eye | Field | lower | 1.33 | (23.1, -6.1, -10.8) | 2.3 | 5.1 | 0 | 5.2 | 0 | 0 |
| larynx_large | Field | upper | 1.93 | (114.3, 3.3, -43.5) | 3.1 | 12.6 | 0 | 0.1 | 12 | 2.8 |
| larynx_large | Field | lower | 1.89 | (114.3, 3.3, -43.5) | 3.1 | 12.5 | 0 | 0.1 | 11.7 | 2.8 |
| larynx_small | Field | upper | 2.4 | (16, 18, -45.4) | 2.9 | 8 | 0 | 0 | 31.6 | 0 |
| larynx_small | Field | lower | 2.4 | (16, 18, -45.4) | 2.9 | 8 | 0 | 0 | 31.8 | 0 |
| nose | Field | upper | 1.77 | (20.7, 8.8, 17.5) | 1.9 | 2.5 | 0 | 24.3 | 0.6 | 0 |
| nose | Field | lower | 1.77 | (20.7, 8.8, 17.5) | 1.9 | 2.5 | 0 | 24.9 | 0 | 0 |
| scalp | Field | upper | 2.1 | (10.4, 1.6, -59.4) | 2.8 | 6.8 | 0 | 0 | 0 | 0 |
| scalp | Field | lower | 2.08 | (10.4, 1.6, -59.4) | 2.8 | 6.8 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Field | upper | 1.76 | (-65.1, 12.4, -0) | 3.1 | 8.9 | 0 | 0.7 | 1 | 0 |
| test_bolus_standard | Field | lower | 1.77 | (-65.1, 12.4, -0) | 3.1 | 9 | 0 | 0.7 | 0.2 | 0 |

### Thin for its size: each half's thinnest section against its own longest side

| body | sweep | half | half, mm | longest side mm | thinnest section mm | % of the longest side | at | that stretch mm² | half the wall is under mm | % of the longest side | land p10 mm | % of the longest side |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 95 × 35.2 × 76.2 | 95 | 1.5 | 1.6 | (-16.6, 15.8, 33.8) | 289 | 14.12 | 14.9 | 4.1 | 4.3 |
| chin | Field | lower | 95 × 35.5 × 76.2 | 95 | 1.09 | 1.1 | (-8.3, 14.9, 30.8) | 717 | 7.4 | 7.8 | 4.1 | 4.3 |
| ear | Field | upper | 13.6 × 77 × 83.5 | 83.5 | 2.39 | 2.9 | (-6.1, 25.7, -27.6) | 144 | 6.26 | 7.5 | 2.2 | 2.6 |
| ear | Field | lower | 17.3 × 77 × 83.5 | 83.5 | 2.01 | 2.4 | (3.5, 30.8, 23.2) | 157 | 3.64 | 4.4 | 2.2 | 2.6 |
| eye | Field | upper | 50.2 × 16.8 × 62.5 | 62.5 | 1.58 | 2.5 | (-16.5, -0.9, 22.4) | 258 | 6.71 | 10.7 | 2.3 | 3.7 |
| eye | Field | lower | 50.2 × 16.7 × 62.5 | 62.5 | 1.93 | 3.1 | (-18.4, -1.3, 26.9) | 120 | 5 | 8 | 2.3 | 3.7 |
| larynx_large | Field | upper | 233.4 × 82 × 114.2 | 233.4 | 2.87 | 1.2 | (-99.1, 33.7, 9) | 712 | 17.05 | 7.3 | 3.1 | 1.3 |
| larynx_large | Field | lower | 233.4 × 80.4 × 114.2 | 233.4 | 3.18 | 1.4 | (98, -4.1, -53.1) | 1160 | 26.13 | 11.2 | 3.1 | 1.3 |
| larynx_small | Field | upper | 86.5 × 60.7 × 95.1 | 95.1 | 2.19 | 2.3 | (-34.1, -5.8, 5.3) | 539 | 11.36 | 11.9 | 2.9 | 3 |
| larynx_small | Field | lower | 86.5 × 53 × 95.1 | 95.1 | 2.14 | 2.3 | (13, 6.3, -18.1) | 398 | 9.6 | 10.1 | 2.9 | 3.1 |
| nose | Field | upper | 45 × 29.3 × 56.2 | 56.2 | 2.16 | 3.8 | (-12.5, 11.1, 24.5) | 58 | 9.13 | 16.2 | 1.9 | 3.4 |
| nose | Field | lower | 45 × 32.8 × 56.2 | 56.2 | 1.94 | 3.4 | (21.5, -0.2, 2.5) | 115 | 8.83 | 15.7 | 1.9 | 3.4 |
| scalp | Field | upper | 154.6 × 81.1 × 124 | 154.6 | 1.97 | 1.3 | (59.8, -25.8, 25.2) | 963 | 5.71 | 3.7 | 2.8 | 1.8 |
| scalp | Field | lower | 154.6 × 74.4 × 124 | 154.6 | 3.36 | 2.2 | (0.9, -6.4, 57.2) | 663 | 11.99 | 7.8 | 2.8 | 1.8 |
| test_bolus_standard | Field | upper | 132.3 × 36.4 × 138.8 | 138.8 | 2.72 | 2 | (-59, 14.9, 4.7) | 870 | 8.95 | 6.4 | 3.1 | 2.2 |
| test_bolus_standard | Field | lower | 132.3 × 46.6 × 138.8 | 138.8 | 2.24 | 1.6 | (-14.3, -27.2, 1.3) | 709 | 8.84 | 6.4 | 3.1 | 2.2 |

### Standing: each half on the mould's two flat ends

| body | sweep | half | stands better on | tips at ° | height ÷ narrowest footprint | height mm | narrowest footprint mm | base: contact mm², tips at °, slenderness | top: contact mm², tips at °, slenderness | centre of mass |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | base | 24.4 | 2.2 | 76.2 | 35 | 2485, 24.4, 2.2 | 186, 0, 18.6 | (0.5, 7, -11) |
| chin | Field | lower | top | 30.3 | 2.3 | 76.2 | 33.8 | 135, 0.3, 5 | 2346, 30.3, 2.3 | (1.1, -3, 13.3) |
| ear | Field | upper | top | 7.4 | 6.3 | 83.5 | 13.4 | 344, 2.2, 12.2 | 548, 7.4, 6.3 | (-3.6, 3.2, 3.3) |
| ear | Field | lower | base | 8.5 | 5.3 | 83.5 | 15.7 | 768, 8.5, 5.3 | 466, 6.5, 6 | (4.7, -4.5, -4.2) |
| eye | Field | upper | base | 6.8 | 5.8 | 62.5 | 10.7 | 244, 6.8, 5.8 | 226, 4.1, 5.9 | (4.4, -0.5, 1.6) |
| eye | Field | lower | base | 9 | 4.2 | 62.5 | 14.9 | 536, 9, 4.2 | 500, 8.7, 4.1 | (-1.8, -9.3, 0.8) |
| larynx_large | Field | upper | base | 32 | 1.7 | 114.2 | 67.8 | 9146, 32, 1.7 | 5920, 28.6, 1.6 | (2.9, 11.2, -11.6) |
| larynx_large | Field | lower | top | 30.1 | 1.8 | 114.2 | 65.1 | 2366, 1.9, 3.6 | 5532, 30.1, 1.8 | (-0.6, -8.3, -0.3) |
| larynx_small | Field | upper | base | 14.9 | 3.7 | 95.1 | 25.8 | 1014, 14.9, 3.7 | 892, 7.1, 3.5 | (9.3, 13.9, -4.3) |
| larynx_small | Field | lower | top | 23.1 | 2.1 | 95.1 | 45.3 | 1405, 20.8, 2.3 | 1444, 23.1, 2.1 | (8.4, -1.3, 2.8) |
| nose | Field | upper | base | 0.3 | 6.1 | 56.2 | 9.3 | 223, 0.3, 6.1 | 134, 0, 7.9 | (0.7, 8.2, -1.2) |
| nose | Field | lower | top | 25.6 | 1.9 | 56.2 | 30.1 | 946, 25, 2 | 986, 25.6, 1.9 | (-1.3, -4.5, 0.3) |
| scalp | Field | upper | top | 19.9 | 3 | 124 | 41.9 | 2690, 16.3, 2.8 | 3294, 19.9, 3 | (1, 5.4, 7.1) |
| scalp | Field | lower | base | 13.7 | 2.1 | 124 | 58.2 | 2159, 13.7, 2.1 | 1471, 5.9, 2.5 | (2.6, -12.6, -2.3) |
| test_bolus_standard | Field | upper | base | 3.1 | 8.3 | 138.8 | 16.6 | 1278, 3.1, 8.3 | 1083, 1.9, 9.3 | (1.3, 5, -4.7) |
| test_bolus_standard | Field | lower | top | 15.6 | 3.6 | 138.8 | 38.2 | 2676, 13.5, 3.8 | 2803, 15.6, 3.6 | (-3.5, -12.1, 1.3) |

### Holes through the mating face

| body | sweep | half | holes | rim in all mm | largest: rim mm | at | nearest to the cavity's edge mm | at | channels up through the land |
|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 1 | 3.3 | 3.3 | (-25.2, -14.8, -29.5) | 1.15 | (-24.8, -15.2, -29.4) | 0 |
| chin | Field | lower | 1 | 4.8 | 4.8 | (-24.8, -15.1, -29.5) | 1.13 | (-24.4, -15.4, -29.3) | 0 |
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
| chin | Field | upper | 363 | 40 | 90 | 0 (0) | 6.9 (1.9) | 35.2 (9.7) | 6.9 / 0 | 2, 3 | (-46.8, 17.9, -11.5) | 2, **19.2** | (-47, 17.8, -6) |
| chin | Field | lower | 361 | 16 | 90 | 22 (6.1) | 45.6 (12.6) | 56.4 (15.6) | 45.6 / 0 | 4, 22.2 | (-40.3, 4.4, -35.1) | 3, **28.3** | (-41.6, 6, -32.6) |
| ear | Field | upper | 278 | 64 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| ear | Field | lower | 286 | 36 | 90 | 0 (0) | 25.1 (8.8) | 46.5 (16.3) | 25.1 / 0 | 1, 25.1 | (4.3, 31.3, 29) | 1, **46.5** | (3.4, 32.9, 18.7) |
| eye | Field | upper | 209 | 11 | 91 | 7.5 (3.6) | 15.6 (7.5) | 24 (11.5) | 15.6 / 0 | 2, 10.4 | (-12.1, 0.1, 28) | 4, **10.4** | (-12.1, 0.1, 28) |
| eye | Field | lower | 209 | 47 | 89 | 0 (0) | 0 (0) | 17.9 (8.6) | 0 / 0 | 0, 0 | - | 2, **15.7** | (21.4, -10.5, 8.9) |
| larynx_large | Field | upper | 736 | 25 | 90 | 11.3 (1.5) | 57.3 (7.8) | 89.5 (12.2) | 57.3 / 0 | 4, 51.1 | (-100.1, 32.9, 11.9) | 3, **85.0** | (-101.1, 32.2, 14.1) |
| larynx_large | Field | lower | 737 | 15 | 90 | 23.2 (3.1) | 35.2 (4.8) | 41.5 (5.6) | 35.2 / 0 | 2, 21.9 | (111.2, -1.4, -55.2) | 2, **23.6** | (111.6, -1.3, -54.7) |
| larynx_small | Field | upper | 388 | 46 | 91 | 0 (0) | 0 (0) | 37.1 (9.6) | 0 / 0 | 0, 0 | - | 1, **37.1** | (-33.7, 7.2, -30.1) |
| larynx_small | Field | lower | 388 | 34 | 89 | 0 (0) | 12.8 (3.3) | 28.4 (7.3) | 12.8 / 0 | 2, 9.5 | (-37.7, -8.5, 4.3) | 2, **15.1** | (-37.7, -8.5, 4.3) |
| nose | Field | upper | 199 | 54 | 90 | 0 (0) | 0 (0) | 5.1 (2.6) | 0 / 0 | 0, 0 | - | 1, **5.1** | (21.3, 12.2, 25.3) |
| nose | Field | lower | 195 | 71 | 89 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| scalp | Field | upper | 371 | 46 | 81 | 0 (0) | 0.1 (0) | 99.7 (26.9) | 0.1 / 0 | 0, 0 | - | 7, **48.2** | (-69.8, -25, 39.2) |
| scalp | Field | lower | 504 | 27 | 91 | 1.9 (0.4) | 8.8 (1.8) | 16.3 (3.2) | 8.8 / 0 | 2, 5.5 | (76.1, -55, -24.5) | 2, **11.3** | (76.4, -54.6, -23) |
| test_bolus_standard | Field | upper | 508 | 43 | 90 | 0 (0) | 4.1 (0.8) | 10.9 (2.2) | 4.1 / 0 | 1, 4.1 | (-65.5, 14.9, -14.8) | 1, **10.9** | (-65.5, 14.9, -14.8) |
| test_bolus_standard | Field | lower | 515 | 44 | 90 | 0 (0) | 14.1 (2.7) | 52.9 (10.3) | 14.1 / 0 | 2, 8 | (59.9, 0.5, -66.2) | 2, **35.1** | (61.3, 1.6, -53.1) |

### Thin end: how thick each half is along the pull where it is thinnest

| body | sweep | half | pull off square ° | a face square to the pull would leave, of the wall | wall mm | thin end: of the wall (mm) | where | mating face's lean there ° | at the top: of the wall (mm; median across the width mm) | at the base: of the wall (mm; median mm) | between the ends: of the wall (mm) | at | the mould's own wall behind the cavity, along the pull: of the wall (mm) | by area: thin end mm² ÷ thick end mm² |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Field | upper | 6.6 | 0.88 | 2 | **0.73** (1.5) | between the ends | 1 | 0.73 (1.5; 1.7) | 4.44 (8.9; 32.2) | 0.73 (1.5) | (-18.4, 3.3, 28.2) | 0.92 (1.8) | top 186 ÷ 2485 = 0.07 |
| chin | Field | lower | 6.6 | 0.88 | 2 | **0.00** (0) | at the base | 32 | 1.59 (3.2; 30.3) | 0 (0; 1.7) | 0 (0) | (45.4, -1.1, -37.9) | 0.65 (1.3) | base 135 ÷ 2346 = 0.06 |
| ear | Field | upper | 0 | 1.00 | 2 | **0.73** (1.5) | between the ends | 6 | 1.41 (2.8; 9.5) | 1.89 (3.8; 4.4) | 0.73 (1.5) | (4.2, 35.1, -25) | 0.87 (1.7) | base 344 ÷ 548 = 0.63 |
| ear | Field | lower | 0 | 1.00 | 2 | **0.00** (0) | at the top | -1 | 0 (0; 4.6) | 1.62 (3.2; 11.2) | 0 (0) | (9.1, 34.3, 41.3) | 0.93 (1.9) | top 466 ÷ 768 = 0.61 |
| eye | Field | upper | 0 | 1.00 | 2 | **0.00** (0) | at the top | 8 | 0 (0; 4.3) | 0.74 (1.5; 5.6) | 0 (0) | (-11.1, 0.3, 32.2) | 0.84 (1.7) | top 226 ÷ 244 = 0.92 |
| eye | Field | lower | 0 | 1.00 | 2 | **0.00** (0) | between the ends | -11 | 1.12 (2.2; 11.8) | 2.94 (5.9; 11.2) | 0 (0) | (21.9, -11.1, 2.7) | 0.92 (1.8) | top 500 ÷ 536 = 0.93 |
| larynx_large | Field | upper | 1.9 | 0.97 | 2 | **0.00** (0) | at the top | -1 | 0 (0; 26.2) | 8.12 (16.2; 42.6) | 0 (0) | (114.8, 4.6, 49.9) | 0.96 (1.9) | top 5920 ÷ 9146 = 0.65 |
| larynx_large | Field | lower | 1.9 | 0.97 | 2 | **0.00** (0) | at the base | 11 | 3.83 (7.7; 25.4) | 0 (0; 14.4) | 0 (0) | (115.1, 2.3, -63.9) | 0.95 (1.9) | base 2366 ÷ 5532 = 0.43 |
| larynx_small | Field | upper | 0 | 1.00 | 2 | **0.00** (0) | at the base | -2 | 0.86 (1.7; 11.3) | 0 (0; 11.8) | 0 (0) | (-31.4, -0.2, -47.5) | 0.83 (1.7) | top 892 ÷ 1014 = 0.88 |
| larynx_small | Field | lower | 0 | 1.00 | 2 | **0.00** (0) | between the ends | -32 | 4.27 (8.5; 12) | 2.55 (5.1; 16.5) | 0 (0) | (43.5, -3.1, -33.9) | 0.66 (1.3) | base 1405 ÷ 1444 = 0.97 |
| nose | Field | upper | 0 | 1.00 | 2 | **0.32** (0.6) | at the top | -1 | 0.32 (0.6; 3.8) | 0.97 (1.9; 5.3) | 0.33 (0.7) | (-20.6, 1.6, 27.8) | 0.88 (1.8) | top 134 ÷ 223 = 0.60 |
| nose | Field | lower | 0 | 1.00 | 2 | 1.21 (2.4) | between the ends | 3 | 6.5 (13; 20.9) | 5.16 (10.3; 22.9) | 1.21 (2.4) | (21.4, -1, -0.6) | 0.87 (1.7) | base 946 ÷ 986 = 0.96 |
| scalp | Field | upper | 0 | 1.00 | 2 | **0.00** (0) | at the top | 2 | 0 (0; 26.4) | 0 (0; 21.7) | 0 (0) | (66.6, -7, 62.2) | 0.98 (2) | base 2690 ÷ 3294 = 0.82 |
| scalp | Field | lower | 0 | 1.00 | 2 | **0.39** (0.8) | between the ends | 3 | 1.18 (2.4; 4.5) | 4.89 (9.8; 10.6) | 0.39 (0.8) | (65.3, -11.6, -23.8) | 0.79 (1.6) | top 1471 ÷ 2159 = 0.68 |
| test_bolus_standard | Field | upper | 0 | 1.00 | 2 | **0.20** (0.4) | between the ends | 1 | 2.7 (5.4; 8) | 2.98 (6; 8.7) | 0.2 (0.4) | (-65.4, 13.6, -14.3) | 0.67 (1.3) | top 1083 ÷ 1278 = 0.85 |
| test_bolus_standard | Field | lower | 0 | 1.00 | 2 | **0.00** (0) | at the top | - | 0 (0; 22.4) | 0 (0; 22.1) | 0 (0) | (60.4, -14.8, 68.3) | 0.92 (1.8) | base 2676 ÷ 2803 = 0.95 |

### Curving: the mating face against its line

| body | sweep | height range along the axis: face mm (line mm) | overshoot mm | off flat RMS / max: face mm | line mm | face − line RMS mm | bend ° over 10 mm: face mean / p90 (line's climb) |
|---|---|---|---|---|---|---|---|
| chin | Field | 36 (35.1) | 0.9 | 7.4 / 18.8 | 8.8 / 16 | -1.4 | 8.6 / 23.7 (14.3) |
| ear | Field | 18.7 (18.6) | 0.1 | 2 / 4.7 | 1.8 / 4.1 | 0.2 | 5.1 / 9.2 (6.3) |
| eye | Field | 17.1 (17) | 0.1 | 3.1 / 7.3 | 3.5 / 7 | -0.4 | 13.9 / 24.7 (15.9) |
| larynx_large | Field | 79.4 (78.5) | 0.9 | 24 / 44.1 | 21.4 / 42.1 | 2.5 | 14.1 / 27.2 (21) |
| larynx_small | Field | 53.1 (51.3) | 1.8 | 10.5 / 31.3 | 12.1 / 26.4 | -1.7 | 13 / 25 (19.7) |
| nose | Field | 15.1 (15.1) | 0.1 | 3.1 / 9 | 4.1 / 7.5 | -1 | 13.6 / 26.2 (17.8) |
| scalp | Field | 76.6 (75.6) | 1 | 13.1 / 33.6 | 17.1 / 33.6 | -4.1 | 10.8 / 19.8 (7.2) |
| test_bolus_standard | Field | 24.5 (24.4) | 0.1 | 2.7 / 7.9 | 3.7 / 7.8 | -1 | 4 / 6.9 (7.6) |

### What the quality measures cost, ms

| body | line and uncut mould | Loft halves | Field halves |
|---|---|---|---|
| chin | 40 | - | 967 |
| ear | 39 | - | 916 |
| eye | 29 | - | 493 |
| larynx_large | 185 | - | 6379 |
| larynx_small | 54 | - | 1145 |
| nose | 21 | - | 388 |
| scalp | 516 | - | 2627 |
| test_bolus_standard | 84 | - | 2695 |

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Bisector, solid surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|---|
| chin | 412 | - / - | - / - | - / - | - / - | 542 / 373 |
| ear | 337 | - / - | - / - | - / - | - / - | 473 / 187 |
| eye | 178 | - / - | - / - | - / - | - / - | 286 / 120 |
| larynx_large | 5161 | - / - | - / - | - / - | - / - | 1666 / 1080 |
| larynx_small | 1212 | - / - | - / - | - / - | - / - | 641 / 262 |
| nose | 146 | - / - | - / - | - / - | - / - | 118 / 95 |
| scalp | 1325 | - / - | - / - | - / - | - / - | 1581 / 558 |
| test_bolus_standard | 1584 | - / - | - / - | - / - | - / - | 1239 / 398 |
