# Split mould (parting split): what was tried, what failed, where it stands

Written 2026-12-24 on `feat/split-mould`. The code described is commit `9acc9a8`; the two commits after it add only `docs/split-mould/` and one line of `mkdocs.yml`. This was a read-only review: I built nothing and ran nothing.

How each claim is sourced:

| Tag | Meaning |
|---|---|
| **[code]** | Read in the source today, at `9acc9a8`. |
| **[baseline]** | `docs/split-mould/attempts/00-baseline/` (`scorecard.md` and one JSON per body). Measured today by the orchestrator's scorecard run, commit `65927a0`. Not run by me. |
| **[handover]** | `docs/parting-split-handover.md` on `origin/claude/parting-handover` (`699b229`), written 2026-11-12. |
| **[strategy-report]** | `docs/parting-strategy-report.md`. |
| **[PR #n]**, **[commit x]** | The pull request's description on GitHub; the commit. |
| **[chat]** | An earlier Claude Code session on this work. The sessions are not published. A figure an assistant reported in a chat is a claim made at the time. The July and August chats ran on the MeshLib kernel and STL fixtures, so their numbers do not compare with today's. |
| **[hypothesis]** | My own reading. Nobody has measured it. |

Today's baseline reproduces the 2026-11-12 tables in the handover and in PR #109 cell for cell (I compared the gates, the loft's flange rows and the line rows). Where this report quotes a figure from November, it is still the current figure.

## Summary

1. The split traces a parting line on the body, sweeps a flange surface from it out through the mould wall, thickens the flange into a 0.1 mm cutter, subtracts the cutter from the mould and keeps the two biggest pieces. [code]
2. The view offers three sweeps: MouldLoft (default), SurfaceSweep and SkinBisector. Since 2026-11-12 it checks every split and refuses or warns. [code]
3. On this branch neither larynx body splits in the app, on any sweep. All six combinations are refused. [baseline]
4. The other six bodies split on the default loft. Only chin carries a warning (flange doubles back, 7.3 mm²). [baseline]
5. larynx_large's outer line climbs 85 mm and its footprint crosses itself, so every axis-based sweep folds. No pull direction sees its whole flange on any sweep (at best 1099 mm² faces away). [baseline, PR #91]
6. SkinBisector is the only sweep that cuts larynx_large into two real halves (57.5 / 42.5), but its cutter crosses itself 41 times and the halves overlap 2173 mm³ when pulled. [baseline]
7. The thickening step, not the flange surface, creates the cutter crossings wherever the flange itself is clean: 0 crossings become 75 on larynx_small's loft and 11 to 260 on the bisector. [baseline]
8. Measured dead ends: remeshing the flange or the cutter, voxel-offset thickening, the half-space split, per-ring fold repair by angle or pinch, sinking the flange everywhere.
9. Owner decisions in force: halves that lock give a warning, cutter faults stay refusals, record defaults do not change, a finished flange or cutter is not smoothed or remeshed.

## How the split works now

### Pipeline

| Stage | What it does | Where [code] |
|---|---|---|
| Line | A stored edited line wins (`EditedLineOn`, refused if more than 0.05 mm off the body). Otherwise the thickness-based line: `WallThickness.Measure`, `ThicknessParting.Trace`, then crease offset (`CreaseOffsetLine`, all or nothing), else medial (`BandMedialLine`), else `PartingLineCentring.Centre`, then `PartingLineTreatment.Apply`. `Loops[0]` is the outer loop; each hole adds a loop. | `PartingMeshFeature.cs:87`, `:143`, `:213` |
| Axis | The Newell best-fit normal of `Loops[0]`. The user's pull direction only sets its sign, which decides the half called positive. | `PartingMeshFeature.ResolveAxis` `:612`, `BestFitNormal` `:647` |
| Flange | Dispatches on the sweep (next table). For the axis-based sweeps each hole loop gets a patch from `GenerateHolePatch`, joined by concatenation. The bisector covers every loop itself. | `PartingMeshFeature.GenerateFlangeSurface` `:683`; `PartingTools.cs:3387` |
| Thicken | `ExtrudeByNormals`: a copy of the surface at plus and minus half the depth along area-weighted vertex normals, with a wall on each boundary edge. Then `RepairIfSelfIntersecting`: GeometryEngine's `RepairSelfIntersections`, kept only if the result is still watertight and has fewer crossings. | `PartingTools.cs:1295`, `:1556`; `PartingMeshFeature.cs:782`, `:913` |
| Cut | Subtract the cutter, `SeparateComponents`, sort by volume. Up to 3 passes of `SinkFlangeAround` clear specks (reach 2 mm, skim 0.5 mm). Positive is the bigger piece. | `PartingMeshFeature.CutClear` `:1242`, `SinkFlangeAround` `:1282` |
| Check | With `Verification = Checked`: seal, then cutter, then pieces. | `PartingMeshFeature.SplitVerified` `:1181`; `PartingSplitVerification.cs`; `PartingSeparability.cs` |

### The sweeps

Five exist in `PartingMeshSweep`. The view offers three. [code: `PartingSplitViewModel.cs` `OfferedSweeps`]

| Sweep | How it builds the flange | Guarantee | Weakness |
|---|---|---|---|
| **MouldLoft** (view default) | Inner ring is the line carried 2.5 mm into the body. Outer ring is the mould's 2D convex hull seen along the axis, pushed out by the margin. Each line point is paired with the hull point at its bearing about the line's centroid; the bearing is clamped so it never runs backwards (`PartingTools.cs:1946`). Heights are the line's heights smoothed 6 passes, lerped over 16 rings. Then `RepairFolds` and `StitchRings`. `PartingTools.cs:1886`. | Level at the outer edge; flattest of the three on every body [baseline]. | Needs the line's footprint to wind once about its centroid. Where the footprint steps back, radials cross and the flange folds. |
| **SurfaceSweep** | Marches each ring outward along the body's smoothed normals, re-squaring, relaxing and respacing each ring. `GenerateSurfaceSweepFlangeMesh3D`, `PartingTools.cs:1758`. | Follows the body's normals. | Nothing keeps rings from crossing. Steep: it carries the body's curvature to the mould wall. |
| **SkinBisector** | Splits the body's surface into two skins along the line, trims each 2 mm back, and takes the zero set of dist(skin A) − dist(skin B) with GeometryEngine's `GenerateLevelSet` at cells of 1 mm or coarser (capped at 1.5 million cells). Drops faces on the bounding box and faces deeper than 2.5 mm inside the body. `SkinBisector.cs:76`, `:356`. | A level set cannot cross itself: 0 surface crossings on all eight bodies [baseline]. Needs no axis. Spans holes. | Knows no pull direction, so it is steep and turns over against the axis. Its thickened cutter fails the check on 7 of 8 bodies. |
| PlanarWavefront (record default, not offered) | Clipper offset rings in the axis plane, lifted to heights. | Footprint cannot cross itself. | One global plane: the flange twisted like a propeller on scalp [chat]. Crossings in the extruded cutter on nose and scalp after the port (skipped tests, `PartingMeshAxisTests.cs:21`). |
| TangentLaunch (not offered) | PlanarWavefront with the launch slope taken from the body's normal. | As above. | Measured as nearly a no-op twice [chat]. |

### What the view sets, against the record defaults [code]

| Setting | Record default | View |
|---|---|---|
| Line source | Silhouette | ExtrusionBorder |
| Axis source | PullDirection | PartingLine |
| Sweep | PlanarWavefront | MouldLoft |
| Thickening | Extrude | Extrude |
| Cutter depth | 0.1 mm | 0.1 mm |
| Split method | SeveredComponents | SeveredComponents |
| Flange max slope | 40° | 80° |
| Normal follow | 15 mm | 100 mm |
| Normal smoothing passes | 0 | 5 |
| Verification | None | Checked |

The record defaults stay as they are so saved recipes replay unchanged. New behaviour is added as an option and switched on in the view's recipe. [handover; `PartingMeshFeature.cs:1781-1907`]

### The check [code: `PartingSplitVerification.cs`, `PartingSeparability.cs`]

Refusals: seal breached, cutter crosses itself, cutter not a clean solid, one piece, specks, extra pieces, a half under 5% of the mould, a half not solid, volume not conserved, mould surface changed. Warnings: flange doubles back (over 1 mm² turned over or doubled over), halves foul when pulled (over 1 mm³ of overlap at 0.5, 2, 5, 15 or 40 mm along the axis).

"Clean solid" is GeometryEngine's `IsWatertight`, which is closed and edge-manifold. That is stricter than the Manifold kernel, which accepts an edge shared by four faces that pair up. [handover]

### Bodies with a hole

Both larynx bodies are genus 1 with two wall rims. `PartingStrategy` reports two cuts needed and a hybrid split (one parting mesh per rim). It is advisory only; the hybrid is not built. [baseline JSON `strategy`; strategy-report] Today the hole is handled by a flat-ish patch across the hole's loop, its edge carried 1 mm into the body, or by the bisector spanning it. [code: `PartingTools.cs:3373-3436`]

### GeometryEngine

Pinned at `123a129` (`build/geometryengine.sha`). It supplies the booleans (Manifold), `GenerateLevelSet`, `SeparateComponents`, `CountSelfIntersections`, `RepairSelfIntersections`, `Offset`, and the spatial index. It has no primitive that thickens an open surface into a solid; that is Fabolus's `ExtrudeByNormals`. [code: `IGeometryEngine.cs` at the pin]

### How to measure

`docs/split-mould/tools/record-attempt.sh <name>` builds, runs the scorecard into `docs/split-mould/attempts/<name>/` and compares with `00-baseline`. It takes eight bodies by three sweeps under the view's recipe and writes contact sheets of the line, the flange and each failing separability case. [code]

## Timeline of attempts

Dates are 2026. Rows 1 to 18 ran on MeshLib; row 19 is the port, and everything after it ran on GeometryEngine.

| # | When | Approach | Source | Result | Why kept or abandoned |
|---|---|---|---|---|---|
| 1 | 07-08 to 07-11 | Flat plane cut tool. | issue #16, PR #39, commit `f9395c2` | Works. | Kept as a separate tool, as an accepted trade-off. |
| 2 | 07-11 to 07-14 | First parting split: a tall half-space prism, then a thin full-width slab, then a slab contoured to the silhouette line. | commit `b047076`; chat | The owner rejected the result: the tool did not appear to use the parting line. A box-minus-silhouette annulus failed. | Coincident faces with the mould surface broke the boolean. Replaced by a flange triangulated between contours. |
| 3 | 07-16 to 07-20 | Triangulate between offset contours; guard contours ±0.5 mm. | chats | Worked on simple bodies. Sharp internal angles. | Led to height smoothing outward. Branch `claude/partingtools-review-0584af` left behind. |
| 4 | 07-30 to 07-31 | Silhouette line smoothed on the surface; neutral band; shortest path inside the band. Seal of the flange's inner rim. | chat | Scalp did not separate: 4 inner-rim vertices outside the body, worst 1.277 mm. Sealing gave 2 components. First larynx try: the silhouette isoline came back as an open chain (109 mm of about 1109 mm). | Seal and its red/blue markers kept. Silhouette line cannot trace larynx. |
| 5 | 07-31 to 08-02 | Thickness-based line: ridge detection, wall thickness, trace along the wall band. | chat; commits `1653307`, `12661a1` | Traces every body. Owner made it the default. | Kept. It needs no pull direction. |
| 6 | 08-02 | Flange builder hung on every body. | chat | Clipper arc tolerance compounded: a 68-point loop reached 349,000 points over 19 rings. Remesh subdivided without limit. | Fixed by resampling rings at 2 mm and an explicit arc tolerance. |
| 7 | 08-02 | MeshLib remesh of the flange surface. | chat | 5,856 vertices at 1,473 positions; 0 crossings became 8,783. | Removed. Rings resampled to the step instead, so no slivers are made. |
| 8 | 08-02 | Line relaxation lifting the line off the body. | chat | Up to 1.276 mm off the surface on larynx. | Fixed: project after every relaxation pass. |
| 9 | 08-02 | Seal rework: move only vertices outside the body; share the push with neighbours. | chat | Scalp breaches 2 to 0. A wider inner bleed (4, 6 mm) was strictly worse. | Kept. 2.5 mm bleed kept. |
| 10 | 08-02 to 08-03 | TangentLaunch and the first SurfaceSweep. | chat | TangentLaunch moved the flange 0.12 mm. SurfaceSweep: 26 to 7,732 crossings, failed on all four bodies. | Both kept as options; neither beat the planar sweep. |
| 11 | 08-03 | SurfaceSweep repairs: carry the heading ring to ring; `RepairFolds` at 90°; tighter angles; pinch collapse; stitch to the best vertex; average normals per ring. | chat | `RepairFolds` recovered nose. Tighter angles made larynx worse (4,033 to 10,157). Pinch collapse: larynx 4,033 to 29,308. Best-vertex stitching: larynx 4,033 to 1,570, scalp's surface clean. | `RepairFolds` and best-vertex stitching kept. Pinch collapse reverted. The remaining crossings are between neighbouring rings, which no per-ring repair sees. |
| 12 | 08-03 | Half-space split after MeshLib discussion 4933: shift the tool, take difference and intersection. | chat | The tool was a tube, because the flange is an annulus. "Severed" reports were false: halves of 1% and 99%. Filling the holes made a bag. | View put back on severed components. A boxed tool built on 08-05 gave real halves on MeshLib. On GeometryEngine the half-space halves are not watertight and overlap 1.5 to 2.6 times the mould's volume (skipped tests, `HalfSpaceSplitTests.cs:29`). |
| 13 | 08-04 | Remesh the thickened cutter at 1, 2, 4 mm. | chat; `IPartingTools.cs` | Worse in all 18 cases. Chin 0 to 74 and 194; larynx 67 to 1,321. | Removed. A 0.1 mm slab cannot survive vertices moved at a 1 to 4 mm scale. |
| 14 | 08-04 | Voxel-offset thickening to a 2 mm cutter. | chat; commit `bc9d107` | Chin 238 crossings to 0; chin and scalp about 50 / 50. Larynx: clean cutter, one piece. 235,000 to 1,000,000 triangles. The app froze on scalp. | Dropped on 08-06 (row 16). Several percent of the mould was lost to the gap. After the port, GeometryEngine's `Offset` left about 2,000 crossings on scalp and was not repeatable (`OffsetThickenedCutterTests.cs:28`). |
| 15 | 08-05 | Sweep along the body normals, closed past the boundary. | commit `bc9d107`; chat | The owner rejected the parting mesh and asked for the changes to be reverted. | Reverted by hand, uncommitted. |
| 16 | 08-06 | Thin 0.1 mm extruded cutter with a cut-and-fill repair of crossings. | commit `fd6a7ac` "working split"; chat | Chin, scalp, nose: clean cutters, about 99.9% of the mould kept. Larynx cutter 3,649 crossings to 536, still failing. | Kept. This is the shape of today's cut. |
| 17 | 08-06 | Follow the normals with the planar sweep. | commit `e36afc3`; chat | Two normal samplers disagreed by up to 94.8°. Slope cap raised 40° to 80°; follow distance 15 to 100 mm. Pinning every vertex printed the normal field's noise into the surface (neighbours 9° apart on average, 40° at worst). Averaging normals along each ring, 5 passes, cut the worst ripple about 70%. | Kept; these are the view's 80, 100 and 5 today. The 80° cap gave up the 45° print limit. |
| 18 | 08-08 to 08-19 | 3D SurfaceSweep as the view's sweep; `PartingStrategy`; a separate rim region for larynx_small; centring options; the editable line. | commits `c9cb56b`, `ad4a432`, `3da10ef`, `285f227`, `4356d93`, `342df89`, `d4a1305`, `73232f2` | No transcript found. | Kept. |
| 19 | 09-17 to 10-13 | Port from MeshLib to GeometryEngine. MouldLoft first appears here and becomes the view default. | commit `d0e70cf` (#58), PR #63 (commit `bd0f88e`); `MouldLedgeParting.cs` | 9 failing tests left on unused paths. | The idea behind the loft: only the inner edge has to follow anatomy; take the outer edge from the mould. No transcript or PR text records how it was tuned. |
| 20 | 10-14 | Line editor wall did not contain its own line. | PR #64 | Gaps up to 7 mm on larynx_small. | Fixed. |
| 21 | 10-21 | SkinBisector. | PR #91 | Parts all eight bodies. larynx_large 57.4 / 42.5. Splitting the skins by chord projection leaked on 4 of 8, so a face chain is used. The 2 mm trim cut fins: larynx_large's flange 12,452 to 8,614 mm². | Offered, not automatic. PR #91 already recorded 13 to 21% of the flange facing against the axis on chin and both larynx bodies. |
| 22 | 10-22 | Tilted bodies. | PR #92; issue #88 | On `flat_vulva.stl` turned 30 to 60°, two crease-offset walks landed beside another stretch of crease; the line doubled back; the loft folded (about 600 cutter crossings). | Fixed with `LeastHeadway` 0.4. A run of 18 consecutive dropped points on larynx_small was left as a follow-up. |
| 23 | 10-22 | larynx_small. | PR #93 | Split about 53 / 47 on the loft. Needed: a repeatable body, level-set determinism in GeometryEngine (`0df541d`), `SeparateRims`, and the hole patch's edge carried 1 mm into the body. | Kept. "larynx_large still doesn't split with MouldLoft: its outer rim isn't star-shaped about any axis." |
| 24 | 10-22 | Specks. | PR #94 | Scalp left 7 specks under 0.13 mm³ where the flange ran along a face square to the axis. Sinking the flange everywhere: ten times the points, a new speck on scalp, crossings in chin's cutter. | Sinking only around a speck kept (`CutClear`). Sinking everywhere rejected. |
| 25 | 11-12 | Scorecard, verification, split along the edited line. | PR #109, PR #110 (both still open against `dev`), commit `9acc9a8`; chat | Twelve combinations that 1.1.0 returned are now refused. | Kept on this branch. |

## Known failures today, per body and sweep

All figures are from today's baseline run. [baseline] Slope is measured against the plane square to the resolved axis, over the mating face. "Best other direction" is the direction, among 4000 round the axis, that the least mating area faces away from; zero there is necessary for the halves to part that way but not sufficient.

| Body | Sweep | Apply returns | Halves % | Seal breached | Crossings: surface → cutter | Cutter edges shared by >2 faces | Turned / doubled over mm² | Overlap when pulled mm³ | Slope median, % past 45° | Best other direction |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | split, 1 warning | 55.5 / 44.3 | 0 | 0 → 0 | 0 | 7.3 / 1 | 0.4 | 21°, 6.9 | 0 mm² at 7.4° |
| chin | Sweep | refused: crosses itself | 52.3 / 47.6 | 0 | 0 → 6 | 0 | 44.9 / 5.3 | 4 | 57°, 92.2 | 0 mm² at 30.2° |
| chin | Bisector | refused: not a clean solid | 51.7 / 48.3 | n/a | 0 → 0 | 6 | 309.6 / 45.3 | 72 | 71°, 97.4 | 255.7 mm² at 10.1° |
| ear | Loft | split | 56.1 / 43.7 | 0 | 0 → 0 | 0 | 0 / 0 | 0 | 5°, 0.2 | |
| ear | Sweep | split | 54.8 / 45.0 | 0 | 0 → 0 | 0 | 0 / 0 | 0 | 12°, 0 | |
| ear | Bisector | refused: not a clean solid | 55.4 / 44.3 | n/a | 0 → 0 | 38 | 0 / 0 | 0 | 17°, 2.2 | |
| eye | Loft | split | 53.3 / 46.4 | 0 | 0 → 0 | 0 | 0 / 0 | 0 | 13°, 3.2 | |
| eye | Sweep | split | 53.4 / 46.3 | 0 | 0 → 0 | 0 | 0 / 0 | 0 | 24°, 22.1 | |
| eye | Bisector | refused: not a clean solid | 54.4 / 45.3 | n/a | 0 → 0 | 2 | 108.2 / 14.5 | 55.1 | 28°, 31 | 0 mm² at 19.6° |
| larynx_large | Loft | refused: crosses itself | 99.6 / 0.1 | 0 | 907 → 4066 | 0 | 6868.5 / 5559.3 | 881.6 | 32°, 37.9 | 5325.5 mm² at 56° |
| larynx_large | Sweep | refused: seal breached | 1 piece | 30 | 477 → 1329 | 0 | 1948.6 / 436.3 | n/a | 64°, 75.1 | 1099.2 mm² at 48.8° |
| larynx_large | Bisector | refused: crosses itself | 57.5 / 42.5 | n/a | 0 → 41 | 0 | 2189.5 / 303.3 | 2172.9 | 55°, 68.6 | 1161 mm² at 46° |
| larynx_small | Loft | refused: seal breached | 52.9 / 46.9 | 2 (worst 0.26 mm out) | 0 → 75 | 0 | 7.9 / 0.5 | 0 | 26°, 15.7 | 0 mm² at 3° |
| larynx_small | Sweep | refused: seal breached | 57.6 / 42.2 | 18 | 0 → 48 | 0 | 288.1 / 25.5 | 229.6 | 42°, 47.5 | 247.4 mm² at 15° |
| larynx_small | Bisector | refused: not a clean solid | 56.3 / 43.4 | n/a | 0 → 260 | 1 | 1122.3 / 260.8 | 1000.5 | 49°, 54 | 801.3 mm² at 24.9° |
| nose | Loft | split | 56.7 / 43.2 | 0 | 0 → 0 | 0 | 0 / 0 | 0 | 17°, 0 | |
| nose | Sweep | split | 58.1 / 41.7 | 0 | 0 → 0 | 0 | 0 / 0 | 0 | 23°, 0 | |
| nose | Bisector | refused: not a clean solid | 57.4 / 42.5 | n/a | 0 → 11 | 6 | 0 / 0 | 0 | 20°, 5.8 | |
| scalp | Loft | split | 62.6 / 37.4 | 0 | 0 → 0 | 0 | 0 / 0 | 0 | 28°, 9.5 | |
| scalp | Sweep | split | 50.5 / 49.4 | 0 | 0 → 0 | 0 | 0 / 0 | 0 | 68°, 85.9 | |
| scalp | Bisector | refused: not a clean solid | 50.6 / 49.3 | n/a | 0 → 19 | 36 | 313.7 / 39.8 | 27.2 | 72°, 92.8 | 190.4 mm² at 38.4° |
| standard | Loft | split | 52.7 / 47.1 | 0 | 0 → 0 | 0 | 0 / 0 | 0 | 8°, 0 | |
| standard | Sweep | refused: crosses itself | 56.5 / 43.3 | 0 | 19 → 88 | 0 | 0 / 0 | 0 | 18°, 0.7 | |
| standard | Bisector | split | 52.9 / 47.0 | n/a | 0 → 0 | 0 | 0 / 0 | 0 | 15°, 4.1 | |

What the table says:

- **The loft is the flattest sweep on every body.** It is the only sweep under 10% past 45° on all six non-larynx bodies. The bisector and the sweep are steep wherever the body curves: medians of 42° to 72° on chin, scalp and both larynx bodies.
- **The bisector cannot fold but does turn over.** Its surface has 0 crossings on all eight bodies, yet it turns over 108 to 2190 mm² against the axis on chin, eye, scalp and both larynx bodies. "Cannot cross itself" and "does not turn back against the pull" are different properties.
- **Thickening makes the crossings.** On chin/Sweep, larynx_small on all three sweeps, and nose, scalp and larynx_large on the bisector, a surface with 0 crossings becomes a cutter with 6 to 260. The count is taken on the surface before `ExtrudeFlange` and on the cutter after it, repair included. [code: `PartingScorecard.cs:601`, `:645`]
- **The bisector's "not a clean solid" is always shared edges, never an open edge**: 1 to 38 edges where more than two faces meet, 0 boundary edges. The halves it cuts are watertight and manifold all the same. Ear's bisector fails on this alone.
- **Three refusals have clean halves.** ear/Bisector, nose/Bisector and standard/Sweep cut halves that pull apart with nothing turned over; the fault is in the cutter only.

Line quality [baseline]:

| Body | Steer max / RMS ° | Steepest climb ° | Height range mm | Back-steps / footprint crossings | Moves when the body is turned 30° (max mm) |
|---|---|---|---|---|---|
| chin | 42 / 8.5 | 80 | 29.4 | 1 / 1 | 0.91 |
| ear | 42 / 6.0 | 25 | 6.7 | 0 / 0 | 0.81 |
| eye | 68 / 10.1 | 64 | 12.4 | 0 / 0 | 4.62 |
| larynx_large, outer | 85 / 8.3 | 85 | 84.9 | 322 / 8 | 1.00 |
| larynx_large, hole | 98 / 15.7 | 86 | 18.9 | 2 / 1 | |
| larynx_small, outer | 65 / 9.6 | 88 | 43.1 | 2 / 0 | 5.24 |
| larynx_small, hole | 36 / 9.2 | 78 | 19.9 | 0 / 0 | |
| nose | 20 / 6.8 | 44 | 14.5 | 0 / 0 | 0.29 |
| scalp | 15 / 2.6 | 59 | 54.3 | 0 / 0 | 0.01 |
| standard | 21 / 4.4 | 35 | 13.2 | 0 / 0 | 0.00 |

The line is identical run to run, reopened, and saved and reopened. It moves when the body is turned because thresholds in `RidgeDetection` and `ThicknessParting` scale with the bounding-box diagonal. [baseline; handover]

On the loft, most of the steep area is caused by the line's own climb, not by the loft: chin 86.7 of 130.7 mm², scalp 409.3 of 419.1 mm², larynx_small 441.6 of 721.4 mm². [baseline, "steep area by cause"] A flange cannot be flatter than its line where the two meet.

Per body:

- **chin.** Loft: the line's footprint crosses itself once at the notch, so the loft folds there (7.3 mm² turned over). A direction 7.4° off the fitted axis sees the whole flange. [baseline; handover]
- **ear, nose, standard.** Loft and (except standard) sweep pass clean. These are the flat bodies.
- **eye.** Loft and sweep pass. Line steer reaches 68° and the line moves 4.6 mm when the body is turned.
- **scalp.** Loft passes after clearing 4 specks. Its halves are the least even (62.6 / 37.4).
- **standard.** The sweep's surface already crosses itself 19 times.
- **larynx_large, larynx_small.** Next section.

Not in the scorecard: `larynx_bolus.stl` and `test bolus 107mL.stl` do not sever under the view's recipe because their flanges fold. [PR #94] The three sweeps not offered are not measured by the scorecard at all.

## Larynx specifically

Both bodies are a ring: genus 1, two wall rims, a through hole for the tracheostomy. [baseline JSON; strategy-report]

**larynx_large**

- The outer line climbs 85 mm. Seen along its own axis it crosses itself (19 times in PR #91's count; 8 footprint crossings and 322 backward steps in the scorecard's). It does not wind once about its centroid, so the loft's bearing clamp collapses whole stretches. [PR #91; PR #93; baseline]
- Loft: 99.6 / 0.1. The surface already crosses itself 907 times; the cutter 4066. 5559 mm² doubled over. [baseline]
- Sweep: one piece. 30 seal breaches, the worst 28 mm outside the body. [baseline]
- All four axis-based sweeps, on either axis source, leave one piece of about 100% plus specks, with 282 to 2295 crossings. The two the view does not offer are no better. [PR #91]
- Bisector: two real halves, 57.5 / 42.5, both watertight. Refused for 41 cutter crossings, all made by the thickening. If it were returned, the halves overlap 2173 mm³ at 5 mm of pull. [baseline]
- No direction sees the whole flange on any sweep. The best leaves 1099 mm² (sweep), 1161 mm² (bisector) or 5326 mm² (loft) facing away, 46° to 56° off the axis. The hooks are at the two horns, where the line climbs 85 mm, and round the tracheostomy hole. [baseline; handover]
- 1.1.0 returned the bisector split, and its changelog entry says the bisector parts larynx_large. This branch refuses it; the Unreleased changelog entry says both larynx bodies "are refused with every parting mesh". `SkinBisectorSplitTests.LarynxLarge_PartsIntoTwoSubstantialPieces` subtracts the cutter directly and never sets the check, so it does not see the refusal. [`CHANGELOG.md`; code]

**larynx_small**

- Loft: 52.9 / 46.9, halves clean, 0 mm³ overlap when pulled, median slope 26°, and a direction 3° off the axis that nothing faces away from. Refused for 2 rim points of the loft's inner edge outside the body, the worst by 0.26 mm, and 75 cutter crossings that the thickening makes from a clean surface. This is the nearest any larynx combination comes to passing. [baseline; `CheckedPartingSplitTests.cs:117`]
- Sweep: 18 seal breaches, the worst 45 mm outside the body; 229.6 mm³ overlap.
- Bisector: 260 cutter crossings, 1 shared edge, 1000.5 mm³ overlap.
- Its line moves 5.24 mm when the body is turned 30°.
- What it took to get this far: the rim band was 59% of the surface until `SeparateRims`; the hole patch's edge bled 2.5 mm put 14 to 18 points through the far side of the thin wall, 1 mm puts none; the body differed run to run until replay was memoised and the level set made repeatable. About 1 opening in 16 failed before that. [PR #93; `PartingTools.cs:3373`; `LarynxParting.cs` header]
- Its two rims cannot be told apart by `PartingStrategy` (rim "Merged" in the strategy report's wording). That blocks a hybrid split. [strategy-report]

**Summer attempts (MeshLib, `larynx_bolus.stl`).** Larynx never split. The planar cutter had 67 crossings and 2 breached seal points and the boolean failed. SurfaceSweep ran to its 200-ring cap with 3,186 to 4,033 crossings. The voxel-offset cutter was clean and watertight and still left one piece, which showed the flange's shape, not the cutter's quality, was at fault. [chats]

## Decisions the owner has made

Each decision is paraphrased; none is quoted.

| Decision | Source |
|---|---|
| The parting tool is a flat, nearly planar mesh, widened by 0.1 mm and subtracted from the mould to leave two meshes. | chat, 07-12 |
| The line should avoid loops and needless curves, stay on the surface, and take the shortest path inside the neutral band. | chat, 07-30 to 07-31 |
| Parting direction is not a concern, because the moulded material is flexible and forgiving. Islands in the line do need resolving. | chat, 08-01 |
| The thickness line is the default. Two kinds of line are wanted: one that uses the pull direction and one that does not. | chats, 08-01 and 08-02 |
| The flange should follow the body's normals, as a high priority. | chat, 08-06 |
| Offsets are dropped in favour of a thin parting mesh. | chat, 08-06 |
| Return the pieces without a side vote: check for more than one mesh and return the first, with no error check. Since then positive means the larger piece, not a side. | chat, 08-04 |
| Halves that do not pull apart: **warn only**. Asked after seeing larynx_large's bisector hooks; refusing would have left larynx_large unsplittable. | chat, 11-12 |
| A cutter that crosses itself or shares edges: **keep refusing**. Asked knowing it leaves larynx_large unsplittable and refuses the bisector on 7 of 8. | chat, 11-12 |
| Do not change record defaults. Fix flange smoothness at its cause; do not smooth or remesh a finished flange or cutter. No mocks of the geometry engine. No patient meshes. | handover, from the 11-12 brief |
| Ruled out on 11-12: the check as a record default, replaying edit operations, snapping a stored line onto a changed body, one sign for the whole flange. | handover |
| Out of scope on 11-12: the hybrid split, larynx_small's rim attribution, a wizard redesign. If GeometryEngine needs a fix, say so and stop. | handover |
| Goals for this branch: no turning back, minimal overhangs, handle larynx. Agents may explore changing GeometryEngine and the parting line. | orchestrator's brief, 12-24 |

Three of these pull against each other, and the owner has not been asked to reconcile them:

- Following the normals (08-06) built the steep sweeps. Minimal overhangs (12-24) favours the loft, which levels off instead.
- No concern for parting direction (08-01) and warn-only (11-12) accept halves that lock. Minimal overhangs, wanted so that the halves pull apart (12-24), does not.
- The 12-24 brief lifts the 11-12 rule to stop at GeometryEngine, and by naming larynx it reopens the hybrid split that was out of scope.

## Untried or half-tried ideas, ranked

Each lead names the goals it serves: **1** no turning back, **2** minimal overhang, **3** larynx.

1. **Replace or bypass the thin extrusion.** Goals 1, 3. The thickening turns clean surfaces into crossed cutters (0 → 75 on larynx_small's loft; 0 → 11, 19, 41, 260 on the bisector) and gives the bisector its shared edges. Two routes:
   - *Fix `ExtrudeByNormals`* (`PartingTools.cs:1556`). Find where the 0.1 mm sheets cross: sharp creases, short edges, or the join of the hole patch and the loft, which are concatenated as separate sheets. Unmeasured.
   - *Skip the cutter for the bisector.* The level set already returns a closed solid (one side of the bisector, clipped to the box) before `SkinBisector.Surface` strips it down to an open sheet. Mould ∩ solid and mould − solid are the two halves, with no thin cutter to cross or pinch. `PartingSplitMethod.ShiftedHalfSpaces` is an existing slot for this. Risk: the skipped half-space tests record bad halves from GeometryEngine's booleans, but with an extruded-flange tool, so whether the fault is the booleans or that tool is not known. May need a GeometryEngine change (split a solid by a solid in one call; a second isovalue for a gap).
   - [hypothesis] The shared edges are pinch vertices. `Surface` drops whole faces (`SkinBisector.cs:375-380`), which can leave two boundary loops touching at one vertex; `ExtrudeByNormals` then builds two walls through the same vertical edge, giving four faces on it and never an open edge. That matches the counts (1 to 38) and the zero boundary edges. Cheap to test: count boundary vertices with more than two boundary edges on the bisector's surface. Cheap to fix: cut at the depth isoline, as `Trim` in the same file already does, in place of dropping faces.
2. **Close larynx_small's loft seal.** Goal 3. Two inner-edge points sit 0.26 mm outside the body. With lead 1 this row becomes a split with one warning, flatter than any other larynx result. `LarynxParting.HoleSeal` and `HolePatchSealTests` are the existing tools.
3. **Level the bisector.** Goals 2, 3. The bisector continues the body's mid-surface, so it is steep wherever the body curves. Blend its field toward a height field along the pull axis with distance from the body, so the surface is anatomical at the rim and level at the mould wall, as the loft is, but stays a level set that cannot cross itself. Untried. A finer or narrow-band level set near the body would need a GeometryEngine change (`LevelSetSpec`; today cells are 1 mm or coarser under a 1.5 million cell cap).
4. **Untangle the loft.** Goals 1, 2. Handover items 4 to 6, none started.
   - Pair line points with outer-ring points by something other than bearing about the centroid, so a footprint that steps back does not cross radials (`PartingTools.cs:1930-1950`).
   - Refit the axis: chin's flange is seen whole from 7.4° off the fitted axis, larynx_small's from 3°.
   - Ease ring heights so slope is spread over the radial length.
   - This will not rescue larynx_large's loft (8 footprint crossings, 5326 mm² facing away at best).
5. **Steady the line.** Goals 1, 2. The line's climb sets the floor for the flange's slope; its back-steps fold the loft. Handover items 3 and 7: a ridge scale that does not depend on orientation; steering inside centring. Also the PR #92 follow-up (a run of 18 dropped crease-offset points on larynx_small). `PartingLineStraightening` exists and is not applied.
6. **Judge separability along the best direction.** Goal 2. The check tests only the resolved axis. chin/Loft and larynx_small/Loft each have a nearby direction with nothing facing away. Changing what a warning means needs the owner's say.
7. **Hybrid split for ring bodies.** Goal 3. One parting mesh per rim, as `PartingStrategy` recommends. Not built; larynx_small's rims cannot yet be told apart. This or a third mould piece may be the only way to give larynx_large no overhang.
8. **GeometryEngine candidates**, if a lead above needs them: a primitive that thickens an open surface into a manifold solid; a split of a solid by a solid; a narrow-band level set; `SeparateComponents` returning solids instead of shells (handover).

Tried and not worth repeating: remeshing the flange (row 7) or the cutter (row 13); voxel-offset thickening at millimetre scale (row 14); tightening `RepairFolds` or collapsing pinches (row 11); a wider inner bleed (row 9); sinking the flange everywhere (row 24); filling every hole of the flange to make a half-space tool (row 12).

## Open questions and things I could not verify

- **Nothing was run by me.** Today's figures are the orchestrator's baseline run; I read its output and the code that fills the fields I rely on.
- **No transcripts exist for September to early November.** I found none for PR #58, #63, #64 or #91 to #94. How MouldLoft and SkinBisector were designed and tuned is known only from PR text, code comments and diagnostics.
- **Where in the thickening the crossings arise** is not measured: extrusion or the repair that follows it, creases or short edges or the patch join.
- **Whether the bisector's surface already has pinch vertices** is not measured. Commit `46a5fc9` removed an earlier unproven claim about these faults; mine is marked as a hypothesis for the same reason.
- **Whether larynx_large's overhang floor belongs to the flange or to the body and line.** The 1099 to 1161 mm² is measured on flanges. Nobody has measured how much of each body skin faces away from the best direction. If the skins themselves hook, no flange fixes it and the line or the piece count has to change.
- **Whether GeometryEngine's half-space booleans fail on a clean tool.** The skipped tests used an extruded flange.
- **Which stretch of larynx_small's inner edge the two breached points are on**, and whether the hole patch is involved in its 75 crossings.
- **Pull-apart is tested along the resolved axis only**, and "best other direction" looks at the flange's mating face, not at the finished halves.
- **Nothing has been exercised in the running app** since the verification landed, and an edited line on a body with a hole is untested. [handover]
- **Old recipes are unchecked**: `Verification` defaults to `None`, so a replayed 1.1.0 split is not verified. [handover]
- **Not read today:** `PartingStrategy.cs`, `SplitMouldFeature.cs`, `CreaseOffsetLine.cs`, `PartingLineCentring.cs`, `ThicknessParting.cs`, the scene manager, and most of `PartingTools.cs` outside lines 1285 to 2036 and 3360 to 3484. Claims about those rest on docs and PR text.
- **PRs #109 and #110 are still open against `dev`.** This branch sits on top of them, so it carries unmerged work.
