# q-03: the taller wall ladder

## The idea

The first ladder (q-02) stopped at 8% on larynx_large and 20% on nose, and its thickest rungs were
still judged too thin: the wall wanted is thicker than either of the two tiles picked out of it. This
ladder climbs further on the same two bodies and adds chin, the body whose halves are most plainly
wedges. Each label now gives the size of the mould as well as the wall, so that a rung can be read as
a thing to print. The sheets were drawn again after the knife-edge and thin-end measures were added,
so they also show where each half ends in a blade and where it is thinnest along the pull.

## What changed

Diagnostics only; no product code, no fixture, no mould default.

- Ladder labels read `12% = 11.2 mm wall · mould 114 × 55 × 95 mm`, the same under all three rows.
  A label says a share was raised to the least wall only when it was.
- Under the rows: the volume of mould and the tilt each half falls over at; each half's thickness
  along the pull where it is thinnest, as a multiple of the wall; the length of exit curve under 60°
  and under 45°. All as upper / lower.
- Drawn on every tile: exit curve under 45° in yellow (thick under 30°), from 45° to 60° in orange, and
  a violet box, with the stretch of the half the thinnest line passes through, where the half is
  thinnest along the pull.
- The file beside each sheet holds, for every rung, `standUp`, `exit` and `thinEnd` for each half, in
  the same form as a body's file in a scorecard run.
- `FABOLUS_SCORECARD_WALL` and `wall-ladder.sh --steps` take a share and millimetres more, such as
  `1.5%+15`: 1.5% of the longest side of the body plus 15 mm, for wall, base and top alike.

## The rungs

Shares are of the longest side of the body the mould is built round. Upper is the half further along
the parting axis, drawn on the right. *Thin end* is the half's thickness along the pull where it is
thinnest, as a multiple of the wall (and in millimetres); *square would leave* is what a mating face
that stayed square to the pull beyond the line would leave on paper, 1 less the tangent of the pull's
lean from square to the mould.

| body | rung | wall mm | wall, % of the mould's longest side | mould mm | mould volume cm³ | tips at °, upper / lower | thin end, of the wall (mm), upper / lower | where | square would leave, of the wall | sharpest edge °, upper / lower | edge under 60° mm | under 45° mm | longest stretch under 60° mm | built, split and measured in s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| larynx_large | 8% | 18.35 | 6.9 | 266 × 115 × 147 | 3026 | 33 / 32 | 0.10 (1.8) / 0.07 (1.3) | at the top / at the base | 0.60 | 41 / 25 | 90 / 144 | 3 / 22 | 80 / 97 | 15 |
| larynx_large | 12% | 27.53 | 9.7 | 284 × 134 × 166 | 4513 | 32 / 32 | 0.29 (8.0) / 0.24 (6.7) | at the top / at the base | 0.60 | 41 / 25 | 70 / 125 | 3 / 6 | 29 / 83 | 18 |
| larynx_large | 16% | 36.70 | 12.1 | 302 × 152 × 184 | 6335 | 32 / 32 | 0.29 (10.6) / 0.34 (12.5) | at the top / at the base | 0.60 | 41 / 26 | 19 / 79 | 3 / 4 | 8 / 42 | 20 |
| larynx_large | 20% | 45.88 | 14.3 | 321 × 170 × 202 | 8525 | 32 / 32 | 0.27 (12.6) / 0.39 (18.0) | at the top / at the base | 0.60 | 41 / 26 | 11 / 29 | 3 / 4 | 4 / 14 | 29 |
| nose | 20% | 10.49 | 14.3 | 62 × 54 × 73 | 171 | 12 / 27 | 0.96 (10.0) / 0.97 (10.2) | at the top / between the ends | 0.95 | 74 / 67 | 0 / 0 | 0 / 0 | 0 / 0 | 1 |
| nose | 30% | 15.73 | 18.7 | 73 × 65 × 84 | 285 | 14 / 27 | 0.98 (15.4) / 0.98 (15.5) | at the top / between the ends | 0.95 | 79 / 67 | 0 / 0 | 0 / 0 | 0 / 0 | 1 |
| nose | 40% | 20.97 | 22.2 | 83 × 75 × 94 | 437 | 16 / 26 | 0.99 (20.8) / 0.99 (20.7) | between the ends / between the ends | 0.95 | 79 / 67 | 0 / 0 | 0 / 0 | 0 / 0 | 1 |
| nose | 50% | 26.22 | 25.0 | 94 × 86 × 105 | 633 | 18 / 26 | 0.99 (26.1) / 0.99 (26.0) | between the ends / between the ends | 0.95 | 80 / 66 | 0 / 0 | 0 / 0 | 0 / 0 | 1 |
| chin | 8% | 7.47 | 7.0 | 106 × 48 × 88 | 319 | 27 / 33 | 0.00 (0.0) / 0.00 (0.0) | at the top / at the base | 0.51 | 21 / 41 | 124 / 55 | 104 / 10 | 63 / 24 | 2 |
| chin | 12% | 11.20 | 9.8 | 114 × 55 × 95 | 446 | 27 / 33 | 0.00 (0.0) / 0.00 (0.0) | at the top / at the base | 0.51 | 23 / 48 | 108 / 69 | 87 / 0 | 51 / 25 | 1 |
| chin | 16% | 14.94 | 12.3 | 121 × 63 × 103 | 599 | 27 / 33 | 0.00 (0.0) / 0.00 (0.0) | at the top / at the base | 0.51 | 25 / 51 | 69 / 68 | 40 / 0 | 40 / 26 | 2 |
| chin | 24% | 22.41 | 16.4 | 136 × 78 × 118 | 985 | 28 / 34 | 0.14 (3.1) / 0.10 (2.1) | at the top / at the base | 0.51 | 39 / 52 | 43 / 45 | 9 / 0 | 23 / 30 | 2 |

Every one of the twelve rungs built and split into two pieces; none failed. The largest, a 46 mm wall
round larynx_large, is a block 321 × 170 × 202 mm of 8.5 litres and took 29 seconds.

## What the pictures show

Open the sheet of a body and read along the middle row, which looks along the split.

- **larynx_large** (`larynx_large-wall-ladder.jpg`). Both halves stand at every rung (they tip at 32
  to 33°). Edge on, each is a wedge: the upper half is thick at the base and runs out to a tongue at
  the top, the lower half the other way up. The violet box sits on the tip of each tongue. At 8% the
  tongues are 1.8 and 1.3 mm thick along the pull on an 18 mm wall (0.10 and 0.07 of it); at 20% they
  are 12.6 and 18.0 mm on a 46 mm wall (0.27 and 0.39). The flank of each tongue is drawn orange:
  the exit curve is under 60° along 90 and 144 mm at 8%, 11 and 29 mm at 20%. Almost none of it is
  under 45° (3 mm, and 22 falling to 4 mm): the edge itself is blunt, the half behind it is thin.
- **chin** (`chin-wall-ladder.jpg`). The upper half comes to a point at the top and the lower half to
  a point at the base, at 8, 12 and 16% alike: the thin end is 0 mm on both, and the upper half's point
  is a knife edge drawn yellow (under 45° along 104, 87 and 40 mm). Only at 24%, a 22 mm wall round a
  93 mm body, does either half reach its thin end at all: 3.1 and 2.1 mm, 0.14 and 0.10 of the wall.
- **nose** (`nose-wall-ladder.jpg`). The halves pull apart nearly square to the mould (the pull leans
  3°) and both keep their thickness to both ends: 0.96 to 0.99 of the wall at every rung, no edge under
  60° anywhere. What is wrong with nose is something else: the upper half is a cap that tips at 12°
  at 20% and 18° at 50%, where the lower half tips at 26 to 27°.

## What it says

- No wall on this ladder cures a thin end. On chin and larynx_large the pull leans 26° and 22° from
  square to the way the mould is carried up, the mating face runs through the block at a slant, and
  each half is left with between nothing and 0.39 of the wall at one end however thick the wall is
  made. The millimetres grow with the wall; the share of the wall does not reach half.
- On both leaning bodies the height field leaves less than a face square to the pull would leave on
  paper (0.51 of the wall on chin, 0.60 on larynx_large). On nose, where square to the pull and
  straight up the mould are nearly the same thing, it leaves what the paper says (0.95) or a little
  more.
- The thin end and the knife edge are two things. Chin has both; larynx_large at a thick wall has a
  thin end behind an edge that is over 45° along all but a few millimetres. A target on the angle of
  the edge alone would pass larynx_large's tongue.
- A thick wall is paid for in volume: larynx_large goes from 3.0 litres at 8% to 8.5 at 20%; nose from
  171 cm³ at 20% to 633 at 50%.
- Whether nose's cap stands is decided by where the split runs, not by the wall: 30 more points of
  wall buy 6° of tilt.

## What was picked

Off these sheets the owner picked 8% on larynx_large (18.4 mm), 16% on chin (14.9 mm) and 30% on nose
(15.7 mm), having turned down 11.5 mm on larynx_large, 11.2 mm on chin and 10.5 and 8.4 mm on nose.
The wall that looks right is therefore nearly the same thickness at every size, about 15 to 18 mm,
and no single share of the longest side gives it: 8% of nose would be 4 mm and 30% of larynx_large
69 mm. The wall the moulds are judged at from here on is 15 mm plus 1.5% of the body's longest side,
`FABOLUS_SCORECARD_WALL="1.5%+15"`, which is at or just over each picked rung: 18.4 mm on
larynx_large, 16.4 on chin, 15.8 on nose. It is thicker than the app's mould step allows a wall to
be set (15 mm at most; its default is 2.5 mm on a 5 mm base); that is recorded in q-01's list of
defects under the mould and is not changed here.

Found later (see q-04): like q-02, these rungs were recorded before the scorecard carried a fixture's
air channels up with the wall, so on every rung here the channels stop inside the top and the cavity
is closed. The picks were made on the outsides and the thickness of the halves, which that does not
change.

## Kept

Yes: sheets, files and the tool.
