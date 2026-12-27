using System.Globalization;
using Fabolus.Core.Features.Orientation;
using Fabolus.Wpf.Common;

namespace Fabolus.Wpf.Features.Rotatation;

/// <summary>
/// One row of the suggested orientations: a way up for the bolus, and what it scored, as text.
/// </summary>
/// <remarks>
/// The figures are the ones the rotate tab already shows in other forms. The two overhang areas
/// are what is painted red and yellow on the mesh, the air pockets are what automatic channel
/// placement would vent, and the block is the space the bolus stands in.
/// </remarks>
public sealed class OrientationChoice
{
    private OrientationChoice(string name, OrientationCandidate candidate, bool isCurrent)
    {
        Name = name;
        Candidate = candidate;
        IsCurrent = isCurrent;
    }

    /// <summary>The bolus as it stands, for the others to be compared against.</summary>
    public static OrientationChoice Current(OrientationCandidate candidate) => new("Now", candidate, isCurrent: true);

    /// <summary>A suggested orientation, numbered from 1 in the order they are recommended.</summary>
    public static OrientationChoice Suggested(int number, OrientationCandidate candidate) =>
        new(number.ToString(CultureInfo.InvariantCulture), candidate, isCurrent: false);

    public OrientationCandidate Candidate { get; }

    /// <summary>"Now" for the bolus as it stands, otherwise the suggestion's number.</summary>
    public string Name { get; }

    /// <summary>Whether this row is the bolus as it stands rather than a suggestion.</summary>
    public bool IsCurrent { get; }

    private OrientationScore Score => Candidate.Score;

    public bool HasIslands => Score.Islands > 0;

    public string Islands => Score.Islands.ToString(CultureInfo.CurrentCulture);

    /// <summary>Surface at or past the critical angle, in square centimetres.</summary>
    public string CriticalOverhang => Area(Score.CriticalOverhangArea);

    /// <summary>Surface between the warning and critical angles, in square centimetres.</summary>
    public string WarningOverhang => Area(Score.WarningOverhangArea);

    public string AirPockets => Score.AirPockets.ToString(CultureInfo.CurrentCulture);

    /// <summary>The block the bolus stands in, in cubic centimetres.</summary>
    public string Block => Measure.ToMillilitres(Score.BlockVolume).ToString("N0", CultureInfo.CurrentCulture);

    /// <summary>How far the bolus has to be turned to stand this way up.</summary>
    public string Turn => IsCurrent || Candidate.IsCurrent
        ? "As it stands now"
        : $"Turned {Candidate.RotationRadians * 180.0 / Math.PI:0}°";

    /// <summary>The row spelt out, for the tooltip: the table itself only has room for figures.</summary>
    public string Summary
    {
        get
        {
            var islands = Score.Islands switch
            {
                0 => "No islands",
                1 => $"1 island, {Score.DeepestIsland:0.0} mm deep",
                _ => $"{Score.Islands} islands, the deepest {Score.DeepestIsland:0.0} mm",
            };
            var pockets = Score.AirPockets == 1 ? "1 air pocket" : $"{Score.AirPockets} air pockets";

            return string.Join(Environment.NewLine,
                Turn,
                islands,
                $"Overhang: {CriticalOverhang} cm² critical, {WarningOverhang} cm² warning",
                pockets,
                $"Stands {Score.Height:0} mm tall in a block of {Block} cm³");
        }
    }

    // One decimal while there is room for it; a three-figure area has none to spare, and the
    // decimal no longer tells two orientations apart.
    private static string Area(double squareMm)
    {
        var area = Measure.ToSquareCentimetres(squareMm);
        return area.ToString(area < 99.95 ? "0.0" : "0", CultureInfo.CurrentCulture);
    }
}
