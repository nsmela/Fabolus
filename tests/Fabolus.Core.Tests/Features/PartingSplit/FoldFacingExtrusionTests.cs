using System.Collections.Immutable;
using Fabolus.Core.Geometry;
using Fabolus.Tests.Fixtures;
using FluentAssertions;
using Xunit;

namespace Fabolus.Core.Tests.Features.PartingSplit;

/// <summary>
/// A flange is thickened by moving each vertex half the depth along its normal, both ways. Along a
/// sharp fold the area-weighted normal is carried by the larger faces and leans past the smaller ones,
/// so the moved vertex comes out through a face it belongs to and the cutter crosses itself - which is
/// where every crossing of larynx_small's lofted cutter was, along the stretch its bled-in strip lies
/// back against the flange. These pin that cause on a fold built by hand, and that facing the fold
/// removes it without moving anything on a surface that has none.
/// </summary>
[Collection("GeometryEngine collection")]
public class FoldFacingExtrusionTests
{
    private const double Depth = 0.1;

    private readonly IGeometryEngine _engine;
    private readonly PartingTools _tools;

    public FoldFacingExtrusionTests(GeometryEngineFixture fixture)
    {
        _engine = fixture.Engine;
        _tools = new PartingTools(_engine);
    }

    [Fact]
    public void ExtrudeFlange_OverAFoldBetweenAWideStripAndANarrowOne_CrossesItself()
    {
        var cutter = _tools.ExtrudeFlange(Fold(wide: 2.5, narrow: 1.0, betweenDeg: 30.0), Vector3.UnitY, Depth).Value;

        _engine.Evaluators.CountSelfIntersections(cutter).Value.Should().BeGreaterThan(0,
            "the wide strip's faces carry the fold's normal past the narrow strip, and its copy lands through it");
    }

    [Theory]
    [InlineData(2.5, 1.0, 30.0)]
    [InlineData(2.5, 1.2, 60.0)]
    [InlineData(1.0, 4.0, 20.0)]
    public void ExtrudeFlangeFacingFolds_OverTheSameFold_DoesNot(double wide, double narrow, double betweenDeg)
    {
        var cutter = _tools.ExtrudeFlangeFacingFolds(Fold(wide, narrow, betweenDeg), Depth);

        cutter.IsSuccess.Should().BeTrue(cutter.IsFailure ? cutter.Error.Description : "");
        _engine.Evaluators.CountSelfIntersections(cutter.Value).Value.Should().Be(0);
        _engine.Evaluators.ValidateTopology(cutter.Value).Value.IsWatertight.Should().BeTrue();
    }

    [Fact]
    public void ExtrudeFlangeFacingFolds_OverASurfaceWithNoFold_IsThePlainExtrusion()
    {
        var surface = Fold(wide: 2.5, narrow: 1.0, betweenDeg: 150.0);

        var plain = _tools.ExtrudeFlange(surface, Vector3.UnitY, Depth).Value;
        var facing = _tools.ExtrudeFlangeFacingFolds(surface, Depth).Value;

        facing.Vertices.Should().Equal(plain.Vertices, "a vertex whose normal is near all its faces is left where it was");
        facing.Triangles.Should().Equal(plain.Triangles);
    }

    [Fact]
    public void FacingDirection_OfTwoGroupsOfNormals_IsMidwayBetweenThemHoweverManyEachHas()
    {
        var a = new Vector3(0.0, Math.Cos(1.3), Math.Sin(1.3));
        var b = new Vector3(0.0, Math.Cos(1.3), -Math.Sin(1.3));

        var (direction, agreement) = PartingTools.FacingDirection([a, a, a, a, a, b]);

        direction.Y.Should().BeApproximately(1.0, 1e-9);
        agreement.Should().BeApproximately(Math.Cos(1.3), 1e-9);
    }

    /// <summary>
    /// Two strips sharing an edge along X, ten spans long, opening <paramref name="betweenDeg"/>
    /// apart: one <paramref name="wide"/> mm across, one <paramref name="narrow"/>.
    /// </summary>
    private IMesh Fold(double wide, double narrow, double betweenDeg)
    {
        const int spans = 10;
        double half = betweenDeg * Math.PI / 360.0;

        var vertices = ImmutableArray.CreateBuilder<Vector3>();
        for (int i = 0; i <= spans; i++) vertices.Add(new Vector3(i, 0.0, 0.0));
        for (int i = 0; i <= spans; i++) vertices.Add(new Vector3(i, wide * Math.Cos(half), wide * Math.Sin(half)));
        for (int i = 0; i <= spans; i++) vertices.Add(new Vector3(i, narrow * Math.Cos(half), -narrow * Math.Sin(half)));

        int edge = 0, wideRow = spans + 1, narrowRow = 2 * (spans + 1);
        var triangles = ImmutableArray.CreateBuilder<int>();
        for (int i = 0; i < spans; i++)
        {
            triangles.AddRange(edge + i, edge + i + 1, wideRow + i + 1);
            triangles.AddRange(edge + i, wideRow + i + 1, wideRow + i);

            // Wound the other way along the shared edge, so the two strips are one oriented sheet.
            triangles.AddRange(edge + i + 1, edge + i, narrowRow + i);
            triangles.AddRange(edge + i + 1, narrowRow + i, narrowRow + i + 1);
        }

        return _engine.CreateMesh(vertices.ToImmutable(), triangles.ToImmutable(), MeshMetadata.Named("fold")).Value;
    }
}
