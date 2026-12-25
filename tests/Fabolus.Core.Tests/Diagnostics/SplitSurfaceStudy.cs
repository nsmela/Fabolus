using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using Fabolus.Core.Features.MeshIO;
using Fabolus.Core.Features.Moulds;
using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Tests.Diagnostics;
using Fabolus.Tests.Fixtures;
using Xunit;
using Xunit.Abstractions;

namespace Fabolus.Core.Tests.Diagnostics;

/// <summary>
/// The two halves a height-field split makes, looked at one at a time with the mating face to the
/// camera, and measured for what a person would object to on sight: a rough face, a thin flap, a
/// feather edge, the body parted off the line it was given.
///
/// <para>
/// The scorecard's sheets show the parting surface and an exploded view of both halves at once, which
/// is enough to tell whether a split is legal and not enough to tell whether it is good. This writes,
/// into <c>FABOLUS_STUDY_DIR</c>, one sheet per body of each half face-on and from two sides, the same
/// with the thin and sharp places coloured, and close-ups of the worst of each.
/// </para>
///
/// <para>
/// Settings for a scratch run: <c>FABOLUS_STUDY_SMOOTH</c> (strength the traced line is smoothed by
/// first, 0 for the line as traced), <c>FABOLUS_STUDY_FOCUS</c> ("x,y,z,radius" for one more close-up, "speck,radius" for the first speck),
/// and the <c>FABOLUS_HEIGHTFIELD_*</c> settings the scorecard reads.
/// </para>
/// </summary>
[Collection("GeometryEngine collection")]
[Trait("Category", "Diagnostics")]
public class SplitSurfaceStudy
{
    private const int Large = 900;
    private const int Small = 600;

    private static readonly RenderOptions Options = RenderOptions.Default;
    private static readonly Rgb LineColour = new(80, 220, 255);
    private static readonly Rgb MatingLower = new(214, 190, 120);
    private static readonly Rgb MatingUpper = new(120, 200, 205);
    private static readonly Rgb Cavity = new(150, 152, 165);
    private static readonly Rgb Outside = new(110, 112, 122);
    private static readonly Rgb Thin = new(235, 70, 60);
    private static readonly Rgb AlreadyThin = new(90, 110, 200);
    private static readonly Rgb Feather = new(230, 60, 220);
    private static readonly Rgb Realised = new(255, 255, 255);

    private readonly IGeometryEngine _engine;
    private readonly PartingMeshFeature _sut;
    private readonly ITestOutputHelper _out;

    public SplitSurfaceStudy(GeometryEngineFixture fixture, ITestOutputHelper output)
    {
        _engine = fixture.Engine;
        _sut = new PartingMeshFeature(_engine);
        _out = output;
    }

    [DiagnosticTheory]
    [InlineData("chin.3mf")]
    [InlineData("ear.3mf")]
    [InlineData("eye.3mf")]
    [InlineData("larynx_large.3mf")]
    [InlineData("larynx_small.3mf")]
    [InlineData("nose.3mf")]
    [InlineData("scalp.3mf")]
    [InlineData("test bolus standard.3mf")]
    public void Halves(string file)
    {
        string id = Path.GetFileNameWithoutExtension(file).Replace(' ', '_');
        string? directory = Environment.GetEnvironmentVariable("FABOLUS_STUDY_DIR");

        var workspace = new ImportMesh(_engine).Execute(Workspace.CreateEmpty(), Asset(file)).Value;
        var mould = Rewalled(MouldMesh.Create(workspace.GetActiveMesh().Value, workspace.GetActiveRecord().Value).Value, workspace.GetActiveRecord().Value);
        var body = _sut.GetBodyMesh(mould).Value;
        var line = _sut.GeneratePartingLineFromBody(body, new PartingLineParameters
        {
            Source = PartingLineSource.ExtrusionBorder,
            PullDirection = Vector3.UnitY,
        }).Value;

        var recipe = SplitSurfaceRecipe.FromEnvironment();
        var axis = PartingMeshFeature.ResolveAxis(line, recipe).Value.Axis.Normalize();

        double smooth = Setting("FABOLUS_STUDY_SMOOTH", 0.0);
        if (smooth > 0.0)
        {
            var bodyIndexForSnap = _engine.Spatial.IndexFor(body.Mesh).Value;
            line = PartingLineSmoother.Smooth(line, new PartingLineSmoothingOptions { Strength = smooth }, axis,
                p => bodyIndexForSnap.ClosestPoint(p) is { HasValue: true } hit ? hit.Value.Point : p);
        }

        var resolved = PartingMeshFeature.ResolveAxis(line, recipe).Value;
        axis = resolved.Axis.Normalize();
        var (u, v) = HeightFieldParting.Frame(axis);

        var clock = Stopwatch.StartNew();
        var built = _sut.GenerateFlangeSurface(line, [], resolved, body);
        long surfaceMs = clock.ElapsedMilliseconds;
        if (built.IsFailure)
        {
            _out.WriteLine($"=== {id}: surface FAILED - {built.Error.Code}: {built.Error.Description}");
            return;
        }

        var surface = built.Value;

        // How much of the line the surface has as its own edges, asked of the solve itself.
        string carried = "";
        if (resolved.HeightFieldOnLine)
        {
            var solved = HeightFieldParting.Solve(_engine, line, body.Mesh, mould.Mesh, axis, new HeightFieldOptions
            {
                CellMm = resolved.HeightFieldCellMm, MaxSlopeDeg = resolved.HeightFieldMaxSlopeDeg, HoldLine = resolved.HeightFieldHoldLine,
                LineToleranceMm = resolved.HeightFieldLineToleranceMm, OnLine = true, LaunchDeg = resolved.HeightFieldLaunchDeg,
                LaunchReachMm = resolved.HeightFieldLaunchReachMm, WallMm = resolved.HeightFieldWallMm,
            });
            if (solved.IsSuccess)
                carried = string.Create(CultureInfo.InvariantCulture,
                    $"; line carried {solved.Value.LineCarriedMm:F0} of {solved.Value.LineLengthMm:F0} mm");
        }

        clock.Restart();
        var verified = _sut.SplitHeightFieldVerified(mould, surface, body, resolved);
        long cutMs = clock.ElapsedMilliseconds;
        string verdict = verified.IsFailure
            ? $"REFUSED {verified.Error.Code}"
            : verified.Value.Report.Warnings.Count == 0 ? "PASS" : "WARN " + string.Join(",", verified.Value.Report.Warnings.Select(w => w.Code));

        IMesh lower, upper;
        if (verified.IsSuccess)
        {
            (lower, upper) = MeanAlong(verified.Value.Positive, axis) <= MeanAlong(verified.Value.Negative, axis)
                ? (verified.Value.Positive, verified.Value.Negative)
                : (verified.Value.Negative, verified.Value.Positive);
        }
        else
        {
            var halves = _sut.SplitMouldByHalfSpaces(mould, surface, resolved);
            if (halves.IsFailure)
            {
                _out.WriteLine($"=== {id}: {verdict}; unchecked cut FAILED too - {halves.Error.Description}");
                return;
            }

            (lower, upper) = (halves.Value.Positive, halves.Value.Negative);
        }

        // Whatever the cut left that is not a piece of mould: where, and how much.
        var specks = new List<string>();
        Vector3? firstSpeck = null;
        var surfaceIndexForSpecks = _engine.Spatial.IndexFor(surface).Value;
        var bodyIndexForSpecks = _engine.Spatial.IndexFor(body.Mesh).Value;

        // The mould's own outside - its walls, top, base and whatever is bored through them - as the
        // faces of the mould that are nowhere near the body.
        var outsideFaces = new List<int>();
        {
            var mv = mould.Mesh.Vertices;
            var mt = mould.Mesh.Triangles;
            for (int f = 0; (3 * f) + 2 < mt.Length; f++)
            {
                var c = (mv[mt[3 * f]] + mv[mt[(3 * f) + 1]] + mv[mt[(3 * f) + 2]]) / 3.0;
                if (bodyIndexForSpecks.ClosestPoint(c) is { HasValue: true } near && near.Value.Point.DistanceTo(c) > 0.75)
                    outsideFaces.AddRange([mt[3 * f], mt[(3 * f) + 1], mt[(3 * f) + 2]]);
            }
        }

        var outsideIndex = _engine.Spatial.IndexFor(
            _engine.CreateMesh([.. mould.Mesh.Vertices], [.. outsideFaces], MeshMetadata.Named("outside")).Value).Value;
        foreach (var (name, half) in new[] { ("lower", lower), ("upper", upper) })
            foreach (var component in _engine.Evaluators.SeparateComponents(half).Value.Where(PartingPieces.IsSpeck))
            {
                var centre = component.Vertices.Aggregate(Vector3.Zero, (sum, p) => sum + p) / component.Vertices.Length;
                double span = component.Vertices.Max(p => p.DistanceTo(centre));
                firstSpeck ??= centre;

                // Where it is: how far from the line as traced, from the body, and over or under the surface.
                double toLine = double.MaxValue;
                foreach (var loop in line.Loops)
                    for (int i = 0; i < loop.Count; i++)
                        toLine = Math.Min(toLine, DistanceToSegment(centre, loop[i], loop[(i + 1) % loop.Count]));
                double toBody = bodyIndexForSpecks.ClosestPoint(centre) is { HasValue: true } onBody ? onBody.Value.Point.DistanceTo(centre) : double.NaN;
                double overSurface = surfaceIndexForSpecks.ClosestPoint(centre) is { HasValue: true } onSurface ? (centre - onSurface.Value.Point).Dot(axis) : double.NaN;
                double low = component.Vertices.Min(p => p.Dot(axis)), high = component.Vertices.Max(p => p.Dot(axis));
                double toOutside = outsideIndex.ClosestPoint(centre) is { HasValue: true } onOutside ? onOutside.Value.Point.DistanceTo(centre) : double.NaN;
                specks.Add(string.Create(CultureInfo.InvariantCulture,
                    $"    speck in the {name} half: {PartingPieces.Volume(component):F3} mm3, {component.TriangleCount} tris, within {span:F1} mm of ({centre.X:F1}, {centre.Y:F1}, {centre.Z:F1}); " +
                    $"{toLine:F2} mm from the line, {toBody:F2} from the body, {overSurface:F2} over the surface, {high - low:F2} tall, {toOutside:F2} from the mould's outside"));
            }

        var mouldIndex = _engine.Spatial.IndexFor(mould.Mesh).Value;
        var bodyIndex = _engine.Spatial.IndexFor(body.Mesh).Value;
        var qLower = SplitHalfQuality.Measure(_engine, lower, mouldIndex, bodyIndex);
        var qUpper = SplitHalfQuality.Measure(_engine, upper, mouldIndex, bodyIndex);

        // Where the body is really parted: the edge of each half's mating face at the cavity.
        var traced = line.Loops
            .SelectMany(l => Enumerable.Range(0, l.Count).Select(i => (P: l[i], Q: l[(i + 1) % l.Count])))
            .ToArray();
        var off = OffTheLine(qLower.CavityEdges.Concat(qUpper.CavityEdges).Select(e => (e.P, e.Q)).ToList(), traced);

        double mouldVolume = PartingPieces.Volume(mould.Mesh);
        _out.WriteLine(
            $"=== {id}: {verdict}; surface {surfaceMs} ms, cut {cutMs} ms; halves {100.0 * PartingPieces.Volume(lower) / mouldVolume:F1}% / " +
            $"{100.0 * PartingPieces.Volume(upper) / mouldVolume:F1}%; surface {surface.TriangleCount} tris; line smoothed {smooth}; specks {specks.Count}{carried}");
        foreach (string speck in specks.Take(12)) _out.WriteLine(speck);
        _out.WriteLine(
            $"  parted off the traced line: mean {off.Mean:F3} mm, p90 {off.P90:F3}, max {off.Max:F2} mm, {off.PctPast1:F1}% of its length more than 1 mm off, " +
            $"{off.PctPastQuarter:F1}% more than 0.25 mm");
        foreach (var (name, q) in new[] { ("lower", qLower), ("upper", qUpper) })
        {
            _out.WriteLine(
                $"  {name}: mating {q.MatingAreaMm2:F0} mm2; creases p50 {q.CreaseP50Deg:F1} p95 {q.CreaseP95Deg:F1} max {q.CreaseMaxDeg:F0} deg, " +
                $"{q.CreasedMm:F0} of {q.MatingEdgeMm:F0} mm past {SplitHalfQuality.CreaseDeg:F0} deg");
            _out.WriteLine(
                $"    thin (<{SplitHalfQuality.ThinMm:F0} mm): already in the mould {q.AlreadyThinMm2:F0} mm2; made by the split {q.ThinMadeBySplitMm2:F0} mm2 " +
                $"(mould skin thinned {q.ThinnedMm2:F0}, face over cavity {q.ThinOverCavityMm2:F0}, face under outside {q.ThinUnderOutsideMm2:F0}, face to face {q.ThinBetweenMatingMm2:F0})");
            _out.WriteLine(
                $"    edge at the cavity {q.CavityEdgeMm:F0} mm: {q.CavityFeatherMm:F0} mm sharper than {SplitHalfQuality.FeatherDeg:F0} deg, p10 {q.CavityEdgeP10Deg:F0} deg; " +
                $"edge at the outside {q.OutsideEdgeMm:F0} mm: {q.OutsideFeatherMm:F0} mm sharper, p10 {q.OutsideEdgeP10Deg:F0} deg");
        }

        if (string.IsNullOrWhiteSpace(directory)) return;
        Directory.CreateDirectory(directory);

        File.WriteAllText(Path.Combine(directory, id + "-quality.json"), JsonSerializer.Serialize(new Dictionary<string, object?>
        {
            ["body"] = id,
            ["verdict"] = verdict,
            ["surfaceMs"] = surfaceMs,
            ["cutMs"] = cutMs,
            ["lineSmoothed"] = smooth,
            ["offLine"] = new Dictionary<string, object?>
            {
                ["meanMm"] = R(off.Mean), ["p90Mm"] = R(off.P90), ["maxMm"] = R(off.Max),
                ["pctPast1Mm"] = R(off.PctPast1), ["pctPastQuarterMm"] = R(off.PctPastQuarter),
            },
            ["lower"] = Describe(qLower),
            ["upper"] = Describe(qUpper),
        }, new JsonSerializerOptions { WriteIndented = true }));

        // ------------------------------------------------------------ pictures
        var faceOn = new List<Tile>();
        var marked = new List<Tile>();
        var orbit = new List<Tile>();
        var focused = new List<Tile>();
        foreach (var (name, half, q, tint, towards) in new[]
        {
            ("lower", lower, qLower, MatingLower, -axis),
            ("upper", upper, qUpper, MatingUpper, axis),
        })
        {
            Rgb Plain(int f) => q.FaceOrigin[f] switch
            {
                SplitHalfQuality.Origin.Mating => tint,
                SplitHalfQuality.Origin.Cavity => Cavity,
                _ => Outside,
            };

            Rgb Marked(int f)
            {
                if (q.FaceOrigin[f] == SplitHalfQuality.Origin.Mating)
                    return q.Thickness[f] < SplitHalfQuality.ThinMm ? Thin : tint;
                if (q.MouldThickness[f] < SplitHalfQuality.ThinMm) return AlreadyThin;
                return q.Thickness[f] < SplitHalfQuality.ThinMm ? Thin : Plain(f);
            }

            void Lines(Raster raster, Camera camera, bool sharp)
            {
                foreach (var loop in line.Loops) MeshRasterizer.DrawPolyline(raster, camera, loop, true, LineColour, Options);
                if (!sharp) return;
                foreach (var (p, r, deg) in q.CavityEdges.Concat(q.OutsideEdges))
                    if (deg < SplitHalfQuality.FeatherDeg)
                        MeshRasterizer.DrawPolyline(raster, camera, [p, r], false, Feather, Options);
            }

            var face = new View($"{name} half, mating face", towards);
            var camera = Camera.Fit(half, face, Large, Large);
            faceOn.Add(new Tile(face.Name, MeshRasterizer.Render(half, camera, Large, Large, Options, Plain)));

            var raster = MeshRasterizer.Render(half, camera, Large, Large, Options, Marked);
            Lines(raster, camera, true);
            marked.Add(new Tile(face.Name, raster,
                $"thin made by split {q.ThinMadeBySplitMm2:F0} mm2, feather {q.CavityFeatherMm + q.OutsideFeatherMm:F0} mm"));

            foreach (var (label, side) in new[] { ("a", (u * 0.62) + (v * 0.62)), ("b", (u * -0.62) + (v * -0.62)) })
            {
                var view = new View($"{name} half, from side {label}", (towards * 0.5) + side);
                var cam = Camera.Fit(half, view, Small, Small);
                orbit.Add(new Tile(view.Name, MeshRasterizer.Render(half, cam, Small, Small, Options, Plain)));
            }

            // Close in on the worst of each, from the side its mating face shows.
            foreach (var (what, at) in new (string, Vector3?)[]
            {
                ("sharpest edge", q.WorstFeatherAt), ("sharpest crease", q.WorstCreaseAt), ("largest thinned patch", q.WorstThinnedAt),
            })
            {
                if (at is not { } point) continue;
                var view = new View($"{name}: {what}", (towards * 0.75) + (u * 0.45) + (v * 0.45));
                var cam = Camera.Focus(half, view, point, 16.0, Small, Small);
                var close = MeshRasterizer.Render(half, cam, Small, Small, Options, Marked);
                Lines(close, cam, true);
                orbit.Add(new Tile(view.Name, close));
            }

            if (FocusOn(lower, upper, axis, firstSpeck) is { } focus)
            {
                foreach (var (label, look) in new[] { ("face on", towards), ("oblique", (towards * 0.7) + (u * 0.5) + (v * 0.5)), ("oblique, other side", (towards * 0.7) - (u * 0.5) - (v * 0.5)) })
                {
                    var view = new View($"{name}: focus, {label}", look);
                    var cam = Camera.Focus(half, view, focus.At, focus.Radius, Large, Large);
                    var close = MeshRasterizer.Render(half, cam, Large, Large, Options, Plain);
                    if (label == "face on") Lines(close, cam, false);
                    focused.Add(new Tile(view.Name, close));
                }
            }
        }

        string title = $"{id}: {verdict}; off line {off.Mean:F2}/{off.Max:F1} mm";
        ContactSheet.Save(Path.Combine(directory, id + "-halves.png"), faceOn, 2, Large, Options.Background, title,
            [("lower mating face", MatingLower), ("upper mating face", MatingUpper), ("cavity", Cavity), ("outside", Outside)]);
        ContactSheet.Save(Path.Combine(directory, id + "-halves-marked.png"), marked, 2, Large, Options.Background, title,
            [("thin, made by the split", Thin), ("thin in the mould already", AlreadyThin), ("feather edge", Feather), ("traced line", LineColour)]);
        if (focused.Count > 0)
            ContactSheet.Save(Path.Combine(directory, id + "-focus.png"), focused, 3, Large, Options.Background, title,
                [("lower mating face", MatingLower), ("upper mating face", MatingUpper), ("cavity", Cavity), ("outside", Outside), ("traced line", LineColour)]);
        ContactSheet.Save(Path.Combine(directory, id + "-halves-sides.png"), orbit, 3, Small, Options.Background, title,
            [("thin, made by the split", Thin), ("thin in the mould already", AlreadyThin), ("feather edge", Feather), ("traced line", LineColour)]);

        // The surface itself, down the axis, with the line it was given and the line it parts on.
        {
            var view = new View("surface, down the axis", -axis);
            var camera = Camera.Fit(mould.Mesh, view, Large, Large);
            var raster = MeshRasterizer.Render(surface, camera, Large, Large, Options);
            foreach (var loop in line.Loops) MeshRasterizer.DrawPolyline(raster, camera, loop, true, LineColour, Options);
            foreach (var (p, r, _) in qLower.CavityEdges) MeshRasterizer.DrawPolyline(raster, camera, [p, r], false, Realised, Options);
            var side = new View("surface, from side a", (-axis * 0.5) + (u * 0.62) + (v * 0.62));
            var sideCamera = Camera.Fit(mould.Mesh, side, Large, Large);
            var sideRaster = MeshRasterizer.Render(surface, sideCamera, Large, Large, Options);
            foreach (var loop in line.Loops) MeshRasterizer.DrawPolyline(sideRaster, sideCamera, loop, true, LineColour, Options);
            ContactSheet.Save(Path.Combine(directory, id + "-surface.png"),
                [new Tile(view.Name, raster), new Tile(side.Name, sideRaster)], 2, Large, Options.Background, title,
                [("traced line", LineColour), ("where the lower half's face meets the cavity", Realised)]);
        }
    }

    /// <summary>
    /// The mould as saved, or - with FABOLUS_STUDY_WALL set to "wall,base" in mm - the same shape of
    /// mould rebuilt round the same body with that wall and that much under and over it. The fixtures
    /// are all saved with two millimetres of each, which is the least the app allows.
    /// </summary>
    private MouldMesh Rewalled(MouldMesh saved, MeshRecord record)
    {
        if (Environment.GetEnvironmentVariable("FABOLUS_STUDY_WALL") is not { Length: > 0 } text) return saved;

        var parts = text.Split(',').Select(x => double.Parse(x, CultureInfo.InvariantCulture)).ToArray();
        double wall = parts[0], ends = parts.Length > 1 ? parts[1] : parts[0];
        MouldDefinition definition = record.MouldDefinition() switch
        {
            ConvexMouldDefinition convex => convex with { OffsetXY = wall, OffsetBottom = ends, OffsetTop = ends },
            ConcaveMouldDefinition concave => concave with { OffsetXY = wall, OffsetBottom = ends, OffsetTop = ends },
            ContouredMouldDefinition contoured => contoured with { OffsetXY = wall },
            var other => throw new InvalidOperationException($"No way to rewall a {other?.GetType().Name ?? "missing"} mould."),
        };

        var body = saved.RecoverBody(_engine).Value;
        var rebuilt = definition.Apply(_engine, body).Value;
        _out.WriteLine($"    mould rebuilt as {definition.Describe()} with wall {wall:F1} and {ends:F1} under and over: {rebuilt.TriangleCount} tris");
        return MouldMesh.Create(rebuilt, record).Value;
    }

    /// <summary>
    /// The traced line seen along the axis the height field is built on: how its points are spaced, and
    /// every place its footprint crosses itself or another loop, with how much of the line the crossing
    /// cuts off and how far apart in height the two strands are there.
    /// </summary>
    [DiagnosticTheory]
    [InlineData("chin.3mf")]
    [InlineData("ear.3mf")]
    [InlineData("eye.3mf")]
    [InlineData("larynx_large.3mf")]
    [InlineData("larynx_small.3mf")]
    [InlineData("nose.3mf")]
    [InlineData("scalp.3mf")]
    [InlineData("test bolus standard.3mf")]
    public void LineFootprint(string file)
    {
        var workspace = new ImportMesh(_engine).Execute(Workspace.CreateEmpty(), Asset(file)).Value;
        var mould = MouldMesh.Create(workspace.GetActiveMesh().Value, workspace.GetActiveRecord().Value).Value;
        var body = _sut.GetBodyMesh(mould).Value;
        var line = _sut.GeneratePartingLineFromBody(body, new PartingLineParameters
        {
            Source = PartingLineSource.ExtrusionBorder,
            PullDirection = Vector3.UnitY,
        }).Value;
        var axis = PartingMeshFeature.ResolveAxis(line, SplitSurfaceRecipe.FromEnvironment()).Value.Axis.Normalize();
        var (u, v) = HeightFieldParting.Frame(axis);

        _out.WriteLine($"=== {file}: {line.Loops.Count} loop(s); body {body.Mesh.TriangleCount} tris, mould {mould.Mesh.TriangleCount} tris");
        for (int l = 0; l < line.Loops.Count; l++)
        {
            var loop = line.Loops[l];
            var steps = Enumerable.Range(0, loop.Count).Select(i => loop[i].DistanceTo(loop[(i + 1) % loop.Count])).OrderBy(x => x).ToArray();
            var flat = Enumerable.Range(0, loop.Count).Select(i =>
            {
                var d = loop[(i + 1) % loop.Count] - loop[i];
                return Math.Sqrt((d.Dot(u) * d.Dot(u)) + (d.Dot(v) * d.Dot(v)));
            }).OrderBy(x => x).ToArray();
            _out.WriteLine(
                $"  loop {l}: {loop.Count} points, {steps.Sum():F0} mm; step min {steps[0]:F3} median {steps[steps.Length / 2]:F2} max {steps[^1]:F2}; " +
                $"footprint step min {flat[0]:F4} median {flat[flat.Length / 2]:F2}; height range {loop.Max(p => p.Dot(axis)) - loop.Min(p => p.Dot(axis)):F1} mm");
        }

        if (Environment.GetEnvironmentVariable("FABOLUS_STUDY_DIR") is { Length: > 0 } dump)
        {
            Directory.CreateDirectory(dump);
            string id = Path.GetFileNameWithoutExtension(file).Replace(' ', '_');
            File.WriteAllLines(Path.Combine(dump, id + "-line.csv"), line.Loops.SelectMany((loop, l) => loop.Select((p, i) =>
                string.Create(CultureInfo.InvariantCulture, $"{l},{i},{p.Dot(u):F4},{p.Dot(v):F4},{p.Dot(axis):F4}"))));
        }

        for (int la = 0; la < line.Loops.Count; la++)
            for (int lb = la; lb < line.Loops.Count; lb++)
            {
                var a = line.Loops[la];
                var b = line.Loops[lb];
                double round = Enumerable.Range(0, a.Count).Sum(i => a[i].DistanceTo(a[(i + 1) % a.Count]));
                var along = new double[a.Count + 1];
                for (int i = 0; i < a.Count; i++) along[i + 1] = along[i] + a[i].DistanceTo(a[(i + 1) % a.Count]);

                for (int i = 0; i < a.Count; i++)
                    for (int j = la == lb ? i + 2 : 0; j < b.Count; j++)
                    {
                        if (la == lb && i == 0 && j == b.Count - 1) continue;
                        Vector3 p0 = a[i], p1 = a[(i + 1) % a.Count], q0 = b[j], q1 = b[(j + 1) % b.Count];
                        double ax = p0.Dot(u), ay = p0.Dot(v), bx = p1.Dot(u), by = p1.Dot(v);
                        double cx = q0.Dot(u), cy = q0.Dot(v), dx = q1.Dot(u), dy = q1.Dot(v);
                        double den = ((bx - ax) * (dy - cy)) - ((by - ay) * (dx - cx));
                        if (Math.Abs(den) < 1e-12) continue;
                        double s = (((cx - ax) * (dy - cy)) - ((cy - ay) * (dx - cx))) / den;
                        double t = (((cx - ax) * (by - ay)) - ((cy - ay) * (bx - ax))) / den;
                        if (s < 0 || s > 1 || t < 0 || t > 1) continue;

                        double za = p0.Dot(axis) + (s * (p1 - p0).Dot(axis)), zb = q0.Dot(axis) + (t * (q1 - q0).Dot(axis));
                        string cut = la == lb
                            ? $"cuts off {Math.Min(along[j] - along[i], round - (along[j] - along[i])):F1} mm of {round:F0}"
                            : "two loops";
                        var at = p0.LerpTo(p1, s);
                        _out.WriteLine($"  crossing: loop {la} seg {i} x loop {lb} seg {j}; {cut}; heights {za:F2} and {zb:F2} ({Math.Abs(za - zb):F2} apart); at ({at.X:F1}, {at.Y:F1}, {at.Z:F1})");
                    }
            }
    }

    private static Dictionary<string, object?> Describe(SplitHalfQuality q) => new()
    {
        ["matingMm2"] = R(q.MatingAreaMm2),
        ["creaseP50Deg"] = R(q.CreaseP50Deg), ["creaseP95Deg"] = R(q.CreaseP95Deg), ["creaseMaxDeg"] = R(q.CreaseMaxDeg),
        ["creasedMm"] = R(q.CreasedMm), ["matingEdgeMm"] = R(q.MatingEdgeMm),
        ["alreadyThinMm2"] = R(q.AlreadyThinMm2), ["thinMadeBySplitMm2"] = R(q.ThinMadeBySplitMm2),
        ["thinnedMm2"] = R(q.ThinnedMm2), ["thinOverCavityMm2"] = R(q.ThinOverCavityMm2),
        ["thinUnderOutsideMm2"] = R(q.ThinUnderOutsideMm2), ["thinBetweenMatingMm2"] = R(q.ThinBetweenMatingMm2),
        ["cavityEdgeMm"] = R(q.CavityEdgeMm), ["cavityFeatherMm"] = R(q.CavityFeatherMm), ["cavityEdgeP10Deg"] = R(q.CavityEdgeP10Deg),
        ["outsideEdgeMm"] = R(q.OutsideEdgeMm), ["outsideFeatherMm"] = R(q.OutsideFeatherMm), ["outsideEdgeP10Deg"] = R(q.OutsideEdgeP10Deg),
    };

    private static (double Mean, double P90, double Max, double PctPast1, double PctPastQuarter) OffTheLine(
        IReadOnlyList<(Vector3 P, Vector3 Q)> realised, (Vector3 P, Vector3 Q)[] traced)
    {
        var lengths = new double[realised.Count];
        var away = new double[realised.Count];
        Parallel.For(0, realised.Count, i =>
        {
            var (p, q) = realised[i];
            var mid = (p + q) * 0.5;
            lengths[i] = p.DistanceTo(q);
            double nearest = double.MaxValue;
            foreach (var (a, b) in traced) nearest = Math.Min(nearest, SegmentDistance(mid, a, b));
            away[i] = nearest;
        });

        double length = lengths.Sum();
        if (length <= 0.0) return (0, 0, 0, 0, 0);

        var order = Enumerable.Range(0, realised.Count).OrderBy(i => away[i]).ToArray();
        double seen = 0.0, p90 = 0.0;
        foreach (int i in order)
        {
            seen += lengths[i];
            if (seen >= 0.9 * length) { p90 = away[i]; break; }
        }

        double Past(double mm) => 100.0 * Enumerable.Range(0, realised.Count).Where(i => away[i] > mm).Sum(i => lengths[i]) / length;
        return (Enumerable.Range(0, realised.Count).Sum(i => lengths[i] * away[i]) / length, p90, away.Max(), Past(1.0), Past(0.25));
    }

    /// <summary>
    /// FABOLUS_STUDY_FOCUS: "x,y,z,radius" for a point of the model, or "lower,px,py,radius" /
    /// "upper,px,py,radius" for whatever of that half shows at a pixel of its face-on tile.
    /// </summary>
    private static double DistanceToSegment(Vector3 p, Vector3 a, Vector3 b)
    {
        var d = b - a;
        double len2 = d.LengthSquared;
        double t = len2 < 1e-18 ? 0.0 : Math.Clamp((p - a).Dot(d) / len2, 0.0, 1.0);
        return p.DistanceTo(a + (d * t));
    }

    private static (Vector3 At, double Radius)? FocusOn(IMesh lower, IMesh upper, Vector3 axis, Vector3? speck)
    {
        var parts = Environment.GetEnvironmentVariable("FABOLUS_STUDY_FOCUS")?.Split(',');
        if (parts is { Length: 2 } && parts[0] == "speck")
            return speck is { } first ? (first, double.Parse(parts[1], CultureInfo.InvariantCulture)) : null;
        if (parts is not { Length: 4 }) return null;

        var n = parts.Skip(1).Select(p => double.Parse(p, CultureInfo.InvariantCulture)).ToArray();
        if (double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double x))
            return (new Vector3(x, n[0], n[1]), n[2]);

        bool isLower = parts[0].Trim().Equals("lower", StringComparison.OrdinalIgnoreCase);
        var half = isLower ? lower : upper;
        var camera = Camera.Fit(half, new View("pick", isLower ? -axis : axis), Large, Large);
        Vector3? best = null;
        double nearest = double.MaxValue;
        foreach (var vertex in half.Vertices)
        {
            var p = camera.Project(vertex);
            double off = Math.Sqrt(((p.X - n[0]) * (p.X - n[0])) + ((p.Y - n[1]) * (p.Y - n[1])));
            if (off > 6.0) continue;
            if (p.Z < nearest) { nearest = p.Z; best = vertex; }
        }

        return best is { } at ? (at, n[2]) : null;
    }

    private static double MeanAlong(IMesh mesh, Vector3 axis) => mesh.Vertices.Average(p => p.Dot(axis));

    private static double R(double value) => double.IsFinite(value) ? Math.Round(value, 3) : value;

    internal static double Setting(string name, double fallback) =>
        double.TryParse(Environment.GetEnvironmentVariable(name), NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
            ? value
            : fallback;

    private static double SegmentDistance(Vector3 c, Vector3 p, Vector3 q)
    {
        var d = q - p;
        double length = d.LengthSquared;
        double t = length < 1e-18 ? 0.0 : Math.Clamp((c - p).Dot(d) / length, 0.0, 1.0);
        return c.DistanceTo(p + (d * t));
    }

    private static string Asset(string name)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "tests", "files")))
            dir = dir.Parent;

        return Path.Combine(dir!.FullName, "tests", "files", "3mf", name);
    }
}

/// <summary>
/// The height-field recipe the study cuts with: the scorecard's, with the same settings open to the
/// environment for a scratch run.
/// </summary>
internal static class SplitSurfaceRecipe
{
    public static PartingMeshParameters FromEnvironment() => PartingMeshParameters.Default with
    {
        AxisSource = PartingMeshAxisSource.PartingLine,
        Axis = Vector3.UnitY,
        Sweep = PartingMeshSweep.HeightField,
        SplitMethod = PartingSplitMethod.ShiftedHalfSpaces,
        Verification = PartingSplitVerification.Checked,
        Thickening = PartingMeshThickening.ExtrudeFacingFolds,
        Depth = PartingMeshParameters.DefaultDepth,
        HeightFieldCellMm = SplitSurfaceStudy.Setting("FABOLUS_HEIGHTFIELD_CELL", 1.0),
        HeightFieldMaxSlopeDeg = SplitSurfaceStudy.Setting("FABOLUS_HEIGHTFIELD_SLOPE", 90.0),
        HeightFieldHoldLine = SplitSurfaceStudy.Setting("FABOLUS_HEIGHTFIELD_HOLD", 1.0) != 0.0,
        HeightFieldLineToleranceMm = SplitSurfaceStudy.Setting("FABOLUS_HEIGHTFIELD_LINE_TOLERANCE", -1.0) is var tolerance && tolerance < 0.0
            ? null
            : tolerance,
        HeightFieldOnLine = SplitSurfaceStudy.Setting("FABOLUS_HEIGHTFIELD_ON_LINE", 0.0) != 0.0,
        HeightFieldLaunchDeg = SplitSurfaceStudy.Setting("FABOLUS_HEIGHTFIELD_LAUNCH", 0.0),
        HeightFieldLaunchReachMm = SplitSurfaceStudy.Setting("FABOLUS_HEIGHTFIELD_LAUNCH_REACH", 0.0),
        HeightFieldWallMm = SplitSurfaceStudy.Setting("FABOLUS_HEIGHTFIELD_WALL", 0.0),
    };
}
