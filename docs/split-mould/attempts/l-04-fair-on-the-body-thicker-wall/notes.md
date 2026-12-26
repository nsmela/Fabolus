# l-04: the traced line made fair, at the thicker wall

> **Added afterwards.** The moulds of this run had closed cavities. The scorecard's rebuild at a thicker
> wall kept the fixture's lengths for the pour and vent channels, which stop 12 to 14.5 mm short of a
> thicker top, so every mould rebuilt at this wall came out as two parts. That is mended in the
> scorecard from commit 038c627. The line's figures here do not depend on the mould and stand; the
> verdicts and the per-half figures were measured on those closed moulds and should be read with that
> in mind. The runs of l-06 and l-07 at this wall are on moulds with the channels carried up.

l-02 again (the view's recipe: stiff over 3 mm, the middle half of the wall, on the body) on the
moulds of l-03: wall, base and top of 15 mm and 1.5% of the body's longest side more
(`--wall "1.5%+15"`). The loft and the height field only. Laid against l-03, which is the same
build and the same moulds with fairing switched off.

## What it did to every body

The line is l-02's line, figure for figure (see l-03: the line does not depend on the wall), so its
table is l-02's and is not repeated. The verdicts:

| body | loft, as traced | loft, faired | height field, as traced | height field, faired |
|---|---|---|---|---|
| chin | PASS | PASS | PASS | PASS |
| ear | PASS | PASS | PASS | PASS |
| eye | PASS | PASS | PASS | PASS |
| larynx_large | REFUSE (cutter crosses itself) | REFUSE (cutter crosses itself) | REFUSE (1 sliver) | REFUSE (1 sliver) |
| larynx_small | REFUSE (2 slivers) | REFUSE (3 slivers) | REFUSE (2 slivers) | REFUSE (4 slivers) |
| nose | PASS | PASS | PASS | PASS |
| scalp | PASS | PASS | PASS | PASS |
| test_bolus_standard | PASS | PASS | PASS | PASS |

**Fairing changes no verdict at this wall.** The three refusals are l-03's, made by the wall and
not by the line. On larynx_small the faired line leaves more slivers that the correction does not
clear (three for two on the loft, four for two on the height field); the split was refused already.
No loft's seal is breached.

### The loft

| body | verdict | seal breached | ripple p99 ° | slope max ° | face roughness p99 mm | roughest patch mm | cavity edge wobble RMS mm | under 1 mm by the cut mm² | land p10 mm |
|---|---|---|---|---|---|---|---|---|---|
| chin | PASS | 0 | 30.8 → 32.9 | 89.9 → 90.0 | 0.09 → 0.08 | 0.24 → 0.15 | 0.31 → 0.35 | 1344 → 1413 | 19.5 |
| ear | PASS | 0 | 20.0 → 10.6 | 49.7 → 33.9 | 0.07 → 0.03 | 0.11 → 0.05 | 0.32 | 8 → 7 | 16.7 |
| eye | PASS | 0 | 39.8 → 21.3 | 73.5 → 52.3 | 0.07 → 0.04 | 0.10 → 0.07 | 0.40 → 0.41 | 101 → 94 | 16.5 → 16.6 |
| larynx_large | REFUSE (CutterCrossesItself) | 0 | 66.7 → 60.8 | 90.0 | - | - | - | - | - |
| larynx_small | REFUSE (Specks) | 0 | 26.2 → 18.0 | 89.8 → 86.8 | 0.12 → 0.09 | 0.22 → 0.16 | 0.37 → 0.35 | 303 → 269 | 17.5 → 17.7 |
| nose | PASS | 0 | 16.7 → 12.8 | 44.2 → 43.5 | 0.04 → 0.03 | 0.05 → 0.04 | 0.26 → 0.25 | 6 → 5 | 15.8 |
| scalp | PASS | 0 | 7.9 → 6.8 | 50.2 → 49.4 | 0.04 → 0.03 | 0.10 → 0.22 | 0.15 → 0.17 | 1342 → 1339 | 18.9 → 19.0 |
| test_bolus_standard | PASS | 0 | 10.3 → 6.1 | 36.1 → 24.2 | 0.03 → 0.01 | 0.03 | 0.18 → 0.16 | 10 → 6 | 18.3 |

### The height field

| body | verdict | seal breached | ripple p99 ° | slope max ° | face roughness p99 mm | roughest patch mm | cavity edge wobble RMS mm | under 1 mm by the cut mm² | land p10 mm |
|---|---|---|---|---|---|---|---|---|---|
| chin | PASS | n/a | 18.5 | 79.0 → 79.2 | 0.09 | 0.20 → 0.21 | 0.29 | 1064 → 1096 | 19.3 |
| ear | PASS | n/a | 10.2 → 10.6 | 47.2 → 46.3 | 0.04 | 0.14 → 0.13 | 0.32 → 0.31 | 2 → 1 | 16.7 |
| eye | PASS | n/a | 13.0 → 12.4 | 68.9 → 61.5 | 0.06 | 0.17 → 0.13 | 0.36 → 0.35 | 109 → 114 | 16.6 |
| larynx_large | REFUSE (Specks) | n/a | 25.5 → 25.2 | 87.6 | 0.12 → 0.11 | 0.30 → 0.28 | 0.35 | 1315 → 1319 | 20.3 |
| larynx_small | REFUSE (Specks) | n/a | 22.9 → 20.1 | 77.7 → 76.6 | 0.12 → 0.11 | 0.26 → 0.21 | 0.34 → 0.31 | 369 → 380 | 18.5 → 18.3 |
| nose | PASS | n/a | 10.7 → 9.3 | 50.4 → 44.6 | 0.05 | 0.14 → 0.10 | 0.27 → 0.26 | 6 | 15.9 |
| scalp | PASS | n/a | 13.8 → 13.3 | 70.5 → 70.3 | 0.07 | 0.17 → 0.15 | 0.13 | 686 → 694 | 18.4 |
| test_bolus_standard | PASS | n/a | 6.8 → 6.0 | 38.9 → 37.0 | 0.03 → 0.02 | 0.12 → 0.10 | 0.17 → 0.16 | 8 → 7 | 18.3 → 18.4 |

### The halves the loft makes

| body | thinnest section, % of longest side | tipping angle ° | sharpest exit edge over 1 mm ° | longest stretch of exit edge under 45° mm | holes in the mating face | cavity edge zigzag ° per 100 mm | cavity edge off the line, mean mm | face bend ° per 10 mm |
|---|---|---|---|---|---|---|---|---|
| chin | 2.0 → 2.1 | 29.6 → 30.5 | 27.5 → 30.8 | 76.0 → 68.1 | 0 | 388 → 387 | 0.40 → 0.38 | 8.2 → 8.4 |
| ear | 11.5 | 12.7 | 68.7 → 68.6 | 0.0 | 0 | 481 → 470 | 0.11 → 0.10 | 2.2 → 2.5 |
| eye | 14.7 → 14.5 | 14.7 → 16.0 | 67.4 → 67.6 | 0.0 | 0 | 396 → 345 | 0.22 → 0.45 | 8.3 → 8.0 |
| larynx_large | - | - | - | - | - | - | - | - |
| larynx_small | 13.2 | 17.8 → 18.7 | 56.9 → 57.9 | 0.0 | 0 | 504 → 570 | 0.59 → 0.60 | 11.4 → 11.7 |
| nose | 16.1 | 13.9 → 13.8 | 71.2 → 70.3 | 0.0 | 0 | 223 → 200 | 0.08 | 9.0 → 8.4 |
| scalp | 6.3 → 5.9 | 23.3 → 23.4 | 52.5 | 0.0 | 0 | 271 → 305 | 0.24 → 0.25 | 5.0 |
| test_bolus_standard | 10.1 | 9.9 → 9.8 | 70.3 → 70.8 | 0.0 | 0 | 438 → 304 | 0.06 | 4.5 → 3.4 |

### The halves the height field makes

| body | thinnest section, % of longest side | tipping angle ° | sharpest exit edge over 1 mm ° | longest stretch of exit edge under 45° mm | holes in the mating face | cavity edge zigzag ° per 100 mm | cavity edge off the line, mean mm | face bend ° per 10 mm |
|---|---|---|---|---|---|---|---|---|
| chin | 3.0 → 2.9 | 27.2 → 27.3 | 27.3 → 26.2 | 13.8 → 14.5 | 0 | 321 → 310 | 0.26 → 0.25 | 9.5 → 9.6 |
| ear | 11.5 | 12.6 | 69.4 → 69.2 | 0.0 | 0 | 496 → 474 | 0.14 → 0.12 | 2.1 → 2.2 |
| eye | 14.5 | 12.4 → 12.5 | 77.0 → 77.1 | 0.0 | 0 | 320 → 299 | 0.21 → 0.17 | 7.0 → 6.8 |
| larynx_large | 4.1 | 31.9 | 32.5 → 32.4 | 10.1 → 10.4 | 0 | 483 → 445 | 0.81 → 0.78 | 12.0 |
| larynx_small | 13.2 → 13.1 | 19.5 → 19.6 | 58.9 | 0.0 | 0 | 463 → 403 | 0.40 → 0.36 | 13.6 → 13.7 |
| nose | 17.2 → 17.3 | 14.2 | 79.1 | 0.0 | 0 | 232 → 224 | 0.20 → 0.19 | 8.5 → 8.2 |
| scalp | 9.4 | 21.9 | 61.8 | 0.0 | 0 | 126 → 124 | 0.21 | 8.4 → 8.3 |
| test_bolus_standard | 10.1 | 9.0 | 75.1 | 0.0 | 0 | 226 → 208 | 0.09 → 0.08 | 2.6 → 2.5 |

Over every cell the scorecard counts 111 better and 30 worse; in the quality columns 104 better and
25 worse (`scorecard-delta.md`).

## The measures of each half: knife edges, the wedge, standing up

| body | sweep | thinnest section mm | tips at ° | knife edge: sharpest ° | under 45° mm, both halves | thin end ÷ thick end |
|---|---|---|---|---|---|---|
| chin | Loft | 2.56 | 30.5 | 27.5 → 30.8 (better) | 112 | 0 |
| chin | Field | 3.59 | 27.3 | 26.2 | 23.6 | 0.02 |
| ear | Loft | 12.9 | 12.7 | 68.6 | 0 | 0.76 |
| ear | Field | 12.9 | 12.6 | 69.2 | 0 | 0.75 |
| eye | Loft | 13.2 | 14.7 → 16 (better) | 67.6 | 0 | 0.94 → 0.71 (worse) |
| eye | Field | 13.1 | 12.5 | 77.1 | 0 | 0.98 |
| larynx_large | Loft | - | - | - | - | - |
| larynx_large | Field | 10.8 | 31.9 | 32.4 | 18 | 0.26 |
| larynx_small | Loft | 16.4 | 18.7 | 57.9 | 0 | 0.97 → 0.91 (worse) |
| larynx_small | Field | 16.3 | 19.6 | 58.9 | 0 | 0.8 |
| nose | Loft | 13.6 | 13.8 | 70.3 | 0 | 0.8 |
| nose | Field | 14.5 | 14.2 | 79.1 | 0 | 0.81 |
| scalp | Loft | 11.6 → 10.9 (worse) | 23.4 | 52.5 | 0 | 0.59 |
| scalp | Field | 17.2 | 21.9 | 61.8 | 0 | 0.82 |
| test_bolus_standard | Loft | 17 | 9.8 | 70.8 | 0 | 0.92 |
| test_bolus_standard | Field | 17.1 | 9 | 75.1 | 0 | 0.93 |

One number in a cell means it did not move. Three moved the wrong way and one the right way:

- **eye's loft halves are more of a wedge** (thin end against thick 0.94 → 0.71) and
  **larynx_small's a little** (0.97 → 0.91). This is the pull axis, not the line's shape: the axis
  chosen for the faired line is 7 degrees from the one chosen for the trace on eye and 11 on
  larynx_small (l-02, "The pull axis moves with the line"), and a half's wedge is set by how far
  the pull leans against the mould. The height field's halves, cut along the same axis, do not show
  it (eye 0.98, larynx_small 0.8, unchanged).
- **scalp's loft: the thinnest section falls from 11.6 to 10.9 mm** (6.3% → 5.9% of the half's
  longest side), and its roughest patch is rougher (0.10 → 0.22 mm).
- chin's loft: the sharpest knife edge is blunter (27.5 → 30.8 degrees) and the stretch of exit edge
  under 45 degrees shorter (76 → 68 mm).

No half tips sooner, and no exit edge on the six blunt bodies becomes sharp.

## What else got worse

- chin Loft: 6 better, 4 worse: as cut: wobble RMS mm: 0.31 → 0.35; off the traced max mm: 3.22 → 3.69; under 2 mm by the cut mm²: 1985 → 2113; off flat face − line mm: -0.52 → -0.43
- chin Field: 4 better, 2 worse: lip under 30° % of edge: 23.9 → 26.9; under 2 mm by the cut mm²: 1817 → 1917
- ear Loft: 6 better, 2 worse: sharp turns per 100 mm: 6.54 → 7.32; face bend ° over 10 mm: 2.2 → 2.5
- ear Field: 6 better, 3 worse: sharp turns per 100 mm: 6.54 → 7.32; overshoot mm: 0.2 → 0.4; off flat face − line mm: -0.41 → -0.37
- eye Loft: 8 better, 4 worse: off the traced max mm: 3.1 → 5.43; lip under 30° % of edge: 8.2 → 9.1; thin end ÷ thick end: 0.94 → 0.71; off flat face − line mm: -0.09 → 0.03
- eye Field: 6 better, 1 worse: under 2 mm by the cut mm²: 152 → 166
- larynx_large Loft: 3 better, 0 worse
- larynx_large Field: 6 better, 0 worse
- larynx_small Loft: 11 better, 2 worse: thin end ÷ thick end: 0.97 → 0.91; off flat face − line mm: -0.11 → -0.03
- larynx_small Field: 8 better, 1 worse: lip under 30° % of edge: 5.3 → 5.9
- nose Loft: 8 better, 0 worse
- nose Field: 6 better, 1 worse: under 1 mm by the cut mm²: 5.6 → 6
- scalp Loft: 2 better, 5 worse: thinnest section, % of the half's longest side: 6.26 → 5.89; thinnest section mm: 11.6 → 10.9; as cut: wobble RMS mm: 0.15 → 0.17; off the traced max mm: 2.37 → 2.5; roughest patch mm: 0.1 → 0.22
- scalp Field: 6 better, 0 worse
- test_bolus_standard Loft: 10 better, 0 worse
- test_bolus_standard Field: 8 better, 0 worse

eye's loft is 5.4 mm off the traced line at its worst place, for 3.1: at the upper corner of the
lower half the cut's edge leaves the line in a short spur. It is there as traced too, smaller.

## What the pictures show

Looked at: `eye-halves.jpg` and `larynx_small-halves.jpg` beside l-03's, and the loft rows of the
`-flange.jpg` sheets. As at the saved wall: the loft's face has lost most of the radial ridges that
ran out from the kinks in the line (eye's roughness p99 0.07 → 0.04 mm, ear's 0.07 → 0.03,
standard's 0.03 → 0.01; ripple p99 down on seven of eight, chin's up from 30.8 to 32.9), and the
cavity's edge is smoother at the kinked corners. The halves themselves, as solids, look the same.
eye's two sheets are again from different directions, the pull axis having moved.

## Kept

Yes: at the wall the owner chose, the faired line passes what the traced line passes, and the
loft's face is cleaner on seven bodies. The two things to weigh against it are eye's wedge, which
belongs with the choice of pull axis, and larynx_small's extra slivers on a split that the thicker
wall already refuses.
