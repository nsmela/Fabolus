using System.Collections.Immutable;
using Fabolus.Core.Features.AirChannels;
using Fabolus.Core.Geometry;
using Fabolus.Tests.Fixtures;
using FluentAssertions;
using GeometryEngine.Core.Geometry.Primitives;
using Xunit;

namespace Fabolus.Tests.Features;

[Collection("GeometryEngine collection")]
public class DetectAirPocketsTests
{
    private static readonly AirPocketSettings Defaults = new(MinimumDepth: 1.0, MinimumSpacing: 6.0);

    private readonly GeometryEngineFixture _fixture;
    private readonly DetectAirPockets _feature;

    public DetectAirPocketsTests(GeometryEngineFixture fixture)
    {
        _fixture = fixture;
        _feature = new DetectAirPockets(fixture.Engine);
    }

    [Fact]
    public void Sphere_HasOnePocket_AtItsTop()
    {
        var sphere = _fixture.Engine.Generators.GenerateSphere(new Vector3(0, 0, 0), 10, 32).Value;

        var pockets = _feature.Execute(sphere, Defaults, []).Value;

        pockets.Should().ContainSingle();
        pockets[0].Point.Z.Should().BeApproximately(10, 0.1);
        pockets[0].Normal.Z.Should().BeGreaterThan(0.95);
        pockets[0].Depth.Should().Be(double.PositiveInfinity);
    }

    [Fact]
    public void TwoTowers_EachTrapsAPocket_WithTheLowerOneSpillingAtTheBridge()
    {
        var mesh = TwoTowers(bridgeTop: 5);

        var pockets = _feature.Execute(mesh, Defaults, []).Value;

        pockets.Should().HaveCount(2);

        // Highest first, each centred on its flat top rather than on a corner of it.
        AssertNear(pockets[0].Point, new Vector3(5, 5, 20));
        AssertNear(pockets[1].Point, new Vector3(25, 5, 15));
        pockets[1].Depth.Should().BeApproximately(10, 0.01); // 15 down to the bridge at 5
    }

    [Fact]
    public void PocketShallowerThanTheMinimumDepth_IsLeftAlone()
    {
        // The lower tower spills over a bridge only 1 mm beneath its top.
        var mesh = TwoTowers(bridgeTop: 14);

        var pockets = _feature.Execute(mesh, Defaults with { MinimumDepth = 2.0 }, []).Value;

        pockets.Should().ContainSingle();
        AssertNear(pockets[0].Point, new Vector3(5, 5, 20));
    }

    [Fact]
    public void PocketAlreadyVented_IsSkipped()
    {
        var mesh = TwoTowers(bridgeTop: 5);

        var pockets = _feature.Execute(mesh, Defaults, [new Vector3(27, 7, 15)]).Value;

        pockets.Should().ContainSingle();
        AssertNear(pockets[0].Point, new Vector3(5, 5, 20));
    }

    [Fact]
    public void ChannelLowDownInAPocket_DoesNotVentIt()
    {
        // Once the silicone rises past this channel's tip, the air above it in the tower is sealed in.
        var mesh = TwoTowers(bridgeTop: 5);

        var pockets = _feature.Execute(mesh, Defaults, [new Vector3(30, 5, 8)]).Value;

        pockets.Should().HaveCount(2);
    }

    [Fact]
    public void PocketsCloserThanTheSpacing_KeepOnlyTheHigher()
    {
        var mesh = TwoTowers(bridgeTop: 5);

        var pockets = _feature.Execute(mesh, Defaults with { MinimumSpacing = 25 }, []).Value;

        pockets.Should().ContainSingle();
        AssertNear(pockets[0].Point, new Vector3(5, 5, 20));
    }

    [Fact]
    public void UnweldedTriangleSoup_IsTreatedAsOneSurface()
    {
        // An STL repeats every corner once per triangle; unwelded, each triangle would be its own peak.
        var sphere = _fixture.Engine.Generators.GenerateSphere(new Vector3(0, 0, 0), 10, 24).Value;
        var soup = _fixture.Engine.CreateMesh(
            [.. sphere.Triangles.Select(i => sphere.Vertices[i])],
            [.. Enumerable.Range(0, sphere.Triangles.Length)],
            sphere.Metadata).Value;

        var pockets = _feature.Execute(soup, Defaults, []).Value;

        pockets.Should().ContainSingle();
        pockets[0].Point.Z.Should().BeApproximately(10, 0.1);
    }

    [Fact]
    public void CrestThatLeansOver_IsAPocket_VentedStraightUp()
    {
        // The face under the lean is far the larger of the two that meet at the crest, so the
        // surface there faces down - from the highest point of the cavity, where the air ends up.
        var ridge = LeaningRidge();
        var crest = _fixture.Engine.Evaluators.FindPeaks(ridge, Direction.Z).Value.Peaks[0];
        crest.Normal.Z.Should().BeLessThan(0, "the shape is only a test of this while its crest faces down");

        var pockets = _feature.Execute(ridge, Defaults, []).Value;

        pockets.Should().ContainSingle();
        pockets[0].Point.X.Should().BeApproximately(40, 0.01);
        pockets[0].Point.Z.Should().BeApproximately(10, 0.01);
        pockets[0].Depth.Should().Be(double.PositiveInfinity);

        // A channel that left along the surface normal would head down under the lean.
        pockets[0].Normal.Should().Be(Vector3.UnitZ);
    }

    [Fact]
    public void DimpleInTheUnderside_IsNotAPocket()
    {
        // The top of the notch is a high point of the surface too, but the mould stands up into
        // it from the bed: the silicone flows over the top of that, and no air is caught.
        var engine = _fixture.Engine;
        var block = engine.Generators.GenerateBox(new Vector3(0, 0, 0), new Vector3(40, 40, 20)).Value;
        var notch = engine.Generators.GenerateBox(new Vector3(15, 15, -5), new Vector3(25, 25, 8)).Value;
        var notched = engine.Booleans.Subtract(block, notch).Value;

        engine.Evaluators.FindPeaks(notched, Direction.Z).Value.Peaks
            .Should().Contain(peak => Math.Abs(peak.Point.Z - 8) < 0.01, "the shape is only a test of this while the notch has a top to find");

        var pockets = _feature.Execute(notched, Defaults, []).Value;

        pockets.Should().ContainSingle();
        pockets[0].Point.Z.Should().BeApproximately(20, 0.01);
    }

    [Fact]
    public void Map_AnswersAgainAsTheChannelsChange()
    {
        var map = _feature.Analyze(TwoTowers(bridgeTop: 5)).Value;

        map.Unvented(Defaults, []).Value.Should().HaveCount(2);
        map.Unvented(Defaults, [new Vector3(5, 5, 20)]).Value.Should().ContainSingle();
        map.Unvented(Defaults, [new Vector3(5, 5, 20), new Vector3(25, 5, 15)]).Value.Should().BeEmpty();
    }

    // A tall tower and a shorter one, joined low down by a bridge: the shorter tower's top is a
    // pocket that spills over the bridge into the taller one.
    private IMesh TwoTowers(double bridgeTop)
    {
        var engine = _fixture.Engine;
        var tall = engine.Generators.GenerateBox(new Vector3(0, 0, 0), new Vector3(10, 10, 20)).Value;
        var shorter = engine.Generators.GenerateBox(new Vector3(20, 0, 0), new Vector3(30, 10, 15)).Value;
        var bridge = engine.Generators.GenerateBox(new Vector3(8, 2, 0), new Vector3(22, 8, bridgeTop)).Value;

        var joined = engine.Booleans.Union(tall, bridge).Value;
        return engine.Booleans.Union(joined, shorter).Value;
    }

    // A thin blade 30 long, lying along Y and leaning over in +X: its crest at x = 40, z = 10
    // overhangs its foot, which reaches only to x = 10.
    private IMesh LeaningRidge()
    {
        Vector2[] outline = [new(0, 0), new(10, 0), new(40, 10), new(38, 9.6)];
        const double length = 30;

        var vertices = ImmutableArray.CreateBuilder<Vector3>();
        foreach (var y in new[] { 0.0, length })
        {
            foreach (var point in outline)
            {
                vertices.Add(new Vector3(point.X, y, point.Y));
            }
        }

        var n = outline.Length;
        var triangles = ImmutableArray.CreateBuilder<int>();
        for (var i = 0; i < n; i++)
        {
            var next = (i + 1) % n;

            // The side between this corner and the next, wound to face out.
            triangles.AddRange(i, n + next, next);
            triangles.AddRange(i, n + i, n + next);
        }

        for (var i = 1; i < n - 1; i++)
        {
            triangles.AddRange(0, i, i + 1);            // the end at y = 0, facing -Y
            triangles.AddRange(n, n + i + 1, n + i);    // the end at y = length, facing +Y
        }

        var engine = _fixture.Engine;
        var mesh = engine.CreateMesh(vertices.ToImmutable(), triangles.ToImmutable(), MeshMetadata.Named("leaning ridge")).Value;

        // A hand-wound mesh is only a fair test if it is a proper solid, the right way out.
        engine.Evaluators.ValidateTopology(mesh).Value.IsWatertight.Should().BeTrue();
        engine.Evaluators.GetStatistics(mesh).Value.Volume.Should().BeGreaterThan(0);

        return mesh;
    }

    private static void AssertNear(Vector3 actual, Vector3 expected, double tolerance = 0.5) =>
        actual.DistanceTo(expected).Should().BeLessThan(tolerance, $"expected near {expected} but was {actual}");
}
