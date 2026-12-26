using Fabolus.Core.Features.MeshIO;
using Fabolus.Core.Features.Moulds;
using Fabolus.Core.Geometry;
using Fabolus.Core.Geometry.Metadata;
using Fabolus.Tests.Fixtures;
using FluentAssertions;
using Xunit;

namespace Fabolus.Core.Tests.Features;

/// <summary>
/// The wall a new mould is proposed with: a fixed part, plus a small share of the body's longest
/// side.
/// </summary>
/// <remarks>
/// The figures are the ones the rule was settled on, so a change to either constant shows up here
/// as a different wall on a body of known size rather than as a constant that quietly moved.
/// </remarks>
[Collection("GeometryEngine collection")]
public class MouldWallSizingTests
{
    private readonly GeometryEngineFixture _fixture;

    public MouldWallSizingTests(GeometryEngineFixture fixture) => _fixture = fixture;

    [Theory]
    [InlineData(229.4, 18.44)]
    [InlineData(93.1, 16.40)]
    [InlineData(52.4, 15.79)]
    public void TheWallIsTheFixedPartPlusAShareOfTheLongestSide(double longestSide, double wall)
    {
        MouldWallSizing.ForLongestSide(longestSide).Should().BeApproximately(wall, 0.005);
    }

    /// <summary>About the same wall at every size: four times the body adds under three millimetres.</summary>
    [Fact]
    public void TheWallBarelyGrowsWithTheBody()
    {
        var small = MouldWallSizing.ForLongestSide(50);
        var large = MouldWallSizing.ForLongestSide(200);

        (large - small).Should().BeApproximately(2.25, 1e-9);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-40.0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void ASizeThatIsNotAPositiveNumber_LeavesTheFixedPart(double longestSide)
    {
        MouldWallSizing.ForLongestSide(longestSide).Should().Be(MouldWallSizing.FixedPart);
    }

    /// <summary>
    /// Whichever way the body lies. The longest side is the longest of the three, not the height
    /// or the footprint, so standing a body on end does not change the wall it is given.
    /// </summary>
    [Theory]
    [InlineData(200, 40, 60)]
    [InlineData(40, 200, 60)]
    [InlineData(40, 60, 200)]
    public void TheLongestSideIsTakenWhicheverAxisItLiesAlong(double x, double y, double z)
    {
        var box = _fixture.Engine.Generators.GenerateBox(new Vector3(0, 0, 0), new Vector3(x, y, z)).Value;
        var stats = box.Stats(_fixture.Engine)!;

        MouldWallSizing.LongestSide(stats.BoundsSize).Should().BeApproximately(200, 1e-6);
        MouldWallSizing.ForBody(stats).Should().BeApproximately(18.0, 1e-6);
    }

    /// <summary>
    /// The rule on the bodies it was settled on: the largest, a middling and the smallest of the
    /// saved test moulds, each taken back to the body its mould was built round - as the mould
    /// step is handed it, so with the rotation it was saved with.
    /// </summary>
    [Theory]
    [InlineData("larynx_large.3mf", 229.40, 18.44)]
    [InlineData("chin.3mf", 93.36, 16.40)]
    [InlineData("nose.3mf", 52.44, 15.79)]
    public void TheSavedTestBodies_GetTheWallTheRuleGivesThem(string file, double longestSide, double wall)
    {
        var stats = BodyOf(file).Stats(_fixture.Engine)!;

        MouldWallSizing.LongestSide(stats.BoundsSize).Should().BeApproximately(longestSide, 0.01);
        MouldWallSizing.ForBody(stats).Should().BeApproximately(wall, 0.005);
    }

    /// <summary>The body a saved mould was built round: the entry with its mould taken off again.</summary>
    private IMesh BodyOf(string file)
    {
        var opened = new ImportMesh(_fixture.Engine)
            .Execute(Workspace.CreateEmpty(), _fixture.GetAssetPath(Path.Combine("3mf", file)));
        opened.IsSuccess.Should().BeTrue(opened.IsFailure ? opened.Error.Description : "");

        var cleared = new ClearMould(_fixture.Engine).Execute(opened.Value);
        cleared.IsSuccess.Should().BeTrue(cleared.IsFailure ? cleared.Error.Description : "");
        cleared.Value.GetActiveRecord().Value.MouldDefinition().Should().BeNull();

        return cleared.Value.GetActiveMesh().Value;
    }
}
