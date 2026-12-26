using Fabolus.Core.Geometry;
using FluentAssertions;
using Xunit;

namespace Fabolus.Core.Tests.Geometry;

/// <summary>
/// What <see cref="PartingLineFairing"/> promises, on curves whose answer is known without a mesh: a
/// wobble is removed or kept by its length along the curve and by nothing else, and the line never
/// leaves the share of the wall it was given however much straighter it could be outside it.
/// </summary>
public class PartingLineFairingTests
{
    private const double Radius = 40.0;

    /// <summary>A circle in the plane z = <paramref name="height"/>, wobbling up and down it.</summary>
    private static Vector3[] Ring(int count, double height = 0.0, double amplitude = 0.0, double wavelengthMm = 1.0)
    {
        var points = new Vector3[count];
        double perimeter = Math.Tau * Radius;
        for (int i = 0; i < count; i++)
        {
            double angle = Math.Tau * i / count;
            double along = perimeter * i / count;
            points[i] = new Vector3(
                Radius * Math.Cos(angle), Radius * Math.Sin(angle),
                height + (amplitude * Math.Sin(Math.Tau * along / wavelengthMm)));
        }

        return points;
    }

    /// <summary>The wobble is a whole number of waves round the ring, so the loop closes on itself.</summary>
    private static double WholeWaves(double roughlyMm)
    {
        double perimeter = Math.Tau * Radius;
        return perimeter / Math.Round(perimeter / roughlyMm);
    }

    private static double Swing(IEnumerable<Vector3> points) => points.Max(p => Math.Abs(p.Z));

    [Fact]
    public void ACircleIsLeftWhereItIs()
    {
        var circle = Ring(126);

        var fair = PartingLineFairing.FairFree(circle, PartingLineFairingOptions.Default.LengthMm);

        fair.Should().HaveCount(circle.Length);
        for (int i = 0; i < circle.Length; i++)
            fair[i].DistanceTo(circle[i]).Should().BeLessThan(0.01, "a curve with no short wobble has nothing to lose");
    }

    [Fact]
    public void AShortWobbleIsRemoved_AndALongBendIsKept()
    {
        double length = PartingLineFairingOptions.Default.LengthMm;

        var jitter = Ring(126, amplitude: 0.4, wavelengthMm: WholeWaves(6.0));
        var sweep = Ring(126, amplitude: 2.0, wavelengthMm: WholeWaves(60.0));

        Swing(PartingLineFairing.FairFree(jitter, length)).Should().BeLessThan(0.04,
            "a wave a few millimetres long is what a trace on a coarse mesh leaves behind");
        Swing(PartingLineFairing.FairFree(sweep, length)).Should().BeGreaterThan(1.9,
            "a bend several centimetres long is the rim's own");
    }

    [Theory]
    [InlineData(8.0)]
    [InlineData(16.0)]
    [InlineData(30.0)]
    public void WhatIsKept_DependsOnTheWobblesLength_NotOnHowFinelyTheLoopIsSampled(double roughlyMm)
    {
        double length = PartingLineFairingOptions.Default.LengthMm;
        double wavelength = WholeWaves(roughlyMm);

        double coarse = Swing(PartingLineFairing.FairFree(Ring(126, amplitude: 1.0, wavelengthMm: wavelength), length));
        double fine = Swing(PartingLineFairing.FairFree(Ring(378, amplitude: 1.0, wavelengthMm: wavelength), length));

        // A count of smoothing passes does three times as much to the loop sampled three times as
        // finely. A length does the same to both.
        fine.Should().BeApproximately(coarse, 0.05);
    }

    [Fact]
    public void WithNoWallAndNoSurface_FairingIsTheFreeCurve()
    {
        var loop = Ring(126, amplitude: 0.5, wavelengthMm: WholeWaves(9.0));

        var fair = PartingLineFairing.Fair(loop, band: null, out var report);
        var free = PartingLineFairing.FairFree(loop, PartingLineFairingOptions.Default.LengthMm);

        report.Points.Should().Be(loop.Length);
        report.Bounded.Should().Be(0);
        for (int i = 0; i < loop.Length; i++)
            fair[i].DistanceTo(free[i]).Should().BeLessThan(0.01);
    }

    [Fact]
    public void TheLineStaysInsideItsShareOfTheWall_WhereAStraighterOneWouldRunToItsEdge()
    {
        // A wall five millimetres wide round a cylinder, and a rim that steps up it by its own width
        // over a few millimetres: a step far too short for the stiff line to follow.
        const double width = 5.0;
        const int count = 126;

        Vector3[] Stepped(double offset)
        {
            var points = Ring(count, height: offset);
            for (int i = 0; i < count; i++)
            {
                double angle = Math.Tau * i / count;
                double step = width / (1.0 + Math.Exp(-(angle - Math.PI) * Radius / 1.5));
                points[i] = new Vector3(points[i].X, points[i].Y, offset + step);
            }

            return points;
        }

        var band = new PartingBand(
            new RidgeContour(Stepped(0.0), IsClosed: true),
            new RidgeContour(Stepped(width), IsClosed: true));
        var middle = Stepped(width / 2.0);

        var stiff = PartingLineFairingOptions.Default with { LengthMm = 12.0 };
        var held = PartingLineFairing.Fair(middle, band, out var report, stiff with { WallShare = 0.5 });
        var loose = PartingLineFairing.Fair(middle, band, out _, stiff with { WallShare = 0.0 });

        // How far from the middle of the wall beside it a point is, as a share of that wall's width.
        double OffMiddle(Vector3 p)
        {
            var a = PartingBand.Closest(p, band.First).Point;
            var b = PartingBand.Closest(p, band.Second).Point;
            var chord = b - a;
            return Math.Abs(((p - a).Dot(chord) / chord.LengthSquared) - 0.5);
        }

        // The step is half way round. The ring also closes across the whole of that step in a single
        // segment, where its two creases jump five millimetres between one point and the next and
        // there is no wall to speak of; that seam is left out of what is measured.
        int from = (count / 2) - 16, to = (count / 2) + 16;

        double free = loose[from..to].Max(OffMiddle);
        double bound = held[from..to].Max(OffMiddle);

        // A quarter, and the little by which a wall read between the nearest points of its creases,
        // as here, differs from one taken to run evenly between the places the line was given, which
        // is how the line is held: where the wall turns, a few hundredths of its width.
        free.Should().BeGreaterThan(0.3, "with no bound the stiff line cuts the step");
        bound.Should().BeLessThan(0.28, $"half the wall is a quarter either side of its middle (unbound it went {free:F2})");
        bound.Should().BeLessThan(free - 0.03);
        report.HeldByWall.Should().BeGreaterThan(0, "the line is on its bound where the wall turns");
        report.HeldAt.Should().HaveCount(report.HeldByWall);
    }

    [Fact]
    public void WhereTheWallNecks_TheLineIsStillHeldBetweenItsCreases()
    {
        // A wall six millimetres wide that necks to one over a short stretch, on a rim that rises
        // through the neck: narrower there than a third of the rest, which is where a stiff line
        // would most easily cut outside it.
        const int count = 126;

        Vector3[] Crease(double side)
        {
            var points = Ring(count);
            for (int i = 0; i < count; i++)
            {
                double angle = Math.Tau * i / count;
                double near = (angle - Math.PI) * Radius;
                double half = 3.0 - (2.5 * Math.Exp(-near * near / 18.0));
                double rise = 4.0 / (1.0 + Math.Exp(-near / 1.5));
                points[i] = new Vector3(points[i].X, points[i].Y, rise + (side * half));
            }

            return points;
        }

        var band = new PartingBand(
            new RidgeContour(Crease(-1.0), IsClosed: true),
            new RidgeContour(Crease(+1.0), IsClosed: true));
        var middle = Crease(0.0);

        var fair = PartingLineFairing.Fair(
            middle, band, out _, PartingLineFairingOptions.Default with { LengthMm = 12.0 });

        foreach (var p in fair)
        {
            var a = PartingBand.Closest(p, band.First).Point;
            var b = PartingBand.Closest(p, band.Second).Point;
            var chord = b - a;
            double at = (p - a).Dot(chord) / chord.LengthSquared;
            at.Should().BeInRange(0.0, 1.0, "the line is between the two creases, at the neck as anywhere");
        }
    }

    [Fact]
    public void FairingKeepsThePointCount_AndGivesTheSameAnswerTwice()
    {
        var loop = Ring(97, amplitude: 0.5, wavelengthMm: WholeWaves(7.0));

        var once = PartingLineFairing.Fair(loop, band: null, out _);
        var twice = PartingLineFairing.Fair(loop, band: null, out _);

        once.Should().HaveCount(loop.Length);
        once.Should().Equal(twice);
    }

    [Fact]
    public void ALoopTooShortToFair_IsReturnedAsItWas()
    {
        var loop = Ring(6);

        PartingLineFairing.Fair(loop, band: null, out var report).Should().Equal(loop);
        report.Should().Be(PartingLineFairingReport.None);
    }
}
