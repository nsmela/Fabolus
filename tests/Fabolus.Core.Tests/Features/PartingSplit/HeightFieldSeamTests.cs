using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Tests.Diagnostics;
using Fabolus.Tests.Fixtures;
using FluentAssertions;
using Xunit;

namespace Fabolus.Core.Tests.Features.PartingSplit;

/// <summary>
/// The height-field surface with the parting line in it: the triangulation that carries a polyline as
/// its own edges, the surface that passes through the line exactly, and the solids and the split made
/// from a surface that is no longer a plain grid.
/// </summary>
[Collection("GeometryEngine collection")]
public class HeightFieldSeamTests
{
    private readonly IGeometryEngine _engine;
    private readonly GeometryEngineFixture _fixture;
    private readonly PartingMeshFeature _sut;

    public HeightFieldSeamTests(GeometryEngineFixture fixture)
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
        HeightFieldOnLine = true,
        Axis = Vector3.UnitY,
    };

    private static HeightFieldOptions OnLine => HeightFieldOptions.Default with { OnLine = true };

    private MouldMesh Mould(string file) =>
        SavedMoulds.Mould(SavedMoulds.Open(_engine, _fixture.GetAssetPath("3mf/" + file)).Value).Value;

    /// <summary>A great circle of a sphere of radius ten, tipped out of the plane across Z.</summary>
    private static PartingLine TippedCircle(double tipDeg, int points = 96)
    {
        double tip = tipDeg * Math.PI / 180.0;
        return new PartingLine([Enumerable.Range(0, points).Select(k =>
        {
            double t = 2.0 * Math.PI * k / points;
            return new Vector3(10.0 * Math.Cos(t), 10.0 * Math.Sin(t) * Math.Cos(tip), 10.0 * Math.Sin(t) * Math.Sin(tip));
        })]);
    }

    private static HashSet<(int, int)> Edges(IReadOnlyList<int> triangles)
    {
        var edges = new HashSet<(int, int)>();
        for (int t = 0; t + 2 < triangles.Count; t += 3)
            for (int k = 0; k < 3; k++)
            {
                int a = triangles[t + k], b = triangles[t + ((k + 1) % 3)];
                edges.Add(a < b ? (a, b) : (b, a));
            }

        return edges;
    }

    private static double Area(HeightFieldTriangulation triangulation)
    {
        double area = 0.0;
        var ts = triangulation.Triangles;
        for (int t = 0; t + 2 < ts.Count; t += 3)
        {
            int a = ts[t], b = ts[t + 1], c = ts[t + 2];
            area += 0.5 * (((triangulation.U(b) - triangulation.U(a)) * (triangulation.V(c) - triangulation.V(a)))
                - ((triangulation.V(b) - triangulation.V(a)) * (triangulation.U(c) - triangulation.U(a))));
        }

        return area;
    }

    // ==================================================================== the triangulation

    [Fact]
    public void Triangulation_OfAGrid_IsTheGridTheSurfaceHasAlwaysBeenMeshedWith()
    {
        var triangulation = new HeightFieldTriangulation(4, 3, -1.0, 2.0, 0.5);

        triangulation.VertexCount.Should().Be(12);
        triangulation.Triangles.Should().Equal(
            0, 1, 5, 0, 5, 4, 1, 2, 6, 1, 6, 5, 2, 3, 7, 2, 7, 6,
            4, 5, 9, 4, 9, 8, 5, 6, 10, 5, 10, 9, 6, 7, 11, 6, 11, 10);

        // A square's two diagonals are equally good, so settling it changes nothing.
        triangulation.Relax();
        triangulation.Triangles.Take(6).Should().Equal(0, 1, 5, 0, 5, 4);
    }

    [Fact]
    public void Triangulation_HoldingAPolyline_HasEverySegmentAsAnEdge_AndStillCoversTheRectangleOnce()
    {
        var triangulation = new HeightFieldTriangulation(21, 21, 0.0, 0.0, 1.0);

        // A wavy closed loop through the middle of the grid: off the nodes, across the diagonals, and
        // with segments longer than a cell and shorter than a tenth of one.
        var ids = new List<int>();
        for (int k = 0; k < 57; k++)
        {
            double t = 2.0 * Math.PI * k / 57;
            double r = 6.3 + (1.7 * Math.Sin(5.0 * t)) + (k % 7 == 0 ? 0.08 : 0.0);
            ids.Add(triangulation.Insert(10.13 + (r * Math.Cos(t)), 9.87 + (r * Math.Sin(t))));
        }

        ids.Should().OnlyHaveUniqueItems();
        for (int k = 0; k < ids.Count; k++)
            triangulation.Hold(ids[k], ids[(k + 1) % ids.Count]).Should().BeTrue();
        triangulation.Relax();

        triangulation.Refused.Should().Be(0);
        triangulation.LeastArea().Should().BeGreaterThan(0.0);
        Area(triangulation).Should().BeApproximately(400.0, 1e-9);

        var edges = Edges(triangulation.Triangles);
        for (int k = 0; k < ids.Count; k++)
        {
            int a = ids[k], b = ids[(k + 1) % ids.Count];
            edges.Should().Contain(a < b ? (a, b) : (b, a));
            triangulation.IsHeld(a, b).Should().BeTrue();
        }
    }

    [Fact]
    public void Triangulation_HoldingASegmentThroughNodes_HoldsEachPartOfIt()
    {
        var triangulation = new HeightFieldTriangulation(9, 9, 0.0, 0.0, 1.0);

        // Along a row of nodes, and along the diagonal that is not the one the cells are split by.
        triangulation.Hold((4 * 9) + 1, (4 * 9) + 7).Should().BeTrue();
        triangulation.Hold((1 * 9) + 7, (7 * 9) + 1).Should().BeTrue();

        triangulation.LeastArea().Should().BeGreaterThan(0.0);
        for (int i = 1; i < 7; i++) triangulation.IsHeld((4 * 9) + i, (4 * 9) + i + 1).Should().BeTrue();
        for (int k = 1; k < 7; k++) triangulation.IsHeld((k * 9) + (8 - k), ((k + 1) * 9) + (7 - k)).Should().BeTrue();
    }

    [Fact]
    public void Triangulation_RefusesASegmentThatCrossesOneAlreadyHeld_AndKeepsTheFirst()
    {
        var triangulation = new HeightFieldTriangulation(9, 9, 0.0, 0.0, 1.0);
        int a = triangulation.Insert(1.3, 4.4), b = triangulation.Insert(6.6, 4.7);
        int c = triangulation.Insert(4.2, 1.2), d = triangulation.Insert(4.4, 6.9);

        triangulation.Hold(a, b).Should().BeTrue();
        triangulation.Hold(c, d).Should().BeFalse();

        triangulation.Refused.Should().Be(1);
        triangulation.IsHeld(a, b).Should().BeTrue();
        triangulation.LeastArea().Should().BeGreaterThan(0.0);
        Area(triangulation).Should().BeApproximately(64.0, 1e-9);
    }

    // ==================================================================== the surface

    [Fact]
    public void Solve_OnLine_HasEveryPointOfTheLineAsAVertexAtItsHeight_AndEverySegmentAsAnEdge()
    {
        var sphere = _engine.Generators.GenerateSphere(Vector3.Zero, 10.0, 48).Value;
        var line = TippedCircle(30.0);

        var solved = HeightFieldParting.Solve(_engine, line, sphere, null, Vector3.UnitZ, OnLine);

        solved.IsSuccess.Should().BeTrue(solved.IsFailure ? solved.Error.Description : "");
        var grid = solved.Value;
        var mesh = grid.Mesh;
        mesh.Should().NotBeNull();

        var at = new int[line.Loops[0].Count];
        for (int k = 0; k < at.Length; k++)
        {
            var p = line.Loops[0][k];
            at[k] = Enumerable.Range(0, mesh!.H.Length)
                .FirstOrDefault(v => Math.Abs(mesh.U[v] - p.Dot(grid.U)) < 1e-9 && Math.Abs(mesh.V[v] - p.Dot(grid.V)) < 1e-9, -1);
            at[k].Should().BeGreaterThanOrEqualTo(0, "point {0} of the line is a vertex", k);
            mesh.H[at[k]].Should().BeApproximately(p.Dot(grid.Axis), 1e-9);
        }

        // Each segment is an edge, or a run of edges through nodes that were moved onto it.
        var edges = Edges(mesh!.Triangles);
        var neighbours = edges.SelectMany(e => new[] { e, (e.Item2, e.Item1) }).ToLookup(e => e.Item1, e => e.Item2);
        for (int k = 0; k < at.Length; k++)
        {
            int from = at[k], to = at[(k + 1) % at.Length];
            double du = mesh.U[to] - mesh.U[from], dv = mesh.V[to] - mesh.V[from], length = Math.Sqrt((du * du) + (dv * dv));
            for (int guard = 0; from != to && guard < 16; guard++)
            {
                int next = neighbours[from].FirstOrDefault(v =>
                {
                    double along = (((mesh.U[v] - mesh.U[from]) * du) + ((mesh.V[v] - mesh.V[from]) * dv)) / length;
                    double off = (((mesh.U[v] - mesh.U[from]) * dv) - ((mesh.V[v] - mesh.V[from]) * du)) / length;
                    return along > 1e-9 && Math.Abs(off) < 1e-7;
                }, -1);
                next.Should().BeGreaterThanOrEqualTo(0, "segment {0} of the line is on the mesh's edges", k);
                from = next;
            }

            from.Should().Be(to);
        }
    }

    [Fact]
    public void RealisedLine_OfASurfaceOnLine_IsTheLine_WhereThePlainGridIsBesideIt()
    {
        var sphere = _engine.Generators.GenerateSphere(Vector3.Zero, 10.0, 48).Value;
        var line = TippedCircle(30.0, 192);

        // How far the places the surface really meets the sphere are from the plane of the circle,
        // which is where the sphere says the line is.
        double tip = 30.0 * Math.PI / 180.0;
        var normal = new Vector3(0.0, -Math.Sin(tip), Math.Cos(tip));
        double Off(HeightFieldOptions options)
        {
            var grid = HeightFieldParting.Solve(_engine, line, sphere, null, Vector3.UnitZ, options).Value;
            var parted = HeightFieldParting.RealisedLine(grid, sphere);
            parted.Should().NotBeEmpty();
            double length = parted.Sum(s => s.P.DistanceTo(s.Q));
            return parted.Sum(s => s.P.DistanceTo(s.Q) * 0.5 * (Math.Abs(s.P.Dot(normal)) + Math.Abs(s.Q.Dot(normal)))) / length;
        }

        double plain = Off(HeightFieldOptions.Default), onLine = Off(OnLine);

        onLine.Should().BeLessThan(0.02);
        onLine.Should().BeLessThan(0.5 * plain);
    }

    [Fact]
    public void Solve_OnLine_LeavesOutAStretchAnotherPassesOver_AndCarriesTheRest()
    {
        // A figure of eight seen along the axis, one lobe ten millimetres over the other where they
        // cross: no surface with one height over a point passes through both strands there. Set off
        // the grid's nodes, so that a point of it is a vertex only if it was put in.
        var sphere = _engine.Generators.GenerateSphere(Vector3.Zero, 10.0, 48).Value;
        var line = new PartingLine([Enumerable.Range(0, 120).Select(k =>
        {
            double t = 2.0 * Math.PI * k / 120;
            return new Vector3(0.37 + (8.0 * Math.Sin(t)), 0.21 + (5.0 * Math.Sin(2.0 * t)), 5.0 * Math.Cos(t));
        })]);

        // With no skins to keep between, so that only the line is in it.
        var layout = HeightFieldParting.Layout(sphere, null, Vector3.UnitZ, 1.0);
        var seam = HeightFieldSeam.Prepare(line, sphere, new byte[sphere.TriangleCount], layout, OnLine);
        var top = new double[layout.Heights.Length];
        var bottom = new double[layout.Heights.Length];
        Array.Fill(top, double.PositiveInfinity);
        Array.Fill(bottom, double.NegativeInfinity);
        var limits = seam.Hold(new HeightFieldLimits { Top = top, Bottom = bottom });

        var grid = seam.Mesh(HeightFieldParting.Solve(layout, limits, OnLine, start: 0.0));
        var mesh = grid.Mesh;

        mesh.Should().NotBeNull();
        seam.Length.Carried.Should().BeLessThan(seam.Length.Whole);
        seam.Length.Carried.Should().BeGreaterThan(0.7 * seam.Length.Whole);

        // The points near the crossing are not vertices; the ones at the ends of the lobes are.
        bool IsVertex(Vector3 p) => Enumerable.Range(0, mesh!.H.Length)
            .Any(v => Math.Abs(mesh.U[v] - p.Dot(grid.U)) < 1e-9 && Math.Abs(mesh.V[v] - p.Dot(grid.V)) < 1e-9);
        IsVertex(line.Loops[0][0]).Should().BeFalse();
        IsVertex(line.Loops[0][60]).Should().BeFalse();
        IsVertex(line.Loops[0][30]).Should().BeTrue();
        IsVertex(line.Loops[0][90]).Should().BeTrue();
    }

    [Fact]
    public void Solve_OnLine_SaysHowMuchOfTheLineItCarries()
    {
        var sphere = _engine.Generators.GenerateSphere(Vector3.Zero, 10.0, 48).Value;
        var line = TippedCircle(30.0);

        var carried = HeightFieldParting.Solve(_engine, line, sphere, null, Vector3.UnitZ, OnLine).Value;
        var plain = HeightFieldParting.Solve(_engine, line, sphere, null, Vector3.UnitZ, HeightFieldOptions.Default).Value;

        // A circle of radius ten tipped thirty degrees is an ellipse across the axis, a little under 59 mm round.
        carried.LineLengthMm.Should().BeInRange(56.0, 60.0);
        carried.LineCarriedMm.Should().BeApproximately(carried.LineLengthMm, 1e-9);
        plain.LineLengthMm.Should().Be(0.0);
        plain.LineCarriedMm.Should().Be(0.0);
    }

    [Fact]
    public void Prepare_LeavesOutALineTheSurfaceCouldOnlyTouch()
    {
        // A level circle round a sphere, six millimetres under its middle. With the skins told apart
        // at the line, everything beside the line that is over it is upper skin, and the line is
        // carried. Told apart three millimetres over the middle instead, the band of the sphere that
        // stands over the line just outside it is lower skin: a surface through the line there would
        // be under that skin on the one side and inside the sphere on the other, and part nothing.
        var line = new PartingLine([Enumerable.Range(0, 48).Select(k =>
        {
            double t = 2.0 * Math.PI * k / 48;
            return new Vector3(8.0 * Math.Cos(t), 8.0 * Math.Sin(t), -6.0);
        })]);

        var (sphere, atTheLineSkins) = SphereParted(-6.0);
        var (_, overTheLineSkins) = SphereParted(3.0);
        var layout = HeightFieldParting.Layout(sphere, null, Vector3.UnitZ, 1.0);
        var atTheLine = HeightFieldSeam.Prepare(line, sphere, atTheLineSkins, layout, OnLine);
        var overTheLine = HeightFieldSeam.Prepare(line, sphere, overTheLineSkins, layout, OnLine);

        atTheLine.Length.Whole.Should().BeGreaterThan(49.0);
        atTheLine.Length.Carried.Should().BeApproximately(atTheLine.Length.Whole, 1e-9);
        overTheLine.Length.Whole.Should().BeApproximately(atTheLine.Length.Whole, 1e-9);
        overTheLine.Length.Carried.Should().BeLessThan(0.1 * overTheLine.Length.Whole);
    }

    /// <summary>A sphere of radius ten with its faces under a height called the lower skin and the rest the upper.</summary>
    private (IMesh Sphere, byte[] Skins) SphereParted(double at)
    {
        var sphere = _engine.Generators.GenerateSphere(Vector3.Zero, 10.0, 48).Value;
        var skins = new byte[sphere.TriangleCount];
        for (int f = 0; f < skins.Length; f++)
        {
            double z = (sphere.Vertices[sphere.Triangles[3 * f]].Z + sphere.Vertices[sphere.Triangles[(3 * f) + 1]].Z
                + sphere.Vertices[sphere.Triangles[(3 * f) + 2]].Z) / 3.0;
            skins[f] = z < at ? HeightFieldParting.Bottom : HeightFieldParting.Top;
        }

        return (sphere, skins);
    }

    [Fact]
    public void Astray_FindsNothingOfTheSurfaceAsSolved_AndNamesTheLineBesideASurfaceLiftedThroughTheUpperSkin()
    {
        var (sphere, skins) = SphereParted(0.0);
        var line = TippedCircle(0.0);
        var layout = HeightFieldParting.Layout(sphere, null, Vector3.UnitZ, 1.0);

        var seam = HeightFieldSeam.Prepare(line, sphere, skins, layout, OnLine);
        var limits = seam.Hold(HeightFieldParting.LimitsFromLine(_engine, layout, sphere, line).Value);
        var meshed = seam.Mesh(HeightFieldParting.Solve(layout, limits, OnLine, 0.0));
        meshed.Mesh.Should().NotBeNull();

        seam.Astray(meshed, sphere, skins).Should().BeEmpty();

        // The same surface three millimetres higher is over the upper skin all the way round, just
        // inside the line, where the sphere has not yet risen that far. (Its first few degrees face
        // out more than up, and skin that does not face the surface is not looked at.)
        var lifted = new HeightFieldGrid
        {
            Axis = meshed.Axis, U = meshed.U, V = meshed.V, U0 = meshed.U0, V0 = meshed.V0, Cell = meshed.Cell,
            Nu = meshed.Nu, Nv = meshed.Nv, Heights = meshed.Heights,
            Mesh = new HeightFieldMesh
            {
                U = meshed.Mesh!.U, V = meshed.Mesh.V, Triangles = meshed.Mesh.Triangles,
                H = [.. meshed.Mesh.H.Select(h => h + 3.0)],
            },
        };

        var found = seam.Astray(lifted, sphere, skins);
        found.Should().NotBeEmpty();
        found.Should().OnlyContain(place => Math.Abs(Math.Sqrt((place.U * place.U) + (place.V * place.V)) - 10.0) < 0.05);
    }

    [Fact]
    public void Prepare_ToldWhereASurfaceWentAstray_LetsTheLineGoThere_AndNowhereElse()
    {
        var (sphere, skins) = SphereParted(0.0);
        var line = TippedCircle(0.0);
        var layout = HeightFieldParting.Layout(sphere, null, Vector3.UnitZ, 1.0);

        var whole = HeightFieldSeam.Prepare(line, sphere, skins, layout, OnLine);
        var let = HeightFieldSeam.Prepare(
            line, sphere, skins, layout, OnLine, [(10.0 * layout.U.X, 10.0 * layout.V.X)]);

        // The place is the point of the line at (10, 0, 0). A cell each side of it is let go, and a
        // segment has to be whole to be carried, so a little more than two millimetres goes.
        whole.Length.Carried.Should().BeApproximately(whole.Length.Whole, 1e-9);
        let.Length.Whole.Should().BeApproximately(whole.Length.Whole, 1e-9);
        (let.Length.Whole - let.Length.Carried).Should().BeInRange(2.0, 5.0);
    }

    [Fact]
    public void Read_OfASurfaceOnLine_GivesBackItsNodesAndItsTriangles()
    {
        var sphere = _engine.Generators.GenerateSphere(Vector3.Zero, 10.0, 48).Value;
        var grid = HeightFieldParting.Solve(_engine, TippedCircle(30.0), sphere, null, Vector3.UnitZ, OnLine).Value;
        var surface = HeightFieldParting.Surface(_engine, grid).Value;

        var read = HeightFieldParting.Read(surface, Vector3.UnitZ);

        read.IsSuccess.Should().BeTrue(read.IsFailure ? read.Error.Description : "");
        read.Value.Nu.Should().Be(grid.Nu);
        read.Value.Nv.Should().Be(grid.Nv);
        read.Value.Mesh.Should().NotBeNull();
        read.Value.Mesh!.Triangles.Should().Equal(grid.Mesh!.Triangles);
        for (int n = 0; n < grid.Heights.Length; n++)
            read.Value.Heights[n].Should().BeApproximately(grid.Heights[n], 1e-9);
        for (int v = 0; v < grid.Mesh.H.Length; v++)
        {
            read.Value.Mesh.U[v].Should().BeApproximately(grid.Mesh.U[v], 1e-9);
            read.Value.Mesh.V[v].Should().BeApproximately(grid.Mesh.V[v], 1e-9);
            read.Value.Mesh.H[v].Should().BeApproximately(grid.Mesh.H[v], 1e-9);
        }
    }

    [Fact]
    public void KerfAndTools_OfASurfaceOnLine_AreCleanClosedSolidsThatFillTheBlock()
    {
        var sphere = _engine.Generators.GenerateSphere(Vector3.Zero, 10.0, 48).Value;
        var grid = HeightFieldParting.Solve(_engine, TippedCircle(40.0), sphere, null, Vector3.UnitZ, OnLine).Value;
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
        (PartingPieces.Volume(tools.Value.Below) + PartingPieces.Volume(tools.Value.Above) + PartingPieces.Volume(kerf.Value))
            .Should().BeApproximately(footprint * 40.0, 1e-6 * footprint * 40.0);
    }

    [Fact]
    public void Solve_WithWalls_KeepsTheSurfaceInFromTheMouldsTopAndBottom()
    {
        // A slab ten millimetres thick round a sphere parted on a circle that climbs six: left to
        // itself the surface carries that climb out into the slab and comes within a millimetre of
        // its top and its bottom.
        var sphere = _engine.Generators.GenerateSphere(Vector3.Zero, 10.0, 48).Value;
        var slab = _engine.Generators.GenerateBox(new Vector3(-30.0, -30.0, -5.0), new Vector3(30.0, 30.0, 5.0)).Value;
        var line = TippedCircle(40.0);

        // Past the nodes the line itself holds, and inside the slab.
        double Highest(double wallMm)
        {
            var grid = HeightFieldParting.Solve(
                _engine, line, sphere, slab, Vector3.UnitZ, OnLine with { WallMm = wallMm }).Value;
            return Enumerable.Range(0, grid.Heights.Length)
                .Where(n =>
                {
                    double u = grid.U0 + ((n % grid.Nu) * grid.Cell), v = grid.V0 + ((n / grid.Nu) * grid.Cell);
                    return Math.Sqrt((u * u) + (v * v)) > 12.0 && Math.Abs(u) < 29.5 && Math.Abs(v) < 29.5;
                })
                .Max(n => Math.Abs(grid.Heights[n]));
        }

        Highest(0.0).Should().BeGreaterThan(4.0);
        Highest(2.0).Should().BeLessThanOrEqualTo(3.0 + 1e-9, "two millimetres in from faces at five");
    }

    // ==================================================================== a saved mould

    [Theory]
    [InlineData("ear.3mf")]
    [InlineData("nose.3mf")]
    public void CheckedSplit_OfASavedMould_OnLine_ReturnsTwoHalvesWithNothingToWarnOf(string file)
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
    public void Surface_OfASavedMould_OnLine_PartsTheBodyOnTheTracedLine()
    {
        var mould = Mould("ear.3mf");
        var body = _sut.GetBodyMesh(mould).Value;
        var line = _sut.GeneratePartingLineFromBody(body, Line).Value;

        double Off(PartingMeshParameters recipe)
        {
            var resolved = PartingMeshFeature.ResolveAxis(line, recipe).Value;
            var surface = _sut.GenerateFlangeSurface(line, [], resolved, body).Value;
            var grid = HeightFieldParting.Read(surface, resolved.Axis.Normalize()).Value;
            var parted = HeightFieldParting.RealisedLine(grid, body.Mesh);

            // Each piece of where the surface meets the body, against the nearest point of the line.
            var loop = line.Loops[0];
            double length = 0.0, off = 0.0;
            foreach (var (p, q) in parted)
            {
                var mid = (p + q) * 0.5;
                double nearest = double.PositiveInfinity;
                for (int k = 0; k < loop.Count; k++)
                {
                    Vector3 a = loop[k], d = loop[(k + 1) % loop.Count] - a;
                    double t = Math.Clamp((mid - a).Dot(d) / d.LengthSquared, 0.0, 1.0);
                    nearest = Math.Min(nearest, mid.DistanceTo(a + (d * t)));
                }

                length += p.DistanceTo(q);
                off += p.DistanceTo(q) * nearest;
            }

            return off / length;
        }

        double plain = Off(Recipe with { HeightFieldOnLine = false }), onLine = Off(Recipe);

        onLine.Should().BeLessThan(plain, $"the plain grid parts the body {plain:F3} mm off the line on average, and with the line in the mesh it is {onLine:F3} mm");
    }

    [Theory]
    [InlineData("chin.3mf")]
    [InlineData("nose.3mf")]
    public void CarriedAlong_ASavedMould_IsTheDirectionItsOutlineWasCarriedUp_WhateverItsCavity(string file)
    {
        // A mould is its outline carried up z, with the body cut out of it. Seen from either end of
        // the parting axis only its outside shows, and every face of that lies across z or along it.
        var mould = Mould(file);
        var body = _sut.GetBodyMesh(mould).Value;
        var line = _sut.GeneratePartingLineFromBody(body, Line).Value;
        var axis = PartingMeshFeature.ResolveAxis(line, Recipe).Value.Axis.Normalize();

        var layout = HeightFieldParting.Layout(body.Mesh, mould.Mesh, axis, 1.0);
        var carried = HeightFieldParting.CarriedAlong(mould.Mesh, layout);

        carried.Should().NotBeNull();
        Math.Abs(carried!.Value.Dot(Vector3.UnitZ)).Should().BeGreaterThan(0.9999);

        // The surface that runs along it climbs at the tangent of the angle the axis is off square to z.
        double lean = Math.Asin(Math.Abs(axis.Dot(Vector3.UnitZ)));
        HeightFieldParting.RunOf(carried.Value, axis).Length.Should().BeApproximately(Math.Tan(lean), 1e-6);
    }
}
