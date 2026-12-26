using System.Collections.Immutable;
using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Core.Geometry.Metadata;
using Fabolus.Tests.Fixtures;
using FluentAssertions;
using Xunit;

namespace Fabolus.Core.Tests.Features.PartingSplit;

/// <summary>
/// Clearing the specks a height-field cut leaves: the surface round a speck moved into the body's
/// cavity, along the axis and nowhere else, so that it is still a height field afterwards.
/// </summary>
[Collection("GeometryEngine collection")]
public class HeightFieldClearTests
{
    private readonly IGeometryEngine _engine;
    private readonly PartingMeshFeature _sut;

    public HeightFieldClearTests(GeometryEngineFixture fixture)
    {
        _engine = fixture.Engine;
        _sut = new PartingMeshFeature(_engine);
    }

    /// <summary>A level surface over a square of forty millimetres, a node every millimetre.</summary>
    private IMesh Level(double height)
    {
        const int nodes = 41;
        var heights = new double[nodes * nodes];
        Array.Fill(heights, height);
        return HeightFieldParting.Surface(_engine, new HeightFieldGrid
        {
            Axis = Vector3.UnitZ, U = Vector3.UnitX, V = Vector3.UnitY, U0 = -20.0, V0 = -20.0, Cell = 1.0,
            Nu = nodes, Nv = nodes, Heights = heights,
        }).Value;
    }

    /// <summary>A sliver a few tenths of a millimetre across, standing in for what a cut left at a place.</summary>
    private IMesh Sliver(Vector3 at)
    {
        ImmutableArray<Vector3> corners =
        [
            at, at + new Vector3(0.3, 0.0, 0.0), at + new Vector3(0.0, 0.3, 0.0), at + new Vector3(0.0, 0.0, 0.05),
        ];
        ImmutableArray<int> faces = [0, 2, 1, 0, 1, 3, 1, 2, 3, 2, 0, 3];
        return _engine.CreateMesh(corners, faces, MeshMetadata.Named("sliver")).Value;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SinkHeightFieldAround_MovesThePointsThatSkimTheBodyByASpeckIntoIt_AlongTheAxisOnly(bool speckIsUnder)
    {
        // A sphere of radius ten and a level surface a fifth of a millimetre clear of it, over its
        // top or under its bottom. The cut has left a sliver between them at the pole.
        var body = BodyMesh.Create(_engine.Generators.GenerateSphere(Vector3.Zero, 10.0, 48).Value).Value;
        double side = speckIsUnder ? 1.0 : -1.0;
        var surface = Level(side * 10.2);
        IMesh[] speck = [Sliver(new Vector3(0.0, 0.0, side * 10.05))];

        var sunk = _sut.SinkHeightFieldAround(
            surface, body, speckIsUnder ? speck : [], speckIsUnder ? [] : speck, Vector3.UnitZ, PartingMeshParameters.DefaultDepth);

        sunk.IsSuccess.Should().BeTrue(sunk.IsFailure ? sunk.Error.Description : "");
        sunk.Value.Moved.Should().BeGreaterThan(0);

        var before = surface.Vertices;
        var after = sunk.Value.Surface.Vertices;
        after.Length.Should().Be(before.Length);
        sunk.Value.Surface.Triangles.Should().Equal(surface.Triangles);

        int moved = 0;
        for (int i = 0; i < before.Length; i++)
        {
            // Never across the axis.
            after[i].X.Should().Be(before[i].X);
            after[i].Y.Should().Be(before[i].Y);
            if (after[i].Z == before[i].Z) continue;

            moved++;

            // Toward the sphere, to a place inside it by the cut's depth and a margin, and only from
            // within reach of the sliver.
            (side * (before[i].Z - after[i].Z)).Should().BeGreaterThan(0.0);
            after[i].Length.Should().BeLessThan(10.0 - PartingMeshParameters.DefaultDepth);
            Math.Sqrt((before[i].X * before[i].X) + (before[i].Y * before[i].Y)).Should().BeLessThan(2.5);
        }

        moved.Should().Be(sunk.Value.Moved);

        // The node over the pole skims the sphere and is beside the sliver, so it is one of them.
        after[(20 * 41) + 20].Z.Should().NotBe(before[(20 * 41) + 20].Z);

        // And it is still a surface with one height over every point.
        HeightFieldParting.Read(sunk.Value.Surface, Vector3.UnitZ).IsSuccess.Should().BeTrue();
    }

    [Fact]
    public void SinkHeightFieldAround_WithNoSpeckWithinReach_LeavesTheSurfaceAsItWas()
    {
        var body = BodyMesh.Create(_engine.Generators.GenerateSphere(Vector3.Zero, 10.0, 48).Value).Value;
        var surface = Level(10.2);

        // Fifteen millimetres off to one side: nothing of the surface that skims the sphere is near it.
        var sunk = _sut.SinkHeightFieldAround(
            surface, body, [Sliver(new Vector3(15.0, 0.0, 10.1))], [], Vector3.UnitZ, PartingMeshParameters.DefaultDepth);

        sunk.IsSuccess.Should().BeTrue();
        sunk.Value.Moved.Should().Be(0);
        sunk.Value.Surface.Should().BeSameAs(surface);
    }
}
