# c-03: the loft's own faults - the seal through a thin wall, and the cutter at a fold

## Idea

After c-02 the loft was refused on larynx_small for two things that are not the axis's:

- **Seal, 2 points.** The loft starts from a ring 2.5 mm into the body along its normal. At loop
  points 51 and 52 the body is 0.75 and 1.1 mm thick that way, so the ring is out of the far side
  (0.26 and 0.17 mm outside).
- **Cutter, 71 crossings, from a surface with none.** Thickening moves each vertex along its
  area-weighted normal. Along a sharp fold that normal is carried by the larger faces and leans more
  than a right angle from the smaller ones, so the copy of the vertex comes out through a face it
  belongs to. 67 of the crossings are on one fold near loop points 140-152 (where the body faces the
  loft's centre and the bled strip lies back against the first rings at 30-60 degrees), the rest on
  the hole patch. This agrees with Track B's finding for the bisector: crossings sit at a crease
  steeper than 45 degrees close to the open edge, and the repair leaves them.

Both are fixed where they are made, not afterwards.

## What changed

- `PartingLoftOptions.SealBleedRing` (default off): each ring point that is not inside the body by
  the seal margin goes to the deepest point along its own line, and where that line only grazes the
  body (a lip a millimetre thick, the normal lying along its face) to the deepest along the first
  line turned 20, 40 or 60 degrees round the loop's tangent that goes properly in. Checked again after
  the fold repair. A point that was well inside is not moved.
- `PartingMeshThickening.ExtrudeFacingFolds` (new value; `Extrude` stays the default):
  `IPartingTools.ExtrudeFlangeFacingFolds`. A vertex whose weighted normal is more than 60 degrees
  from one of its faces is moved instead along the direction that faces all of them - the centre of
  the smallest cap holding its face normals. Every other vertex moves exactly as before, so a surface
  without a fold gives the identical cutter. The cutter is not smoothed, remeshed or repaired.
- `PartingLoftOptions.Centre = LeastDoublingBack` (default `MeanOfLine`): the loft takes its bearings
  from the point the footprint doubles back least about. Returns the mean itself when the footprint
  does not double back about it, which is every body but larynx_large.
- `PartingAxisFit` (Loft objective): where some direction has no back-step at all, only such
  directions stay. c-02 let a direction with a hundredth of a degree of it through as equal.
- Recipe: `Thickening = ExtrudeFacingFolds`, `Loft = { SealBleedRing = true, Centre = LeastDoublingBack }`.
- Tests: `FoldFacingExtrusionTests`, `MouldLoftOptionsTests`, more `PartingAxisFitTests`.
  Diagnostics: `SplitMouldLineStudy.SteepStretches` / `AxisByObjective`, `SplitMouldLoftStudy`.
- The `-axis` sheets' captions no longer run into each other.

## Result against the baseline (MouldLoft)

| body | axis off fitted | verdict | seal breached | cutter crossings | turned over mm² | doubled over mm² | overlap mm³ | % past 45° |
|---|---|---|---|---|---|---|---|---|
| chin | 8.1° | WARN → **PASS** | 0 | 0 | 7.3 → 0 | 1 → 0 | 0.4 → 0 | 6.9 → 5.2 |
| ear | 0° | PASS | 0 | 0 | 0 | 0 | 0 | 0.2 |
| eye | 0° | PASS | 0 | 0 | 0 | 0 | 0 | 3.2 |
| larynx_large | 14.6° | REFUSE | 0 | 4066 → 918 | 6868 → 2422 | 5559 → 975 | - (one piece) | 37.9 → 38.7 |
| larynx_small | 5.6° | REFUSE → **PASS** | 2 → 0 | 75 → 0 | 7.9 → 0 | 0.5 → 0 | 0 | 15.7 → 13.7 |
| nose | 0° | PASS | 0 | 0 | 0 | 0 | 0 | 0 |
| scalp | 9.6° | PASS | 0 | 0 | 0 | 0 | 0 | 9.5 → 1.4 |
| standard | 0° | PASS | 0 | 0 | 0 | 0 | 0 | 0 |

The loft passes seven of eight with no warning. Ear, eye, nose and standard are cell for cell the
baseline. Line: back-steps and footprint crossings are 0 on every body but larynx_large (chin's one
back-step from c-02 is gone).

Other sweeps, from the thickening alone: chin SurfaceSweep REFUSE → WARN (cutter 6 → 0; it still
turns over 8.2 mm² and fouls 2.3 mm³); larynx_small SurfaceSweep cutter 48 → 8, bisector 260 → 225;
larynx_large SurfaceSweep 1329 → 1206, bisector 41 → 30; standard SurfaceSweep 88 → 77. What is left
on those is not folds: standard's swept surface crosses itself 19 times before it is thickened, and a
copy of a surface that crosses itself crosses itself. 69 cells better than the baseline, 44 worse.

## What the pictures show

- `larynx_small-flange.jpg`, MouldLoft row: green and yellow all round with red where the line itself
  climbs, no magenta, two pieces, nothing fouling. The SurfaceSweep and bisector rows beside it still
  show magenta at the notch and foul (220 and 1099 mm³).
- `larynx_large-flange.jpg`, MouldLoft row: with the least-doubling-back centre the loft is a clean
  fan over one lobe and nothing useful round the other; the cut gives one piece. The numbers are
  smaller than with the mean centre (turned over 7553 → 2422 mm², cutter 3730 → 918 in a scratch run
  of the same build) but it is not a parting surface either way.
- `<id>-axis.jpg`: red is where the line climbs past 45 degrees against the axis in force.

## Measured beside it (diagnostics, this build)

- Where the loft leaves into the body (`SplitMouldLoftStudy.LoftLaunch`): 0 points on chin, ear, eye,
  nose, scalp, standard; larynx_small 16 of 222 points (31 mm of line, up to 2.7 mm deep);
  larynx_large 300 of 473 (541 mm, up to 5.2 mm deep).
- Line still past 45 degrees and what it would take (`SplitMouldLineStudy.SteepStretches`): scalp
  20 mm, all within a quarter-wall's reach of the centre; chin 11.1 mm, none of it (needs the line
  about 2.4 mm off the rim); eye 4.4 mm (1.0 mm off the rim); larynx_small 85.6 mm, 20.4 within reach
  and 65.2 not (up to 4.7 mm off); larynx_large 190 mm, 37 within and 153 not (up to 7.2 mm off).
  No re-routing was built; moving the line off the rim has not been approved.
- Skin against its own half's pull by more than 3 degrees, whatever the flange
  (`SplitMouldLoftStudy.SkinAgainstThePull`): ear 0.8%, nose 0.4%, standard 1.8%, scalp 2.1%, eye
  2.8%, chin 3.7% (492 mm²), larynx_large 7.0% (3126 mm²). larynx_small comes back as one region -
  the line does not cut its skin in two in this measure - so it has no figure.

## What is wrong with it / not shown

- larynx_large is still refused on the loft and will stay so: no direction within 45 degrees sees its
  footprint whole from any centre, and the loft leaves into the body along 60% of the line.
- `LeastDoublingBack` changes only larynx_large, and does not make it split. No verdict depends on
  it. It is on in this run's recipe; nothing here says the app needs it.
- larynx_small passes every gate, but 31 mm of its loft still starts inside the body (the line runs
  under a nub there). The gates do not count that; the halves separate with 0 mm³ fouling.
- At the two moved points the ring now goes in along a line turned 20 degrees round the loop's
  tangent, so the seal strip leaves the line at a slightly different angle there. The ring's
  shallowest point is 0.42 mm inside the body (scratch harness, same build); before the turn was
  added the same two points were only 0.02 and 0.08 mm inside.

## Kept?

Yes: `SealBleedRing` and `ExtrudeFacingFolds` stay on in the recipe. `LeastDoublingBack` stays on in
the recipe as recorded, with the caveat above.
