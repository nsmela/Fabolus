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
    public void Choose_GivenOneShortSteepStep_StaysOnTheFittedNormal()
    {
        // A flat ring with a step of a millimetre and a half in it, steeper than the limit and shorter
        // than the length that is worth moving the axis for.
        var line = new PartingLine([Ring(d => (30.0, d is >= 100 and <= 160 ? 1.5 * (160 - d) / 60.0 : 0.0))]);
        var fitted = PartingAxisFit.Score(line, PartingAxisFit.FittedNormal(line.Loops[0]));
        fitted.SteepestClimbDeg.Should().BeGreaterThan(45.0, "the step is built steeper than the limit");

        var chosen = PartingAxisFit.Choose(line);

        chosen.TiltDeg.Should().BeLessThan(1e-3,
            "the steepest single climb is reported, not chosen on: leaving the fitted normal for it costs slope everywhere else");
    }

    [Fact]
    public void Choose_ForALoft_LeavesTheFittedNormalToStopTheFootprintRunningBackwards()
    {
        var line = new PartingLine([SteppingBack()]);
        var fitted = PartingAxisFit.Score(line, PartingAxisFit.FittedNormal(line.Loops[0]));
        fitted.FootprintCrossings.Should().Be(0, "the loop is built to run backwards without crossing itself");
        fitted.BackSteps.Should().BeGreaterThan(0);

        var chosen = PartingAxisFit.Choose(line, PartingAxisOptions.Default with { Objective = PartingAxisObjective.Loft });

        fitted.BackwardDeg.Should().BeGreaterThan(PartingAxisOptions.Default.BackwardToleranceDeg, "the step back is built longer than the margin");
        chosen.TiltDeg.Should().BeGreaterThan(0.0);
        chosen.BackwardDeg.Should().BeLessThan(fitted.BackwardDeg,
            "a loft folds where its line runs backwards, and the normal is left for a direction that runs back less when the saving is more than the margin");
    }

    [Fact]
    public void Choose_ForALoft_StaysOnTheFittedNormalForAStepBackOfOneSample()
    {
        // The same ring with one sample put a third of a millimetre behind the one before it where it
        // climbs: what a traced line does by chance, and what moved the axis of two saved bodies by
        // 8 and 13 degrees when any step backwards at all was enough to leave the normal for.
        var loop = Ring(d => (30.0, d is >= 100 and <= 160 ? 6.0 * (d - 100) / 60.0 : d is > 160 and <= 220 ? 6.0 * (220 - d) / 60.0 : 0.0));
        loop[65] = Point(127.4, 30.0, loop[65].Y);
        var line = new PartingLine([loop]);

        var fitted = PartingAxisFit.Score(line, PartingAxisFit.FittedNormal(line.Loops[0]));
        fitted.BackSteps.Should().Be(1, "sample 65 is at 127.4 degrees and the one before it at 128");
        fitted.BackwardDeg.Should().BeLessThan(PartingAxisOptions.Default.BackwardToleranceDeg);

        var chosen = PartingAxisFit.Choose(line, PartingAxisOptions.Default with { Objective = PartingAxisObjective.Loft });

        chosen.TiltDeg.Should().BeLessThan(1e-3, "one sample out of place is not the way the line goes");
    }

    [Fact]
    public void Choose_GivenTwoLinesAFractionOfAMillimetreApart_GivesThemTheSameAxis()
    {
        // A ring that climbs and comes down, and the same ring with every sample moved a fifth of a
        // millimetre one way or the other along the axis and round the ring.
        (double Radius, double Height) Shape(double d) =>
            (30.0, d is >= 100 and <= 160 ? 8.0 * (d - 100) / 60.0 : d is > 160 and <= 220 ? 8.0 * (220 - d) / 60.0 : 0.0);

        var smooth = Ring(Shape);
        var rough = new List<Vector3>();
        for (int i = 0; i < smooth.Count; i++)
        {
            double degrees = (2.0 * i) + (0.38 * Math.Sin(i * 2.399));
            var (radius, height) = Shape(2.0 * i);
            rough.Add(Point(degrees, radius + (0.2 * Math.Sin(i * 1.7)), height + (0.2 * Math.Cos(i * 2.9))));
        }

        foreach (var objective in new[] { PartingAxisObjective.Loft, PartingAxisObjective.HeightField })
        {
            var options = PartingAxisOptions.Default with { Objective = objective };
            var one = PartingAxisFit.Choose(new PartingLine([smooth]), options).Axis;
            var other = PartingAxisFit.Choose(new PartingLine([rough]), options).Axis;

            double apart = Math.Acos(Math.Clamp(Math.Abs(one.Dot(other)), 0.0, 1.0)) * 180.0 / Math.PI;
            apart.Should().BeLessThan(1.0, $"the two lines are the same line to a fifth of a millimetre ({objective})");
        }
    }

    [Fact]
    public void Choose_AskedForTheAxisSquarestToTheMould_TakesItFromTheDirectionsThatAreNoWorse()
    {
        // A flat ring leaning 15 degrees off square to the mould's own axis: every direction round its
        // normal is as good as the normal, so the one nearest square is as far toward it as the bound
        // lets the axis go.
        double lean = 15.0 * Math.PI / 180.0;
        var loop = Ring(_ => (30.0, 0.0))
            .Select(p => new Vector3(p.X, (p.Y * Math.Cos(lean)) - (p.Z * Math.Sin(lean)), (p.Y * Math.Sin(lean)) + (p.Z * Math.Cos(lean))))
            .ToList();
        var line = new PartingLine([loop]);

        double Lean(Vector3 axis) => Math.Asin(Math.Clamp(Math.Abs(axis.Normalize().Dot(Vector3.UnitZ)), 0.0, 1.0)) * 180.0 / Math.PI;
        Lean(PartingAxisFit.FittedNormal(loop)).Should().BeApproximately(15.0, 1e-6);

        var nearest = PartingAxisFit.Choose(line);
        var squarest = PartingAxisFit.Choose(line, PartingAxisOptions.Default with { TieBreak = PartingAxisTieBreak.SquarestToMould, MaxTiltDeg = 10.0 });

        nearest.TiltDeg.Should().BeLessThan(1e-3, "unasked, a tie goes to the line's own normal");
        Lean(squarest.Axis).Should().BeLessThan(5.5, "ten degrees of the fifteen can be taken back");
        squarest.TiltDeg.Should().BeLessThanOrEqualTo(10.0 + 1e-6);
    }

    [Fact]
    public void Choose_ForAHeightField_DoesNotMoveForAFootprintThatOnlyRunsBackwards()
    {
        var line = new PartingLine([SteppingBack()]);

        var chosen = PartingAxisFit.Choose(line, PartingAxisOptions.Default with { Objective = PartingAxisObjective.HeightField });

        chosen.TiltDeg.Should().BeLessThan(1e-3, "a height field has no centre for the footprint to run backwards about");
    }

    [Fact]
    public void Choose_GivenOneLoopLyingOverAnother_FindsTheDirectionTheyLieApartFrom()
    {
        // A ring, and a small one 10 mm above it whose footprint straddles the big one's.
        var big = Ring(_ => (30.0, 0.0));
        var small = Ring(_ => (5.0, 10.0)).Select(p => p + new Vector3(34.0, 0.0, 0.0)).ToList();
        var line = new PartingLine([big, small]);
        PartingAxisFit.Score(line, Vector3.UnitY).FootprintOverlaps.Should().BeGreaterThan(0);

        foreach (var objective in new[] { PartingAxisObjective.Loft, PartingAxisObjective.HeightField })
        {
            var chosen = PartingAxisFit.Choose(line, PartingAxisOptions.Default with { Objective = objective });

            chosen.FootprintOverlaps.Should().Be(0, $"two loops over one place is two heights over one place ({objective})");
            chosen.TiltDeg.Should().BeGreaterThan(0.0).And.BeLessThanOrEqualTo(PartingAxisOptions.Default.MaxTiltDeg + 1e-6);
        }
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
    /// A ring that climbs 10 mm in one step inward and three degrees back round, then carries on at
    /// the smaller radius and comes back out and down over the next quarter turn. Seen from above it
    /// runs backwards for that one step and crosses nothing.
    /// </summary>
    private static List<Vector3> SteppingBack()
    {
        var loop = new List<Vector3>();
        for (int degrees = 0; degrees <= 200; degrees += 2) loop.Add(Point(degrees, 30.0, 0.0));

        for (int degrees = 197; degrees <= 299; degrees += 2)
        {
            double t = (degrees - 197) / 102.0;
            loop.Add(Point(degrees, 27.0 + (3.0 * t), 10.0 * (1.0 - t)));
        }

        for (int degrees = 302; degrees < 360; degrees += 2) loop.Add(Point(degrees, 30.0, 0.0));
        return loop;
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
