# s-03 the line carried and the surface run along the block, on the moulds as saved

Track S, round 2. Height-field sweep on the eight fixtures as they are saved (2 mm wall), with the recipe
the view now uses: the parting line carried as edges of the surface's own mesh (`HeightFieldOnLine`, see
s-01), the surface run along the block the mould was cut from (`HeightFieldLeaveSquare`), the checked split
clearing the crumbs its first cut leaves (see s-04), and the faired line. Compare with
`q-01-quality-baseline`, the round-1 surface on the same moulds. The same recipe on moulds built again is
s-04 (2 mm) and s-05 (the wall the owner chose), and s-05 is where the second of these changes shows.

**8 of 8 part into two closed halves**, none turned over, none doubled over, no overlap when pulled, no
crumbs left. Round 1's result is kept.

## Along the block

Round 1's surface lies level across the parting axis wherever nothing bends it. The parting axis is the
line's own, and on a body that stands tilted in its block it is not square to the direction the mould's
outline was carried along: 26 degrees off on chin, 22 on larynx_large. A surface level across such an axis
cuts the block on the slant. It meets the block's two flat ends at the tilt, each half runs out to a thin
end at one end of the block, and a thicker wall only makes the thin end longer.

With `HeightFieldLeaveSquare` the surface is solved as a departure from the plane that runs along the
block, found from the mould's own outside (`CarriedAlong`, `RunOf`): wherever nothing bends it the mating
face runs along the block and meets both flat ends square. And the mould's outer faces are the edge of the
surface: a link between two nodes where the surface is already outside the mould weighs almost nothing, so
what lies past the mould has no say in the mating face. A mould that is not an outline carried along one
direction gets only the second of those.

At a 2 mm wall there is little block to run along, so little of it shows here; see s-05.

## Before and after

Each cell is round 1 -> this attempt, upper half / lower half.

| body | verdict | crumbs first cut -> left | off the line, mean mm | under 60 deg at the outside, mm | under 45 deg, mm | thin end, mm | thin end, share of the wall | thin end over thick end | under 1 mm by the cut against the cavity, mm2 | lip under 30 deg, % of the cavity edge | under 1 mm by the cut against a channel, mm2 |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | passes -> passes | 0, 0 -> 0, 0 | 0.242 -> 0.103 | 174 / 106 -> 37 / 82 | 140 / 74 -> 11 / 66 | 0.0 / 0.0 -> 1.2 / 0.0 | 0.00 / 0.00 -> 0.62 / 0.00 | 0.00 / 0.00 -> 0.06 / 0.03 | 138 / 497 -> 185 / 646 | 7 / 26 -> 15 / 38 | 0 / 0 -> 0 / 1 |
| ear | passes -> passes | 0, 0 -> 0, 0 | 0.111 -> 0.063 | 2 / 44 -> 7 / 44 | 0 / 42 -> 0 / 42 | 1.7 / 0.0 -> 1.4 / 0.0 | 0.86 / 0.00 -> 0.68 / 0.00 | 0.57 / 0.57 -> 0.62 / 0.60 | 1 / 0 -> 1 / 1 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 |
| eye | passes -> passes | 0, 0 -> 0, 0 | 0.187 -> 0.077 | 20 / 17 -> 17 / 20 | 10 / 11 -> 9 / 0 | 0.0 / 0.3 -> 0.0 / 0.0 | 0.00 / 0.17 -> 0.00 / 0.00 | 0.87 / 0.96 -> 0.88 / 0.95 | 39 / 19 -> 41 / 29 | 3 / 0 -> 6 / 0 | 39 / 23 -> 30 / 25 |
| larynx_large | passes -> passes | 0, 0 -> 0, 0 | 0.805 -> 0.723 | 99 / 173 -> 91 / 98 | 53 / 124 -> 74 / 64 | 0.0 / 0.0 -> 0.0 / 0.0 | 0.00 / 0.00 -> 0.00 / 0.00 | 0.28 / 0.23 -> 0.52 / 0.35 | 648 / 145 -> 675 / 164 | 4 / 0 -> 6 / 1 | 101 / 17 -> 44 / 44 |
| larynx_small | passes -> passes | 0, 0 -> 0, 0 | 0.380 -> 0.211 | 36 / 32 -> 6 / 25 | 0 / 22 -> 0 / 12 | 0.0 / 0.6 -> 0.0 / 0.0 | 0.00 / 0.32 -> 0.00 / 0.00 | 0.74 / 0.88 -> 0.81 / 0.92 | 189 / 60 -> 267 / 64 | 6 / 0 -> 9 / 0 | 0 / 11 -> 0 / 18 |
| nose | passes -> passes | 0, 0 -> 0, 0 | 0.189 -> 0.048 | 11 / 11 -> 9 / 0 | 2 / 0 -> 0 / 0 | 1.1 / 2.4 -> 0.6 / 2.5 | 0.53 / 1.22 -> 0.31 / 1.25 | 0.52 / 0.93 -> 0.56 / 0.95 | 1 / 0 -> 0 / 2 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 |
| scalp | passes -> passes | 0, 0 -> 0, 0 | 0.175 -> 0.030 | 96 / 25 -> 19 / 15 | 0 / 17 -> 0 / 5 | 0.0 / 1.2 -> 0.0 / 1.3 | 0.00 / 0.60 -> 0.00 / 0.65 | 0.77 / 0.58 -> 0.80 / 0.66 | 552 / 0 -> 860 / 0 | 1 / 0 -> 29 / 0 | 0 / 0 -> 0 / 0 |
| standard | passes -> passes | 0, 0 -> 0, 0 | 0.071 -> 0.021 | 5 / 29 -> 4 / 29 | 0 / 11 -> 0 / 10 | 0.9 / 0.0 -> 0.7 / 0.0 | 0.46 / 0.00 -> 0.36 / 0.00 | 0.83 / 0.95 -> 0.82 / 0.94 | 0 / 9 -> 0 / 8 | 0 / 1 -> 0 / 0 | 0 / 0 -> 0 / 0 |

- **On the line.** The mating face's edge at the cavity is 0.02 to 0.10 mm off the traced line on six
  bodies, from 0.07 to 0.24. larynx_small 0.21 from 0.38. larynx_large 0.72 from 0.81: 200 mm of its 822
  cannot be carried by a surface with one height over a point, where two or three strands of the line run
  one above the other at the ends of the C, and there it is as round 1 left it.
- **Knife edges at the outside** (the mating face meeting an outer face under 60 degrees): less on chin's
  upper half (174 to 37 mm), scalp (96 to 19), larynx_small (36 to 6) and larynx_large's lower half (173 to
  98); no better on ear's lower half (44) and chin's lower half (106 to 82).
- **Thin ends.** At 2 mm a half is as thin at its ends as the mould is, and several are at nothing at one
  end on any surface: a thin end here is the mould's.
- **The lip at the cavity is worse**, and this is the cost of carrying the line. The share of the cavity
  edge where one half is left a lip under 30 degrees goes from 26% to 38% on chin's lower half and from 1%
  to 29% on scalp's upper, and the skin under 1 mm the cut leaves against the cavity grows on chin, scalp
  and larynx_small. Cut at the line, the surface on one side no longer pulls on the surface on the other,
  so the mating face leaves the line at whatever slope the open surface outside settles to; in round 1 it
  left along the chord through the body, which happened to be nearer square to the skin. s-05 has the
  figures at the chosen wall and what a slope asked for at the line does to them.

## Pictures

`<body>-halves.jpg`: each half alone from its mating side and across its thickness. `<body>-halves-detail.jpg`:
each half's mating face with what is rough on it marked, and close-ups of its worst places: the roughest
patch, the largest thin patch, and the place its edge at the cavity is furthest off the line. On chin the
rough is all within a few millimetres of the cavity, the thin patch is the lip, and the furthest off the
line (2 mm) is at the two corners where the line turns down too sharply to be carried.
