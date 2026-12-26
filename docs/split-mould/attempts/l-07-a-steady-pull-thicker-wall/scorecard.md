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
| chin | Loft | 14.9 (14.2) | 32.2 (36.2) | 89.2 (89.2) | 4.6 (7.4) | line climb 424.6, neither 35.9 |
| chin | Field | 14.9 (13.1) | 30.2 (46.3) | 77.5 (82.9) | 2.1 (11) | line climb 102.2, neither 95.5 |
| ear | Loft | 4 (3.8) | 8.1 (8.1) | 33.9 (55.1) | 0 (0) |  |
| ear | Field | 3.1 (3.4) | 6.7 (16.7) | 46.3 (48.1) | 0 (0) | neither 0.7 |
| eye | Loft | 9.7 (8.5) | 21.6 (20.7) | 53.1 (79.3) | 0.6 (1.1) | line climb 22.3, neither 10.6 |
| eye | Field | 6.2 (4.9) | 15.9 (19.1) | 60.1 (64.3) | 0.3 (0.3) | line climb 5.2, neither 10.2 |
| larynx_large | Loft | 28.2 (28.8) | 75.7 (82.1) | 90 (90) | 35.3 (38.9) | line climb 8560.8, neither 4176.6 |
| larynx_large | Field | 18.3 (18.3) | 57 (61) | 88.2 (88.2) | 17 (18.8) | line climb 3385.4, neither 1758.4 |
| larynx_small | Loft | 25 (22.2) | 48.3 (48.3) | 87.1 (89.8) | 13.5 (12.9) | line climb 1248.8, neither 276.3 |
| larynx_small | Field | 23.3 (22.9) | 42.1 (54.5) | 77.7 (79.6) | 7.6 (16.2) | line climb 504, neither 351.5 |
| nose | Loft | 11.8 (10) | 26.9 (24.6) | 43.5 (45.9) | 0 (0.1) |  |
| nose | Field | 8.2 (9.1) | 19.1 (49.8) | 44.6 (61.8) | 0 (14.6) |  |
| scalp | Loft | 24.8 (23.1) | 43.5 (43.8) | 59 (86) | 8.5 (8.8) | line climb 1257.8, neither 18.1 |
| scalp | Field | 21.6 (25.3) | 36.5 (60.4) | 70.3 (80) | 4.2 (20.1) | line climb 438.3, neither 174.6 |
| test_bolus_standard | Loft | 6.1 (5.8) | 13.2 (13.3) | 24.2 (49.4) | 0 (0.1) |  |
| test_bolus_standard | Field | 4.3 (7.1) | 9.4 (30.1) | 37 (47.3) | 0 (0) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Loft | 1.3 / 28.2 / 47.3 | 0.8 / 11.3 / 27.5 |
| chin | Field | 0.5 / 19 / 87.1 | 0.5 / 24.4 / 61.3 |
| ear | Loft | 0.8 / 10.6 / 18.8 | 0.2 / 1.4 / 17.4 |
| ear | Field | 0.1 / 10.9 / 38.7 | 0.2 / 8.8 / 36.1 |
| eye | Loft | 1.8 / 19.2 / 30.9 | 0.8 / 5.3 / 11.3 |
| eye | Field | 0.4 / 12.6 / 42.5 | 0.4 / 15.5 / 44.1 |
| larynx_large | Loft | 2.9 / 60 / 164.9 | 3.2 / 68.2 / 144.8 |
| larynx_large | Field | 0.6 / 26.3 / 118.2 | 0.5 / 26.7 / 138.4 |
| larynx_small | Loft | 1.4 / 22 / 52.5 | 0.8 / 58.4 / 105.8 |
| larynx_small | Field | 0.8 / 20.7 / 76.6 | 0.9 / 30.1 / 111.3 |
| nose | Loft | 2.7 / 13 / 15.4 | 1.1 / 2.8 / 3.3 |
| nose | Field | 0.5 / 9.3 / 24.4 | 0.5 / 13.7 / 42.8 |
| scalp | Loft | 1.1 / 8 / 44 | 0.7 / 1.9 / 2.4 |
| scalp | Field | 0.5 / 13.3 / 51.8 | 0.5 / 20 / 75.9 |
| test_bolus_standard | Loft | 0.5 / 6.1 / 10.2 | 0.2 / 0.7 / 2.6 |
| test_bolus_standard | Field | 0.1 / 6.1 / 29.4 | 0.1 / 5.8 / 34 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | 2 (50.1 / 49.8) | 1 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.1 / 49.8 |
| chin | Field | 2 (52.5 / 47.4) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.5 / 47.4 |
| ear | Loft | 2 (50.8 / 49.1) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.8 / 49.1 |
| ear | Field | 2 (50.7 / 49.1) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.7 / 49.1 |
| eye | Loft | 2 (50 / 49.8) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50 / 49.8 |
| eye | Field | 2 (51 / 48.8) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51 / 48.8 |
| larynx_large | Loft | 2 (55.6 / 44.3) | 63 → 11 | yes | 0 | 707 | yes | 0 | yes | 3905.3 | 1419 | 6054.5 | REFUSE | refused: Split.CutterCrossesItself |
| larynx_large | Field | 2 (53.8 / 46.2) | 1 → 1 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.Specks |
| larynx_small | Loft | 2 (51.1 / 48.8) | 10 → 3 | yes | 0 | 0 | yes | 0 | yes | 0.2 | 0 | 0 | REFUSE | refused: Split.Specks |
| larynx_small | Field | 2 (51.2 / 48.7) | 4 → 4 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.Specks |
| nose | Loft | 2 (57.7 / 42.1) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 57.7 / 42.1 |
| nose | Field | 2 (58.2 / 41.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 58.2 / 41.7 |
| scalp | Loft | 2 (56.3 / 43.6) | 1 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56.3 / 43.6 |
| scalp | Field | 2 (55 / 44.9) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 55 / 44.9 |
| test_bolus_standard | Loft | 2 (53.2 / 46.7) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 53.2 / 46.7 |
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
| chin | Loft | 16.4 / 16.4 (13.2%) rebuilt | **2.2** (2.73) | 15.8; 19.7 / 25.5 (0) | 28 (1.6) | **0.24**, 3.4 | 0.31, **3.3** | **52** | 0.07, **0.23** | **1211** (505, 0.25) | 0 | 32; **91** (20); 18 | **0.19** (3.1) / **0.00** (0); 26 | **8.8**; 0.4, -0.6 | thin for its size, noisy line, off the line, sharp lip, rough, thin flap, knife edge, thin end, curved line |
| chin | Field | 16.4 / 16.4 (13.2%) rebuilt | **3.0** (3.7) | 15.6; 19.3 / 25.9 (0) | 27 (1.8) | **0.24**, 3.4 | 0.28, 2.1 | **29** | 0.09, **0.27** | **1002** (560, 0.26) | 0 | 26; **54** (13); 24 | **0.01** (0.1) / **0.00** (0); 26 | **8.8**; 1.4, -2.5 | thin for its size, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line |
| ear | Loft | 16.2 / 16.2 (14.4%) rebuilt | 11.5 (12.98) | 14.8; 16.7 / 19.0 (0) | 13 (4.1) | **0.25**, **7.3** | 0.32, 0.8 | 0 | 0.03, 0.05 | 21 (14, 0.2) | 0 | 77; 0 (0); 0 | 1.04 (16.9) / 0.83 (13.4); 3 | 1.8; 0.1, 0.1 | noisy line |
| ear | Field | 16.2 / 16.2 (14.4%) rebuilt | 11.7 (13.13) | 14.8; 16.7 / 19.1 (0) | 13 (4.2) | **0.25**, **7.3** | 0.31, 0.8 | 0 | 0.04, 0.13 | 8 (6, 0.22) | 0 | 85; 0 (0); 0 | 1.03 (16.8) / 0.85 (13.8); 3 | 1.8; 0.4, -0.3 | noisy line |
| eye | Loft | 15.88 / 15.88 (17.5%) rebuilt | 14.5 (13.12) | 18.2; 16.6 / 19.9 (0) | 15 (3.3) | **0.29**, **5.2** | 0.37, **3.3** | 9 | 0.04, 0.07 | **151** (74, 0.16) | 0 | 73; 0 (0); 0 | 1.00 (15.9) / 1.04 (16.5); 0 | 3.5; 0.1, -0.1 | noisy line, off the line, thin flap |
| eye | Field | 15.88 / 15.88 (17.5%) rebuilt | 14.5 (13.13) | 18.3; 16.6 / 20.1 (0) | 13 (3.7) | **0.29**, **5.2** | 0.34, 1.1 | 4 | 0.06, 0.13 | **145** (70, 0.39) | 0 | 77; 0 (0); 0 | 1.00 (15.9) / 1.14 (18.1); 0 | 3.5; 0.0, -1.5 | noisy line, thin flap |
| larynx_large | Loft | 18.44 / 18.44 (6.9%) rebuilt | **1.8** (4.72) | 7.8; 20.7 / 30.1 (0) | 35 (1.3) | **0.28**, **6.5** | 0.35, **12.9** | **10** | **0.17**, **2.67** | **2623** (396, 0.31) | 0 | 26; **250** (25); 69 | **0.00** (0) / **0.00** (0); 22 | **21.4**; 0.0, -0.1 | thin for its size, noisy line, off the line, sharp lip, rough, thin flap, knife edge, thin end, curved line |
| larynx_large | Field | 18.44 / 18.44 (6.9%) rebuilt | 4.0 (10.7) | 7.6; 20.3 / 34.5 (0) | 32 (1.5) | **0.28**, **6.5** | 0.34, **6.0** | 4 | **0.11**, **0.26** | **1325** (421, 0.28) | 0 | 32; **140** (18); 18 | **0.11** (2.1) / **0.07** (1.4); 22 | **21.4**; 0.6, -1.7 | noisy line, off the line, rough, thin flap, knife edge, thin end, curved line |
| larynx_small | Loft | 16.37 / 16.37 (13.2%) rebuilt | 13.1 (16.26) | 14.2; 17.6 / 22.2 (0) | 21 (2.7) | **0.28**, **7.6** | 0.33, **7.0** | 5 | 0.09, 0.17 | **223** (39, 0.15) | 0 | 53; **41** (8); 0 | 0.98 (16.1) / 0.91 (15); 4 | **12.1**; 0.1, -0.1 | noisy line, off the line, thin flap, knife edge, curved line |
| larynx_small | Field | 16.37 / 16.37 (13.2%) rebuilt | 13.0 (16.22) | 14.7; 18.3 / 22.7 (0) | 20 (2.9) | **0.28**, **7.6** | 0.30, 2.3 | 5 | **0.11**, **0.25** | **411** (183, 0.49) | 0 | 59; **29** (6); 0 | 1.22 (20) / 0.94 (15.4); 4 | **12.1**; 1.6, -1.9 | noisy line, rough, thin flap, knife edge, curved line |
| nose | Loft | 15.79 / 15.79 (18.8%) rebuilt | 16.2 (13.64) | 18.8; 15.8 / 16.5 (0) | 14 (3.3) | **0.24**, **6.5** | 0.25, 0.4 | 0 | 0.03, 0.04 | 6 (3, 0.59) | 0 | 70; 0 (0); 0 | 0.96 (15.1) / 1.22 (19.3); 3 | 4.1; 0.1, -0.4 | noisy line |
| nose | Field | 15.79 / 15.79 (18.8%) rebuilt | 17.4 (14.62) | 19.0; 15.9 / 16.7 (0) | 14 (3.3) | **0.24**, **6.5** | 0.26, 0.6 | 0 | 0.05, 0.10 | 6 (3, 0.87) | 0 | 79; 0 (0); 0 | 0.98 (15.5) / 1.23 (19.4); 3 | 4.1; 0.0, -1.7 | noisy line |
| scalp | Loft | 17.27 / 17.27 (9.3%) rebuilt | 5.4 (9.97) | 9.9; 18.4 / 22.5 (0) | 20 (2.7) | 0.12, 0.4 | 0.18, 2.5 | **51** | 0.03, 0.14 | **1381** (810, 0.22) | 0 | 52; **111** (16); 0 | **0.44** (7.5) / 0.96 (16.6); 4 | **17.1**; 0.1, -2.0 | sharp lip, thin flap, knife edge, thin end, curved line |
| scalp | Field | 17.27 / 17.27 (9.3%) rebuilt | 9.4 (17.24) | 9.9; 18.4 / 22.1 (0) | 22 (2.1) | 0.12, 0.4 | 0.13, 1.4 | 1 | 0.07, 0.15 | **695** (579, 0.22) | 0 | 62; 0 (0); 0 | 0.95 (16.4) / 0.82 (14.1); 4 | **17.1**; 1.0, -3.7 | thin flap, curved line |
| test_bolus_standard | Loft | 17.02 / 17.02 (10.1%) rebuilt | 10.1 (17) | 10.8; 18.3 / 24.2 (0) | **10** (5.2) | 0.17, 3.2 | 0.16, 0.3 | 0 | 0.01, 0.03 | 9 (5, 0.31) | 0 | 81; 0 (0); 0 | 0.99 (16.9) / 1.04 (17.6); 1 | 3.7; 0.1, -0.4 | would tip |
| test_bolus_standard | Field | 17.02 / 17.02 (10.1%) rebuilt | 10.1 (17.08) | 10.9; 18.4 / 24.1 (0) | **9** (5.5) | 0.17, 3.2 | 0.16, 0.3 | 0 | 0.02, 0.10 | 7 (5, 0.23) | 0 | 87; 0 (0); 0 | 1.03 (17.6) / 1.08 (18.4); 1 | 3.7; 0.3, -1.2 | would tip |

## Height field: where the body is really parted

Every other sweep's flange starts at the traced line, so it parts the body on it. A height field parts the body
where its surface meets the skin, which is the traced line only where the surface was held to it. The rim wall
is the strip between the rim's two creases, about a millimetre wide; the traced line's own figure beside it is
what the test makes of a line known to be in the wall.

| body | slope limit ° | held to the line (within mm) | cell mm | parted along mm (traced mm) | off the traced line: mean / p90 / max mm | % of its length past 1 mm | % past 3 mm | % outside the rim wall (the traced line by the same test) |
|---|---|---|---|---|---|---|---|---|
| chin | 90 | yes (its range in a cell) | 1 | 299 (291) | 0.23 / 0.46 / 2.1 | 2.1 | 0 | 9.2 (4.4) |
| ear | 90 | yes (its range in a cell) | 1 | 265 (260) | 0.1 / 0.21 / 0.9 | 0 | 0 | 14.7 (8.9) |
| eye | 90 | yes (its range in a cell) | 1 | 176 (174) | 0.16 / 0.34 / 1.1 | 1.1 | 0 | 17.6 (14.6) |
| larynx_large | 90 | yes (its range in a cell) | 1 | 1024 (965) | 0.75 / 2.56 / 6 | 19.8 | 8.9 | 5 (3.4) |
| larynx_small | 90 | yes (its range in a cell) | 1 | 513 (489) | 0.36 / 0.93 / 2.3 | 8 | 0 | 61.5 (57.5) |
| nose | 90 | yes (its range in a cell) | 1 | 170 (169) | 0.19 / 0.42 / 0.6 | 0 | 0 | 6.4 (6) |
| scalp | 90 | yes (its range in a cell) | 1 | 504 (500) | 0.17 / 0.36 / 1.4 | 0.6 | 0 | 10.7 (11.1) |
| test_bolus_standard | 90 | yes (its range in a cell) | 1 | 414 (413) | 0.06 / 0.13 / 0.3 | 0 | 0 | 14.2 (14.5) |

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
| chin | Loft | 13313 | 176 / 542 | 5.4 | 661 | 5 | 9 (0.1), 0 (0) |
| chin | Field | 13313 | 164 / 598 | 5.7 | 705 | 5.3 | 9 (0.1), 0 (0) |
| ear | Loft | 11035 | 132 / 144 | 2.5 | 95 | 0.9 | 5 (0), 5 (0) |
| ear | Field | 11035 | 135 / 148 | 2.6 | 99 | 0.9 | 5 (0), 5 (0) |
| eye | Loft | 4711 | 134 / 190 | 6.9 | 200 | 4.2 | 7 (0.1), 0 (0) |
| eye | Field | 4711 | 141 / 191 | 7.1 | 206 | 4.4 | 7 (0.1), 0 (0) |
| larynx_large | Loft | 44343 | 2248 / 2306 | 10.3 | 3652 | 8.2 | 871 (2), 562 (1.3) |
| larynx_large | Field | 44343 | 2292 / 1719 | 9 | 3195 | 7.2 | 871 (2), 562 (1.3) |
| larynx_small | Loft | 13617 | 432 / 184 | 4.5 | 305 | 2.2 | 20 (0.1), 7 (0) |
| larynx_small | Field | 13617 | 691 / 169 | 6.3 | 512 | 3.8 | 20 (0.1), 7 (0) |
| nose | Loft | 5950 | 35 / 105 | 2.4 | 38 | 0.6 | 4 (0.1), 0 (0) |
| nose | Field | 5950 | 22 / 100 | 2.1 | 35 | 0.6 | 4 (0.1), 0 (0) |
| scalp | Loft | 41998 | 1126 / 1 | 2.7 | 983 | 2.3 | 5 (0), 0 (0) |
| scalp | Field | 41998 | 1146 / 1 | 2.7 | 1003 | 2.4 | 5 (0), 0 (0) |
| test_bolus_standard | Loft | 32727 | 581 / 622 | 3.7 | 385 | 1.2 | 39 (0.1), 0 (0) |
| test_bolus_standard | Field | 32727 | 585 / 634 | 3.7 | 398 | 1.2 | 39 (0.1), 0 (0) |

## Where the verdict and what Apply returns disagree, and why each fails

- **larynx_large / Loft** - REFUSE: specks; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 2789.3 mm² facing away, 71.2° off the axis.
- **larynx_large / Field** - REFUSE: specks. Apply: refused: Split.Specks. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **larynx_small / Loft** - REFUSE: specks. Apply: refused: Split.Specks. Best other direction leaves 0 mm² facing away, 13.4° off the axis.
- **larynx_small / Field** - REFUSE: specks. Apply: refused: Split.Specks. Best other direction leaves 0 mm² facing away, 0.9° off the axis.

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
| chin | Loft | upper | 307 (2) | 8 (34) | 0.314 / 0.78 / 1.48 | 6.2 | 421 | 0.23 / 3.3 | (46.3, 17.3, -20.4) | 38 / 111 | 3 / 14 |
| chin | Loft | lower | 313 (1) | 1 (5) | 0.295 / 0.69 / 1.25 | 7.3 | 366 | 0.37 / 3.3 | (46.2, 17.3, -20.5) | 10 / 29 | 52 / 59 |
| chin | Field | upper | 299 (1) | 0 (0) | 0.281 / 0.68 / 1.39 | 6 | 304 | 0.24 / 2 | (-44.6, 17.1, -20.5) | 32 / 144 | 8 / 19 |
| chin | Field | lower | 299 (1) | 1 (3) | 0.281 / 0.7 / 1.44 | 5.7 | 304 | 0.25 / 2.1 | (-44.7, 17.1, -20.5) | 26 / 38 | 29 / 61 |
| ear | Loft | upper | 222 (5) | 8 (19) | 0.301 / 0.58 / 1.06 | 11.3 | 414 | 0.1 / 0.8 | (-2.5, 37, -10.7) | 73 / 92 | 0 / 0 |
| ear | Loft | lower | 227 (2) | 3 (11) | 0.318 / 0.67 / 1.13 | 11.5 | 470 | 0.1 / 0.8 | (-2.5, 37, -11) | 71 / 90 | 0 / 0 |
| ear | Field | upper | 235 (2) | 1 (0) | 0.313 / 0.66 / 1.14 | 11 | 448 | 0.12 / 0.8 | (-2.2, 36.9, -10.6) | 78 / 94 | 0 / 0 |
| ear | Field | lower | 236 (1) | 0 (0) | 0.315 / 0.65 / 1.13 | 12.3 | 474 | 0.11 / 0.8 | (-2.2, 37, -11.1) | 71 / 88 | 0 / 0 |
| eye | Loft | upper | 179 (2) | 2 (7) | 0.370 / 0.8 / 1.45 | 9 | 346 | 0.19 / 3.3 | (19.8, -4.6, -16.8) | 33 / 94 | 9 / 11 |
| eye | Loft | lower | 183 (2) | 1 (0) | 0.344 / 0.72 / 1.26 | 8.2 | 376 | 0.18 / 2.6 | (20.3, -5.2, -15.8) | 60 / 86 | 0 / 3 |
| eye | Field | upper | 173 (1) | 0 (0) | 0.316 / 0.71 / 1.04 | 8.7 | 281 | 0.17 / 1.1 | (21.3, -6.3, -14.2) | 69 / 98 | 4 / 7 |
| eye | Field | lower | 174 (1) | 0 (0) | 0.342 / 0.77 / 1.14 | 9.2 | 304 | 0.17 / 1.1 | (-15.3, -2.9, 18) | 60 / 82 | 0 / 2 |
| larynx_large | Loft | upper | 1059 (11) | 44 (61) | 0.354 / 0.73 / 1.66 | 9.5 | 435 | 1.57 / 12.5 | (102.2, 2.3, -35.4) | 33 / 86 | 9 / 20 |
| larynx_large | Loft | lower | 1080 (7) | 32 (66) | 0.341 / 0.72 / 1.85 | 8.5 | 478 | 1.54 / 12.9 | (102.1, 2.5, -35) | 30 / 88 | 10 / 15 |
| larynx_large | Field | upper | 1019 (3) | 2 (4) | 0.345 / 0.71 / 1.4 | 10 | 443 | 0.75 / 6 | (46.3, -29.5, 39.7) | 38 / 86 | 4 / 18 |
| larynx_large | Field | lower | 1019 (3) | 1 (0) | 0.345 / 0.74 / 1.5 | 10.2 | 437 | 0.75 / 6 | (46.3, -29.7, 39.6) | 55 / 96 | 1 / 4 |
| larynx_small | Loft | upper | 495 (5) | 4 (4) | 0.291 / 0.56 / 0.97 | 10.9 | 372 | 0.61 / 7 | (-36.2, 0.3, 7.9) | 42 / 89 | 5 / 12 |
| larynx_small | Loft | lower | 532 (7) | 22 (56) | 0.334 / 0.62 / 1.98 | 11.3 | 468 | 0.55 / 7 | (-36.3, 0.2, 7.4) | 64 / 102 | 0 / 2 |
| larynx_small | Field | upper | 499 (4) | 0 (0) | 0.304 / 0.58 / 1.39 | 11.4 | 402 | 0.37 / 2.3 | (-30.9, -3, 6.8) | 44 / 84 | 5 / 10 |
| larynx_small | Field | lower | 499 (5) | 8 (7) | 0.304 / 0.58 / 1.38 | 11.8 | 405 | 0.38 / 2.2 | (-30.9, -3, 6.9) | 56 / 99 | 2 / 6 |
| nose | Loft | upper | 164 (2) | 0 (0) | 0.252 / 0.47 / 0.75 | 8.6 | 200 | 0.08 / 0.4 | (-0.6, 10.2, -26.1) | 80 / 95 | 0 / 0 |
| nose | Loft | lower | 163 (2) | 0 (0) | 0.252 / 0.48 / 0.73 | 9.2 | 198 | 0.08 / 0.4 | (-0.5, 10.1, -26.1) | 72 / 89 | 0 / 0 |
| nose | Field | upper | 162 (2) | 0 (0) | 0.258 / 0.5 / 0.75 | 9.2 | 224 | 0.19 / 0.6 | (-20.5, -0.1, -5.6) | 83 / 94 | 0 / 0 |
| nose | Field | lower | 162 (2) | 0 (0) | 0.258 / 0.49 / 0.73 | 9.9 | 223 | 0.19 / 0.5 | (-20.5, -0.2, -5.6) | 76 / 87 | 0 / 0 |
| scalp | Loft | upper | 511 (1) | 1 (3) | 0.152 / 0.29 / 0.92 | 3.1 | 185 | 0.27 / 2.5 | (-75.3, -53.7, -22.5) | 9 / 30 | 51 / 76 |
| scalp | Loft | lower | 568 (9) | 20 (39) | 0.177 / 0.31 / 1.65 | 3.3 | 381 | 0.12 / 2.5 | (-75.3, -53.8, -22.5) | 94 / 117 | 0 / 0 |
| scalp | Field | upper | 505 (1) | 0 (0) | 0.133 / 0.16 / 1.22 | 0.4 | 124 | 0.21 / 1.4 | (74.6, -54.7, -24.8) | 35 / 45 | 1 / 51 |
| scalp | Field | lower | 504 (1) | 1 (2) | 0.133 / 0.16 / 1.24 | 0.4 | 124 | 0.17 / 1.3 | (74.4, -54.6, -25.4) | 118 / 139 | 0 / 0 |
| test_bolus_standard | Loft | upper | 398 (4) | 5 (18) | 0.159 / 0.32 / 0.65 | 5.5 | 304 | 0.06 / 0.2 | (-54.4, 9.9, -33.7) | 75 / 86 | 0 / 0 |
| test_bolus_standard | Loft | lower | 392 (2) | 1 (9) | 0.161 / 0.33 / 0.61 | 4.6 | 194 | 0.06 / 0.3 | (-54.8, 10, -33.4) | 75 / 103 | 0 / 0 |
| test_bolus_standard | Field | upper | 391 (2) | 1 (9) | 0.161 / 0.34 / 0.64 | 5.1 | 208 | 0.08 / 0.3 | (-54.8, 10, -33.4) | 78 / 92 | 0 / 0 |
| test_bolus_standard | Field | lower | 391 (2) | 1 (9) | 0.161 / 0.34 / 0.66 | 4.9 | 207 | 0.07 / 0.3 | (-54.7, 9.9, -33.5) | 75 / 88 | 0 / 0 |

### Mating face roughness

| body | sweep | half | mating face mm² | RMS / p99 / max mm | along the axis: RMS / p99 mm | roughest 2 mm patch RMS mm | at | % not measured |
|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 10004 | 0.015 / 0.07 / 0.45 | 0.026 / 0.1 | 0.23 | (-43.5, 17.5, -18.7) | 0 |
| chin | Loft | lower | 9938 | 0.014 / 0.07 / 0.27 | 0.025 / 0.09 | 0.09 | (42.3, 14.8, -21.9) | 0 |
| chin | Field | upper | 9636 | 0.020 / 0.09 / 0.75 | 0.027 / 0.11 | 0.24 | (-24.3, -12.8, -27.4) | 0 |
| chin | Field | lower | 9613 | 0.020 / 0.09 / 0.8 | 0.027 / 0.11 | 0.27 | (-24.3, -12.7, -27.3) | 0 |
| ear | Loft | upper | 6688 | 0.007 / 0.03 / 0.11 | 0.007 / 0.03 | 0.05 | (0.3, 31.9, -0.8) | 0 |
| ear | Loft | lower | 6688 | 0.006 / 0.03 / 0.11 | 0.007 / 0.03 | 0.04 | (0.5, 31.5, -0.6) | 0 |
| ear | Field | upper | 6692 | 0.011 / 0.04 / 0.38 | 0.011 / 0.04 | 0.12 | (-5.4, 34.6, -25.2) | 0 |
| ear | Field | lower | 6690 | 0.010 / 0.04 / 0.44 | 0.011 / 0.04 | 0.13 | (0.6, 31.2, -0.5) | 0 |
| eye | Loft | upper | 5293 | 0.011 / 0.04 / 0.16 | 0.012 / 0.05 | 0.06 | (21.6, -6, -14.8) | 0 |
| eye | Loft | lower | 5294 | 0.011 / 0.04 / 0.19 | 0.012 / 0.05 | 0.07 | (21.3, -6.2, -14.3) | 0 |
| eye | Field | upper | 5251 | 0.013 / 0.06 / 0.34 | 0.014 / 0.07 | 0.12 | (10.9, 2.2, -23.4) | 0 |
| eye | Field | lower | 5245 | 0.014 / 0.06 / 0.34 | 0.015 / 0.07 | 0.13 | (10.5, 2.2, -23.6) | 0 |
| larynx_large | Loft | upper | 36020 | 0.042 / 0.17 / 2.78 | 0.185 / 0.69 | 2.67 | (65.2, -15.2, -58.3) | 0 |
| larynx_large | Loft | lower | 36038 | 0.042 / 0.17 / 1.27 | 0.181 / 0.69 | 0.44 | (-48.2, 7.5, 61.8) | 0 |
| larynx_large | Field | upper | 30187 | 0.024 / 0.11 / 0.66 | 0.111 / 0.36 | 0.26 | (-96.4, 32.1, -6.8) | 0 |
| larynx_large | Field | lower | 30209 | 0.024 / 0.11 / 0.66 | 0.111 / 0.37 | 0.25 | (-41, -18.4, 14.5) | 0 |
| larynx_small | Loft | upper | 11195 | 0.019 / 0.08 / 0.32 | 0.027 / 0.12 | 0.15 | (-1.8, 12.6, -12.6) | 0 |
| larynx_small | Loft | lower | 11219 | 0.019 / 0.09 / 0.52 | 0.027 / 0.12 | 0.17 | (33.7, -26.1, -16.5) | 0 |
| larynx_small | Field | upper | 11226 | 0.024 / 0.11 / 0.51 | 0.034 / 0.16 | 0.21 | (25.6, 11.7, -45.2) | 0 |
| larynx_small | Field | lower | 11252 | 0.024 / 0.11 / 1.04 | 0.035 / 0.16 | 0.25 | (34.1, -25, -19.3) | 0 |
| nose | Loft | upper | 4297 | 0.009 / 0.03 / 0.12 | 0.009 / 0.03 | 0.04 | (-2, 9.7, -24.3) | 0 |
| nose | Loft | lower | 4293 | 0.009 / 0.03 / 0.11 | 0.009 / 0.03 | 0.03 | (-2.1, 9.5, -24.5) | 0 |
| nose | Field | upper | 4219 | 0.010 / 0.05 / 0.29 | 0.011 / 0.05 | 0.09 | (20.1, 2.9, -6) | 0 |
| nose | Field | lower | 4217 | 0.011 / 0.05 / 0.31 | 0.011 / 0.05 | 0.1 | (9.9, 11.3, -25.7) | 0 |
| scalp | Loft | upper | 14865 | 0.008 / 0.03 / 0.19 | 0.010 / 0.04 | 0.09 | (75.3, -54.3, -24.7) | 0 |
| scalp | Loft | lower | 14987 | 0.009 / 0.03 / 0.38 | 0.010 / 0.04 | 0.14 | (-72.8, -54.9, -24.1) | 0 |
| scalp | Field | upper | 14634 | 0.015 / 0.07 / 0.4 | 0.019 / 0.09 | 0.15 | (75.2, -55.3, -25.9) | 0 |
| scalp | Field | lower | 14694 | 0.015 / 0.07 / 0.3 | 0.019 / 0.09 | 0.13 | (75, -55.3, -24.8) | 0 |
| test_bolus_standard | Loft | upper | 14678 | 0.003 / 0.01 / 0.06 | 0.003 / 0.01 | 0.02 | (55, 9.7, 29.2) | 0 |
| test_bolus_standard | Loft | lower | 14677 | 0.003 / 0.01 / 0.04 | 0.003 / 0.01 | 0.03 | (54.2, 9.5, 29) | 0 |
| test_bolus_standard | Field | upper | 14586 | 0.006 / 0.02 / 0.37 | 0.006 / 0.02 | 0.1 | (-61.2, 14.7, -14.6) | 0 |
| test_bolus_standard | Field | lower | 14582 | 0.006 / 0.02 / 0.34 | 0.006 / 0.02 | 0.1 | (-61.4, 14.6, -15.3) | 0 |

### Thin parts

The uncut mould's own row comes first for each body: what was thin before the split.

| body | sweep | half | skin mm² | under 1 mm: mm² (%) | of it made by the cut: mm² (%) | that against cavity / outer wall / channel / more mating face mm² | under 2 mm: mm² (%) | of it made by the cut: mm² (%) | patches the cut made | largest: mm², median mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | uncut mould | - | 61483 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| chin | Loft | upper | 38945 | 235.5 (0.6) | 235.5 (0.6) | 134 / 102 / 0 / 0 | 409.3 (1.05) | 409.3 (1.05) | 4 | 133.5, 0.4 | (-2.9, -16, -22.1) |
| chin | Loft | lower | 42347 | 975.6 (2.3) | 975.6 (2.3) | 670 / 306 / 0 / 0 | 1419.9 (3.35) | 1419.9 (3.35) | 6 | 504.7, 0.25 | (-8.6, 15, 31.4) |
| chin | Field | upper | 37518 | 313.7 (0.84) | 313.7 (0.84) | 170 / 144 / 0 / 0 | 754.7 (2.01) | 754.7 (2.01) | 4 | 169.5, 0.22 | (1.7, -15.3, -22.1) |
| chin | Field | lower | 43117 | 688.6 (1.6) | 688.5 (1.6) | 561 / 128 / 0 / 0 | 1067.2 (2.48) | 1067.2 (2.48) | 4 | 559.5, 0.26 | (23.1, 15.3, 22) |
| ear | uncut mould | - | 49749 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| ear | Loft | upper | 31514 | 14.4 (0.05) | 14.4 (0.05) | 1 / 0 / 14 / 0 | 15.9 (0.05) | 15.9 (0.05) | 1 | 13.6, 0.2 | (0.2, -16.3, 52.4) |
| ear | Loft | lower | 31541 | 6.5 (0.02) | 6.5 (0.02) | 7 / 0 / 0 / 0 | 8.9 (0.03) | 8.9 (0.03) | 1 | 6, 0.33 | (-5.2, 33.8, -26.2) |
| ear | Field | upper | 31496 | 6.4 (0.02) | 6.4 (0.02) | 0 / 0 / 6 / 0 | 6.9 (0.02) | 6.9 (0.02) | 1 | 6.1, 0.22 | (0.2, -16.5, 52.8) |
| ear | Field | lower | 31566 | 1.3 (0) | 1.3 (0) | 1 / 0 / 0 / 0 | 4.8 (0.02) | 4.8 (0.02) | 0 | - | - |
| eye | uncut mould | - | 30717 | 0.1 (0) | - | - | 0.1 (0) | - | - | - | - |
| eye | Loft | upper | 20184 | 73.7 (0.37) | 73.7 (0.37) | 74 / 0 / 0 / 0 | 75.1 (0.37) | 75.1 (0.37) | 1 | 73.7, 0.16 | (16.9, -2.9, -18.6) |
| eye | Loft | lower | 21054 | 77.3 (0.37) | 77.2 (0.37) | 30 / 0 / 47 / 0 | 84.9 (0.4) | 84.9 (0.4) | 7 | 26.2, 0.24 | (-20.3, -2.3, 38.6) |
| eye | Field | upper | 19878 | 70.7 (0.36) | 70.7 (0.36) | 71 / 0 / 0 / 0 | 100.5 (0.51) | 100.5 (0.51) | 1 | 70.3, 0.39 | (16.9, -4.1, -18.1) |
| eye | Field | lower | 21275 | 74.7 (0.35) | 74.6 (0.35) | 23 / 0 / 52 / 0 | 116.4 (0.55) | 116.3 (0.55) | 6 | 30.5, 0.12 | (-20.6, -2, 36.6) |
| larynx_large | uncut mould | - | 191788 | 1.9 (0) | - | - | 1.9 (0) | - | - | - | - |
| larynx_large | Loft | upper | 129852 | 1417.1 (1.09) | 1414.9 (1.09) | 741 / 575 / 43 / 57 | 2559.4 (1.97) | 2556 (1.97) | 38 | 396.2, 0.31 | (47.8, -1.1, 32.1) |
| larynx_large | Loft | lower | 133694 | 1207.7 (0.9) | 1207.7 (0.9) | 692 / 454 / 52 / 10 | 2154 (1.61) | 2154 (1.61) | 18 | 314.8, 0.32 | (86.6, -4.9, -42) |
| larynx_large | Field | upper | 126291 | 777.7 (0.62) | 776.8 (0.62) | 687 / 58 / 26 / 6 | 1949.2 (1.54) | 1946.8 (1.54) | 25 | 421.3, 0.28 | (16.4, -25.8, -8.1) |
| larynx_large | Field | lower | 125703 | 548.5 (0.44) | 548.5 (0.44) | 165 / 366 / 16 / 3 | 999.1 (0.79) | 999.1 (0.79) | 23 | 261.4, 0.34 | (-1.4, 5.6, 66.5) |
| larynx_small | uncut mould | - | 72186 | 15.1 (0.02) | - | - | 22.3 (0.03) | - | - | - | - |
| larynx_small | Loft | upper | 45546 | 147.8 (0.32) | 143.5 (0.32) | 111 / 33 / 0 / 0 | 209.5 (0.46) | 202.8 (0.45) | 9 | 39.3, 0.15 | (42.5, -1.3, 19.5) |
| larynx_small | Loft | lower | 48924 | 88.7 (0.18) | 79.1 (0.16) | 54 / 0 / 25 / 0 | 129.5 (0.26) | 115.2 (0.24) | 7 | 19.3, 0.37 | (-26.6, 0.1, 35.9) |
| larynx_small | Field | upper | 46181 | 365.7 (0.79) | 362.1 (0.78) | 253 / 14 / 95 / 0 | 801.2 (1.74) | 795.1 (1.72) | 13 | 182.8, 0.49 | (-32.9, -4.9, 6) |
| larynx_small | Field | lower | 48382 | 57.2 (0.12) | 48.8 (0.1) | 37 / 0 / 12 / 0 | 111.8 (0.23) | 100.7 (0.21) | 7 | 11.9, 0.21 | (-24.9, 0.4, 33.8) |
| nose | uncut mould | - | 31934 | 0.2 (0) | - | - | 0.2 (0) | - | - | - | - |
| nose | Loft | upper | 18385 | 0.3 (0) | 0.3 (0) | 0 / 0 / 0 / 0 | 0.3 (0) | 0.3 (0) | 0 | - | - |
| nose | Loft | lower | 22084 | 5.6 (0.03) | 5.4 (0.02) | 5 / 0 / 1 / 0 | 5.6 (0.03) | 5.4 (0.02) | 1 | 3.3, 0.59 | (-17.6, 6.7, 15.5) |
| nose | Field | upper | 18156 | 3.5 (0.02) | 3.5 (0.02) | 4 / 0 / 0 / 0 | 4.7 (0.03) | 4.7 (0.03) | 1 | 3.4, 0.87 | (-20.1, -2.4, 1.5) |
| nose | Field | lower | 22160 | 2.7 (0.01) | 2.5 (0.01) | 3 / 0 / 0 / 0 | 4.6 (0.02) | 4.5 (0.02) | 1 | 2, 0.52 | (-17.9, 6.9, 15.4) |
| scalp | uncut mould | - | 152711 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| scalp | Loft | upper | 88073 | 1381.1 (1.57) | 1381.1 (1.57) | 1190 / 192 / 0 / 0 | 1749.8 (1.99) | 1749.8 (1.99) | 8 | 810, 0.22 | (0.9, -5.8, 59.2) |
| scalp | Loft | lower | 94298 | 0 (0) | 0 (0) | 0 / 0 / 0 / 0 | 0 (0) | 0 (0) | 0 | - | - |
| scalp | Field | upper | 89306 | 694.5 (0.78) | 694.5 (0.78) | 695 / 0 / 0 / 0 | 1181.4 (1.32) | 1181.4 (1.32) | 11 | 578.7, 0.22 | (-2.5, -5.9, 59.1) |
| scalp | Field | lower | 92608 | 0 (0) | 0 (0) | 0 / 0 / 0 / 0 | 0 (0) | 0 (0) | 0 | - | - |
| test_bolus_standard | uncut mould | - | 120197 | 0.1 (0) | - | - | 0.1 (0) | - | - | - | - |
| test_bolus_standard | Loft | upper | 72128 | 6.3 (0.01) | 6.1 (0.01) | 0 / 0 / 6 / 0 | 7.2 (0.01) | 7.1 (0.01) | 1 | 5.1, 0.31 | (40.9, 4.1, 80.8) |
| test_bolus_standard | Loft | lower | 77304 | 3.3 (0) | 3.3 (0) | 3 / 0 / 0 / 0 | 3.3 (0) | 3.3 (0) | 1 | 3, 0.2 | (-61.9, 14.4, -13.1) |
| test_bolus_standard | Field | upper | 71847 | 0.1 (0) | 0 (0) | 0 / 0 / 0 / 0 | 0.1 (0) | 0 (0) | 0 | - | - |
| test_bolus_standard | Field | lower | 77397 | 6.9 (0.01) | 6.9 (0.01) | 7 / 0 / 0 / 0 | 14.4 (0.02) | 14.4 (0.02) | 1 | 4.9, 0.23 | (-62.2, 13.9, -12.3) |

### Land: from the traced line to the outer wall, across the mating face

| body | sweep | half | least mm | at | p10 mm | median mm | % of line under 1 mm | % under 2 mm | % enclosed | % off the face |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 18.45 | (43.5, 17.4, -15.6) | 19.7 | 25.5 | 0 | 0 | 1 | 0 |
| chin | Loft | lower | 18.45 | (43.5, 17.4, -15.6) | 19.7 | 25.5 | 0 | 0 | 0 | 0.3 |
| chin | Field | upper | 18.8 | (43.5, 17.4, -14.6) | 19.3 | 26 | 0 | 0 | 0 | 0 |
| chin | Field | lower | 18.81 | (43.5, 17.4, -15.6) | 19.3 | 25.9 | 0 | 0 | 0 | 0 |
| ear | Loft | upper | 15.98 | (-4.2, -36.9, 8.9) | 16.7 | 19.2 | 0 | 0 | 1.2 | 9.2 |
| ear | Loft | lower | 15.98 | (-4.2, -36.9, 8.9) | 16.7 | 19 | 0 | 0 | 0.4 | 9.2 |
| ear | Field | upper | 16 | (-4.2, -36.9, 8.9) | 16.7 | 19.1 | 0 | 0 | 0 | 9.2 |
| ear | Field | lower | 16 | (-4.2, -36.9, 8.9) | 16.7 | 19.1 | 0 | 0 | 0 | 9.2 |
| eye | Loft | upper | 15.67 | (23.1, -6.1, -10.8) | 16.6 | 19.9 | 0 | 0 | 0 | 0 |
| eye | Loft | lower | 15.68 | (23.1, -6.1, -10.8) | 16.6 | 19.9 | 0 | 0 | 0 | 0 |
| eye | Field | upper | 15.67 | (23.1, -6.1, -10.8) | 16.6 | 20.1 | 0 | 0 | 0 | 0 |
| eye | Field | lower | 15.67 | (23.1, -6.1, -10.8) | 16.6 | 20.1 | 0 | 0 | 0 | 0 |
| larynx_large | Loft | upper | 18.68 | (-51.4, -12.5, 47.9) | 20.7 | 30.4 | 0 | 0 | 24.1 | 11 |
| larynx_large | Loft | lower | 18.67 | (-51.4, -12.5, 47.9) | 20.8 | 30.1 | 0 | 0 | 21.1 | 11.2 |
| larynx_large | Field | upper | 18.56 | (114.4, 4.9, -42.2) | 20.3 | 34.5 | 0 | 0 | 11.7 | 6.9 |
| larynx_large | Field | lower | 18.56 | (114.4, 4.9, -42.2) | 20.3 | 34.6 | 0 | 0 | 11.7 | 6.8 |
| larynx_small | Loft | upper | 17.19 | (38.4, -24.1, 3.4) | 17.6 | 22.2 | 0 | 0 | 32.4 | 4.7 |
| larynx_small | Loft | lower | 17.18 | (-4.6, 16.1, 44.8) | 17.8 | 22.6 | 0 | 0 | 43.5 | 0 |
| larynx_small | Field | upper | 17.09 | (-4.6, 16.1, 44.8) | 18.4 | 22.8 | 0 | 0 | 31.6 | 0 |
| larynx_small | Field | lower | 17.1 | (-4.6, 16.1, 44.8) | 18.3 | 22.7 | 0 | 0 | 32.7 | 0 |
| nose | Loft | upper | 15.66 | (-20.4, -2.4, -2.9) | 15.8 | 16.5 | 0 | 0 | 0 | 0 |
| nose | Loft | lower | 15.65 | (-20.4, -2.4, -2.9) | 15.8 | 16.5 | 0 | 0 | 0 | 0 |
| nose | Field | upper | 15.62 | (20.7, 8.8, 17.5) | 15.9 | 16.7 | 0 | 0 | 0 | 0 |
| nose | Field | lower | 15.63 | (20.7, 8.8, 17.5) | 15.9 | 16.7 | 0 | 0 | 0 | 0 |
| scalp | Loft | upper | 17.64 | (-2.6, 1.9, -59.4) | 18.4 | 22.5 | 0 | 0 | 0 | 0 |
| scalp | Loft | lower | 17.63 | (-2.6, 1.9, -59.4) | 18.4 | 22.7 | 0 | 0 | 2.2 | 0 |
| scalp | Field | upper | 17.62 | (-2.6, 1.9, -59.4) | 18.4 | 22.1 | 0 | 0 | 0 | 0 |
| scalp | Field | lower | 17.63 | (-2.6, 1.9, -59.4) | 18.4 | 22.1 | 0 | 0 | 0.2 | 0 |
| test_bolus_standard | Loft | upper | 16.8 | (-65.1, 12.4, -0) | 18.3 | 24.2 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Loft | lower | 16.8 | (-65.1, 12.4, -0) | 18.3 | 24.2 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Field | upper | 16.82 | (-65.1, 12.4, -0) | 18.4 | 24.1 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Field | lower | 16.82 | (-65.1, 12.4, -0) | 18.4 | 24.1 | 0 | 0 | 0 | 0 |

### Thin for its size: each half's thinnest section against its own longest side

| body | sweep | half | half, mm | longest side mm | thinnest section mm | % of the longest side | at | that stretch mm² | half the wall is under mm | % of the longest side | land p10 mm | % of the longest side |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 124.2 × 65.2 × 105.7 | 124.2 | 6.11 | 4.9 | (47.8, 28.1, 45) | 590 | 24.89 | 20 | 19.7 | 15.9 |
| chin | Loft | lower | 124.2 × 63.5 × 105.7 | 124.2 | 2.73 | 2.2 | (8.6, -29.5, -49.7) | 843 | 23.59 | 19 | 19.7 | 15.8 |
| chin | Field | upper | 124.2 × 57.3 × 105.7 | 124.2 | 3.7 | 3 | (4.7, 31.3, 50.2) | 1195 | 25.36 | 20.4 | 19.3 | 15.6 |
| chin | Field | lower | 124.2 × 65.7 × 105.7 | 124.2 | 7.6 | 6.1 | (-17.6, 15.3, 25) | 875 | 23.78 | 19.1 | 19.3 | 15.6 |
| ear | Loft | upper | 28.2 × 106 × 112.5 | 112.5 | 16.14 | 14.4 | (-4.7, -47.6, 1.1) | 614 | 20.58 | 18.3 | 16.7 | 14.8 |
| ear | Loft | lower | 31.2 × 106 × 112.5 | 112.5 | 12.98 | 11.5 | (3.3, 45.5, 25.5) | 633 | 19.12 | 17 | 16.7 | 14.9 |
| ear | Field | upper | 27.7 × 106 × 112.5 | 112.5 | 16.07 | 14.3 | (-4.3, -48.3, -2.6) | 643 | 20.52 | 18.2 | 16.7 | 14.8 |
| ear | Field | lower | 31.6 × 106 × 112.5 | 112.5 | 13.13 | 11.7 | (2.4, 45.6, 20.1) | 661 | 19.05 | 16.9 | 16.7 | 14.8 |
| eye | Loft | upper | 78.5 × 30.8 × 90.7 | 90.7 | 13.4 | 14.8 | (-34, -5, 11) | 437 | 21.09 | 23.2 | 16.6 | 18.2 |
| eye | Loft | lower | 78.5 × 30.6 × 90.7 | 90.7 | 13.12 | 14.5 | (33.3, -10.3, 13.6) | 340 | 21.17 | 23.3 | 16.6 | 18.2 |
| eye | Field | upper | 78.4 × 30.4 × 90.7 | 90.7 | 13.13 | 14.5 | (-34.1, -4.8, 7) | 491 | 21.57 | 23.8 | 16.6 | 18.4 |
| eye | Field | lower | 78.5 × 30.3 × 90.7 | 90.7 | 14.36 | 15.8 | (34.2, -7.2, 4.6) | 356 | 21.4 | 23.6 | 16.6 | 18.3 |
| larynx_large | Loft | upper | 265.8 × 94.4 × 147.3 | 265.8 | 4.72 | 1.8 | (63.1, 57.2, 40.9) | 1073 | 28.5 | 10.7 | 20.7 | 7.8 |
| larynx_large | Loft | lower | 265.8 × 113.4 × 147.3 | 265.8 | 6.62 | 2.5 | (107.7, -17.1, -56.5) | 1490 | 45.45 | 17.1 | 20.8 | 7.8 |
| larynx_large | Field | upper | 265.8 × 97.1 × 147.3 | 265.8 | 10.7 | 4 | (-31.8, -26.8, 22.5) | 2916 | 31.28 | 11.8 | 20.3 | 7.6 |
| larynx_large | Field | lower | 265.8 × 100.5 × 147.3 | 265.8 | 11.24 | 4.2 | (0, 4.9, 65.5) | 2004 | 45.22 | 17 | 20.3 | 7.6 |
| larynx_small | Loft | upper | 115 × 77.9 × 124.4 | 124.4 | 16.26 | 13.1 | (-45.7, 14.9, -34.7) | 648 | 27.86 | 22.4 | 17.6 | 14.2 |
| larynx_small | Loft | lower | 115.4 × 66.2 × 124.4 | 124.4 | 16.82 | 13.5 | (43.1, -29.5, -13.7) | 402 | 31.89 | 25.6 | 17.8 | 14.3 |
| larynx_small | Field | upper | 114.6 × 75.4 × 124.4 | 124.4 | 16.54 | 13.3 | (-34.4, -5.9, 4.7) | 473 | 29.24 | 23.5 | 18.4 | 14.8 |
| larynx_small | Field | lower | 114.7 × 67 × 124.4 | 124.4 | 16.22 | 13 | (50, -37.6, -8.7) | 494 | 32.29 | 26 | 18.3 | 14.7 |
| nose | Loft | upper | 72.7 × 43.8 × 84 | 84 | 13.64 | 16.2 | (-30.2, 7.1, 29.5) | 211 | 20.39 | 24.3 | 15.8 | 18.8 |
| nose | Loft | lower | 72.7 × 47.6 × 84 | 84 | 15.73 | 18.7 | (32.4, -9.3, 1.4) | 176 | 33.79 | 40.2 | 15.8 | 18.9 |
| nose | Field | upper | 72.7 × 43.8 × 84 | 84 | 14.62 | 17.4 | (-29.7, 6.3, 28.4) | 255 | 21.26 | 25.3 | 15.9 | 19 |
| nose | Field | lower | 72.7 × 46.7 × 84 | 84 | 15.72 | 18.7 | (33, -8.5, 0.4) | 187 | 32.63 | 38.8 | 15.9 | 19 |
| scalp | Loft | upper | 185.3 × 95.4 × 155.1 | 185.3 | 9.97 | 5.4 | (0.9, -5.8, 59.2) | 1329 | 23.34 | 12.6 | 18.4 | 9.9 |
| scalp | Loft | lower | 185.3 × 90 × 155.1 | 185.3 | 18.79 | 10.1 | (2.9, -6.4, 66.7) | 1336 | 38.24 | 20.6 | 18.4 | 9.9 |
| scalp | Field | upper | 183.7 × 96.5 × 155.1 | 183.7 | 17.24 | 9.4 | (-2.5, -5.9, 59.1) | 1697 | 23.99 | 13.1 | 18.4 | 10 |
| scalp | Field | lower | 185.3 × 90 × 155.1 | 185.3 | 18.19 | 9.8 | (2.5, -8.1, 68.8) | 1454 | 37.88 | 20.4 | 18.4 | 9.9 |
| test_bolus_standard | Loft | upper | 162.4 × 51.5 × 169 | 169 | 17.66 | 10.5 | (-72.9, 12.2, 1.5) | 965 | 25.49 | 15.1 | 18.3 | 10.8 |
| test_bolus_standard | Loft | lower | 162.4 × 61.5 × 169 | 169 | 17 | 10.1 | (73.6, 7.5, -11.3) | 1233 | 25.55 | 15.1 | 18.3 | 10.8 |
| test_bolus_standard | Field | upper | 162.4 × 51.5 × 169 | 169 | 17.63 | 10.4 | (-73.3, 11.9, -1.3) | 1007 | 24.95 | 14.8 | 18.4 | 10.9 |
| test_bolus_standard | Field | lower | 162.4 × 61.7 × 169 | 169 | 17.08 | 10.1 | (73.6, 7.4, -13.3) | 1193 | 25.96 | 15.4 | 18.4 | 10.9 |

### Standing: each half on the mould's two flat ends

| body | sweep | half | stands better on | tips at ° | height ÷ narrowest footprint | height mm | narrowest footprint mm | base: contact mm², tips at °, slenderness | top: contact mm², tips at °, slenderness | centre of mass |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | base | 28.1 | 1.6 | 105.7 | 65.1 | 6558, 28.1, 1.6 | 545, 0, 10.9 | (-0.4, 13.9, -15.8) |
| chin | Loft | lower | top | 33.7 | 1.7 | 105.7 | 63.1 | 51, 0, 24.5 | 5977, 33.7, 1.7 | (1.2, -6.8, 15.1) |
| chin | Field | upper | base | 27.4 | 1.8 | 105.7 | 57.2 | 5860, 27.4, 1.8 | 119, 0, 23 | (-0.4, 14.8, -16.4) |
| chin | Field | lower | top | 33.3 | 1.6 | 105.7 | 65.4 | 747, 0, 6.9 | 6405, 33.3, 1.6 | (1.1, -6.7, 14.1) |
| ear | Loft | upper | top | 12.6 | 4.1 | 112.5 | 27.5 | 1788, 7.8, 5.6 | 2279, 12.6, 4.1 | (-11, 1.9, 2.2) |
| ear | Loft | lower | base | 14.3 | 3.7 | 112.5 | 30.2 | 2419, 14.3, 3.7 | 1830, 9.4, 4.3 | (10.6, -2.3, -2.9) |
| ear | Field | upper | top | 12.6 | 4.2 | 112.5 | 27 | 1745, 7.3, 5.8 | 2272, 12.6, 4.2 | (-11, 1.8, 2.2) |
| ear | Field | lower | base | 14.3 | 3.7 | 112.5 | 30.6 | 2462, 14.3, 3.7 | 1837, 9.2, 4.4 | (10.6, -2.2, -3) |
| eye | Loft | upper | top | 14.5 | 3.3 | 90.7 | 27.2 | 1299, 12.6, 3.7 | 1357, 14.5, 3.3 | (1.8, 5.7, 1.6) |
| eye | Loft | lower | base | 15.5 | 3 | 90.7 | 29.9 | 1804, 15.5, 3 | 1691, 15.1, 3.1 | (-1.4, -15.6, 0.7) |
| eye | Field | upper | base | 12.6 | 3.7 | 90.7 | 24.5 | 1402, 12.6, 3.7 | 1365, 12.2, 3.7 | (1.8, 6.1, 1.1) |
| eye | Field | lower | top | 15.4 | 3.5 | 90.7 | 26.3 | 1701, 15.4, 3.5 | 1683, 15.4, 3.5 | (-1.2, -15.5, 1.3) |
| larynx_large | Loft | upper | base | 35.8 | 1.6 | 147.3 | 91.1 | 17915, 35.8, 1.6 | 4219, 22.5, 1.8 | (3.9, 20.5, -25.2) |
| larynx_large | Loft | lower | top | 34.8 | 1.3 | 147.3 | 109.8 | 3950, 0, 4.5 | 17570, 34.8, 1.3 | (-1.4, -13.7, 8.4) |
| larynx_large | Field | upper | base | 32.6 | 1.6 | 147.3 | 89.7 | 17492, 32.6, 1.6 | 4844, 10.6, 2.7 | (1.8, 22, -20.4) |
| larynx_large | Field | lower | top | 31.9 | 1.5 | 147.3 | 97.3 | 4370, 0, 4.1 | 16957, 31.9, 1.5 | (0.3, -16.1, 5.4) |
| larynx_small | Loft | upper | base | 20.5 | 2.7 | 124.4 | 46.3 | 2899, 20.5, 2.7 | 2293, 8.9, 3.3 | (11.6, 19.3, -3.5) |
| larynx_small | Loft | lower | top | 22.6 | 2.1 | 124.4 | 59.8 | 3944, 21.1, 2.3 | 4468, 22.6, 2.1 | (4.7, -10.2, 2) |
| larynx_small | Field | upper | base | 19.6 | 2.9 | 124.4 | 42.6 | 3320, 19.6, 2.9 | 2594, 10.9, 3.4 | (11.6, 20, -3.3) |
| larynx_small | Field | lower | top | 22.1 | 2.3 | 124.4 | 53.8 | 3524, 18.5, 2.7 | 4167, 22.1, 2.3 | (4.7, -10.8, 1.8) |
| nose | Loft | upper | base | 13.9 | 3.3 | 84 | 25.4 | 1294, 13.9, 3.3 | 1028, 7.7, 4 | (0.3, 16.3, -1.4) |
| nose | Loft | lower | top | 28 | 1.9 | 84 | 45.2 | 2282, 24.3, 2 | 2494, 28, 1.9 | (-0.3, -10, 0.6) |
| nose | Field | upper | base | 14.2 | 3.3 | 84 | 25.3 | 1384, 14.2, 3.3 | 1101, 8.7, 3.9 | (0.2, 16.6, -1.5) |
| nose | Field | lower | top | 27.2 | 1.9 | 84 | 43.7 | 2193, 22.5, 2.1 | 2422, 27.2, 1.9 | (-0.2, -10, 0.7) |
| scalp | Loft | upper | top | 19.9 | 2.7 | 155.1 | 58.4 | 4684, 13.7, 3 | 6172, 19.9, 2.7 | (1.4, 9.5, 3.1) |
| scalp | Loft | lower | base | 23 | 2.1 | 155.1 | 75 | 7813, 23, 2.1 | 6242, 15.5, 2.4 | (0.5, -29.2, -1.2) |
| scalp | Field | upper | top | 22.1 | 2.5 | 155.1 | 62.3 | 5701, 19.4, 2.6 | 6873, 22.1, 2.5 | (1.4, 9.1, 2.9) |
| scalp | Field | lower | base | 21.9 | 2.1 | 155.1 | 72.8 | 6796, 21.9, 2.1 | 5541, 14.3, 2.5 | (0.5, -29.7, -1.1) |
| test_bolus_standard | Loft | upper | base | 9.9 | 5.2 | 169 | 32.7 | 4203, 9.9, 5.2 | 3834, 8.3, 5.6 | (-0.1, 15, -2.8) |
| test_bolus_standard | Loft | lower | top | 16.2 | 3.2 | 169 | 53.4 | 5076, 14.1, 3.3 | 5377, 16.2, 3.2 | (-1.5, -17.4, 0.5) |
| test_bolus_standard | Field | upper | base | 9 | 5.5 | 169 | 30.7 | 3969, 9, 5.5 | 3653, 7.8, 5.8 | (0.1, 15.1, -2.6) |
| test_bolus_standard | Field | lower | top | 16.3 | 3.1 | 169 | 53.7 | 5310, 14.6, 3.3 | 5558, 16.3, 3.1 | (-1.7, -17.4, 0.3) |

### Holes through the mating face

| body | sweep | half | holes | rim in all mm | largest: rim mm | at | nearest to the cavity's edge mm | at | channels up through the land |
|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 0 | 0 | - | - | - | - | 0 |
| chin | Loft | lower | 0 | 0 | - | - | - | - | 0 |
| chin | Field | upper | 0 | 0 | - | - | - | - | 0 |
| chin | Field | lower | 0 | 0 | - | - | - | - | 0 |
| ear | Loft | upper | 0 | 0 | - | - | - | - | 0 |
| ear | Loft | lower | 0 | 0 | - | - | - | - | 0 |
| ear | Field | upper | 0 | 0 | - | - | - | - | 0 |
| ear | Field | lower | 0 | 0 | - | - | - | - | 0 |
| eye | Loft | upper | 0 | 0 | - | - | - | - | 0 |
| eye | Loft | lower | 0 | 0 | - | - | - | - | 0 |
| eye | Field | upper | 0 | 0 | - | - | - | - | 0 |
| eye | Field | lower | 0 | 0 | - | - | - | - | 0 |
| larynx_large | Loft | upper | 0 | 0 | - | - | - | - | 4 |
| larynx_large | Loft | lower | 0 | 0 | - | - | - | - | 4 |
| larynx_large | Field | upper | 0 | 0 | - | - | - | - | 2 |
| larynx_large | Field | lower | 0 | 0 | - | - | - | - | 2 |
| larynx_small | Loft | upper | 0 | 0 | - | - | - | - | 0 |
| larynx_small | Loft | lower | 0 | 0 | - | - | - | - | 0 |
| larynx_small | Field | upper | 0 | 0 | - | - | - | - | 0 |
| larynx_small | Field | lower | 0 | 0 | - | - | - | - | 0 |
| nose | Loft | upper | 0 | 0 | - | - | - | - | 0 |
| nose | Loft | lower | 0 | 0 | - | - | - | - | 0 |
| nose | Field | upper | 0 | 0 | - | - | - | - | 0 |
| nose | Field | lower | 0 | 0 | - | - | - | - | 0 |
| scalp | Loft | upper | 0 | 0 | - | - | - | - | 0 |
| scalp | Loft | lower | 0 | 0 | - | - | - | - | 0 |
| scalp | Field | upper | 0 | 0 | - | - | - | - | 0 |
| scalp | Field | lower | 0 | 0 | - | - | - | - | 0 |
| test_bolus_standard | Loft | upper | 0 | 0 | - | - | - | - | 0 |
| test_bolus_standard | Loft | lower | 0 | 0 | - | - | - | - | 0 |
| test_bolus_standard | Field | upper | 0 | 0 | - | - | - | - | 0 |
| test_bolus_standard | Field | lower | 0 | 0 | - | - | - | - | 0 |

### Knife edges: the edge each half has where its mating face leaves the mould

| body | sweep | half | exit curve mm | sharpest ° (over 1 mm of it) | median ° | under 30°: mm (%) | under 45°: mm (%) | under 60°: mm (%) | under 45°: on the side wall / on the top or base mm | stretches under 45°: number, longest mm | at | stretches under 60°: number, longest mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 454 | 42 | 97 | 0 (0) | 4.1 (0.9) | 45.8 (10.1) | 4.1 / 0 | 1, 3.3 | (53.3, 31.2, 51.1) | 3, **19.0** | (55.9, 29.4, 45) |
| chin | Loft | lower | 456 | 32 | 76 | 0 (0) | 17.7 (3.9) | 90.5 (19.9) | 17.7 / 0 | 2, 10.5 | (-31.4, -28.9, -51.2) | 3, **41.1** | (48.2, -10.9, -46.6) |
| chin | Field | upper | 424 | 26 | 85 | 4.2 (1) | 23.7 (5.6) | 54.1 (12.8) | 23.7 / 0 | 2, 14.7 | (49.9, 32.8, 48.7) | 3, **28.0** | (53.5, 31.1, 43.9) |
| chin | Field | lower | 421 | 52 | 92 | 0 (0) | 0 (0) | 61.7 (14.7) | 0 / 0 | 0, 0 | - | 4, **27.0** | (-46.4, -10.8, -43) |
| ear | Loft | upper | 404 | 77 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| ear | Loft | lower | 407 | 69 | 89 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| ear | Field | upper | 382 | 85 | 92 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| ear | Field | lower | 384 | 69 | 87 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| eye | Loft | upper | 336 | 73 | 92 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| eye | Loft | lower | 339 | 77 | 88 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| eye | Field | upper | 334 | 77 | 88 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| eye | Field | lower | 331 | 86 | 91 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| larynx_large | Loft | upper | 1012 | 26 | 72 | 9.5 (0.9) | 69 (6.8) | 250.3 (24.7) | 69 / 0 | 3, 26.5 | (66, 58.3, 53.6) | 12, **70.6** | (56.7, 55.4, 36.1) |
| larynx_large | Loft | lower | 998 | 25 | 107 | 36.1 (3.6) | 96.4 (9.7) | 153 (15.3) | 58.2 / 38.2 | 6, 53.7 | (108.5, -19.9, -62.8) | 5, **67.4** | (113.3, -18.1, -59) |
| larynx_large | Field | upper | 811 | 52 | 71 | 0 (0) | 0 (0) | 78.4 (9.7) | 0 / 0 | 0, 0 | - | 1, **78.4** | (-123, 32.5, 29.2) |
| larynx_large | Field | lower | 790 | 32 | 105 | 0 (0) | 17.5 (2.2) | 139.5 (17.7) | 17.5 / 0 | 2, 10.2 | (122.6, -13.9, -77.4) | 3, **97.5** | (1, 5.6, 66.6) |
| larynx_small | Loft | upper | 496 | 53 | 91 | 0 (0) | 0 (0) | 41 (8.3) | 0 / 0 | 0, 0 | - | 1, **41.0** | (-47.9, 12, -42) |
| larynx_small | Loft | lower | 493 | 65 | 89 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| larynx_small | Field | upper | 473 | 59 | 87 | 0 (0) | 0 (0) | 28.9 (6.1) | 0 / 0 | 0, 0 | - | 2, **21.1** | (-47.3, 12.7, -43.5) |
| larynx_small | Field | lower | 456 | 77 | 93 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| nose | Loft | upper | 306 | 70 | 89 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| nose | Loft | lower | 309 | 80 | 91 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| nose | Field | upper | 303 | 79 | 89 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| nose | Field | lower | 303 | 84 | 91 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| scalp | Loft | upper | 695 | 52 | 86 | 0 (0) | 0 (0) | 111 (16) | 0 / 0 | 0, 0 | - | 4, **32.3** | (-83.6, -18.2, -63.5) |
| scalp | Loft | lower | 684 | 68 | 94 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| scalp | Field | upper | 676 | 62 | 84 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| scalp | Field | lower | 652 | 79 | 96 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| test_bolus_standard | Loft | upper | 641 | 81 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| test_bolus_standard | Loft | lower | 647 | 71 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| test_bolus_standard | Field | upper | 636 | 87 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| test_bolus_standard | Field | lower | 646 | 75 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |

### Thin end: how thick each half is along the pull where it is thinnest

| body | sweep | half | pull off square ° | a face square to the pull would leave, of the wall | wall mm | thin end: of the wall (mm) | where | mating face's lean there ° | at the top: of the wall (mm; median across the width mm) | at the base: of the wall (mm; median mm) | between the ends: of the wall (mm) | at | the mould's own wall behind the cavity, along the pull: of the wall (mm) | by area: thin end mm² ÷ thick end mm² |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 26.2 | 0.51 | 16.4 | **0.19** (3.1) | at the top | 19 | 0.19 (3.1; 5.6) | 2.75 (45; 62) | 0.2 (3.4) | (46.7, 2.9, 52.4) | 0.99 (16.2) | top 545 ÷ 6558 = 0.08 |
| chin | Loft | lower | 26.2 | 0.51 | 16.4 | **0.00** (0) | at the base | 44 | 2.51 (41.2; 56.7) | 0 (0; 0.5) | 0 (0) | (47.1, 1.1, -52.8) | 0.99 (16.2) | base 51 ÷ 5977 = 0.01 |
| chin | Field | upper | 26.2 | 0.51 | 16.4 | **0.01** (0.1) | at the top | 24 | 0.01 (0.1; 1.3) | 2.92 (47.8; 53.4) | 0.03 (0.5) | (44.2, 6.7, 52.4) | 0.99 (16.2) | top 119 ÷ 5860 = 0.02 |
| chin | Field | lower | 26.2 | 0.51 | 16.4 | **0.00** (0) | at the base | 41 | 2.69 (44.2; 61.3) | 0 (0; 8.9) | 0 (0) | (47.1, 2.2, -52.8) | 0.99 (16.2) | base 747 ÷ 6405 = 0.12 |
| ear | Loft | upper | 2.7 | 0.95 | 16.2 | 1.04 (16.9) | between the ends | 0 | 1.3 (21; 25.7) | 1.08 (17.5; 18.3) | 1.04 (16.9) | (-7.9, 37.4, -26.6) | 0.98 (15.9) | base 1788 ÷ 2279 = 0.78 |
| ear | Loft | lower | 2.7 | 0.95 | 16.2 | 0.83 (13.4) | at the top | 3 | 0.83 (13.4; 18.2) | 1.28 (20.8; 25.8) | 0.83 (13.4) | (11.3, 36.6, 55.8) | 0.99 (16) | top 1830 ÷ 2419 = 0.76 |
| ear | Field | upper | 2.7 | 0.95 | 16.2 | 1.03 (16.8) | at the base | 4 | 1.29 (21; 25.1) | 1.03 (16.8; 17.9) | 1.04 (16.8) | (-9.8, -6.1, -56.2) | 0.98 (15.9) | base 1745 ÷ 2272 = 0.77 |
| ear | Field | lower | 2.7 | 0.95 | 16.2 | 0.85 (13.8) | at the top | 3 | 0.85 (13.8; 18.6) | 1.33 (21.6; 26.4) | 0.85 (13.8) | (11.2, 36.6, 55.8) | 0.99 (16) | top 1837 ÷ 2462 = 0.75 |
| eye | Loft | upper | 0.3 | 0.99 | 15.88 | 1.00 (15.9) | at the base | 9 | 1.01 (16; 18.4) | 1 (15.9; 19.3) | 1.01 (16) | (23.4, 5.1, -43.8) | 0.98 (15.6) | base 1299 ÷ 1357 = 0.96 |
| eye | Loft | lower | 0.3 | 0.99 | 15.88 | 1.04 (16.5) | between the ends | 0 | 1.28 (20.3; 26.7) | 1.36 (21.7; 26.1) | 1.04 (16.5) | (23, -13.4, 8.7) | 0.99 (15.7) | top 1691 ÷ 1804 = 0.94 |
| eye | Field | upper | 0.3 | 0.99 | 15.88 | 1.00 (15.9) | at the top | -1 | 1 (15.9; 21.3) | 1.11 (17.7; 21.8) | 1 (15.9) | (-23.6, 6.2, 46.4) | 0.98 (15.6) | top 1365 ÷ 1402 = 0.97 |
| eye | Field | lower | 0.3 | 0.99 | 15.88 | 1.14 (18.1) | between the ends | -2 | 1.41 (22.4; 24.9) | 1.42 (22.5; 24.7) | 1.14 (18.1) | (17.1, -13.3, 5.8) | 0.99 (15.7) | top 1683 ÷ 1701 = 0.99 |
| larynx_large | Loft | upper | 21.8 | 0.60 | 18.44 | **0.00** (0) | at the top | 18 | 0 (0; 10.3) | 2.28 (42.1; 76.6) | 0 (0) | (71.6, 14.8, 66.3) | 0 (0) | top 4219 ÷ 17915 = 0.24 |
| larynx_large | Loft | lower | 21.8 | 0.60 | 18.44 | **0.00** (0) | at the base | 24 | 1.79 (33; 67.9) | 0 (0; 22.8) | 0 (0) | (113.8, 3.7, -80.5) | 0.67 (12.4) | base 3950 ÷ 17570 = 0.22 |
| larynx_large | Field | upper | 21.8 | 0.60 | 18.44 | **0.11** (2.1) | at the top | 12 | 0.11 (2.1; 21.7) | 2.24 (41.2; 75.2) | 0.13 (2.3) | (-113.7, 10.9, 66.3) | 1 (18.4) | top 4844 ÷ 17492 = 0.28 |
| larynx_large | Field | lower | 21.8 | 0.60 | 18.44 | **0.07** (1.4) | at the base | 25 | 3.18 (58.6; 65.7) | 0.07 (1.4; 24.5) | 0.09 (1.7) | (114.7, -3.2, -80.5) | 1 (18.4) | base 4370 ÷ 16957 = 0.26 |
| larynx_small | Loft | upper | 3.9 | 0.93 | 16.37 | 0.98 (16.1) | at the top | 6 | 0.98 (16.1; 24.1) | 1.37 (22.5; 27.2) | 0.99 (16.1) | (45.3, 2.4, 61.5) | 1 (16.4) | top 2293 ÷ 2899 = 0.79 |
| larynx_small | Loft | lower | 3.9 | 0.93 | 16.37 | 0.91 (15) | between the ends | 2 | 1.7 (27.9; 39.1) | 1.54 (25.2; 39.3) | 0.91 (15) | (7.5, -7.8, -22.8) | 0.99 (16.3) | base 3944 ÷ 4468 = 0.88 |
| larynx_small | Field | upper | 3.9 | 0.93 | 16.37 | 1.22 (20) | between the ends | -7 | 1.37 (22.4; 27.7) | 1.4 (23; 33) | 1.22 (20) | (30.6, 5, 32.9) | 1 (16.3) | top 2594 ÷ 3320 = 0.78 |
| larynx_small | Field | lower | 3.9 | 0.93 | 16.37 | 0.94 (15.4) | between the ends | -6 | 1.4 (23; 35.8) | 1.1 (18.1; 34.8) | 0.94 (15.4) | (39.3, -15.6, -12.9) | 0.97 (15.8) | base 3524 ÷ 4167 = 0.85 |
| nose | Loft | upper | 2.5 | 0.96 | 15.79 | 0.96 (15.1) | at the top | 4 | 0.96 (15.1; 17) | 1.14 (18; 20.5) | 0.96 (15.2) | (-21.1, 8.8, 41.7) | 0.99 (15.6) | top 1028 ÷ 1294 = 0.79 |
| nose | Loft | lower | 2.5 | 0.96 | 15.79 | 1.22 (19.3) | between the ends | -1 | 2.04 (32.2; 40.9) | 1.76 (27.8; 39) | 1.22 (19.3) | (21.8, -7.9, -0.6) | 0.98 (15.5) | base 2282 ÷ 2494 = 0.92 |
| nose | Field | upper | 2.5 | 0.96 | 15.79 | 0.98 (15.5) | at the top | 5 | 0.98 (15.5; 18.6) | 1.19 (18.8; 22.3) | 0.98 (15.5) | (-21.1, 8.8, 41.7) | 0.99 (15.6) | top 1101 ÷ 1384 = 0.80 |
| nose | Field | lower | 2.5 | 0.96 | 15.79 | 1.23 (19.4) | between the ends | 2 | 1.89 (29.9; 39.2) | 1.65 (26; 37.3) | 1.23 (19.4) | (21.9, -8.1, 0.4) | 0.98 (15.5) | base 2193 ÷ 2422 = 0.91 |
| scalp | Loft | upper | 4 | 0.93 | 17.27 | **0.44** (7.5) | at the base | 25 | 0.86 (14.8; 42.5) | 0.44 (7.5; 33.6) | 0.45 (7.8) | (-75.5, -6.9, -76.8) | 1 (17.2) | base 4684 ÷ 6172 = 0.76 |
| scalp | Loft | lower | 4 | 0.93 | 17.27 | 0.96 (16.6) | at the top | 4 | 0.96 (16.6; 24.1) | 1.56 (27; 34.5) | 0.97 (16.7) | (-3.4, -26.9, 77.8) | 0.99 (17.1) | top 6242 ÷ 7813 = 0.80 |
| scalp | Field | upper | 4 | 0.93 | 17.27 | 0.95 (16.4) | at the base | 13 | 1.13 (19.4; 47.3) | 0.95 (16.4; 39.6) | 0.96 (16.6) | (-75.5, -7.4, -76.8) | 1 (17.2) | base 5701 ÷ 6873 = 0.83 |
| scalp | Field | lower | 4 | 0.93 | 17.27 | 0.82 (14.1) | at the top | 10 | 0.82 (14.1; 19.4) | 1.39 (24; 28.1) | 0.82 (14.2) | (-20.8, -26.9, 77.8) | 0.98 (17) | top 5541 ÷ 6796 = 0.82 |
| test_bolus_standard | Loft | upper | 0.6 | 0.99 | 17.02 | 0.99 (16.9) | between the ends | 4 | 1.28 (21.7; 24.6) | 1.35 (23.1; 26.1) | 0.99 (16.9) | (-65.3, 8.3, -15.6) | 0.99 (16.9) | top 3834 ÷ 4203 = 0.91 |
| test_bolus_standard | Loft | lower | 0.6 | 0.99 | 17.02 | 1.04 (17.6) | at the base | 6 | 1.17 (19.9; 38.8) | 1.04 (17.6; 38) | 1.04 (17.7) | (-65.6, -15.5, -85.1) | 0.99 (16.9) | base 5076 ÷ 5377 = 0.94 |
| test_bolus_standard | Field | upper | 0.6 | 0.99 | 17.02 | 1.03 (17.6) | between the ends | 4 | 1.25 (21.2; 22.7) | 1.33 (22.6; 24.4) | 1.03 (17.6) | (-62.4, 8.3, -14.6) | 0.99 (16.9) | top 3653 ÷ 3969 = 0.92 |
| test_bolus_standard | Field | lower | 0.6 | 0.99 | 17.02 | 1.08 (18.4) | at the base | 2 | 1.25 (21.3; 40.8) | 1.08 (18.4; 39.7) | 1.08 (18.5) | (63.5, -17.3, -85.1) | 0.99 (16.9) | base 5310 ÷ 5558 = 0.96 |

### Curving: the mating face against its line

| body | sweep | height range along the axis: face mm (line mm) | overshoot mm | off flat RMS / max: face mm | line mm | face − line RMS mm | bend ° over 10 mm: face mean / p90 (line's climb) |
|---|---|---|---|---|---|---|---|
| chin | Loft | 30.2 (29.8) | 0.4 | 8.1 / 18.4 | 8.8 / 16 | -0.6 | 7.7 / 19 (14.7) |
| chin | Field | 31.2 (29.8) | 1.4 | 6.3 / 17.4 | 8.8 / 16 | -2.5 | 9.6 / 19.8 (14.7) |
| ear | Loft | 6.8 (6.7) | 0.1 | 1.9 / 4.2 | 1.8 / 4.1 | 0.1 | 2.6 / 5.6 (5.3) |
| ear | Field | 7.1 (6.7) | 0.4 | 1.5 / 4.5 | 1.8 / 4.1 | -0.3 | 2.2 / 4.2 (5.3) |
| eye | Loft | 12.2 (12.1) | 0.1 | 3.4 / 7.3 | 3.5 / 7 | -0.1 | 7.6 / 16.3 (15.3) |
| eye | Field | 12 (12.1) | 0 | 2 / 6.9 | 3.5 / 7 | -1.5 | 6.8 / 13.8 (15.3) |
| larynx_large | Loft | 84.9 (84.9) | 0 | 21.4 / 47.2 | 21.4 / 42.1 | -0.1 | 26.4 / 78.7 (19.1) |
| larynx_large | Field | 85.5 (84.9) | 0.6 | 19.7 / 47.6 | 21.4 / 42.1 | -1.7 | 11.6 / 23.3 (19.1) |
| larynx_small | Loft | 43 (42.9) | 0.1 | 12 / 25.5 | 12.1 / 26.4 | -0.1 | 11.2 / 24.2 (19.8) |
| larynx_small | Field | 44.4 (42.9) | 1.6 | 10.2 / 26.5 | 12.1 / 26.4 | -1.9 | 13.9 / 23.5 (19.8) |
| nose | Loft | 14.3 (14.2) | 0.1 | 3.7 / 8.4 | 4.1 / 7.5 | -0.4 | 8.5 / 17.8 (17.8) |
| nose | Field | 14.1 (14.2) | 0 | 2.4 / 8.6 | 4.1 / 7.5 | -1.7 | 8.4 / 17.2 (17.8) |
| scalp | Loft | 54.7 (54.6) | 0.1 | 15.2 / 35 | 17.1 / 33.6 | -2 | 5 / 7.1 (7.3) |
| scalp | Field | 55.6 (54.6) | 1 | 13.4 / 34.5 | 17.1 / 33.6 | -3.7 | 8.3 / 15.1 (7.3) |
| test_bolus_standard | Loft | 13 (12.9) | 0.1 | 3.3 / 8.5 | 3.7 / 7.8 | -0.4 | 3.4 / 7.9 (7.4) |
| test_bolus_standard | Field | 13.2 (12.9) | 0.3 | 2.6 / 8.3 | 3.7 / 7.8 | -1.2 | 2.5 / 5.5 (7.4) |

### What the quality measures cost, ms

| body | line and uncut mould | Loft halves | Field halves |
|---|---|---|---|
| chin | 49 | 840 | 2074 |
| ear | 37 | 575 | 985 |
| eye | 20 | 496 | 864 |
| larynx_large | 166 | 3624 | 13290 |
| larynx_small | 57 | 1260 | 2443 |
| nose | 27 | 491 | 844 |
| scalp | 310 | 2129 | 4584 |
| test_bolus_standard | 86 | 1272 | 3810 |

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Bisector, solid surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|---|
| chin | 331 | 2 / 170 | - / - | - / - | - / - | 336 / 303 |
| ear | 294 | 2 / 72 | - / - | - / - | - / - | 245 / 221 |
| eye | 154 | 1 / 53 | - / - | - / - | - / - | 92 / 159 |
| larynx_large | 3924 | 21 / 1519 | - / - | - / - | - / - | 1121 / 818 |
| larynx_small | 931 | 35 / 434 | - / - | - / - | - / - | 512 / 668 |
| nose | 126 | 1 / 53 | - / - | - / - | - / - | 131 / 122 |
| scalp | 1131 | 33 / 314 | - / - | - / - | - / - | 754 / 499 |
| test_bolus_standard | 1285 | 6 / 110 | - / - | - / - | - / - | 463 / 428 |
