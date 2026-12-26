# l-01: the line as traced, and where its noise enters

Not a change to the line. Two things are kept here:

1. **The scorecard with fairing switched off** (`FABOLUS_LINE_FAIRING=off`): the line round 1 ended
   with, on all eight bodies, on the moulds as saved (2 mm wall), measured by the scorecard as it
   stands in round 2. It is what l-02 is laid against, so that a difference between the two is the
   fairing and not a change in what is measured.
2. **A measurement of the line after each stage of its trace**, made before anything was changed,
   so that the fix could go where the noise is made.

## The trace, stage by stage

Made with `PartingLineNoiseStudy.WhereTheNoiseEnters` (tests/Fabolus.Core.Tests/Diagnostics). Every
curve is resampled at 2 mm along its own length before it is measured, so a curve with 90 points and
one with 470 are judged alike. Two figures per cell, both RMS in degrees between neighbouring
samples:

- **turn**: how much the curve turns in space.
- **steer**: the part of that turn that lies within the body's surface, the surface's facing being
  taken over about 4 mm of the line and not from the one facet under each sample. Steering is what
  moves the line from side to side across the rim wall. The rest of the turn is the line rising and
  falling along the surface normal.

### What the view's recipe runs

`PartingLineSource.ExtrusionBorder`, which goes through `GeneratePartingLineFromThickness`:

1. `RidgeDetection` finds the rim's two creases as chains of mesh edges.
2. `CreaseOffsetLine` walks the steadier crease half way across the wall, relaxes the result with
   four Taubin passes (each followed by a projection) and unkinks only above 60 degrees.
3. `PartingLineTreatment` makes its aimed repairs (bridge, shift, ease) and then runs a finishing
   flow of 60 passes that keeps a fifth of each smoothing move across the wall and pulls each point
   towards the midpoint of the nearest points of the two creases.

The other smoothers in the code base are not on this path: `PartingLine.Smooth`,
`SmoothPartingLineOnSurface` and `PartingLinePinchFilter` run only on the silhouette source,
`PartingLineStraightening` is not wired in, `ThicknessParting.Relax` is in the fallback trace only,
and the editor's Smooth is a button. The `NeutralBand` the view passes is ignored on this path.

### turn / steer, RMS degrees at 2 mm, after each stage

| body | rim | crease A, as detected | crease B, as detected | offset line, as laid | after the offset's own relaxing | after the aimed repairs | after the finishing flow (the line as traced) | the same, averaged over 3 mm in space | and put back on the facets |
|---|---|---|---|---|---|---|---|---|---|
| chin | 0 | 9.8 / 9.0 | 13.0 / 12.7 | 14.0 / 9.1 | 13.6 / 6.8 | 13.8 / 8.7 | 13.3 / 8.8 | 8.1 / 4.5 | 13.9 / 7.8 |
| ear | 0 | 8.1 / 7.8 | 9.3 / 9.0 | 15.9 / 9.6 | 16.0 / 5.0 | 15.8 / 4.8 | 15.8 / 5.5 | 6.0 / 1.4 | 17.4 / 3.6 |
| eye | 0 | 9.7 / 8.9 | 13.3 / 12.6 | 19.6 / 16.9 | 18.1 / 12.3 | 18.3 / 11.4 | 16.2 / 11.0 | 9.5 / 6.1 | 16.9 / 9.6 |
| larynx_large | 0 | 19.0 / 18.4 | 13.5 / 12.9 | 18.0 / 12.1 | 17.5 / 10.3 | 15.7 / 7.8 | 15.1 / 7.4 | 8.2 / 3.4 | 16.9 / 7.8 |
| larynx_large | 1 | 26.8 / 25.5 | 12.2 / 11.7 | 32.4 / 29.9 | 34.3 / 31.3 | 23.3 / 19.5 | 23.8 / 20.0 | 12.6 / 8.5 | 16.9 / 8.8 |
| larynx_small | 0 | 23.0 / 22.7 | 21.1 / 20.8 | 23.9 / 21.1 | 20.2 / 15.5 | 17.5 / 12.6 | 16.1 / 10.9 | 8.2 / 5.8 | 16.7 / 11.1 |
| larynx_small | 1 | 24.5 / 24.1 | 24.7 / 24.3 | 42.8 / 42.2 | 38.0 / 35.4 | 24.1 / 18.6 | 20.7 / 14.3 | 10.4 / 6.8 | 18.0 / 8.7 |
| nose | 0 | 15.9 / 15.4 | 11.3 / 10.1 | 14.7 / 11.6 | 12.7 / 6.7 | 12.7 / 6.7 | 12.2 / 6.3 | 7.7 / 4.6 | 14.6 / 5.3 |
| scalp | 0 | 6.4 / 5.9 | 5.6 / 5.3 | 5.4 / 3.3 | 6.1 / 2.6 | 5.7 / 2.6 | 5.3 / 2.3 | 4.0 / 1.8 | 5.9 / 2.0 |
| standard | 0 | 16.9 / 16.8 | 9.1 / 8.8 | 10.5 / 7.2 | 10.5 / 5.6 | 10.5 / 5.6 | 10.0 / 4.7 | 4.4 / 2.7 | 10.4 / 3.0 |

The meshes the creases are found on:

| body | mesh edge median / p90 mm | wall mm |
|---|---|---|
| chin | 1.92 / 4.22 | 5.60 |
| ear | 1.83 / 4.03 | 5.21 |
| eye | 1.91 / 4.13 | 5.60 |
| larynx_large | 1.84 / 3.86 | 10.48 |
| larynx_small | 2.08 / 4.35 | 5.73 |
| nose | 1.96 / 3.88 | 5.66 |
| scalp | 2.22 / 4.28 | 5.27 |
| standard | 2.37 / 4.72 | 10.87 |

### What it says

**The noise is in the creases.** As detected, a crease steers 5 to 26 degrees RMS between samples
2 mm apart, and nearly all of its turn is steering: it is a chain of mesh edges, and these meshes
have edges about 2 mm long (4 mm at the ninetieth percentile). The offset line is one of those
creases walked across the wall, so it starts with the same shape. Nothing after that removes it:

- the offset's own four passes take off between none of the steer and half of it (ear 9.6 to
  5.0 degrees, larynx_large's small rim 29.9 to 31.3), because each pass is followed by a
  projection and the count is small;
- the aimed repairs touch a handful of points;
- the finishing flow is deliberately weak across the wall (it keeps a fifth of each move) and
  centres each point between the nearest points of the two noisy creases, which is a noisy target.

**A second, separate noise comes from the facets.** The last two columns are the traced line
averaged over 3 mm of its length in free space, and then put back on the body. In space it turns 4
to 13 degrees. Put back, it turns 6 to 18 again, 10 or more on every body but scalp, while its
steer stays low. That turn is along the surface normal: the rim wall is rounded over five or six
millimetres and the faces across it are two to four millimetres long, so the surface under a
straight path rises and falls by a few tenths of a millimetre. Every projection in the pipeline
puts it back, and no line that stays on the facets can be without it.

So there are two things to remove and they need different handling. Steering is the line's own
fault and can be taken out on the surface. The rise and fall belongs to the mesh; a line can only
lose it by being allowed off the facets.

### Why not mend a stage

Each stage was considered for a fix of its own before a new step was added. Only the third of
these was tried in code; the first two are reasoning from the table.

- **The detector.** The creases would have to be found as smooth curves and not as chains of
  edges. Every later stage, the rim finder and the wall reading included, takes them as they are,
  and the record default has to keep giving the line it gives today. Changing what a crease is
  changes every line already traced.
- **More passes in the offset's relaxing, or a stronger finishing flow.** Both are counts of
  local averaging followed by a projection. They shrink every real bend at the same rate as the
  noise, their effect depends on how densely the loop is sampled, and the projection puts the
  facets' share back after every pass (the last two columns show that happening once).
- **A smoother target for the flow.** The creases, and the middle between them, were faired before
  the wall was read from them. It made no measurable difference to the line (l-02, under what did
  not work): the noise the line carries is its own by then, not the target's.

So the trace is left alone and its result is taken as a measurement of where the middle of the
wall runs; `PartingLineFairing` (l-02) then finds the least-bending curve by that measurement, on
the surface and inside the wall. The same option can let the line float outside the facets; l-05
shows what that buys.

## The scorecard with the line as traced

The four surfaces the view offers, moulds as saved. The loft parts seven of the eight and refuses
larynx_large; the height field parts all eight; no loft's seal is breached. That is where
round 1 ended, and laid against round 1's last attempt (`10-combined`) not one gate, flange or line
figure moves (`scorecard-delta.md`: 0 cells better, 0 worse). The quality columns are new since
then and have nothing to be compared with.

| body | wall mm | loft | height field | sweep | bisector, solid | loft seal breached | steer RMS / max ° (worst loop) | zigzag ° per 100 mm | loft ripple p99 ° | field ripple p99 ° |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | 2.0 | PASS | PASS | WARN | WARN | 0 | 8.5 / 42.0 | 151 | 25.6 | 28.8 |
| ear | 2.0 | PASS | PASS | PASS | PASS | 0 | 6.0 / 41.7 | 310 | 21.5 | 24.0 |
| eye | 2.0 | PASS | PASS | PASS | WARN | 0 | 10.1 / 67.7 | 196 | 50.3 | 22.1 |
| larynx_large | 2.0 | REFUSE (CutterCrossesItself) | PASS | REFUSE (SealBreached) | WARN | 0 | 15.7 / 98.0 | 289 | 62.1 | 34.7 |
| larynx_small | 2.0 | PASS | PASS | REFUSE (SealBreached) | WARN | 0 | 9.6 / 65.3 | 338 | 25.7 | 30.7 |
| nose | 2.0 | PASS | PASS | PASS | PASS | 0 | 6.8 / 20.2 | 171 | 20.4 | 26.2 |
| scalp | 2.0 | PASS | PASS | PASS | WARN | 0 | 2.6 / 14.9 | 41 | 7.2 | 21.0 |
| test_bolus_standard | 2.0 | PASS | PASS | REFUSE (CutterCrossesItself) | PASS | 0 | 4.4 / 20.6 | 212 | 11.5 | 10.7 |

Steer is the scorecard's own figure, on the line's own points (about 2 mm apart); zigzag is the
scorecard's measure of turning that reverses, over the whole line. The loft is the view's default.
"Sweep" is the marching sweep; the bisector shown is the one cut by its own solid, which is how the
view cuts it (the scorecard also has a row for the bisector cut the plain way, which the view does
not run).

## Pictures

- `<body>-line.jpg`: the line as traced, redder where it turns more sharply, with the rim's two
  creases. The close-ups are at the sharpest turn and at the point furthest off the wall's middle.
  The traced line can be seen following the creases' zigzag there (larynx_small, eye, chin).
- `<body>-flange.jpg`, top row: the loft's mating face coloured by slope. The fan of streaks round
  ear and nose and the red strip at eye's lower corner are the line's wobble carried outwards.
- `<body>-halves.jpg`: each half from its mating side. The edge of the cavity is the line as cut.

There is no sheet of the stages themselves. The `<body>-fairing.jpg` sheets in l-02 draw both
creases with the traced line and the faired one, whole and close in at the traced line's sharpest
turns.
