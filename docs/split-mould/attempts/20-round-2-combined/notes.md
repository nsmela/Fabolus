# 20 round 2 combined: the two parting meshes the app would use, at the wall it now builds

Everything round 2 has merged so far, in one scorecard: the wall sized from the body (track M), the
line made fair and held to its wall with a steadier pull (l-02, l-06, l-07), and the height field
carried on the line, run along the block, its crumbs cleared and a slope asked at the line (s-01,
s-03, s-04, s-07). All eight bodies, **Loft to the mould** and **Height field**, every mould built
again with wall, base and top each 15 mm plus 1.5% of the body's longest side
(`FABOLUS_SCORECARD_WALL=1.5%+15`), which is what the mould view builds by default. Laid against
[q-04](../q-04-wall-15mm-plus-1p5pct/notes.md), round 1's recipe at the same wall
(`scorecard-delta.md`).

The height field's figures are those of
[s-07](../s-07-a-slope-at-the-line-at-the-decided-wall/notes.md), recorded on the same source; they
came out the same to the last figure. What this run adds is the loft beside it on the merged tree.

## What the halves look like

`<body>-halves.jpg`: the loft's two halves on the upper row, the height field's on the lower.

**The height field's halves are blocks; the loft's are not, on four bodies.**

- **chin.** The loft's mating face is a fan of flat strips from the cavity to the outside, with a
  crease between each pair, and the lower half tapers to nothing along its base: a red and orange
  band runs the whole length of that edge and round the cavity. The height field's face is one
  smooth sheet and its upper half is a slab. Its lower half is the one half that is still a wedge
  (0.55 of the wall at one corner of the base), with a thinner band round the cavity.
- **scalp.** The loft's upper half is a curved shell with a red band of thin mould right round the
  cavity and orange along three of its outer edges: 0.44 of the wall at its thin end, 111 mm of
  outer edge under 60 degrees, 1190 mm2 of mould under a millimetre. The height field's is a block
  with a thin trace along the top and the lower left of the cavity: 0.95, none, and 403.
- **larynx_large.** The loft is refused (its cutter crosses itself); what it would have cut has
  both thin ends at nothing. The height field parts it into two whole blocks. The face is an S,
  because the line is: it lies 21 mm (RMS) off any flat plane.
- **larynx_small.** The loft is refused for crumbs it cannot clear (ten at the first cut, three
  left). The height field parts it (five crumbs at the first cut, none left). Thin mould beside its
  two channels and at the flap at the top of the cavity is still there.
- **ear, eye, nose, the standard body.** Both parting meshes give two sound blocks. The height
  field's face is the smoother one on all four.

## Figures

Upper half / lower half. A thin end is how thick a half is along the pull where it is thinnest, as a
share of the mould's wall.

| body | parting mesh | verdict | thin end, share of the wall | outer edge under 60 deg, mm | under 1 mm by the cut against the cavity, mm2 | against a channel, mm2 | roughness p99, mm | face past the line's own heights, mm |
|---|---|---|---|---|---|---|---|---|
| chin | Loft | passes | 0.19 / 0.00 | 46 / 90 | 134 / 670 | 0 / 0 | 0.066 / 0.067 | 0.4 |
| chin | Height field | passes | 0.87 / 0.55 | 0 / 43 | 75 / 327 | 0 / 0 | 0.079 / 0.079 | 5.7 |
| ear | Loft | passes | 1.04 / 0.83 | 0 / 0 | 0 / 6 | 14 / 0 | 0.029 / 0.029 | 0.1 |
| ear | Height field | passes | 1.07 / 0.92 | 0 / 0 | 0 / 5 | 0 / 0 | 0.013 / 0.013 | 0.8 |
| eye | Loft | passes | 1.00 / 1.04 | 0 / 0 | 74 / 30 | 0 / 47 | 0.044 / 0.043 | 0.1 |
| eye | Height field | passes | 0.98 / 1.14 | 0 / 0 | 41 / 23 | 0 / 101 | 0.032 / 0.032 | 0 |
| larynx_large | Loft | refused: the cutter crosses itself | 0.00 / 0.00 | 250 / 153 | 741 / 692 | 42 / 52 | 0.175 / 0.174 | 0 |
| larynx_large | Height field | passes | 0.82 / 0.84 | 47 / 0 | 508 / 157 | 20 / 30 | 0.090 / 0.089 | 0.5 |
| larynx_small | Loft | refused: crumbs left | 0.98 / 0.91 | 41 / 0 | 111 / 54 | 0 / 25 | 0.085 / 0.087 | 0.1 |
| larynx_small | Height field | passes | 1.23 / 0.94 | 2 / 0 | 265 / 85 | 110 / 19 | 0.086 / 0.086 | 1.6 |
| nose | Loft | passes | 0.96 / 1.22 | 0 / 0 | 0 / 5 | 0 / 1 | 0.031 / 0.030 | 0.1 |
| nose | Height field | passes | 1.05 / 1.24 | 0 / 0 | 0 / 5 | 0 / 0 | 0.012 / 0.012 | 0 |
| scalp | Loft | passes | 0.44 / 0.96 | 111 / 0 | 1190 / 0 | 0 / 0 | 0.033 / 0.034 | 0.1 |
| scalp | Height field | passes | 0.95 / 0.93 | 0 / 0 | 403 / 0 | 0 / 0 | 0.049 / 0.050 | 0.9 |
| standard | Loft | passes | 0.99 / 1.04 | 0 / 0 | 0 / 3 | 6 / 0 | 0.013 / 0.013 | 0.1 |
| standard | Height field | passes | 1.02 / 1.08 | 0 / 0 | 0 / 5 | 0 / 0 | 0.006 / 0.006 | 0.1 |

The loft parts 6 of 8 at this wall and the height field 8 of 8. On the moulds as saved, with 2 mm
of wall, the loft parted 7 of 8 ([l-07](../l-07-a-steady-pull/notes.md)): larynx_small's loft is
refused at this wall and was not at that one.

Against round 1's height field at the same wall (q-04), upper / lower:

| body | thin end, share of the wall: round 1 -> now | outer edge under 60 deg, mm | under 1 mm by the cut against the cavity, mm2 | roughness p99, mm |
|---|---|---|---|---|
| chin | 0.01 / 0.00 -> 0.87 / 0.55 | 54 / 59 -> 0 / 43 | 168 / 572 -> 75 / 327 | 0.092 / 0.090 -> 0.079 / 0.079 |
| ear | 1.04 / 0.86 -> 1.07 / 0.92 | 0 / 0 -> 0 / 0 | 0 / 2 -> 0 / 5 | 0.043 / 0.043 -> 0.013 / 0.013 |
| eye | 1.00 / 1.13 -> 0.98 / 1.14 | 0 / 0 -> 0 / 0 | 62 / 23 -> 41 / 23 | 0.064 / 0.065 -> 0.032 / 0.032 |
| larynx_large | 0.10 / 0.08 -> 0.82 / 0.84 | 79 / 140 -> 47 / 0 | 663 / 172 -> 508 / 157 | 0.121 / 0.121 -> 0.090 / 0.089 |
| larynx_small | 1.22 / 0.93 -> 1.23 / 0.94 | 25 / 0 -> 2 / 0 | 243 / 44 -> 265 / 85 | 0.121 / 0.121 -> 0.086 / 0.086 |
| nose | 0.98 / 1.22 -> 1.05 / 1.24 | 0 / 0 -> 0 / 0 | 4 / 2 -> 0 / 5 | 0.055 / 0.056 -> 0.012 / 0.012 |
| scalp | 0.95 / 0.82 -> 0.95 / 0.93 | 0 / 0 -> 0 / 0 | 686 / 0 -> 403 / 0 | 0.075 / 0.075 -> 0.049 / 0.050 |
| standard | 1.02 / 1.08 -> 1.02 / 1.08 | 0 / 0 -> 0 / 0 | 0 / 8 -> 0 / 5 | 0.027 / 0.026 -> 0.006 / 0.006 |

## What is not better, and what is worse

- **larynx_small's thin mould against the cavity is up, not down**: 243 / 44 to 265 / 85 mm2. The
  surface now follows the line, and on this body the line runs over a flap a few tenths of a
  millimetre thick.
- **eye beside its pour channel**: 54 to 101 mm2 under a millimetre on the lower half.
- **chin's face leaves the line's own range of heights by 5.7 mm** where round 1's left it by 1.6.
  The surface is run along the block away from the line so that neither half tapers to nothing,
  and on chin the block lies at a slant to the pull. It is what the yardstick calls a curved face.
- **The line itself is still called noisy on six bodies** by the yardstick (wobble 0.24 to 0.29 mm
  RMS; only scalp and the standard body are under 0.2). Made fair on the body it turns less
  sharply and less often (larynx_large 75 sharp turns to 63, larynx_small 51 to 37), but a line
  that stays on the body's facets follows them up and down. Letting it float off the facets is
  measured in [l-05](../l-05-float-half-a-millimetre/notes.md) and is not switched on.
- **Every split through these lines curves** on chin, scalp and both larynx bodies: the line lies
  8.8, 17.1, 21.4 and 12.1 mm (RMS) off the flat plane that fits it best.
- **The height field takes longer**: surface and cut together 4.6 s on larynx_large against 1.8 s
  for the loft, 2.8 s against 0.5 s on scalp, on this run's clock.
