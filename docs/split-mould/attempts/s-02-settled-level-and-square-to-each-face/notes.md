# s-02 three ways of shaping the face away from the line that were not kept

Track S, round 2. Height-field sweep only. Nothing of these three is left in the code; this folder is the
record of what they did. They were measured with the surface study (`SplitSurfaceStudy`, one run a body,
pictures and a json of its own), not with the scorecard, so there are no scorecard files here.

All three were tried at a wall thicker than the one the fixtures are saved with, because the fault they were
after does not show at 2 mm: a wall of 5% of the body's longest side plus 8 mm (larynx_large 19.5, chin 12.6,
eye 10.9, nose 10.6 mm). That wall has since been replaced by 15 mm plus 1.5%, which is what s-04 and s-05
use; the conclusions below do not depend on which of the two it is.

## The fault

Seen on thick walls, each half of chin and larynx_large runs out to a thin end at one end of the block, and
on chin to a point. The measure used here is where the mating face leaves the mould: along the curve where
it meets the mould's outer faces, the angle between the two inside the half. Square is 90 degrees. The
columns are the least angle, and the length of that curve under 30 and under 45 degrees, for the lower half
and the upper.

| body | plain grid of round 1: least ° | under 30° mm | under 45° mm |
|---|---|---|---|
| chin | 49 / 24 | 0 / 52 | 0 / 72 |
| eye | 29 / 70 | 4 / 0 | 11 / 0 |
| larynx_large | 25 / 41 | 2 / 0 | 20 / 2 |
| nose | 66 / 74 | 0 / 0 | 0 / 0 |

## 1. The mould's own face as the edge of the membrane, and nothing else

The surface is solved over the box round the mould's footprint, so what holds it past the mould's faces
pulls on it inside them. Giving a link between two nodes outside the mould next to no weight makes the
mould's face the free edge.

| body | least ° | under 30° mm | under 45° mm |
|---|---|---|---|
| chin | 49 / 25 | 0 / 41 | 0 / 62 |
| larynx_large | 23 / 40 | 2 / 0 | 16 / 7 |

Next to nothing. A free edge makes the surface arrive level across the parting axis, and level across the
axis is the wrong lie when the axis leans against the block: on chin it leans 26 degrees. This part is kept
as one half of s-03, where the surface is also told which way level is.

## 2. Settling toward one level

A pull of one size on every node outside the body's footprint toward the middle height of the line, so that
the surface bends to that level with a chosen radius and lies flat on it past that. With a radius of 20 mm:

| body | least ° | under 30° mm | under 45° mm | slope of the outer face p50 / p95 ° |
|---|---|---|---|---|
| chin | 50 / 23 | 0 / 96 | 0 / 113 | 20 / 45 (was 16 / 35) |
| eye | 70 / 71 | 0 / 0 | 0 / 0 | 1 / 32 (was 8 / 19) |
| larynx_large | 28 / 19 | 47 / 48 | 77 / 53 | 27 / 66 (was 17 / 59) |
| nose | 68 / 72 | 0 / 0 | 0 / 0 | 7 / 33 (was 9 / 22) |

Good on the two bodies that stand square in their block and worse on the two that do not: a face that is
flat across the axis is exactly the face that cuts a leaning block on the slant, and reaching it sooner
only makes more of the edge thin. It also makes the face steeper beside the line, since the whole climb
from the line's height to the level has to happen within the radius. Dropped.

## 3. Square to whichever outer face it is heading for

Each outer face of the mould asks, of the surface that leaves through it, the slope that meets it square;
the link from the last node inside to the first outside carries that slope.

| body | least ° | under 30° mm | under 45° mm | slope of the outer face p50 / p95 ° |
|---|---|---|---|---|
| chin | 64 / 28 | 0 / 1 | 0 / 8 | 37 / 61 (was 16 / 35) |
| eye | 39 / 45 | 0 / 0 | 3 / 1 | 10 / 44 (was 8 / 19) |
| larynx_large | 38 / 22 | 0 / 5 | 2 / 24 | 43 / 65 (was 17 / 59) |

The edge is squarer and the face is ruined. A wall of the block that the parting axis points at asks for a
surface standing on end, and the membrane gives it as much of that as it can: on chin the outer part of the
mating face became a collar at 37 degrees where it had been 16, and on larynx_large the surface took 8.3 s
to solve. A height field cannot be square to a face that lies across its own axis, and asking it to be is
the wrong question. Dropped.

## What came of it

The one rule that survives is s-03's: a single direction for the whole surface, the one the block was
carried along, so that the surface is square to the block's two flat ends and never asked to stand up.
