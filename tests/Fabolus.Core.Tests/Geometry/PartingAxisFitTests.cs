using Fabolus.Core.Geometry;
using FluentAssertions;
using Xunit;

namespace Fabolus.Core.Tests.Geometry;

/// <summary>
/// The axis a parting surface is built on is chosen for what the surface inherits from it: a footprint
/// that crosses itself or runs backwards, and line climbing past the print limit. These pin that the
/// choice leaves a line with nothing wrong on the axis it had, and finds the direction a line that
/// overhangs itself is simple from.
/// </summary>
public class PartingAxisFitTests
{
    [Fact]
    public void Choose_GivenAFlatLoop_KeepsItsFittedNormal()
    {
        var line = new PartingLine([Ring(_ => (30.0, 0.0))]);

        var chosen = PartingAxisFit.Choose(line);

        chosen.TiltDeg.Should().BeApproximately(0.0, 1e-9, "nothing is gained by leaving the plane the loop lies in");
        Math.Abs(chosen.Axis.Dot(Vector3.UnitY)).Should().BeApproximately(1.0, 1e-9);
        chosen.FootprintCrossings.Should().Be(0);
        chosen.BackSteps.Should().Be(0);
        chosen.SteepLengthMm.Should().Be(0.0);
    }

    [Fact]
    public void Choose_GivenALoopThatOverhangsItself_FindsTheDirectionItsFootprintIsSimpleFrom()
    {
        var line = new PartingLine([Overhanging()]);
        var fitted = PartingAxisFit.Score(line, PartingAxisFit.FittedNormal(line.Loops[0]));
        fitted.FootprintCrossings.Should().BeGreaterThan(0, "the loop is built to cross itself seen along its fitted normal");

        var chosen = PartingAxisFit.Choose(line);

        chosen.FootprintCrossings.Should().Be(0);
        chosen.BackwardDeg.Should().BeLessThan(fitted.BackwardDeg);
        chosen.TiltDeg.Should().BeGreaterThan(0.0).And.BeLessThanOrEqualTo(PartingAxisOptions.Default.MaxTiltDeg + 1e-6);
    }

    [Fact]
    public void Choose_HeldToTheFittedNormal_ReportsTheLineAsItIs()
    {
        var line = new PartingLine([Overhanging()]);

        var held = PartingAxisFit.Choose(line, PartingAxisOptions.Default with { MaxTiltDeg = 0.0 });

        held.TiltDeg.Should().BeApproximately(0.0, 1e-6);
        held.FootprintCrossings.Should().BeGreaterThan(0);
    }

    [Fact]
    public void Choose_AskedTwice_GivesTheSameAxis()
    {
        var line = new PartingLine([Overhanging()]);

        PartingAxisFit.Choose(line).Axis.Should().Be(PartingAxisFit.Choose(line).Axis,
            "the axis is part of a recipe that has to replay");
    }

    [Fact]
    public void Score_MeasuresTheLengthClimbingPastTheLimit()
    {
        // A square in the plane across Y with two risers straight up it, 6 mm each.
        var loop = new List<Vector3>
        {
            new(0, 0, 0), new(20, 0, 0), new(20, 0, 20), new(20, 6, 20), new(0, 6, 20), new(0, 0, 20),
        };

        var score = PartingAxisFit.Score(new PartingLine([loop]), Vector3.UnitY);

        score.SteepLengthMm.Should().BeApproximately(12.0, 1e-9);
        score.SteepestClimbDeg.Should().BeApproximately(90.0, 1e-6);
        score.HeightRangeMm.Should().BeApproximately(6.0, 1e-9);
    }

    /// <summary>A loop round the Y axis, a point every two degrees, with its radius and height given by bearing.</summary>
    private static List<Vector3> Ring(Func<double, (double Radius, double Height)> at)
    {
        var loop = new List<Vector3>();
        for (int degrees = 0; degrees < 360; degrees += 2)
        {
            var (radius, height) = at(degrees);
            loop.Add(Point(degrees, radius, height));
        }

        return loop;
    }

    private static Vector3 Point(double degrees, double radius, double height)
    {
        double bearing = degrees * Math.PI / 180.0;
        return new Vector3(radius * Math.Cos(bearing), height, radius * Math.Sin(bearing));
    }

    /// <summary>
    /// A ring that climbs 10 mm in one step while running a little way back round, then comes down
    /// again over the next quarter turn. Seen from above the step lies back across the ring it left -
    /// a notch that overhangs - and from a few degrees to one side it does not.
    /// </summary>
    private static List<Vector3> Overhanging()
    {
        var loop = new List<Vector3>();
        for (int degrees = 0; degrees <= 200; degrees += 2) loop.Add(Point(degrees, 30.0, 0.0));

        loop.Add(Point(196, 29.0, 10.0));
        loop.Add(Point(202, 31.0, 10.0));

        for (int degrees = 204; degrees <= 300; degrees += 2)
        {
            double t = (degrees - 204) / 96.0;
            loop.Add(Point(degrees, 31.0 - t, 10.0 * (1.0 - t)));
        }

        for (int degrees = 302; degrees < 360; degrees += 2) loop.Add(Point(degrees, 30.0, 0.0));
        return loop;
    }
}
