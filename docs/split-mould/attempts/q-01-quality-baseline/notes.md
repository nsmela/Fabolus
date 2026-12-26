# q-01: quality baseline, on the moulds as the fixtures hold them (wall 2, base 2, top 2 mm)

## Idea

Attempt 10 passes its gates on fifteen of sixteen splits, and the moulds it makes were judged not good
enough to cast in: the parting line or the split is noisy, it curves, or it is thin. No gate measures
any of that. This attempt changes no product code. It gives the scorecard the measures and the pictures
that show those faults, and records where attempt 10's recipe stands on them.

Every fixture holds a mould built with a wall, base and top of 2 mm, the least the app allows (its
default is a 2.5 mm wall on a 5 mm base). The thinness that was objected to is first of all that wall.
This attempt scores the moulds as saved; q-02 scores the same bodies in moulds built again at 5 mm, and
says what the wall does and does not account for.

## What changed

Diagnostics only, under `tests/Fabolus.Core.Tests/Diagnostics/` and `docs/split-mould/tools/`.

- `PartingScorecardQuality.cs`: the measures, on the finished halves of the loft and the height field.
  Definitions are printed in `scorecard.md` under Quality; in short:
  - **land**: from each millimetre of the traced line, across the mating face to the mould's outer wall.
    Least, tenth percentile, median. This is the mould's wall as the split sees it.
  - **line noise**: the traced line against itself low-passed over about 10 mm (wobble RMS / p95 / max),
    turns sharper than 20 degrees per 100 mm, turning undone within 10 mm (zigzag).
  - **line as cut**: the same for the edge where mating face meets cavity, how far that edge is from
    the traced line, and the angle of the half's lip along it.
  - **roughness**: each sample of mating face against a smooth surface fitted to its neighbours within
    3.75 mm (RMS, p99, max, roughest 2 mm patch).
  - **thin parts**: an inward ray from every sample; under 1 mm and under 2 mm, split into what the
    uncut mould already had and what the cut made, and the latter by what it is thin against (cavity,
    outer wall, channel, more mating face).
  - **curving**: how far the line lies from its best plane, and how far the face goes beyond that.
- `PartingScorecardHalves.cs`: `<body>-halves` (each half alone from its mating side, raking light,
  line and thin parts drawn on) and `<body>-halves-detail` (roughness map and close-ups of each half's
  worst places).
- `PartingScorecardReportQuality.cs`: the Quality section, the verdict table after the gates, the
  quality rows of `scorecard-delta.md`.
- `PartingScorecardWall.cs`: `FABOLUS_SCORECARD_WALL="<wall>,<base>"` rebuilds each mould at another
  wall (q-02, q-03). Unset here.
- `rewrite-summary.sh`: writes `scorecard.md` again from the body files, for when only the report changed.

The existing sections are the same as attempt 10's line for line (Gates: 0 of 520 cells differ; only
Timing differs, being a clock). The eight bodies took 16 min 32 s with two other tracks' runs and
builds sharing the machine; an earlier trial of the same measures took 12 min 30 s. The measures
themselves take 18 s of that over the eight bodies (the table of costs is under Quality); drawing the
two new sheets a body is not timed separately.

## The bodies

| body | mould wall / base / top mm | line length mm | wobble RMS mm | sharp turns per 100 mm | zigzag ° per 100 mm | line off flat RMS mm | mould alone: under 1 mm / under 2 mm, mm² |
|---|---|---|---|---|---|---|---|
| chin | 2 / 2 / 2 | 292 | 0.247 | 5.1 | 151 | 8.7 | 4 / 820 |
| ear | 2 / 2 / 2 | 260 | 0.254 | 6.5 | 310 | 1.8 | 0 / 585 |
| eye | 2 / 2 / 2 | 175 | 0.302 | 7.4 | 196 | 3.6 | 142 / 639 |
| larynx_large | 2 / 2 / 2 | 972 | 0.303 | 7.7 | 289 | 21.4 | 0 / 345 |
| larynx_small | 2 / 2 / 2 | 499 | 0.318 | 10.2 | 338 | 12.2 | 1 / 392 |
| nose | 2 / 2 / 2 | 170 | 0.247 | 7.1 | 171 | 4.1 | 18 / 715 |
| scalp | 2 / 2 / 2 | 500 | 0.116 | 0.8 | 41 | 17.1 | 1 / 2616 |
| test_bolus_standard | 2 / 2 / 2 | 414 | 0.184 | 4.1 | 212 | 3.8 | 0 / 940 |

The line is the same for both parting meshes. The split:

| body | sweep | land p10 / median mm | % of line with land under 2 mm | under 1 mm made by the cut mm² (against cavity / outer wall / channel / mating face) | largest thin patch mm² (median mm) | lip under 30° % of edge | face p99 / roughest patch mm | as cut: wobble RMS mm / off traced max mm | overshoot mm | face − line off flat RMS mm |
|---|---|---|---|---|---|---|---|---|---|---|
| chin | Loft | 2.8 / 4.9 | 1 | 1590 (696 / 895 / 0 / 0) | 644 (0.49) | 16 | 0.10 / 0.17 | 0.27 / 2.9 | 0.0 | -1.6 |
| chin | Field | 3.4 / 5.7 | 0 | 2082 (635 / 1448 / 0 / 0) | 808 (0.40) | 24 | 0.15 / 0.17 | 0.26 / 2.1 | 1.7 | -0.6 |
| ear | Loft | 2.1 / 4.4 | 7 | 89 (4 / 85 / 0 / 0) | 78 (0.48) | 0 | 0.09 / 0.11 | 0.27 / 0.5 | 0.1 | 0.2 |
| ear | Field | 2.2 / 4.4 | 6 | 93 (1 / 92 / 0 / 0) | 85 (0.37) | 0 | 0.10 / 0.16 | 0.27 / 0.5 | 0.5 | 0.1 |
| eye | Loft | 2.4 / 5.3 | 5 | 216 (89 / 122 / 5 / 0) | 64 (0.50) | 5 | 0.11 / 0.10 | 0.35 / 2.4 | 0.1 | -0.1 |
| eye | Field | 2.4 / 5.5 | 5 | 243 (57 / 123 / 62 / 0) | 65 (0.66) | 3 | 0.13 / 0.16 | 0.32 / 1.3 | 0.0 | -0.6 |
| larynx_large | Loft | not measured: one piece | - | - | - | - | - | - | - | - |
| larynx_large | Field | 3.1 / 9.2 | 0 | 1814 (793 / 894 / 118 / 8) | 578 (0.36) | 4 | 0.17 / 0.32 | 0.33 / 6.5 | 0.9 | 1.7 |
| larynx_small | Loft | 3.1 / 9.0 | 0 | 412 (160 / 225 / 28 / 0) | 153 (0.50) | 2 | 0.14 / 0.21 | 0.30 / 6.9 | 0.0 | -1.8 |
| larynx_small | Field | 3.0 / 7.8 | 0 | 392 (249 / 131 / 12 / 0) | 120 (0.36) | 5 | 0.17 / 0.28 | 0.30 / 2.9 | 1.7 | -1.6 |
| nose | Loft | 1.9 / 2.5 | 24 | 20 (0 / 20 / 0 / 0) | 11 (0.48) | 0 | 0.07 / 0.05 | 0.23 / 0.3 | 0.1 | -0.9 |
| nose | Field | 2.0 / 2.6 | 8 | 45 (2 / 43 / 0 / 0) | 14 (0.65) | 0 | 0.11 / 0.15 | 0.24 / 0.6 | 0.0 | -1.1 |
| scalp | Loft | 2.9 / 6.4 | 0 | 1407 (1142 / 264 / 0 / 0) | 708 (0.22) | 25 | 0.03 / 0.11 | 0.16 / 2.4 | 0.1 | -4.2 |
| scalp | Field | 2.8 / 6.5 | 0 | 749 (552 / 197 / 0 / 0) | 444 (0.18) | 1 | 0.12 / 0.15 | 0.13 / 1.3 | 1.3 | -4.3 |
| test_bolus_standard | Loft | 3.1 / 9.1 | 1 | 93 (8 / 84 / 1 / 0) | 32 (0.51) | 0 | 0.03 / 0.03 | 0.16 / 0.2 | 0.1 | -0.8 |
| test_bolus_standard | Field | 3.2 / 9.1 | 1 | 75 (9 / 65 / 0 / 0) | 47 (0.42) | 1 | 0.04 / 0.10 | 0.16 / 0.4 | 0.2 | -1.2 |

Land and lip are the worse of the two halves; thin areas are the two halves added.

Verdict words, under the thresholds proposed below (`scorecard.md`, Quality verdict):

| body | Loft | Height field |
|---|---|---|
| chin | narrow land, noisy line, sharp lip, rough, thin flap, curved line | narrow land, noisy line, sharp lip, rough, thin flap, curved line |
| ear | narrow land, noisy line, thin flap | narrow land, noisy line, rough, thin flap |
| eye | narrow land, noisy line, rough, thin flap | narrow land, noisy line, rough, thin flap |
| larynx_large | not measured (one piece) | narrow land, noisy line, off the line, rough, thin flap, curved line, curved face |
| larynx_small | narrow land, noisy line, off the line, rough, thin flap, curved line | narrow land, noisy line, rough, thin flap, curved line |
| nose | narrow land, noisy line | narrow land, noisy line, rough, thin flap |
| scalp | narrow land, sharp lip, thin flap, curved line | narrow land, rough, thin flap, curved line |
| test_bolus_standard | narrow land, thin flap | narrow land, thin flap |

No split is clean. The gates beside them say PASS for all but the loft on larynx_large.

## What the pictures show, body by body, and the number that shows it

Open `<body>-halves.jpg` first; `<body>-halves-detail.jpg` has the close-ups the boxes point at.

- **chin.** The ribbon of mating face round the cavity is tinted on both halves of both meshes, most of
  it red: there is almost no land that is a millimetre thick. Under 1 mm made by the cut: 744 + 846 mm²
  (loft), 954 + 1129 (field). On the upper half it is thin against the outer wall (660 and 816 mm²), on
  the lower half against the cavity as well (612 and 497 mm²; the lip is under 30° along 16 and 24% of
  the cavity edge). The line climbs 34 mm along the axis and lies 8.7 mm RMS from flat, so the split is
  a bowl, and its lower end has two tight corners the cut rounds off (edge as cut 2.9 mm from the line).
- **scalp.** Upper half: a red rim all the way round the cavity. That is a feather lip: 1143 mm² under
  1 mm against the cavity on the loft (one patch of 708 mm², median thickness 0.22 mm; lip under 30°
  along 25% of the edge), 552 mm² on the field. The lower half is clean, which is the other side of the
  same thing: nine tenths of its lip is 93° or more. The traced line is the cleanest of the eight (wobble 0.12 mm,
  0.8 sharp turns per 100 mm). The field's lower half has a row of small teeth along the whole line
  that the loft has not: p99 0.12 against 0.03. The line lies 17 mm RMS from flat (68 mm of climb) and
  the faces arch with it.
- **larynx_large.** The loft's tiles are empty: its cut leaves the mould in one piece (the gate that
  fails in attempt 10). The field: a ragged edge on every stretch of line, a knot of line where the
  traced line runs up a narrow fin and back (the roughest patch, 0.32 mm RMS over 2 mm, and the edge as
  cut 6.5 mm from the traced line, both in that fin), a deep valley in the web between the two arms
  (the only face further from flat than its line, by 1.7 mm RMS), and a tinted rim round most of the
  outside (963 + 851 mm² under 1 mm).
- **larynx_small.** Loft, lower half: a hole right through the web that closes the body's own hole,
  with a thin ring round it (the largest patch, 153 mm², median 0.50 mm). The loft's face is a fan of
  long flat facets with creases between them, plain in the detail sheet's roughness map (p99 0.14 mm,
  roughest patch 0.21) and its edge at the inner loop is 6.9 mm from the traced line. The field's web
  is whole, and stepped like a staircase (p99 0.17, roughest patch 0.28). The line is the wobbliest of
  the eight (0.32 mm, 10.2 sharp turns per 100 mm).
- **eye.** A red wedge beside the line at the lower right of the upper half: a lip where the line turns
  a corner the cut does not follow (55 mm² at a median of 0.17 mm; edge as cut 2.4 mm from the line on
  the loft). Thin strips along the outer edge of the land on both halves. The mould alone is under 1 mm over
  142 mm², the only body where that is more than a trace. The field's face is visibly stepped.
- **ear.** Flat and clean faces; the fault is the line, a run of short straight pieces with steps
  between them (zigzag 310° per 100 mm, the second highest; 6.5 sharp turns per 100 mm) and a notch at
  the top. A thin strip along the top edge of the lower half (81 and 86 mm²). 9% of the line has no
  mating face within 3 mm of it, where a channel opens into the cavity on the line.
- **nose.** The narrowest land of the eight: a rim round the cavity barely wider than the line is
  thick in the picture (median 2.5 mm; under 2 mm along 24% of the line on the loft). Little else:
  thin strips at the mould's edge (20 and 45 mm²), a stepped field face (p99 0.11).
- **test_bolus_standard.** The cleanest: smooth faces (p99 0.03 and 0.04 mm), thin only in strips at
  the mould's top edge (93 and 75 mm²). The land is narrow at the two ends of the body and wide at its
  sides (p10 3.1, median 9.1 mm). The line has small wiggles (zigzag 212° per 100 mm) and the field
  puts a pimple on the face at each.

## The defects, ranked by how bad they look

Where each comes from is one of: the **mould** itself (before any split), the **line** (where it was
traced and how clean it is), the **surface** (the parting mesh built on the line), the **cut** (what
the boolean makes of the surface). q-02 repeats this in 5 mm moulds, which is the test of every entry
that names the mould.

1. **The mating face is a narrow rim.** Every body, every half: a tenth of the line has under 1.9 to
   3.4 mm of land, nose has 2.5 mm at the median. *Number:* land p10 and median, beside the wall the
   mould was built with. *From:* the mould. Its wall is 2 mm and the land is that wall.
2. **The flange is a skin: under a millimetre of mould behind the mating face.** Chin over the whole
   land (895 and 1448 mm² against the outer wall), larynx_large 894, scalp 264 and 197, larynx_small
   225 and 131, eye 122, and a strip at the top edge of every other body (20 to 92 mm²). *Number:*
   under 1 mm made by the cut, against the outer wall; red on the sheets. *From:* the mould and the
   surface together: the mating face comes out through a wall, base or top only 2 mm away from the
   cavity, and where it meets that wall at a slant the wedge between them is thin for as far as the
   wall is thick.
3. **A feather lip along the parting line.** Scalp's upper half all the way round (1143 mm², median
   0.22 mm, lip under 30° along a quarter of the edge), chin's lower half (612 and 497 mm²),
   larynx_large (793), larynx_small (160 and 249), eye (89 and 57). *Number:* under 1 mm made by the
   cut, against the cavity; lip angle, and the share of the edge under 30°. *From:* the line and the
   surface. The line sits where the body's skin leaves it at a shallow angle to the parting surface, so
   one half gets a square shoulder and the other a knife edge. A line further round the body, or a
   surface that leaves the line square to the skin, would not make it. A thicker mould cannot.
4. **larynx_large does not come apart on the loft, and on the height field its line has a knot.**
   *Number:* the gates (one piece); edge as cut 6.5 mm off the traced line; roughest patch 0.32 mm.
   *From:* the line. It runs up a fin a few millimetres wide and back down, and no surface can follow.
5. **A hole through the web on larynx_small (loft).** *Number:* largest thin patch 153 mm² at 0.50 mm,
   round a hole; edge 6.9 mm off the traced line. *From:* the surface: the loft's sheet across the
   body's hole lies too close to one side of it.
6. **A toothy parting line.** Every body but scalp: wobble 0.18 to 0.32 mm RMS against scalp's 0.12, 4
   to 10 sharp turns per 100 mm against 0.8, zigzag 150 to 340° per 100 mm against 41. Worst to look at
   on ear and the two larynxes. *Number:* traced line wobble, sharp turns, zigzag; the line as cut
   carries it (0.23 to 0.35 mm on the six worst). *From:* the line, as traced. Scalp shows the same tracer can
   give a clean one.
7. **The height field's staircase.** Every field face is stepped, and each step shows as a tooth where
   the face meets the cavity. *Number:* p99 0.10 to 0.17 mm on seven bodies (the loft on the same
   bodies: 0.03 to 0.14); on scalp 0.12 against the loft's 0.03. *From:* the surface: the field's grid.
8. **The loft's creases.** Long flat facets fanning out from the line with a crease between each pair.
   *Number:* p99 0.14 mm and roughest patch 0.21 on larynx_small, 0.11 on eye, 0.10 on chin; yellow
   spokes in the detail sheets' roughness maps. *From:* the surface: the loft's rings.
9. **Corners of the line the cut does not follow.** The edge as cut leaves the traced line by 2 to 3 mm
   at a tight corner on chin (2.9), eye (2.4) and scalp (2.4); on eye with a thin wedge beside it.
   *Number:* off the traced line, max. *From:* the surface and the cut, at a corner the line should
   not have had (so partly the line).
10. **The split curves.** The line lies 8.7 (chin), 12.2 (larynx_small), 17.1 (scalp) and 21.4 mm
    (larynx_large) RMS from any plane, against 1.8 to 4.1 mm on the other four, and the mating face
    is a bowl or a saddle to match. *Number:* line off flat RMS. The faces add nothing to it: face
    minus line is negative on every body but larynx_large (+1.7) and ear (+0.2), and no face overshoots
    its line's range by more than 1.7 mm. *From:* the line, which is to say the body: a line round a
    body shaped like a shell is not flat. It is ranked low because nothing here is broken, not because
    it does not show.
11. **Thin places the mould had before it was split.** Blue on the sheets: 345 to 2616 mm² under 2 mm,
    mostly the cavity's floor over a 2 mm base; under 1 mm only on eye (142 mm²) and nose (18).
    *Number:* the uncut mould's row under Thin parts. *From:* the mould.

Nothing seen on the sixteen sheets is without a number in this list. One thing a number shows that a
picture does not: on larynx_small's field, 32% of the line sits on a patch of mating face that never
reaches the outside (the web across the hole), which is right for that body and is reported as enclosed
rather than counted as land.

## Thresholds (proposals; no gate reads them)

| word | says | threshold |
|---|---|---|
| narrow land | a tenth of the line has less land than | 4 mm |
| noisy line | traced line wobble above, or sharp turns above | 0.20 mm RMS, 5 per 100 mm |
| off the line | edge as cut further from the traced line than | 3 mm |
| sharp lip | lip under 30° along more of a half's cavity edge than | 10% |
| rough | face p99 above, or roughest 2 mm patch above | 0.10 mm, 0.20 mm RMS |
| thin flap | under 1 mm made by the cut, both halves, more than | 25 mm² |
| curved line | traced line further from its best plane than | 5 mm RMS |
| curved face | face beyond its line's range by, or further from flat than its line by | 2 mm, 1 mm RMS |

They were set so that the words agree with the sheets. Scalp's line is the one that looks clean and it
is well under both noise thresholds; test_bolus_standard's passes them narrowly (0.18 mm, 4.1 turns) and
its small wiggles can be seen, so if that line is not good enough the thresholds want to be about
0.15 mm and 3 per 100 mm. test_bolus_standard's faces are the only ones that look smooth on both meshes
and the only ones under both roughness thresholds on both. The land threshold is a guess at what
a wall should be and needs a decision more than a measurement. The thin-flap threshold is low on
purpose: 25 mm² is a strip 1 mm wide along 25 mm of edge.

## Not known

- Whether a lip of 30° prints and survives, or whether the limit should be 20° or 45°. The share of the
  edge under 45° is in the table under Quality for whoever decides.
- The land's least figure moves with one sample; the tenth percentile is the one to compare.
- Roughness is measured against a fit over 3.75 mm, so a ripple longer than about 8 mm is not rough and
  not curving either. None was seen on the sheets.

## Kept

Kept. This is the yardstick; attempt 10's recipe is unchanged and still the best there is.
