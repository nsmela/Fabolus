# q-01: quality baseline, on the moulds as the fixtures hold them (wall 2, base 2, top 2 mm)

## Idea

Attempt 10 passes its gates on fifteen of sixteen splits, and the moulds it makes were turned down on
sight: a ragged parting line and split, a split that bends, and walls too slight for the size of the
mould, so slight that a half made that way would not stand up. The thinness meant is the mould's wall
taken against the size of the mould, not a figure in millimetres. No gate measures any of it. This
attempt changes no product code. It gives the scorecard the measures and the pictures that show those
faults, and records where attempt 10's recipe stands on them.

Every fixture holds a mould built with a wall, base and top of 2 mm. This attempt scores those moulds
as saved. Four records go with it:

- `q-02-wall-ladder` and `q-03-wall-ladder-taller`: three bodies at a row of walls, for picking a wall by eye.
- `q-04-wall-15mm-plus-1p5pct`: this baseline again at the wall decided from those picks, 15 mm and
  1.5% of the body's longest side (15.8 to 18.4 mm on the eight bodies).
- `q-05-wall-2-2-proof`: the moulds built again from the fixtures' own histories at their own 2 mm,
  which is what tells a change the wall made from a change the rebuild made.

## What changed

Diagnostics only, under `tests/Fabolus.Core.Tests/Diagnostics/` and `docs/split-mould/tools/`. The
bodies of the scorecard's two recipes are untouched.

- `PartingScorecardQuality.cs`: the measures, on the finished halves of the loft and the height field.
- `PartingScorecardStandUp.cs`: how thick each half is for its size and whether it would stand, and the
  `<body>-standing` sheet.
- `PartingScorecardExit.cs`: knife edges, where the mating face runs out of the mould.
- `PartingScorecardThinEnd.cs`: how thick each half is along the pull where it is thinnest.
- `PartingScorecardHalves.cs`: `<body>-halves` (each half alone from its mating side under a raking
  light, with the line, the thin parts, the knife edges and the thin end drawn on, then the same half
  across its thickness) and `<body>-halves-detail` (roughness map and close-ups of each half's worst places).
- `PartingScorecardWall.cs`: `FABOLUS_SCORECARD_WALL` builds each mould again at another wall before
  anything is measured: `"5%"` (a share of the body's longest side), `"1.5%+15"` (a share and
  millimetres), `"2,2"` (wall and base in millimetres), unset or `saved` for the mould as saved. At
  offsets other than the saved ones the fixture's air channels are carried up to end 2 mm above the
  new top, as the app's mould view does (`mould.channels`); at the saved offsets nothing is changed. A
  rebuilt mould is laid against the saved one under `mould.againstSaved` in the body's file.
- `PartingScorecardLadder.cs`: the wall ladder (q-02, q-03).
- `PartingScorecardReplay.cs`: which step of a fixture's history its saved mould and a replay part at (q-05).
- `PartingScorecard.cs`: calls into the above, and `pieces.specks` in each body's file (the size and
  place of every speck a cut leaves).
- `PartingScorecardReportQuality.cs`: the Quality section of `scorecard.md`, the quality verdict beside
  the gates, the quality rows of `scorecard-delta.md`.
- `Raster.cs`, `MeshRasterizer.cs`: a second line under a tile for a note too long for one, and the
  drawing the new sheets need.
- `record-attempt.sh --wall`, `wall-ladder.sh`, `rewrite-summary.sh` (the report again from the body
  files, when only the report changed), `three-gates.py` (the gates of several runs side by side).

The measures, in short; the definitions are printed in `scorecard.md` under Quality:

- **land**: from each millimetre of the traced line, across the mating face to the mould's outer wall,
  in millimetres and as a share of the mould's longest side.
- **for its size**: the thinnest section of each half as a share of the half's longest side; the tilt
  at which a half stood on a flat end of the mould falls over.
- **thin end**: how thick each half is, measured along the pull, where it is thinnest: at each flat end
  of the mould and along the side wall between them, in millimetres and as a multiple of the wall.
  Zero when the half does not reach that end at all. The mould's own wall behind the cavity is kept apart.
- **knife edge**: the angle of each half's edge along the curve where the mating face leaves the
  mould; the length of that curve under 60°, under 45° and under 30°.
- **line noise**: the traced line against itself low-passed over about 10 mm, turns sharper than 20
  degrees per 100 mm, turning undone within 10 mm (zigzag); the same for the edge as cut, and how far
  that edge is from the traced line.
- **roughness**: each sample of mating face against a smooth surface fitted to its neighbours within 3.75 mm.
- **thin parts**: under 1 mm and under 2 mm, split into what the uncut mould already had and what the
  cut made, and the latter by what it is thin against (cavity, outer wall, channel, more mating face);
  holes through the mating face.
- **curving**: how far the line lies from its best plane, and how far the face goes beyond that.

The existing sections are the same as attempt 10's: of the 520 cells of the Gates table none differs
(only Timing does, being a clock). The eight bodies with all five sweeps took 14 min 14 s; the measures
themselves take about 20 s of that (the table of costs is under Quality).

## The bodies

| body | mould wall / base / top mm | line length mm | wobble RMS mm | sharp turns per 100 mm | zigzag ° per 100 mm | line off flat RMS mm | mould alone: under 1 mm / under 2 mm, mm² | channel wall mm² |
|---|---|---|---|---|---|---|---|---|
| chin | 2 / 2 / 2 | 292 | 0.247 | 5.1 | 151 | 8.7 | 4 / 820 | 386 |
| ear | 2 / 2 / 2 | 260 | 0.254 | 6.5 | 310 | 1.8 | 0 / 585 | 179 |
| eye | 2 / 2 / 2 | 175 | 0.302 | 7.4 | 196 | 3.6 | 142 / 639 | 762 |
| larynx_large | 2 / 2 / 2 | 972 | 0.303 | 7.7 | 289 | 21.4 | 0 / 345 | 4023 |
| larynx_small | 2 / 2 / 2 | 499 | 0.318 | 10.2 | 338 | 12.2 | 1 / 392 | 682 |
| nose | 2 / 2 / 2 | 170 | 0.247 | 7.1 | 171 | 4.1 | 18 / 715 | 335 |
| scalp | 2 / 2 / 2 | 500 | 0.116 | 0.8 | 41 | 17.1 | 1 / 2616 | 1060 |
| test_bolus_standard | 2 / 2 / 2 | 414 | 0.184 | 4.1 | 212 | 3.8 | 0 / 940 | 503 |

The line is the same for both parting meshes. The split, as the first measures saw it:

| body | sweep | verdict | land p10 / median mm | % of line with land under 2 mm | under 1 mm made by the cut mm² (against cavity / outer wall / channel / mating face) | largest thin patch mm² (median mm) | lip under 30° % of edge | face p99 / roughest patch mm | as cut: wobble RMS mm / off traced max mm | overshoot mm | face − line off flat RMS mm | face bend ° per 10 mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line | 2.8 / 4.9 | 1 | 1591 (696 / 895 / 0 / 0) | 644 (0.49) | 18 | 0.10 / 0.17 | 0.28 / 2.9 | 0.1 | -1.6 | 11.1 |
| chin | Field | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, hole, knife edge, thin end, curved line | 3.4 / 5.7 | 0 | 2084 (635 / 1449 / 0 / 0) | 808 (0.39) | 26 | 0.15 / 0.17 | 0.26 / 2.1 | 1.7 | -0.6 | 13.7 |
| ear | Loft | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end | 2.1 / 4.4 | 7 | 89 (4 / 85 / 0 / 0) | 78 (0.47) | 0 | 0.09 / 0.11 | 0.27 / 0.5 | 0.1 | 0.2 | 3.0 |
| ear | Field | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end | 2.2 / 4.4 | 6 | 93 (1 / 92 / 0 / 0) | 85 (0.36) | 0 | 0.10 / 0.16 | 0.27 / 0.5 | 0.5 | 0.1 | 3.6 |
| eye | Loft | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end | 2.4 / 5.3 | 5 | 216 (89 / 122 / 5 / 0) | 64 (0.50) | 6 | 0.11 / 0.10 | 0.35 / 2.3 | 0.1 | -0.1 | 13.8 |
| eye | Field | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end | 2.4 / 5.5 | 5 | 243 (57 / 123 / 62 / 0) | 65 (0.66) | 3 | 0.13 / 0.16 | 0.32 / 1.3 | 0.0 | -0.6 | 14.3 |
| larynx_large | Loft | not measured: 1 piece(s) | - | - | - | - | - | - | - | - | - | - |
| larynx_large | Field | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line, curved face | 3.1 / 9.2 | 0 | 1815 (793 / 894 / 118 / 8) | 579 (0.35) | 4 | 0.17 / 0.32 | 0.34 / 6.4 | 0.9 | 1.7 | 17.2 |
| larynx_small | Loft | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line | 3.1 / 9.0 | 0 | 412 (160 / 225 / 28 / 0) | 153 (0.50) | 3 | 0.14 / 0.21 | 0.30 / 6.9 | 0.0 | -1.8 | 11.7 |
| larynx_small | Field | thin for its size, narrow land, noisy line, rough, thin flap, knife edge, thin end, curved line | 3.0 / 7.8 | 0 | 392 (249 / 131 / 12 / 0) | 120 (0.35) | 6 | 0.17 / 0.28 | 0.30 / 2.9 | 1.7 | -1.6 | 13.5 |
| nose | Loft | thin for its size, narrow land, would tip, noisy line, knife edge, thin end | 1.9 / 2.5 | 24 | 20 (0 / 20 / 0 / 0) | 11 (0.48) | 0 | 0.07 / 0.05 | 0.24 / 0.3 | 0.1 | -0.9 | 12.8 |
| nose | Field | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end | 2.0 / 2.6 | 8 | 45 (2 / 43 / 0 / 0) | 14 (0.65) | 0 | 0.11 / 0.15 | 0.24 / 0.6 | 0.0 | -1.1 | 13.5 |
| scalp | Loft | thin for its size, narrow land, sharp lip, thin flap, knife edge, thin end, curved line | 2.9 / 6.4 | 0 | 1409 (1145 / 264 / 0 / 0) | 711 (0.21) | 28 | 0.03 / 0.11 | 0.16 / 2.4 | 0.1 | -4.2 | 5.3 |
| scalp | Field | thin for its size, narrow land, rough, thin flap, hole, knife edge, thin end, curved line | 2.8 / 6.5 | 0 | 750 (552 / 197 / 0 / 0) | 444 (0.18) | 1 | 0.12 / 0.15 | 0.13 / 1.4 | 1.3 | -4.3 | 8.5 |
| test_bolus_standard | Loft | thin for its size, narrow land, would tip, thin flap, knife edge, thin end | 3.1 / 9.1 | 1 | 93 (8 / 84 / 1 / 0) | 32 (0.51) | 0 | 0.03 / 0.03 | 0.16 / 0.2 | 0.1 | -0.8 | 5.4 |
| test_bolus_standard | Field | thin for its size, narrow land, would tip, thin flap, knife edge, thin end | 3.2 / 9.1 | 1 | 75 (9 / 65 / 0 / 0) | 47 (0.40) | 1 | 0.04 / 0.10 | 0.16 / 0.4 | 0.2 | -1.2 | 4.2 |

Land and lip are the worse of the two halves; thin areas are the two halves added.

The halves as objects: how thick for their size, how they end, whether they would stand:

| body | sweep | wall mm (% of the mould) | mould mm | pull off square ° | square would leave | thin end, of the wall (mm), upper / lower | where | face lean there ° | at the top / at the base / between, of the wall: upper; lower | mould wall behind the cavity, of the wall | knife edge: sharpest °, upper / lower | under 60° mm | under 45° mm | longest stretch under 60° mm | thinnest section % of the half (mm) | land p10 mm (% of the mould) | tips at ° | verdict |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | 2 (2.1) | 95 × 37 × 76 | 31 | 0.39 | 0.00 (0.0) / 0.00 (0.0) | at the top / at the base | 12 / 50 | 0.00 / 2.85 / 0.00; 2.82 / 0.00 / 0.00 | 0.82 / 0.67 | 13 / 31 | 136 / 92 | 110 / 39 | 121 / 50 | 1.1 (1.0) / 1.3 (1.2) | 2.8 (3.0) | 27 / 34 | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line |
| chin | Field | 2 (2.1) | 95 × 37 × 76 | 26 | 0.51 | 0.00 (0.0) / 0.00 (0.0) | at the top / at the base | 15 / 50 | 0.00 / 4.80 / 0.00; 3.02 / 0.00 / 0.00 | 0.91 / 0.70 | 12 / 1 | 174 / 106 | 140 / 74 | 147 / 77 | 0.8 (0.8) / 0.9 (0.9) | 3.4 (3.6) | 27 / 34 | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, hole, knife edge, thin end, curved line |
| ear | Loft | 2 (2.4) | 20 × 77 × 84 | 3 | 0.95 | 0.67 (1.3) / 0.00 (0.0) | between the ends / at the top | -6 / 2 | 2.36 / 1.04 / 0.67; 0.00 / 1.40 / 0.00 | 0.90 / 0.90 | 55 / 29 | 4 / 45 | 0 / 34 | 4 / 45 | 2.9 (2.4) / 2.4 (2.0) | 2.1 (2.6) | 7 / 8 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end |
| ear | Field | 2 (2.4) | 20 × 77 × 84 | 3 | 0.95 | 0.86 (1.7) / 0.00 (0.0) | between the ends / at the top | -3 / 2 | 2.49 / 1.09 / 0.86; 0.00 / 1.52 / 0.00 | 0.90 / 0.90 | 60 / 30 | 2 / 44 | 0 / 42 | 2 / 44 | 2.9 (2.4) / 2.4 (2.0) | 2.2 (2.6) | 7 / 8 | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end |
| eye | Loft | 2 (3.2) | 50 × 21 × 62 | 0 | 0.99 | 0.00 (0.0) / 0.00 (0.0) | at the top / between the ends | -3 / 15 | 0.00 / 0.88 / 0.01; 0.43 / 2.48 / 0.00 | 0.83 / 0.91 | 38 / 39 | 25 / 35 | 12 / 9 | 19 / 35 | 2.7 (1.7) / 3.1 (1.9) | 2.4 (3.8) | 10 / 9 | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end |
| eye | Field | 2 (3.2) | 50 × 21 × 62 | 0 | 0.99 | 0.00 (0.0) / 0.17 (0.3) | at the top / between the ends | -5 / -1 | 0.00 / 1.08 / 0.00; 1.96 / 3.09 / 0.17 | 0.83 / 0.91 | 21 / 41 | 20 / 17 | 10 / 11 | 19 / 17 | 2.0 (1.3) / 3.1 (1.9) | 2.4 (3.8) | 6 / 9 | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end |
| larynx_large | Loft | 2 | - | - | - | - | - | - | - | - | - | - | - | - | - | - | - | not measured: 1 piece(s) |
| larynx_large | Field | 2 (0.9) | 233 × 84 × 114 | 22 | 0.60 | 0.00 (0.0) / 0.00 (0.0) | at the top / at the base | 12 / 30 | 0.00 / 8.90 / 0.00; 8.53 / 0.00 / 0.00 | 0.97 / 0.95 | 20 / 19 | 99 / 173 | 53 / 124 | 76 / 44 | 1.0 (2.3) / 1.3 (3.1) | 3.1 (1.3) | 35 / 33 | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line, curved face |
| larynx_small | Loft | 2 (2.1) | 86 × 62 × 95 | 2 | 0.97 | 0.00 (0.0) / 0.00 (0.0) | at the top / between the ends | 4 / -11 | 0.00 / 0.00 / 0.00; 4.50 / 5.32 / 0.00 | 0.86 / 0.76 | 52 / 17 | 48 / 34 | 0 / 29 | 14 / 34 | 2.7 (2.6) / 2.5 (2.4) | 3.1 (3.2) | 17 / 23 | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line |
| larynx_small | Field | 2 (2.1) | 86 × 62 × 95 | 4 | 0.93 | 0.00 (0.0) / 0.32 (0.6) | at the top / between the ends | 5 / 2 | 0.00 / 0.00 / 0.00; 5.11 / 5.00 / 0.32 | 0.86 / 0.67 | 49 / 20 | 36 / 32 | 0 / 22 | 12 / 18 | 2.4 (2.2) / 2.4 (2.3) | 3.0 (3.1) | 17 / 23 | thin for its size, narrow land, noisy line, rough, thin flap, knife edge, thin end, curved line |
| nose | Loft | 2 (3.6) | 45 × 37 × 56 | 3 | 0.95 | 0.16 (0.3) / 1.20 (2.4) | at the top / between the ends | 4 / -4 | 0.16 / 1.40 / 0.19; 6.70 / 4.95 / 1.20 | 0.88 / 0.87 | 42 / 73 | 14 / 0 | 4 / 0 | 6 / 0 | 3.7 (2.1) / 3.4 (1.9) | 1.9 (3.4) | 2 / 26 | thin for its size, narrow land, would tip, noisy line, knife edge, thin end |
| nose | Field | 2 (3.6) | 45 × 37 × 56 | 3 | 0.95 | 0.53 (1.1) / 1.22 (2.4) | at the top / between the ends | 4 / -1 | 0.53 / 1.51 / 0.56; 6.36 / 4.83 / 1.22 | 0.88 / 0.87 | 44 / 49 | 11 / 11 | 2 / 0 | 4 / 6 | 3.8 (2.2) / 3.4 (1.9) | 2.0 (3.6) | 3 / 26 | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end |
| scalp | Loft | 2 (1.3) | 155 × 82 × 124 | 14 | 0.76 | 0.00 (0.0) / 0.71 (1.4) | at the top / between the ends | -4 / -23 | 0.00 / 0.00 / 0.00; 0.79 / 5.33 / 0.71 | 0.97 / 0.79 | 48 / 53 | 126 / 11 | 0 / 0 | 46 / 5 | 1.3 (2.0) / 2.2 (3.3) | 2.9 (1.9) | 20 / 14 | thin for its size, narrow land, sharp lip, thin flap, knife edge, thin end, curved line |
| scalp | Field | 2 (1.3) | 155 × 82 × 124 | 4 | 0.93 | 0.00 (0.0) / 0.60 (1.2) | at the top / between the ends | -2 / 13 | 0.00 / 0.00 / 0.00; 0.68 / 4.88 / 0.60 | 0.97 / 0.77 | 45 / 9 | 96 / 25 | 0 / 17 | 28 / 10 | 1.3 (2.0) / 2.1 (3.3) | 2.8 (1.8) | 20 / 14 | thin for its size, narrow land, rough, thin flap, hole, knife edge, thin end, curved line |
| test_bolus_standard | Loft | 2 (1.4) | 132 × 50 × 139 | 1 | 0.99 | 0.08 (0.2) / 0.00 (0.0) | between the ends / at the base | 2 / - | 3.42 / 3.86 / 0.08; 0.51 / 0.00 / 0.00 | 0.72 / 0.93 | 36 / 46 | 9 / 39 | 6 / 0 | 9 / 21 | 2.0 (2.7) / 1.6 (2.2) | 3.1 (2.3) | 4 / 16 | thin for its size, narrow land, would tip, thin flap, knife edge, thin end |
| test_bolus_standard | Field | 2 (1.4) | 132 × 50 × 139 | 1 | 0.99 | 0.46 (0.9) / 0.00 (0.0) | between the ends / at the base | -1 / - | 3.44 / 3.92 / 0.46; 0.53 / 0.00 / 0.00 | 0.71 / 0.93 | 57 / 44 | 5 / 29 | 0 / 11 | 5 / 29 | 2.0 (2.7) / 1.6 (2.2) | 3.2 (2.3) | 3 / 15 | thin for its size, narrow land, would tip, thin flap, knife edge, thin end |

"Pull off square" is how far the pull leans from square to the way the mould was carried up. "Square
would leave" is what a mating face that stayed square to the pull would leave of the wall at a flat
end if the line lay one wall below that end: one less the tangent of that lean. A face that ran
parallel to the way the mould was carried up would leave the whole wall.

## The gates, three ways

As saved; built again from the fixture's own history at its own 2 mm; built again at the decided wall
(loft and height field only, see q-04). `python docs/split-mould/tools/three-gates.py` with the three
folders writes this table.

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

The quality verdict beside them, under the thresholds proposed below, is the last column of the two
tables above: no split is clean as saved, and every one carries "thin for its size", "narrow land",
"knife edge" and "thin end".

## What the pictures show, body by body, and the number that shows it

Open `<body>-halves.jpg` first, then `<body>-standing.jpg`; `<body>-halves-detail.jpg` has the close-ups
the boxes point at. Height field unless the loft is named; pairs are upper half / lower half.

- **chin.** The ribbon of mating face round the cavity is tinted on both halves, most of it red: there
  is almost no land a millimetre thick (under 1 mm made by the cut 954 + 1130 mm²; land p10 3.4 mm). A
  yellow line runs the whole outer edge of the upper half and along the foot of the lower: knife edges,
  under 60° along 174 / 106 mm of the curve where the face leaves the mould, under 45° along 140 / 74.
  Edge on, the upper half comes to a point at the top and the lower trails off to a point at the base:
  thin end 0 / 0 of the wall. A window through the mating face a millimetre from the cavity (hole,
  perimeter 9 to 11 mm). The line lies 8.7 mm from flat and the split is a bowl.
- **larynx_large.** The loft's tiles are empty: its cut leaves the mould in one piece. The field: a
  ragged edge on every stretch of line and a knot where the traced line runs up a narrow fin and back
  (roughest patch 0.32 mm over 2 mm, edge as cut 6.4 mm from the traced line, both in that fin), a deep
  valley in the web between the two arms, yellow on the outer edges at both ends (under 60° along
  99 / 173 mm, under 45° 53 / 124), and both halves run out to nothing at an end (thin end 0 / 0). Edge
  on, the line wanders across the whole thickness of the mould (21 mm from flat).
- **scalp.** Upper half: a red rim all the way round the cavity, a feather lip (552 mm² under 1 mm
  against the cavity; 1145 on the loft, where the lip is under 30° along 28% of the edge), and orange
  on three of its four outer edges (under 60° along 96 mm; 126 on the loft). A row of small teeth along
  the whole line on the lower half that the loft has not (face p99 0.12 against 0.03 mm). A pinhole at
  the lower corner (hole, perimeter 0.3 mm). The line is the cleanest of the eight (wobble 0.12 mm) and
  lies 17 mm from flat.
- **larynx_small.** The line is the wobbliest of the eight (0.32 mm, 10.2 sharp turns per 100 mm) and
  the field's edge follows every tooth of it; its web across the body's hole is stepped (p99 0.17,
  roughest patch 0.28). Loft, lower half: an opening through that web with a yellow ring round it,
  where the loft's sheet comes out through the mould's end. It is not counted as a hole, being bounded
  by the outer wall and not by mating face; what flags it is the ring (edge of 17°, under 30° along
  18 mm) and the skin round it (153 mm² at a median of 0.50 mm).
- **eye.** A red wedge beside the line at the lower right of the upper half, where the line turns a
  corner the cut does not follow (65 mm² at 0.66 mm). The top left corner of the upper half and the top
  edge of the lower are red and yellow: the wall behind the mating face is a skin there (thin end 0 /
  0.17 of the wall, under 60° along 20 / 17 mm). Part of the tint is blue: the mould alone is under 1 mm
  over 142 mm², the only body where that is more than a trace. The field's face is visibly stepped
  (p99 0.13). On the standing sheet both halves are slabs that tip at 6° and 9°.
- **ear.** Flat and clean faces; the fault is the line, a run of short straight pieces with steps
  between them and a notch at the top (zigzag 310° per 100 mm, 6.5 sharp turns per 100 mm). A red and
  yellow strip along the top edge of the lower half (under 45° along 42 mm; thin end 0 at the top).
  The mould is 20 mm thick and 84 tall, and its halves tip at 7° and 8°.
- **nose.** The narrowest land of the eight: a rim round the cavity barely wider than the line is
  thick in the picture (median 2.6 mm). A red strip at the top left corner of the upper half (thin end
  0.53 of the wall). The upper half is a shallow cap that tips at 3° (2° on the loft): on the standing
  sheet its footprint is 10 mm wide under a height of 56.
- **test_bolus_standard.** The cleanest: smooth faces (p99 0.04 mm), small wiggles in the line. Orange
  along the top and one side of the lower half (under 60° along 29 mm; thin end 0 at the base). The
  upper half is a wide thin slab that tips at 3°.

## The defects, ranked by how bad they look

Where each comes from is one of: the **mould** itself (before any split), the **line** (where it was
traced and how clean it is), the **surface** (the parting mesh built on the line), the **cut** (what
the boolean makes of the surface). Where q-04 settles whether the mould's wall accounts for a defect,
the figure at the decided wall is given after an arrow.

1. **The wall is far too thin for the mould.** Every body, every half. *Number:* the wall is 0.9% of
   the mould's longest side on larynx_large and 3.6% on nose; a tenth of the line has under 1.9 to
   3.4 mm of land; the thinnest section of a half is 0.8 to 3.8% of its longest side; the less steady half
   tips at 2 to 10° on ear, eye, nose and test_bolus_standard. *From:* the mould. Walls picked by eye off the
   ladders were 18.4 mm on larynx_large, 14.9 on chin and 15.7 on nose, with 11.5, 11.2 and 10.5 mm
   turned down as still too thin, so the wall decided on is 15 mm and 1.5% of the body's longest side.
   At that wall the land is 15.8 to 20.3 mm, the height field's thinnest section 9 to 19% of the half on
   six bodies (3 to 5.8% on chin and larynx_large, which is 2), and no half tips under 9°. *For the
   mould step:* the app's wall slider stops at 15.0 mm (it starts at 2.5 mm on a 5 mm base), and the
   decided rule gives 15.8 to 18.4 mm on these bodies, so none of the walls that were picked can be
   set in the app today. Nothing was changed there.
2. **Halves that run out to a point.** chin and larynx_large on both meshes, scalp on the loft.
   *Number:* thin end, of the wall: chin 0 / 0 → 0.01 / 0.00 (0.2 and 0.0 mm of a 16.4 mm wall),
   larynx_large 0 / 0 → 0.10 / 0.08, scalp's loft upper half 0 → 0.13. *From:* the surface, on a mould
   whose pull leans. These are the bodies whose halves pull apart at a lean to the way the mould was
   carried up: 26° on chin, 22° on larynx_large, 14° on scalp's loft. The six height fields whose pull
   is within 4° of square have thin ends of 0.82 to 1.22 of the wall at the decided wall. A face square
   to the pull would on paper leave 0.51 of the wall on chin and 0.60 on larynx_large, and one parallel
   to the way the mould was carried up would leave all of it. The height field is close to neither: it
   comes to a point. Where chin's upper half is thinnest the face leans 24° and the pull 26°, so the
   face is already square to the pull there and still leaves nothing. The likely reason, read off the
   edge-on tile and not measured: the line there is far more than a wall below that end, and a face at
   that lean reaches the side wall before it reaches the top. The lower halves lean further than the
   pull (41° on chin, 26° on larynx_large). The one half that agrees
   with the paper is scalp's lower on the loft: 0.77 where the paper says 0.76. No half of the two
   leaning bodies turns toward the way the mould was carried up before it gets to a flat end, which is
   what would keep the wall.
3. **The cut leaves crumbs, and a split with a crumb is refused.** larynx_large and larynx_small, on
   any mould built again from its history. *Number:* the gates above; `pieces.specks` in the body's
   file. On the height field at 2 mm: one crumb of 0.10 mm³ on larynx_large (a box of about 0.8 × 0.7 × 1.0 mm),
   two on larynx_small of 0.02 mm³ and under 0.001; on larynx_small's loft six, of which the clearing
   pass leaves one or two. *From:* the cut. Saved and rebuilt moulds are each one part, so the crumbs
   are not bits of the mould. Each crumb is in one place whatever the parting mesh and whatever the
   wall: larynx_large's at x -96.1, y 31.9, z -6.5 on four of the five meshes and at both walls,
   larynx_small's at 33.9, -25.0, -19.2 on four meshes with two more of the height field's own beside
   it (the table is in q-05). So they are made at the cavity or a channel and not at the outer wall.
   The height-field path has no clearing pass, so one crumb refuses it. It happens at 2 mm and at the
   decided wall alike, and on the saved moulds the height field leaves no crumb on any body, so it is
   the rebuild that brings it out and not the wall (see 15). Nothing of it shows in a picture; it
   ranks here because a refused split is no mould at all.
4. **Knife edges where the mating face leaves the mould.** Every body as saved. *Number:* length of
   that curve under 60°, upper / lower: chin 174 / 106 mm → 54 / 59, larynx_large 99 / 173 → 79 / 140,
   scalp 96 / 25 → 0 / 0 (loft 126 / 11 → 116 / 0), larynx_small 36 / 32 → 25 / 0, ear 2 / 44, eye
   20 / 17, nose 11 / 11 and test_bolus_standard 5 / 29 → 0 / 0. Under 45°: chin 140 / 74 → 23 / 0,
   larynx_large 53 / 124 → 0 / 18. *From:* the surface, and at 2 mm the mould. A wall of 2 mm gives the
   face no room to come square before it is out; at the decided wall the edges are gone from every body
   whose pull is square and stay on the two whose pull leans, where they are the edges of the points in 2.
5. **A feather lip along the parting line.** scalp's upper half all the way round, chin's lower half,
   larynx_large, larynx_small, eye. *Number:* under 1 mm made by the cut, against the cavity: scalp
   552 mm² (loft 1145) → 686 (1179), chin 635 (696) → 739 (752), larynx_large 793 → 835, larynx_small
   249 (160) → 287 (179), eye 57 (89) → 85 (95); lip under 30° along 28% of the edge on scalp's loft and
   26% on chin's field. *From:* the line and the surface. The line sits where the body's skin leaves it
   at a shallow angle to the parting surface, so one half gets a square shoulder and the other a blade.
   The wall does nothing for it, as the figures after the arrows show.
6. **A toothy parting line.** Every body but scalp. *Number:* wobble 0.18 to 0.32 mm RMS against
   scalp's 0.12, 4 to 10 sharp turns per 100 mm against 0.8, zigzag 150 to 340° per 100 mm against 41;
   the edge as cut carries it. Worst to look at on ear and the two larynxes. *From:* the line, as
   traced. Scalp shows the same tracer can give a clean one. Unchanged by the wall.
7. **larynx_large's line has a knot, and on the loft the mould does not come apart.** *Number:* the
   gates (one piece at every wall); edge as cut 6.4 mm off the traced line; roughest patch 0.32 mm.
   *From:* the line. It runs up a fin a few millimetres wide and back down, and no surface can follow.
8. **The height field's staircase.** Every field face is stepped, and each step shows as a tooth where
   the face meets the cavity. *Number:* face p99 0.10 to 0.17 mm on seven bodies (the loft on the same
   bodies: 0.03 to 0.14); on scalp 0.12 against the loft's 0.03. *From:* the surface: the field's grid.
9. **The loft's creases, and its sheet through the web of larynx_small.** Long flat facets fanning out
   from the line with a crease between each pair; on larynx_small the sheet across the body's hole comes
   out through the mould's end. *Number:* p99 0.14 mm and roughest patch 0.21 on larynx_small, 0.11 on
   eye, 0.10 on chin; on larynx_small an edge of 17° round the opening and 153 mm² of skin at 0.50 mm.
   *From:* the surface: the loft's rings.
10. **A window through the mating face.** chin's height field (perimeter 9 to 11 mm, a millimetre from
    the cavity edge), a pinhole on scalp's. *Number:* holes. *From:* the surface against a 2 mm wall: at
    the decided wall neither is there.
11. **Corners of the line the cut does not follow.** The edge as cut leaves the traced line by 2 to
    3 mm at a tight corner on chin (2.9 on the loft), eye (2.3) and scalp (2.4); on eye with a thin wedge
    beside it. *Number:* off the traced line, max. *From:* the surface and the cut, at a corner the
    line should not have had (so partly the line).
12. **Thin skin beside an air channel.** eye, larynx_large and larynx_small as saved; ear and
    test_bolus_standard's loft as well at the decided wall. A red or orange strip along a channel
    where the mating face runs beside it and not across it. *Number:* under 1 mm made by the cut,
    against a channel: eye 62 mm² (loft 5) → 54 (26), larynx_large 118 → 42, larynx_small 12 (loft 28)
    → 112 (33), ear 0 → 5 (loft 16), test_bolus_standard's loft 1 → 14. *From:* the surface, which
    takes no account of where the channels stand. A thicker top does not cure it: the channels are
    longer under it and a face can run beside more of them.
13. **The split curves.** The line lies 8.7 (chin), 12.2 (larynx_small), 17.1 (scalp) and 21.4 mm
    (larynx_large) RMS from any plane, against 1.8 to 4.1 mm on the other four, and the mating face is
    a bowl or a saddle to match. *Number:* line off flat RMS. The faces add little to it: face minus
    line is negative on every body but larynx_large (+1.7) and ear, and no face overshoots its line's
    range by more than 1.7 mm. *From:* the line, which is to say the body: a line round a body shaped
    like a shell is not flat. It is ranked low because nothing here is broken, not because it does not
    show; whether a curved split is acceptable at all is a decision and not a measurement.
14. **Thin places the mould had before it was split.** Blue on the sheets: 345 to 2616 mm² under 2 mm,
    mostly the cavity's floor over a 2 mm base; under 1 mm only on eye (142 mm²) and nose (18).
    *Number:* the uncut mould's row under Thin parts. *From:* the mould. Gone at the decided wall.
15. **A fixture's saved mould is not the mould its own history builds today.** Not a fault of any
    mould, and nothing of it shows in a picture: a fault of the test bed, and the reason the gates at
    2 mm built again are not the gates as saved. *Number:* `mould.againstSaved` in q-05: volume -0.8%
    (larynx_large) to +6.3% (eye), bounds up to 0.93 mm, the two surfaces 0.3 to 0.9 mm apart at the
    99th percentile; 123 of the 520 cells of the Gates table differ and five verdicts with them.
    The difference comes in at the body: the history replayed as far as the mould step gives a body
    0.12 to 0.38 mm (90th percentile) off the cavity of the saved mould on all eight, and exactly on
    the cavity of the replayed one (`replay-against-saved.md` in q-05). Whether the mould step has
    changed as well cannot be told, the shell being built round the body. *From:* the fixtures, or
    whatever in smoothing or turning has changed since they were saved; not looked into further. It
    matters to 3: on a saved mould the line is traced on a body that is not quite the cavity being
    cut, and on a rebuilt one, as in the app, they are one surface.

Nothing seen on the sheets is without a number in this list. Two things a number shows that a picture
does not: the crumbs of 3, and on larynx_small's field the 32% of the line that sits on a patch of
mating face that never reaches the outside (the web across the hole), which is right for that body and
is reported as enclosed and not counted as land.

## Thresholds (proposals; no gate reads them)

| word | says | threshold |
|---|---|---|
| thin for its size | the thinnest section of a half is less of its longest side than | 4% |
| narrow land | a tenth of the line has less land than, of the mould's longest side; or than | 4%; 2.5 mm |
| would tip | a half stood on a flat end falls over at a tilt under, or has nothing flat to stand on | 10° |
| noisy line | traced line wobble above, or sharp turns above | 0.20 mm RMS, 5 per 100 mm |
| off the line | edge as cut further from the traced line than | 3 mm |
| sharp lip | lip under 30° along more of a half's cavity edge than | 10% |
| rough | face p99 above, or roughest 2 mm patch above | 0.10 mm, 0.20 mm RMS |
| thin flap | under 1 mm made by the cut, both halves, more than | 25 mm² |
| hole | any window through the mating face | 1 |
| knife edge | one stretch of the curve where the face leaves the mould, under 60°, at least | 2 mm |
| thin end | a half thinner along the pull, at an end or along the side wall, than, of the wall | 0.8 |
| curved line | traced line further from its best plane than | 5 mm RMS |
| curved face | face beyond its line's range by, or further from flat than its line by | 2 mm, 1 mm RMS |

They were set so that the words agree with the sheets. What the two baselines say of the two that the
surface is being worked to:

- **Edges under 60°, near zero.** At the decided wall it sorts the bodies as the pictures do: nothing
  on ear, eye, nose, scalp and test_bolus_standard, 25 mm on larynx_small's upper half (orange at two
  corners), 54 to 140 mm on chin and larynx_large. As saved no body is near zero, the clean ones
  included (5 / 29 mm on test_bolus_standard, 11 / 11 on nose), so at 2 mm it measures the wall and
  cannot be met by a better surface alone.
- **Thin end, at least 0.8 of the wall.** At the decided wall the height fields fall into two heaps
  with nothing between: 0.82 to 1.22 on six bodies, 0.10 and under on two. 0.8 sits close under the
  first heap (ear's lower half 0.86, scalp's 0.82) and flags one half that looks sound, scalp's lower
  on the loft at 0.77; 0.75 would give the same verdicts on the height field and leave that half alone.
  As saved it fails on all eight, on halves with nothing wrong to see (test_bolus_standard 0.46 / 0,
  nose 0.53 / 1.22): a wall of 2 mm is used up by any slant at all, so at the saved wall this too
  measures the wall.

Of the others: scalp's line is the one that looks clean and it is well under both noise thresholds;
test_bolus_standard's passes them narrowly (0.18 mm, 4.1 turns) and its small wiggles can be seen, so
if that line is not good enough the thresholds want to be about 0.15 mm and 3 per 100 mm.
test_bolus_standard's faces are the only ones that look smooth on both meshes and the only ones under
both roughness thresholds on both. The thin-flap threshold is low on purpose: 25 mm² is a strip 1 mm
wide along 25 mm of edge. The tipping threshold still flags test_bolus_standard at the decided wall
(its upper half, a wide thin slab, tips at 9°), which is how it looks.

## Not known

- Whether a lip or an edge of 30° prints and survives, or whether the limit should be 20° or 45°. The
  lengths under 30°, 45° and 60° are all in the tables for whoever decides.
- The thin end is measured along the level part of the pull, on lines a millimetre apart, a quarter of
  a millimetre inside each flat end. A half that is thin in some other direction is caught by the
  thinnest section, not by this.
- The lean of the mating face at a thin end is a median over the faces within a wall and a half of it,
  so at a thick wall it is a coarse figure.
- The land's least figure moves with one sample; the tenth percentile is the one to compare.
- Roughness is measured against a fit over 3.75 mm, so a ripple longer than about 8 mm is not rough and
  not curving either. None was seen on the sheets.
- Standing assumes uniform density and says nothing of how a slicer lays the piece down.

## Kept

Kept. This is the yardstick; attempt 10's recipe is unchanged and still the best there is.
