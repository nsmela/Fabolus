# Split-mould optimisation: working notes

Branch `feat/split-mould`. This folder is the working record of an effort to make the Parting Split
produce a mould that comes apart, on every body in `tests/files/3mf`, the two larynx bodies included.
It is excluded from the published docs (`mkdocs.yml`, `exclude_docs`).

- [`results.md`](results.md): **where round 1 ended up**: what was built, the verdict on every body, what it
  costs, what was tried and not kept, and the decisions left for the owner.
- [`round-2.md`](round-2.md): **where it stands now**: why round 1's moulds were turned down, what the
  halves look like today, what it cost, and what is still wrong and still to decide.
- [`history-report.md`](history-report.md): what had been tried on the split before this effort, what failed, where it stood.
- [`attempts/`](attempts/): one folder per recorded attempt, each with the scorecard for all eight
  bodies, its contact sheets, the delta against the baseline, and `notes.md` saying what was tried and
  what came of it. `00-baseline` is the branch before any change.
- [`tools/`](tools/): `record-attempt.sh` records an attempt; `with-lock.sh` runs any other heavy
  command under the same lock.

## Attempts

Each folder has `notes.md`, `scorecard.md`, the delta against the baseline, and the contact sheets
(`<body>-flange.jpg` is the one to open first: one row per parting mesh, the cut, and the fouling).

| attempt | what was tried | kept |
|---|---|---|
| [00-baseline](attempts/00-baseline/) | the branch before any change | |
| [a-01](attempts/a-01-membrane-through-the-rim/notes.md) | a height-field membrane through the rim, cut a half at a time | yes |
| [a-02](attempts/a-02-let-go-where-it-is-steep/notes.md) | let go of the line where it is steep; charge slope past a limit | no (options left off) |
| [a-03](attempts/a-03-held-to-the-nearest-point/notes.md) | hold the height field to the nearest point of the line | no (option left off) |
| [a-04](attempts/a-04-on-the-axis-chosen-for-a-height-field/notes.md) | the height field on the axis chosen for it; track B's differences; cones on the line | the merge of track C only |
| [a-05](attempts/a-05-the-recipe-as-it-stands/notes.md) | tracks A and C in one scorecard | yes |
| [b-01](attempts/b-01-fault-origin/notes.md) | where the skin bisector's cutter faults come from (a measurement) | yes |
| [b-02](attempts/b-02-clean-solid-cuts/notes.md) | the bisector cut by its own solid; a second membrane; what a height field cannot follow | the solid cut and the measurements |
| [c-01](attempts/c-01-axis-for-the-surface/notes.md) | choose the axis for the surface, not for the line's plane | yes, corrected in c-02 |
| [c-02](attempts/c-02-axis-only-when-it-pays/notes.md) | move the axis only when it pays | yes |
| [c-03](attempts/c-03-loft-seal-and-folds/notes.md) | seal the loft's ring through a thin wall; thicken facing the folds | yes |
| [10-combined](attempts/10-combined/notes.md) | all three merged, on the recipe the app uses | yes: the state of the branch |

### Round 2: what the eye rejects

The moulds of round 1 passed every gate and were turned down by the owner on sight (chat, 2026-12): the
split was noisy, it curved, and the mould wall was too thin for a printed half to stand. Round 2 measures
those things and works on them. In these folders `<body>-halves.jpg` is the sheet to open first: each
half alone, from its mating side and across its thickness.

| attempt | what was tried | kept |
|---|---|---|
| [q-01](attempts/q-01-quality-baseline/notes.md) | a yardstick for what the eye sees (knife edges, thin ends, lip at the cavity, roughness, crumbs), on the moulds as saved | yes (a measurement) |
| [q-02](attempts/q-02-wall-ladder/notes.md), [q-03](attempts/q-03-wall-ladder-taller/notes.md) | the same halves at a ladder of mould walls, for the owner to choose from | the wall chosen: 15 mm and 1.5% of the body's longest side |
| [q-04](attempts/q-04-wall-15mm-plus-1p5pct/notes.md) | the yardstick at the chosen wall: the "before" of round 2 | yes (a measurement) |
| [q-05](attempts/q-05-wall-2-2-proof/notes.md) | the fixtures' moulds built again at their own 2 mm, to prove the rebuild | yes (a measurement) |
| [l-01](attempts/l-01-as-traced/notes.md) | the line as traced, and where its noise enters ([thicker wall](attempts/l-03-as-traced-thicker-wall/notes.md)) | yes (a measurement) |
| [l-02](attempts/l-02-fair-on-the-body/notes.md) | the traced line made fair, on the body, inside the rim wall ([thicker wall](attempts/l-04-fair-on-the-body-thicker-wall/notes.md)) | yes |
| [l-05](attempts/l-05-float-half-a-millimetre/notes.md) | the fair line allowed to float half a millimetre off the facets | no (a setting, left at zero) |
| [l-06](attempts/l-06-the-wall-where-the-point-is/notes.md) | hold each faired point to the wall where the point is, not where its sample was traced; space out only a stretch where points had gathered ([thicker wall](attempts/l-06-the-wall-where-the-point-is-thicker-wall/notes.md)) | yes |
| [l-07](attempts/l-07-a-steady-pull/notes.md) | choose the pull for a loft by stated margins so it does not follow single samples; close a short step backwards in the line; ties broken toward square to the mould measured ([thicker wall](attempts/l-07-a-steady-pull-thicker-wall/notes.md)) | yes; the tie-break left off |
| [s-01](attempts/s-01-the-line-as-edges-of-the-mesh/notes.md) | the parting line carried as edges of the height field's own mesh | yes |
| [s-02](attempts/s-02-settled-level-and-square-to-each-face/notes.md) | three ways of shaping the face away from the line | no (nothing left in the code) |
| [s-03](attempts/s-03-along-the-block-as-saved/notes.md) | the surface run along the block away from the line, on the moulds as saved | yes |
| [s-04](attempts/s-04-rebuilt-at-2-mm-and-the-crumbs/notes.md) | moulds built again at 2 mm; the crumbs the first cut leaves, and where they come from | yes (crumbs cleared) |
| [s-05](attempts/s-05-rebuilt-at-the-decided-wall/notes.md) | the same at the chosen wall | yes: the state after the first stage of surface work |
| [s-06](attempts/s-06-kept-in-from-the-walls/notes.md) | the surface kept in from the mould's walls, two versions | no (the option since taken out of the code) |
| [s-07](attempts/s-07-a-slope-at-the-line-at-the-decided-wall/notes.md) | a slope asked where the surface leaves the line, so each half has an edge of 75 degrees against its cavity and not a film of mould over the skin; eased out over 4 mm, given back over 6, and held back where the mould has little room round the line ([rebuilt at 2 mm](attempts/s-07-a-slope-at-the-line-rebuilt-at-2-mm/notes.md), [as saved](attempts/s-07-a-slope-at-the-line-as-saved/notes.md)) | yes; chin's lower half still shows a band, and larynx_small is not helped |
| [s-08](attempts/s-08-chins-lower-half-pulled-square-at-the-decided-wall/notes.md) | chin's lower half, the one half that is still a wedge: a straight run past the body's ends, the pull turned square to the mould, and the two rules behind its dimples ([rebuilt at 2 mm](attempts/s-08-chins-lower-half-pulled-square-rebuilt-at-2-mm/notes.md), [as saved](attempts/s-08-chins-lower-half-pulled-square-as-saved/notes.md)) | no: each cures chin at another body's cost |
| [20-round-2-combined](attempts/20-round-2-combined/notes.md) | everything round 2 has merged, in one scorecard: the loft beside the height field on all eight bodies at the wall the mould view builds | yes: the state of the branch. The loft parts 6 of 8 there, the height field 8 of 8 |
| [21](attempts/21-the-line-floated-on-the-finished-surface/notes.md) | the fair line floated up to half a millimetre off the body's facets, on the finished surface, so the choice can be made on finished halves | no (a setting, left at zero): the line turns half as often, and the half's edge is then 0.2 mm off it |

## The goal

A split that does not turn back on itself, with overhangs kept to a minimum, that also handles
larynx moulds.

What that means on the scorecard (`tests/Fabolus.Core.Tests/Diagnostics/PartingScorecard.cs`):

| goal | measured as | target |
|---|---|---|
| does not turn back on itself | Gates: `turned over mm²`, `doubled over mm²` (the mating face is one height over the plane across the pull axis), `overlap when pulled mm³` (the finished halves slid apart) | 0 on every body: no "flange doubles back", no "halves foul when pulled" |
| overhangs at a minimum | Flange flatness over the mating face: `% area past 45°`, p90 and max slope. 45° is the print limit | as low as the body allows; say what the floor is and why |
| handles larynx moulds | `larynx_large` and `larynx_small` rows of Gates: verdict and what Apply returns | PASS, with two halves, on both |
| nothing else gets worse | every other row | a body that passes today still passes under the recipe proposed |

Where the baseline stands (`attempts/00-baseline/scorecard.md`): with the default sweep (MouldLoft)
ear, eye, nose, scalp and standard pass; chin splits with a warning (7 mm² turned over); larynx_small
is refused (seal breached at 2 points, 75 cutter crossings); larynx_large is refused on every sweep
(the loft folds through the body and returns 99.6% + 0.1%; the sweep does not sever; the bisector
severs 57/43 but its cutter crosses itself 41 times and the halves overlap 2173 mm³ when pulled).

## Decisions already made by the owner: do not re-ask, do not work round

- A cutter that crosses itself, a cutter that is not a clean closed solid, and a breached seal are
  **refused**. Halves that foul when pulled and a flange that doubles back are **warnings**; the split
  is still returned. Meeting a gate by loosening its tolerance or skipping the check is not a fix.
- The record defaults of `PartingMeshParameters` and `PartingLineParameters` do not change: saved
  projects replay through `SplitCommand` and `CutCommand` and must rebuild the split they were saved
  with. New behaviour is a new option or enum value, switched on in the recipe
  (`PartingScorecard.MeshRecipe` / `LineRecipe` here, `PartingSplitViewModel` in the app).
- Fix a fault at its cause. Do not smooth or remesh a finished flange or cutter to hide it.
- No mocks of `IGeometryEngine`; tests run on the real engine. No patient meshes in the repository.

New for this effort: changes to GeometryEngine are allowed (the earlier rule was "say so and stop").
Keep them general-purpose, tested in its own suite, on a branch of its own.

## How an attempt is recorded

Each track works in a private clone of Fabolus (not a worktree of the repository: a session that runs
in its own worktree is not allowed to write in another one) and in its own GeometryEngine worktree at
the pin in `build/geometryengine.sha`. Nothing is pushed to GitHub. After each commit a track makes
its work durable with a local ref update into this repository, on `track/split-mould-<a|b|c>`.

```bash
# from the root of the track's Fabolus clone, in Git Bash
GE_ROOT=<the track's GeometryEngine worktree> docs/split-mould/tools/record-attempt.sh <track>-<NN>-<slug>
git push localrepo HEAD:refs/heads/track/split-mould-<track>   # this disk only
```

- A recorded attempt is a **full run**: all eight bodies. `--bodies larynx` and `--sweep <sweep>` are
  for iterating; name those runs `scratch-...` and do not commit them.
- Look at the contact sheets, not only the tables. Numbers alone have misled this work before.
- Write `notes.md` in the attempt's folder: the idea, what changed (files, options), the result against
  the baseline for every body, whether it is kept, and what it suggests next.
- Commit the code and the attempt folder together, `Attempt NN: <what was tried>`. An attempt that
  failed is still recorded; revert its code in the next commit, or leave it behind an option that is off.
- Do not change what an existing scorecard column measures: every attempt is compared with the same
  baseline. Add columns, sweeps and tiles freely.
- The machine has 16 GB and little of it free. `record-attempt.sh` takes a lock so only one scorecard
  runs at a time across every worktree; run any other heavy test run through `tools/with-lock.sh`.
- Before finishing: the regular suite, `--filter "Category!=Diagnostics"`, must be green, and
  GeometryEngine's own (`dotnet run --project tests/GeometryEngine.Tests/GeometryEngine.Tests.csproj -c Release`,
  with no other arguments: an extra one is read as a test-name filter and runs nothing) if it was changed.
