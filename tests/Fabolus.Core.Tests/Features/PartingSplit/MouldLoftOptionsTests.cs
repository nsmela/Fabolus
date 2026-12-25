using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Tests.Diagnostics;
using Fabolus.Tests.Fixtures;
using FluentAssertions;
using Xunit;

namespace Fabolus.Core.Tests.Features.PartingSplit;

/// <summary>
/// The two choices a recipe can turn on in the mould loft: the ring it starts from checked against the
/// body, and its bearings taken from the point the line doubles back least about.
/// </summary>
[Collection("GeometryEngine collection")]
public class MouldLoftOptionsTests
{
    private readonly GeometryEngineFixture _assets;
    private readonly IGeometryEngine _engine;

    public MouldLoftOptionsTests(GeometryEngineFixture assets)
    {
        _assets = assets;
        _engine = assets.Engine;
    }

    private static PartingMeshParameters Recipe => PartingMeshParameters.Default with
    {
        AxisSource = PartingMeshAxisSource.PartingLine,
        Sweep = PartingMeshSweep.MouldLoft,
        Axis = Vector3.UnitY,
    };

    [Fact]
    public void Loft_OverAWallThinnerThanTheBleed_LeavesItsRingOutsideTheBody()
    {
        var (mould, body, line, axis) = Larynx();

        var loft = new PartingTools(_engine).GenerateMouldLoftFlangeMesh(line.Loops[0], axis, body.Mesh, mould.Mesh).Value;

        Outside(loft, body, line.Loops[0].Count).Should().BeGreaterThan(0,
            "the ring is put 2.5 mm in along the normal, and at two points of this body that is out of its far side");
    }

    [Fact]
    public void Loft_WithItsRingSealed_StartsInsideTheBodyAllRound()
    {
        var (mould, body, line, axis) = Larynx();

        var loft = new PartingTools(_engine).GenerateMouldLoftFlangeMesh(
            line.Loops[0], axis, body.Mesh, mould.Mesh, options: new PartingLoftOptions { SealBleedRing = true });

        loft.IsSuccess.Should().BeTrue(loft.IsFailure ? loft.Error.Description : "");
        using var index = _engine.Spatial.IndexFor(body.Mesh).Value;
        var ring = loft.Value.Vertices.Take(line.Loops[0].Count).Select(v => index.SignedDistance(v)).ToList();
        ring.Max().Should().BeLessThan(-0.1, "a ring that only grazes the body is one rounding error from a breach");
    }

    [Fact]
    public void Loft_WithItsRingSealed_MovesNothingWhereTheRingWasWellInside()
    {
        var mould = Mould("3mf/test bolus standard.3mf");
        var feature = new PartingMeshFeature(_engine);
        var body = feature.GetBodyMesh(mould).Value;
        var line = feature.GeneratePartingLineFromThickness(body).Value;
        var axis = PartingMeshFeature.ResolveAxis(line, Recipe).Value.Axis;
        var tools = new PartingTools(_engine);

        var plain = tools.GenerateMouldLoftFlangeMesh(line.Loops[0], axis, body.Mesh, mould.Mesh).Value;
        var sealedRing = tools.GenerateMouldLoftFlangeMesh(
            line.Loops[0], axis, body.Mesh, mould.Mesh, options: new PartingLoftOptions { SealBleedRing = true }).Value;

        using var index = _engine.Spatial.IndexFor(body.Mesh).Value;
        int n = line.Loops[0].Count;
        for (int i = 0; i < n; i++)
        {
            if (index.SignedDistance(plain.Vertices[i]) < -0.5)
                sealedRing.Vertices[i].Should().Be(plain.Vertices[i]);
        }
    }

    [Fact]
    public void Loft_SealedAndThickenedFacingItsFolds_GivesTheSmallLarynxACutterThatPassesBothGates()
    {
        // The body the loft was refused on twice over: two points of its ring out of the far side of a
        // wall a millimetre thick, and a cutter crossing itself 71 times along one fold.
        var mould = Mould("3mf/larynx_small.3mf");
        var feature = new PartingMeshFeature(_engine);
        var body = feature.GetBodyMesh(mould).Value;
        var line = feature.GeneratePartingLineFromBody(
            body, new PartingLineParameters { Source = PartingLineSource.ExtrusionBorder, PullDirection = Vector3.UnitY }).Value;

        (int Breached, int Crossings) Through(PartingMeshParameters parameters)
        {
            var recipe = PartingMeshFeature.ResolveAxis(line, parameters).Value;
            var contour = feature.GenerateOuterContour(mould, recipe).Value;
            var surface = feature.GenerateFlangeSurface(line, contour, recipe, body).Value;
            int breached = feature.InspectFlangeSeal(surface, body, line, recipe).Value.Count(p => !p.IsSealed);
            var cutter = feature.ExtrudeFlange(surface, recipe).Value;
            return (breached, _engine.Evaluators.CountSelfIntersections(cutter).Value);
        }

        var asItWas = Through(Recipe with { AxisSource = PartingMeshAxisSource.LineFootprint });
        asItWas.Breached.Should().BeGreaterThan(0);
        asItWas.Crossings.Should().BeGreaterThan(0);

        var now = Through(Recipe with
        {
            AxisSource = PartingMeshAxisSource.LineFootprint,
            Thickening = PartingMeshThickening.ExtrudeFacingFolds,
            Loft = new PartingLoftOptions { SealBleedRing = true, Centre = PartingLoftCentre.LeastDoublingBack },
        });

        now.Breached.Should().Be(0);
        now.Crossings.Should().Be(0);
    }

    [Fact]
    public void Centre_OfAFootprintSeenWholeFromSomewhereElse_IsMovedThere()
    {
        // A dart: a kite with its bottom corner pushed in. From the top of it every edge runs the same
        // way round; from down in either bottom corner the far bottom edge runs backwards. The points
        // are crowded into one bottom corner, which is where their mean then sits.
        var corners = new[] { new Vector2(0, 0), new Vector2(4, 1), new Vector2(8, 0), new Vector2(4, 10) };
        var flat = new List<Vector2>();
        for (int k = 0; k < corners.Length; k++)
        {
            var from = corners[k];
            var to = corners[(k + 1) % corners.Length];
            bool last = k == corners.Length - 1;

            // Twenty points an edge, and three hundred more over the last tenth of the last one.
            for (int i = 0; i < (last ? 18 : 20); i++) flat.Add(from + ((to - from) * (i / 20.0)));
            if (last)
                for (int i = 0; i < 300; i++) flat.Add(from + ((to - from) * (0.9 + (i / 3000.0))));
        }

        var mean = Vector2.Zero;
        foreach (var p in flat) mean += p;
        mean /= flat.Count;
        PartingTools.LoftDoublingBack([.. flat], mean).Should().BeGreaterThan(0.0, "the mean sits where the far edge is seen from behind");

        var centre = PartingTools.LoftCentreOfLeastDoublingBack([.. flat], mean);

        PartingTools.LoftDoublingBack([.. flat], centre).Should().Be(0.0);
    }

    [Fact]
    public void Centre_OfAFootprintSeenWholeFromItsMean_StaysAtItsMean()
    {
        var flat = Enumerable.Range(0, 90)
            .Select(i => new Vector2(30 * Math.Cos(i * Math.PI / 45), 20 * Math.Sin(i * Math.PI / 45)))
            .ToArray();
        var mean = new Vector2(flat.Average(p => p.X), flat.Average(p => p.Y));

        PartingTools.LoftCentreOfLeastDoublingBack(flat, mean).Should().Be(mean);
    }

    private (MouldMesh Mould, BodyMesh Body, PartingLine Line, Vector3 Axis) Larynx()
    {
        var mould = Mould("3mf/larynx_small.3mf");
        var feature = new PartingMeshFeature(_engine);
        var body = feature.GetBodyMesh(mould).Value;
        var line = feature.GeneratePartingLineFromThickness(body).Value;
        return (mould, body, line, PartingMeshFeature.ResolveAxis(line, Recipe).Value.Axis);
    }

    private int Outside(IMesh loft, BodyMesh body, int ringPoints)
    {
        using var index = _engine.Spatial.IndexFor(body.Mesh).Value;
        return loft.Vertices.Take(ringPoints).Count(v => index.SignedDistance(v) >= 0.0);
    }

    private MouldMesh Mould(string asset)
    {
        var opened = SavedMoulds.Open(_engine, _assets.GetAssetPath(asset));
        opened.IsSuccess.Should().BeTrue();
        return SavedMoulds.Mould(opened.Value).Value;
    }
}
