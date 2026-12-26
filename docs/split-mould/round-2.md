# Split-mould optimisation, round 2: where it stands

Round 1 ([`results.md`](results.md)) ended with a height field that passed every gate on all eight
bodies. The owner turned the moulds down on sight (chat, 2026-12): the split was noisy, it curved,
and the mould wall was too thin for a printed half to stand. Round 2 works on what the eye sees.
It is not finished. Every figure below is from
[`attempts/20-round-2-combined`](attempts/20-round-2-combined/notes.md) unless another attempt is
named, and `<body>-halves.jpg` in that folder is the sheet to open first.

## What the halves look like now

At the wall the mould view now builds, with **Height field**:

| body | to the eye | still wrong |
|---|---|---|
| ear, nose, eye, standard | two sound blocks, a smooth face | eye: thin mould along its pour channel, which lies in the face |
| scalp | two blocks; a thin trace of film along the top and lower left of one cavity edge | the face is a V, as the line is |
| chin | the upper half a slab with a clean cavity edge | the lower half is a wedge, half a wall thick at one corner of its base, with a band of thin mould still visible round its cavity; two dimples at the cavity's lower corners |
| larynx_large | two whole blocks | the face is an S, as the line is; three ragged places at the cavity; the line is not carried where it loops over itself; 47 mm of one outer edge just under 60 degrees |
| larynx_small | two whole blocks | thin mould beside its two channels and at a flap at the top of the cavity |

With **Loft to the mould**, which is still the mould view's default, the same wall gives chin and
scalp one half that tapers to a knife, a face creased like a fan, and a band of thin mould right
round the cavity; larynx_large and larynx_small are refused.

## The three complaints

| complaint | what was found | what was done | where it stands |
|---|---|---|---|
| The wall is too thin | The fixtures' moulds have 2 mm of wall and base, 0.9% to 4% of the body. A half that thin cannot stand whatever the split does. | The owner chose from a ladder of walls ([q-02](attempts/q-02-wall-ladder/notes.md), [q-03](attempts/q-03-wall-ladder-taller/notes.md)): wall, base and top each 15 mm plus 1.5% of the body's longest side, 15.8 mm on nose to 18.4 mm on larynx_large. It is the mould view's default for a new mould. | Done. With the height field every half is at least 0.82 of a wall thick along the pull except chin's lower (0.55). |
| The split is noisy | Four things: the traced line follows the body's facets; the pull direction followed single samples of the line; the height field met the body near the line and not on it; and its first cut left crumbs and a film of mould over the skin beside the line. | The line is made fair on the body and held to the rim wall ([l-02](attempts/l-02-fair-on-the-body/notes.md), [l-06](attempts/l-06-the-wall-where-the-point-is/notes.md)); the pull is chosen by stated margins ([l-07](attempts/l-07-a-steady-pull/notes.md)); the height field carries the line as edges of its own mesh ([s-01](attempts/s-01-the-line-as-edges-of-the-mesh/notes.md)), clears its crumbs ([s-04](attempts/s-04-rebuilt-at-2-mm-and-the-crumbs/notes.md)) and leaves the line on a slope that gives each half a sound edge ([s-07](attempts/s-07-a-slope-at-the-line-at-the-decided-wall/notes.md)). | Partly. The face is smoother on every body and the edge at the cavity is on the line to under a tenth of a millimetre on average on six (0.2 mm on larynx_small, 0.7 mm on larynx_large). The line itself still follows the facets: the yardstick calls it noisy on six of eight. |
| The split curves | The line does. It lies 8.8 mm (chin), 12.1 (larynx_small), 17.1 (scalp) and 21.4 mm (larynx_large) off the flat plane that fits it best, so every surface through it curves as much. | The face is run along the block away from the line ([s-03](attempts/s-03-along-the-block-as-saved/notes.md)), so it does not curve more than the line asks except on chin. | Not changed, and it cannot be while the line stays on the rim. |

## Verdict per body, at the wall the mould view builds

| body | Loft to the mould | Height field |
|---|---|---|
| chin | parts; one half tapers to nothing | parts |
| ear | parts | parts |
| eye | parts | parts |
| larynx_large | refused: the cutter crosses itself | parts |
| larynx_small | refused: crumbs it cannot clear | parts |
| nose | parts | parts |
| scalp | parts; one half 0.44 of a wall at its thin end | parts |
| standard | parts | parts |

On the moulds as saved, with 2 mm of wall, the loft parts seven. larynx_small's loft is refused at
the thicker wall and was not at the thin one.

## What it costs, and what is not better

- **A bevel round the cavity.** Where the body's skin lies nearly level across the line, the face
  now leaves the line on a slope, eased out over 4 mm. It is what removes the film of mould over
  the skin (chin 168 / 572 mm2 under a millimetre in round 1 at the same wall, now 75 / 327; scalp
  686, now 403). On chin and scalp it shows as a smooth shoulder 2 to 4 mm wide where the face was
  flat.
- **larynx_small is not helped**: 243 / 44 mm2 of thin mould against the cavity in round 1 at the
  same wall, 265 / 85 now.
- **eye's pour channel**: 54 mm2 of thin mould beside it in round 1 at the same wall, 101 now.
- **chin's face** leaves the line's own range of heights by 5.7 mm (1.6 in round 1), because the
  block lies at a slant to the pull there.
- **The loft's face is steeper on scalp**: 8.5% of it past 45 degrees where round 1's had 0.7% at
  the same wall. The steadier pull direction no longer leans to flatten it (l-07).
- **Time.** The checked split, which is what the app runs, takes 13 to 16 s on larynx_large with
  the height field (scalp 5.6 s, chin 3.0 s, larynx_small 4.6 s). Nearly half of larynx_large's is
  one measure of the shared check on the pieces, whether the surface doubles back (6.7 s of 14.5);
  checking the cutters is a third, twice over when a crumb is cleared; the cuts themselves are 4%.
  A coarser mesh where the surface cuts nothing was measured, would not bring it under 8 s, and
  was not built ([s-08](attempts/s-08-chins-lower-half-pulled-square-at-the-decided-wall/notes.md)).
- **The size of the mould.** larynx_large's mould is 266 mm long at this wall.

## Tried and not kept

| attempt | idea | why not |
|---|---|---|
| [l-05](attempts/l-05-float-half-a-millimetre/notes.md), [21](attempts/21-the-line-floated-on-the-finished-surface/notes.md) | let the fair line float up to half a millimetre outside the body's facets | the line turns sharply half as often or less, and on larynx_small the cavity's edge is visibly rounder; but the half's edge is then about 0.2 mm off the line, eye and both larynx bodies gain a little thin mould, and the yardstick still calls the line noisy. Left as a setting at zero: the owner's to decide. |
| l-07 | break ties in the pull direction toward square to the mould | it squares up chin and larynx_large and gives chin's loft a warning. Left off. |
| [s-02](attempts/s-02-settled-level-and-square-to-each-face/notes.md) | three ways of shaping the face away from the line | none kept; nothing left in the code |
| [s-06](attempts/s-06-kept-in-from-the-walls/notes.md) | keep the surface in from the mould's walls, two versions | worse on chin and mixed on larynx_large: where a body stands tilted in its block the rule protects the wrong half. Not in the code. |
| [s-08](attempts/s-08-chins-lower-half-pulled-square-at-the-decided-wall/notes.md) | three cures for chin's lower half: a straight run past the body's ends, the pull turned square, the rules behind its dimples | the first two help chin at another body's cost: the straight run takes larynx_large's upper half to 0.59 of a wall, the square pull gives scalp's upper half a knife edge along its whole top. The dimples come from neither rule. |

## What changed in the code

Record defaults of `PartingMeshParameters`, `PartingLineParameters` and the mould definitions are
unchanged, so a saved project replays the split it was saved with. No gate was loosened.

| addition | default in the record | the app's recipe |
|---|---|---|
| `MouldWallSizing`, `MouldPreferences.SizeWallsFromBody` | on | a new mould's wall, base and top are 15 mm plus 1.5% of the body's longest side |
| `PartingLineParameters.Fairing` (`PartingLineFairingOptions`) | null: the line as traced | fair on the body, held to the rim wall, a backward step of up to 1 mm closed |
| `PartingAxisOptions` margins and `TieBreak` | the stated margins, nearest the fitted normal | the same |
| `PartingMeshParameters.HeightFieldOnLine` | false | true: the line is carried as edges of the mesh |
| `PartingMeshParameters.HeightFieldLeaveSquare` | false | true: the surface runs along the block the mould was cut from |
| `PartingMeshParameters.HeightFieldLaunchDeg` / `LaunchReachMm` / `LaunchBackMm` | 0 / 0 / 0 | 45 / 4 / 6 |
| crumbs cleared in the checked height-field split (`PartingSplitReport.SpecksCleared`) | | on |

GeometryEngine is unchanged and `build/geometryengine.sha` is not moved.

## Checks

- Each of the eight height-field scorecards in the combined record reproduces the one recorded in
  s-07 on every measure; only the clock differs.
- `Fabolus.Core.Tests`, `--filter "Category!=Diagnostics"`: 540 passed, 0 failed, 11 skipped, on
  the merged branch.
- `Fabolus.Wpf.Tests`: 320 passed, 0 failed, 9 skipped, on the merged branch.
- The published docs build with `mkdocs build --strict`.
- Not done: the view was not clicked through in the running app.

## Open, for the owner

1. **Is the split now acceptable to the eye**, and if not, which of the things listed above
   matters most?
2. **Should the height field be the default parting mesh?** At the wall the mould view builds it
   is the only one that parts all eight, and it is the one whose halves are blocks. The loft is
   the default today and the height field is what a refused split points to.
3. **May the line float off the body's facets** by up to half a millimetre (attempt 21)? It is the
   one thing found that makes the line itself smoother, and it shows on larynx_small.
4. **May the parting leave the rim?** Nothing else would make the split on chin, scalp or the
   larynx bodies less curved, or cure chin's lower half without cost to another body.
5. **Should the app warn when a mould is larger than the print bed?** larynx_large's is 266 mm.
6. **The bevel round the cavity**: wanted, or is the film it removes the lesser fault?
7. **Is the time on the largest body worth shortening?** Two ways were found and neither taken,
   because each changes a check every parting mesh shares: ask whether the surface doubles back
   only of the part of it that lies over the mould, and check only the cutters of the cut that is
   returned, not also those of a first cut that is thrown away when a crumb is cleared.

## Not done

- chin's lower half, the dimples at its cavity, and the thin mould on larynx_small and beside
  eye's pour channel.
- The time the checked split takes on the largest body: measured, not shortened.
- The smoothing step leaves fins a few tenths of a millimetre thick at sharp edges of a body; the
  crumbs the first cut leaves on a rebuilt mould come from them. Clearing the crumbs works round
  it; the smoothing is not fixed.
