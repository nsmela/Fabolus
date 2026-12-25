# 10-combined: the three tracks merged, scored on the recipe the app now uses

Full eight-body run on `feat/split-mould` after merging tracks A and C (`track/split-mould-a`, which
already carried C) and the bisector fix from track B (`track/split-mould-b-sidesolid`), with the
scorecard's recipe set to mirror `PartingSplitViewModel`. Compared against `00-baseline`.

## What is in it

| from | what | how the app uses it |
|---|---|---|
| A | `PartingMeshSweep.HeightField`: a membrane over the pull axis, held to the line and between the body's skins, cut a half at a time with clean prisms | a fourth choice under Parting Mesh, "Height field" |
| C | `PartingMeshAxisSource.LineFootprint`: the axis the line's footprint is simplest from | on for the loft and the marching sweep |
| C | `PartingLoftOptions.SealBleedRing`: the loft's ring kept inside a thin wall | on |
| C | `PartingMeshThickening.ExtrudeFacingFolds`: thickening that faces every face at a fold | on for every thin cutter |
| B | `PartingSplitMethod.SideSolid`: the bisector cut by its own level-set solid | on for "Halfway between the skins" |

Two things differ from the tracks' own last runs (a-05, c-03), both to match the view:

- The bisector rows are on the line's fitted normal, not the footprint's axis. C measured it fouling
  more on three bodies on the footprint's axis.
- The loft's centre is the mean of the line, not `LeastDoublingBack`. That option only moves
  larynx_large, which the loft does not part either way.

## Result

Verdict per body and parting mesh. "Bisector, solid" is the bisector as the app now cuts it; the plain
"Bisector" row is the old thickened sheet, kept for comparison.

| body | Loft, baseline | Loft | Field | Sweep | Bisector, solid | Bisector, baseline |
|---|---|---|---|---|---|---|
| chin | WARN | PASS | PASS | WARN | WARN | REFUSE |
| ear | PASS | PASS | PASS | PASS | PASS | REFUSE |
| eye | PASS | PASS | PASS | PASS | WARN | REFUSE |
| larynx_large | REFUSE | REFUSE | PASS | REFUSE | WARN | REFUSE |
| larynx_small | REFUSE | PASS | PASS | REFUSE | WARN | REFUSE |
| nose | PASS | PASS | PASS | PASS | PASS | REFUSE |
| scalp | PASS | PASS | PASS | PASS | WARN | REFUSE |
| standard | PASS | PASS | PASS | REFUSE | PASS | PASS |

- **Field: eight of eight.** Two pieces, 0 specks, 0 cutter crossings, 0 mm² turned over, 0 mm²
  doubled over, 0 mm³ overlap when pulled, on every body. larynx_large parts 60.0 / 39.9.
- **Loft: seven of eight**, up from five, and none with a warning. larynx_large comes back in one
  piece (99.6%) with 3730 cutter crossings and is refused, as it should be.
- **Bisector, solid: none refused**, where seven were. Its surface is unchanged, so five still warn.

Mating face past 45° (% of area) and p90 slope (°):

| body | Loft, baseline | Loft | Field |
|---|---|---|---|
| chin | 6.9 / 38.1 | 5.2 / 37.4 | 8.4 / 42.8 |
| ear | 0.2 / 9.8 | 0.2 / 9.8 | 0.1 / 9.7 |
| eye | 3.2 / 29.8 | 3.2 / 29.8 | 2.1 / 25.1 |
| larynx_large | 37.9 / 80.5 (refused) | 35.0 / 77.8 (refused) | 33.1 / 67.7 |
| larynx_small | 15.7 / 51.0 (refused) | 13.7 / 49.4 | 14.8 / 49.1 |
| nose | 0 / 30.6 | 0 / 30.6 | 0.4 / 30.2 |
| scalp | 9.5 / 44.2 | 1.4 / 42.0 | 9.2 / 44.1 |
| standard | 0 / 15.3 | 0 / 15.3 | 0 / 12.5 |

## What the pictures show

- `larynx_large-flange.jpg`: the loft row is magenta from end to end and its cut is one yellow block.
  The bottom row (HeightField) is green over most of the footprint with red where the two horns rise,
  no magenta, and the cut tile shows two pieces; the fouling tile is clean.
- `larynx_small-flange.jpg`: the loft and the height field both give two pieces with no magenta. The
  marching sweep and both bisector rows still show magenta against the axis.
- `chin-flange.jpg`: the loft's fold at the notch is gone (no magenta in the top row).
- In every HeightField row the white line (where the body is really parted) lies on the blue traced
  line except at the tightest corners.

## Kept?

Yes. This is the state of the branch.

## Not covered by this run

- The view was not driven by hand. Its recipe is pinned by `PartingSplitViewModelTests` and put through
  the call Apply makes by `PartingSplitRecipeEndToEndTests.TheViewsOwnRecipePartsASavedMould_WithNothingToWarnOf`.
- The delta against the baseline marks new rows (Field; Bisector, solid) as changes from nothing.
