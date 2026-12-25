# a-01 membrane through the rim

Track A, first recorded attempt. Code: commit `9d7d1ee` (the sweep, its checked route, the scorecard
measures and the unit tests). Full eight-body run, every sweep.

## Idea

Make the parting surface a height field over the plane across the axis: one height `z = h(u, v)` per point
of the mould's footprint, on a 1 mm grid. Such a surface cannot turn over, cannot lie over itself and its
two sides cannot hook when pulled along the axis, because all three need two heights over one point. The
split is then two plain booleans, one per half: the mould intersected with everything under the surface
and with everything over it, each tool a clean closed prism built from the grid itself. Nothing is
extruded along normals and nothing is repaired.

The surface is a membrane (least mean-square slope) held to three things: it passes through the parting
line, it stays under the body's upper skin and over its lower skin (so it leaves the body only at the
rim), and outside the body it is free.

## What changed

- `PartingMeshSweep.HeightField` (appended) and `PartingMeshParameters.HeightFieldCellMm` (1.0),
  `HeightFieldMaxSlopeDeg` (90 = never let go of the line). No existing default changed.
- `src/Fabolus.Core/Geometry/HeightFieldParting.cs` (new): `Layout` (the grid over the footprint),
  `LimitsFromLine` (per-node ceiling and floor from the body's two skins and the line), `Solve(layout,
  limits, options, start)` (the membrane; the limits are an input, so another provider can supply them),
  `Surface`, `Read`, `Slab` (the kerf), `Tools` (the two half-space solids), `RealisedLine`.
  The axis is an input everywhere; nothing in here fits one.
- `PartingMeshFeature`: `GenerateFlangeSurface`, `ExtrudeFlange`, `SplitMouldByHalfSpaces`,
  `CutMouldReporting` and the replay `SplitMould` branch on the new sweep; new
  `SplitHeightFieldVerified`.
- Scorecard: the sweep is in `Sweeps` with its own rows and tiles; two new tables (below).
- `HeightFieldPartingTests` (real engine, no mocks), `HeightFieldProbe` (diagnostic).

### What "the cutter" is, and what the gates see

Recipe: `Sweep = HeightField, SplitMethod = ShiftedHalfSpaces, Verification = Checked`.

- The halves are `mould ∩ {z < h - g/2}` and `mould ∩ {z > h + g/2}` with `g = Depth` (0.1 mm). What is
  removed from the mould is exactly `mould ∩ slab`, the slab being the solid between the surface shifted
  down and up by `g/2`. That slab is "the cutter": `CheckCutter` is run on it (closed, manifold, no
  self-intersection) and it is what `CheckPieces` is given for the volume balance. Both half-space tools
  are put through `CheckCutter` as well. No gate is bypassed and no tolerance was touched.
- The seal gate does not apply: the seal is the inner edge of an annular flange, sunk into the body. This
  surface has no inner edge; it spans the whole footprint. The scorecard shows `n/a`, as it already does
  for the bisector.
- No speck clearing: a cut that leaves a sliver is refused, not tidied.
- The slab is two copies of the grid shifted along the axis plus upright walls round the rim of the grid.
  Shifting along the axis (not along normals) is why it cannot cross itself however steep the surface is,
  which is the fault the thin normal extrusion has (loft on larynx_large: 4066 cutter crossings; here 0 on
  every body).

### Earlier half-space failures, settled first (Stage 0)

Half-space cutting was tried twice before and failed. Before building anything, flat clean prism tools
were run against all eight saved moulds: `Intersect(mould, below)`, `Intersect(mould, above)` and
`Intersect(mould, slab)` were watertight and manifold with volume error 0.0000 mm³ on every one
(193-883 ms for the three). So GeometryEngine's booleans are sound against a clean closed tool; the old
failures were the tool (a tube from the annular flange, and a flange-extruded solid). No GeometryEngine
change was needed. The same run showed why a flat plane is not enough: the lower half comes out in two
pieces on standard, larynx_small and scalp.

### Track B's `Thicken`

GeometryEngine `5863e0a` on `feat/split-mould-b` adds `Modifiers.Thicken(surface, direction, thickness)`,
which does what `HeightFieldParting.Slab` does. I read it and did not take it: the half-space tools need
the same builder with a flat far side (`Solid`), so the slab comes free, and it leaves Track A with no
GeometryEngine change. At integration `Slab` can be swapped for `Thicken` with no change in result.

## Result

Verdicts and separability (baseline loft → this sweep):

| body | loft verdict | field verdict | turned over mm² | doubled over mm² | pull overlap mm³ | cutter crossings |
|---|---|---|---|---|---|---|
| chin | WARN | PASS | 7.3 → 0 | 1 → 0 | 0.4 → 0 | 0 → 0 |
| ear | PASS | PASS | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| eye | PASS | PASS | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| larynx_large | REFUSE | PASS | 6868.5 → 0 | 5559.3 → 0 | 881.6 → 0 | 4066 → 0 |
| larynx_small | REFUSE | PASS | 7.9 → 0 | 0.5 → 0 | 0 → 0 | 75 → 0 |
| nose | PASS | PASS | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| scalp | PASS | PASS | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| standard | PASS | PASS | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |

All eight: two halves, each watertight and manifold, volume error 0, mould surface unchanged, no warning.

Mating face slope (loft → field):

| body | median ° | p90 ° | max ° | % past 45° | |
|---|---|---|---|---|---|
| chin | 21 → 23.3 | 38.1 → 42.8 | 82.9 → 73.2 | 6.9 → 8.4 | worse |
| ear | 5.2 → 4.6 | 9.8 → 9.7 | 49.6 → 48.8 | 0.2 → 0.1 | better |
| eye | 13.2 → 13.6 | 29.8 → 25.1 | 72.8 → 68.3 | 3.2 → 2.1 | better |
| larynx_large | 31.8 → 32.1 | 80.5 → 67.7 | 90 → 87.6 | 37.9 → 33.1 | better |
| larynx_small | 26.2 → 28.1 | 51 → 49.1 | 89.9 → 77.5 | 15.7 → 14.8 | better |
| nose | 16.5 → 14 | 30.6 → 30.2 | 44.2 → 51.6 | 0 → 0.4 | p90 better, 2.9 mm² past 45° |
| scalp | 28.3 → 28.4 | 44.2 → 44.1 | 59.4 → 70.8 | 9.5 → 9.2 | same |
| standard | 7.5 → 6.4 | 15.3 → 12.5 | 36.1 → 42.1 | 0 → 0 | better |

So it does not beat the loft on chin, and nose has 2.9 mm² past 45° where the loft has none. The maximum
is higher on nose, scalp and standard: a membrane held to a curve is steepest right at the curve.

Where the body is really parted (new table; the surface meets the skin near the traced line, not on it):

| body | off the traced line, mean / p90 / max mm | % of length past 1 mm | % past 3 mm |
|---|---|---|---|
| chin | 0.24 / 0.52 / 2.2 | 4.1 | 0 |
| ear | 0.11 / 0.27 / 1.1 | 0.1 | 0 |
| eye | 0.19 / 0.45 / 1.7 | 3.1 | 0 |
| larynx_large | 0.81 / 3.04 / 6.5 | 20.3 | 10.5 |
| larynx_small | 0.38 / 0.94 / 3.3 | 8.2 | 0.2 |
| nose | 0.19 / 0.41 / 0.7 | 0 | 0 |
| scalp | 0.17 / 0.35 / 1.6 | 1.1 | 0 |
| standard | 0.07 / 0.16 / 0.4 | 0 | 0 |

This is with the line held everywhere, so it is not a chosen trade: it is the 1 mm grid (a node is held to
the range of line heights within a cell of it, and where the line climbs steeply that range is wide), and
on larynx_large the eight places where the line's footprint crosses itself, where no height field can
follow both branches. The "% outside the rim wall" column (6-62%) is harsh on purpose: the wall between the
rim's two creases is 0.6-1.6 mm wide, so a line 0.4 mm off its middle is often past a crease. It needs a
finer grid near the line to come down; larynx_small's 62% needs looking at.

Cavity undercut (new table; the body's own skin a half holds the wrong way round, % of body skin):
field vs loft is level everywhere it can be compared (chin 5.8 vs 5.4, ear 2.6 / 2.6, eye 6.7 / 6.8,
larynx_small 6.2 / 4.4, nose 2.2 / 2.4, scalp 2.7 / 2.7, standard 3.7 / 3.6); larynx_large 9.0 (the loft's
50.1 is a 99.6 / 0.1 split, not a comparison). The least any height field over these axes could leave is
0-2%, so most of what is held comes from where the line was traced, not from the surface.

Existing sweeps: identical to the baseline in every cell.

## Kept?

Kept. It is the first recipe to return two halves with nothing to warn of on all eight bodies, both larynx
bodies included.

## What it does not do, and next

- Slope is set by the line: a surface through a curve is at least as steep as the curve climbs (chin 80°,
  larynx 85-88°). The membrane cannot flatten that, only choose how fast it dies away. Next: charge slope
  past 45° more heavily with the line still held (a-02), then measure what letting go of the line buys and
  costs (a-03), then Track C's axis under this surface.
- Rim departure at 1 mm: try 0.5 mm.
- Not wired into the app (`PartingSplitViewModel.OfferedSweeps`, its recipe, its seal display).
