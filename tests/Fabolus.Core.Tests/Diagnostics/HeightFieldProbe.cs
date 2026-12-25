using System.Collections.Immutable;
using System.Diagnostics;
using Fabolus.Core.Features.MeshIO;
using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Tests.Diagnostics;
using Fabolus.Tests.Fixtures;
using Xunit;
using Xunit.Abstractions;

namespace Fabolus.Core.Tests.Diagnostics;

/// <summary>
/// Whether the engine's booleans can be trusted with a clean half-space tool. The half-space split was
/// tried before with a tool extruded from an annular flange and came back with halves that were not
/// watertight and overlapped; nobody could say whether the tool or the booleans were at fault. This
/// cuts every saved mould with the simplest tool there is - a flat prism through the middle of the
/// parting line, square to its axis - so the tool is beyond suspicion and what is left is the engine.
/// </summary>
[Collection("GeometryEngine collection")]
[Trait("Category", "Diagnostics")]
public class HeightFieldProbe
{
    private readonly IGeometryEngine _engine;
    private readonly PartingMeshFeature _sut;
    private readonly ITestOutputHelper _out;

    public HeightFieldProbe(GeometryEngineFixture fixture, ITestOutputHelper output)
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
    public void FlatPrismHalves(string file)
    {
        var workspace = new ImportMesh(_engine).Execute(Workspace.CreateEmpty(), Asset(file)).Value;
        var mould = MouldMesh.Create(workspace.GetActiveMesh().Value, workspace.GetActiveRecord().Value).Value;
        var body = _sut.GetBodyMesh(mould).Value;
        var line = _sut.GeneratePartingLineFromBody(body, new PartingLineParameters
        {
            Source = PartingLineSource.ExtrusionBorder,
            PullDirection = Vector3.UnitY,
        }).Value;

        var axis = PartingMeshFeature.ResolveAxis(line, PartingMeshParameters.Default with
        {
            AxisSource = PartingMeshAxisSource.PartingLine,
            Axis = Vector3.UnitY,
        }).Value.Axis.Normalize();

        var seed = Math.Abs(axis.Dot(Vector3.UnitY)) < 0.9 ? Vector3.UnitY : Vector3.UnitX;
        var u = seed.Cross(axis).Normalize();
        var v = axis.Cross(u);

        double minU = double.MaxValue, maxU = double.MinValue, minV = double.MaxValue, maxV = double.MinValue;
        double minZ = double.MaxValue, maxZ = double.MinValue;
        foreach (var p in mould.Mesh.Vertices)
        {
            minU = Math.Min(minU, p.Dot(u)); maxU = Math.Max(maxU, p.Dot(u));
            minV = Math.Min(minV, p.Dot(v)); maxV = Math.Max(maxV, p.Dot(v));
            minZ = Math.Min(minZ, p.Dot(axis)); maxZ = Math.Max(maxZ, p.Dot(axis));
        }

        double level = line.Loops[0].Average(p => p.Dot(axis));
        _out.WriteLine(
            $"=== {file}: mould {mould.Mesh.TriangleCount} tris, body {body.Mesh.TriangleCount} tris, " +
            $"footprint {maxU - minU:F1} x {maxV - minV:F1} mm, tall {maxZ - minZ:F1} mm, line mean height {level - minZ:F1} above the bottom");

        const double margin = 3.0, gap = 0.1;
        IMesh Prism(double from, double to)
        {
            var corners = new[] { (minU - margin, minV - margin), (maxU + margin, minV - margin), (maxU + margin, maxV + margin), (minU - margin, maxV + margin) };
            var vertices = ImmutableArray.CreateBuilder<Vector3>(8);
            foreach (double z in new[] { from, to })
                foreach (var (cu, cv) in corners)
                    vertices.Add((u * cu) + (v * cv) + (axis * z));

            int[] t =
            [
                0, 2, 1, 0, 3, 2,       // bottom, facing down the axis
                4, 5, 6, 4, 6, 7,       // top
                0, 1, 5, 0, 5, 4,
                1, 2, 6, 1, 6, 5,
                2, 3, 7, 2, 7, 6,
                3, 0, 4, 3, 4, 7,
            ];
            return _engine.CreateMesh(vertices.MoveToImmutable(), [.. t], mould.Mesh.Metadata).Value;
        }

        var below = Prism(minZ - 5.0, level - (gap / 2));
        var above = Prism(level + (gap / 2), maxZ + 5.0);
        var slab = Prism(level - (gap / 2), level + (gap / 2));

        var clock = Stopwatch.StartNew();
        var lower = _engine.Booleans.Intersect(mould.Mesh, below);
        var upper = _engine.Booleans.Intersect(mould.Mesh, above);
        var kerf = _engine.Booleans.Intersect(mould.Mesh, slab);
        long ms = clock.ElapsedMilliseconds;

        double mouldVolume = PartingPieces.Volume(mould.Mesh);
        foreach (var (name, half) in new[] { ("lower", lower), ("upper", upper), ("kerf", kerf) })
        {
            if (half.IsFailure) { _out.WriteLine($"  {name}: FAILED {half.Error.Description}"); continue; }

            var topology = _engine.Evaluators.ValidateTopology(half.Value).Value;
            var parts = _engine.Evaluators.SeparateComponents(half.Value).Value;
            _out.WriteLine(
                $"  {name}: {100.0 * PartingPieces.Volume(half.Value) / mouldVolume:F2}% of the mould, {half.Value.TriangleCount} tris, " +
                $"watertight {topology.IsWatertight} (open {topology.BoundaryEdgeCount}, shared {topology.NonManifoldEdgeCount}), manifold {topology.IsManifold}, " +
                $"{parts.Length} component(s) [{string.Join(", ", parts.Select(c => $"{100.0 * PartingPieces.Volume(c) / mouldVolume:F2}%"))}]");
        }

        if (lower.IsSuccess && upper.IsSuccess && kerf.IsSuccess)
            _out.WriteLine(
                $"  volume error {mouldVolume - PartingPieces.Volume(lower.Value) - PartingPieces.Volume(upper.Value) - PartingPieces.Volume(kerf.Value):F4} mm3 of {mouldVolume:F0}; three booleans {ms} ms");
    }

    /// <summary>
    /// The height-field split of one saved mould, stage by stage, with what each stage cost and what
    /// the checked route makes of it. FABOLUS_HEIGHTFIELD_CELL, FABOLUS_HEIGHTFIELD_SLOPE and
    /// FABOLUS_HEIGHTFIELD_HOLD (0 or 1) override the grid spacing, the slope limit and whether the line
    /// is held, for trying a setting without recording an attempt.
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
    public void HeightFieldSplit(string file)
    {
        var workspace = new ImportMesh(_engine).Execute(Workspace.CreateEmpty(), Asset(file)).Value;
        var mould = MouldMesh.Create(workspace.GetActiveMesh().Value, workspace.GetActiveRecord().Value).Value;
        var body = _sut.GetBodyMesh(mould).Value;
        var line = _sut.GeneratePartingLineFromBody(body, new PartingLineParameters
        {
            Source = PartingLineSource.ExtrusionBorder,
            PullDirection = Vector3.UnitY,
        }).Value;

        // FABOLUS_HEIGHTFIELD_AXIS: "field" for the axis chosen for a height field, "loft" for the one
        // chosen for the loft; anything else is the line's own best-fit normal, as in the recipe.
        string axisFor = Environment.GetEnvironmentVariable("FABOLUS_HEIGHTFIELD_AXIS")?.Trim().ToLowerInvariant() ?? "";
        var recipe = PartingMeshParameters.Default with
        {
            AxisSource = axisFor is "field" or "loft" ? PartingMeshAxisSource.LineFootprint : PartingMeshAxisSource.PartingLine,
            AxisFit = PartingAxisOptions.Default with
            {
                Objective = axisFor == "field" ? PartingAxisObjective.HeightField : PartingAxisObjective.Loft,
            },
            Axis = Vector3.UnitY,
            Sweep = PartingMeshSweep.HeightField,
            SplitMethod = PartingSplitMethod.ShiftedHalfSpaces,
            Verification = PartingSplitVerification.Checked,
            HeightFieldCellMm = Setting("FABOLUS_HEIGHTFIELD_CELL", 1.0),
            HeightFieldMaxSlopeDeg = Setting("FABOLUS_HEIGHTFIELD_SLOPE", 90.0),
            HeightFieldHoldLine = Setting("FABOLUS_HEIGHTFIELD_HOLD", 1.0) != 0.0,
            HeightFieldLineToleranceMm = Setting("FABOLUS_HEIGHTFIELD_LINE_TOLERANCE", -1.0) is var tolerance && tolerance < 0.0 ? null : tolerance,
        };
        var resolved = PartingMeshFeature.ResolveAxis(line, recipe).Value;
        var axis = resolved.Axis.Normalize();
        var along = PartingAxisFit.Score(line, axis);
        _out.WriteLine(
            $"=== {file}: axis {along.TiltDeg:F1} deg off the fitted normal; line crossings {along.FootprintCrossings} (+{along.FootprintOverlaps} loop over loop), " +
            $"{along.SteepLengthMm:F0} mm past 45 deg, steepest {along.SteepestClimbDeg:F0} deg");

        var clock = Stopwatch.StartNew();
        var built = _sut.GenerateFlangeSurface(line, [], resolved, body);
        long surfaceMs = clock.ElapsedMilliseconds;
        if (built.IsFailure)
        {
            _out.WriteLine($"=== {file}: surface FAILED - {built.Error.Description}");
            return;
        }

        var grid = HeightFieldParting.Read(built.Value, axis).Value;
        double steepest = 0.0;
        for (int j = 0; j < grid.Nv; j++)
            for (int i = 0; i < grid.Nu; i++)
            {
                double h = grid.Heights[(j * grid.Nu) + i];
                if (i + 1 < grid.Nu) steepest = Math.Max(steepest, Math.Abs(grid.Heights[(j * grid.Nu) + i + 1] - h));
                if (j + 1 < grid.Nv) steepest = Math.Max(steepest, Math.Abs(grid.Heights[((j + 1) * grid.Nu) + i] - h));
            }

        var realised = HeightFieldParting.RealisedLine(grid, body.Mesh);
        var traced = line.Loops.SelectMany(l => Enumerable.Range(0, l.Count).Select(i => (P: l[i], Q: l[(i + 1) % l.Count]))).ToList();
        double length = 0.0, off = 0.0, worst = 0.0;
        foreach (var (p, q) in realised)
        {
            var mid = (p + q) * 0.5;
            double d = traced.Min(t => SegmentDistance(mid, t.P, t.Q));
            double l = p.DistanceTo(q);
            length += l;
            off += l * d;
            worst = Math.Max(worst, d);
        }

        _out.WriteLine(
            $"=== {file}: grid {grid.Nu} x {grid.Nv} at {grid.Cell:F2} mm, surface {surfaceMs} ms, " +
            $"heights {grid.Heights.Min():F1}..{grid.Heights.Max():F1}, steepest edge {Math.Atan(steepest / grid.Cell) * 180.0 / Math.PI:F0} deg");
        _out.WriteLine(
            $"  realised line {length:F0} mm in {realised.Count} segments against a traced {traced.Sum(t => t.P.DistanceTo(t.Q)):F0} mm; " +
            $"off the traced line by mean {(length > 0 ? off / length : 0):F2} mm, max {worst:F2} mm");

        // The mating face as the scorecard takes it: the facets outside the body and inside the mould.
        var vs = built.Value.Vertices;
        var ts = built.Value.Triangles;
        var centres = System.Collections.Immutable.ImmutableArray.CreateBuilder<Vector3>(ts.Length / 3);
        var slopes = new (double Deg, double Area)[ts.Length / 3];
        for (int f = 0; f < slopes.Length; f++)
        {
            Vector3 a = vs[ts[3 * f]], b = vs[ts[(3 * f) + 1]], c = vs[ts[(3 * f) + 2]];
            centres.Add((a + b + c) / 3.0);
            var cross = (b - a).Cross(c - a);
            slopes[f] = (Math.Acos(Math.Clamp(Math.Abs(cross.Dot(axis)) / cross.Length, 0.0, 1.0)) * 180.0 / Math.PI, 0.5 * cross.Length);
        }

        var all = centres.MoveToImmutable();
        var toBody = _engine.Spatial.IndexFor(body.Mesh).Value.SignedDistances(all);
        var toMould = _engine.Spatial.IndexFor(mould.Mesh).Value.SignedDistances(all);
        var mating = Enumerable.Range(0, slopes.Length).Where(f => toMould[f] < 0.0 && toBody[f] > 0.0)
            .Select(f => slopes[f]).OrderBy(x => x.Deg).ToList();
        double matingArea = mating.Sum(x => x.Area);
        double At(double share)
        {
            double seen = 0.0;
            foreach (var (deg, area) in mating)
            {
                seen += area;
                if (seen >= share * matingArea) return deg;
            }

            return mating.Count == 0 ? 0.0 : mating[^1].Deg;
        }

        _out.WriteLine(
            $"  mating face {matingArea:F0} mm2: slope median {At(0.5):F1}, p90 {At(0.9):F1}, max {(mating.Count == 0 ? 0.0 : mating[^1].Deg):F1} deg, " +
            $"{100.0 * mating.Where(x => x.Deg > 45.0).Sum(x => x.Area) / Math.Max(matingArea, 1e-9):F1}% past 45 deg; " +
            $"line off by more than 1 mm over {100.0 * realised.Where(sg => traced.Min(t => SegmentDistance((sg.P + sg.Q) * 0.5, t.P, t.Q)) > 1.0).Sum(sg => sg.P.DistanceTo(sg.Q)) / Math.Max(length, 1e-9):F1}% of its length");

        clock.Restart();
        var cut = _sut.SplitHeightFieldVerified(mould, built.Value, body, resolved);
        long cutMs = clock.ElapsedMilliseconds;
        double mouldVolume = PartingPieces.Volume(mould.Mesh);
        _out.WriteLine(cut.IsFailure
            ? $"  checked split REFUSED in {cutMs} ms: {cut.Error.Code} - {cut.Error.Description}"
            : $"  checked split in {cutMs} ms: {100.0 * PartingPieces.Volume(cut.Value.Positive) / mouldVolume:F1}% / " +
              $"{100.0 * PartingPieces.Volume(cut.Value.Negative) / mouldVolume:F1}%, warnings [{string.Join(", ", cut.Value.Report.Warnings.Select(w => w.Code))}]");

        if (cut.IsSuccess) return;

        var halves = _sut.SplitMouldByHalfSpaces(mould, built.Value, resolved);
        if (halves.IsFailure)
        {
            _out.WriteLine($"  unchecked halves FAILED: {halves.Error.Description}");
            return;
        }

        foreach (var (name, half) in new[] { ("lower", halves.Value.Positive), ("upper", halves.Value.Negative) })
        {
            var parts = _engine.Evaluators.SeparateComponents(half).Value;
            _out.WriteLine($"  {name}: {parts.Length} component(s) [" + string.Join(", ", parts
                .OrderByDescending(PartingPieces.Volume)
                .Select(c => $"{100.0 * PartingPieces.Volume(c) / mouldVolume:F3}%{(PartingPieces.IsSpeck(c) ? " speck" : "")}")) + "]");
        }
    }

    private static double Setting(string name, double fallback) =>
        double.TryParse(Environment.GetEnvironmentVariable(name), System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out double value) ? value : fallback;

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
