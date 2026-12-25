using System.Text.Json.Serialization;

namespace Fabolus.Core.Geometry;

/// <summary>
/// Where the mould loft takes its bearings from - see <see cref="PartingLoftOptions.Centre"/>.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PartingLoftCentre
{
    /// <summary>
    /// The mean of the line's points seen along the axis. The zero value and the default, so an older
    /// recipe rebuilds the flange it was committed with.
    /// </summary>
    MeanOfLine,

    /// <summary>
    /// The point the line doubles back least about.
    ///
    /// <para>
    /// The loft matches the line to the mould's outline by bearing, and wherever the line's bearing
    /// runs backwards the match is held still, so the flange fans out of one point of the outline
    /// there. Whether a line runs backwards depends on where it is watched from: the mean of its points
    /// sits toward wherever the points are crowded, and a line that some other point sees go round
    /// without a backward step is given back-steps it does not have. This looks for that point. A
    /// footprint no point sees whole - a crescent - keeps the back-steps that are really its own.
    /// </para>
    /// </summary>
    LeastDoublingBack,
}

/// <summary>
/// Choices in how the mould loft is built that a recipe may turn on. Every default is the loft as it
/// has always been built.
/// </summary>
public sealed record PartingLoftOptions
{
    /// <summary>
    /// Whether the ring the loft starts from, a bleed's width inside the body, is checked against the
    /// body and moved where it is not inside it.
    ///
    /// <para>
    /// The ring is the line carried 2.5 mm in along the body's normal, on the assumption that 2.5 mm in
    /// is still in. Where the body is thinner than that the point comes out of its far side, and the
    /// mould is left joined across the gap: larynx_small's two breaches are two neighbouring points
    /// where the body is about a millimetre thick. With this on, a point that is not inside by a margin
    /// is put at the deepest place along its own line instead - the same rule the patch over a hole
    /// follows - so a thin wall is entered and not crossed.
    /// </para>
    /// </summary>
    public bool SealBleedRing { get; init; }

    /// <summary>Where bearings are taken from - see <see cref="PartingLoftCentre"/>.</summary>
    public PartingLoftCentre Centre { get; init; } = PartingLoftCentre.MeanOfLine;

    public static PartingLoftOptions Default { get; } = new();
}
