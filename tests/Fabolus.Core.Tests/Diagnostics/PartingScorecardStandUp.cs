using System.Globalization;
using Fabolus.Core.Geometry;

namespace Fabolus.Core.Tests.Diagnostics;

/// <summary>
/// Whether a half of a mould would stand up, asked of its shape alone.
///
/// <para>
/// A mould is an outline carried straight up, so it has two flat ends: the planes of its least and
/// greatest z. A half is stood on each in turn. What it rests on is the part of its surface that lies
/// in that plane, and what holds it up is the convex hull of that part: the half stays put while its
/// centre of mass is over the hull. The <b>tipping angle</b> is the least tilt, about any edge of the
/// hull, that carries the centre of mass past that edge: the angle whose tangent is the distance
/// from the centre of mass (seen from above) to the nearest edge of the hull, over the height of the
/// centre of mass above the plane. Zero means it is over the edge already and falls on its own. The
/// <b>slenderness</b> is the half's height above the plane over the narrowest width of the hull (the
/// least distance between two parallel lines the hull fits between). A half is reported on the end
/// it stands on better, and flagged if neither end gives it anything flat to stand on.
/// </para>
///
/// <para>
/// The same two ends say whether a half is a <b>wedge</b>. Where the halves pull apart square to the
/// way the mould was carried up, each half has as much of one flat end as of the other. Where the pull
/// leans, the mating face runs at a slant through the block and a half has a thick end and a thin
/// one: the area it has of its lesser end over the area it has of its greater.
/// </para>
///
/// <para>
/// Uniform density is assumed, and nothing is said of how the piece is printed: a slicer can lay a
/// half on its mating face or on its back, and a brim holds a slender print down. This is the half as
/// an object on a bench, which is how thin a thing looks.
/// </para>
/// </summary>
public partial class PartingScorecard
{
    /// <summary>A corner counts as in an end plane within this of it.</summary>
    private const double OnEndPlaneMm = 0.02;

    /// <summary>Less than this in an end plane is not something to stand on.</summary>
    private const double LeastStandingAreaMm2 = 1.0;

    private static Dictionary<string, object?> StandUpCard(IMesh half, double zMin, double zMax)
    {
        var vertices = half.Vertices;
        var triangles = half.Triangles;

        // Volume and centre of mass from the signed tetrahedra the faces make with the origin.
        double volume = 0.0;
        var moment = Vector3.Zero;
        Vector3 min = vertices[0], max = vertices[0];
        foreach (var p in vertices)
        {
            min = min.ComponentMin(p);
            max = max.ComponentMax(p);
        }

        // Taken about the middle of the box, so the sums are of small numbers.
        var origin = (min + max) * 0.5;
        for (int t = 0; t + 2 < triangles.Length; t += 3)
        {
            Vector3 a = vertices[triangles[t]] - origin, b = vertices[triangles[t + 1]] - origin, c = vertices[triangles[t + 2]] - origin;
            double v = a.Dot(b.Cross(c)) / 6.0;
            volume += v;
            moment += (a + b + c) * (v / 4.0);
        }

        var mass = Math.Abs(volume) > 1e-9 ? origin + (moment / volume) : origin;
        var size = max - min;
        double longest = Math.Max(size.X, Math.Max(size.Y, size.Z));

        var ends = new List<Dictionary<string, object?>>();
        Dictionary<string, object?>? best = null;
        foreach (var (name, plane) in new[] { ("base", zMin), ("top", zMax) })
        {
            var points = new List<(double X, double Y)>();
            double area = 0.0;
            for (int t = 0; t + 2 < triangles.Length; t += 3)
            {
                Vector3 a = vertices[triangles[t]], b = vertices[triangles[t + 1]], c = vertices[triangles[t + 2]];
                if (Math.Abs(a.Z - plane) > OnEndPlaneMm || Math.Abs(b.Z - plane) > OnEndPlaneMm || Math.Abs(c.Z - plane) > OnEndPlaneMm) continue;

                area += 0.5 * Math.Abs(((b.X - a.X) * (c.Y - a.Y)) - ((b.Y - a.Y) * (c.X - a.X)));
                points.Add((a.X, a.Y));
                points.Add((b.X, b.Y));
                points.Add((c.X, c.Y));
            }

            double height = name == "base" ? max.Z - plane : plane - min.Z;
            double massHeight = Math.Abs(mass.Z - plane);
            var end = new Dictionary<string, object?>
            {
                ["end"] = name,
                ["contactAreaMm2"] = R1(area),
                ["flat"] = area >= LeastStandingAreaMm2,
                ["heightMm"] = R1(height),
                ["centreOfMassHeightMm"] = R1(massHeight),
            };
            ends.Add(end);
            if (area < LeastStandingAreaMm2) continue;

            var hull = Hull(points);
            if (hull.Count < 3) { end["flat"] = false; continue; }

            // Inside the hull every edge has the centre of mass on its left; the nearest edge is the
            // one it tips over, and past an edge already is a negative distance.
            double nearest = double.MaxValue, narrowest = double.MaxValue;
            (double X, double Y) over = default, from = default, to = default;
            for (int i = 0; i < hull.Count; i++)
            {
                var p = hull[i];
                var q = hull[(i + 1) % hull.Count];
                double ex = q.X - p.X, ey = q.Y - p.Y, length = Math.Sqrt((ex * ex) + (ey * ey));
                if (length < 1e-9) continue;

                double inside = ((ex * (mass.Y - p.Y)) - (ey * (mass.X - p.X))) / length;
                if (inside < nearest)
                {
                    nearest = inside;
                    over = ((p.X + q.X) / 2.0, (p.Y + q.Y) / 2.0);
                    (from, to) = (p, q);
                }

                double width = 0.0;
                foreach (var r in hull) width = Math.Max(width, ((ex * (r.Y - p.Y)) - (ey * (r.X - p.X))) / length);
                narrowest = Math.Min(narrowest, width);
            }

            double tipping = nearest <= 0.0 ? 0.0 : Math.Atan2(nearest, Math.Max(massHeight, 1e-9)) * 180.0 / Math.PI;
            end["footprintNarrowestMm"] = R1(narrowest);
            end["centreOfMassInsideByMm"] = R1(nearest);
            end["tippingDeg"] = R1(tipping);
            end["tipsOverAt"] = new[] { R1(over.X), R1(over.Y), R1(plane) };
            end["tipsOverEdge"] = new[] { new[] { R1(from.X), R1(from.Y), R1(plane) }, new[] { R1(to.X), R1(to.Y), R1(plane) } };
            end["slenderness"] = R(height / Math.Max(narrowest, 1e-9));

            if (best is null || tipping > (double)best["tippingDeg"]!) best = end;
        }

        // A half whose mating face runs at a slant through the block is a wedge: what it has of one flat
        // end of the mould is much less than what it has of the other.
        double baseArea = (double)ends[0]["contactAreaMm2"]!, topArea = (double)ends[1]["contactAreaMm2"]!;
        double thin = Math.Min(baseArea, topArea), thick = Math.Max(baseArea, topArea);

        return new Dictionary<string, object?>
        {
            ["thinEnd"] = baseArea <= topArea ? "base" : "top",
            ["thinEndAreaMm2"] = R1(thin),
            ["thickEndAreaMm2"] = R1(thick),
            ["thinEndOverThickEnd"] = thick > 0.0 ? R(thin / thick) : null,
            ["volumeMm3"] = R1(Math.Abs(volume)),
            ["centreOfMass"] = new[] { R1(mass.X), R1(mass.Y), R1(mass.Z) },
            ["sizeMm"] = new[] { R1(size.X), R1(size.Y), R1(size.Z) },
            ["longestSideMm"] = R1(longest),
            ["ends"] = ends,
            ["standsOnAFlatEnd"] = best is not null,
            ["betterEnd"] = best?["end"],
            ["tippingDeg"] = best?["tippingDeg"],
            ["slenderness"] = best?["slenderness"],
            ["footprintNarrowestMm"] = best?["footprintNarrowestMm"],
            ["heightMm"] = best?["heightMm"],
        };
    }

    /// <summary>The halves' standing in a few words, for under a picture.</summary>
    private static string StandingNote(IReadOnlyList<Dictionary<string, object?>> stands)
    {
        if (stands.Count == 0) return "";

        static string Of(Dictionary<string, object?> s, string key, string format) =>
            s[key] is double value ? value.ToString(format, CultureInfo.InvariantCulture) : "none";

        return $"tips at {string.Join(" / ", stands.Select(s => Of(s, "tippingDeg", "0") + "°"))}";
    }

    /// <summary>The convex hull of points in a plane, anticlockwise (Andrew's monotone chain).</summary>
    private static List<(double X, double Y)> Hull(List<(double X, double Y)> points)
    {
        var sorted = points.Distinct().OrderBy(p => p.X).ThenBy(p => p.Y).ToList();
        if (sorted.Count < 3) return sorted;

        static double Turn((double X, double Y) o, (double X, double Y) a, (double X, double Y) b) =>
            ((a.X - o.X) * (b.Y - o.Y)) - ((a.Y - o.Y) * (b.X - o.X));

        var hull = new List<(double X, double Y)>();
        foreach (var p in sorted)
        {
            while (hull.Count >= 2 && Turn(hull[^2], hull[^1], p) <= 0.0) hull.RemoveAt(hull.Count - 1);
            hull.Add(p);
        }

        int lower = hull.Count + 1;
        for (int i = sorted.Count - 2; i >= 0; i--)
        {
            var p = sorted[i];
            while (hull.Count >= lower && Turn(hull[^2], hull[^1], p) <= 0.0) hull.RemoveAt(hull.Count - 1);
            hull.Add(p);
        }

        hull.RemoveAt(hull.Count - 1);
        return hull;
    }
}
