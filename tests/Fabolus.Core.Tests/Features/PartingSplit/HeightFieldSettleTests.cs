using Fabolus.Core.Geometry;
using FluentAssertions;
using Xunit;

namespace Fabolus.Core.Tests.Features.PartingSplit;

/// <summary>
/// The height-field surface settling toward level as it leaves what holds it
/// (<see cref="HeightFieldOptions.SettleRadiusMm"/>), on the solver alone: one edge of an open grid held
/// at a height, nothing of a body anywhere.
/// </summary>
public class HeightFieldSettleTests
{
    private const double Held = 5.0;
    private const double Radius = 20.0;

    /// <summary>The surface over an open grid, so many cells of a millimetre along U, whose first column is held at a height.</summary>
    private static HeightFieldGrid Solved(double settleRadiusMm, int cells = 48, double held = Held)
    {
        var layout = new HeightFieldGrid
        {
            Axis = Vector3.UnitZ, U = Vector3.UnitX, V = Vector3.UnitY, U0 = 0.0, V0 = 0.0, Cell = 1.0,
            Nu = cells + 1, Nv = 17, Heights = new double[(cells + 1) * 17],
        };

        var top = new double[layout.Heights.Length];
        var bottom = new double[layout.Heights.Length];
        Array.Fill(top, double.PositiveInfinity);
        Array.Fill(bottom, double.NegativeInfinity);
        for (int j = 0; j < layout.Nv; j++)
            top[j * layout.Nu] = bottom[j * layout.Nu] = held;

        return HeightFieldParting.Solve(
            layout, new HeightFieldLimits { Top = top, Bottom = bottom },
            HeightFieldOptions.Default with { SettleRadiusMm = settleRadiusMm }, start: held, level: 0.0);
    }

    [Fact]
    public void Solve_AskedForNoSettling_CarriesTheHeldHeightAcrossTheWholeGrid()
    {
        var grid = Solved(0.0);

        grid.Heights.Should().OnlyContain(h => Math.Abs(h - Held) < 1e-6);
    }

    [Fact]
    public void Solve_Settling_BendsToTheLevelWithTheRadiusAsked_AndLiesFlatOnIt()
    {
        var grid = Solved(Radius);
        int row = grid.Nv / 2;
        double At(int i) => grid.Heights[(row * grid.Nu) + i];

        // A membrane under one even pull toward a level leaves the held edge on a parabola of the
        // radius asked for and meets the level with no slope left, here sqrt(2 * 20 * 5) mm out.
        double reaches = Math.Sqrt(2.0 * Radius * Held);
        grid.Nu.Should().BeGreaterThan((int)reaches + 6);

        At(0).Should().BeApproximately(Held, 1e-9);
        for (int i = 1; i < (int)reaches - 1; i++)
        {
            double x = i * grid.Cell;
            At(i).Should().BeApproximately(Held - (x * reaches / Radius) + (x * x / (2.0 * Radius)), 0.15, $"{x} mm from the held edge");
            At(i).Should().BeLessThan(At(i - 1));
        }

        // Flat on the level from there on, not creeping toward it.
        for (int i = (int)reaches + 2; i < grid.Nu; i++)
            At(i).Should().BeApproximately(0.0, 1e-6, $"{i * grid.Cell} mm from the held edge");

        // And nowhere steeper than where it leaves the edge.
        (At(0) - At(1)).Should().BeLessThan((reaches / Radius) + 0.05);
    }

    [Fact]
    public void Cropped_TakesTheSameCellsOffEverySide_AndKeepsTheHeightsOfTheRest()
    {
        var wide = Solved(Radius, cells: 48);

        var cropped = HeightFieldParting.Cropped(wide, 4);

        cropped.Nu.Should().Be(wide.Nu - 8);
        cropped.Nv.Should().Be(wide.Nv - 8);
        cropped.U0.Should().Be(wide.U0 + 4.0);
        cropped.V0.Should().Be(wide.V0 + 4.0);
        for (int j = 0; j < cropped.Nv; j++)
            for (int i = 0; i < cropped.Nu; i++)
                cropped.Heights[(j * cropped.Nu) + i].Should().Be(wide.Heights[((j + 4) * wide.Nu) + i + 4]);
    }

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
    public void Solve_ToldTheSlopeThatMeetsTheMouldsFaceSquare_RunsAtThatSlopeFromWhatHoldsItToTheFace()
    {
        // Held at nought along one side and free everywhere else. The mould's upper face leans over
        // the grid, coming down two millimetres for every one across, and a surface square to it
        // climbs one for every two. From the held side to the face that is all there is to shape the
        // surface, so it is a plane at that slope; told of the face but not of the slope, it stays
        // level, and meets the face on the slant.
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
        var exitHigh = new double[2 * nu * nv];
        Array.Fill(top, double.PositiveInfinity);
        Array.Fill(bottom, double.NegativeInfinity);
        for (int j = 0; j < nv; j++)
        {
            top[j * nu] = bottom[j * nu] = 0.0;
            for (int i = 0; i < nu; i++)
            {
                mouldLow[(j * nu) + i] = -50.0;
                mouldHigh[(j * nu) + i] = 10.0 - (2.0 * (i - 24));
                exitHigh[2 * ((j * nu) + i)] = 0.5;
            }
        }

        var level = HeightFieldParting.Solve(
            layout, new HeightFieldLimits { Top = top, Bottom = bottom, MouldLow = mouldLow, MouldHigh = mouldHigh },
            HeightFieldOptions.Default, start: 0.0);
        var square = HeightFieldParting.Solve(
            layout,
            new HeightFieldLimits
            {
                Top = top, Bottom = bottom, MouldLow = mouldLow, MouldHigh = mouldHigh,
                ExitHigh = exitHigh, ExitLow = new double[2 * nu * nv],
            },
            HeightFieldOptions.Default, start: 0.0);

        int row = nv / 2;
        level.Heights[(row * nu) + 12].Should().BeApproximately(0.0, 0.05);
        level.Heights[(row * nu) + 24].Should().BeApproximately(0.0, 0.05);

        // It meets the face where half the distance across is what the face has come down to: a
        // little over twenty-three millimetres out.
        for (int i = 2; i <= 20; i += 3)
            square.Heights[(row * nu) + i].Should().BeApproximately(0.5 * i, 0.6, $"{i} mm from the held edge");
    }
}
