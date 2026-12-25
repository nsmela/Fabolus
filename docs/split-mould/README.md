# Split-mould optimisation: working notes

Branch `feat/split-mould`. This folder is the working record of an effort to make the Parting Split
produce a mould that comes apart, on every body in `tests/files/3mf`, the two larynx bodies included.
It is excluded from the published docs (`mkdocs.yml`, `exclude_docs`).

- [`history-report.md`](history-report.md): what has been tried on the split before, what failed, where it stands.
- [`attempts/`](attempts/): one folder per recorded attempt, each with the scorecard for all eight
  bodies, its contact sheets, the delta against the baseline, and `notes.md` saying what was tried and
  what came of it. `00-baseline` is the branch before any change.
- [`tools/`](tools/): `record-attempt.sh` records an attempt; `with-lock.sh` runs any other heavy
  command under the same lock.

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
