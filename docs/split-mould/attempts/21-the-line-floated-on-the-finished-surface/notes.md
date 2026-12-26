# 21 the line floated half a millimetre, on the finished surface

[l-05](../l-05-float-half-a-millimetre/notes.md) again, now that the surface is settled: the fair
line allowed to lie up to half a millimetre outside the body's facets, never inside them
(`FABOLUS_LINE_FAIRING="3,0.5,0.5"`), everything else as the view has it. Height field, all eight
bodies, every mould built again at 15 mm plus 1.5% of the body's longest side. Laid against
[20-round-2-combined](../20-round-2-combined/notes.md), which is the same commit with the line on
the body (`scorecard-delta.md`).

**This is not the view's setting.** It is recorded so that the choice can be made on finished
halves: whether a parting line may leave the body's surface at all is the owner's to decide.

All eight part into two closed halves, as before.

## What it looks like

- **larynx_small** (`larynx_small-halves.jpg` beside the one in 20-round-2-combined): the edge of
  the cavity is visibly rounder. The small kinks along the outer loop and round the island are
  gone or shallower on both halves. The patches of thin mould beside the two channels and at the
  flap at the top of the cavity are where they were and about as large.
- **larynx_large** (`larynx_large-line.jpg`): fewer stretches of the line are marked as sharp turns,
  and the sharpest is 42 degrees where it was 56. At the size of a whole half the difference is
  slight; the ragged places at the cavity are still ragged.
- **ear**: at the size of a half, nothing to tell apart. The scallops along the top of its cavity
  are the body's own facets and are in both pictures.
- **chin, scalp, nose, eye, the standard body** were not laid side by side; their figures are below.

## Figures

The line on the body -> floated. Upper half / lower half where there are two figures.

| body | sharp turns in the line | zigzag, deg per 100 mm | wobble RMS, mm | cut edge off the traced line, mean mm | under 1 mm by the cut against the cavity, mm2 | against a channel, mm2 | thin end, share of the wall | crumbs at the first cut |
|---|---|---|---|---|---|---|---|---|
| chin | 10 -> 8 | 122 -> 47 | 0.237 -> 0.216 | 0.08 -> 0.20 | 75 / 327 -> 72 / 338 | 0 / 0 -> 0 / 0 | 0.87 / 0.55 -> 0.86 / 0.56 | 0 -> 0 |
| ear | 19 -> 6 | 278 -> 126 | 0.254 -> 0.202 | 0.06 -> 0.23 | 0 / 5 -> 0 / 8 | 0 / 0 -> 0 / 0 | 1.07 / 0.92 -> 1.07 / 0.92 | 0 -> 0 |
| eye | 9 -> 7 | 161 -> 84 | 0.289 -> 0.272 | 0.07 -> 0.24 | 41 / 23 -> 72 / 17 | 0 / 101 -> 0 / 134 | 0.98 / 1.14 -> 0.97 / 1.14 | 0 -> 0 |
| larynx_large | 63 -> 28 | 200 -> 104 | 0.283 -> 0.251 | 0.67 -> 0.77 | 508 / 157 -> 544 / 160 | 20 / 30 -> 20 / 31 | 0.82 / 0.84 -> 0.81 / 0.83 | 1 -> 0 |
| larynx_small | 37 -> 11 | 223 -> 105 | 0.278 -> 0.248 | 0.22 -> 0.36 | 265 / 85 -> 283 / 74 | 110 / 19 -> 128 / 16 | 1.23 / 0.94 -> 1.22 / 0.94 | 5 -> 4 |
| nose | 11 -> 1 | 131 -> 44 | 0.236 -> 0.208 | 0.05 -> 0.19 | 0 / 5 -> 0 / 4 | 0 / 0 -> 0 / 0 | 1.05 / 1.24 -> 1.05 / 1.24 | 0 -> 0 |
| scalp | 2 -> 3 | 34 -> 8 | 0.118 -> 0.107 | 0.02 -> 0.08 | 403 / 0 -> 396 / 0 | 0 / 0 -> 0 / 0 | 0.95 / 0.93 -> 0.95 / 0.93 | 0 -> 0 |
| standard | 13 -> 2 | 175 -> 54 | 0.167 -> 0.127 | 0.02 -> 0.15 | 0 / 5 -> 0 / 4 | 0 / 0 -> 0 / 0 | 1.02 / 1.08 -> 1.01 / 1.08 | 0 -> 0 |

## What it buys and what it costs

- **The line turns far less often.** Sharp turns fall by half or more on six bodies (larynx_large
  63 to 28, larynx_small 37 to 11, ear 19 to 6, nose 11 to 1), and the zigzag by half or more on
  all eight.
- **The yardstick still calls the line noisy on six bodies.** Its wobble, the measure that word
  goes by, falls by about a tenth and stays over 0.2 mm on the same six; ear, nose and chin are
  now just over.
- **The half's edge at the cavity is no longer on the line.** A line in the air has no skin under
  it, so the body is parted where the surface meets the skin beside it: 0.15 to 0.24 mm from the
  line on average on the six bodies where it was under a tenth.
- **A little more thin mould on three bodies**: eye's upper half 41 to 72 mm2 against the cavity
  and 101 to 134 beside its pour channel; larynx_large's upper half 508 to 544; larynx_small's
  upper half 265 to 283 and 110 to 128 beside a channel. chin, scalp, ear, nose and the standard
  body are within a few square millimetres.
- Thin ends do not move (0.01 of a wall at most). The outer edge under 60 degrees is 3 mm longer
  on larynx_large's upper half (47 to 50) and 1 mm on chin's lower. The face's roughness is within
  0.005 mm.
