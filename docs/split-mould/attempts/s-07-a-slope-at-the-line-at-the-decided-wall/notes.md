# s-07 a slope asked at the line that a half can use

Track S, round 2, stage 2. Height-field sweep with the recipe the view uses after this attempt: the line
carried as edges of the mesh (s-01), the surface run along the block (s-03), the crumbs cleared (s-04), and
now a slope asked where the surface leaves the line (`HeightFieldLaunchDeg` 45, `HeightFieldLaunchReachMm`
4, `HeightFieldLaunchBackMm` 6). The line is the view's: faired, each point held to the wall beside it
(l-06), a short backward step in it closed (l-07).

Recorded on one commit at the three mould sets:

- `s-07-a-slope-at-the-line-at-the-decided-wall` (this folder): every mould built again with wall, base and
  top each 15 mm plus 1.5% of the body's longest side;
- `s-07-a-slope-at-the-line-rebuilt-at-2-mm`: built again with 2 mm of wall and base;
- `s-07-a-slope-at-the-line-as-saved`: the moulds as the fixtures hold them.

"Before" below is the same commit with the slope switched off (`FABOLUS_HEIGHTFIELD_LAUNCH=0`); each
folder's `before/` holds its figures and the halves of four bodies. It is not quite s-05 as recorded: s-05
was recorded on the line as it was before l-06 and l-07, and the line has moved a little on every body
since. The two are laid side by side under "s-05 and the line since".

**8 of 8 part into two closed halves at each of the three sets**, before and after.

## What the halves look like

At the decided wall, which is the one a mould is to be made at.

**chin** (`chin-halves.jpg` beside `before/chin-halves.jpg`). On the upper half a red band one and a half
to two millimetres wide (mould under a millimetre thick, made by the cut) ran the whole length of the
cavity's lower arc. It is now a thin orange trace, red only over the last 8 mm at its left tip. The orange
patch at the right-hand corner, which is one of the two dimples, is as it was. Round the upper arc the
face now has a pale shoulder two to three millimetres wide where it tilts away from the line; it is
smooth in the lit view and edge on, with no ribs and no teeth, bar a few faint facets beside the steep
stretch at the lower left end of the line. On the lower half a red band with an orange fringe two to three
millimetres wide ran round the upper arc and down both sides. It is about half as wide and mostly orange,
with red left along the left side and in short stretches at the top and on the right. **It is still there
to see all the way round.** The half as a whole is not changed: still a wedge, 0.55 of the wall at its
thin end at the base, 43 mm of its outer edge under 60 degrees, and a patch of mould under a millimetre at
each end of the block where the face meets the outer wall on the slant, the right-hand one a little larger
than before.

**scalp** (`scalp-halves.jpg`). On the upper half a red and orange band a millimetre or more wide ran
round the left side, the top and the lower left edge of the cavity. It is gone from the left side, and a
thin trace is left along the top either side of the notch and along the lower left edge: the largest
patch of thin mould was a band of 962 mm2 with a median thickness of 0.22 mm and is 199 mm2 at 0.31
(`scalp-halves-detail.jpg`). Both halves now have a shoulder round the cavity three to four millimetres
wide, which shows as a pale ring in the lit view; it is smooth. The lower half had no thin mould and has
none. A row of red dots along the top outer edge of the upper half is in both pictures.

**larynx_large** (`larynx_large-halves.jpg`). Nearly the same picture. Both halves are whole blocks and
the face is smooth where it is open. The red and orange fringe along the inside of the C on the upper
half is shorter and thinner. The three places that were not clean are still not clean: the tip of the
lower limb, where the line loops over itself and is not carried; the notch on the inside of the C; and
the toothed edge along the top of the upper limb on the lower half. The streak of thin mould over a
channel on the lower half's face is as it was.

**larynx_small** (`larynx_small-halves.jpg`). To the eye unchanged. On the upper half the patch at the
flap at the top of the cavity and the thin mould beside the two channels on the left are what a person
sees, before and after; the red fringe along the cavity's bottom arc is a little thinner. On the lower
half the orange patches beside the island and at the left are as they were.

**eye** (`eye-halves.jpg`). The red and orange patch at the lower right of the upper half's cavity is
smaller and more orange than red. The pour channel still lies along the lower half's face for 40 mm with
thin mould either side of it, a little more than before.

**ear, nose, the standard body**: no change to see.

At the two sets with 2 mm of wall every half is a shell two millimetres thick and that is what the
pictures show, before and after. The band at the cavity is thinner on scalp and larynx_large and along
chin's lower half; chin's upper half is untouched, because the line runs 2 mm under the mould's top there
and nothing is asked.

What is still wrong to the eye, in the order a person would see it:

1. chin's lower half: the band round its cavity, thinner but there, and the half itself a wedge (s-08).
2. The two dimples at the lower corners of chin's cavity.
3. larynx_large's three places at the cavity, and 47 mm of its upper half's outer edge between 57 and 60
   degrees.
4. larynx_small: the flap at the top of the cavity and the thin mould beside its channels.
5. eye: the thin mould along its pour channel.
6. The shoulder round the cavity on chin and scalp is new. It is what was asked for and it is smooth, but
   it is a visible bevel where the face was flat, and whether it is wanted is a thing to look at.

## What is asked

At each point of the line the skin's normal gives the slope, across the line, that would leave the body
square to its skin. What is asked is fifteen degrees short of that, which leaves the half an edge of 75
degrees against its cavity; no more than 45 degrees; measured against the plane the surface runs along
already; tilting up toward the side the lower skin is on. Where the skin stands within fifteen degrees of
square to the untilted surface nothing is asked, so ear, nose and the standard body are hardly touched.

It is asked in full over the first cell beside the line, which is the row of facets that makes the half's
edge against the cavity, and eased to nothing by 4 mm from the line. Past that the surface is given back:
it is solved once with nothing asked, then again from there with the slope asked and every node outside
the reach tied to the first surface by a spring 6 mm long. On a sphere, with the view's values, the face
is lifted 0.67 mm a millimetre from the line and 1.32 mm at the reach, and is 0.03 mm above the untilted
surface 24 mm further out; with the lift kept it would be 2.2 mm above it there.

Four things had to be found out to get there.

### The ribs were not the slope read a point at a time

s-05's trial had a ribbed ridge all round the cavity, and its notes put that down to the slope being read
one point of the line at a time. Averaging the asked slope along the line before use was written and
measured over 0, 2, 4 and 8 mm (chin and scalp at the decided wall; asked square to the skin up to 45
degrees and eased out over 4 mm, as the trial was):

| asked slope averaged along the line over | chin: roughness p99, mm | scalp: roughness p99, mm | chin: under 1 mm against the cavity, mm2 | scalp |
|---|---|---|---|---|
| nothing asked (s-05) | 0.075 / 0.075 | 0.052 / 0.053 | 230 / 752 | 981 / 0 |
| 0 mm | 0.092 / 0.088 | 0.057 / 0.060 | 54 / 220 | 299 / 0 |
| 2 mm | 0.092 / 0.087 | 0.057 / 0.059 | 59 / 223 | 296 / 0 |
| 4 mm | 0.092 / 0.087 | 0.057 / 0.059 | 60 / 225 | 296 / 0 |
| 8 mm | 0.092 / 0.087 | 0.057 / 0.059 | 65 / 229 | 294 / 0 |

The length makes no difference, on the faired line or the traced one. A second measure, the height of the
face 2.5 mm out from the line with its trend over 5 mm taken off, says the same: 0.045 mm rms on scalp at
every length and 0.044 with nothing asked, with a spacing of 3 to 4 mm either way. The option was taken out again.

What made the ribs was the limits. Every corner of a cell the line passes through carried both skins and
the line in the limits read over its cells, so where the skin lies nearly level across the line the node
was pinched at the line's height whatever was asked: on a sphere, with 45 degrees asked, the face had risen
0.21 mm a millimetre out where it should have risen 1.0. The ridge was the surface reaching the asked
slope a cell late, a node at a time. Where a slope is asked those corners are now read at the node itself
and over the cells on its own side of the line only (on the finest grid; the coarser ones keep the line
laid in). With that the slope is delivered within a few degrees of what is asked and the ridge is gone.

### How much to ask, and how far

All at the decided wall, on the tree before the line changed (so against s-05 as recorded: chin 0.95 /
0.57 of the wall at its thin ends and 230 / 752 mm2 of skin under 1 mm against the cavity, scalp 981,
larynx_large 713 / 215 with thin ends 0.82 / 0.84, larynx_small 296 / 80, eye 68 mm2 of skin beside its
pour channel).

| asked | chin: thin end, share of the wall | chin: under 1 mm against the cavity, mm2 | chin: roughness p99 | scalp: under 1 mm, mm2 | larynx_large: under 1 mm, mm2 | larynx_large: thin end | larynx_small: under 1 mm, mm2 | eye: under 1 mm beside the channel, mm2 |
|---|---|---|---|---|---|---|---|---|
| square to the skin, up to 40 deg, out to 4 mm, the lift kept | 0.82 / 0.58 | 68 / 293 | 0.079 / 0.075 | 358 | 429 / 141 | 0.79 / 0.76 | 246 / 84 | 198 |
| square, up to 35 deg, out to 2 mm, the lift kept | 0.90 / 0.57 | 113 / 426 | 0.088 / 0.087 | 494 | 449 / 158 | 0.81 / 0.80 | 257 / 95 | 182 |
| an edge of 60, up to 45 deg, out to 2 mm, given back over 6 | 0.93 / 0.57 | 137 / 410 | 0.097 / 0.095 | 474 | 584 / 202 | 0.82 / 0.84 | 282 / 104 | 73 |
| an edge of 60, up to 45, out to 3, back 6 | 0.91 / 0.57 | 118 / 404 | 0.084 / 0.082 | 452 | 574 / 196 | 0.82 / 0.84 | 284 / 99 | 78 |
| an edge of 60, up to 45, out to 3, back 10 | 0.90 / 0.57 | 114 / 367 | 0.082 / 0.080 | 409 | 569 / 196 | 0.82 / 0.83 | 280 / 100 | 83 |
| an edge of 60, up to 45, out to 4, back 6 | 0.89 / 0.57 | 116 / 416 | 0.072 / 0.072 | 470 | 576 / 192 | 0.82 / 0.84 | 279 / 97 | 80 |
| an edge of 60, up to 60, out to 4, back 6 | 0.89 / 0.57 | 116 / 382 | 0.075 / 0.074 | 410 | 573 / 191 | 0.82 / 0.84 | 273 / 98 | 80 |
| an edge of 75, up to 45, out to 3, back 6 | 0.89 / 0.57 | 69 / 305 | 0.090 / 0.086 | 394 | 501 / 167 | 0.82 / 0.84 | 268 / 95 | 89 |
| **an edge of 75, up to 45, out to 4, back 6: the view's** | 0.87 / 0.57 | 70 / 331 | 0.082 / 0.081 | 407 | 504 / 165 | 0.82 / 0.84 | 262 / 92 | 99 |
| square, up to 45, out to 3, back 6 | 0.89 / 0.57 | 68 / 300 | 0.089 / 0.086 | 394 | 435 / 143 | 0.82 / 0.84 | 252 / 86 | 101 |

What the rows say:

- **The lift has to be given back.** Kept, a slope of 40 degrees over 4 mm raises the whole face beyond by
  two millimetres. That took larynx_large's thin ends under 0.8 of the wall and moved the face off the
  middle of eye's pour channel, which lies along the face, so that it skims the channel's top and leaves a
  roof under a millimetre thick along it (68 mm2 to 198). Given back, the thin ends of every body but
  chin's upper half are where they were.
- **An edge of 75 against one of 60** takes a further fifth to two fifths off chin's thin skin and a
  twentieth to a seventh off the others', and is what brings larynx_large's lower half under round 1's
  figure (172). Its price is on eye: 20 mm2 more skin beside the channel than an edge of 60. Square to the
  skin does no more for chin and scalp than 75 does.
- **Out to 4 mm rather than 2 or 3** is the smoother face: the same slope turned back over a shorter
  distance is a sharper shoulder (roughness p99 on chin 0.097 at 2 mm, 0.084 at 3, 0.072 at 4 with an edge
  of 60).
- **A cap of 60 rather than 45** was measured with an edge of 60 only: chin's lower half 416 to 382 and
  scalp 470 to 410, nothing else moved. It was not carried over to the edge of 75, where what is asked is
  already steeper. **A give-back over 10 mm rather than 6** changes little.
- The second solve gives the same halves at 40, 100 and 800 sweeps; it runs 100.

### Room

On a mould with 2 mm of wall the same slope has nowhere to go. The first version, on the moulds rebuilt at
2 mm, took chin's upper half from 0.62 of the wall at its thin end to 0.22, ear's from 0.78 to 0.52,
nose's from 0.44 to 0.22 and the standard body's from 0.53 to 0.13: a face lifted most of a millimetre
beside a line that runs 2 mm under the mould's top leaves the half above it next to nothing. Two rules
that looked at the room across the pull only (per node, then per point of the line) still left chin at
0.21 and 0.09, because what is short there is the mould along the pull, over the line.

The rule that holds: at each point of the line the room is the least of three distances, across the pull
to the mould's edge, up the pull to its top and down to its bottom. With less than 4 mm of room nothing
is asked there and the nodes beside the line are read as with nothing asked; from 10 mm it is asked in
full. At the decided wall that is everywhere. At 2 mm of wall it leaves the slope asked only where the
line runs inside the body's outline with body over and under it, which is most of scalp's and
larynx_large's line and little of chin's. No half of any body has a thinner thin end for it at either
2 mm set (tables below).

### Teeth where the line runs against the grid

With all of the above the measures were as in the tables below, and the pictures were not clean: beside
the line on chin's upper half, where the line runs down to the right across the grid, the face was a band
of alternate light and dark facets two or three cells wide, and edge on the shoulder was serrated
(`chin-upper-half-beside-the-line.jpg`: nothing asked, the slope asked, the slope asked with this put
right). Where the line ran the other way the same face was smooth.

Every cell of the grid was split along the same diagonal. The tilted face is the line carried outward: it
runs straight along the line and bends across it where the tilt eases out. A cell split along the diagonal
that crosses the line's direction is folded across that bend; one split along the diagonal nearer the
line's direction is not. Each cell a slope is asked over is now split along the diagonal nearer the line's
direction at the nearest point of the line; nothing changes where no slope is asked. Round a circle on a
sphere the sharpest twentieth of the folds between facets beside the line was 25.6 degrees where the line
ran against the grid and 15.2 where it ran with it, and is 15.2 both ways now; the mean fold 13.9 against
6.3, now 6.3 both ways. The measures in the tables moved by 1 to 4 mm2 and the roughness by 0.003 mm or
less: this is a thing the eye sees and the yardstick barely does.

## Does chin's skin overhang along the pull? It does not

The guess in s-05 was that along the lower arc of chin's cavity the skin overhangs along the pull, so that
no surface of this kind could leave it square. Measured at 283 points along chin's line (every millimetre),
reading the skin on both sides of the line:

- the lower skin leaves the line at most 7 degrees above level and the upper at most 16 degrees below it:
  neither turns back over the line anywhere;
- the two skins meet at the line at between 158 and 180 degrees, 177 at the median: the line does not run
  along an edge of the body there but across skin that is nearly flat and lies nearly square to the pull
  (its normal a median 68 degrees from level);
- a level face leaves the worse-off half a lip under 30 degrees at 194 of the 283 points; a face within 45
  degrees of level could leave both halves 44 degrees or more at every one of them.

So the lip on chin was the surface's doing, not the line's, and a surface of this kind can remove it. The
same reading explains scalp: the line runs over skin that falls away steeply on one side, and a level face
leaves the upper half a wedge.

## Which half pays, and what lip is left

A slope gives one half its shoulder back and lifts the face into the other. At the decided wall, with the
view's setting, before -> after:

| body | thin end, share of the wall | lip at the cavity, median deg | cavity edge with a lip under 30 deg, % | under 1 mm by the cut against the cavity, mm2 |
|---|---|---|---|---|
| chin | 0.93 / 0.54 -> 0.87 / 0.55 | 149 / 29 -> 115 / 58 | 14 / 52 -> 1 / 4 | 230 / 738 -> 75 / 327 |
| scalp | 0.95 / 0.96 -> 0.95 / 0.93 | 36 / 149 -> 66 / 131 | 32 / 0 -> 1 / 0 | 989 / 0 -> 403 / 0 |
| larynx_large | 0.80 / 0.81 -> 0.82 / 0.84 | 87 / 100 -> 88 / 100 | 7 / 2 -> 3 / 1 | 736 / 200 -> 508 / 157 |
| larynx_small | 1.22 / 0.94 -> 1.23 / 0.94 | 86 / 117 -> 88 / 110 | 11 / 2 -> 8 / 2 | 306 / 70 -> 265 / 85 |
| eye | 0.98 / 1.13 -> 0.98 / 1.14 | 104 / 82 -> 102 / 87 | 5 / 0 -> 2 / 0 | 74 / 36 -> 41 / 23 |
| ear | 1.07 / 0.91 -> 1.07 / 0.92 | 99 / 86 -> 98 / 86 | 0 / 0 -> 0 / 0 | 0 / 6 -> 0 / 5 |
| nose | 1.05 / 1.23 -> 1.05 / 1.24 | 99 / 87 -> 99 / 86 | 0 / 0 -> 0 / 0 | 0 / 6 -> 0 / 5 |
| standard | 1.03 / 1.08 -> 1.02 / 1.08 | 96 / 88 -> 97 / 89 | 0 / 0 -> 0 / 0 | 0 / 10 -> 0 / 5 |

Every half is at or above 0.82 of the wall but chin's lower, which this attempt does not move (0.54 to
0.55; it is s-08's subject). The most any half gives up is chin's upper, 0.93 to 0.87, a millimetre of
16.4. At the 2 mm sets no half gives up anything (the room rule).

## Before and after

Each cell is before -> after on the same commit, upper half / lower half.

### Rebuilt at the decided wall

| body | verdict | crumbs first cut -> left | off the line, mean mm | under 60 deg at the outside, mm | under 45 deg, mm | thin end, mm | thin end, share of the wall | thin end over thick end | under 1 mm by the cut against the cavity, mm2 | lip under 30 deg, % of the cavity edge | under 1 mm by the cut against a channel, mm2 | roughness p99, mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | passes -> passes | 0, 0 -> 0, 0 | 0.098 -> 0.083 | 0 / 44 -> 0 / 43 | 0 / 0 -> 0 / 0 | 15.3 / 8.9 -> 14.2 / 9.1 | 0.93 / 0.54 -> 0.87 / 0.55 | 0.39 / 0.38 -> 0.40 / 0.39 | 230 / 738 -> 75 / 327 | 14 / 52 -> 1 / 4 | 0 / 0 -> 0 / 0 | 0.070 / 0.070 -> 0.079 / 0.079 |
| ear | passes -> passes | 0, 0 -> 0, 0 | 0.064 -> 0.065 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 17.3 / 14.8 -> 17.3 / 14.9 | 1.07 / 0.91 -> 1.07 / 0.92 | 0.85 / 0.82 -> 0.86 / 0.82 | 0 / 6 -> 0 / 5 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 0.018 / 0.019 -> 0.013 / 0.013 |
| eye | passes -> passes | 0, 0 -> 0, 0 | 0.082 -> 0.075 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 15.6 / 18.0 -> 15.6 / 18.1 | 0.98 / 1.13 -> 0.98 / 1.14 | 0.97 / 0.99 -> 0.97 / 0.99 | 74 / 36 -> 41 / 23 | 5 / 0 -> 2 / 0 | 0 / 72 -> 0 / 101 | 0.045 / 0.047 -> 0.032 / 0.032 |
| larynx_large | passes -> passes | 2, 0 -> 1, 0 | 0.682 -> 0.675 | 50 / 0 -> 47 / 0 | 0 / 0 -> 0 / 0 | 14.8 / 14.9 -> 15.1 / 15.4 | 0.80 / 0.81 -> 0.82 / 0.84 | 0.61 / 0.53 -> 0.62 / 0.54 | 736 / 200 -> 508 / 157 | 7 / 2 -> 3 / 1 | 12 / 28 -> 20 / 30 | 0.104 / 0.104 -> 0.090 / 0.089 |
| larynx_small | passes -> passes | 5, 0 -> 5, 0 | 0.227 -> 0.222 | 0 / 0 -> 2 / 0 | 0 / 0 -> 0 / 0 | 20.0 / 15.3 -> 20.1 / 15.3 | 1.22 / 0.94 -> 1.23 / 0.94 | 0.88 / 0.93 -> 0.89 / 0.94 | 306 / 70 -> 265 / 85 | 11 / 2 -> 8 / 2 | 116 / 18 -> 110 / 19 | 0.101 / 0.100 -> 0.086 / 0.086 |
| nose | passes -> passes | 0, 0 -> 0, 0 | 0.048 -> 0.048 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 16.5 / 19.4 -> 16.6 / 19.6 | 1.05 / 1.23 -> 1.05 / 1.24 | 0.88 / 0.95 -> 0.88 / 0.96 | 0 / 6 -> 0 / 5 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 0.025 / 0.025 -> 0.012 / 0.012 |
| scalp | passes -> passes | 0, 0 -> 0, 0 | 0.028 -> 0.023 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 16.4 / 16.7 -> 16.4 / 16.1 | 0.95 / 0.96 -> 0.95 / 0.93 | 0.91 / 0.90 -> 0.92 / 0.91 | 989 / 0 -> 403 / 0 | 32 / 0 -> 1 / 0 | 0 / 0 -> 0 / 0 | 0.052 / 0.053 -> 0.049 / 0.050 |
| standard | passes -> passes | 0, 0 -> 0, 0 | 0.020 -> 0.020 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 17.6 / 18.4 -> 17.4 / 18.4 | 1.03 / 1.08 -> 1.02 / 1.08 | 0.92 / 0.95 -> 0.92 / 0.95 | 0 / 10 -> 0 / 5 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 0.015 / 0.015 -> 0.006 / 0.006 |

### Rebuilt at 2 mm

| body | verdict | crumbs first cut -> left | off the line, mean mm | under 60 deg at the outside, mm | under 45 deg, mm | thin end, mm | thin end, share of the wall | thin end over thick end | under 1 mm by the cut against the cavity, mm2 | lip under 30 deg, % of the cavity edge | under 1 mm by the cut against a channel, mm2 | roughness p99, mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | passes -> passes | 1, 0 -> 0, 0 | 0.103 -> 0.093 | 37 / 83 -> 37 / 73 | 15 / 64 -> 15 / 57 | 1.2 / 0.0 -> 1.3 / 0.0 | 0.62 / 0.00 -> 0.65 / 0.00 | 0.07 / 0.04 -> 0.07 / 0.04 | 236 / 758 -> 237 / 686 | 15 / 54 -> 15 / 48 | 0 / 2 -> 0 / 2 | 0.115 / 0.110 -> 0.097 / 0.097 |
| ear | passes -> passes | 0, 0 -> 0, 0 | 0.064 -> 0.065 | 3 / 45 -> 3 / 46 | 0 / 38 -> 0 / 38 | 1.6 / 0.0 -> 1.6 / 0.0 | 0.78 / 0.00 -> 0.78 / 0.00 | 0.62 / 0.60 -> 0.62 / 0.60 | 0 / 4 -> 0 / 4 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 0.052 / 0.050 -> 0.041 / 0.043 |
| eye | passes -> passes | 0, 0 -> 0, 0 | 0.083 -> 0.082 | 14 / 18 -> 14 / 18 | 8 / 0 -> 8 / 0 | 0.0 / 0.5 -> 0.0 / 0.6 | 0.00 / 0.27 -> 0.00 / 0.30 | 0.89 / 0.95 -> 0.89 / 0.96 | 74 / 32 -> 54 / 35 | 5 / 0 -> 3 / 0 | 0 / 27 -> 0 / 27 | 0.087 / 0.085 -> 0.077 / 0.078 |
| larynx_large | passes -> passes | 2, 0 -> 2, 0 | 0.680 -> 0.677 | 110 / 97 -> 111 / 99 | 78 / 63 -> 76 / 59 | 0.0 / 0.0 -> 0.0 / 0.0 | 0.00 / 0.00 -> 0.00 / 0.00 | 0.51 / 0.33 -> 0.51 / 0.33 | 710 / 197 -> 506 / 168 | 7 / 2 -> 4 / 2 | 20 / 67 -> 26 / 40 | 0.150 / 0.153 -> 0.145 / 0.146 |
| larynx_small | passes -> passes | 5, 0 -> 5, 0 | 0.229 -> 0.228 | 13 / 26 -> 12 / 25 | 0 / 16 -> 0 / 16 | 0.0 / 0.0 -> 0.0 / 0.0 | 0.00 / 0.00 -> 0.00 / 0.00 | 0.81 / 0.92 -> 0.81 / 0.92 | 297 / 69 -> 284 / 80 | 11 / 3 -> 8 / 3 | 0 / 17 -> 0 / 15 | 0.150 / 0.145 -> 0.139 / 0.140 |
| nose | passes -> passes | 0, 0 -> 0, 0 | 0.048 -> 0.048 | 5 / 0 -> 5 / 0 | 0 / 0 -> 0 / 0 | 0.9 / 3.0 -> 0.9 / 3.0 | 0.44 / 1.48 -> 0.44 / 1.48 | 0.59 / 0.95 -> 0.59 / 0.95 | 0 / 5 -> 0 / 5 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 0.041 / 0.039 -> 0.038 / 0.037 |
| scalp | passes -> passes | 0, 0 -> 0, 0 | 0.030 -> 0.027 | 25 / 14 -> 3 / 13 | 0 / 2 -> 0 / 2 | 0.0 / 1.5 -> 0.0 / 1.5 | 0.00 / 0.73 -> 0.00 / 0.73 | 0.80 / 0.67 -> 0.81 / 0.68 | 1044 / 0 -> 706 / 0 | 36 / 0 -> 3 / 0 | 0 / 0 -> 0 / 0 | 0.077 / 0.075 -> 0.078 / 0.080 |
| standard | passes -> passes | 0, 0 -> 0, 0 | 0.020 -> 0.020 | 8 / 33 -> 8 / 33 | 0 / 0 -> 0 / 0 | 1.1 / 0.0 -> 1.1 / 0.0 | 0.53 / 0.00 -> 0.53 / 0.00 | 0.83 / 0.94 -> 0.83 / 0.94 | 0 / 6 -> 0 / 6 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 0.025 / 0.025 -> 0.013 / 0.014 |

### As saved

| body | verdict | crumbs first cut -> left | off the line, mean mm | under 60 deg at the outside, mm | under 45 deg, mm | thin end, mm | thin end, share of the wall | thin end over thick end | under 1 mm by the cut against the cavity, mm2 | lip under 30 deg, % of the cavity edge | under 1 mm by the cut against a channel, mm2 | roughness p99, mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | passes -> passes | 0, 0 -> 0, 0 | 0.099 -> 0.091 | 37 / 91 -> 44 / 84 | 10 / 77 -> 12 / 63 | 1.2 / 0.0 -> 1.2 / 0.0 | 0.62 / 0.00 -> 0.62 / 0.00 | 0.06 / 0.03 -> 0.06 / 0.04 | 196 / 661 -> 196 / 585 | 15 / 39 -> 15 / 35 | 0 / 1 -> 0 / 1 | 0.100 / 0.099 -> 0.110 / 0.103 |
| ear | passes -> passes | 0, 0 -> 0, 0 | 0.063 -> 0.063 | 7 / 44 -> 7 / 43 | 0 / 42 -> 0 / 39 | 1.4 / 0.0 -> 1.4 / 0.0 | 0.68 / 0.00 -> 0.68 / 0.00 | 0.62 / 0.60 -> 0.62 / 0.60 | 1 / 1 -> 1 / 1 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 0.051 / 0.051 -> 0.039 / 0.043 |
| eye | passes -> passes | 0, 0 -> 0, 0 | 0.085 -> 0.080 | 16 / 20 -> 16 / 20 | 8 / 0 -> 8 / 0 | 0.0 / 0.0 -> 0.0 / 0.0 | 0.00 / 0.00 -> 0.00 / 0.00 | 0.88 / 0.95 -> 0.88 / 0.95 | 45 / 31 -> 41 / 34 | 5 / 0 -> 2 / 0 | 31 / 26 -> 31 / 26 | 0.093 / 0.090 -> 0.087 / 0.083 |
| larynx_large | passes -> passes | 0, 0 -> 0, 0 | 0.679 -> 0.674 | 91 / 95 -> 91 / 91 | 73 / 69 -> 73 / 60 | 0.0 / 0.0 -> 0.0 / 0.0 | 0.00 / 0.00 -> 0.00 / 0.00 | 0.51 / 0.34 -> 0.51 / 0.33 | 708 / 167 -> 490 / 152 | 6 / 1 -> 4 / 2 | 47 / 69 -> 49 / 42 | 0.150 / 0.151 -> 0.147 / 0.148 |
| larynx_small | passes -> passes | 0, 0 -> 0, 0 | 0.221 -> 0.220 | 6 / 25 -> 5 / 25 | 0 / 13 -> 0 / 12 | 0.0 / 0.0 -> 0.0 / 0.0 | 0.00 / 0.00 -> 0.00 / 0.00 | 0.81 / 0.92 -> 0.81 / 0.92 | 268 / 62 -> 237 / 84 | 10 / 0 -> 7 / 0 | 0 / 19 -> 0 / 23 | 0.147 / 0.146 -> 0.144 / 0.141 |
| nose | passes -> passes | 0, 0 -> 0, 0 | 0.048 -> 0.048 | 9 / 0 -> 9 / 0 | 0 / 0 -> 0 / 0 | 0.6 / 2.5 -> 0.6 / 2.5 | 0.31 / 1.25 -> 0.31 / 1.25 | 0.56 / 0.95 -> 0.56 / 0.95 | 0 / 2 -> 0 / 2 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 0.046 / 0.044 -> 0.042 / 0.043 |
| scalp | passes -> passes | 0, 0 -> 0, 0 | 0.030 -> 0.027 | 26 / 15 -> 4 / 14 | 0 / 5 -> 0 / 5 | 0.0 / 1.3 -> 0.0 / 1.3 | 0.00 / 0.65 -> 0.00 / 0.65 | 0.80 / 0.66 -> 0.81 / 0.67 | 862 / 0 -> 583 / 0 | 29 / 0 -> 5 / 0 | 0 / 0 -> 0 / 0 | 0.079 / 0.078 -> 0.080 / 0.082 |
| standard | passes -> passes | 0, 0 -> 0, 0 | 0.021 -> 0.021 | 4 / 29 -> 4 / 29 | 0 / 10 -> 0 / 10 | 0.7 / 0.0 -> 0.7 / 0.0 | 0.36 / 0.00 -> 0.36 / 0.00 | 0.82 / 0.94 -> 0.82 / 0.94 | 0 / 8 -> 2 / 8 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 0.025 / 0.026 -> 0.013 / 0.014 |

## Against the aim: round 1's lip

The aim was skin under 1 mm against the cavity, and cavity edge with a lip under 30 degrees, at or below
round 1's on chin, scalp and both larynx bodies at all three sets, with the line still carried.

### Rebuilt at the decided wall (round 1: `q-04-wall-15mm-plus-1p5pct`)

| body | surface | under 1 mm by the cut against the cavity, mm2 | lip under 30 deg, % of the cavity edge | lip, median deg | thin end, share of the wall | roughness p99, mm | off the line, mean / most, mm |
|---|---|---|---|---|---|---|---|
| chin | round 1 | 168 / 572 | 9 / 24 | 143 / 38 | 0.01 / 0.00 | 0.092 / 0.090 | 0.240 / 2.36 |
| chin | before | 230 / 738 | 14 / 52 | 149 / 29 | 0.93 / 0.54 | 0.070 / 0.070 | 0.098 / 2.15 |
| chin | this attempt | 75 / 327 | 1 / 4 | 115 / 58 | 0.87 / 0.55 | 0.079 / 0.079 | 0.083 / 1.59 |
| scalp | round 1 | 686 / 0 | 1 / 0 | 44 / 139 | 0.95 / 0.82 | 0.075 / 0.075 | 0.176 / 1.62 |
| scalp | before | 989 / 0 | 32 / 0 | 36 / 149 | 0.95 / 0.96 | 0.052 / 0.053 | 0.028 / 1.28 |
| scalp | this attempt | 403 / 0 | 1 / 0 | 66 / 131 | 0.95 / 0.93 | 0.049 / 0.050 | 0.023 / 1.22 |
| larynx_large | round 1 | 663 / 172 | 4 / 1 | 87 / 96 | 0.10 / 0.08 | 0.121 / 0.121 | 0.800 / 6.41 |
| larynx_large | before | 736 / 200 | 7 / 2 | 87 / 100 | 0.80 / 0.81 | 0.104 / 0.104 | 0.682 / 6.01 |
| larynx_large | this attempt | 508 / 157 | 3 / 1 | 88 / 100 | 0.82 / 0.84 | 0.090 / 0.089 | 0.675 / 6.01 |
| larynx_small | round 1 | 243 / 44 | 5 / 1 | 84 / 98 | 1.22 / 0.93 | 0.121 / 0.121 | 0.390 / 3.11 |
| larynx_small | before | 306 / 70 | 11 / 2 | 86 / 117 | 1.22 / 0.94 | 0.101 / 0.100 | 0.227 / 2.25 |
| larynx_small | this attempt | 265 / 85 | 8 / 2 | 88 / 110 | 1.23 / 0.94 | 0.086 / 0.086 | 0.222 / 2.25 |

### Rebuilt at 2 mm (round 1: `q-05-wall-2-2-proof`)

| body | surface | under 1 mm by the cut against the cavity, mm2 | lip under 30 deg, % of the cavity edge | lip, median deg | thin end, share of the wall | roughness p99, mm | off the line, mean / most, mm |
|---|---|---|---|---|---|---|---|
| chin | round 1 | 158 / 571 | 9 / 24 | 143 / 38 | 0.00 / 0.00 | 0.161 / 0.148 | 0.242 / 2.36 |
| chin | before | 236 / 758 | 15 / 54 | 150 / 28 | 0.62 / 0.00 | 0.115 / 0.110 | 0.103 / 2.14 |
| chin | this attempt | 237 / 686 | 15 / 48 | 148 / 32 | 0.65 / 0.00 | 0.097 / 0.097 | 0.093 / 1.87 |
| scalp | round 1 | 694 / 0 | 1 / 0 | 44 / 139 | 0.00 / 0.65 | 0.120 / 0.122 | 0.174 / 1.62 |
| scalp | before | 1044 / 0 | 36 / 0 | 33 / 150 | 0.00 / 0.73 | 0.077 / 0.075 | 0.030 / 1.39 |
| scalp | this attempt | 706 / 0 | 3 / 0 | 49 / 148 | 0.00 / 0.73 | 0.078 / 0.080 | 0.027 / 1.39 |
| larynx_large | round 1 | 662 / 170 | 4 / 1 | 87 / 96 | 0.00 / 0.00 | 0.171 / 0.171 | 0.799 / 6.41 |
| larynx_large | before | 710 / 197 | 7 / 2 | 86 / 100 | 0.00 / 0.00 | 0.150 / 0.153 | 0.680 / 6.01 |
| larynx_large | this attempt | 506 / 168 | 4 / 2 | 88 / 100 | 0.00 / 0.00 | 0.145 / 0.146 | 0.677 / 6.01 |
| larynx_small | round 1 | 234 / 44 | 5 / 1 | 84 / 98 | 0.00 / 0.08 | 0.169 / 0.173 | 0.389 / 3.12 |
| larynx_small | before | 297 / 69 | 11 / 3 | 86 / 116 | 0.00 / 0.00 | 0.150 / 0.145 | 0.229 / 2.25 |
| larynx_small | this attempt | 284 / 80 | 8 / 3 | 86 / 113 | 0.00 / 0.00 | 0.139 / 0.140 | 0.228 / 2.25 |

### As saved (round 1: `q-01-quality-baseline`)

| body | surface | under 1 mm by the cut against the cavity, mm2 | lip under 30 deg, % of the cavity edge | lip, median deg | thin end, share of the wall | roughness p99, mm | off the line, mean / most, mm |
|---|---|---|---|---|---|---|---|
| chin | round 1 | 138 / 497 | 7 / 26 | 144 / 37 | 0.00 / 0.00 | 0.152 / 0.146 | 0.242 / 2.25 |
| chin | before | 196 / 661 | 15 / 39 | 148 / 33 | 0.62 / 0.00 | 0.100 / 0.099 | 0.099 / 2.03 |
| chin | this attempt | 196 / 585 | 15 / 35 | 146 / 37 | 0.62 / 0.00 | 0.110 / 0.103 | 0.091 / 2.00 |
| scalp | round 1 | 552 / 0 | 1 / 0 | 44 / 138 | 0.00 / 0.60 | 0.118 / 0.121 | 0.175 / 1.63 |
| scalp | before | 862 / 0 | 29 / 0 | 37 / 139 | 0.00 / 0.65 | 0.079 / 0.078 | 0.030 / 1.40 |
| scalp | this attempt | 583 / 0 | 5 / 0 | 49 / 132 | 0.00 / 0.65 | 0.080 / 0.082 | 0.027 / 1.40 |
| larynx_large | round 1 | 648 / 145 | 4 / 0 | 85 / 99 | 0.00 / 0.00 | 0.169 / 0.168 | 0.805 / 6.46 |
| larynx_large | before | 708 / 167 | 6 / 1 | 84 / 99 | 0.00 / 0.00 | 0.150 / 0.151 | 0.679 / 6.05 |
| larynx_large | this attempt | 490 / 152 | 4 / 2 | 85 / 100 | 0.00 / 0.00 | 0.147 / 0.148 | 0.674 / 6.05 |
| larynx_small | round 1 | 189 / 60 | 6 / 0 | 86 / 95 | 0.00 / 0.32 | 0.170 / 0.172 | 0.380 / 3.25 |
| larynx_small | before | 268 / 62 | 10 / 0 | 86 / 98 | 0.00 / 0.00 | 0.147 / 0.146 | 0.221 / 2.22 |
| larynx_small | this attempt | 237 / 84 | 7 / 0 | 85 / 100 | 0.00 / 0.00 | 0.144 / 0.141 | 0.220 / 2.22 |

**At the decided wall the aim is met on chin, scalp and larynx_large and not on larynx_small.** chin 75 /
327 mm2 against round 1's 168 / 572, with 1 / 4 % of its cavity edge left a lip under 30 degrees against
9 / 24; scalp 403 against 686, 1% as round 1; larynx_large 508 / 157 against 663 / 172 and 3 / 1 % against
4 / 1. larynx_small is 265 / 85 against 243 / 44 and 8 / 2 % against 5 / 1: its upper half came down from
306 and its lower went up from 70. The roughest hundredth of the face is within the fifth allowed of
s-05's on both bodies it was asked of (chin 0.079 against 0.075 as recorded and 0.070 on today's line;
scalp 0.049 / 0.050 against 0.052 / 0.053). The line is carried as before or a little better: off it on
average 0.083 mm on chin, 0.023 on scalp, 0.675 on larynx_large, 0.222 on larynx_small.

**At the two sets with 2 mm of wall the aim is not met, and the slope is held back there on purpose.**
chin is 237 / 686 and 196 / 585 against round 1's 158 / 571 and 138 / 497; larynx_small 284 / 80 and
237 / 84 against 234 / 44 and 189 / 60; scalp 706 and 583 against 694 and 552; larynx_large 506 / 168 and
490 / 152 against 662 / 170 and 648 / 145. Every half of the four is better than before on the same
commit or the same, except larynx_small's lower, but only larynx_large's upper half and, within a few per
cent, scalp reach round 1. The room rule is why: where the mould has under 4 mm round the line the thin
end is put before the lip. Without the rule the first version brought chin's lip at 2 mm down to 75 / 374
mm2 and took its upper half from 0.62 of the wall at its thin end to 0.22.

## s-05 and the line since

s-05 was recorded before each faired point was held to the wall beside where it now is (l-06) and before
a short backward step in the line was closed (l-07); the same recipe on today's line gives slightly
different figures on every body. s-05 as recorded -> this commit with the slope off, at the decided wall:

| body | verdict | crumbs first cut -> left | off the line, mean mm | under 60 deg at the outside, mm | under 45 deg, mm | thin end, mm | thin end, share of the wall | thin end over thick end | under 1 mm by the cut against the cavity, mm2 | lip under 30 deg, % of the cavity edge | under 1 mm by the cut against a channel, mm2 | roughness p99, mm |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | passes -> passes | 0, 0 -> 0, 0 | 0.106 -> 0.098 | 0 / 43 -> 0 / 44 | 0 / 0 -> 0 / 0 | 15.6 / 9.3 -> 15.3 / 8.9 | 0.95 / 0.57 -> 0.93 / 0.54 | 0.40 / 0.39 -> 0.39 / 0.38 | 230 / 752 -> 230 / 738 | 15 / 54 -> 14 / 52 | 0 / 1 -> 0 / 0 | 0.075 / 0.075 -> 0.070 / 0.070 |
| ear | passes -> passes | 0, 0 -> 0, 0 | 0.064 -> 0.064 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 17.3 / 14.9 -> 17.3 / 14.8 | 1.07 / 0.92 -> 1.07 / 0.91 | 0.86 / 0.82 -> 0.85 / 0.82 | 0 / 6 -> 0 / 6 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 0.020 / 0.021 -> 0.018 / 0.019 |
| eye | passes -> passes | 0, 0 -> 0, 0 | 0.078 -> 0.082 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 15.7 / 18.0 -> 15.6 / 18.0 | 0.99 / 1.14 -> 0.98 / 1.13 | 0.97 / 0.99 -> 0.97 / 0.99 | 71 / 37 -> 74 / 36 | 5 / 0 -> 5 / 0 | 0 / 68 -> 0 / 72 | 0.047 / 0.051 -> 0.045 / 0.047 |
| larynx_large | passes -> passes | 2, 0 -> 2, 0 | 0.713 -> 0.682 | 50 / 0 -> 50 / 0 | 0 / 0 -> 0 / 0 | 15.1 / 15.4 -> 14.8 / 14.9 | 0.82 / 0.84 -> 0.80 / 0.81 | 0.62 / 0.54 -> 0.61 / 0.53 | 713 / 215 -> 736 / 200 | 8 / 2 -> 7 / 2 | 17 / 30 -> 12 / 28 | 0.116 / 0.116 -> 0.104 / 0.104 |
| larynx_small | passes -> passes | 4, 0 -> 5, 0 | 0.221 -> 0.227 | 3 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 20.0 / 15.4 -> 20.0 / 15.3 | 1.22 / 0.94 -> 1.22 / 0.94 | 0.89 / 0.94 -> 0.88 / 0.93 | 296 / 80 -> 306 / 70 | 11 / 2 -> 11 / 2 | 107 / 21 -> 116 / 18 | 0.104 / 0.104 -> 0.101 / 0.100 |
| nose | passes -> passes | 0, 0 -> 0, 0 | 0.048 -> 0.048 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 16.6 / 19.4 -> 16.5 / 19.4 | 1.05 / 1.23 -> 1.05 / 1.23 | 0.88 / 0.96 -> 0.88 / 0.95 | 4 / 6 -> 0 / 6 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 0.031 / 0.031 -> 0.025 / 0.025 |
| scalp | passes -> passes | 0, 0 -> 0, 0 | 0.030 -> 0.028 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 16.3 / 16.7 -> 16.4 / 16.7 | 0.95 / 0.97 -> 0.95 / 0.96 | 0.92 / 0.91 -> 0.91 / 0.90 | 981 / 0 -> 989 / 0 | 34 / 0 -> 32 / 0 | 0 / 0 -> 0 / 0 | 0.052 / 0.053 -> 0.052 / 0.053 |
| standard | passes -> passes | 0, 0 -> 0, 0 | 0.020 -> 0.020 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 17.6 / 18.4 -> 17.6 / 18.4 | 1.03 / 1.08 -> 1.03 / 1.08 | 0.92 / 0.95 -> 0.92 / 0.95 | 0 / 12 -> 0 / 10 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 0.016 / 0.016 -> 0.015 / 0.015 |

The verdicts and the picture are the same; the largest moves are chin's thin ends (0.95 / 0.57 to 0.93 /
0.54), larynx_large's (0.82 / 0.84 to 0.80 / 0.81, which the slope then brings back to 0.82 / 0.84), and
the crumbs larynx_small's first cut leaves (four to five; the test that held the cut to four now takes the
count from the first cut).

## What is not better, and what is worse

- **larynx_small's lower half**: under 1 mm against the cavity 70 to 85 mm2 at the decided wall, 69 to 80
  rebuilt at 2 mm, 62 to 84 as saved. Its upper half comes down by more each time (306 to 265, 297 to 284,
  268 to 237), and against s-05 as recorded (296 / 80) the lower half is 5 mm2 up. Its upper half's outer
  edge under 60 degrees is 2 mm where it was none (s-05: 3). To the eye the body is unchanged.
- **eye, beside its pour channel**: 72 to 101 mm2 under 1 mm at the decided wall (s-05 as recorded: 68);
  no change at the 2 mm sets. Within a few millimetres of the cavity the tilted face cuts the channel
  nearer its top. An edge of 60 degrees instead of 75 would make that 80 and give back a third of chin's
  gain (the table of settings above). Nothing was done to keep the surface clear of a channel. The other
  bodies beside a channel: larynx_large 12 / 28 to 20 / 30, larynx_small 116 / 18 to 110 / 19.
- **chin's face is a little rougher** at the decided wall: roughness p99 0.070 to 0.079, which is the
  shoulder; as saved 0.100 / 0.099 to 0.110 / 0.103; rebuilt at 2 mm it falls, 0.115 / 0.110 to 0.097.
  Every other face at the decided wall is smoother or the same (ear 0.018 to 0.013, nose 0.025 to 0.012,
  the standard body 0.015 to 0.006, eye 0.045 to 0.032, both larynx bodies 0.10 to 0.09, scalp 0.052 to
  0.049): with the option on, the nodes beside the line are no longer pinched between both skins and the
  line, whether or not a slope is asked at that point.
- **The flange's slope figures rise on chin and scalp**, as they must when a band beside the line is
  tilted: the share of the face past 45 degrees 3.4 to 4.0 % on chin and 3.4 to 5.0 % on scalp, slope p90
  34.9 to 38.0 and 35.6 to 39.0 degrees, bend p99 18.6 to 22.4 and 14.0 to 16.0 (`scorecard-delta.md`).
  Bend p99 falls on the other six bodies and ripple p99 on all eight. Every verdict is as it was.
- **chin as saved**: its upper half's outer edge under 60 degrees 37 to 44 mm (its lower 91 to 84). The
  standard body as saved: 0 to 2 mm2 of skin under 1 mm on its upper half.
- **Not changed**: the stretch of larynx_large's line that a height field cannot carry (the edge off the
  line 0.675 mm on average and 6.01 at most; 0.682 and 6.01 before). The crumbs: larynx_large's first cut
  at the decided wall leaves one where it left two, larynx_small's five as before, chin's at 2 mm none
  where it left one; all are cleared, as before.

## What it costs

The second solve is 100 sweeps on the finest grid only. On the surface study's clock, one body in a
process of its own at the decided wall: chin 0.70 s to 0.88 s for the surface, scalp 1.44 to 1.71,
larynx_large 1.91 to 2.42. The checked split, where nearly all the time is, does not change: the mesh has
the same triangles, some of them turned.

Nothing was done about the time of the checked split (larynx_large at this wall: 13 s in s-05). What was
measured about it is at the end of s-08's notes.

## Tests

`HeightFieldLaunchTests` (new), on a sphere: with nothing asked a line over nearly level skin is left
level; the slope asked is the one that leaves an edge of 75 degrees, from the first cell, and never
steeper than the cap; over skin that falls away at 60 degrees it is the 15 that are missing, and over skin
that stands 75 degrees to a level surface already it is none; it is let go by the reach, and given back
past it when that is asked; a body with faces many millimetres across is tilted the same way all the way
round; every point of the line is still a vertex at its height; the folds beside the line are the same
whichever way the line runs across the grid; and in a mould as much is asked as there is mould over the
line (a lift of 0.67 mm with 12 mm over the line, 0.34 with 7, none with 2). On the fixtures: checked
splits with the view's values of ear and chin as saved and of chin in a mould with 16 mm of wall.
`PartingSplitViewModelTests` holds the view to 45 / 4 / 6. Both suites pass on the recorded commit.

## Pictures

- `<body>-halves.jpg` beside `before/<body>-halves.jpg` (chin, scalp, larynx_large, larynx_small, in each
  of the three folders): each half large, from its mating side and across its thickness, with and without
  the slope. Red is mould under 1 mm made by the cut, orange under 2 mm.
- `chin-upper-half-beside-the-line.jpg`: the top of chin's cavity on the upper half, three times: nothing
  asked; the slope asked with every cell split the grid's way; the slope asked with the cells split along
  the line.
- `<body>-halves-detail.jpg`: each half's roughest patch, largest thin patch, and the place its edge at
  the cavity is furthest off the line.
- `<body>-standing.jpg`: both halves pulled apart, edge on and from above.
