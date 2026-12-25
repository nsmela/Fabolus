# a-05 the recipe as it stands

Track A. Full eight-body run, every sweep, against the baseline. Code: commit `276fe4d`. Nothing new is
tried here: it is the one scorecard that shows Track C's final recipe for the swept flanges and Track A's
for the height field side by side, after a-04 put the height field back on the line's fitted normal.

## What the recipe is

- Loft, Sweep, Bisector: Track C's (c-03) - axis from `LineFootprint` with the `Loft` objective,
  `ExtrudeFacingFolds`, `SealBleedRing`, `LeastDoublingBack`.
- Height field: a-01's - the line's fitted normal (`AxisSource = PartingLine`), 1 mm cell, no slope limit,
  line held to its range within a cell, `ShiftedHalfSpaces`, `Checked`.

## Result

| body | Loft, baseline | Loft, now | Height field | % past 45°: Loft now / Field | p90 slope °: Loft now / Field |
|---|---|---|---|---|---|
| chin | WARN | PASS | PASS | 5.2 / 8.4 | 37.4 / 42.8 |
| ear | PASS | PASS | PASS | 0.2 / 0.1 | 9.8 / 9.7 |
| eye | PASS | PASS | PASS | 3.2 / 2.1 | 29.8 / 25.1 |
| larynx_large | REFUSE | REFUSE (one piece, cutter crosses itself 918 times) | PASS, 60.0 / 39.9 | 38.7 / 33.1 | 78.4 / 67.7 |
| larynx_small | REFUSE | PASS | PASS | 13.7 / 14.8 | 49.4 / 49.1 |
| nose | PASS | PASS | PASS | 0 / 0.4 | 30.6 / 30.2 |
| scalp | PASS | PASS | PASS | 1.4 / 9.2 | 42.0 / 44.1 |
| standard | PASS | PASS | PASS | 0 / 0 | 15.3 / 12.5 |

- Height field: eight of eight, two watertight halves each, nothing to warn of; turned over, doubled over,
  overlap when pulled and cutter crossings are 0 on every body. Every figure is a-01's to the digit.
- Loft: seven of eight, as c-03 reported. On its new axis it is now the flatter of the two on chin
  (by 3.2 points), scalp (7.8), larynx_small (1.1) and nose (0.4); the height field is flatter on eye and
  ear and is the only sweep that parts larynx_large.
- Off the traced line (height field, mean / max mm): chin 0.24 / 2.2, ear 0.11 / 1.1, eye 0.19 / 1.7,
  larynx_large 0.81 / 6.5, larynx_small 0.38 / 3.3, nose 0.19 / 0.7, scalp 0.17 / 1.6, standard 0.07 / 0.4.
- Cavity, larynx_large, height field: 9.0% of the body's skin is held the wrong way round by a half (7.2%
  by more than 10°). The least any surface could leave on this axis is 2.0% (the axis table); the last
  column of the cavity table is worked out on the loft's axis for every row and reads 1.3%.

Reading the delta: the baseline has no height-field rows, so "REFUSE → PASS" on a Field row means only
that there was no row before.

Regular suite on this code: 402 passed, 0 failed, 11 skipped. `Fabolus.Wpf.Tests` builds.

## Kept?

Yes. This is the recipe the branch ends on.
