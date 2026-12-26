# s-06 the surface kept in from the mould's walls: two versions, neither kept

Track S, round 2. A record of something that did not work. No scorecard of all eight; the figures are from
scorecard runs of chin, larynx_large and scalp at the chosen wall (1.5% + 15 mm), against s-05. None of the
code is in the branch.

## Why

After s-05 one half of sixteen is under the aim of a thin end no thinner than about 0.8 of the wall: chin's
lower half, 9.3 mm = 0.57 of its 16.4 mm wall, at one corner of the block's base. The thought was a rule
that would hold for any body: keep the mating face in from the mould's walls by a share of the mould's own
wall. "The mould's own wall" can be measured and need not be told: the least mould there is behind the
body. And "a wall" can be told from a face the surface is meant to come out through: a face of the mould's
outside that looks along the pull more than across it.

## Along the axis

First with the distance taken along the parting axis, which is all a height field knows without more
work: over every node, the wall above and the wall below, each kept nine tenths of the wall off.

| body | thin end, share of the wall: s-05 -> this | thin end over thick end | under 60 deg at the outside, mm |
|---|---|---|---|
| chin | 0.95 / 0.57 -> 0.61 / 0.56 | 0.40 / 0.39 -> 0.40 / 0.39 | 0 / 43 -> 0 / 42 |
| larynx_large | 0.82 / 0.84 -> 0.85 / 0.95 | 0.62 / 0.54 -> 0.46 / 0.47 | 50 / 0 -> 54 / 24 |
| scalp | 0.95 / 0.97 -> 0.95 / 0.97 | 0.92 / 0.91 -> 0.92 / 0.91 | 0 / 0 -> 0 / 0 |

Worse on chin, mixed on larynx_large. The reason is in the geometry. Where the body stands tilted in its
block, a line along the axis from a point near one end of the block leaves through the end face and never
meets the wall beside it. So at each end of the block one half has no wall over it as the axis sees it, and
that is the half that runs thin there. The rule protected the other half, and pushed the surface toward the
unprotected one. `chin-halves-along-the-axis.jpg`.

## Square to the wall

Then with each wall moved in by the distance square to itself, and the surface kept on the mould's side of
where it then is, which does see the end of the block.

| body | thin end, share of the wall: s-05 -> this | thin end over thick end | under 60 deg at the outside, mm |
|---|---|---|---|
| chin | 0.95 / 0.57 -> 0.26 / 0.57 | 0.40 / 0.39 -> 0.33 / 0.36 | 0 / 43 -> 0 / 87 |
| larynx_large | 0.82 / 0.84 -> 0.42 / 0.95 | 0.62 / 0.54 -> 0.34 / 0.42 | 50 / 0 -> 72 / 36 |
| scalp | 0.95 / 0.97 -> 0.95 / 0.97 | 0.92 / 0.91 -> 0.92 / 0.91 | 0 / 0 -> 0 / 0 |

Worse again, and visibly: `chin-halves-square-to-the-wall.jpg` has a jagged crest on the mating face at
the top of the block, beside the air channels. In the along-the-axis picture the same place has two pegs
standing out of the face, one at each of two channels. By their place, the mould's outside over those
nodes is the end of a channel, which stands proud of the block's top and has sides that face the pull; the
rule takes them for walls and moves them in. That is read off the pictures and not traced.

And chin's lower half did not move in either version (0.57, 0.56, 0.57). Why the rule does not reach it
was not found. It is thin at the last millimetre of the body's length, near where the block's outline
turns round the end of the block; if the wall there looks across the pull more than along it, the rule
takes it for a face to come out through and keeps nothing from it. That is a guess.

## What it leaves

- The thin end that is left on chin is at the block's base, under one end of the cavity, where the mating
  face leans 12 degrees on its way down from the line. Directly behind the cavity that half has 0.99 of the
  wall.
- A rule of this kind needs to know the block's side from a channel's end, and perhaps to treat a wall
  that turns across the pull as a wall still. `CarriedAlong` already finds the direction the outline was
  carried along; the side of the block is the faces that run along it and are not a channel's. That was
  not built.
- `HeightFieldWallMm` from earlier in the round is the along-the-axis rule with a length in place of a
  share. It is still in the code, off, and by the first table it should not be switched on as it is.
