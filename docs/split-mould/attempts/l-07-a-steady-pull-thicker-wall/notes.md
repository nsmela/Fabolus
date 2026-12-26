# l-07 on a thicker wall: a pull direction that does not follow the samples

The code of [l-07-a-steady-pull](../l-07-a-steady-pull/notes.md) (`14d864c`) on moulds rebuilt with
a wall of 15 mm plus 1.5% of the body's longest side. Loft and height field only. What was tried
and why is in that folder's notes; this is the same code on the other wall, so that nothing is
judged on one wall alone.

Baseline for the deltas: `l-06-the-wall-where-the-point-is-thicker-wall`, the same line (but for
one step closed on chin) with the pull chosen as round 1 chose it.

## Gates

The verdicts l-06 had on this wall, on every body and both surfaces: loft 6 of 8, height field 6
of 8.

| body | loft | height field |
|---|---|---|
| chin | PASS | PASS |
| ear | PASS | PASS |
| eye | PASS | PASS |
| larynx_large | REFUSE (CutterCrossesItself) | REFUSE (Specks) |
| larynx_small | REFUSE (Specks) | REFUSE (Specks) |
| nose | PASS | PASS |
| scalp | PASS | PASS |
| test bolus standard | PASS | PASS |

The four refusals are the ones found on any rebuilt mould before this (crumbs between the halves
on the two larynx bodies; larynx_large's loft folding over a horseshoe). None is new and none went
away.

## What moved

A row is here if anything in it moved; `scorecard-delta.md` has every cell.

| body | surface | verdict | pull off the normal ° | pull off square to the mould ° | face slope, median / p90 ° | % of face past 45° | thin end ÷ thick end, each half | thinnest end in walls, each half | lip under 45° mm, each half | turned over mm² / doubled over mm² / overlap when pulled mm³ | body held past 10° % |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | loft | PASS | 13.0 → 0.0 | 35.3 → 26.2 | 18.8 / 34.2 → 14.9 / 32.2 | 4.0 → 4.6 | 0.02 / 0.00 → 0.08 / 0.01 | 0.00 / 0.00 → 0.19 / 0.00 | 46 / 65 → 4 / 18 | 0.0 / 0.0 / 0.0 | 4.9 → 5.0 |
| chin | height field | PASS | 0.0 | 26.2 | 14.9 / 30.1 → 14.9 / 30.2 | 2.0 → 2.1 | 0.02 / 0.12 | 0.01 / 0.00 | 24 / 0 | 0.0 / 0.0 / 0.0 | 5.2 → 5.3 |
| eye | loft | PASS | 4.7 → 0.0 | 4.7 → 0.3 | 9.6 / 22.8 → 9.7 / 21.6 | 0.6 | 0.79 / 0.81 → 0.96 / 0.94 | 0.91 / 1.02 → 1.00 / 1.04 | 0 / 0 | 0.0 / 0.0 / 0.0 | 3.6 → 4.2 |
| larynx_large | loft | REFUSE (CutterCrossesItself) | 19.8 → 0.0 | 2.9 → 21.8 | 38.8 / 82.9 → 28.2 / 75.7 | 45.2 → 35.3 | 1.00 / - → 0.24 / 0.22 | 1.72 / 0.00 → 0.00 / 0.00 | 54 / 0 → 69 / 96 | 11762.4 / 12971.0 / 3138.7 → 3905.3 / 1419.0 / 6054.5 | 45.7 → 8.2 |
| larynx_small | loft | REFUSE (Specks) | 10.1 → 0.0 | 0.2 → 3.9 | 26.1 / 47.7 → 25.0 / 48.3 | 12.3 → 13.5 | 0.90 / 0.96 → 0.79 / 0.88 | 0.97 / 0.88 → 0.98 / 0.91 | 0 / 0 | 0.0 / 0.0 / 0.0 → 0.2 / 0.0 / 0.0 | 2.9 → 2.2 |
| scalp | loft | PASS | 10.3 → 0.0 | 14.3 → 4.0 | 27.2 / 40.2 → 24.8 / 43.5 | 0.6 → 8.5 | 0.59 / 0.66 → 0.76 / 0.80 | 0.16 / 0.76 → 0.44 / 0.96 | 0 / 0 | 0.0 / 0.0 / 0.0 | 2.5 → 2.3 |

- **The height field does not move**: it is built on the line's plane, not on this direction.
  Chin's row moved in the last figure, by the one step closed in its line.
- **Chin's loft is better on this wall in every column but two.** Its upper half ends 3.1 mm
  thick (0.19 of the wall) where it ended at nothing, the lip under 45° is 4 and 18 mm long where
  it was 46 and 65, the face is flatter in the middle (median 18.8 → 14.9°) and the pull leans 26°
  against the block instead of 35°. The two: 4.6% of the face is past 45° where 4.0% was, and
  5.0% of the body's skin is held past 10 degrees where 4.9% was.
- **Eye's halves are even again**: each ends a whole wall thick (thin end ÷ thick end 0.79 / 0.81
  → 0.96 / 0.94). This is the wedge l-06's notes on this wall left for this attempt. Its body is
  held a little more by the halves: 4.2% of its skin past 10 degrees where 3.6% was.
- **Scalp trades slope for evenness.** Its halves are more even (0.59 / 0.66 → 0.76 / 0.80) and
  the thinner one ends 0.44 of a wall thick where it ended 0.16; the pull leans 4° instead of 14°.
  But 8.5% of the loft's face is past 45° where 0.6% was: round 1's tilt, taken for the hard count
  of line past 45°, did take most of that line off the limit. The same trade shows on the saved
  wall and is weighed in the other folder's notes.
- **larynx_small's loft is refused for slivers before and after (three of them each time), and
  under that refusal it is worse.** Its first half has three self-intersections where it had none,
  0.19 mm² of the face is against the pull where none was (inside what the gate allows), and its
  halves are less even (0.90 / 0.96 → 0.79 / 0.88). On the saved wall the same loft passes with
  none of that. If the slivers on this body are cleared for a loft, this is what to look at next;
  it has not been looked into here.
- **larynx_large's loft is refused before and after.** Its figures are of a surface that folds
  either way.

## Ties broken toward square to the mould (reported, not switched on)

The table and what it means are in the other folder's notes. The two sheets are here because this
is the wall on which a half has a thin end to measure:

![chin, pulled 20 degrees nearer square](square-tie-break-chin-halves.jpg)

![larynx_large, pulled 20 degrees nearer square](square-tie-break-larynx_large-halves.jpg)

They were made by a scratch build whose scorecard asked the chooser for the direction most nearly
square to the mould's axis among those no worse than the normal, and put the height field on it
too. That hook is not in this branch. Set them beside `chin-halves.jpg` and
`larynx_large-halves.jpg` in this folder, which are on the normal:

- **chin** - on the normal each half runs out to nothing at one end, on both surfaces. Pulled
  nearer square the upper half stands against its wall as a block, 13.3 mm thick at its thin end
  on the loft and 12.4 mm on the height field, of a 16.4 mm wall. The lower half of the height
  field ends 7.9 mm thick; the loft's still runs out to nothing at the base, and the loft warns
  (its flange doubles back).
- **larynx_large** - the loft is refused on both directions: on the normal it leaves two folded
  pieces, nearer square it leaves the mould in one. The height field's halves end 18.2 and
  14.2 mm thick of an 18.4 mm wall where, on the normal, they are wedges ending 2.1 and 1.4 mm
  thick. It is refused for crumbs on both.

## Pictures

Looked at, against the same file in the l-06 folder for this wall: `chin-halves.jpg`,
`eye-halves.jpg`, `scalp-halves.jpg`; and `larynx_large-halves.jpg` and the two sheets above.

- **chin** - the loft's halves are now seen along the same pull as the height field's and look
  like them. The upper half's edge-on tile ends in a thin wall instead of a point; the lower
  half's still ends in a point at the base.
- **eye** - two thick blocks, the loft's as even as the height field's.
- **scalp** - two whole halves on both surfaces. To the eye the loft's are l-06's seen from
  another side; the captions carry the difference (thin ends 2.8 and 13.2 mm then, 7.5 and
  16.6 mm now, of a 17.3 mm wall).
- **larynx_large** - on the normal the loft's two pieces are folded and the height field's two
  halves are wedges, as before.

## Kept

With the other folder: yes.
