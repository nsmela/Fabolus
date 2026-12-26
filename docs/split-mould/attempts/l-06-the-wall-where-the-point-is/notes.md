# l-06: hold each point to the wall where it is

Code: `fcf8e13`, `435a3fc` and `64af1ad`; the last is what was recorded. Line recipe as the view
has it (fairing on the body, wall share 0.5, length 3 mm); nothing in the recipe changed. Moulds as
saved here; the same code on moulds rebuilt at `1.5%+15`, loft and height field only, is in
[l-06-the-wall-where-the-point-is-thicker-wall](../l-06-the-wall-where-the-point-is-thicker-wall/notes.md).
Baseline for the deltas: `l-02-fair-on-the-body`.

## What was wrong

l-02 left 4 of 92 points of larynx_large's small rim, and 1 of 473 of its large one, outside the
rim wall. The fairing read the wall once, at each traced point: its middle, the way across it, and
how far either side of the middle the line may go. A fair curve shortens a spike by sliding points
*along* the rim as well as across it, and a point that has slid two millimetres is beside another
piece of wall. On the small rim the wall goes from 6.2 mm wide to 1.7 mm in two millimetres; four
points slid into the neck, each still well inside the bound of the wide wall it was traced in.

## What was tried

Eight forms. Figures are from the line study (`PartingLineNoiseStudy`), every loop sampled the
same way, so they compare with each other but are not the scorecard's.

| form | what it does | points outside (all ten loops) | what it did | kept |
|---|---|---|---|---|
| l-02 | everything read at the traced point | 5 | - | - |
| A | wall, share and the trace's own place all from the nearest crease points to the point; moved in along the skin | 0 | larynx_small large rim: sharpest turn 47.5 to 72.3, steer max 36.4 to 73.2. larynx_large large rim: three points moved 5.1 mm | no |
| B | as l-02, and a point outside the creases put back just inside the nearer one | 1 | eight loops identical to l-02. larynx_large small rim: sharpest turn 47.7 to 133.5, steer RMS 10.7 to 22.9 - the points pile up on the crease and take its zigzag | no |
| C | A, with the trace's own place taken over two points either side, and a fallback to the last place inside | 2 | larynx_large small rim steer RMS 16.8, larynx_small's corner still 72 | no |
| D | the readings taken at the traced points, as l-02, but the ones **beside where the point now is**, run evenly from one traced point to the next; and a point still outside the creases brought toward the middle of the wall until it is in | 0 | every loop as good as l-02 or better but one corner of larynx_small, **and that corner made the loft refuse the body** (below). Committed as `fcf8e13` before that was seen | superseded |
| E | D, and no point moved more than a quarter step along the rim from where it was traced | 0 | the corner's steps even and the loft passes; larynx_large small rim folds back on itself in the neck: sharpest turn 154, steer RMS 29.7 against 20.0 as traced | no |
| F | D, and a faired loop with any step under 0.6 of its spacing walked again at equal steps from end to end | 0 | the loft parts larynx_small again, **and the height field then refused it** (below). Committed as `435a3fc` before that was seen | superseded |
| G | D, and only the stretch round a short step - it and three steps either side - spaced out, between two points that stay | **0** | below | **kept** (`64af1ad`) |

B is the least change and fails for a plain reason: the creases are detected polylines and are not
smooth, so a line parked on one is not either. The share has to be what holds the line; the creases
are only looked at for the tenths of a millimetre by which a wall taken to run evenly between two
traced points differs from the wall that is there.

### D refused a mould that l-02 split

Recorded with D, larynx_small's loft was refused: `CutterCrossesItself`, 6. Loft 6 of 8 where l-02
had 7. `PartingCutterCrossingStudy` was written to find where: the same six pairs of triangles
at one place, 2.1 mm from the line beside point 141 of the large rim (210 mm round it), on the
line's own best-fit normal and on every one of twelve other pull directions 2, 5 and 10 degrees
from it. So not the pull direction: the line.

The place is a corner of the body: two faces meet there and the rim turns through about a right
angle in a few millimetres. The trace takes it as one V, 75 and 54 degrees at two points 3.8 mm
apart. Every faired form takes it in two or three turns, and all of them gather points on the way
in: l-02 had steps of 0.87 and 0.83 mm there on a loop spaced at 1.5, D had 0.62 and 0.57 with a
28 degree turn between them. The loft carries a ring 2.5 mm into the body from each point of the
line along the body's normal, and where two points 0.6 mm apart sit either side of the body's
corner their two ring points cross. l-02 was 0.25 mm of step length from the same refusal and
nothing measured it.

### F refused a mould that D split

F spaced the whole loop out again whenever one step in it was short. That cured the corner, and
moved every other sample of the loop by part of a step along a line that was otherwise the same.
Recorded with F, larynx_small's height field was refused: `Specks`, one sliver of 1.9 mm3 and a
quarter of a millimetre thick that the cut could not clear, where l-02 and D left none. Height
field 7 of 8 where it had been 8. Nothing about the line had got worse; the samples had moved.

G spaces out the seven steps round the short one and leaves the rest of the loop exactly as it was
solved. Two loops of the ten have such a stretch (larynx_small's large rim, at the corner, and
larynx_large's small rim, in the neck); the other eight are D's to the last digit. A test now holds
every step of every faired loop of the eight bodies over half the loop's spacing.

## What G did, every loop

Points outside the wall: by the chord between the nearest points of the two creases, more than
0.01 mm past either end.

| body, loop | outside, l-02 | outside, l-06 | turn RMS ° | sharpest turn ° | steer RMS ° | steer max ° | moved mean / p90 / max mm |
|---|---|---|---|---|---|---|---|
| chin | 0 of 151 | 0 of 151 | 11.8 → 11.8 | 54.9 → 54.2 | 5.3 → 5.0 | 25.3 → 24.3 | 0.13 / 0.38 / 1.09 → 0.14 / 0.43 / 1.14 |
| ear | 0 of 137 | 0 of 137 | 14.6 | 68.5 | 2.6 | 11.0 | 0.12 / 0.29 / 0.77, unchanged |
| eye | 0 of 89 | 0 of 89 | 14.1 → 14.4 | 47.8 → 51.4 | 7.7 → 8.2 | 32.1 → 32.7 | 0.18 / 0.39 / 1.10 → 0.18 / 0.41 / 1.17 |
| larynx_large, large rim | 1 of 473 (0.2%) | **0 of 473** | 14.0 → 13.7 | 70.2 → 53.1 | 4.3 → 4.0 | 26.2 → 16.6 | 0.16 / 0.37 / 1.67 → 0.18 / 0.38 / **5.29** |
| larynx_large, small rim | 4 of 92 (4.3%) | **0 of 92** | 17.1 → 16.5 | 47.7 → 45.8 | 10.7 → 9.6 | 34.1 → 31.0 | 0.18 / 0.42 / 0.73 → 0.21 / 0.48 / 1.40 |
| larynx_small, large rim | 0 of 222 | 0 of 222 | 13.1 → 13.9 | 47.5 → **68.9** | 6.5 → 7.9 | 36.4 → **57.1** | 0.25 / 0.53 / 1.87 → 0.27 / 0.53 / 2.41 |
| larynx_small, small rim | 0 of 148 | 0 of 148 | 16.2 → 16.2 | 43.7 → 43.2 | 7.6 → 7.6 | 22.0 → 21.7 | 0.32 / 0.68 / 1.11 → 0.33 / 0.72 / 1.29 |
| nose | 0 of 80 | 0 of 80 | 10.7 | 26.8 | 4.7 | 15.8 | 0.12 / 0.27 / 0.55, unchanged |
| scalp | 0 of 223 | 0 of 223 | 5.8 | 46.2 | 1.8 | 5.7 | 0.04 / 0.11 / 0.54, unchanged |
| test bolus standard | 0 of 251 | 0 of 251 | 9.2 | 35.3 | 2.6 | 10.5 | 0.12 / 0.27 / 0.49, unchanged |

The figures the round's report gave for l-02, body by body, on the line as the scorecard samples it:

| body | wobble RMS mm | sharp turns per 100 mm | zigzag, ° per 100 mm |
|---|---|---|---|
| chin | 0.236 → 0.236 | 3.8 → 3.8 | 119 → 116 |
| ear | 0.254 → 0.254 | 7.3 → 7.3 | 278 → 278 |
| eye | 0.286 → 0.289 | 5.2 → 5.2 | 160 → 161 |
| larynx_large | 0.283 → 0.283 | 6.2 → 6.4 | 208 → 201 |
| larynx_small | 0.276 → 0.278 | 8.2 → 7.6 | 220 → 223 |
| nose | 0.236 → 0.236 | 6.5 → 6.5 | 131 → 131 |
| scalp | 0.118 → 0.118 | 0.4 → 0.4 | 34 → 34 |
| test bolus standard | 0.167 → 0.167 | 3.1 → 3.1 | 175 → 175 |

Four loops are the same line to the last digit. Three are worth a sentence:

- **larynx_large, small rim** - the one the fix was for. All four points are in the wall, and the
  loop is a little smoother than it was while it was allowed out: it now goes through the neck in
  the middle of it.
- **larynx_large, large rim** - the one point outside was *traced* outside, 0.33 mm past a crease at
  the tip of a horn where the two creases run together, at the end of a V the trace makes out of
  the wall and back. Brought into the wall, the line no longer follows the V: three points move
  4 to 5.3 mm and the sharpest turn on the loop falls from 70 to 53 degrees. The largest move is
  therefore larger, and that is the fix, not a side effect of it.
- **larynx_small, large rim** - worse at the corner described above: on the loop sampled every
  2 mm the sharpest turn rises from 47.5 to 68.9 degrees and the largest steer across the wall from
  36 to 57. Nothing was outside the wall here before. In l-02 the point at the corner had slid
  2.4 mm along the rim to where its bound no longer described the wall, and ended 0.96 of the way
  across a wall whose share is 0.25 to 0.75: the rounder corner was bought with the same leak that
  put four points outside the wall on the other body, only here it stayed inside the creases. Over
  the whole body the change is small: zigzag 220 to 223 degrees per 100 mm, sharp turns 8.2 to 7.6
  per 100 mm.

## Pictures

Looked at, in this folder and against the same file in `l-02-fair-on-the-body`: the three
close-ups below, `larynx_small-line.jpg`, `eye-line.jpg`, `larynx_small-halves.jpg`. The close-ups
are from `PartingLineNoiseStudy.ACloserLook`: orange is the trace, yellow l-02's line, blue this
one, olive the two creases of the wall. Five tiles each: onto the wall 24 mm and 10 mm across,
along the wall, down the pull 60 mm across, and the whole body with the place marked.

![the neck of larynx_large's small rim](closeup-larynx_large-small-rim-neck.jpg)

**larynx_large, small rim, the neck.** The trace spikes out of the wall. l-02's line takes the
spike off and then leaves through the lower crease on the far side of the neck (second tile, right
of centre). This one stays between the two creases the whole way.

![the tip of the horn on larynx_large's large rim](closeup-larynx_large-large-rim-horn.jpg)

**larynx_large, large rim, the tip of a horn.** The trace and l-02 swing out to the corner of the
tip in a V five millimetres long and come back along the top; the end of that V is the one point
that was outside. This line runs up the middle of the wall and turns at the top in a hook about
two millimetres across. It is a different line there and a shorter one, and that is the 5.3 mm in
the table. The hook is what is left of the V; it is inside the wall and turns less sharply than
the V did.

![the corner of larynx_small at 210 mm](closeup-larynx_small-corner-210mm.jpg)

**larynx_small, large rim, the corner at 210 mm.** The third tile, along the wall, shows why there
is a corner at all: two faces of the body meet and the rim turns with them, in the trace, in l-02
and now. Close up (first two tiles) l-02 and this line both come to a point at the lower crease;
this one's point is a millimetre and a half further along the rim and sharper, 61 degrees between
two steps of 1.3 and 1.5 mm where l-02 had 51 between steps of 0.87 and 1.6. In the last two
tiles the three lines cannot be told apart.

Would the eye notice it on the line? At the size a mould is looked at, no: in
`larynx_small-line.jpg` it is the marked point of the lower row, one red tick among thirty in the
upper row, and `larynx_small-halves.jpg` is the same picture as l-02's for both surfaces. Close
up, yes, as a corner - which the body has there and which l-02 had too, a little blunter.

**eye.** The sharpest turn is at the same corner of the body in both folders' `eye-line.jpg`
(52.6 degrees then, 61.6 now); nothing in the whole views or the close-ups tells the two apart.

## Gates

At the saved wall every body has the verdict it had in l-02 on every sweep. Loft 7 of 8, height
field 8 of 8, marching sweep 4 of 8, solid bisector 3 of 8.

| body | loft | marching sweep | bisector | bisector, solid | height field |
|---|---|---|---|---|---|
| chin | PASS | REFUSE (SealBreached) | REFUSE (CutterNotSolid) | WARN | PASS |
| ear | PASS | PASS | REFUSE (CutterNotSolid) | PASS | PASS |
| eye | PASS | PASS | REFUSE (CutterNotSolid) | WARN | PASS |
| larynx_large | REFUSE (CutterCrossesItself → SealBreached) | REFUSE (SealBreached) | REFUSE (CutterNotSolid) | WARN | PASS |
| larynx_small | PASS | REFUSE (SealBreached) | REFUSE (CutterCrossesItself) | WARN | PASS |
| nose | PASS | PASS | REFUSE (CutterNotSolid) | PASS | PASS |
| scalp | PASS | PASS | REFUSE (CutterNotSolid) | WARN | PASS |
| test bolus standard | PASS | REFUSE (CutterCrossesItself) | REFUSE (CutterCrossesItself) | PASS | PASS |

The one cell that reads differently is larynx_large's loft, refused before and after for a cutter
that folds over a horseshoe; which of its faults is met first changed with the pull direction, which
moved from 14.9 to 19.8 degrees off the line's normal for a line that moved tenths of a millimetre.
That jump is attempt l-07's subject and not this one's. The same is behind the other figures of the
loft that moved: the direction chosen for eye went from 7.0 to 4.7 degrees off its normal, for
larynx_small from 11.0 to 10.1, for chin from 12.6 to 13.0.

On the mating faces of the two surfaces that part these bodies nothing moved by more than their
run-to-run difference between two lines: the largest changes are chin's loft (median slope 27.5 to
28.1 degrees), eye's loft (p90 33.6 to 31.7, share past 45 degrees 2.8 to 2.1%) and larynx_small's
loft (median 27.1 to 26.3, share past 45 degrees 11.7 to 11.2%). The height field's faces are
within half a degree on every body. `scorecard-delta.md` has every cell.

On the line as the scorecard reads it, at the line's own samples: the sharpest turn is up on two
bodies, eye 52.6 to 61.6 degrees and larynx_small 61.2 to 74.1, and the largest steer across the
wall with it (eye 36 to 46, larynx_small 15 to 38); it is down on chin (steer 20 to 17) and on
larynx_large's small rim the steepest climb falls from 70 to 55 degrees. Both rises are the same
thing: a point that had slid along the rim past its share of the wall, inside the creases, and is
now held to it. Eye had 2.2% of its points past the share and has none.

Points past the share of the wall they were given, by loop, before and after (the trace's own
place is always allowed, so this is not zero where the trace itself runs outside the middle half):
chin 0 → 1.3%, eye 2.2 → 0%, larynx_large 0.6 → 0.2% and 5.4 → 7.6%, larynx_small 0.9 → 1.8% and
0 → 0%, the other four 0 → 0%.

## Kept

Yes, as G. No point of any loop of the eight bodies is outside its wall and no step is under half
its loop's spacing (two tests now say so, the first for the line on the facets and for one allowed
to float), four loops are unchanged, larynx_large is better on both rims, and one corner of
larynx_small is sharper for a reason that is stated above.

What is not settled, and this attempt showed twice: whether a surface parts larynx_small depends on
where the line's samples fall, not only on where the line runs. The loft was refused for two points
0.6 mm apart at a corner of the body; the height field was refused for a loop whose samples had
all moved part of a step along the same curve. Both pass now, and both were a fraction of a
millimetre from passing or failing before this attempt too, with nothing measuring it.
