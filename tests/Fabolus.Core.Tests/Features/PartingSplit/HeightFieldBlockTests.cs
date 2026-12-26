using Fabolus.Core.Geometry;
using FluentAssertions;
using Xunit;
using Xunit.Abstractions;

namespace Fabolus.Core.Tests.Features.PartingSplit;

/// <summary>
/// The height-field surface shaped by the block its mould was cut from
/// (<see cref="HeightFieldOptions.LeaveSquare"/>), on the solver alone: an open grid held along one
/// side, nothing of a body anywhere.
/// </summary>
public class HeightFieldBlockTests
{
    private readonly ITestOutputHelper _out;

    public HeightFieldBlockTests(ITestOutputHelper output) => _out = output;

    [Fact]
    public void Solve_ToldWhereTheMouldEnds_ComesUpToThatEdgeLevel_WhateverHoldsTheSurfaceBeyondIt()
    {
        // Held at nought along one side of the grid and ten millimetres up along the other, the
        // membrane is a ramp between them. A mould that stands over the first half only makes the
        // ramp no business of the surface there: all of the climb is beyond the mould.
        int nu = 49, nv = 17;
        var layout = new HeightFieldGrid
        {
            Axis = Vector3.UnitZ, U = Vector3.UnitX, V = Vector3.UnitY, U0 = 0.0, V0 = 0.0, Cell = 1.0,
            Nu = nu, Nv = nv, Heights = new double[nu * nv],
        };

        var top = new double[nu * nv];
        var bottom = new double[nu * nv];
        var mouldLow = new double[nu * nv];
        var mouldHigh = new double[nu * nv];
        Array.Fill(top, double.PositiveInfinity);
        Array.Fill(bottom, double.NegativeInfinity);
        for (int j = 0; j < nv; j++)
        {
            top[j * nu] = bottom[j * nu] = 0.0;
            top[(j * nu) + nu - 1] = bottom[(j * nu) + nu - 1] = 10.0;
            for (int i = 0; i < nu; i++)
            {
                mouldLow[(j * nu) + i] = i <= 24 ? -50.0 : double.PositiveInfinity;
                mouldHigh[(j * nu) + i] = i <= 24 ? 50.0 : double.NegativeInfinity;
            }
        }

        var ramp = HeightFieldParting.Solve(
            layout, new HeightFieldLimits { Top = top, Bottom = bottom }, HeightFieldOptions.Default, start: 0.0);
        var square = HeightFieldParting.Solve(
            layout, new HeightFieldLimits { Top = top, Bottom = bottom, MouldLow = mouldLow, MouldHigh = mouldHigh },
            HeightFieldOptions.Default, start: 0.0);

        int row = nv / 2;
        ramp.Heights[(row * nu) + 24].Should().BeApproximately(5.0, 0.05);
        square.Heights[(row * nu) + 24].Should().BeLessThan(0.2);
        square.Heights[(row * nu) + 12].Should().BeLessThan(0.1);
        square.Heights[(row * nu) + nu - 1].Should().Be(10.0);
    }

    [Fact]
    public void Solve_ToldTheSlopeTheSurfaceRunsAt_LiesOnThatSlopeFromWhatHoldsIt_AndMeetsTheMouldsEdgeOnIt()
    {
        // The first column held at nought and nothing anywhere else. Told to run at a slope, the free
        // surface is a plane at that slope from the held column on, and it is the same plane whether
        // or not the mould ends part of the way across: where the mould ends is no reason to turn.
        int nu = 49, nv = 17;
        var layout = new HeightFieldGrid
        {
            Axis = Vector3.UnitZ, U = Vector3.UnitX, V = Vector3.UnitY, U0 = 0.0, V0 = 0.0, Cell = 1.0,
            Nu = nu, Nv = nv, Heights = new double[nu * nv],
        };

        var top = new double[nu * nv];
        var bottom = new double[nu * nv];
        var mouldLow = new double[nu * nv];
        var mouldHigh = new double[nu * nv];
        Array.Fill(top, double.PositiveInfinity);
        Array.Fill(bottom, double.NegativeInfinity);
        for (int j = 0; j < nv; j++)
        {
            top[j * nu] = bottom[j * nu] = 0.0;
            for (int i = 0; i < nu; i++)
            {
                mouldLow[(j * nu) + i] = -50.0;
                mouldHigh[(j * nu) + i] = i <= 24 ? 50.0 : -60.0;
            }
        }

        var open = HeightFieldParting.Solve(
            layout, new HeightFieldLimits { Top = top, Bottom = bottom, RunU = 0.4, RunV = -0.1 },
            HeightFieldOptions.Default, start: 0.0);
        var ended = HeightFieldParting.Solve(
            layout, new HeightFieldLimits { Top = top, Bottom = bottom, MouldLow = mouldLow, MouldHigh = mouldHigh, RunU = 0.4, RunV = -0.1 },
            HeightFieldOptions.Default, start: 0.0);

        // Held along a whole column, the surface cannot also fall along that column: across the rows
        // it stays as the held column is, and it climbs away from it at the slope asked.
        int row = nv / 2;
        for (int i = 0; i <= 24; i += 4)
        {
            open.Heights[(row * nu) + i].Should().BeApproximately(0.4 * i, 0.05, $"{i} mm from the held column");
            ended.Heights[(row * nu) + i].Should().BeApproximately(0.4 * i, 0.05, $"{i} mm from the held column, in the mould");
        }
    }

    [Fact]
    public void Solve_ToldTheSlopeTheSurfaceRunsAt_KeepsItWhereNoOtherSlopeIsAsked_AndGivesItUpWhereOneIs()
    {
        // The first column held at nought, and the surface told to run at four in ten. Another slope
        // asked in part of the grid only must not take the run away from the rest of it.
        int nu = 49, nv = 17;
        var layout = new HeightFieldGrid
        {
            Axis = Vector3.UnitZ, U = Vector3.UnitX, V = Vector3.UnitY, U0 = 0.0, V0 = 0.0, Cell = 1.0,
            Nu = nu, Nv = nv, Heights = new double[nu * nv],
        };

        var top = new double[nu * nv];
        var bottom = new double[nu * nv];
        Array.Fill(top, double.PositiveInfinity);
        Array.Fill(bottom, double.NegativeInfinity);
        for (int j = 0; j < nv; j++) top[j * nu] = bottom[j * nu] = 0.0;

        // No slope asked anywhere, and said so: the run is kept.
        var kept = HeightFieldParting.Solve(
            layout,
            new HeightFieldLimits
            {
                Top = top, Bottom = bottom, RunU = 0.4,
                LeanU = new double[nu * nv], LeanV = new double[nu * nv], LeanShare = new double[nu * nv],
            },
            HeightFieldOptions.Default, start: 0.0);

        // A level surface asked for in full everywhere: the run gives way to it, as far as the asking goes.
        var level = HeightFieldParting.Solve(
            layout,
            new HeightFieldLimits { Top = top, Bottom = bottom, RunU = 0.4, LeanU = new double[nu * nv], LeanV = new double[nu * nv] },
            HeightFieldOptions.Default, start: 0.0);

        // A slope asked is weighed against the run and not laid down, so the second is not level to
        // the last tenth; it is a good deal nearer level than the run.
        int row = nv / 2;
        for (int i = 0; i <= 40; i += 8)
            kept.Heights[(row * nu) + i].Should().BeApproximately(0.4 * i, 0.05, $"{i} mm from the held column, nothing asked");
        level.Heights[(row * nu) + 40].Should().BeLessThan(0.6 * kept.Heights[(row * nu) + 40]);
    }

    /// <summary>
    /// A grid with a body across the middle of it, twelve rows of it, held on a slope across the
    /// block: three millimetres up for every ten across. The block runs along V, and there are thirty
    /// millimetres of it past each end of the body.
    /// </summary>
    private static (HeightFieldGrid Layout, HeightFieldLimits Limits) TiltedAcrossTheBlock()
    {
        int nu = 49, nv = 73;
        var layout = new HeightFieldGrid
        {
            Axis = Vector3.UnitZ, U = Vector3.UnitX, V = Vector3.UnitY, U0 = 0.0, V0 = 0.0, Cell = 1.0,
            Nu = nu, Nv = nv, Heights = new double[nu * nv],
        };

        var top = new double[nu * nv];
        var bottom = new double[nu * nv];
        Array.Fill(top, double.PositiveInfinity);
        Array.Fill(bottom, double.NegativeInfinity);
        for (int j = 30; j <= 42; j++)
            for (int i = 8; i <= 40; i++)
                top[(j * nu) + i] = bottom[(j * nu) + i] = 0.3 * (i - 24);

        return (layout, new HeightFieldLimits { Top = top, Bottom = bottom });
    }

    [Fact]
    public void PastTheEnds_AreTheNodesFurtherAlongTheBlockThanAnyOfTheBodyIs_InTheRowsBesideItToo()
    {
        var (layout, limits) = TiltedAcrossTheBlock();
        var past = HeightFieldParting.PastTheEnds(limits, layout, alongU: false);

        int nu = layout.Nu;
        past[(10 * nu) + 24].Should().BeTrue("ten rows in, under the body's nearer end");
        past[(60 * nu) + 24].Should().BeTrue("past its further end");
        past[(36 * nu) + 24].Should().BeFalse("in the body");
        past[(30 * nu) + 8].Should().BeFalse("at its corner");
        past[(10 * nu) + 4].Should().BeTrue("a row that passes beside the body is past its end where the rows through it are");
        past[(36 * nu) + 4].Should().BeFalse("and beside the body it is beside it");
        past[(36 * nu) + 44].Should().BeFalse();

        // Along the other way the same body's ends are its sides.
        var other = HeightFieldParting.PastTheEnds(limits, layout, alongU: true);
        other[(36 * nu) + 4].Should().BeTrue();
        other[(36 * nu) + 44].Should().BeTrue();
        other[(10 * nu) + 24].Should().BeFalse();
    }

    [Fact]
    public void Solve_ToldWhichNodesArePastTheEndsOfTheBody_RunsStraightAlongTheBlockFromTheBodysEnd()
    {
        // Left to itself the surface past the end of the body gives the slope up as it goes: thirty
        // millimetres on, at the end of the block, most of it has gone, and with it the surface has
        // moved toward one wall on one side of the block and toward the other wall on the other side.
        var (layout, limits) = TiltedAcrossTheBlock();
        var membrane = HeightFieldParting.Solve(layout, limits, HeightFieldOptions.Default, start: 0.0);

        var straight = HeightFieldParting.Solve(
            layout,
            new HeightFieldLimits { Top = limits.Top, Bottom = limits.Bottom, PastAlongV = HeightFieldParting.PastTheEnds(limits, layout, alongU: false) },
            HeightFieldOptions.Default, start: 0.0);

        int nu = layout.Nu;
        double At(HeightFieldGrid grid, int i, int j) => grid.Heights[(j * nu) + i];
        _out.WriteLine(
            $"held at -3.6 and 3.6 twelve millimetres either side of the middle. Thirty millimetres past the body's end: " +
            $"left to itself {At(membrane, 12, 0):F2} and {At(membrane, 36, 0):F2}, run straight {At(straight, 12, 0):F2} and {At(straight, 36, 0):F2}; " +
            $"fifteen past: {At(membrane, 12, 15):F2} and {At(membrane, 36, 15):F2}, run straight {At(straight, 12, 15):F2} and {At(straight, 36, 15):F2}");

        foreach (int j in new[] { 0, 15, 57, 72 })
        {
            At(straight, 12, j).Should().BeApproximately(-3.6, 0.6, $"row {j}, twelve millimetres to one side");
            At(straight, 36, j).Should().BeApproximately(3.6, 0.6, $"row {j}, twelve to the other");
            At(straight, 24, j).Should().BeApproximately(0.0, 0.3, $"row {j}, in the middle");
        }

        Math.Abs(At(membrane, 36, 0) - At(membrane, 12, 0)).Should().BeLessThan(0.6 * 7.2);

        // In the body and on it nothing has moved.
        At(straight, 12, 36).Should().BeApproximately(-3.6, 1e-9);
        At(straight, 36, 30).Should().BeApproximately(3.6, 1e-9);
    }

    [Fact]
    public void RunOf_ABlock_IsTheLesserSlope_AlongTheBlockWhenTheAxisLiesAcrossIt_AndAcrossItWhenTheAxisLiesAlong()
    {
        // A block carried up z. An axis 25 degrees off square to it: the surface that runs along the
        // block climbs at the tangent of that, toward the side the axis leans from.
        double lean = 25.0 * Math.PI / 180.0;
        var across = new Vector3(Math.Cos(lean), 0.0, Math.Sin(lean));
        var run = HeightFieldParting.RunOf(Vector3.UnitZ, across);
        run.Length.Should().BeApproximately(Math.Tan(lean), 1e-9);
        run.Dot(across).Should().BeApproximately(0.0, 1e-9);

        // A step that way across the axis, and up the axis by the slope, is a step straight up the block.
        var step = run.Normalize() + (across * run.Length);
        step.Normalize().Dot(Vector3.UnitZ).Should().BeApproximately(1.0, 1e-9);

        // An axis 25 degrees off the block's own direction: the surface that lies across the block.
        var along = new Vector3(Math.Sin(lean), 0.0, Math.Cos(lean));
        run = HeightFieldParting.RunOf(Vector3.UnitZ, along);
        run.Length.Should().BeApproximately(Math.Tan(lean), 1e-9);
        step = run.Normalize() + (along * run.Length);
        step.Dot(Vector3.UnitZ).Should().BeApproximately(0.0, 1e-9);

        HeightFieldParting.RunOf(Vector3.UnitZ, Vector3.UnitX).Length.Should().Be(0.0);
        HeightFieldParting.RunOf(Vector3.UnitZ, Vector3.UnitZ).Length.Should().Be(0.0);
    }
}
