# q-04: the quality baseline at the decided wall (15 mm and 1.5% of the body's longest side)

## Idea

q-01 scored the moulds the fixtures hold, whose wall, base and top are 2 mm, and found the wall to be
the first thing wrong with them. Off the ladders (q-02, q-03) a wall was picked by eye for three
bodies, 18.4 mm for larynx_large, 14.9 for chin and 15.7 for nose, and the thinner steps were turned
down. Those three are nearly one thickness whatever the size of the body, so the wall the moulds are to
be judged at was decided as 15 mm and 1.5% of the body's longest side. This is q-01 again with every
mould built at that wall, to say which of q-01's defects the wall accounts for and which it leaves.

## What was run

`docs/split-mould/tools/record-attempt.sh q-04-wall-15mm-plus-1p5pct --wall "1.5%+15" --sweep MouldLoft,HeightField --baseline docs/split-mould/attempts/q-01-quality-baseline`,
which sets `FABOLUS_SCORECARD_WALL="1.5%+15"`. Each mould is the fixture's own history replayed with
the mould's three offsets changed and its air channels carried up to end 2 mm above the new top, which
is what the app's mould view does to its channels whenever the wall is changed. No product code is
changed and no fixture is touched.

This run was first recorded with the channels at the lengths the fixtures hold. Under a top this thick
they stopped 12 to 14.5 mm short of it, and the cavity was a closed void inside all eight moulds (each
came out in two parts). It was recorded again with the channels carried up, and every mould is one
part. Against the first recording no verdict moved; 16 cells of the Gates table moved, 14 of them the
shares of the two pieces by a tenth of a point; no thin end, no edge angle and no tipping figure moved;
the specks are the same number in the same places. What did move is the thin skin the cut leaves
beside a channel, now that a face can run beside more of one: 24 to 54 mm² on eye's height field, 71
to 112 on larynx_small's, 0 to 16 on ear's loft, 3 to 14 on test_bolus_standard's loft.

Loft and height field only: the quality measures are taken on those two, and at a thick wall the
bisector meshes ran for many minutes on scalp in an earlier trial without finishing. Eight bodies took
3 min 45 s.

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

## The gates, three ways

As saved (q-01); built again at the fixtures' own 2 mm (q-05); built again at this wall.

| body | sweep | as saved: verdict | pieces, % of mould | specks first cut → cleared | rebuilt at 2,2: verdict | pieces, % of mould | specks first cut → cleared | rebuilt at 1.5%+15: verdict | pieces, % of mould | specks first cut → cleared |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | PASS | 2 (55.5 / 44.4) | 3 → 0 | PASS | 2 (55.5 / 44.4) | 1 → 0 | PASS | 2 (50.3 / 49.5) | 1 → 0 |
| chin | Sweep | WARN | 2 (52.3 / 47.6) | 0 → 0 | WARN | 2 (52.3 / 47.6) | 0 → 0 | not run |  |  |
| chin | Bisector | REFUSE (Split.CutterNotSolid) | 2 (51.7 / 48.3) | 0 → 0 | REFUSE (Split.CutterNotSolid) | 2 (51.6 / 48.3) | 0 → 0 | not run |  |  |
| chin | Bisector, solid | WARN | 2 (51.7 / 48.3) | 0 → 0 | WARN | 2 (51.6 / 48.4) | 0 → 0 | not run |  |  |
| chin | Field | PASS | 2 (55.1 / 44.8) | 0 → 0 | PASS | 2 (55.1 / 44.8) | 0 → 0 | PASS | 2 (52.5 / 47.4) | 0 → 0 |
| ear | Loft | PASS | 2 (56.1 / 43.7) | 0 → 0 | PASS | 2 (56 / 43.8) | 0 → 0 | PASS | 2 (50.8 / 49.1) | 0 → 0 |
| ear | Sweep | PASS | 2 (54.8 / 45) | 0 → 0 | PASS | 2 (54.6 / 45.2) | 0 → 0 | not run |  |  |
| ear | Bisector | REFUSE (Split.CutterNotSolid) | 2 (55.4 / 44.3) | 0 → 0 | REFUSE (Split.CutterNotSolid) | 2 (55.3 / 44.5) | 0 → 0 | not run |  |  |
| ear | Bisector, solid | PASS | 2 (55.6 / 44.4) | 0 → 0 | PASS | 2 (55.4 / 44.6) | 0 → 0 | not run |  |  |
| ear | Field | PASS | 2 (56.1 / 43.7) | 0 → 0 | PASS | 2 (56 / 43.8) | 0 → 0 | PASS | 2 (50.8 / 49.1) | 0 → 0 |
| eye | Loft | PASS | 2 (53.3 / 46.4) | 0 → 0 | PASS | 2 (54.3 / 45.4) | 0 → 0 | PASS | 2 (50 / 49.8) | 0 → 0 |
| eye | Sweep | PASS | 2 (53.4 / 46.3) | 0 → 0 | PASS | 2 (54 / 45.6) | 0 → 0 | not run |  |  |
| eye | Bisector | REFUSE (Split.CutterNotSolid) | 2 (54.4 / 45.3) | 0 → 0 | REFUSE (Split.CutterNotSolid) | 2 (55.1 / 44.6) | 0 → 0 | not run |  |  |
| eye | Bisector, solid | WARN | 2 (54.6 / 45.4) | 0 → 0 | WARN | 2 (55.2 / 44.8) | 0 → 0 | not run |  |  |
| eye | Field | PASS | 2 (51.8 / 47.9) | 0 → 0 | PASS | 2 (52.7 / 47) | 0 → 0 | PASS | 2 (51.1 / 48.7) | 0 → 0 |
| larynx_large | Loft | REFUSE (Split.CutterCrossesItself) | 1 (99.6) | 52 → 52 | REFUSE (Split.CutterCrossesItself) | 1 (99.6) | 98 → 98 | REFUSE (Split.CutterCrossesItself) | 1 (99.8) | 98 → 98 |
| larynx_large | Sweep | REFUSE (Split.SealBreached) | 1 (99.9) | 1 → 1 | REFUSE (Split.SealBreached) | 1 (99.9) | 2 → 2 | not run |  |  |
| larynx_large | Bisector | REFUSE (Split.CutterCrossesItself) | 2 (57.5 / 42.5) | 0 → 0 | REFUSE (Split.CutterCrossesItself) | 2 (57.3 / 42.7) | 1 → 1 | not run |  |  |
| larynx_large | Bisector, solid | WARN | 2 (57.5 / 42.5) | 0 → 0 | REFUSE (Split.Specks) | 2 (57.3 / 42.7) | 1 → 1 | not run |  |  |
| larynx_large | Field | PASS | 2 (60 / 39.9) | 0 → 0 | REFUSE (Split.Specks) | 2 (60 / 39.9) | 1 → 1 | REFUSE (Split.Specks) | 2 (53.8 / 46.1) | 1 → 1 |
| larynx_small | Loft | PASS | 2 (52.8 / 47) | 2 → 0 | REFUSE (Split.Specks) | 2 (52.9 / 46.9) | 6 → 1 | REFUSE (Split.Specks) | 2 (51.4 / 48.4) | 6 → 2 |
| larynx_small | Sweep | REFUSE (Split.SealBreached) | 2 (57.5 / 42.2) | 0 → 0 | REFUSE (Split.SealBreached) | 2 (57.6 / 42.2) | 1 → 1 | not run |  |  |
| larynx_small | Bisector | REFUSE (Split.CutterNotSolid) | 2 (56.3 / 43.4) | 0 → 0 | REFUSE (Split.CutterNotSolid) | 2 (56.5 / 43.2) | 1 → 1 | not run |  |  |
| larynx_small | Bisector, solid | WARN | 2 (56.5 / 43.5) | 0 → 0 | REFUSE (Split.Specks) | 2 (56.7 / 43.3) | 1 → 1 | not run |  |  |
| larynx_small | Field | PASS | 2 (52.6 / 47.2) | 0 → 0 | REFUSE (Split.Specks) | 2 (52.8 / 47) | 2 → 2 | REFUSE (Split.Specks) | 2 (51.4 / 48.5) | 2 → 2 |
| nose | Loft | PASS | 2 (56.7 / 43.2) | 0 → 0 | PASS | 2 (55.7 / 44.2) | 0 → 0 | PASS | 2 (57.7 / 42.2) | 0 → 0 |
| nose | Sweep | PASS | 2 (58.1 / 41.7) | 0 → 0 | PASS | 2 (57.2 / 42.7) | 0 → 0 | not run |  |  |
| nose | Bisector | REFUSE (Split.CutterNotSolid) | 2 (57.4 / 42.5) | 0 → 0 | REFUSE (Split.CutterNotSolid) | 2 (56.4 / 43.4) | 0 → 0 | not run |  |  |
| nose | Bisector, solid | PASS | 2 (57.5 / 42.5) | 0 → 0 | PASS | 2 (56.5 / 43.5) | 0 → 0 | not run |  |  |
| nose | Field | PASS | 2 (56.7 / 43.1) | 0 → 0 | PASS | 2 (55.8 / 44.1) | 0 → 0 | PASS | 2 (58.2 / 41.6) | 0 → 0 |
| scalp | Loft | PASS | 2 (62.3 / 37.6) | 1 → 0 | PASS | 2 (62.6 / 37.3) | 1 → 0 | PASS | 2 (56 / 43.9) | 2 → 0 |
| scalp | Sweep | PASS | 2 (50.5 / 49.4) | 0 → 0 | PASS | 2 (50.6 / 49.2) | 0 → 0 | not run |  |  |
| scalp | Bisector | REFUSE (Split.CutterNotSolid) | 2 (50.6 / 49.3) | 0 → 0 | REFUSE (Split.CutterNotSolid) | 2 (50.5 / 49.4) | 0 → 0 | not run |  |  |
| scalp | Bisector, solid | WARN | 2 (50.7 / 49.3) | 0 → 0 | WARN | 2 (50.6 / 49.4) | 0 → 0 | not run |  |  |
| scalp | Field | PASS | 2 (61.5 / 38.4) | 0 → 0 | PASS | 2 (61.8 / 38.2) | 0 → 0 | PASS | 2 (55 / 44.9) | 0 → 0 |
| test_bolus_standard | Loft | PASS | 2 (52.7 / 47.1) | 0 → 0 | PASS | 2 (52.5 / 47.4) | 0 → 0 | PASS | 2 (53.2 / 46.7) | 0 → 0 |
| test_bolus_standard | Sweep | REFUSE (Split.CutterCrossesItself) | 2 (56.5 / 43.3) | 0 → 0 | REFUSE (Split.CutterCrossesItself) | 2 (56.2 / 43.6) | 0 → 0 | not run |  |  |
| test_bolus_standard | Bisector | PASS | 2 (52.9 / 47) | 0 → 0 | PASS | 2 (52.6 / 47.2) | 0 → 0 | not run |  |  |
| test_bolus_standard | Bisector, solid | PASS | 2 (53 / 47) | 0 → 0 | PASS | 2 (52.7 / 47.3) | 0 → 0 | not run |  |  |
| test_bolus_standard | Field | PASS | 2 (53 / 46.9) | 0 → 0 | PASS | 2 (52.7 / 47.1) | 0 → 0 | PASS | 2 (53.4 / 46.5) | 0 → 0 |

as saved: 23 of 40 rows pass; height field 8 of 8, loft 7 of 8.
rebuilt at 2,2: 20 of 40 rows pass; height field 6 of 8, loft 6 of 8.
rebuilt at 1.5%+15: 12 of 16 rows pass; height field 6 of 8, loft 6 of 8.

The two larynx bodies are refused at this wall for specks, and they are refused the same way at 2 mm
built again, so it is the rebuild that brings it out and not the wall: see q-05. The loft on
larynx_large leaves the mould in one piece at every wall.

## The bodies

The halves as objects at this wall:

| body | sweep | wall mm (% of the mould) | mould mm | pull off square ° | square would leave | thin end, of the wall (mm), upper / lower | where | face lean there ° | at the top / at the base / between, of the wall: upper; lower | mould wall behind the cavity, of the wall | knife edge: sharpest °, upper / lower | under 60° mm | under 45° mm | longest stretch under 60° mm | thinnest section % of the half (mm) | land p10 mm (% of the mould) | tips at ° | verdict |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | 16.4 (13.2) | 124 × 66 × 106 | 31 | 0.39 | 0.00 (0.0) / 0.00 (0.0) | at the top / at the base | 25 / 48 | 0.00 / 2.52 / 0.00; 2.52 / 0.00 / 0.00 | 0.98 / 0.99 | 28 / 31 | 57 / 157 | 30 / 76 | 41 / 136 | 4.4 (5.4) / 2.1 (2.6) | 19.5 (15.7) | 30 / 35 | thin for its size, noisy line, off the line, sharp lip, rough, thin flap, knife edge, thin end, curved line |
| chin | Field | 16.4 (13.2) | 124 × 66 × 106 | 26 | 0.51 | 0.01 (0.2) / 0.00 (0.0) | at the top / at the base | 24 / 41 | 0.01 / 2.92 / 0.03; 2.69 / 0.00 / 0.00 | 0.99 / 0.99 | 27 / 52 | 54 / 59 | 23 / 0 | 27 / 27 | 3.0 (3.8) / 5.8 (7.2) | 19.3 (15.6) | 27 / 33 | thin for its size, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line |
| ear | Loft | 16.2 (14.4) | 49 × 106 × 112 | 3 | 0.95 | 1.05 (17.0) / 0.82 (13.3) | between the ends / at the top | -0 / 3 | 1.29 / 1.08 / 1.05; 0.82 / 1.28 / 0.82 | 0.98 / 0.99 | 78 / 69 | 0 / 0 | 0 / 0 | 0 / 0 | 14.3 (16.1) / 11.5 (13.0) | 16.7 (14.8) | 13 / 14 | noisy line |
| ear | Field | 16.2 (14.4) | 49 × 106 × 112 | 3 | 0.95 | 1.04 (16.8) / 0.86 (13.9) | at the base / at the top | 4 / 2 | 1.29 / 1.04 / 1.04; 0.86 / 1.33 / 0.86 | 0.98 / 0.99 | 86 / 69 | 0 / 0 | 0 / 0 | 0 / 0 | 14.3 (16.1) / 11.6 (13.1) | 16.7 (14.8) | 13 / 14 | noisy line |
| eye | Loft | 15.88 (17.5) | 78 × 49 × 91 | 0 | 0.99 | 0.96 (15.2) / 1.03 (16.4) | at the base / between the ends | 8 / -0 | 1.01 / 0.96 / 0.96; 1.27 / 1.38 / 1.03 | 0.98 / 0.99 | 72 / 67 | 0 / 0 | 0 / 0 | 0 / 0 | 14.7 (13.3) / 14.6 (13.2) | 16.5 (18.2) | 15 / 16 | noisy line, off the line, thin flap |
| eye | Field | 15.88 (17.5) | 78 × 49 × 91 | 0 | 0.99 | 1.00 (15.9) / 1.13 (18.0) | between the ends / between the ends | -1 / -2 | 1.00 / 1.10 / 1.00; 1.41 / 1.42 / 1.13 | 0.98 / 0.99 | 77 / 85 | 0 / 0 | 0 / 0 | 0 / 0 | 14.5 (13.2) / 15.8 (14.4) | 16.6 (18.3) | 12 / 16 | noisy line, thin flap |
| larynx_large | Loft | 18.44 | - | - | - | - | - | - | - | - | - | - | - | - | - | - | - | not measured: 1 piece(s) |
| larynx_large | Field | 18.44 (6.9) | 266 × 115 × 147 | 22 | 0.60 | 0.10 (1.9) / 0.08 (1.4) | at the top / at the base | 12 / 26 | 0.10 / 2.23 / 0.11; 3.18 / 0.08 / 0.09 | 1.00 / 1.00 | 52 / 32 | 79 / 140 | 0 / 18 | 79 / 97 | 4.0 (10.7) / 4.3 (11.4) | 20.3 (7.6) | 33 / 32 | noisy line, off the line, rough, thin flap, knife edge, thin end, curved line |
| larynx_small | Loft | 16.37 (13.2) | 115 × 90 × 124 | 2 | 0.97 | 1.11 (18.2) / 0.90 (14.7) | between the ends / between the ends | -0 / -19 | 1.17 / 1.19 / 1.11; 1.58 / 1.65 / 0.90 | 1.00 / 0.99 | 57 / 64 | 43 / 0 | 0 / 0 | 33 / 0 | 13.2 (16.5) / 13.6 (16.9) | 17.5 (14.1) | 18 / 22 | noisy line, off the line, rough, thin flap, knife edge, curved line |
| larynx_small | Field | 16.37 (13.2) | 115 × 90 × 124 | 4 | 0.93 | 1.22 (20.0) / 0.93 (15.1) | between the ends / between the ends | -6 / -3 | 1.35 / 1.39 / 1.22; 1.42 / 1.11 / 0.93 | 1.00 / 0.97 | 59 / 77 | 25 / 0 | 0 / 0 | 18 / 0 | 13.3 (16.5) / 13.1 (16.3) | 18.5 (14.8) | 20 / 22 | noisy line, off the line, rough, thin flap, knife edge, curved line |
| nose | Loft | 15.79 (18.8) | 73 × 65 × 84 | 3 | 0.95 | 0.95 (15.1) / 1.22 (19.2) | at the top / between the ends | 10 / 2 | 0.95 / 1.15 / 0.96; 2.06 / 1.76 / 1.22 | 0.99 / 0.98 | 71 / 79 | 0 / 0 | 0 / 0 | 0 / 0 | 16.1 (13.6) / 18.7 (15.7) | 15.8 (18.8) | 14 / 28 | noisy line |
| nose | Field | 15.79 (18.8) | 73 × 65 × 84 | 3 | 0.95 | 0.98 (15.4) / 1.22 (19.2) | at the top / between the ends | 5 / 2 | 0.98 / 1.19 / 0.98; 1.90 / 1.65 / 1.22 | 0.99 / 0.98 | 79 / 84 | 0 / 0 | 0 / 0 | 0 / 0 | 17.3 (14.5) / 18.7 (15.7) | 16.0 (19.0) | 14 / 27 | noisy line |
| scalp | Loft | 17.27 (9.3) | 185 × 113 × 155 | 14 | 0.76 | 0.13 (2.3) / 0.77 (13.4) | at the base / at the top | 29 / 13 | 1.08 / 0.13 / 0.15; 0.77 / 1.73 / 0.78 | 1.00 / 0.99 | 52 / 63 | 116 / 0 | 0 / 0 | 43 / 0 | 5.5 (10.1) / 9.9 (18.4) | 18.9 (10.2) | 23 / 25 | sharp lip, thin flap, knife edge, thin end, curved line |
| scalp | Field | 17.27 (9.3) | 185 × 113 × 155 | 4 | 0.93 | 0.95 (16.5) / 0.82 (14.1) | at the base / at the top | 13 / 10 | 1.13 / 0.95 / 0.96; 0.82 / 1.39 / 0.82 | 1.00 / 0.98 | 62 / 79 | 0 / 0 | 0 / 0 | 0 / 0 | 9.4 (17.2) / 9.8 (18.2) | 18.4 (9.9) | 22 / 22 | thin flap, curved line |
| test_bolus_standard | Loft | 17.02 (10.1) | 162 × 80 × 169 | 1 | 0.99 | 0.98 (16.7) / 1.03 (17.5) | between the ends / at the base | -2 / 6 | 1.28 / 1.35 / 0.98; 1.17 / 1.03 / 1.04 | 0.99 / 0.99 | 80 / 70 | 0 / 0 | 0 / 0 | 0 / 0 | 10.4 (17.7) / 10.1 (17.0) | 18.3 (10.8) | 10 / 16 | would tip |
| test_bolus_standard | Field | 17.02 (10.1) | 162 × 80 × 169 | 1 | 0.99 | 1.02 (17.4) / 1.08 (18.4) | between the ends / at the base | 4 / 2 | 1.25 / 1.33 / 1.02; 1.25 / 1.08 / 1.08 | 0.99 / 0.99 | 87 / 75 | 0 / 0 | 0 / 0 | 0 / 0 | 10.4 (17.6) / 10.1 (17.1) | 18.3 (10.8) | 9 / 16 | would tip |

And what changed from the moulds as saved (q-01 → this run):

| body | sweep | land p10 mm | land median mm | under 1 mm made by the cut mm² | of it against the outer wall mm² | of it against the cavity mm² | under 2 mm made by the cut mm² | lip under 30° % of edge | face p99 mm | roughest patch mm | off the traced line max mm | overshoot mm | face − line off flat RMS mm | verdict |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | 2.8 → 19.5 | 4.9 → 25.1 | 1591 → 1337 | 895 → 585 | 696 → 752 | 2842 → 1983 | 18 → 48 | 0.10 → 0.09 | 0.17 → 0.24 | 2.9 → 3.2 | 0.1 → 0.1 | -1.6 → -0.5 | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line → **thin for its size, noisy line, off the line, sharp lip, rough, thin flap, knife edge, thin end, curved line** |
| chin | Field | 3.4 → 19.3 | 5.7 → 25.9 | 2084 → 1057 | 1449 → 318 | 635 → 739 | 3685 → 1810 | 26 → 24 | 0.15 → 0.09 | 0.17 → 0.20 | 2.1 → 2.3 | 1.7 → 1.6 | -0.6 → -2.4 | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, hole, knife edge, thin end, curved line → **thin for its size, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line** |
| ear | Loft | 2.1 → 16.7 | 4.4 → 18.9 | 89 → 23 | 85 → 0 | 4 → 7 | 243 → 28 | 0 → 0 | 0.09 → 0.07 | 0.11 → 0.11 | 0.5 → 1.1 | 0.1 → 0.1 | 0.2 → 0.1 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end → **noisy line** |
| ear | Field | 2.2 → 16.7 | 4.4 → 19.0 | 93 → 7 | 92 → 0 | 1 → 2 | 275 → 11 | 0 → 0 | 0.10 → 0.04 | 0.16 → 0.14 | 0.5 → 1.0 | 0.5 → 0.2 | 0.1 → -0.4 | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end → **noisy line** |
| eye | Loft | 2.4 → 16.5 | 5.3 → 19.9 | 216 → 121 | 122 → 0 | 89 → 95 | 431 → 129 | 6 → 8 | 0.11 → 0.07 | 0.10 → 0.10 | 2.3 → 3.1 | 0.1 → 0.1 | -0.1 → -0.1 | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end → **noisy line, off the line, thin flap** |
| eye | Field | 2.4 → 16.6 | 5.5 → 20.1 | 243 → 138 | 123 → 0 | 57 → 85 | 506 → 200 | 3 → 4 | 0.13 → 0.07 | 0.16 → 0.17 | 1.3 → 1.7 | 0.0 → 0.0 | -0.6 → -1.5 | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end → **noisy line, thin flap** |
| larynx_large | Loft | - | - | - | - | - | - | - | - | - | - | - | - | not measured: 1 piece(s) → not measured: 1 piece(s) |
| larynx_large | Field | 3.1 → 20.3 | 9.2 → 33.7 | 1815 → 1329 | 894 → 444 | 793 → 835 | 4192 → 2910 | 4 → 4 | 0.17 → 0.12 | 0.32 → 0.30 | 6.4 → 6.4 | 0.9 → 0.6 | 1.7 → -1.7 | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line, curved face → **noisy line, off the line, rough, thin flap, knife edge, thin end, curved line** |
| larynx_small | Loft | 3.1 → 17.5 | 9.0 → 21.8 | 412 → 308 | 225 → 96 | 160 → 179 | 701 → 474 | 3 → 5 | 0.14 → 0.12 | 0.21 → 0.22 | 6.9 → 7.0 | 0.0 → 0.0 | -1.8 → -0.1 | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line → **noisy line, off the line, rough, thin flap, knife edge, curved line** |
| larynx_small | Field | 3.0 → 18.5 | 7.8 → 22.7 | 392 → 409 | 131 → 10 | 249 → 287 | 1154 → 902 | 6 → 5 | 0.17 → 0.12 | 0.28 → 0.26 | 2.9 → 3.1 | 1.7 → 1.7 | -1.6 → -2.0 | thin for its size, narrow land, noisy line, rough, thin flap, knife edge, thin end, curved line → **noisy line, off the line, rough, thin flap, knife edge, curved line** |
| nose | Loft | 1.9 → 15.8 | 2.5 → 16.5 | 20 → 7 | 20 → 0 | 0 → 6 | 72 → 7 | 0 → 0 | 0.07 → 0.04 | 0.05 → 0.05 | 0.3 → 0.5 | 0.1 → 0.1 | -0.9 → -0.4 | thin for its size, narrow land, would tip, noisy line, knife edge, thin end → **noisy line** |
| nose | Field | 2.0 → 16.0 | 2.6 → 16.7 | 45 → 6 | 43 → 0 | 2 → 6 | 112 → 14 | 0 → 0 | 0.11 → 0.06 | 0.15 → 0.14 | 0.6 → 0.7 | 0.0 → 0.0 | -1.1 → -1.7 | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end → **noisy line** |
| scalp | Loft | 2.9 → 18.9 | 6.4 → 22.7 | 1409 → 1342 | 264 → 163 | 1145 → 1179 | 2099 → 1763 | 28 → 50 | 0.03 → 0.04 | 0.11 → 0.10 | 2.4 → 2.4 | 0.1 → 0.1 | -4.2 → -1.9 | thin for its size, narrow land, sharp lip, thin flap, knife edge, thin end, curved line → **sharp lip, thin flap, knife edge, thin end, curved line** |
| scalp | Field | 2.8 → 18.4 | 6.5 → 22.1 | 750 → 686 | 197 → 0 | 552 → 686 | 1494 → 1164 | 1 → 1 | 0.12 → 0.07 | 0.15 → 0.17 | 1.4 → 1.5 | 1.3 → 1.3 | -4.3 → -3.7 | thin for its size, narrow land, rough, thin flap, hole, knife edge, thin end, curved line → **thin flap, curved line** |
| test_bolus_standard | Loft | 3.1 → 18.3 | 9.1 → 24.1 | 93 → 20 | 84 → 0 | 8 → 7 | 276 → 24 | 0 → 0 | 0.03 → 0.03 | 0.03 → 0.03 | 0.2 → 0.3 | 0.1 → 0.1 | -0.8 → -0.4 | thin for its size, narrow land, would tip, thin flap, knife edge, thin end → **would tip** |
| test_bolus_standard | Field | 3.2 → 18.3 | 9.1 → 24.1 | 75 → 8 | 65 → 0 | 9 → 8 | 268 → 22 | 1 → 0 | 0.04 → 0.03 | 0.10 → 0.12 | 0.4 → 0.4 | 0.2 → 0.3 | -1.2 → -1.2 | thin for its size, narrow land, would tip, thin flap, knife edge, thin end → **would tip** |

## What the pictures show

Open `<body>-halves.jpg`. Height field unless the loft is named; pairs are upper half / lower half.

- **nose, ear, eye, test_bolus_standard.** Clean. A broad even land (p10 16.0 to 18.3 mm), no colour on
  the outer edges (nothing under 60°), halves that are blocks edge on (thin end 0.86 to 1.22 of the
  wall, ear's lower half the least). What is left is what the line brings: ear's notch and steps, a red
  wedge on eye where the line turns a corner the cut does not follow (62 mm² under 1 mm on the upper
  half) and a red strip beside a channel on its lower half. nose's upper half is no longer a cap: it
  tips at 14° where it tipped at 3°. test_bolus_standard's upper half still tips at 9°.
- **scalp.** The height field's outside is clean (nothing under 60°; thin end 0.95 / 0.82). The red rim
  round the cavity of the upper half is as it was (686 mm² under 1 mm against the cavity). The loft
  still has orange on three outer edges of its upper half (116 mm under 60°) and that half runs thin at
  the base (0.13 of the wall): the loft's pull leans 14° on this body and the height field's 4°.
- **larynx_small.** The toothed line and the stepped web are as they were. Orange at the two top
  corners of the upper half (25 mm under 60°). Thin ends 1.22 / 0.93.
- **chin.** The land is broad and plain grey now, and the split is still not sound. The top corners of
  the upper half are yellow and red and the foot of the lower half is orange (under 60° along 54 /
  59 mm, under 45° 23 / 0). Edge on, each half still ends in a point: thin end 0.01 / 0.00 of a 16.4 mm
  wall. A red ring hugs the cavity of the lower half (739 mm² under 1 mm against the cavity). The loft is
  worse: yellow along the whole foot of its lower half (157 mm under 60°, 76 under 45°), and its lip is
  under 30° along 48% of the cavity edge where it was 18%.
- **larynx_large.** The loft's tiles are empty (one piece). The field's line is as ragged as it was and
  the knot is still there (edge as cut 6.4 mm off the traced line). Orange along both outer ends (79 /
  140 mm under 60°); thin end 0.10 / 0.08.
- **Channels.** Where a channel crosses a mating face it now runs on to the top of the mould. Where
  the face runs beside one, and not across it, there is a red and orange strip along the channel:
  eye's lower half (54 mm² under 1 mm against a channel on the height field, 26 on the loft),
  larynx_small (112, loft 33), larynx_large (42), ear's loft (16), test_bolus_standard's loft (14).

## What it says

**What the wall accounts for.** Narrow land on every body. The skin behind the mating face: under 1 mm
against the outer wall goes to nothing on five bodies, to 10 mm² on larynx_small, and falls from 1449
to 318 mm² on chin and from 894 to 444 on larynx_large. Nearly all of the thin places the uncut mould had. The windows through chin's and scalp's
mating faces. Halves that tip: only test_bolus_standard's upper half still does. And, on the six bodies
whose pull is within 4° of square, every knife edge but 25 mm on larynx_small, and every thin end.

**What it leaves.** On the height field:

| body | pull off square ° | edges under 60°, upper / lower, mm | thin end, upper / lower, of the wall | both targets met |
|---|---|---|---|---|
| chin | 26 | 54 / 59 | 0.01 / 0.00 | no |
| ear | 3 | 0 / 0 | 1.04 / 0.86 | yes |
| eye | 0 | 0 / 0 | 1.00 / 1.13 | yes |
| larynx_large | 22 | 79 / 140 | 0.10 / 0.08 | no |
| larynx_small | 4 | 25 / 0 | 1.22 / 0.93 | thin end yes, edges no |
| nose | 3 | 0 / 0 | 0.98 / 1.22 | yes |
| scalp | 4 | 0 / 0 | 0.95 / 0.82 | yes |
| test_bolus_standard | 1 | 0 / 0 | 1.02 / 1.08 | yes |

The targets are edges under 60° near zero and a thin end of at least about 0.8 of the wall. The two
bodies that fail both are the two whose halves pull apart at a lean to the way the mould was carried
up, and the wall does nothing for them: a thicker wall is more of the same slant. Also left as they
were: the feather lip along the line (under 1 mm against the cavity is the same or a little more on
every body that had it), the thin skin beside a channel, the line's noise, the line's knot on
larynx_large, the curve of the split. The
faces read a little smoother (p99 0.03 to 0.12 mm against 0.04 to 0.17), probably the same roughness
round the line spread over more face.

**The loft at this wall.** Where the two meshes differ the height field is the better: scalp (thin
end 0.13 against 0.95, 116 mm under 60° against none) and chin (157 mm under 60° on the lower half
against 59; lip under 30° along 48% of the cavity edge against 24%).

**For the mould step.** One thing this run shows that is not about the split: the decided walls,
15.8 to 18.4 mm, are above the 15.0 mm at which the app's wall slider stops.

## Kept

Kept, as the baseline at the decided wall. Nothing in the product was changed.
