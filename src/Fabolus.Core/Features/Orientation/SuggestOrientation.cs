using System.Collections.Immutable;
using BasicResults;
using GeometryEngine.Core.Geometry;
using GeometryEngine.Core.Geometry.Primitives;

namespace Fabolus.Core.Features.Orientation;

/// <summary>
/// Looks for the way up that suits printing and casting the mould best, by scoring the bolus from
/// a few hundred directions.
/// </summary>
/// <remarks>
/// <para>The mould is printed the way up it is poured, and the cavity is the bolus turned inside
/// out, so each feature of the bolus along the up direction reads as something in the mould:</para>
///
/// <list type="bullet">
/// <item>a low point whose surface faces up is a dimple in the top of the bolus. The mould hangs
/// down into it and starts printing in mid-air, where no support can be reached to remove it.
/// That is an island, and the one thing an orientation must not have.</item>
/// <item>surface facing up is cavity ceiling - overhang, more of it and worse the flatter it
/// lies.</item>
/// <item>a high point whose surface faces up is a dome in that ceiling. Silicone rising through
/// the cavity traps air under it, and it needs a channel.</item>
/// <item>a low point facing down is the cavity floor, and a high point facing down is the mould
/// standing up into the bolus from below; neither is a problem.</item>
/// </list>
///
/// <para>High and low points are the engine's peaks (<see cref="IGeometryEvaluators.FindPeaks"/>),
/// found along the direction and against it, each with the depth of its basin - the measure
/// automatic channel placement works to. Which side of one the solid lies on is asked of the
/// shape of the surface there (<see cref="Fabolus.Core.Geometry.SurfaceBends"/>).</para>
/// </remarks>
public sealed class SuggestOrientation(IGeometryEngine Engine)
{
    // How closely the best directions of the even spread are looked at afterwards: two rings of
    // six, three and six degrees out. The spread alone is about twelve degrees apart at the
    // default count, which is a visible tilt on a bolus with a flat side.
    private static readonly double[] RefineRings = [3.0, 6.0];
    private const int RefinePerRing = 6;
    private const int MostFacedDirections = 3;

    public Result<OrientationSuggestions> Execute(IMesh mesh, OrientationSettings settings)
    {
        if (settings is null)
            return OrientationErrors.NullSettings;

        var valid = settings.Validate();
        if (valid.IsFailure)
            return valid.Error;

        if (mesh is null || mesh.IsEmpty)
            return OrientationErrors.EmptyMesh;

        var surfaceResult = OrientationSurface.Measure(mesh);
        if (surfaceResult.IsFailure)
            return surfaceResult.Error;

        var surface = surfaceResult.Value;

        // Measured here, once, so that the directions scored side by side below all find the
        // normals already on the mesh instead of each working them out.
        var normals = Engine.Evaluators.ComputeVertexNormals(mesh);
        if (normals.IsFailure)
            return normals.Error;

        var spread = DirectionSampling.Even(settings.Samples).ToList();

        // +Z first: that is the mesh as it stands, and what the suggestions are compared with.
        var directions = new List<Vector3>();
        directions.AddRange(DirectionSampling.Axes());
        directions.AddRange(DirectionSampling.MostFaced(surface, spread, MostFacedDirections));
        directions.AddRange(spread);

        var scores = new List<OrientationScore>();
        var scored = ScoreFrom(mesh, surface, settings, directions, scores);
        if (scored.IsFailure)
            return scored.Error;

        var picks = Pick(directions, scores, settings);

        foreach (var pick in picks)
        {
            directions.AddRange(DirectionSampling.Around(directions[pick], RefineRings, RefinePerRing));
        }

        scored = ScoreFrom(mesh, surface, settings, directions, scores);
        if (scored.IsFailure)
            return scored.Error;

        picks = Pick(directions, scores, settings);

        return new OrientationSuggestions(
            [.. picks.Select(i => new OrientationCandidate(directions[i], scores[i]))],
            new OrientationCandidate(directions[0], scores[0]),
            directions.Count);
    }

    /// <summary>
    /// Scores one direction on its own - the mesh as it stands, say, to show beside a suggestion.
    /// </summary>
    public Result<OrientationScore> Score(IMesh mesh, Vector3 up, OrientationSettings settings)
    {
        if (settings is null)
            return OrientationErrors.NullSettings;

        var valid = settings.Validate();
        if (valid.IsFailure)
            return valid.Error;

        if (mesh is null || mesh.IsEmpty)
            return OrientationErrors.EmptyMesh;

        var surface = OrientationSurface.Measure(mesh);
        if (surface.IsFailure)
            return surface.Error;

        return ScoreOne(mesh, surface.Value, settings, up);
    }

    // The first direction is always the mesh as it stands, and stays the first choice unless the
    // best found is better than it by more than the slack.
    private static IReadOnlyList<int> Pick(List<Vector3> directions, List<OrientationScore> scores, OrientationSettings settings) =>
        OrientationRanking.Pick(
            scores,
            directions,
            settings.Suggestions,
            settings.SeparationDegrees,
            settings.OverhangBand,
            settings.SizeBand,
            standing: 0);

    // Scores the directions past the end of scores and appends them, so a second call after more
    // directions were added measures only the new ones.
    private Result ScoreFrom(
        IMesh mesh,
        OrientationSurface surface,
        OrientationSettings settings,
        IReadOnlyList<Vector3> directions,
        List<OrientationScore> scores)
    {
        var start = scores.Count;
        var added = new OrientationScore[directions.Count - start];
        Error? failure = null;

        // Each direction is its own sweep of the whole surface and shares nothing with the others
        // but the mesh, which is only read.
        Parallel.For(0, added.Length, (i, loop) =>
        {
            var result = ScoreOne(mesh, surface, settings, directions[start + i]);
            if (result.IsFailure)
            {
                Interlocked.CompareExchange(ref failure, result.Error, null);
                loop.Stop();
                return;
            }

            added[i] = result.Value;
        });

        if (failure is not null)
            return failure;

        scores.AddRange(added);
        return Result.Success();
    }

    private Result<OrientationScore> ScoreOne(IMesh mesh, OrientationSurface surface, OrientationSettings settings, Vector3 up)
    {
        var direction = Direction.From(up);
        if (!direction.HasValue)
            return new Error("Orientation.InvalidDirection", "An orientation needs a direction with some length to it.");

        up = direction.Value.Vector;

        var (critical, warning, severity) = Overhang(surface, settings, up);

        var low = double.PositiveInfinity;
        var high = double.NegativeInfinity;
        foreach (var point in surface.Points)
        {
            var along = point.Dot(up);
            low = Math.Min(low, along);
            high = Math.Max(high, along);
        }

        var height = high - low;

        var lows = Engine.Evaluators.FindPeaks(mesh, direction.Value.Flipped());
        if (lows.IsFailure)
            return lows.Error;

        var islands = 0;
        var deepestIsland = 0.0;
        foreach (var peak in lows.Value.Peaks)
        {
            if (peak.Prominence < settings.IslandDepth || !surface.SolidBelow(peak.Point, peak.Normal, up, isHighPoint: false))
                continue;

            // One that never rejoins anything lower has no depth of its own to report, and is
            // given the whole height.
            islands++;
            deepestIsland = Math.Max(deepestIsland, Math.Min(peak.Prominence, height));
        }

        var highs = Engine.Evaluators.FindPeaks(mesh, direction.Value);
        if (highs.IsFailure)
            return highs.Error;

        var pockets = highs.Value.Peaks.Count(peak =>
            peak.Prominence >= settings.PocketDepth && surface.SolidBelow(peak.Point, peak.Normal, up, isHighPoint: true));

        var outline = Footprint(surface, up);
        if (outline.IsFailure)
            return outline.Error;

        var footprint = outline.Value;

        return new OrientationScore(islands, deepestIsland, critical, warning, severity, pockets, height, footprint);
    }

    private static (double Critical, double Warning, double Severity) Overhang(
        OrientationSurface surface, OrientationSettings settings, Vector3 up)
    {
        // A face's overhang angle from vertical is the angle its normal has climbed above
        // horizontal: a wall's normal lies flat (0), a ceiling's points straight up (90).
        var threshold = Math.Sin(settings.WarningAngleDegrees * Math.PI / 180.0);
        var band = settings.CriticalAngleDegrees - settings.WarningAngleDegrees;

        var (critical, warning, severity) = (0.0, 0.0, 0.0);

        for (var f = 0; f < surface.FaceNormals.Length; f++)
        {
            var rise = surface.FaceNormals[f].Dot(up);
            if (rise <= threshold)
                continue;

            var angle = Math.Asin(Math.Min(rise, 1.0)) * 180.0 / Math.PI;
            var area = surface.FaceAreas[f];

            if (angle >= settings.CriticalAngleDegrees)
            {
                critical += area;
                severity += area;
            }
            else
            {
                warning += area;
                severity += area * ((angle - settings.WarningAngleDegrees) / band);
            }
        }

        return (critical, warning, severity);
    }

    private Result<double> Footprint(OrientationSurface surface, Vector3 up)
    {
        var reference = Math.Abs(up.X) < 0.6 ? Vector3.UnitX : Vector3.UnitY;
        var u = up.Cross(reference).Normalize();
        var w = up.Cross(u);

        var shadow = ImmutableArray.CreateBuilder<Vector2>(surface.Points.Length);
        foreach (var point in surface.Points)
        {
            shadow.Add(new Vector2(point.Dot(u), point.Dot(w)));
        }

        var hull = Engine.Polygons.ConvexHull(shadow.MoveToImmutable());
        if (hull.IsFailure)
            return hull.Error;

        return hull.Value.Area;
    }
}
