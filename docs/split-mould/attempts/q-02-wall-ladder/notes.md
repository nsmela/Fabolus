# q-02: the wall ladder

## The idea

The owner's judgement of the round-1 moulds as too thin turned out to be about proportion, not about a
number of millimetres: a wall is thin or thick for the size of the mould it is on, and a half that
looks as if it could not stand on its own once made is too thin whatever its wall measures. Every fixture
holds a mould with a 2 mm wall, which is 0.9% of the longest side of the largest body and 3.8% of the
smallest. So the wall has to be chosen as a share, and chosen by eye. This attempt makes the switch
that builds a mould at a share, and the picture to choose from.

## What changed

Diagnostics only; no product code, no fixture, no mould default.

- `FABOLUS_SCORECARD_WALL` takes a share as well as millimetres. `5%` builds every body's mould again
  with a wall, a base and a top of 5% of the longest side of the box round the body the mould is built
  round (the body as smoothed and turned, not the mesh it was imported as), never under 2.5 mm, which
  is the app's own default wall. `<wall>,<base>` in millimetres still works; unset or `saved` uses the
  mould as saved. `record-attempt.sh --wall 5%` passes it through.
- Whatever was asked, the wall the mould was built with goes into the body's file in millimetres and
  as a share of the body's longest side and of the mould's, into the head of `scorecard.md`, and into
  the title of every sheet.
- `PartingScorecard.WallLadder` and `docs/split-mould/tools/wall-ladder.sh <name>`: one sheet a body
  with its mould at several walls, each built from the fixture's own mould definition with only the
  three offsets changed, split with the height field, the two halves pulled apart along the parting
  axis. Three rows: over the shoulder with the mould's base down, edge on along the split, and from
  above. One camera serves a whole row, so a half is larger in a tile only where it is larger. Each
  tile is labelled with the share and the millimetres it comes to.
- A first measure of whether a half would stand, written under the edge-on row: each half is stood on
  each of the mould's two flat ends; the tipping angle is the least tilt that carries its centre of
  mass past the edge of the convex hull of what it rests on; beside it the half's height over the
  narrowest width of that hull. The half is reported on the end it stands on better.

## The rungs

The ladder was asked for on the largest and the smallest mould, so those two bodies are all it
covers. Upper is the half further along the parting axis, drawn on the right.

| body | rung | wall mm | wall, % of the body's longest side | wall, % of the mould's longest side | mould mm | mould volume cm³ (upper + lower half) | upper half: tips at °, height ÷ narrowest footprint (stands on) | lower half: tips at °, height ÷ narrowest footprint (stands on) | built and split in s |
|---|---|---|---|---|---|---|---|---|---|
| larynx_large | saved | 2.00 | 0.9 | 0.9 | 233 × 84 × 114 | 1133 (452 + 680) | 35.2, 1.7 (base) | 32.6, 1.4 (top) | 3.1 |
| larynx_large | 3% | 6.88 | 3.0 | 2.8 | 243 × 92 × 124 | 1599 (684 + 914) | 34.0, 1.7 (base) | 32.2, 1.5 (top) | 5.6 |
| larynx_large | 5% | 11.47 | 5.0 | 4.6 | 252 × 102 × 133 | 2115 (941 + 1174) | 33.3, 1.7 (base) | 31.9, 1.5 (top) | 8.4 |
| larynx_large | 8% | 18.35 | 8.0 | 6.9 | 266 × 115 × 147 | 3026 (1396 + 1630) | 32.6, 1.6 (base) | 31.9, 1.5 (top) | 8.0 |
| nose | saved | 2.00 | 3.8 | 3.6 | 45 × 37 × 56 | 52 (22 + 29) | 2.6, 5.4 (base) | 25.6, 1.9 (top) | 0.3 |
| nose | 3% (raised to the least wall) | 2.50 | 4.8 | 4.4 | 46 × 38 × 57 | 58 (25 + 33) | 3.2, 5.2 (base) | 25.3, 1.9 (top) | 0.5 |
| nose | 5% | 2.62 | 5.0 | 4.5 | 46 × 38 × 58 | 59 (26 + 34) | 3.4, 5.2 (base) | 25.4, 1.9 (top) | 0.5 |
| nose | 8% | 4.19 | 8.0 | 6.9 | 50 × 42 × 61 | 77 (33 + 44) | 5.5, 4.8 (base) | 25.7, 1.9 (top) | 0.7 |
| nose, wider | 8% | 4.19 | 8.0 | 6.9 | 50 × 42 × 61 | 77 (33 + 44) | 5.5, 4.8 (base) | 25.7, 1.9 (top) | 1.1 |
| nose, wider | 12% | 6.29 | 12.0 | 9.7 | 54 × 46 × 65 | 103 (43 + 60) | 7.7, 4.4 (base) | 26.3, 1.9 (top) | 0.6 |
| nose, wider | 16% | 8.39 | 16.0 | 12.1 | 58 × 50 × 69 | 135 (56 + 79) | 10.6, 3.9 (base) | 26.8, 1.9 (top) | 0.6 |
| nose, wider | 20% | 10.49 | 20.0 | 14.3 | 62 × 54 × 73 | 171 (71 + 100) | 11.6, 3.7 (base) | 27.3, 1.9 (top) | 0.7 |

Every rung built and split into two pieces. The 8% rung of larynx_large, an 18 mm wall, took eight
seconds and no memory to speak of. The files beside the sheets give each wall as it was
built for these sheets, to the last digit; the switch has since been made to round a share to a
hundredth of a millimetre, so that the wall a label gives is exactly the wall built.

## What the pictures show

`larynx_large-wall-ladder.jpg`. As saved, the half on the right of the bottom row is a cavity with a
line round it: the wall is there but has no width at this size, and in the middle row the left half
runs out into a blade at its lower end. At 3% (6.9 mm) there is a rim to see round the cavity. At 5%
(11.5 mm) the cavity sits in a block. At 8% (18.4 mm) the mould is two and two thirds times the
volume it was saved with. Both halves stand at every wall (they tip at 32° to 35°): on this body the
wall decides how much mould there is round the cavity and nothing about whether a half stands.

`nose-wall-ladder.jpg`. The first three tiles of each row look alike, and they are: the saved 2 mm is
already 3.8% of this body, the 3% rung is 1.6 mm and is raised to the least wall of 2.5 mm, and 5% is
2.6 mm. Only 8% (4.2 mm) differs to the eye. The half on the right of the middle row is the reason a
mould of this body looks thin: it is a cap ten millimetres deep on a mould 56 mm tall, a curved sheet
of wall with the cavity in it, and it tips at 2.6°. It tips at 5.5° at 8%.

`nose-wall-ladder-wider.jpg` carries the same body on to 12%, 16% and 20% (6.3, 8.4 and 10.5 mm), so
that there is something to choose from on a small body. The cap thickens with the wall, and still
tips at 12° with a wall of a fifth of the body: its footprint is the wall plus the little of the
mould the split leaves it. On this body it is where the split runs that makes a half fall over, more
than the wall.

## Not known

- Whether the longest side is the right thing to take the share of. It makes the saved wall of a
  compact body such as nose come out at 3.8%, more than the 3% rung, although that mould is one the
  thin judgement was made on. A share of the mould's least side, or of the half's own height, would
  order the bodies differently. The files beside the sheets hold every size needed to work either out.
- The standing measure assumes a half of even density on a bench, stood on one of the mould's flat
  ends. It says nothing of how a slicer would lay the half down.
- Found later (see q-04): these rungs were recorded before the scorecard carried a fixture's air
  channels up with the wall, which the app's mould view does. On every rung with a top thicker than
  about 4 mm the channels stop inside the top and the cavity is closed. The walls were picked from
  the outsides and the thickness of the halves, which that does not change; the sheets show channel
  stubs where a mould from the app would show channels running out through the top.

## Kept

Yes. The switch, the ladder and the measure are diagnostics and change no mould. The wall itself is
the owner's to choose from these sheets.
