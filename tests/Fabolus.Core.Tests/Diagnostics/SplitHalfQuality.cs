using System.Collections.Immutable;
using Fabolus.Core.Geometry;
using GeometryEngine.Core.Geometry;
using GeometryEngine.Core.Geometry.Primitives;

namespace Fabolus.Core.Tests.Diagnostics;

/// <summary>
/// What one finished half of a split mould looks like to someone holding it: how rough its mating face
/// is, where it is thin and whether the split made it so, and how sharp an edge the mating face leaves
/// against the cavity and against the mould's outer wall.
///
/// <para>
/// Every face of a half came from one of two places: the mould's own surface (the cavity the cast is
/// poured against, or the outside), or the parting surface. Which is told by asking the uncut mould
/// how far away it is. Everything here is built on that one division.
/// </para>
/// </summary>
internal sealed class SplitHalfQuality
{
    /// <summary>Thinner than this is thin.</summary>
    public const double ThinMm = 2.0;

    /// <summary>An edge of the half sharper than this, measured through the material, is a feather edge.</summary>
    public const double FeatherDeg = 30.0;

    /// <summary>A crease across the mating face past this is a step, not a curve.</summary>
    public const double CreaseDeg = 20.0;

    private const double OnSurfaceMm = 2e-3;
    private const double OnCavityMm = 0.5;

    public enum Origin : byte { Mating, Cavity, Outside }

    public required IMesh Half { get; init; }
    public required Origin[] FaceOrigin { get; init; }
    public required double[] FaceArea { get; init; }
    public required Vector3[] FaceNormal { get; init; }
    public required Vector3[] FaceCentre { get; init; }

    /// <summary>How far through the half it is from each face, straight in; infinite where the ray leaves nothing behind.</summary>
    public required double[] Thickness { get; init; }

    /// <summary>What the ray in from each face comes out through.</summary>
    public required Origin[] Opposite { get; init; }

    /// <summary>The same distance through the uncut mould, for faces on the mould's own surface; NaN for the mating face.</summary>
    public required double[] MouldThickness { get; init; }

    // ------------------------------------------------------------------ totals

    public double MatingAreaMm2 { get; private set; }

    /// <summary>Mould surface that was already thinner than <see cref="ThinMm"/> before the cut.</summary>
    public double AlreadyThinMm2 { get; private set; }

    /// <summary>Mould surface over at least <see cref="ThinMm"/> of mould before the cut and less than that of this half after it.</summary>
    public double ThinnedMm2 { get; private set; }

    /// <summary>Mating face with less than <see cref="ThinMm"/> of the half behind it, by what is on the other side.</summary>
    public double ThinOverCavityMm2 { get; private set; }
    public double ThinUnderOutsideMm2 { get; private set; }
    public double ThinBetweenMatingMm2 { get; private set; }

    /// <summary>Where the mating face meets the cavity, by the angle the half makes there: length sharper than <see cref="FeatherDeg"/>, and the whole.</summary>
    public double CavityEdgeMm { get; private set; }
    public double CavityFeatherMm { get; private set; }
    public double CavityEdgeP10Deg { get; private set; }

    /// <summary>The same where it meets the mould's outside.</summary>
    public double OutsideEdgeMm { get; private set; }
    public double OutsideFeatherMm { get; private set; }
    public double OutsideEdgeP10Deg { get; private set; }

    /// <summary>Creases across the mating face: the turn between neighbouring facets, by length of the edge between them.</summary>
    public double MatingEdgeMm { get; private set; }
    public double CreaseP50Deg { get; private set; }
    public double CreaseP95Deg { get; private set; }
    public double CreaseMaxDeg { get; private set; }
    public double CreasedMm { get; private set; }

    public Vector3? WorstThinnedAt { get; private set; }
    public Vector3? WorstFeatherAt { get; private set; }
    public Vector3? WorstCreaseAt { get; private set; }

    /// <summary>The edges where the mating face meets the cavity, for drawing.</summary>
    public List<(Vector3 P, Vector3 Q, double Deg)> CavityEdges { get; } = [];

    public List<(Vector3 P, Vector3 Q, double Deg)> OutsideEdges { get; } = [];

    public double ThinMadeBySplitMm2 => ThinnedMm2 + ThinOverCavityMm2 + ThinUnderOutsideMm2 + ThinBetweenMatingMm2;

    public static SplitHalfQuality Measure(
        IGeometryEngine engine, IMesh half, ISpatialIndex mouldIndex, ISpatialIndex bodyIndex)
    {
        var vs = half.Vertices;
        var ts = half.Triangles;
        int faces = ts.Length / 3;

        var centre = new Vector3[faces];
        var normal = new Vector3[faces];
        var area = new double[faces];
        var centres = ImmutableArray.CreateBuilder<Vector3>(faces);
        for (int f = 0; f < faces; f++)
        {
            Vector3 a = vs[ts[3 * f]], b = vs[ts[(3 * f) + 1]], c = vs[ts[(3 * f) + 2]];
            var cross = (b - a).Cross(c - a);
            double length = cross.Length;
            area[f] = 0.5 * length;
            normal[f] = length < 1e-12 ? Vector3.Zero : cross / length;
            centre[f] = (a + b + c) / 3.0;
            centres.Add(centre[f]);
        }

        var all = centres.MoveToImmutable();
        var toMould = mouldIndex.SignedDistances(all);
        var toBody = bodyIndex.SignedDistances(all);

        var origin = new Origin[faces];
        for (int f = 0; f < faces; f++)
            origin[f] = Math.Abs(toMould[f]) > OnSurfaceMm ? Origin.Mating
                : Math.Abs(toBody[f]) < OnCavityMm ? Origin.Cavity
                : Origin.Outside;

        using var index = engine.Spatial.BuildIndex(half).Value;
        var thickness = new double[faces];
        var mouldThickness = new double[faces];
        var opposite = new Origin[faces];
        Parallel.For(0, faces, f =>
        {
            thickness[f] = double.PositiveInfinity;
            mouldThickness[f] = double.NaN;
            opposite[f] = Origin.Outside;
            if (area[f] < 1e-9 || normal[f] == Vector3.Zero) return;

            var inward = Direction.From(-normal[f]);
            if (!inward.HasValue) return;

            var from = centre[f] - (normal[f] * 1e-3);
            var hit = index.Raycast(from, inward.Value);
            if (hit.HasValue)
            {
                thickness[f] = hit.Value.Distance;
                int other = hit.Value.Triangle;
                opposite[f] = other >= 0 && other < faces ? origin[other] : Origin.Outside;
            }

            if (origin[f] == Origin.Mating) return;
            var through = mouldIndex.Raycast(from, inward.Value);
            mouldThickness[f] = through.HasValue ? through.Value.Distance : double.PositiveInfinity;
        });

        var quality = new SplitHalfQuality
        {
            Half = half, FaceOrigin = origin, FaceArea = area, FaceNormal = normal, FaceCentre = centre,
            Thickness = thickness, Opposite = opposite, MouldThickness = mouldThickness,
        };
        quality.Total(vs, ts);
        return quality;
    }

    private void Total(ImmutableArray<Vector3> vs, ImmutableArray<int> ts)
    {
        int faces = FaceOrigin.Length;
        double worstThinned = 0.0;
        for (int f = 0; f < faces; f++)
        {
            if (FaceArea[f] < 1e-9) continue;

            if (FaceOrigin[f] == Origin.Mating)
            {
                MatingAreaMm2 += FaceArea[f];
                if (!(Thickness[f] < ThinMm)) continue;

                if (Opposite[f] == Origin.Cavity) ThinOverCavityMm2 += FaceArea[f];
                else if (Opposite[f] == Origin.Outside) ThinUnderOutsideMm2 += FaceArea[f];
                else ThinBetweenMatingMm2 += FaceArea[f];
                continue;
            }

            if (MouldThickness[f] < ThinMm) AlreadyThinMm2 += FaceArea[f];
            else if (Thickness[f] < ThinMm)
            {
                ThinnedMm2 += FaceArea[f];
                if (FaceArea[f] > worstThinned) { worstThinned = FaceArea[f]; WorstThinnedAt = FaceCentre[f]; }
            }
        }

        // Edges, by the two faces each joins.
        var edges = new Dictionary<(int, int), (int A, int B)>(ts.Length);
        for (int f = 0; f < faces; f++)
            for (int k = 0; k < 3; k++)
            {
                int p = ts[(3 * f) + k], q = ts[(3 * f) + ((k + 1) % 3)];
                var key = p < q ? (p, q) : (q, p);
                edges[key] = edges.TryGetValue(key, out var seen) ? (seen.A, f) : (f, -1);
            }

        var creases = new List<(double Deg, double Length, Vector3 At)>();
        var cavity = new List<(double Deg, double Length)>();
        var outside = new List<(double Deg, double Length)>();
        double sharpest = double.MaxValue;
        foreach (var (key, pair) in edges)
        {
            if (pair.B < 0) continue;
            int a = pair.A, b = pair.B;
            if (FaceArea[a] < 1e-9 || FaceArea[b] < 1e-9) continue;

            Vector3 p = vs[key.Item1], q = vs[key.Item2];
            double length = p.DistanceTo(q);
            if (length < 1e-9) continue;

            double turn = Math.Acos(Math.Clamp(FaceNormal[a].Dot(FaceNormal[b]), -1.0, 1.0)) * 180.0 / Math.PI;
            bool matingA = FaceOrigin[a] == Origin.Mating, matingB = FaceOrigin[b] == Origin.Mating;
            if (matingA && matingB)
            {
                creases.Add((turn, length, (p + q) * 0.5));
                continue;
            }

            if (matingA == matingB) continue;

            // Through the material: a convex edge leaves less than a half turn of it, a reflex one more.
            bool convex = (FaceCentre[b] - FaceCentre[a]).Dot(FaceNormal[a]) < 0.0;
            double interior = convex ? 180.0 - turn : 180.0 + turn;
            var other = FaceOrigin[matingA ? b : a];
            if (other == Origin.Cavity)
            {
                cavity.Add((interior, length));
                CavityEdges.Add((p, q, interior));
            }
            else
            {
                outside.Add((interior, length));
                OutsideEdges.Add((p, q, interior));
            }

            if (interior < sharpest && length > 0.2) { sharpest = interior; WorstFeatherAt = (p + q) * 0.5; }
        }

        (CavityEdgeMm, CavityFeatherMm, CavityEdgeP10Deg) = Sharpness(cavity);
        (OutsideEdgeMm, OutsideFeatherMm, OutsideEdgeP10Deg) = Sharpness(outside);

        creases.Sort((x, y) => x.Deg.CompareTo(y.Deg));
        MatingEdgeMm = creases.Sum(c => c.Length);
        CreaseP50Deg = Percentile(creases, 0.5);
        CreaseP95Deg = Percentile(creases, 0.95);
        CreaseMaxDeg = creases.Count == 0 ? 0.0 : creases[^1].Deg;
        CreasedMm = creases.Where(c => c.Deg > CreaseDeg).Sum(c => c.Length);
        if (creases.Count > 0) WorstCreaseAt = creases[^1].At;

        double Percentile(List<(double Deg, double Length, Vector3 At)> sorted, double share)
        {
            double seen = 0.0;
            foreach (var (deg, length, _) in sorted)
            {
                seen += length;
                if (seen >= share * MatingEdgeMm) return deg;
            }

            return sorted.Count == 0 ? 0.0 : sorted[^1].Deg;
        }
    }

    private static (double Total, double Feather, double P10) Sharpness(List<(double Deg, double Length)> edges)
    {
        edges.Sort((x, y) => x.Deg.CompareTo(y.Deg));
        double total = edges.Sum(e => e.Length), seen = 0.0, p10 = 0.0;
        foreach (var (deg, length) in edges)
        {
            seen += length;
            if (seen >= 0.1 * total) { p10 = deg; break; }
        }

        return (total, edges.Where(e => e.Deg < FeatherDeg).Sum(e => e.Length), p10);
    }
}
