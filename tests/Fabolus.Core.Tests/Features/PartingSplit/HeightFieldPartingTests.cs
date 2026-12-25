using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Tests.Diagnostics;
using Fabolus.Tests.Fixtures;
using FluentAssertions;
using Xunit;

namespace Fabolus.Core.Tests.Features.PartingSplit;

/// <summary>
/// The parting surface as a height field over the axis plane, and the mould cut a half at a time with
/// solids built from it.
///
/// <para>
/// What is pinned here is what the sweep is for. The solver stays between the limits it is given and
/// is level where nothing limits it; with a slope limit it lets go of a step it could only climb
/// steeply. The kerf and the two tools are closed solids that do not cross themselves however steep
/// the surface is, which is the thing a cutter thickened along its normals cannot promise. And a saved
/// mould cut this way comes back as two halves that pass every gate with nothing to warn of.
/// </para>
/// </summary>
[Collection("GeometryEngine collection")]
public class HeightFieldPartingTests
{
    private readonly IGeometryEngine _engine;
    private readonly GeometryEngineFixture _fixture;
    private readonly PartingMeshFeature _sut;

    public HeightFieldPartingTests(GeometryEngineFixture fixture)
    {
        _fixture = fixture;
        _engine = fixture.Engine;
        _sut = new PartingMeshFeature(_engine);
    }

    private static PartingLineParameters Line => new()
    {
        Source = PartingLineSource.ExtrusionBorder,
        PullDirection = Vector3.UnitY,
    };

    private static PartingMeshParameters Recipe => PartingMeshParameters.Default with
    {
        AxisSource = PartingMeshAxisSource.PartingLine,
        Sweep = PartingMeshSweep.HeightField,
        SplitMethod = PartingSplitMethod.ShiftedHalfSpaces,
        Verification = PartingSplitVerification.Checked,
        Axis = Vector3.UnitY,
    };

    private MouldMesh Mould(string file) =>
        SavedMoulds.Mould(SavedMoulds.Open(_engine, _fixture.GetAssetPath("3mf/" + file)).Value).Value;

    /// <summary>A grid of 33 by 33 nodes a millimetre apart over the plane across Z, every height zero.</summary>
    private static HeightFieldGrid Flat(int nodes = 33)
    {
        var (u, v) = HeightFieldParting.Frame(Vector3.UnitZ);
        return new HeightFieldGrid
        {
            Axis = Vector3.UnitZ, U = u, V = v, U0 = -16.0, V0 = -16.0, Cell = 1.0, Nu = nodes, Nv = nodes,
            Heights = new double[nodes * nodes],
        };
    }

    private static HeightFieldLimits NoLimits(HeightFieldGrid grid)
    {
        var top = new double[grid.Heights.Length];
        var bottom = new double[grid.Heights.Length];
        Array.Fill(top, double.PositiveInfinity);
        Array.Fill(bottom, double.NegativeInfinity);
        return new HeightFieldLimits { Top = top, Bottom = bottom };
    }

    private static double SteepestDeg(HeightFieldGrid grid)
    {
        double steepest = 0.0;
        for (int j = 0; j < grid.Nv; j++)
            for (int i = 0; i < grid.Nu; i++)
            {
                double h = grid.Heights[(j * grid.Nu) + i];
                if (i + 1 < grid.Nu) steepest = Math.Max(steepest, Math.Abs(grid.Heights[(j * grid.Nu) + i + 1] - h));
                if (j + 1 < grid.Nv) steepest = Math.Max(steepest, Math.Abs(grid.Heights[((j + 1) * grid.Nu) + i] - h));
            }

        return Math.Atan(steepest / grid.Cell) * 180.0 / Math.PI;
    }

    [Fact]
    public void Solve_WithNothingToLimitIt_StaysLevelWhereItStarted()
    {
        var layout = Flat();

        var solved = HeightFieldParting.Solve(layout, NoLimits(layout), HeightFieldOptions.Default, start: 3.5);

        solved.Heights.Should().OnlyContain(h => Math.Abs(h - 3.5) < 1e-9);
    }

    [Fact]
    public void Solve_StaysUnderEveryCeilingAndOverEveryFloor()
    {
        // A slab of "body" 6 mm thick over the middle of the grid, tilted so its skins are not level.
        var layout = Flat();
        var limits = NoLimits(layout);
        for (int j = 8; j <= 24; j++)
            for (int i = 8; i <= 24; i++)
            {
                double mid = 0.4 * (i - 16);
                limits.Top[(j * layout.Nu) + i] = mid + 3.0;
                limits.Bottom[(j * layout.Nu) + i] = mid - 3.0;
            }

        var solved = HeightFieldParting.Solve(layout, limits, HeightFieldOptions.Default, start: 0.0);

        for (int n = 0; n < solved.Heights.Length; n++)
        {
            solved.Heights[n].Should().BeLessThanOrEqualTo(limits.Top[n] + 1e-9);
            solved.Heights[n].Should().BeGreaterThanOrEqualTo(limits.Bottom[n] - 1e-9);
        }
    }

    [Fact]
    public void Solve_PassesThroughALineGivenAsACeilingAndAFloorAtOneHeight()
    {
        // A ring of nodes pinned to a tilted plane, as a parting line is: ceiling and floor together.
        var layout = Flat();
        var limits = NoLimits(layout);
        var pinned = new List<int>();
        for (int j = 0; j < layout.Nv; j++)
            for (int i = 0; i < layout.Nu; i++)
            {
                double r = Math.Sqrt(((i - 16) * (i - 16)) + ((j - 16) * (j - 16)));
                if (Math.Abs(r - 9.0) > 0.6) continue;
                limits.Top[(j * layout.Nu) + i] = limits.Bottom[(j * layout.Nu) + i] = 0.3 * (i - 16);
                pinned.Add((j * layout.Nu) + i);
            }

        var solved = HeightFieldParting.Solve(layout, limits, HeightFieldOptions.Default, start: 0.0);

        pinned.Should().NotBeEmpty();
        foreach (int n in pinned) solved.Heights[n].Should().BeApproximately(limits.Top[n], 1e-9);
    }

    [Fact]
    public void Solve_NotHeldToTheLine_LetsGoOfAStepItCouldOnlyClimbSteeply()
    {
        // Two blocks pinned 12 mm apart in height with two cells between them: held to both, the
        // surface has to climb at 80 degrees across the gap.
        var layout = Flat();
        var limits = NoLimits(layout);
        for (int j = 10; j <= 22; j++)
            for (int i = 6; i <= 26; i++)
            {
                if (i is 15 or 16 or 17) continue;
                limits.Top[(j * layout.Nu) + i] = limits.Bottom[(j * layout.Nu) + i] = i < 16 ? 0.0 : 12.0;
            }

        var held = HeightFieldParting.Solve(layout, limits, HeightFieldOptions.Default, start: 6.0);
        var charged = HeightFieldParting.Solve(layout, limits, HeightFieldOptions.Default with { MaxSlopeDeg = 45.0 }, start: 6.0);
        var eased = HeightFieldParting.Solve(
            layout, limits, HeightFieldOptions.Default with { MaxSlopeDeg = 45.0, HoldLine = false }, start: 6.0);

        SteepestDeg(held).Should().BeGreaterThan(70.0, "holding to both blocks leaves no room to climb gently");
        SteepestDeg(eased).Should().BeLessThan(52.0, "a slope limit is charged heavily past its angle");

        int left = Enumerable.Range(0, eased.Heights.Length)
            .Count(n => !double.IsInfinity(limits.Top[n]) && Math.Abs(eased.Heights[n] - limits.Top[n]) > 0.05);
        left.Should().BeGreaterThan(0, "the only way to flatten the step is to leave some of what was pinned");
        foreach (var kept in new[] { held, charged })
            Enumerable.Range(0, kept.Heights.Length)
                .Count(n => !double.IsInfinity(limits.Top[n]) && Math.Abs(kept.Heights[n] - limits.Top[n]) > 1e-9)
                .Should().Be(0, "held to the line, nothing pinned is ever left, whatever slope is charged");
    }

    [Fact]
    public void Surface_ReadBack_IsTheGridItWasBuiltFrom()
    {
        var grid = Steep();

        var surface = HeightFieldParting.Surface(_engine, grid);
        surface.IsSuccess.Should().BeTrue();
        var read = HeightFieldParting.Read(surface.Value, grid.Axis);

        read.IsSuccess.Should().BeTrue(read.IsFailure ? read.Error.Description : "");
        read.Value.Nu.Should().Be(grid.Nu);
        read.Value.Nv.Should().Be(grid.Nv);
        read.Value.Cell.Should().BeApproximately(grid.Cell, 1e-9);
        for (int n = 0; n < grid.Heights.Length; n++)
            read.Value.Heights[n].Should().BeApproximately(grid.Heights[n], 1e-9);
    }

    [Fact]
    public void Read_OfAMeshThatIsNotTheSweepsGrid_IsRefused()
    {
        var box = _engine.Generators.GenerateBox(new Vector3(-5, -5, -5), new Vector3(5, 5, 5)).Value;

        var read = HeightFieldParting.Read(box, Vector3.UnitZ);

        read.IsFailure.Should().BeTrue();
        read.Error.Should().Be(HeightFieldParting.NotAHeightFieldSurface);
    }

    [Fact]
    public void KerfAndTools_OfASurfaceFarSteeperThanTheGapIsWide_AreCleanClosedSolids()
    {
        // Ridges 8 mm high every 6 mm: faces at 80 degrees, cut with a 0.1 mm gap. Thickened along its
        // normals a surface like this crosses itself at every crest.
        var grid = Steep();
        var surface = HeightFieldParting.Surface(_engine, grid).Value;
        const double gap = 0.1;

        var kerf = HeightFieldParting.Slab(_engine, surface, grid.Axis, gap);
        var tools = HeightFieldParting.Tools(_engine, surface, grid.Axis, gap, floor: -20.0, ceiling: 20.0);

        kerf.IsSuccess.Should().BeTrue(kerf.IsFailure ? kerf.Error.Description : "");
        tools.IsSuccess.Should().BeTrue(tools.IsFailure ? tools.Error.Description : "");

        double footprint = (grid.Nu - 1) * grid.Cell * (grid.Nv - 1) * grid.Cell;
        foreach (var solid in new[] { kerf.Value, tools.Value.Below, tools.Value.Above })
        {
            var topology = _engine.Evaluators.ValidateTopology(solid).Value;
            topology.IsWatertight.Should().BeTrue();
            topology.IsManifold.Should().BeTrue();
            _engine.Evaluators.CountSelfIntersections(solid).Value.Should().Be(0);
        }

        PartingPieces.Volume(kerf.Value).Should().BeApproximately(footprint * gap, 1e-6 * footprint);

        // The three of them fill the block between floor and ceiling exactly, with nothing shared.
        (PartingPieces.Volume(tools.Value.Below) + PartingPieces.Volume(tools.Value.Above) + PartingPieces.Volume(kerf.Value))
            .Should().BeApproximately(footprint * 40.0, 1e-6 * footprint * 40.0);
    }

    [Fact]
    public void RealisedLine_OfALevelSurfaceThroughASphere_IsItsEquator()
    {
        var sphere = _engine.Generators.GenerateSphere(Vector3.Zero, 10.0, 48).Value;
        var grid = Flat();

        var parted = HeightFieldParting.RealisedLine(grid, sphere);

        parted.Should().NotBeEmpty();
        foreach (var (p, q) in parted)
        {
            p.Z.Should().BeApproximately(0.0, 1e-9);
            q.Z.Should().BeApproximately(0.0, 1e-9);
            p.Length.Should().BeInRange(9.9, 10.0 + 1e-9);
        }

        parted.Sum(s => s.P.DistanceTo(s.Q)).Should().BeApproximately(2.0 * Math.PI * 10.0, 0.5);
    }

    [Fact]
    public void Solve_WithNoLineTolerance_PassesThroughTheLineItself()
    {
        // A great circle of a sphere, tipped thirty degrees out of the plane across the axis: it climbs
        // and falls ten millimetres a turn, so a surface held only to the line's range within a cell is
        // visibly off it, and one held to the nearest point is not.
        var sphere = _engine.Generators.GenerateSphere(Vector3.Zero, 10.0, 48).Value;
        double tip = 30.0 * Math.PI / 180.0;
        var line = new PartingLine([Enumerable.Range(0, 96).Select(k =>
        {
            double t = 2.0 * Math.PI * k / 96;
            return new Vector3(10.0 * Math.Cos(t), 10.0 * Math.Sin(t) * Math.Cos(tip), 10.0 * Math.Sin(t) * Math.Sin(tip));
        })]);

        double Worst(double? tolerance)
        {
            var grid = HeightFieldParting.Solve(
                _engine, line, sphere, null, Vector3.UnitZ, HeightFieldOptions.Default with { LineToleranceMm = tolerance });
            grid.IsSuccess.Should().BeTrue(grid.IsFailure ? grid.Error.Description : "");
            return line.Loops[0].Max(p => Math.Abs(grid.Value.HeightAt(p.Dot(grid.Value.U), p.Dot(grid.Value.V)) - p.Z));
        }

        double exact = Worst(0.0), loose = Worst(null);
        exact.Should().BeLessThan(0.05, "every corner of a cell the line crosses is at the line's own height");
        loose.Should().BeGreaterThan(exact, "the loosest hold only keeps a node within the line's range in a cell");
    }

    [Theory]
    [InlineData("ear.3mf")]
    [InlineData("nose.3mf")]
    public void CheckedSplit_OfASavedMould_ReturnsTwoHalvesWithNothingToWarnOf(string file)
    {
        var mould = Mould(file);

        var cut = _sut.CutMouldReporting(mould, Line, Recipe);

        cut.IsSuccess.Should().BeTrue(cut.IsFailure ? cut.Error.Description : "");
        cut.Value.Report.WasChecked.Should().BeTrue();
        cut.Value.Report.Warnings.Should().BeEmpty();

        var pieces = _engine.Evaluators.SeparateComponents(cut.Value.Mesh).Value;
        pieces.Should().HaveCount(2);
        foreach (var piece in pieces)
        {
            var topology = _engine.Evaluators.ValidateTopology(piece).Value;
            topology.IsWatertight.Should().BeTrue();
            topology.IsManifold.Should().BeTrue();
        }
    }

    [Fact]
    public void Surface_OfASavedMould_IsNeverTurnedOverOrDoubledOver_AndItsCutterDoesNotCrossItself()
    {
        var mould = Mould("ear.3mf");
        var body = _sut.GetBodyMesh(mould).Value;
        var line = _sut.GeneratePartingLineFromBody(body, Line).Value;
        var resolved = PartingMeshFeature.ResolveAxis(line, Recipe).Value;

        var surface = _sut.GenerateFlangeSurface(line, [], resolved, body);
        surface.IsSuccess.Should().BeTrue(surface.IsFailure ? surface.Error.Description : "");

        var separability = PartingSeparability.OfFlange(_engine, surface.Value, body.Mesh, mould.Mesh, resolved.Axis.Normalize()).Value;
        separability.TurnedOverMm2.Should().Be(0.0);
        separability.DoubledOverMm2.Should().Be(0.0);

        var cutter = _sut.ExtrudeFlange(surface.Value, resolved).Value;
        _engine.Evaluators.ValidateTopology(cutter).Value.IsWatertight.Should().BeTrue();
        _engine.Evaluators.CountSelfIntersections(cutter).Value.Should().Be(0);
    }

    [Fact]
    public void Replay_OfACheckedRecipe_ReturnsTheSameTwoHalves()
    {
        var mould = Mould("ear.3mf");

        var halves = _sut.SplitMould(mould, Line, Recipe);

        halves.IsSuccess.Should().BeTrue(halves.IsFailure ? halves.Error.Description : "");
        double whole = PartingPieces.Volume(mould.Mesh);
        double both = PartingPieces.Volume(halves.Value.Positive) + PartingPieces.Volume(halves.Value.Negative);
        both.Should().BeInRange(0.98 * whole, whole, "the halves are the mould less a kerf a tenth of a millimetre thick");
        PartingPieces.Volume(halves.Value.Positive).Should().BeGreaterThanOrEqualTo(PartingPieces.Volume(halves.Value.Negative));
    }

    /// <summary>Ridges 8 mm high every 6 mm across a 32 mm square: far steeper than any gap is wide.</summary>
    private static HeightFieldGrid Steep()
    {
        var grid = Flat();
        for (int j = 0; j < grid.Nv; j++)
            for (int i = 0; i < grid.Nu; i++)
                grid.Heights[(j * grid.Nu) + i] = (i % 6 < 3 ? 8.0 : 0.0) * (i % 3 == 1 ? 1.0 : 0.6) + (0.2 * j);
        return grid;
    }
}
