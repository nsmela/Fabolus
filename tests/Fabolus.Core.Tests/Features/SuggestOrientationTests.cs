using System.Collections.Immutable;
using Fabolus.Core.Features.Orientation;
using Fabolus.Core.Features.Transforms;
using Fabolus.Core.Geometry;
using Fabolus.Tests.Fixtures;
using FluentAssertions;
using GeometryEngine.Core.Geometry.Primitives;
using Xunit;

namespace Fabolus.Tests.Features;

[Collection("GeometryEngine collection")]
public class SuggestOrientationTests
{
    private static readonly OrientationSettings Defaults = OrientationSettings.Default;

    private readonly GeometryEngineFixture _fixture;
    private readonly IGeometryEngine _engine;
    private readonly SuggestOrientation _feature;

    public SuggestOrientationTests(GeometryEngineFixture fixture)
    {
        _fixture = fixture;
        _engine = fixture.Engine;
        _feature = new SuggestOrientation(fixture.Engine);
    }

    // ---- What one way up is scored for -----------------------------------------------------

    [Fact]
    public void Sphere_HasNoIsland_AndOnePocketAtItsTop()
    {
        var sphere = _engine.Generators.GenerateSphere(new Vector3(0, 0, 0), 10, 32).Value;

        var score = _feature.Score(sphere, new Vector3(0.3, -0.5, 0.8), Defaults).Value;

        score.Islands.Should().Be(0);
        score.AirPockets.Should().Be(1);
        score.Height.Should().BeApproximately(20, 0.2);
    }

    [Fact]
    public void DimpleInTheTop_IsAnIsland_AsDeepAsTheDimple()
    {
        // The mould fills the dimple from above, and the bottom of that plug has only cavity
        // under it: it starts printing in mid-air.
        var score = _feature.Score(DimpledBlock(depth: 10), Vector3.UnitZ, Defaults).Value;

        score.Islands.Should().Be(1);
        score.DeepestIsland.Should().BeApproximately(10, 0.01);
    }

    [Fact]
    public void DimpleTurnedUnderneath_IsNotAnIsland()
    {
        // The same dimple in the underside is the mould standing up into the bolus from the
        // floor of the cavity. It prints from the bed up, and the silicone flows over it.
        var score = _feature.Score(DimpledBlock(depth: 10), -Vector3.UnitZ, Defaults).Value;

        score.Islands.Should().Be(0);
        score.AirPockets.Should().Be(1);
    }

    [Fact]
    public void DimpleInTheSide_IsOverhang_ButNotAnIsland()
    {
        // The plug of mould in it reaches the mould wall sideways at every layer, so nothing
        // starts in mid-air; its underside is a ceiling like any other.
        var score = _feature.Score(DimpledBlock(depth: 10), Vector3.UnitX, Defaults).Value;

        score.Islands.Should().Be(0);
    }

    [Fact]
    public void DimpleShallowerThanTheIslandDepth_IsLeftAlone()
    {
        var mesh = DimpledBlock(depth: 0.3);

        _feature.Score(mesh, Vector3.UnitZ, Defaults).Value.Islands.Should().Be(0);
        _feature.Score(mesh, Vector3.UnitZ, Defaults with { IslandDepth = 0.2 }).Value.Islands.Should().Be(1);
    }

    [Fact]
    public void EachTowerTop_IsAnAirPocket_AndTheFlatUndersideIsOne()
    {
        var mesh = TwoTowers();

        _feature.Score(mesh, Vector3.UnitZ, Defaults).Value.AirPockets.Should().Be(2);
        _feature.Score(mesh, -Vector3.UnitZ, Defaults).Value.AirPockets.Should().Be(1);
    }

    [Fact]
    public void PlateLyingFlat_OverhangsItsWholeTop_AndOnEdgeOnlyItsRim()
    {
        var plate = _engine.Generators.GenerateBox(new Vector3(0, 0, 0), new Vector3(60, 40, 4)).Value;

        var flat = _feature.Score(plate, Vector3.UnitZ, Defaults).Value;
        var onEdge = _feature.Score(plate, Vector3.UnitX, Defaults).Value;

        flat.CriticalOverhangArea.Should().BeApproximately(60 * 40, 0.01);
        flat.OverhangSeverity.Should().BeApproximately(60 * 40, 0.01);
        onEdge.CriticalOverhangArea.Should().BeApproximately(40 * 4, 0.01);

        // The block it stands in is the same box either way up.
        flat.BlockVolume.Should().BeApproximately(60 * 40 * 4, 0.01);
        onEdge.BlockVolume.Should().BeApproximately(60 * 40 * 4, 0.01);
        onEdge.Height.Should().BeApproximately(60, 0.01);
    }

    [Fact]
    public void OverhangBetweenTheWarningAndCriticalAngles_CountsInPart()
    {
        var box = _engine.Generators.GenerateBox(new Vector3(0, 0, 0), new Vector3(20, 10, 5)).Value;

        // Leant 35 degrees towards +X: the top is a 55 degree overhang, halfway through the
        // 45 to 65 band, and the +X side a 35 degree one, short of it.
        var lean = 35 * Math.PI / 180;
        var score = _feature.Score(box, new Vector3(Math.Sin(lean), 0, Math.Cos(lean)), Defaults).Value;

        score.CriticalOverhangArea.Should().BeApproximately(0, 0.01);
        score.WarningOverhangArea.Should().BeApproximately(20 * 10, 0.01);
        score.OverhangSeverity.Should().BeApproximately(20 * 10 * 0.5, 0.01);
    }

    [Fact]
    public void TopOfALeaningEdge_IsStillAnAirPocket()
    {
        var ridge = LeaningRidge();

        // What makes this the case to test: the face leaning over is far larger than the sliver
        // of slope beside it, so the surface normal at the very top of the solid points down.
        var top = _engine.Evaluators.FindPeaks(ridge, Direction.Y).Value.Peaks[0];
        top.Normal.Y.Should().BeNegative("otherwise this ridge does not lean enough to test anything");

        var score = _feature.Score(ridge, Vector3.UnitY, Defaults).Value;

        score.AirPockets.Should().Be(1, "the top of the cavity traps air whichever way its edge leans");
        score.Islands.Should().Be(0);
    }

    [Fact]
    public void BottomOfALeaningEdge_IsNotAnIsland()
    {
        // The same ridge hung downwards: its edge is the lowest point of the bolus and faces up
        // by its normal, but it is the floor of the cavity, with the bolus above it.
        var score = _feature.Score(LeaningRidge(), -Vector3.UnitY, Defaults).Value;

        score.Islands.Should().Be(0);
    }

    // ---- What is suggested ------------------------------------------------------------------

    [Fact]
    public void Plate_IsStoodOnItsShortEdge()
    {
        var plate = _engine.Generators.GenerateBox(new Vector3(0, 0, 0), new Vector3(60, 40, 4)).Value;

        var suggestions = _feature.Execute(plate, Defaults).Value;
        var best = suggestions.Candidates[0];

        // On the 40 x 4 edge: the least ceiling of any way of standing it square, in a block no
        // bigger than lying flat.
        Math.Abs(best.Up.X).Should().BeGreaterThan(0.99);
        best.Score.OverhangSeverity.Should().BeApproximately(40 * 4, 1.0);
        best.Score.BlockVolume.Should().BeApproximately(60 * 40 * 4, 100);

        suggestions.Current.IsCurrent.Should().BeTrue();
        suggestions.Current.Score.OverhangSeverity.Should().BeApproximately(60 * 40, 0.01);
    }

    [Fact]
    public void BolusSavedDimpleUp_IsNeverLeftThatWay()
    {
        var suggestions = _feature.Execute(DimpledBlock(depth: 10), Defaults).Value;

        suggestions.Current.Score.Islands.Should().Be(1);
        suggestions.IslandFree.Should().BeTrue();
        suggestions.Candidates.Should().OnlyContain(candidate => candidate.Score.Islands == 0);
    }

    [Fact]
    public void Suggestions_AreKeptApart()
    {
        var suggestions = _feature.Execute(TwoTowers(), Defaults).Value;
        var candidates = suggestions.Candidates;

        candidates.Count.Should().BeGreaterThan(1);

        var closest = Math.Cos(Defaults.SeparationDegrees * Math.PI / 180);
        for (var i = 0; i < candidates.Count; i++)
        {
            for (var j = i + 1; j < candidates.Count; j++)
            {
                candidates[i].Up.Dot(candidates[j].Up).Should().BeLessThanOrEqualTo(closest + 1e-9);
            }
        }
    }

    [Fact]
    public void TurningTheMeshAsSuggested_GivesTheScoreItWasSuggestedFor()
    {
        var mesh = TwoTowers();
        var best = _feature.Execute(mesh, Defaults).Value.Candidates[0];
        best.IsCurrent.Should().BeFalse("two towers standing up is not the best way to cast them");

        var (workspace, id) = GeometryEngineFixture.AddBody(Workspace.CreateEmpty(), mesh);
        var turned = new TransformMesh(_engine)
            .Rotate(workspace, id, (float)best.RotationRadians, best.RotationAxis).Value
            .GetActiveMesh().Value;

        var upright = _feature.Score(turned, Vector3.UnitZ, Defaults).Value;

        upright.Islands.Should().Be(best.Score.Islands);
        upright.AirPockets.Should().Be(best.Score.AirPockets);
        upright.Height.Should().BeApproximately(best.Score.Height, 0.01);
        upright.OverhangSeverity.Should().BeApproximately(best.Score.OverhangSeverity, best.Score.OverhangSeverity * 0.01 + 0.5);
        upright.BlockVolume.Should().BeApproximately(best.Score.BlockVolume, best.Score.BlockVolume * 0.001);
    }

    [Theory]
    [InlineData("chin_bolus.stl")]
    [InlineData("flat_vulva.stl")]
    [InlineData("scalp_bolus.stl")]
    public void AfterTakingTheBestSuggestion_AskingAgain_LeavesTheBolusAsItStands(string scan)
    {
        // The directions tried are spread relative to the mesh, so turning it tries a different
        // set, and one of those is nearly always a hair better than where the bolus now stands.
        // That is not a reason to turn it again.
        var mesh = _fixture.LoadStl(scan);
        var best = _feature.Execute(mesh, Defaults).Value.Candidates[0];
        best.IsCurrent.Should().BeFalse("none of these scans is saved the best way up");

        var (workspace, id) = GeometryEngineFixture.AddBody(Workspace.CreateEmpty(), mesh);
        var turned = new TransformMesh(_engine)
            .Rotate(workspace, id, (float)best.RotationRadians, best.RotationAxis).Value
            .GetActiveMesh().Value;

        var again = _feature.Execute(turned, Defaults).Value;

        again.Candidates[0].IsCurrent.Should().BeTrue();
        again.Candidates.Skip(1).Should().OnlyContain(candidate => !candidate.IsCurrent);
    }

    [Fact]
    public void SameMesh_IsGivenTheSameSuggestionsEveryTime()
    {
        var mesh = _fixture.LoadStl("eye_bolus.stl");

        var first = _feature.Execute(mesh, Defaults).Value;
        var second = _feature.Execute(mesh, Defaults).Value;

        second.Candidates.Select(candidate => candidate.Up)
            .Should().Equal(first.Candidates.Select(candidate => candidate.Up));
    }

    [Fact]
    public void ChinScan_HasAnIslandAsSaved_AndIsSuggestedAWayUpWithout()
    {
        // Lying flat as it was saved, the chin bolus has a dimple a little over a millimetre deep
        // in its upper face.
        var suggestions = _feature.Execute(_fixture.LoadStl("chin_bolus.stl"), Defaults).Value;

        suggestions.Current.Score.Islands.Should().Be(1);
        suggestions.IslandFree.Should().BeTrue();
        suggestions.Candidates[0].Score.OverhangSeverity
            .Should().BeLessThan(suggestions.Current.Score.OverhangSeverity / 5);
    }

    [Fact]
    public void CandidateAlreadyUpright_AsksForNoTurn()
    {
        var upright = new OrientationCandidate(Vector3.UnitZ, default);
        var upsideDown = new OrientationCandidate(-Vector3.UnitZ, default);
        var onItsSide = new OrientationCandidate(Vector3.UnitX, default);

        upright.IsCurrent.Should().BeTrue();
        upright.RotationRadians.Should().BeApproximately(0, 1e-12);

        upsideDown.RotationRadians.Should().BeApproximately(Math.PI, 1e-12);
        upsideDown.RotationAxis.Length.Should().BeApproximately(1, 1e-12);

        // +X stood on +Z is a quarter turn about -Y.
        onItsSide.RotationRadians.Should().BeApproximately(Math.PI / 2, 1e-12);
        onItsSide.RotationAxis.DistanceTo(-Vector3.UnitY).Should().BeLessThan(1e-12);
    }

    [Fact]
    public void SettingsThatMakeNoSense_AreRefused()
    {
        var sphere = _engine.Generators.GenerateSphere(new Vector3(0, 0, 0), 10, 16).Value;

        _feature.Execute(sphere, Defaults with { IslandDepth = 0 }).Error.Code.Should().Be("Orientation.InvalidDepth");
        _feature.Execute(sphere, Defaults with { WarningAngleDegrees = 70 }).Error.Code.Should().Be("Orientation.InvalidAngles");
        _feature.Execute(sphere, Defaults with { Samples = 3 }).Error.Code.Should().Be("Orientation.InvalidSearch");
        _feature.Execute(sphere, null!).Error.Code.Should().Be("Orientation.NullSettings");
    }

    // ---- How scored orientations are chosen between ----------------------------------------

    [Fact]
    public void Ranking_NoIsland_BeatsEverythingElse()
    {
        OrientationScore[] scores =
        [
            Scored(islands: 1, overhang: 0, pockets: 1, block: 100),
            Scored(islands: 0, overhang: 900, pockets: 5, block: 900),
        ];

        Best(scores).Should().Be(1);
    }

    [Fact]
    public void Ranking_OverhangCloseToTheLeast_IsSettledByAirPockets()
    {
        // The gap between the least and most overhang is 1000, so 10% of it is 100 of slack.
        OrientationScore[] scores =
        [
            Scored(islands: 0, overhang: 0, pockets: 3, block: 100),
            Scored(islands: 0, overhang: 90, pockets: 1, block: 100),
            Scored(islands: 0, overhang: 1000, pockets: 1, block: 100),
        ];

        Best(scores).Should().Be(1);
    }

    [Fact]
    public void Ranking_OverhangWellPastTheLeast_LosesHoweverFewItsAirPockets()
    {
        OrientationScore[] scores =
        [
            Scored(islands: 0, overhang: 0, pockets: 3, block: 100),
            Scored(islands: 0, overhang: 150, pockets: 1, block: 100),
            Scored(islands: 0, overhang: 1000, pockets: 1, block: 100),
        ];

        Best(scores).Should().Be(0);
    }

    [Fact]
    public void Ranking_EqualOnTheRest_TakesTheSmallerBlock_UnlessTheSizesAreAsGoodAsEqual()
    {
        OrientationScore[] apart =
        [
            Scored(islands: 0, overhang: 10, pockets: 1, block: 200),
            Scored(islands: 0, overhang: 40, pockets: 1, block: 100),
            Scored(islands: 0, overhang: 1000, pockets: 1, block: 100),
        ];
        Best(apart).Should().Be(1);

        // 104 is within 5% of 100, and has a quarter of the overhang.
        OrientationScore[] level =
        [
            Scored(islands: 0, overhang: 10, pockets: 1, block: 104),
            Scored(islands: 0, overhang: 40, pockets: 1, block: 100),
            Scored(islands: 0, overhang: 1000, pockets: 1, block: 100),
        ];
        Best(level).Should().Be(0);
    }

    [Fact]
    public void Ranking_KeepsTheBolusAsItStands_WhenTheBestIsNotBetterByMoreThanTheSlack()
    {
        // As it stands the bolus has ten more overhang than the best and a block 4% bigger:
        // inside the slack on both, though it would lose on its own merits.
        OrientationScore[] scores =
        [
            Scored(islands: 0, overhang: 50, pockets: 1, block: 104),
            Scored(islands: 0, overhang: 40, pockets: 1, block: 100),
            Scored(islands: 0, overhang: 1000, pockets: 1, block: 100),
        ];

        Best(scores).Should().Be(1);
        FirstChoice(scores, standing: 0).Should().Be(0);
    }

    [Theory]
    [InlineData(1, 50, 1, 100)]    // an island the best does not have
    [InlineData(0, 200, 1, 100)]   // overhang past the slack
    [InlineData(0, 50, 2, 100)]    // an air pocket more
    [InlineData(0, 50, 1, 110)]    // a block more than 5% bigger
    public void Ranking_TurnsTheBolus_WhenTheBestIsBetterOnAnyOfTheFour(
        int islands, double overhang, int pockets, double block)
    {
        OrientationScore[] scores =
        [
            Scored(islands, overhang, pockets, block),
            Scored(islands: 0, overhang: 40, pockets: 1, block: 100),
            Scored(islands: 0, overhang: 1000, pockets: 1, block: 100),
        ];

        FirstChoice(scores, standing: 0).Should().Be(1);
    }

    [Fact]
    public void Ranking_KeepsTheBolusAsItStands_EvenWhenAThirdWayUpPutsItOutsideTheSizeSlack()
    {
        // The standing block is more than 5% over the smallest (the third), so the sieve drops
        // it - and then prefers the second to the third on overhang. But the second is no
        // better than where the bolus stands: a little more overhang, a block 1% smaller.
        OrientationScore[] scores =
        [
            Scored(islands: 0, overhang: 15, pockets: 1, block: 106),
            Scored(islands: 0, overhang: 18, pockets: 1, block: 105),
            Scored(islands: 0, overhang: 30, pockets: 1, block: 100),
            Scored(islands: 0, overhang: 1000, pockets: 1, block: 100),
        ];

        Best(scores).Should().Be(1);
        FirstChoice(scores, standing: 0).Should().Be(0);
    }

    [Fact]
    public void Ranking_KeepsTheBolusAsItStands_OnlyAsTheFirstChoice()
    {
        // The bolus stands on an island. Far from the best, it is still in the running for
        // second place, and gets no favour there.
        OrientationScore[] scores =
        [
            Scored(islands: 1, overhang: 10, pockets: 1, block: 100),
            Scored(islands: 0, overhang: 40, pockets: 1, block: 100),
            Scored(islands: 0, overhang: 60, pockets: 1, block: 100),
        ];
        Vector3[] directions = [Vector3.UnitZ, Vector3.UnitX, Vector3.UnitY];

        var picks = OrientationRanking.Pick(
            scores, directions, count: 3, separationDegrees: 30, overhangBand: 0.1, sizeBand: 0.05, standing: 0);

        picks.Should().Equal(1, 2);
    }

    [Fact]
    public void Ranking_WithNoIslandFreeWayUp_OffersTheFewest_AndNoAlternativeWithMore()
    {
        OrientationScore[] scores =
        [
            Scored(islands: 2, overhang: 0, pockets: 1, block: 100),
            Scored(islands: 1, overhang: 500, pockets: 1, block: 100),
            Scored(islands: 3, overhang: 0, pockets: 1, block: 100),
        ];
        Vector3[] directions = [Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ];

        var picks = OrientationRanking.Pick(scores, directions, count: 3, separationDegrees: 30, overhangBand: 0.1, sizeBand: 0.05);

        picks.Should().Equal(1);
    }

    private static int Best(OrientationScore[] scores) =>
        OrientationRanking.Best(scores, [.. Enumerable.Range(0, scores.Length)], OrientationRanking.Slack(scores, 0.10), sizeBand: 0.05);

    // The first choice when the bolus stands the way the given score describes. The directions
    // are all one, so there is no second choice to muddy it.
    private static int FirstChoice(OrientationScore[] scores, int standing) =>
        OrientationRanking.Pick(
            scores,
            [.. Enumerable.Repeat(Vector3.UnitZ, scores.Length)],
            count: 1,
            separationDegrees: 30,
            overhangBand: 0.10,
            sizeBand: 0.05,
            standing)[0];

    private static OrientationScore Scored(int islands, double overhang, int pockets, double block) =>
        new(islands, islands > 0 ? 1.0 : 0.0, overhang, 0, overhang, pockets, Height: 1, FootprintArea: block);

    // ---- Shapes ------------------------------------------------------------------------------

    // A block with a square dimple let into the middle of its top.
    private IMesh DimpledBlock(double depth)
    {
        var block = _engine.Generators.GenerateBox(new Vector3(0, 0, 0), new Vector3(40, 40, 20)).Value;
        var dimple = _engine.Generators.GenerateBox(new Vector3(15, 15, 20 - depth), new Vector3(25, 25, 30)).Value;
        return _engine.Booleans.Subtract(block, dimple).Value;
    }

    // A tall tower and a shorter one, joined low down by a bridge.
    private IMesh TwoTowers()
    {
        var tall = _engine.Generators.GenerateBox(new Vector3(0, 0, 0), new Vector3(10, 10, 20)).Value;
        var shorter = _engine.Generators.GenerateBox(new Vector3(20, 0, 0), new Vector3(30, 10, 15)).Value;
        var bridge = _engine.Generators.GenerateBox(new Vector3(8, 2, 0), new Vector3(22, 8, 5)).Value;

        var joined = _engine.Booleans.Union(tall, bridge).Value;
        return _engine.Booleans.Union(joined, shorter).Value;
    }

    // A bar whose cross-section is a thin triangle leaning far over to +X, lying along Z, so that
    // with +Y up its top is the edge of a blade: a wide face leaning over on one side of the
    // edge, and on the other only a narrow strip of slope before the surface turns down.
    private IMesh LeaningRidge()
    {
        Vector2[] outline = [new(0, 0), new(10, 0), new(40, 10), new(38, 9.6)];
        const double length = 30;

        var vertices = ImmutableArray.CreateBuilder<Vector3>();
        foreach (var z in new[] { 0.0, length })
        {
            foreach (var point in outline)
            {
                vertices.Add(new Vector3(point.X, point.Y, z));
            }
        }

        var n = outline.Length;
        var triangles = ImmutableArray.CreateBuilder<int>();
        for (var i = 0; i < n; i++)
        {
            var next = (i + 1) % n;

            // The side between this corner and the next, wound to face out of a counter-clockwise outline.
            triangles.AddRange(i, next, n + next);
            triangles.AddRange(i, n + next, n + i);
        }

        for (var i = 1; i < n - 1; i++)
        {
            triangles.AddRange(0, i + 1, i);            // the end at z = 0, facing -Z
            triangles.AddRange(n, n + i, n + i + 1);    // the end at z = length, facing +Z
        }

        var mesh = _engine.CreateMesh(vertices.ToImmutable(), triangles.ToImmutable(), MeshMetadata.Named("leaning ridge")).Value;

        // A hand-wound mesh is only a fair test if it is a proper solid, the right way out.
        _engine.Evaluators.ValidateTopology(mesh).Value.IsWatertight.Should().BeTrue();
        _engine.Evaluators.GetStatistics(mesh).Value.Volume.Should().BeGreaterThan(0);

        return mesh;
    }
}
