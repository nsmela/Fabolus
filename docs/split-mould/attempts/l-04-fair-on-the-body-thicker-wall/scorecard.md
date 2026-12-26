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
| chin | Loft | 18.5 (16.1) | 34 (35.4) | 90 (90) | 4.1 (6.5) | line climb 276, neither 105.8 |
| chin | Field | 14.9 (13.1) | 30.1 (46.3) | 79.2 (82.9) | 2 (11) | line climb 103.3, neither 86.2 |
| ear | Loft | 4 (3.8) | 8 (8.1) | 33.9 (55.1) | 0 (0) |  |
| ear | Field | 3.2 (3.4) | 6.6 (16.7) | 46.3 (48.1) | 0 (0) | neither 0.7 |
| eye | Loft | 9.9 (8.9) | 23.5 (22.5) | 52.3 (80) | 0.7 (1.2) | neither 37.3 |
| eye | Field | 6.2 (4.9) | 15.8 (19.1) | 61.5 (65.4) | 0.3 (0.3) | line climb 5.3, neither 11.1 |
| larynx_large | Loft | 29.2 (28.9) | 79.7 (81.3) | 90 (90) | 37.2 (36.5) | line climb 15711.9, neither 12560.1 |
| larynx_large | Field | 18.3 (18.2) | 57 (61.1) | 87.6 (87.6) | 17 (18.9) | line climb 3231.7, neither 1903.4 |
| larynx_small | Loft | 26.2 (24.3) | 47.1 (47.7) | 86.8 (87.7) | 12.1 (12.4) | line climb 1196, neither 183.1 |
| larynx_small | Field | 23.2 (22.9) | 42 (54.5) | 76.6 (79.3) | 7.5 (16.3) | line climb 502.6, neither 343.6 |
| nose | Loft | 11.6 (10) | 26.6 (24.6) | 43.5 (45.9) | 0 (0.1) |  |
| nose | Field | 8.1 (9.1) | 18.9 (49.8) | 44.6 (61.8) | 0 (14.6) |  |
| scalp | Loft | 27.2 (23.3) | 40.2 (39.4) | 49.4 (85.2) | 0.6 (3.2) | line climb 55.7, neither 31 |
| scalp | Field | 21.6 (25.3) | 36.5 (60.4) | 70.3 (80) | 4.2 (20.1) | line climb 438.3, neither 174.6 |
| test_bolus_standard | Loft | 6.1 (5.8) | 13.1 (13.3) | 24.2 (49.4) | 0 (0.1) |  |
| test_bolus_standard | Field | 4.3 (7.1) | 9.4 (30.1) | 37 (47.3) | 0 (0) |  |

## Flange smoothness: dihedral between neighbouring mating faces, median / p99 / max °

| body | sweep | ripple (faces side by side round the loop) | bend (one face further out than the other) |
|---|---|---|---|
| chin | Loft | 1.5 / 32.9 / 48.5 | 0.9 / 7.9 / 27.4 |
| chin | Field | 0.5 / 18.5 / 64.3 | 0.5 / 24.7 / 65.9 |
| ear | Loft | 0.7 / 10.6 / 18.8 | 0.2 / 1.4 / 17.4 |
| ear | Field | 0.1 / 10.6 / 38.7 | 0.2 / 8 / 36.1 |
| eye | Loft | 1.9 / 21.3 / 27.2 | 0.8 / 5 / 10 |
| eye | Field | 0.4 / 12.4 / 43.8 | 0.4 / 15.6 / 47.1 |
| larynx_large | Loft | 4.2 / 60.8 / 179.5 | 4.7 / 73.4 / 179.6 |
| larynx_large | Field | 0.5 / 25.2 / 119.3 | 0.6 / 25.6 / 138.4 |
| larynx_small | Loft | 1.4 / 18 / 53.2 | 0.9 / 66.2 / 81.1 |
| larynx_small | Field | 0.8 / 20.1 / 76.4 | 0.9 / 29.6 / 111.4 |
| nose | Loft | 2.7 / 12.8 / 15.4 | 1 / 2.8 / 3.3 |
| nose | Field | 0.5 / 9.3 / 24.4 | 0.5 / 13.6 / 42.8 |
| scalp | Loft | 1.1 / 6.8 / 44 | 0.8 / 2 / 2.5 |
| scalp | Field | 0.5 / 13.3 / 51.8 | 0.5 / 20 / 75.9 |
| test_bolus_standard | Loft | 0.5 / 6.1 / 10.2 | 0.2 / 0.7 / 2.6 |
| test_bolus_standard | Field | 0.1 / 6 / 29.4 | 0.1 / 5.7 / 34 |

## Gates

| body | sweep | pieces, % of mould | specks first cut → cleared | halves watertight and manifold | seal breached | cutter crossings | cutter a clean solid | volume error mm³ | mould surface unchanged | turned over mm² | doubled over mm² | overlap when pulled mm³ | verdict | Apply returns |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | 2 (50.5 / 49.3) | 2 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.5 / 49.3 |
| chin | Field | 2 (52.6 / 47.3) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 52.6 / 47.3 |
| ear | Loft | 2 (50.8 / 49) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.8 / 49 |
| ear | Field | 2 (50.8 / 49.1) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.8 / 49.1 |
| eye | Loft | 2 (50.2 / 49.6) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 50.2 / 49.6 |
| eye | Field | 2 (51.1 / 48.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 51.1 / 48.7 |
| larynx_large | Loft | 1 (99.8) | 105 → 105 | yes | 0 | 3752 | yes | -0.45 | yes | 15055.1 | 14449.5 | fewer than two pieces | REFUSE | refused: Split.CutterCrossesItself |
| larynx_large | Field | 2 (53.8 / 46.1) | 1 → 1 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.Specks |
| larynx_small | Loft | 2 (51.5 / 48.4) | 7 → 3 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.Specks |
| larynx_small | Field | 2 (51.2 / 48.7) | 4 → 4 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | REFUSE | refused: Split.Specks |
| nose | Loft | 2 (57.7 / 42.1) | 0 → 0 | yes | 0 | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 57.7 / 42.1 |
| nose | Field | 2 (58.2 / 41.7) | 0 → 0 | yes | n/a | 0 | yes | 0 | yes | 0 | 0 | 0 | PASS | split 58.2 / 41.7 |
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
edge if, where its mating face runs out of the mould, 2 mm or more of that edge in one stretch is under 45° inside
the half, and is a wedge if it has under 0.33 of one flat end of the mould for what it has of the other, which
no wall cures: both come of the halves pulling apart at a slant to the way the mould was carried up;
a line is curved if it lies more than 5 mm (RMS)
from the plane that fits it best, which is the shape of the body and of where the line was traced, so every
split through that line curves as much and only a different line would not; a
face is curved if it leaves the line's own range of heights by more than 2 mm or lies more than 1 mm (RMS)
further from flat than its line does, which is bending the line did not ask for. Every figure is defined
under Quality below, and drawn in `<body>-halves.jpg`, `<body>-standing.jpg` and `<body>-halves-detail.jpg`.

| body | sweep | mould wall / base mm (wall as % of the mould's longest side) | thinnest section of the thinner half: % of its longest side (mm) | land: p10 as % of the mould's longest side; p10 / median mm (% of line under 2 mm) | standing, the worse half: tips at ° (height ÷ narrowest footprint) | traced line: wobble RMS mm, sharp turns per 100 mm | line as cut: wobble RMS mm, furthest off the traced mm | lip under 30°, % of the worse half's edge | mating face: p99 mm, roughest 2 mm patch RMS mm | under 1 mm made by the cut, mm² (largest patch mm², its median mm) | holes through the mating face (nearest to the cavity mm) | knife edge, the worse half: sharpest ° ; under 45° mm (% of the exit curve) | wedge: pull off square °; thin end ÷ thick end, upper / lower | curving: line off flat RMS mm; face past the line: overshoot mm, off flat RMS face − line mm | quality |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | 16.4 / 16.4 (13.2%) rebuilt | **2.1** (2.56) | 15.7; 19.5 / 24.5 (0) | 31 (1.6) | **0.24**, 3.8 | 0.35, **3.7** | **39** | 0.08, 0.15 | **1413** (464, 0.3) | 0 | 35; **68** (16) | 34; **0.03** / **0.00** | **8.8**; 0.1, -0.4 | thin for its size, noisy line, off the line, sharp lip, thin flap, knife edge, wedge, curved line |
| chin | Field | 16.4 / 16.4 (13.2%) rebuilt | **2.9** (3.59) | 15.6; 19.3 / 26.0 (0) | 27 (1.8) | **0.24**, 3.8 | 0.29, 2.0 | **27** | 0.09, **0.21** | **1096** (556, 0.25) | 0 | 26; **24** (6) | 26; **0.02** / **0.12** | **8.8**; 1.4, -2.5 | thin for its size, noisy line, sharp lip, rough, thin flap, knife edge, wedge, curved line |
| ear | Loft | 16.2 / 16.2 (14.4%) rebuilt | 11.5 (12.89) | 14.8; 16.7 / 19.0 (0) | 13 (4.1) | **0.25**, **7.3** | 0.32, 0.8 | 0 | 0.03, 0.05 | 7 (6, 0.33) | 0 | 77; 0 (0) | 3; 0.76 / 0.76 | 1.8; 0.1, 0.1 | noisy line |
| ear | Field | 16.2 / 16.2 (14.4%) rebuilt | 11.5 (12.94) | 14.8; 16.7 / 19.1 (0) | 13 (4.2) | **0.25**, **7.3** | 0.31, 0.8 | 0 | 0.04, 0.13 | 1 | 0 | 85; 0 (0) | 3; 0.75 / 0.76 | 1.8; 0.4, -0.4 | noisy line |
| eye | Loft | 15.88 / 15.88 (17.5%) rebuilt | 14.5 (13.2) | 18.4; 16.6 / 19.9 (0) | 16 (2.8) | **0.29**, **5.2** | 0.41, **5.4** | 9 | 0.04, 0.07 | **95** (51, 0.09) | 0 | 68; 0 (0) | 7; 0.71 / 0.77 | 3.5; 0.1, 0.0 | noisy line, off the line, thin flap |
| eye | Field | 15.88 / 15.88 (17.5%) rebuilt | 14.5 (13.13) | 18.3; 16.6 / 20.2 (0) | 13 (3.7) | **0.29**, **5.2** | 0.35, 1.2 | 3 | 0.06, 0.13 | **114** (67, 0.43) | 0 | 77; 0 (0) | 0; 0.98 / 0.98 | 3.5; 0.0, -1.5 | noisy line, thin flap |
| larynx_large | Loft | 18.44 / 18.44 (6.9%) rebuilt | - | - | - | - | - | - | - | - | - | - | - | - | not measured: 1 piece(s) |
| larynx_large | Field | 18.44 / 18.44 (6.9%) rebuilt | 4.1 (10.83) | 7.6; 20.3 / 33.8 (0) | 32 (1.5) | **0.28**, **6.2** | 0.35, **6.1** | 4 | **0.11**, **0.28** | **1319** (489, 0.29) | 0 | 32; **18** (2) | 22; **0.28** / **0.26** | **21.4**; 0.5, -1.7 | noisy line, off the line, rough, thin flap, knife edge, wedge, curved line |
| larynx_small | Loft | 16.37 / 16.37 (13.2%) rebuilt | 13.2 (16.44) | 14.2; 17.7 / 22.3 (0) | 19 (2.7) | **0.28**, **8.2** | 0.35, **6.1** | 4 | 0.09, 0.16 | **269** (40, 0.28) | 0 | 58; 0 (0) | 0; 0.91 / 0.94 | **12.1**; 0.0, -0.0 | noisy line, off the line, thin flap, curved line |
| larynx_small | Field | 16.37 / 16.37 (13.2%) rebuilt | 13.1 (16.31) | 14.7; 18.3 / 22.7 (0) | 20 (2.9) | **0.28**, **8.2** | 0.31, 2.3 | 6 | **0.11**, **0.21** | **380** (178, 0.47) | 0 | 59; 0 (0) | 4; 0.80 / 0.84 | **12.1**; 1.6, -2.0 | noisy line, rough, thin flap, curved line |
| nose | Loft | 15.79 / 15.79 (18.8%) rebuilt | 16.1 (13.57) | 18.8; 15.8 / 16.5 (0) | 14 (3.3) | **0.24**, **6.5** | 0.25, 0.4 | 0 | 0.03, 0.04 | 5 (3, 0.59) | 0 | 70; 0 (0) | 3; 0.80 / 0.90 | 4.1; 0.1, -0.4 | noisy line |
| nose | Field | 15.79 / 15.79 (18.8%) rebuilt | 17.3 (14.52) | 19.0; 15.9 / 16.7 (0) | 14 (3.3) | **0.24**, **6.5** | 0.26, 0.6 | 0 | 0.05, 0.10 | 6 (3, 0.87) | 0 | 79; 0 (0) | 3; 0.81 / 0.89 | 4.1; 0.0, -1.7 | noisy line |
| scalp | Loft | 17.27 / 17.27 (9.3%) rebuilt | 5.9 (10.91) | 10.2; 19.0 / 22.6 (0) | 23 (2.4) | 0.12, 0.4 | 0.17, 2.5 | **50** | 0.03, **0.22** | **1339** (733, 0.22) | 0 | 53; 0 (0) | 14; 0.59 / 0.66 | **17.1**; 0.1, -1.9 | sharp lip, rough, thin flap, curved line |
| scalp | Field | 17.27 / 17.27 (9.3%) rebuilt | 9.4 (17.25) | 9.9; 18.4 / 22.1 (0) | 22 (2.1) | 0.12, 0.4 | 0.13, 1.4 | 1 | 0.07, 0.15 | **695** (579, 0.22) | 0 | 62; 0 (0) | 4; 0.82 / 0.82 | **17.1**; 1.0, -3.7 | thin flap, curved line |
| test_bolus_standard | Loft | 17.02 / 17.02 (10.1%) rebuilt | 10.1 (17) | 10.8; 18.3 / 24.2 (0) | **10** (5.2) | 0.17, 3.2 | 0.16, 0.3 | 0 | 0.01, 0.03 | 6 (3, 0.2) | 0 | 81; 0 (0) | 1; 0.92 / 0.94 | 3.7; 0.1, -0.4 | would tip |
| test_bolus_standard | Field | 17.02 / 17.02 (10.1%) rebuilt | 10.1 (17.06) | 10.9; 18.4 / 24.1 (0) | **9** (5.5) | 0.17, 3.2 | 0.16, 0.3 | 0 | 0.02, 0.10 | 7 (5, 0.23) | 0 | 87; 0 (0) | 1; 0.93 / 0.95 | 3.7; 0.3, -1.2 | would tip |

## Height field: where the body is really parted

Every other sweep's flange starts at the traced line, so it parts the body on it. A height field parts the body
where its surface meets the skin, which is the traced line only where the surface was held to it. The rim wall
is the strip between the rim's two creases, about a millimetre wide; the traced line's own figure beside it is
what the test makes of a line known to be in the wall.

| body | slope limit ° | held to the line (within mm) | cell mm | parted along mm (traced mm) | off the traced line: mean / p90 / max mm | % of its length past 1 mm | % past 3 mm | % outside the rim wall (the traced line by the same test) |
|---|---|---|---|---|---|---|---|---|
| chin | 90 | yes (its range in a cell) | 1 | 301 (291) | 0.22 / 0.44 / 2.1 | 2.5 | 0 | 9.1 (4.5) |
| ear | 90 | yes (its range in a cell) | 1 | 265 (260) | 0.1 / 0.21 / 0.9 | 0 | 0 | 14.7 (8.9) |
| eye | 90 | yes (its range in a cell) | 1 | 176 (174) | 0.15 / 0.3 / 1.1 | 0.4 | 0 | 17 (14.6) |
| larynx_large | 90 | yes (its range in a cell) | 1 | 1025 (964) | 0.78 / 3.01 / 6.2 | 20.1 | 10.1 | 5.1 (3.4) |
| larynx_small | 90 | yes (its range in a cell) | 1 | 511 (489) | 0.35 / 0.89 / 2.2 | 7 | 0 | 60.6 (57.5) |
| nose | 90 | yes (its range in a cell) | 1 | 170 (169) | 0.19 / 0.42 / 0.6 | 0 | 0 | 6.4 (6) |
| scalp | 90 | yes (its range in a cell) | 1 | 504 (500) | 0.17 / 0.36 / 1.4 | 0.6 | 0 | 10.7 (11.1) |
| test_bolus_standard | 90 | yes (its range in a cell) | 1 | 414 (413) | 0.06 / 0.13 / 0.3 | 0 | 0 | 14.2 (14.5) |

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
| chin | Loft | 13313 | 160 / 543 | 5.3 | 654 | 4.9 | 8 (0.1), 5 (0) |
| chin | Field | 13313 | 161 / 593 | 5.7 | 697 | 5.2 | 8 (0.1), 5 (0) |
| ear | Loft | 11035 | 132 / 144 | 2.5 | 95 | 0.9 | 5 (0), 5 (0) |
| ear | Field | 11035 | 135 / 148 | 2.6 | 99 | 0.9 | 5 (0), 5 (0) |
| eye | Loft | 4711 | 102 / 169 | 5.7 | 149 | 3.2 | 0 (0), 0 (0) |
| eye | Field | 4711 | 141 / 191 | 7 | 205 | 4.4 | 0 (0), 0 (0) |
| larynx_large | Loft | - | not two halves | - | - | - | 659 (1.5), 250 (0.6) |
| larynx_large | Field | 44343 | 2268 / 1727 | 9 | 3191 | 7.2 | 659 (1.5), 250 (0.6) |
| larynx_small | Loft | 13617 | 503 / 218 | 5.3 | 433 | 3.2 | 18 (0.1), 5 (0) |
| larynx_small | Field | 13617 | 685 / 174 | 6.3 | 513 | 3.8 | 18 (0.1), 5 (0) |
| nose | Loft | 5950 | 35 / 105 | 2.4 | 38 | 0.6 | 4 (0.1), 0 (0) |
| nose | Field | 5950 | 22 / 100 | 2.1 | 35 | 0.6 | 4 (0.1), 0 (0) |
| scalp | Loft | 41998 | 1165 / 1 | 2.8 | 1055 | 2.5 | 27 (0.1), 0 (0) |
| scalp | Field | 41998 | 1146 / 1 | 2.7 | 1003 | 2.4 | 27 (0.1), 0 (0) |
| test_bolus_standard | Loft | 32727 | 581 / 622 | 3.7 | 385 | 1.2 | 39 (0.1), 0 (0) |
| test_bolus_standard | Field | 32727 | 585 / 634 | 3.7 | 398 | 1.2 | 39 (0.1), 0 (0) |

## Where the verdict and what Apply returns disagree, and why each fails

- **larynx_large / Loft** - REFUSE: 1 piece(s); specks; cutter crosses itself; flange doubles back; halves foul when pulled. Apply: refused: Split.CutterCrossesItself. Best other direction leaves 11661.9 mm² facing away, 26.8° off the axis.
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
  of the body's, which is what `FABOLUS_SCORECARD_WALL=5%` sets; `5%+8` is that and 8 mm more). The *land*, as a share of the mould's longest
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
  single stretch under 45°, with where it is. Pieces under 45° that share a corner are one stretch, and a stretch
  under 1 mm is not counted as one. A piece at 170° or more is no edge and is left out of the curve: it is a face
  of the outer wall the cut moved by more than a hundredth of a millimetre, lying flush with the wall beside it.
  The angle is of the edge itself. A half that tapers to a narrow flat, or to a point where three faces meet, can
  look as sharp as a blade and have no edge under 45°; the wedge figures below and the thinnest section are what
  say that. The two halves' angles at one place add to a half turn, so a blade on one half is a blunt edge on the
  other at the same place. A thicker wall does not take a knife edge away: the angle is how the mating face lies
  against the outside where it meets it, and more wall is more of the same slant, so the blade is longer.
  The back of a feather lies within a hundredth of a millimetre of the mould's own face; it is told from that
  face by facing the other way, and counted as mating face.
- **Wedge.** A mould is its outline carried straight up z. *Pull off square* is the angle between the parting
  axis and the plane square to that: at 0° the halves pull apart sideways and the mating face stands upright in
  the block; at 20° it leans 20°, runs through the block at a slant, and each half is thick at one end and thin
  at the other. *Thin end ÷ thick end* is, for each half, the area it has of the flat end of the mould it has
  less of over the area it has of the other: 1 is a half as thick at the top as at the base, 0.2 is a wedge.
  A half can be a wedge with no lean at all, where the line itself runs across the body at a slant.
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
| chin | Loft | upper | 332 (2) | 6 (10) | 0.350 / 0.79 / 1.85 | 6.9 | 379 | 0.26 / 3.7 | (46.7, 16.8, -19.9) | 48 / 113 | 1 / 8 |
| chin | Loft | lower | 311 (2) | 5 (9) | 0.312 / 0.69 / 1.45 | 6.8 | 387 | 0.38 / 3.6 | (46.6, 16.8, -19.8) | 10 / 36 | 39 / 59 |
| chin | Field | upper | 300 (1) | 0 (0) | 0.288 / 0.69 / 1.48 | 6 | 311 | 0.24 / 2 | (-44.6, 17, -20.5) | 32 / 144 | 8 / 18 |
| chin | Field | lower | 301 (1) | 1 (3) | 0.286 / 0.69 / 1.41 | 5.6 | 308 | 0.25 / 2 | (-44.7, 17.1, -20.5) | 26 / 38 | 27 / 62 |
| ear | Loft | upper | 222 (5) | 8 (19) | 0.301 / 0.58 / 1.06 | 11.3 | 414 | 0.1 / 0.8 | (-2.5, 37, -10.7) | 73 / 92 | 0 / 0 |
| ear | Loft | lower | 227 (2) | 3 (11) | 0.318 / 0.67 / 1.13 | 11.5 | 470 | 0.1 / 0.8 | (-2.5, 37, -11) | 71 / 90 | 0 / 0 |
| ear | Field | upper | 235 (2) | 1 (0) | 0.313 / 0.66 / 1.14 | 11 | 448 | 0.12 / 0.8 | (-2.2, 36.9, -10.6) | 78 / 94 | 0 / 0 |
| ear | Field | lower | 236 (1) | 0 (0) | 0.315 / 0.65 / 1.13 | 12.3 | 474 | 0.11 / 0.8 | (-2.2, 37, -11.1) | 71 / 88 | 0 / 0 |
| eye | Loft | upper | 193 (1) | 0 (0) | 0.407 / 0.93 / 1.6 | 9.3 | 341 | 0.45 / 5.4 | (19.2, -2.9, -21) | 37 / 94 | 9 / 13 |
| eye | Loft | lower | 180 (2) | 3 (14) | 0.361 / 0.72 / 1.56 | 8.3 | 345 | 0.2 / 3.3 | (19.5, -4.2, -17.5) | 58 / 87 | 0 / 4 |
| eye | Field | upper | 172 (1) | 0 (0) | 0.310 / 0.69 / 1.06 | 8.1 | 273 | 0.16 / 1.1 | (8.9, -1.9, 29.3) | 69 / 98 | 3 / 7 |
| eye | Field | lower | 174 (1) | 0 (0) | 0.345 / 0.74 / 1.4 | 9.2 | 299 | 0.17 / 1.2 | (-15.2, -2.9, 18.2) | 60 / 82 | 0 / 2 |
| larynx_large | Field | upper | 1020 (4) | 2 (4) | 0.345 / 0.69 / 1.47 | 10.4 | 445 | 0.78 / 6.1 | (46.3, -28.8, 40) | 38 / 86 | 4 / 18 |
| larynx_large | Field | lower | 1020 (2) | 0 (0) | 0.346 / 0.73 / 1.53 | 10.2 | 445 | 0.78 / 6.1 | (46.3, -28.8, 40) | 54 / 97 | 1 / 4 |
| larynx_small | Loft | upper | 501 (6) | 4 (5) | 0.299 / 0.56 / 1.12 | 11.2 | 384 | 0.6 / 6.1 | (-35.1, 1, 9.4) | 42 / 87 | 4 / 12 |
| larynx_small | Loft | lower | 559 (8) | 15 (33) | 0.348 / 0.64 / 1.98 | 11.6 | 570 | 0.53 / 6.1 | (-35.1, 1, 8.8) | 65 / 106 | 0 / 2 |
| larynx_small | Field | upper | 498 (4) | 0 (0) | 0.307 / 0.59 / 1.4 | 11.4 | 395 | 0.35 / 2.3 | (-30.8, -3, 6.6) | 45 / 84 | 6 / 10 |
| larynx_small | Field | lower | 501 (5) | 8 (6) | 0.305 / 0.59 / 1.39 | 11.8 | 403 | 0.37 / 2.2 | (-34.7, -6.7, 15.9) | 56 / 98 | 2 / 6 |
| nose | Loft | upper | 164 (2) | 0 (0) | 0.252 / 0.47 / 0.75 | 8.6 | 200 | 0.08 / 0.4 | (-0.6, 10.2, -26.1) | 80 / 95 | 0 / 0 |
| nose | Loft | lower | 163 (2) | 0 (0) | 0.252 / 0.48 / 0.73 | 9.2 | 198 | 0.08 / 0.4 | (-0.5, 10.1, -26.1) | 72 / 89 | 0 / 0 |
| nose | Field | upper | 162 (2) | 0 (0) | 0.258 / 0.5 / 0.75 | 9.2 | 224 | 0.19 / 0.6 | (-20.5, -0.1, -5.6) | 83 / 94 | 0 / 0 |
| nose | Field | lower | 162 (2) | 0 (0) | 0.258 / 0.49 / 0.73 | 9.9 | 223 | 0.19 / 0.5 | (-20.5, -0.2, -5.6) | 76 / 87 | 0 / 0 |
| scalp | Loft | upper | 509 (1) | 0 (0) | 0.147 / 0.27 / 0.94 | 1.6 | 171 | 0.25 / 2.5 | (-75.3, -53.7, -22.4) | 11 / 30 | 50 / 80 |
| scalp | Loft | lower | 533 (10) | 25 (68) | 0.167 / 0.29 / 1.52 | 2.6 | 305 | 0.13 / 2.5 | (-75.2, -54.3, -23.4) | 96 / 133 | 0 / 0 |
| scalp | Field | upper | 505 (1) | 0 (0) | 0.133 / 0.16 / 1.22 | 0.4 | 124 | 0.21 / 1.4 | (74.6, -54.7, -24.8) | 35 / 45 | 1 / 51 |
| scalp | Field | lower | 504 (1) | 1 (2) | 0.133 / 0.16 / 1.24 | 0.4 | 124 | 0.17 / 1.3 | (74.4, -54.6, -25.4) | 118 / 139 | 0 / 0 |
| test_bolus_standard | Loft | upper | 398 (4) | 5 (18) | 0.159 / 0.32 / 0.65 | 5.5 | 304 | 0.06 / 0.2 | (-54.4, 9.9, -33.7) | 75 / 86 | 0 / 0 |
| test_bolus_standard | Loft | lower | 392 (2) | 1 (9) | 0.161 / 0.33 / 0.61 | 4.6 | 194 | 0.06 / 0.3 | (-54.8, 10, -33.4) | 75 / 103 | 0 / 0 |
| test_bolus_standard | Field | upper | 391 (2) | 1 (9) | 0.161 / 0.34 / 0.64 | 5.1 | 208 | 0.08 / 0.3 | (-54.8, 10, -33.4) | 78 / 92 | 0 / 0 |
| test_bolus_standard | Field | lower | 391 (2) | 1 (9) | 0.161 / 0.34 / 0.66 | 4.9 | 207 | 0.07 / 0.3 | (-54.7, 9.9, -33.5) | 75 / 88 | 0 / 0 |

### Mating face roughness

| body | sweep | half | mating face mm² | RMS / p99 / max mm | along the axis: RMS / p99 mm | roughest 2 mm patch RMS mm | at | % not measured |
|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 9320 | 0.017 / 0.08 / 0.39 | 0.027 / 0.09 | 0.15 | (-43.3, 17.5, -18.7) | 0 |
| chin | Loft | lower | 9256 | 0.017 / 0.08 / 0.32 | 0.027 / 0.09 | 0.13 | (-39.2, -18.6, -42.6) | 0 |
| chin | Field | upper | 9626 | 0.019 / 0.09 / 0.33 | 0.025 / 0.11 | 0.16 | (-24.3, -14.9, -28.3) | 0 |
| chin | Field | lower | 9603 | 0.019 / 0.09 / 0.81 | 0.025 / 0.11 | 0.21 | (-45.3, 17.5, -21.1) | 0 |
| ear | Loft | upper | 7045 | 0.006 / 0.03 / 0.11 | 0.006 / 0.03 | 0.05 | (0.3, 31.9, -0.8) | 0 |
| ear | Loft | lower | 7042 | 0.006 / 0.03 / 0.11 | 0.006 / 0.03 | 0.04 | (0.5, 31.5, -0.6) | 0 |
| ear | Field | upper | 7053 | 0.010 / 0.04 / 0.38 | 0.010 / 0.04 | 0.12 | (-5.4, 34.6, -25.2) | 0 |
| ear | Field | lower | 7049 | 0.010 / 0.03 / 0.44 | 0.010 / 0.03 | 0.13 | (0.6, 31.2, -0.5) | 0 |
| eye | Loft | upper | 5324 | 0.011 / 0.04 / 0.14 | 0.012 / 0.05 | 0.05 | (21.2, -5.7, -14.9) | 0 |
| eye | Loft | lower | 5329 | 0.011 / 0.04 / 0.13 | 0.012 / 0.05 | 0.07 | (19.9, -6.1, -13.6) | 0 |
| eye | Field | upper | 5292 | 0.013 / 0.06 / 0.34 | 0.014 / 0.07 | 0.12 | (11.7, 1.8, -22.7) | 0 |
| eye | Field | lower | 5290 | 0.014 / 0.06 / 0.34 | 0.015 / 0.07 | 0.13 | (11.3, 2, -23) | 0 |
| larynx_large | Field | upper | 30214 | 0.025 / 0.11 / 0.74 | 0.112 / 0.36 | 0.28 | (-48.4, -18.8, 45.5) | 0 |
| larynx_large | Field | lower | 30236 | 0.025 / 0.11 / 0.81 | 0.110 / 0.36 | 0.26 | (-48.4, -18.8, 45.5) | 0 |
| larynx_small | Loft | upper | 11265 | 0.019 / 0.09 / 0.25 | 0.025 / 0.12 | 0.15 | (6.6, 10.1, -24.2) | 0 |
| larynx_small | Loft | lower | 11294 | 0.019 / 0.09 / 0.51 | 0.025 / 0.11 | 0.16 | (5.4, 10.1, -24.2) | 0 |
| larynx_small | Field | upper | 11264 | 0.023 / 0.11 / 0.51 | 0.033 / 0.16 | 0.21 | (25.6, 11.8, -45.2) | 0 |
| larynx_small | Field | lower | 11285 | 0.023 / 0.11 / 0.54 | 0.033 / 0.16 | 0.2 | (25.6, 11.7, -45.3) | 0 |
| nose | Loft | upper | 4424 | 0.009 / 0.03 / 0.12 | 0.009 / 0.03 | 0.04 | (-2, 9.7, -24.3) | 0 |
| nose | Loft | lower | 4422 | 0.009 / 0.03 / 0.11 | 0.009 / 0.03 | 0.03 | (-2.1, 9.5, -24.5) | 0 |
| nose | Field | upper | 4353 | 0.010 / 0.05 / 0.29 | 0.011 / 0.05 | 0.09 | (20.1, 2.9, -6) | 0 |
| nose | Field | lower | 4351 | 0.010 / 0.05 / 0.31 | 0.011 / 0.05 | 0.1 | (9.9, 11.3, -25.7) | 0 |
| scalp | Loft | upper | 15122 | 0.009 / 0.03 / 0.24 | 0.009 / 0.04 | 0.09 | (75.3, -54.2, -24.7) | 0 |
| scalp | Loft | lower | 15234 | 0.009 / 0.03 / 0.75 | 0.010 / 0.04 | 0.22 | (-72.8, -54.9, -24) | 0 |
| scalp | Field | upper | 14634 | 0.015 / 0.07 / 0.4 | 0.019 / 0.09 | 0.15 | (75.2, -55.3, -25.9) | 0 |
| scalp | Field | lower | 14694 | 0.015 / 0.07 / 0.3 | 0.019 / 0.09 | 0.13 | (75, -55.3, -24.8) | 0 |
| test_bolus_standard | Loft | upper | 14874 | 0.003 / 0.01 / 0.06 | 0.003 / 0.01 | 0.02 | (55, 9.7, 29.2) | 0 |
| test_bolus_standard | Loft | lower | 14870 | 0.003 / 0.01 / 0.04 | 0.003 / 0.01 | 0.03 | (54.2, 9.5, 29) | 0 |
| test_bolus_standard | Field | upper | 14795 | 0.006 / 0.02 / 0.37 | 0.006 / 0.02 | 0.1 | (-61.2, 14.7, -14.6) | 0 |
| test_bolus_standard | Field | lower | 14791 | 0.006 / 0.02 / 0.34 | 0.006 / 0.02 | 0.1 | (-61.4, 14.6, -15.3) | 0 |

### Thin parts

The uncut mould's own row comes first for each body: what was thin before the split.

| body | sweep | half | skin mm² | under 1 mm: mm² (%) | of it made by the cut: mm² (%) | that against cavity / outer wall / channel / more mating face mm² | under 2 mm: mm² (%) | of it made by the cut: mm² (%) | patches the cut made | largest: mm², median mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | uncut mould | - | 60941 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| chin | Loft | upper | 38172 | 340.5 (0.89) | 340.5 (0.89) | 93 / 247 / 0 / 0 | 586.8 (1.54) | 586.8 (1.54) | 3 | 163.8, 0.52 | (-37.5, 32.6, 43.6) |
| chin | Loft | lower | 41218 | 1072.9 (2.6) | 1072.9 (2.6) | 645 / 428 / 0 / 0 | 1525.7 (3.7) | 1525.7 (3.7) | 6 | 463.6, 0.3 | (-12.9, 15.1, 28.6) |
| chin | Field | upper | 37487 | 333.2 (0.89) | 333.2 (0.89) | 168 / 166 / 0 / 0 | 792.5 (2.11) | 792.4 (2.11) | 4 | 167.5, 0.21 | (3.1, -15.3, -22.2) |
| chin | Field | lower | 42586 | 762.5 (1.79) | 762.4 (1.79) | 561 / 201 / 0 / 0 | 1124.6 (2.64) | 1124.6 (2.64) | 5 | 556.4, 0.25 | (23.1, 15.3, 22) |
| ear | uncut mould | - | 49161 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| ear | Loft | upper | 31598 | 0.5 (0) | 0.5 (0) | 1 / 0 / 0 / 0 | 0.6 (0) | 0.6 (0) | 0 | - | - |
| ear | Loft | lower | 31579 | 6.5 (0.02) | 6.5 (0.02) | 7 / 0 / 0 / 0 | 8.9 (0.03) | 8.9 (0.03) | 1 | 6, 0.33 | (-5.2, 33.8, -26.2) |
| ear | Field | upper | 31570 | 0.1 (0) | 0.1 (0) | 0 / 0 / 0 / 0 | 0.6 (0) | 0.6 (0) | 0 | - | - |
| ear | Field | lower | 31621 | 1.3 (0) | 1.3 (0) | 1 / 0 / 0 / 0 | 4.8 (0.02) | 4.8 (0.02) | 0 | - | - |
| eye | uncut mould | - | 30372 | 0.1 (0) | - | - | 0.1 (0) | - | - | - | - |
| eye | Loft | upper | 20237 | 51.3 (0.25) | 51.3 (0.25) | 51 / 0 / 0 / 0 | 52 (0.26) | 52 (0.26) | 1 | 51.3, 0.09 | (16.9, -2.9, -18.6) |
| eye | Loft | lower | 20722 | 43.3 (0.21) | 43.2 (0.21) | 43 / 0 / 0 / 0 | 59 (0.28) | 59 (0.28) | 4 | 13.6, 0.57 | (-7.1, -0.8, 24.6) |
| eye | Field | upper | 19876 | 67.7 (0.34) | 67.7 (0.34) | 68 / 0 / 0 / 0 | 97.6 (0.49) | 97.6 (0.49) | 1 | 67.3, 0.43 | (16.9, -4.1, -18.1) |
| eye | Field | lower | 21020 | 46.1 (0.22) | 46.1 (0.22) | 23 / 0 / 23 / 0 | 68.3 (0.33) | 68.3 (0.32) | 6 | 16.9, 0.11 | (-20.7, -2.3, 29.6) |
| larynx_large | uncut mould | - | 191007 | 1.9 (0) | - | - | 1.9 (0) | - | - | - | - |
| larynx_large | Field | upper | 125972 | 759.3 (0.6) | 758.3 (0.6) | 676 / 60 / 17 / 6 | 1891.8 (1.5) | 1889.4 (1.5) | 21 | 489, 0.29 | (11.1, -28.4, -9.2) |
| larynx_large | Field | lower | 125297 | 560.4 (0.45) | 560.4 (0.45) | 183 / 355 / 21 / 2 | 1041.8 (0.83) | 1041.8 (0.83) | 24 | 254.7, 0.34 | (7.3, 5.8, 66.6) |
| larynx_small | uncut mould | - | 71654 | 15.1 (0.02) | - | - | 22.3 (0.03) | - | - | - | - |
| larynx_small | Loft | upper | 45381 | 190 (0.42) | 185.6 (0.41) | 130 / 50 / 6 / 0 | 251.1 (0.55) | 244.5 (0.54) | 13 | 40, 0.28 | (28.4, -3.7, -36.6) |
| larynx_small | Loft | lower | 48703 | 91.7 (0.19) | 83.5 (0.17) | 57 / 0 / 27 / 0 | 143.3 (0.29) | 130.8 (0.27) | 5 | 26.7, 0.37 | (-26.4, 0.1, 35.5) |
| larynx_small | Field | upper | 45892 | 321.8 (0.7) | 318.6 (0.69) | 248 / 13 / 58 / 0 | 637.2 (1.39) | 630.8 (1.37) | 11 | 178.2, 0.47 | (-32.9, -4.9, 6) |
| larynx_small | Field | lower | 48213 | 70.2 (0.15) | 61.8 (0.13) | 45 / 0 / 17 / 0 | 125.8 (0.26) | 114.5 (0.24) | 6 | 16.9, 0.21 | (-25.9, 0.3, 33.8) |
| nose | uncut mould | - | 31598 | 0.2 (0) | - | - | 0.2 (0) | - | - | - | - |
| nose | Loft | upper | 18378 | 0.3 (0) | 0.3 (0) | 0 / 0 / 0 / 0 | 0.3 (0) | 0.3 (0) | 0 | - | - |
| nose | Loft | lower | 22014 | 4.8 (0.02) | 4.6 (0.02) | 5 / 0 / 0 / 0 | 4.8 (0.02) | 4.6 (0.02) | 1 | 3.3, 0.59 | (-17.6, 6.7, 15.5) |
| nose | Field | upper | 18137 | 3.5 (0.02) | 3.5 (0.02) | 4 / 0 / 0 / 0 | 4.7 (0.03) | 4.7 (0.03) | 1 | 3.4, 0.87 | (-20.1, -2.4, 1.5) |
| nose | Field | lower | 22114 | 2.6 (0.01) | 2.5 (0.01) | 3 / 0 / 0 / 0 | 4.6 (0.02) | 4.4 (0.02) | 1 | 2, 0.52 | (-17.9, 6.9, 15.4) |
| scalp | uncut mould | - | 152115 | 0 (0) | - | - | 0 (0) | - | - | - | - |
| scalp | Loft | upper | 88051 | 1338.7 (1.52) | 1338.7 (1.52) | 1167 / 172 / 0 / 0 | 1817 (2.06) | 1817 (2.06) | 9 | 732.9, 0.22 | (-3.7, -5.9, 59) |
| scalp | Loft | lower | 94238 | 0 (0) | 0 (0) | 0 / 0 / 0 / 0 | 0 (0) | 0 (0) | 0 | - | - |
| scalp | Field | upper | 88710 | 694.5 (0.78) | 694.5 (0.78) | 695 / 0 / 0 / 0 | 1181.4 (1.33) | 1181.4 (1.33) | 11 | 578.7, 0.22 | (-2.5, -5.9, 59.1) |
| scalp | Field | lower | 92608 | 0 (0) | 0 (0) | 0 / 0 / 0 / 0 | 0 (0) | 0 (0) | 0 | - | - |
| test_bolus_standard | uncut mould | - | 119659 | 0.1 (0) | - | - | 0.1 (0) | - | - | - | - |
| test_bolus_standard | Loft | upper | 72014 | 2.9 (0) | 2.8 (0) | 0 / 0 / 3 / 0 | 2.9 (0) | 2.8 (0) | 1 | 2.7, 0.28 | (45.8, 4.8, 69.2) |
| test_bolus_standard | Loft | lower | 77274 | 3.3 (0) | 3.3 (0) | 3 / 0 / 0 / 0 | 3.3 (0) | 3.3 (0) | 1 | 3, 0.2 | (-61.9, 14.4, -13.1) |
| test_bolus_standard | Field | upper | 71787 | 0.1 (0) | 0 (0) | 0 / 0 / 0 / 0 | 0.1 (0) | 0 (0) | 0 | - | - |
| test_bolus_standard | Field | lower | 77342 | 6.9 (0.01) | 6.9 (0.01) | 7 / 0 / 0 / 0 | 14.4 (0.02) | 14.4 (0.02) | 1 | 4.9, 0.23 | (-62.2, 13.9, -12.3) |

### Land: from the traced line to the outer wall, across the mating face

| body | sweep | half | least mm | at | p10 mm | median mm | % of line under 1 mm | % under 2 mm | % enclosed | % off the face |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 18.47 | (-43.6, 17.4, -15.7) | 19.5 | 24.7 | 0 | 0 | 2.1 | 0 |
| chin | Loft | lower | 18.47 | (-43.6, 17.4, -15.7) | 19.5 | 24.5 | 0 | 0 | 1.4 | 0.7 |
| chin | Field | upper | 18.81 | (43.5, 17.4, -14.7) | 19.3 | 26.1 | 0 | 0 | 0 | 0 |
| chin | Field | lower | 18.81 | (43.5, 17.4, -15.7) | 19.3 | 26 | 0 | 0 | 0 | 0 |
| ear | Loft | upper | 15.98 | (-4.2, -36.9, 8.9) | 16.7 | 19.2 | 0 | 0 | 1.2 | 9.2 |
| ear | Loft | lower | 15.98 | (-4.2, -36.9, 8.9) | 16.7 | 19 | 0 | 0 | 0.4 | 9.2 |
| ear | Field | upper | 16 | (-4.2, -36.9, 8.9) | 16.7 | 19.1 | 0 | 0 | 0 | 9.2 |
| ear | Field | lower | 16 | (-4.2, -36.9, 8.9) | 16.7 | 19.1 | 0 | 0 | 0 | 9.2 |
| eye | Loft | upper | 15.68 | (23.1, -6.1, -10.8) | 16.6 | 19.9 | 0 | 0 | 0 | 0 |
| eye | Loft | lower | 15.69 | (23.1, -6.1, -10.8) | 16.6 | 19.9 | 0 | 0 | 2.3 | 0 |
| eye | Field | upper | 15.68 | (23.1, -6.1, -10.8) | 16.6 | 20.2 | 0 | 0 | 0 | 0 |
| eye | Field | lower | 15.68 | (23.1, -6.1, -10.8) | 16.6 | 20.2 | 0 | 0 | 0 | 0 |
| larynx_large | Field | upper | 18.57 | (114.4, 4.8, -42.3) | 20.3 | 33.8 | 0 | 0 | 11.9 | 8.2 |
| larynx_large | Field | lower | 18.56 | (114.4, 4.8, -42.3) | 20.3 | 33.9 | 0 | 0 | 11.6 | 8 |
| larynx_small | Loft | upper | 16.98 | (38.1, -25.1, 1.8) | 17.7 | 22.3 | 0 | 0 | 32 | 4.5 |
| larynx_small | Loft | lower | 16.98 | (38.1, -25.1, 1.8) | 17.7 | 22.5 | 0 | 0 | 40.2 | 1 |
| larynx_small | Field | upper | 17.09 | (-4.6, 16.1, 44.8) | 18.4 | 22.8 | 0 | 0 | 31.6 | 0 |
| larynx_small | Field | lower | 17.1 | (-4.6, 16.1, 44.8) | 18.3 | 22.7 | 0 | 0 | 32.7 | 0 |
| nose | Loft | upper | 15.66 | (-20.4, -2.4, -2.9) | 15.8 | 16.5 | 0 | 0 | 0 | 0 |
| nose | Loft | lower | 15.65 | (-20.4, -2.4, -2.9) | 15.8 | 16.5 | 0 | 0 | 0 | 0 |
| nose | Field | upper | 15.62 | (20.7, 8.8, 17.5) | 15.9 | 16.7 | 0 | 0 | 0 | 0 |
| nose | Field | lower | 15.63 | (20.7, 8.8, 17.5) | 15.9 | 16.7 | 0 | 0 | 0 | 0 |
| scalp | Loft | upper | 18.17 | (-2.6, 1.9, -59.4) | 19 | 22.6 | 0 | 0 | 0 | 0 |
| scalp | Loft | lower | 18.14 | (-2.6, 1.9, -59.4) | 19 | 22.8 | 0 | 0 | 2.4 | 0 |
| scalp | Field | upper | 17.62 | (-2.6, 1.9, -59.4) | 18.4 | 22.1 | 0 | 0 | 0 | 0 |
| scalp | Field | lower | 17.63 | (-2.6, 1.9, -59.4) | 18.4 | 22.1 | 0 | 0 | 0.2 | 0 |
| test_bolus_standard | Loft | upper | 16.8 | (-65.1, 12.4, -0) | 18.3 | 24.2 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Loft | lower | 16.8 | (-65.1, 12.4, -0) | 18.3 | 24.2 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Field | upper | 16.82 | (-65.1, 12.4, -0) | 18.4 | 24.1 | 0 | 0 | 0 | 0 |
| test_bolus_standard | Field | lower | 16.82 | (-65.1, 12.4, -0) | 18.4 | 24.1 | 0 | 0 | 0 | 0 |

### Thin for its size: each half's thinnest section against its own longest side

| body | sweep | half | half, mm | longest side mm | thinnest section mm | % of the longest side | at | that stretch mm² | half the wall is under mm | % of the longest side | land p10 mm | % of the longest side |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 124.2 × 65.8 × 105.7 | 124.2 | 5.06 | 4.1 | (-6.6, 31.5, 49.2) | 1445 | 25.83 | 20.8 | 19.5 | 15.7 |
| chin | Loft | lower | 124.2 × 65.7 × 102.3 | 124.2 | 2.56 | 2.1 | (-2.3, -30.9, -43.4) | 592 | 23.87 | 19.2 | 19.5 | 15.7 |
| chin | Field | upper | 124.2 × 57.2 × 105.7 | 124.2 | 3.59 | 2.9 | (6.7, 31.4, 50.2) | 1209 | 25.32 | 20.4 | 19.3 | 15.6 |
| chin | Field | lower | 124.2 × 65.7 × 105.7 | 124.2 | 6.04 | 4.9 | (-17.7, 15.3, 25) | 865 | 23.54 | 18.9 | 19.3 | 15.6 |
| ear | Loft | upper | 28.2 × 106 × 112.5 | 112.5 | 16.04 | 14.3 | (-4.7, -47.6, 1.1) | 598 | 20.65 | 18.4 | 16.7 | 14.8 |
| ear | Loft | lower | 31.2 × 106 × 112.5 | 112.5 | 12.89 | 11.5 | (3.3, 45.5, 25.5) | 624 | 19.15 | 17 | 16.7 | 14.9 |
| ear | Field | upper | 27.7 × 106 × 112.5 | 112.5 | 15.97 | 14.2 | (-4.3, -48.3, -2.6) | 627 | 20.6 | 18.3 | 16.7 | 14.8 |
| ear | Field | lower | 31.6 × 106 × 112.5 | 112.5 | 12.94 | 11.5 | (2.4, 46.3, 19.8) | 639 | 19.13 | 17 | 16.7 | 14.8 |
| eye | Loft | upper | 78.5 × 34.2 × 90.7 | 90.7 | 13.3 | 14.7 | (-34.5, -6.2, 3.3) | 431 | 21.31 | 23.5 | 16.6 | 18.4 |
| eye | Loft | lower | 78.5 × 32.1 × 90.7 | 90.7 | 13.2 | 14.5 | (32.5, -12.1, 16.5) | 384 | 21.7 | 23.9 | 16.6 | 18.4 |
| eye | Field | upper | 78.4 × 30.4 × 90.7 | 90.7 | 13.13 | 14.5 | (-34.1, -4.8, 7) | 492 | 21.57 | 23.8 | 16.6 | 18.3 |
| eye | Field | lower | 78.5 × 30.5 × 90.7 | 90.7 | 14.62 | 16.1 | (34.2, -7.2, 4.6) | 386 | 21.96 | 24.2 | 16.6 | 18.3 |
| larynx_large | Field | upper | 265.8 × 97.1 × 147.3 | 265.8 | 10.83 | 4.1 | (0.6, -28.2, -6.1) | 2897 | 31.29 | 11.8 | 20.3 | 7.6 |
| larynx_large | Field | lower | 265.8 × 100.7 × 147.3 | 265.8 | 11.13 | 4.2 | (1.1, 5.2, 65.8) | 2002 | 45.46 | 17.1 | 20.3 | 7.6 |
| larynx_small | Loft | upper | 114.3 × 80.5 × 124.4 | 124.4 | 16.44 | 13.2 | (56, 0.7, 38) | 572 | 27.55 | 22.2 | 17.7 | 14.2 |
| larynx_small | Loft | lower | 114.8 × 66.3 × 124.4 | 124.4 | 16.9 | 13.6 | (41.9, -30.4, -14) | 406 | 32.99 | 26.5 | 17.7 | 14.2 |
| larynx_small | Field | upper | 114.6 × 75.4 × 124.4 | 124.4 | 16.63 | 13.4 | (-35.1, -6.4, 5.2) | 458 | 29.24 | 23.5 | 18.4 | 14.8 |
| larynx_small | Field | lower | 114.7 × 67.2 × 124.4 | 124.4 | 16.31 | 13.1 | (49.3, -38.3, -9.1) | 506 | 32.61 | 26.2 | 18.3 | 14.7 |
| nose | Loft | upper | 72.7 × 43.8 × 84 | 84 | 13.57 | 16.1 | (-30.4, 7, 29) | 208 | 20.36 | 24.2 | 15.8 | 18.8 |
| nose | Loft | lower | 72.7 × 47.6 × 84 | 84 | 15.71 | 18.7 | (32.4, -9.3, 0.4) | 161 | 34.1 | 40.6 | 15.8 | 18.9 |
| nose | Field | upper | 72.7 × 43.8 × 84 | 84 | 14.52 | 17.3 | (-29.4, 6.4, 28.9) | 243 | 21.2 | 25.2 | 15.9 | 19 |
| nose | Field | lower | 72.7 × 46.7 × 84 | 84 | 15.71 | 18.7 | (33, -8.5, 0.4) | 177 | 32.59 | 38.8 | 15.9 | 19 |
| scalp | Loft | upper | 185.3 × 95.4 × 155.1 | 185.3 | 10.91 | 5.9 | (-2.5, -5.9, 59.1) | 968 | 23.43 | 12.6 | 19 | 10.3 |
| scalp | Loft | lower | 185.3 × 90 × 155.1 | 185.3 | 18.37 | 9.9 | (2.4, -8.2, 68.2) | 1421 | 37.79 | 20.4 | 19 | 10.2 |
| scalp | Field | upper | 183.7 × 96.5 × 155.1 | 183.7 | 17.25 | 9.4 | (-2.5, -5.9, 59.1) | 1388 | 23.99 | 13.1 | 18.4 | 10 |
| scalp | Field | lower | 185.3 × 90 × 155.1 | 185.3 | 18.19 | 9.8 | (2.5, -8.1, 68.8) | 1454 | 37.88 | 20.4 | 18.4 | 9.9 |
| test_bolus_standard | Loft | upper | 162.4 × 51.5 × 169 | 169 | 17.64 | 10.4 | (-72.8, 12.3, 1) | 958 | 25.44 | 15.1 | 18.3 | 10.8 |
| test_bolus_standard | Loft | lower | 162.4 × 61.5 × 169 | 169 | 17 | 10.1 | (73.6, 7.5, -11.3) | 1232 | 25.54 | 15.1 | 18.3 | 10.8 |
| test_bolus_standard | Field | upper | 162.4 × 51.5 × 169 | 169 | 17.6 | 10.4 | (-73.3, 11.9, -1.3) | 988 | 24.89 | 14.7 | 18.4 | 10.9 |
| test_bolus_standard | Field | lower | 162.4 × 61.7 × 169 | 169 | 17.06 | 10.1 | (73.6, 7.4, -13.3) | 1189 | 25.92 | 15.3 | 18.4 | 10.9 |

### Standing: each half on the mould's two flat ends

| body | sweep | half | stands better on | tips at ° | height ÷ narrowest footprint | height mm | narrowest footprint mm | base: contact mm², tips at °, slenderness | top: contact mm², tips at °, slenderness | centre of mass |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | base | 30.5 | 1.6 | 105.7 | 65.7 | 6616, 30.5, 1.6 | 200, 0, 19.5 | (1.5, 13, -17.7) |
| chin | Loft | lower | top | 36.1 | 1.6 | 102.3 | 64.9 | 0, nothing flat | 6409, 36.1, 1.6 | (-0.7, -5.7, 16.7) |
| chin | Field | upper | base | 27.3 | 1.8 | 105.7 | 57.2 | 5855, 27.3, 1.8 | 119, 0, 23 | (-0.4, 14.8, -16.4) |
| chin | Field | lower | top | 33.3 | 1.6 | 105.7 | 65.4 | 752, 0, 6.9 | 6487, 33.3, 1.6 | (1.1, -6.7, 14.2) |
| ear | Loft | upper | top | 12.7 | 4.1 | 112.5 | 27.5 | 1788, 7.8, 5.6 | 2363, 12.7, 4.1 | (-10.9, 1.9, 2.4) |
| ear | Loft | lower | base | 14.3 | 3.7 | 112.5 | 30.2 | 2419, 14.3, 3.7 | 1844, 9.4, 4.3 | (10.6, -2.3, -2.8) |
| ear | Field | upper | top | 12.6 | 4.2 | 112.5 | 27 | 1745, 7.2, 5.8 | 2341, 12.6, 4.2 | (-11, 1.8, 2.4) |
| ear | Field | lower | base | 14.3 | 3.7 | 112.5 | 30.6 | 2462, 14.3, 3.7 | 1867, 9.2, 4.4 | (10.6, -2.2, -2.9) |
| eye | Loft | upper | top | 18.3 | 2.9 | 90.7 | 30.9 | 1112, 8.5, 4.1 | 1561, 18.3, 2.9 | (2.3, 5.6, 3.1) |
| eye | Loft | lower | base | 16 | 2.8 | 90.7 | 32 | 1991, 16, 2.8 | 1542, 14.8, 3.3 | (-1.9, -15.6, -0.6) |
| eye | Field | upper | base | 12.5 | 3.7 | 90.7 | 24.5 | 1400, 12.5, 3.7 | 1369, 12.2, 3.7 | (1.8, 6.1, 1.1) |
| eye | Field | lower | top | 15.6 | 3.5 | 90.7 | 26.3 | 1703, 15.4, 3.5 | 1734, 15.6, 3.5 | (-1.2, -15.5, 1.4) |
| larynx_large | Field | upper | base | 32.6 | 1.6 | 147.3 | 89.8 | 17504, 32.6, 1.6 | 4837, 10.5, 2.7 | (1.7, 22, -20.4) |
| larynx_large | Field | lower | top | 31.9 | 1.5 | 147.3 | 97.4 | 4358, 0, 4.1 | 17024, 31.9, 1.5 | (0.3, -16.1, 5.5) |
| larynx_small | Loft | upper | base | 18.7 | 2.7 | 124.4 | 45.9 | 2722, 18.7, 2.7 | 2464, 11.3, 3.2 | (13.1, 19.2, -2.7) |
| larynx_small | Loft | lower | top | 22.4 | 2.2 | 124.4 | 55.4 | 4121, 21.3, 2.3 | 4380, 22.4, 2.2 | (3.3, -9.8, 1.3) |
| larynx_small | Field | upper | base | 19.6 | 2.9 | 124.4 | 42.5 | 3319, 19.6, 2.9 | 2651, 10.9, 3.4 | (11.6, 20, -3.2) |
| larynx_small | Field | lower | top | 22.1 | 2.3 | 124.4 | 53.8 | 3525, 18.5, 2.7 | 4193, 22.1, 2.3 | (4.7, -10.8, 1.8) |
| nose | Loft | upper | base | 13.8 | 3.3 | 84 | 25.4 | 1294, 13.8, 3.3 | 1038, 7.7, 4 | (0.3, 16.3, -1.4) |
| nose | Loft | lower | top | 28.1 | 1.9 | 84 | 45.2 | 2282, 24.2, 2 | 2539, 28.1, 1.9 | (-0.3, -9.9, 0.7) |
| nose | Field | upper | base | 14.2 | 3.3 | 84 | 25.3 | 1384, 14.2, 3.3 | 1121, 8.7, 3.9 | (0.2, 16.6, -1.4) |
| nose | Field | lower | top | 27.2 | 1.9 | 84 | 43.7 | 2193, 22.4, 2.1 | 2456, 27.2, 1.9 | (-0.3, -9.9, 0.7) |
| scalp | Loft | upper | top | 23.4 | 2.4 | 155.1 | 64.7 | 4090, 9.5, 3.4 | 6984, 23.4, 2.4 | (1.4, 9.2, 5) |
| scalp | Loft | lower | base | 25.5 | 2 | 155.1 | 78.3 | 8407, 25.5, 2 | 5512, 12.9, 2.5 | (0.5, -29.1, -2.6) |
| scalp | Field | upper | top | 22.2 | 2.5 | 155.1 | 62.3 | 5701, 19.4, 2.6 | 6956, 22.2, 2.5 | (1.4, 9.1, 3) |
| scalp | Field | lower | base | 21.9 | 2.1 | 155.1 | 72.8 | 6796, 21.9, 2.1 | 5541, 14.3, 2.5 | (0.5, -29.7, -1.1) |
| test_bolus_standard | Loft | upper | base | 9.8 | 5.2 | 169 | 32.7 | 4203, 9.8, 5.2 | 3883, 8.3, 5.6 | (-0.1, 15, -2.7) |
| test_bolus_standard | Loft | lower | top | 16.2 | 3.2 | 169 | 53.4 | 5076, 14.1, 3.3 | 5397, 16.2, 3.2 | (-1.5, -17.4, 0.5) |
| test_bolus_standard | Field | upper | base | 9 | 5.5 | 169 | 30.7 | 3969, 9, 5.5 | 3686, 7.8, 5.8 | (0.1, 15.1, -2.5) |
| test_bolus_standard | Field | lower | top | 16.3 | 3.1 | 169 | 53.7 | 5310, 14.6, 3.3 | 5593, 16.3, 3.1 | (-1.7, -17.4, 0.3) |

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

| body | sweep | half | exit curve mm | sharpest ° (over 1 mm of it) | median ° | under 30°: mm (%) | under 45°: mm (%) | under 60°: mm (%) | under 45°: on the side wall / on the top or base mm | stretches under 45° | longest mm | at |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | upper | 424 | 31 | 110 | 0 (0) | 43.6 (10.3) | 64.9 (15.3) | 43.6 / 0 | 3 | **38.4** | (-35.6, 33.2, 45.7) |
| chin | Loft | lower | 438 | 35 | 68 | 0 (0) | 68.1 (15.5) | 170.4 (38.9) | 68.1 / 0 | 1 | **68.1** | (-6.6, -31.9, -45.6) |
| chin | Field | upper | 420 | 26 | 84 | 4.1 (1) | 23.6 (5.6) | 54 (12.9) | 23.6 / 0 | 2 | **14.5** | (49.9, 32.8, 48.8) |
| chin | Field | lower | 420 | 52 | 92 | 0 (0) | 0 (0) | 61.5 (14.6) | 0 / 0 | 0 | 0.0 | - |
| ear | Loft | upper | 431 | 77 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| ear | Loft | lower | 434 | 69 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| ear | Field | upper | 410 | 85 | 92 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| ear | Field | lower | 412 | 69 | 87 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| eye | Loft | upper | 341 | 68 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| eye | Loft | lower | 336 | 72 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| eye | Field | upper | 338 | 77 | 88 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| eye | Field | lower | 337 | 86 | 91 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| larynx_large | Field | upper | 810 | 52 | 71 | 0 (0) | 0 (0) | 78.4 (9.7) | 0 / 0 | 0 | 0.0 | - |
| larynx_large | Field | lower | 799 | 32 | 105 | 0 (0) | 18 (2.2) | 139.9 (17.5) | 18 / 0 | 2 | **10.4** | (122.6, -13.9, -77.3) |
| larynx_small | Loft | upper | 503 | 58 | 89 | 0 (0) | 0 (0) | 24.5 (4.9) | 0 / 0 | 0 | 0.0 | - |
| larynx_small | Loft | lower | 493 | 64 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| larynx_small | Field | upper | 474 | 59 | 87 | 0 (0) | 0 (0) | 28.9 (6.1) | 0 / 0 | 0 | 0.0 | - |
| larynx_small | Field | lower | 454 | 77 | 93 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| nose | Loft | upper | 316 | 70 | 89 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| nose | Loft | lower | 319 | 80 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| nose | Field | upper | 314 | 79 | 89 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| nose | Field | lower | 314 | 84 | 91 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| scalp | Loft | upper | 697 | 53 | 77 | 0 (0) | 0 (0) | 120.7 (17.3) | 0 / 0 | 0 | 0.0 | - |
| scalp | Loft | lower | 681 | 62 | 102 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| scalp | Field | upper | 676 | 62 | 84 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| scalp | Field | lower | 651 | 79 | 96 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| test_bolus_standard | Loft | upper | 654 | 81 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| test_bolus_standard | Loft | lower | 661 | 71 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| test_bolus_standard | Field | upper | 652 | 87 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |
| test_bolus_standard | Field | lower | 662 | 75 | 90 | 0 (0) | 0 (0) | 0 (0) | 0 / 0 | 0 | 0.0 | - |

### Wedge: how far the pull leans from square to the mould, and each half's thin end against its thick end

| body | sweep | pull off square ° | upper half: thin end, mm² of the mould's flat end ÷ thick end mm² = ratio | lower half |
|---|---|---|---|---|
| chin | Loft | 34.2 | top 200 ÷ 6616 = **0.03** | base 0 ÷ 6409 = **0.00** |
| chin | Field | 26.1 | top 119 ÷ 5855 = **0.02** | base 752 ÷ 6487 = **0.12** |
| ear | Loft | 2.7 | base 1788 ÷ 2363 = 0.76 | top 1844 ÷ 2419 = 0.76 |
| ear | Field | 2.7 | base 1745 ÷ 2341 = 0.75 | top 1867 ÷ 2462 = 0.76 |
| eye | Loft | 6.9 | base 1112 ÷ 1561 = 0.71 | top 1542 ÷ 1991 = 0.77 |
| eye | Field | 0.3 | top 1369 ÷ 1400 = 0.98 | base 1703 ÷ 1734 = 0.98 |
| larynx_large | Field | 21.9 | top 4837 ÷ 17504 = **0.28** | base 4358 ÷ 17024 = **0.26** |
| larynx_small | Loft | 0.1 | top 2464 ÷ 2722 = 0.91 | base 4121 ÷ 4380 = 0.94 |
| larynx_small | Field | 3.9 | top 2651 ÷ 3319 = 0.80 | base 3525 ÷ 4193 = 0.84 |
| nose | Loft | 2.5 | top 1038 ÷ 1294 = 0.80 | base 2282 ÷ 2539 = 0.90 |
| nose | Field | 2.5 | top 1121 ÷ 1384 = 0.81 | base 2193 ÷ 2456 = 0.89 |
| scalp | Loft | 14.3 | base 4090 ÷ 6984 = 0.59 | top 5512 ÷ 8407 = 0.66 |
| scalp | Field | 4 | base 5701 ÷ 6956 = 0.82 | top 5541 ÷ 6796 = 0.82 |
| test_bolus_standard | Loft | 0.6 | top 3883 ÷ 4203 = 0.92 | base 5076 ÷ 5397 = 0.94 |
| test_bolus_standard | Field | 0.6 | top 3686 ÷ 3969 = 0.93 | base 5310 ÷ 5593 = 0.95 |

### Curving: the mating face against its line

| body | sweep | height range along the axis: face mm (line mm) | overshoot mm | off flat RMS / max: face mm | line mm | face − line RMS mm | bend ° over 10 mm: face mean / p90 (line's climb) |
|---|---|---|---|---|---|---|---|
| chin | Loft | 38.9 (38.8) | 0.1 | 8.3 / 19.8 | 8.8 / 16 | -0.4 | 8.4 / 21.1 (15.8) |
| chin | Field | 31.1 (29.8) | 1.4 | 6.3 / 17.3 | 8.8 / 16 | -2.5 | 9.6 / 19.5 (14.4) |
| ear | Loft | 6.8 (6.7) | 0.1 | 1.9 / 4.3 | 1.8 / 4.1 | 0.1 | 2.5 / 5.3 (5.3) |
| ear | Field | 7.1 (6.7) | 0.4 | 1.5 / 4.5 | 1.8 / 4.1 | -0.4 | 2.2 / 4.1 (5.3) |
| eye | Loft | 15.6 (15.5) | 0.1 | 3.5 / 7.8 | 3.5 / 7.1 | 0 | 8 / 17.6 (16.3) |
| eye | Field | 12.1 (12.2) | 0 | 2 / 7.1 | 3.5 / 7.1 | -1.5 | 6.8 / 13.8 (15.3) |
| larynx_large | Field | 85.4 (84.9) | 0.5 | 19.7 / 47.6 | 21.4 / 42.3 | -1.7 | 12 / 23.9 (18.9) |
| larynx_small | Loft | 46.1 (46) | 0 | 12.1 / 26.3 | 12.1 / 26.4 | -0 | 11.7 / 25.7 (19.9) |
| larynx_small | Field | 44.4 (42.9) | 1.6 | 10.2 / 26.5 | 12.1 / 26.4 | -2 | 13.7 / 23.3 (19.9) |
| nose | Loft | 14.3 (14.2) | 0.1 | 3.7 / 8.5 | 4.1 / 7.5 | -0.4 | 8.4 / 17.6 (17.8) |
| nose | Field | 14.1 (14.2) | 0 | 2.4 / 8.6 | 4.1 / 7.5 | -1.7 | 8.2 / 16.8 (17.8) |
| scalp | Loft | 68 (68) | 0.1 | 15.3 / 35.8 | 17.1 / 33.6 | -1.9 | 5 / 6.8 (7.3) |
| scalp | Field | 55.6 (54.6) | 1 | 13.4 / 34.5 | 17.1 / 33.6 | -3.7 | 8.3 / 15 (7.3) |
| test_bolus_standard | Loft | 13 (12.9) | 0.1 | 3.3 / 8.5 | 3.7 / 7.8 | -0.4 | 3.4 / 7.9 (7.4) |
| test_bolus_standard | Field | 13.2 (12.9) | 0.3 | 2.6 / 8.3 | 3.7 / 7.8 | -1.2 | 2.5 / 5.5 (7.4) |

### What the quality measures cost, ms

| body | line and uncut mould | Loft halves | Field halves |
|---|---|---|---|
| chin | 48 | 904 | 2014 |
| ear | 37 | 563 | 958 |
| eye | 22 | 512 | 835 |
| larynx_large | 159 | - | 13137 |
| larynx_small | 56 | 918 | 2295 |
| nose | 25 | 475 | 780 |
| scalp | 434 | 2298 | 4529 |
| test_bolus_standard | 84 | 1141 | 3750 |

## Timing, ms

| body | trace | Loft surface / cut and gates | Sweep surface / cut and gates | Bisector surface / cut and gates | Bisector, solid surface / cut and gates | Field surface / cut and gates |
|---|---|---|---|---|---|---|
| chin | 313 | 3 / 173 | - / - | - / - | - / - | 333 / 304 |
| ear | 264 | 2 / 74 | - / - | - / - | - / - | 238 / 223 |
| eye | 151 | 1 / 63 | - / - | - / - | - / - | 92 / 169 |
| larynx_large | 3890 | 20 / 518 | - / - | - / - | - / - | 1133 / 836 |
| larynx_small | 906 | 32 / 403 | - / - | - / - | - / - | 297 / 308 |
| nose | 122 | 1 / 51 | - / - | - / - | - / - | 105 / 124 |
| scalp | 1140 | 34 / 411 | - / - | - / - | - / - | 778 / 521 |
| test_bolus_standard | 1286 | 6 / 110 | - / - | - / - | - / - | 458 / 403 |
