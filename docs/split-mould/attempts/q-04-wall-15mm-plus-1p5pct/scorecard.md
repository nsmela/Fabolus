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

**The cavity is closed inside the rebuilt mould on 8 of 8: chin (12.6 mm), ear (12.4 mm), eye (12.2 mm), larynx_large (14.5 mm), larynx_small (12.4 mm), nose (11.9 mm), scalp (13.6 mm), test_bolus_standard (13.1 mm).** The mould is two parts, its outside and its cavity, with nothing joining them: the air channels are the ones the fixture was saved with, and they end that far below the top of a mould this thick. Only the offsets are changed by the rebuild.

## Parting line

| body | loops / wall rims | points | turn max / RMS ° | steer max / RMS ° | height range mm | steepest climb ° | off-centre median / max | % past 0.25 | crease-to-line ÷ wall | back-steps | footprint crossings | length past 45° mm | axis off the fitted ° | along the fitted axis: back-steps / crossings / steepest ° / past 45° mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | 1 / 1 | 151 | 77.1 / 16.3 | 42 / 8.5 | 33.8 | 80 | 0.01 / 0.32 | 0.7 | 0.54 | 0 | 0 | 11.1 | 8.1 | 1 / 1 / 80 / 13.7 (all loops) |
| ear | 1 / 1 | 137 | 71.5 / 18.2 | 41.7 / 6 | 6.7 | 25 | 0 / 0.08 | 0 | 0.55 | 0 | 0 | 0 | 0 | 0 / 0 / 25 / 0 (all loops) |
| eye | 1 / 1 | 89 | 69.6 / 18.5 | 67.7 / 10.1 | 12.4 | 64 | 0.01 / 0.23 | 0 | 0.52 | 0 | 0 | 4.4 | 0 | 0 / 0 / 64 / 4.4 (all loops) |
| larynx_large | 2 / 2 | 473 | 84.7 / 17.2 | 84.7 / 8.3 | 105.2 | 89 | 0.01 / 0.32 | 0.6 | 0.34 | 327 | 1 | 173.3 | 14.6 | 322 / 9 / 86 / 202 (all loops) |
| ↳ loop 1 | 2 / 2 | 92 | 98.3 / 19.2 | 98 / 15.7 | 19.2 | 80 | 0.01 / 0.36 | 2.2 | 0.31 | 2 | 0 | 17 |  |  |
| larynx_small | 2 / 2 | 222 | 75.1 / 16.3 | 65.3 / 9.6 | 42.7 | 83 | 0.01 / 0.33 | 1.8 | 0.54 | 0 | 0 | 73.4 | 5.6 | 2 / 0 / 88 / 91.6 (all loops) |
| ↳ loop 1 | 2 / 2 | 148 | 50.2 / 15.1 | 35.6 / 9.2 | 22 | 74 | 0 / 0.07 | 0 | 0.73 | 0 | 0 | 12.2 |  |  |
| nose | 1 / 1 | 80 | 36.6 / 15.1 | 20.2 / 6.8 | 14.5 | 44 | 0.01 / 0.07 | 0 | 0.52 | 0 | 0 | 0 | 0 | 0 / 0 / 44 / 0 (all loops) |
| scalp | 1 / 1 | 223 | 47.3 / 6.8 | 14.9 / 2.6 | 67.9 | 50 | 0 / 0.04 | 0 | 0.58 | 0 | 0 | 20 | 9.6 | 0 / 0 / 59 / 76 (all loops) |
| test_bolus_standard | 1 / 1 | 251 | 36.6 / 10.2 | 20.6 / 4.4 | 13.2 | 35 | 0 / 0.05 | 0 | 0.61 | 0 | 0 | 0 | 0 | 0 / 0 / 35 / 0 (all loops) |

## Line consistency: median / max distance from the first trace, mm

| body | run twice | opened again | saved and reopened | turned 30° | turned 60° | turned 90° |
|---|---|---|---|---|---|---|
| chin | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.014 / 0.909 | 0.000 / 0.000 | 0.000 / 0.000 |
| ear | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.029 / 0.810 | 0.027 / 0.806 | 0.000 / 0.000 |
| eye | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.042 / 4.618 | 0.042 / 4.617 | 0.000 / 0.000 |
| larynx_large | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.019 / 1.004 | 0.019 / 1.004 | 0.000 / 0.000 |
| larynx_small | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.031 / 5.242 | 0.001 / 0.087 | 0.000 / 0.000 |
| nose | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.013 / 0.294 | 0.013 / 0.294 | 0.000 / 0.000 |
| scalp | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.002 / 0.006 | 0.000 / 0.001 | 0.000 / 0.000 |
| test_bolus_standard | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.000 | 0.000 / 0.001 | 0.000 / 0.000 | 0.000 / 0.000 |

## Flange flatness (whole flange in brackets)

| body | sweep | median ° | p90 ° | max ° | % area past 45° | steep area by cause, mm² |
|---|---|---|---|---|---|---|
| chin | Loft | 16.9 (15.2) | 31.7 (34.5) | 89.9 (89.9) | 3.8 (6.6) | line climb 311.9, neither 58.2 |
| chin | Field | 14.9 (13.2) | 29.5 (46.3) | 79 (81.9) | 2 (11) | line climb 83.5, neither 110.1 |
| ear | Loft | 4.1 (3.9) | 8 (8) | 49.7 (49.7) | 0 (0) | neither 3.1 |
| ear | Field | 3.2 (3.4) | 6.3 (16.7) | 47.2 (47.2) | 0 (0) | neither 0.7 |
| eye | Loft | 9.5 (8.4) | 22.2 (21.4) | 73.5 (76.5) | 1.6 (1.6) | line climb 81.3, neither 5 |
| eye | Field | 6.3 (5) | 16 (19.3) | 68.9 (68.9) | 0.4 (0.5) | line climb 19.3, neither 4.1 |
| larynx_large | Loft | 29.4 (27.9) | 80.2 (81.3) | 90 (90) | 38 (36.8) | line climb 16310.6, neither 12320.4 |
| larynx_large | Field | 18.4 (18.3) | 57 (61.1) | 87.6 (87.6) | 17.2 (18.9) | line climb 2884.9, neither 2295.1 |
| larynx_small | Loft | 25.1 (22.4) | 49.4 (49.4) | 89.8 (90) | 13.4 (13.4) | line climb 1015.1, neither 522.3 |
| larynx_small | Field | 23.3 (23) | 42.3 (54.7) | 77.7 (77.7) | 7.6 (16.4) | line climb 454.9, neither 398.5 |
| nose | Loft | 12.3 (10.2) | 27.4 (25.2) | 44.2 (50.5) | 0 (0.1) |  |
| nose | Field | 8 (9) | 19.7 (49.9) | 50.4 (64.6) | 0.1 (14.8) | neither 5.9 |
| scalp | Loft | 27.1 (23.3) | 39.9 (39.2) | 50.2 (87.9) | 0.7 (3.3) | line climb 64.8, neither 38.7 |
| scalp | Field | 21.7 (25.3) | 36.5 (60.4) | 70.5 (80) | 4.2 (20) | line climb 432.8, neither 178.2 |
| test_bolus_standard | Loft | 6.2 (5.9) | 13.8 (14.1) | 36.1 (55.4) | 0 (0.1) |  |
| test_bolus_standard | Field | 4.3 (7.2) | 9.4 (30.1) | 38.9 (49.4) | 0 (0) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Loft | 1.4 / 30.8 / 80.2 | 0.8 / 9.6 / 32.7 |
| chin | Field | 0.5 / 18.5 / 63.5 | 0.5 / 25.2 / 57.9 |
| ear | Loft | 0.9 / 20 / 39.3 | 0.2 / 1.9 / 48.2 |
| ear | Field | 0.1 / 10.2 / 37.2 | 0.2 / 9 / 38.2 |
| eye | Loft | 2 / 39.8 / 62.9 | 0.7 / 4.7 / 44.5 |
| eye | Field | 0.4 / 13 / 50.6 | 0.4 / 18.4 / 83.9 |
| larynx_large | Loft | 4.1 / 66.7 / 176.4 | 5 / 73.9 / 179.6 |
| larynx_large | Field | 0.6 / 25.5 / 118.4 | 0.6 / 27.6 / 138.8 |
| larynx_small | Loft | 1.5 / 26.2 / 50.9 | 0.8 / 49.2 / 75.9 |
| larynx_small | Field | 0.8 / 22.9 / 65.3 | 0.9 / 30.5 / 107.5 |
| nose | Loft | 2.9 / 16.7 / 23.8 | 1.2 / 2.9 / 3.6 |
| nose | Field | 0.5 / 10.7 / 41 | 0.5 / 16.1 / 45.2 |
| scalp | Loft | 1.1 / 7.9 / 43.6 | 0.8 / 2.2 / 2.7 |
| scalp | Field | 0.5 / 13.8 / 90.7 | 0.5 / 20.1 / 79.5 |
| test_bolus_standard | Loft | 0.7 / 10.3 / 15.2 | 0.2 / 1 / 5.2 |
| test_bolus_standard | Field | 0.1 / 6.8 / 28.6 | 0.1 / 6.9 / 43.6 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | 2 (50.4 / 49.4) | 1 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.4 / 49.4 |
| chin | Field | 2 (52.6 / 47.3) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.6 / 47.3 |
| ear | Loft | 2 (50.8 / 49) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.8 / 49 |
| ear | Field | 2 (50.8 / 49) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.8 / 49 |
| eye | Loft | 2 (49.9 / 49.9) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 49.9 / 49.9 |
| eye | Field | 2 (51.2 / 48.6) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51.2 / 48.6 |
| larynx_large | Loft | 1 (99.8) | 98 → 98 | yes | 0 | 3891 | yes | -0.19 | yes | 15136.2 | 14347.5 | fewer than two pieces | REFUSE | refused: Split.CutterCrossesItself |
| larynx_large | Field | 2 (53.8 / 46.1) | 1 → 1 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.Specks |
| larynx_small | Loft | 2 (51.4 / 48.4) | 6 → 2 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.Specks |
| larynx_small | Field | 2 (51.3 / 48.5) | 2 → 2 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.Specks |
| nose | Loft | 2 (57.7 / 42.1) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 57.7 / 42.1 |
| nose | Field | 2 (58.2 / 41.6) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 58.2 / 41.6 |
| scalp | Loft | 2 (56 / 43.9) | 2 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 56 / 43.9 |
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
| chin | Loft | 16.4 / 16.4 (13.2%) rebuilt | **2.0** (2.51) | 15.7; 19.5 / 25.1 (0) | 30 (1.6) | **0.25**, **5.1** | 0.31, **3.2** | **48** | 0.09, **0.24** | **1344** (483, 0.27) | 0 | 31; **157** (35); 76 | **0.00** (0) / **0.00** (0); 31 | **8.7**; 0.1, -0.5 | thin for its size, noisy line, off the line, sharp lip, rough, thin flap, knife edge, thin end, curved line |
| chin | Field | 16.4 / 16.4 (13.2%) rebuilt | **3.0** (3.77) | 15.6; 19.3 / 25.9 (0) | 27 (1.9) | **0.25**, **5.1** | 0.29, 2.3 | **24** | 0.09, **0.20** | **1064** (462, 0.26) | 0 | 27; **54** (13); 23 | **0.01** (0.2) / **0.00** (0); 26 | **8.7**; 1.6, -2.4 | thin for its size, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line |
| ear | Loft | 16.2 / 16.2 (14.4%) rebuilt | 11.5 (12.89) | 14.8; 16.7 / 18.9 (0) | 13 (4.1) | **0.25**, **6.5** | 0.32, 1.1 | 0 | 0.07, 0.11 | 8 (5, 0.39) | 0 | 78; 0 (0); 0 | 1.05 (17) / 0.82 (13.3); 3 | 1.8; 0.1, 0.1 | noisy line |
| ear | Field | 16.2 / 16.2 (14.4%) rebuilt | 11.5 (12.89) | 14.8; 16.7 / 19.0 (0) | 13 (4.2) | **0.25**, **6.5** | 0.32, 1.0 | 0 | 0.04, 0.14 | 2 | 0 | 86; 0 (0); 0 | 1.04 (16.8) / 0.86 (13.9); 3 | 1.8; 0.2, -0.4 | noisy line |
| eye | Loft | 15.88 / 15.88 (17.5%) rebuilt | 14.7 (13.3) | 18.2; 16.5 / 19.9 (0) | 15 (3.3) | **0.30**, **7.4** | 0.40, **3.1** | 8 | 0.07, 0.10 | **101** (65, 0.13) | 0 | 72; 0 (0); 0 | 0.96 (15.2) / 1.03 (16.4); 0 | 3.6; 0.1, -0.1 | noisy line, off the line, thin flap |
| eye | Field | 15.88 / 15.88 (17.5%) rebuilt | 14.5 (13.16) | 18.3; 16.6 / 20.1 (0) | 12 (3.7) | **0.30**, **7.4** | 0.36, 1.7 | 4 | 0.06, 0.17 | **109** (60, 0.47) | 0 | 77; 0 (0); 0 | 1.00 (15.9) / 1.13 (18); 0 | 3.6; 0.0, -1.5 | noisy line, thin flap |
| larynx_large | Loft | 18.44 / 18.44 (6.9%) rebuilt | - | - | - | - | - | - | - | - | - | - | - | - | not measured: 1 piece(s) |
| larynx_large | Field | 18.44 / 18.44 (6.9%) rebuilt | 4.1 (10.81) | 7.6; 20.3 / 33.7 (0) | 32 (1.5) | **0.30**, **7.7** | 0.35, **6.4** | 4 | **0.12**, **0.30** | **1315** (484, 0.28) | 0 | 33; **140** (18); 18 | **0.10** (1.9) / **0.08** (1.4); 22 | **21.4**; 0.6, -1.7 | noisy line, off the line, rough, thin flap, knife edge, thin end, curved line |
| larynx_small | Loft | 16.37 / 16.37 (13.2%) rebuilt | 13.2 (16.4) | 14.1; 17.5 / 21.8 (0) | 18 (2.9) | **0.32**, **10.2** | 0.37, **7.0** | 5 | **0.12**, **0.22** | **303** (79, 0.52) | 0 | 57; **43** (9); 0 | 1.11 (18.2) / 0.90 (14.7); 2 | **12.2**; 0.0, -0.1 | noisy line, off the line, rough, thin flap, knife edge, curved line |
| larynx_small | Field | 16.37 / 16.37 (13.2%) rebuilt | 13.2 (16.37) | 14.8; 18.5 / 22.7 (0) | 20 (2.9) | **0.32**, **10.2** | 0.34, **3.1** | 5 | **0.12**, **0.26** | **369** (170, 0.47) | 0 | 59; **25** (5); 0 | 1.22 (20) / 0.93 (15.1); 4 | **12.2**; 1.7, -2.0 | noisy line, off the line, rough, thin flap, knife edge, curved line |
| nose | Loft | 15.79 / 15.79 (18.8%) rebuilt | 16.1 (13.49) | 18.8; 15.8 / 16.5 (0) | 14 (3.3) | **0.25**, **7.1** | 0.26, 0.5 | 0 | 0.04, 0.05 | 6 (2, 0.55) | 0 | 71; 0 (0); 0 | 0.95 (15.1) / 1.22 (19.2); 3 | 4.1; 0.1, -0.4 | noisy line |
| nose | Field | 15.79 / 15.79 (18.8%) rebuilt | 17.2 (14.43) | 19.0; 15.9 / 16.7 (0) | 14 (3.3) | **0.25**, **7.1** | 0.27, 0.7 | 0 | 0.05, 0.14 | 6 (4, 0.78) | 0 | 79; 0 (0); 0 | 0.98 (15.4) / 1.22 (19.2); 3 | 4.1; 0.0, -1.7 | noisy line |
| scalp | Loft | 17.27 / 17.27 (9.3%) rebuilt | 6.3 (11.6) | 10.2; 18.9 / 22.7 (0) | 23 (2.4) | 0.12, 0.8 | 0.15, 2.4 | **50** | 0.04, 0.10 | **1342** (745, 0.23) | 0 | 53; **116** (17); 0 | **0.13** (2.3) / **0.77** (13.4); 14 | **17.1**; 0.1, -1.9 | sharp lip, thin flap, knife edge, thin end, curved line |
| scalp | Field | 17.27 / 17.27 (9.3%) rebuilt | 9.4 (17.25) | 9.9; 18.4 / 22.1 (0) | 22 (2.1) | 0.12, 0.8 | 0.13, 1.5 | 1 | 0.08, 0.17 | **686** (558, 0.22) | 0 | 62; 0 (0); 0 | 0.95 (16.5) / 0.82 (14.1); 4 | **17.1**; 1.3, -3.7 | thin flap, curved line |
| test_bolus_standard | Loft | 17.02 / 17.02 (10.1%) rebuilt | 10.1 (17) | 10.8; 18.3 / 24.1 (0) | **10** (5.1) | 0.18, 4.1 | 0.18, 0.3 | 0 | 0.03, 0.03 | 10 (7, 0.18) | 0 | 80; 0 (0); 0 | 0.98 (16.7) / 1.03 (17.5); 1 | 3.8; 0.1, -0.4 | would tip |
| test_bolus_standard | Field | 17.02 / 17.02 (10.1%) rebuilt | 10.1 (17.06) | 10.8; 18.3 / 24.1 (0) | **9** (5.5) | 0.18, 4.1 | 0.17, 0.4 | 0 | 0.03, 0.12 | 8 (6, 0.21) | 0 | 87; 0 (0); 0 | 1.02 (17.4) / 1.08 (18.4); 1 | 3.8; 0.3, -1.2 | would tip |

## Height field: where the body is really parted

Every other sweep's flange starts at the traced line, so it parts the body on it. A height field parts the body
where its surface meets the skin, which is the traced line only where the surface was held to it. The rim wall
is the strip between the rim's two creases, about a millimetre wide; the traced line's own figure beside it is
what the test makes of a line known to be in the wall.

| body | slope limit ° | held to the line (within mm) | cell mm | parted along mm (traced mm) | off the traced line: mean / p90 / max mm | % of its length past 1 mm | % past 3 mm | % outside the rim wall (the traced line by the same test) |
|---|---|---|---|---|---|---|---|---|
| chin | 90 | yes (its range in a cell) | 1 | 302 (292) | 0.24 / 0.5 / 2.4 | 4.9 | 0 | 8.5 (3.5) |
| ear | 90 | yes (its range in a cell) | 1 | 266 (260) | 0.12 / 0.3 / 1.1 | 0.1 | 0 | 15.2 (8) |
| eye | 90 | yes (its range in a cell) | 1 | 179 (175) | 0.19 / 0.45 / 1.7 | 3.1 | 0 | 17.4 (14.5) |
| larynx_large | 90 | yes (its range in a cell) | 1 | 1031 (972) | 0.8 / 3 / 6.4 | 20.1 | 10 | 5.8 (3.7) |
| larynx_small | 90 | yes (its range in a cell) | 1 | 524 (499) | 0.39 / 0.95 / 3.1 | 7.9 | 0.3 | 60.7 (57.8) |
| nose | 90 | yes (its range in a cell) | 1 | 170 (170) | 0.19 / 0.41 / 0.7 | 0 | 0 | 6.4 (6.2) |
| scalp | 90 | yes (its range in a cell) | 1 | 504 (500) | 0.18 / 0.35 / 1.6 | 1.1 | 0 | 11 (10.1) |
| test_bolus_standard | 90 | yes (its range in a cell) | 1 | 415 (415) | 0.07 / 0.15 / 0.4 | 0 | 0 | 14.5 (15.1) |

## Height field: the axis it is built on, and the line along it

A height field through the line is at least as steep as the line climbs, and cannot follow two stretches of
line that lie one over the other. Both are the line seen along the axis, so this is the floor under the sweep.

| body | axis chosen for | off the line's fitted normal ° | footprint crossings (one loop over another) | line past 45° mm | steepest climb ° | height range mm | least skin held wrong over this axis, % of body |
|---|---|---|---|---|---|---|---|
| chin | the line's plane | 0 | 1 (0) | 13.7 | 79.9 | 29.4 | 0.1 |
| ear | the line's plane | 0 | 0 (0) | 0 | 25 | 6.7 | 0 |
| eye | the line's plane | 0 | 0 (0) | 4.4 | 63.9 | 12.4 | 0.1 |
| larynx_large | the line's plane | 0 | 9 (0) | 202 | 85.8 | 84.9 | 2 |
| larynx_small | the line's plane | 0 | 0 (0) | 91.6 | 88.4 | 43.1 | 0.2 |
| nose | the line's plane | 0 | 0 (0) | 0 | 43.8 | 14.5 | 0.1 |
| scalp | the line's plane | 0 | 0 (0) | 76 | 59.3 | 54.3 | 0 |
| test_bolus_standard | the line's plane | 0 | 0 (0) | 0 | 35.3 | 13.2 | 0.1 |

## Cavity: the body's own skin a half holds the wrong way round

Skin facing down the axis in the half that lifts off up it, or up in the half that comes away down: the cast has
to be flexed out of it whatever the flange does. The last column is the least any height field over this axis
could leave, so the part of the figure that belongs to the body and the axis rather than to the split.

| body | sweep | body skin mm² | held, upper / lower half mm² | % of body | held past 10° mm² | % of body | least possible over this axis mm² (% of body), past 10° mm² (%) |
|---|---|---|---|---|---|---|---|
| chin | Loft | 13313 | 157 / 543 | 5.3 | 653 | 4.9 | 5 (0), 5 (0) |
| chin | Field | 13313 | 161 / 600 | 5.7 | 706 | 5.3 | 5 (0), 5 (0) |
| ear | Loft | 11035 | 143 / 142 | 2.6 | 102 | 0.9 | 5 (0), 5 (0) |
| ear | Field | 11035 | 145 / 141 | 2.6 | 100 | 0.9 | 5 (0), 5 (0) |
| eye | Loft | 4711 | 132 / 200 | 7 | 205 | 4.3 | 7 (0.1), 0 (0) |
| eye | Field | 4711 | 128 / 194 | 6.8 | 193 | 4.1 | 7 (0.1), 0 (0) |
| larynx_large | Loft | - | not two halves | - | - | - | 595 (1.3), 253 (0.6) |
| larynx_large | Field | 44343 | 2262 / 1714 | 9 | 3171 | 7.2 | 595 (1.3), 253 (0.6) |
| larynx_small | Loft | 13617 | 388 / 214 | 4.4 | 260 | 1.9 | 23 (0.2), 3 (0) |
| larynx_small | Field | 13617 | 665 / 187 | 6.3 | 497 | 3.7 | 23 (0.2), 3 (0) |
| nose | Loft | 5950 | 38 / 106 | 2.4 | 42 | 0.7 | 4 (0.1), 0 (0) |
| nose | Field | 5950 | 22 / 106 | 2.1 | 40 | 0.7 | 4 (0.1), 0 (0) |
| scalp | Loft | 41998 | 1163 / 1 | 2.8 | 1036 | 2.5 | 12 (0), 0 (0) |
| scalp | Field | 41998 | 1148 / 1 | 2.7 | 999 | 2.4 | 12 (0), 0 (0) |
| test_bolus_standard | Loft | 32727 | 580 / 607 | 3.6 | 372 | 1.1 | 35 (0.1), 0 (0) |
| test_bolus_standard | Field | 32727 | 582 / 613 | 3.6 | 372 | 1.1 | 35 (0.1), 0 (0) |

## Where the verdict and what Apply returns disagree, and why each fails

- **larynx_large / Loft** - REFUSE: 1 piece(s); specks; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 11632.2 mm² facing away, 30.5° off the axis.
- **larynx_large / Field** - REFUSE: specks. Apply: refused: Split.Specks. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
- **larynx_small / Loft** - REFUSE: specks. Apply: refused: Split.Specks. Best other direction leaves 0 mm² facing away, 0.9° off the axis.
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
| chin | 0 | 292 | 0.247 / 0.58 / 1.15 | (-23.5, -13.1, -27) | 15 (5.1) | 151 | 419 | 8.7 / 15.8 |
| ear | 0 | 260 | 0.254 / 0.52 / 1.15 | (0.9, 28.1, 0.3) | 17 (6.5) | 310 | 517 | 1.8 / 4 |
| eye | 0 | 175 | 0.302 / 0.65 / 1.16 | (13.8, 2.3, -21.6) | 13 (7.4) | 196 | 549 | 3.6 / 7 |
| larynx_large | 0 | 856 | 0.285 / 0.61 / 0.97 | (46.4, -0.3, 24.2) | 66 (7.7) | 278 | 561 |  |
| ↳ | 1 | 116 | 0.413 / 0.83 / 1.3 | (-18.2, -10.3, -39.5) | 9 (7.7) | 374 | 813 |  |
| ↳ | all | 972 | 0.303 / 0.63 / 1.3 | (-18.2, -10.3, -39.5) | 75 (7.7) | 289 | 591 | 21.4 / 42.7 |
| larynx_small | 0 | 340 | 0.290 / 0.54 / 1 | (-34.7, -3.6, 18.6) | 31 (9.1) | 306 | 628 |  |
| ↳ | 1 | 160 | 0.369 / 0.66 / 0.92 | (33.5, -3.6, 2.4) | 20 (12.5) | 406 | 831 |  |
| ↳ | all | 499 | 0.318 / 0.58 / 1 | (-34.7, -3.6, 18.6) | 51 (10.2) | 338 | 693 | 12.2 / 26.4 |
| nose | 0 | 170 | 0.247 / 0.44 / 0.65 | (-19.6, 6.1, 13.6) | 12 (7.1) | 171 | 500 | 4.1 / 7.8 |
| scalp | 0 | 500 | 0.116 / 0.16 / 0.84 | (73.4, -54.3, -23) | 4 (0.8) | 41 | 149 | 17.1 / 33.2 |
| test_bolus_standard | 0 | 415 | 0.184 / 0.37 / 0.71 | (32.2, 4.3, 59.4) | 17 (4.1) | 212 | 389 | 3.8 / 8 |

### The line as cut: the edge where the mating face meets the cavity

| body | sweep | half | length mm (pieces) | fragments (mm) | wobble RMS / p95 / max mm | sharp turns per 100 mm | zigzag ° per 100 mm | off the traced line: mean / max mm | furthest off at | lip angle: p10 / median ° | % of edge with a lip under 30° / 45° |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 304 (3) | 15 (53) | 0.308 / 0.63 / 1.44 | 6.3 | 387 | 0.26 / 3.2 | (46.7, 16.8, -19.9) | 48 / 112 | 0 / 8 |
| chin | Loft | lower | 311 (1) | 1 (1) | 0.306 / 0.7 / 1.36 | 6.1 | 388 | 0.4 / 3.1 | (-46.3, 16.4, -19.2) | 8 / 33 | 48 / 60 |
| chin | Field | upper | 302 (1) | 0 (0) | 0.292 / 0.71 / 1.5 | 7 | 316 | 0.25 / 2.3 | (-44.7, 17.3, -20.5) | 32 / 143 | 9 / 18 |
| chin | Field | lower | 302 (1) | 1 (3) | 0.291 / 0.67 / 1.49 | 7 | 321 | 0.26 / 2.1 | (-24.6, -14.3, -28.5) | 25 / 38 | 24 / 61 |
| ear | Loft | upper | 225 (6) | 14 (20) | 0.289 / 0.56 / 1.13 | 11.1 | 444 | 0.1 / 1.1 | (-1.9, 37.1, -11) | 72 / 90 | 0 / 0 |
| ear | Loft | lower | 231 (1) | 2 (5) | 0.318 / 0.68 / 1.14 | 11.3 | 481 | 0.11 / 0.9 | (-1.8, 36.7, -10.6) | 70 / 91 | 0 / 0 |
| ear | Field | upper | 236 (1) | 0 (0) | 0.322 / 0.69 / 1.15 | 11.4 | 494 | 0.14 / 1 | (-1.9, 36.8, -10.7) | 78 / 94 | 0 / 0 |
| ear | Field | lower | 236 (1) | 0 (0) | 0.323 / 0.7 / 1.16 | 11.4 | 496 | 0.14 / 0.9 | (-1.8, 36.8, -10.7) | 70 / 88 | 0 / 0 |
| eye | Loft | upper | 183 (2) | 2 (7) | 0.397 / 0.89 / 1.45 | 8.8 | 396 | 0.22 / 3.1 | (19.6, -4.3, -17.3) | 48 / 93 | 8 / 10 |
| eye | Loft | lower | 182 (3) | 2 (1) | 0.371 / 0.77 / 1.35 | 8.8 | 377 | 0.18 / 2.4 | (20, -4.9, -16.4) | 61 / 86 | 0 / 3 |
| eye | Field | upper | 175 (1) | 0 (0) | 0.342 / 0.77 / 1.07 | 8 | 304 | 0.21 / 1.7 | (14.7, -0.6, -21.8) | 69 / 98 | 4 / 7 |
| eye | Field | lower | 176 (1) | 0 (0) | 0.356 / 0.81 / 1.09 | 9.1 | 320 | 0.2 / 1.6 | (14.6, -0.5, -21.8) | 61 / 83 | 0 / 2 |
| larynx_large | Field | upper | 1026 (4) | 2 (4) | 0.351 / 0.7 / 1.52 | 11.4 | 467 | 0.81 / 6.4 | (45.9, -30, 38.9) | 39 / 87 | 4 / 17 |
| larynx_large | Field | lower | 1029 (2) | 0 (0) | 0.351 / 0.73 / 1.56 | 11.4 | 483 | 0.8 / 6.4 | (45.9, -30.1, 38.8) | 53 / 96 | 1 / 4 |
| larynx_small | Loft | upper | 503 (5) | 1 (1) | 0.302 / 0.55 / 1.07 | 11.9 | 417 | 0.59 / 6.9 | (-36.2, 0.3, 8.2) | 40 / 88 | 5 / 13 |
| larynx_small | Loft | lower | 552 (9) | 22 (50) | 0.373 / 0.66 / 1.96 | 12.1 | 504 | 0.52 / 7 | (-36.2, 0.3, 7.2) | 65 / 104 | 0 / 3 |
| larynx_small | Field | upper | 510 (4) | 0 (0) | 0.336 / 0.64 / 1.4 | 12.7 | 463 | 0.39 / 3.1 | (-34.2, -6.2, -2.5) | 48 / 84 | 5 / 9 |
| larynx_small | Field | lower | 511 (5) | 6 (6) | 0.336 / 0.67 / 1.4 | 13.3 | 461 | 0.4 / 3 | (-34.1, -6.1, -2.6) | 62 / 98 | 1 / 5 |
| nose | Loft | upper | 165 (4) | 2 (0) | 0.261 / 0.48 / 0.75 | 9.7 | 197 | 0.08 / 0.5 | (0.7, 12.4, 26) | 81 / 96 | 0 / 0 |
| nose | Loft | lower | 164 (3) | 1 (2) | 0.263 / 0.5 / 0.74 | 9.1 | 223 | 0.08 / 0.5 | (0.7, 12.3, 26) | 70 / 89 | 0 / 0 |
| nose | Field | upper | 163 (2) | 0 (0) | 0.266 / 0.51 / 0.76 | 9.8 | 232 | 0.2 / 0.7 | (-20.5, -0.3, -5.3) | 82 / 95 | 0 / 0 |
| nose | Field | lower | 163 (2) | 0 (0) | 0.266 / 0.52 / 0.75 | 9.8 | 231 | 0.19 / 0.7 | (0.1, 11.7, 25.6) | 74 / 87 | 0 / 0 |
| scalp | Loft | upper | 511 (1) | 0 (0) | 0.147 / 0.27 / 0.83 | 2.5 | 181 | 0.24 / 2.4 | (-75.2, -54.1, -24.7) | 10 / 30 | 50 / 79 |
| scalp | Loft | lower | 526 (10) | 30 (70) | 0.106 / 0.18 / 0.82 | 1.9 | 271 | 0.09 / 2.2 | (75.3, -52, -19.6) | 96 / 122 | 0 / 0 |
| scalp | Field | upper | 507 (1) | 0 (0) | 0.134 / 0.17 / 1.13 | 0.4 | 126 | 0.21 / 1.5 | (74.6, -54.7, -24.6) | 35 / 44 | 1 / 52 |
| scalp | Field | lower | 505 (1) | 0 (0) | 0.135 / 0.17 / 1.15 | 0.4 | 125 | 0.17 / 1.5 | (74.5, -54.6, -25.3) | 118 / 139 | 0 / 0 |
| test_bolus_standard | Loft | upper | 417 (3) | 2 (11) | 0.174 / 0.35 / 0.64 | 7 | 438 | 0.06 / 0.3 | (-54.6, 10.3, -33.7) | 76 / 86 | 0 / 0 |
| test_bolus_standard | Loft | lower | 393 (3) | 2 (10) | 0.179 / 0.35 / 0.61 | 5.3 | 227 | 0.06 / 0.3 | (-54.6, 10.3, -33.7) | 75 / 101 | 0 / 1 |
| test_bolus_standard | Field | upper | 393 (2) | 1 (9) | 0.174 / 0.35 / 0.68 | 5.3 | 226 | 0.09 / 0.3 | (-63.3, 10, 8.2) | 78 / 92 | 0 / 0 |
| test_bolus_standard | Field | lower | 393 (2) | 1 (9) | 0.173 / 0.35 / 0.7 | 5.4 | 224 | 0.08 / 0.4 | (34.4, 3, -49.5) | 75 / 89 | 0 / 1 |

### Mating face roughness

| body | sweep | half | mating face mm² | RMS / p99 / max mm | along the axis: RMS / p99 mm | roughest 2 mm patch RMS mm | at | % not measured |
|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 9663 | 0.025 / 0.09 / 0.72 | 0.043 / 0.18 | 0.23 | (-33.8, -18.1, -37.9) | 0 |
| chin | Loft | lower | 9593 | 0.024 / 0.09 / 0.85 | 0.047 / 0.18 | 0.24 | (-31.8, -17.1, -35.6) | 0 |
| chin | Field | upper | 9625 | 0.019 / 0.09 / 0.35 | 0.025 / 0.11 | 0.16 | (-24.2, -14.7, -28.5) | 0 |
| chin | Field | lower | 9602 | 0.019 / 0.09 / 0.83 | 0.025 / 0.11 | 0.2 | (-45.5, 17.8, -20.5) | 0 |
| ear | Loft | upper | 7049 | 0.014 / 0.07 / 0.2 | 0.015 / 0.07 | 0.11 | (0.2, 30.6, -0.3) | 0 |
| ear | Loft | lower | 7046 | 0.014 / 0.07 / 0.19 | 0.015 / 0.07 | 0.1 | (0.2, 30.7, -0.5) | 0 |
| ear | Field | upper | 7050 | 0.011 / 0.04 / 0.41 | 0.011 / 0.04 | 0.14 | (2.4, 15.5, 38.9) | 0 |
| ear | Field | lower | 7047 | 0.011 / 0.04 / 0.49 | 0.012 / 0.04 | 0.14 | (2.5, 15.6, 38.5) | 0 |
| eye | Loft | upper | 5357 | 0.017 / 0.07 / 0.25 | 0.021 / 0.08 | 0.1 | (14.3, 2.3, -23) | 0 |
| eye | Loft | lower | 5361 | 0.017 / 0.07 / 0.25 | 0.020 / 0.08 | 0.09 | (17.9, 1.9, -28.3) | 0 |
| eye | Field | upper | 5287 | 0.015 / 0.06 / 0.44 | 0.016 / 0.07 | 0.17 | (12.6, 2.4, -22.3) | 0 |
| eye | Field | lower | 5286 | 0.015 / 0.06 / 0.45 | 0.017 / 0.07 | 0.16 | (12.8, 2.2, -22.3) | 0 |
| larynx_large | Field | upper | 30207 | 0.026 / 0.12 / 0.75 | 0.112 / 0.37 | 0.28 | (-40.8, -18.1, 15.2) | 0 |
| larynx_large | Field | lower | 30226 | 0.026 / 0.12 / 0.82 | 0.111 / 0.37 | 0.3 | (-40.7, -18.3, 15.6) | 0 |
| larynx_small | Loft | upper | 11312 | 0.027 / 0.11 / 0.44 | 0.037 / 0.17 | 0.22 | (-34.9, -3.5, 18.3) | 0 |
| larynx_small | Loft | lower | 11338 | 0.027 / 0.12 / 0.45 | 0.037 / 0.17 | 0.22 | (-34.9, -4, 17.6) | 0 |
| larynx_small | Field | upper | 11254 | 0.025 / 0.12 / 0.64 | 0.036 / 0.17 | 0.26 | (-35.3, -5.3, 16.6) | 0 |
| larynx_small | Field | lower | 11274 | 0.026 / 0.12 / 0.62 | 0.036 / 0.17 | 0.26 | (-35.3, -5.3, 16.6) | 0 |
| nose | Loft | upper | 4437 | 0.012 / 0.04 / 0.12 | 0.012 / 0.05 | 0.05 | (-1.3, 10, -25.3) | 0 |
| nose | Loft | lower | 4435 | 0.012 / 0.04 / 0.12 | 0.012 / 0.04 | 0.05 | (-1.8, 9.6, -25) | 0 |
| nose | Field | upper | 4359 | 0.012 / 0.05 / 0.35 | 0.013 / 0.06 | 0.13 | (-20.1, 4.9, -13.7) | 0 |
| nose | Field | lower | 4358 | 0.013 / 0.05 / 0.49 | 0.014 / 0.06 | 0.14 | (-20.4, 4.6, -13.3) | 0 |
| scalp | Loft | upper | 15093 | 0.009 / 0.03 / 0.19 | 0.010 / 0.04 | 0.09 | (-75.8, -53.9, -25.3) | 0 |
| scalp | Loft | lower | 15202 | 0.009 / 0.04 / 0.23 | 0.010 / 0.04 | 0.1 | (-72.8, -54.6, -23.5) | 0 |
| scalp | Field | upper | 14629 | 0.016 / 0.08 / 0.57 | 0.020 / 0.1 | 0.17 | (75.2, -55.3, -26) | 0 |
| scalp | Field | lower | 14688 | 0.016 / 0.07 / 0.49 | 0.020 / 0.1 | 0.15 | (-74.1, -55.6, -26.4) | 0 |
| test_bolus_standard | Loft | upper | 14906 | 0.006 / 0.03 / 0.07 | 0.006 / 0.03 | 0.03 | (-56.3, 11.2, -32.2) | 0 |
| test_bolus_standard | Loft | lower | 14902 | 0.006 / 0.03 / 0.07 | 0.006 / 0.03 | 0.03 | (-56.8, 11.1, -32.7) | 0 |
| test_bolus_standard | Field | upper | 14802 | 0.007 / 0.03 / 0.34 | 0.007 / 0.03 | 0.11 | (-60.3, 14.7, -17.1) | 0 |
| test_bolus_standard | Field | lower | 14798 | 0.007 / 0.03 / 0.35 | 0.007 / 0.03 | 0.12 | (-60.4, 14.5, -17.3) | 0 |

### Thin parts

The uncut mould's own row comes first for each body: what was thin before the split.

| body | sweep | half | skin mm² | under 1 mm: mm² (%) | of it made by the cut: mm² (%) | that against cavity / outer wall / channel / more mating face mm² | under 2 mm: mm² (%) | of it made by the cut: mm² (%) | patches the cut made | largest: mm², median mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | uncut mould | - | 60941 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| chin | Loft | upper | 38555 | 258.1 (0.67) | 258.1 (0.67) | 96 / 162 / 0 / 0 | 478.1 (1.24) | 478 (1.24) | 3 | 131.2, 0.51 | (-43.9, 32.8, 46.6) |
| chin | Loft | lower | 41512 | 1085.7 (2.62) | 1085.6 (2.62) | 656 / 430 / 0 / 0 | 1507.3 (3.63) | 1507.3 (3.63) | 6 | 482.5, 0.27 | (-12.9, 15.1, 28.5) |
| chin | Field | upper | 37465 | 308.6 (0.82) | 308.6 (0.82) | 168 / 141 / 0 / 0 | 730.3 (1.95) | 730.2 (1.95) | 3 | 166.2, 0.21 | (3.2, -15.3, -22.3) |
| chin | Field | lower | 42605 | 755.8 (1.77) | 755.8 (1.77) | 572 / 183 / 0 / 0 | 1086.8 (2.55) | 1086.8 (2.55) | 8 | 461.7, 0.26 | (-12.7, 15.1, 28.7) |
| ear | uncut mould | - | 49161 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| ear | Loft | upper | 31603 | 0.4 (0) | 0.4 (0) | 0 / 0 / 0 / 0 | 0.5 (0) | 0.5 (0) | 0 | - | - |
| ear | Loft | lower | 31582 | 7.3 (0.02) | 7.3 (0.02) | 7 / 0 / 0 / 0 | 10.6 (0.03) | 10.6 (0.03) | 1 | 5, 0.39 | (-4.7, 33.8, -26.2) |
| ear | Field | upper | 31587 | 0.5 (0) | 0.5 (0) | 1 / 0 / 0 / 0 | 1 (0) | 1 (0) | 0 | - | - |
| ear | Field | lower | 31599 | 1.6 (0.01) | 1.6 (0.01) | 2 / 0 / 0 / 0 | 4.9 (0.02) | 4.9 (0.02) | 0 | - | - |
| eye | uncut mould | - | 30372 | 0.1 (0) | - | - | 0.1 (0) | - | - | - | - |
| eye | Loft | upper | 20185 | 65.1 (0.32) | 65.1 (0.32) | 65 / 0 / 0 / 0 | 66.8 (0.33) | 66.8 (0.33) | 1 | 65.1, 0.13 | (16.8, -3, -19) |
| eye | Loft | lower | 20841 | 35.9 (0.17) | 35.8 (0.17) | 30 / 0 / 6 / 0 | 42.6 (0.2) | 42.5 (0.2) | 5 | 8.6, 0.32 | (6.3, -0.7, 29.4) |
| eye | Field | upper | 19831 | 61.7 (0.31) | 61.7 (0.31) | 62 / 0 / 0 / 0 | 83.5 (0.42) | 83.5 (0.42) | 1 | 59.9, 0.47 | (17, -4, -18.7) |
| eye | Field | lower | 21056 | 47.1 (0.22) | 47.1 (0.22) | 23 / 0 / 24 / 0 | 68.2 (0.32) | 68.1 (0.32) | 6 | 16.8, 0.12 | (-20.7, -2.3, 29.6) |
| larynx_large | uncut mould | - | 191007 | 1.9 (0) | - | - | 1.9 (0) | - | - | - | - |
| larynx_large | Field | upper | 125937 | 747.4 (0.59) | 746.1 (0.59) | 663 / 62 / 17 / 5 | 1883.2 (1.5) | 1880.9 (1.49) | 21 | 484.3, 0.28 | (11.1, -28.4, -9.2) |
| larynx_large | Field | lower | 125316 | 569 (0.45) | 569 (0.45) | 172 / 380 / 15 / 3 | 1004.1 (0.8) | 1004.1 (0.8) | 23 | 254.2, 0.34 | (7.3, 5.8, 66.6) |
| larynx_small | uncut mould | - | 71654 | 15.1 (0.02) | - | - | 22.3 (0.03) | - | - | - | - |
| larynx_small | Loft | upper | 45455 | 214 (0.47) | 210 (0.46) | 112 / 96 / 2 / 0 | 326.1 (0.72) | 319.5 (0.7) | 11 | 79, 0.52 | (-47.3, 12.8, -35.7) |
| larynx_small | Loft | lower | 48719 | 102.6 (0.21) | 92.8 (0.19) | 68 / 0 / 25 / 0 | 166.4 (0.34) | 153.7 (0.32) | 6 | 25, 0.47 | (-25.7, 0.3, 37.7) |
| larynx_small | Field | upper | 45756 | 319.5 (0.7) | 315 (0.69) | 243 / 10 / 62 / 0 | 635.5 (1.39) | 628.7 (1.37) | 11 | 170.1, 0.47 | (-32.1, -5.3, 7.5) |
| larynx_small | Field | lower | 48327 | 61 (0.13) | 53.7 (0.11) | 44 / 0 / 10 / 0 | 130 (0.27) | 117.9 (0.24) | 7 | 13.3, 0.53 | (1.6, 22.8, 4.5) |
| nose | uncut mould | - | 31598 | 0.2 (0) | - | - | 0.2 (0) | - | - | - | - |
| nose | Loft | upper | 18394 | 0 (0) | 0 (0) | 0 / 0 / 0 / 0 | 0 (0) | 0 (0) | 0 | - | - |
| nose | Loft | lower | 22024 | 5.9 (0.03) | 5.7 (0.03) | 6 / 0 / 0 / 0 | 5.9 (0.03) | 5.7 (0.03) | 1 | 2.3, 0.55 | (-17.5, 6.7, 15.6) |
| nose | Field | upper | 18130 | 3.9 (0.02) | 3.8 (0.02) | 4 / 0 / 0 / 0 | 8.4 (0.05) | 8.4 (0.05) | 1 | 3.8, 0.78 | (-20.1, -2.9, 0.7) |
| nose | Field | lower | 22135 | 2 (0.01) | 1.8 (0.01) | 2 / 0 / 0 / 0 | 5.3 (0.02) | 5.1 (0.02) | 0 | - | - |
| scalp | uncut mould | - | 152115 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| scalp | Loft | upper | 87992 | 1341.6 (1.52) | 1341.6 (1.52) | 1179 / 163 / 0 / 0 | 1762.9 (2) | 1762.9 (2) | 9 | 744.5, 0.23 | (-1.1, -5.8, 59.2) |
| scalp | Loft | lower | 94239 | 0 (0) | 0 (0) | 0 / 0 / 0 / 0 | 0 (0) | 0 (0) | 0 | - | - |
| scalp | Field | upper | 88696 | 685.7 (0.77) | 685.7 (0.77) | 686 / 0 / 0 / 0 | 1164.2 (1.31) | 1164.2 (1.31) | 12 | 558.1, 0.22 | (0.9, -5.8, 59.2) |
| scalp | Field | lower | 92611 | 0 (0) | 0 (0) | 0 / 0 / 0 / 0 | 0 (0) | 0 (0) | 0 | - | - |
| test_bolus_standard | uncut mould | - | 119659 | 0.1 (0) | - | - | 0.1 (0) | - | - | - | - |
| test_bolus_standard | Loft | upper | 72045 | 3.2 (0) | 3.1 (0) | 0 / 0 / 3 / 0 | 3.2 (0) | 3.1 (0) | 1 | 2.1, 0.33 | (45.8, 4.8, 69.1) |
| test_bolus_standard | Loft | lower | 77306 | 6.6 (0.01) | 6.6 (0.01) | 7 / 0 / 0 / 0 | 6.6 (0.01) | 6.6 (0.01) | 1 | 6.6, 0.18 | (-61.3, 14.8, -14.3) |
| test_bolus_standard | Field | upper | 71791 | 0.2 (0) | 0.1 (0) | 0 / 0 / 0 / 0 | 0.8 (0) | 0.7 (0) | 0 | - | - |
| test_bolus_standard | Field | lower | 77352 | 7.9 (0.01) | 7.9 (0.01) | 8 / 0 / 0 / 0 | 21.8 (0.03) | 21.8 (0.03) | 1 | 6.4, 0.21 | (-61.8, 14.4, -13.3) |

### Land: from the traced line to the outer wall, across the mating face

| body | sweep | half | least mm | at | p10 mm | median mm | % of line under 1 mm | % under 2 mm | % enclosed | % off the face |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 18.44 | (-43.7, 17.4, -15.7) | 19.7 | 25.1 | 0 | 0 | 2.4 | 0 |
| chin | Loft | lower | 18.43 | (43.7, 17.4, -17.6) | 19.5 | 25.1 | 0 | 0 | 1 | 0.3 |
| chin | Field | upper | 18.37 | (43.4, 15.4, -21.7) | 19.3 | 25.9 | 0 | 0 | 0 | 0 |
| chin | Field | lower | 18.36 | (43.4, 15.4, -21.7) | 19.4 | 25.9 | 0 | 0 | 0 | 0 |
| ear | Loft | upper | 16.04 | (-4.5, -36.8, 9.2) | 16.7 | 18.9 | 0 | 0 | 1.9 | 9.2 |
| ear | Loft | lower | 16.04 | (-4.5, -36.8, 9.2) | 16.7 | 18.9 | 0 | 0 | 0.4 | 8.8 |
| ear | Field | upper | 16.07 | (-4.5, -36.8, 9.2) | 16.7 | 19.1 | 0 | 0 | 0 | 9.2 |
| ear | Field | lower | 16.07 | (-4.5, -36.8, 9.2) | 16.7 | 19 | 0 | 0 | 0 | 9.2 |
| eye | Loft | upper | 15.76 | (23.1, -5.5, -11) | 16.5 | 19.9 | 0 | 0 | 0.6 | 0 |
| eye | Loft | lower | 15.77 | (23.1, -5.5, -11) | 16.6 | 20 | 0 | 0 | 0.6 | 0 |
| eye | Field | upper | 15.73 | (23.1, -5.5, -11) | 16.6 | 20.1 | 0 | 0 | 0 | 0 |
| eye | Field | lower | 15.73 | (23.1, -5.5, -11) | 16.6 | 20.1 | 0 | 0 | 0 | 0 |
| larynx_large | Field | upper | 18.56 | (114.4, 5.5, -42.3) | 20.3 | 33.7 | 0 | 0 | 12.3 | 8.1 |
| larynx_large | Field | lower | 18.55 | (114.4, 5.5, -42.3) | 20.3 | 33.8 | 0 | 0 | 11.9 | 8 |
| larynx_small | Loft | upper | 17.01 | (-4.4, 16.1, 44.8) | 17.5 | 21.8 | 0 | 0 | 32.2 | 4.4 |
| larynx_small | Loft | lower | 17 | (-4.4, 16.1, 44.8) | 17.6 | 22.6 | 0 | 0 | 41.8 | 0 |
| larynx_small | Field | upper | 16.96 | (40.6, -15.6, 12) | 18.5 | 22.7 | 0 | 0 | 32.6 | 0 |
| larynx_small | Field | lower | 16.95 | (40.6, -15.6, 12) | 18.5 | 22.7 | 0 | 0 | 32.4 | 0 |
| nose | Loft | upper | 15.64 | (-20.4, -2.6, -2.9) | 15.8 | 16.5 | 0 | 0 | 1.2 | 0 |
| nose | Loft | lower | 15.63 | (-20.4, -2.6, -2.9) | 15.8 | 16.6 | 0 | 0 | 0.6 | 0 |
| nose | Field | upper | 15.65 | (20.6, 8.8, 17.5) | 15.9 | 16.7 | 0 | 0 | 0 | 0 |
| nose | Field | lower | 15.66 | (20.6, 8.8, 17.5) | 15.9 | 16.7 | 0 | 0 | 0 | 0 |
| scalp | Loft | upper | 18.08 | (-2.8, 1.9, -59.4) | 18.9 | 22.7 | 0 | 0 | 0 | 0 |
| scalp | Loft | lower | 18.07 | (-2.8, 1.9, -59.4) | 18.9 | 22.7 | 0 | 0 | 1.8 | 0 |
| scalp | Field | upper | 17.62 | (-2.8, 1.9, -59.4) | 18.4 | 22.1 | 0 | 0 | 0 | 0 |
| scalp | Field | lower | 17.63 | (-2.8, 1.9, -59.4) | 18.4 | 22.1 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Loft | upper | 16.72 | (-65.2, 12.6, -0.3) | 18.4 | 24.3 | 0 | 0 | 0.7 | 0 |
| test_bolus_standard | Loft | lower | 16.75 | (-65.2, 12.6, -0.3) | 18.3 | 24.1 | 0 | 0 | 0.2 | 0 |
| test_bolus_standard | Field | upper | 16.78 | (-65.2, 12.6, -0.3) | 18.3 | 24.1 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Field | lower | 16.79 | (-65.2, 12.6, -0.3) | 18.3 | 24.1 | 0 | 0 | 0 | 0 |

### Thin for its size: each half's thinnest section against its own longest side

| body | sweep | half | half, mm | longest side mm | thinnest section mm | % of the longest side | at | that stretch mm² | half the wall is under mm | % of the longest side | land p10 mm | % of the longest side |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 124.2 × 65.8 × 105.7 | 124.2 | 5.41 | 4.4 | (-37.8, 29.9, 43.8) | 896 | 25.02 | 20.1 | 19.7 | 15.9 |
| chin | Loft | lower | 124.2 × 65.7 × 103.8 | 124.2 | 2.51 | 2 | (0, -30.9, -46.1) | 695 | 23.84 | 19.2 | 19.5 | 15.7 |
| chin | Field | upper | 124.2 × 57.1 × 105.7 | 124.2 | 3.77 | 3 | (5.7, 31.4, 50.2) | 1222 | 25.3 | 20.4 | 19.3 | 15.6 |
| chin | Field | lower | 124.2 × 65.7 × 105.7 | 124.2 | 6.79 | 5.5 | (-19.8, 15.3, 23.1) | 818 | 23.56 | 19 | 19.4 | 15.6 |
| ear | Loft | upper | 28.5 × 106 × 112.5 | 112.5 | 16.03 | 14.3 | (-4.7, -47.6, 1.2) | 617 | 20.64 | 18.3 | 16.7 | 14.8 |
| ear | Loft | lower | 31.1 × 106 × 112.5 | 112.5 | 12.89 | 11.5 | (3.4, 45.8, 25.5) | 635 | 19.16 | 17 | 16.7 | 14.8 |
| ear | Field | upper | 27.8 × 106 × 112.5 | 112.5 | 16.03 | 14.3 | (-4.3, -47.6, -2.2) | 641 | 20.57 | 18.3 | 16.7 | 14.8 |
| ear | Field | lower | 31.3 × 106 × 112.5 | 112.5 | 12.89 | 11.5 | (2.5, 46.3, 19.8) | 653 | 19.13 | 17 | 16.7 | 14.8 |
| eye | Loft | upper | 78.5 × 30.9 × 90.7 | 90.7 | 13.3 | 14.7 | (-34, -5, 10.9) | 418 | 21.22 | 23.4 | 16.5 | 18.2 |
| eye | Loft | lower | 78.5 × 30.7 × 90.7 | 90.7 | 13.57 | 15 | (33.3, -10.3, 13.6) | 370 | 21.79 | 24 | 16.6 | 18.3 |
| eye | Field | upper | 78.4 × 30.5 × 90.7 | 90.7 | 13.16 | 14.5 | (-34.1, -4.8, 7) | 495 | 21.54 | 23.7 | 16.6 | 18.3 |
| eye | Field | lower | 78.5 × 30.5 × 90.7 | 90.7 | 14.65 | 16.1 | (34.3, -7.1, 5.6) | 376 | 21.98 | 24.2 | 16.6 | 18.3 |
| larynx_large | Field | upper | 265.8 × 97.5 × 147.3 | 265.8 | 10.81 | 4.1 | (0.6, -28.2, -6) | 2908 | 31.27 | 11.8 | 20.3 | 7.6 |
| larynx_large | Field | lower | 265.8 × 100.7 × 147.3 | 265.8 | 11.37 | 4.3 | (1.8, 5, 65.5) | 2043 | 45.46 | 17.1 | 20.3 | 7.7 |
| larynx_small | Loft | upper | 115.2 × 77.1 × 124.4 | 124.4 | 16.4 | 13.2 | (-47.2, 12.8, -29.7) | 418 | 27.9 | 22.4 | 17.5 | 14.1 |
| larynx_small | Loft | lower | 115.3 × 66.8 × 124.4 | 124.4 | 16.87 | 13.6 | (43.2, -29.1, -13.2) | 404 | 32.59 | 26.2 | 17.6 | 14.1 |
| larynx_small | Field | upper | 114.5 × 75.4 × 124.4 | 124.4 | 16.63 | 13.4 | (-34.6, -6.1, 6) | 450 | 29.2 | 23.5 | 18.5 | 14.9 |
| larynx_small | Field | lower | 114.8 × 67.9 × 124.4 | 124.4 | 16.37 | 13.2 | (49.3, -38.3, -9.1) | 494 | 32.68 | 26.3 | 18.5 | 14.8 |
| nose | Loft | upper | 72.7 × 43.8 × 84 | 84 | 13.49 | 16.1 | (-30.4, 7, 29.1) | 201 | 20.41 | 24.3 | 15.8 | 18.9 |
| nose | Loft | lower | 72.7 × 47.8 × 84 | 84 | 15.71 | 18.7 | (32.4, -9.3, 0.4) | 162 | 34.05 | 40.5 | 15.8 | 18.8 |
| nose | Field | upper | 72.7 × 43.8 × 84 | 84 | 14.43 | 17.2 | (-29.4, 6.4, 28.9) | 237 | 21.21 | 25.2 | 15.9 | 19 |
| nose | Field | lower | 72.7 × 46.9 × 84 | 84 | 15.7 | 18.7 | (33, -8.5, 0.4) | 177 | 32.65 | 38.9 | 15.9 | 19 |
| scalp | Loft | upper | 185.3 × 95.2 × 155.1 | 185.3 | 11.6 | 6.3 | (-1.1, -5.8, 59.2) | 975 | 23.43 | 12.6 | 18.9 | 10.2 |
| scalp | Loft | lower | 185.3 × 90 × 155.1 | 185.3 | 18.41 | 9.9 | (1.8, -8, 68.2) | 1450 | 37.82 | 20.4 | 18.9 | 10.2 |
| scalp | Field | upper | 183.7 × 96.4 × 155.1 | 183.7 | 17.25 | 9.4 | (-2.6, -5.9, 59.1) | 1374 | 24 | 13.1 | 18.4 | 10 |
| scalp | Field | lower | 185.3 × 90 × 155.1 | 185.3 | 18.21 | 9.8 | (2.5, -8.1, 68.8) | 1470 | 37.88 | 20.4 | 18.4 | 9.9 |
| test_bolus_standard | Loft | upper | 162.4 × 51.5 × 169 | 169 | 17.64 | 10.4 | (-72.8, 12.5, 1.2) | 956 | 25.47 | 15.1 | 18.4 | 10.9 |
| test_bolus_standard | Loft | lower | 162.4 × 61.7 × 169 | 169 | 17 | 10.1 | (73.7, 7.5, -11.8) | 1214 | 25.56 | 15.1 | 18.3 | 10.8 |
| test_bolus_standard | Field | upper | 162.4 × 51.5 × 169 | 169 | 17.6 | 10.4 | (-73.7, 12, -1.7) | 1000 | 24.89 | 14.7 | 18.3 | 10.8 |
| test_bolus_standard | Field | lower | 162.4 × 61.9 × 169 | 169 | 17.06 | 10.1 | (73.6, 7.4, -13) | 1194 | 25.93 | 15.3 | 18.3 | 10.8 |

### Standing: each half on the mould's two flat ends

| body | sweep | half | stands better on | tips at ° | height ÷ narrowest footprint | height mm | narrowest footprint mm | base: contact mm², tips at °, slenderness | top: contact mm², tips at °, slenderness | centre of mass |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | base | 29.6 | 1.6 | 105.7 | 65.7 | 6616, 29.6, 1.6 | 294, 0, 14.5 | (0.9, 13.3, -17) |
| chin | Loft | lower | top | 35.3 | 1.6 | 103.8 | 64.8 | 0, nothing flat | 6313, 35.3, 1.6 | (-0.2, -6.1, 16.2) |
| chin | Field | upper | base | 27.2 | 1.9 | 105.7 | 57.1 | 5842, 27.2, 1.9 | 127, 0, 22.5 | (-0.4, 14.9, -16.3) |
| chin | Field | lower | top | 33.3 | 1.6 | 105.7 | 65.4 | 765, 0, 6.8 | 6479, 33.3, 1.6 | (1.1, -6.7, 14.1) |
| ear | Loft | upper | top | 12.7 | 4.1 | 112.5 | 27.6 | 1789, 7.7, 5.5 | 2363, 12.7, 4.1 | (-10.9, 2, 2.3) |
| ear | Loft | lower | base | 14.3 | 3.7 | 112.5 | 30.3 | 2418, 14.3, 3.7 | 1845, 9.3, 4.3 | (10.6, -2.4, -2.8) |
| ear | Field | upper | top | 12.6 | 4.2 | 112.5 | 26.9 | 1753, 7.3, 5.7 | 2335, 12.6, 4.2 | (-11, 2, 2.3) |
| ear | Field | lower | base | 14.3 | 3.7 | 112.5 | 30.5 | 2454, 14.3, 3.7 | 1873, 9.2, 4.4 | (10.6, -2.3, -2.8) |
| eye | Loft | upper | top | 14.7 | 3.3 | 90.7 | 27.3 | 1287, 12.5, 3.7 | 1362, 14.7, 3.3 | (1.8, 5.7, 1.7) |
| eye | Loft | lower | base | 15.5 | 3 | 90.7 | 29.8 | 1816, 15.5, 3 | 1740, 15.2, 3.1 | (-1.3, -15.6, 0.8) |
| eye | Field | upper | base | 12.4 | 3.7 | 90.7 | 24.3 | 1389, 12.4, 3.7 | 1368, 12.3, 3.7 | (1.7, 6.1, 1.1) |
| eye | Field | lower | top | 15.6 | 3.4 | 90.7 | 26.3 | 1714, 15.5, 3.5 | 1735, 15.6, 3.4 | (-1.2, -15.5, 1.4) |
| larynx_large | Field | upper | base | 32.6 | 1.6 | 147.3 | 89.7 | 17491, 32.6, 1.6 | 4833, 10.5, 2.7 | (1.7, 22, -20.4) |
| larynx_large | Field | lower | top | 31.9 | 1.5 | 147.3 | 97.5 | 4371, 0, 4.1 | 17028, 31.9, 1.5 | (0.3, -16.1, 5.5) |
| larynx_small | Loft | upper | base | 17.8 | 2.9 | 124.4 | 42.6 | 2647, 17.8, 2.9 | 2571, 11.5, 3.1 | (11.5, 19.5, -2.4) |
| larynx_small | Loft | lower | top | 22.4 | 2.2 | 124.4 | 57.2 | 4196, 21.5, 2.2 | 4273, 22.4, 2.2 | (4.8, -10.1, 1) |
| larynx_small | Field | upper | base | 19.5 | 2.9 | 124.4 | 42.4 | 3302, 19.5, 2.9 | 2636, 10.9, 3.4 | (11.7, 20.1, -3.2) |
| larynx_small | Field | lower | top | 22.1 | 2.3 | 124.4 | 53.9 | 3542, 18.6, 2.7 | 4209, 22.1, 2.3 | (4.7, -10.7, 1.8) |
| nose | Loft | upper | base | 13.9 | 3.3 | 84 | 25.4 | 1298, 13.9, 3.3 | 1032, 7.7, 4 | (0.2, 16.3, -1.4) |
| nose | Loft | lower | top | 28.1 | 1.9 | 84 | 45.2 | 2278, 24.1, 2 | 2544, 28.1, 1.9 | (-0.3, -9.9, 0.8) |
| nose | Field | upper | base | 14.2 | 3.3 | 84 | 25.3 | 1381, 14.2, 3.3 | 1117, 8.6, 3.9 | (0.2, 16.6, -1.4) |
| nose | Field | lower | top | 27.2 | 1.9 | 84 | 43.7 | 2195, 22.4, 2.1 | 2460, 27.2, 1.9 | (-0.3, -9.9, 0.7) |
| scalp | Loft | upper | top | 23.3 | 2.4 | 155.1 | 64.2 | 4136, 9.8, 3.4 | 6924, 23.3, 2.4 | (1.2, 9.2, 4.8) |
| scalp | Loft | lower | base | 25.3 | 2 | 155.1 | 78 | 8361, 25.3, 2 | 5572, 13.1, 2.5 | (0.8, -29.1, -2.5) |
| scalp | Field | upper | top | 22.2 | 2.5 | 155.1 | 62.3 | 5698, 19.4, 2.6 | 6957, 22.2, 2.5 | (1.4, 9.1, 3) |
| scalp | Field | lower | base | 21.9 | 2.1 | 155.1 | 72.8 | 6799, 21.9, 2.1 | 5540, 14.2, 2.5 | (0.5, -29.7, -1.1) |
| test_bolus_standard | Loft | upper | base | 9.9 | 5.1 | 169 | 32.8 | 4205, 9.9, 5.1 | 3883, 8.3, 5.6 | (-0.1, 15, -2.7) |
| test_bolus_standard | Loft | lower | top | 16.2 | 3.2 | 169 | 53.4 | 5075, 14.1, 3.3 | 5397, 16.2, 3.2 | (-1.5, -17.4, 0.5) |
| test_bolus_standard | Field | upper | base | 9 | 5.5 | 169 | 30.7 | 3969, 9, 5.5 | 3688, 7.8, 5.8 | (0.1, 15.1, -2.5) |
| test_bolus_standard | Field | lower | top | 16.3 | 3.1 | 169 | 53.7 | 5310, 14.6, 3.3 | 5592, 16.3, 3.1 | (-1.7, -17.4, 0.3) |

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
| chin | Loft | upper | 436 | 28 | 114 | 15.3 (3.5) | 30.5 (7) | 57.2 (13.1) | 30.5 / 0 | 2, 27 | (-43.9, 33.7, 48.4) | 2, **41.2** | (-49.4, 33, 44.2) |
| chin | Loft | lower | 446 | 31 | 66 | 0 (0) | 76 (17) | 156.9 (35.2) | 76 / 0 | 1, 76 | (-2.1, -31.9, -48) | 2, **136.3** | (-11.3, -31.8, -49) |
| chin | Field | upper | 409 | 27 | 83 | 4.4 (1.1) | 22.8 (5.6) | 53.6 (13.1) | 22.8 / 0 | 2, 13.8 | (49.9, 32.8, 49) | 3, **27.0** | (53.7, 30.9, 43.9) |
| chin | Field | lower | 427 | 52 | 93 | 0 (0) | 0 (0) | 59.1 (13.9) | 0 / 0 | 0, 0 | - | 4, **26.6** | (-46.4, -10.8, -43.4) |
| ear | Loft | upper | 436 | 78 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| ear | Loft | lower | 433 | 69 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| ear | Field | upper | 418 | 86 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| ear | Field | lower | 408 | 69 | 88 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| eye | Loft | upper | 342 | 72 | 92 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| eye | Loft | lower | 339 | 67 | 89 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| eye | Field | upper | 338 | 77 | 88 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| eye | Field | lower | 336 | 85 | 91 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| larynx_large | Field | upper | 813 | 52 | 71 | 0 (0) | 0 (0) | 79.4 (9.8) | 0 / 0 | 0, 0 | - | 1, **79.4** | (-123, 32.5, 28.7) |
| larynx_large | Field | lower | 801 | 33 | 105 | 0 (0) | 17.8 (2.2) | 139.8 (17.5) | 17.8 / 0 | 2, 10.1 | (122.6, -13.9, -77.5) | 3, **97.4** | (1.1, 5.7, 66.6) |
| larynx_small | Loft | upper | 504 | 57 | 89 | 0 (0) | 0 (0) | 43.1 (8.6) | 0 / 0 | 0, 0 | - | 4, **33.3** | (-46.7, 13.5, -40.4) |
| larynx_small | Loft | lower | 502 | 64 | 91 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| larynx_small | Field | upper | 475 | 59 | 87 | 0 (0) | 0 (0) | 25.1 (5.3) | 0 / 0 | 0, 0 | - | 2, **18.1** | (-47.3, 12.8, -42.5) |
| larynx_small | Field | lower | 454 | 77 | 93 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| nose | Loft | upper | 319 | 71 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| nose | Loft | lower | 319 | 79 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| nose | Field | upper | 314 | 79 | 89 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| nose | Field | lower | 314 | 84 | 91 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| scalp | Loft | upper | 695 | 53 | 78 | 0 (0) | 0 (0) | 115.9 (16.7) | 0 / 0 | 0, 0 | - | 4, **43.3** | (-86.6, -26.5, 56.2) |
| scalp | Loft | lower | 693 | 63 | 102 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| scalp | Field | upper | 676 | 62 | 84 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| scalp | Field | lower | 653 | 79 | 96 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| test_bolus_standard | Loft | upper | 653 | 80 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| test_bolus_standard | Loft | lower | 665 | 70 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| test_bolus_standard | Field | upper | 652 | 87 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |
| test_bolus_standard | Field | lower | 662 | 75 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0, 0 | - | 0, 0.0 | - |

### Thin end: how thick each half is along the pull where it is thinnest

| body | sweep | half | pull off square ° | a face square to the pull would leave, of the wall | wall mm | thin end: of the wall (mm) | where | mating face's lean there ° | at the top: of the wall (mm; median across the width mm) | at the base: of the wall (mm; median mm) | between the ends: of the wall (mm) | at | the mould's own wall behind the cavity, along the pull: of the wall (mm) | by area: thin end mm² ÷ thick end mm² |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 31.2 | 0.39 | 16.4 | **0.00** (0) | at the top | 25 | 0 (0; 3.7) | 2.52 (41.3; 63.5) | 0 (0) | (-34.7, 5.9, 52.4) | 0.98 (16.1) | top 294 ÷ 6616 = 0.04 |
| chin | Loft | lower | 31.2 | 0.39 | 16.4 | **0.00** (0) | at the base | 48 | 2.52 (41.3; 58.7) | 0 (0; 0) | 0 (0) | (44.7, -3, -52.8) | 0.99 (16.2) | base 0 ÷ 6313 = 0.00 |
| chin | Field | upper | 26.1 | 0.51 | 16.4 | **0.01** (0.2) | at the top | 24 | 0.01 (0.2; 1.4) | 2.92 (47.8; 53.1) | 0.03 (0.5) | (44.7, 6.7, 52.4) | 0.99 (16.2) | top 127 ÷ 5842 = 0.02 |
| chin | Field | lower | 26.1 | 0.51 | 16.4 | **0.00** (0) | at the base | 41 | 2.69 (44.1; 61) | 0 (0; 9.1) | 0 (0) | (47.1, 2.1, -52.8) | 0.99 (16.2) | base 765 ÷ 6479 = 0.12 |
| ear | Loft | upper | 2.7 | 0.95 | 16.2 | 1.05 (17) | between the ends | 0 | 1.29 (20.9; 23.3) | 1.08 (17.5; 18.3) | 1.05 (17) | (-7.8, 37.4, -27.6) | 0.98 (15.9) | base 1789 ÷ 2363 = 0.76 |
| ear | Loft | lower | 2.7 | 0.95 | 16.2 | 0.82 (13.3) | at the top | 3 | 0.82 (13.3; 20.8) | 1.28 (20.8; 25.8) | 0.82 (13.3) | (11.4, 36.5, 55.8) | 0.99 (16) | top 1845 ÷ 2418 = 0.76 |
| ear | Field | upper | 2.7 | 0.95 | 16.2 | 1.04 (16.8) | at the base | 4 | 1.29 (20.9; 22.6) | 1.04 (16.8; 17.9) | 1.04 (16.8) | (-9.9, -6.1, -56.2) | 0.98 (15.9) | base 1753 ÷ 2335 = 0.75 |
| ear | Field | lower | 2.7 | 0.95 | 16.2 | 0.86 (13.9) | at the top | 2 | 0.86 (13.9; 21) | 1.33 (21.6; 26.4) | 0.86 (13.9) | (11.5, 36.5, 55.8) | 0.99 (16) | top 1873 ÷ 2454 = 0.76 |
| eye | Loft | upper | 0.4 | 0.99 | 15.88 | 0.96 (15.2) | at the base | 8 | 1.02 (16.1; 18.3) | 0.96 (15.2; 19.3) | 0.96 (15.2) | (23.4, 5.1, -43.8) | 0.98 (15.6) | base 1287 ÷ 1362 = 0.94 |
| eye | Loft | lower | 0.4 | 0.99 | 15.88 | 1.03 (16.4) | between the ends | 0 | 1.27 (20.2; 26.7) | 1.38 (21.9; 25.8) | 1.03 (16.4) | (23, -13.2, 8.7) | 0.99 (15.7) | top 1740 ÷ 1816 = 0.96 |
| eye | Field | upper | 0.4 | 0.99 | 15.88 | 1.00 (15.9) | between the ends | -1 | 1 (15.9; 21.3) | 1.1 (17.5; 21.7) | 1 (15.9) | (-23.6, 6.1, 45.6) | 0.98 (15.6) | top 1368 ÷ 1389 = 0.99 |
| eye | Field | lower | 0.4 | 0.99 | 15.88 | 1.13 (18) | between the ends | -2 | 1.41 (22.3; 25.1) | 1.42 (22.6; 24.8) | 1.13 (18) | (17.1, -13.2, 5.8) | 0.99 (15.7) | base 1714 ÷ 1735 = 0.99 |
| larynx_large | Field | upper | 21.9 | 0.60 | 18.44 | **0.10** (1.9) | at the top | 12 | 0.1 (1.9; 22.2) | 2.23 (41.2; 75.1) | 0.11 (2.1) | (-113.7, 10.7, 66.3) | 1 (18.4) | top 4833 ÷ 17491 = 0.28 |
| larynx_large | Field | lower | 21.9 | 0.60 | 18.44 | **0.08** (1.4) | at the base | 26 | 3.18 (58.7; 65.9) | 0.08 (1.4; 24.4) | 0.09 (1.7) | (114.7, -3, -80.5) | 1 (18.4) | base 4371 ÷ 17028 = 0.26 |
| larynx_small | Loft | upper | 1.6 | 0.97 | 16.37 | 1.11 (18.2) | between the ends | 0 | 1.17 (19.1; 24.3) | 1.19 (19.5; 25) | 1.11 (18.2) | (45.2, 2.9, 43.9) | 1 (16.3) | top 2571 ÷ 2647 = 0.97 |
| larynx_small | Loft | lower | 1.6 | 0.97 | 16.37 | 0.90 (14.7) | between the ends | -19 | 1.58 (25.8; 36.7) | 1.65 (27; 41.6) | 0.9 (14.7) | (7.3, -8.6, -22.8) | 0.99 (16.2) | base 4196 ÷ 4273 = 0.98 |
| larynx_small | Field | upper | 3.9 | 0.93 | 16.37 | 1.22 (20) | between the ends | -6 | 1.35 (22.2; 26.6) | 1.39 (22.8; 32.8) | 1.22 (20) | (32.6, 4.6, 32.9) | 1 (16.3) | top 2636 ÷ 3302 = 0.80 |
| larynx_small | Field | lower | 3.9 | 0.93 | 16.37 | 0.93 (15.1) | between the ends | -3 | 1.42 (23.3; 36.3) | 1.11 (18.2; 34.9) | 0.93 (15.1) | (-33.9, 1.2, 3.1) | 0.97 (15.8) | base 3542 ÷ 4209 = 0.84 |
| nose | Loft | upper | 2.6 | 0.95 | 15.79 | 0.95 (15.1) | at the top | 9 | 0.95 (15.1; 17) | 1.15 (18.2; 20.5) | 0.96 (15.1) | (20.7, 11.4, 41.7) | 0.99 (15.6) | top 1032 ÷ 1298 = 0.80 |
| nose | Loft | lower | 2.6 | 0.95 | 15.79 | 1.22 (19.2) | between the ends | 2 | 2.06 (32.5; 42) | 1.76 (27.8; 38.9) | 1.22 (19.2) | (21.8, -7.9, -0.6) | 0.98 (15.5) | base 2278 ÷ 2544 = 0.90 |
| nose | Field | upper | 2.6 | 0.95 | 15.79 | 0.98 (15.4) | at the top | 5 | 0.98 (15.4; 18.5) | 1.19 (18.8; 22.3) | 0.98 (15.5) | (-21.1, 8.8, 41.7) | 0.99 (15.6) | top 1117 ÷ 1381 = 0.81 |
| nose | Field | lower | 2.6 | 0.95 | 15.79 | 1.22 (19.2) | between the ends | 2 | 1.9 (30; 40.9) | 1.65 (26; 37.3) | 1.22 (19.2) | (21.9, -8.1, 0.4) | 0.98 (15.5) | base 2195 ÷ 2460 = 0.89 |
| scalp | Loft | upper | 13.5 | 0.76 | 17.27 | **0.13** (2.3) | at the base | 29 | 1.08 (18.6; 47.6) | 0.13 (2.3; 30.3) | 0.15 (2.7) | (-76.5, -9.2, -76.8) | 1 (17.2) | base 4136 ÷ 6924 = 0.60 |
| scalp | Loft | lower | 13.5 | 0.76 | 17.27 | **0.77** (13.4) | at the top | 13 | 0.77 (13.4; 20.5) | 1.73 (29.9; 37.8) | 0.78 (13.5) | (-7.9, -27.9, 77.8) | 0.99 (17.1) | top 5572 ÷ 8361 = 0.67 |
| scalp | Field | upper | 4 | 0.93 | 17.27 | 0.95 (16.5) | at the base | 13 | 1.13 (19.5; 48.3) | 0.95 (16.5; 39.6) | 0.96 (16.6) | (-75.5, -7.4, -76.8) | 1 (17.2) | base 5698 ÷ 6957 = 0.82 |
| scalp | Field | lower | 4 | 0.93 | 17.27 | 0.82 (14.1) | at the top | 10 | 0.82 (14.1; 19.4) | 1.39 (24; 28.2) | 0.82 (14.2) | (-21.1, -26.9, 77.8) | 0.98 (16.9) | top 5540 ÷ 6799 = 0.81 |
| test_bolus_standard | Loft | upper | 0.6 | 0.99 | 17.02 | 0.98 (16.7) | between the ends | -2 | 1.28 (21.8; 24.3) | 1.35 (23; 26) | 0.98 (16.7) | (-65.3, 8.3, -15.6) | 0.99 (16.9) | top 3883 ÷ 4205 = 0.92 |
| test_bolus_standard | Loft | lower | 0.6 | 0.99 | 17.02 | 1.03 (17.5) | at the base | 6 | 1.17 (19.9; 39.6) | 1.03 (17.5; 38.1) | 1.04 (17.6) | (-65.7, -15.4, -85.1) | 0.99 (16.9) | base 5075 ÷ 5397 = 0.94 |
| test_bolus_standard | Field | upper | 0.6 | 0.99 | 17.02 | 1.02 (17.4) | between the ends | 4 | 1.25 (21.3; 22.7) | 1.33 (22.6; 24.4) | 1.02 (17.4) | (-62.4, 8.3, -14.6) | 0.99 (16.9) | top 3688 ÷ 3969 = 0.93 |
| test_bolus_standard | Field | lower | 0.6 | 0.99 | 17.02 | 1.08 (18.4) | at the base | 2 | 1.25 (21.3; 41.3) | 1.08 (18.4; 39.7) | 1.08 (18.4) | (63.5, -17.2, -85.1) | 0.99 (16.9) | base 5310 ÷ 5592 = 0.95 |

### Curving: the mating face against its line

| body | sweep | height range along the axis: face mm (line mm) | overshoot mm | off flat RMS / max: face mm | line mm | face − line RMS mm | bend ° over 10 mm: face mean / p90 (line's climb) |
|---|---|---|---|---|---|---|---|
| chin | Loft | 33.9 (33.8) | 0.1 | 8.2 / 19 | 8.7 / 15.8 | -0.5 | 8.2 / 21.3 (15.5) |
| chin | Field | 31.1 (29.4) | 1.6 | 6.3 / 17.3 | 8.7 / 15.8 | -2.4 | 9.5 / 19.6 (14.7) |
| ear | Loft | 6.8 (6.7) | 0.1 | 1.9 / 4.2 | 1.8 / 4 | 0.1 | 2.2 / 4.4 (4.3) |
| ear | Field | 6.9 (6.7) | 0.2 | 1.4 / 4.2 | 1.8 / 4 | -0.4 | 2.1 / 3.8 (4.3) |
| eye | Loft | 12.4 (12.4) | 0.1 | 3.5 / 7.4 | 3.6 / 7 | -0.1 | 8.3 / 17.8 (17) |
| eye | Field | 12.2 (12.4) | 0 | 2.1 / 7 | 3.6 / 7 | -1.5 | 7 / 14 (17) |
| larynx_large | Field | 85.5 (84.9) | 0.6 | 19.7 / 47.6 | 21.4 / 42.7 | -1.7 | 12 / 23.5 (19.4) |
| larynx_small | Loft | 42.7 (43.3) | 0 | 12.1 / 25.8 | 12.2 / 26.4 | -0.1 | 11.4 / 26.8 (21.6) |
| larynx_small | Field | 44.6 (43.1) | 1.7 | 10.2 / 26.7 | 12.2 / 26.4 | -2 | 13.6 / 23.6 (21.6) |
| nose | Loft | 14.6 (14.5) | 0.1 | 3.8 / 8.8 | 4.1 / 7.8 | -0.4 | 9 / 18.3 (19.4) |
| nose | Field | 14.5 (14.5) | 0 | 2.4 / 9.1 | 4.1 / 7.8 | -1.7 | 8.5 / 17.6 (19.4) |
| scalp | Loft | 68 (67.9) | 0.1 | 15.2 / 35.6 | 17.1 / 33.2 | -1.9 | 5 / 6.8 (7.5) |
| scalp | Field | 55.6 (54.3) | 1.3 | 13.4 / 34.5 | 17.1 / 33.2 | -3.7 | 8.4 / 15.2 (7.5) |
| test_bolus_standard | Loft | 13.2 (13.2) | 0.1 | 3.3 / 8.7 | 3.8 / 8 | -0.4 | 4.5 / 11 (10.1) |
| test_bolus_standard | Field | 13.5 (13.2) | 0.3 | 2.6 / 8.5 | 3.8 / 8 | -1.2 | 2.6 / 5.6 (10.1) |

### What the quality measures cost, ms

| body | line and uncut mould | Loft halves | Field halves |
|---|---|---|---|
| chin | 54 | 1052 | 2187 |
| ear | 37 | 591 | 1077 |
| eye | 26 | 515 | 971 |
| larynx_large | 152 | - | 14648 |
| larynx_small | 62 | 1197 | 2579 |
| nose | 27 | 514 | 843 |
| scalp | 451 | 2436 | 4988 |
| test_bolus_standard | 105 | 1313 | 4101 |

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Bisector, solid surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|---|
| chin | 287 | 3 / 190 | - / - | - / - | - / - | 363 / 312 |
| ear | 225 | 2 / 77 | - / - | - / - | - / - | 251 / 239 |
| eye | 113 | 1 / 57 | - / - | - / - | - / - | 135 / 175 |
| larynx_large | 3865 | 35 / 600 | - / - | - / - | - / - | 1220 / 881 |
| larynx_small | 831 | 34 / 450 | - / - | - / - | - / - | 314 / 319 |
| nose | 112 | 1 / 53 | - / - | - / - | - / - | 120 / 129 |
| scalp | 1051 | 36 / 314 | - / - | - / - | - / - | 791 / 540 |
| test_bolus_standard | 1336 | 9 / 123 | - / - | - / - | - / - | 524 / 445 |
