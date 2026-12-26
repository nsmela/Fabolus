# l-03: the line as traced, at the thicker wall

> **Added afterwards.** The moulds of this run had closed cavities. The scorecard's rebuild at a thicker
> wall kept the fixture's lengths for the pour and vent channels, which stop 12 to 14.5 mm short of a
> thicker top, so every mould rebuilt at this wall came out as two parts. That is mended in the
> scorecard from commit 038c627. The line's figures here do not depend on the mould and stand; the
> verdicts and the per-half figures were measured on those closed moulds and should be read with that
> in mind. The runs of l-06 and l-07 at this wall are on moulds with the channels carried up.

l-01 again (fairing off, `FABOLUS_LINE_FAIRING=off`) on moulds built again at the wall the owner
chose from the ladders of pictures: 15 mm and 1.5% of the body's longest side more, for the wall,
the base and the top alike (`--wall "1.5%+15"`). Each mould is rebuilt from its fixture's own
recorded definition with only those offsets changed. The loft and the height field only. It is the
"before" for l-04 and is laid against l-01.

Nothing was tried here; this is a measurement, and a control.

## The line does not depend on the wall

It should not: it is traced on the body. It does not. Every figure the scorecard prints for the
line (points, turn, steer, height range, back-steps, crossings, each loop, and the consistency
runs: 75 figures a body, 105 on the two with two rims) is the same in this run as in l-01, to the
last digit, on all eight bodies. The same holds between l-02 and l-04 for the faired line.

## The gates at this wall

| body | wall mm | loft, saved wall | loft, thicker | height field, saved wall | height field, thicker |
|---|---|---|---|---|---|
| chin | 16.4 | PASS | PASS | PASS | PASS |
| ear | 16.2 | PASS | PASS | PASS | PASS |
| eye | 15.9 | PASS | PASS | PASS | PASS |
| larynx_large | 18.4 | REFUSE (cutter crosses itself) | REFUSE (cutter crosses itself) | PASS | REFUSE (1 sliver not cleared) |
| larynx_small | 16.4 | PASS | REFUSE (2 slivers not cleared) | PASS | REFUSE (2 slivers not cleared) |
| nose | 15.8 | PASS | PASS | PASS | PASS |
| scalp | 17.3 | PASS | PASS | PASS | PASS |
| test_bolus_standard | 17.0 | PASS | PASS | PASS | PASS |

**The thicker wall costs the loft one body and the height field two, with the line exactly as it
was.** The loft parts six of the eight (seven at the saved wall) and the height field six (eight).
All three new refusals are the same one: the cut leaves a thin sliver of mould between the halves
that three passes of the cut's own correction do not clear. No seal is breached and nothing folds.
That correction and the surfaces are not this track's; it is recorded here because it is what the
faired line is then measured against, and because the round's rule is that the height field parts
eight of eight.

## The figures

| body | wall mm | loft | height field | sweep | bisector, solid | loft seal breached | steer RMS / max ° (worst loop) | zigzag ° per 100 mm | loft ripple p99 ° | field ripple p99 ° |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | 16.4 | PASS | PASS | - | - | 0 | 8.5 / 42.0 | 151 | 30.8 | 18.5 |
| ear | 16.2 | PASS | PASS | - | - | 0 | 6.0 / 41.7 | 310 | 20.0 | 10.2 |
| eye | 15.9 | PASS | PASS | - | - | 0 | 10.1 / 67.7 | 196 | 39.8 | 13.0 |
| larynx_large | 18.4 | REFUSE (CutterCrossesItself) | REFUSE (Specks) | - | - | 0 | 15.7 / 98.0 | 289 | 66.7 | 25.5 |
| larynx_small | 16.4 | REFUSE (Specks) | REFUSE (Specks) | - | - | 0 | 9.6 / 65.3 | 338 | 26.2 | 22.9 |
| nose | 15.8 | PASS | PASS | - | - | 0 | 6.8 / 20.2 | 171 | 16.7 | 10.7 |
| scalp | 17.3 | PASS | PASS | - | - | 0 | 2.6 / 14.9 | 41 | 7.9 | 13.8 |
| test_bolus_standard | 17.0 | PASS | PASS | - | - | 0 | 4.4 / 20.6 | 212 | 10.3 | 6.8 |

The line columns are l-01's. Against l-01 the scorecard's quality columns count 218 cells better and
39 worse (`scorecard-delta.md`): at this wall the land round the cavity is 16 to 20 mm wide where
it was 2 to 3, the cut leaves under 10 mm² thinner than 1 mm on ear, nose and the standard bolus
(chin, scalp and both larynx bodies still have 300 to 1,350 mm² of it), and the halves' exit edges
are blunt on six bodies. chin's and larynx_large's halves still run out to a thin end. The
scorecard's proposed verdict on the line itself, noisy, stands on the same six bodies as at the
saved wall (every one but scalp and the standard bolus), as it must: it is the same line.

## What the pictures show

Looked at: `eye-halves.jpg`, `larynx_small-halves.jpg` and the loft rows of the `-flange.jpg`
sheets. The halves are thick slabs now. The parting face and the line on it are what they
were in l-01, ridge for ridge: on eye's loft the same radial ridges run out from the same kinks in
the line. larynx_small's sheet shows its halves although the split is refused; the thin patches
(red and orange) are at the outer edge of the mould, at the corners, away from the line.

## Kept

As the control for l-04. Nothing to keep or drop.
