using BasicResults;
using Fabolus.Core.Geometry;
using Fabolus.Core.Geometry.Metadata;
using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace Fabolus.Core.Features.PartingSplit;

/// <summary>
/// The parting-split geometry, in the order it runs: find the body inside a mould, trace its parting
/// line for a pull direction, build the parting mesh that follows that line, and cut the mould with it.
///
/// Pure geometry: meshes and parameters in, meshes out. Nothing here touches the workspace or records
/// commands - committing a parting is <see cref="SplitMouldFeature"/>'s job, and it depends on this
/// class rather than the other way round. Keeping the arrow pointing one way is what lets the geometry
/// be exercised without ever building a Workspace.
///
/// Each stage is a separate call because the view shows each one to the user before moving on, and
/// because the later stages are re-run on their own - the parting mesh is re-extruded on every depth
/// change, and the halves re-cut from it.
/// </summary>
public sealed class PartingMeshFeature
{
    private readonly IGeometryEngine _engine;
    private readonly PartingTools _parting;

    public PartingMeshFeature(IGeometryEngine engine)
    {
        _engine = engine;
        _parting = new PartingTools(engine);
    }

    // ---------------------------------------------------------------- parting line

    /// <summary>
    /// The body a mould was generated around, as it stood right before the Mould command ran (after
    /// Rotate/Translate/Smoothing). The parting line is always traced on this rather than on the
    /// mould shell, whose outer offset surface doesn't reliably carry the same silhouette crossings.
    /// </summary>
    public Result<BodyMesh> GetBodyMesh(MouldMesh mould) => BodyMesh.Create(_engine, mould);

    /// <summary>
    /// Traces the parting line of the body inside <paramref name="mould"/> for the given pull
    /// direction. Cheap enough to run live while the user drags the direction gizmo.
    /// </summary>
    public Result<PartingLine> GeneratePartingLine(MouldMesh mould, Vector3 pullDirection)
    {
        if (pullDirection == Vector3.Zero) return MeshErrors.InvalidPullDirection;

        return GeneratePartingLine(
            mould, new PartingLineParameters { PullDirection = pullDirection.Normalize() });
    }

    /// <summary>
    /// As above, but carrying the caller's full parameter set rather than just a direction.
    ///
    /// The replay paths must use this one. Rebuilding the parameters from the pull direction alone
    /// silently drops the neutral band, noise threshold, smoothing and pinch settings back to their
    /// defaults, so the committed geometry stops matching the line the user reviewed - which is
    /// exactly what <see cref="GeneratePartingLineFromBody"/> promises cannot happen.
    /// </summary>
    public Result<PartingLine> GeneratePartingLine(MouldMesh mould, PartingLineParameters parameters)
    {
        if (parameters.PullDirection == Vector3.Zero) return MeshErrors.InvalidPullDirection;

        var bodyResult = GetBodyMesh(mould);
        if (bodyResult.IsFailure) return bodyResult.Error;

        return GeneratePartingLineFromBody(bodyResult.Value, parameters);
    }

    /// <summary>
    /// Traces the parting line of a body mesh directly, for callers that already have it (the view
    /// keeps the body on hand to draw it, so it does not pay for the command replay on every drag).
    /// The body is any surface to trace, not a mould, so it stays a bare <see cref="IMesh"/> - there
    /// is nothing mould-shaped to validate here.
    ///
    /// The raw isoline is amputated of pinches and smoothed before being returned: the same line is
    /// used for the live preview and for the committed split, so the user cannot review one shape
    /// and get another.
    ///
    /// Smoothing runs against <paramref name="bodyMesh"/> rather than on the loop alone, so every
    /// point of the returned line lies exactly on the body it was traced from - the flange is offset
    /// outward from these points, and a line floating off the surface seats the mould halves against
    /// nothing.
    /// </summary>
    public Result<PartingLine> GeneratePartingLineFromBody(BodyMesh? body, PartingLineParameters parameters)
    {
        // The view passes its body as it stands, which is null when the body could not be built.
        if (body is null) return MeshErrors.NullSource;

        // A line settled by hand is the line. Asked before the source for the same reason the source
        // is dispatched here: this is the one place the preview, Apply and a replay all come through,
        // so honouring the edit anywhere else would let one of them cut along the automatic line while
        // the others cut along the one the user approved - which is exactly what used to happen.
        if (parameters.Edited is { } edited) return EditedLineOn(body, edited);

        // Dispatched here, on the recipe, rather than chosen by the caller - this is the one place
        // both the interactive path and SplitCommand's replay come through, so routing it anywhere
        // else would let a saved split rebuild itself from a different line than the one approved.
        if (parameters.Source == PartingLineSource.ExtrusionBorder)
            return GeneratePartingLineFromThickness(body, parameters.ThicknessOptions, fairing: parameters.Fairing);

        if (parameters.PullDirection == Vector3.Zero) return MeshErrors.InvalidPullDirection;

        var bodyMesh = body.Mesh;

        var lineResult = _parting.GeneratePartingLine(
            bodyMesh, parameters.PullDirection, parameters.NoiseThreshold, parameters.NeutralBand);
        if (lineResult.IsFailure) return lineResult.Error;

        var line = PartingLinePinchFilter.AmputatePinches(lineResult.Value, parameters.PinchOptions);
        return _parting.SmoothPartingLineOnSurface(
            bodyMesh, line, parameters.PullDirection, parameters.SmoothingOptions);
    }

    /// <summary>
    /// How far a stored line may sit off the body and still be taken as lying on it, in mm.
    ///
    /// <para>
    /// A line edited on this body sits on it: measured on chin, nose, scalp and larynx_large across
    /// every edit the view offers - a handle moved, added or removed, Smooth, the unconstrained retrace
    /// - the furthest any point lay off the surface was 0.0004 mm. So what a tolerance has to allow is
    /// not the edit but a
    /// replay that rebuilt the body a hair differently, and a twentieth of a millimetre covers that
    /// while still being less than anything a different smoothing strength or a moved mould would
    /// shift the surface by.
    /// </para>
    /// </summary>
    public const double EditedLineToleranceMm = 0.05;

    /// <summary>
    /// The stored line, if it still lies on <paramref name="body"/>.
    ///
    /// <para>
    /// A stored line does not follow an upstream change the way a traced one does. If the body has
    /// been smoothed again, turned, or swapped since the line was approved, the points describe a curve
    /// on a surface that is no longer there - and a flange swept from a line floating off the body
    /// seals against nothing. That is refused rather than repaired: snapping the points back onto the
    /// new surface would produce a line nobody has looked at and call it the approved one.
    /// </para>
    /// </summary>
    private Result<PartingLine> EditedLineOn(BodyMesh body, EditedPartingLine edited)
    {
        var line = edited.ToPartingLine();
        if (!line.IsValid || line.Loops.Any(loop => loop.Any(p => !p.IsFinite)))
            return MeshErrors.InvalidPartingLine;

        var index = _engine.Spatial.IndexFor(body.Mesh);
        if (index.IsFailure) return index.Error;

        double furthest = 0.0;
        foreach (var loop in line.Loops)
            foreach (var point in loop)
            {
                var onBody = index.Value.ClosestPoint(point);
                furthest = Math.Max(furthest, onBody.HasValue ? onBody.Value.Distance : double.MaxValue);
            }

        return furthest <= EditedLineToleranceMm
            ? line
            : PartingLineErrors.EditedLineOffBody(furthest);
    }

    /// <summary>
    /// Traces the parting line from the body's own wall thickness instead of from a pull direction -
    /// see <see cref="ThicknessParting"/> for how and why.
    ///
    /// <para>
    /// An alternative to <see cref="GeneratePartingLineFromBody"/> rather than a replacement, because
    /// the two answer different questions. The silhouette tracer asks where the mould comes apart
    /// along a chosen direction; this asks where the body's own extrusion border runs. The border is
    /// usually where the user wants the line, and finding it needs no direction at all - but nothing
    /// here checks the answer is mouldable, so a caller that has a pull direction in mind still has
    /// to check the result against it.
    /// </para>
    ///
    /// <para>
    /// Returned unsmoothed by the loop filters the silhouette path applies. Those exist to repair a
    /// traced isoline - pinches, needles, footprint self-crossings - and this line has none of them
    /// to repair: it is a region boundary, so it is closed and simple by construction.
    /// </para>
    ///
    /// <para>
    /// It does share the silhouette path's one guarantee about position: every point of the returned
    /// line lies on the body. The trace is on the surface to begin with, and the projector passed
    /// below is what holds it there through the relaxation that follows.
    /// </para>
    ///
    /// <para>
    /// The traced line is then centred in the rim wall it runs along - see
    /// <see cref="PartingLineCentring"/>. The trace leaves it off centre in stretches: on
    /// <c>standard</c> the bias runs to 0.80 of the way across the band and 0.86 at worst, and on the
    /// STL bodies it sits a tenth of the band off centre along its whole length. Centring takes the
    /// worst of that to 0.61 and clears the beyond-0.75 tail entirely.
    /// </para>
    ///
    /// <para>
    /// It does cost two bodies a self-intersecting parting solid, which was reason enough to leave it
    /// off until the cause was known. It now is, and it is not this: at the default 0.1mm cutter depth
    /// <c>RepairSelfIntersections</c> turns 8 crossings into 215, the repair is correctly discarded and
    /// the unrepaired cutter is returned - so the count that changes is noise on a repair that cannot
    /// work at that thickness, on a body that already fails the same way with no centring at all. At
    /// 1mm every body and both lines repair to zero. Fixing that belongs in the thickening, and
    /// withholding a measurably better line to keep a broken gate quiet would be the wrong trade.
    /// </para>
    /// </summary>
    /// <param name="centring">
    /// Null uses <see cref="PartingLineCentringOptions.Default"/>. There is no way to ask for no
    /// centring at all, deliberately - a caller that wants the raw trace wants
    /// <see cref="ThicknessParting.Trace"/>, which is public and is what this is built on.
    /// </param>
    /// <param name="fairing">
    /// How the finished trace is made fair - see <see cref="PartingLineFairing"/>. Null leaves the
    /// line exactly as the stages above return it, which is what every recipe written before fairing
    /// existed asks for.
    /// </param>
    public Result<PartingLine> GeneratePartingLineFromThickness(
        BodyMesh body, ThicknessPartingOptions? options = null,
        PartingLineCentringOptions? centring = null,
        PartingLineFairingOptions? fairing = null)
    {
        if (body is null) return MeshErrors.NullSource;

        var thickness = WallThickness.Measure(_engine, body.Mesh, WallThicknessOptions.Default);
        if (thickness.IsFailure) return thickness.Error;

        // A projector is wanted but not required: it only holds the line on the surface, so failing
        // to build one is worth continuing without rather than failing the whole trace. The line is
        // then smoothed free of the body and can drift off it, which is a degraded result, not a
        // wrong one.
        var projector = _parting.CreateSurfaceProjector(body.Mesh);
        using var held = projector.IsSuccess ? projector.Value : null;

        var tracing = options ?? ThicknessPartingOptions.Default;
        var traced = ThicknessParting.Trace(body.Mesh, thickness.Value, tracing, held);
        if (traced.IsFailure) return traced;

        // Three sources, in the order of how much of the answer each takes from the body rather than
        // from a solve over it. The crease offset takes its shape from a crease, which is a curve that
        // is genuinely on the body; the medial line solves a level set through the band, which needs
        // the band wide and evenly meshed enough to carry one; the corrected trace pushes an existing
        // curve about, which is the least of the three and the only one that always answers.
        var walls = RimWalls(body.Mesh, thickness.Value.Statistics.Median);

        // How much relaxation the caller asked for, carried across to the source that actually
        // produces the line. Without this the setting is quietly dead on every body the offset can
        // answer for - it belongs to the trace, and the trace is now only the fallback - so a caller
        // asking for an unsmoothed line would silently get a smoothed one. Scaled rather than copied
        // because the two stages start from different curves and their defaults are not comparable;
        // what has to survive is the ratio, and above all that zero means zero.
        double relaxation = ThicknessPartingOptions.Default.SmoothingPasses <= 0
            ? 1.0
            : (double)tracing.SmoothingPasses / ThicknessPartingOptions.Default.SmoothingPasses;

        var offset = Offset(body.Mesh, walls, held, relaxation);
        var medial = offset is null
            ? Medial(body.Mesh, thickness.Value.Statistics.Median, held)
            : null;

        var placed = offset ?? medial ?? PartingLineCentring.Centre(
            traced.Value, walls, centring ?? PartingLineCentringOptions.Default, held);

        // Straightening is deliberately not applied here - see PartingLineStraightening for what it
        // does and why it is not wired in. It improves every measure of the curve itself and breaks
        // three downstream tests doing it, which settles a question worth having settled: the line
        // being central is not an aesthetic preference that could be traded for smoothness. The flange
        // rim is offset from the line and has to seat inside the body, and it stops sealing well before
        // the line reaches a crease.

        // The repair, by contrast, is applied - and to whichever line came back, not to the offset
        // alone. All three sources take their shape from the rim in some measure, so a step in the rim
        // is a step any of them can inherit, and a repair gated on which source produced the line would
        // stop working the moment the source changed. It also only ever moves the line towards the
        // middle, which is why it does not run into the objection above.
        var treated = PartingLineTreatment.Apply(
            placed, walls,
            PartingLineTreatmentOptions.Default with
            {
                PolishPasses = Scale(PartingLineTreatmentOptions.Default.PolishPasses, relaxation),
            },
            held);

        // Fairing comes last and takes the treated line as its measurement of where the middle of the
        // wall runs. That is what the stages above are good at: over a few centimetres the line they
        // return is centred to within a hundredth of the wall. What they cannot give is a line that is
        // smooth between neighbouring samples, because each of them places a point by something local
        // - a crease found on mesh edges, a walk steered by facet normals, a projection onto a face -
        // and every one of those is uncertain by about as much as the wobble it leaves. Only the line's
        // own length can say which is which, so that is where the question is put.
        if (fairing is null) return treated;

        // The body's skin with its sides told apart, which the projector the stages above share does
        // not do: a line allowed to float off the facets floats outside them, never inside.
        var skin = _engine.Spatial.IndexFor(body.Mesh);
        return PartingLineFairing.Fair(
            treated, walls, fairing, skin.IsSuccess ? new BodySkin(skin.Value) : held);
    }

    /// <summary>
    /// A pass count scaled by the caller's relaxation, never rounding a wanted pass away to none.
    /// Zero in is zero out, which is the one value that has to be exact - a caller asking for a raw
    /// line is asking to see what the stage before it produced.
    /// </summary>
    private static int Scale(int passes, double factor) =>
        factor <= 0.0 ? 0 : Math.Max((int)Math.Round(passes * factor), 1);

    /// <summary>
    /// Puts a parting line into the form a user can edit: one rim per wall, each cut into sections with
    /// a handle at every join and confined to the wall it runs in.
    ///
    /// <para>
    /// Takes a line rather than tracing one, so what the user edits is exactly what they were shown.
    /// Re-tracing here would be a second answer to a question already settled, and the two would differ
    /// wherever anything upstream had been re-run in between.
    /// </para>
    /// </summary>
    /// <param name="line">
    /// The line as computed, normally from <see cref="GeneratePartingLineFromThickness"/>. Loops are
    /// matched to rims by which wall each runs nearest, so the order they arrive in does not matter.
    /// </param>
    public Result<PartingLineEdit> BeginPartingLineEdit(BodyMesh body, PartingLine line)
    {
        if (body is null || line is null || !line.IsValid) return MeshErrors.InvalidPartingLine;

        var thickness = WallThickness.Measure(_engine, body.Mesh, WallThicknessOptions.Default);
        if (thickness.IsFailure) return thickness.Error;

        var ridge = RidgeDetection.FindRidge(body.Mesh, RidgeDetectionOptions.Default);
        if (ridge.Band.Length != ridge.Faces.Length)
            return new Error("Geometry.NoRimBand",
                "This body's rim did not resolve into a band, so there is no wall to confine an " +
                "edited line to.");

        var contours = ridge.Contours.Where(c => c.IsClosed).ToList();
        var walls = PartingStrategy.Rims(contours, thickness.Value.Statistics.Median)
            .Where(r => r.Kind == PartingRimKind.Wall)
            .ToList();

        if (walls.Count == 0)
            return new Error("Geometry.NoWallRim",
                "This body has no rim with two sides, so there is no wall a line could be edited within.");

        var rims = new List<PartingRimEdit>(walls.Count);
        var taken = new bool[line.Loops.Count];

        var index = _engine.Spatial.IndexFor(body.Mesh);
        if (index.IsFailure) return index.Error;

        foreach (var wall in walls)
        {
            var band = new PartingBand(
                contours[wall.ContourIndices[0]], contours[wall.ContourIndices[1]]);

            // Matched by which loop runs nearest this wall, and claimed once, so two rims that converge
            // cannot both take the same loop and leave the other with none.
            int best = -1;
            double bestDistance = double.MaxValue;

            for (int i = 0; i < line.Loops.Count; i++)
            {
                if (taken[i]) continue;

                var loop = line.Loops[i];
                double total = 0.0;
                int sampled = 0;

                for (int p = 0; p < loop.Count; p += Math.Max(loop.Count / 16, 1))
                {
                    total += Math.Min(
                        PartingBand.Closest(loop[p], band.First).Distance,
                        PartingBand.Closest(loop[p], band.Second).Distance);
                    sampled++;
                }

                double mean = sampled == 0 ? double.MaxValue : total / sampled;
                if (mean >= bestDistance) continue;

                bestDistance = mean;
                best = i;
            }

            if (best < 0) continue;

            // The wall the line may be edited within is the ridge's band, widened by the faces this
            // loop already runs across. On a GeometryEngine-smoothed body the band can miss stretches
            // of the wall - measured on larynx_small, a loop centred between its creases ran a dozen
            // samples over faces with no band face beside them - and a corridor that does not contain
            // the line it was handed snaps the line's own points millimetres sideways the moment
            // anything is edited.
            var (mask, faceRims) = WithFacesUnder(
                body.Mesh, index.Value, ridge.Band, ridge.FaceRims, wall.Id, line.Loops[best]);

            var graph = PartingBandGraph.Build(body.Mesh, mask, faceRims, wall.Id, band);
            if (graph is null) continue;

            taken[best] = true;

            // An edited line is held to the body's surface when the recipe rebuilds it, and the editor
            // keeps every point it is not asked to move. So a line traced a little off the facets -
            // which fairing allows when it is asked to - is put on them before it is taken in; a
            // point already on the body is left exactly where it is.
            var sectioned = PartingLineEditor.Seed(OnBody(index.Value, line.Loops[best]), band);
            if (sectioned.Anchors.Count == 0) continue;

            rims.Add(new PartingRimEdit(sectioned, graph));
        }

        return rims.Count == 0
            ? new Error("Geometry.NoEditableRim",
                "No rim of this body could be put into an editable form.")
            : Result.Success(new PartingLineEdit(rims));
    }

    /// <summary>
    /// The loop with every point further off the body than half of what an edited line is allowed
    /// moved to the closest point of it. The loop itself when no point is.
    /// </summary>
    private static IReadOnlyList<Vector3> OnBody(
        GeometryEngine.Core.Geometry.ISpatialIndex index, IReadOnlyList<Vector3> loop)
    {
        Vector3[]? moved = null;
        for (int i = 0; i < loop.Count; i++)
        {
            var closest = index.ClosestPoint(loop[i]);
            if (!closest.HasValue || closest.Value.Distance <= EditedLineToleranceMm * 0.5) continue;

            moved ??= loop.ToArray();
            moved[i] = closest.Value.Point;
        }

        return moved ?? loop;
    }

    /// <summary>How finely a loop is sampled for the faces it crosses, in mm - well under any edge.</summary>
    private const double UnderLineStepMm = 0.25;

    /// <summary>
    /// The band mask and face-to-rim map with every face <paramref name="loop"/> runs across added to
    /// rim <paramref name="rim"/>, along with the faces sharing an edge with them. The neighbours are
    /// what keep the added faces a corridor rather than a chain: two faces the line passes between at a
    /// vertex share no edge, and the band graph only steps across edges.
    /// </summary>
    /// <returns>Copies; the ridge's own arrays are shared by every rim and are left as they were.</returns>
    private static (bool[] Mask, int[] FaceRims) WithFacesUnder(
        IMesh mesh, GeometryEngine.Core.Geometry.ISpatialIndex index,
        bool[] band, int[] faceRims, int rim, IReadOnlyList<Vector3> loop)
    {
        var triangles = mesh.Triangles;
        int faceCount = triangles.Length / 3;

        var mask = (bool[])band.Clone();
        var rims = faceRims.Length == faceCount ? (int[])faceRims.Clone() : Enumerable.Repeat(-1, faceCount).ToArray();

        var under = new HashSet<int>();
        for (int i = 0; i < loop.Count; i++)
        {
            var from = loop[i];
            var to = loop[(i + 1) % loop.Count];
            int steps = Math.Max(1, (int)Math.Ceiling(from.DistanceTo(to) / UnderLineStepMm));

            for (int s = 0; s < steps; s++)
            {
                var hit = index.ClosestPoint(from.LerpTo(to, (double)s / steps));
                if (hit.HasValue && hit.Value.Triangle >= 0 && hit.Value.Triangle < faceCount)
                    under.Add(hit.Value.Triangle);
            }
        }

        if (under.Count == 0) return (mask, rims);

        var faceOfEdge = new Dictionary<(int, int), List<int>>(faceCount * 2);
        for (int f = 0; f < faceCount; f++)
            for (int e = 0; e < 3; e++)
            {
                int a = triangles[(f * 3) + e];
                int b = triangles[(f * 3) + ((e + 1) % 3)];
                var key = a < b ? (a, b) : (b, a);
                if (!faceOfEdge.TryGetValue(key, out var shared)) faceOfEdge[key] = shared = new List<int>(2);
                shared.Add(f);
            }

        foreach (int f in under)
        {
            Claim(f);
            for (int e = 0; e < 3; e++)
            {
                int a = triangles[(f * 3) + e];
                int b = triangles[(f * 3) + ((e + 1) % 3)];
                foreach (int neighbour in faceOfEdge[a < b ? (a, b) : (b, a)]) Claim(neighbour);
            }
        }

        return (mask, rims);

        // A face the ridge gave to another rim stays with that rim unless this loop itself runs across
        // it - a neighbour is only there for room, and is not worth taking a face from the wall it was
        // found on. Everything else joins this rim.
        void Claim(int face)
        {
            if (mask[face] && rims[face] >= 0 && rims[face] != rim && !under.Contains(face)) return;

            mask[face] = true;
            rims[face] = rim;
        }
    }

    /// <summary>
    /// One crease offset per wall rim, or null if any of them fails to come back.
    ///
    /// <para>
    /// All or nothing, for the same reason <see cref="Medial"/> is: a body parts along every one of its
    /// rims at once, so a result that had one curve for one rim and a different kind for another would
    /// be two answers to the same question, and the difference between them would show up as a step
    /// where they met.
    /// </para>
    /// </summary>
    private static PartingLine? Offset(
        IMesh body, IReadOnlyList<PartingBand> walls, ISurfaceProjector? projector, double relaxation)
    {
        if (walls.Count == 0) return null;

        var options = CreaseOffsetOptions.Default with
        {
            SmoothingPasses = Scale(CreaseOffsetOptions.Default.SmoothingPasses, relaxation),
        };

        var loops = new List<IReadOnlyList<Vector3>>(walls.Count);
        foreach (var wall in walls)
        {
            var loop = CreaseOffsetLine.Trace(body, wall, projector, options);
            if (loop is null) return null;

            loops.Add(loop);
        }

        return new PartingLine(loops);
    }

    /// <summary>
    /// One medial line per wall rim, or null if any of them fails to come back closed.
    ///
    /// <para>
    /// All or nothing on purpose. A body parts along every one of its rims at once, so a result that
    /// had the medial line for one and the corrected trace for another would be two different curves
    /// answering the same question - and the difference between them would show up as a step where they
    /// met. Falling back wholesale keeps the line one thing.
    /// </para>
    /// </summary>
    private static PartingLine? Medial(IMesh body, double wallThickness, ISurfaceProjector? projector)
    {
        var ridge = RidgeDetection.FindRidge(body, RidgeDetectionOptions.Default);
        if (ridge.Band.Length != ridge.Faces.Length) return null;

        var closed = ridge.Contours.Where(c => c.IsClosed).ToList();
        var walls = PartingStrategy.Rims(closed, wallThickness)
            .Where(rim => rim.Kind == PartingRimKind.Wall)
            .ToList();

        if (walls.Count == 0) return null;

        var loops = new List<IReadOnlyList<Vector3>>(walls.Count);
        foreach (var rim in walls)
        {
            var band = new PartingBand(closed[rim.ContourIndices[0]], closed[rim.ContourIndices[1]]);
            var loop = BandMedialLine.Trace(
                body, ridge.Band, ridge.FaceRims, rim.Id, band, BandMedialOptions.Default, projector);

            if (loop is null) return null;
            loops.Add(loop);
        }

        return new PartingLine(loops);
    }

    /// <summary>
    /// The same line made as straight as the rim wall allows - see
    /// <see cref="PartingLineStraightening"/> for what that costs and why it is offered rather than
    /// applied.
    ///
    /// <para>
    /// Takes a line already traced rather than tracing one, so a caller can put the two side by side
    /// without paying for the wall-thickness probe twice.
    /// </para>
    /// </summary>
    public Result<PartingLine> StraightenPartingLine(
        BodyMesh body, PartingLine line, PartingLineStraighteningOptions? options = null)
    {
        if (body is null || line is null) return MeshErrors.NullSource;

        var thickness = WallThickness.Measure(_engine, body.Mesh, WallThicknessOptions.Default);
        if (thickness.IsFailure) return thickness.Error;

        var projector = _parting.CreateSurfaceProjector(body.Mesh);
        using var held = projector.IsSuccess ? projector.Value : null;

        return PartingLineStraightening.Straighten(
            line, RimWalls(body.Mesh, thickness.Value.Statistics.Median),
            options ?? PartingLineStraighteningOptions.Default, held);
    }

    /// <summary>
    /// The bands the line can be centred within: one per rim that is a wall with two sides.
    ///
    /// <para>
    /// Only wall rims. A rim that has tapered to a knife edge has no band - its single contour is the
    /// parting line rather than one boundary of it - and one whose contours could not be told apart
    /// cannot say which of them bounds which side, so neither has a middle to aim at.
    /// </para>
    ///
    /// <para>
    /// The grouping comes from <see cref="PartingStrategy.Rims"/> rather than being worked out here,
    /// for the same reason the scene manager takes it from there: deriving it twice is how the report,
    /// the picture and the line come to disagree about what the rims are.
    /// </para>
    /// </summary>
    private static IReadOnlyList<PartingBand> RimWalls(IMesh body, double wallThickness)
    {
        var contours = RidgeDetection.FindRidgeContours(body, RidgeDetectionOptions.Default)
            .Where(c => c.IsClosed).ToList();

        return PartingStrategy.Rims(contours, wallThickness)
            .Where(rim => rim.Kind == PartingRimKind.Wall)
            .Select(rim => new PartingBand(
                contours[rim.ContourIndices[0]], contours[rim.ContourIndices[1]]))
            .ToList();
    }

    /// <summary>
    /// The body's surface normal at each of <paramref name="points"/>, averaged from the vertices
    /// around it - see <see cref="IPartingTools.SampleSurfaceNormals"/>.
    ///
    /// <para>
    /// Here so the view can draw the normals along the parting line without reaching past the
    /// feature into the engine, which is the only route it has to geometry.
    /// </para>
    /// </summary>
    public Result<IReadOnlyList<Vector3>> SampleSurfaceNormals(BodyMesh body, IReadOnlyList<Vector3> points) =>
        body is null ? MeshErrors.NullSource : _parting.SampleSurfaceNormals(body.Mesh, points);

    // ---------------------------------------------------------------- parting mesh axis

    /// <summary>
    /// Settles the axis the parting mesh is built on, which is the one decision that separates the
    /// two kinds of parting mesh. Returns the parameters with <see cref="PartingMeshParameters.Axis"/>
    /// filled in and <see cref="PartingMeshParameters.AxisSource"/> normalized, so everything
    /// downstream reads a plain axis and no stage has to resolve anything a second time.
    ///
    /// <para>
    /// Callers that drive the build stage by stage - the view does, so it can show each artefact -
    /// must resolve once, when they first have the line, and use the returned parameters for every
    /// call after that. Passing the unresolved set to one stage and the resolved set to another
    /// builds the flange in one plane and extrudes or splits it in another. Resolving twice is
    /// harmless: the second call sees <see cref="PartingMeshAxisSource.PullDirection"/> and an axis
    /// already set, and hands back what it was given.
    /// </para>
    /// </summary>
    public static Result<PartingMeshParameters> ResolveAxis(
        PartingLine partingLine, PartingMeshParameters parameters)
    {
        if (parameters is null) return MeshErrors.NullSource;

        if (parameters.AxisSource == PartingMeshAxisSource.PullDirection)
        {
            if (parameters.Axis == Vector3.Zero) return MeshErrors.InvalidPullDirection;
            return parameters with { Axis = parameters.Axis.Normalize() };
        }

        if (partingLine is null || !partingLine.IsValid) return MeshErrors.InvalidPartingLine;

        // Chosen for the surface where the recipe asks for that, and fitted to the line's plane where
        // it does not - see PartingAxisFit. Both come from the line alone, so the view and a replay
        // arrive at the same axis from the same recipe.
        var fitted = parameters.AxisSource == PartingMeshAxisSource.LineFootprint
            ? PartingAxisFit.Choose(partingLine, parameters.AxisFit).Axis
            : BestFitNormal(partingLine.Loops[0]);
        if (fitted == Vector3.Zero)
            return new Error("Geometry.PartingLineHasNoPlane",
                "This parting line encloses no area from any direction, so it cannot supply an axis " +
                "of its own. Build the parting mesh on the pull direction instead.");

        // The sign is a labelling choice, not a geometric one: the flange and its footprint are the
        // same either way, and all that turns over is which half comes back as Positive. Aligning it
        // with the direction the user is looking along keeps those two names meaning what they see in
        // the viewport, without the shape depending on the direction at all.
        if (parameters.Axis != Vector3.Zero && fitted.Dot(parameters.Axis) < 0.0)
            fitted = -fitted;

        return parameters with { Axis = fitted, AxisSource = PartingMeshAxisSource.PullDirection };
    }

    /// <summary>
    /// Newell's method: the area-weighted normal of the polygon's best-fit plane. Preferred over a
    /// cross product of any three points because a parting line is never flat - Newell weighs the
    /// whole loop, so a local wobble cannot tip the answer the way a badly chosen triple would.
    /// Returns zero for a loop that encloses no area in any plane (a line doubled back on itself).
    /// </summary>
    private static Vector3 BestFitNormal(IReadOnlyList<Vector3> loop)
    {
        var normal = Vector3.Zero;
        for (int i = 0; i < loop.Count; i++)
        {
            var a = loop[i];
            var b = loop[(i + 1) % loop.Count];
            normal += new Vector3(
                (a.Y - b.Y) * (a.Z + b.Z),
                (a.Z - b.Z) * (a.X + b.X),
                (a.X - b.X) * (a.Y + b.Y));
        }

        return normal.LengthSquared < 1e-12 ? Vector3.Zero : normal.Normalize();
    }

    /// <summary>
    /// The rectangle, offset beyond the mould, that the flange sweeps out to. Built in the plane
    /// perpendicular to <see cref="PartingMeshParameters.Axis"/>, so it tracks the pull direction.
    /// </summary>
    public Result<IReadOnlyList<Vector3>> GenerateOuterContour(MouldMesh mould, PartingMeshParameters parameters) =>
        _parting.GenerateOuterBoxContour(mould.Mesh, parameters.Axis, parameters.OuterContourMargin);

    /// <summary>
    /// Builds the flange as a zero-thickness surface running from the parting line out to
    /// <paramref name="outerContour"/>. Kept separate from <see cref="ExtrudeFlange"/> so a depth
    /// change only re-runs the cheap extrusion, not this.
    /// </summary>
    /// <param name="body">
    /// The body the parting line was traced on. Optional, but supplying it is what lets the flange
    /// guarantee its seal: the inner rim is placed by footprint arithmetic, which leaves a few
    /// vertices sitting fractionally outside the body, and each one is a hairline bridge that
    /// survives the cut and keeps the mould in one piece. With the body in hand those vertices are
    /// pushed inside it. Without it the flange is built as before and the cut relies on
    /// <see cref="PartingMeshParameters.Depth"/> being thick enough to swallow the leak.
    /// </param>
    public Result<IMesh> GenerateFlangeSurface(
        PartingLine partingLine, IReadOnlyList<Vector3> outerContour, PartingMeshParameters parameters,
        BodyMesh body)
    {
        if (!partingLine.IsValid) return MeshErrors.InvalidPartingLine;
        if (parameters.Axis == Vector3.Zero) return MeshErrors.InvalidPullDirection;

        var flatContour = outerContour
            .Select(v => PartingFrame.ToPlane(v, parameters.Axis))
            .ToList();

        // One surface for every loop, holes included, so it is returned as it is: the patches the other
        // sweeps add over a hole would only sit on top of what the bisector already spans there.
        if (parameters.Sweep == PartingMeshSweep.SkinBisector)
        {
            return SkinBisector.Build(
                _engine,
                partingLine,
                body.Mesh,
                body.ParentMould.HasValue ? body.ParentMould.Value.Mesh : null);
        }

        // One surface over the whole footprint, found rather than swept, so there is no outer contour
        // to reach and no hole to patch: it spans whatever the body leaves open.
        if (parameters.Sweep == PartingMeshSweep.HeightField)
        {
            return HeightFieldParting.Build(
                _engine,
                partingLine,
                body.Mesh,
                body.ParentMould.HasValue ? body.ParentMould.Value.Mesh : null,
                parameters.Axis,
                HeightFieldOptionsOf(parameters));
        }

        var meshes = new List<IMesh>();

        Result<IMesh> outerMeshResult;
        if (parameters.Sweep == PartingMeshSweep.MouldLoft)
        {
            // The only sweep that asks the mould where the flange should come out, so it is the only
            // one that needs it. A body handed over without one is a caller that never had a mould
            // rather than a caller in error, so it falls back to the marching sweep instead of failing.
            outerMeshResult = body.ParentMould.HasValue
                ? _parting.GenerateMouldLoftFlangeMesh(
                    partingLine.Loops[0],
                    parameters.Axis,
                    body.Mesh,
                    body.ParentMould.Value.Mesh,
                    options: parameters.Loft)
                : _parting.GenerateSurfaceSweepFlangeMesh3D(
                    partingLine.Loops[0],
                    parameters.Axis,
                    body.Mesh,
                    parameters.StepDistanceMm,
                    boundsMarginMm: parameters.OuterContourMargin);
        }
        else if (parameters.Sweep == PartingMeshSweep.SurfaceSweep)
        {
            outerMeshResult = _parting.GenerateSurfaceSweepFlangeMesh3D(
                partingLine.Loops[0],
                parameters.Axis,
                body.Mesh,
                parameters.StepDistanceMm,
                boundsMarginMm: parameters.OuterContourMargin);
        }
        else
        {
            outerMeshResult = _parting.GenerateWavefrontFlangeMesh(
                partingLine.Loops[0],
                flatContour,
                parameters.Axis,
                parameters.StepDistanceMm,
                overhangTargetSlopeDeg: parameters.FlangeMaxSlopeDeg,
                sealAgainst: body.Mesh,
                launchSurface: parameters.Sweep == PartingMeshSweep.TangentLaunch ? body.Mesh : null,
                launchHoldMm: parameters.NormalFollowMm,
                rawFlange: parameters.RawFlange,
                launchSmoothingPasses: parameters.NormalSmoothingPasses);
        }

        if (outerMeshResult.IsFailure) return outerMeshResult;
        meshes.Add(outerMeshResult.Value);

        // Generate shut-off surfaces for any internal holes (e.g. tunnels in the body)
        for (int i = 1; i < partingLine.Loops.Count; i++)
        {
            var patchResult = _parting.GenerateHolePatch(partingLine.Loops[i], parameters.Axis, body.Mesh);
            if (patchResult.IsSuccess)
                meshes.Add(patchResult.Value);
        }

        return Combine(meshes);
    }

    /// <summary>
    /// Reports where the flange's inner rim sits relative to the body it has to seal against. Any
    /// point outside the body is a bridge the cut will leave behind, so this is what tells a caller
    /// whether the parting mesh can sever the mould before it spends a boolean finding out.
    /// </summary>
    public Result<IReadOnlyList<FlangeSealPoint>> InspectFlangeSeal(
        IMesh flangeSurface, BodyMesh body, PartingLine partingLine, PartingMeshParameters parameters)
    {
        if (!partingLine.IsValid) return MeshErrors.InvalidPartingLine;

        return _parting.InspectFlangeSeal(
            flangeSurface, body.Mesh, parameters.Axis, partingLine.Loops[0]);
    }

    /// <summary>
    /// Thickens a flange surface into the closed solid the mould is actually cut with. Cheap enough
    /// to re-run whenever <see cref="PartingMeshParameters.Depth"/> changes.
    /// </summary>
    public Result<IMesh> ExtrudeFlange(IMesh surface, PartingMeshParameters parameters)
    {
        // A height field is thickened along its own axis, not along its normals. The two faces are the
        // same surface moved apart, which cannot cross however steep it is, so there is nothing to
        // repair and nothing is repaired.
        if (parameters.Sweep == PartingMeshSweep.HeightField)
            return HeightFieldParting.Slab(_engine, surface, parameters.Axis, parameters.Depth);

        if (parameters.Thickening == PartingMeshThickening.Offset)
        {
            return _parting.ThickenFlange(
                surface, parameters.Axis, parameters.Depth, parameters.OffsetVoxelSizeMm);
        }

        // Repaired after thickening, not before. Extruding is what creates the crossings here: it
        // copies the surface to two sheets offset along one axis, so anywhere the surface is steeper
        // than the slab is thick the two sheets pass through each other. Measured on chin, a flange
        // with no self-intersections at all becomes a cutter with 544.
        //
        // That is why the offset route existed - a distance field cannot represent a crossing, so it
        // sidestepped them. Repairing by cutting reaches the same place without the voxel grid: the
        // same chin cutter comes back with 26, still watertight, and with fewer triangles than it
        // started with. Relaxing, which is what this used to get by default, took it to 1,107.
        var extruded = parameters.Thickening == PartingMeshThickening.ExtrudeFacingFolds
            ? _parting.ExtrudeFlangeFacingFolds(surface, parameters.Depth)
            : _parting.ExtrudeFlange(surface, parameters.Axis, parameters.Depth);
        return RepairIfSelfIntersecting(extruded);
    }

    /// <summary>
    /// Runs the whole parting-mesh build for a committed line, in one call. Resolves the axis first,
    /// so the caller may pass either kind of <see cref="PartingMeshParameters"/>.
    /// </summary>
    public Result<IMesh> GeneratePartingMesh(
        MouldMesh mould, PartingLine partingLine, PartingMeshParameters parameters)
    {
        var resolved = ResolveAxis(partingLine, parameters);
        if (resolved.IsFailure) return resolved.Error;
        parameters = resolved.Value;

        var contourResult = GenerateOuterContour(mould, parameters);
        if (contourResult.IsFailure) return contourResult.Error;

        // The body is what the flange has to seal against. A replay failure isn't fatal - the flange
        // is still built, just without the guarantee - so this deliberately does not propagate.
        var bodyResult = GetBodyMesh(mould);
        if (bodyResult.IsFailure) return bodyResult.Error;

        var surfaceResult = GenerateFlangeSurface(partingLine, contourResult.Value, parameters, bodyResult.Value);
        if (surfaceResult.IsFailure) return surfaceResult.Error;

        return ExtrudeFlange(surfaceResult.Value, parameters);
    }

    /// <summary>
    /// Splits <paramref name="mould"/> with an already-built parting solid, returning both halves.
    /// </summary>
    /// <param name="partingMesh">
    /// A closed solid that fully spans the mould's cross-section along the parting surface. It is a
    /// produced artifact, not a mould, so it stays a bare <see cref="IMesh"/>. It must be the extruded
    /// solid rather than the flange surface it came from - a zero-thickness cutter subtracts to
    /// nothing and leaves the mould in one piece, reported as
    /// <see cref="MeshErrors.SplitProducedSinglePiece"/>.
    /// </param>
    /// <param name="separationAxis">
    /// The axis the two halves come apart along, which is the axis <paramref name="partingMesh"/> was
    /// built perpendicular to. This is not always the pull direction: a flange built on a fixed axis
    /// separates along that axis no matter which pull direction produced the parting line.
    /// </param>
    public Result<(IMesh Positive, IMesh Negative)> SplitMould(
        MouldMesh mould, IMesh partingMesh, PartingLine partingLine, Vector3 separationAxis)
    {
        if (partingMesh is null) return MeshErrors.NullSource;
        if (!partingLine.IsValid) return MeshErrors.InvalidPartingLine;
        if (separationAxis == Vector3.Zero) return MeshErrors.InvalidPullDirection;

        var axis = separationAxis.Normalize();

        var cutResult = _engine.Booleans.Subtract(mould.Mesh, partingMesh);
        if (cutResult.IsFailure) return cutResult.Error;

        var componentsResult = _engine.Evaluators.SeparateComponents(cutResult.Value);
        if (componentsResult.IsFailure) return componentsResult.Error;

        // Biggest first, then the first piece is one half and everything else is the other.
        //
        // No vote and no severed check. Both used to live here and both were doing harm: the check
        // reported SplitProducedSinglePiece whenever the subtraction was judged not to have severed,
        // and the side test was a majority sample of each piece's vertices against the nearest
        // parting point, which could put both pieces on the same side and report the same error.
        // Measured on scalp, the raw subtraction gives two pieces at 56% and 43% of the mould at
        // every cutter depth and both thickenings - unambiguous by size, and still failing here.
        //
        // Ordering by volume is what makes "the first one" mean something: the pieces come back in
        // whatever order the component walk found them, so without it which half is Positive would
        // vary between runs of the same recipe.
        var components = componentsResult.Value
            .OrderByDescending(PartingPieces.Volume)
            .ToList();

        if (components.Count == 0) return MeshErrors.SplitProducedSinglePiece;

        var positiveResult = Combine([components[0]]);
        if (positiveResult.IsFailure) return positiveResult.Error;

        if (components.Count == 1)
            return (positiveResult.Value, components[0]);

        var negativeResult = Combine(components.Skip(1).ToList());
        if (negativeResult.IsFailure) return negativeResult.Error;

        return (positiveResult.Value, negativeResult.Value);
    }

    /// <summary>
    /// Runs the engine's self-intersection repair over a flange or cutter, but only when it has some.
    ///
    /// <para>
    /// This is <see cref="IGeometryModifiers.RepairSelfIntersections"/>, which resolves the crossings
    /// themselves. It is emphatically not a uniform remesh: one used to stand at the end of the
    /// flange build and it was the cause of the very failure it looks like it would fix - on every
    /// body measured it returned a mesh whose vertices largely coincided, thousands of zero-area
    /// faces, which is what the mould boolean was refusing to cut with.
    /// </para>
    ///
    /// <para>
    /// On MeshLib this asked for cutting rather than relaxing: relaxation made every crossing count it
    /// was measured on worse (larynx's cutter 3,649 to 11,555), while cutting the region out and
    /// re-filling it brought the same cutters down to tens. GeometryEngine has one repair, which
    /// re-cuts surfaces that pass through each other, so there is no choice left to make - but the
    /// two guards below stay, since they are about what any repair is allowed to hand back.
    /// </para>
    ///
    /// <para>
    /// Gated on there being something to repair so a mesh that is already clean is never rebuilt,
    /// and falling back to the original on failure, since a cutter with crossings still splits most
    /// moulds and is a better outcome than none at all.
    /// </para>
    /// </summary>
    private Result<IMesh> RepairIfSelfIntersecting(Result<IMesh> flange)
    {
        if (flange.IsFailure) return flange;

        var topology = _engine.Evaluators.ValidateTopology(flange.Value);
        var crossings = _engine.Evaluators.CountSelfIntersections(flange.Value);
        if (topology.IsFailure || crossings.IsFailure || crossings.Value == 0) return flange;

        var repaired = _engine.Modifiers.RepairSelfIntersections(flange.Value);
        if (repaired.IsFailure) return flange;

        // A repair that opened the cutter up is refused whatever it did to the crossing count: the
        // boolean needs a closed solid, and cutting is the one method that can take a hole out of a
        // sheet this thin. Only meaningful once the mesh is closed to begin with - a flange surface
        // is open by construction and stays that way.
        if (topology.Value.IsWatertight)
        {
            var closed = _engine.Evaluators.ValidateTopology(repaired.Value);
            if (closed.IsFailure || !closed.Value.IsWatertight) return flange;
        }

        // Only kept if it actually helped. The repair subdivides and relaxes around each crossing, so
        // on a badly folded surface it can leave more than it found.
        var after = _engine.Evaluators.CountSelfIntersections(repaired.Value);
        if (after.IsFailure || after.Value >= crossings.Value)
            return flange;

        return repaired;
    }

    /// <summary>
    /// The flange surface for a resolved recipe, contour and body included. The stage-by-stage
    /// callers build these separately because they show each one; the recipe-driven paths just need
    /// the surface.
    /// </summary>
    private Result<IMesh> GenerateFlangeSurfaceFor(
        MouldMesh mould, PartingLine partingLine, PartingMeshParameters parameters)
    {
        var contour = GenerateOuterContour(mould, parameters);
        if (contour.IsFailure) return contour.Error;

        var body = GetBodyMesh(mould);
        if (body.IsFailure) return body.Error;

        return GenerateFlangeSurface(partingLine, contour.Value, parameters, body.Value);
    }

    /// <summary>
    /// How far past the mould, as a fraction of its own extent, the half-space tool is carried. It
    /// only has to clear the mould; the excess costs nothing because none of it meets anything.
    /// </summary>
    private const double HalfSpaceOvershoot = 0.25;

    /// <summary>
    /// Divides <paramref name="mould"/> by taking each half straight from a boolean, using a solid
    /// that covers one side of <paramref name="flangeSurface"/> - see
    /// <see cref="PartingSplitMethod.ShiftedHalfSpaces"/>.
    ///
    /// <para>
    /// Takes the flange <em>surface</em>, not the extruded cutter: the tool it needs reaches all the
    /// way to one side rather than straddling the parting, and the gap comes from shifting it.
    /// </para>
    /// </summary>
    public Result<(IMesh Positive, IMesh Negative)> SplitMouldByHalfSpaces(
        MouldMesh mould, IMesh flangeSurface, PartingMeshParameters parameters)
    {
        if (flangeSurface is null) return MeshErrors.NullSource;
        if (parameters.Axis == Vector3.Zero) return MeshErrors.InvalidPullDirection;

        var axis = parameters.Axis.Normalize();

        // The plane the wall is carried up to, past everything the mould reaches along the axis, so
        // the only part of the tool the mould can meet is the parting surface itself.
        double extent = ExtentAlong(mould.Mesh, axis);
        if (extent <= 0.0) return MeshErrors.NullSource;

        double top = double.MinValue;
        foreach (var vertex in mould.Mesh.Vertices)
            top = Math.Max(top, vertex.Dot(axis));
        top += extent * HalfSpaceOvershoot;

        if (parameters.Sweep == PartingMeshSweep.HeightField)
        {
            var halves = HeightFieldHalves(mould, flangeSurface, parameters);
            if (halves.IsFailure) return halves.Error;
            return (halves.Value.Lower, halves.Value.Upper);
        }

        // Repaired as well as the surface it came from. Sweeping the flange along the axis is only
        // fold-free while the flange is a height field over the axis plane, and a sweep that follows
        // the body's normals deliberately is not one - so the tool can pick up crossings the surface
        // did not have.
        var toolResult = RepairIfSelfIntersecting(
            _parting.ExtrudeFlangeToSolid(
                flangeSurface, axis, top,
                roundingMm: 0.0,
                voxelSizeMm: parameters.OffsetVoxelSizeMm));
        if (toolResult.IsFailure) return toolResult.Error;

        // Half a gap each way, so the halves end up a full gap apart and neither operation sees the
        // tool where the other one did.
        var step = axis * (parameters.Depth * 0.5);

        // Positive is what the tool takes away; negative is what it overlaps.
        //
        // Each shift moves the tool so that its own half loses the gap, which means they go the
        // opposite way from the obvious one: shifting the tool along the axis makes the subtraction
        // remove less and the intersection keep more, so shifting each toward its own result is what
        // grows both and leaves them overlapping - measured at 103% to 109% of the mould between them.
        var lowered = _engine.Transforms.Translate(toolResult.Value, -step);
        if (lowered.IsFailure) return lowered.Error;

        var raised = _engine.Transforms.Translate(toolResult.Value, step);
        if (raised.IsFailure) return raised.Error;

        var positive = _engine.Booleans.Subtract(mould.Mesh, lowered.Value);
        if (positive.IsFailure) return positive.Error;

        var negative = _engine.Booleans.Intersect(mould.Mesh, raised.Value);
        if (negative.IsFailure) return negative.Error;

        // A half that came back empty means the tool did not cover the side it was meant to, which
        // this approach cannot report for itself - it hands back one intact mould and one nothing,
        // both of them valid meshes. The contour report says which way it went wrong.
        if (positive.Value.IsEmpty || negative.Value.IsEmpty)
        {
            var contours = _parting.InspectCutContours(mould.Mesh, toolResult.Value);
            string detail = contours.IsSuccess ? contours.Value.Describe() : "contours could not be measured";
            return new Error("Geometry.PartingMeshDidNotDivide",
                $"The parting mesh left one half empty, so it does not divide the mould - {detail}.");
        }

        return (positive.Value, negative.Value);
    }

    /// <summary>The mesh's extent along <paramref name="axis"/>, which world bounds cannot give for
    /// an axis that is not one of theirs.</summary>
    private static double ExtentAlong(IMesh mesh, Vector3 axis)
    {
        double min = double.MaxValue, max = double.MinValue;
        foreach (var vertex in mesh.Vertices)
        {
            double along = vertex.Dot(axis);
            min = Math.Min(min, along);
            max = Math.Max(max, along);
        }

        return max > min ? max - min : 0.0;
    }

    /// <summary>
    /// Subtracts <paramref name="cutter"/> from the mould and returns the result as it comes - no
    /// separation, no side test, no check that anything was severed. See
    /// <see cref="PartingSplitMethod.SubtractOnly"/>.
    /// </summary>
    public Result<IMesh> CutMouldWith(MouldMesh mould, IMesh cutter)
    {
        if (mould is null || cutter is null) return MeshErrors.NullSource;

        return _engine.Booleans.Subtract(mould.Mesh, cutter);
    }

    // Cut subtracts the parting mesh and leaves the result as one mesh; SplitMould separates the two halves.
    public Result<IMesh> CutMould(MouldMesh mould, PartingLineParameters lineParameters, PartingMeshParameters meshParameters)
    {
        var cut = CutMouldReporting(mould, lineParameters, meshParameters);
        return cut.IsFailure ? cut.Error : Result.Success(cut.Value.Mesh);
    }

    /// <summary>
    /// <see cref="CutMould"/>, handing back what the check noticed along with the mesh. A recipe that
    /// asks for <see cref="PartingSplitVerification.Checked"/> is refused here if the split is wrong,
    /// and comes back with its warnings if it is merely awkward; any other recipe is cut exactly as it
    /// always was and reports <see cref="PartingSplitReport.Unchecked"/>.
    /// </summary>
    public Result<PartingCut> CutMouldReporting(
        MouldMesh mould, PartingLineParameters lineParameters, PartingMeshParameters meshParameters)
    {
        var lineResult = GeneratePartingLine(mould, lineParameters);
        if (lineResult.IsFailure)
            return lineResult.Error;

        if (meshParameters.SplitMethod == PartingSplitMethod.SideSolid)
        {
            var sided = SplitBySideSolid(mould, lineResult.Value, meshParameters);
            if (sided.IsFailure) return sided.Error;

            var both = Combine([sided.Value.Positive, sided.Value.Negative]);
            if (both.IsFailure) return both.Error;
            return new PartingCut(both.Value, sided.Value.Report);
        }

        if (meshParameters.SplitMethod == PartingSplitMethod.ShiftedHalfSpaces)
        {
            var resolvedCut = ResolveAxis(lineResult.Value, meshParameters);
            if (resolvedCut.IsFailure) return resolvedCut.Error;

            var surface = GenerateFlangeSurfaceFor(mould, lineResult.Value, resolvedCut.Value);
            if (surface.IsFailure) return surface.Error;

            // The one half-space cut that is checked: a height field's tools are clean solids built
            // from its own grid, so its halves can be held to everything a severed cut's are.
            if (IsCheckedHeightField(resolvedCut.Value))
            {
                var body = GetBodyMesh(mould);
                if (body.IsFailure) return body.Error;

                var verified = SplitHeightFieldVerified(mould, surface.Value, body.Value, resolvedCut.Value);
                if (verified.IsFailure) return verified.Error;

                var joined = Combine([verified.Value.Positive, verified.Value.Negative]);
                if (joined.IsFailure) return joined.Error;
                return new PartingCut(joined.Value, verified.Value.Report);
            }

            var halves = SplitMouldByHalfSpaces(mould, surface.Value, resolvedCut.Value);
            if (halves.IsFailure) return halves.Error;

            // The joined result is just the two halves side by side. They are disjoint - that is what
            // the gap is - so combining them is a concatenation and not another boolean to go wrong.
            return Unchecked(Combine([halves.Value.Positive, halves.Value.Negative]));
        }

        // Built here rather than through GeneratePartingMesh because the flange itself, not only the
        // cutter extruded from it, is what gets corrected when the cut leaves specks.
        var resolved = ResolveAxis(lineResult.Value, meshParameters);
        if (resolved.IsFailure) return resolved.Error;
        var parameters = resolved.Value;

        var contourResult = GenerateOuterContour(mould, parameters);
        if (contourResult.IsFailure) return contourResult.Error;

        var bodyResult = GetBodyMesh(mould);
        if (bodyResult.IsFailure) return bodyResult.Error;

        var surfaceResult = GenerateFlangeSurface(lineResult.Value, contourResult.Value, parameters, bodyResult.Value);
        if (surfaceResult.IsFailure) return surfaceResult.Error;

        // Subtract succeeds even when the parting mesh removes nothing (too thin, doesn't span the
        // cross-section, degenerate flange), handing back an intact mould, so this method alone
        // takes the cut as it comes.
        if (parameters.SplitMethod == PartingSplitMethod.SubtractOnly)
        {
            var cutter = ExtrudeFlange(surfaceResult.Value, parameters);
            if (cutter.IsFailure) return cutter.Error;
            return Unchecked(_engine.Booleans.Subtract(mould.Mesh, cutter.Value));
        }

        // The one place a new recipe and an old one part ways. Everything above is shared, so a
        // checked split is built from the same line, axis and flange an unchecked one would be.
        if (parameters.Verification == PartingSplitVerification.Checked)
        {
            var verified = SplitVerified(mould, surfaceResult.Value, bodyResult.Value, lineResult.Value, parameters);
            if (verified.IsFailure) return verified.Error;

            var joined = Combine([verified.Value.Positive, verified.Value.Negative]);
            if (joined.IsFailure) return joined.Error;
            return new PartingCut(joined.Value, verified.Value.Report);
        }

        var cleanResult = CutClear(mould, surfaceResult.Value, bodyResult.Value, parameters);
        if (cleanResult.IsFailure) return cleanResult.Error;
        var (cut, components, _, _) = cleanResult.Value;

        // A cut that actually severed leaves the result in two or more pieces, so fewer is the signal
        // that it didn't - surfaced rather than returning an unsevered mould as success. Pieces, not
        // components: specks used to pass for the second piece. Any the correction could not clear
        // are left out of the result, so neither the workspace nor an export carries them.
        var pieces = PartingPieces.Substantial(components);
        if (pieces.Count < 2)
            return MeshErrors.SplitProducedSinglePiece;

        return Unchecked(pieces.Count == components.Count
            ? Result.Success(cut)
            : Combine([.. pieces]));
    }

    private static Result<PartingCut> Unchecked(Result<IMesh> cut) =>
        cut.IsFailure ? cut.Error : new PartingCut(cut.Value, PartingSplitReport.Unchecked);

    /// <summary>
    /// Cuts the mould with the cutter thickened from <paramref name="flangeSurface"/> and returns the
    /// two halves only if they pass the check - see <see cref="PartingSplitVerifier"/> for what is
    /// refused and what is only warned of.
    ///
    /// <para>
    /// This is the one route a checked split takes, whoever asks: the view's preview, Apply, and a
    /// replay of a recipe that was committed checked. They used to differ. The preview took the biggest
    /// component as one half and everything else as the other without asking whether anything had
    /// severed, so an uncut mould and a speck came back as two halves there and as an error on Apply.
    /// One route means what is reviewed is what is committed.
    /// </para>
    ///
    /// <para>
    /// It takes the flange surface rather than a finished cutter because the speck correction works on
    /// the surface: where the first cut leaves slivers, the flange is sunk round them and re-thickened.
    /// Every cutter built on the way is checked before it is used, not only the first.
    /// </para>
    /// </summary>
    /// <param name="parameters">Resolved - see <see cref="ResolveAxis"/>. The axis is the one the halves are pulled along.</param>
    public Result<VerifiedParting> SplitVerified(
        MouldMesh mould, IMesh flangeSurface, BodyMesh body, PartingLine partingLine, PartingMeshParameters parameters)
    {
        if (mould is null || flangeSurface is null || body is null || parameters is null) return MeshErrors.NullSource;
        if (partingLine is null || !partingLine.IsValid) return MeshErrors.InvalidPartingLine;
        if (parameters.Axis == Vector3.Zero) return MeshErrors.InvalidPullDirection;

        var verifier = new PartingSplitVerifier(_engine, _parting);

        var seal = verifier.CheckSeal(flangeSurface, body, partingLine, parameters);
        if (seal.IsFailure) return seal.Error;

        var cleared = CutClear(mould, flangeSurface, body, parameters, verifier.CheckCutter);
        if (cleared.IsFailure) return cleared.Error;
        var (_, components, cutter, surface) = cleared.Value;

        var report = verifier.CheckPieces(mould, body, surface, cutter, components, parameters.Axis.Normalize());
        if (report.IsFailure) return report.Error;

        // Exactly two by now, biggest first, so the same recipe names the same half Positive every run.
        var pieces = PartingPieces.Substantial(components);
        return new VerifiedParting(pieces[0], pieces[1], report.Value);
    }

    private static HeightFieldOptions HeightFieldOptionsOf(PartingMeshParameters parameters) => new()
    {
        CellMm = parameters.HeightFieldCellMm,
        MaxSlopeDeg = parameters.HeightFieldMaxSlopeDeg,
        HoldLine = parameters.HeightFieldHoldLine,
        LineToleranceMm = parameters.HeightFieldLineToleranceMm,
        OnLine = parameters.HeightFieldOnLine,
        LaunchDeg = parameters.HeightFieldLaunchDeg,
        LaunchReachMm = parameters.HeightFieldLaunchReachMm,
        LaunchBackMm = parameters.HeightFieldLaunchBackMm,
        LeaveSquare = parameters.HeightFieldLeaveSquare,
        StraightPastEnds = parameters.HeightFieldStraightPastEnds,
    };

    private static bool IsCheckedHeightField(PartingMeshParameters parameters) =>
        parameters.Sweep == PartingMeshSweep.HeightField
        && parameters.SplitMethod == PartingSplitMethod.ShiftedHalfSpaces
        && parameters.Verification == PartingSplitVerification.Checked;

    /// <summary>
    /// The two halves of a mould cut by a height-field surface, each taken straight from a boolean:
    /// what the mould shares with everything under the surface, and with everything over it. The
    /// tools stop half the gap short of the surface each, so the halves end a full gap apart.
    /// </summary>
    /// <param name="admit">Asked of each tool before it cuts.</param>
    private Result<(IMesh Lower, IMesh Upper)> HeightFieldHalves(
        MouldMesh mould, IMesh surface, PartingMeshParameters parameters, Func<IMesh, Result>? admit = null)
    {
        var axis = parameters.Axis.Normalize();
        double floor = double.MaxValue, ceiling = double.MinValue;
        foreach (var vertex in mould.Mesh.Vertices)
        {
            double along = vertex.Dot(axis);
            floor = Math.Min(floor, along);
            ceiling = Math.Max(ceiling, along);
        }

        double past = Math.Max(1.0, (ceiling - floor) * HalfSpaceOvershoot);
        var tools = HeightFieldParting.Tools(_engine, surface, axis, parameters.Depth, floor - past, ceiling + past);
        if (tools.IsFailure) return tools.Error;

        if (admit is not null)
        {
            var below = admit(tools.Value.Below);
            if (below.IsFailure) return below.Error;
            var above = admit(tools.Value.Above);
            if (above.IsFailure) return above.Error;
        }

        var lower = _engine.Booleans.Intersect(mould.Mesh, tools.Value.Below);
        if (lower.IsFailure) return lower.Error;

        var upper = _engine.Booleans.Intersect(mould.Mesh, tools.Value.Above);
        if (upper.IsFailure) return upper.Error;

        if (lower.Value.IsEmpty || upper.Value.IsEmpty)
            return new Error("Geometry.PartingMeshDidNotDivide",
                "The parting surface left one half empty, so it does not divide the mould: it passes wholly " +
                "above or below it.");

        return (lower.Value, upper.Value);
    }

    /// <summary>
    /// Cuts the mould with a height-field surface's two tools and returns the halves only if they pass
    /// the check - the half-space counterpart of <see cref="SplitVerified"/>, held to the same gates.
    ///
    /// <para>
    /// The cutter those gates are asked of is the kerf: the slab between the two tools' faces, which is
    /// exactly what the cut takes out of the mould (see <see cref="HeightFieldParting.Slab"/>). It has
    /// to be a clean closed solid that does not cross itself, as any cutter does, and so does each
    /// tool. The mould less the kerf has to be the two halves and nothing else: two pieces, no specks,
    /// neither a crumb, both closed, volume conserved, the mould's own surface untouched away from the
    /// cut. A half that came back in two parts is three pieces and is refused as such.
    /// </para>
    ///
    /// <para>
    /// The seal is the one gate not asked, because there is nothing for it to ask about. It looks for
    /// the flange's inner edge coming out of the body, which leaves a bridge of mould across the
    /// parting; this surface has no inner edge - it carries on through the body to the far side - and
    /// a bridge, were there one, is a mould that did not come apart, which the piece count catches.
    /// </para>
    ///
    /// <para>
    /// Specks are cleared as the severed route clears them: where the cut leaves one, the surface is
    /// moved there and the mould is cut again, as many times over (<see cref="CutClearHeightField"/>).
    /// The difference is in how the surface is moved. A flange is sunk into the body along the body's
    /// normals, which would leave this surface no longer a height field, and the whole of this route
    /// rests on its being one; here the facets over a speck move along the axis to the far side of it.
    /// A cut that still leaves specks after that is refused, and how many were cleared is in the
    /// report.
    /// </para>
    /// </summary>
    /// <param name="parameters">Resolved - see <see cref="ResolveAxis"/>.</param>
    public Result<VerifiedParting> SplitHeightFieldVerified(
        MouldMesh mould, IMesh surface, BodyMesh body, PartingMeshParameters parameters)
    {
        if (mould is null || surface is null || body is null || parameters is null) return MeshErrors.NullSource;
        if (parameters.Axis == Vector3.Zero) return MeshErrors.InvalidPullDirection;

        var verifier = new PartingSplitVerifier(_engine, _parting);

        var cleared = CutClearHeightField(mould, surface, parameters, verifier.CheckCutter);
        if (cleared.IsFailure) return cleared.Error;
        var (components, kerf, cut, specksCleared) = cleared.Value;

        var report = verifier.CheckPieces(mould, body, cut, kerf, components, parameters.Axis.Normalize());
        if (report.IsFailure) return report.Error;

        // Exactly two by now, biggest first, as the severed route names them.
        var pieces = PartingPieces.Substantial(components);
        return new VerifiedParting(pieces[0], pieces[1], report.Value with { SpecksCleared = specksCleared });
    }

    /// <summary>
    /// Cuts the mould with a height-field surface's two tools, and where that leaves specks, moves the
    /// surface past them and cuts again - <see cref="CutClear"/> for a surface that has to stay a
    /// height field, with the same number of passes and the same clearance.
    ///
    /// <para>
    /// A speck is mould shut in between the cut and the body. The bodies this is run on have, here and
    /// there along the line, a fin a few tenths of a millimetre thick standing off the skin with a
    /// groove or a pocket behind it - smaller than a cell of the grid, and smaller than anything the
    /// line follows. The surface leaves the line through the groove, and what mould is in the groove on
    /// the far side of the cut has the body all round it: it belongs to neither half. Moved to the
    /// other side of that mould, the surface leaves it joined to the half it can be pulled out with.
    /// </para>
    ///
    /// <para>
    /// Nothing is thrown away. A cut that still leaves specks after the last pass is refused as
    /// before, and how many were cleared is in the report.
    /// </para>
    /// </summary>
    /// <param name="admit">Asked of the kerf and of both tools on every pass, the ones built from a moved surface as much as the first.</param>
    /// <returns>Everything the cut left, the kerf and the surface that made it, and how many specks moving the surface cleared.</returns>
    internal Result<(IReadOnlyList<IMesh> Components, IMesh Kerf, IMesh Surface, int SpecksCleared)> CutClearHeightField(
        MouldMesh mould, IMesh surface, PartingMeshParameters parameters, Func<IMesh, Result>? admit = null)
    {
        var axis = parameters.Axis.Normalize();
        int first = -1;
        for (int pass = 0; ; pass++)
        {
            var kerf = HeightFieldParting.Slab(_engine, surface, axis, parameters.Depth);
            if (kerf.IsFailure) return kerf.Error;

            if (admit is not null)
            {
                var admitted = admit(kerf.Value);
                if (admitted.IsFailure) return admitted.Error;
            }

            var halves = HeightFieldHalves(mould, surface, parameters, admit);
            if (halves.IsFailure) return halves.Error;

            var lower = _engine.Evaluators.SeparateComponents(halves.Value.Lower);
            if (lower.IsFailure) return lower.Error;
            var upper = _engine.Evaluators.SeparateComponents(halves.Value.Upper);
            if (upper.IsFailure) return upper.Error;

            IReadOnlyList<IMesh> components = [.. lower.Value, .. upper.Value];
            var under = lower.Value.Where(PartingPieces.IsSpeck).ToList();
            var over = upper.Value.Where(PartingPieces.IsSpeck).ToList();
            int specks = under.Count + over.Count;
            if (first < 0) first = specks;

            // As in CutClear: a cut that did not sever is not one that moving the surface can fix.
            if (specks == 0 || pass == SpeckPasses || PartingPieces.Substantial(components).Count < 2)
                return (components, kerf.Value, surface, Math.Max(0, first - specks));

            var moved = MoveHeightFieldPast(surface, under, over, axis, parameters.Depth);
            if (moved.IsFailure) return moved.Error;
            if (moved.Value.Moved == 0) return (components, kerf.Value, surface, Math.Max(0, first - specks));
            surface = moved.Value.Surface;
        }
    }

    /// <summary>
    /// The height-field surface with every facet that passes over a speck moved along the axis to the
    /// far side of it: down, past a speck the cut left in the lower half, and up past one it left in
    /// the upper. Each facet over a speck moves as it is, by as much as the speck is thick under the
    /// surface and the cut's depth and a margin more, so the surface clears the speck by what
    /// <see cref="SinkFlangeAround"/> sinks a flange into the body by. A speck thicker than
    /// <see cref="SpeckThickestMm"/> is no crumb and is left alone, to be refused.
    ///
    /// <para>
    /// The points move along the axis and nowhere else, so the surface still has one height over every
    /// point - sinking it along the body's normals, which is what is done to a flange, would not leave
    /// it so. Where a moved point was on the parting line the body is parted that much off the line
    /// there, for the width of the speck.
    /// </para>
    /// </summary>
    /// <param name="under">The specks the cut left in the lower half.</param>
    /// <param name="over">The specks it left in the upper half.</param>
    internal Result<(IMesh Surface, int Moved)> MoveHeightFieldPast(
        IMesh surface, IReadOnlyList<IMesh> under, IReadOnlyList<IMesh> over, Vector3 axis, double depth)
    {
        axis = axis.Normalize();
        var (u, v) = HeightFieldParting.Frame(axis);
        double clear = depth + SinkMarginMm;
        const double pad = 0.05;

        var points = surface.Vertices;
        var faces = surface.Triangles;
        int count = points.Length;
        var pu = new double[count];
        var pv = new double[count];
        var ph = new double[count];
        for (int i = 0; i < count; i++)
        {
            pu[i] = points[i].Dot(u); pv[i] = points[i].Dot(v); ph[i] = points[i].Dot(axis);
        }

        var shift = new double[count];
        foreach (var (specks, way) in new[] { (under, -1.0), (over, 1.0) })
            foreach (var speck in specks)
            {
                if (speck.Vertices.Length == 0) continue;

                double u0 = double.PositiveInfinity, u1 = double.NegativeInfinity, v0 = double.PositiveInfinity, v1 = double.NegativeInfinity;
                foreach (var q in speck.Vertices)
                {
                    double qu = q.Dot(u), qv = q.Dot(v);
                    u0 = Math.Min(u0, qu); u1 = Math.Max(u1, qu); v0 = Math.Min(v0, qv); v1 = Math.Max(v1, qv);
                }

                u0 -= pad; u1 += pad; v0 -= pad; v1 += pad;

                // The facets over it, and how far beyond the surface the speck reaches under them.
                var facets = new List<int>();
                for (int f = 0; (3 * f) + 2 < faces.Length; f++)
                    if (OverBox(pu, pv, faces[3 * f], faces[(3 * f) + 1], faces[(3 * f) + 2], u0, u1, v0, v1))
                        facets.Add(f);

                double thick = 0.0;
                foreach (var q in speck.Vertices)
                {
                    double qu = q.Dot(u), qv = q.Dot(v);
                    foreach (int f in facets)
                        if (HeightOn(pu, pv, ph, faces[3 * f], faces[(3 * f) + 1], faces[(3 * f) + 2], qu, qv) is { } on)
                        {
                            thick = Math.Max(thick, way * (q.Dot(axis) - on));
                            break;
                        }
                }

                double by = thick + clear;
                if (by > SpeckThickestMm) continue;

                foreach (int f in facets)
                    for (int k = 0; k < 3; k++)
                    {
                        int i = faces[(3 * f) + k];
                        if (Math.Abs(shift[i]) < by) shift[i] = way * by;
                    }
            }

        int moved = shift.Count(by => by != 0.0);
        if (moved == 0) return (surface, 0);

        var vertices = points.ToBuilder();
        for (int i = 0; i < count; i++)
            if (shift[i] != 0.0) vertices[i] = points[i] + (axis * shift[i]);

        var rebuilt = _engine.CreateMesh(vertices.ToImmutable(), surface.Triangles, surface.Metadata);
        if (rebuilt.IsFailure) return rebuilt.Error;
        return (rebuilt.Value, moved);
    }

    /// <summary>Whether a triangle, seen along the axis, overlaps a box - by its own three edges and the box's two.</summary>
    private static bool OverBox(double[] pu, double[] pv, int a, int b, int c, double u0, double u1, double v0, double v1)
    {
        if (Math.Max(pu[a], Math.Max(pu[b], pu[c])) < u0 || Math.Min(pu[a], Math.Min(pu[b], pu[c])) > u1) return false;
        if (Math.Max(pv[a], Math.Max(pv[b], pv[c])) < v0 || Math.Min(pv[a], Math.Min(pv[b], pv[c])) > v1) return false;

        Span<int> corner = [a, b, c];
        for (int k = 0; k < 3; k++)
        {
            int from = corner[k], to = corner[(k + 1) % 3], third = corner[(k + 2) % 3];
            double nu = pv[to] - pv[from], nv = pu[from] - pu[to];
            double inside = (nu * (pu[third] - pu[from])) + (nv * (pv[third] - pv[from]));
            if (inside == 0.0) continue;

            // The box is wholly beyond this edge when its corner furthest toward the triangle is.
            double sign = Math.Sign(inside);
            double cu = sign * nu > 0.0 ? u1 : u0, cv = sign * nv > 0.0 ? v1 : v0;
            if (sign * ((nu * (cu - pu[from])) + (nv * (cv - pv[from]))) < 0.0) return false;
        }

        return true;
    }

    /// <summary>The height of a triangle over a point seen along the axis, or nothing where the point is not under it.</summary>
    private static double? HeightOn(double[] pu, double[] pv, double[] ph, int a, int b, int c, double qu, double qv)
    {
        double d = ((pv[b] - pv[c]) * (pu[a] - pu[c])) + ((pu[c] - pu[b]) * (pv[a] - pv[c]));
        if (Math.Abs(d) < 1e-12) return null;

        double wa = (((pv[b] - pv[c]) * (qu - pu[c])) + ((pu[c] - pu[b]) * (qv - pv[c]))) / d;
        double wb = (((pv[c] - pv[a]) * (qu - pu[c])) + ((pu[a] - pu[c]) * (qv - pv[c]))) / d;
        double wc = 1.0 - wa - wb;
        const double slack = -1e-6;
        if (wa < slack || wb < slack || wc < slack) return null;
        return (wa * ph[a]) + (wb * ph[b]) + (wc * ph[c]);
    }

    /// <summary>
    /// The closed solid lying on one side of the parting surface, for the sweeps whose surface is the
    /// boundary of one. Only <see cref="PartingMeshSweep.SkinBisector"/> is: its surface is a level set,
    /// and the level set is meshed as the solid where the field is negative, clipped to a box round the
    /// mould. The other sweeps build an open sheet and have no such solid to offer.
    /// </summary>
    public Result<IMesh> GenerateSideSolid(MouldMesh mould, BodyMesh body, PartingLine partingLine, PartingMeshParameters parameters)
    {
        if (mould is null || body is null || parameters is null) return MeshErrors.NullSource;
        if (partingLine is null || !partingLine.IsValid) return MeshErrors.InvalidPartingLine;
        if (parameters.Sweep != PartingMeshSweep.SkinBisector) return PartingSplitErrors.NoSideSolid(parameters.Sweep);

        var solid = SkinBisector.Solid(_engine, partingLine, body.Mesh, mould.Mesh);
        return solid.IsFailure ? solid.Error : Result.Success(solid.Value.Solid);
    }

    /// <summary>
    /// <see cref="PartingSplitMethod.SideSolid"/> from a committed line: resolves the axis, builds the
    /// solid and splits with it.
    /// </summary>
    public Result<VerifiedParting> SplitBySideSolid(
        MouldMesh mould, PartingLine partingLine, PartingMeshParameters parameters)
    {
        var resolved = ResolveAxis(partingLine, parameters);
        if (resolved.IsFailure) return resolved.Error;

        var body = GetBodyMesh(mould);
        if (body.IsFailure) return body.Error;

        var solid = GenerateSideSolid(mould, body.Value, partingLine, resolved.Value);
        if (solid.IsFailure) return solid.Error;

        return SplitBySideSolid(mould, solid.Value, body.Value, resolved.Value);
    }

    /// <summary>
    /// Splits <paramref name="mould"/> with a solid covering one side of the parting surface: one half
    /// is the mould less the solid, the other the part of the mould inside it. Nothing is thickened and
    /// nothing has to sever.
    ///
    /// <para>
    /// Under <see cref="PartingSplitVerification.Checked"/> the solid is the cutter, and every refusal
    /// is asked of it as it is asked of a thickened flange: it has to be a clean closed solid that does
    /// not cross itself before it is used; the cut has to leave exactly two pieces of substance and no
    /// slivers, each closed and manifold; the pieces have to add up to the mould, with nothing set
    /// aside for a kerf because this cut removes no material; and the mould has to be unchanged away
    /// from the solid's surface. The seal has nothing to be asked: that check is for an open sheet
    /// whose inner edge can come out of the body and leave a bridge, and a closed solid has no edge.
    /// The two warnings are measured as before, the turned-over area on the part of the solid's own
    /// surface that lies in the mould's material.
    /// </para>
    /// </summary>
    /// <param name="parameters">Resolved - see <see cref="ResolveAxis"/>.</param>
    public Result<VerifiedParting> SplitBySideSolid(
        MouldMesh mould, IMesh sideSolid, BodyMesh body, PartingMeshParameters parameters)
    {
        if (mould is null || sideSolid is null || body is null || parameters is null) return MeshErrors.NullSource;
        if (parameters.Axis == Vector3.Zero) return MeshErrors.InvalidPullDirection;

        bool check = parameters.Verification == PartingSplitVerification.Checked;
        var verifier = new PartingSplitVerifier(_engine, _parting);
        if (check)
        {
            var admitted = verifier.CheckCutter(sideSolid);
            if (admitted.IsFailure) return admitted.Error;
        }

        var outside = _engine.Booleans.Subtract(mould.Mesh, sideSolid);
        if (outside.IsFailure) return outside.Error;
        var inside = _engine.Booleans.Intersect(mould.Mesh, sideSolid);
        if (inside.IsFailure) return inside.Error;

        // A solid that misses the mould, or swallows it, leaves one of the two empty.
        if (outside.Value.IsEmpty || inside.Value.IsEmpty) return MeshErrors.SplitProducedSinglePiece;

        if (!check)
        {
            return PartingPieces.IsSpeck(outside.Value) || PartingPieces.IsSpeck(inside.Value)
                ? MeshErrors.SplitProducedSinglePiece
                : new VerifiedParting(outside.Value, inside.Value, PartingSplitReport.Unchecked);
        }

        var components = new List<IMesh>();
        foreach (var half in new[] { outside.Value, inside.Value })
        {
            var separated = _engine.Evaluators.SeparateComponents(half);
            if (separated.IsFailure) return separated.Error;
            components.AddRange(separated.Value);
        }

        var report = verifier.CheckPieces(
            mould, body, sideSolid, sideSolid, components, parameters.Axis.Normalize(), kerfMm3: 0.0);
        if (report.IsFailure) return report.Error;

        // Exactly two by now, biggest first, as SplitVerified names them.
        var pieces = PartingPieces.Substantial(components);
        return new VerifiedParting(pieces[0], pieces[1], report.Value);
    }

    /// <summary>
    /// How many times a cut is made again after its surface has been moved off the specks the cut
    /// before it left: <see cref="CutClear"/> for a flange, <see cref="CutClearHeightField"/> for a
    /// height field. What the last of them leaves is refused.
    /// </summary>
    private const int SpeckPasses = 3;

    /// <summary>How far round a speck the flange is moved off it.</summary>
    private const double SpeckReachMm = 2.0;

    /// <summary>
    /// The thickest a speck may be, in mm, measured along the axis from the height-field surface to
    /// the speck's far side with the clearance added, for that surface to be moved past it. Anything
    /// thicker is no crumb: the surface is left where it is and the cut is refused for it. The same
    /// two millimetres a flange is moved within.
    /// </summary>
    private const double SpeckThickestMm = SpeckReachMm;

    /// <summary>How close outside the body a flange point has to lie to count as skimming it.</summary>
    private const double SkimMm = 0.5;

    /// <summary>
    /// How far past the cutter's own depth a skimming flange point is sunk into the cavity, and how far
    /// past it a height-field surface is taken beyond a speck.
    /// </summary>
    private const double SinkMarginMm = 0.1;

    /// <summary>
    /// Cuts the mould with the flange's cutter, and where that leaves specks, sinks the flange round
    /// them into the body's cavity and cuts again.
    ///
    /// <para>
    /// A speck is mould shut off between the cutter and a face the flange runs along (see
    /// <see cref="PartingPieces"/>). Along that run the two halves already meet at the face's far
    /// edge - the lower one holds nothing above the face - so moving the flange below the face,
    /// where there is only cavity, changes neither half; it only stops the cutter weaving in and out
    /// of the face. On scalp_bolus one pass moves 24 flange points and clears all seven specks, and
    /// the halves come out within 0.01 mL of where they were.
    /// </para>
    ///
    /// <para>
    /// Only round specks a cut actually left. Doing it everywhere the flange lies close to the body
    /// moved ten times as many points, left a speck of its own on scalp, and put crossings into
    /// chin's cutter that were not there before.
    /// </para>
    /// </summary>
    /// <param name="admit">
    /// Asked of every cutter before it is used, the re-thickened ones as much as the first. Sinking the
    /// flange is a change to the cutter, and a check that only saw the first would pass a cut made
    /// with one nobody had looked at.
    /// </param>
    /// <returns>The cut, its components, and the cutter and flange surface that made it.</returns>
    internal Result<(IMesh Cut, IReadOnlyList<IMesh> Components, IMesh Cutter, IMesh Surface)> CutClear(
        MouldMesh mould, IMesh surface, BodyMesh body, PartingMeshParameters parameters,
        Func<IMesh, Result>? admit = null)
    {
        for (int pass = 0; ; pass++)
        {
            var cutter = ExtrudeFlange(surface, parameters);
            if (cutter.IsFailure) return cutter.Error;

            if (admit is not null)
            {
                var admitted = admit(cutter.Value);
                if (admitted.IsFailure) return admitted.Error;
            }

            var cut = _engine.Booleans.Subtract(mould.Mesh, cutter.Value);
            if (cut.IsFailure) return cut.Error;

            var separated = _engine.Evaluators.SeparateComponents(cut.Value);
            if (separated.IsFailure) return separated.Error;
            IReadOnlyList<IMesh> components = separated.Value;

            // A cut that did not sever is not one moving the flange into the cavity can fix: it only
            // ever takes the cutter away from mould, never towards it.
            var specks = components.Where(PartingPieces.IsSpeck).ToList();
            if (specks.Count == 0 || pass == SpeckPasses || PartingPieces.Substantial(components).Count < 2)
                return (cut.Value, components, cutter.Value, surface);

            var sunk = SinkFlangeAround(surface, body, specks, parameters.Depth);
            if (sunk.IsFailure) return sunk.Error;
            if (sunk.Value.Moved == 0) return (cut.Value, components, cutter.Value, surface);
            surface = sunk.Value.Surface;
        }
    }

    /// <summary>
    /// The flange with every point within <see cref="SpeckReachMm"/> of a speck that skims the body -
    /// just outside it, or inside but within the cutter's reach - moved into the body, along its
    /// surface normal, to the cutter's depth and a margin past it.
    /// </summary>
    internal Result<(IMesh Surface, int Moved)> SinkFlangeAround(
        IMesh surface, BodyMesh body, IReadOnlyList<IMesh> specks, double depth)
    {
        var index = _engine.Spatial.IndexFor(body.Mesh);
        if (index.IsFailure) return index.Error;

        var near = specks.SelectMany(s => s.Vertices).ToList();
        double sink = depth + SinkMarginMm;
        var vertices = surface.Vertices.ToBuilder();
        int moved = 0;

        for (int i = 0; i < vertices.Count; i++)
        {
            var v = vertices[i];
            if (!near.Any(p => p.DistanceTo(v) <= SpeckReachMm)) continue;

            double distance = index.Value.SignedDistance(v);
            if (distance > SkimMm || distance < -sink) continue;

            var onBody = index.Value.ClosestPoint(v);
            if (!onBody.HasValue) continue;

            vertices[i] = onBody.Value.Point - (onBody.Value.Normal.Normalize() * sink);
            moved++;
        }

        if (moved == 0) return (surface, 0);

        var rebuilt = _engine.CreateMesh(vertices.ToImmutable(), surface.Triangles, surface.Metadata);
        if (rebuilt.IsFailure) return rebuilt.Error;
        return (rebuilt.Value, moved);
    }

    /// <summary>
    /// Runs the entire pipeline from parameters alone: trace the line, build the parting mesh, cut.
    /// This is the replay path - <see cref="SplitCommand"/> stores only these two parameter sets, so
    /// it has to be able to reproduce the whole split from them.
    ///
    /// Interactive callers that have already shown the user a parting mesh should pass that mesh to
    /// the <see cref="SplitMould(MouldMesh, IMesh, PartingLine, Vector3)"/> overload instead, so the
    /// halves come from the exact solid that was reviewed.
    /// </summary>
    public Result<(IMesh Positive, IMesh Negative)> SplitMould(
        MouldMesh mould, PartingLineParameters lineParameters, PartingMeshParameters meshParameters)
    {
        var lineResult = GeneratePartingLine(mould, lineParameters);
        if (lineResult.IsFailure) return lineResult.Error;

        // The halves have to be told apart along the axis the parting mesh was actually built on, not
        // along whatever the caller's parameters happened to carry - on a line-aligned mesh those are
        // two different directions, and sorting the pieces by the wrong one puts both on one side.
        var resolved = ResolveAxis(lineResult.Value, meshParameters);
        if (resolved.IsFailure) return resolved.Error;

        if (resolved.Value.SplitMethod == PartingSplitMethod.SideSolid)
        {
            var sided = SplitBySideSolid(mould, lineResult.Value, resolved.Value);
            if (sided.IsFailure) return sided.Error;

            return (sided.Value.Positive, sided.Value.Negative);
        }

        if (resolved.Value.SplitMethod == PartingSplitMethod.ShiftedHalfSpaces)
        {
            var surface = GenerateFlangeSurfaceFor(mould, lineResult.Value, resolved.Value);
            if (surface.IsFailure) return surface.Error;

            // A recipe committed checked is replayed checked, as the severed route below does.
            if (IsCheckedHeightField(resolved.Value))
            {
                var body = GetBodyMesh(mould);
                if (body.IsFailure) return body.Error;

                var verified = SplitHeightFieldVerified(mould, surface.Value, body.Value, resolved.Value);
                if (verified.IsFailure) return verified.Error;

                return (verified.Value.Positive, verified.Value.Negative);
            }

            return SplitMouldByHalfSpaces(mould, surface.Value, resolved.Value);
        }

        // A recipe committed checked is replayed checked, through the same route that committed it.
        // If upstream geometry has changed enough that it no longer passes, saying so is the point.
        if (resolved.Value.Verification == PartingSplitVerification.Checked
            && resolved.Value.SplitMethod == PartingSplitMethod.SeveredComponents)
        {
            var contour = GenerateOuterContour(mould, resolved.Value);
            if (contour.IsFailure) return contour.Error;

            var body = GetBodyMesh(mould);
            if (body.IsFailure) return body.Error;

            var flange = GenerateFlangeSurface(lineResult.Value, contour.Value, resolved.Value, body.Value);
            if (flange.IsFailure) return flange.Error;

            var verified = SplitVerified(mould, flange.Value, body.Value, lineResult.Value, resolved.Value);
            if (verified.IsFailure) return verified.Error;

            return (verified.Value.Positive, verified.Value.Negative);
        }

        var partingMeshResult = GeneratePartingMesh(mould, lineResult.Value, resolved.Value);
        if (partingMeshResult.IsFailure) return partingMeshResult.Error;

        return SplitMould(mould, partingMeshResult.Value, lineResult.Value, resolved.Value.Axis);
    }


    // --- helpers --- //

    /// <summary>
    /// The pieces as one mesh, side by side and untouched - their vertices and triangles laid end to
    /// end, with nothing welded or cut. Each half of a split is a mesh of several disconnected
    /// components, which is what this puts back together after they were sorted by side.
    /// </summary>
    private Result<IMesh> Combine(List<IMesh> pieces)
    {
        if (pieces.Count == 1) return Result.Success(pieces[0]);

        var vertices = ImmutableArray.CreateBuilder<Vector3>(pieces.Sum(p => p.VertexCount));
        var triangles = ImmutableArray.CreateBuilder<int>(pieces.Sum(p => p.Triangles.Length));

        foreach (var piece in pieces)
        {
            int offset = vertices.Count;
            vertices.AddRange(piece.Vertices);
            foreach (int corner in piece.Triangles) triangles.Add(corner + offset);
        }

        return _engine.CreateMesh(
            vertices.MoveToImmutable(), triangles.MoveToImmutable(), pieces[0].Metadata);
    }

    /// <summary>
    /// How many of a component's vertices are sampled for the side vote. The vote is statistical, so
    /// a few thousand spread evenly over the piece settle it as firmly as all of them would, and it
    /// keeps the nearest-parting-point scan off the critical path on a dense mould.
    /// </summary>
    private const int SideVoteSampleTarget = 2000;

    /// <summary>
    /// Decides which half of the split <paramref name="component"/> belongs to, by asking - for each
    /// of a sample of its vertices - whether that vertex sits above or below the parting line
    /// <em>where the parting line runs beneath it</em>, and taking the majority.
    ///
    /// <para>
    /// The comparison has to be local. Comparing a component's centroid against the parting line's
    /// centroid (which is what this used to do) assumes the two halves straddle the line's mean
    /// height, and they routinely don't: on chin.3mf the cut severs correctly into two pieces whose
    /// centroids are at -6.84 and -1.53 along the axis, while the parting line's centroid is -7.70,
    /// so both pieces read as "positive", one side comes back empty, and a perfectly good cut is
    /// reported as <see cref="MeshErrors.SplitProducedSinglePiece"/>. Matching each vertex to the
    /// nearest parting point in the footprint removes that assumption - a tall thin piece and a
    /// short wide one are still classified correctly, because neither is compared against a height
    /// drawn from the far side of the mould.
    /// </para>
    /// </summary>
    private static bool IsPositiveSide(IMesh component, PartingLine partingLine, Vector3 axis)
    {
        var loopPoints = partingLine.Loops.SelectMany(l => l).ToArray();
        if (loopPoints.Length == 0) return true;

        // Footprint coordinates: strip the axis component, so "nearest" means nearest as seen
        // looking along the pull axis rather than nearest in space (a point directly above a
        // parting point is what we want to compare against, however far above it sits).
        var flatLoop = new Vector3[loopPoints.Length];
        var loopHeight = new double[loopPoints.Length];
        for (int i = 0; i < loopPoints.Length; i++)
        {
            loopHeight[i] = loopPoints[i].Dot(axis);
            flatLoop[i] = loopPoints[i] - (axis * loopHeight[i]);
        }

        var vertices = component.Vertices;
        int stride = Math.Max(1, vertices.Length / SideVoteSampleTarget);

        int above = 0;
        int below = 0;
        for (int v = 0; v < vertices.Length; v += stride)
        {
            double height = vertices[v].Dot(axis);
            var flat = vertices[v] - (axis * height);

            double bestSq = double.MaxValue;
            int nearest = 0;
            for (int i = 0; i < flatLoop.Length; i++)
            {
                double dSq = flat.DistanceSquared(flatLoop[i]);
                if (dSq >= bestSq) continue;
                bestSq = dSq;
                nearest = i;
            }

            if (height >= loopHeight[nearest]) above++;
            else below++;
        }

        return above >= below;
    }
}

/// <summary>Why a parting line a recipe asks for cannot be had.</summary>
public static class PartingLineErrors
{
    public static Error EditedLineOffBody(double furthestMm) => new("PartingLine.EditedLineOffBody",
        "This parting line was adjusted by hand, and the body it was adjusted on has changed since: the " +
        (furthestMm < 1e6
            ? $"line now sits up to {furthestMm:F2} mm off the surface. "
            : "line no longer lies on the surface. ") +
        "Open the mould in Parting Split and set the line again.");
}

/// <summary>Which of the two ways of finding a parting line produced it.</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PartingLineSource
{
    /// <summary>
    /// The border of the extrusion the body was made by, found from its wall thickness and needing
    /// no pull direction at all. Answers "where does this body's own edge run". See
    /// <see cref="ThicknessParting"/>.
    ///
    /// <para>
    /// Deliberately the zero value as well as the declared default, so a recipe that arrives without
    /// a usable source - absent from an older save file, or defaulted by anything that builds the
    /// record without setting it - lands here rather than somewhere it was never asked to go.
    /// </para>
    /// </summary>
    ExtrusionBorder,

    /// <summary>
    /// The silhouette of the body for <see cref="PartingLineParameters.PullDirection"/> - where the
    /// surface turns away from the pull. Answers "where can this be pulled apart along that axis".
    /// </summary>
    Silhouette,
}

/// <summary>
/// Everything needed to rebuild a parting line from the mesh it was traced on. Held as parameters
/// rather than as a baked <see cref="PartingLine"/> so a split can be replayed from the recipe.
/// </summary>
public sealed record PartingLineParameters
{
    /// <summary>
    /// How the line is found.
    ///
    /// <para>
    /// The <em>record</em> default is the silhouette, while the view opens on the border. That split
    /// is deliberate. This default is what an unspecified recipe gets - an older save file with no
    /// source recorded, or any caller that does not set one - and those want the behaviour that
    /// existed before the border did, reproduced exactly. The border also cannot serve as a blanket
    /// default: it refuses a body that is not a surface given thickness, which is correct but leaves
    /// a sphere or a torus with no line at all.
    /// </para>
    ///
    /// <para>
    /// New work still gets the border, because the view sets it explicitly and records it in the
    /// recipe. It is paired there with <see cref="PartingMeshAxisSource.PartingLine"/>, which is what
    /// carries "no pull direction" through the rest of the build.
    /// </para>
    /// </summary>
    public PartingLineSource Source { get; init; } = PartingLineSource.Silhouette;

    /// <summary>
    /// The line itself, where the user settled it by hand - see <see cref="EditedPartingLine"/>. When
    /// set it is the line, and <see cref="Source"/> and everything that tunes a trace are ignored.
    ///
    /// <para>
    /// Null is the default and what every recipe written before this carries, so those rebuild their
    /// line by tracing, as they always did.
    /// </para>
    /// </summary>
    public EditedPartingLine? Edited { get; init; }

    /// <summary>Settings for the border trace; ignored unless <see cref="Source"/> selects it.</summary>
    public ThicknessPartingOptions ThicknessOptions { get; init; } = ThicknessPartingOptions.Default;

    /// <summary>
    /// How the border trace is made fair once it has been traced - see <see cref="PartingLineFairing"/>.
    /// Ignored unless <see cref="Source"/> is <see cref="PartingLineSource.ExtrusionBorder"/>, and by a
    /// line settled by hand, which is used as it was left.
    ///
    /// <para>
    /// Null is the default and what every recipe written before this carries, so those rebuild the
    /// line they were saved with, point for point. The view sets it for new work.
    /// </para>
    /// </summary>
    public PartingLineFairingOptions? Fairing { get; init; }

    /// <summary>
    /// The direction the two halves are pulled apart along. Still meaningful when
    /// <see cref="Source"/> is <see cref="PartingLineSource.ExtrusionBorder"/> - that ignores it for
    /// tracing, but the flange is still built and extruded along it.
    /// </summary>
    public Vector3 PullDirection { get; init; } = Vector3.UnitY;

    public PartingLineSmoothingOptions SmoothingOptions { get; init; } = PartingLineSmoothingOptions.Default;

    public PartingLineFilterOptions FilterOptions { get; init; } = PartingLineFilterOptions.Default;

    public PartingLinePinchOptions PinchOptions { get; init; } = PartingLinePinchOptions.Default;

    public double NoiseThreshold { get; init; } = 0.1;

    /// <summary>
    /// The draft-neutral band, as the range slider in the parting view sets it. See
    /// <see cref="PartingNeutralBand"/> - this is the same band the view shades on the model, and
    /// until now it was only ever used for that shading.
    /// </summary>
    public PartingNeutralBand NeutralBand { get; init; } = PartingNeutralBand.Default;

    public static PartingLineParameters Default { get; } = new();
}

/// <summary>How the flange surface is turned into the solid the mould is cut with.</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PartingMeshThickening
{
    /// <summary>
    /// Copy the surface to two sheets and wall the gap between them.
    ///
    /// <para>
    /// Exact and instant, and it preserves whatever state the surface is in - including, precisely,
    /// its self-intersections, which it then doubles. The zero value and the record default so an
    /// older recipe rebuilds the cutter it was committed with.
    /// </para>
    /// </summary>
    Extrude,

    /// <summary>
    /// Offset the surface: sample a distance field around it on a voxel grid and re-extract the
    /// surface at the offset distance.
    ///
    /// <para>
    /// A distance field has no memory of the input having crossed itself, so what comes back is a
    /// clean watertight solid whatever went in - measured across chin, scalp and larynx, zero
    /// self-intersections and watertight in every case, where extruding the same surfaces gave
    /// hundreds. That is what makes the cut work: chin and scalp fall into two near-equal halves.
    /// </para>
    ///
    /// <para>
    /// It costs resolution and triangles. The grid has to resolve the thickness, and the cost is
    /// cubic in body size over voxel size, so the cutter has to be millimetres thick rather than
    /// tenths - which is affordable only because the thickness is the gap, and a gap of a millimetre
    /// or two is what a mould wants anyway.
    /// </para>
    /// </summary>
    Offset,

    /// <summary>
    /// <see cref="Extrude"/>, with the vertices on a fold moved along the direction that faces every
    /// face round them instead of along their area-weighted normal - see
    /// <see cref="Fabolus.Core.Geometry.IPartingTools.ExtrudeFlangeFacingFolds"/>.
    ///
    /// <para>
    /// Extruding does not only copy a surface's crossings; along a sharp fold it makes its own. The
    /// weighted normal of a fold's vertex is carried by whichever faces are larger and can lean more
    /// than a right angle from the smaller ones, and the copy of the vertex then comes out through a
    /// face it belongs to. Every one of the 75 crossings in larynx_small's lofted cutter is that, and
    /// every one of the 6 in chin's swept one, on surfaces that do not cross themselves at all. Facing
    /// the fold takes both to none. A vertex that is not on a fold is moved exactly as
    /// <see cref="Extrude"/> moves it, so a surface without one gives the identical cutter.
    /// </para>
    /// </summary>
    ExtrudeFacingFolds,
}

/// <summary>Which of the two ways of dividing the mould with the parting mesh is used.</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PartingSplitMethod
{
    /// <summary>
    /// Subtract a thin cutter, then find the pieces: separate the result into connected components
    /// and decide which half each belongs to by sampling its vertices against the parting line.
    ///
    /// <para>
    /// Two things can go wrong and both are common. The subtraction may not sever - a cutter that is
    /// thin, or that does not span the whole cross-section, leaves the mould in one piece - and the
    /// side test is a majority vote, which has been seen to put both pieces on the same side. Every
    /// route out of either reports <see cref="MeshErrors.SplitProducedSinglePiece"/>.
    /// </para>
    ///
    /// <para>The zero value and the default, so an older recipe replays as it was committed.</para>
    /// </summary>
    SeveredComponents,

    /// <summary>
    /// Take each half directly: the mould's intersection with a solid covering one side of the
    /// parting surface, and the mould's difference from it. Nothing has to sever and nothing has to
    /// be identified afterwards - the operation that produced a half is what makes it that half.
    ///
    /// <para>
    /// The gap between the halves comes from shifting the tool half a gap each way rather than from
    /// the tool's own thickness. That is not a detail: giving the two operations the same tool
    /// position makes their results share a surface, and MeshLib's boolean resolved coincident input
    /// by virtually displacing vertices, which returned a valid mesh of zero volume (MeshLib
    /// discussion 4933, from before GeometryEngine).
    /// </para>
    /// </summary>
    ShiftedHalfSpaces,

    /// <summary>
    /// Subtract the cutter and hand back whatever that produced, as one mesh, without checking it
    /// came apart or working out which piece is which.
    ///
    /// <para>
    /// A diagnostic rather than a way to finish a mould. Every other method reports a failure when
    /// the result is not two pieces, which tells you the split did not work but not what it did
    /// instead; this shows the geometry so the cut can be looked at. Expect one mesh, possibly still
    /// in one piece.
    /// </para>
    /// </summary>
    SubtractOnly,

    /// <summary>
    /// Take each half directly from the closed solid the parting surface is the boundary of: the
    /// mould's difference from it and the mould's intersection with it. The surface is not stripped to
    /// a sheet and not thickened, so neither of the two steps that put the faults into the bisector's
    /// cutter is taken. See <see cref="PartingMeshFeature.SplitBySideSolid(MouldMesh, IMesh, BodyMesh, PartingMeshParameters)"/>
    /// for what the checks mean here.
    ///
    /// <para>
    /// The halves share the parting surface exactly: there is no kerf and no gap. That is the difference
    /// from <see cref="ShiftedHalfSpaces"/>, which shifts its tool to open one and needs a surface it
    /// can sweep along the axis. Measured on GeometryEngine across all eight saved moulds, the two
    /// booleans against one clean solid return closed, manifold halves whose volumes add up to the
    /// mould's exactly.
    /// </para>
    ///
    /// <para>
    /// Only for a sweep whose surface bounds a solid, which today is
    /// <see cref="PartingMeshSweep.SkinBisector"/>; any other is refused.
    /// </para>
    /// </summary>
    SideSolid,
}

/// <summary>
/// How the flange is swept outward from the parting line. Three builders, kept side by side so they
/// can be compared on real bodies before one is settled on.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PartingMeshSweep
{
    /// <summary>
    /// The original: the parting line is flattened into the plane perpendicular to the axis, offset
    /// outward there as 2D rings, triangulated, and lifted by giving each ring a height.
    ///
    /// <para>
    /// Every point therefore travels outward inside one global plane, which is what makes it twist on
    /// a rim that is far from planar. On scalp_bolus the rim swings 35mm out of the flattest plane
    /// there is, so where the plane happens to line up with the direction the rim faces the flange
    /// looks right, and where it does not the flange has to spiral to reconcile the two.
    /// </para>
    ///
    /// <para>The zero value and the default: a recipe without one rebuilds the way it was committed.</para>
    /// </summary>
    PlanarWavefront,

    /// <summary>
    /// As <see cref="PlanarWavefront"/>, but the flange <em>leaves</em> the parting line along the
    /// body's surface normal there before it relaxes to level. The footprint and triangulation are
    /// unchanged; only the height the first ring is given changes, from "whatever the relaxation
    /// wants" to "keep going the way the body was going".
    ///
    /// <para>
    /// Aimed squarely at the twist being visible right at the rim, which is where it reads worst. It
    /// cannot remove the twist further out, because further out the flange is still travelling in the
    /// one global plane.
    /// </para>
    /// </summary>
    TangentLaunch,

    /// <summary>
    /// No global plane at all: the flange is marched outward in 3D, each point of each ring stepping
    /// along its own outward direction, seeded from the body's surface normal at the parting line and
    /// turned gradually toward the axis plane so the outer rim still flattens and reaches past the
    /// mould.
    ///
    /// <para>
    /// This is the one that answers "go directly out" literally. It gives up what the planar sweep
    /// gets for free - a footprint that provably does not cross itself, from 2D offsetting - so it
    /// can fold where the parting line is sharply concave.
    /// </para>
    /// </summary>
    SurfaceSweep,

    /// <summary>
    /// Lofts the parting line out to a ring on the mould, the ring taking its shape from the mould's
    /// outline and its height from the line at the same bearing.
    ///
    /// <para>
    /// The other two build the flange from the body alone and never consult the mould, so the body's
    /// undulation reaches the outer wall and the mating face carries it. This asks the mould where the
    /// surface should come out, which is the one part of the answer the body has no claim on. Matching
    /// the ring's height to the line's leaves every radial of the loft level, so the climb that made
    /// the steep faces is not there to be made.
    /// </para>
    /// </summary>
    MouldLoft,

    /// <summary>
    /// The set of points equally far from the body's two skins - the two parts of its surface the
    /// parting line divides it into - meshed as a level set. See <see cref="Geometry.SkinBisector"/>.
    ///
    /// <para>
    /// For a line no axis sees as a simple loop, which every sweep above needs. larynx_large's outer
    /// line climbs 85mm and crosses itself 19 times along its own axis; the mould loft folds through
    /// the body there and nothing above severs it, where this parts it 57/43. A field cannot fold, and
    /// it spans a hole through the body without a patch of its own.
    /// </para>
    ///
    /// <para>
    /// It follows the body out to the mould wall rather than levelling off toward the axis, so it is
    /// much steeper than the loft wherever the loft works (median face 69 degrees off level on chin
    /// against 2) and up to a fifth of it can face against the axis. It is a surface for the bodies the
    /// others cannot part, not a better default. It is not a height field over the axis plane either, so
    /// it cuts with <see cref="PartingSplitMethod.SeveredComponents"/>; the half-space method sweeps the
    /// flange along the axis and needs one that is.
    /// </para>
    /// </summary>
    SkinBisector,

    /// <summary>
    /// One height at every point of the mould's footprint: the membrane stretched between the body's
    /// two skins and through the parting line. See <see cref="Geometry.HeightFieldParting"/>.
    ///
    /// <para>
    /// The other sweeps build a flange and then find out whether the halves it makes come apart. This
    /// one cannot make halves that do not: nothing of a height field is turned over or lies over itself,
    /// and the half above it slides off the half below along the axis whatever shape the body is. It is
    /// cut with <see cref="PartingSplitMethod.ShiftedHalfSpaces"/>, each half straight from a boolean
    /// against a solid built from the same grid, and its cutter is the surface thickened along the axis,
    /// which cannot cross itself.
    /// </para>
    ///
    /// <para>
    /// What it cannot do is be flatter than the line it passes through. Held to the line, which is the
    /// default, it is as steep as the line climbs. With
    /// <see cref="PartingMeshParameters.HeightFieldHoldLine"/> off it leaves the line where holding to
    /// it would be steeper than <see cref="PartingMeshParameters.HeightFieldMaxSlopeDeg"/> and parts
    /// the body some way off the line instead.
    /// </para>
    /// </summary>
    HeightField,
}

/// <summary>Which of the two ways of choosing the parting mesh's axis is in force.</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PartingMeshAxisSource
{
    /// <summary>
    /// The direction the user picked, taken straight from <see cref="PartingMeshParameters.Axis"/>.
    /// Pairs with <see cref="PartingLineSource.Silhouette"/>, which traces the line for that same
    /// direction: the line marks where the mould comes apart along it, and the flange sweeps in the
    /// plane perpendicular to it, so the two describe one pull.
    ///
    /// <para>
    /// The zero value and the declared default, so a recipe that arrives without one - an older save
    /// file, a caller that never set it - keeps the behaviour that existed before the alternative did.
    /// </para>
    /// </summary>
    PullDirection,

    /// <summary>
    /// The parting line's own best-fit plane normal, so the pull direction is not consulted at all.
    /// Pairs with <see cref="PartingLineSource.ExtrusionBorder"/> and completes it: the border line
    /// is traced from the body's wall thickness with no direction in it, and this builds the mesh
    /// around that line on the axis the line itself implies. Together they make a parting that asks
    /// the user for no direction anywhere.
    ///
    /// <para>
    /// This is also what makes a border line usable at all on a body whose border wraps well away
    /// from the gizmo direction. The flange is swept in the plane perpendicular to the axis, so an
    /// axis the line runs edge-on to leaves the footprint folded over itself and the flange sweeping
    /// a shape the line was never traced in. Fitting the axis to the line is what rules that out.
    /// </para>
    /// </summary>
    PartingLine,

    /// <summary>
    /// The direction, near the parting line's best-fit normal, that the line is best seen from: its
    /// footprint crossing itself and doubling back least, then the least of its length climbing past
    /// the print limit - see <see cref="PartingAxisFit"/>, tuned by
    /// <see cref="PartingMeshParameters.AxisFit"/>.
    ///
    /// <para>
    /// <see cref="PartingLine"/> fits the axis to the plane the line lies nearest, which is the
    /// direction it encloses most area from and nothing more. A flange swept across that axis folds
    /// wherever the line overhangs itself by even a few degrees, as chin's does at its notch, and
    /// another direction a few degrees off sees the same line as a simple loop. This asks for that
    /// direction. Like <see cref="PartingLine"/> it uses no pull direction but for the sign.
    /// </para>
    /// </summary>
    LineFootprint,
}

/// <summary>
/// Everything needed to rebuild the parting mesh from a parting line. Paired with
/// <see cref="PartingLineParameters"/> these fully describe a split, which is what
/// <see cref="SplitCommand"/> stores so it can be replayed on import.
/// </summary>
public sealed record PartingMeshParameters
{
    /// <summary>
    /// Where <see cref="Axis"/> comes from - see <see cref="PartingMeshAxisSource"/>. Run the pair
    /// through <see cref="PartingMeshFeature.ResolveAxis"/> to turn it into a plain axis; every stage
    /// of the build reads <see cref="Axis"/> and none of them resolves this for itself.
    /// </summary>
    public PartingMeshAxisSource AxisSource { get; init; } = PartingMeshAxisSource.PullDirection;

    /// <summary>
    /// How the axis is chosen under <see cref="PartingMeshAxisSource.LineFootprint"/>; ignored by the
    /// other sources. Part of the recipe so a saved split replays on the axis it was committed on
    /// whatever the defaults later become.
    /// </summary>
    public PartingAxisOptions AxisFit { get; init; } = PartingAxisOptions.Default;

    /// <summary>
    /// Choices in how <see cref="PartingMeshSweep.MouldLoft"/> is built; ignored by the other sweeps.
    /// The default is the loft as it has always been built.
    /// </summary>
    public PartingLoftOptions Loft { get; init; } = PartingLoftOptions.Default;

    /// <summary>How the flange is swept outward from the line - see <see cref="PartingMeshSweep"/>.</summary>
    public PartingMeshSweep Sweep { get; init; } = PartingMeshSweep.PlanarWavefront;

    /// <summary>How the mould is divided with it - see <see cref="PartingSplitMethod"/>.</summary>
    public PartingSplitMethod SplitMethod { get; init; } = PartingSplitMethod.SeveredComponents;

    /// <summary>How the flange is made solid - see <see cref="PartingMeshThickening"/>.</summary>
    public PartingMeshThickening Thickening { get; init; } = PartingMeshThickening.Extrude;

    /// <summary>
    /// Whether the split is checked before it is returned - see <see cref="PartingSplitVerification"/>.
    /// Off by default so a saved recipe rebuilds the split it was committed with; the view turns it on
    /// for new work. Only <see cref="PartingSplitMethod.SeveredComponents"/> is checked: the other two
    /// methods are diagnostics the view does not offer.
    /// </summary>
    public PartingSplitVerification Verification { get; init; } = PartingSplitVerification.None;

    /// <summary>
    /// Grid resolution for the offset passes, in mm.
    ///
    /// <para>
    /// An absolute size, not a fraction of <see cref="Depth"/>. Tying it to the depth coupled two
    /// things that have no reason to move together: how thick the cutter is, and how finely the
    /// rounding needs to resolve it. A 2mm offset does not need sub-millimetre cells, and scaling
    /// them down with the depth is what made a tenth-of-a-millimetre cutter ask for nine billion of
    /// them and a 2mm one on scalp still exceed its budget.
    /// </para>
    ///
    /// <para>
    /// 1mm keeps every body measured comfortably inside the budget - a head-sized mould is a couple
    /// of million cells - and is fine enough for a cutter measured in millimetres.
    /// </para>
    /// </summary>
    public double OffsetVoxelSizeMm { get; init; } = 1.0;

    /// <summary>
    /// Axis the flange is built and extruded along, and the axis the halves separate along. The
    /// flange offsets its wavefront ribbons outward in the plane perpendicular to this, and the lift
    /// treats the component along it as height, so this is the direction the whole parting mesh is
    /// shaped around.
    ///
    /// <para>
    /// It has to agree with the parting line, or the ribbons sweep a footprint the line was never
    /// traced in. What "agree" means depends on <see cref="AxisSource"/>: under
    /// <see cref="PartingMeshAxisSource.PullDirection"/> this must be the same direction as
    /// <see cref="PartingLineParameters.PullDirection"/>, since the line is that direction's
    /// silhouette; under <see cref="PartingMeshAxisSource.PartingLine"/> the agreement is arranged
    /// by fitting the axis to the line, and whatever is set here is ignored but for its sign.
    /// </para>
    ///
    /// <para>Defaults to world up only because that is where the direction gizmo starts.</para>
    /// </summary>
    public Vector3 Axis { get; init; } = Vector3.UnitY;

    /// <summary>Margin, in mm, between the mould bounds and the outer contour the flange sweeps to.</summary>
    public double OuterContourMargin { get; init; } = 10.0;

    /// <summary>How far past the mould the flange surface is swept per ring, in mm.</summary>
    public double StepDistanceMm { get; init; } = 7.5;

    /// <summary>
    /// Builds the flange with every pass that runs over it afterwards switched off: the height
    /// relaxation, the overhang relaxation, and the inner-rim seal. What comes back is the shape the
    /// sweep itself produced.
    ///
    /// <para>
    /// A diagnostic, and not safe to cut with. The seal goes with the rest, so the inner rim is placed
    /// by footprint arithmetic alone and may sit outside the body - which is a bridge of mould material
    /// the cut leaves behind. Use it to tell whether the flange's shape came from the sweep or from
    /// something repairing it, then turn it back off.
    /// </para>
    /// </summary>
    public bool RawFlange { get; init; }

    /// <summary>
    /// How many times the launch slopes are averaged around the parting line before the flange is
    /// lifted onto them - see the note in <c>LiftWavefrontToWorldSpace</c>.
    ///
    /// <para>
    /// Zero is the record default, which is the behaviour every saved recipe was committed with. It is
    /// also what corrugates: each point's slope comes from its own normal, neighbours disagree by 9
    /// degrees on average and 40 at worst, and holding the normals across the whole flange pins that
    /// difference into the surface. Averaging around the loop takes it out without touching the
    /// radial slope, which is the direction that actually follows the normals.
    /// </para>
    /// </summary>
    public int NormalSmoothingPasses { get; init; }

    /// <summary>
    /// Surface slope, in degrees from level, that the overhang relaxation eases the flange back down
    /// to. Set a few degrees under the 45-degree support-free print limit by default.
    ///
    /// <para>
    /// It is also the ceiling on how steeply the flange may leave the parting line, so it fights the
    /// launch wherever the body's normals are steeper than it - and they routinely are: scalp's want
    /// 48 degrees against this 40. Raising it lets the flange follow those normals at the cost of
    /// faces the printer will need support under, which is a real trade and why it is a parameter
    /// rather than a raised constant.
    /// </para>
    /// </summary>
    public double FlangeMaxSlopeDeg { get; init; } = 40.0;

    /// <summary>
    /// How far out from the parting line, in mm, the flange keeps going the way the body's surface
    /// normal was going before it levels off. Only consulted under
    /// <see cref="PartingMeshSweep.TangentLaunch"/>.
    ///
    /// <para>
    /// 15mm is what this was fixed at, and at 15mm it does effectively nothing: measured, the launch
    /// shifted the flange 0.12mm on average where the rim itself swings 35mm, so tangent-launch and
    /// the plain planar sweep produced the same triangle count and the same halves to a tenth of a
    /// percent. It is the record default because that is the behaviour any saved recipe was committed
    /// with; the view asks for more.
    /// </para>
    /// </summary>
    public double NormalFollowMm { get; init; } = 15.0;

    /// <summary>
    /// Spacing of the grid <see cref="PartingMeshSweep.HeightField"/> solves and meshes its surface on,
    /// in mm. Only consulted under that sweep.
    /// </summary>
    public double HeightFieldCellMm { get; init; } = 1.0;

    /// <summary>
    /// The slope, in degrees off level, past which <see cref="PartingMeshSweep.HeightField"/> charges
    /// the mating face heavily for being steep. Only consulted under that sweep.
    ///
    /// <para>
    /// 90 is the default and charges nothing: the surface is the plain membrane through the line. Set
    /// it to the slope the face should stay under and a climb that would pass it is spread over more of
    /// the face. What the line itself makes steep stays steep unless
    /// <see cref="HeightFieldHoldLine"/> is turned off.
    /// </para>
    /// </summary>
    public double HeightFieldMaxSlopeDeg { get; init; } = 90.0;

    /// <summary>
    /// Whether <see cref="PartingMeshSweep.HeightField"/> keeps its surface on the parting line however
    /// steep that makes it. Only consulted under that sweep.
    ///
    /// <para>
    /// On is the default: the halves part where the line was traced. Off, the surface leaves the line
    /// wherever holding to it would be steeper than <see cref="HeightFieldMaxSlopeDeg"/>, and the face
    /// flattens there at the cost of the halves parting off the line - across the body's own skin, so
    /// that part of the cast sits in the half the line had given to the other.
    /// </para>
    /// </summary>
    public bool HeightFieldHoldLine { get; init; } = true;

    /// <summary>
    /// How closely <see cref="PartingMeshSweep.HeightField"/> holds its surface to the parting line, as
    /// the most a node beside the line may sit above or below the line's height at the nearest point
    /// of it, in mm. Only consulted under that sweep.
    ///
    /// <para>
    /// Null is the default and the loosest: a node is held within the range of heights the line has
    /// within a cell of it, which lets the surface round off the line's jitter and the corners of its
    /// climbs. Zero holds the surface to the line itself, so the body is parted exactly where the line
    /// was traced and the face beside it is exactly as steep as the line.
    /// </para>
    /// </summary>
    public double? HeightFieldLineToleranceMm { get; init; }

    /// <summary>
    /// Whether <see cref="PartingMeshSweep.HeightField"/> makes the parting line part of its surface:
    /// the line's points vertices of the surface's mesh and its segments edges, at the heights they
    /// were traced at.
    ///
    /// <para>
    /// Off is the default and the surface a recipe from before this replays: a plain grid whose nodes
    /// beside the line lie within the heights the line has near them, which meets the body beside the
    /// line in steps a cell long. On, the edge of the mating face at the cavity is the line itself,
    /// wherever the line has one height over a point. Where two stretches of it pass over one another
    /// the surface cannot carry both and they are left to the grid as before.
    /// </para>
    /// </summary>
    public bool HeightFieldOnLine { get; init; }

    /// <summary>
    /// The most, in degrees from level, that the surface may be tilted where it leaves the line so
    /// that the half on the lower skin's side has an edge of seventy-five degrees against its cavity.
    /// Zero, the default, asks for no tilt. Only read with <see cref="HeightFieldOnLine"/>.
    ///
    /// <para>
    /// Where the body's skin lies nearly level across the line, a face that leaves the line the way
    /// it runs gives one half a feather edge against the cavity: a film of mould over the skin that
    /// thickens only slowly away from the line. Tilting the face up from the line thickens it at
    /// once. The tilt asked is the one that makes the edge seventy-five degrees, no more than this,
    /// none where the skin leaves that already, and none along a stretch of the line with less than
    /// four millimetres of the mould round it. See <see cref="HeightFieldOptions.LaunchDeg"/>.
    /// </para>
    /// </summary>
    public double HeightFieldLaunchDeg { get; init; }

    /// <summary>How far from the line, in mm, the tilt of <see cref="HeightFieldLaunchDeg"/> is eased out. Zero, the default, asks for none past the facets that touch the line.</summary>
    public double HeightFieldLaunchReachMm { get; init; }

    /// <summary>
    /// The length, in mm, over which what the surface rose by beside the line for
    /// <see cref="HeightFieldLaunchDeg"/> is given back past the reach, so that away from the line the
    /// surface is where it would have been with no slope asked. Zero, the default, keeps the rise all
    /// the way to the mould's outside. See <see cref="HeightFieldOptions.LaunchBackMm"/>.
    /// </summary>
    public double HeightFieldLaunchBackMm { get; init; }

    /// <summary>
    /// Whether the height-field surface is shaped by the block the mould was cut from. False, the
    /// default, is the surface a recipe from before this replays: one membrane over the box round the
    /// mould's footprint, pulled by what lies past the mould as much as by what lies in it, and level
    /// across the parting axis wherever nothing bends it.
    ///
    /// <para>
    /// The difference shows where the body stands tilted in its block, so that the parting axis is
    /// not square to the direction the mould's outline was carried along. Level across the axis, the
    /// mating face cuts the block on the slant: it meets the block's two flat ends at the angle of
    /// the tilt, and each half runs out to a thin end at one end of the block, the longer the thicker
    /// the mould's wall. True, the face runs along the block wherever nothing bends it, so it meets
    /// both flat ends square and each half is as thick at one end of the block as at the other; and
    /// the mould's own faces are the edge of the surface, so nothing past them has a say in it. A
    /// mould that is not an outline carried along one direction gets only the second of those. See
    /// <see cref="HeightFieldOptions.LeaveSquare"/>.
    /// </para>
    /// </summary>
    public bool HeightFieldLeaveSquare { get; init; }

    /// <summary>
    /// Whether, past the ends of the body, the height-field surface runs straight along the block the
    /// mould was cut from and keeps the height it left the body at, where the membrane would turn on
    /// its way to the end of the block and leave one half thin there. Off, the default, it is the
    /// membrane all the way. Only read with <see cref="HeightFieldLeaveSquare"/>. See
    /// <see cref="HeightFieldOptions.StraightPastEnds"/>.
    /// </summary>
    public bool HeightFieldStraightPastEnds { get; init; }

    /// <summary>The default wall thickness, in mm. Exposed so a UI can seed its control from it.</summary>
    public const double DefaultDepth = 0.1;

    /// <summary>
    /// Wall thickness of the extruded parting mesh, in mm. Also the width of the gap left between the
    /// two halves, since the mesh is subtracted from the mould.
    /// </summary>
    public double Depth { get; init; } = DefaultDepth;

    public static PartingMeshParameters Default { get; } = new();
}
