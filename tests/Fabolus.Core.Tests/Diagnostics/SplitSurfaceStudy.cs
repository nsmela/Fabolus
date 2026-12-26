using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using Fabolus.Core.Features.MeshIO;
using Fabolus.Core.Features.Moulds;
using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Core.Geometry.Metadata;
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
        var savedMould = MouldMesh.Create(workspace.GetActiveMesh().Value, workspace.GetActiveRecord().Value).Value;
        var mould = Rewalled(savedMould, workspace.GetActiveRecord().Value);
        var body = _sut.GetBodyMesh(mould).Value;

        // How nearly the cavity of this mould is the body the line is traced on: every point of the
        // body against the mould's own surface.
        {
            var cavity = _engine.Spatial.IndexFor(mould.Mesh).Value;
            var apart = body.Mesh.Vertices
                .Select(p => cavity.ClosestPoint(p) is { HasValue: true } near ? near.Value.Point.DistanceTo(p) : double.NaN)
                .Where(d => !double.IsNaN(d)).OrderBy(d => d).ToArray();
            if (apart.Length > 0)
                _out.WriteLine(FormattableString.Invariant(
                    $"    the body's points off the mould's cavity: mean {apart.Average():F4} mm, p99 {apart[(int)(0.99 * (apart.Length - 1))]:F4}, most {apart[^1]:F4}"));
        }

        var line = _sut.GeneratePartingLineFromBody(body, new PartingLineParameters
        {
            Source = PartingLineSource.ExtrusionBorder,
            PullDirection = Vector3.UnitY,

            // The line as the view has it for new work, or as it was traced before fairing existed.
            Fairing = Setting("FABOLUS_STUDY_FAIR", 0.0) > 0.0 ? PartingLineFairingOptions.Default : null,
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

        // What the surface is asked to run along, where the mould is a block and the recipe says to.
        if (resolved.HeightFieldLeaveSquare
            && HeightFieldParting.CarriedAlong(mould.Mesh, HeightFieldParting.Layout(body.Mesh, mould.Mesh, axis, resolved.HeightFieldCellMm)) is { } along)
        {
            var ran = HeightFieldParting.RunOf(along, axis);
            _out.WriteLine(FormattableString.Invariant(
                $"    the surface runs at {Math.Atan(ran.Length) * 180.0 / Math.PI:F1} deg to level ({ran.Length:F3} mm a mm); the axis is {Math.Asin(Math.Clamp(Math.Abs(axis.Dot(along)), 0.0, 1.0)) * 180.0 / Math.PI:F1} deg off square to the block"));
        }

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
        HeightFieldGrid? grid = null;
        if (resolved.HeightFieldOnLine)
        {
            var solved = HeightFieldParting.Solve(_engine, line, body.Mesh, mould.Mesh, axis, new HeightFieldOptions
            {
                CellMm = resolved.HeightFieldCellMm, MaxSlopeDeg = resolved.HeightFieldMaxSlopeDeg, HoldLine = resolved.HeightFieldHoldLine,
                LineToleranceMm = resolved.HeightFieldLineToleranceMm, OnLine = true, LaunchDeg = resolved.HeightFieldLaunchDeg,
                LaunchReachMm = resolved.HeightFieldLaunchReachMm, LaunchBackMm = resolved.HeightFieldLaunchBackMm,
                LeaveSquare = resolved.HeightFieldLeaveSquare, StraightPastEnds = resolved.HeightFieldStraightPastEnds,
            });
            if (solved.IsSuccess)
            {
                grid = solved.Value;
                carried = string.Create(CultureInfo.InvariantCulture,
                    $"; line carried {solved.Value.LineCarriedMm:F0} of {solved.Value.LineLengthMm:F0} mm");
            }
        }

        clock.Restart();
        var verified = _sut.SplitHeightFieldVerified(mould, surface, body, resolved);
        long cutMs = clock.ElapsedMilliseconds;

        // Of that, the cutting alone - every pass of it - without the checks.
        clock.Restart();
        var cutsOnly = _sut.CutClearHeightField(mould, surface, resolved);
        long cutsMs = clock.ElapsedMilliseconds;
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
        var speckMeshes = new List<(string Half, IMesh Mesh)>();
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
                speckMeshes.Add((name, component));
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

                // What it is made of: how much of its skin is the cavity's wall and how much the cut's
                // two faces, which way the wall beside it faces, and where it sits on the grid.
                double onWall = 0.0, onCut = 0.0, other = 0.0, facing = 0.0;
                var cv = component.Vertices;
                var ct = component.Triangles;
                for (int f = 0; (3 * f) + 2 < ct.Length; f++)
                {
                    Vector3 a = cv[ct[3 * f]], b = cv[ct[(3 * f) + 1]], c = cv[ct[(3 * f) + 2]];
                    double area = 0.5 * (b - a).Cross(c - a).Length;
                    var middle = (a + b + c) / 3.0;
                    double wall = bodyIndexForSpecks.ClosestPoint(middle) is { HasValue: true } w ? w.Value.Point.DistanceTo(middle) : double.MaxValue;
                    double cut = surfaceIndexForSpecks.ClosestPoint(middle) is { HasValue: true } k ? k.Value.Point.DistanceTo(middle) : double.MaxValue;
                    if (wall < 0.01 && wall <= cut) onWall += area;
                    else if (cut < 0.5 * resolved.Depth + 0.02) onCut += area;
                    else other += area;
                }

                if (bodyIndexForSpecks.ClosestPoint(centre) is { HasValue: true } beside)
                    facing = beside.Value.Normal.Normalize().Dot(axis);
                var (gu, gv) = HeightFieldParting.Frame(axis);
                specks.Add(string.Create(CultureInfo.InvariantCulture,
                    $"        its skin: {onWall:F3} mm2 the cavity's wall, {onCut:F3} mm2 the cut's faces, {other:F3} mm2 neither; the wall beside it faces {facing:F2} along the axis; " +
                    $"across the axis it spans u {cv.Min(q => q.Dot(gu)):F2}..{cv.Max(q => q.Dot(gu)):F2}, v {cv.Min(q => q.Dot(gv)):F2}..{cv.Max(q => q.Dot(gv)):F2}, heights {low:F2}..{high:F2}"));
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
            $"=== {id}: {verdict}; surface {surfaceMs} ms, cut {cutMs} ms (the cuts alone {cutsMs} ms); halves {100.0 * PartingPieces.Volume(lower) / mouldVolume:F1}% / " +
            $"{100.0 * PartingPieces.Volume(upper) / mouldVolume:F1}%; surface {surface.TriangleCount} tris; line smoothed {smooth}{(Setting("FABOLUS_STUDY_FAIR", 0.0) > 0.0 ? ", faired" : "")}; specks {specks.Count / 2}{(verified.IsSuccess && verified.Value.Report.SpecksCleared > 0 ? $" (after {verified.Value.Report.SpecksCleared} cleared)" : "")}{carried}");
        foreach (string speck in specks.Take(12)) _out.WriteLine(speck);
        if (Environment.GetEnvironmentVariable("FABOLUS_STUDY_SECTION") is { Length: > 0 })
        {
            // The specks of the first cut, whether or not the checked split went on to clear them,
            // and at each the three solids a fin could be in: the mesh as it was loaded, turned as
            // the body is but not smoothed; the body the app makes of it; and the cavity of the mould
            // the fixture was saved with.
            var firstCut = _sut.SplitMouldByHalfSpaces(mould, surface, resolved);
            var firstSpecks = new List<(string Half, IMesh Mesh)>();
            if (firstCut.IsSuccess)
                foreach (var (name, half) in new[] { ("lower", firstCut.Value.Positive), ("upper", firstCut.Value.Negative) })
                    foreach (var component in _engine.Evaluators.SeparateComponents(half).Value.Where(PartingPieces.IsSpeck))
                        firstSpecks.Add((name, component));

            var record = workspace.GetActiveRecord().Value;
            var solids = new List<(string Name, IMesh Mesh, bool CavityIsOutside)> { ("the body as the app makes it", body.Mesh, false) };
            if (record.BaseMesh is not null)
            {
                var loaded = CommandReplay.Apply(_engine, record.BaseMesh,
                    record.Commands.Where(c => c.Priority <= CommandPriority.Transform && c is not Fabolus.Core.Features.Smoothing.SmoothSettings).ToList());
                if (loaded.IsSuccess) solids.Insert(0, ("the mesh as loaded, turned and not smoothed", loaded.Value, false));
            }

            solids.Add(("the cavity of the mould as saved", savedMould.Mesh, true));
            foreach (var (half, speck) in firstSpecks.Take(3)) Section(half, speck, surface, solids, line, axis);
            if (verified.IsFailure) ClearingTrace(mould, surface, resolved, speckMeshes, axis);
        }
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

            var leaving = Leaving(q);
            _out.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"    where the mating face leaves the block: the half is {leaving.Least:F0} deg at its sharpest (over at least a millimetre of edge), " +
                $"under 30 deg for {leaving.Under30:F0} mm and under 45 deg for {leaving.Under45:F0} mm of {q.OutsideEdgeMm:F0} mm"));
        }

        if (Setting("FABOLUS_STUDY_LIP", 0.0) > 0.0)
            LipProbe(id, directory, line, body.Mesh, surface, grid, lower, upper, qLower, qUpper, axis);

        // The mating face in two parts: beside the line, and the rest of the land out to the wall. And
        // how thin each half gets, as a block that has to stand on a print bed.
        var lineAcross = traced.Select(t => (t.P.Dot(u), t.P.Dot(v), t.Q.Dot(u), t.Q.Dot(v))).ToArray();
        double lineLow = traced.Min(t => t.P.Dot(axis)), lineHigh = traced.Max(t => t.P.Dot(axis));
        var lands = new Dictionary<string, object?>();
        var blocks = new Dictionary<string, object?>();
        foreach (var (name, q) in new[] { ("lower", qLower), ("upper", qUpper) })
        {
            var (near, outer) = Land(q, lineAcross, axis, u, v);
            _out.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"  {name} land within {NearLineMm:F0} mm of the line: {near.Area:F0} mm2, slope p50 {near.P50:F1} p95 {near.P95:F1} max {near.Max:F0} deg; " +
                $"further out: {outer.Area:F0} mm2, slope p50 {outer.P50:F1} p95 {outer.P95:F1} max {outer.Max:F0} deg, heights over {outer.Span:F1} mm (the line's over {lineHigh - lineLow:F1})"));
            lands[name] = new Dictionary<string, object?>
            {
                ["nearMm2"] = R(near.Area), ["nearSlopeP50Deg"] = R(near.P50), ["nearSlopeP95Deg"] = R(near.P95), ["nearSlopeMaxDeg"] = R(near.Max),
                ["outerMm2"] = R(outer.Area), ["outerSlopeP50Deg"] = R(outer.P50), ["outerSlopeP95Deg"] = R(outer.P95), ["outerSlopeMaxDeg"] = R(outer.Max),
                ["outerHeightSpanMm"] = R(outer.Span), ["lineHeightSpanMm"] = R(lineHigh - lineLow),
            };

            var block = Block(q, matingOnly: false);
            var under = Block(q, matingOnly: true);
            _out.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"  {name} as a block: longest side {block.Longest:F1} mm; thinnest section {block.Thinnest:F2} mm = {100.0 * block.Thinnest / block.Longest:F1}% of it " +
                $"({ThinShare:P0} of its surface is thinner), a tenth of it under {block.P10:F2} mm = {100.0 * block.P10 / block.Longest:F1}%, half under {block.Median:F1} mm; " +
                $"under its mating face: thinnest {under.Thinnest:F2} mm = {100.0 * under.Thinnest / block.Longest:F1}%, a tenth under {under.P10:F2} mm = {100.0 * under.P10 / block.Longest:F1}%, half under {under.Median:F1} mm"));
            blocks[name] = new Dictionary<string, object?>
            {
                ["longestSideMm"] = R(block.Longest), ["thinnestMm"] = R(block.Thinnest), ["thinnestPct"] = R(100.0 * block.Thinnest / block.Longest),
                ["p10Mm"] = R(block.P10), ["p10Pct"] = R(100.0 * block.P10 / block.Longest), ["medianMm"] = R(block.Median),
                ["underMatingThinnestMm"] = R(under.Thinnest), ["underMatingThinnestPct"] = R(100.0 * under.Thinnest / block.Longest),
                ["underMatingP10Mm"] = R(under.P10), ["underMatingP10Pct"] = R(100.0 * under.P10 / block.Longest), ["underMatingMedianMm"] = R(under.Median),
            };
        }

        using (var process = Process.GetCurrentProcess())
            _out.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"  cost: surface {surfaceMs} ms, cut {cutMs} ms; the test process has peaked at {process.PeakWorkingSet64 / 1048576.0:F0} MB (everything run in it so far)"));

        if (string.IsNullOrWhiteSpace(directory)) return;
        Directory.CreateDirectory(directory);

        File.WriteAllText(Path.Combine(directory, id + "-quality.json"), JsonSerializer.Serialize(new Dictionary<string, object?>
        {
            ["body"] = id,
            ["verdict"] = verdict,
            ["land"] = lands,
            ["block"] = blocks,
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
    /// FABOLUS_STUDY_LIP: the lip along the line, a millimetre at a time, and whether a surface of this
    /// kind could have done better there.
    ///
    /// <para>
    /// At each point, in the plane square to the line: which way the body's skin leaves the line into
    /// the lower half's cavity and which way into the upper's, read off the body and the two halves
    /// and not off the surface; how far the skin's normal leans from level across the parting axis;
    /// the lip each half was really cut with; and the best the worse-off half could have been given by
    /// a face that leaves the line no steeper than 45, 60 and 75 degrees to either side.
    /// </para>
    /// </summary>
    private void LipProbe(
        string id, string? directory, PartingLine line, IMesh body, IMesh surface, HeightFieldGrid? grid, IMesh lower, IMesh upper,
        SplitHalfQuality qLower, SplitHalfQuality qUpper, Vector3 axis)
    {
        const double step = 1.0, along = 0.75;
        var bodyIndex = _engine.Spatial.IndexFor(body).Value;
        var lowerIndex = _engine.Spatial.IndexFor(lower).Value;
        var upperIndex = _engine.Spatial.IndexFor(upper).Value;
        var surfaceIndex = _engine.Spatial.IndexFor(surface).Value;
        static double Off(GeometryEngine.Core.Geometry.ISpatialIndex index, Vector3 p) => index.ClosestPoint(p) is { HasValue: true } hit ? hit.Value.Point.DistanceTo(p) : double.MaxValue;

        // The line, a point a millimetre.
        var samples = new List<(int Loop, double S, Vector3 P, Vector3 T)>();
        for (int l = 0; l < line.Loops.Count; l++)
        {
            var loop = line.Loops[l];
            double walked = 0.0, next = 0.0;
            for (int i = 0; i < loop.Count; i++)
            {
                Vector3 p = loop[i], q = loop[(i + 1) % loop.Count];
                double length = p.DistanceTo(q);
                if (length < 1e-9) continue;

                while (next <= walked + length)
                {
                    samples.Add((l, next, p + ((q - p) * ((next - walked) / length)), (q - p) / length));
                    next += step;
                }

                walked += length;
            }
        }

        // The lip each half was cut with, by the point of the line each piece of its edge is nearest.
        var lipLower = new List<(double Length, double Deg)>[samples.Count];
        var lipUpper = new List<(double Length, double Deg)>[samples.Count];
        foreach (var (edges, into) in new[] { (qLower.CavityEdges, lipLower), (qUpper.CavityEdges, lipUpper) })
            foreach (var (p, q, deg) in edges)
            {
                var middle = (p + q) * 0.5;
                int nearest = -1;
                double least = 1.5 * 1.5;
                for (int k = 0; k < samples.Count; k++)
                {
                    double d = samples[k].P.DistanceSquared(middle);
                    if (d < least) { least = d; nearest = k; }
                }

                if (nearest >= 0) (into[nearest] ??= []).Add((p.DistanceTo(q), deg));
            }

        static double Weighed(List<(double Length, double Deg)>? pieces) =>
            pieces is null || pieces.Sum(e => e.Length) < 1e-9 ? double.NaN : pieces.Sum(e => e.Length * e.Deg) / pieces.Sum(e => e.Length);
        static double Deg(double radians) => radians * 180.0 / Math.PI;
        static double Between(Vector3 a, Vector3 b) => Deg(Math.Acos(Math.Clamp(a.Dot(b), -1.0, 1.0)));

        var rows = new List<string> { "loop,s,x,y,z,climbDeg,normalLeanDeg,lowerSkinElevDeg,upperSkinElevDeg,bodyAngleDeg,lipLowerDeg,lipUpperDeg,best45,best60,best75,levelLower,levelUpper,faceL1,faceL2,faceL4,faceU1,faceU2,faceU4" };
        var measured = new List<(double LipLower, double LipUpper, double Lean, double LowerElev, double UpperElev, double Best45, double Best60, double Best75)>();
        int skipped = 0;
        foreach (var (k, sample) in samples.Select((x, k) => (k, x)))
        {
            Vector3 p = sample.P, t = sample.T;
            if (bodyIndex.ClosestPoint(p) is not { HasValue: true } at) { skipped++; continue; }

            // The skin's normal at the line, over a millimetre of it.
            Vector3 normal = at.Value.Normal;
            foreach (double shift in new[] { -0.5, 0.5 })
                if (bodyIndex.ClosestPoint(p + (t * shift)) is { HasValue: true } beside) normal += beside.Value.Normal;
            normal -= t * normal.Dot(t);
            if (normal.LengthSquared < 1e-12) { skipped++; continue; }
            normal = normal.Normalize();

            // Level across the line, and up, in the plane square to it. A line that climbs nearly along
            // the axis has no level across it to speak of.
            var level = t.Cross(axis);
            if (level.Length < 0.3) { skipped++; continue; }
            level = level.Normalize();
            var up = level.Cross(t).Normalize();
            if (up.Dot(axis) < 0.0) up = -up;

            // The two ways the skin leaves the line, and which half's cavity each is in.
            var across = t.Cross(normal).Normalize();
            Vector3? toLower = null, toUpper = null;
            foreach (double side in new[] { -1.0, 1.0 })
            {
                if (bodyIndex.ClosestPoint(p + (across * (side * along))) is not { HasValue: true } on) continue;

                var way = on.Value.Point - at.Value.Point;
                way -= t * way.Dot(t);
                if (way.Length < 0.2) continue;
                way = way.Normalize();
                bool inLower = Off(lowerIndex, on.Value.Point) <= Off(upperIndex, on.Value.Point);
                if (inLower) toLower ??= way; else toUpper ??= way;
            }

            if (toLower is not { } b || toUpper is not { } a) { skipped++; continue; }

            // The best the worse-off half can be given by a face no steeper than a limit, to either side,
            // and what a level face gives.
            (double Worse, double Lower, double Upper) Best(double limitDeg)
            {
                (double, double, double) best = (double.NegativeInfinity, double.NaN, double.NaN);
                for (double side = -1.0; side <= 1.0; side += 2.0)
                    for (double deg = -limitDeg; deg <= limitDeg + 1e-9; deg += 1.0)
                    {
                        var m = ((level * side) + (up * Math.Tan(deg * Math.PI / 180.0))).Normalize();
                        if (m.Dot(normal) <= 0.05) continue;

                        double lowerLip = Between(b, m), upperLip = Between(a, m);
                        if (Math.Min(lowerLip, upperLip) > best.Item1) best = (Math.Min(lowerLip, upperLip), lowerLip, upperLip);
                    }

                return best;
            }

            var flat = Best(0.0);
            var b45 = Best(45.0);
            var b60 = Best(60.0);
            var b75 = Best(75.0);
            double lean = Deg(Math.Asin(Math.Clamp(normal.Dot(up), -1.0, 1.0)));
            double lowerElev = Deg(Math.Asin(Math.Clamp(b.Dot(up), -1.0, 1.0)));
            double upperElev = Deg(Math.Asin(Math.Clamp(a.Dot(up), -1.0, 1.0)));
            double bodyAngle = Between(a, b);
            double cutLower = Weighed(lipLower[k]), cutUpper = Weighed(lipUpper[k]);
            double climb = Deg(Math.Asin(Math.Clamp(Math.Abs(t.Dot(axis)), 0.0, 1.0)));

            // How the surface itself leaves the line: its elevation above level a little way out, on the
            // lower skin's side of the line and on the upper skin's.
            double Face(Vector3 toward, double away)
            {
                double side = toward.Dot(level) >= 0.0 ? 1.0 : -1.0;
                if (surfaceIndex.ClosestPoint(p + (level * (side * away))) is not { HasValue: true } on) return double.NaN;

                var off = on.Value.Point - p;
                double out_ = off.Dot(level) * side;
                return out_ < 0.25 * away ? double.NaN : Deg(Math.Atan2(off.Dot(up), out_));
            }

            rows.Add(string.Create(CultureInfo.InvariantCulture,
                $"{sample.Loop},{sample.S:F1},{p.X:F2},{p.Y:F2},{p.Z:F2},{climb:F0},{lean:F1},{lowerElev:F1},{upperElev:F1},{bodyAngle:F0},{cutLower:F1},{cutUpper:F1},{b45.Worse:F0},{b60.Worse:F0},{b75.Worse:F0},{flat.Lower:F0},{flat.Upper:F0},{Face(b, 1.0):F0},{Face(b, 2.0):F0},{Face(b, 4.0):F0},{Face(a, 1.0):F0},{Face(a, 2.0):F0},{Face(a, 4.0):F0}"));
            if (!double.IsNaN(cutLower) && !double.IsNaN(cutUpper))
                measured.Add((cutLower, cutUpper, lean, lowerElev, upperElev, b45.Worse, b60.Worse, b75.Worse));
        }

        if (directory is { Length: > 0 }) File.WriteAllLines(Path.Combine(directory, id + "-lip.csv"), rows);

        double Share(Func<(double LipLower, double LipUpper, double Lean, double LowerElev, double UpperElev, double Best45, double Best60, double Best75), bool> of) =>
            measured.Count == 0 ? double.NaN : 100.0 * measured.Count(of) / measured.Count;
        _out.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"  lip along the line, {measured.Count} points a millimetre apart ({skipped} not read): cut under 30 deg, lower half {Share(m => m.LipLower < 30.0):F0}%, upper {Share(m => m.LipUpper < 30.0):F0}%; " +
            $"no face under 45 deg gives both halves 30: {Share(m => m.Best45 < 30.0):F0}%, under 60: {Share(m => m.Best60 < 30.0):F0}%, under 75: {Share(m => m.Best75 < 30.0):F0}%"));
        foreach (var (name, thin) in new[] { ("lower", measured.Where(m => m.LipLower < 30.0).ToList()), ("upper", measured.Where(m => m.LipUpper < 30.0).ToList()) })
        {
            if (thin.Count == 0) continue;

            double Median(Func<(double LipLower, double LipUpper, double Lean, double LowerElev, double UpperElev, double Best45, double Best60, double Best75), double> of)
            {
                var sorted = thin.Select(of).OrderBy(x => x).ToArray();
                return sorted[sorted.Length / 2];
            }

            _out.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"    where the {name} half's lip is under 30 deg ({thin.Count} points): the skin's normal leans {Median(m => m.Lean):F0} deg from level (median), " +
                $"the lower skin leaves the line at {Median(m => m.LowerElev):F0} deg and the upper at {Median(m => m.UpperElev):F0} deg above level; " +
                $"the worse half could have had 30 deg or more from a face under 45 deg at {100.0 * thin.Count(m => m.Best45 >= 30.0) / thin.Count:F0}% of them, " +
                $"under 60 at {100.0 * thin.Count(m => m.Best60 >= 30.0) / thin.Count:F0}%, under 75 at {100.0 * thin.Count(m => m.Best75 >= 30.0) / thin.Count:F0}%"));
        }

        if (grid is not null) Ribs(line, grid, lowerIndex, upperIndex, axis);
    }

    /// <summary>
    /// The ribs in the mating face beside the line: the face's height along a curve two and a half
    /// millimetres out from the line, read every quarter millimetre, less its own average over five
    /// millimetres. What is left is what runs across the face square to the line - how tall, and how
    /// far apart.
    /// </summary>
    private void Ribs(
        PartingLine line, HeightFieldGrid grid, GeometryEngine.Core.Geometry.ISpatialIndex lowerIndex,
        GeometryEngine.Core.Geometry.ISpatialIndex upperIndex, Vector3 axis)
    {
        const double step = 0.25, away = 2.5, window = 2.5;
        static double Off(GeometryEngine.Core.Geometry.ISpatialIndex index, Vector3 p) => index.ClosestPoint(p) is { HasValue: true } hit ? hit.Value.Point.DistanceTo(p) : double.MaxValue;

        var left = new List<double>();
        double length = 0.0;
        int crossings = 0;
        foreach (var loop in line.Loops)
            foreach (double side in new[] { -1.0, 1.0 })
            {
                // One run of the face at a time: the stretch of this side of the loop that is mating face.
                var run = new List<double>();
                void Close()
                {
                    int half = (int)Math.Round(window / step);
                    if (run.Count >= (4 * half) + 1)
                    {
                        double last = 0.0;
                        for (int k = half; k < run.Count - half; k++)
                        {
                            double mean = 0.0;
                            for (int m = k - half; m <= k + half; m++) mean += run[m];
                            double rest = run[k] - (mean / ((2 * half) + 1));
                            left.Add(rest);
                            if (last * rest < 0.0) crossings++;
                            if (rest != 0.0) last = rest;
                        }

                        length += step * (run.Count - (2 * half));
                    }

                    run.Clear();
                }

                double walked = 0.0, next = 0.0;
                for (int i = 0; i < loop.Count; i++)
                {
                    Vector3 p = loop[i], q = loop[(i + 1) % loop.Count];
                    double span = p.DistanceTo(q);
                    if (span < 1e-9) continue;

                    var t = (q - p) / span;
                    var level = t.Cross(axis);
                    while (next <= walked + span)
                    {
                        var at = p + ((q - p) * ((next - walked) / span));
                        next += step;
                        if (level.Length < 0.3) { Close(); continue; }

                        var beside = at + (level.Normalize() * (side * away));
                        double u = beside.Dot(grid.U), v = beside.Dot(grid.V), h = grid.HeightAt(u, v);
                        var on = grid.World(u, v, h);
                        if (Math.Min(Off(lowerIndex, on), Off(upperIndex, on)) > 0.25) { Close(); continue; }

                        run.Add(h - at.Dot(axis));
                    }

                    walked += span;
                }

                Close();
            }

        if (left.Count == 0) return;

        var sorted = left.Select(Math.Abs).OrderBy(x => x).ToArray();
        _out.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"  ribs {away} mm out from the line, over {length:F0} mm of mating face: rms {Math.Sqrt(left.Sum(x => x * x) / left.Count):F3} mm, " +
            $"p95 {sorted[(int)(0.95 * (sorted.Length - 1))]:F3} mm, tallest {sorted[^1]:F3} mm; one every {(crossings == 0 ? double.NaN : 2.0 * length / crossings):F1} mm"));
    }

    /// <summary>
    /// The mould as saved, or - with FABOLUS_STUDY_WALL set to "wall,base" in mm - the same shape of
    /// mould rebuilt round the same body with that wall and that much under and over it. The fixtures
    /// are all saved with two millimetres of each, which is the least the app allows.
    /// </summary>
    private MouldMesh Rewalled(MouldMesh saved, MeshRecord record)
    {
        if (Environment.GetEnvironmentVariable("FABOLUS_STUDY_WALL") is not { Length: > 0 } text) return saved;

        // "5%" is that share of the body's longest side, for the wall, the base and the top alike, and
        // never under 2.5 mm; "wall,base" is millimetres.
        var body = saved.RecoverBody(_engine).Value;
        double wall, ends;
        if (text.EndsWith('%'))
        {
            Vector3 low = body.Vertices[0], high = body.Vertices[0];
            foreach (var p in body.Vertices)
            {
                low = new Vector3(Math.Min(low.X, p.X), Math.Min(low.Y, p.Y), Math.Min(low.Z, p.Z));
                high = new Vector3(Math.Max(high.X, p.X), Math.Max(high.Y, p.Y), Math.Max(high.Z, p.Z));
            }

            double longest = Math.Max(high.X - low.X, Math.Max(high.Y - low.Y, high.Z - low.Z));
            wall = ends = Math.Max(2.5, longest * double.Parse(text.TrimEnd('%'), CultureInfo.InvariantCulture) / 100.0);
        }
        else if (text.Contains("%+"))
        {
            // "5%+8": that share of the longest side and so many millimetres more.
            Vector3 low = body.Vertices[0], high = body.Vertices[0];
            foreach (var p in body.Vertices)
            {
                low = new Vector3(Math.Min(low.X, p.X), Math.Min(low.Y, p.Y), Math.Min(low.Z, p.Z));
                high = new Vector3(Math.Max(high.X, p.X), Math.Max(high.Y, p.Y), Math.Max(high.Z, p.Z));
            }

            double longest = Math.Max(high.X - low.X, Math.Max(high.Y - low.Y, high.Z - low.Z));
            var share = text.Split("%+");
            wall = ends = (longest * double.Parse(share[0], CultureInfo.InvariantCulture) / 100.0)
                + double.Parse(share[1], CultureInfo.InvariantCulture);
        }
        else
        {
            var parts = text.Split(',').Select(x => double.Parse(x, CultureInfo.InvariantCulture)).ToArray();
            (wall, ends) = (parts[0], parts.Length > 1 ? parts[1] : parts[0]);
        }

        MouldDefinition definition = record.MouldDefinition() switch
        {
            ConvexMouldDefinition convex => convex with { OffsetXY = wall, OffsetBottom = ends, OffsetTop = ends },
            ConcaveMouldDefinition concave => concave with { OffsetXY = wall, OffsetBottom = ends, OffsetTop = ends },
            ContouredMouldDefinition contoured => contoured with { OffsetXY = wall },
            var other => throw new InvalidOperationException($"No way to rewall a {other?.GetType().Name ?? "missing"} mould."),
        };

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
        ["outsideLeastDeg"] = R(Leaving(q).Least), ["outsideUnder30Mm"] = R(Leaving(q).Under30), ["outsideUnder45Mm"] = R(Leaving(q).Under45),
    };

    /// <summary>
    /// The angle a half makes, through its own material, along the curve where its mating face leaves
    /// the block: the sharpest it gets over at least a millimetre of that curve, and how much of the
    /// curve is under thirty and under forty-five degrees.
    /// </summary>
    internal static (double Least, double Under30, double Under45) Leaving(SplitHalfQuality q)
    {
        var edges = q.OutsideEdges.Select(e => (e.Deg, Length: e.P.DistanceTo(e.Q))).OrderBy(e => e.Deg).ToList();
        double seen = 0.0, least = edges.Count == 0 ? 180.0 : edges[^1].Deg;
        foreach (var (deg, length) in edges)
        {
            seen += length;
            if (seen >= 1.0) { least = deg; break; }
        }

        return (least, edges.Where(e => e.Deg < 30.0).Sum(e => e.Length), edges.Where(e => e.Deg < 45.0).Sum(e => e.Length));
    }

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
    /// <summary>How far from the line, across the axis, the mating face still counts as beside it.</summary>
    private const double NearLineMm = 2.0;

    /// <summary>The share of a half's surface that is thinner than what is reported as its thinnest section.</summary>
    private const double ThinShare = 0.02;

    private readonly record struct Slopes(double Area, double P50, double P95, double Max, double Span);

    /// <summary>
    /// The slope of a half's mating face, in degrees off level across the axis, beside the line and
    /// further out, by area; and over how much height the part further out lies.
    /// </summary>
    private static (Slopes Near, Slopes Outer) Land(
        SplitHalfQuality q, (double PU, double PV, double QU, double QV)[] line, Vector3 axis, Vector3 u, Vector3 v)
    {
        var near = new List<(double Deg, double Area, double Height)>();
        var outer = new List<(double Deg, double Area, double Height)>();
        for (int f = 0; f < q.FaceArea.Length; f++)
        {
            if (q.FaceOrigin[f] != SplitHalfQuality.Origin.Mating || q.FaceArea[f] < 1e-9) continue;

            double x = q.FaceCentre[f].Dot(u), y = q.FaceCentre[f].Dot(v), least = double.MaxValue;
            foreach (var (pu, pv, qu, qv) in line)
            {
                double du = qu - pu, dv = qv - pv, len2 = (du * du) + (dv * dv);
                double t = len2 < 1e-18 ? 0.0 : Math.Clamp((((x - pu) * du) + ((y - pv) * dv)) / len2, 0.0, 1.0);
                double offU = x - (pu + (t * du)), offV = y - (pv + (t * dv));
                least = Math.Min(least, (offU * offU) + (offV * offV));
            }

            double deg = Math.Acos(Math.Clamp(Math.Abs(q.FaceNormal[f].Dot(axis)), 0.0, 1.0)) * 180.0 / Math.PI;
            (least <= NearLineMm * NearLineMm ? near : outer).Add((deg, q.FaceArea[f], q.FaceCentre[f].Dot(axis)));
        }

        static Slopes Of(List<(double Deg, double Area, double Height)> faces)
        {
            if (faces.Count == 0) return default;

            double area = faces.Sum(x => x.Area);
            double At(IEnumerable<(double Value, double Area)> sorted, double share)
            {
                double run = 0.0, last = 0.0;
                foreach (var (value, a) in sorted)
                {
                    run += a;
                    last = value;
                    if (run >= share * area) return value;
                }

                return last;
            }

            var bySlope = faces.OrderBy(x => x.Deg).Select(x => (x.Deg, x.Area)).ToList();
            var byHeight = faces.OrderBy(x => x.Height).Select(x => (x.Height, x.Area)).ToList();
            return new Slopes(area, At(bySlope, 0.5), At(bySlope, 0.95), faces.Max(x => x.Deg), At(byHeight, 0.98) - At(byHeight, 0.02));
        }

        return (Of(near), Of(outer));
    }

    /// <summary>
    /// A half as a block: its longest side, and how thick it is under its own surface, by area - the
    /// thickness a share of <see cref="ThinShare"/> of the surface is thinner than, a tenth, and half.
    /// Thickness is straight in from the middle of a facet to the far side of the half. Over the whole
    /// surface that counts the mould's own wall round the cavity; under the mating face alone it is how
    /// much of a slab the split has left the half.
    /// </summary>
    private static (double Longest, double Thinnest, double P10, double Median) Block(SplitHalfQuality q, bool matingOnly)
    {
        Vector3 low = q.Half.Vertices[0], high = q.Half.Vertices[0];
        foreach (var p in q.Half.Vertices)
        {
            low = new Vector3(Math.Min(low.X, p.X), Math.Min(low.Y, p.Y), Math.Min(low.Z, p.Z));
            high = new Vector3(Math.Max(high.X, p.X), Math.Max(high.Y, p.Y), Math.Max(high.Z, p.Z));
        }

        var faces = Enumerable.Range(0, q.FaceArea.Length)
            .Where(f => q.FaceArea[f] > 1e-9 && !double.IsNaN(q.Thickness[f]) && !double.IsInfinity(q.Thickness[f]))
            .Where(f => !matingOnly || q.FaceOrigin[f] == SplitHalfQuality.Origin.Mating)
            .OrderBy(f => q.Thickness[f])
            .ToArray();
        double area = faces.Sum(f => q.FaceArea[f]);
        double At(double share)
        {
            double run = 0.0;
            foreach (int f in faces)
            {
                run += q.FaceArea[f];
                if (run >= share * area) return q.Thickness[f];
            }

            return faces.Length == 0 ? 0.0 : q.Thickness[faces[^1]];
        }

        return (Math.Max(high.X - low.X, Math.Max(high.Y - low.Y, high.Z - low.Z)), At(ThinShare), At(0.1), At(0.5));
    }

    private static double DistanceToSegment(Vector3 p, Vector3 a, Vector3 b)
    {
        var d = b - a;
        double len2 = d.LengthSquared;
        double t = len2 < 1e-18 ? 0.0 : Math.Clamp((p - a).Dot(d) / len2, 0.0, 1.0);
        return p.DistanceTo(a + (d * t));
    }

    /// <summary>
    /// What is at a speck, cut open: upright sections through it, a tenth of a millimetre a character,
    /// of each solid given, with the surface and the speck's own extent drawn in.
    /// </summary>
    /// <param name="solids">Each with its name; for a mould, the cavity is what lies outside the mesh.</param>
    private void Section(
        string half, IMesh speck, IMesh surface, IReadOnlyList<(string Name, IMesh Mesh, bool CavityIsOutside)> solids, PartingLine line, Vector3 axis)
    {
        var (gu, gv) = HeightFieldParting.Frame(axis);
        var grid = HeightFieldParting.Read(surface, axis);
        if (grid.IsFailure) return;

        var cv = speck.Vertices;
        double u0 = cv.Min(q => q.Dot(gu)), u1 = cv.Max(q => q.Dot(gu)), v0 = cv.Min(q => q.Dot(gv)), v1 = cv.Max(q => q.Dot(gv));
        double h0 = cv.Min(q => q.Dot(axis)), h1 = cv.Max(q => q.Dot(axis));
        const double step = 0.1, margin = 1.5;

        var middle = (gu * (0.5 * (u0 + u1))) + (gv * (0.5 * (v0 + v1))) + (axis * (0.5 * (h0 + h1)));
        var nearLine = line.Loops.SelectMany(l => l).OrderBy(q => q.DistanceTo(middle)).Take(4)
            .Select(q => string.Create(CultureInfo.InvariantCulture, $"(u {q.Dot(gu):F2}, v {q.Dot(gv):F2}, h {q.Dot(axis):F2})"));
        _out.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"    SECTION at the speck in the {half} half at ({middle.X:F1}, {middle.Y:F1}, {middle.Z:F1}): u {u0:F2}..{u1:F2}, v {v0:F2}..{v1:F2}, h {h0:F2}..{h1:F2}; line points nearest: {string.Join(" ", nearLine)}"));

        foreach (bool alongU in new[] { true, false })
        {
            double fixedAt = alongU ? 0.5 * (v0 + v1) : 0.5 * (u0 + u1);
            double from = (alongU ? u0 : v0) - margin, to = (alongU ? u1 : v1) + margin;
            foreach (var (name, mesh, cavityIsOutside) in solids)
            {
                var index = _engine.Spatial.IndexFor(mesh).Value;
                _out.WriteLine(string.Create(CultureInfo.InvariantCulture,
                    $"      PANEL {name}; {(alongU ? "v" : "u")} = {fixedAt:F2}; {(alongU ? "u" : "v")} from {from:F2} to {to:F2}; heights from {h1 + margin:F2} down to {h0 - margin:F2}; # body, . mould, = the surface, o mould inside the speck's box"));
                for (double h = h1 + margin; h >= h0 - margin - 1e-9; h -= step)
                {
                    var row = new System.Text.StringBuilder("      |");
                    for (double x = from; x <= to + 1e-9; x += step)
                    {
                        double pu = alongU ? x : fixedAt, pv = alongU ? fixedAt : x;
                        var at = (gu * pu) + (gv * pv) + (axis * h);
                        double on = grid.Value.HeightAt(pu, pv);
                        double signed = index.SignedDistance(at);
                        bool inside = cavityIsOutside ? signed > 0.0 : signed < 0.0;
                        bool boxed = pu >= u0 && pu <= u1 && pv >= v0 && pv <= v1 && h >= h0 && h <= h1;
                        row.Append(Math.Abs(h - on) < 0.5 * step ? '=' : inside ? '#' : boxed ? 'o' : '.');
                    }

                    _out.WriteLine(row.ToString());
                }
            }
        }
    }

    /// <summary>What one clearing pass does: how many points it moves and how far, and what specks the cuts after it leave.</summary>
    private void ClearingTrace(
        MouldMesh mould, IMesh surface, PartingMeshParameters resolved, List<(string Half, IMesh Mesh)> specks, Vector3 axis)
    {
        var (gu, gv) = HeightFieldParting.Frame(axis);
        var under = specks.Where(s => s.Half == "lower").Select(s => s.Mesh).ToList();
        var over = specks.Where(s => s.Half == "upper").Select(s => s.Mesh).ToList();
        if (under.Count + over.Count == 0) return;

        var moved = _sut.MoveHeightFieldPast(surface, under, over, axis, resolved.Depth);
        if (moved.IsFailure) { _out.WriteLine($"    clearing: FAILED {moved.Error.Code}"); return; }

        var moves = new List<string>();
        double most = 0.0;
        for (int i = 0; i < surface.Vertices.Length; i++)
        {
            var a = surface.Vertices[i];
            double by = (moved.Value.Surface.Vertices[i] - a).Dot(axis);
            if (Math.Abs(by) < 1e-9) continue;
            most = Math.Max(most, Math.Abs(by));
            moves.Add(string.Create(CultureInfo.InvariantCulture, $"(u {a.Dot(gu):F2}, v {a.Dot(gv):F2}, h {a.Dot(axis):F2} by {by:F2})"));
        }

        _out.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"    clearing: the first pass moves {moved.Value.Moved} points, the most by {most:F2} mm: {string.Join(" ", moves.Take(40))}"));
        if (moved.Value.Moved == 0) return;

        var cut = _sut.CutClearHeightField(mould, moved.Value.Surface, resolved);
        if (cut.IsFailure) { _out.WriteLine($"    clearing: the cut after it FAILED {cut.Error.Code}"); return; }

        var left = cut.Value.Components.Where(PartingPieces.IsSpeck).ToList();
        _out.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"    after it and whatever further passes the cut made itself: {left.Count} specks left, {cut.Value.SpecksCleared} more cleared on the way"));
        foreach (var s in left.Take(4))
            _out.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"        {PartingPieces.Volume(s):F3} mm3 at u {s.Vertices.Min(q => q.Dot(gu)):F2}..{s.Vertices.Max(q => q.Dot(gu)):F2}, v {s.Vertices.Min(q => q.Dot(gv)):F2}..{s.Vertices.Max(q => q.Dot(gv)):F2}, h {s.Vertices.Min(q => q.Dot(axis)):F2}..{s.Vertices.Max(q => q.Dot(axis)):F2}"));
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
        HeightFieldLaunchBackMm = SplitSurfaceStudy.Setting("FABOLUS_HEIGHTFIELD_LAUNCH_BACK", 0.0),
        HeightFieldLeaveSquare = SplitSurfaceStudy.Setting("FABOLUS_HEIGHTFIELD_SQUARE", 0.0) > 0.0,
        HeightFieldStraightPastEnds = SplitSurfaceStudy.Setting("FABOLUS_HEIGHTFIELD_STRAIGHT", 0.0) > 0.0,
    };
}
