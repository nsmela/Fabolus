# Split-mould optimisation: results

Where `feat/split-mould` stands after the three tracks were merged. Every figure is from
[`attempts/10-combined`](attempts/10-combined/notes.md), the eight-body run on the recipe the app now
uses, unless another attempt is named. What was tried before this effort is in
[`history-report.md`](history-report.md).

This is the state at the end of round 1. Its moulds passed every gate and were turned down on sight;
what has been done since, and where the split stands now, is in [`round-2.md`](round-2.md).

## The three goals

| goal | result |
|---|---|
| A split that does not turn back on itself | Met on all eight bodies by the new **Height field** parting mesh: 0 mm² turned over, 0 mm² doubled over, 0 mm³ overlap when the halves are pulled apart. The default loft now meets it on seven; it used to on five. |
| Overhangs at a minimum | Partly. The loft is flatter on chin and scalp than it was. Nothing tried gets the larynx bodies under the 45° print limit, because the traced parting line itself climbs at more than 80° on both, whichever axis it is seen along, and a surface through a line is at least as steep as the line. |
| Handles larynx moulds | Met. larynx_large and larynx_small both part into two clean halves on the height field. larynx_small now also parts on the loft. |

## Verdict per body and parting mesh

Names as the app shows them. PASS is a split with nothing to warn of; WARN is a split that is made
with a "Check before printing" note; REFUSE is a split the check will not return.

| body | Loft to the mould, before | Loft to the mould | Height field (new) | Follow the body's normals | Halfway between the skins, before | Halfway between the skins |
|---|---|---|---|---|---|---|
| chin | WARN | PASS | PASS | WARN | REFUSE | WARN |
| ear | PASS | PASS | PASS | PASS | REFUSE | PASS |
| eye | PASS | PASS | PASS | PASS | REFUSE | WARN |
| larynx_large | REFUSE | REFUSE | PASS | REFUSE | REFUSE | WARN |
| larynx_small | REFUSE | PASS | PASS | REFUSE | REFUSE | WARN |
| nose | PASS | PASS | PASS | PASS | REFUSE | PASS |
| scalp | PASS | PASS | PASS | PASS | REFUSE | WARN |
| standard | PASS | PASS | PASS | REFUSE | PASS | PASS |

## What was built

### Height field (track A)

One height over each point of the plane across the pull axis, on a 1 mm grid: a membrane held to the
parting line, kept under the body's upper skin and over its lower skin, free outside the body. A
surface like that cannot turn over, lie over itself, or leave halves that hook, because each needs two
heights over one point. The mould is cut a half at a time, each half the mould's share of a clean
closed prism built from the grid, so nothing is thickened along normals and nothing is repaired.

It needed no change to GeometryEngine. The earlier half-space failures were the tool (a tube made
from the annular flange), not the booleans: against clean closed tools, `Intersect` returned
watertight halves with volume conserved on all eight moulds (a-01, confirmed independently in b-01).

### The loft's fixes (track C)

- **The axis is chosen for the surface.** The loft used the normal of the line's best-fit plane, and
  nothing says the line's footprint is a simple loop from there. chin's notch overhangs itself by a
  few degrees, the footprint crossed itself, and the loft folded. Eight degrees away the fold is gone.
  A body whose footprint is already simple keeps its axis exactly (ear, eye, nose, standard).
- **The ring is sealed through a thin wall.** The loft starts from a ring 2.5 mm into the body. Where
  larynx_small is about a millimetre thick the ring came out of the far side.
- **Thickening faces the folds.** Extruding along the area-weighted normal pushes a fold's vertices
  out through the smaller faces. That made the 71 crossings left in larynx_small's loft cutter once
  the axis was right (75 at the baseline), from a surface with none.

### The bisector cut by its own solid (track B)

The skin bisector's level set is already a clean closed solid on every body. Its refusals were made
afterwards: stripping the solid to a sheet left pinch vertices (which became the "not a clean solid"
edges), and thickening the sheet along its normals made the crossings (up to 260). Cutting with the
solid itself removes both. The surface is the same, so it still turns back on five bodies.

## What it costs

**The height field does not pass exactly through the traced line.** It meets the body near it:

| body | off the traced line, mean / max mm | % of its length more than 1 mm off |
|---|---|---|
| standard | 0.07 / 0.4 | 0 |
| ear | 0.11 / 1.1 | 0.1 |
| scalp | 0.17 / 1.6 | 1.1 |
| nose | 0.19 / 0.7 | 0 |
| eye | 0.19 / 1.7 | 3.1 |
| chin | 0.24 / 2.2 | 4.1 |
| larynx_small | 0.38 / 3.3 | 8.2 |
| larynx_large | 0.81 / 6.5 | 20.3 |

On larynx_large the line's footprint crosses itself in nine places along the axis, and no single
height can follow both strands there. This is why the loft stays the default: it parts the body
exactly on the line wherever it works.

**Overhang, loft against height field** (mating face past 45°, % of area):

| body | Loft, before | Loft | Height field |
|---|---|---|---|
| chin | 6.9 | 5.2 | 8.4 |
| ear | 0.2 | 0.2 | 0.1 |
| eye | 3.2 | 3.2 | 2.1 |
| larynx_large | 37.9 (refused) | 35.0 (refused) | 33.1 |
| larynx_small | 15.7 (refused) | 13.7 | 14.8 |
| nose | 0 | 0 | 0.4 |
| scalp | 9.5 | 1.4 | 9.2 |
| standard | 0 | 0 | 0 |

**The cast still has to be flexed out of a half.** On every body, with every parting mesh, a half
holds 2% to 10% of the body's own skin facing the wrong way for the pull (larynx_large 9.0% on the
height field, eye 6.7%, chin 5.8%, standard 3.7%). It follows where the rim runs far more than which
parting mesh is used: on seven bodies the meshes are within a point of each other, and on larynx_small
the loft holds 4.3% where the height field holds 6.2%. A parting free to leave the rim could hold 2%
or less on every body, which is the same question as the second open decision below. The gates do not
count any of this. It is a hook between a half and the cast, not between the two halves.

## Tried and not kept

| attempt | idea | why not |
|---|---|---|
| [a-02](attempts/a-02-let-go-where-it-is-steep/notes.md) | Let the height field leave the line where the line climbs past 45° | chin loses a third of its steep area, but scalp and both larynx bodies are refused for slivers, and scalp's surface breaks out through the skin inside the rim. Left in the code, off. |
| [a-03](attempts/a-03-held-to-the-nearest-point/notes.md) | Hold each node to the line's height at its nearest point | Both larynx bodies refused at every tolerance tried, chin and scalp too when held to the line exactly. Left in the code, off. |
| [a-04](attempts/a-04-on-the-axis-chosen-for-a-height-field/notes.md) | Put the height field on the axis chosen for it | Steeper on chin, larynx_large and larynx_small, further off the line on larynx_large (0.81 → 1.55 mm mean), larynx_small refused for a sliver. The line's fitted normal already minimises the height the line ranges over, which is what a membrane's slope follows. |
| a-04 | Three differences from track B's membrane, and cones standing on the line | Within 0.3 of a point, or refused. Patches kept in the attempt folder. |
| [b-02](attempts/b-02-clean-solid-cuts/notes.md) | Track B's own membrane (`SkinMembrane`), with sinking past slivers | Passes all eight, by the same idea as track A's. Not merged: one builder is enough, A's needs no GeometryEngine change and no sinking. It is on `track/split-mould-b`. |
| [c-01](attempts/c-01-axis-for-the-surface/notes.md) | Choose the axis for the lowest steepest climb as well | Moved four healthy bodies and made eye steeper. Dropped in c-02. |

## What changed in the code

Record defaults of `PartingMeshParameters` and `PartingLineParameters` are unchanged, so a saved
project replays the split it was saved with. No gate was loosened and no tolerance changed.

| addition | default | the app's recipe |
|---|---|---|
| `PartingMeshSweep.HeightField` | not selected | offered as "Height field" |
| `PartingMeshParameters.HeightFieldCellMm` / `HeightFieldHoldLine` / `HeightFieldMaxSlopeDeg` / `HeightFieldLineToleranceMm` | 1.0 / true / 90 / null | the same |
| `PartingMeshAxisSource.LineFootprint`, `PartingMeshParameters.AxisFit` | not selected | on for the loft and the marching sweep |
| `PartingMeshParameters.Loft` (`PartingLoftOptions.SealBleedRing`, `.Centre`) | off, `MeanOfLine` | sealed, `MeanOfLine` |
| `PartingMeshThickening.ExtrudeFacingFolds` | `Extrude` | on |
| `PartingSplitMethod.SideSolid` | `SeveredComponents` | on for the bisector |

The view (`PartingSplitViewModel`) picks the axis source and the split method from the parting mesh
chosen. A refused split now suggests the height field. GeometryEngine is unchanged and
`build/geometryengine.sha` is not moved.

## Checks

- `Fabolus.Core.Tests`, `--filter "Category!=Diagnostics"`: 409 passed, 0 failed, 11 skipped, on the
  final state.
- `Fabolus.Wpf.Tests`: 270 passed, 0 failed, 9 skipped, on the final state. It includes the app's own
  recipe put through the call Apply Split makes on larynx_large and larynx_small (height field),
  larynx_small and chin (loft) and nose (bisector): checked, two pieces, no warnings.
- The published docs build with `mkdocs build --strict`.
- Not done: the view was not clicked through in the running app.

## Open, for the owner

1. **Should the height field be the default?** It is the only parting mesh that passes all eight, but
   it leaves the traced line by the amounts above. Today the loft is the default and the height field
   is what a refused split points to.
2. **May the parting leave the rim where the rim is steep?** It is the only thing left that would
   lower the overhang on the larynx bodies: track C measured that getting under 45° means moving the
   line up to 4.7 mm off the rim on larynx_small and 7.2 mm on larynx_large. The one attempt at it
   (a-02) failed on exactly those bodies; a version that worked would have to let go of the line only,
   never of the skins away from the rim.
3. **Is the hook between a half and the cast acceptable** for the casting material, on larynx_large in
   particular?

## Not done

- A finer height-field grid (0.5 mm) was never run. It is the obvious next step for bringing the
  realised line onto the traced one.
- The bisector builds its level set twice in the view, once for the preview and once for the cut.
- larynx_large is still refused on the loft and on the marching sweep; the marching sweep is also
  refused on larynx_small and the standard bolus.

## Left behind on this machine

- `track/split-mould-b` (local branch): track B's membrane, not merged.
- GeometryEngine branch `feat/split-mould-b`, commit `5863e0a`: `Modifiers.Thicken`, which only that
  membrane needs.
