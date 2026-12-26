# q-05: the fixtures' moulds built again at their own 2 mm (the proof of the rebuild)

## Idea

The scorecard's wall switch does not edit a mould: it replays the fixture's own history (smooth, turn,
mould) with the mould's offsets changed. At the fixture's own offsets, 2 mm all round, that ought to
give back the mould the fixture holds. This run checks that it does, and it is the middle column that
tells what the wall did from what the rebuild did when a run at another wall is read.

## What was run

`docs/split-mould/tools/record-attempt.sh q-05-wall-2-2-proof --wall 2,2 --baseline docs/split-mould/attempts/q-01-quality-baseline`:
all five sweeps, eight bodies, 10 min 38 s. Then the `ReplayAgainstSaved` diagnostic with
`FABOLUS_SCORECARD_DIR` set to this folder (2 min), which writes `replay-against-saved.md`. No product
code is changed and no fixture is touched.

At a wall other than the saved one the scorecard now carries the air channels up with the top (see
q-04). At these offsets it leaves them as saved. That was checked after the rule went in: the two
larynx bodies run again on the height field at 2,2 give every figure in their files the same.

## The rebuilt mould against the saved one

| body | volume saved / rebuilt mm³ (difference %) | bounds: worst difference mm | triangles saved / rebuilt | rebuilt off saved: mean / p99 / max mm | saved off rebuilt: mean / p99 / max mm | rebuild ms |
|---|---|---|---|---|---|---|
| chin | 167737 / 171389 (+2.18) | 0.49 | 8890 / 8828 | 0.10 / 0.50 / 0.92 | 0.07 / 0.49 / 0.78 | 43 |
| ear | 68431 / 70562 (+3.11) | 0.47 | 7660 / 6972 | 0.12 / 0.49 / 0.77 | 0.10 / 0.38 / 0.57 | 33 |
| eye | 38269 / 40686 (+6.32) | 0.35 | 3862 / 3718 | 0.16 / 0.89 / 2.01 | 0.11 / 0.45 / 1.94 | 15 |
| larynx_large | 1133626 / 1124866 (-0.77) | 0.93 | 23768 / 23366 | 0.05 / 0.40 / 1.27 | 0.06 / 0.63 / 1.44 | 73 |
| larynx_small | 200375 / 206257 (+2.94) | 0.45 | 7448 / 7182 | 0.13 / 0.55 / 0.84 | 0.10 / 0.46 / 1.24 | 41 |
| nose | 51964 / 53276 (+2.53) | 0.43 | 4624 / 4702 | 0.13 / 0.88 / 1.27 | 0.09 / 0.38 / 1.25 | 20 |
| scalp | 498218 / 506862 (+1.73) | 0.38 | 20418 / 20436 | 0.06 / 0.38 / 1.11 | 0.04 / 0.29 / 1.06 | 234 |
| test_bolus_standard | 395914 / 399526 (+0.91) | 0.12 | 13826 / 13726 | 0.05 / 0.31 / 0.68 | 0.04 / 0.23 / 0.66 | 42 |

It is not the same solid. The outline and the size are the saved mould's to within a millimetre, both
are one part, and the surfaces lie 0.3 to 0.9 mm apart at the 99th percentile; the volume is 0.8% less
on larynx_large and 0.9 to 6.3% more on the other seven. On a 2 mm wall half a millimetre is a quarter
of the wall.

## Where the two part

| body | history | the replayed body off the saved mould's cavity | control: off the replayed mould's | the shell the mould step builds, off the saved mould's outer walls | control: off the replayed mould's | shell beyond the saved mould (+) or inside it (-), median mm | share of the shell over 0.05 mm off the saved mould | the two part at |
|---|---|---|---|---|---|---|---|---|
| chin | SmoothSettings, RotateCommand, ConcaveMouldDefinition | 0.068 / 0.213 / 0.437 / 2.1 | 0 / 0 / 0 / 2.196 | 0.146 / 0.486 / 0.779 / 2.927 | 0 / 0 / 0 / 2.921 | 0.138 | 89.1% | the body (smooth or turn); the mould step cannot be told from it |
| ear | SmoothSettings, RotateCommand, ConcaveMouldDefinition | 0.079 / 0.277 / 0.511 / 1.715 | 0 / 0 / 0.141 / 1.715 | 0.161 / 0.443 / 0.563 / 1.758 | 0 / 0 / 0 / 1.742 | 0.161 | 75.2% | the body (smooth or turn); the mould step cannot be told from it |
| eye | SmoothSettings, RotateCommand, ConcaveMouldDefinition | 0.104 / 0.375 / 0.677 / 2.287 | 0 / 0 / 0.532 / 2.287 | 0.268 / 0.692 / 1.955 / 2.763 | 0 / 0 / 0 / 2.748 | 0.268 | 90.8% | the body (smooth or turn); the mould step cannot be told from it |
| larynx_large | SmoothSettings, RotateCommand, ConcaveMouldDefinition | 0.021 / 0.119 / 0.344 / 1.289 | 0 / 0 / 0 / 1.289 | 0.171 / 0.616 / 1.056 / 1.777 | 0 / 0 / 0 / 1.777 | -0.076 | 78.1% | the body (smooth or turn); the mould step cannot be told from it |
| larynx_small | SmoothSettings, RotateCommand, ConcaveMouldDefinition | 0.08 / 0.279 / 0.53 / 1.699 | 0 / 0 / 0 / 1.699 | 0.194 / 0.452 / 0.521 / 2.721 | 0 / 0 / 0 / 2.721 | 0.174 | 84.6% | the body (smooth or turn); the mould step cannot be told from it |
| nose | SmoothSettings, RotateCommand, ConcaveMouldDefinition | 0.105 / 0.292 / 0.504 / 1.49 | 0 / 0 / 0 / 1.551 | 0.18 / 0.859 / 1.24 / 2.796 | 0 / 0 / 0 / 2.793 | 0.179 | 88.8% | the body (smooth or turn); the mould step cannot be told from it |
| scalp | SmoothSettings, RotateCommand, ConcaveMouldDefinition | 0.022 / 0.144 / 0.353 / 1.576 | 0 / 0 / 0 / 1.579 | 0.047 / 0.309 / 0.782 / 2.644 | 0 / 0 / 0 / 2.485 | 0.044 | 48.8% | the body (smooth or turn); the mould step cannot be told from it |
| test_bolus_standard | SmoothSettings, RotateCommand, ConcaveMouldDefinition | 0.033 / 0.124 / 0.292 / 2.109 | 0 / 0 / 0 / 2.115 | 0.06 / 0.291 / 0.653 / 2.598 | 0 / 0 / 0 / 2.596 | 0.052 | 55.3% | the body (smooth or turn); the mould step cannot be told from it |

The history replayed as far as the mould step gives a body that does not lie on the cavity of the saved
mould: 0.02 to 0.11 mm off at the median, 0.12 to 0.38 mm at the 90th percentile, on all eight. The same
body lies exactly on the cavity of the replayed mould. So the difference comes in at the body:
smoothing or turning gives a different body today than on the day the fixtures were saved. Whether the
mould step has changed as well cannot be told from this, because the shell is built round the body and
is off the saved walls either way. Why the body differs was not looked into.

What follows from it: on a saved mould the scorecard traces its line on a body that is not quite the
cavity it then cuts. On a rebuilt mould the two are one surface, which is how the app makes a mould.

## The gates, three ways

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

Against q-01, 123 of the 520 cells of the Gates table differ: shares of the two pieces by 0.1 to 1
point (34 cells, and the 26 that repeat them under Apply), the areas turned over and doubled over and
the overlap when pulled, nearly all on the sweep and bisector meshes (39), speck counts (11), cutter crossings (6), volume
error (2), and five verdicts. The five are all refusals for specks: the height field on larynx_large
and on larynx_small, the loft on larynx_small, and the solid bisector on both (from a warning).

## The crumbs

| run | body | sweep | specks first cut → after clearing | the specks left: volume mm³ (box mm) at x, y, z |
|---|---|---|---|---|
| rebuilt at 2,2 | chin | Loft | 1 → 0 | none left |
| rebuilt at 2,2 | larynx_large | Loft | 98 → 98 | 98, the largest 0.043 mm³ |
| rebuilt at 2,2 | larynx_large | Sweep | 2 → 2 | 11.387 (10.4 × 3.6 × 4.4) at -27.0, -35.8, 12.6; 0.084 (0.8 × 0.7 × 0.8) at -96.1, 31.9, -6.5 |
| rebuilt at 2,2 | larynx_large | Bisector | 1 → 1 | 0.065 (0.9 × 0.9 × 0.7) at -96.0, 32.0, -6.4 |
| rebuilt at 2,2 | larynx_large | Bisector, solid | 1 → 1 | 0.057 (0.7 × 0.7 × 0.7) at -96.1, 31.9, -6.4 |
| rebuilt at 2,2 | larynx_large | Field | 1 → 1 | 0.099 (0.8 × 0.7 × 1.0) at -96.1, 31.9, -6.5 |
| rebuilt at 2,2 | larynx_small | Loft | 6 → 1 | 0.005 (0.5 × 0.2 × 0.4) at 33.9, -25.0, -19.2 |
| rebuilt at 2,2 | larynx_small | Sweep | 1 → 1 | 0.010 (0.5 × 0.3 × 0.5) at 33.9, -25.0, -19.2 |
| rebuilt at 2,2 | larynx_small | Bisector | 1 → 1 | 0.008 (0.4 × 0.2 × 0.5) at 33.9, -25.0, -19.2 |
| rebuilt at 2,2 | larynx_small | Bisector, solid | 1 → 1 | 0.013 (0.6 × 0.3 × 0.6) at 33.9, -25.0, -19.1 |
| rebuilt at 2,2 | larynx_small | Field | 2 → 2 | 0.020 (0.5 × 0.6 × 0.6) at 32.7, -19.8, -24.5; under 0.001 (0.0 × 0.0 × 0.0) at 34.4, -26.1, -18.2 |
| rebuilt at 2,2 | scalp | Loft | 1 → 0 | none left |
| rebuilt at 1.5%+15 | chin | Loft | 1 → 0 | none left |
| rebuilt at 1.5%+15 | larynx_large | Loft | 98 → 98 | 98, the largest 0.646 mm³ |
| rebuilt at 1.5%+15 | larynx_large | Field | 1 → 1 | 0.095 (0.8 × 0.6 × 1.0) at -96.1, 31.9, -6.5 |
| rebuilt at 1.5%+15 | larynx_small | Loft | 6 → 2 | 0.004 (0.5 × 0.2 × 0.3) at 33.9, -25.0, -19.2; under 0.001 (0.0 × 0.0 × 0.0) at 33.0, -22.5, -21.9 |
| rebuilt at 1.5%+15 | larynx_small | Field | 2 → 2 | under 0.001 (0.0 × 0.0 × 0.0) at 34.4, -26.1, -18.2; 0.020 (0.5 × 0.6 × 0.6) at 32.7, -19.8, -24.5 |
| rebuilt at 1.5%+15 | scalp | Loft | 2 → 0 | none left |
| as saved | chin | Loft | 3 → 0 | not recorded in this run |
| as saved | larynx_large | Loft | 52 → 52 | not recorded in this run |
| as saved | larynx_large | Sweep | 1 → 1 | not recorded in this run |
| as saved | larynx_small | Loft | 2 → 0 | not recorded in this run |
| as saved | scalp | Loft | 1 → 0 | not recorded in this run |

Each is a crumb of the cut, a fraction of a cubic millimetre. They are not bits of the mould: saved and
rebuilt moulds are each one part. On larynx_large the crumb is in one place for four of the five
parting meshes, and on larynx_small one place serves four meshes and the height field has two of its
own; q-04 finds the same crumbs in the same places with the outer wall 14 to 16 mm further out and
the channels carried up through a thicker top. So they are
made at the cavity or a channel and not at the outer wall. The loft, the sweep and the bisector go
through a clearing pass, which takes larynx_small's loft from six to one; the height field and the
solid bisector have none, and one crumb refuses the split. On the saved moulds, where the line is
traced on a body a fraction of a millimetre off the cavity, the height field leaves none on any body.

## The halves

| body | sweep | wall mm (% of the mould) | mould mm | pull off square ° | square would leave | thin end, of the wall (mm), upper / lower | where | face lean there ° | at the top / at the base / between, of the wall: upper; lower | mould wall behind the cavity, of the wall | knife edge: sharpest °, upper / lower | under 60° mm | under 45° mm | longest stretch under 60° mm | thinnest section % of the half (mm) | land p10 mm (% of the mould) | tips at ° | verdict |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | 2 (2.1) | 95 × 37 × 77 | 31 | 0.39 | 0.00 (0.0) / 0.00 (0.0) | at the top / at the base | 12 / 50 | 0.00 / 2.53 / 0.00; 2.53 / 0.00 / 0.00 | 0.70 / 0.68 | 13 / 31 | 134 / 94 | 113 / 38 | 77 / 53 | 1.0 (1.0) / 1.2 (1.2) | 3.0 (3.1) | 27 / 34 | thin for its size, narrow land, noisy line, off the line, sharp lip, rough, thin flap, knife edge, thin end, curved line |
| chin | Field | 2 (2.1) | 95 × 37 × 77 | 26 | 0.51 | 0.00 (0.0) / 0.00 (0.0) | at the top / at the base | 14 / 51 | 0.00 / 4.69 / 0.00; 2.52 / 0.00 / 0.00 | 0.90 / 0.85 | 12 / 15 | 179 / 99 | 141 / 69 | 78 / 78 | 0.8 (0.7) / 0.8 (0.8) | 3.7 (3.9) | 27 / 34 | thin for its size, narrow land, noisy line, sharp lip, rough, thin flap, knife edge, thin end, curved line |
| ear | Loft | 2 (2.4) | 20 × 78 × 84 | 3 | 0.95 | 0.73 (1.5) / 0.00 (0.0) | between the ends / at the top | -6 / 2 | 2.30 / 1.10 / 0.73; 0.00 / 1.45 / 0.00 | 0.86 / 0.93 | 55 / 30 | 2 / 46 | 0 / 42 | 2 / 46 | 2.9 (2.4) / 2.4 (2.0) | 2.5 (2.9) | 8 / 8 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end |
| ear | Field | 2 (2.4) | 20 × 78 × 84 | 3 | 0.95 | 1.00 (2.0) / 0.00 (0.0) | between the ends / at the top | -0 / 2 | 2.46 / 1.16 / 1.00; 0.00 / 1.57 / 0.00 | 0.86 / 0.93 | 59 / 32 | 1 / 46 | 0 / 38 | 1 / 46 | 2.8 (2.4) / 2.4 (2.0) | 2.5 (3.0) | 8 / 8 | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end |
| eye | Loft | 2 (3.2) | 51 × 21 × 63 | 0 | 0.99 | 0.00 (0.0) / 0.00 (0.0) | at the top / between the ends | -3 / 7 | 0.00 / 1.01 / 0.00; 0.84 / 2.39 / 0.00 | 0.75 / 0.88 | 31 / 43 | 18 / 29 | 10 / 8 | 18 / 27 | 3.2 (2.0) / 3.1 (1.9) | 2.6 (4.2) | 10 / 9 | thin for its size, would tip, noisy line, off the line, rough, thin flap, knife edge, thin end |
| eye | Field | 2 (3.2) | 51 × 21 × 63 | 0 | 0.99 | 0.00 (0.0) / 0.59 (1.2) | at the top / between the ends | -4 / -1 | 0.00 / 1.05 / 0.00; 2.37 / 3.02 / 0.59 | 0.70 / 0.88 | 21 / 48 | 21 / 13 | 10 / 0 | 21 / 13 | 3.1 (1.9) / 3.1 (1.9) | 2.6 (4.2) | 6 / 9 | thin for its size, would tip, noisy line, rough, thin flap, knife edge, thin end |
| larynx_large | Loft | 2 | - | - | - | - | - | - | - | - | - | - | - | - | - | - | - | not measured: 1 piece(s) |
| larynx_large | Field | 2 (0.9) | 233 × 82 × 114 | 22 | 0.60 | 0.00 (0.0) / 0.00 (0.0) | at the top / at the base | 11 / 34 | 0.00 / 8.94 / 0.00; 9.09 / 0.00 / 0.00 | 0.94 / 0.96 | 18 / 20 | 119 / 173 | 71 / 126 | 75 / 46 | 1.0 (2.2) / 1.3 (2.9) | 3.1 (1.3) | 35 / 33 | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line, curved face |
| larynx_small | Loft | 2 (2.1) | 87 × 62 × 96 | 2 | 0.97 | 0.00 (0.0) / 0.00 (0.0) | at the top / between the ends | 4 / 34 | 0.00 / 0.00 / 0.00; 4.38 / 5.06 / 0.00 | 0.91 / 0.70 | 51 / 19 | 33 / 41 | 0 / 29 | 9 / 31 | 2.8 (2.7) / 2.6 (2.4) | 3.4 (3.5) | 17 / 23 | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line |
| larynx_small | Field | 2 (2.1) | 87 × 62 × 96 | 4 | 0.93 | 0.00 (0.0) / 0.08 (0.2) | at the top / between the ends | 5 / 4 | 0.00 / 0.00 / 0.00; 5.35 / 5.16 / 0.08 | 0.84 / 0.65 | 54 / 25 | 38 / 35 | 0 / 20 | 18 / 21 | 2.4 (2.3) / 2.4 (2.3) | 3.1 (3.3) | 17 / 22 | thin for its size, narrow land, noisy line, off the line, rough, thin flap, knife edge, thin end, curved line |
| nose | Loft | 2 (3.5) | 45 × 37 × 56 | 3 | 0.95 | 0.28 (0.6) / 1.42 (2.8) | at the top / between the ends | 4 / -4 | 0.28 / 1.53 / 0.31; 6.92 / 5.16 / 1.42 | 0.92 / 0.87 | 47 / 77 | 16 / 0 | 0 / 0 | 7 / 0 | 3.6 (2.1) / 3.4 (1.9) | 2.0 (3.5) | 3 / 25 | thin for its size, narrow land, would tip, noisy line, thin flap, knife edge, thin end |
| nose | Field | 2 (3.5) | 45 × 37 × 56 | 3 | 0.95 | 0.40 (0.8) / 1.43 (2.9) | at the top / between the ends | 6 / -1 | 0.40 / 1.40 / 0.44; 6.64 / 5.10 / 1.43 | 0.92 / 0.87 | 51 / 52 | 14 / 9 | 0 / 0 | 9 / 5 | 3.8 (2.1) / 3.4 (1.9) | 2.1 (3.7) | 2 / 25 | thin for its size, narrow land, would tip, noisy line, rough, thin flap, knife edge, thin end |
| scalp | Loft | 2 (1.3) | 155 × 82 × 124 | 14 | 0.76 | 0.00 (0.0) / 0.84 (1.7) | at the top / at the top | -4 / 12 | 0.00 / 0.00 / 0.00; 0.84 / 5.42 / 0.88 | 0.98 / 0.82 | 48 / 58 | 125 / 9 | 0 / 0 | 45 / 5 | 1.3 (2.0) / 2.2 (3.5) | 3.1 (2.0) | 20 / 15 | thin for its size, narrow land, sharp lip, thin flap, knife edge, thin end, curved line |
| scalp | Field | 2 (1.3) | 155 × 82 × 124 | 4 | 0.93 | 0.00 (0.0) / 0.65 (1.3) | at the top / between the ends | -1 / 11 | 0.00 / 0.00 / 0.00; 0.79 / 4.91 / 0.65 | 0.98 / 0.80 | 45 / 19 | 99 / 20 | 5 / 13 | 28 / 10 | 1.3 (2.0) / 2.2 (3.4) | 3.0 (1.9) | 20 / 14 | thin for its size, narrow land, rough, thin flap, knife edge, thin end, curved line |
| test_bolus_standard | Loft | 2 (1.4) | 132 × 50 × 139 | 1 | 0.99 | 0.27 (0.5) / 0.00 (0.0) | between the ends / at the base | 2 / - | 3.41 / 3.90 / 0.27; 0.76 / 0.00 / 0.00 | 0.93 / 0.91 | 49 / 47 | 10 / 31 | 0 / 0 | 10 / 25 | 2.0 (2.8) / 1.6 (2.2) | 3.2 (2.3) | 4 / 16 | thin for its size, narrow land, would tip, thin flap, knife edge, thin end |
| test_bolus_standard | Field | 2 (1.4) | 132 × 50 × 139 | 1 | 0.99 | 0.63 (1.3) / 0.00 (0.0) | between the ends / at the base | 0 / - | 3.41 / 3.96 / 0.63; 0.80 / 0.00 / 0.00 | 0.93 / 0.91 | 50 / 45 | 6 / 33 | 0 / 10 | 6 / 33 | 2.0 (2.7) / 1.6 (2.2) | 3.2 (2.3) | 3 / 15 | thin for its size, narrow land, would tip, thin flap, knife edge, thin end |

## What the pictures show

The sheets cannot be told from q-01's at a glance: the same faults in the same places (larynx_large's
was compared side by side). The figures move a little with the mould: on larynx_large's height field
the edges under 60° are 119 / 173 mm against 99 / 173 and the area under 1 mm made by the cut 1176 +
882 mm² against 963 + 852; chin's window through the mating face is not there; eye's land is just
over the narrow-land threshold where it was just under. A few verdict words sit on a threshold and
flip like that (the hole goes from chin and scalp, "off the line" comes on three splits); the rest are
the same.

## What it says

- The rebuild is true to the history, and the history no longer builds the saved mould. The body is
  where they part.
- A run on rebuilt moulds is the truer test of what the app does today, since there the cavity is the
  body the line is traced on. A run on the saved moulds is the test of the fixtures as they are. Round
  1's eight passes for the height field were on the saved moulds; built again at the same 2 mm it is six.
- So the gates want reading three ways from now on, and a change of wall is judged against this run
  and not against q-01.

## Kept

Kept, as the middle column. Nothing in the product was changed.
