# a-04 the combination: Track C's axis under the height field

Track A. Full eight-body run, every sweep, compared against a-01. Code: commit `84c47b3`, which is
`track/split-mould-c` at `3e89315` (attempt c-03, C's final) merged into this branch.

## Idea

Track C chooses the axis for what the surface built on it needs (`PartingAxisFit`), and gave it an
objective meant for a height field: fewest places where the line seen along the axis crosses itself or one
loop lies over another, then least length of line climbing past 45°, then nearest the line's fitted normal.
A height field through a line is at least as steep as the line climbs and cannot follow two stretches of it
that lie one over the other, so that axis should give a flatter face and a line followed more closely.
The coordinator's expectation, to be confirmed or refuted: on larynx_large the footprint crossings go from
9 to 1 and the realised line should come back onto the traced one; on scalp the line past 45° goes from
76 mm to 20 mm.

## What changed

- Merged Track C whole (taken from `track/split-mould-c`, nothing rewritten): `PartingAxisFit`,
  `PartingMeshAxisSource.LineFootprint`, `PartingMeshParameters.AxisFit`, the loft options
  (`PartingLoftOptions`), `PartingMeshThickening.ExtrudeFacingFolds`, their tests and C's three attempts.
  One conflict, in the scorecard's recipe, resolved keeping both sides.
- Scorecard recipe: C's for every swept flange (`LineFootprint`, objective `Loft`, `ExtrudeFacingFolds`,
  `SealBleedRing`, `LeastDoublingBack`). For this run the height field is on `LineFootprint` with objective
  `HeightField`. `FABOLUS_HEIGHTFIELD_AXIS` (`fitted` / `field` / `loft`) picks the height field's axis.
- New table in the report, "Height field: the axis it is built on, and the line along it".

## Result: refuted

Height field, three axes. `fitted` is a-01. `field` is this folder's scorecard. `loft` is from the probe on
the four bodies whose axis moves (ear, eye, nose and standard do not move under either objective and are
cell for cell a-01).

| body | axis off the fitted normal ° (field / loft) | line past 45° mm (fitted → field / loft) | verdict (fitted / field / loft) | % past 45° (fitted / field / loft) | slope median ° | off the traced line, mean / max mm |
|---|---|---|---|---|---|---|
| chin | 10.5 / 8.1 | 13.7 → 9.2 / 11.1 | PASS / PASS / PASS | 8.4 / 9.8 / 8.6 | 23.3 / 27.9 / 27.6 | 0.24 / 2.2, 0.24 / 2.3, 0.25 / 2.3 |
| larynx_large | 17.9 / 14.6 | 202 → 184 / 190 | PASS / PASS / PASS | 33.1 / 36.7 / 31.4 | 32.1 / 35.1 / 30.2 | 0.81 / 6.5, 1.55 / 14.4, 1.25 / 13.5 |
| larynx_small | 12.6 / 5.6 | 91.6 → 74.5 / 85.6 | PASS / **REFUSE (1 sliver)** / PASS | 14.8 / 16.1 / 13.3 | 28.1 / 31.5 / 29.5 | 0.38 / 3.3, 0.44 / 4.0, 0.40 / 3.1 |
| scalp | 9.6 / 9.6 | 76 → 20 / 20 | PASS / PASS / PASS | 9.2 / 9.1 / 9.1 | 28.4 / 29.0 / 29.0 | 0.17 / 1.6, 0.19 / 1.5, 0.19 / 1.5 |

Turned over, doubled over and pull overlap are 0 on every body on every axis.

- **The axis chosen for a height field makes the height field worse**: steeper on chin, larynx_large and
  larynx_small, no flatter on scalp, and larynx_small is refused for a sliver.
- **larynx_large**: crossings do go from 9 to 1, and the realised line gets further from the traced one, not
  nearer: 0.81 → 1.55 mm mean, 6.5 → 14.4 mm max, 10.5% → 16.4% of its length past 3 mm.
- **scalp**: the line past 45° drops from 76 mm to 20 mm and the face does not get flatter (9.2 → 9.1%).
  The loft on the same axis goes from 9.5% to 1.4%.
- The loft's axis is the better of the two moved ones: a little flatter than the fitted normal on the two
  larynx bodies (-1.5 and -1.7 points), level on chin and scalp, but the median slope rises on chin and
  larynx_small and larynx_large is parted further off its line.
- Cost of moving the axis, as C warned: height range along the pull, fitted → field: chin 29 → 38 mm,
  scalp 54 → 68, larynx_small 43 → 53, larynx_large 85 → 114.

Why length of line past 45° does not predict this surface. On scalp the steep area is 350 mm² "neither" to
75 mm² "line climb": most of it is not beside a climbing stretch of line. A membrane held to a wavy line
falls away from the crests and troughs of the line as steeply as the line climbs between them; a loft
leaves the line level and is steep only where the line climbs. So the height field's slope follows how far
the line ranges in height, which the fitted normal already minimises, and tilting away from it adds slope
everywhere to remove it from a few stretches. This is also what the loft does better on a gentle body. Making the
height field leave the line the same way was tried next (below) and does not work.

The loft, on C's recipe, in the same run (baseline → now): chin WARN → PASS (6.9 → 5.2% past 45°),
larynx_small REFUSE → PASS (15.7 → 13.7%), scalp PASS (9.5 → 1.4%), larynx_large REFUSE (cutter crosses
itself 918 times, one piece). Seven of eight, as C reported. Sweep and Bisector verdicts: see the scorecard.

Cavity (the body's own skin a half holds the wrong way round, % of body skin, this run): Loft / Field -
chin 5.2 / 5.7, ear 2.6 / 2.6, eye 6.8 / 6.7, larynx_small 4.3 / 8.0, nose 2.4 / 2.2, scalp 2.8 / 2.8,
standard 3.6 / 3.7; larynx_large Field 8.3 (9.0 on the fitted axis; the loft has no two halves to measure).
The least any height field could leave on larynx_large is 1.3% on this axis and 2.0% on the fitted one.
Track B measures the same hook its own way (3° threshold, 2 mm grid) and gets 6.9% on the recipe's axis and
4.9% on this one; the two measures are not reconciled. Either way it is a hook between a half and the
cast, not between the two halves.

## Track B's membrane against this one

B's membrane is flatter than a-01 on five bodies (chin 6.5 vs 8.4, larynx_small 11.1 vs 14.8, scalp 7.5 vs
9.2, eye 1.6 vs 2.1, ear 0 vs 0.1) and steeper on larynx_large (36.5 vs 33.1). B names three differences.
Each was tried in this builder, on all eight bodies, with the probe:

| B's difference | tried here as | % past 45° against a-01 | verdicts |
|---|---|---|---|
| each cell split along its flatter diagonal | the same (`flatter-diagonal`, not kept) | chin 8.3, eye 2.0, larynx_small 14.5 (better by 0.1-0.3); nose 0.6, scalp 9.5, larynx_large 33.2 (worse by 0.1-0.3) | all PASS |
| nodes pinned to a mean of the line's heights | a-03, held to the nearest point within 0 / 0.25 / 0.5 mm | at 0.25: chin 8.3, eye 1.8, nose 0.3, scalp 9.4; larynx bodies 37.0 and 14.7 | larynx bodies REFUSE at every setting; chin and scalp too at 0 |
| skins trimmed 2 mm back from the line | an edge with either end inside the body given no say (`rim-decoupled`, not kept) | chin 7.6, scalp 8.4 (better by 0.8); larynx_small 16.5, eye 2.4, nose 0.8, larynx_large 34.9 (worse) | larynx_large REFUSE (4 slivers) |

So the diagonal is not it: choosing the diagonal that climbs less does not lower the facet slopes that
matter. The other two each buy a little on chin and scalp and cost slivers on a larynx body. B's surface
gets its flatter figures together with a step this builder does not have or need: after its first cut it
sinks the sheet past the slivers (161 points, up to 16.6 mm on larynx_large). Nothing was taken from B.
The two patches are in `patches/` here, not in the tree; no GeometryEngine dependency was added.

## Kept?

- The merge: kept.
- The height field on the axis chosen for a height field: **not kept**. The recipe puts the height field
  back on the line's fitted normal (`AxisSource = PartingLine`), which is a-01, and leaves the swept flanges
  on C's axis. The two sweeps want different axes, so the recipe sets it per sweep.
- `PartingAxisObjective.HeightField` as it stands does not help a height field. That is C's code and stays
  as C left it; the finding is for whoever integrates.

## Tried after the run: cones on the line (not kept)

The reasoning above suggests a height field that leaves the line as a loft does: keep every node outside
the body and clear of the rim under the cones of a chosen slope opening upward from every point of the
line and over the ones opening downward, and let the membrane settle inside them
(`patches/outward-cones.patch`, with its unit test). Probe, all eight bodies, the fitted axis, % past 45°:

| body | a-01 | cones at 30° | cones at 20° |
|---|---|---|---|
| chin | 8.4 | 15.1 | 8.7 |
| ear | 0.1 | 0.1 | 0.1 |
| eye | 2.1 | 3.9 | 3.4 |
| larynx_large | 33.1 | 35.9 | 32.8 |
| larynx_small | 14.8 | 20.8 | 18.1 |
| nose | 0.4 | 1.0 | 0.9 |
| scalp | 9.2 | 9.9 | 9.1 |
| standard | 0 | 0 | 0 |

All PASS, none flatter by more than 0.3 of a point, five steeper. A membrane is already the surface of
least mean slope through the line; cones that do not cross pin it near the line's height for longer, and
it then has to make up the difference over a shorter distance. At 20° most cones cross, which frees the
surface, and it goes back to being the membrane. Taken out of the tree.

## Where that leaves the slope

With the line held and one height per place, the plain membrane on the line's fitted normal is the
flattest of everything tried: two other axes (this attempt), a slope charge (a-02), a tighter or a looser
hold on the line (a-03, a-02), another diagonal, a decoupled rim and cones (this attempt). What is left
is the line. Letting go of it where it is steep (a-02) buys 3 points on chin and costs slivers on both
larynx bodies and on scalp; that trade is the owner's.

## Next

- The app: offer the sweep (`PartingSplitViewModel.OfferedSweeps`) and decide its default.
- Rim departure at a finer grid: `HeightFieldCellMm = 0.5` was never run.
