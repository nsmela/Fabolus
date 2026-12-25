# a-02 let go of the line where it is steep

Track A. Height-field sweep only, all eight bodies (`--sweep HeightField`); the other sweeps' code is
untouched since a-01, where they matched the baseline cell for cell. Compared against a-01.

Run with `FABOLUS_HEIGHTFIELD_SLOPE=45 FABOLUS_HEIGHTFIELD_HOLD=0`: the recipe in the code stays at the
a-01 setting (line held), because this attempt is not kept.

## Idea

a-01's surface is as steep as the line it is held to. Two ways to get under that were built as options and
measured:

1. **Charge slope past a limit more heavily, line still held** (`HeightFieldMaxSlopeDeg` below 90). The
   surface cannot be flatter than the line at the line, but it might spread a climb over more of the face.
2. **Let go of the line** (`HeightFieldHoldLine = false`). The hold on the line and the skins is limited to
   the pull of a bend at the slope limit, so where holding on would be steeper the surface leaves the line
   and parts the body somewhere else. This is the trade the owner has not approved, so it is an option,
   off by default, and what it costs is measured: how far from the traced line the body is really parted.

## What changed

- `HeightFieldOptions.HoldLine` / `PartingMeshParameters.HeightFieldHoldLine` (default true), split out
  of `MaxSlopeDeg`, which until now did both jobs at once. Defaults give a-01's surface exactly.
- Scorecard: `FABOLUS_HEIGHTFIELD_HOLD`, and a "held to the line" column in the height-field table.
- `HeightFieldProbe` prints the mating-face slope and the share of the realised line more than 1 mm off.

## Result

### 1. Slope charged past 45°, line held (probe, not a scorecard run)

| body | % past 45°: a-01 → charged | p90 ° |
|---|---|---|
| chin | 8.4 → 8.6 | 42.8 → 43.0 |
| ear | 0.1 → 0.1 | 9.7 → 9.7 |
| eye | 2.1 → 2.2 | 25.1 → 25.0 |
| larynx_large | 33.1 → 34.7 | 67.7 → 67.4 |
| larynx_small | 14.8 → 17.0 | 49.1 → 50.2 |
| nose | 0.4 → 0.4 | 30.2 → 30.2 |
| scalp | 9.2 → 10.7 | 44.1 → 45.7 |
| standard | 0 → 0 | 12.5 → 12.5 |

Nothing gained, a little lost. Spreading a climb the line forces lowers the very steepest faces (max drops
a few degrees) and pushes more area up to the limit. The plain membrane is already close to the least area
past 45° a surface held to this line can have. Verdicts unchanged (PASS everywhere).

### 2. Line let go at 45° (this folder's scorecard) and at 60° (probe)

| body | verdict | % past 45°: a-01 → 45° (60°) | max ° a-01 → 45° | off the traced line mean / max mm: a-01 → 45° (60°) | % of length past 3 mm, 45° |
|---|---|---|---|---|---|
| chin | PASS | 8.4 → 5.4 (7.7) | 73.2 → 53.8 | 0.24 / 2.2 → 0.34 / 3.3 (0.26 / 2.5) | 1.1 |
| ear | PASS | 0.1 → 0 (0) | 48.8 → 31.4 | 0.11 / 1.1 → same | 0 |
| eye | PASS | 2.1 → 1.2 (1.9) | 68.3 → 50.2 | 0.19 / 1.7 → 0.19 / 1.4 | 0 |
| larynx_large | **REFUSE (speck)** | 33.1 → 28.2 (32.4) | 87.6 → 68.4 | 0.81 / 6.5 → 2.42 / 20.7 (2.51 / 20.0) | 21.2 |
| larynx_small | **REFUSE (speck)** | 14.8 → 9.7 (12.2) | 77.5 → 57.8 | 0.38 / 3.3 → 1.74 / 20.3 (1.28 / 18.5) | 10.6 |
| nose | PASS | 0.4 → 0.1 (0.2) | 51.6 → 45.8 | 0.19 / 0.7 → same | 0 |
| scalp | **REFUSE (3 specks)** | 9.2 → 29.1 (14.7) | 70.8 → 87 | 0.17 / 1.6 → 8.3 / 52.5 (2.57 / 25.9) | 41.5 |
| standard | PASS | 0 → 0 | 42.1 → 35.5 | 0.07 / 0.4 → same | 0 |

Turned over, doubled over and pull overlap stay 0 on every body: that is the height field, not the setting.

On the five gentle bodies it does what it says, for little: chin loses a third of its steep area for 1.4%
more of its length past 1 mm off the line. On the three bodies it was meant for it fails. The hold that
is limited is the hold on both skins as well as on the line, so the surface does not just step off the rim:
on scalp it breaks out through the body's skin well inside the rim (see `scalp-flange.jpg`, the red
islands) and cuts a window in the cast; on the larynx bodies it leaves slivers of mould between the halves,
which the checked route refuses. 60° is no better: the same three are refused.

## Kept?

No. The recipe stays with the line held and no slope charge. Both options stay in the code, off, since
they are the explicit and measured form of the trade.

## What a version that worked would need

Only the line may be let go of, never a skin away from the rim: limit the hold within a band of the line
and keep it absolute elsewhere, and refuse to leave where the result would leave a sliver. Not done here:
the owner has not approved parting off the rim, and the two things that are still in hand (holding to the
line exactly, and the axis) do not need it.

## Next

a-03: hold the surface to the line's height at the nearest point of the line, node by node, instead of
anywhere within the range of heights the line has within a cell. That should bring the realised line onto
the traced one and make the surface cross the line level, so it is no steeper beside the line than the line
climbs.
