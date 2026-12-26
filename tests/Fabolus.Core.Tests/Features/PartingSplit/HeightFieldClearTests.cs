using System.Collections.Immutable;
using Fabolus.Core.Features.MeshIO;
using Fabolus.Core.Features.Moulds;
using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Core.Geometry.Metadata;
using Fabolus.Tests.Fixtures;
using FluentAssertions;
using Xunit;

namespace Fabolus.Core.Tests.Features.PartingSplit;

/// <summary>
/// Clearing the specks a height-field cut leaves: the facets over a speck moved to the far side of
/// it, along the axis and nowhere else, so that the surface is still a height field afterwards.
/// </summary>
[Collection("GeometryEngine collection")]
public class HeightFieldClearTests
{
    private readonly GeometryEngineFixture _fixture;
    private readonly IGeometryEngine _engine;
    private readonly PartingMeshFeature _sut;

    public HeightFieldClearTests(GeometryEngineFixture fixture)
    {
        _fixture = fixture;
        _engine = fixture.Engine;
        _sut = new PartingMeshFeature(_engine);
    }

    /// <summary>A surface over a square of forty millimetres, a node every millimetre, climbing by <paramref name="slope"/> a millimetre along X.</summary>
    private IMesh Sheet(double height, double slope = 0.0)
    {
        const int nodes = 41;
        var heights = new double[nodes * nodes];
        for (int j = 0; j < nodes; j++)
            for (int i = 0; i < nodes; i++)
                heights[(j * nodes) + i] = height + (slope * (i - 20));
        return HeightFieldParting.Surface(_engine, new HeightFieldGrid
        {
            Axis = Vector3.UnitZ, U = Vector3.UnitX, V = Vector3.UnitY, U0 = -20.0, V0 = -20.0, Cell = 1.0,
            Nu = nodes, Nv = nodes, Heights = heights,
        }).Value;
    }

    /// <summary>A sliver three tenths of a millimetre across with its four corners where they are given.</summary>
    private IMesh Sliver(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        ImmutableArray<Vector3> corners = [a, b, c, d];
        ImmutableArray<int> faces = [0, 2, 1, 0, 1, 3, 1, 2, 3, 2, 0, 3];
        return _engine.CreateMesh(corners, faces, MeshMetadata.Named("sliver")).Value;
    }

    /// <summary>A sliver inside the cell from (0, 0) to (1, 1), from <paramref name="near"/> the surface to <paramref name="far"/> from it.</summary>
    private IMesh SliverInOneCell(double near, double far) => Sliver(
        new Vector3(0.2, 0.2, near), new Vector3(0.5, 0.2, near), new Vector3(0.2, 0.5, near), new Vector3(0.3, 0.3, far));

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MoveHeightFieldPast_MovesTheFacetsOverASpeckToItsFarSide_AlongTheAxisOnly(bool speckIsUnder)
    {
        // A level surface, and a sliver the cut left against it: under it, from 0.05 to 0.35 mm down,
        // or over it by as much.
        double side = speckIsUnder ? -1.0 : 1.0;
        var surface = Sheet(0.0);
        IMesh[] speck = [SliverInOneCell(side * 0.05, side * 0.35)];

        var moved = _sut.MoveHeightFieldPast(
            surface, speckIsUnder ? speck : [], speckIsUnder ? [] : speck, Vector3.UnitZ, PartingMeshParameters.DefaultDepth);

        moved.IsSuccess.Should().BeTrue(moved.IsFailure ? moved.Error.Description : "");

        var before = surface.Vertices;
        var after = moved.Value.Surface.Vertices;
        after.Length.Should().Be(before.Length);
        moved.Value.Surface.Triangles.Should().Equal(surface.Triangles);

        // Only the corners of the one cell the sliver is in, each by the same: as far as the sliver
        // reaches from the surface, and the cut's depth and the margin more.
        double by = 0.35 + PartingMeshParameters.DefaultDepth + 0.1;
        int count = 0;
        for (int i = 0; i < before.Length; i++)
        {
            after[i].X.Should().Be(before[i].X);
            after[i].Y.Should().Be(before[i].Y);
            if (after[i].Z == before[i].Z) continue;

            count++;
            (after[i].Z - before[i].Z).Should().BeApproximately(side * by, 1e-9);
            before[i].X.Should().BeInRange(0.0, 1.0);
            before[i].Y.Should().BeInRange(0.0, 1.0);
        }

        count.Should().Be(4);
        moved.Value.Moved.Should().Be(4);

        // The surface now passes the whole of the sliver by the cut's depth and the margin, and is
        // still a surface with one height over every point.
        var read = HeightFieldParting.Read(moved.Value.Surface, Vector3.UnitZ);
        read.IsSuccess.Should().BeTrue();
        foreach (var corner in speck[0].Vertices)
            (side * (read.Value.HeightAt(corner.X, corner.Y) - corner.Z)).Should().BeGreaterThan(PartingMeshParameters.DefaultDepth + 0.1 - 1e-9);
    }

    [Fact]
    public void MoveHeightFieldPast_OnASlope_MovesEachFacetAsItIs_ByWhatTheSpeckIsThickUnderIt()
    {
        // The surface climbs half a millimetre a millimetre. The sliver hangs under it: three corners
        // a twentieth of a millimetre below the surface and one four tenths below.
        const double slope = 0.5;
        var surface = Sheet(0.0, slope);
        var speck = Sliver(
            new Vector3(0.2, 0.2, (slope * 0.2) - 0.05), new Vector3(0.5, 0.2, (slope * 0.5) - 0.05),
            new Vector3(0.2, 0.5, (slope * 0.2) - 0.05), new Vector3(0.3, 0.3, (slope * 0.3) - 0.4));

        var moved = _sut.MoveHeightFieldPast(surface, [speck], [], Vector3.UnitZ, PartingMeshParameters.DefaultDepth);

        moved.IsSuccess.Should().BeTrue();
        moved.Value.Moved.Should().Be(4);

        var before = surface.Vertices;
        var after = moved.Value.Surface.Vertices;
        for (int i = 0; i < before.Length; i++)
            if (after[i].Z != before[i].Z)
                (before[i].Z - after[i].Z).Should().BeApproximately(0.4 + PartingMeshParameters.DefaultDepth + 0.1, 1e-9);
    }

    [Fact]
    public void MoveHeightFieldPast_ASpeckThickerThanTheReach_IsLeftToBeRefused()
    {
        // Three millimetres from the surface to its far end: no crumb, whatever its volume.
        var surface = Sheet(0.0);

        var moved = _sut.MoveHeightFieldPast(surface, [SliverInOneCell(-0.05, -3.0)], [], Vector3.UnitZ, PartingMeshParameters.DefaultDepth);

        moved.IsSuccess.Should().BeTrue();
        moved.Value.Moved.Should().Be(0);
        moved.Value.Surface.Should().BeSameAs(surface);
    }

    [Fact]
    public void MoveHeightFieldPast_WithNoSpecks_LeavesTheSurfaceAsItWas()
    {
        var surface = Sheet(0.0);

        var moved = _sut.MoveHeightFieldPast(surface, [], [], Vector3.UnitZ, PartingMeshParameters.DefaultDepth);

        moved.IsSuccess.Should().BeTrue();
        moved.Value.Moved.Should().Be(0);
        moved.Value.Surface.Should().BeSameAs(surface);
    }

    // ==================================================================== a mould as the app builds it

    /// <summary>
    /// The mould of a fixture built again from the fixture's own history, which is what the app makes
    /// today: its cavity is the body the line is traced on. The mould a fixture was saved with is not
    /// (its cavity lies a tenth of a millimetre or two off that body), and does not show what follows.
    /// </summary>
    private MouldMesh Rebuilt(string file)
    {
        var workspace = new ImportMesh(_engine).Execute(Workspace.CreateEmpty(), _fixture.GetAssetPath("3mf/" + file)).Value;
        var record = workspace.GetActiveRecord().Value;
        var saved = MouldMesh.Create(workspace.GetActiveMesh().Value, record).Value;
        var body = saved.RecoverBody(_engine).Value;
        var rebuilt = record.MouldDefinition()!.Apply(_engine, body).Value;
        return MouldMesh.Create(rebuilt, record).Value;
    }

    [Theory]
    [InlineData(false)] // the line as it is traced
    [InlineData(true)]  // the line faired
    public void CheckedSplit_OfLarynxSmallRebuilt_ClearsTheCrumbsItsFirstCutLeaves_AndSaysSo(bool faired)
    {
        // The body has, beside the line, a flap a few tenths of a millimetre thick with a pocket of
        // mould behind it, and places where the surface grazes its skin. The first cut leaves a
        // crumb at each.
        var mould = Rebuilt("larynx_small.3mf");
        var recipe = PartingMeshParameters.Default with
        {
            AxisSource = PartingMeshAxisSource.PartingLine,
            Sweep = PartingMeshSweep.HeightField,
            SplitMethod = PartingSplitMethod.ShiftedHalfSpaces,
            Verification = PartingSplitVerification.Checked,
            HeightFieldOnLine = true,
            HeightFieldLeaveSquare = true,
            Axis = Vector3.UnitY,
        };
        var body = _sut.GetBodyMesh(mould).Value;
        var line = _sut.GeneratePartingLineFromBody(body, new PartingLineParameters
        {
            Source = PartingLineSource.ExtrusionBorder,
            PullDirection = Vector3.UnitY,
            Fairing = faired ? PartingLineFairingOptions.Default : null,
        }).Value;
        var resolved = PartingMeshFeature.ResolveAxis(line, recipe).Value;
        var surface = _sut.GenerateFlangeSurface(line, [], resolved, body).Value;

        // The first cut, with nothing done about it.
        var first = _sut.SplitMouldByHalfSpaces(mould, surface, resolved).Value;
        var left = new[] { first.Positive, first.Negative }
            .SelectMany(half => _engine.Evaluators.SeparateComponents(half).Value)
            .Where(PartingPieces.IsSpeck)
            .ToList();
        // How many there are is not held to a number: it follows the line to a fraction of a
        // millimetre (two on the traced line; four and then five on the faired one as fairing was
        // changed), and what matters is that there are some and that every one is a crumb.
        left.Should().NotBeEmpty();
        left.Should().OnlyContain(speck => PartingPieces.Volume(speck) < 0.5);

        // The checked split clears every one and returns two halves.
        var split = _sut.SplitHeightFieldVerified(mould, surface, body, resolved);

        split.IsSuccess.Should().BeTrue(split.IsFailure ? split.Error.Description : "");
        split.Value.Report.SpecksCleared.Should().BeGreaterThanOrEqualTo(left.Count);
        foreach (var half in new[] { split.Value.Positive, split.Value.Negative })
        {
            _engine.Evaluators.SeparateComponents(half).Value.Should().HaveCount(1);
            var topology = _engine.Evaluators.ValidateTopology(half).Value;
            topology.IsWatertight.Should().BeTrue();
            topology.IsManifold.Should().BeTrue();
        }

        double whole = PartingPieces.Volume(mould.Mesh);
        (PartingPieces.Volume(split.Value.Positive) + PartingPieces.Volume(split.Value.Negative)).Should().BeInRange(0.99 * whole, whole);
    }
}
