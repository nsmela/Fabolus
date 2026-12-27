namespace Fabolus.Core.Features.Orientation;

/// <summary>
/// What printing and casting the mould would run into with the bolus standing one way up. Lower
/// is better for every number.
/// </summary>
/// <param name="Islands">
/// Places the mould would start printing in mid-air: low points of the bolus whose surface faces
/// up, where the mould hangs down into a dimple with only cavity beneath it.
/// </param>
/// <param name="DeepestIsland">How far the worst of those hangs down, in millimetres; zero with none.</param>
/// <param name="CriticalOverhangArea">Surface at or beyond the critical angle, in square millimetres - what the rotate tab paints red.</param>
/// <param name="WarningOverhangArea">Surface between the warning and critical angles - what it paints towards yellow.</param>
/// <param name="OverhangSeverity">
/// The two together as one figure: surface past the warning angle, counted in part until it
/// reaches the critical angle and in full from there. A flat ceiling counts no more than one just
/// past critical, since neither prints without support.
/// </param>
/// <param name="AirPockets">High points of the cavity that would hold air as it fills, each one wanting a channel.</param>
/// <param name="Height">How tall the bolus stands, in millimetres.</param>
/// <param name="FootprintArea">The area of the convex outline of its shadow on the bed, in square millimetres.</param>
public readonly record struct OrientationScore(
    int Islands,
    double DeepestIsland,
    double CriticalOverhangArea,
    double WarningOverhangArea,
    double OverhangSeverity,
    int AirPockets,
    double Height,
    double FootprintArea)
{
    /// <summary>
    /// The block the bolus stands in, in cubic millimetres: its shadow's outline carried up to its
    /// height. A mould is that block with walls round it, so the block is what makes one bulky. It
    /// is smallest with the bolus square to the bed and grows as it tilts.
    /// </summary>
    public double BlockVolume => FootprintArea * Height;
}

/// <summary>One way up for the bolus, and what it scored.</summary>
/// <param name="Up">The direction of the mesh, as it stands now, that would point up off the bed. Unit length.</param>
public sealed record OrientationCandidate(Vector3 Up, OrientationScore Score)
{
    // Half a degree: closer to upright than anyone could see or a printer could tell.
    private static readonly double UprightCosine = Math.Cos(0.5 * Math.PI / 180.0);

    /// <summary>Whether this is the mesh as it already stands.</summary>
    public bool IsCurrent => Up.Z >= UprightCosine;

    /// <summary>
    /// The axis to turn the mesh about, through the origin, to stand <see cref="Up"/> on +Z.
    /// Unit length; +Z itself when there is nothing to turn.
    /// </summary>
    public Vector3 RotationAxis
    {
        get
        {
            var axis = Up.Cross(Vector3.UnitZ);
            if (axis.Length > 1e-9)
                return axis.Normalize();

            // Already upright, or exactly upside down - and then any axis across Z turns it over.
            return Up.Z > 0 ? Vector3.UnitZ : Vector3.UnitX;
        }
    }

    /// <summary>How far to turn about <see cref="RotationAxis"/>, in radians, from 0 to pi.</summary>
    public double RotationRadians => Math.Atan2(Up.Cross(Vector3.UnitZ).Length, Up.Z);
}

/// <summary>The orientations worth a look, and the one the mesh is in for comparison.</summary>
/// <param name="Candidates">
/// Best first, each at least the settings' separation from the others. Every one has as few
/// islands as the best does: an orientation is not offered as an alternative if it would add one.
/// The first is the mesh as it stands whenever the best found is not better than that by more
/// than the settings' slack.
/// </param>
/// <param name="Current">The mesh as it stands.</param>
/// <param name="DirectionsScored">How many directions were measured to choose them.</param>
public sealed record OrientationSuggestions(
    IReadOnlyList<OrientationCandidate> Candidates,
    OrientationCandidate Current,
    int DirectionsScored)
{
    /// <summary>
    /// Whether the best orientation has no islands. False means none of the directions tried was
    /// free of them, and the ones offered are only the least bad.
    /// </summary>
    public bool IslandFree => Candidates.Count > 0 && Candidates[0].Score.Islands == 0;
}
