# s-08 chin's lower half: three things tried, none switched on

Track S, round 2, stage 2. chin's lower half is the one half of the sixteen that is not a sound block at
the decided wall: 0.55 of the wall at its thin end, at one corner of the block's base, with 43 mm of its
outer edge under 60 degrees, because the mating face leans 12 degrees on its way from the cavity down to
the base. Its upper half has more than two walls at the same place, so there is room to give. Three
things were tried:

1. the surface made stiffer along the block than across it past the ends of the body, so the face runs
   straight from the line to the block's top and base;
2. the pull turned toward square to the mould, within the directions the line looks as good from (the
   tie-break Track L added in l-07);
3. the two rules that stop the surface carrying a line that climbs too steeply, for the two dimples at the
   lower corners of chin's cavity.

**None is switched on. The view's recipe is s-07's.** What is recorded in the three `s-08-...` folders is
the second, the only one that needed no code of its own: s-07's recipe with the height field's pull chosen
most nearly square to the mould (`FABOLUS_HEIGHTFIELD_AXIS=square` in the scorecard, which sets
`AxisSource.LineFootprint` with `PartingAxisTieBreak.SquarestToMould`), at the same three mould sets and
on the same commit as s-07, with s-07 as the baseline:

- `s-08-chins-lower-half-pulled-square-at-the-decided-wall` (this folder);
- `s-08-chins-lower-half-pulled-square-rebuilt-at-2-mm`;
- `s-08-chins-lower-half-pulled-square-as-saved`.

**8 of 8 part into two closed halves at each of the three sets.**

## What the halves look like with the pull turned square

At the decided wall, beside s-07 at the same wall. The pull is turned by the full 20 degrees allowed on
chin and larynx_large, 15 on larynx_small, 13 on scalp, 11 on ear and eye, 8 on the standard body and 3 on
nose. The sheets are drawn looking along the pull, so the same half sits at a different angle in the two
folders.

**chin** (`chin-halves.jpg`). The lower half is less of a wedge: 0.72 of the wall at its thin end where it
was 0.55, and 34 mm of its outer edge under 60 degrees where it was 43. It is still short of 0.8. And the
band that s-07 had thinned is back: red and orange round the whole upper arc of the lower half's cavity,
and on the upper half a red and orange streak 15 mm long down one side of the cavity where s-07 left a
trace. The dimples are no better.

**larynx_large** (`larynx_large-halves.jpg`). This is the body the squarer pull suits. Both halves are
near-rectangular blocks, 0.95 and 0.85 of the wall at their thin ends where they were 0.82 and 0.84, and
the upper half's outer edge under 60 degrees is 8 mm where it was 47. But the face now runs along one of
the channels and leaves an orange and red streak of thin mould over it, some 40 mm long, from the cavity
to the lower half's outer edge.

**scalp** (`scalp-halves.jpg`). Worse. The top edge of the upper half becomes a knife edge along its whole
length, marked red and orange from corner to corner: 61 mm under 60 degrees where there was none, and a
thin end of 0.50 of the wall where it was 0.95.

**larynx_small**: its upper half's outer edge is under 60 degrees along 20 mm where it was 2, and there is
more thin mould at the cavity; the thin mould beside its channels is less. **eye**: less thin mould along
its pour channel; its upper half's thin end 0.98 to 0.87. **the standard body**: thin mould beside a
channel on the upper half where there was none. **ear, nose**: nothing to see.

## 1. Straight past the ends of the body

Past the ends of the body along the block, the links of the grid across the block were given a small share
of the weight of those along it (0.03, 0.1, 0.3), so each row along the block is a string hung from the
body's end. Three ways of saying where "past the ends" is were tried. At the decided wall, on the tree
before the line changed (against s-05 as recorded), upper / lower:

| past the ends, weight across | chin: thin end, share of the wall | chin: under 60 deg at the outside, mm | chin: roughness p99 | larynx_large: thin end | larynx_large: under 60 deg, mm | larynx_large: under 1 mm beside a channel, mm2 | nose: roughness p99 | scalp: roughness p99 |
|---|---|---|---|---|---|---|---|---|
| not done (s-05) | 0.95 / 0.57 | 0 / 43 | 0.075 / 0.075 | 0.82 / 0.84 | 50 / 0 | 17 / 30 | 0.031 | 0.052 / 0.053 |
| each row past its own end of the body, 0.03 | 0.96 / 0.94 | 0 / 0 | 0.106 / 0.103 | 0.99 / 0.95 | 0 / 3 | 199 / 3 | 0.131 | 0.127 / 0.132 |
| the same, 0.1 | 0.96 / 0.94 | 0 / 0 | 0.089 / 0.089 | 0.99 / 0.95 | 0 / 0 | 74 / 43 | 0.083 | 0.101 / 0.104 |
| the same, 0.3 | 0.96 / 0.94 | 0 / 0 | 0.075 / 0.076 | 0.81 / 0.95 | 55 / 0 | 37 / 228 | 0.052 | 0.065 / 0.065 |
| past the whole body's ends only, 0.03 | 0.96 / 0.94 | 0 / 0 | 0.069 / 0.067 | 0.59 / 0.94 | 76 / 0 | 27 / 96 | 0.030 | 0.049 / 0.050 |
| the same, 0.1 | 0.96 / 0.94 | 0 / 7 | 0.069 / 0.068 | 0.59 / 0.93 | 76 / 0 | 26 / 176 | 0.030 | 0.049 / 0.050 |
| past the whole body's ends, and only rows that pass through the body, 0.03 | 0.96 / 0.94 | 0 / 7 | 0.074 / 0.074 | 0.59 / 0.95 | 76 / 0 | 27 / 96 | 0.066 | 0.058 / 0.055 |

On chin every variant does what was hoped: both halves 0.94 or more of the wall, and with the fourth row
no outer edge under 60 degrees, a face as smooth as before and a clean picture, two slabs. It is what it
does elsewhere that rules each out:

- **Row by row** the face past the body is the line's end-on profile pushed along the block. chin gets a
  plateau and a cliff from each lower corner of its cavity to the base, nose and larynx_large come out
  corrugated, the roughest hundredth of the face doubles to quadruples on ear, nose and scalp, and
  larynx_large's face runs along one of its channels (17 mm2 of skin under a millimetre beside it to 199).
- **Past the whole body's ends only** is clean on chin, nose and scalp, and takes larynx_large's upper
  half from 0.82 of the wall to 0.59 and its outer edge under 60 degrees from 50 mm to 76: its two limbs
  end at different heights, and a face run straight from them reaches the end of the block with that
  difference still in it, where the membrane had let it die away.

The aim was both chin halves at or above 0.8 with nothing else falling below it and larynx_large's upper
edge no worse; no variant meets the second half of it. The option and its two tests were taken out of the
tree again. What it shows is worth keeping: chin's lean between the cavity and the base is the membrane's,
and a face that runs straight from the line cures it. A rule that tells chin's case (the line nearly level
at the body's ends) from larynx_large's (the line at two heights there) was not found in this stage.

## 2. The pull turned square to the mould

l-07 added a way of breaking a tie when the pull is chosen: among the directions within 20 degrees of the
fitted normal from which the line looks as good, take the one most nearly square to the mould. It was
measured there for the loft and left off. Here it is given to the height field, which the view asks to
pull along the fitted normal. Whether "as good" is judged for the loft or for the height field made no
difference to the direction chosen on chin and larynx_large, so one of the two is recorded.

Each cell is s-07 -> this run, upper half / lower half.

### Rebuilt at the decided wall

| body | pull off the fitted normal, deg | thin end, share of the wall | under 60 deg at the outside, mm | under 1 mm against the cavity, mm2 | lip under 30 deg, % | under 1 mm beside a channel, mm2 | off the line, mean / most, mm | face past 45 deg, % | roughness p99, mm |
|---|---|---|---|---|---|---|---|---|---|
| chin | 0.0 -> 20.0 | 0.87 / 0.55 -> 0.89 / 0.72 | 0 / 43 -> 0 / 34 | 75 / 327 -> 157 / 439 | 1 / 4 -> 2 / 10 | 0 / 0 -> 0 / 0 | 0.083 / 1.59 -> 0.149 / 2.21 | 4.0 -> 5.2 | 0.079 / 0.079 -> 0.067 / 0.066 |
| ear | 0.0 -> 10.9 | 1.07 / 0.92 -> 1.06 / 0.85 | 0 / 0 -> 0 / 0 | 0 / 5 -> 1 / 10 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 0.065 / 0.95 -> 0.066 / 0.98 | 0.0 -> 0.0 | 0.013 / 0.013 -> 0.018 / 0.017 |
| eye | 0.0 -> 10.5 | 0.98 / 1.14 -> 0.87 / 1.15 | 0 / 0 -> 0 / 0 | 41 / 23 -> 25 / 28 | 2 / 0 -> 0 / 0 | 0 / 101 -> 0 / 56 | 0.075 / 1.10 -> 0.066 / 0.98 | 0.3 -> 0.1 | 0.032 / 0.032 -> 0.032 / 0.032 |
| larynx_large | 0.0 -> 20.0 | 0.82 / 0.84 -> 0.95 / 0.85 | 47 / 0 -> 8 / 0 | 508 / 157 -> 456 / 230 | 3 / 1 -> 2 / 2 | 20 / 30 -> 24 / 208 | 0.675 / 6.01 -> 0.392 / 4.03 | 19.4 -> 11.4 | 0.090 / 0.089 -> 0.085 / 0.083 |
| larynx_small | 0.0 -> 14.8 | 1.23 / 0.94 -> 1.02 / 0.96 | 2 / 0 -> 20 / 0 | 265 / 85 -> 305 / 109 | 8 / 2 -> 6 / 2 | 110 / 19 -> 33 / 19 | 0.222 / 2.25 -> 0.262 / 1.75 | 7.4 -> 8.8 | 0.086 / 0.086 -> 0.102 / 0.103 |
| nose | 0.0 -> 2.6 | 1.05 / 1.24 -> 1.05 / 1.22 | 0 / 0 -> 0 / 0 | 0 / 5 -> 0 / 6 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 0.048 / 0.46 -> 0.062 / 0.80 | 0.0 -> 0.0 | 0.012 / 0.012 -> 0.023 / 0.022 |
| scalp | 0.0 -> 13.1 | 0.95 / 0.93 -> 0.50 / 0.93 | 0 / 0 -> 61 / 0 | 403 / 0 -> 397 / 0 | 1 / 0 -> 2 / 0 | 0 / 0 -> 0 / 0 | 0.023 / 1.22 -> 0.045 / 1.55 | 5.0 -> 5.7 | 0.049 / 0.050 -> 0.049 / 0.051 |
| standard | 0.0 -> 8.0 | 1.02 / 1.08 -> 1.04 / 1.04 | 0 / 0 -> 0 / 0 | 0 / 5 -> 2 / 10 | 0 / 0 -> 0 / 0 | 0 / 0 -> 85 / 0 | 0.020 / 0.35 -> 0.020 / 0.30 | 0.0 -> 0.0 | 0.006 / 0.006 -> 0.008 / 0.008 |

### Rebuilt at 2 mm

| body | pull off the fitted normal, deg | thin end, share of the wall | under 60 deg at the outside, mm | under 1 mm against the cavity, mm2 | lip under 30 deg, % | under 1 mm beside a channel, mm2 | off the line, mean / most, mm | face past 45 deg, % | roughness p99, mm |
|---|---|---|---|---|---|---|---|---|---|
| chin | 0.0 -> 20.0 | 0.65 / 0.00 -> 0.76 / 0.00 | 37 / 73 -> 27 / 52 | 237 / 686 -> 234 / 678 | 15 / 48 -> 16 / 49 | 0 / 2 -> 0 / 2 | 0.093 / 1.87 -> 0.183 / 2.21 | 7.5 -> 13.4 | 0.097 / 0.097 -> 0.095 / 0.099 |
| ear | 0.0 -> 10.9 | 0.78 / 0.00 -> 0.79 / 0.00 | 3 / 46 -> 0 / 45 | 0 / 4 -> 2 / 12 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 0.065 / 0.94 -> 0.066 / 0.97 | 0.0 -> 0.1 | 0.041 / 0.043 -> 0.063 / 0.061 |
| eye | 0.0 -> 10.5 | 0.00 / 0.30 -> 0.00 / 0.00 | 14 / 18 -> 29 / 20 | 54 / 35 -> 46 / 32 | 3 / 0 -> 1 / 0 | 0 / 27 -> 0 / 39 | 0.082 / 1.24 -> 0.076 / 1.21 | 0.9 -> 0.4 | 0.077 / 0.078 -> 0.069 / 0.071 |
| larynx_large | 0.0 -> 20.0 | 0.00 / 0.00 -> 0.00 / 0.00 | 111 / 99 -> 113 / 42 | 506 / 168 -> 513 / 240 | 4 / 2 -> 6 / 3 | 26 / 40 -> 36 / 10 | 0.677 / 6.01 -> 0.399 / 4.02 | 31.7 -> 19.1 | 0.145 / 0.146 -> 0.143 / 0.144 |
| larynx_small | 0.0 -> 14.8 | 0.00 / 0.00 -> 0.00 / 0.00 | 12 / 25 -> 37 / 32 | 284 / 80 -> 319 / 103 | 8 / 3 -> 6 / 2 | 0 / 15 -> 0 / 59 | 0.228 / 2.25 -> 0.272 / 1.75 | 15.6 -> 16.5 | 0.139 / 0.140 -> 0.172 / 0.171 |
| nose | 0.0 -> 2.6 | 0.44 / 1.48 -> 0.43 / 1.43 | 5 / 0 -> 4 / 0 | 0 / 5 -> 0 / 8 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 0.048 / 0.46 -> 0.048 / 0.43 | 0.0 -> 0.1 | 0.038 / 0.037 -> 0.083 / 0.084 |
| scalp | 0.0 -> 13.1 | 0.00 / 0.73 -> 0.00 / 0.49 | 3 / 13 -> 109 / 14 | 706 / 0 -> 727 / 0 | 3 / 0 -> 5 / 0 | 0 / 0 -> 0 / 0 | 0.027 / 1.39 -> 0.049 / 1.55 | 11.8 -> 12.0 | 0.078 / 0.080 -> 0.090 / 0.086 |
| standard | 0.0 -> 8.0 | 0.53 / 0.00 -> 0.43 / 0.00 | 8 / 33 -> 13 / 53 | 0 / 6 -> 1 / 9 | 0 / 0 -> 0 / 0 | 0 / 0 -> 1 / 0 | 0.020 / 0.35 -> 0.021 / 0.30 | 0.0 -> 0.0 | 0.013 / 0.014 -> 0.015 / 0.015 |

### As saved

| body | pull off the fitted normal, deg | thin end, share of the wall | under 60 deg at the outside, mm | under 1 mm against the cavity, mm2 | lip under 30 deg, % | under 1 mm beside a channel, mm2 | off the line, mean / most, mm | face past 45 deg, % | roughness p99, mm |
|---|---|---|---|---|---|---|---|---|---|
| chin | 0.0 -> 20.0 | 0.62 / 0.00 -> 0.73 / 0.00 | 44 / 84 -> 35 / 56 | 196 / 585 -> 235 / 736 | 15 / 35 -> 16 / 49 | 0 / 1 -> 0 / 2 | 0.091 / 2.00 -> 0.187 / 2.12 | 7.7 -> 13.7 | 0.110 / 0.103 -> 0.096 / 0.098 |
| ear | 0.0 -> 10.9 | 0.68 / 0.00 -> 0.73 / 0.00 | 7 / 43 -> 0 / 46 | 1 / 1 -> 0 / 6 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 0.063 / 0.94 -> 0.066 / 0.95 | 0.0 -> 0.0 | 0.039 / 0.043 -> 0.064 / 0.062 |
| eye | 0.0 -> 10.5 | 0.00 / 0.00 -> 0.00 / 0.00 | 16 / 20 -> 24 / 18 | 41 / 34 -> 42 / 32 | 2 / 0 -> 1 / 0 | 31 / 26 -> 51 / 14 | 0.080 / 1.24 -> 0.076 / 1.21 | 1.2 -> 0.7 | 0.087 / 0.083 -> 0.088 / 0.094 |
| larynx_large | 0.0 -> 20.0 | 0.00 / 0.00 -> 0.00 / 0.00 | 91 / 91 -> 90 / 42 | 490 / 152 -> 477 / 205 | 4 / 2 -> 3 / 2 | 49 / 42 -> 50 / 13 | 0.674 / 6.05 -> 0.398 / 4.09 | 31.6 -> 19.0 | 0.147 / 0.148 -> 0.139 / 0.140 |
| larynx_small | 0.0 -> 14.8 | 0.00 / 0.00 -> 0.00 / 0.00 | 5 / 25 -> 37 / 28 | 237 / 84 -> 275 / 114 | 7 / 0 -> 7 / 0 | 0 / 23 -> 0 / 58 | 0.220 / 2.22 -> 0.266 / 1.85 | 15.6 -> 16.3 | 0.144 / 0.141 -> 0.169 / 0.169 |
| nose | 0.0 -> 2.6 | 0.31 / 1.25 -> 0.32 / 1.21 | 9 / 0 -> 5 / 0 | 0 / 2 -> 0 / 3 | 0 / 0 -> 0 / 0 | 0 / 0 -> 0 / 0 | 0.048 / 0.45 -> 0.060 / 0.85 | 0.0 -> 0.6 | 0.042 / 0.043 -> 0.096 / 0.090 |
| scalp | 0.0 -> 13.1 | 0.00 / 0.65 -> 0.00 / 0.39 | 4 / 14 -> 100 / 16 | 583 / 0 -> 581 / 0 | 5 / 0 -> 5 / 0 | 0 / 0 -> 0 / 0 | 0.027 / 1.40 -> 0.050 / 1.58 | 11.8 -> 12.0 | 0.080 / 0.082 -> 0.091 / 0.088 |
| standard | 0.0 -> 8.0 | 0.36 / 0.00 -> 0.20 / 0.00 | 4 / 29 -> 11 / 53 | 2 / 8 -> 1 / 10 | 0 / 0 -> 0 / 0 | 0 / 0 -> 2 / 0 | 0.021 / 0.35 -> 0.021 / 0.31 | 0.0 -> 0.0 | 0.013 / 0.014 -> 0.015 / 0.015 |

Every body passes at every set, with the crumbs cleared. At the decided wall:

- **chin**: the lower half's thin end 0.55 to 0.72 of the wall, which is better and still short of 0.8,
  and 43 to 34 mm of its outer edge under 60 degrees. It is paid for at the cavity: skin under 1 mm 75 /
  327 to 157 / 439 mm2, the edge with a lip under 30 degrees 1 / 4 to 2 / 10 %, and the line carried less
  well (the edge off it 0.083 to 0.149 mm on average, 1.59 to 2.21 at the worst).
- **larynx_large**: the best of the eight. Thin ends 0.82 / 0.84 to 0.95 / 0.85, the upper half's outer
  edge under 60 degrees 47 mm to 8, the face past 45 degrees 19.4 to 11.4 %, the edge off the line 0.675 to
  0.392 mm on average and 6.01 to 4.03 at the worst, the body held past 10 degrees 7.2 to 6.5 %. Against
  that, 30 to 208 mm2 of mould under 1 mm beside a channel on the lower half, and 157 to 230 at its
  cavity. At the two sets with 2 mm of wall the channel figure falls instead (40 to 10, 42 to 13): the
  streak belongs to the thick wall, where the channel has further to run beside the face.
- **scalp**: the upper half's thin end 0.95 to 0.50 of the wall and 61 mm of its outer edge under 60
  degrees where there was none; at the 2 mm sets 109 and 100 mm where there were 3 and 4.
- **larynx_small**: 2 to 20 mm of the upper half's outer edge under 60 degrees, skin at the cavity 265 /
  85 to 305 / 109, the face rougher (0.086 to 0.102). The mould beside its channels is better at this wall
  (110 to 33) and worse at 2 mm (15 to 59, 23 to 58).
- **eye**: the upper half's thin end 0.98 to 0.87; the mould beside its pour channel 101 to 56.
- **ear**: the lower half's thin end 0.92 to 0.85, and the body held past 10 degrees 0.9 to 1.7 %. **The
  standard body**: 85 mm2 of mould under 1 mm beside a channel where there was none, and held past 10
  degrees 1.2 to 2.7 %. **nose**: twice as rough (0.012 to 0.023).

It is not switched on. It makes chin's lower half better without making it sound, makes scalp plainly
worse, and makes four more bodies worse in one measure or another. It exists as a value of the
scorecard's `FABOLUS_HEIGHTFIELD_AXIS` only; the view model and the records are not touched. What it does
for larynx_large is real, and would have to be a choice made for that body: the recipe has no place for
one today.

## 3. The two dimples

At each of the two lower corners of chin's cavity the edge the cut leaves is about 2 mm off the line (the
worse 2.15 mm). The surface does not carry a stretch of line that climbs more steeply than 75 degrees, and
does not carry two stretches that lie over one another at more than 75; either could have been the cause.
Raising the first to 82 and to 87 degrees gave every figure on chin unchanged to the last digit, and
raising the second to 82, and both to 85, left the edge 2.15 mm off the line. So the dimples are neither
rule, and relaxing either does nothing for them. What did move them is s-07: with the nodes beside the
line freed where a slope is asked, the worst is 1.59 mm (2.15 before on the same commit). They are still
there to the eye, as an orange patch at the corner on the upper half. With the pull turned square the
worst is 2.21 mm.

## Where that leaves chin's lower half

It is as it was: 0.55 of the wall at its thin end (0.54 before s-07, 0.57 in s-05 as
recorded), with 43 mm of its outer edge under 60 degrees, in the recipe the view uses. Of the three, only the straight run cures it, and it cannot be switched on
as it stands. The other route is the one s-06 pointed at and this attempt does not close: the line. The
lower half is thin because the line leans across the block, and the face has to pass through it.

## Not done: the time of the checked split

The checked split on larynx_large at the decided wall was 13.0 s in s-05, and the aim was to bring it back
under about 8 s by making the surface's own mesh coarser where it cuts nothing, without touching the
shared checks. It was measured, found not to reach, and not built. No code of it is in the branch.

How the time follows the mesh, with the view's recipe, one body in a process of its own (this session's
clock was slower than s-05's: the run that took 13.0 s then takes 14.5 to 15.9 s now):

| cell of the grid, mm | triangles in the surface | surface | checked split |
|---|---|---|---|
| 1.0 (as it is) | 111 376 | 3.3 s | 15.9 s |
| 1.3 | 72 444 | 2.2 s | 8.5 s |
| 1.6 | 45 806 | 1.6 s | 5.5 s |
| 1.0, the mould as saved (2 mm of wall) | 74 512 | 2.3 s | 6.0 s, one cut |

Where the time goes, a step at a time, from one run of each body (the timing code was temporary and is
not committed; three runs of larynx_large took 15.9, 15.7 and 14.5 s, and this is the last):

| step | larynx_large | scalp | chin | larynx_small |
|---|---|---|---|---|
| first cut: the kerf and the two tools checked as cutters | 2.4 s | 1.5 s | 1.0 s | 1.3 s |
| first cut: the two cuts themselves | 0.3 s | 0.2 s | 0.1 s | 0.2 s |
| second cut, after a crumb is cleared: cutters checked again | 2.1 s | none | none | 0.8 s |
| second cut: the two cuts | 0.3 s | | | 0.2 s |
| pieces: volumes, solid, what the cutter took | 0.3 s | 0.2 s | 0.1 s | 0.2 s |
| pieces: the mould's own skin unchanged | 1.8 s | 1.0 s | 0.6 s | 0.7 s |
| pieces: whether the surface doubles back (`PartingSeparability.OfFlange`) | 6.7 s | 2.3 s | 0.9 s | 0.9 s |
| pieces: whether the halves pull apart | 0.7 s | 0.4 s | 0.3 s | 0.3 s |
| all | 14.5 s | 5.6 s | 3.0 s | 4.6 s |

Nearly half of larynx_large's time is one measure of the shared piece check. It asks, for the centre of
every triangle of the surface, how far it is from the body and how far from the mould: twice 111 thousand
questions, and the slow ones are the triangles far from both, out past the mould's outline. The cutters'
checks are a third; the cuts themselves are 4%.

What could be made coarse without a half changing, counted on the solved grid (a block of k by k cells
meshed as a fan from its middle to its own edge nodes is 4k triangles for 2k squared; blocks of 16, 8 and
4 cells):

| body | nodes outside the mould's outline | triangles fewer there, kept two cells out | nodes inside the cavity touching neither skin | triangles fewer there, at most | together, at most |
|---|---|---|---|---|---|
| larynx_large | 20% | 9.8% | 24% | 14.9% | 24.7% |
| scalp | 14% | 2.9% | 41% | 27.8% | 30.7% |
| chin | 30% | 13.1% | 19% | 11.6% | 24.7% |
| larynx_small | 23% | 5.7% | 18% | 8.3% | 14.0% |

The cavity's figure is before anything is kept back beside the line, and before each fan is checked to
stay between the skins, so it is a ceiling. (Inside the cavity the surface rides a skin at very few nodes:
184 of 13 407 on larynx_large. The earlier wording of this section, that nearly all of the surface that
is not mating face lies inside the cavity, was wrong: on larynx_large almost half of it is outside the
mould's outline.)

So the most this could take off larynx_large is a quarter of the triangles, none of them on a half. The
steps that go with the surface's triangles (the cutters' checks, the cuts, the doubling-back measure) are
11.7 s of the 14.5; a quarter fewer triangles takes 3 to 4 s off them, allowing for the checks growing
faster than the triangles do, and nothing off the rest. That leaves 9 to 10 s on the clock that measured
13.0: short of the 8 asked, for a new kind of mesh (fans, nodes no triangle uses, a surface the reader has
to recognise again) under every cut. Not built.

Two places would give more for less, and both are outside what this track may change, so they are only
named:

- The measure of whether the surface doubles back need not ask about triangles that are not over the
  mould at all. Those are 44% of larynx_large's grid and the dearest to ask about.
- When a crumb is cleared, the cutters of the first cut have been checked (2.4 s on larynx_large, 1.3 s
  on larynx_small) and are then thrown away with it. Checking the cutters only of the cut that is
  returned would save that, and every half returned would still have been cut by checked cutters. It
  changes when a bad cutter is refused, which is why it was left for a decision.

## Pictures

- `chin-halves.jpg`, `larynx_large-halves.jpg` in this folder beside the same in
  `s-07-a-slope-at-the-line-at-the-decided-wall`: the pull turned square, and not.
- `<body>-axis.jpg`: the pull chosen, and the fitted normal it is 20 degrees from at most.
