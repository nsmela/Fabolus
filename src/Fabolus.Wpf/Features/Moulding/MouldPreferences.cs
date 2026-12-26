using Fabolus.Core.Features.Moulds;
using Fabolus.Wpf.Features.AppPreferences;

namespace Fabolus.Wpf.Features.Moulding;

/// <summary>
/// User preferences for mould generation.
/// </summary>
/// <param name="WallThickness">The wall a new mould starts with while <paramref name="SizeWallsFromBody"/> is off.</param>
/// <param name="BaseHeight">The base a new mould starts with while <paramref name="SizeWallsFromBody"/> is off.</param>
/// <param name="SizeWallsFromBody">
/// Start a new mould with a wall and base worked out from the size of its body
/// (<see cref="MouldWallSizing"/>), not from the two fixed figures. On unless switched off, so
/// preferences stored before the setting existed read as on.
/// </param>
public sealed record MouldPreferences(
    MouldShapeType Shape,
    float WallThickness,
    float BaseHeight,
    float TroughHeight,
    float TroughOffset,
    TroughShapeType TroughShape,
    bool SizeWallsFromBody = true
) : IPreferenceSettings<MouldPreferences>
{
    public static MouldPreferences Default { get; } = new(
        Shape: MouldShapeType.Concave,
        WallThickness: 2.5f,
        BaseHeight: 5.0f,
        TroughHeight: 0.0f,
        TroughOffset: 2.5f,
        TroughShape: TroughShapeType.Footprint,
        SizeWallsFromBody: true
    );

    public static class Ranges
    {
        // The two maxima leave room above the wall a body is sized at. That wall is 30mm on a
        // body as long as the largest print bed that can be set (1000mm) and about 19mm on one
        // as long as the default bed (250mm), so 40mm holds every proposal with room to go
        // thicker by hand.
        public const float WallThicknessMin = 0.5f;
        public const float WallThicknessMax = 40.0f;
        public const float BaseHeightMin = 2.0f;
        public const float BaseHeightMax = 40.0f;
        public const float TroughHeightMin = 0.0f;
        public const float TroughHeightMax = 20.0f;
        public const float TroughOffsetMin = 0.5f;
        public const float TroughOffsetMax = 15.0f;
    }

    public static class Keys
    {
        public const string Shape = "mould_shape";
        public const string WallThickness = "mould_wall_thickness";
        public const string BaseHeight = "mould_base_height";
        public const string TroughHeight = "mould_trough_height";
        public const string TroughOffset = "mould_trough_offset";
        public const string TroughShape = "mould_trough_shape";
        public const string SizeWallsFromBody = "mould_size_walls_from_body";
    }

    public static MouldPreferences Read(IPreferenceReader reader) => new(
        reader.GetEnum(Keys.Shape, "Mould shape", Default.Shape),
        reader.GetFloat(Keys.WallThickness, "Mould wall thickness", Default.WallThickness,
            Ranges.WallThicknessMin, Ranges.WallThicknessMax),
        reader.GetFloat(Keys.BaseHeight, "Mould base height", Default.BaseHeight,
            Ranges.BaseHeightMin, Ranges.BaseHeightMax),
        reader.GetFloat(Keys.TroughHeight, "Mould trough depth", Default.TroughHeight,
            Ranges.TroughHeightMin, Ranges.TroughHeightMax),
        reader.GetFloat(Keys.TroughOffset, "Mould trough margin", Default.TroughOffset,
            Ranges.TroughOffsetMin, Ranges.TroughOffsetMax),
        reader.GetEnum(Keys.TroughShape, "Mould trough shape", Default.TroughShape),
        reader.GetBool(Keys.SizeWallsFromBody, "Size mould walls from the body", Default.SizeWallsFromBody)
    );

    public void Write(IPreferenceWriter writer)
    {
        writer.SetEnum(Keys.Shape, Shape);
        writer.Set(Keys.WallThickness, WallThickness);
        writer.Set(Keys.BaseHeight, BaseHeight);
        writer.Set(Keys.TroughHeight, TroughHeight);
        writer.Set(Keys.TroughOffset, TroughOffset);
        writer.SetEnum(Keys.TroughShape, TroughShape);
        writer.Set(Keys.SizeWallsFromBody, SizeWallsFromBody);
    }

    /// <summary>The mould these preferences describe, at the fixed wall and base.</summary>
    public MouldDefinition ToMouldDefinition() => ToMouldDefinition(WallThickness, BaseHeight);

    /// <summary>
    /// The mould a new entry starts with, round a body with the measurements given.
    /// </summary>
    /// <remarks>
    /// With <see cref="SizeWallsFromBody"/> on, the wall and base are sized from the body; with it
    /// off, or for a body that could not be measured, they are the fixed figures.
    /// </remarks>
    public MouldDefinition ToMouldDefinitionFor(MeshStatistics? body)
    {
        var (wall, baseHeight) = StartingWallAndBase(body);
        return ToMouldDefinition(wall, baseHeight);
    }

    /// <summary>
    /// The wall and base a new mould starts with, round a body with the measurements given. Sized
    /// from the body, they are one figure used for both, held to what each slider can show.
    /// </summary>
    public (double Wall, double BaseHeight) StartingWallAndBase(MeshStatistics? body)
    {
        if (!SizeWallsFromBody || body is null) return (WallThickness, BaseHeight);

        var sized = MouldWallSizing.ForBody(body);
        return (
            Math.Clamp(sized, Ranges.WallThicknessMin, Ranges.WallThicknessMax),
            Math.Clamp(sized, Ranges.BaseHeightMin, Ranges.BaseHeightMax));
    }

    private MouldDefinition ToMouldDefinition(double wallThickness, double baseHeight)
    {
        return MouldDefinition.OfShape(Shape, wallThickness, baseHeight) with
        {
            TroughHeight = TroughHeight,
            TroughOffset = TroughOffset,
            TroughShape = TroughShape
        };
    }

    public MouldPreferences Clamped() => new(
        Enum.IsDefined(Shape) ? Shape : Default.Shape,
        Math.Clamp(WallThickness, Ranges.WallThicknessMin, Ranges.WallThicknessMax),
        Math.Clamp(BaseHeight, Ranges.BaseHeightMin, Ranges.BaseHeightMax),
        Math.Clamp(TroughHeight, Ranges.TroughHeightMin, Ranges.TroughHeightMax),
        Math.Clamp(TroughOffset, Ranges.TroughOffsetMin, Ranges.TroughOffsetMax),
        Enum.IsDefined(TroughShape) ? TroughShape : Default.TroughShape,
        SizeWallsFromBody
    );
}
