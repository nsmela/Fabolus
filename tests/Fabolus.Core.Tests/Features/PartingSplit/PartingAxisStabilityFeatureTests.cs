using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Core.Geometry.Metadata;
using Fabolus.Tests.Diagnostics;
using Fabolus.Tests.Fixtures;
using FluentAssertions;
using Xunit;

namespace Fabolus.Core.Tests.Features.PartingSplit;

/// <summary>
/// That the pull axis chosen from a line's footprint follows the line and not its samples, on the
/// saved bodies. Fairing moves a traced line about a fifth of a millimetre and its best-fit normal
/// about a fifth of a degree; the axis chosen for the two lines used to differ by 4 to 20 degrees on
/// five of the eight.
/// </summary>
[Collection("GeometryEngine collection")]
public class PartingAxisStabilityFeatureTests
{
    private readonly IGeometryEngine _engine;
    private readonly GeometryEngineFixture _fixture;
    private readonly PartingMeshFeature _sut;

    public PartingAxisStabilityFeatureTests(GeometryEngineFixture fixture)
    {
        _fixture = fixture;
        _engine = fixture.Engine;
        _sut = new PartingMeshFeature(_engine);
    }

    private static PartingLineParameters Traced => new()
    {
        Source = PartingLineSource.ExtrusionBorder,
        PullDirection = Vector3.UnitY,
    };

    // The line as the view asks for it.
    private static PartingLineParameters Faired => Traced with
    {
        Fairing = PartingLineFairingOptions.Default with { BackwardStepMm = 1.0 },
    };

    private PartingLine Line(string file, PartingLineParameters recipe)
    {
        var body = _sut.GetBodyMesh(
            SavedMoulds.Mould(SavedMoulds.Open(_engine, _fixture.GetAssetPath("3mf/" + file)).Value).Value).Value;

        var line = _sut.GeneratePartingLineFromBody(body, recipe);
        line.IsSuccess.Should().BeTrue(line.IsFailure ? line.Error.Description : "");
        return line.Value;
    }

    private static double Degrees(Vector3 a, Vector3 b) =>
        Math.Acos(Math.Clamp(Math.Abs(a.Normalize().Dot(b.Normalize())), 0.0, 1.0)) * 180.0 / Math.PI;

    [Theory]
    [InlineData("chin.3mf")]
    [InlineData("ear.3mf")]
    [InlineData("eye.3mf")]
    [InlineData("larynx_large.3mf")]
    [InlineData("larynx_small.3mf")]
    [InlineData("nose.3mf")]
    [InlineData("scalp.3mf")]
    [InlineData("test bolus standard.3mf")]
    public void TheTracedLineAndTheFairedOne_AreGivenAxesWithinADegreeOfEachOther(string file)
    {
        var traced = Line(file, Traced);
        var faired = Line(file, Faired);

        Degrees(PartingAxisFit.FittedNormal(traced.Loops[0]), PartingAxisFit.FittedNormal(faired.Loops[0]))
            .Should().BeLessThan(0.5, "fairing moves the line a fraction of a millimetre, and its plane hardly at all");

        foreach (var objective in new[] { PartingAxisObjective.Loft, PartingAxisObjective.HeightField })
        {
            var options = PartingAxisOptions.Default with { Objective = objective };

            var forTraced = PartingAxisFit.Choose(traced, options);
            var forFaired = PartingAxisFit.Choose(faired, options);

            Degrees(forTraced.Axis, forFaired.Axis).Should().BeLessThan(1.0,
                $"for a {objective} the traced line's axis is {forTraced.TiltDeg:F2} degrees off its normal and the faired line's {forFaired.TiltDeg:F2}");
        }
    }

    /// <summary>
    /// On the bodies whose line goes once round: no sample of the faired line is behind the one before
    /// it, seen along the line's own normal. A loft folds over along the whole of such a step.
    /// </summary>
    [Theory]
    [InlineData("chin.3mf")]
    [InlineData("ear.3mf")]
    [InlineData("eye.3mf")]
    [InlineData("larynx_small.3mf")]
    [InlineData("nose.3mf")]
    [InlineData("scalp.3mf")]
    [InlineData("test bolus standard.3mf")]
    public void TheLineTheViewAsksFor_NeverStepsBackwardsRoundItsOwnNormal(string file)
    {
        var faired = Line(file, Faired);
        var normal = PartingAxisFit.FittedNormal(faired.Loops[0]);

        var seen = PartingAxisFit.Score(faired, normal);

        seen.BackSteps.Should().Be(0, $"it runs backwards by {seen.BackwardDeg:F3} degrees of bearing in all");
    }
}
