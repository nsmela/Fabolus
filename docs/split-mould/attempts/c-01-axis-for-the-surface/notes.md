# c-01: choose the axis for the surface, not for the line's plane

## Idea

Every sweep builds its surface across one axis, and until now that axis was the best-fit normal of
the outer loop: the direction the loop encloses most area from. Nothing about that direction says
the loop's footprint is simple from it. Where the line overhangs itself by a few degrees (chin's
notch) the footprint crosses itself, the loft's bearing map runs backwards, and the flange folds.
So look at the directions round the fitted normal and take the one the line is best seen from.

## What changed

- `PartingAxisFit` (new, `src/Fabolus.Core/Geometry`): pure geometry on the line, no body, no
  engine. `Score(line, axis)` gives footprint crossings, back-steps and backward bearing about the
  footprint's mean (the loft's centre), length of line climbing past 45°, steepest climb, height
  range, tilt from the fitted normal. `Choose(line, options)` searches a cone (20° by default, 400
  directions on a spiral, two refinements, deterministic) and eliminates in order: fewest
  crossings, least backward bearing, least length past 45°, lowest steepest climb, nearest the
  fitted normal.
- `PartingMeshAxisSource.LineFootprint` (new enum value) and `PartingMeshParameters.AxisFit`;
  `ResolveAxis` uses them. Defaults are untouched; the scorecard recipe turns it on.
- Scorecard: three added line columns (length past 45°, axis off the fitted, and what the line
  looked like along the fitted axis). No existing column changed meaning.
- `SplitMouldLineStudy` (diagnostic): the axis landscape per body, where a thickened cutter crosses
  itself, where a seal is breached.

## Result against the baseline

Line, outer loop (fitted axis → chosen axis):

| body | axis moved ° | crossings | back-steps | steepest climb ° | length past 45° mm | height range mm |
|---|---|---|---|---|---|---|
| chin | 8.2 | 1 → 0 | 1 → 0 | 80 → 79 | 13.7 → 11.1 | 29.4 → 33.8 |
| ear | 3.6 | 0 | 0 | 25 → 21 | 0 | 6.7 → 8.3 |
| eye | 16.4 | 0 | 0 | 64 → 48 | 4.4 → 6.2 | 12.4 → 22.8 |
| larynx_large | 14.6 | 8 → 1 (all loops 9 → 1) | 322 → 327 | 85 → 89 | 202 → 173 (+17 on the hole loop) | 84.9 → 105.2 |
| larynx_small | 5.3 | 0 | 2 → 1 | 88 → 83 | 91.6 → 85.7 (all loops) | 43.1 → 42.3 |
| nose | 10.3 | 0 | 0 | 44 → 42 | 0 | 14.5 → 14.4 |
| scalp | 9.6 | 0 | 0 | 59 → 50 | 76 → 20 | 54.3 → 67.9 |
| standard | 4.3 | 0 | 0 | 35 → 31 | 0 | 13.2 → 18.5 |

MouldLoft:

| body | verdict | turned over mm² | doubled over mm² | overlap mm³ | seal | cutter crossings | % past 45° |
|---|---|---|---|---|---|---|---|
| chin | WARN → **PASS** | 7.3 → 0 | 1 → 0 | 0.4 → 0 | ok | 0 | 6.9 → 5.9 |
| ear | PASS | 0 | 0 | 0 | ok | 0 | 0.2 → 0 |
| eye | PASS | 0 | 0 | 0 | ok | 0 | 3.2 → **7.7 (worse)** |
| larynx_large | REFUSE | 6868 → 7553 | 5559 → 9005 | 882 → not measured | - | 4066 → 5474 | 37.9 → 35 |
| larynx_small | REFUSE | 7.9 → 0 | 0.5 → 0 | 0 | 2 breached | 75 → 71 | 15.7 → 14 |
| nose | PASS | 0 | 0 | 0 | ok | 0 | 0 |
| scalp | PASS | 0 | 0 | 0 | ok | 0 | 9.5 → 1.4 |
| standard | PASS | 0 | 0 | 0 | ok | 0 | 0 |

Other sweeps: no verdict changed. chin/Sweep turned over 44.9 → 8.2 mm², eye/Bisector overlap
55.1 → 9.8 mm³; larynx_small's Sweep and Bisector moved a few percent either way.

## What the pictures show

`chin-flange.jpg`: the loft is green and yellow all round, red only on the two corners where the
line drops into the notch; no magenta anywhere; two pieces, nothing fouling. That is the first
success criterion for chin met by the axis alone.

## What is the line's fault and what is not (measured, `SplitMouldLineStudy.AxisLandscape`)

- chin: the crossing and the back-step were the **axis's** fault. 8° away the same line is a simple
  loop that never runs backwards.
- larynx_small: its back-steps are the **loft's centre**, not the line. From the mean of the points
  one segment (two along the fitted axis) runs backwards by a hundredth of a degree; a grid of
  other centres finds ones it does not run backwards from at all.
- larynx_large: **the body**. No direction within 45° of the fitted normal clears the footprint (1
  crossing at best) and no centre sees it whole: the best centre anywhere still has 70 to 89
  segments running backwards, 18° to 22° in all. It is a crescent; a bearing map from one centre
  cannot be one-to-one on it.

## Kept or not

Kept, with one correction due. The last criterion, lowest steepest climb, moved the axis on bodies
that had nothing to gain: eye went 16° for a steepest segment of 48° instead of 64°, and its flange
is steeper for it (7.7% past 45° against 3.2%), because the tilt nearly doubled the height the line
ranges over. ear, nose and standard were moved 4° to 10° for nothing measurable. scalp is the case
that pays: 56 mm less line past 45°, flange 9.5% → 1.4%.

## Next

- Drop the steepest-climb criterion so the axis only leaves the fitted normal for a crossing, a
  back-step, or length past the limit, and state the objective for a height-field surface
  separately (back-steps only matter to the loft's bearing map).
- larynx_small is refused on two counts the axis cannot touch: the seal (two points of the loft's
  bleed ring where the body is about 1 mm thick and the ring goes 2.5 mm in) and the cutter (67 of
  the crossings lie along 12 points of the outer loop where the body faces the loft's centre, so
  the loft leaves the line into the body and the bled strip lies back against it at 30°; the
  thickening then moves the fold's vertices through the smaller faces). Both next.
