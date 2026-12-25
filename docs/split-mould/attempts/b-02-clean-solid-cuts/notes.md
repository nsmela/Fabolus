# b-02: cut with clean solids, and what a height field cannot follow

Track B, second recorded attempt. Full eight-body run, every sweep. Two new scorecard rows:
**Bisector, solid** and **Membrane**. The three existing rows are cell for cell the baseline
(`scorecard-delta.md`: 0 better, 0 worse).

The run was made at commit `2ae6e19`. The commit that carries this folder differs from it in one
thing that touches no verdict: how undercut columns are counted (see "What a height field cannot
follow"). The axis scan below (`axis-scan.txt`) was run with the code as committed here.

## Idea

b-01 found that the bisector's level-set solid is sound on all eight bodies, and that both refusals
(not a clean closed solid, crosses itself) are made afterwards: by stripping the solid to an open sheet
and by thickening that sheet along its normals. So do neither.

1. **Bisector, solid.** Cut the mould with the level-set solid itself: one half is `mould - solid`, the
   other is `mould ∩ solid`. Nothing is stripped, nothing is thickened, nothing is repaired.
2. **Membrane.** The bisector is still blind to the pull axis, so its surface turns over. A surface with
   one height over each point of the plane across the axis cannot. Build that surface from the same
   information the bisector uses (the two skins the line divides the body into) and thicken it by
   sliding it along the axis, which cannot cross itself either.

## What changed

- `PartingSplitMethod.SideSolid` (appended). `PartingMeshFeature.GenerateSideSolid` returns the
  bisector's closed solid; `SplitBySideSolid` cuts with it; `CutMouldReporting` and the replay
  `SplitMould` route to it. Only `PartingMeshSweep.SkinBisector` has such a solid; any other sweep is
  refused with `Split.NoSideSolid`.
- `PartingMeshThickening.AlongAxis` (appended): the sheet slid half the gap each way along the axis,
  through GeometryEngine `Modifiers.Thicken` (GE commit `5863e0a`, branch `feat/split-mould-b`), which
  refuses a sheet that is not a height field over that direction instead of thickening it through
  itself.
- `SkinBounds` / `PartingGrid` (new, standalone): for an axis and a grid over the footprint, a floor
  and a ceiling for each column from the body's two skins, and the columns where the body is undercut
  along the axis. Builds no surface.
- `PartingMeshSweep.SkinMembrane` (appended), `PartingMeshParameters.MembraneCellMm` (1.0):
  `SkinMembrane`, a membrane over that grid, pinned by the line, held between the bounds.
  `SinkSheetAlongAxis`: where the first cut leaves a sliver, the sheet is moved along the axis to the
  sliver's far side, each point in its own column.
- Scorecard: rows `SkinBisectorSolid` and `SkinMembrane`; a table of what the membrane could not
  follow. Diagnostics `SkinMembraneSweep`, `SkinAxisScan`.
- Tests: `SideSolidSplitTests` (7), `SkinMembraneTests` (11), real engine.
- Taken from Track C, unchanged: `src/Fabolus.Core/Geometry/PartingAxisFit.cs` as at `29689d2`, used
  only by the `SkinAxisScan` diagnostic to score the directions the line alone would pick.
- No default of `PartingMeshParameters` or `PartingLineParameters` changed.
- `build/geometryengine.sha` is not moved. The membrane route needs GE `5863e0a`; the side-solid route
  needs nothing new from GeometryEngine.

### What "the cutter" is under `PartingSplitVerification.Checked`

**Side solid.** The solid is the tool both booleans are given, so it stands where the cutter does:

- `CheckCutter(solid)`: closed, manifold, no self-intersection. Same check, same tolerance, same
  refusals (`Split.CutterNotSolid`, `Split.CutterCrossesItself`).
- Seal: a closed solid has no open edge to breach. The scorecard shows `n/a`, as it does for the
  bisector today.
- Pieces: the components of `mould - solid` and of `mould ∩ solid` together go to `CheckPieces`
  unchanged: exactly two substantial pieces, no slivers, each at least a twentieth of the mould,
  each watertight and manifold, the mould's own surface unchanged.
- Volume: nothing is removed, so the balance is `mould = pieces` with a kerf of exactly zero. The
  kerf is passed in as 0 rather than measured; the check and its tolerance are the same.
- Warnings: turned over and doubled over are measured on the solid's own surface where it lies in
  mould material; overlap when pulled is measured on the two halves as before.
- The halves meet with no gap at all. The recipe's `Depth` is not used on this route.

No gate is skipped and no tolerance was touched.

**Membrane.** The slab the sheet is slid into is the cutter; `CheckCutter` and `CheckPieces` run on it
as on any other. The seal check for a sheet that spans the whole mould asks the one thing that can
go wrong with it: every point of its outer edge must be outside the mould and outside the body
(`Split.StopsShort` otherwise). A cutter re-made after sinking is checked again before it is used.

## Result: verdicts

Baseline bisector → bisector cut with its own solid, and the membrane, against the baseline loft.

| body | Bisector (baseline) | Bisector, solid | Membrane | Loft (baseline) |
|---|---|---|---|---|
| chin | REFUSE, cutter not a solid | WARN | PASS | WARN |
| ear | REFUSE, cutter not a solid | PASS | PASS | PASS |
| eye | REFUSE, cutter not a solid | WARN | PASS | PASS |
| larynx_large | REFUSE, 41 crossings | WARN | PASS | REFUSE, 4066 crossings, 99.6 / 0.1 |
| larynx_small | REFUSE, not a solid, 260 crossings | WARN | PASS | REFUSE, seal breached, 75 crossings |
| nose | REFUSE, not a solid, 11 crossings | PASS | PASS | PASS |
| scalp | REFUSE, not a solid, 19 crossings | WARN | PASS | PASS |
| test_bolus_standard | PASS | PASS | PASS | PASS |

On every body and both new rows: two pieces and no slivers, both halves watertight and manifold,
cutter a clean closed solid with 0 crossings, volume error 0, mould surface unchanged.

## Result: separability

Turned over mm² / doubled over mm² / overlap when pulled mm³.

| body | Bisector (baseline) | Bisector, solid | Membrane | Loft (baseline) |
|---|---|---|---|---|
| chin | 309.6 / 45.3 / 72 | 309.6 / 45.3 / 87.1 | 0 / 0 / 0 | 7.3 / 1 / 0.4 |
| ear | 0 / 0 / 0 | 0 / 0 / 0 | 0 / 0 / 0 | 0 / 0 / 0 |
| eye | 108.2 / 14.5 / 55.1 | 108.2 / 14.5 / 65 | 0 / 0 / 0 | 0 / 0 / 0 |
| larynx_large | 2189.5 / 303.3 / 2172.9 | 2189.5 / 303.3 / 2340.4 | 0 / 0 / 0 | 6868.5 / 5559.3 / 881.6 |
| larynx_small | 1122.3 / 260.8 / 1000.5 | 1122.3 / 260.8 / 1071.6 | 0 / 0 / 0 | 7.9 / 0.5 / 0 |
| nose | 0 / 0 / 0 | 0 / 0 / 0 | 0 / 0 / 0 | 0 / 0 / 0 |
| scalp | 313.7 / 39.8 / 27.2 | 313.7 / 39.8 / 46 | 0 / 0 / 0 | 0 / 0 / 0 |
| test_bolus_standard | 0 / 0 / 0 | 0 / 0 / 0 | 0 / 0 / 0 | 0 / 0 / 0 |

The side-solid cut changes whether the bisector's split is returned, not its shape: the surface is the
same level set, so it turns over exactly as much as before, and the halves foul slightly more when
pulled because there is no 0.1 mm kerf between them any more. The warnings on five bodies are real.
On larynx_large the two halves it returns are 57.5 / 42.5 % and hook by 2340 mm³; see
`larynx_large-SkinBisectorSolid-separability.jpg`.

## Result: mating face slope

Median ° / p90 ° / % of area past 45°.

| body | Bisector and Bisector, solid | Membrane | Loft (baseline) |
|---|---|---|---|
| chin | 70.5 / 87.7 / 97.4 | 21 / 39.8 / 6.5 | 21 / 38.1 / 6.9 |
| ear | 16.9 / 30 / 2.2 | 4.3 / 8.5 / 0 | 5.2 / 9.8 / 0.2 |
| eye | 27.6 / 81.9 / 31 | 13.1 / 24.4 / 1.6 | 13.2 / 29.8 / 3.2 |
| larynx_large | 55.4 / 87.1 / 68.6 | 34.3 / 83.7 / 36.5 | 31.8 / 80.5 / 37.9 |
| larynx_small | 49.4 / 82.8 / 54 | 28.4 / 45.9 / 11.1 | 26.2 / 51 / 15.7 |
| nose | 20.3 / 39.5 / 5.8 | 13.6 / 29.3 / 0.4 | 16.5 / 30.6 / 0 |
| scalp | 71.6 / 85.9 / 92.8 | 27.2 / 41.5 / 7.5 | 28.3 / 44.2 / 9.5 |
| test_bolus_standard | 14.9 / 28.5 / 4.1 | 6.3 / 12.5 / 0 | 7.5 / 15.3 / 0 |

On area past 45° the membrane is at or under the loft on seven bodies; on nose it has 0.4% where the
loft has none. Its median is higher than the loft's on the two larynx bodies, and its p90 on chin and
larynx_large.

### Against Track A's height field

Track A reached the same surface independently (`HeightField`, attempt a-01). Mating-face area past
45°, this membrane vs A's a-01 field: chin 6.5 vs 8.4, ear 0 vs 0.1, eye 1.6 vs 2.1, larynx_large 36.5
vs 33.1, larynx_small 11.1 vs 14.8, nose 0.4 vs 0.4, scalp 7.5 vs 9.2, standard 0 vs 0. Flatter on five,
steeper on larynx_large.

I have not isolated which choice does it; no experiment here turns one off at a time. The differences
I can see between the two builders, in the order I would test them:

1. **The quad's diagonal.** Each grid cell is split along whichever diagonal climbs less, so the pair
   of facets is the flatter of the two possible. A's cells are all split the same way. The scorecard
   measures slope per facet, so this alone lowers the numbers wherever the surface twists.
2. **How the line holds the nodes.** Here every corner of a cell the line passes through is pinned to
   one height, the mean of the line's heights weighted by how close each sample is to that corner. A
   holds a node within the range of heights the line has within a cell of it, which is wide where the
   line climbs.
3. **The skins are trimmed 2 mm back from the line before they bound anything**, so beside the line the
   sheet answers to the line alone and is not pushed by two skins a hair apart.

Why larynx_large is steeper here, probably: where two strands of the line lie over one column (58.6 mm
apart at the worst) the pin is their mean, the sheet makes a cliff between them, and sinking then
moves 161 points up to 16.6 mm. Not measured.

## What a height field cannot follow

From the scorecard's membrane table (1 mm grid, the recipe's axis):

| body | line strands over one column, mm apart | line more than 0.5 mm off the sheet, mm of its length | skin cast by the wrong half, mm² (of the skins) | points moved past slivers (furthest mm) |
|---|---|---|---|---|
| chin | 7 | 10.2 of 292, worst 2.8 | 0 of 12112 | 12 (0.8) |
| ear | 0.7 | 0 of 260 | 0 of 9947 | 0 |
| eye | 2.9 | 0 of 175 | 0 of 3987 | 0 |
| larynx_large | 58.6 | 147.6 of 972, worst 31.9 | 602 of 40230 (1.5%), deepest 48.7 mm | 161 (16.6) |
| larynx_small | 5.8 | 5 of 499, worst 1.2 | 5 of 11454 | 149 (3.4) |
| nose | 1.7 | 0 of 169 | 0 of 5257 | 0 |
| scalp | 3.1 | 0 of 500 | 0 of 39936 | 0 |
| test_bolus_standard | 1.4 | 0 of 415 | 0 of 31058 | 0 |

**Undercut columns.** The table in `scorecard.md` reports 63 undercut columns on larynx_large and 11
on larynx_small. Those were counted from the bounds as the membrane uses them, which are deliberately
cautious by a column's width, so the count grew with the caution. Counted from the skin standing in
each column itself (the code as committed here): **larynx_large 23 columns, 23 mm², the lower skin up
to 49.3 mm above the upper; every other body 0.** So on seven bodies the two skins never lie over
each other along the recipe's axis, and on larynx_large they barely do. What stops a height field
following larynx_large is not the skins overlapping. It is the line: 15% of its length is more than
0.5 mm off the sheet, its footprint crosses itself nine times (Track C's count), and strands of it lie
up to 58.6 mm apart over one column. One height cannot be on both.

**Why slivers.** Where the line climbs a wall that is close to parallel to the axis, the sheet beside
it is a steep ramp lying almost in the wall, and the cut leaves slivers 0.01 to 0.3 mm thick between
them. Halving the grid to 0.5 mm made them smaller and did not remove them. They are cleared by moving
the sheet along the axis past each one; without that step chin, larynx_small and larynx_large were
refused (`Split.Specks`, 2, 9 and 19 slivers).

### Does any axis clear larynx_large?

`SkinAxisScan` (`axis-scan.txt`): 244 directions in a 45° cone round the line's fitted normal, membrane
on a 2 mm grid, nothing cut. For each: skin left on the wrong side of the sheet, and **hooked as
parted**, the cavity area a half would have to be dragged through the cast to leave (its normal leans
more than 3° against that half's pull). The 2 mm grid is for ranking directions; its areas run higher
than the 1 mm figures above.

| body | recipe's axis: wrong side mm² / hooked mm² (% of skins) | best the cone offers for hooked | directions with nothing on the wrong side and no undercut |
|---|---|---|---|
| chin | 4 / 199 (1.6%) | 134 (1.1%) at 42°; 152 (1.3%) at 28.5° keeping the sheet flat | 6 of 244 |
| ear | 0 / 5 (0.0%) | 0 at 10° | 243 |
| eye | 0 / 42 (1.1%) | 31 (0.8%) at 22° | 142 |
| larynx_large | 1198 / 2757 (6.9%) | 1653 (4.1%) at 27° | **0** |
| larynx_small | 75 / 331 (2.9%) | 230 (2.0%) at 6.6° | **0** |
| nose | 0 / 2 (0.0%) | 1 at 7° | 190 |
| scalp | 0 / 243 (0.6%) | 233 (0.6%) at 17° | 35 |
| test_bolus_standard | 0 / 452 (1.5%) | 96 (0.3%) at 15° | 237 |

larynx_large, the directions worth naming:

| direction | off the fitted normal | skin on the wrong side mm² | hooked as parted mm² | line off the sheet mm | line's footprint crossings |
|---|---|---|---|---|---|
| line's fitted normal (the recipe today) | 0° | 1198 | 2757 (6.9%) | 229 | 9 |
| line alone, for a height field (Track C) | 17.9° | 1995 | 1978 (4.9%) | 145 | 1 |
| line alone, for a loft (Track C) | 14.6° | 1653 | 2186 (5.4%) | 180 | 1 |
| the direction the body was extruded along | 22° | 331 | 2284 (5.7%) | 198 | 3 |
| least hooked | 26.6° | 2397 | 1653 (4.1%) | 104 | 2 |
| least skin on the wrong side | 38.5° | 180 | 1982 (4.9%) | 171 | 2 |

**No direction within 45° clears larynx_large.** Over the whole cone a half is left hooked on 4.1% to
16% of the cavity, and at least 180 mm² of skin is cast by the wrong half. So no rigid two-piece mould
pulled along one axis follows this line on this body. The same holds for larynx_small at a smaller
scale (2.0% at best).

The least-bad compromise is a choice between two things that pull opposite ways:

- **Keep the line, accept the hook.** Tilt 18 to 27° from the fitted normal (Track C's height-field
  axis is in this range). Hooked area drops from 6.9% to 4.1 to 4.9%, and the sheet follows more of the
  line (229 mm off it down to 104 to 145 mm). More skin is cast by the wrong half.
- **Let the surface leave the line.** At 38.5° only 180 mm² of skin ends on the wrong side, with the
  same 4.9% hooked, but it is a long way from the plane the line lies nearest and the mould is taller
  for it.

Either way the remaining hook is in the cast, not between the halves: with a height field the halves
themselves part with nothing fouling (0 mm³ on all eight). A flexible cast comes off 4 to 5% of
undercut; a rigid one would need the line moved, which is Track C's subject, or a third piece.

On the other six bodies the recipe's axis already leaves nothing on the wrong side; standard and chin
could shed some hooked area by tilting (1.5% to 0.3%, 1.6% to 1.3%), at the cost Track C measured for
leaving the fitted normal.

## Kept?

- **Side solid: kept, for merging.** It is the only legal route for the bisector, it needs nothing from
  GeometryEngine, and it turns seven refusals into two passes and five honest warnings. It does not
  make the bisector a good parting surface: the warnings are large on both larynx bodies.
- **Membrane: kept on this branch as an independent confirmation, not for merging.** The coordinator
  has chosen Track A's `HeightField` as the one height-field builder. This one reached the same result
  by a different route (pinned nodes, cautious bounds, sinking past slivers, a slab from GeometryEngine)
  and passes all eight. It is not developed further.
- **The measurements above: kept.** They are the part of this attempt that outlasts its code.

## Doubts

- The membrane's verdicts depend on the sinking step. It is the height-field form of the speck
  clearing the loft already has, but on larynx_large it moves 161 points by up to 16.6 mm, which is a
  visible change to the surface, not a touch-up.
- "Hooked as parted" uses a 3° threshold and a 2 mm grid. Track A's cavity-undercut table measures the
  same thing with its own definition and gets larger percentages (larynx_large 9.0%); the two have not
  been reconciled.
- The scan stops at 45° from the fitted normal. Nothing beyond that was looked at.
- The diagonal, pinning and trimming differences from Track A are named, not measured.

## Next

Nothing further on this track's membrane. For integration: `SideSolid` goes in on its own branch
(`track/split-mould-b-sidesolid`), without the membrane, `SkinBounds`, `AlongAxis` or GeometryEngine's
`Thicken`.
