# l-07: a pull direction that does not follow the samples

Code: 14d864c. Two changes, and they go together:

- `PartingAxisFit.Choose` leaves the line's own best-fit normal only for a direction that is better
  by a stated margin. This is the axis the loft and the marching sweep are built on
  (`PartingMeshAxisSource.LineFootprint`, added in round 1 and not released).
- A new fairing option, `PartingLineFairingOptions.BackwardStepMm`, default 0 (off). The view asks
  for 1.0 and the scorecard's line recipe mirrors it. No record default changed.

Moulds as saved here; the same code on moulds rebuilt at `1.5%+15`, loft and height field only, is
in [l-07-a-steady-pull-thicker-wall](../l-07-a-steady-pull-thicker-wall/notes.md). Baseline for
the deltas: `l-06-the-wall-where-the-point-is` (the same line but for the one step closed on
chin; the direction chosen as round 1 chose it).

## What was wrong

Fairing moves a traced line about 0.2 mm and its best-fit normal under 0.2 degrees. The direction
chosen for the loft moved with it by:

| body | traced → faired (l-01 → l-02) | one faired line → another (l-02 → l-06) | the line's own normal moved, in the same two steps |
|---|---|---|---|
| chin | 4.5° | 1.1° | 0.10° / 0.01° |
| ear | 0.2° | 0° | 0.16° / 0° |
| eye | 7.0° | 2.4° | 0.12° / 0.06° |
| larynx_large | 0.8° | 20.3° | 0.02° / 0.11° |
| larynx_small | 10.9° | 1.1° | 0.10° / 0.05° |
| nose | 0.1° | 0° | 0.07° / 0° |
| scalp | 1.4° | 0° | 0.01° / 0° |
| test bolus standard | 0° | 0° | 0.01° / 0° |

### What it chose on, and why a fifth of a millimetre swung it

`Choose` scored 400 directions in a 20 degree cone about the normal, then twice more round the
best, and took the winner by elimination: fewest footprint crossings; for a loft, any direction
with no step backwards at all, else the least bearing given back to within 0.01 degree; least
length of line climbing past 45 degrees to within 2 mm; then nearest the normal. Each step is a
count or a hard threshold, and each was sitting on its edge on some body:

| body | what flipped |
|---|---|
| chin, larynx_small | **Zero steps backwards.** Seen along its normal the line has one sample 0.1 to 0.4 mm behind the one before it, where it climbs steeply. "None at all" then excludes the normal and everything near it, and the nearest direction from which that one step does not run backwards is 8 to 13 degrees away. Whether the step is there depends on where two samples landed |
| eye | **The 2 mm tolerance on steep length.** One segment of the line climbs at 45 degrees. From the normal 3.4 mm of line is past the limit, from 5 to 7 degrees away none is; 3.4 against a 2 mm tolerance is "better", and a line 0.2 mm different is 1.9 |
| scalp | **The hard 45 degree count.** A long stretch of the line runs at the limit: 76 mm of it is steep from the normal and 25 mm from 10 degrees away, and from a degree either side of anywhere it is a different number |
| larynx_large | **Fewest crossings.** A horseshoe's footprint crosses itself from every direction. How many times it is counted to cross (1, 2, 4, 9) changes with every sample, and the fewest wins, anywhere in the cone |

## Is the moving axis behind what l-02 showed?

l-02's notes put three things down to it: chin's marching-sweep refusal, chin's steeper loft face
and eye's wedge. To find out, the faired line was split on the direction chosen for the *traced*
line, and on its own normal (moulds as saved; the faired line as it was when l-06 was first
committed, which is why chin's direction reads 12.3 degrees here and 13.0 in l-06's folder):

| | faired, axis as chosen | faired, pinned to the traced line's axis | faired, on its normal | traced (l-01) |
|---|---|---|---|---|
| chin, axis off the normal | 12.3° | 8.1° | 0° | 8.1° |
| chin, loft face, median / p90 slope | 27.2 / 38.5° | 25.4 / 37.9° | 21.4 / 38.8° | 25.1 / 37.4° |
| chin, loft verdict | PASS | WARN (one fan triangle turned over) | WARN (the same) | PASS |
| chin, marching sweep | REFUSE (SealBreached) | REFUSE (SealBreached) | WARN | WARN |
| eye, axis off the normal | 5.2° | 0.2° | 0° | 0° |
| eye, loft, thin end ÷ thick end of each half | 0.73 / 0.79 | 0.91 / 0.86 | 0.92 / 0.87 | 0.89 / 0.86 |

- **Chin's steeper loft face: yes.** Pinned, the face is the traced line's to within half a degree.
- **Eye's wedge: yes.** Pinned, the halves are as even as the traced line's.
- **Chin's marching-sweep refusal: no.** It is refused on the traced line's axis too. It passes
  (with a warning) on the line's own normal, which neither line was given.

## What was tried

The chooser, in the order tried:

| form | what it does | what it did | kept |
|---|---|---|---|
| 1 | margins only: a direction has to give back a degree less bearing than the normal, or take 2 mm more of the line off the slope limit, to be taken instead of it | chin and larynx_small stay on the normal. Scalp and eye still move: a stretch at the limit is all steep or not steep at all, and no fixed number of millimetres is the size of that | no |
| 2 | 1, with a stretch within 5 degrees of the limit counted in part, and the margin on steep length the larger of 2 mm and a share of the line | scalp steady at a share of a tenth; at a twentieth it still tilted 0.9 degrees, and larynx_large's two lines were given directions 1.6 degrees apart | part |
| 3 | 2, with the line smoothed over 3 mm before it is looked at, so that a crossing or a step one sample long is not seen at all | larynx_large steady. Three of round 1's own tests failed: a line that really does cross itself, or step back, over a few millimetres was smoothed out of doing so and left on its normal | no |
| 4 | 3 over 1 mm, both the smoothed line and the line as it is scored from every direction; crossings decide only when some direction has none; and once the normal is left for that, a direction the line as it is does not cross from either is preferred | every round 1 test passes as written but one, which asked for zero steps backwards and now asks for less bearing given back than the normal by more than the margin. All eight bodies on their normal for both lines | **yes** |

The step backwards, in the order tried:

| form | what it does | what it did | kept |
|---|---|---|---|
| a | nothing: the chooser alone | chin's loft warns on the normal (below) | no |
| b | the sample that is behind is slid forward along the line until it is level with the one before | chin's loft passes on the normal. But the slid sample ends 0.6 to 0.7 mm from the next (the line gains bearing slowly where it climbs), 0.19 mm off the body where putting it back on lost the bearing again, and 2.5 mm from where it was traced; three of the fairing's own tests said so | no |
| c | the two samples of the step moved apart along the line by the same distance - half as far each - found with each candidate already put back on the body; the three samples either side spaced evenly along the line they draw | on the body, no step short. One sample beside the step moved 1.1 mm for no reason but that the steps there were uneven before, and one test still failed (2.5 mm from the trace, by the sample's own number) | no |
| d | c, with the samples either side each giving up room in proportion to what their step has over the shortest a step may be | on the body, no step short, nothing moved that had no room to give. What it does to chin's line is under "Chin's turned-over fan triangle" below; what it did to one test is under Tests | **yes** |

## What it does now

`Choose` still looks over the same cone and still eliminates in the same order. What changed is
what "better" has to mean before the normal is left, and every margin is an option on
`PartingAxisOptions` with its reason beside it:

| | before | now |
|---|---|---|
| what is looked at | the line's samples | the line smoothed over `SmoothingMm` = 1 mm, with the line as it is kept beside it |
| footprint crossings | fewest wins | decide only when some direction has none on the smoothed line; then, if the normal is not among those, directions the line as it is does not cross from are preferred |
| doubling back (loft) | none at all if any direction has none, else least to 0.01° | within `BackwardToleranceDeg` = 1° of the least, or `BackwardToleranceShare` = 5% of it, whichever is more |
| length past 45° | least to 2 mm, a stretch counted whole or not | within `SteepToleranceMm` = 2 mm or `SteepToleranceShare` = a tenth of the line, whichever is more; a stretch within `SteepBandDeg` = 5° of the limit counted in part |
| among what is left | nearest the normal | the same (`TieBreak` = `NearestFittedNormal`); `SquarestToMould` is there to be asked for and is not |

A degree of bearing is less than one step between two samples (two to three degrees at the
distance these lines run from their centres). A tenth of the line is a judgment. At a
twentieth scalp, whose line runs at the slope limit for a long way, still tilted 0.9 degrees, and
larynx_large's two lines were given directions 1.6 degrees apart; at a tenth neither happens.
Shares between the two were not tried.

The step backwards is taken out of the line and not looked away from. `BackwardStepMm` closes a
step shorter than that, seen along the outer loop's own normal: its two samples are moved apart
along the line, the first back and the second on, until the second is level with the first; the
three samples either side give up room; each is put back on the body. A step that is one of a
run, or longer than asked, is the shape of the line and is left - larynx_large's horseshoe runs
backwards for much of a turn and that is left (one step of a hundredth of a millimetre, on its
own elsewhere on the loop, is closed).

## The same question, after

The traced line and the faired one of each body, and the direction chosen for each. "Before" is
round 1's chooser on the same two lines (attempts l-01 and l-06); "now" is `PartingAxisStudy`, and
is held by `PartingAxisStabilityFeatureTests` on all eight for both a loft and a height field:

| body | the two lines' normals apart | the two directions apart, before | the two directions apart, now | each direction off its own normal, now |
|---|---|---|---|---|
| chin | 0.12° | 5.1° | 0.12° | 0° / 0° |
| ear | 0.16° | 0.2° | 0.16° | 0° / 0° |
| eye | 0.16° | 4.6° | 0.16° | 0° / 0° |
| larynx_large | 0.13° | 19.5° | 0.13° | 0° / 0° |
| larynx_small | 0.07° | 9.7° | 0.07° | 0° / 0° |
| nose | 0.07° | 0.1° | 0.07° | 0° / 0° |
| scalp | 0.01° | 1.4° | 0.01° | 0° / 0° |
| test bolus standard | 0.01° | 0° | 0.01° | 0° / 0° |

On these eight bodies no direction in the cone is better than the line's own normal by the stated
margins, so every one of them is pulled along its normal, and the direction moves exactly as far
as the normal does. That is a statement about these bodies and not about the chooser: its tests
build lines that do double back, cross themselves and climb, and for those it still leaves the
normal (`PartingAxisFitTests`).

## Gates

Moulds as saved, l-06 → l-07. A row is here if anything in it moved; the folder's
`scorecard-delta.md` has every cell. Verdict counts are l-06's: loft 7 of 8, height field 8 of 8,
marching sweep 4 of 8, solid bisector 3 of 8.

| body | surface | verdict | pull off the normal ° | pull off square to the mould ° | face slope, median / p90 ° | % of face past 45° | thin end ÷ thick end, each half | thinnest end in walls, each half | lip under 45° mm, each half | turned over mm² / doubled over mm² / overlap when pulled mm³ | body held past 10° % |
|---|---|---|---|---|---|---|---|---|---|---|---|
| chin | loft | PASS | 13.0 → 0.0 | 35.3 → 26.2 | 28.1 / 38.8 → 21.3 / 38.9 | 4.9 → 7.0 | 0.00 / 0.00 | 0.00 / 0.00 | 111 / 36 → 113 / 48 | 0.0 / 0.0 / 0.0 | 4.9 → 5.1 |
| chin | height field | PASS | 0.0 | 26.2 | 23.5 / 43.3 → 23.4 / 43.1 | 8.4 | 0.00 / 0.00 | 0.00 / 0.00 | 139 / 74 | 0.0 / 0.0 / 0.0 | 5.3 |
| chin | marching sweep | REFUSE (SealBreached) → WARN | 13.0 → 0.0 | - | 62.7 / 78.3 → 59.5 / 73.6 | 93.7 → 94.3 | - | - | - | 16.6 / 2.5 / 3.6 → 49.2 / 3.2 / 11.6 | 5.4 → 5.5 |
| eye | loft | PASS | 4.7 → 0.0 | 4.7 → 0.3 | 14.3 / 31.7 → 13.8 / 28.5 | 2.1 → 2.0 | 0.75 / 0.79 → 0.92 / 0.87 | 0.35 / 0.00 → 0.00 / 0.00 | 10 / 11 → 14 / 9 | 0.0 / 0.0 / 0.0 | 3.4 → 4.0 |
| eye | marching sweep | PASS | 4.7 → 0.0 | - | 27.6 / 67.8 → 25.8 / 70.8 | 23.0 | - | - | - | 0.0 / 0.0 / 0.0 | 3.9 → 4.4 |
| larynx_large | loft | REFUSE (SealBreached) → REFUSE (CutterCrossesItself) | 19.8 → 0.0 | 2.9 → 21.8 | 40.6 / 82.3 → 36.2 / 76.5 | 46.7 → 41.1 | 0.99 / - → 0.25 / 0.21 | 7.20 / 0.00 → 0.00 / 0.00 | 401 / 0 → 193 / 141 | 8063.6 / 8215.0 / 1652.0 → 2337.7 / 968.2 / 2675.1 | 45.7 → 9.2 |
| larynx_large | marching sweep | REFUSE (SealBreached) | 19.8 → 0.0 | - | 60.0 / 82.9 → 64.4 / 82.7 | 75.3 → 74.8 | - | - | - | 1777.0 / 368.0 / - → 1864.0 / 433.5 / - | - |
| larynx_small | loft | PASS | 10.1 → 0.0 | 0.2 → 3.9 | 26.3 / 46.8 → 29.4 / 50.4 | 11.2 → 18.0 | 0.82 / 0.94 → 0.74 / 0.88 | 0.00 / 0.00 | 0 / 31 → 0 / 47 | 0.0 / 0.0 / 0.0 | 2.8 → 2.2 |
| larynx_small | marching sweep | REFUSE (SealBreached) | 10.1 → 0.0 | - | 40.8 / 72.2 → 42.2 / 77.2 | 45.5 → 47.9 | - | - | - | 455.3 / 69.0 / 490.2 → 366.5 / 53.0 / 326.8 | 5.3 → 4.3 |
| scalp | loft | PASS | 10.3 → 0.0 | 14.3 → 4.0 | 31.6 / 42.3 → 28.3 / 44.5 | 1.4 → 9.6 | 0.66 / 0.52 → 0.74 / 0.62 | 0.00 / 0.68 → 0.00 / 0.71 | 0 / 0 | 0.0 / 0.0 / 0.0 | 2.6 → 2.4 |
| scalp | marching sweep | PASS | 10.3 → 0.0 | - | 67.9 / 76.3 → 68.6 / 76.5 | 88.3 → 85.7 | - | - | - | 0.0 / 0.0 / 0.0 | 2.7 → 2.6 |

- **No verdict is worse and one is better.** Chin's marching sweep was refused and now splits with
  a warning, as the pinning above found it would on the normal. larynx_large's loft is refused as
  before, for another reason (the cutter crosses itself, where before the seal was breached
  first).
- **The height field does not move.** It is built on the line's plane and not on this axis, so
  seven bodies' rows are the same to the last figure. Chin's moved by the closed step alone:
  ripple p99 28.3 → 29.0°, steepest facet 72.3 → 74.8°, furthest off the line 1.76 → 1.82 mm.
- **The loft is better where round 1's tilt was an accident of one sample, and worse where the
  tilt happened to help.**
  - Better: chin's face is flatter in the middle (median 28.1 → 21.3°) and its pull leans less
    against the block (35.3 → 26.2°); eye's halves are even again (thin end ÷ thick end 0.75 / 0.79
    → 0.92 / 0.87, p90 slope 31.7 → 28.5°); scalp leans 4.0° instead of 14.3° and its halves are
    more even (0.66 / 0.52 → 0.74 / 0.62).
  - **Worse: more of the loft's face is past 45°** on scalp (1.4 → 9.6%), larynx_small
    (11.2 → 18.0%) and chin (4.9 → 7.0%). larynx_small's halves are less even (0.82 / 0.94 →
    0.74 / 0.88). Eye's upper half ran out to 0.35 of the 2 mm wall at its thin end and now runs
    out to nothing. Chin's lower half has 48 mm of lip under 45° where it had 36, and the loft's
    cut leaves more of chin under a millimetre thick (1515 → 1850 mm² over the two halves, of a
    mould 2 mm thick everywhere). Eye's body is held a little more by its halves (3.4 → 4.0% of
    its skin past 10 degrees, 158 → 190 mm²) and chin's a little (4.9 → 5.1%); larynx_small's and
    scalp's are held a little less (2.8 → 2.2%, 2.6 → 2.4%).

  The tilts round 1 took for one sample also took line off the slope limit: seen along the pull,
  scalp's line had 18 mm past 45° and has 77; larynx_small's 74 and 95; chin's 11 and 17. The new
  chooser weighs exactly that and stays: by the count it uses (a stretch within 5 degrees of the limit counted in part), the best direction in the cone saves at most 28 mm of scalp's 500 mm line (5.6%), 13 mm of larynx_small's 489 (2.6%) and 6 mm of chin's 291 (1.9%), against a margin of a tenth of the line. Scalp is the nearest any body comes to the margin, at about half of it.

  That band is also why scalp's saving looks small. Counted whole or not at all, as round 1 counted, the best direction takes 59 mm of scalp's line off the limit (11.8%), which is over a tenth. The band is what makes the count the same from one direction to the next; it also halves what a real stretch at the limit is seen to be worth. Whether scalp's loft should lean 10 degrees for a flatter face is the judgment in `SteepToleranceShare` and `SteepBandDeg`, and the table above is what it costs to say no.

On moulds rebuilt at 15 mm + 1.5% the verdicts are again l-06's and the same costs and gains
show; the table is in the other folder's notes. One thing there is new and is behind a refusal:
larynx_small's loft is refused for slivers before and after, and under that refusal its first
half now has three self-intersections where it had none.

## Chin's turned-over fan triangle

Seen along its own normal, chin's faired line has one step backwards: sample 42 is a third of a
millimetre of bearing behind sample 41, where the line drops ten millimetres in five samples. A
loft fans out from the line by bearing, so one fan triangle is turned over there and `Apply`
answers with a warning.

Round 1's chooser kept chin's loft passing by leaving the normal for the nearest direction from
which that step ran forwards, 8 to 13 degrees away. That is the hunt that moved the axis. The new
chooser does not leave the normal for a third of a millimetre, so on its own it would have traded
chin's PASS for a WARN. It was measured, not assumed (chin, loft, moulds as saved):

| | pull off the normal | steps backwards seen along the pull | turned over / doubled over mm² | overlap when pulled mm³ | verdict |
|---|---|---|---|---|---|
| round 1's chooser (l-06) | 13.0° | 0 | 0 / 0 | 0 | PASS |
| the new chooser, the step left in the line | 0° | 1 (0.50° of bearing) | 7.7 / 1.3 | 0.14 | **WARN** (`Split.FlangeDoublesBack`) |
| the new chooser, the step closed (this attempt) | 0° | 0 | 0 / 0 | 0 | PASS |

So the step is taken out where it is made, in the line: `BackwardStepMm` moves the two samples
of the step apart along the line until the second is level with the first. On chin that is the
one step. Six samples move, the two of the step by 1.26 and 1.35 mm and the two either side of each by 1.17, 0.55 and 0.80, 0.37 mm; none ends more than 0.46 mm from the line as it was drawn before. The step between the two is then 4.1 mm long where the spacing is 1.9 mm, because where a line drops down the side of the body it gains bearing slowly and has to be followed a long way to gain a third of a millimetre of it. (The trace's own steps at the same place are 3.2 and 3.5 mm.) The middle of that long step is 0.11 mm from the line as it was.

What that costs the line, chin only (every other loop is the same to the last figure, but for one
step of a hundredth of a millimetre on larynx_large's large rim):

| chin, loop 0 | l-06 | l-07 |
|---|---|---|
| sharpest steer | 16.7° | 24.2° |
| steer RMS | 5.0° | 5.3° |
| turn RMS | 13.3° | 13.4° |
| zigzag per 100 mm | 116° | 122° |
| sharp turns | 11 | 10 |
| wobble RMS | 0.236 mm | 0.237 mm |
| points outside the wall | 0 | 0 |

The sharpest steer on chin is now at the closed step, and is sharper than l-02's (20.1°).

What this does not cover, so that it is not found later as a surprise:

- **A line that is not faired.** The record's default is no fairing, and closing is part of
  fairing. The traced line on the new chooser was run: chin's loft and larynx_small's both **warn** (`Split.FlangeDoublesBack`, 7.3 and 7.9 mm² turned over), where on round 1's chooser both passed (attempt l-01, 8.1 and 5.6 degrees off the normal). The view always fairs, and the pull source that uses the chooser has not been released, so no saved project replays into this; a caller that asks for a loft on an unfaired line would meet it.
- **A body the chooser does leave its normal on.** The step is looked for along the outer loop's
  own normal, which is where the pull is on all eight bodies. Where another direction is better by
  the margin and is taken, a step backwards of up to the margin (a degree of bearing) can be left
  seen from there, and a loft would warn (not refuse). None of the eight is such a body.
- **A run of steps backwards** is left alone, as the shape of the line. larynx_large's horseshoe
  runs backwards for 149 of its 473 steps seen along its normal; its loft is refused, as it was.

## Ties broken toward square to the mould (reported, not switched on)

`PartingAxisOptions.TieBreak = SquarestToMould` takes, from the directions that are no worse than
the normal by the margins above, the one most nearly square to the mould's own axis (world Z)
instead of the one nearest the normal. It is an option with a test. Nothing asks for it.

To see what it would give, the scorecard's mesh recipe was pointed at it in a scratch build, with
the height field put on the same direction (`FABOLUS_HEIGHTFIELD_AXIS=loft`). That function body
is another track's, so the hook is not in this branch; the two sheets it made are in the other
folder. Chin and larynx_large, the two bodies whose halves run thin. On both, every direction in
the cone is no worse than the normal, so the pull goes as far toward square as the cone lets it:
20 degrees. "Before" is this attempt, on the normal.

| body | wall | surface | verdict | pull off square to the mould | thin end of each half, mm (in walls) | thin end ÷ thick end | face past 45° | p90 slope | body held past 10° |
|---|---|---|---|---|---|---|---|---|---|
| chin | 2 mm, saved | loft | PASS → **WARN** | 26.2 → 6.6° | 0 / 0 → 0 / 0 | 0.00 / 0.00 → 0.04 / 0.00 | 7.0 → 10.6% | 38.9 → 46.3° | 5.1 → 5.0% |
| chin | 2 mm, saved | height field | PASS | 26.2 → 6.6° | 0 / 0 → 0 / 0 | 0.00 / 0.00 → 0.02 / 0.06 | 8.4 → 14.1% | 43.1 → 49.1° | 5.3 → 5.2% |
| chin | 16.4 mm | loft | PASS → **WARN** | 26.2 → 6.6° | 3.1 / 0 (0.19 / 0) → 13.3 / 0 (0.81 / 0) | 0.08 / 0.01 → 0.29 / 0.19 | 4.6 → 10.8% | 32.2 → 46.7° | 5.0 → 4.7% |
| chin | 16.4 mm | height field | PASS | 26.2 → 6.6° | 0.1 / 0 (0.01 / 0) → **12.4 / 7.9 (0.76 / 0.48)** | 0.02 / 0.12 → 0.32 / 0.37 | 2.1 → 5.3% | 30.2 → 34.4° | 5.3 → 5.2% |
| larynx_large | 2 mm, saved | loft | REFUSE → REFUSE | 21.8 → 1.9° | - | - | 41.1 → 47.2% | 76.5 → 84.5° | - |
| larynx_large | 2 mm, saved | height field | PASS | 21.8 → 1.9° | 0 / 0 → 0 / 0 | 0.28 / 0.23 → 0.65 / 0.43 | 32.9 → 19.0% | 67.8 → 56.2° | 7.2 → 6.2% |
| larynx_large | 18.4 mm | loft | REFUSE → REFUSE | 21.8 → 1.9° | - | - | 35.3 → 47.8% | 75.7 → 84.3° | - |
| larynx_large | 18.4 mm | height field | REFUSE (Specks) both | 21.8 → 1.9° | 2.1 / 1.4 (0.11 / 0.07) → **18.2 / 14.2 (0.99 / 0.77)** | 0.28 / 0.26 → 0.72 / 0.62 | 17.0 → 11.1% | 57.0 → 46.2° | 7.2 → 6.3% |

- **How much of the lean does the body force? Of the 20 degrees the cone allows, none, by these
  measures.** Pulled 20 degrees nearer square, the body is held no more (chin 5.3 → 5.2% of its
  skin past 10 degrees, larynx_large 7.2 → 6.3%), and on larynx_large the face is flatter as well.
  The lean is the fit's choice: the line's best-fit plane leans in the block and the pull was set
  square to that plane, which nothing about undercut asks for.
- **What it buys, on a wall thick enough to have a thin end:** each half of a height field ends
  half to a whole wall thick where it ended at nothing. On the sheets the halves stop being
  wedges: chin's upper half stands against its wall as a block.
- **What it costs:** on chin more of the face is past 45° (2.1 → 5.3% on the thick wall, 8.4 →
  14.1% as saved) and its steepest tenth is 4 to 6 degrees steeper, because the line climbs more
  seen from there. And a **loft** on that direction warns on chin (25 mm² of flange turned over as
  saved, 104 mm² on the thick wall): its line steps backwards seen from 20 degrees off its normal.
  A loft wants the normal; a height field does not need it.
- On the 2 mm wall the thin end is nothing either way. There is no wall there to be thick.
- Chin still leans 6.6 degrees because the cone ends at 20.

Not switched on, as asked. Before it is: the height field's direction is set in another track's
file, so that is where it would be asked for; it has been run on two bodies; and whether the
pull should stop at the edge of a 20 degree cone, or go to the mould's own axis where that is no
worse, is a choice this did not look at.

## Tests

- `PartingAxisFitTests`: round 1's cases as they were written, but one. That one built a line with
  a stretch running backwards and asked for a direction with no step backwards at all; it now
  builds the stretch longer than the margin and asks that the direction chosen gives back less
  bearing than the normal does. New cases: a step back of one sample stays on the normal; two
  lines a fifth of a millimetre apart are given directions within a degree; the square tie-break.
- `PartingAxisStabilityFeatureTests` (new): on each of the eight bodies the traced line and the
  faired one are given directions within a degree of each other, for a loft and for a height
  field; and the line the view asks for never steps backwards round its own normal (seven bodies:
  larynx_large's horseshoe does, for much of a turn, and is left).
- `PartingLineFairingTests`: a step backwards is closed by moving its two samples apart along the
  line and nothing further off moves; closing leaves no step short; a step longer than asked is
  left; with nothing asked for nothing is closed.
- `PartingLineFairingFeatureTests` fair the way the view does, closing included: on the body,
  inside the wall and no step short, on all eight.

  **One of them was restated, and this is the place to disagree with it.**
  `AFairedLine_StaysByTheTrace` held every faired sample within 2 mm of the traced sample *of the
  same number* (chin, ear, test bolus standard). Fairing alone still does, on all three, and the test still asks it of fairing alone. On chin it does so by a hair: sample 44 is 1.99 mm from traced sample 44, having been slid 1.8 mm along the line where the trace jumps 3.5 mm in one step. With the step closed, sample 42 is 2.5 mm from traced sample 42: fairing had already moved it 1.5 mm and closing slides it 1.35 mm further along. It is 1.0 mm from the traced *line*. So for the view's line the test now measures each sample to the traced line and not to the sample of the same number, with the same two bounds (0.25 mm on average, 2 mm at most). A sample moved along the line is further from where it was traced and no further from the trace; the test is about the line being somewhere else on the rim, and by-number distance cannot tell the two apart. The bound was not moved.
- `PartingSplitFairingRecipeTests` (WPF): the view asks for the default fairing with steps under
  a millimetre closed, and the record's default closes none.

Both regular suites on this code, with no diagnostics switched on: Core 484 passed, 0 failed, 92 skipped of 576; WPF 273 passed, 0 failed, 9 skipped of 282.

## Pictures

Looked at, in this folder against the same file in `l-06-the-wall-where-the-point-is`:
`chin-flange.jpg`, `chin-halves.jpg`, `scalp-halves.jpg`, `larynx_small-halves.jpg`; and the
close-up below, from `PartingLineNoiseStudy.ACloserLook` with the view's fairing.

![chin at the closed step](closeup-chin-closed-step.jpg)

- **The closed step, close up.** Orange is the trace, yellow the faired line before the step is
  closed, blue the line with it closed; olive, the creases of the wall. The line drops down the
  side of a spur here. The blue line lies on the yellow one: the samples were moved along the line they already drew,
  and the path is the same path. Yellow shows beside blue only in the second and third tiles,
  down the drop itself, by the width of the drawn line.
- **chin-flange.jpg** - the loft's row has no patch against the pull and its last tile reads
  0 mm³ fouling when pulled. The marching sweep's row now ends in two halves (it was refused);
  the patches against the pull are at the two lower corners, and it fouls by 11.6 mm³.
- **chin-halves.jpg** - the loft's halves are drawn along the same pull as the height field's now
  and look like them. Both run out to nothing at one end on this wall, as before.
- **scalp-halves.jpg** - the loft, seen along the normal, is the height field's twin; the thin
  strip along the lip is where it was.
- **larynx_small-halves.jpg** - the loft's lower half has the hole it had on this 2 mm wall. More
  of its lip is marked under 45° (47 mm where 31 was).

The sheets for the thicker wall, where a half has an end to be thick or thin, are in the other
folder.

## Kept

Yes, both parts: the chooser, and the step closed in the view's line.

What it gives: the pull for a loft and a marching sweep moves as far as the line's own plane
does when the line moves, on all eight bodies, and that is held by a test. No verdict is worse on
either wall; chin's marching sweep is better; chin's loft still passes, because the step that
would have made it warn is closed and not because it is looked at from elsewhere.

What it costs, said once more so that it is not read past: on the saved moulds more of the
*loft's* face is past 45° on scalp, larynx_small and chin, because round 1's tilts happened to
help there; eye's body is held a little more by a loft's halves; chin's line has one sharper
steer; and on the thicker wall larynx_small's refused loft is worse under its refusal. The height field, which is the surface that passes all eight,
is not built on this direction and does not move.

Left open:

- **A tenth of the line** as the margin on steep length is a judgment made on scalp. It is an
  option (`SteepToleranceShare`); a smaller share gives scalp back some of its flatter face and
  some of the unsteadiness.
- **The tie-break toward square** is there and is off. On the two bodies whose halves run thin it
  is the difference between a wedge and a block on a height field (above), and it costs a loft
  its PASS on chin.
- **A line that is not faired** warns on a loft on chin and larynx_small under the new chooser.
  The view always fairs; a caller that does not would meet it.
