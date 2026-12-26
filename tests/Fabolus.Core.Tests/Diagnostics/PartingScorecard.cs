using System.Collections.Immutable;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;
using Fabolus.Core.Features.MeshIO;
using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Tests.Diagnostics;
using Fabolus.Tests.Fixtures;
using Xunit;
using Xunit.Abstractions;

namespace Fabolus.Core.Tests.Diagnostics;

/// <summary>
/// One scorecard for the whole parting split: every saved mould in tests/files/3mf, against each sweep
/// the view offers, under the recipe <c>PartingSplitViewModel</c> fixes for new work rather than the
/// record defaults - the two differ on exactly the settings that decide the flange.
///
/// <para>
/// It exists because the measurements were scattered. Slope lived in <see cref="FlangeWaviness"/>,
/// crossings in <c>FlangeSelfIntersection</c>, pieces in <c>PartingPieceCount</c>, centring in
/// <c>PartingLineCentringSweep</c>, each on its own subset of bodies, so a change judged on one could
/// regress another unseen. This prints all of them for all eight bodies at once, and adds the ones
/// nothing measured: whether the flange is a single-valued surface over the parting plane, whether the
/// finished halves actually pull apart along the axis, whether volume is conserved and the cavity left
/// alone, how creased the mating face is, and whether the line comes out the same for the same body.
/// </para>
///
/// <para>
/// Nothing here asserts. A gate that fails is printed as failing, and sorted into refusals and
/// warnings by <see cref="PartingScorecardReport.Judge"/>; the assertions belong in the regular suite,
/// against the production check, once that exists.
/// </para>
///
/// <para>
/// Set <c>FABOLUS_SCORECARD_DIR</c> to also write, per body, one JSON file and contact sheets of the
/// line and the flange, and <c>scorecard.md</c> with the tables for the whole run. Keep a run's
/// folder: <see cref="CompareWithBaseline"/> lays a later one against it.
/// </para>
/// </summary>
[Collection("GeometryEngine collection")]
[Trait("Category", "Diagnostics")]
public partial class PartingScorecard
{
    /// <summary>The print limit the goal is stated against: no mating face steeper than this.</summary>
    private const double SteepDeg = 45.0;

    /// <summary>
    /// How far past vertical a face has to lean before it counts as facing against the axis. A face
    /// exactly edge-on to the axis has no sign to speak of, and rounding would hand it one at random.
    /// </summary>
    private const double AgainstCos = 0.02;

    /// <summary>What "away from the cut" means for the cavity check, measured from the cutter.</summary>
    private const double AwayFromCutMm = 1.0;

    /// <summary>What counts as on the surface for that check; an order above the boolean's own noise.</summary>
    private const double UnchangedMm = 0.01;

    private static readonly double[] TiltsDeg = [30.0, 60.0, 90.0];

    /// <summary>
    /// A row of the scorecard: a sweep and, where it is not cut the way the view cuts it, what the
    /// recipe changes. The first three are the baseline's rows, kept under their names so a run can be
    /// compared with it; a new way of cutting a sweep is a new row under a name of its own.
    /// </summary>
    private sealed record Variant(
        string Name, PartingMeshSweep Sweep, Func<PartingMeshParameters, PartingMeshParameters>? Adjust = null)
    {
        public PartingMeshParameters Recipe => Adjust is null ? MeshRecipe(Sweep) : Adjust(MeshRecipe(Sweep));
    }

    private static readonly Variant[] Variants =
    [
        new("MouldLoft", PartingMeshSweep.MouldLoft),
        new("SurfaceSweep", PartingMeshSweep.SurfaceSweep),
        // The bisector as it was cut before: stripped to a sheet and thickened. Kept for the comparison.
        new("SkinBisector", PartingMeshSweep.SkinBisector),

        // The bisector as the view cuts it now, with the solid its level set already is: no sheet
        // stripped from it, no slab.
        new("SkinBisectorSolid", PartingMeshSweep.SkinBisector, p => p with { SplitMethod = PartingSplitMethod.SideSolid }),

        // One height per point of the footprint, cut a half at a time. Its recipe is in MeshRecipe.
        new("HeightField", PartingMeshSweep.HeightField),
    ];

    /// <summary>
    /// The height-field sweep's settings, as this run scores it. FABOLUS_HEIGHTFIELD_CELL,
    /// FABOLUS_HEIGHTFIELD_SLOPE and FABOLUS_HEIGHTFIELD_HOLD (0 or 1) override them for a scratch run; a
    /// recorded attempt changes them here.
    /// </summary>
    private static double HeightFieldCellMm => Setting("FABOLUS_HEIGHTFIELD_CELL", 1.0);

    private static double HeightFieldMaxSlopeDeg => Setting("FABOLUS_HEIGHTFIELD_SLOPE", 90.0);

    private static bool HeightFieldHoldLine => Setting("FABOLUS_HEIGHTFIELD_HOLD", 1.0) != 0.0;

    /// <summary>Negative for the loosest hold, which is the recipe's null.</summary>
    private static double? HeightFieldLineToleranceMm =>
        Setting("FABOLUS_HEIGHTFIELD_LINE_TOLERANCE", -1.0) is var tolerance && tolerance < 0.0 ? null : tolerance;

    /// <summary>
    /// Which axis the height field is built on: "fitted" for the line's own best-fit normal (the
    /// default), "field" for the one chosen for a height field, "loft" for the one chosen for the loft,
    /// "square" for the one chosen for a height field with ties broken toward square to the mould.
    /// FABOLUS_HEIGHTFIELD_AXIS overrides it for a scratch run.
    /// </summary>
    private static string HeightFieldAxis =>
        Environment.GetEnvironmentVariable("FABOLUS_HEIGHTFIELD_AXIS")?.Trim().ToLowerInvariant() is { Length: > 0 } named
            ? named
            : "fitted";

    private static double Setting(string name, double fallback) =>
        double.TryParse(Environment.GetEnvironmentVariable(name), System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out double value) ? value : fallback;

    private static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
    };

    private readonly IGeometryEngine _engine;
    private readonly PartingMeshFeature _sut;
    private readonly ITestOutputHelper _out;

    public PartingScorecard(GeometryEngineFixture fixture, ITestOutputHelper output)
    {
        _engine = fixture.Engine;
        _sut = new PartingMeshFeature(_engine);
        _out = output;
    }

    // The recipe PartingSplitViewModel fixes for new work. Mirrored rather than referenced because the
    // view model lives in the WPF assembly, which this project does not load.
    private static PartingLineParameters LineRecipe
    {
        get
        {
            // The view's fairing, unless FABOLUS_LINE_FAIRING asks for another: "off" for the line as
            // it was traced before fairing existed, or "length,wall share,off the surface,facet
            // allowance,longest step backwards closed" in mm, share, mm, mm, mm (any number of them,
            // in that order) - which is how one attempt is recorded at several settings of the bounds.
            var fairing = PartingLineFairingOptions.Default with { BackwardStepMm = 1.0 };
            string? asked = Environment.GetEnvironmentVariable("FABOLUS_LINE_FAIRING")?.Trim();
            if (!string.IsNullOrEmpty(asked))
            {
                if (asked.Equals("off", StringComparison.OrdinalIgnoreCase))
                {
                    fairing = null;
                }
                else
                {
                    var parts = asked.Split(',')
                        .Select(p => double.Parse(p.Trim(), System.Globalization.CultureInfo.InvariantCulture))
                        .ToArray();

                    if (parts.Length > 0) fairing = fairing with { LengthMm = parts[0] };
                    if (parts.Length > 1) fairing = fairing with { WallShare = parts[1] };
                    if (parts.Length > 2) fairing = fairing with { SurfaceToleranceMm = parts[2] };
                    if (parts.Length > 3) fairing = fairing with { FacetAllowanceMm = parts[3] };
                    if (parts.Length > 4) fairing = fairing with { BackwardStepMm = parts[4] };
                }
            }

            return new()
            {
                Source = PartingLineSource.ExtrusionBorder,
                PullDirection = Vector3.UnitY,
                Fairing = fairing,
            };
        }
    }

    private static PartingMeshParameters MeshRecipe(PartingMeshSweep sweep) => PartingMeshParameters.Default with
    {
        // The axis is chosen for the surface that is going to be built on it. The loft and the
        // marching sweep take the direction the line's footprint is simplest from. The height field
        // stays on the line's own best-fit normal: attempt a-04 put it on the axis chosen for it, and
        // on the one chosen for the loft, and it was steeper on both and further off the traced line.
        // So does the bisector, which fouled more on three bodies on the footprint's axis (c-02, c-03).
        AxisSource = sweep == PartingMeshSweep.SkinBisector || (sweep == PartingMeshSweep.HeightField && HeightFieldAxis == "fitted")
            ? PartingMeshAxisSource.PartingLine
            : PartingMeshAxisSource.LineFootprint,
        AxisFit = PartingAxisOptions.Default with
        {
            Objective = sweep == PartingMeshSweep.HeightField && HeightFieldAxis is "field" or "square"
                ? PartingAxisObjective.HeightField
                : PartingAxisObjective.Loft,

            // "square": of the directions the line looks as good from, the one most nearly square to
            // the direction the mould was carried up, so that the halves are pulled across the block
            // and not on the slant. Measured in attempt s-08 and not what the view asks.
            TieBreak = sweep == PartingMeshSweep.HeightField && HeightFieldAxis == "square"
                ? PartingAxisTieBreak.SquarestToMould
                : PartingAxisTieBreak.NearestFittedNormal,
        },
        Sweep = sweep,

        // A height field is cut a half at a time, each straight from a boolean against a solid built
        // from its own grid; every other sweep is cut by subtracting its cutter and taking the pieces.
        SplitMethod = sweep == PartingMeshSweep.HeightField
            ? PartingSplitMethod.ShiftedHalfSpaces
            : PartingSplitMethod.SeveredComponents,
        HeightFieldCellMm = HeightFieldCellMm,
        HeightFieldMaxSlopeDeg = HeightFieldMaxSlopeDeg,
        HeightFieldHoldLine = HeightFieldHoldLine,
        HeightFieldLineToleranceMm = HeightFieldLineToleranceMm,

        // The line as edges of the surface's own mesh, as the view has it. FABOLUS_HEIGHTFIELD_ON_LINE=0
        // scores the plain grid of round 1 for comparison.
        HeightFieldOnLine = Setting("FABOLUS_HEIGHTFIELD_ON_LINE", 1.0) != 0.0,

        // The surface run along the block the mould is, so that it meets the mould's outer faces
        // square, as the view has it. FABOLUS_HEIGHTFIELD_SQUARE=0 scores the surface that lies level
        // across the parting axis out to the edge of the grid.
        HeightFieldLeaveSquare = Setting("FABOLUS_HEIGHTFIELD_SQUARE", 1.0) != 0.0,

        // The slope the surface is asked to leave the line at, how far out it is eased, and the
        // length its rise is given back over, as the view has them. FABOLUS_HEIGHTFIELD_LAUNCH=0
        // scores the surface that leaves the line the way the membrane runs.
        HeightFieldLaunchDeg = Setting("FABOLUS_HEIGHTFIELD_LAUNCH", 45.0),
        HeightFieldLaunchReachMm = Setting("FABOLUS_HEIGHTFIELD_LAUNCH_REACH", 4.0),
        HeightFieldLaunchBackMm = Setting("FABOLUS_HEIGHTFIELD_LAUNCH_BACK", 6.0),
        Thickening = PartingMeshThickening.ExtrudeFacingFolds,
        // The centre is left at the mean, as the view leaves it: the other choice moves it on
        // larynx_large alone, which the loft does not part either way.
        Loft = new PartingLoftOptions { SealBleedRing = true },
        Depth = PartingMeshParameters.DefaultDepth,
        FlangeMaxSlopeDeg = 80.0,
        NormalFollowMm = 100.0,
        RawFlange = false,
        NormalSmoothingPasses = 5,
        Verification = PartingSplitVerification.Checked,
        Axis = Vector3.UnitY,
    };

    [DiagnosticTheory]
    [InlineData("chin.3mf")]
    [InlineData("ear.3mf")]
    [InlineData("eye.3mf")]
    [InlineData("larynx_large.3mf")]
    [InlineData("larynx_small.3mf")]
    [InlineData("nose.3mf")]
    [InlineData("scalp.3mf")]
    [InlineData("test bolus standard.3mf")]
    public void Score(string file)
    {
        string id = Path.GetFileNameWithoutExtension(file).Replace(' ', '_');
        string? directory = Environment.GetEnvironmentVariable("FABOLUS_SCORECARD_DIR");
        var card = new Dictionary<string, object?> { ["body"] = id };

        try
        {
            Run(file, id, directory, card);
        }
        catch (Exception e)
        {
            card["threw"] = $"{e.GetType().Name}: {e.Message}";
            _out.WriteLine(e.ToString());
        }
        finally
        {
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
                File.WriteAllText(Path.Combine(directory, id + ".json"), JsonSerializer.Serialize(card, Json));

                // Rebuilt after every body rather than once at the end: the rows of a theory finish
                // in no promised order, so whichever is last has to be the one that writes them all.
                PartingScorecardReport.WriteSummary(directory);
            }
        }
    }

    /// <summary>
    /// Lays the run in <c>FABOLUS_SCORECARD_DIR</c> against an earlier one in
    /// <c>FABOLUS_SCORECARD_BASELINE</c>, for every body and sweep at once. This is the table a change
    /// is accepted or rejected on: an improvement on the body being fixed counts for nothing if another
    /// got worse, and the only way to know is to look at all of them.
    /// </summary>
    [DiagnosticFact]
    public void CompareWithBaseline()
    {
        string? after = Environment.GetEnvironmentVariable("FABOLUS_SCORECARD_DIR");
        string? before = Environment.GetEnvironmentVariable("FABOLUS_SCORECARD_BASELINE");
        if (string.IsNullOrWhiteSpace(after) || string.IsNullOrWhiteSpace(before))
        {
            _out.WriteLine("Set FABOLUS_SCORECARD_DIR and FABOLUS_SCORECARD_BASELINE to two scorecard folders.");
            return;
        }

        string table = PartingScorecardReport.Compare(before, after);
        File.WriteAllText(Path.Combine(after, "scorecard-delta.md"), table);
        _out.WriteLine(table);
    }

    /// <summary>
    /// Which stage of the trace first comes out different when the body is turned rigidly, and where on
    /// the line the difference lands. The scorecard only says that it does; this says whether the wall
    /// measurement, the ridge, the crease offset or the treatment is where it starts.
    ///
    /// <para>
    /// The millionth of a degree is the control. A turn that small moves no vertex by more than a few
    /// nanometres, so a line that changes under it is not responding to orientation at all - it is
    /// resting on a tie that any rounding breaks.
    /// </para>
    /// </summary>
    [DiagnosticTheory]
    [InlineData("eye.3mf", 30.0)]
    [InlineData("eye.3mf", 0.000001)]
    [InlineData("larynx_small.3mf", 30.0)]
    [InlineData("larynx_small.3mf", 0.000001)]
    [InlineData("chin.3mf", 30.0)]
    [InlineData("ear.3mf", 30.0)]
    [InlineData("larynx_large.3mf", 30.0)]
    [InlineData("nose.3mf", 30.0)]
    public void WhereTurningTheBodyChangesTheLine(string file, double tilt)
    {
        var (mould, _) = Open(Asset(file));
        var body = _sut.GetBodyMesh(mould).Value;
        var turned = BodyMesh.Create(_engine.CreateMesh(
            [.. body.Mesh.Vertices.Select(p => RotateAboutX(p, tilt))], body.Mesh.Triangles, body.Mesh.Metadata).Value).Value;

        IReadOnlyList<Vector3> Back(IReadOnlyList<Vector3> points) => points.Select(p => RotateAboutX(p, -tilt)).ToList();

        _out.WriteLine($"=== {file}, turned {tilt} deg about X");

        double wallA = WallThickness.Measure(_engine, body.Mesh, WallThicknessOptions.Default).Value.Median;
        double wallB = WallThickness.Measure(_engine, turned.Mesh, WallThicknessOptions.Default).Value.Median;
        _out.WriteLine($"  wall median {wallA:F6} vs {wallB:F6} mm");

        var closedA = RidgeDetection.FindRidgeContours(body.Mesh, RidgeDetectionOptions.Default).Where(c => c.IsClosed).ToList();
        var closedB = RidgeDetection.FindRidgeContours(turned.Mesh, RidgeDetectionOptions.Default).Where(c => c.IsClosed).ToList();
        _out.WriteLine($"  closed contours {closedA.Count} vs {closedB.Count}");
        for (int i = 0; i < closedA.Count; i++)
        {
            var others = closedB.Select(c => Back(c.Points)).ToList();
            var d = Distances([closedA[i].Points], others).OrderBy(x => x).ToArray();
            _out.WriteLine($"    contour {i}: {closedA[i].Points.Count} pts, to the turned ridge median {d[d.Length / 2]:F4} max {d[^1]:F4} mm");
        }

        var rimsA = PartingStrategy.Rims(closedA, wallA);
        var rimsB = PartingStrategy.Rims(closedB, wallB);
        _out.WriteLine($"  rims [{string.Join(", ", rimsA.Select(r => r.Kind))}] vs [{string.Join(", ", rimsB.Select(r => r.Kind))}]");

        using var projectorA = new PartingTools(_engine).CreateSurfaceProjector(body.Mesh).Value;
        using var projectorB = new PartingTools(_engine).CreateSurfaceProjector(turned.Mesh).Value;
        var wallsA = rimsA.Where(r => r.Kind == PartingRimKind.Wall).ToList();
        var wallsB = rimsB.Where(r => r.Kind == PartingRimKind.Wall).ToList();
        for (int i = 0; i < Math.Min(wallsA.Count, wallsB.Count); i++)
        {
            var bandA = new PartingBand(closedA[wallsA[i].ContourIndices[0]], closedA[wallsA[i].ContourIndices[1]]);
            var bandB = new PartingBand(closedB[wallsB[i].ContourIndices[0]], closedB[wallsB[i].ContourIndices[1]]);

            foreach (int passes in new[] { 0, CreaseOffsetOptions.Default.SmoothingPasses })
            {
                var options = CreaseOffsetOptions.Default with { SmoothingPasses = passes };
                var offsetA = CreaseOffsetLine.Trace(body.Mesh, bandA, out var reportA, projectorA, options);
                var offsetB = CreaseOffsetLine.Trace(turned.Mesh, bandB, out var reportB, projectorB, options);
                if (offsetA is null || offsetB is null)
                {
                    _out.WriteLine($"    rim {i} crease offset ({passes} passes): {(offsetA is null ? "none" : "line")} vs {(offsetB is null ? "none" : "line")}");
                    continue;
                }

                var d = Distances([offsetA], [Back(offsetB)]).OrderBy(x => x).ToArray();
                _out.WriteLine(
                    $"    rim {i} crease offset ({passes} passes): {offsetA.Count} vs {offsetB.Count} pts, median {d[d.Length / 2]:F4} max {d[^1]:F4} mm; " +
                    $"base {reportA?.Base} vs {reportB?.Base}, dropped {reportA?.Dropped} vs {reportB?.Dropped}, " +
                    $"back on crease {reportA?.BackOnCrease} vs {reportB?.BackOnCrease}, short {reportA?.Short} vs {reportB?.Short}");
            }
        }

        var lineA = _sut.GeneratePartingLineFromBody(body, LineRecipe).Value;
        var lineB = _sut.GeneratePartingLineFromBody(turned, LineRecipe).Value;
        for (int l = 0; l < Math.Min(lineA.Loops.Count, lineB.Loops.Count); l++)
        {
            var loop = lineA.Loops[l];
            var other = lineB.Loops.Select(Back).ToList();
            var d = Distances([loop], other);
            int worst = d.IndexOf(d.Max());
            int moved = d.Count(x => x > 0.25);
            _out.WriteLine(
                $"  final line loop {l}: {loop.Count} vs {lineB.Loops[l].Count} pts, max {d[worst]:F3} mm at point {worst} " +
                $"({loop[worst].X:F1}, {loop[worst].Y:F1}, {loop[worst].Z:F1}); {moved} of {loop.Count} points moved more than 0.25 mm");
        }
    }

    private void Run(string file, string id, string? directory, Dictionary<string, object?> card)
    {
        string path = Asset(file);
        var (mould, record) = Open(path);
        (mould, record) = AtChosenWall(mould, record, card);
        var body = _sut.GetBodyMesh(mould).Value;
        var bodyIndex = _engine.Spatial.IndexFor(body.Mesh).Value;
        var mouldIndex = _engine.Spatial.IndexFor(mould.Mesh).Value;

        // ------------------------------------------------------------ what the body is said to need
        double wall = WallThickness.Measure(_engine, body.Mesh, WallThicknessOptions.Default).Value.Median;
        var closed = RidgeDetection.FindRidgeContours(body.Mesh, RidgeDetectionOptions.Default)
            .Where(c => c.IsClosed).ToList();
        var rims = PartingStrategy.Rims(closed, wall);
        var bands = rims.Where(r => r.Kind == PartingRimKind.Wall)
            .Select(r => new PartingBand(closed[r.ContourIndices[0]], closed[r.ContourIndices[1]]))
            .ToList();
        var strategy = PartingStrategy.Evaluate(body.Mesh, wallThickness: wall);

        card["strategy"] = new Dictionary<string, object?>
        {
            ["shape"] = strategy.Shape.ToString(),
            ["genus"] = strategy.Genus,
            ["cutsNeeded"] = strategy.CutsNeeded,
            ["rims"] = rims.Select(r => r.Kind.ToString()).ToArray(),
            ["surfacePiecesWhenWalled"] = strategy.Combined.SubstantialPieces,
            ["recommended"] = strategy.Recommended?.ToString(),
            ["wallMm"] = R(wall),
        };
        _out.WriteLine(
            $"=== {id}: {strategy.Shape}, genus {strategy.Genus}, cuts needed {strategy.CutsNeeded}, " +
            $"rims [{string.Join(", ", rims.Select(r => r.Kind))}], wall {wall:F2} mm");

        // ------------------------------------------------------------ the line
        var clock = Stopwatch.StartNew();
        var traced = _sut.GeneratePartingLineFromBody(body, LineRecipe);
        long traceMs = clock.ElapsedMilliseconds;
        if (traced.IsFailure)
        {
            card["line"] = new Dictionary<string, object?> { ["error"] = traced.Error.Description };
            _out.WriteLine($"  line: FAILED - {traced.Error.Description}");
            return;
        }

        var line = traced.Value;
        var axisResolved = PartingMeshFeature.ResolveAxis(line, MeshRecipe(PartingMeshSweep.MouldLoft));
        if (axisResolved.IsFailure)
        {
            card["line"] = new Dictionary<string, object?> { ["error"] = axisResolved.Error.Description };
            _out.WriteLine($"  axis: FAILED - {axisResolved.Error.Description}");
            return;
        }

        var axis = axisResolved.Value.Axis.Normalize();
        var (u, v) = Frame(axis);

        // The axis the recipe used to resolve to: the line's own best-fit normal. Kept beside the one
        // in force so a run says how far the axis was moved and what the line looked like before.
        var fittedAxis = PartingAxisFit.FittedNormal(line.Loops[0]);
        var alongFitted = PartingAxisFit.Score(line, fittedAxis);
        var alongAxis = PartingAxisFit.Score(line, axis);

        var loops = new List<Dictionary<string, object?>>();
        var turnings = new List<double[]>();
        var biases = new List<double[]?>();
        for (int i = 0; i < line.Loops.Count; i++)
        {
            var (metrics, turning, bias) = LineMetrics(line.Loops[i], axis, u, v, bands, bodyIndex, wall);
            loops.Add(metrics);
            turnings.Add(turning);
            biases.Add(bias);
            _out.WriteLine($"  line loop {i}: " + string.Join(", ", metrics.Select(kv => $"{kv.Key}={kv.Value}")));
        }

        var consistency = Consistency(path, mould, record, body, line);
        _out.WriteLine("  line consistency, max mm: " + string.Join(", ", consistency.Select(kv =>
            $"{kv.Key}={(kv.Value is Dictionary<string, object?> retrace ? Get(retrace, retrace.ContainsKey("error") ? "error" : "maxMm") : kv.Value)}")));

        card["line"] = new Dictionary<string, object?>
        {
            ["traceMs"] = traceMs,
            ["loops"] = line.Loops.Count,
            ["wallRims"] = bands.Count,
            ["rims"] = rims.Count,
            ["axis"] = new[] { R(axis.X), R(axis.Y), R(axis.Z) },
            ["fittedAxis"] = new[] { R(fittedAxis.X), R(fittedAxis.Y), R(fittedAxis.Z) },
            ["axisOffFittedDeg"] = R1(alongAxis.TiltDeg),
            ["steepLengthMm"] = R1(alongAxis.SteepLengthMm),
            ["alongFittedAxis"] = new Dictionary<string, object?>
            {
                ["footprintCrossings"] = alongFitted.FootprintCrossings,
                ["backwardSteps"] = alongFitted.BackSteps,
                ["backwardDeg"] = R(alongFitted.BackwardDeg),
                ["steepLengthMm"] = R1(alongFitted.SteepLengthMm),
                ["steepestClimbDeg"] = R1(alongFitted.SteepestClimbDeg),
            },
            ["perLoop"] = loops,
            ["consistency"] = consistency,
        };

        if (!string.IsNullOrWhiteSpace(directory))
        {
            DrawLine(Path.Combine(directory, id + "-line.png"), id, body.Mesh, line, bands, axis, turnings, biases);
            DrawAxis(Path.Combine(directory, id + "-axis.png"), id, body.Mesh, line, axis);
        }

        // ------------------------------------------------------------ is the line any good, and the mould
        card["quality"] = QualityOfBody(mould, line, bodyIndex);

        // ------------------------------------------------------------ each sweep
        var sweeps = new Dictionary<string, object?>();
        var tiles = new List<Tile>();
        // One sweep by name, or several separated by commas; unset, all of them.
        string[] onlySweeps = (Environment.GetEnvironmentVariable("FABOLUS_SCORECARD_SWEEP") ?? "")
            .Split([',', ';'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        foreach (var sweep in Variants)
        {
            if (onlySweeps.Length > 0 && !onlySweeps.Any(name => sweep.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                continue;

            var result = new Dictionary<string, object?>();
            sweeps[sweep.Name] = result;
            try
            {
                ScoreSweep(sweep, mould, body, line, bands, bodyIndex, mouldIndex, result, tiles, directory, id);
            }
            catch (Exception e)
            {
                result["threw"] = $"{e.GetType().Name}: {e.Message}";
                _out.WriteLine($"  {sweep.Name}: threw {e}");
            }
        }

        card["sweeps"] = sweeps;

        // ------------------------------------------------------------ what the body costs any split
        card["bodyUndercut"] = LeastUndercut(body.Mesh, axis);

        if (!string.IsNullOrWhiteSpace(directory) && tiles.Count > 0)
        {
            ContactSheet.Save(Path.Combine(directory, id + "-flange.png"), tiles, 6, TileSize, Options.Background,
                $"{id}: flange per sweep, app recipe (only the part inside the mould is coloured)",
                [("flat", Flat), ("45 deg", Warm), ("past 45 deg", Steep), ("against the axis / doubled over / fouling", Fold),
                 ("inside the body (seal strip)", SealStrip), ("parting line", LineColour),
                 ("where a height field really parts the body", Realised)]);
        }

        if (!string.IsNullOrWhiteSpace(directory)) SaveHalves(directory, id);
    }

    // ==================================================================== the line

    /// <summary>
    /// Everything asked of one loop of the line: how smooth it is, how much it climbs, where it sits in
    /// its rim wall, and whether it doubles back seen along the axis.
    /// </summary>
    private static (Dictionary<string, object?> Metrics, double[] Turning, double[]? Bias) LineMetrics(
        IReadOnlyList<Vector3> loop, Vector3 axis, Vector3 u, Vector3 v,
        IReadOnlyList<PartingBand> bands, global::GeometryEngine.Core.Geometry.ISpatialIndex bodyIndex, double wall)
    {
        int n = loop.Count;
        var metrics = new Dictionary<string, object?>();

        var spacing = new double[n];
        for (int i = 0; i < n; i++) spacing[i] = loop[i].DistanceTo(loop[(i + 1) % n]);
        metrics["points"] = n;
        metrics["perimeterMm"] = R(spacing.Sum());
        metrics["spacingMedianMm"] = R(Median(spacing));

        // Turning at each point: the angle between the step in and the step out. Zero is straight on.
        var turning = new double[n];
        double steepest = 0.0;
        for (int i = 0; i < n; i++)
        {
            var a = loop[i] - loop[(i - 1 + n) % n];
            var b = loop[(i + 1) % n] - loop[i];
            turning[i] = a.Length < 1e-9 || b.Length < 1e-9 ? 0.0 : Angle(a, b);
            if (b.Length > 1e-9)
                steepest = Math.Max(steepest, Math.Asin(Math.Min(1.0, Math.Abs(b.Normalize().Dot(axis)))) * 180.0 / Math.PI);
        }

        metrics["turnMaxDeg"] = R(turning.Max());
        metrics["turnRmsDeg"] = R(Math.Sqrt(turning.Sum(t => t * t) / n));

        // The same turn with the body's own bending taken out. The line is held on the surface, so on
        // a coarsely faceted body it turns at every face edge it crosses however straight it runs
        // across the wall - that is the mesh, not the line. Measured in the tangent plane at each
        // point, what is left is the line steering left and right within the surface.
        var within = new double[n];
        for (int i = 0; i < n; i++)
        {
            var hit = bodyIndex.ClosestPoint(loop[i]);
            if (!hit.HasValue || hit.Value.Normal.Length < 1e-9) continue;

            var normal = hit.Value.Normal.Normalize();
            var a = Flatten(loop[i] - loop[(i - 1 + n) % n], normal);
            var b = Flatten(loop[(i + 1) % n] - loop[i], normal);
            within[i] = a.Length < 1e-9 || b.Length < 1e-9 ? 0.0 : Angle(a, b);
        }

        metrics["steerMaxDeg"] = R(within.Max());
        metrics["steerRmsDeg"] = R(Math.Sqrt(within.Sum(t => t * t) / n));

        var heights = loop.Select(p => p.Dot(axis)).ToArray();
        metrics["heightRangeMm"] = R(heights.Max() - heights.Min());
        metrics["steepestClimbDeg"] = R(steepest);

        // How much of the loop climbs past the print limit, as length. The steepest climb is one
        // segment; this is how far the mating face beside the line is held past the limit by it.
        double steepLength = 0.0;
        for (int i = 0; i < n; i++)
        {
            var step = loop[(i + 1) % n] - loop[i];
            if (step.Length > 1e-9 && Math.Asin(Math.Min(1.0, Math.Abs(step.Normalize().Dot(axis)))) * 180.0 / Math.PI > SteepDeg)
                steepLength += step.Length;
        }

        metrics["steepLengthMm"] = R1(steepLength);

        metrics["offSurfaceMaxMm"] = R(loop.Max(p =>
        {
            var hit = bodyIndex.ClosestPoint(p);
            return hit.HasValue ? hit.Value.Distance : double.NaN;
        }));

        // Where it sits across its wall: 0.5 is the middle, 0 and 1 the two creases.
        double[]? bias = null;
        if (bands.Count > 0)
        {
            var band = bands.OrderBy(b => loop.Where((_, i) => i % Math.Max(n / 16, 1) == 0)
                .Average(p => Math.Min(PartingBand.Closest(p, b.First).Distance, PartingBand.Closest(p, b.Second).Distance)))
                .First();

            bias = new double[n];
            var toNearer = new double[n];
            for (int i = 0; i < n; i++)
            {
                double dA = PartingBand.Closest(loop[i], band.First).Distance;
                double dB = PartingBand.Closest(loop[i], band.Second).Distance;
                bias[i] = dA + dB < 1e-9 ? 0.5 : dA / (dA + dB);
                toNearer[i] = Math.Min(dA, dB);
            }

            var off = bias.Select(b => Math.Abs(b - 0.5)).ToArray();
            metrics["offCentreMedian"] = R(Median(off));
            metrics["offCentreMax"] = R(off.Max());
            metrics["pctBeyondQuarter"] = R(100.0 * off.Count(o => o > 0.25) / n);
            metrics["creaseToLineOverWall"] = R(toNearer.Average() / wall);
            metrics["bandSpanMm"] = R(band.Span);
        }

        // Doubling back, seen along the axis: bearings about the centroid that go backwards, and the
        // footprint crossing itself.
        metrics["turnsAboutAxis"] = R(Turning(loop, u, v) / Math.Tau);
        metrics["backwardSteps"] = BackwardSteps(loop, u, v);
        metrics["footprintCrossings"] = FootprintCrossings(loop, u, v);

        return (metrics, turning, bias);
    }

    /// <summary>
    /// The same body's line traced again five ways - straight after, from a second opening of the file,
    /// from a copy saved and reopened, and with the body turned rigidly - each as how far it lands from
    /// the first once turned back.
    /// </summary>
    private Dictionary<string, object?> Consistency(
        string path, MouldMesh mould, MeshRecord record, BodyMesh body, PartingLine line)
    {
        var result = new Dictionary<string, object?>();

        result["runTwice"] = Describe(_sut.GeneratePartingLineFromBody(body, LineRecipe), line, p => p);

        var (reopened, _) = Open(path);
        result["openedAgain"] = Describe(
            _sut.GeneratePartingLineFromBody(_sut.GetBodyMesh(reopened).Value, LineRecipe), line, p => p);

        var temp = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()));
        try
        {
            string saved = Path.Combine(temp.FullName, "scorecard.3mf");
            var exported = new ExportMesh(_engine).Execute(mould.Mesh, record, saved);
            if (exported.IsFailure)
            {
                result["savedAndReopened"] = "export failed: " + exported.Error.Description;
            }
            else
            {
                var (again, _) = Open(saved);
                result["savedAndReopened"] = Describe(
                    _sut.GeneratePartingLineFromBody(_sut.GetBodyMesh(again).Value, LineRecipe), line, p => p);
            }
        }
        finally
        {
            temp.Delete(recursive: true);
        }

        foreach (double tilt in TiltsDeg)
        {
            var turned = _engine.CreateMesh(
                [.. body.Mesh.Vertices.Select(p => RotateAboutX(p, tilt))], body.Mesh.Triangles, body.Mesh.Metadata).Value;
            result[$"rotated{tilt:F0}"] = Describe(
                _sut.GeneratePartingLineFromBody(BodyMesh.Create(turned).Value, LineRecipe), line,
                p => RotateAboutX(p, -tilt));
        }

        return result;
    }

    private static Dictionary<string, object?> Describe(
        BasicResults.Result<PartingLine> traced, PartingLine reference, Func<Vector3, Vector3> back)
    {
        if (traced.IsFailure) return new Dictionary<string, object?> { ["error"] = traced.Error.Description };

        var loops = traced.Value.Loops.Select(l => (IReadOnlyList<Vector3>)l.Select(back).ToList()).ToList();
        var forward = Distances(loops, reference.Loops);
        var reverse = Distances(reference.Loops, loops);
        var all = forward.Concat(reverse).OrderBy(d => d).ToArray();

        return new Dictionary<string, object?>
        {
            ["medianMm"] = R(all[all.Length / 2]),
            ["maxMm"] = R(all[^1]),
            ["sameLoops"] = loops.Count == reference.Loops.Count,
        };
    }

    /// <summary>From every point of one line to the nearest point of the other, measured to its
    /// segments rather than its samples so two samplings of one curve read as zero.</summary>
    private static List<double> Distances(
        IReadOnlyList<IReadOnlyList<Vector3>> from, IReadOnlyList<IReadOnlyList<Vector3>> to)
    {
        var result = new List<double>();
        foreach (var loop in from)
            foreach (var p in loop)
            {
                double best = double.MaxValue;
                foreach (var other in to)
                    for (int i = 0; i < other.Count; i++)
                        best = Math.Min(best, SegmentDistance(p, other[i], other[(i + 1) % other.Count]));
                result.Add(best);
            }
        return result;
    }

    // ==================================================================== one sweep

    private void ScoreSweep(
        Variant variant, MouldMesh mould, BodyMesh body, PartingLine line, IReadOnlyList<PartingBand> bands,
        global::GeometryEngine.Core.Geometry.ISpatialIndex bodyIndex,
        global::GeometryEngine.Core.Geometry.ISpatialIndex mouldIndex,
        Dictionary<string, object?> result, List<Tile> tiles, string? directory, string id)
    {
        string sweep = variant.Name;
        bool sideSolid = variant.Recipe.SplitMethod == PartingSplitMethod.SideSolid;
        bool heightField = variant.Sweep == PartingMeshSweep.HeightField;
        var resolved = PartingMeshFeature.ResolveAxis(line, variant.Recipe).Value;
        var axis = resolved.Axis.Normalize();
        var (u, v) = Frame(axis);

        var clock = Stopwatch.StartNew();
        var contour = _sut.GenerateOuterContour(mould, resolved);
        BasicResults.Result<IMesh> built;
        if (contour.IsFailure)
        {
            built = contour.Error;
        }
        else
        {
            built = _sut.GenerateFlangeSurface(line, contour.Value, resolved, body);
        }

        result["surfaceMs"] = clock.ElapsedMilliseconds;

        if (built.IsFailure)
        {
            result["outcome"] = "flange failed: " + built.Error.Description;
            _out.WriteLine($"  {sweep}: flange FAILED - {built.Error.Description}");
            return;
        }

        var surface = built.Value;
        var flange = new Flange(surface, axis, bodyIndex, mouldIndex);
        var linePoints = line.Loops.SelectMany(l => l).ToArray();
        var lineTangents = line.Loops.SelectMany(l => Enumerable.Range(0, l.Count)
            .Select(i => l[(i + 1) % l.Count] - l[(i - 1 + l.Count) % l.Count])).ToArray();

        // ---------------------------------------------------------------- flatness
        var whole = Enumerable.Range(0, flange.Faces).Where(f => flange.Area[f] > 0).ToList();
        var mating = whole.Where(f => flange.Mating[f]).ToList();
        result["slopeWhole"] = Slopes(flange, whole);
        result["slopeMating"] = Slopes(flange, mating);

        // ---------------------------------------------------------------- single-valued
        // Measured by the same code the production check runs, so the number in this table is the
        // number a split is warned on and the two cannot come to disagree.
        int surfaceCrossings = _engine.Evaluators.CountSelfIntersections(surface).Value;
        var separability = PartingSeparability.OfFlange(_engine, surface, body.Mesh, mould.Mesh, axis).Value;
        var inMould = whole.Where(f => flange.InMould[f]).ToList();

        result["singleValued"] = new Dictionary<string, object?>
        {
            ["surfaceSelfIntersections"] = surfaceCrossings,
            ["matingAreaMm2"] = R(separability.MatingAreaMm2),
            ["againstAxisMm2"] = R(separability.TurnedOverMm2),
            ["doubledOverMm2"] = R(separability.DoubledOverMm2),
            ["passes"] = separability.IsSingleValued,
        };

        // ---------------------------------------------------------------- smoothness
        result["dihedral"] = Dihedrals(flange, mating, linePoints, lineTangents, axis);

        // ---------------------------------------------------------------- steep regions and why
        result["steep"] = SteepRegions(flange, inMould, linePoints, lineTangents, axis);

        // ---------------------------------------------------------------- seal
        // A height field has no inner edge to inspect: it carries on through the body to the far side.
        // A bridge across the parting, which is what a breached seal leaves, is a mould that did not
        // come apart, and the piece count below catches that.
        if (heightField)
        {
            result["seal"] = new Dictionary<string, object?>
            {
                ["rimPoints"] = 0, ["breached"] = 0, ["worstOutsideMm"] = 0.0, ["applies"] = false,
            };
        }
        else
        {
            var seal = _sut.InspectFlangeSeal(surface, body, line, resolved);
            result["seal"] = seal.IsFailure
                ? "unknown: " + seal.Error.Description
                : (object)new Dictionary<string, object?>
                {
                    ["rimPoints"] = seal.Value.Count,
                    ["breached"] = seal.Value.Count(p => !p.IsSealed),
                    ["worstOutsideMm"] = R(seal.Value.Count == 0 ? 0.0 : Math.Max(0.0, seal.Value.Max(p => p.SignedDistance))),
                    // The inspection finds the rim by the line's footprint, and the bisector has no rim of
                    // that kind - see PartingSplitViewModel, which does not show it for that sweep either.
                    ["applies"] = variant.Sweep != PartingMeshSweep.SkinBisector,
                };
        }

        // ---------------------------------------------------------------- where it really parts
        // Only a height field can part the body anywhere but on the line it was given: every other
        // flange starts at the line. So this is asked of that sweep alone.
        IReadOnlyList<(Vector3 P, Vector3 Q)> realised = [];
        if (heightField)
        {
            var grid = HeightFieldParting.Read(surface, axis).Value;
            realised = HeightFieldParting.RealisedLine(grid, body.Mesh);
            result["realisedLine"] = RealisedLine(realised, line, bands);
            result["recipe"] = new Dictionary<string, object?>
            {
                ["cellMm"] = R(grid.Cell), ["maxSlopeDeg"] = resolved.HeightFieldMaxSlopeDeg,
                ["holdLine"] = resolved.HeightFieldHoldLine,
                ["lineToleranceMm"] = resolved.HeightFieldLineToleranceMm,
                ["grid"] = new[] { grid.Nu, grid.Nv },
            };

            // The axis this sweep was built on, which need not be the one the line table was scored
            // against, and what the line looks like along it: what no height field through the line on
            // this axis can do better than.
            var along = PartingAxisFit.Score(line, axis);
            result["axis"] = new Dictionary<string, object?>
            {
                ["direction"] = new[] { R(axis.X), R(axis.Y), R(axis.Z) },
                ["chosenFor"] = HeightFieldAxis switch { "field" => "a height field", "loft" => "the loft", "square" => "a height field, square to the mould", _ => "the line's plane" },
                ["offFittedDeg"] = R1(along.TiltDeg),
                ["footprintCrossings"] = along.FootprintCrossings,
                ["footprintOverlaps"] = along.FootprintOverlaps,
                ["steepLengthMm"] = R1(along.SteepLengthMm),
                ["steepestClimbDeg"] = R1(along.SteepestClimbDeg),
                ["heightRangeMm"] = R1(along.HeightRangeMm),
                ["leastUndercut"] = LeastUndercut(body.Mesh, axis),
            };
        }

        // ---------------------------------------------------------------- cutter
        clock.Restart();
        // For a split by the two sides of a solid, that solid is what stands where the cutter does: it
        // is the tool the booleans are given, and the refusals are asked of it.
        var cutterResult = sideSolid
            ? _sut.GenerateSideSolid(mould, body, line, resolved)
            : _sut.ExtrudeFlange(surface, resolved);
        if (cutterResult.IsFailure)
        {
            result["outcome"] = "cutter failed: " + cutterResult.Error.Description;
            return;
        }

        var cutter = cutterResult.Value;
        var cutterTopology = _engine.Evaluators.ValidateTopology(cutter).Value;
        int cutterCrossings = _engine.Evaluators.CountSelfIntersections(cutter).Value;
        result["cutter"] = new Dictionary<string, object?>
        {
            ["watertight"] = cutterTopology.IsWatertight,
            ["manifold"] = cutterTopology.IsManifold,
            ["boundaryEdges"] = cutterTopology.BoundaryEdgeCount,
            ["nonManifoldEdges"] = cutterTopology.NonManifoldEdgeCount,
            ["selfIntersections"] = cutterCrossings,
            ["triangles"] = cutter.TriangleCount,
        };

        // ---------------------------------------------------------------- the cut, as the app commits it
        IReadOnlyList<IMesh> components;
        if (heightField)
        {
            // Each half straight from a boolean against its own tool. The cutter above is the kerf
            // between the two tools' faces, so the volume and unchanged-surface gates below read the
            // same for this cut as for one made by subtracting.
            var halves = _sut.SplitMouldByHalfSpaces(mould, surface, resolved);
            if (halves.IsFailure)
            {
                result["outcome"] = "half-space cut failed: " + halves.Error.Description;
                return;
            }

            components =
            [
                .. _engine.Evaluators.SeparateComponents(halves.Value.Positive).Value,
                .. _engine.Evaluators.SeparateComponents(halves.Value.Negative).Value,
            ];
        }
        else
        {
            var first = _engine.Booleans.Subtract(mould.Mesh, cutter);
            if (first.IsFailure)
            {
                result["outcome"] = "subtract failed: " + first.Error.Description;
                return;
            }

            components = _engine.Evaluators.SeparateComponents(first.Value).Value;
        }

        double mouldVolume = PartingPieces.Volume(mould.Mesh);
        double kerfVolume;
        if (sideSolid)
        {
            // The other half is the part of the mould inside the solid, and nothing is removed.
            var inside = _engine.Booleans.Intersect(mould.Mesh, cutter);
            if (inside.IsFailure)
            {
                result["outcome"] = "intersect failed: " + inside.Error.Description;
                return;
            }

            components = [.. components, .. _engine.Evaluators.SeparateComponents(inside.Value).Value];
            kerfVolume = 0.0;
        }
        else
        {
            var kerf = _engine.Booleans.Intersect(mould.Mesh, cutter);
            kerfVolume = kerf.IsSuccess ? PartingPieces.Volume(kerf.Value) : double.NaN;
        }

        int specksFirst = components.Count(PartingPieces.IsSpeck);
        int firstComponents = components.Count;
        double firstSum = components.Sum(PartingPieces.Volume);

        // CutMould's own correction, run only where it would run: specks beside two real pieces.
        int specksFinal = specksFirst;
        if (!heightField && !sideSolid && specksFirst > 0 && PartingPieces.Substantial(components).Count >= 2)
        {
            var cleared = _sut.CutClear(mould, surface, body, resolved);
            if (cleared.IsSuccess)
            {
                components = cleared.Value.Components;
                specksFinal = components.Count(PartingPieces.IsSpeck);
            }
        }
        else if (heightField && specksFirst > 0 && PartingPieces.Substantial(components).Count >= 2)
        {
            // The checked height-field route's own correction: the surface moved past each speck and
            // the mould cut again, as SplitHeightFieldVerified does it.
            var cleared = _sut.CutClearHeightField(mould, surface, resolved);
            if (cleared.IsSuccess)
            {
                components = cleared.Value.Components;
                specksFinal = components.Count(PartingPieces.IsSpeck);
            }
        }

        var pieces = PartingPieces.Substantial(components);
        result["cutMs"] = clock.ElapsedMilliseconds;

        var pieceTopology = pieces.Select(p => _engine.Evaluators.ValidateTopology(p).Value).ToList();
        result["pieces"] = new Dictionary<string, object?>
        {
            ["componentsFirstCut"] = firstComponents,
            ["specksFirstCut"] = specksFirst,
            ["specksAfterClearing"] = specksFinal,
            ["substantial"] = pieces.Count,
            ["sharesPct"] = pieces.Select(p => R(100.0 * PartingPieces.Volume(p) / mouldVolume)).ToArray(),
            ["watertight"] = pieceTopology.Select(t => t.IsWatertight).ToArray(),
            ["manifold"] = pieceTopology.Select(t => t.IsManifold).ToArray(),
            ["selfIntersections"] = pieces.Select(p => _engine.Evaluators.CountSelfIntersections(p).Value).ToArray(),
            // What each of the app's two routes does with this cut. Apply goes through CutMould, which
            // refuses fewer than two pieces; Next goes through SplitMould, which does not look.
            ["applyPath"] = pieces.Count >= 2 ? "returns" : "fails: SplitProducedSinglePiece",
            ["previewPath"] = firstComponents == 1
                ? "returns the uncut mould as both halves"
                : specksFirst > 0 ? "returns, specks kept in the second half" : "returns",
            // The specks themselves, so that whoever has to be rid of one can find it.
            ["specks"] = components.Where(PartingPieces.IsSpeck).Select(speck =>
            {
                var (min, max) = BoundsOf(speck);
                return new Dictionary<string, object?>
                {
                    ["volumeMm3"] = R(PartingPieces.Volume(speck)),
                    ["meanThicknessMm"] = R(PartingPieces.MeanThickness(speck)),
                    ["triangles"] = speck.Triangles.Length / 3,
                    ["boundsMin"] = new[] { R(min.X), R(min.Y), R(min.Z) },
                    ["boundsMax"] = new[] { R(max.X), R(max.Y), R(max.Z) },
                };
            }).ToList(),
        };

        result["volume"] = new Dictionary<string, object?>
        {
            ["mouldMm3"] = R(mouldVolume),
            ["kerfMm3"] = R(kerfVolume),
            ["piecesMm3"] = R(firstSum),
            ["errorMm3"] = R(mouldVolume - kerfVolume - firstSum),
            ["errorPpm"] = R(1e6 * (mouldVolume - kerfVolume - firstSum) / mouldVolume),
        };

        // ---------------------------------------------------------------- cavity left alone
        result["unchanged"] = Unchanged(mould.Mesh, cutter, components, bodyIndex, mouldIndex);

        // ---------------------------------------------------------------- pull apart
        IMesh? rest = null, overlap = null;
        double pulledAlong = 1.0;
        if (pieces.Count >= 2)
        {
            var pulled = PartingSeparability.OfHalves(_engine, pieces, axis);
            if (pulled.IsSuccess)
            {
                rest = pieces.Count == 2 ? pieces[1] : Join(pieces.Skip(1).ToList());
                overlap = pulled.Value.Overlap;
                pulledAlong = pulled.Value.Along;
            }

            result["pullApart"] = pulled.IsFailure
                ? new Dictionary<string, object?> { ["passes"] = false, ["reason"] = pulled.Error.Description }
                : new Dictionary<string, object?>
                {
                    ["direction"] = pulled.Value.Along > 0 ? "+axis" : "-axis",
                    ["worstMm3"] = R(pulled.Value.WorstOverlapMm3),
                    ["atMm"] = pulled.Value.AtMm,
                    ["passes"] = pulled.Value.Parts,
                };
        }
        else
        {
            result["pullApart"] = new Dictionary<string, object?> { ["passes"] = false, ["reason"] = "fewer than two pieces" };
        }

        // ---------------------------------------------------------------- what each half is left holding
        result["cavityUndercut"] = CavityUndercut(body.Mesh, pieces, axis);

        // ---------------------------------------------------------------- any other way out
        // The axis is fitted to the line, and nothing says it is the best direction to part along. If
        // every mating face can be seen from some other direction, the flange is sound and the axis is
        // what wants changing; if none can, the surface itself hooks.
        result["bestPull"] = BestPull(flange, mating, axis);

        // ---------------------------------------------------------------- is it any good
        // Asked of the finished halves, and only for the parting meshes the app would really use.
        if (QualityOfSweep(sweep, pieces, line, axis, bodyIndex, mouldIndex, !string.IsNullOrWhiteSpace(directory)) is { } quality)
            result["quality"] = quality;

        // ---------------------------------------------------------------- what Apply really returns
        // Everything above follows the stages the view shows. This is the one call Apply Split makes,
        // from the recipe alone, so what it says is what a user is handed.
        var applied = _sut.CutMouldReporting(mould, LineRecipe, variant.Recipe);
        result["applied"] = applied.IsFailure
            ? new Dictionary<string, object?>
            {
                ["succeeded"] = false,
                ["code"] = applied.Error.Code,
                ["error"] = applied.Error.Description,
            }
            : new Dictionary<string, object?>
            {
                ["succeeded"] = true,
                ["checked"] = applied.Value.Report.WasChecked,
                ["warnings"] = applied.Value.Report.Warnings.Select(w => w.Code).ToArray(),
                ["componentSharesPct"] = _engine.Evaluators.SeparateComponents(applied.Value.Mesh).Value
                    .Select(c => R(100.0 * PartingPieces.Volume(c) / mouldVolume))
                    .OrderByDescending(share => share).ToArray(),
            };

        var sv = (Dictionary<string, object?>)result["singleValued"]!;
        var pa = (Dictionary<string, object?>)result["pullApart"]!;
        var sm = (Dictionary<string, object?>)result["slopeMating"]!;
        _out.WriteLine(
            $"  {sweep,-13} slope mating med {Get(sm, "medianDeg")} p90 {Get(sm, "p90Deg")} max {Get(sm, "maxDeg")} past45 {Get(sm, "pctPast45")}% | " +
            $"against {sv["againstAxisMm2"]} mm2 doubled {sv["doubledOverMm2"]} mm2 | cutter x{cutterCrossings} | " +
            $"pieces {pieces.Count} specks {specksFirst}->{specksFinal} | pull {(pa.TryGetValue("worstMm3", out var w) ? w : pa["reason"])}");

        if (string.IsNullOrWhiteSpace(directory)) return;

        Rgb Colour(int f) =>
            flange.Area[f] <= 0 || !flange.InMould[f] ? Dim
            : flange.InBody[f] ? SealStrip
            : separability.Suspect[f] ? Fold
            : Ramp(flange.Slope[f]);

        string note = $"{Get(sm, "medianDeg")}/{Get(sm, "p90Deg")}/{Get(sm, "maxDeg")} deg";
        foreach (var view in new[] { new View("down the axis", -axis), new View("up the axis", axis), Views.OrbitA, new View("side", u) })
        {
            var camera = Camera.Fit(mould.Mesh, view, TileSize, TileSize);
            var raster = MeshRasterizer.Render(surface, camera, TileSize, TileSize, Options, Colour);
            foreach (var loop in line.Loops) MeshRasterizer.DrawPolyline(raster, camera, loop, true, LineColour, Options);
            foreach (var (p, q) in realised) MeshRasterizer.DrawPolyline(raster, camera, [p, q], false, Realised, Options);
            tiles.Add(new Tile($"{sweep}: {view.Name}", raster, note));
            note = "";
        }

        if (pieces.Count > 0)
        {
            var exploded = Explode(pieces, axis, 25.0);
            var camera = Camera.Fit(exploded.Mesh, Views.OrbitA, TileSize, TileSize);
            tiles.Add(new Tile($"{sweep}: cut",
                MeshRasterizer.Render(exploded.Mesh, camera, TileSize, TileSize, Options,
                    face => MeshRasterizer.ContourColour(exploded.PieceOf[face] + 1)),
                $"{pieces.Count} piece(s), specks {specksFinal}"));
        }
        else
        {
            tiles.Add(new Tile($"{sweep}: cut", new Raster(TileSize, TileSize, Options.Background), "no pieces"));
        }

        // Where the halves foul each other when pulled: the piece left behind, seen from the side the
        // other one leaves by, with the worst overlap found drawn over it.
        if (rest is not null)
        {
            var from = new View("from the pulled side", axis * -pulledAlong);
            var camera = Camera.Fit(mould.Mesh, from, TileSize, TileSize);
            var raster = MeshRasterizer.Render(rest, camera, TileSize, TileSize, Options);
            if (overlap is not null)
            {
                var fouling = Options with { OccludedAlpha = 0.85 };
                var triangles = overlap.Triangles;
                var vertices = overlap.Vertices;
                for (int t = 0; t + 2 < triangles.Length; t += 3)
                    MeshRasterizer.DrawPolyline(raster, camera,
                        [vertices[triangles[t]], vertices[triangles[t + 1]], vertices[triangles[t + 2]]], true, Fold, fouling);
            }

            foreach (var loop in line.Loops) MeshRasterizer.DrawPolyline(raster, camera, loop, true, LineColour, Options);
            tiles.Add(new Tile($"{sweep}: fouling when pulled", raster, $"worst {Get(pa, "worstMm3")} mm3"));
        }
        else
        {
            tiles.Add(new Tile($"{sweep}: fouling when pulled", new Raster(TileSize, TileSize, Options.Background), "not pulled"));
        }

        // A sweep that fails either separability gate gets a sheet of its own, large enough to see
        // where: the flange with its turned-over faces marked, and the piece left behind with the
        // overlap on it, each from the pulled side and from an orbit.
        if (sv["passes"] is true && pa["passes"] is true) return;

        const int large = 760;
        var close = new List<Tile>();
        foreach (var view in new[] { new View("from the pulled side", axis * -pulledAlong), Views.OrbitA, Views.OrbitB })
        {
            var camera = Camera.Fit(mould.Mesh, view, large, large);
            var raster = MeshRasterizer.Render(surface, camera, large, large, Options, Colour);
            foreach (var loop in line.Loops) MeshRasterizer.DrawPolyline(raster, camera, loop, true, LineColour, Options);
            close.Add(new Tile($"flange, {view.Name}", raster,
                $"against the axis {sv["againstAxisMm2"]} mm2, doubled over {sv["doubledOverMm2"]} mm2"));
        }

        if (rest is not null)
            foreach (var view in new[] { new View("from the pulled side", axis * -pulledAlong), Views.OrbitA, Views.OrbitB })
            {
                var camera = Camera.Fit(mould.Mesh, view, large, large);
                var raster = MeshRasterizer.Render(rest, camera, large, large, Options);
                if (overlap is not null)
                {
                    var fouling = Options with { OccludedAlpha = 0.85 };
                    for (int t = 0; t + 2 < overlap.Triangles.Length; t += 3)
                        MeshRasterizer.DrawPolyline(raster, camera,
                            [overlap.Vertices[overlap.Triangles[t]], overlap.Vertices[overlap.Triangles[t + 1]], overlap.Vertices[overlap.Triangles[t + 2]]],
                            true, Fold, fouling);
                }

                foreach (var loop in line.Loops) MeshRasterizer.DrawPolyline(raster, camera, loop, true, LineColour, Options);
                close.Add(new Tile($"half left behind, {view.Name}", raster, $"overlap when pulled {Get(pa, "worstMm3")} mm3"));
            }

        ContactSheet.Save(Path.Combine(directory, $"{id}-{sweep}-separability.png"), close, 3, large, Options.Background,
            $"{id} / {sweep}: where the halves do not part along the axis",
            [("flat", Flat), ("45 deg", Warm), ("past 45 deg", Steep), ("turned over / doubled over / overlap when pulled", Fold),
             ("inside the body", SealStrip), ("parting line", LineColour)]);
    }

    /// <summary>
    /// How far the line the body is really parted on sits from the line that was traced, a length of it
    /// at a time: the distance of each stretch from the traced line, and how much of it has left the rim
    /// wall the line was traced in.
    ///
    /// <para>
    /// A stretch is outside the wall when it is further from the wall's two creases together than they
    /// are from each other there, by more than a sixth and a fifth of a millimetre: between the creases
    /// the two distances add up to the wall's width, and past either one they add up to more.
    /// </para>
    /// </summary>
    private static Dictionary<string, object?> RealisedLine(
        IReadOnlyList<(Vector3 P, Vector3 Q)> realised, PartingLine line, IReadOnlyList<PartingBand> bands)
    {
        var traced = line.Loops
            .SelectMany(l => Enumerable.Range(0, l.Count).Select(i => (P: l[i], Q: l[(i + 1) % l.Count])))
            .ToArray();
        double tracedLength = traced.Sum(t => t.P.DistanceTo(t.Q));

        var lengths = new double[realised.Count];
        var away = new double[realised.Count];
        var outside = new bool[realised.Count];
        Parallel.For(0, realised.Count, i =>
        {
            var (p, q) = realised[i];
            var mid = (p + q) * 0.5;
            lengths[i] = p.DistanceTo(q);

            double nearest = double.MaxValue;
            foreach (var (a, b) in traced) nearest = Math.Min(nearest, SegmentDistance(mid, a, b));
            away[i] = nearest;

            outside[i] = bands.Count > 0 && !WithinRimWall(mid, bands);
        });

        // The traced line by the same test. It was centred in the wall, so whatever of it this calls
        // outside is the test and the bands, not the surface: the figure to read the realised one against.
        double tracedOutside = bands.Count == 0
            ? 0.0
            : traced.Where(t => !WithinRimWall((t.P + t.Q) * 0.5, bands)).Sum(t => t.P.DistanceTo(t.Q));

        double length = lengths.Sum();
        var order = Enumerable.Range(0, realised.Count).OrderBy(i => away[i]).ToArray();
        double Percentile(double share)
        {
            double seen = 0.0;
            foreach (int i in order)
            {
                seen += lengths[i];
                if (seen >= share * length) return away[i];
            }

            return order.Length == 0 ? 0.0 : away[order[^1]];
        }

        double Past(double mm) => length <= 0.0 ? 0.0 : 100.0 * Enumerable.Range(0, realised.Count).Where(i => away[i] > mm).Sum(i => lengths[i]) / length;

        return new Dictionary<string, object?>
        {
            ["lengthMm"] = R1(length),
            ["tracedLengthMm"] = R1(tracedLength),
            ["meanOffMm"] = R(length <= 0.0 ? 0.0 : Enumerable.Range(0, realised.Count).Sum(i => lengths[i] * away[i]) / length),
            ["p90OffMm"] = R(Percentile(0.9)),
            ["maxOffMm"] = R(realised.Count == 0 ? 0.0 : away.Max()),
            ["pctPast1Mm"] = R1(Past(1.0)),
            ["pctPast3Mm"] = R1(Past(3.0)),
            ["pctOutsideRimWall"] = bands.Count == 0 || length <= 0.0
                ? null
                : R1(100.0 * Enumerable.Range(0, realised.Count).Where(i => outside[i]).Sum(i => lengths[i]) / length),
            ["pctOfTracedOutsideRimWall"] = bands.Count == 0 || tracedLength <= 0.0 ? null : R1(100.0 * tracedOutside / tracedLength),
        };
    }

    private static bool WithinRimWall(Vector3 at, IReadOnlyList<PartingBand> bands)
    {
        foreach (var band in bands)
        {
            var first = PartingBand.Closest(at, band.First);
            var second = PartingBand.Closest(at, band.Second);
            if (first.Distance + second.Distance <= (1.15 * first.Point.DistanceTo(second.Point)) + 0.2) return true;
        }

        return false;
    }

    /// <summary>How far past edge-on a face of the body has to be before it counts as held: ten degrees.</summary>
    private static readonly double HeldCos = Math.Sin(10.0 * Math.PI / 180.0);

    /// <summary>
    /// How much of the body's own skin each half is left holding the wrong way round: skin facing down
    /// the axis in the half that lifts off up it, and skin facing up in the half that comes away down.
    /// That is cavity the cast has to be flexed out of, whatever the flange does.
    ///
    /// <para>
    /// Each face of the body goes to the half whose surface it lies on. A face counts once it leans
    /// more than <see cref="AgainstCos"/> past edge-on, and again, separately, past ten degrees, since a
    /// wall a degree past vertical and a ledge are not the same trouble.
    /// </para>
    /// </summary>
    private Dictionary<string, object?> CavityUndercut(IMesh body, IReadOnlyList<IMesh> pieces, Vector3 axis)
    {
        if (pieces.Count != 2) return new Dictionary<string, object?> { ["measured"] = false };

        var vs = body.Vertices;
        var ts = body.Triangles;
        int faces = ts.Length / 3;
        var centres = ImmutableArray.CreateBuilder<Vector3>(faces);
        var area = new double[faces];
        var cos = new double[faces];
        for (int f = 0; f < faces; f++)
        {
            Vector3 a = vs[ts[3 * f]], b = vs[ts[(3 * f) + 1]], c = vs[ts[(3 * f) + 2]];
            centres.Add((a + b + c) / 3.0);
            var cross = (b - a).Cross(c - a);
            double length = cross.Length;
            area[f] = 0.5 * length;
            cos[f] = length < 1e-12 ? 0.0 : cross.Dot(axis) / length;
        }

        var all = centres.MoveToImmutable();
        var distance = new double[2][];
        var height = new double[2];
        for (int k = 0; k < 2; k++)
        {
            using var index = _engine.Spatial.BuildIndex(pieces[k]).Value;
            distance[k] = index.SignedDistances(all).ToArray();
            height[k] = pieces[k].Vertices.Average(p => p.Dot(axis));
        }

        int upper = height[0] >= height[1] ? 0 : 1;
        double total = 0.0, upperHeld = 0.0, lowerHeld = 0.0, upperLedge = 0.0, lowerLedge = 0.0, upperArea = 0.0;
        for (int f = 0; f < faces; f++)
        {
            total += area[f];
            bool inUpper = Math.Abs(distance[upper][f]) <= Math.Abs(distance[1 - upper][f]);
            if (inUpper) upperArea += area[f];

            double against = inUpper ? -cos[f] : cos[f];
            if (against > AgainstCos) { if (inUpper) upperHeld += area[f]; else lowerHeld += area[f]; }
            if (against > HeldCos) { if (inUpper) upperLedge += area[f]; else lowerLedge += area[f]; }
        }

        return new Dictionary<string, object?>
        {
            ["measured"] = true,
            ["bodyAreaMm2"] = R1(total),
            ["pctOfBodyInUpperHalf"] = R1(100.0 * upperArea / total),
            ["upperHalfMm2"] = R1(upperHeld),
            ["lowerHalfMm2"] = R1(lowerHeld),
            ["pctOfBody"] = R1(100.0 * (upperHeld + lowerHeld) / total),
            ["past10DegMm2"] = R1(upperLedge + lowerLedge),
            ["pctOfBodyPast10Deg"] = R1(100.0 * (upperLedge + lowerLedge) / total),
        };
    }

    /// <summary>
    /// The least of its own skin the body can be left holding the wrong way round by any surface that is
    /// a height field over the axis - so what no flange, however good, can take off the figure above.
    ///
    /// <para>
    /// Along each line parallel to the axis the body's skin is crossed some number of times, facing up
    /// or down at each. A height field puts everything on that line under one height in the lower half
    /// and everything over it in the upper, so skin facing up below that height, and skin facing down
    /// above it, is held. The least over every height is what that line costs; a body that is itself a
    /// height field both ways costs nothing. Summed over a millimetre grid of such lines, each crossing
    /// counted at the area of skin it stands for.
    /// </para>
    /// </summary>
    private static Dictionary<string, object?> LeastUndercut(IMesh body, Vector3 axis)
    {
        const double cell = 1.0;
        var (u, v) = Frame(axis);
        var vs = body.Vertices;
        var ts = body.Triangles;

        double minU = double.MaxValue, minV = double.MaxValue, maxU = double.MinValue, maxV = double.MinValue;
        foreach (var p in vs)
        {
            minU = Math.Min(minU, p.Dot(u)); maxU = Math.Max(maxU, p.Dot(u));
            minV = Math.Min(minV, p.Dot(v)); maxV = Math.Max(maxV, p.Dot(v));
        }

        // Lines through cell centres, nudged off the grid so none runs exactly along an edge.
        double u0 = minU + 0.4137 * cell, v0 = minV + 0.5871 * cell;
        int nu = Math.Max(1, (int)Math.Ceiling((maxU - minU) / cell)), nv = Math.Max(1, (int)Math.Ceiling((maxV - minV) / cell));
        var crossings = new List<(double Z, double Cos)>?[nu * nv];

        double total = 0.0;
        for (int f = 0; f + 2 < ts.Length; f += 3)
        {
            Vector3 a = vs[ts[f]], b = vs[ts[f + 1]], c = vs[ts[f + 2]];
            var cross = (b - a).Cross(c - a);
            double length = cross.Length;
            total += 0.5 * length;
            if (length < 1e-12) continue;

            double cos = cross.Dot(axis) / length;
            if (Math.Abs(cos) < 1e-6) continue;

            double au = a.Dot(u), av = a.Dot(v), bu = b.Dot(u), bv = b.Dot(v), cu = c.Dot(u), cv = c.Dot(v);
            double det = ((bu - au) * (cv - av)) - ((cu - au) * (bv - av));
            if (Math.Abs(det) < 1e-12) continue;

            int i0 = Math.Max(0, (int)Math.Ceiling((Math.Min(au, Math.Min(bu, cu)) - u0) / cell));
            int i1 = Math.Min(nu - 1, (int)Math.Floor((Math.Max(au, Math.Max(bu, cu)) - u0) / cell));
            int j0 = Math.Max(0, (int)Math.Ceiling((Math.Min(av, Math.Min(bv, cv)) - v0) / cell));
            int j1 = Math.Min(nv - 1, (int)Math.Floor((Math.Max(av, Math.Max(bv, cv)) - v0) / cell));
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    double pu = u0 + (i * cell), pv = v0 + (j * cell);
                    double s = (((pu - au) * (cv - av)) - ((cu - au) * (pv - av))) / det;
                    double t = (((bu - au) * (pv - av)) - ((pu - au) * (bv - av))) / det;
                    if (s < 0.0 || t < 0.0 || s + t > 1.0) continue;

                    double z = a.Dot(axis) + (s * (b - a).Dot(axis)) + (t * (c - a).Dot(axis));
                    (crossings[(j * nu) + i] ??= new List<(double, double)>(4)).Add((z, cos));
                }
        }

        double held = 0.0, ledge = 0.0;
        int lines = 0, awkward = 0;
        foreach (var column in crossings)
        {
            if (column is null) continue;
            lines++;
            column.Sort((x, y) => x.Z.CompareTo(y.Z));

            // The parting height sits in one of the gaps between crossings. Start under all of them:
            // every down-facing crossing is then above it and held. Move up a crossing at a time.
            double Cost(double floor)
            {
                double best, now = column.Where(x => x.Cos < -floor).Sum(x => cell * cell / Math.Abs(x.Cos));
                best = now;
                foreach (var (_, cos) in column)
                {
                    if (cos < -floor) now -= cell * cell / Math.Abs(cos);
                    else if (cos > floor) now += cell * cell / Math.Abs(cos);
                    best = Math.Min(best, now);
                }

                return best;
            }

            double least = Cost(AgainstCos);
            held += least;
            ledge += Cost(HeldCos);
            if (least > 0.0) awkward++;
        }

        return new Dictionary<string, object?>
        {
            ["bodyAreaMm2"] = R1(total),
            ["leastHeldMm2"] = R1(held),
            ["pctOfBody"] = R1(100.0 * held / total),
            ["leastHeldPast10DegMm2"] = R1(ledge),
            ["pctOfBodyPast10Deg"] = R1(100.0 * ledge / total),
            ["pctOfFootprintThatCosts"] = lines == 0 ? 0.0 : R1(100.0 * awkward / lines),
        };
    }

    /// <summary>
    /// The direction, among a few thousand spread over the hemisphere round the axis, that the least
    /// mating area faces away from - and how much still does. Zero means the flange can be seen whole
    /// from somewhere, which is necessary for the halves to part that way though not sufficient.
    /// </summary>
    private static Dictionary<string, object?> BestPull(Flange flange, List<int> mating, Vector3 axis)
    {
        const int samples = 4000;
        var against = new double[samples];
        var directions = new Vector3[samples];
        double golden = Math.PI * (3.0 - Math.Sqrt(5.0));
        var (u, v) = Frame(axis);

        Parallel.For(0, samples, i =>
        {
            // A spiral over the hemisphere: even coverage without a grid's poles.
            double along = 1.0 - ((i + 0.5) / samples);
            double across = Math.Sqrt(1.0 - (along * along));
            var direction = (axis * along) + (u * (across * Math.Cos(golden * i))) + (v * (across * Math.Sin(golden * i)));
            directions[i] = direction;

            double total = 0.0;
            foreach (int f in mating)
                if (flange.Oriented[f].Dot(direction) < -AgainstCos) total += flange.Area[f];
            against[i] = total;
        });

        int best = 0;
        for (int i = 1; i < samples; i++)
            if (against[i] < against[best]) best = i;

        return new Dictionary<string, object?>
        {
            ["againstMm2"] = R1(against[best]),
            ["tiltFromAxisDeg"] = R1(Math.Acos(Math.Clamp(directions[best].Dot(axis), -1.0, 1.0)) * 180.0 / Math.PI),
        };
    }

    /// <summary>The flange a face at a time: area, which way it faces, and where it lies.</summary>
    private sealed class Flange
    {
        public IMesh Mesh { get; }
        public int Faces { get; }
        public double[] Area { get; }
        public Vector3[] Normal { get; }
        public Vector3[] Centre { get; }

        /// <summary>Normal against the axis, signed.</summary>
        public double[] Cos { get; }

        /// <summary>Degrees off the parting plane, as FlangeWaviness measures it: sign ignored.</summary>
        public double[] Slope { get; }

        public bool[] InMould { get; }
        public bool[] InBody { get; }

        /// <summary>Outside the body and inside the mould: the part the two halves meet on.</summary>
        public bool[] Mating { get; }

        /// <summary>
        /// The face's normal, turned the way most of its sheet faces along the axis - for asking how
        /// the flange looks from directions other than the axis, which the production measurement
        /// does not do.
        /// </summary>
        public Vector3[] Oriented { get; }

        public Flange(
            IMesh mesh, Vector3 axis,
            global::GeometryEngine.Core.Geometry.ISpatialIndex body,
            global::GeometryEngine.Core.Geometry.ISpatialIndex mould)
        {
            Mesh = mesh;
            var vs = mesh.Vertices;
            var ts = mesh.Triangles;
            Faces = ts.Length / 3;
            Area = new double[Faces];
            Normal = new Vector3[Faces];
            Centre = new Vector3[Faces];
            Cos = new double[Faces];
            Slope = new double[Faces];
            InMould = new bool[Faces];
            InBody = new bool[Faces];
            Mating = new bool[Faces];

            var centres = ImmutableArray.CreateBuilder<Vector3>(Faces);
            for (int f = 0; f < Faces; f++)
            {
                var a = vs[ts[3 * f]];
                var b = vs[ts[(3 * f) + 1]];
                var c = vs[ts[(3 * f) + 2]];
                Centre[f] = (a + b + c) / 3.0;
                centres.Add(Centre[f]);

                var cross = (b - a).Cross(c - a);
                double length = cross.Length;
                if (length < 1e-12) continue;

                Area[f] = length * 0.5;
                Normal[f] = cross / length;
                Cos[f] = Normal[f].Dot(axis);
                Slope[f] = Math.Acos(Math.Clamp(Math.Abs(Cos[f]), 0.0, 1.0)) * 180.0 / Math.PI;
            }

            var all = centres.MoveToImmutable();
            var toBody = body.SignedDistances(all);
            var toMould = mould.SignedDistances(all);
            for (int f = 0; f < Faces; f++)
            {
                InMould[f] = toMould[f] < 0.0;
                InBody[f] = toBody[f] <= 0.0;
                Mating[f] = InMould[f] && !InBody[f] && Area[f] > 0.0;
            }

            // Which way is "with the axis" is settled a sheet at a time. A flange with a hole patch is
            // several sheets laid side by side, and nothing winds them the same way round - so read
            // against one sign for the whole mesh, a patch wound the other way is all "against the
            // axis" while lying perfectly flat. Within one sheet the winding is continuous, and there a
            // face that disagrees with the rest really has turned over.
            var sheet = Enumerable.Range(0, Faces).ToArray();
            int Root(int x)
            {
                while (sheet[x] != x) x = sheet[x] = sheet[sheet[x]];
                return x;
            }

            var firstOn = new Dictionary<long, int>(Faces * 2);
            for (int f = 0; f < Faces; f++)
                for (int k = 0; k < 3; k++)
                {
                    int a = ts[(3 * f) + k], b = ts[(3 * f) + ((k + 1) % 3)];
                    long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
                    if (firstOn.TryGetValue(key, out int other)) sheet[Root(f)] = Root(other);
                    else firstOn[key] = f;
                }

            var facing = new double[Faces];
            for (int f = 0; f < Faces; f++)
                if (Mating[f]) facing[Root(f)] += Area[f] * Cos[f];

            Oriented = new Vector3[Faces];
            for (int f = 0; f < Faces; f++)
                Oriented[f] = Normal[f] * (facing[Root(f)] >= 0.0 ? 1.0 : -1.0);
        }
    }

    private static Dictionary<string, object?> Slopes(Flange flange, List<int> faces)
    {
        var sorted = faces.Select(f => (Deg: flange.Slope[f], Area: flange.Area[f])).OrderBy(x => x.Deg).ToList();
        double total = sorted.Sum(x => x.Area);
        if (total <= 0.0) return new Dictionary<string, object?> { ["areaMm2"] = 0.0 };

        double Percentile(double share)
        {
            double running = 0.0;
            foreach (var (deg, area) in sorted)
            {
                running += area;
                if (running >= total * share) return deg;
            }
            return sorted[^1].Deg;
        }

        return new Dictionary<string, object?>
        {
            ["areaMm2"] = R(total),
            ["medianDeg"] = R1(Percentile(0.5)),
            ["p90Deg"] = R1(Percentile(0.9)),
            ["maxDeg"] = R1(sorted[^1].Deg),
            ["pctPast45"] = R1(100.0 * sorted.Where(x => x.Deg > SteepDeg).Sum(x => x.Area) / total),
        };
    }

    /// <summary>
    /// The angle between neighbouring mating faces, in two families. An edge that runs out from the line
    /// has its two faces side by side round the loop, so its angle is ripple; an edge that runs along
    /// the loop has one face further out than the other, so its angle is the surface bending as it
    /// goes outward. Weighted by edge length, so a swarm of slivers does not outvote the face they sit on.
    /// </summary>
    private static Dictionary<string, object?> Dihedrals(
        Flange flange, List<int> faces, Vector3[] linePoints, Vector3[] lineTangents, Vector3 axis)
    {
        var ts = flange.Mesh.Triangles;
        var vs = flange.Mesh.Vertices;
        var include = new bool[flange.Faces];
        foreach (int f in faces) include[f] = true;

        var first = new Dictionary<long, int>(faces.Count * 2);
        var radial = new List<(double Deg, double Length)>();
        var around = new List<(double Deg, double Length)>();

        foreach (int f in faces)
            for (int k = 0; k < 3; k++)
            {
                int a = ts[(3 * f) + k], b = ts[(3 * f) + ((k + 1) % 3)];
                long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
                if (!first.TryGetValue(key, out int other))
                {
                    first[key] = f;
                    continue;
                }

                var edge = vs[b] - vs[a];
                double length = edge.Length;
                if (length < 1e-9) continue;

                double deg = Math.Acos(Math.Clamp(flange.Normal[f].Dot(flange.Normal[other]), -1.0, 1.0)) * 180.0 / Math.PI;

                var mid = (vs[a] + vs[b]) * 0.5;
                int nearest = Nearest(mid, linePoints);
                var along = Flatten(lineTangents[nearest], axis);
                var flat = Flatten(edge, axis);
                bool runsAlongLoop = along.Length > 1e-9 && flat.Length > 1e-9
                    && Math.Abs(along.Normalize().Dot(flat.Normalize())) >= Math.Sqrt(0.5);

                (runsAlongLoop ? around : radial).Add((deg, length));
            }

        return new Dictionary<string, object?>
        {
            ["rippleAcrossRadialEdges"] = Weighted(radial),
            ["bendAcrossLoopEdges"] = Weighted(around),
        };

        static Dictionary<string, object?> Weighted(List<(double Deg, double Length)> edges)
        {
            if (edges.Count == 0) return new Dictionary<string, object?> { ["edges"] = 0 };

            edges.Sort((x, y) => x.Deg.CompareTo(y.Deg));
            double total = edges.Sum(e => e.Length);

            double Percentile(double share)
            {
                double running = 0.0;
                foreach (var (deg, length) in edges)
                {
                    running += length;
                    if (running >= total * share) return deg;
                }
                return edges[^1].Deg;
            }

            return new Dictionary<string, object?>
            {
                ["edges"] = edges.Count,
                ["medianDeg"] = R1(Percentile(0.5)),
                ["p99Deg"] = R1(Percentile(0.99)),
                ["maxDeg"] = R1(edges[^1].Deg),
            };
        }
    }

    /// <summary>
    /// Every patch of the flange inside the mould that is steeper than the print limit, with the two
    /// things that can make a steep face unavoidable measured beside it: how much of the patch is the
    /// seal strip inside the body, and how steeply the line itself climbs where the patch meets it. A
    /// surface that contains a curve is at least as steep as the curve, so a line climbing at 60
    /// degrees puts a 60-degree face beside it whatever the sweep does.
    /// </summary>
    private static Dictionary<string, object?> SteepRegions(
        Flange flange, List<int> faces, Vector3[] linePoints, Vector3[] lineTangents, Vector3 axis)
    {
        var ts = flange.Mesh.Triangles;
        var steep = new bool[flange.Faces];
        foreach (int f in faces) steep[f] = flange.Slope[f] > SteepDeg;

        var edgeFaces = new Dictionary<long, List<int>>();
        foreach (int f in faces)
        {
            if (!steep[f]) continue;
            for (int k = 0; k < 3; k++)
            {
                int a = ts[(3 * f) + k], b = ts[(3 * f) + ((k + 1) % 3)];
                long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
                if (!edgeFaces.TryGetValue(key, out var list)) edgeFaces[key] = list = new List<int>(2);
                list.Add(f);
            }
        }

        var climb = lineTangents
            .Select(t => t.Length < 1e-9 ? 0.0 : Math.Asin(Math.Min(1.0, Math.Abs(t.Normalize().Dot(axis)))) * 180.0 / Math.PI)
            .ToArray();

        // Decided a face at a time and only then grouped, so one steep stretch of line cannot excuse a
        // patch that runs on round the loop past where the line has levelled off.
        var nearestOf = new int[flange.Faces];
        var causeOf = new string?[flange.Faces];
        foreach (int f in faces)
        {
            if (!steep[f]) continue;
            nearestOf[f] = Nearest(flange.Centre[f], linePoints);
            causeOf[f] = flange.InBody[f] ? "seal"
                : climb[nearestOf[f]] >= SteepDeg ? "line climb"
                : "neither";
        }

        var seen = new bool[flange.Faces];
        var regions = new List<(double Area, double MeanDeg, double MaxDeg, double LineClimb, double ToLine, Vector3 At, string Cause)>();
        var stack = new Stack<int>();

        foreach (int seed in faces)
        {
            if (!steep[seed] || seen[seed]) continue;

            double area = 0, weighted = 0, max = 0, lineClimb = 0, toLine = double.MaxValue;
            var at = Vector3.Zero;
            seen[seed] = true;
            stack.Push(seed);
            while (stack.Count > 0)
            {
                int f = stack.Pop();
                area += flange.Area[f];
                weighted += flange.Area[f] * flange.Slope[f];
                max = Math.Max(max, flange.Slope[f]);
                at += flange.Centre[f] * flange.Area[f];
                lineClimb = Math.Max(lineClimb, climb[nearestOf[f]]);
                toLine = Math.Min(toLine, flange.Centre[f].DistanceTo(linePoints[nearestOf[f]]));

                for (int k = 0; k < 3; k++)
                {
                    int a = ts[(3 * f) + k], b = ts[(3 * f) + ((k + 1) % 3)];
                    long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
                    foreach (int g in edgeFaces[key])
                    {
                        if (seen[g] || causeOf[g] != causeOf[seed]) continue;
                        seen[g] = true;
                        stack.Push(g);
                    }
                }
            }

            regions.Add((area, weighted / area, max, lineClimb, toLine, at / area, causeOf[seed]!));
        }

        regions.Sort((x, y) => y.Area.CompareTo(x.Area));

        return new Dictionary<string, object?>
        {
            ["regions"] = regions.Count,
            ["areaByCauseMm2"] = regions.GroupBy(r => r.Cause).ToDictionary(g => g.Key, g => (object?)R1(g.Sum(r => r.Area))),
            ["largest"] = regions.Take(6).Select(r => new Dictionary<string, object?>
            {
                ["areaMm2"] = R1(r.Area),
                ["cause"] = r.Cause,
                ["meanDeg"] = R1(r.MeanDeg),
                ["maxDeg"] = R1(r.MaxDeg),
                ["lineClimbDeg"] = R1(r.LineClimb),
                ["nearestToLineMm"] = R1(r.ToLine),
                ["at"] = new[] { R1(r.At.X), R1(r.At.Y), R1(r.At.Z) },
            }).ToArray(),
        };
    }

    /// <summary>
    /// Whether the cut left the mould's own surface where it was. Asked both ways, away from the
    /// cutter: every mould vertex should still be on a piece, and every piece vertex should be on the
    /// mould. The cavity - mould vertices lying on the body - is reported on its own, since that is the
    /// surface the bolus is cast against.
    /// </summary>
    private Dictionary<string, object?> Unchanged(
        IMesh mould, IMesh cutter, IReadOnlyList<IMesh> components,
        global::GeometryEngine.Core.Geometry.ISpatialIndex bodyIndex,
        global::GeometryEngine.Core.Geometry.ISpatialIndex mouldIndex)
    {
        using var cutterIndex = _engine.Spatial.BuildIndex(cutter).Value;
        var joined = Join(components);
        using var piecesIndex = _engine.Spatial.BuildIndex(joined).Value;

        var mouldVertices = mould.Vertices;
        var toCutter = cutterIndex.SignedDistances(mouldVertices);
        var toBody = bodyIndex.SignedDistances(mouldVertices);
        var toPieces = piecesIndex.SignedDistances(mouldVertices);

        double cavityWorst = 0, mouldWorst = 0;
        int cavityMoved = 0, cavityChecked = 0, mouldMoved = 0;
        for (int i = 0; i < mouldVertices.Length; i++)
        {
            if (Math.Abs(toCutter[i]) < AwayFromCutMm) continue;

            double off = Math.Abs(toPieces[i]);
            mouldWorst = Math.Max(mouldWorst, off);
            if (off > UnchangedMm) mouldMoved++;

            if (Math.Abs(toBody[i]) > 0.05) continue;
            cavityChecked++;
            cavityWorst = Math.Max(cavityWorst, off);
            if (off > UnchangedMm) cavityMoved++;
        }

        var pieceVertices = joined.Vertices;
        var pieceToCutter = cutterIndex.SignedDistances(pieceVertices);
        var pieceToMould = mouldIndex.SignedDistances(pieceVertices);
        double addedWorst = 0;
        int added = 0;
        for (int i = 0; i < pieceVertices.Length; i++)
        {
            if (Math.Abs(pieceToCutter[i]) < AwayFromCutMm) continue;

            double off = Math.Abs(pieceToMould[i]);
            addedWorst = Math.Max(addedWorst, off);
            if (off > UnchangedMm) added++;
        }

        return new Dictionary<string, object?>
        {
            ["cavityVerticesChecked"] = cavityChecked,
            ["cavityMoved"] = cavityMoved,
            ["cavityWorstMm"] = R(cavityWorst),
            ["mouldVerticesMoved"] = mouldMoved,
            ["mouldWorstMm"] = R(mouldWorst),
            ["pieceVerticesOffMould"] = added,
            ["pieceWorstMm"] = R(addedWorst),
            ["passes"] = cavityMoved == 0 && mouldMoved == 0 && added == 0,
        };
    }

    // ==================================================================== pictures

    private const int TileSize = 440;
    private static readonly RenderOptions Options = RenderOptions.Default;
    private static readonly Rgb LineColour = new(80, 220, 255);
    private static readonly Rgb Flat = new(60, 200, 110);
    private static readonly Rgb Warm = new(240, 210, 70);
    private static readonly Rgb Steep = new(235, 70, 60);
    private static readonly Rgb Fold = new(230, 60, 220);
    private static readonly Rgb SealStrip = new(110, 130, 190);
    private static readonly Rgb Dim = new(70, 72, 80);
    private static readonly Rgb CreaseA = new(255, 170, 60);
    private static readonly Rgb CreaseB = new(255, 230, 90);
    private static readonly Rgb Realised = new(255, 255, 255);

    private static Rgb Ramp(double slope) =>
        slope > SteepDeg ? Steep : Rgb.Lerp(Flat, Warm, Math.Clamp(slope / SteepDeg, 0.0, 1.0));

    /// <summary>
    /// The line on its body, coloured by how sharply it turns, from four sides and close in on the two
    /// places it is worst: the sharpest turn, and the point furthest from the middle of its wall.
    /// </summary>
    private void DrawLine(
        string path, string id, IMesh body, PartingLine line, IReadOnlyList<PartingBand> bands, Vector3 axis,
        List<double[]> turnings, List<double[]?> biases)
    {
        const double fullScale = 20.0;
        var tiles = new List<Tile>();

        void Paint(Raster raster, Camera camera)
        {
            foreach (var band in bands)
            {
                MeshRasterizer.DrawPolyline(raster, camera, band.First.Points, true, CreaseA, Options);
                MeshRasterizer.DrawPolyline(raster, camera, band.Second.Points, true, CreaseB, Options);
            }

            for (int l = 0; l < line.Loops.Count; l++)
            {
                var turning = turnings[l];
                int count = turning.Length;
                MeshRasterizer.DrawPolyline(raster, camera, line.Loops[l], true,
                    i => Rgb.Lerp(LineColour, Steep, Math.Clamp(Math.Max(turning[i], turning[(i + 1) % count]) / fullScale, 0.0, 1.0)),
                    Options);
            }
        }

        foreach (var view in new[] { new View("down the axis", -axis), new View("up the axis", axis), Views.OrbitA, Views.OrbitB })
        {
            var camera = Camera.Fit(body, view, TileSize, TileSize);
            var raster = MeshRasterizer.Render(body, camera, TileSize, TileSize, Options);
            Paint(raster, camera);
            tiles.Add(new Tile(view.Name, raster));
        }

        // The worst places, each seen along the body's own normal there would be ideal; down the axis
        // and from an orbit is what shows a kink on a wall of any tilt without choosing per body.
        int worstLoop = Enumerable.Range(0, turnings.Count).OrderByDescending(l => turnings[l].Max()).First();
        int worstTurn = Array.IndexOf(turnings[worstLoop], turnings[worstLoop].Max());
        var sharpest = line.Loops[worstLoop][worstTurn];
        foreach (var view in new[] { new View("down the axis", -axis), Views.OrbitA })
        {
            var camera = Camera.Focus(body, view, sharpest, 14.0, TileSize, TileSize);
            var raster = MeshRasterizer.Render(body, camera, TileSize, TileSize, Options);
            Paint(raster, camera);
            MeshRasterizer.DrawMarker(raster, camera, sharpest, Fold, Options, 5);
            tiles.Add(new Tile($"sharpest turn, {view.Name}", raster, $"{turnings[worstLoop][worstTurn]:F1} deg"));
        }

        var offCentre = Enumerable.Range(0, biases.Count)
            .Where(l => biases[l] is not null)
            .SelectMany(l => biases[l]!.Select((b, i) => (Loop: l, Index: i, Off: Math.Abs(b - 0.5))))
            .OrderByDescending(x => x.Off)
            .FirstOrDefault();
        if (biases.Any(b => b is not null))
        {
            var furthest = line.Loops[offCentre.Loop][offCentre.Index];
            foreach (var view in new[] { new View("down the axis", -axis), Views.OrbitA })
            {
                var camera = Camera.Focus(body, view, furthest, 14.0, TileSize, TileSize);
                var raster = MeshRasterizer.Render(body, camera, TileSize, TileSize, Options);
                Paint(raster, camera);
                MeshRasterizer.DrawMarker(raster, camera, furthest, Fold, Options, 5);
                tiles.Add(new Tile($"furthest off centre, {view.Name}", raster, $"{offCentre.Off + 0.5:F2} across"));
            }
        }

        ContactSheet.Save(path, tiles, 4, TileSize, Options.Background,
            $"{id}: parting line (redder = sharper turn, full red at {fullScale:F0} deg)",
            [("parting line", LineColour), ("sharp turn", Steep), ("rim crease", CreaseA), ("other crease", CreaseB), ("marked point", Fold)]);
    }

    /// <summary>
    /// The line against the axis it is swept across, red where it climbs past the print limit: down
    /// the axis in force and down the line's own best-fit normal, for the footprint each gives; from
    /// two sides across the axis, where a climb shows as one; and close on the steepest stretch.
    /// What is red here no surface through this line on this axis can be flatter than.
    /// </summary>
    private void DrawAxis(string path, string id, IMesh body, PartingLine line, Vector3 axis)
    {
        var fitted = PartingAxisFit.FittedNormal(line.Loops[0]);
        if (fitted == Vector3.Zero) return;
        if (fitted.Dot(axis) < 0) fitted = -fitted;

        var along = PartingAxisFit.Score(line, axis, SteepDeg);
        var alongFitted = PartingAxisFit.Score(line, fitted, SteepDeg);
        var (u, v) = Frame(axis);
        var tiles = new List<Tile>();

        static double Climb(Vector3 from, Vector3 to, Vector3 against)
        {
            var step = to - from;
            return step.Length < 1e-9 ? 0.0 : Math.Asin(Math.Min(1.0, Math.Abs(step.Normalize().Dot(against)))) * 180.0 / Math.PI;
        }

        void Paint(Raster raster, Camera camera, Vector3 against)
        {
            foreach (var loop in line.Loops)
            {
                int count = loop.Count;
                MeshRasterizer.DrawPolyline(raster, camera, loop, true,
                    i => Climb(loop[i], loop[(i + 1) % count], against) > SteepDeg ? Steep : LineColour, Options);
            }
        }

        void Whole(string name, Vector3 look, Vector3 against, string note)
        {
            var camera = Camera.Fit(body, new View(name, look), TileSize, TileSize);
            var raster = MeshRasterizer.Render(body, camera, TileSize, TileSize, Options);
            Paint(raster, camera, against);
            tiles.Add(new Tile(name, raster, note));
        }

        string Note(PartingAxisScore s) =>
            $"{s.FootprintCrossings + s.FootprintOverlaps} cross, {s.BackSteps} back, {s.SteepLengthMm:F0} mm steep";

        Whole("down the axis", -axis, axis, Note(along));
        Whole("down the fitted normal", -fitted, fitted, Note(alongFitted));
        Whole("across the axis", u, axis, $"range {along.HeightRangeMm:F0} mm");
        Whole("across, quarter turn", v, axis, $"steepest {along.SteepestClimbDeg:F0} deg");

        // The steepest stretch, from outside the body and square to the axis, so its climb is in the picture.
        var steepest = (Climb: -1.0, At: line.Loops[0][0], Centre: Vector3.Zero);
        foreach (var loop in line.Loops)
        {
            var centre = Vector3.Zero;
            foreach (var p in loop) centre += p;
            centre /= loop.Count;

            for (int i = 0; i < loop.Count; i++)
            {
                double climb = Climb(loop[i], loop[(i + 1) % loop.Count], axis);
                if (climb > steepest.Climb) steepest = (climb, (loop[i] + loop[(i + 1) % loop.Count]) * 0.5, centre);
            }
        }

        var outward = steepest.At - steepest.Centre;
        outward -= axis * outward.Dot(axis);
        if (outward.LengthSquared > 1e-9)
        {
            foreach (var (name, look) in new[] { ("steepest climb, from outside", -outward.Normalize()), ("steepest climb, down axis", -axis) })
            {
                var camera = Camera.Focus(body, new View(name, look), steepest.At, 14.0, TileSize, TileSize);
                var raster = MeshRasterizer.Render(body, camera, TileSize, TileSize, Options);
                Paint(raster, camera, axis);
                MeshRasterizer.DrawMarker(raster, camera, steepest.At, Fold, Options, 5);
                tiles.Add(new Tile(name, raster, $"{steepest.Climb:F0} deg"));
            }
        }

        ContactSheet.Save(path, tiles, 3, TileSize, Options.Background,
            $"{id}: line against its axis, {along.TiltDeg:F1} deg off fitted. Red past {SteepDeg:F0} deg: " +
            $"{along.SteepLengthMm:F0} mm ({alongFitted.SteepLengthMm:F0} mm on fitted)",
            [("parting line", LineColour), ("climbing past the limit", Steep), ("marked point", Fold)]);
    }

    /// <summary>The pieces as one mesh, each pushed away from the others' middle along the axis.</summary>
    private (IMesh Mesh, int[] PieceOf) Explode(IReadOnlyList<IMesh> pieces, Vector3 axis, double gap)
    {
        double middle = pieces.Average(p => p.Vertices.Average(x => x.Dot(axis)));
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        var pieceOf = new List<int>();

        for (int k = 0; k < pieces.Count; k++)
        {
            var piece = pieces[k];
            double height = piece.Vertices.Average(x => x.Dot(axis));
            var shift = pieces.Count == 1 ? Vector3.Zero : axis * (height >= middle ? gap : -gap);
            int start = vertices.Count;

            vertices.AddRange(piece.Vertices.Select(x => x + shift));
            triangles.AddRange(piece.Triangles.Select(t => t + start));
            pieceOf.AddRange(Enumerable.Repeat(k, piece.Triangles.Length / 3));
        }

        return (_engine.CreateMesh([.. vertices], [.. triangles], pieces[0].Metadata).Value, pieceOf.ToArray());
    }

    // ==================================================================== helpers

    private (MouldMesh Mould, MeshRecord Record) Open(string path)
    {
        var workspace = new ImportMesh(_engine).Execute(Workspace.CreateEmpty(), path).Value;
        var mesh = workspace.GetActiveMesh().Value;
        var record = workspace.GetActiveRecord().Value;
        return (MouldMesh.Create(mesh, record).Value, record);
    }

    private IMesh Join(IReadOnlyList<IMesh> pieces)
    {
        if (pieces.Count == 1) return pieces[0];

        var vertices = ImmutableArray.CreateBuilder<Vector3>(pieces.Sum(p => p.VertexCount));
        var triangles = ImmutableArray.CreateBuilder<int>(pieces.Sum(p => p.Triangles.Length));
        foreach (var piece in pieces)
        {
            int offset = vertices.Count;
            vertices.AddRange(piece.Vertices);
            foreach (int corner in piece.Triangles) triangles.Add(corner + offset);
        }

        return _engine.CreateMesh(vertices.MoveToImmutable(), triangles.MoveToImmutable(), pieces[0].Metadata).Value;
    }

    private static Vector3 RotateAboutX(Vector3 p, double degrees)
    {
        double a = degrees * Math.PI / 180.0, c = Math.Cos(a), s = Math.Sin(a);
        return new Vector3(p.X, (p.Y * c) - (p.Z * s), (p.Y * s) + (p.Z * c));
    }

    private static int Nearest(Vector3 point, Vector3[] points)
    {
        int nearest = 0;
        double best = double.MaxValue;
        for (int i = 0; i < points.Length; i++)
        {
            double d = point.DistanceSquared(points[i]);
            if (d >= best) continue;
            best = d;
            nearest = i;
        }
        return nearest;
    }

    private static Vector3 Flatten(Vector3 vector, Vector3 axis) => vector - (axis * vector.Dot(axis));

    private static double Angle(Vector3 a, Vector3 b) =>
        Math.Acos(Math.Clamp(a.Normalize().Dot(b.Normalize()), -1.0, 1.0)) * 180.0 / Math.PI;

    private static double SegmentDistance(Vector3 c, Vector3 p, Vector3 q)
    {
        var d = q - p;
        double length = d.LengthSquared;
        double t = length < 1e-12 ? 0.0 : Math.Clamp((c - p).Dot(d) / length, 0.0, 1.0);
        return c.DistanceTo(p + (d * t));
    }

    /// <summary>The plane frame the loft works in, built the same way.</summary>
    private static (Vector3 U, Vector3 V) Frame(Vector3 axis)
    {
        var seed = Math.Abs(axis.Dot(Vector3.UnitY)) < 0.9 ? Vector3.UnitY : Vector3.UnitX;
        var u = seed.Cross(axis).Normalize();
        return (u, axis.Cross(u));
    }

    private static double[] Bearings(IReadOnlyList<Vector3> loop, Vector3 u, Vector3 v)
    {
        double cu = loop.Average(p => p.Dot(u)), cv = loop.Average(p => p.Dot(v));
        return loop.Select(p => Math.Atan2(p.Dot(v) - cv, p.Dot(u) - cu)).ToArray();
    }

    private static double Wrap(double a)
    {
        while (a > Math.PI) a -= Math.Tau;
        while (a < -Math.PI) a += Math.Tau;
        return a;
    }

    private static double Turning(IReadOnlyList<Vector3> loop, Vector3 u, Vector3 v)
    {
        var b = Bearings(loop, u, v);
        double t = 0.0;
        for (int i = 0; i < b.Length; i++) t += Wrap(b[(i + 1) % b.Length] - b[i]);
        return t;
    }

    private static int BackwardSteps(IReadOnlyList<Vector3> loop, Vector3 u, Vector3 v)
    {
        var b = Bearings(loop, u, v);
        double sign = Turning(loop, u, v) >= 0 ? 1.0 : -1.0;
        int count = 0;
        for (int i = 0; i < b.Length; i++)
            if (sign * Wrap(b[(i + 1) % b.Length] - b[i]) < 0) count++;
        return count;
    }

    /// <summary>How many times the loop's footprint along the axis crosses itself.</summary>
    private static int FootprintCrossings(IReadOnlyList<Vector3> loop, Vector3 u, Vector3 v)
    {
        int n = loop.Count;
        var x = loop.Select(p => p.Dot(u)).ToArray();
        var y = loop.Select(p => p.Dot(v)).ToArray();
        int crossings = 0;

        for (int i = 0; i < n; i++)
            for (int j = i + 2; j < n; j++)
            {
                if (i == 0 && j == n - 1) continue;   // neighbours across the seam

                int i2 = (i + 1) % n, j2 = (j + 1) % n;
                double d1 = Side(x[i], y[i], x[i2], y[i2], x[j], y[j]);
                double d2 = Side(x[i], y[i], x[i2], y[i2], x[j2], y[j2]);
                double d3 = Side(x[j], y[j], x[j2], y[j2], x[i], y[i]);
                double d4 = Side(x[j], y[j], x[j2], y[j2], x[i2], y[i2]);
                if (d1 * d2 < 0 && d3 * d4 < 0) crossings++;
            }

        return crossings;

        static double Side(double ax, double ay, double bx, double by, double px, double py) =>
            ((bx - ax) * (py - ay)) - ((by - ay) * (px - ax));
    }

    private static double Median(double[] values)
    {
        if (values.Length == 0) return 0.0;
        var sorted = (double[])values.Clone();
        Array.Sort(sorted);
        return sorted[sorted.Length / 2];
    }

    private static object? Get(Dictionary<string, object?> values, string key) =>
        values.TryGetValue(key, out var value) ? value : "-";

    private static double R(double value) => double.IsFinite(value) ? Math.Round(value, 4) : value;

    private static double R1(double value) => double.IsFinite(value) ? Math.Round(value, 1) : value;

    private static string Asset(string name)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "tests", "files")))
            dir = dir.Parent;

        return Path.Combine(dir!.FullName, "tests", "files", "3mf", name);
    }
}
