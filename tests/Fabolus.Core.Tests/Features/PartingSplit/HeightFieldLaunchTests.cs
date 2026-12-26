using Fabolus.Core.Features.MeshIO;
using Fabolus.Core.Features.Moulds;
using Fabolus.Core.Geometry.Metadata;
using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Tests.Diagnostics;
using Fabolus.Tests.Fixtures;
using FluentAssertions;
using Xunit;
using Xunit.Abstractions;

namespace Fabolus.Core.Tests.Features.PartingSplit;

/// <summary>
/// The height-field surface asked to leave the parting line at a slope: that it does, from the line
/// itself and not from a cell away; that it is tilted as far as leaves a half seventy-five degrees
/// against its cavity and no further, and not at all where the skin leaves that already; that what
/// it rises by is given back when that is asked; that it is asked only where there is mould to tilt
/// into; and that it is asked the same way all along the line, however coarsely the body is faceted.
/// </summary>
[Collection("GeometryEngine collection")]
public class HeightFieldLaunchTests
{
    private const double Radius = 30.0, High = 60.0;

    private readonly IGeometryEngine _engine;
    private readonly GeometryEngineFixture _fixture;
    private readonly ITestOutputHelper _out;
    private readonly PartingMeshFeature _sut;

    public HeightFieldLaunchTests(GeometryEngineFixture fixture, ITestOutputHelper output)
    {
        _fixture = fixture;
        _engine = fixture.Engine;
        _out = output;
        _sut = new PartingMeshFeature(_engine);
    }

    /// <summary>The slope, the reach and the length the rise is given back over that the view asks for: PartingSplitViewModel.HeightFieldLaunchDeg, HeightFieldLaunchReachMm and HeightFieldLaunchBackMm.</summary>
    private const double ViewDeg = 45.0, ViewReachMm = 4.0, ViewBackMm = 6.0;

    private static double Ring(double latitudeDeg) => Radius * Math.Cos(latitudeDeg * Math.PI / 180.0);

    private static double Height(double latitudeDeg) => Radius * Math.Sin(latitudeDeg * Math.PI / 180.0);

    private static double Tan(double deg) => Math.Tan(deg * Math.PI / 180.0);

    private static HeightFieldOptions Asked(double deg, double reachMm, double backMm = 0.0) =>
        HeightFieldOptions.Default with { OnLine = true, LaunchDeg = deg, LaunchReachMm = reachMm, LaunchBackMm = backMm };

    /// <summary>
    /// A circle of latitude on a sphere, its points about a millimetre apart. At sixty degrees the
    /// skin lies thirty degrees off level: a surface that leaves this line level leaves the lower half
    /// a thirty-degree wedge against its cavity all the way round. At twelve it lies seventy-eight
    /// off level, and a level surface leaves an edge that needs nothing done to it.
    /// </summary>
    private static PartingLine Circle(double latitudeDeg)
    {
        int points = (int)Math.Round(2.0 * Math.PI * Ring(latitudeDeg));
        return new([Enumerable.Range(0, points).Select(k =>
        {
            double t = 2.0 * Math.PI * k / points;
            return new Vector3(Ring(latitudeDeg) * Math.Cos(t), Ring(latitudeDeg) * Math.Sin(t), Height(latitudeDeg));
        })]);
    }

    /// <summary>The surface over a sphere of <paramref name="segments"/> faces round: 96 is faces two millimetres across, 24 is eight.</summary>
    private HeightFieldGrid Solved(HeightFieldOptions options, double latitudeDeg = High, int segments = 96, IMesh? mould = null)
    {
        var sphere = _engine.Generators.GenerateSphere(Vector3.Zero, Radius, segments).Value;
        var solved = HeightFieldParting.Solve(_engine, Circle(latitudeDeg), sphere, mould, Vector3.UnitZ, options);
        solved.IsSuccess.Should().BeTrue(solved.IsFailure ? solved.Error.Description : "");
        return solved.Value;
    }

    /// <summary>The surface's heights round the circle <paramref name="away"/> mm outside the line, less the line's own.</summary>
    private static double[] Round(HeightFieldGrid grid, double away, double latitudeDeg = High)
    {
        double radius = Ring(latitudeDeg) + away;
        int samples = (int)Math.Ceiling(2.0 * Math.PI * radius / 0.25);
        return Enumerable.Range(0, samples)
            .Select(k => 2.0 * Math.PI * k / samples)
            .Select(t => grid.HeightAt(
                (radius * Math.Cos(t) * grid.U.X) + (radius * Math.Sin(t) * grid.U.Y),
                (radius * Math.Cos(t) * grid.V.X) + (radius * Math.Sin(t) * grid.V.Y)) - Height(latitudeDeg))
            .ToArray();
    }

    private static double Rise(HeightFieldGrid grid, double away, double latitudeDeg = High) => Round(grid, away, latitudeDeg).Average();

    [Fact]
    public void Solve_AskedNoSlope_LeavesALineOverNearlyLevelSkinLevel()
    {
        // What the slope is for. Nothing asked, the surface is level a millimetre either side of the
        // line, over a skin that falls away at thirty degrees: a thirty-degree wedge of mould.
        var grid = Solved(Asked(0.0, 0.0));

        Rise(grid, 1.0).Should().BeApproximately(0.0, 0.1);
        Rise(grid, -1.0).Should().BeApproximately(0.0, 0.1);
    }

    [Fact]
    public void Solve_AskedASlopeAtTheLine_LeavesTheLineAtTheSlopeThatMakesTheEdgeSeventyFiveDegrees_FromTheFirstCell()
    {
        var grid = Solved(Asked(60.0, 4.0));
        double out1 = Rise(grid, 1.0), in1 = Rise(grid, -1.0), out2 = Rise(grid, 2.0);
        _out.WriteLine($"up to 60 deg over 4 mm: {in1:F2} mm a millimetre inside the line, {out1:F2} mm a millimetre outside, {out2:F2} mm at two");

        // Up toward the side the lower skin is on, which here is outward, and down on the other: the
        // one plane through the line. The skin falls away at thirty degrees, so forty-five more makes
        // the seventy-five, and a millimetre out the surface has risen by the tangent of that.
        out1.Should().BeApproximately(Tan(45.0), 0.12, "the corners of the cells the line passes through are no longer held at the line's height");
        in1.Should().BeApproximately(-Tan(45.0), 0.12);
        out2.Should().BeInRange(1.6 * Tan(45.0), 2.1 * Tan(45.0));
    }

    [Theory]
    [InlineData(10.0)]
    [InlineData(20.0)]
    public void Solve_AskedASlopeAtTheLine_IsNoSteeperThanAllowed_WhateverTheSkinWouldTake(double deg)
    {
        // Seventy-five degrees against this skin would take forty-five. The surface is tilted as far as it was allowed.
        var grid = Solved(Asked(deg, 4.0));

        Rise(grid, 1.0).Should().BeApproximately(Tan(deg), 0.06);
    }

    [Fact]
    public void Solve_AskedASlope_OverASkinThatFallsAwayAtSixtyDegrees_TiltsByTheFifteenThatAreMissing()
    {
        var grid = Solved(Asked(45.0, 4.0), 30.0);
        double out1 = Rise(grid, 1.0, 30.0);
        _out.WriteLine($"a skin at 60 deg: {out1:F2} mm a millimetre outside the line");

        out1.Should().BeApproximately(Tan(15.0), 0.07);
    }

    [Fact]
    public void Solve_AskedASlope_OverASkinThatStandsSeventyFiveDegreesToALevelSurfaceAlready_IsNotTilted()
    {
        // Every degree of tilt is height one half gives up beside the line. An edge of seventy-eight
        // degrees has nothing to gain from it.
        const double latitude = 12.0;
        var left = Solved(Asked(0.0, 0.0), latitude);
        var asked = Solved(Asked(45.0, 4.0), latitude);
        double apart1 = Rise(asked, 1.0, latitude) - Rise(left, 1.0, latitude), apart6 = Rise(asked, 6.0, latitude) - Rise(left, 6.0, latitude);
        _out.WriteLine($"a skin at 78 deg: {apart1:F3} mm apart a millimetre outside the line, {apart6:F3} mm at six");

        Math.Abs(apart1).Should().BeLessThan(0.05);
        Math.Abs(apart6).Should().BeLessThan(0.05);
    }

    [Fact]
    public void Solve_AskedASlopeAtTheLine_LetsItGoByTheReach_AndKeepsWhatItRose()
    {
        var grid = Solved(Asked(30.0, 4.0));
        double at5 = Rise(grid, 5.0), at9 = Rise(grid, 9.0);
        _out.WriteLine($"up to 30 deg over 4 mm: {at5:F2} mm at five millimetres, {at9:F2} mm at nine");

        // In full for the first cell, then eased to nothing at four millimetres: two and a half
        // millimetres' worth of the slope at the most. Past the reach the surface is the membrane
        // again, and nothing brings it back down: the rise is what the half on that side gives up at
        // its thin end, and what moves the face at every channel it passes.
        at5.Should().BeInRange(2.0 * Tan(30.0), 2.6 * Tan(30.0));
        Math.Abs(at9 - at5).Should().BeLessThan(0.15);
    }

    [Fact]
    public void Solve_AskedASlopeAndToGiveTheRiseBack_IsTheSurfaceWithNoSlopeAsked_AwayFromTheLine()
    {
        var left = Solved(Asked(0.0, 0.0));
        var kept = Solved(Asked(ViewDeg, ViewReachMm));
        var given = Solved(Asked(ViewDeg, ViewReachMm, ViewBackMm));
        double near = Rise(given, 1.0), top = Rise(given, ViewReachMm), far = Rise(given, ViewReachMm + (4.0 * ViewBackMm)) - Rise(left, ViewReachMm + (4.0 * ViewBackMm));
        double keptFar = Rise(kept, ViewReachMm + (4.0 * ViewBackMm)) - Rise(left, ViewReachMm + (4.0 * ViewBackMm));
        _out.WriteLine(
            $"up to {ViewDeg} deg over {ViewReachMm} mm, given back over {ViewBackMm}: {near:F2} mm a millimetre outside the line, {top:F2} mm at the reach, " +
            $"{far:F3} mm above the surface with no slope asked four lengths further out; kept, {keptFar:F2} mm above it there");

        // Beside the line it is tilted, most of the way to what was asked: the spring that brings it
        // back pulls on the tilt as well. Four lengths out it is the surface it would have been.
        near.Should().BeGreaterThan(0.6 * Tan(ViewDeg));
        top.Should().BeGreaterThan(near);
        Math.Abs(far).Should().BeLessThan(0.06);
        keptFar.Should().BeGreaterThan(0.8);
    }

    [Fact]
    public void Solve_AskedASlope_OverABodyWithFacesManyMillimetresAcross_LeavesTheLineTheSameWayAllTheWayRound()
    {
        // Which side of the line the lower skin is on has to be read off the body, and a body with
        // faces eight millimetres across has few of them near any one point of the line.
        const int segments = 24;
        var grid = Solved(Asked(45.0, 4.0), segments: segments);
        var inside = Round(grid, -1.5);
        var outside = Round(grid, 1.5);
        _out.WriteLine(
            $"{segments} segments: 1.5 mm outside the line the face is {outside.Min():F2} to {outside.Max():F2} mm above it, " +
            $"1.5 mm inside {inside.Min():F2} to {inside.Max():F2}");

        outside.Min().Should().BeGreaterThan(0.3);
        inside.Max().Should().BeLessThan(-0.3);
    }

    [Fact]
    public void Solve_AskedASlopeAtTheLine_StillHasEveryPointOfTheLineAsAVertexAtItsHeight()
    {
        var line = Circle(High);
        var grid = Solved(Asked(ViewDeg, ViewReachMm, ViewBackMm));
        var mesh = grid.Mesh;
        mesh.Should().NotBeNull();

        foreach (var p in line.Loops[0])
        {
            int at = Enumerable.Range(0, mesh!.H.Length)
                .FirstOrDefault(v => Math.Abs(mesh.U[v] - p.Dot(grid.U)) < 1e-9 && Math.Abs(mesh.V[v] - p.Dot(grid.V)) < 1e-9, -1);
            at.Should().BeGreaterThanOrEqualTo(0);
            mesh.H[at].Should().BeApproximately(p.Dot(grid.Axis), 1e-9);
        }
    }

    /// <summary>
    /// The angle, in degrees, between the two facets either side of every edge of the surface's mesh
    /// whose middle lies from <paramref name="from"/> to <paramref name="to"/> mm outside the line:
    /// those where the line runs with the diagonal every cell of the grid starts split along, and those
    /// where it runs against it. Round a circle the two are the same surface seen in a mirror.
    /// </summary>
    private static (double[] With, double[] Against) Folds(HeightFieldGrid grid, double from, double to)
    {
        var mesh = grid.Mesh!;
        Vector3 Normal(int t)
        {
            int a = mesh.Triangles[3 * t], b = mesh.Triangles[(3 * t) + 1], c = mesh.Triangles[(3 * t) + 2];
            var pa = new Vector3(mesh.U[a], mesh.V[a], mesh.H[a]);
            var pb = new Vector3(mesh.U[b], mesh.V[b], mesh.H[b]);
            var pc = new Vector3(mesh.U[c], mesh.V[c], mesh.H[c]);
            return (pb - pa).Cross(pc - pa).Normalize();
        }

        var first = new Dictionary<(int, int), int>();
        List<double> with = [], against = [];
        for (int t = 0; t < mesh.Triangles.Length / 3; t++)
            for (int k = 0; k < 3; k++)
            {
                int p = mesh.Triangles[(3 * t) + k], q = mesh.Triangles[(3 * t) + ((k + 1) % 3)];
                var edge = (Math.Min(p, q), Math.Max(p, q));
                if (!first.TryGetValue(edge, out int other)) { first[edge] = t; continue; }

                double u = 0.5 * (mesh.U[p] + mesh.U[q]), v = 0.5 * (mesh.V[p] + mesh.V[q]);
                double out1 = Math.Sqrt((u * u) + (v * v)) - Ring(High);
                if (out1 < from || out1 > to) continue;

                // Within thirty degrees of a diagonal of the grid, where the two differ most. The
                // line is a circle, so it runs at right angles to the bearing from its centre.
                double along = 2.0 * u * v / ((u * u) + (v * v));
                if (Math.Abs(along) < 0.5) continue;

                double fold = Math.Acos(Math.Clamp(Normal(t).Dot(Normal(other)), -1.0, 1.0)) * 180.0 / Math.PI;
                (along < 0.0 ? with : against).Add(fold);
            }

        return ([.. with], [.. against]);
    }

    [Fact]
    public void Solve_AskedASlope_SplitsTheCellsBesideTheLineAlongIt_SoTheFaceIsFoldedNoMoreWhereTheLineRunsAgainstTheGrid()
    {
        // Every cell of the grid starts split along the diagonal that runs up to the right. Where the
        // tilt eases out the face bends across the line and runs straight along it, so a cell split
        // along the diagonal that crosses the line's direction is folded, every one the same way: a
        // row of teeth beside the line wherever it runs down to the right, and none where it runs up.
        var grid = Solved(Asked(ViewDeg, ViewReachMm, ViewBackMm));

        var (with, against) = Folds(grid, 1.5, ViewReachMm);
        with.Should().NotBeEmpty();
        against.Should().NotBeEmpty();
        double Worst(double[] folds) => folds.OrderBy(f => f).ElementAt((int)(0.95 * (folds.Length - 1)));
        _out.WriteLine($"the sharpest twentieth of the folds beside the line: {Worst(with):F1} deg where it runs with the grid's diagonal ({with.Length} edges), " +
            $"{Worst(against):F1} deg where it runs against it ({against.Length}); mean {with.Average():F1} and {against.Average():F1}");

        Worst(against).Should().BeLessThan(1.25 * Worst(with));
        against.Average().Should().BeLessThan(1.25 * with.Average());
    }

    /// <summary>A block round the sphere with its top <paramref name="overMm"/> over the line, and fifteen millimetres of it or more every other way.</summary>
    private IMesh Block(double overMm) => _engine.Generators.GenerateBox(
        new Vector3(-Radius - 15.0, -Radius - 15.0, -Radius - 15.0), new Vector3(Radius + 15.0, Radius + 15.0, Height(High) + overMm)).Value;

    [Fact]
    public void Solve_AskedASlope_InAMould_AsksAsMuchOfItAsThereIsMouldOverTheLineToTiltInto()
    {
        HeightFieldGrid In(double overMm, bool asked) => Solved(
            (asked ? Asked(ViewDeg, ViewReachMm, ViewBackMm) : Asked(0.0, 0.0)) with { LeaveSquare = true }, mould: Block(overMm));

        // Two millimetres of mould over the line, as a mould with a wall of two has: what the tilt
        // lifts the face by would come out of those two. Nothing is asked, and the surface is the
        // one it is with no slope asked, to the last digit.
        In(2.0, asked: true).Heights.Should().Equal(In(2.0, asked: false).Heights);

        // Twelve: all of it. Seven, half way between too little and enough: half of it.
        double full = Rise(In(12.0, asked: true), 1.0) - Rise(In(12.0, asked: false), 1.0);
        double half = Rise(In(7.0, asked: true), 1.0) - Rise(In(7.0, asked: false), 1.0);
        _out.WriteLine($"a millimetre outside the line the face is lifted {full:F2} mm with twelve millimetres of mould over the line, {half:F2} mm with seven, none with two");

        full.Should().BeGreaterThan(0.3);
        half.Should().BeInRange(0.3 * full, 0.7 * full);
    }

    private static PartingMeshParameters Recipe(bool asked) => PartingMeshParameters.Default with
    {
        AxisSource = PartingMeshAxisSource.PartingLine,
        Sweep = PartingMeshSweep.HeightField,
        SplitMethod = PartingSplitMethod.ShiftedHalfSpaces,
        Verification = PartingSplitVerification.Checked,
        HeightFieldOnLine = true,
        HeightFieldLeaveSquare = true,
        HeightFieldLaunchDeg = asked ? ViewDeg : 0.0,
        HeightFieldLaunchReachMm = asked ? ViewReachMm : 0.0,
        HeightFieldLaunchBackMm = asked ? ViewBackMm : 0.0,
        Axis = Vector3.UnitY,
    };

    private static readonly PartingLineParameters Line = new()
    {
        Source = PartingLineSource.ExtrusionBorder, PullDirection = Vector3.UnitY,
        Fairing = PartingLineFairingOptions.Default with { BackwardStepMm = 1.0 },
    };

    [Theory]
    [InlineData("ear.3mf")]
    [InlineData("chin.3mf")]
    public void CheckedSplit_OfASavedMould_WithTheSlopeTheViewAsks_ReturnsTwoHalvesWithNothingToWarnOf(string file)
    {
        // The saved moulds have a wall of two millimetres: the slope is asked only along what of the
        // line has more of the mould round it than that, and the split is checked as it was.
        var mould = SavedMoulds.Mould(SavedMoulds.Open(_engine, _fixture.GetAssetPath("3mf/" + file)).Value).Value;

        var cut = _sut.CutMouldReporting(mould, Line, Recipe(asked: true));

        cut.IsSuccess.Should().BeTrue(cut.IsFailure ? cut.Error.Description : "");
        cut.Value.Report.WasChecked.Should().BeTrue();
        cut.Value.Report.Warnings.Should().BeEmpty();
        _engine.Evaluators.SeparateComponents(cut.Value.Mesh).Value.Should().HaveCount(2);
    }

    [Fact]
    public void CheckedSplit_OfChinInAMouldWithAWallOfSixteenMillimetres_WithTheSlopeTheViewAsks_ReturnsTwoHalvesWithNothingToWarnOf()
    {
        // Chin is the body the slope is for: its skin lies nearly level across half its line.
        var workspace = new ImportMesh(_engine).Execute(Workspace.CreateEmpty(), _fixture.GetAssetPath("3mf/chin.3mf")).Value;
        var record = workspace.GetActiveRecord().Value;
        var body = MouldMesh.Create(workspace.GetActiveMesh().Value, record).Value.RecoverBody(_engine).Value;
        var thick = record.MouldDefinition() switch
        {
            ConcaveMouldDefinition concave => concave with { OffsetXY = 16.0, OffsetBottom = 16.0, OffsetTop = 16.0 },
            var other => other!,
        };
        var mould = MouldMesh.Create(thick.Apply(_engine, body).Value, record).Value;

        var left = _sut.CutMouldReporting(mould, Line, Recipe(asked: false));
        var asked = _sut.CutMouldReporting(mould, Line, Recipe(asked: true));

        asked.IsSuccess.Should().BeTrue(asked.IsFailure ? asked.Error.Description : "");
        asked.Value.Report.WasChecked.Should().BeTrue();
        asked.Value.Report.Warnings.Should().BeEmpty();
        _engine.Evaluators.SeparateComponents(asked.Value.Mesh).Value.Should().HaveCount(2);

        // And here there is room, so it is not the cut it was.
        left.IsSuccess.Should().BeTrue(left.IsFailure ? left.Error.Description : "");
        asked.Value.Mesh.Vertices.Should().NotEqual(left.Value.Mesh.Vertices);
    }
}
