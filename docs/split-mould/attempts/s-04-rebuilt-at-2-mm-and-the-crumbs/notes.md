# s-04 moulds built again at 2 mm, and the crumbs the first cut leaves

Track S, round 2. Height-field sweep, every body's mould built again from the fixture's own recipe at the
wall it was saved with (`--wall 2,2`), which is what the app does when a mould is made today. Same recipe
as s-03 and s-05: the line carried as edges of the mesh, the surface run along the block, the faired line
the view uses. Compare with `q-05-wall-2-2-proof`, the round-1 surface on the same moulds.

**8 of 8 part into two closed halves** (q-05: 6 of 8, both larynx bodies refused for crumbs).

## The crumbs

On a mould built again, the first cut of both larynx bodies leaves crumbs of mould between the halves, and
the checked split refuses a cut that leaves any. The saved fixtures do not show it.

| body | mould | round-1 surface: first cut, verdict | this surface: first cut -> after clearing, verdict |
|---|---|---|---|
| larynx_large | as saved | 0, passes | 0 -> 0, passes |
| larynx_large | rebuilt at 2 mm | 1, refused | 2 -> 0, passes |
| larynx_large | rebuilt at 1.5% + 15 mm | 1, refused | 2 -> 0, passes |
| larynx_small | as saved | 0, passes | 0 -> 0, passes |
| larynx_small | rebuilt at 2 mm | 2, refused | 4 -> 0, passes |
| larynx_small | rebuilt at 1.5% + 15 mm | 2, refused | 4 -> 0, passes |

(Scorecard figures, with the faired line. With the line as traced this surface's first cut leaves 1 and 2,
at the places round 1's did, and on the saved larynx_large one flake of no volume; all cleared. With the
faired line the same places are among them, and the others are within a few millimetres of the line like
them.) Carrying the line leaves more crumbs at the first cut than the plain grid did, not fewer. Every one
is cleared.

### Where they come from

Not the air channels: each crumb is 35 to 150 mm in plan from the nearest. Not this surface alone either:
the scorecard's other parting meshes leave a crumb at the same place on larynx_large (Track Q's finding).
What they share is the body.

The three crumbs of the line as traced, cut open, a tenth of a millimetre a square, each solid in the same
frame: the mesh as it was loaded, turned as the body is but not smoothed; the body the app makes of it
today; and the cavity of the mould the fixture was saved with.

- `larynx_large-crumb-sections.png`: the loaded mesh ends in a sharp edge at the line. The body made of it
  today has that edge rounded back, and beside it a fin 0.2 to 0.3 mm thick standing 1.4 mm clear of the
  skin, with a groove 0.6 mm wide behind it. The line runs along the groove. The mould in the groove under
  the cut (0.10 mm3) has body all round it and belongs to neither half. The saved cavity has the same
  rounded edge and no fin.
- `larynx_small-crumb-1-sections.png`: the same, lying down. The loaded mesh is a plain thin wall. Today's
  body has a flap 0.2 mm thick lying off it with a pocket under it. The saved cavity has no flap.
- `larynx_small-crumb-2-sections.png`: today's body has a detached scrap of skin near the line and a notch
  the loaded mesh and the saved cavity do not have. The crumb there has no volume: the surface grazes the
  skin.

So the fins are not in the mesh the user loaded and not in the mould the fixture was saved with. They are
made when the body is made today, at thin sharp edges: the edge is rounded back, as it should be, and a
sheet a few tenths of a millimetre thick is left standing where the edge was. That is in the smoothing
step or in what it calls, outside this track's files, and nothing was changed there. Until it is, any
surface through such an edge leaves a crumb, and the height-field route has to deal with it as the flange
route already did.

### What the height-field route does about it now

The same treatment as the flange route, with the same limits: look at the cut, move the surface at each
speck, cut again, at most `SpeckPasses` (3) times, and refuse whatever is left. Nothing is discarded.

The flange route's rule, turned along the axis, was tried first: sink the points of the surface that skim
the body near a speck into the body. It moved no point on larynx_small and shrank larynx_large's crumb from
0.10 to 0.03 mm3 without clearing it, because these crumbs are not under a point that skims the body: they
are in a pocket the surface passes over.

The rule that works is the speck's own (`MoveHeightFieldPast`): every facet of the surface that passes over
a speck is moved along the axis to the far side of it, down for a speck in the lower half and up for one in
the upper, by what the speck is thick under the surface, the cut's depth and a tenth of a millimetre. A
speck thicker than `SpeckThickestMm` (2 mm, the same figure as the flange route's reach) is no crumb: it is
left alone and the split is refused as before. A real third piece still refuses. The number cleared is
reported in the result (`PartingSplitReport.SpecksCleared`), so a caller can say so.

The surface is moved by a few tenths of a millimetre over a square millimetre or two, into the fin. The
body is parted there a fin's thickness off its line.

Pinned by `HeightFieldClearTests`: the move on a level and a sloping sheet, a speck too thick, and
larynx_small's mould built again, with the line as traced (2 crumbs) and faired (4): all cleared, two
closed halves, the count reported.

### The check that went

Round 2 had a check that looked at the finished surface beside the line and let the line go wherever the
surface had come out on the wrong side of a skin (see s-01). It existed for one flake. With the clearing
pass it is not needed and is taken out; the line is carried wherever the rules read off the line itself
allow.

## The halves

As s-03 to within the difference between a saved cavity and a rebuilt one; the figures are in
`scorecard.md` and each body's json. At 2 mm the halves are as thin as the mould is, on every body, and no
surface can help that: see s-05 for the wall the owner chose.
