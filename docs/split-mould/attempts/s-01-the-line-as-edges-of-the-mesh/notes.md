# s-01 the parting line as edges of the surface's own mesh

Track S, round 2. Height-field sweep only. This folder is the record of how the line came to be carried
and of the three checks that were tried on the way and are not in the code any more. The numbers are from
the surface study (`SplitSurfaceStudy`), on the moulds as the fixtures hold them; the scorecard runs of the
recipe as it ended up are s-03, s-04 and s-05.

## The fault

Round 1's surface is a grid with a node every millimetre. A line that runs between the nodes is only known
to it as a range of heights the nodes beside it have to lie in, so the edge the mating face meets the cavity
by is wherever a facet happens to cross the body's skin: beside the line, in steps a cell long. Seen face on
it is a staircase, and the body is parted a fraction of a millimetre off the line it was given.

## What was built

`HeightFieldOptions.OnLine` / `PartingMeshParameters.HeightFieldOnLine`, off by default, on in the view and
in the scorecard's recipe. With it the line's own points are vertices of the surface and its segments are
edges, at the heights they were traced at:

- `HeightFieldTriangulation`: the grid's triangles with extra points put in and given edges held, by flips.
- `HeightFieldSeam`: which stretches of the line can be carried, the links of the grid the line cuts (the
  grid on one side of the line no longer pulls on the grid on the other except through the line), and the
  mesh.

A height field has one height over a point, so not all of a line can be carried. Left to the grid as
before are: a stretch another stretch passes over or under within reach (seen along the axis the line
crosses itself, or two strands run one above the other); a stretch that climbs past 75 degrees; and a
stretch buried under the skin it is meant to part. What is carried is reported by the solve
(`LineCarriedMm` of `LineLengthMm`).

## The three checks that were tried and taken out

Carrying the line left one flake of mould with no volume on larynx_large: a facet from the line to the
first node inside the body is straight, the skin beside the line is not, and where the two graze the cut
shuts a film between them. Three rules were tried that looked at the finished surface beside the line and
let the line go, a cell each way, wherever the surface had come out on the wrong side of a skin, and
solved again.

| body | plain grid: off the line mean mm | carried, no check: carried of line mm, off the line | check against any skin | check against skin that faces the surface |
|---|---|---|---|---|
| chin | 0.243 | 244 of 263, 0.219 | 135, 0.226 | 185, 0.224 |
| ear | 0.128 | 258 of 258, 0.104 | 95, 0.125 | 126, 0.120 |
| eye | 0.202 | 165 of 165, 0.168 | 94, 0.184 | 119, 0.177 |
| larynx_large | 0.856 | 626 of 822, 0.812, **refused: 1 flake** | 213, 0.839 | 370, 0.825, **refused: 1 flake** |
| larynx_small | 0.369 | 340 of 421, 0.267 | 258, 0.293 | 297, 0.278 |
| nose | 0.193 | 157 of 157, 0.089 | 70, 0.133 | 126, 0.115 |
| scalp | 0.180 | 417 of 430, 0.105 | 246, 0.147 | 354, 0.126 |
| standard | 0.092 | 407 of 407, 0.069 | 316, 0.077 | 354, 0.072 |

The check against any skin passed all eight and gave away half the line to do it: on nose 70 mm of 157 was
still carried. On a perfect sphere it let go nine millimetres of a great circle, because skin seen edge on
is on both sides of any surface through it. The check against skin that faces the surface kept more of the
line and did not clear the flake. A third that skipped skin seen edge on kept a little more than the first
and was no better at the flake. None of them is a rule about the line; each is a guess at where the cut
will leave something, made before the cut.

What replaced them is to make the cut and look (s-04): the height-field route now clears specks as the
flange route does, by moving the surface at the speck and cutting again. With that the flake is cleared and
no check is needed, so the line is carried wherever the three rules above allow: the "no check" column,
with larynx_large passing.

## What it does and does not do

- Where the line is carried, the surface passes through it. The half's own edge at the cavity is still not
  exactly on it, for two reasons that are not the surface's: the cut has a width (each half's face is the
  surface moved 0.05 mm along the axis), and where the mating face leaves the line at a shallow angle to
  the body's skin that 0.05 mm becomes several times as much along the skin. That is the feather lip of
  the scorecard's ranked list, which this attempt does not address; the launch options
  (`HeightFieldLaunchDeg`, `HeightFieldLaunchReachMm`, and the lean the limits carry a node) are the place
  for a slope at the line and are left in, off.
- Where the line is not carried it is as round 1 left it. On larynx_large that is 200 mm of 822, nearly all
  of it where two or three strands of the line run one above the other at the ends of the C; no surface
  with one height over a point can part the body on all of them.
- The staircase is gone where the line is carried. See the close-ups in s-03.

## Not kept besides

- A band of free nodes round the line in place of cut links, in several widths: more specks (chin 1 to 2,
  larynx_large 11).
- `HeightFieldWallMm`, keeping the surface a set distance in from the mould's top and bottom: did nothing
  for the flakes it was written for (they were not at the top or the bottom) and is left in, off, unproven.
