using BasicResults;

namespace Fabolus.Core.Features.Orientation;

/// <summary>
/// What counts as a fault when an orientation is scored, and how widely to look for a better one.
/// </summary>
/// <remarks>
/// The angles are overhang angles as the rotate tab shows them: measured from vertical, so 0 is a
/// wall and 90 is a flat ceiling. Scoring with the same pair the mesh is coloured by keeps the
/// numbers in step with what is red and yellow on screen.
/// </remarks>
public sealed record OrientationSettings
{
    /// <summary>
    /// How far, in millimetres, the mould has to hang down into the bolus before it counts as an
    /// island. A shallower dip is a layer or two of sagging plastic rather than a part that starts
    /// in mid-air.
    /// </summary>
    public double IslandDepth { get; init; } = 0.5;

    /// <summary>
    /// How deep, in millimetres, a pocket has to be before it would need an air channel. The same
    /// meaning as the depth automatic channel placement works to.
    /// </summary>
    public double PocketDepth { get; init; } = 1.0;

    /// <summary>The overhang angle a surface starts to count against an orientation at.</summary>
    public double WarningAngleDegrees { get; init; } = 45.0;

    /// <summary>The overhang angle a surface counts in full at, and beyond.</summary>
    public double CriticalAngleDegrees { get; init; } = 65.0;

    /// <summary>How many evenly spread directions are tried before the best are looked at closely.</summary>
    public int Samples { get; init; } = 256;

    /// <summary>The most orientations to offer.</summary>
    public int Suggestions { get; init; } = 3;

    /// <summary>
    /// How far apart, in degrees, two offered orientations have to be. Without it the runners-up
    /// are the winner again, a few degrees off.
    /// </summary>
    public double SeparationDegrees { get; init; } = 30.0;

    /// <summary>
    /// How much more overhang than the best an orientation may have and still be weighed on its
    /// air pockets and size, as a fraction of the gap between the least and the most overhang any
    /// direction has. Overhang comes before both, but not by so much that a sliver less of it
    /// should cost an extra channel or a mould several times the size. Zero holds every choice
    /// to the least overhang exactly.
    /// </summary>
    public double OverhangBand { get; init; } = 0.10;

    /// <summary>
    /// How much bigger than the smallest a mould may be, as a fraction, and still count as the
    /// same size. Among those the one with the least overhang is chosen.
    /// </summary>
    public double SizeBand { get; init; } = 0.05;

    public static OrientationSettings Default { get; } = new();

    public Result Validate()
    {
        if (!(IslandDepth > 0) || !(PocketDepth > 0))
            return OrientationErrors.InvalidDepth;

        if (!(WarningAngleDegrees > 0) || !(CriticalAngleDegrees <= 90) || !(WarningAngleDegrees < CriticalAngleDegrees))
            return OrientationErrors.InvalidAngles;

        if (Samples < 12 || Suggestions < 1)
            return OrientationErrors.InvalidSearch;

        if (!(SeparationDegrees > 0) || !(SeparationDegrees <= 180) || !(OverhangBand >= 0) || !(SizeBand >= 0))
            return OrientationErrors.InvalidSearch;

        return Result.Success();
    }
}

internal static class OrientationErrors
{
    public static readonly Error NullSettings = new(
        "Orientation.NullSettings",
        "Orientation settings must be provided.");

    public static readonly Error EmptyMesh = new(
        "Orientation.EmptyMesh",
        "There is no mesh to find an orientation for.");

    public static readonly Error InvalidDepth = new(
        "Orientation.InvalidDepth",
        "The island and pocket depths must be greater than zero.");

    public static readonly Error InvalidAngles = new(
        "Orientation.InvalidAngles",
        "The warning angle must be above zero and below the critical angle, which may be at most 90 degrees.");

    public static readonly Error InvalidSearch = new(
        "Orientation.InvalidSearch",
        "The search needs at least 12 directions and one suggestion, a separation between 0 and 180 degrees, and overhang and size bands of zero or more.");

    public static readonly Error NoSurface = new(
        "Orientation.NoSurface",
        "The mesh has no surface to measure: every triangle in it is degenerate.");
}
