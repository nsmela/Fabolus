# l-02: the traced line made fair, on the body

The view's recipe as it now stands: `PartingLineParameters.Fairing = PartingLineFairingOptions.Default`
- stiff over 3 mm, held to the middle half of the rim wall, every point on the body's facets.
Recorded on all eight bodies with the moulds as saved (2 mm wall) and laid against l-01, which is
the same build with fairing switched off.

## What changed

`PartingLineFairing` (src/Fabolus.Core/Geometry) runs last in the border trace, after
`PartingLineTreatment`. It replaces nothing: the stages before it still place the line, and what
they return is taken as the measurement of where the middle of the wall runs. l-01 found that the
noise is not made by any one of them - it is in the creases they all work from - so there was no
single stage to mend.

It is stated as one problem and not as passes of smoothing. For a closed loop of points `x` and the
traced points `c` it finds the least of

    (L / h)^4 * sum |x[i-1] - 2 x[i] + x[i+1]|^2  +  sum |x[i] - c[i]|^2

where `h` is the spacing and `L` is `LengthMm`, over the curves that keep every point inside its
share of the wall and on the surface. The first sum is bending, the second is how far the line was
moved, and their ratio is a length along the rim. At 3 mm the line keeps half of a wave 19 mm long,
a thirtieth of one 8 mm long and seven eighths of one 30 mm long, however densely the loop is
sampled; a count of passes does three times as much to a loop sampled three times as finely.

The bounds:

- **The wall.** At each point the wall is read between the nearest points of the two creases as
  they were detected. The line may use `WallShare` of the half-width either side of the middle
  (0.5: the middle half). The bound is never drawn inside where the trace already is: it is there
  to stop the stiff line cutting across a bend, not to centre the line again.
- **The surface.** With `SurfaceToleranceMm` at zero every point is on the facets at every step of
  the solve, and the result is the least-bending curve among the curves that lie on them.

The solve keeps two curves, a free one and the same curve put back inside the bounds, joined by a
spring that is stiffened in four stages. It adds 20 to 130 ms to the trace of a body (the
scorecard's `traceMs`, l-01 against this run, one run each).

The option is `PartingLineParameters.Fairing`, null by default: a recipe that does not ask gets the
line it got before, point for point (`WithNoFairingAsked_TheLineIsTheTraceItself`). A line settled
by hand is returned before fairing is reached and is used as it was left
(`ALineSettledByHand_IsUsedAsItWasLeft_WhateverFairingIsAsked`).

## A real corner and noise: how they are told apart

Not by a threshold on the angle. Bending is charged wherever it is, so the fair line rounds a
corner as far as it is allowed to, which is until it reaches its bound on the inside of the bend.
A turn that is left is then one of three things, and `PartingLineNoiseStudy.SharpTurnsLeft` sorts
every turn over 25 degrees (at 2 mm) into them:

1. **over a facet edge** - the line turns, but not from side to side: under 12.5 degrees of the
   turn is within the surface. It is the body's own faceting under the line.
2. **on the wall's bound** - the line could only be straighter by leaving its share of the wall.
   That is a corner the rim makes (`PartingLineFairingReport.HeldAt` says where).
3. **free** - neither: noise that is left.


## What it did to the line

Measured by `PartingLineNoiseStudy.FairingSweep` on the line resampled at 2 mm, traced → faired.
*Turn* is the angle between one chord and the next in space. *Steer* is the part of that turn which
lies within the surface, the part that moves the line from side to side on the wall. *Moved* is the
distance from each faired point to the traced line. *Outside the wall* is the share of the line's
length that is not between the two creases, read where the point lies.

| body | loop | turn RMS ° | turn max ° | turns over 25° | steer RMS ° | steer max ° | moved mean / p90 / max mm | % of length outside the wall | points on the bound |
|---|---|---|---|---|---|---|---|---|---|
| chin | 0 | 13.3 → 11.8 | 73.3 → 54.9 | 10 → 10 | 8.8 → 5.3 | 61.6 → 25.3 | 0.131 / 0.381 / 1.089 | 0.0 → 0.0 | 2 |
| ear | 0 | 15.8 → 14.6 | 68.9 → 68.5 | 20 → 15 | 5.5 → 2.6 | 25.4 → 11.0 | 0.124 / 0.286 / 0.769 | 0.0 → 0.0 | 0 |
| eye | 0 | 16.2 → 14.1 | 63.3 → 47.8 | 11 → 9 | 11.0 → 7.7 | 52.7 → 32.1 | 0.175 / 0.386 / 1.095 | 0.0 → 0.0 | 4 |
| larynx_large | 0 | 15.1 → 14.0 | 53.4 → 70.2 | 41 → 36 | 7.4 → 4.3 | 51.5 → 26.2 | 0.161 / 0.367 / 1.674 | 0.4 → 0.2 | 10 |
| larynx_large | 1 | 23.8 → 17.1 | 87.8 → 47.7 | 12 → 10 | 20.0 → 10.7 | 86.7 → 34.1 | 0.177 / 0.423 / 0.734 | 0.0 → 4.3 | 3 |
| larynx_small | 0 | 16.1 → 13.1 | 61.3 → 47.5 | 19 → 12 | 10.9 → 6.5 | 64.7 → 36.4 | 0.250 / 0.531 / 1.874 | 0.0 → 0.0 | 7 |
| larynx_small | 1 | 20.7 → 16.2 | 57.4 → 43.7 | 16 → 8 | 14.3 → 7.6 | 45.0 → 22.0 | 0.323 / 0.677 / 1.106 | 0.0 → 0.0 | 1 |
| nose | 0 | 12.2 → 10.7 | 27.9 → 26.8 | 4 → 2 | 6.3 → 4.7 | 17.9 → 15.8 | 0.124 / 0.267 / 0.550 | 0.0 → 0.0 | 0 |
| scalp | 0 | 5.3 → 5.8 | 34.5 → 46.2 | 4 → 4 | 2.3 → 1.8 | 11.7 → 5.7 | 0.043 / 0.106 / 0.542 | 0.0 → 0.0 | 0 |
| standard | 0 | 10.0 → 9.2 | 36.8 → 35.3 | 4 → 3 | 4.7 → 2.6 | 16.8 → 10.5 | 0.117 / 0.273 / 0.485 | 0.0 → 0.0 | 0 |

- **Steer falls on every loop**, by a fifth (scalp, nose) to a half (ear, both small rims), and the
  sharpest steer on every loop.
- **The turn in space falls by much less**, one to seven degrees RMS, and the turns over 25 degrees
  go from 141 to 109 over the ten loops. On scalp it rises (5.3 → 5.8 RMS, sharpest 34.5 → 46.2)
  and on larynx_large's outer rim the sharpest turn rises (53.4 → 70.2): moved a few tenths of a
  millimetre sideways the line meets an edge between two facets at another place. These are turns
  of the first kind below, with almost no steer in them.
- **The line moves little**: 0.04 to 0.32 mm on average, 0.11 to 0.68 mm at the ninetieth
  percentile, 1.9 mm at the most (larynx_small's outer rim).
- **It stays in the rim wall** on eight of the ten loops, all of it. On larynx_large's outer rim one
  point is outside, the same one the trace has outside (0.4% → 0.2% of the length). On
  larynx_large's small rim four points end outside (4.3%; see "Not reached").
- It is on the body: every point is on a facet (`AFairedLine_LiesOnTheBody`).

The turns over 25 degrees that are left, by kind (`PartingLineNoiseStudy.SharpTurnsLeft`):

| body | loop | turns over 25° | over a facet edge | on the wall's bound | free | points on the bound, of the loop's |
|---|---|---|---|---|---|---|
| chin | 0 | 10 | 6 | 3 | 1 | 2 of 151 |
| ear | 0 | 15 | 15 | 0 | 0 | 0 of 137 |
| eye | 0 | 9 | 5 | 3 | 1 | 4 of 89 |
| larynx_large | 0 | 36 | 30 | 3 | 3 | 10 of 473 |
| larynx_large | 1 | 10 | 4 | 2 | 4 | 3 of 92 |
| larynx_small | 0 | 12 | 8 | 2 | 2 | 7 of 222 |
| larynx_small | 1 | 8 | 5 | 0 | 3 | 1 of 148 |
| nose | 0 | 2 | 2 | 0 | 0 | 0 of 80 |
| scalp | 0 | 4 | 4 | 0 | 0 | 0 of 223 |
| standard | 0 | 3 | 3 | 0 | 0 | 0 of 251 |

82 of the 109 are the body's facets, 13 are corners the rim makes, and 14 are free. In each of the
free ones the steer is 13 to 22 degrees: most of the turn is still a facet edge, but too much of it
is sideways to file it under the first kind. ear, nose, scalp and the standard bolus have none that
is not a facet edge. So the brief's second target (no turn over about 25 degrees except at a real
corner of the rim) is met for the sideways part of the turn on those four and not on the other four,
and is not met on any body for the turn in space.

## What it did downstream: the scorecard, as traced → faired

Both runs are the same build on the moulds as saved; l-01 has `FABOLUS_LINE_FAIRING=off`. One
number in a cell means nothing moved. The full laying-out is `scorecard-delta.md` (222 cells better
and 97 worse over every sweep; in the quality columns 115 better and 30 worse).

**The gates hold.** The loft parts the same seven bodies and refuses larynx_large for the same
reason; the height field parts all eight; no loft's seal is breached; every speck the first cut
left was cleared (chin, larynx_small and scalp had two each, as before).

### The line

| body | loop | steer RMS ° | steer max ° | turn RMS ° | wobble RMS mm | sharp turns per 100 mm | zigzag ° per 100 mm | turned 30° max mm | turned 60° max mm |
|---|---|---|---|---|---|---|---|---|---|
| chin | 0 | 8.5 → 5.2 | 42.0 → 20.1 | 16.3 → 13.5 | 0.25 → 0.24 | 5.1 → 3.8 | 151 → 119 | 0.9 → 1.0 | 0.0 |
| ear | 0 | 6.0 → 2.9 | 41.7 → 18.3 | 18.2 → 16.3 | 0.25 | 6.5 → 7.3 | 310 → 278 | 0.8 → 0.4 | 0.8 |
| eye | 0 | 10.1 → 7.2 | 67.7 → 36.0 | 18.5 → 15.4 | 0.30 → 0.29 | 7.4 → 5.2 | 196 → 160 | 4.6 → 4.8 | 4.6 → 4.8 |
| larynx_large | 0 | 8.3 → 4.0 | 84.7 → 23.2 | 17.2 → 13.9 | 0.29 → 0.27 | 7.7 → 6.0 | 278 → 211 | 1.0 → 0.8 | 1.0 → 0.8 |
| larynx_large | 1 | 15.7 → 5.6 | 98.0 → 17.9 | 19.2 → 11.2 | 0.41 → 0.35 | 7.7 → 8.0 | 374 → 189 |  |  |
| larynx_small | 0 | 9.6 → 4.0 | 65.3 → 15.2 | 16.3 → 12.4 | 0.29 → 0.26 | 9.1 → 7.2 | 306 → 199 | 5.2 → 4.8 | 0.1 |
| larynx_small | 1 | 9.2 → 3.6 | 35.6 → 11.6 | 15.1 → 11.2 | 0.37 → 0.32 | 12.5 → 10.3 | 406 → 264 |  |  |
| nose | 0 | 6.8 → 4.8 | 20.2 → 15.3 | 15.1 → 13.5 | 0.25 → 0.24 | 7.1 → 6.5 | 171 → 131 | 0.3 → 0.5 | 0.3 → 0.5 |
| scalp | 0 | 2.6 → 2.1 | 14.9 → 6.4 | 6.8 → 6.6 | 0.12 | 0.8 → 0.4 | 41 → 34 | 0.0 | 0.0 |
| test_bolus_standard | 0 | 4.4 → 2.1 | 20.6 → 7.4 | 10.2 → 9.1 | 0.18 → 0.17 | 4.1 → 3.1 | 212 → 175 | 0.0 | 0.0 |

### The loft

| body | verdict | seal breached | ripple p99 ° | slope max ° | face roughness p99 mm | roughest patch mm | cavity edge wobble RMS mm | under 1 mm by the cut mm² | land p10 mm |
|---|---|---|---|---|---|---|---|---|---|
| chin | PASS | 0 | 25.6 → 24.5 | 89.9 → 90.0 | 0.10 | 0.17 → 0.15 | 0.28 → 0.29 | 1591 → 1484 | 2.8 → 2.7 |
| ear | PASS | 0 | 21.5 → 12.0 | 49.6 → 34.3 | 0.09 → 0.04 | 0.11 → 0.05 | 0.27 | 89 → 96 | 2.1 → 2.2 |
| eye | PASS | 0 | 50.3 → 24.2 | 72.8 → 52.3 | 0.11 → 0.07 | 0.10 → 0.06 | 0.35 → 0.33 | 216 → 189 | 2.4 → 2.3 |
| larynx_large | REFUSE (CutterCrossesItself) | 0 | 62.1 → 61.6 | 90.0 | - | - | - | - | - |
| larynx_small | PASS | 0 | 25.7 → 14.2 | 89.8 → 86.8 | 0.14 → 0.13 | 0.21 → 0.18 | 0.30 → 0.29 | 412 → 421 | 3.1 |
| nose | PASS | 0 | 20.4 → 14.9 | 44.2 → 43.7 | 0.07 → 0.04 | 0.05 → 0.04 | 0.24 → 0.23 | 20 → 27 | 1.9 |
| scalp | PASS | 0 | 7.2 → 6.4 | 50.2 → 49.4 | 0.03 | 0.11 → 0.09 | 0.16 → 0.14 | 1409 → 1426 | 2.9 |
| test_bolus_standard | PASS | 0 | 11.5 → 6.7 | 36.1 → 24.2 | 0.03 → 0.02 | 0.03 | 0.16 → 0.14 | 93 → 81 | 3.1 → 3.2 |

### The height field

| body | verdict | seal breached | ripple p99 ° | slope max ° | face roughness p99 mm | roughest patch mm | cavity edge wobble RMS mm | under 1 mm by the cut mm² | land p10 mm |
|---|---|---|---|---|---|---|---|---|---|
| chin | PASS | n/a | 28.8 → 30.7 | 73.2 → 73.7 | 0.15 | 0.17 → 0.19 | 0.26 → 0.25 | 2084 → 2136 | 3.4 |
| ear | PASS | n/a | 24.0 → 23.1 | 48.8 → 47.7 | 0.10 → 0.09 | 0.16 | 0.27 | 93 → 96 | 2.2 → 2.1 |
| eye | PASS | n/a | 22.1 → 21.2 | 68.3 → 57.4 | 0.13 → 0.12 | 0.16 → 0.13 | 0.32 → 0.31 | 243 → 241 | 2.4 |
| larynx_large | PASS | n/a | 34.7 → 36.9 | 87.6 | 0.17 | 0.32 → 0.29 | 0.34 → 0.33 | 1815 → 1857 | 3.1 → 3.2 |
| larynx_small | PASS | n/a | 30.7 → 29.2 | 77.5 → 77.8 | 0.17 → 0.16 | 0.28 → 0.21 | 0.30 → 0.27 | 392 → 419 | 3.0 |
| nose | PASS | n/a | 26.2 → 17.1 | 51.6 → 42.1 | 0.11 → 0.08 | 0.15 → 0.07 | 0.24 → 0.23 | 45 → 37 | 2.0 |
| scalp | PASS | n/a | 21.0 → 20.9 | 70.8 → 70.3 | 0.12 | 0.15 → 0.13 | 0.13 | 750 | 2.8 → 2.7 |
| test_bolus_standard | PASS | n/a | 10.7 → 8.9 | 42.1 → 31.4 | 0.04 | 0.10 → 0.09 | 0.16 → 0.14 | 75 → 68 | 3.2 |

### The halves the loft makes

| body | thinnest section, % of longest side | tipping angle ° | sharpest exit edge over 1 mm ° | longest stretch of exit edge under 45° mm | holes in the mating face | cavity edge zigzag ° per 100 mm | cavity edge off the line, mean mm | face bend ° per 10 mm |
|---|---|---|---|---|---|---|---|---|
| chin | 1.1 | 26.9 → 27.0 | 12.6 → 12.8 | 109.9 → 111.2 | 0 | 318 → 359 | 0.33 → 0.30 | 11.1 → 11.8 |
| ear | 2.4 | 7.4 | 29.2 → 30.1 | 31.1 → 30.7 | 0 | 355 → 310 | 0.10 | 3.0 → 3.3 |
| eye | 2.7 → 2.8 | 9.0 → 9.2 | 38.5 → 42.1 | 8.7 → 7.0 | 0 | 260 → 234 | 0.20 → 0.22 | 13.8 → 12.7 |
| larynx_large | - | - | - | - | - | - | - | - |
| larynx_small | 2.5 | 16.7 | 16.7 → 14.1 | 20.9 → 30.8 | 0 | 400 → 241 | 0.60 → 0.61 | 11.7 → 12.3 |
| nose | 3.4 → 3.5 | 2.1 → 2.0 | 42.1 → 44.2 | 3.5 → 3.1 | 0 | 200 → 95 | 0.09 | 12.8 → 11.1 |
| scalp | 1.3 | 14.4 → 14.5 | 47.9 → 48.8 | 0.0 | 0 | 188 → 232 | 0.16 | 5.3 |
| test_bolus_standard | 1.6 | 3.8 → 3.7 | 36.0 → 39.8 | 6.1 → 3.5 | 0 | 274 → 188 | 0.07 → 0.06 | 5.4 → 4.2 |

### The halves the height field makes

| body | thinnest section, % of longest side | tipping angle ° | sharpest exit edge over 1 mm ° | longest stretch of exit edge under 45° mm | holes in the mating face | cavity edge zigzag ° per 100 mm | cavity edge off the line, mean mm | face bend ° per 10 mm |
|---|---|---|---|---|---|---|---|---|
| chin | 0.8 | 26.9 → 27.0 | 1.4 → 6.1 | 112.0 → 111.8 | 2 → 1 | 215 → 202 | 0.25 → 0.22 | 13.7 |
| ear | 2.4 | 7.4 | 30.5 | 41.6 → 41.3 | 0 | 341 → 326 | 0.13 → 0.12 | 3.6 |
| eye | 2.0 → 2.1 | 5.8 → 6.1 | 21.3 | 11.2 → 11.3 | 0 | 180 → 170 | 0.21 → 0.18 | 14.3 → 13.5 |
| larynx_large | 1.0 | 32.6 → 32.5 | 18.7 | 48.6 → 48.2 | 0 | 388 → 391 | 0.85 → 0.84 | 17.2 → 17.1 |
| larynx_small | 2.4 → 2.3 | 16.6 → 16.7 | 20.0 → 20.1 | 14.2 → 14.9 | 0 | 297 → 237 | 0.37 → 0.34 | 13.5 |
| nose | 3.4 | 2.6 → 2.8 | 44.3 → 46.6 | 1.6 → 0.0 | 0 | 124 → 119 | 0.20 → 0.19 | 13.5 → 12.5 |
| scalp | 1.3 | 13.9 | 9.0 → 8.8 | 6.7 → 6.6 | 1 | 107 → 109 | 0.19 | 8.5 |
| test_bolus_standard | 1.6 | 2.9 → 2.8 | 44.0 | 10.7 | 0 | 170 → 146 | 0.09 → 0.08 | 4.2 → 3.9 |

### The other surfaces

| body | sweep | bisector | bisector, solid |
|---|---|---|---|
| chin | WARN → REFUSE (SealBreached), crossings 0 | REFUSE (CutterNotSolid), crossings 0 → 12 | WARN, crossings 0 |
| ear | PASS, crossings 0 | REFUSE (CutterNotSolid), crossings 0 | PASS, crossings 0 |
| eye | PASS, crossings 0 | REFUSE (CutterNotSolid), crossings 0 | WARN, crossings 0 |
| larynx_large | REFUSE (SealBreached), crossings 1206 → 1208 | REFUSE (CutterCrossesItself) → REFUSE (CutterNotSolid), crossings 30 → 78 | WARN, crossings 0 |
| larynx_small | REFUSE (SealBreached), crossings 8 → 72 | REFUSE (CutterNotSolid) → REFUSE (CutterCrossesItself), crossings 225 → 169 | WARN, crossings 0 |
| nose | PASS, crossings 0 | REFUSE (CutterNotSolid), crossings 11 → 0 | PASS, crossings 0 |
| scalp | PASS, crossings 0 | REFUSE (CutterNotSolid), crossings 19 → 24 | WARN, crossings 0 |
| test_bolus_standard | REFUSE (CutterCrossesItself), crossings 77 → 71 | PASS → REFUSE (CutterCrossesItself), crossings 0 → 33 | PASS, crossings 0 |

The scorecard's quality flags: the loft's face is no longer flagged rough on eye, and the height
field's no longer on ear and nose. Two flags are gained: chin's loft is flagged for its cavity edge
lying off the line (2.9 → 3.3 mm at the worst place) and nose's loft for a thin flap (20 → 27 mm²
under 1 mm thick by the cut).

**The scorecard still calls the line noisy on the six bodies it called noisy before** (chin, ear,
eye, both larynx bodies, nose; its proposed threshold is 0.2 mm RMS of wobble or 5 sharp turns per
100 mm). The wobble barely moves (the line's table above: 0.25 → 0.24 mm on chin, 0.30 → 0.29 on
eye, 0.25 on ear both times), and it is over the threshold on all six. Fairing on the body takes a
quarter to a third off the zigzag and leaves that verdict where it was. So does every other setting
measured, the floating line of l-05 included.

### What got worse

Two verdicts, both on surfaces the view offers beside its default or does not run at all:

- **chin, the marching sweep: WARN → REFUSE (seal breached at 1 point, 23.9 mm out).** The point is
  not on the line. It is a vertex of the flange's outer edge, 24.3 mm from the nearest point of the
  line. The seal's inspection takes for the inner rim every boundary vertex whose footprint along
  the pull axis falls inside the line's footprint, and the axis chosen for the faired line is 4.5
  degrees from the one chosen for the trace (next section); along it this sweep's outer edge folds
  back over the line's footprint at one vertex. As traced the sweep already warned on chin that its
  flange doubles back and its halves foul. The inspection is not this track's code and was left
  alone.
- **standard, the plain bisector: PASS → REFUSE (its cutter crosses itself, 33 crossings).** This
  is the scorecard's row for a way of cutting the bisector that the view does not use; the bisector
  as the view cuts it (by its own solid) passes on standard before and after, and is unchanged on
  all eight. The plain row's crossings move both ways with the line (nose 11 → 0, larynx_small 225
  → 169, chin 0 → 12, larynx_large 30 → 78), which says they hang on its detail.

Smaller movements the wrong way, loft and height field only, from the quality columns:

- chin Loft: 8 better, 4 worse: land p10 mm: 2.85 → 2.7; % of line with land under 2 mm: 1.4 → 1.7; off the traced max mm: 2.93 → 3.32; face bend ° over 10 mm: 11.1 → 11.8
- chin Field: 7 better, 4 worse: thinnest section, % of the half's longest side: 0.85 → 0.79; thinnest section mm: 0.8 → 0.76; % of line with land under 2 mm: 0 → 1; roughest patch mm: 0.17 → 0.19
- ear Loft: 6 better, 3 worse: sharp turns per 100 mm: 6.54 → 7.32; under 1 mm by the cut mm²: 88.9 → 96.3; face bend ° over 10 mm: 3 → 3.3
- ear Field: 3 better, 2 worse: % of line with land under 2 mm: 6.5 → 7.3; sharp turns per 100 mm: 6.54 → 7.32
- eye Loft: 13 better, 4 worse: off the traced max mm: 2.28 → 2.71; lip under 30° % of edge: 6 → 9.1; thin end ÷ thick end: 0.86 → 0.68; off flat face − line mm: -0.08 → -0.07
- eye Field: 7 better, 1 worse: lip under 30° % of edge: 3.4 → 4.3
- larynx_large Loft: 3 better, 0 worse
- larynx_large Field: 6 better, 0 worse
- larynx_small Loft: 7 better, 4 worse: under 2 mm by the cut mm²: 701 → 754; knife edge: sharpest °: 16.7 → 14.1; under 45° mm, both halves: 28.7 → 30.8; thin end ÷ thick end: 0.86 → 0.82
- larynx_small Field: 8 better, 3 worse: lip under 30° % of edge: 5.6 → 6.7; under 1 mm by the cut mm²: 392 → 419; under 2 mm by the cut mm²: 1154 → 1228
- nose Loft: 6 better, 4 worse: off the traced max mm: 0.25 → 0.29; under 1 mm by the cut mm²: 20.5 → 26.6; under 2 mm by the cut mm²: 72.3 → 83.9; under 45° mm, both halves: 3.5 → 3.9
- nose Field: 11 better, 0 worse
- scalp Loft: 4 better, 0 worse
- scalp Field: 5 better, 1 worse: lip under 30° % of edge: 1.3 → 1.5
- test_bolus_standard Loft: 11 better, 0 worse
- test_bolus_standard Field: 10 better, 0 worse

And in the line's own table: after the body is turned 30 degrees and traced again, the faired line
lands a little further from the first one at the median than the traced line does (eye 0.04 → 0.09
mm, larynx_small 0.03 → 0.07, the rest under 0.05). At its worst point it is closer on three
bodies (ear 0.8 → 0.4 mm, larynx_large 1.0 → 0.8, larynx_small 5.2 → 4.8) and further on three
(chin 0.9 → 1.0, eye 4.6 → 4.8, nose 0.3 → 0.5). A stiff line spreads along the rim a difference
that the trace keeps in one place. Run twice, opened again, and saved and reopened, it is the same
line to the last digit, as before.


### The pull axis moves with the line, by much more than the line does

Several of the movements above, in both directions, are not the line's shape reaching the surface
but the pull axis changing under it. `PartingAxisFit.Choose` searches a cone about the line's
best-fit normal for the direction with the fewest footprint crossings, the least doubling back and
the least steep line, in that order. The best-fit normal hardly notices fairing. The direction the
search settles on does:

| body | fitted normal turns ° | chosen pull axis turns ° | axis off the fitted normal ° | line steeper than 45° to the axis mm | height range along the axis mm |
|---|---|---|---|---|---|
| chin | 0.1 | 4.5 | 8.1 → 12.6 | 11.1 → 12.8 | 33.8 → 38.8 |
| ear | 0.2 | 0.2 | 0.0 → 0.0 | 0.0 → 0.0 | 6.7 → 6.7 |
| eye | 0.1 | 7.0 | 0.0 → 7.0 | 4.4 → 0.0 | 12.4 → 15.5 |
| larynx_large | 0.0 | 0.8 | 14.6 → 14.9 | 190.3 → 198.1 | 105.2 → 106.8 |
| larynx_small | 0.1 | 10.9 | 5.6 → 11.0 | 85.6 → 74.7 | 42.7 → 46.0 |
| nose | 0.1 | 0.1 | 0.0 → 0.0 | 0.0 → 0.0 | 14.5 → 14.2 |
| scalp | 0.0 | 1.4 | 9.6 → 10.3 | 20.0 → 18.4 | 67.9 → 68.0 |
| test_bolus_standard | 0.0 | 0.0 | 0.0 → 0.0 | 0.0 → 0.0 | 13.2 → 12.9 |

On eye the search kept the fitted normal for the trace and tilts 7 degrees for the faired line,
because that takes the last 4.4 mm of steep line away; on larynx_small it tilts 11 degrees instead
of 5.6. A line that moved a quarter of a millimetre on average has turned the whole parting by
several degrees on three of the eight bodies. That is where chin's steeper loft face, chin's
refused marching sweep, and eye's more wedge-shaped loft halves (thin end against thick 0.86 →
0.68) come from: each half's wedge is set by how far the pull leans against the mould. The search
is doing what it was written to do, on scores that step. It is the same sensitivity the "turned 30
degrees" column of the line's consistency table shows. It was not changed here; whoever settles the
pull axis for the thicker wall should know that it is this easily moved.

## At the thicker wall

The same two lines on moulds built again at the wall the owner chose (15 mm and 1.5% of the body's
longest side more, for wall, base and top) are l-03 and l-04. In short: the line is the same line at
either wall, to the last figure the scorecard prints; fairing changes no verdict there; and the loft's
and the height field's faces gain from it about as they do here. The thicker wall itself costs both
surfaces a body or two that they part at the saved wall, with the line faired or not; l-03 has that.

## What the pictures show

Looked at for every body, l-01's sheet beside this one's.

- **`all-bodies-traced-and-faired.jpg`**: the eight bodies, each with its traced line (orange) and
  its faired line (blue) from down the pull axis and from the side. At this scale the two lines of
  a body cannot be told apart, which is the honest summary of how far the line has moved.

- **`<body>-fairing.jpg`** (made by `PartingLineNoiseStudy.FairingPictures`; not a scorecard sheet):
  the same two lines with both creases, whole and then close in at the traced line's four sharpest
  turns, each from onto the wall and from along it. This is where the change is plainest: in the
  close-ups the orange line steps sideways with the crease beside it and the blue one runs through.
  On larynx_large the 88 degree spike on the small rim is cut off. On chin's notch, eye's corner
  and larynx_small's horn the kink the trace makes is rounded and not removed: those are the places
  the line is on its bound.
- **`chin-`, `eye-`, `larynx_small-fairing-stiff-6-whole-wall.jpg`**: the same sheet at a stiff
  length of 6 mm with the whole wall allowed (see "The wall's share" below). Here the blue line is
  visibly the smoother one in the whole views too, and visibly not where the trace is: it runs
  straight across places where the trace follows the wall round a bend.
- **`<body>-flange.jpg`, top row** (the loft, coloured by slope). ear: the steps along the upper
  right of the line have gone and the fan of streaks out from it is fainter; steepest face 49.6 →
  34.3 degrees. eye: the red strip at the lower corner is shorter (72.8 → 52.3 at its steepest) and
  a small red patch at the top stays; the face is a little steeper at the ninetieth percentile (29.8
  → 33.6). larynx_small: both rims are visibly smoother and the red fans below the outer rim are
  about half as many. nose: the lower edge runs smooth where it wobbled. standard: fewer streaks at
  the lower corners, steepest 36.1 → 24.2. chin and scalp: hard to tell apart at this scale; chin's
  face is a little steeper at the median (25.1 → 27.5); its pull axis has moved 4.5 degrees (see
  "The pull axis moves with the line"). larynx_large: the loft refuses on both.
- **`<body>-halves.jpg`** (each half from its mating side). eye: the kink in the cavity's edge at
  the upper corner of the lower half is a smooth curve, and the loft's face has lost most of its
  radial ridges (roughness p99 0.11 → 0.07 mm). The two eye sheets are not from the same direction:
  the pull axis has moved 7 degrees. ear and nose the same in smaller measure (0.09 →
  0.04, 0.07 → 0.04).
- **`<body>-line.jpg`**: the whole views look much as they did, and the line is nearly as red. That
  sheet colours the line by how much it turns in space, full red at 20 degrees, and most of that
  turn is the line rising and falling over the facets, which a line on the facets keeps (l-01).
  The close-up at the sharpest turn shows the difference: 75 → 61 degrees on larynx_small, 77 → 58
  on chin.

Said plainly: a person comparing the two sets side by side sees the improvement in the close-ups,
in the loft's face on ear, eye, larynx_small, nose and standard, and at the kinks in the cavity's
edge. Seen whole and from a distance the line does not look different, and it does not look smooth
in the sense of the brief's five degrees: the facets under it see to that.


## The settings, and what each does

`PartingLineFairingOptions` has four numbers that shape the line. The view uses the defaults.

| option | default, and the view's value | what it is |
|---|---|---|
| `LengthMm` | 3.0 | the stiff length `L` above |
| `WallShare` | 0.5 | the share of the wall's half-width the line may use either side of the middle |
| `SurfaceToleranceMm` | 0 | how far outside the facets the line may float; at 0 it is on them (l-05 tries 0.5) |
| `FacetAllowanceMm` | 0 | an allowance off the facets while solving, taken back at the end; see "What did not work" |

(`MaxIterations`, 400, stops the solver and does not shape the result.)

### The stiff length

At the middle half of the wall, on the body. The scorecard's zigzag by length is in the table under
"The facet allowance".

**turn RMS / steer RMS, degrees at 2 mm**

| body | loop | as traced | L 1.5 | 2.5 | 4 | 6 |
|---|---|---|---|---|---|---|
| chin | 0 | 13.3 / 8.8 | 12.1 / 6.2 | 12.1 / 5.7 | 11.9 / 5.1 | 12.9 / 6.7 |
| ear | 0 | 15.8 / 5.5 | 15.4 / 3.1 | 14.7 / 2.7 | 14.1 / 2.8 | 14.0 / 2.9 |
| eye | 0 | 16.2 / 11.0 | 14.8 / 9.2 | 14.3 / 7.8 | 13.8 / 7.2 | 13.3 / 7.0 |
| larynx_large | 0 | 15.1 / 7.4 | 14.5 / 5.4 | 14.0 / 4.4 | 13.6 / 4.0 | 13.4 / 4.7 |
| larynx_large | 1 | 23.8 / 20.0 | 21.5 / 16.5 | 18.2 / 12.3 | 16.2 / 8.1 | 15.8 / 7.2 |
| larynx_small | 0 | 16.1 / 10.9 | 15.0 / 9.3 | 13.7 / 7.6 | 12.4 / 6.0 | 12.3 / 6.6 |
| larynx_small | 1 | 20.7 / 14.3 | 18.9 / 11.1 | 16.8 / 8.5 | 14.6 / 6.3 | 14.7 / 5.6 |
| nose | 0 | 12.2 / 6.3 | 11.9 / 5.6 | 10.8 / 5.1 | 10.7 / 4.4 | 11.5 / 3.7 |
| scalp | 0 | 5.3 / 2.3 | 5.4 / 2.1 | 5.6 / 1.9 | 5.9 / 1.7 | 5.5 / 2.0 |
| standard | 0 | 10.0 / 4.7 | 9.7 / 3.9 | 9.3 / 2.9 | 8.9 / 1.9 | 8.7 / 1.4 |

**moved from the traced line, mean / max mm; % of length outside the wall; points on the bound**

| body | loop | L 1.5 | 2.5 | 4 | 6 |
|---|---|---|---|---|---|
| chin | 0 | 0.040 / 0.686; 0.0; 0 | 0.090 / 0.971; 0.0; 2 | 0.207 / 1.489; 0.0; 4 | 0.424 / 1.721; 0.0; 10 |
| ear | 0 | 0.032 / 0.191; 0.0; 0 | 0.093 / 0.762; 0.0; 0 | 0.184 / 0.775; 0.0; 0 | 0.308 / 0.996; 0.0; 0 |
| eye | 0 | 0.051 / 0.907; 0.0; 4 | 0.126 / 1.087; 0.0; 4 | 0.297 / 1.114; 0.0; 6 | 0.555 / 1.472; 0.0; 11 |
| larynx_large | 0 | 0.051 / 1.061; 0.4; 2 | 0.119 / 1.424; 0.2; 5 | 0.227 / 2.028; 0.2; 12 | 0.374 / 2.007; 0.2; 29 |
| larynx_large | 1 | 0.054 / 0.307; 3.3; 3 | 0.129 / 0.589; 4.3; 2 | 0.332 / 0.989; 4.3; 4 | 0.511 / 1.234; 4.3; 8 |
| larynx_small | 0 | 0.068 / 1.054; 0.0; 4 | 0.196 / 1.727; 0.0; 5 | 0.355 / 2.103; 0.0; 12 | 0.518 / 2.374; 0.0; 17 |
| larynx_small | 1 | 0.097 / 0.407; 0.0; 0 | 0.253 / 0.979; 0.0; 0 | 0.462 / 1.827; 0.0; 5 | 0.561 / 1.861; 0.0; 8 |
| nose | 0 | 0.030 / 0.163; 0.0; 0 | 0.084 / 0.447; 0.0; 0 | 0.199 / 0.740; 0.0; 0 | 0.431 / 1.257; 0.0; 4 |
| scalp | 0 | 0.009 / 0.163; 0.0; 0 | 0.028 / 0.372; 0.0; 0 | 0.074 / 0.713; 0.0; 0 | 0.132 / 1.050; 0.0; 1 |
| standard | 0 | 0.025 / 0.171; 0.0; 0 | 0.082 / 0.423; 0.0; 0 | 0.185 / 0.674; 0.0; 0 | 0.292 / 1.064; 0.0; 0 |

Steer falls as the length grows up to 4 mm and the line moves in proportion: at 4 mm it has moved
about one and a half times as far as at 3 mm and rests on its bound at more places (larynx_small's
outer rim at 12 points for 7), for a steer that is 0.1 to 0.7 degrees lower on the large rims and
1.3 to 2.6 lower on the two small ones (ear's is 0.2 higher). By 6 mm chin and larynx_large's outer
rim steer more again, because the line is by then on its bound at ten and at twenty-nine places.
3 mm was chosen as the shortest length that is well clear of the lengths at which the `chin_bolus`
fixture is left with a sliver (under "What did not work"). 4 mm would also serve; it is the
owner's choice if a smoother line is worth a line further from the trace.

### The wall's share: the bound as a parameter

How far from the middle of the wall the line may go is `WallShare`: 0.25 is the middle quarter,
0.5 the middle half, 1 the whole wall between the creases, 2 as far again outside it. At the view's
length the bound hardly acts: the line reaches it at a handful of points and the share changes the
figures by tenths.

**turn RMS / steer RMS, degrees at 2 mm**

| body | loop | as traced | share 0.25 | 0.5 | 1 | 2 |
|---|---|---|---|---|---|---|
| chin | 0 | 13.3 / 8.8 | 12.5 / 6.0 | 11.8 / 5.3 | 11.5 / 5.0 | 11.5 / 5.0 |
| ear | 0 | 15.8 / 5.5 | 14.6 / 2.5 | 14.6 / 2.6 | 14.6 / 2.6 | 14.6 / 2.6 |
| eye | 0 | 16.2 / 11.0 | 15.2 / 8.4 | 14.1 / 7.7 | 12.4 / 5.5 | 12.4 / 5.5 |
| larynx_large | 0 | 15.1 / 7.4 | 14.0 / 4.5 | 14.0 / 4.3 | 13.5 / 4.1 | 13.5 / 4.0 |
| larynx_large | 1 | 23.8 / 20.0 | 17.4 / 11.3 | 17.1 / 10.7 | 17.0 / 10.3 | 17.0 / 10.5 |
| larynx_small | 0 | 16.1 / 10.9 | 13.9 / 7.8 | 13.1 / 6.5 | 12.9 / 6.2 | 12.9 / 6.1 |
| larynx_small | 1 | 20.7 / 14.3 | 17.1 / 8.8 | 16.2 / 7.6 | 16.2 / 7.6 | 16.2 / 7.6 |
| nose | 0 | 12.2 / 6.3 | 10.7 / 4.9 | 10.7 / 4.7 | 10.7 / 4.7 | 10.7 / 4.7 |
| scalp | 0 | 5.3 / 2.3 | 5.8 / 1.8 | 5.8 / 1.8 | 5.8 / 1.8 | 5.8 / 1.8 |
| standard | 0 | 10.0 / 4.7 | 9.2 / 2.6 | 9.2 / 2.6 | 9.2 / 2.6 | 9.2 / 2.6 |

**moved from the traced line, mean / max mm; % of length outside the wall; points on the bound**

| body | loop | share 0.25 | 0.5 | 1 | 2 |
|---|---|---|---|---|---|
| chin | 0 | 0.119 / 1.080; 0.0; 6 | 0.131 / 1.089; 0.0; 2 | 0.147 / 1.645; 0.0; 0 | 0.147 / 1.645; 0.0; 0 |
| ear | 0 | 0.119 / 0.673; 0.0; 2 | 0.124 / 0.769; 0.0; 0 | 0.124 / 0.769; 0.0; 0 | 0.124 / 0.769; 0.0; 0 |
| eye | 0 | 0.182 / 0.769; 0.0; 8 | 0.175 / 1.095; 0.0; 4 | 0.236 / 1.530; 0.0; 0 | 0.236 / 1.530; 0.0; 0 |
| larynx_large | 0 | 0.142 / 1.481; 0.2; 39 | 0.161 / 1.674; 0.2; 10 | 0.172 / 2.367; 0.4; 2 | 0.175 / 2.283; 0.4; 1 |
| larynx_large | 1 | 0.165 / 0.758; 4.3; 4 | 0.177 / 0.734; 4.3; 3 | 0.186 / 0.846; 4.3; 1 | 0.195 / 0.850; 4.3; 0 |
| larynx_small | 0 | 0.200 / 1.721; 0.0; 22 | 0.250 / 1.874; 0.0; 7 | 0.281 / 2.435; 0.0; 1 | 0.286 / 2.465; 0.0; 0 |
| larynx_small | 1 | 0.269 / 0.962; 0.0; 13 | 0.323 / 1.106; 0.0; 1 | 0.330 / 1.253; 0.0; 0 | 0.330 / 1.253; 0.0; 0 |
| nose | 0 | 0.118 / 0.604; 0.0; 2 | 0.124 / 0.550; 0.0; 0 | 0.124 / 0.550; 0.0; 0 | 0.124 / 0.550; 0.0; 0 |
| scalp | 0 | 0.043 / 0.542; 0.0; 0 | 0.043 / 0.542; 0.0; 0 | 0.043 / 0.542; 0.0; 0 | 0.043 / 0.542; 0.0; 0 |
| standard | 0 | 0.116 / 0.485; 0.0; 1 | 0.117 / 0.485; 0.0; 0 | 0.117 / 0.485; 0.0; 0 | 0.117 / 0.485; 0.0; 0 |

At a stiff length of 6 mm the share is what decides the line:

**turn RMS / steer RMS, degrees at 2 mm**

| body | loop | as traced | share 0.25 | 0.5 | 1 | 2 |
|---|---|---|---|---|---|---|
| chin | 0 | 13.3 / 8.8 | 13.1 / 4.7 | 12.9 / 6.7 | 9.3 / 4.7 | 9.3 / 4.5 |
| ear | 0 | 15.8 / 5.5 | 13.8 / 2.6 | 14.0 / 2.9 | 14.0 / 2.9 | 14.0 / 2.9 |
| eye | 0 | 16.2 / 11.0 | 14.6 / 8.5 | 13.3 / 7.0 | 10.8 / 4.1 | 10.8 / 4.1 |
| larynx_large | 0 | 15.1 / 7.4 | 13.7 / 4.4 | 13.4 / 4.7 | 12.5 / 4.0 | 12.3 / 3.5 |
| larynx_large | 1 | 23.8 / 20.0 | 16.2 / 8.5 | 15.8 / 7.2 | 15.9 / 6.6 | 15.6 / 5.3 |
| larynx_small | 0 | 16.1 / 10.9 | 13.4 / 7.8 | 12.3 / 6.6 | 11.2 / 4.4 | 11.2 / 4.3 |
| larynx_small | 1 | 20.7 / 14.3 | 16.9 / 8.3 | 14.7 / 5.6 | 14.5 / 4.7 | 14.5 / 4.7 |
| nose | 0 | 12.2 / 6.3 | 10.6 / 4.4 | 11.5 / 3.7 | 11.0 / 3.5 | 11.0 / 3.5 |
| scalp | 0 | 5.3 / 2.3 | 5.7 / 1.9 | 5.5 / 2.0 | 5.5 / 2.0 | 5.5 / 2.0 |
| standard | 0 | 10.0 / 4.7 | 8.8 / 1.4 | 8.7 / 1.4 | 8.7 / 1.4 | 8.7 / 1.4 |

**sharpest turn / sharpest steer, degrees**

| body | loop | as traced | share 0.25 | 0.5 | 1 | 2 |
|---|---|---|---|---|---|---|
| chin | 0 | 73.3 / 61.6 | 50.9 / 18.7 | 52.6 / 41.4 | 46.7 / 18.1 | 48.2 / 13.7 |
| ear | 0 | 68.9 / 25.4 | 49.8 / 14.1 | 49.9 / 17.7 | 49.9 / 17.7 | 49.9 / 17.7 |
| eye | 0 | 63.3 / 52.7 | 47.0 / 40.9 | 50.2 / 28.3 | 43.7 / 14.7 | 43.7 / 14.7 |
| larynx_large | 0 | 53.4 / 51.5 | 60.2 / 30.7 | 57.4 / 42.9 | 66.1 / 21.7 | 59.6 / 16.2 |
| larynx_large | 1 | 87.8 / 86.7 | 46.2 / 23.1 | 47.4 / 19.3 | 44.2 / 20.9 | 44.5 / 16.9 |
| larynx_small | 0 | 61.3 / 64.7 | 60.1 / 61.3 | 44.8 / 43.9 | 33.9 / 16.2 | 34.5 / 16.1 |
| larynx_small | 1 | 57.4 / 45.0 | 46.1 / 34.2 | 45.1 / 22.3 | 46.2 / 15.2 | 46.2 / 15.2 |
| nose | 0 | 27.9 / 17.9 | 27.7 / 16.7 | 28.8 / 12.4 | 27.8 / 9.4 | 27.8 / 9.4 |
| scalp | 0 | 34.5 / 11.7 | 52.6 / 10.0 | 51.9 / 10.9 | 51.8 / 9.9 | 51.8 / 9.9 |
| standard | 0 | 36.8 / 16.8 | 29.5 / 5.6 | 30.5 / 3.9 | 30.5 / 3.9 | 30.5 / 3.9 |

**moved from the traced line, mean / max mm; % of length outside the wall; points on the bound**

| body | loop | share 0.25 | 0.5 | 1 | 2 |
|---|---|---|---|---|---|
| chin | 0 | 0.317 / 2.542; 0.0; 14 | 0.424 / 1.721; 0.0; 10 | 0.677 / 2.758; 0.0; 2 | 0.694 / 2.767; 0.0; 0 |
| ear | 0 | 0.246 / 0.702; 0.0; 10 | 0.308 / 0.996; 0.0; 0 | 0.308 / 0.996; 0.0; 0 | 0.308 / 0.996; 0.0; 0 |
| eye | 0 | 0.354 / 0.781; 0.0; 19 | 0.555 / 1.472; 0.0; 11 | 0.782 / 2.413; 0.0; 0 | 0.782 / 2.413; 0.0; 0 |
| larynx_large | 0 | 0.284 / 1.274; 0.4; 73 | 0.374 / 2.007; 0.2; 29 | 0.526 / 2.990; 0.4; 7 | 0.554 / 4.356; 0.8; 1 |
| larynx_large | 1 | 0.321 / 1.080; 4.3; 18 | 0.511 / 1.234; 4.3; 8 | 0.574 / 2.016; 3.3; 1 | 0.685 / 2.172; 6.5; 0 |
| larynx_small | 0 | 0.308 / 2.497; 0.0; 42 | 0.518 / 2.374; 0.0; 17 | 0.704 / 4.119; 0.0; 2 | 0.721 / 4.306; 0.0; 0 |
| larynx_small | 1 | 0.343 / 0.974; 0.0; 30 | 0.561 / 1.861; 0.0; 8 | 0.663 / 2.567; 0.0; 1 | 0.669 / 2.645; 0.0; 0 |
| nose | 0 | 0.279 / 0.875; 0.0; 11 | 0.431 / 1.257; 0.0; 4 | 0.459 / 1.585; 0.0; 0 | 0.459 / 1.585; 0.0; 0 |
| scalp | 0 | 0.118 / 0.803; 0.0; 4 | 0.132 / 1.050; 0.0; 1 | 0.133 / 1.078; 0.0; 0 | 0.133 / 1.078; 0.0; 0 |
| standard | 0 | 0.289 / 1.067; 0.0; 1 | 0.292 / 1.064; 0.0; 0 | 0.292 / 1.064; 0.0; 0 | 0.292 / 1.064; 0.0; 0 |

The scorecard's zigzag (degrees per 100 mm, whole line) for the same settings:

| body | as traced | view: L 3, share 0.5 | L 6, share 0.5 | L 6, share 1 | L 6, share 2 |
|---|---|---|---|---|---|
| chin | 151 | 119 | 123 | 88 | 87 |
| ear | 310 | 278 | 274 | 274 | 274 |
| eye | 196 | 160 | 137 | 85 | 85 |
| larynx_large | 289 | 208 | 196 | 179 | 178 |
| larynx_small | 338 | 220 | 194 | 180 | 176 |
| nose | 171 | 131 | 133 | 133 | 133 |
| scalp | 41 | 34 | 30 | 30 | 30 |
| test_bolus_standard | 212 | 175 | 164 | 164 | 164 |

Read together: with the whole wall allowed and a length of 6 mm the steer falls to 4 to 5 degrees RMS
on chin, eye and larynx_small (from 5 to 8 at the view's setting) and the zigzag on chin and eye by
a further quarter and a half; the line is then up to 2.4 to 4.1 mm from the trace on those bodies,
still between the creases. ear, scalp and the standard bolus do not respond to the share once it is
the middle half or more, and nose barely: their lines hardly reach the bound. No setting takes any
of the line's length out of the wall on eight of the ten loops. On larynx_large the share outside is 0.2 to 0.8% of the outer rim and
3.3 to 6.5% of the small rim, about the same at every setting, for the reason under "Not reached".
Whether a line that leaves the trace by millimetres to run straighter is wanted is the owner's
decision; the view stays at the middle half and 3 mm, where the line is the traced one made fair.
Only the line was measured at these other settings, not the surfaces made from it.

### The facet allowance

The scorecard's line-noise measures on the whole line, at lengths from 2.5 to 4 mm with and
without an allowance (these are from the build before the defaults were changed; the solver is the
same):

**zigzag, degrees per 100 mm**

| body | as traced | L 2.5, allowance 0.5 | L 2.5, none | L 3, none | L 3, 0.1 | L 3, 0.25 | L 3.5, none | L 4, none |
|---|---|---|---|---|---|---|---|---|
| chin | 151 | 132 | 125 | 119 | 124 | 131 | 118 | 119 |
| ear | 310 | 292 | 282 | 278 | 281 | 293 | 276 | 274 |
| eye | 196 | 173 | 165 | 160 | 167 | 171 | 159 | 155 |
| larynx_large | 289 | 241 | 221 | 208 | 216 | 226 | 201 | 200 |
| larynx_small | 338 | 253 | 235 | 220 | 223 | 234 | 208 | 197 |
| nose | 171 | 145 | 134 | 131 | 135 | 142 | 128 | 128 |
| scalp | 41 | 35 | 35 | 34 | 34 | 34 | 32 | 31 |
| test_bolus_standard | 212 | 183 | 180 | 175 | 176 | 178 | 171 | 168 |

At either length the zigzag is least with no allowance, on every body. It also falls with length,
by less at each step.

## What did not work

- **Splitting the problem with multipliers (ADMM).** It never settled. A body here is a slab five
  to ten millimetres thick, and the nearest surface to a point a couple of millimetres under one
  skin is as often the other skin; the multipliers then pull one way and the other in turn. The
  solve now steps a millimetre at most between projections and stiffens a spring instead.
- **An allowance off the facets while fairing, put back afterwards.** This was the default at
  first (0.5 mm, at a stiff length of 2.5 mm): the curve was found within half a millimetre of the
  facets and each point then put on its nearest facet. It lowers the sharpest turn the line makes
  over an edge of the body (chin 54 to 40 degrees, ear 66 to 50). But the putting back is one last
  move that nothing makes fair. On the scorecard's zigzag measure every body is better with no
  allowance than with any (the table under "The facet allowance" above), and on the `chin_bolus.stl`
  fixture the view's own recipe was left with a sliver of mould between the halves that three
  passes of the cut's own correction could not clear, so the view's end-to-end test refused the
  split. With no allowance the sliver never forms. The option stays (`FacetAllowanceMm`), at zero.
- **Shorter stiff lengths.** At 1.5 and 2 mm the same sliver forms and is not cleared, whatever the
  allowance. At 2.5 mm it depends on the allowance (clear at 0.25 mm and under, not at 0.35 and
  over). From 2.75 to 6 mm it never forms at any allowance or wall share tried. 3 mm is inside that
  range and not on its edge.
- **Longer stiff lengths.** At 4 mm the line moves about one and a half times as far from the
  trace as at 3 mm and runs on its bound at more places (larynx_small's outer rim 7 points to 12),
  for a steer that is a few tenths of a degree lower on the large rims and one to three degrees
  lower on the two small ones. At 6 mm it is the wall's share that decides the line, not the
  stiffness; that is the trade shown under "The wall's share" above. Neither is wrong; they are
  further from the trace than the view goes without the owner asking for it.
- **Fairing the creases, or the middle between them, before reading the wall.** The idea was that
  the wall's own middle is jagged and the bound inherits it. It made no measurable difference to
  the line (eye 8.8 to 9.0 degrees of steer, larynx_small 9.8 to 10.6) and it made "half of the
  wall" mean half of something other than the wall that is there. Taken out.
- **A bound that centres the line again.** Drawn about the wall's middle alone, the bound dragged
  the line up to 2 mm sideways wherever two creases run together (larynx_small's horn, eye's
  corner) and left a kink at each end of the drag. The bound is now never inside where the trace
  already runs.
- **Putting the fair curve back down the wall's own facing** instead of at the nearest point. It
  steered less on the regular rims and kinked on the irregular ones (eye 43.7 against 32.8 degrees
  at worst, standard 25.0 against 10.0). Taken out.
- **Setting aside narrow readings of the wall.** Stations where the wall read under a third of its
  usual width were at first left without a bound, as bad readings. That let the line out of the
  wall on larynx_large's small rim, so narrow readings are bounds again and only readings over
  three times the usual width are set aside.

## Not reached

- **"Turn RMS under about 5 degrees at 2 mm" is not reached on any body, and cannot be by a line
  that lies on these facets.** The faired lines turn 5.8 (scalp) to 17.1 degrees RMS. l-01 measured
  why: a perfectly smooth curve put on the body turns 6 to 18 degrees RMS, all of it along the
  surface normal. What fairing on the body removes
  is the steer, the part of the turn that moves the line from side to side on the wall; the table
  above gives both. Letting the line float outside the facets removes most of the rest (l-05).
- **Four points of larynx_large's small rim end outside the wall** (4.3% of that loop's length; no
  other loop has any that the trace did not already have). The trace makes a spike of about 88
  degrees into a neck there, where the two creases tangle. The fair line cuts the spike: those
  four points end 1.3 to 2.2 mm from where each was traced (and under 0.75 mm from the traced line,
  which doubles back there), at a place where the wall reads 1.7 to 2.0 mm wide; the bound each was held to is the one read at its own station, where the wall is 4.8 to
  6.2 mm wide. `PartingLineNoiseStudy.WhereTheLineLeavesTheWall` lists them. A bound read where the
  point ends up, and not where it started, would hold them; it is not done.
- **The sharpest steer on five loops is still over 25 degrees** (chin 25, eye 32, larynx_large 26
  and 34, larynx_small's outer rim 36). Whether each of those points is on its bound was not
  checked one by one; `SharpTurnsLeft` sorts the turns that are over 25 degrees in space, and a
  steer can be larger than the turn it is part of where the line runs over a sharp edge of the body.
- **Nothing was done about the line's consistency under a turn of the body.** It was not made
  worse by much or better by much (the last paragraph of "What got worse").

## Kept

Yes, as the view's recipe, with the record default left at no fairing. It is kept for the steer
(down a fifth to a half on every loop), for the loft's face (ripple p99 down on every body, by
more than a third on ear, eye, larynx_small and the standard bolus) and because no gate moves on
the two surfaces the view defaults to and offers first. It is not the smooth line the brief asked
for: on the body the turn in space stays at 6 to 17 degrees RMS, and by eye the difference is in
the close-ups and in the loft's face, not in the line seen whole. What would be visibly smoother is
one of two things the owner has to choose, a line that floats off the facets (l-05) or a stiffer
line allowed the whole wall ("The wall's share" above); both are options already, neither is on.
