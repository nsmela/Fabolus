using Fabolus.Core.Geometry;
using Fabolus.Tests.Diagnostics;
using Direction = GeometryEngine.Core.Geometry.Primitives.Direction;
using ISpatialIndex = GeometryEngine.Core.Geometry.ISpatialIndex;

namespace Fabolus.Core.Tests.Diagnostics;

/// <summary>
/// The thin end: how thick each half is, along the pull, where it is thinnest.
///
/// <para>
/// A mould is its outline carried straight up z, with the cavity a wall's width inside it all round.
/// Looked at edge on, a half is everything between the mating face and the mould's wall on its side.
/// Where the halves pull apart square to z, the mating face stands upright in the block and each half
/// is as thick at the top as at the base. Where the pull leans, the face runs through the block at a
/// slant and a half is thick at one end and thin at the other; if the slant carries the face out
/// through the half's own wall before it reaches the end of the mould, the half comes to a point
/// there and has no thickness at that end at all.
/// </para>
///
/// <para>
/// So the half is crossed by level lines that run the way the pull does as seen from above, one
/// every millimetre or so across the width of the cavity it holds and from the mould's base to its
/// top, and what is measured on each is how much of the half the line passes through. A line that
/// passes through the cavity measures the wall the mould has behind it, which the mould's maker set
/// and no parting surface changes; it is given on its own and is no part of the thin end. Of the
/// lines that miss the cavity the least is given three times: along the line a quarter of a
/// millimetre inside the mould's top, the same inside its base, and anywhere between the two, which is
/// where a half that runs out through its side wall comes to nothing. Each is given in millimetres and
/// as a multiple of the wall the mould was built with. A half that is as thick as the wall behind its cavity and keeps that to
/// both ends scores one or more throughout; a mating face that stays square to a leaning pull beyond
/// the line leaves about the wall less the wall times the tangent of the lean at one end; a half that
/// does not reach an end scores nought there.
/// </para>
///
/// <para>
/// Only the width of the cavity is crossed, not the whole width of the mould: every half of a
/// rounded mould narrows to nothing along the pull at its two sides, where its wall turns to meet the
/// mating face square, and that is a square corner and no thin end. One line that reads thinner than
/// both of its neighbours across the width is taken as they are, so that a single line slipping
/// through a crack in the mesh does not report a half as coming to nothing. A line that meets the bore
/// of a pour or vent channel is left out: a channel is meant to go through the wall.
/// </para>
///
/// <para>
/// Beside the thickness, how the mating face stands where the half is thinnest: its lean from the way
/// the mould was carried up, over the mating face within a wall and a half of that place. Nought is a
/// face that runs straight up the mould; the pull's own lean is a face square to the pull; more than
/// that is a face that leans further over than square, which is how a half comes to a point.
/// </para>
/// </summary>
public partial class PartingScorecard
{
    /// <summary>How far apart the lines are, at the finest.</summary>
    private const double ThinEndStepMm = 1.0;

    /// <summary>How far inside the mould's top and base the lines of those two ends are.</summary>
    private const double ThinEndInsetMm = 0.25;

    /// <summary>The wall the mould of the body in hand was built with, for giving a thickness as a multiple of it.</summary>
    private double _wallMm = double.NaN;

    /// <summary>
    /// Where a half is thinnest along the pull, for the picture: the two ends of the stretch of the
    /// half that line passes through, or, where the half is not there at all, the point of the half
    /// nearest the line twice over.
    /// </summary>
    private readonly record struct ThinEndMark(Vector3 From, Vector3 To);

    private static readonly Rgb MarkThinEndColour = new(178, 120, 255);

    /// <summary>Draws where a half is thinnest along the pull: the stretch of it the line passes through, and a box round its middle.</summary>
    private static void MarkThinEnd(Raster raster, Camera camera, ThinEndMark? mark, Func<Vector3, Vector3>? moved = null)
    {
        if (mark is not { } thin) return;

        Vector3 from = moved is null ? thin.From : moved(thin.From), to = moved is null ? thin.To : moved(thin.To);
        if (from.DistanceSquared(to) > 1e-6)
        {
            MeshRasterizer.DrawPolyline(raster, camera, [from, to], false, MarkSharpEdging, Options with { LineWidthPx = 6.4, OccludedAlpha = 0.0 });
            MeshRasterizer.DrawPolyline(raster, camera, [from, to], false, MarkThinEndColour, Options with { LineWidthPx = 4.0, OccludedAlpha = 0.6 });
        }

        Box(raster, camera, (from + to) / 2.0, MarkThinEndColour, reach: 13);
    }

    /// <summary>A half's thin end in a few words, for under a picture.</summary>
    private static string ThinEndNote(Dictionary<string, object?>? card)
    {
        if (card is null || card["measured"] is not true || card["leastMm"] is not double least) return "thin end not measured";

        string walls = card["leastInWalls"] is double times ? FormattableString.Invariant($" = {times:0.0#} of the wall") : "";
        return FormattableString.Invariant($"thin end {least:0.0} mm{walls} ({card["leastIs"]})");
    }

    /// <summary>The two halves' thin ends as multiples of the wall, for under a picture of both.</summary>
    private static string ThinEndsNote(IReadOnlyList<Dictionary<string, object?>> cards) =>
        cards.Count == 0 ? "" : $"thin end {string.Join(" / ", cards.Select(c => c.TryGetValue("leastInWalls", out object? t) && t is double times ? times.ToString("0.0#", System.Globalization.CultureInfo.InvariantCulture) : "-"))} of the wall";

    /// <summary>
    /// How much of a solid a line passes through: its length inside, between every pair of crossings.
    /// Not a number when the line meets a channel's bore. <paramref name="throughCavity"/> says whether
    /// the line passes through the cavity the half holds.
    /// </summary>
    private static double MaterialAlong(
        ISpatialIndex index, byte[] kind, Vector3 origin, Vector3 unit, Direction direction, double reach, out bool throughCavity)
    {
        Span<double> crossings = stackalloc double[48];
        int count = 0;
        double travelled = 0.0;
        throughCavity = false;
        while (count < crossings.Length && travelled < reach)
        {
            var hit = index.Raycast(origin + (unit * travelled), direction);
            if (!hit.HasValue) break;

            int face = hit.Value.Triangle;
            if (face >= 0 && face < kind.Length && kind[face] == Channel) return double.NaN;
            if (face >= 0 && face < kind.Length && kind[face] == Cavity) throughCavity = true;

            travelled += hit.Value.Distance;
            crossings[count++] = travelled;
            travelled += 1e-4;
        }

        double material = 0.0;
        for (int i = 0; i + 1 < count; i++)
        {
            double from = crossings[i], to = crossings[i + 1];
            if (to - from < 1e-3) continue;

            if (index.SignedDistance(origin + (unit * ((from + to) / 2.0))) < 0.0) material += to - from;
        }

        return material;
    }

    /// <summary>
    /// The thin end of one half. <paramref name="kind"/> says what each face is, so that the width of
    /// the cavity the half holds can be found; <paramref name="zMin"/> and <paramref name="zMax"/>
    /// are the mould's two flat ends.
    /// </summary>
    private static Dictionary<string, object?> ThinEndCard(
        IMesh mesh, ISpatialIndex index, byte[] kind, Vector3 axis, double zMin, double zMax, double wallMm, out ThinEndMark? mark)
    {
        static Dictionary<string, object?> Not(string reason) => new() { ["measured"] = false, ["reason"] = reason };

        mark = null;

        var level = new Vector3(axis.X, axis.Y, 0.0);
        if (level.Length < 0.3 * axis.Length) return Not("the pull runs nearly along the way the mould was carried up");

        var u = level.Normalize();
        var v = Vector3.UnitZ.Cross(u);
        var direction = Direction.From(u);
        if (!direction.HasValue) return Not("no direction");

        var vs = mesh.Vertices;
        var ts = mesh.Triangles;
        double u0 = double.PositiveInfinity, u1 = double.NegativeInfinity;
        foreach (var p in vs)
        {
            u0 = Math.Min(u0, p.Dot(u));
            u1 = Math.Max(u1, p.Dot(u));
        }

        double s0 = double.PositiveInfinity, s1 = double.NegativeInfinity;
        for (int f = 0; f < kind.Length; f++)
        {
            if (kind[f] != Cavity) continue;

            for (int k = 0; k < 3; k++)
            {
                double s = vs[ts[(3 * f) + k]].Dot(v);
                s0 = Math.Min(s0, s);
                s1 = Math.Max(s1, s);
            }
        }

        if (!(s1 - s0 >= 2.0) || !(zMax - zMin >= 2.0)) return Not("the half holds no cavity to speak of");

        int across = Math.Clamp((int)Math.Ceiling((s1 - s0) / ThinEndStepMm), 8, 240);
        int up = Math.Clamp((int)Math.Ceiling((zMax - zMin) / ThinEndStepMm), 8, 160);
        double Z(int k) => k == 0 ? zMin + ThinEndInsetMm : k == up ? zMax - ThinEndInsetMm : zMin + ((zMax - zMin) * k / up);
        double S(int j) => s0 + ((s1 - s0) * j / across);

        var raw = new double[up + 1, across + 1];
        var behind = new bool[up + 1, across + 1];
        double reach = u1 - u0 + 2.0;
        Parallel.For(0, (up + 1) * (across + 1), cell =>
        {
            int k = cell / (across + 1), j = cell % (across + 1);
            var origin = (u * (u0 - 1.0)) + (v * S(j)) + (Vector3.UnitZ * Z(k));
            raw[k, j] = MaterialAlong(index, kind, origin, u, direction.Value, reach, out bool throughCavity);
            behind[k, j] = throughCavity;
        });

        // A line thinner than both its neighbours across the width is taken as the thinner of the two;
        // beside a line left out for a channel it stands as it is.
        var thick = new double[up + 1, across + 1];
        int leftOut = 0;
        for (int k = 0; k <= up; k++)
            for (int j = 0; j <= across; j++)
            {
                double here = raw[k, j], left = raw[k, Math.Max(0, j - 1)], right = raw[k, Math.Min(across, j + 1)];
                if (double.IsNaN(here)) leftOut++;
                thick[k, j] = double.IsNaN(here) || double.IsNaN(left) || double.IsNaN(right) ? here : Math.Max(here, Math.Min(left, right));
            }

        // The least over the lines that miss the cavity, or over those that pass through it.
        (double Mm, int K, int J) Least(int fromK, int toK, bool behindCavity = false)
        {
            (double, int, int) least = (double.PositiveInfinity, fromK, 0);
            for (int k = fromK; k <= toK; k++)
                for (int j = 0; j <= across; j++)
                    if (behind[k, j] == behindCavity && thick[k, j] < least.Item1) least = (thick[k, j], k, j);
            return least;
        }

        double Median(int k)
        {
            var row = Enumerable.Range(0, across + 1).Where(j => !behind[k, j]).Select(j => thick[k, j]).Where(double.IsFinite).OrderBy(t => t).ToArray();
            return row.Length == 0 ? double.NaN : row[row.Length / 2];
        }

        // Where a least is: on the line it was found on, in the middle of the mould along the pull.
        double[] At((double Mm, int K, int J) least) => Where((u * ((u0 + u1) / 2.0)) + (v * S(least.J)) + (Vector3.UnitZ * Z(least.K)));
        double? Walls(double mm) => wallMm > 0.0 && double.IsFinite(mm) ? R(mm / wallMm) : null;
        static double? Mm(double mm) => double.IsFinite(mm) ? R(mm) : null;

        var top = Least(up, up);
        var @base = Least(0, 0);
        var between = Least(1, up - 1);
        var behindCavity = Least(0, up, behindCavity: true);
        var least = new[] { top, @base, between }.MinBy(l => l.Mm);
        if (!double.IsFinite(least.Mm)) return Not("no line across the half misses both the cavity and the channels");

        string where = between.Mm < Math.Min(top.Mm, @base.Mm) ? "between the ends" : top.Mm <= @base.Mm ? "at the top" : "at the base";

        // For the picture: the stretch of the half the thinnest line passes through.
        {
            var origin = (u * (u0 - 1.0)) + (v * S(least.J)) + (Vector3.UnitZ * Z(least.K));
            double first = double.NaN, last = double.NaN, travelled = 0.0, before = double.NaN;
            for (int crossing = 0; crossing < 48 && travelled < reach; crossing++)
            {
                var hit = index.Raycast(origin + (u * travelled), direction.Value);
                if (!hit.HasValue) break;

                travelled += hit.Value.Distance;
                if (!double.IsNaN(before) && travelled - before >= 1e-3 && index.SignedDistance(origin + (u * ((before + travelled) / 2.0))) < 0.0)
                {
                    if (double.IsNaN(first)) first = before;
                    last = travelled;
                }

                before = travelled;
                travelled += 1e-4;
            }

            if (!double.IsNaN(first)) mark = new ThinEndMark(origin + (u * first), origin + (u * last));
            else if (index.ClosestPoint(origin + (u * ((u1 - u0 + 2.0) / 2.0))) is { HasValue: true } nearest) mark = new ThinEndMark(nearest.Value.Point, nearest.Value.Point);
        }

        // How the mating face stands there: the lean of its faces from z, signed so that a face square
        // to the pull has the pull's own lean, the middle one by area.
        double? lean = null;
        if (mark is { } tip && wallMm > 0.0)
        {
            var middle = (tip.From + tip.To) / 2.0;
            double within = Math.Max(1.5 * wallMm, 4.0);
            var leans = new List<(double Deg, double Area)>();
            for (int f = 0; f < kind.Length; f++)
            {
                if (kind[f] != Cut) continue;

                Vector3 a = vs[ts[3 * f]], b = vs[ts[(3 * f) + 1]], c = vs[ts[(3 * f) + 2]];
                if (((a + b + c) / 3.0).DistanceSquared(middle) > within * within) continue;

                var normal = (b - a).Cross(c - a);
                double twice = normal.Length;
                if (twice < 1e-9) continue;

                double sense = (normal.Dot(axis) < 0.0 ? -1.0 : 1.0) * (axis.Z < 0.0 ? -1.0 : 1.0);
                leans.Add((Math.Asin(Math.Clamp(sense * normal.Z / twice, -1.0, 1.0)) * 180.0 / Math.PI, twice / 2.0));
            }

            if (leans.Count > 0)
            {
                leans.Sort((x, y) => x.Deg.CompareTo(y.Deg));
                double halfway = leans.Sum(l => l.Area) / 2.0, run = 0.0;
                foreach (var (deg, area) in leans)
                {
                    run += area;
                    lean = R1(deg);
                    if (run >= halfway) break;
                }
            }
        }

        return new Dictionary<string, object?>
        {
            ["measured"] = true,
            ["wallMm"] = wallMm > 0.0 ? R(wallMm) : null,
            ["faceLeanAtThinEndDeg"] = lean,
            ["pullLeanDeg"] = R1(Math.Asin(Math.Clamp(Math.Abs(axis.Z) / axis.Length, 0.0, 1.0)) * 180.0 / Math.PI),
            ["leastMm"] = Mm(least.Mm),
            ["leastInWalls"] = Walls(least.Mm),
            ["leastIs"] = where,
            ["leastAt"] = At(least),
            ["topMm"] = Mm(top.Mm),
            ["topInWalls"] = Walls(top.Mm),
            ["topAt"] = At(top),
            ["topMedianMm"] = Mm(Median(up)),
            ["baseMm"] = Mm(@base.Mm),
            ["baseInWalls"] = Walls(@base.Mm),
            ["baseAt"] = At(@base),
            ["baseMedianMm"] = Mm(Median(0)),
            ["betweenMm"] = Mm(between.Mm),
            ["betweenInWalls"] = Walls(between.Mm),
            ["betweenAt"] = At(between),
            ["behindCavityMm"] = Mm(behindCavity.Mm),
            ["behindCavityInWalls"] = Walls(behindCavity.Mm),
            ["behindCavityAt"] = double.IsFinite(behindCavity.Mm) ? At(behindCavity) : null,
            ["along"] = new[] { R(u.X), R(u.Y), R(u.Z) },
            ["acrossMm"] = R1(s1 - s0),
            ["lines"] = (up + 1) * (across + 1),
            ["linesLeftOutForAChannel"] = leftOut,
        };
    }
}
