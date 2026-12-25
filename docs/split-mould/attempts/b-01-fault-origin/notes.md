# b-01: where the skin bisector's cutter faults come from

A measurement, not a change. Nothing the scorecard scores is touched, so no scorecard run was made for
this attempt and there are no contact sheets: the eight-body run is the diagnostic itself,
`BisectorCutterFaults.Stages`, whose raw output is `faults.txt` beside this file.

## The question

The bisector is refused on seven of eight bodies (baseline): "the cutter is not a clean closed solid"
(2 to 38 edges where more than two faces meet) and "the cutter crosses itself" (11 to 260 crossings).
Are those faults in the level set, or made afterwards?

## How it was measured

`SkinBisector.Build` was split so the stages can be taken apart (no change in what it returns):
`SkinBisector.Solid` is the closed solid the level set returns, `SkinBisector.Surface` strips it to the
open sheet. The diagnostic then measures, per body, with the scorecard's line and axis:

1. the level-set solid: GeometryEngine's own topology test and self-intersection count;
2. the sheet stripped from it, twice: as shipped (box faces dropped, and faces more than 2.5 mm inside
   the body dropped) and with only the box faces dropped. Counted: boundary edges, and **pinch
   vertices** (a boundary vertex with more than two boundary edges, i.e. the open edge touching itself);
3. the slab that sheet is thickened into (`ExtrudeByNormals`, 0.1 mm), raw and after the repair step;
4. the mould cut with the level-set solid itself: `mould - solid` and `mould ∩ solid`;
5. how much of the two skins faces the wrong way for a pull along the fitted axis, and along the best
   of 4000 directions.

## Result

| body | level-set solid | sheet: pinch vertices | slab: edges with >2 faces | slab: crossings | where the crossings lie | `mould - solid` / `mould ∩ solid` |
|---|---|---|---|---|---|---|
| chin | watertight, 0 crossings | 6 | 6 | 0 | | clean, 51.7 / 48.3 % |
| ear | watertight, 0 | 38 | 38 | 0 | | clean, 44.4 / 55.6 % |
| eye | watertight, 0 | 2 | 2 | 0 | | clean, 45.4 / 54.6 % |
| larynx_large | watertight, 0 (2 shells) | 1 | 1 | 72 (41 after repair) | 60 at a crease, 12 at the open edge | clean, 42.5 / 57.5 % |
| larynx_small | watertight, 0 | 1 | 1 | 260 | 181 at a crease, 79 at the open edge | clean, 43.5 / 56.5 % |
| nose | watertight, 0 | 6 | 6 | 11 | all at the open edge | clean, 57.5 / 42.5 % |
| scalp | watertight, 0 | 36 | 36 | 19 | all at the open edge | clean, 49.3 / 50.7 % |
| test_bolus_standard | watertight, 0 | 0 | 0 | 0 | | clean, 47.0 / 53.0 % |

"clean" means: each of the two results is one piece, closed, edge-manifold, no crossings, and the two
volumes add up to the mould's to within 0.001 mm³ (the printed difference is ±0.000 on all eight).

**1. The level set is not at fault.** On every body the solid it returns passes GeometryEngine's own
watertight test (closed, no edge with more than two faces) and has no self-intersections. The worry
that Manifold's vertex snapping leaves "kissing" vertices that GE's stricter test would reject did not
show on any body: 0 to 10 duplicate vertices, no shared edges.

**2. "Not a clean closed solid" is made by stripping the solid to a sheet.** `Surface` drops whole
faces deeper than the bleed inside the body, which leaves a ragged inner edge that touches itself at
single vertices. The count of those pinch vertices equals the slab's count of edges with more than two
faces on every body (6, 38, 2, 1, 1, 6, 36, 0): the thickener stands a wall on every boundary edge, and
at a pinch two walls share one vertical edge. Dropping only the box faces removes most of them (0 on
five bodies) but not all (eye 1, larynx_large 1, scalp 2: the box cut also pinches).

**3. "Crosses itself" is made by thickening along the normals.** The sheet has 0 crossings on every
body; the slab has up to 260. They sit where the sheet creases by more than 45° (larynx) or within
1.5 mm of its open edge (nose, scalp, and part of larynx). The repair step changes nothing on six of
seven faulty bodies: the slab is not a clean solid, so the boolean kernel will not take it and it comes
back as it went in.

**4. GeometryEngine's Subtract and Intersect are sound on a clean closed solid.** This was an open
question for every track (the old half-space route returned halves that were not watertight and
overlapped by 1.5 to 2.6 mould volumes). With the level-set solid as the tool, on all eight bodies:
both halves watertight, edge-manifold, one piece each, no crossings, volume conserved exactly, 0.3 to
3.3 s. The old fault was in the tool (an annular flange with its holes filled), not in the booleans.

So the route for the bisector is: **do not strip and do not thicken; cut with the solid the field
already gives.** That is attempt b-02.

## What no parting surface can fix: the skins against a pull

Area of the two skins whose normal leans against the direction their half has to leave in (an undercut
whatever surface runs between them):

| body | skins, mm² | wrong way along the fitted axis | least over all directions | that direction is off the axis by |
|---|---|---|---|---|
| chin | 12112 | 206 (1.7 %) | 129 (1.1 %) | 52° |
| ear | 9947 | 5 (0.0 %) | 0 (0.0 %) | 15° |
| eye | 3987 | 42 (1.1 %) | 30 (0.7 %) | 23° |
| larynx_large | 40230 | 2855 (7.1 %) | 2014 (5.0 %) | 38° |
| larynx_small | 11454 | 327 (2.9 %) | 239 (2.1 %) | 10° |
| nose | 5257 | 2 (0.0 %) | 1 (0.0 %) | 7° |
| scalp | 39936 | 243 (0.6 %) | 232 (0.6 %) | 20° |
| test_bolus_standard | 31058 | 452 (1.5 %) | 78 (0.2 %) | 14° |

larynx_large: with this line, **no single pull direction clears the body**. The best of 4000 leaves
2014 mm² (5 %) of skin undercut, and it is 38° from the axis fitted to the line. A rigid two-piece
mould pulled along one axis cannot release that body whatever the parting surface; the question for it
is the least-bad compromise, not a clean answer. On the other seven the skins are within 3 % of
clearing along the fitted axis, so an axis-aware surface has something to aim for.

(This measures the body against its halves. The scorecard's pull overlap measures half against half,
which is a different thing and can be zero while the cast is still locked in.)

## About the level set, for whoever touches it next

- `IGeometryGenerators.GenerateLevelSet` is Manifold's own `LevelSet` (marching tetrahedra on a
  body-centred cubic lattice), reached through `ManifoldKernel.LevelSet`. GE keeps `field < level`.
- It is called with tolerance 0, so crossings are placed by linear interpolation along lattice edges
  and the field is evaluated only at lattice nodes.
- At the bounds the field is clamped to "outside", which is why the solid closes on the box.
- Manifold snaps a crossing that lies within a quarter cell of a node onto the node. Its source says
  this can leave vertices that touch; on these bodies it left none that GE's test objects to.
- Two level sets a tenth of a millimetre apart on a one millimetre lattice are snapped independently
  and are not guaranteed to stay apart. A gap between halves should not be made that way; one solid for
  both halves (zero gap), or one surface shifted along the axis where it is a height field, is safe.

## Kept?

The diagnostic and the `Solid` / `Surface` split are kept. No behaviour changes.

## Next

- b-02: cut with the bisector's own solid, as a checked split, and say what "the cutter" is there.
- Then make the surface know the axis: a height field over the axis plane, held between the two skins
  (each column of the grid is bounded above by the upper skin and below by the lower one, the line pins
  it, a membrane fills the rest). A height field cannot turn over, and a slab made by sliding it along
  the axis cannot cross itself however steep it is (added to GeometryEngine as `Modifiers.Thicken`,
  GE commit 5863e0a, with tests). Columns whose bounds conflict are exactly where the body is undercut
  along the axis, and are the measure of the compromise on larynx_large.
