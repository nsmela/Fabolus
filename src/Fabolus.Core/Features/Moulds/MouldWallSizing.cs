namespace Fabolus.Core.Features.Moulds;

/// <summary>
/// The wall a new mould is proposed with, worked out from the body it is built round.
/// </summary>
/// <remarks>
/// A wall thick enough to print, handle and clamp is about the same thickness whatever the size
/// of the body, so the rule is a fixed part with a small share of the body's size on top - not a
/// share alone, which leaves a small body with a wall too thin to hold.
///
/// The figure is used for the wall and for the base alike. It is only where a new mould starts:
/// a mould that has been generated, or was being edited, keeps the figures it was given.
/// </remarks>
public static class MouldWallSizing
{
    /// <summary>The part of the wall every body gets, however small it is, in millimetres.</summary>
    public const double FixedPart = 15.0;

    /// <summary>The share of the body's longest side that is added to <see cref="FixedPart"/>.</summary>
    public const double ShareOfLongestSide = 0.015;

    /// <summary>
    /// The wall for a body whose bounding box is <paramref name="longestSide"/> millimetres along
    /// its longest side. A size that is not a positive number counts as none, which leaves the
    /// fixed part.
    /// </summary>
    public static double ForLongestSide(double longestSide) =>
        double.IsFinite(longestSide) && longestSide > 0.0
            ? FixedPart + ShareOfLongestSide * longestSide
            : FixedPart;

    /// <summary>
    /// The wall for a body, from its measurements as it stands - so after any rotation, since it
    /// is the bounding box along the axes the mould is built on that is measured.
    /// </summary>
    public static double ForBody(MeshStatistics body) => ForLongestSide(LongestSide(body.BoundsSize));

    /// <summary>The longest side of a bounding box of the given size.</summary>
    public static double LongestSide(Vector3 boundsSize) =>
        Math.Max(boundsSize.X, Math.Max(boundsSize.Y, boundsSize.Z));
}
