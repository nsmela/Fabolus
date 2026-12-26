# Changelog

Notable changes to Fabolus. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and versions follow [Semantic Versioning](https://semver.org/).

## [Unreleased]

### Added

- Parting split (experimental): a fourth parting mesh, **Height field**. It has one height over
  every point seen along the parting axis, so it cannot fold over itself and the halves cannot
  hook each other. It parts all eight test bodies with nothing doubled back and nothing
  overlapping when slid apart, larynx_large and larynx_small included. It meets the body on the
  parting line: within a tenth of a millimetre on average on six of the test bodies, 0.2 mm on
  larynx_small, and 0.7 mm on larynx_large, where the line crosses over itself and the split is
  up to 6 mm from it. Where the body's skin lies nearly level across the line, the face leaves
  the line on a short slope, so that neither half is left a film of mould over the skin; it shows
  as a bevel a few millimetres wide round the cavity. Crumbs the cut leaves are cleared.
  **Loft to the mould** stays the default; a refused split now suggests **Height field**.
- Mould: a **Size walls from the body** preference on the **Mould** page, on by default. Turn it
  off to start new moulds from the fixed **Wall thickness** and **Base height** as before. It is
  on for existing installs too; the wall and base already stored are kept for when it is off.

### Changed

- Mould: a new mould starts with its wall and base sized from the bolus, at 15 mm plus 1.5% of
  the bolus's longest side: 15.8 mm on a 52 mm bolus, 18.4 mm on a 229 mm one. It used to start
  at a 2.5 mm wall and a 5 mm base whatever the size, which left the mould too thin. The sliders
  still set each mould's wall and base, and now reach 40 mm (from 15 mm and 20 mm); the base
  height is shown to a tenth of a millimetre, like the wall. A mould already generated, or left
  part-way set up with its channels, reopens with its own wall and base, and a saved project
  reopens as the mould it was saved as.
- Parting split: **Loft to the mould** now parts chin without a warning, and larynx_small without
  being refused in a mould with a thin wall. The parting axis is taken from the direction the
  parting line's outline is simplest from, the loft's inner ring is kept inside the body where
  the wall is thin, and the cutter no longer crosses itself at a sharp fold. larynx_large is
  still refused with the loft, and in a mould with the new, thicker wall so is larynx_small, for
  slivers the cut cannot clear; **Height field** parts both. In a thick-walled mould the loft can
  leave one half tapering to a thin edge (chin and scalp among the test bodies), which the
  height field does not.
- Parting split: the automatic parting line is made fair before the split is cut. It turns less
  sharply and less often, stays on the body and inside the rim, and the direction the halves are
  pulled apart in no longer changes with single points of the line. A split saved before this
  reopens with the line it was saved with.
- Parting split: **Halfway between the skins** is cut with the solid its surface bounds, so it is
  no longer refused for a parting mesh that crosses itself or is not a clean solid. Its halves
  still lock when pulled apart on most bodies, which is shown as a **Check before printing** note.
  The halves meet with no gap, so **Cutter Thickness** does not apply to it.

- Parting split (experimental): a split is checked before it is shown in step 3 and again before
  it is added to the workspace. One that is wrong is refused with the reason, where it used to
  come back as two halves: a cut that left the mould whole or one "half" a crumb, slivers that
  could not be cleared, a half that is not a closed solid, a cut that changed the mould away from
  the parting, or a parting mesh that folds through itself, is not a clean closed solid, or comes
  out of the body along its inner edge. **Next** and **Apply Split** now make the same cut, so the
  halves reviewed are the halves added.
- When the halves would lock together - the surface they meet on doubles back, or they overlap
  when slid apart - the split is still made, with a **Check before printing** note beside the
  result and again when it is applied.
- The check refuses some splits 1.1.0 returned. On the test bodies: larynx_large with **Loft to
  the mould**, and larynx_large, larynx_small and the standard test bolus with **Follow the
  body's normals**.
- A project saved with an earlier version reopens with the split it was saved with. The check
  applies to splits made from now on.

### Fixed

- Parting split: a parting line adjusted by hand is now the line the split is made along. Dragging
  a handle, adding or removing one, or pressing **Smooth line** changed the line and the preview
  built from it, but **Apply Split** cut along the automatic line instead. The adjusted line is
  saved with the split, so a project reopens with it; if the body is changed afterwards so that
  the line no longer lies on it, the split says so and asks for the line to be set again.
- Opening Parting Split on a different mould no longer carries over a line adjusted on the last
  one.
- larynx_large with **Loft to the mould** no longer reports a split when the cut left the mould in
  one piece beside a crumb.

## [1.1.0] - 2026-11-05

Adds error reports for unexpected failures, a rotation opacity slider and a startup check. Fixes
the crash on exit in the installer and self-contained builds, and lets the parting split work on
the bodies that could not be split in 1.0.0.

### Added

- Unexpected failures now show an error instead of closing the app without a word (#65). A
  failure on the UI thread leaves the app running; one on a background thread is reported and
  then closes it. Each writes a crash report to `%LOCALAPPDATA%\Fabolus\logs`, with file paths,
  file names and mesh names removed, since scans are often named after the patient.
- The rotation view has a **Mesh opacity** slider, from 20% to 100%, with a matching preference
  (#96). Below 100% the bed, the axes and the far side of the mesh show through while aligning;
  overlapping surfaces mix their overhang colours, so it stays solid by default.
- Parting split (experimental): a third flange option, **Halfway between the skins**, for
  parting lines that wind or climb too much for the loft (#91). It parts larynx_large, which
  never split before.
- `FabolusStartupCheck.exe`, a small diagnostic launcher shipped with each release (#95). It
  starts Fabolus, times how long it takes to open, and saves a log - where the folder is
  (network drive, redirected folder, inside a zip), download marks, signatures, security
  software, and when each module loaded - with a plain-language reading of what slowed it.
  The log holds no paths, user names or patient data. The README now lists the usual causes
  of a slow start.
- Closing the app with meshes changed since they were imported or last exported now asks
  before discarding them, naming the meshes.

### Changed

- The 3D viewport runs on HelixToolkit 3 (3.1.2), up from 2.25. Helix 3 moves its maths onto
  `System.Numerics`; nothing about what the viewport shows or how it is used changes.
- Exports default to the Documents folder instead of `%LOCALAPPDATA%`. Preferences that still
  hold the old default move to the new one.
- A parting split exported as separate files writes one lettered file per half, biggest first,
  and the Export tab lists the files it wrote (#88).
- Preferences opens as a dialog over the main window, which waits until it closes (#80).
  Settings still apply as they change. Closing the main window now ends the app.
- Package updates, including Clipper2 2.0.0, MahApps.Metro 2.4.11, CommunityToolkit.Mvvm 8.4.2 and
  Microsoft.Extensions 10.0.14.

### Fixed

- The installer and self-contained builds no longer crash on every exit (#80). The publish left
  out a Windows Forms assembly the viewport needs when it unloads.
- Parting cuts no longer leave thin specks of mould behind, and a cut that leaves the mould
  whole plus specks now reports that it did not separate instead of passing as a split (#88).
- Bodies tilted before the split, such as flat_vulva at 30-60°, now split in two (#88). Part of
  the parting line doubled back on itself and folded the cutter.
- larynx_small now splits, where it always came out as one piece (#93).
- A saved mould's body is the same on every opening, so its parting line no longer changes
  between runs (#93).
- Clicking another tab while a view is still opening no longer crashes the app (#89). The
  parting split view takes a few seconds to open on some meshes, such as flat_vulva, and
  leaving it during that time threw. The tab bar is now disabled until the view has opened.
- Uninstalling now removes the preferences and crash reports in `%LOCALAPPDATA%\Fabolus`, not
  just the program files. The build docs give the current preferences location.
- The mesh manager's "Orphaned Vertices" check now reports vertices no triangle uses, with
  their count; it always read "No".
- The export panel no longer shows the mould's volume and surface area as the bolus's when the
  bolus inside a mould cannot be rebuilt from its history; it shows the bolus volume as
  unavailable instead.
- Saving a project (3MF) writes to a temporary file first and only then replaces the old one,
  so a save that fails part-way leaves the previous project intact rather than truncated.
- Exporting a parting split as separate pieces asks before replacing existing `_A`, `_B`, …
  files, which the save dialog never showed. Declining no longer marks the mesh as saved.

## [1.0.0] - 2026-10-14

A rewrite: a new architecture, a new geometry engine, and the first release intended
for public use.

### Added

- Decals: emboss patient IDs and alignment labels into the bolus or the mould.
- Automatic air-channel placement at trapped-air pockets, alongside hand-placed straight and
  angled channels.
- Convex, concave and contoured mould shapes, mould troughs, and a cut/split tool
  (experimental).
- Parting split (experimental): split a mould into pieces along a parting line traced on the
  body inside it, with the line editable before the cut. Off by default; turn on "Split view
  (for moulds)" in preferences. The split is kept in the project's history, so a reopened
  project rebuilds it.
- A dark theme, now the default; the light theme is a preference.
- Smoothing cross-section and distance heat-map displays, print-orientation overhang preview,
  and a wireframe overlay.
- 3MF project export that keeps the full editing history, so a project can be reopened and
  adjusted.
- Per-feature preferences with import and export of preference profiles.
- An About window with the version, the medical disclaimer, and the licences.
- A documentation site with a user guide and architecture manual.
- Installer and portable builds, produced by `build/publish.ps1` and the release workflow.
- MIT licence, third-party notices, a medical disclaimer (in the README, docs, installer and
  app), and contributor, security and CI setup.

### Changed

- All geometry now comes from [GeometryEngine](https://github.com/nsmela/GeometryEngine),
  replacing MeshLib and geometry3Sharp.
- Long-running tools stay responsive while they work.
- Runs on .NET 10 (LTS). The portable zip now needs the .NET 10 Desktop Runtime; the
  installer and the self-contained zip still need nothing.

## [0.9.3] and earlier

See the [GitHub releases](https://github.com/nsmela/Fabolus/releases).

[Unreleased]: https://github.com/nsmela/Fabolus/compare/1.1.0...HEAD
[1.1.0]: https://github.com/nsmela/Fabolus/compare/1.0.0...1.1.0
[1.0.0]: https://github.com/nsmela/Fabolus/compare/0.9.3...1.0.0
[0.9.3] and earlier: https://github.com/nsmela/Fabolus/releases
