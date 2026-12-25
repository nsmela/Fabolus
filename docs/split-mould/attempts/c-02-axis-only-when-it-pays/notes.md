# c-02: move the axis only when it pays, and say what it is being chosen for

## Idea

c-01 chose the axis on four things in turn: footprint crossings, doubling back, length of line past
45 degrees, and the steepest single climb. The last one was a mistake. It moved the axis on four
bodies that had nothing wrong with them (ear 3.6, nose 10.3, standard 4.3, eye 16.4 degrees) to shave
a few degrees off one segment, and on eye the flange built on the moved axis was steeper for it (7.7%
of it past 45 degrees against 3.2%). The line's fitted normal is the direction the line ranges least
in height from; every degree away from it costs slope everywhere else, so it should only be left for
something that is actually wrong.

The coordinator also asked for the axis fit to say what it is choosing for, because a height-field
surface and the loft do not want the same thing.

## What changed

- `PartingAxisFit.Best`: the steepest-climb criterion is gone (`ClimbToleranceDeg` with it). The
  steepest climb is still reported in the score.
- `PartingAxisObjective { Loft, HeightField }` on `PartingAxisOptions.Objective`:
  - `Loft` (default, what the recipe uses): crossings, then doubling back about the footprint's
    centre, then length past the limit, then nearest the fitted normal.
  - `HeightField`: crossings, then length past the limit, then nearest the fitted normal. No centre,
    so no doubling back.
  - Both now count one loop's footprint crossing another's (`PartingAxisScore.FootprintOverlaps`) with
    a loop crossing itself. Two loops over one place is two heights over one place for a height
    field, and a hole patch through the loft for the loft.
- Scorecard: a new sheet per body, `<id>-axis.jpg`: the line against the axis in force, red where it
  climbs past 45 degrees; down the axis, down the fitted normal, from two sides across the axis, and
  close on the steepest stretch. This is the picture of what no surface through this line on this
  axis can be flatter than. (The captions on this attempt's sheets run into each other; shortened for
  the next.)
- Compiled in but switched off in the recipe, so not part of this run's numbers: the loft options
  (`PartingLoftOptions`), fold-facing thickening (`PartingMeshThickening.ExtrudeFacingFolds`), and
  their tests. They are the next attempt.

## Result against the baseline (MouldLoft)

| body | axis off fitted | verdict | % past 45° | turned over mm² | doubled over mm² | overlap mm³ | cutter crossings |
|---|---|---|---|---|---|---|---|
| chin | 8.0° | WARN → **PASS** | 6.9 → 5.2 | 7.3 → 0 | 1 → 0 | 0.4 → 0 | 0 |
| ear | 0° | PASS | 0.2 | 0 | 0 | 0 | 0 |
| eye | 0° | PASS | 3.2 (c-01: 7.7) | 0 | 0 | 0 | 0 |
| larynx_large | 14.6° | REFUSE | 37.9 → 35 | 6868 → 7553 | 5559 → 9005 | - | 4066 → 5474 |
| larynx_small | 5.3° | REFUSE (seal) | 15.7 → 14 | 7.9 → 0 | 0.5 → 0 | 0 | 75 → 71 |
| nose | 0° | PASS | 0 | 0 | 0 | 0 | 0 |
| scalp | 9.6° | PASS | 9.5 → 1.4 | 0 | 0 | 0 | 0 |
| standard | 0° | PASS | 0 | 0 | 0 | 0 | 0 |

The line (baseline → now): footprint crossings chin 1 → 0, larynx_large 9 → 1; length past 45 degrees
chin 13.7 → 11.1 mm, scalp 76 → 20 mm, larynx_large 202 → 190 mm, larynx_small 91.6 → 85.7 mm, eye
4.4 (unchanged; c-01 had made it 6.2); steepest climb scalp 59 → 50, larynx_small 88 → 83,
larynx_large 85 → 89 (worse), chin 80 (unchanged).

Ear, eye, nose and standard are now cell for cell the baseline, which is the point. Chin and scalp
keep everything c-01 gained. 64 cells better than the baseline, 45 worse; the worse ones are
larynx_large (below) and height range, which grows on every body whose axis moves (chin 29 → 34 mm,
scalp 54 → 68 mm): that is the cost stated, a taller mould along the pull for a flatter flange.

The other sweeps: no verdict changes. SurfaceSweep on chin fouls less when pulled (4 → 2.3 mm³).
The bisector fouls more on three bodies (larynx_large 2173 → 3063, larynx_small 1000 → 1057, scalp
27 → 30 mm³); it was refused on all three before and still is.

## What is wrong with it

- **chin keeps one back-step.** The scorecard counts 1 where c-01 had 0. It is under a hundredth of a
  degree, and `BackwardToleranceDeg` lets a direction with that much through as equal to one with
  none; with the steepest-climb rule gone, the nearer direction now wins. None and a little are not
  the same thing for a loft. Next attempt: where some direction has no back-step at all, only such
  directions stay.
- **larynx_large is worse on the loft, not better.** The axis that removes eight of its nine
  footprint crossings turns more of the loft over (6868 → 7553 mm²) and crosses the cutter more
  (4066 → 5474). The footprint still has 327 back-steps about its centre and there is no direction
  within 45 degrees that has fewer than 70. This body is a crescent; the axis cannot make a loft about
  one centre work on it. See the `larynx_large-axis.jpg` sheet: 190 mm of the line is red whichever
  way it is looked at.
- **larynx_small is still refused**, for the seal (2 points) and the cutter (71). Neither is the
  axis's; both are the next attempt.

## Kept?

Yes. `AxisSource = LineFootprint` stays on in the recipe with the default (`Loft`) objective.

## Next

c-03: the loft's own faults. Seal the bleed ring against the body where the wall is thinner than the
bleed; thicken along the direction that faces every face at a fold instead of the area-weighted
normal (measured in a scratch harness: larynx_small's cutter 71 → 0, chin's swept cutter 6 → 0); make
"no back-step" strict in the axis choice.
