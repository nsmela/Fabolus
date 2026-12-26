using Fabolus.Core.Geometry;
using Fabolus.Tests.Diagnostics;

namespace Fabolus.Core.Tests.Diagnostics;

/// <summary>
/// Knife edges: how sharply each half ends where its mating face runs out of the mould.
///
/// <para>
/// The mating face leaves the mould along a curve, the <b>exit curve</b>: where it meets the side
/// wall, the top or the base. Along that curve each half has an edge, and the angle of that edge
/// inside the half's own material is what a person feels: 90° is a square shoulder, 20° is a blade.
/// The two halves' angles at one place add to a half turn where the outer face is smooth, so a blade
/// on one half is a blunt edge on the other, and a split has no blade only where the mating face
/// leaves the mould nearly square to its outside. A thicker wall helps only where it gives the face
/// room to come square before it gets there: the angle is set by how the mating face lies against
/// the outside where it meets it. Where the pull is square to the way the mould was carried up, the
/// edges under 60 degrees of a 2 mm wall are gone at 16 mm; where the pull leans, a wider wall is
/// more of the same slant and the blades stay, shorter but still tens of millimetres long.
/// </para>
///
/// <para>
/// The angle at a piece of the curve is taken between the outer face it is an edge of and the lie of
/// the mating face beside it: the mating face's normal averaged, by area, over every face of it
/// within 1.5 mm of that piece, so one sliver left by the cut does not set it. It is measured on the
/// mesh of the half and needs nothing else, so the wall ladder measures it as the scorecard does.
/// </para>
/// </summary>
public partial class PartingScorecard
{
    /// <summary>How far round a piece of the exit curve the mating face's lie is averaged.</summary>
    private const double ExitReachMm = 1.5;

    /// <summary>Under this an edge is a blade.</summary>
    private const double BladeDeg = 30.0;

    /// <summary>Under this it is sharp: the two bands the exit curve is reported in.</summary>
    private const double SharpEdgeDeg = 45.0;

    /// <summary>Under this it is not yet square: given so that an edge just past sharp is not read as a shoulder.</summary>
    private const double KeenEdgeDeg = 60.0;

    /// <summary>
    /// At this or more there is no edge. The cut can move a face of the outer wall by more than the
    /// hundredth of a millimetre that tells mating face from mould, and where it has, that face is
    /// counted as mating face and its border with the wall beside it would be counted as exit curve.
    /// </summary>
    private const double FlushDeg = 170.0;

    /// <summary>A run of sharp edge shorter than this is not counted as a stretch.</summary>
    private const double SharpStretchLeastMm = 1.0;

    /// <summary>One piece of the exit curve under 60°, for the picture.</summary>
    private readonly record struct SharpEdge(Vector3 A, Vector3 B, double Deg);

    /// <summary>+1 where a mesh is wound so that its faces' normals point out of it, −1 where they point in.</summary>
    private static double OutwardOf(IMesh mesh)
    {
        var vs = mesh.Vertices;
        var ts = mesh.Triangles;
        double six = 0.0;
        for (int t = 0; t + 2 < ts.Length; t += 3) six += vs[ts[t]].Dot(vs[ts[t + 1]].Cross(vs[ts[t + 2]]));
        return six >= 0.0 ? 1.0 : -1.0;
    }

    /// <summary>
    /// The exit curve of one half: every edge its mating face shares with its outer wall, with the
    /// angle inside the half there. <paramref name="kind"/> says what each face is.
    /// </summary>
    private static (Dictionary<string, object?> Card, List<SharpEdge> Sharp) ExitOf(IMesh mesh, byte[] kind)
    {
        var vs = mesh.Vertices;
        var ts = mesh.Triangles;
        int faces = ts.Length / 3;
        double outward = OutwardOf(mesh);

        var area = new double[faces];
        var normal = new Vector3[faces];
        var centre = new Vector3[faces];
        for (int f = 0; f < faces; f++)
        {
            Vector3 a = vs[ts[3 * f]], b = vs[ts[(3 * f) + 1]], c = vs[ts[(3 * f) + 2]];
            centre[f] = (a + b + c) / 3.0;
            var cross = (b - a).Cross(c - a);
            double length = cross.Length;
            if (length < 1e-12) continue;

            area[f] = 0.5 * length;
            normal[f] = cross * (outward / length);
        }

        // Corners are joined by where they are, in case a boolean left a seam of doubled vertices.
        var welded = new int[vs.Length];
        var seen = new Dictionary<(long, long, long), int>(vs.Length);
        for (int i = 0; i < vs.Length; i++)
        {
            var key = ((long)Math.Round(vs[i].X * 1e5), (long)Math.Round(vs[i].Y * 1e5), (long)Math.Round(vs[i].Z * 1e5));
            if (!seen.TryGetValue(key, out int id)) seen[key] = id = i;
            welded[i] = id;
        }

        var mating = new PointGrid(centre, Enumerable.Range(0, faces).Where(f => kind[f] == Cut && area[f] > 1e-9), ExitReachMm);
        var near = new List<int>();

        var firstOn = new Dictionary<long, int>(faces * 2);
        var pieces = new List<(int A, int B, double LengthMm, double Deg, bool OnEnd)>();
        double unmeasured = 0.0;
        for (int f = 0; f < faces; f++)
            for (int k = 0; k < 3; k++)
            {
                int a = welded[ts[(3 * f) + k]], b = welded[ts[(3 * f) + ((k + 1) % 3)]];
                if (a == b) continue;

                long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
                if (!firstOn.TryGetValue(key, out int g))
                {
                    firstOn[key] = f;
                    continue;
                }

                bool cutHere = kind[f] == Cut, cutThere = kind[g] == Cut;
                if (cutHere == cutThere) continue;

                int cutFace = cutHere ? f : g, wallFace = cutHere ? g : f;
                if (kind[wallFace] != Outer) continue;

                double length = vs[a].DistanceTo(vs[b]);
                if (length < 1e-9) continue;

                var mid = (vs[a] + vs[b]) / 2.0;
                var lie = normal[cutFace] * area[cutFace];
                mating.Near(mid, ExitReachMm, near);
                foreach (int other in near)
                    if (other != cutFace) lie += normal[other] * area[other];

                if (area[wallFace] < 1e-9 || lie.Length < 1e-9)
                {
                    unmeasured += length;
                    continue;
                }

                // The two faces' outward normals turn through what is left of a half turn. Past a
                // quarter turn that can only be a ridge; under it, which side of the outer face the
                // mating face lies says whether it is a ridge or a valley.
                var wall = normal[wallFace];
                double turn = Math.Acos(Math.Clamp(lie.Normalize().Dot(wall), -1.0, 1.0)) * 180.0 / Math.PI;
                bool ridge = turn > 90.0 || (centre[cutFace] - mid).Dot(wall) < 0.0;
                pieces.Add((a, b, length, ridge ? 180.0 - turn : 180.0 + turn, Math.Abs(wall.Z) > 0.7));
            }

        double flush = pieces.Where(p => p.Deg >= FlushDeg).Sum(p => p.LengthMm);
        pieces.RemoveAll(p => p.Deg >= FlushDeg);
        double total = pieces.Sum(p => p.LengthMm);
        // Pieces under an angle that share a corner are one stretch; the longest, and the piece of it
        // nearest the middle of all of it.
        (int Count, double LongestMm, Vector3? At) Stretches(double under)
        {
            var sharp = pieces.Where(p => p.Deg < under).ToList();
            var stretch = Enumerable.Range(0, sharp.Count).ToArray();
            int Root(int e)
            {
                while (stretch[e] != e) e = stretch[e] = stretch[stretch[e]];
                return e;
            }

            var atCorner = new Dictionary<int, int>();
            for (int e = 0; e < sharp.Count; e++)
                foreach (int corner in new[] { sharp[e].A, sharp[e].B })
                {
                    if (atCorner.TryGetValue(corner, out int other)) stretch[Root(e)] = Root(other);
                    else atCorner[corner] = e;
                }

            var stretches = Enumerable.Range(0, sharp.Count).GroupBy(Root)
                .Select(members => (Mm: members.Sum(e => sharp[e].LengthMm), Members: members.ToList()))
                .Where(run => run.Mm >= SharpStretchLeastMm)
                .OrderByDescending(run => run.Mm).ToList();
            if (stretches.Count == 0) return (0, 0.0, null);

            Vector3 Mid(int e) => (vs[sharp[e].A] + vs[sharp[e].B]) / 2.0;
            var members = stretches[0].Members;
            var middle = Vector3.Zero;
            foreach (int e in members) middle += Mid(e) * (sharp[e].LengthMm / stretches[0].Mm);
            return (stretches.Count, stretches[0].Mm, Mid(members.MinBy(e => Mid(e).DistanceSquared(middle))));
        }

        var under45 = Stretches(SharpEdgeDeg);
        var under60 = Stretches(KeenEdgeDeg);

        // The smallest angle a millimetre of the curve is at or under, so one stray piece does not set it.
        var ordered = pieces.OrderBy(p => p.Deg).ToList();
        double? overOneMm = null, median = null;
        double run = 0.0;
        foreach (var piece in ordered)
        {
            run += piece.LengthMm;
            if (overOneMm is null && run >= 1.0) overOneMm = piece.Deg;
            if (median is null && run >= 0.5 * total) median = piece.Deg;
        }

        double Under(double deg, bool? onEnd = null) =>
            pieces.Where(p => p.Deg < deg && (onEnd is null || p.OnEnd == onEnd)).Sum(p => p.LengthMm);

        var card = new Dictionary<string, object?>
        {
            ["lengthMm"] = R1(total + unmeasured),
            ["unmeasuredMm"] = R1(unmeasured),
            ["flushMm"] = R1(flush),
            ["smallestDeg"] = ordered.Count > 0 ? R1(ordered[0].Deg) : null,
            ["smallestOver1MmDeg"] = overOneMm is { } least ? R1(least) : null,
            ["smallestAt"] = ordered.Count > 0 ? Where((vs[ordered[0].A] + vs[ordered[0].B]) / 2.0) : null,
            ["medianDeg"] = median is { } middleDeg ? R1(middleDeg) : null,
            ["under30Mm"] = R1(Under(BladeDeg)),
            ["under30Pct"] = total > 0.0 ? R1(100.0 * Under(BladeDeg) / total) : null,
            ["under45Mm"] = R1(Under(SharpEdgeDeg)),
            ["under45Pct"] = total > 0.0 ? R1(100.0 * Under(SharpEdgeDeg) / total) : null,
            ["under60Mm"] = R1(Under(KeenEdgeDeg)),
            ["under60Pct"] = total > 0.0 ? R1(100.0 * Under(KeenEdgeDeg) / total) : null,
            ["under45OnSideWallMm"] = R1(Under(SharpEdgeDeg, false)),
            ["under45OnTopOrBaseMm"] = R1(Under(SharpEdgeDeg, true)),
            ["stretchesUnder45"] = under45.Count,
            ["longestUnder45Mm"] = R1(under45.LongestMm),
            ["longestUnder45At"] = under45.At is { } at ? Where(at) : null,
            ["stretchesUnder60"] = under60.Count,
            ["longestUnder60Mm"] = R1(under60.LongestMm),
            ["longestUnder60At"] = under60.At is { } there ? Where(there) : null,

            // Length of the curve by the angle of the edge, in steps of 15° up to 180°.
            ["lengthByAngleMm"] = Enumerable.Range(0, 12)
                .Select(band => R1(pieces.Where(p => Math.Min(11, (int)(p.Deg / 15.0)) == band).Sum(p => p.LengthMm))).ToArray(),
        };

        return (card, pieces.Where(p => p.Deg < KeenEdgeDeg).Select(p => new SharpEdge(vs[p.A], vs[p.B], p.Deg)).ToList());
    }

    /// <summary>The line under a picture: the sharpest the exit curve gets and how much of it is sharp.</summary>
    private static string ExitNote(Dictionary<string, object?>? card)
    {
        if (card is null || card["smallestOver1MmDeg"] is not double least) return "exit curve not found";

        return FormattableString.Invariant(
            $"knife edge: sharpest {least:0}°, under 60° along {Get(card, "under60Mm"):0} mm ({Get(card, "under60Pct"):0}% of the exit curve), under 45° {Get(card, "under45Mm"):0} mm, under 30° {Get(card, "under30Mm"):0} mm");
    }

    /// <summary>
    /// The way to look at a half to see its sharp edges across their thickness: along them. Where the
    /// mating face runs out through the top, the base or a wall it lies against at a slant, the edge
    /// runs square to both the pull and the way the mould was carried up, and is looked at along the
    /// split; where the face curls into a wall the edge runs up the wall and is looked at from above.
    /// </summary>
    private static (string Name, Vector3 Look, Vector3 Up) EdgeOnView(IReadOnlyList<SharpEdge> sharp, Vector3 axis)
    {
        var views = StandingViews(axis);
        var side = Vector3.UnitZ.Cross(axis);
        side = side.Length < 1e-6 ? Vector3.UnitX : side.Normalize();

        double alongSide = 0.0, alongUp = 0.0;
        foreach (var edge in sharp)
        {
            var run = edge.B - edge.A;
            alongSide += Math.Abs(run.Dot(side));
            alongUp += Math.Abs(run.Z);
        }

        return alongUp > alongSide ? ("from above", views[2].Look, views[2].Up) : ("edge on, along the split", views[1].Look, views[1].Up);
    }

    /// <summary>
    /// Draws the pieces of the exit curve under 60° over a picture, edged in black so they stand off
    /// any colour: orange from 45° to 60°, yellow under 45°, yellow and thick under 30°.
    /// </summary>
    private static void MarkSharp(Raster raster, Camera camera, IReadOnlyList<SharpEdge> sharp, Func<Vector3, Vector3>? moved = null)
    {
        Vector3 At(Vector3 p) => moved is null ? p : moved(p);

        // Every edging first, so no piece's edging is laid over its neighbour's colour; then the
        // blunter pieces, so the sharper are on top where they meet.
        foreach (var edge in sharp)
            MeshRasterizer.DrawPolyline(raster, camera, [At(edge.A), At(edge.B)], false, MarkSharpEdging,
                Options with { LineWidthPx = edge.Deg < BladeDeg ? 7.0 : 4.4, OccludedAlpha = 0.0 });
        foreach (var edge in sharp.OrderByDescending(e => e.Deg))
            MeshRasterizer.DrawPolyline(raster, camera, [At(edge.A), At(edge.B)], false, edge.Deg < SharpEdgeDeg ? MarkSharpColour : MarkKeenColour,
                Options with { LineWidthPx = edge.Deg < BladeDeg ? 4.6 : 2.0, OccludedAlpha = 0.35 });
    }

    private static readonly Rgb MarkKeenColour = new(255, 140, 0);
    private static readonly Rgb MarkSharpColour = new(255, 236, 0);
    private static readonly Rgb MarkSharpEdging = new(0, 0, 0);
}
