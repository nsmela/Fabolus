# a-03 held to the nearest point of the line

Track A. Height-field sweep only, all eight bodies (`--sweep HeightField`), compared against a-01. The
other sweeps' code has not changed since a-01. Code: commit `f052db9`.

Run with `FABOLUS_HEIGHTFIELD_LINE_TOLERANCE=0`. The recipe in the code stays at a-01's setting (null: the
loosest hold), because this attempt is not kept.

## Idea

In a-01 a node beside the line is held within the range of heights the line has within a cell of it. Where
the line climbs that range is wide, so the surface meets the body's skin a fraction of a millimetre off the
traced line (mean 0.07-0.81 mm). Hold each corner of a cell the line crosses to the line's height at the
point of the line nearest that corner instead: a facet whose corners all take their height from one stretch
of line passes through the line and crosses it level.

## What changed

- `HeightFieldOptions.LineToleranceMm` / `PartingMeshParameters.HeightFieldLineToleranceMm` (`double?`,
  default null). Null is a-01's hold. A number holds a node within that many mm of the line's height at
  the nearest point, never looser than a-01's range; 0 is the line itself.
- `HeightFieldParting.HoldToLine`: the nearest point of the line to each node, seen along the axis. Where
  two separate stretches of line pass one node (the footprint crossing itself, one loop over another) the
  node is left free between them.
- `LimitsFromLine(..., lineToleranceMm)`.
- Scorecard: `FABOLUS_HEIGHTFIELD_LINE_TOLERANCE`; the height-field table says how the line is held, and
  shows beside "% outside the rim wall" what the same test makes of the traced line itself.
- Unit test `Solve_WithNoLineTolerance_PassesThroughTheLineItself`.

## Result

Held to the line itself (tolerance 0, this folder), and from the probe at 0.25 and 0.5 mm:

| body | verdict at 0 (0.25, 0.5) | % past 45°: a-01 → 0 (0.25, 0.5) | off the traced line, mean mm: a-01 → 0 (0.25, 0.5) | parted along mm: a-01 → 0 (traced) |
|---|---|---|---|---|
| chin | **REFUSE, 2 slivers** (PASS, PASS) | 8.4 → 10.6 (8.3, 8.3) | 0.24 → 0.20 (0.23, 0.24) | 302 → 328 (292) |
| ear | PASS | 0.1 → 0.4 (0.1, 0.1) | 0.11 → 0.07 (0.11, 0.11) | 266 → 266 (260) |
| eye | PASS | 2.1 → 2.2 (1.8, 1.8) | 0.19 → 0.14 (0.20, 0.20) | 178 → 182 (175) |
| larynx_large | **REFUSE, 24 slivers** (REFUSE, REFUSE) | 33.1 → 37.3 (37.0, 36.9) | 0.81 → 2.14 (2.31, 2.38) | 1029 → 1606 (972) |
| larynx_small | **REFUSE, 5 slivers** (REFUSE, REFUSE) | 14.8 → 15.8 (14.7, 14.6) | 0.38 → 0.44 (0.48, 0.50) | 520 → 785 (499) |
| nose | PASS | 0.4 → 0.7 (0.3, 0.2) | 0.19 → 0.05 (0.15, 0.19) | 170 → 171 (170) |
| scalp | **REFUSE, 6 slivers** (PASS, PASS) | 9.2 → 11.4 (9.4, 9.3) | 0.17 → 0.08 (0.10, 0.12) | 504 → 521 (500) |
| standard | PASS | 0 → 0 | 0.07 → 0.02 (0.07, 0.07) | 415 → 416 (415) |

Turned over, doubled over and pull overlap stay 0 on every body.

It does what it was meant to on the gentle bodies: nose, standard, scalp and ear are parted within a few
hundredths of a millimetre of the traced line. It costs slope everywhere (the surface now carries the
line's own jitter and the full corner of every climb, where a-01 rounds them off), and it breaks the four
bodies with a steep rim. The length the body is parted along says why: 1606 mm against a traced 972 on
larynx_large. A surface that crosses the line level leaves the body wherever the body's edge is not level
there, and where the rim is on a steep wall it weaves in and out of the skin, leaving slivers of mould
between the halves. The checked route refuses them, which is right.

A new reading that matters for a-01 too: the traced line itself scores 3.5-58% "outside the rim wall" by
the scorecard's test (larynx_small 57.8, standard 15.1, eye 14.5), because the crease pairs do not cover
the whole line. So a-01's 62% on larynx_small was the test, not the surface: against the traced line's own
figure the realised line is level with it on every body (a-01 62 vs 58, here 50 vs 58).

## Kept?

No. The recipe keeps the loosest hold. The option stays, off: it is the dial between a flatter face and a
line parted exactly where it was traced, and at 0.25 mm it is safe on the six bodies without a steep rim
(scalp 0.17 → 0.10 mm off the line at the same slope).

## What a version that worked on a steep rim would need

Each held node clamped into the body's own two skins straight above and below it (a ray along the axis),
so that holding it to the line cannot put it outside the body. Not done: a-01 already passes all eight, and
slope ranks above rim departure in what this track was asked for.

## Next

a-04: Track C's axis under this surface. Also taken up while this ran: splitting each grid cell along its
flatter diagonal, which is what Track B's membrane does and mine did not.
