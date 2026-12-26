using System.Collections.Immutable;
using System.Diagnostics;
using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Tests.Diagnostics;
using Xunit;
using Direction = GeometryEngine.Core.Geometry.Primitives.Direction;
using ISpatialIndex = GeometryEngine.Core.Geometry.ISpatialIndex;

namespace Fabolus.Core.Tests.Diagnostics;

/// <summary>
/// The part of the scorecard that asks whether a split is any good, where the gates only ask whether it
/// is legal: two pieces, nothing folded, nothing fouling. A mould can pass every gate and still be one
/// nobody would print, because its parting line zigzags, its mating face is rippled or torn, or a half
/// ends in a flap a millimetre thick. None of that was measured, so none of it could fail.
///
/// <para>
/// Everything here is measured on what a user is handed: the two finished halves, and the line as
/// traced. Each face of a half is sorted by where it lies: on the body's skin (the cavity), on the rest
/// of the mould's own surface (the outer wall), or on neither, which is the face the cut made (the
/// mating face). The measures are then asked of those.
/// </para>
///
/// <para>
/// Only the two parting meshes the app would really use are measured, the loft and the height field.
/// What each number means is written out in the scorecard itself, in the preamble of its Quality
/// section, by <see cref="PartingScorecardReport"/>.
/// </para>
/// </summary>
public partial class PartingScorecard
{
    /// <summary>The parting meshes the quality measures and the halves sheets are made for.</summary>
    private static readonly string[] QualitySweeps = ["MouldLoft", "HeightField"];

    // -------------------------------------------------------------------- the line

    /// <summary>The spacing a line is resampled at before anything is asked of it, mm of arc length.</summary>
    private const double LineStepMm = 0.5;

    /// <summary>
    /// The low-pass a line is compared with: a Gaussian over arc length of this standard deviation, so
    /// two of them either way span 10 mm. A wobble shorter than about 15 mm from crest to crest is
    /// mostly taken out by it and so counted; a bend longer than about 40 mm mostly survives and is not.
    /// </summary>
    private const double LineSmoothSigmaMm = 2.5;

    /// <summary>The length of the two chords a turn is measured between, either side of a point.</summary>
    private const double TurnChordMm = 2.0;

    /// <summary>A turn sharper than this between those chords is counted as a sharp turn.</summary>
    private const double SharpTurnDeg = 20.0;

    /// <summary>The window a turn has to be undone within to count as zigzag.</summary>
    private const double ZigzagWindowMm = 10.0;

    /// <summary>A stretch of the cavity edge shorter than this is a fragment, counted but not scored.</summary>
    private const double FragmentMm = 10.0;

    // -------------------------------------------------------------------- the halves

    /// <summary>How near the mould's own surface a face of a half has to lie to be part of it.</summary>
    private const double OnMouldMm = UnchangedMm;

    /// <summary>
    /// How near the body all three corners of a face of the uncut mould have to lie for it to be cavity.
    /// A millimetre, not a hair: the cavity as moulded is not the body the line was traced on but a
    /// remeshed copy of it. On larynx_small a third of the cavity's area lies within 0.05 mm of the body,
    /// nine tenths within 0.2 mm and all of it within 0.5 mm, and nothing else of the mould comes within
    /// 2 mm, so anything from 0.5 to 2 sorts the faces the same way.
    /// </summary>
    private const double OnBodyMm = 1.0;

    /// <summary>The area one sample stands for on the mating face, and on the rest of a half.</summary>
    private const double CutSampleMm2 = 0.25;
    private const double SkinSampleMm2 = 1.0;

    private const double ThinMm = 1.0;
    private const double ThinnishMm = 2.0;

    /// <summary>
    /// Two faces count as the two sides of a thin part when they face away from each other within
    /// sixty degrees of back to back. Without this every square edge would be thin: a probe sent in
    /// beside a corner comes out of the other face of it a hair later, and that is a corner, not a wall.
    /// </summary>
    private const double BackToBackCos = -0.5;

    /// <summary>Thin samples nearer than this are one patch.</summary>
    private const double PatchLinkMm = 1.5;

    /// <summary>A patch smaller than this is not worth naming.</summary>
    private const double PatchLeastMm2 = 2.0;

    /// <summary>
    /// The scale the mating face is smoothed over to find its roughness: a quadric fitted to the face
    /// round each sample, weighted by a Gaussian of this standard deviation and reaching two and a half
    /// of them. A quadric follows a face that bends evenly, so honest curvature is not counted; a ripple
    /// or a step narrower than about 6 mm cannot be followed, and is.
    /// </summary>
    private const double RoughSigmaMm = 1.5;
    private const double RoughReachMm = 3.75;

    /// <summary>How far from the mating face a point of the traced line may lie and still have a land.</summary>
    private const double OnFaceMm = 3.0;

    private const byte Outer = 0, Cavity = 1, Cut = 2, Channel = 3;

    /// <summary>
    /// How near the mould's shell a face of the uncut mould has to lie, facing the way the shell does
    /// there, to be outer wall rather than the wall of a pouring or vent channel. The shell is the mould
    /// before the body and the channels were taken out of it, built again from the fixture's mould
    /// definition; a saved mould's own outer wall lies within about half a millimetre of it.
    /// </summary>
    private const double OffShellMm = 1.0;

    /// <summary>The shell of the mould being scored, when it could be built: what tells a channel from the outer wall.</summary>
    private IMesh? _shell;

    /// <summary>How far round a place the mating face is fitted flat to find which way it faces there, for the bend.</summary>
    private const double BendFitMm = 5.0;

    /// <summary>Which faces of the uncut mould are cavity, settled once a body and read by every half.</summary>
    private byte[]? _mouldKind;

    /// <summary>The mould's two flat ends, the planes of its least and greatest z: what a half is stood on.</summary>
    private (double Min, double Max) _mouldEnds;

    /// <summary>+1 where the uncut mould is wound so its faces' normals point out of it, −1 where they point in.</summary>
    private double _mouldOutward = 1.0;

    // ==================================================================== line noise

    /// <summary>How noisy one line is. Lengths in mm, turning in degrees over the whole line.</summary>
    private sealed record Noise(
        double LengthMm, double RmsMm, double P95Mm, double MaxMm, Vector3 MaxAt,
        int SharpTurns, double ZigzagDeg, double TurningDeg)
    {
        public static Noise None { get; } = new(0.0, 0.0, 0.0, 0.0, Vector3.Zero, 0, 0.0, 0.0);

        public double SharpPer100Mm => LengthMm > 0.0 ? 100.0 * SharpTurns / LengthMm : 0.0;

        public double ZigzagPer100Mm => LengthMm > 0.0 ? 100.0 * ZigzagDeg / LengthMm : 0.0;

        public double TurningPer100Mm => LengthMm > 0.0 ? 100.0 * TurningDeg / LengthMm : 0.0;
    }

    /// <summary>
    /// Three things about a line, each separating wobble from shape in its own way.
    ///
    /// <para>
    /// <b>Wobble</b>: how far the line lies from itself low-passed (see <see cref="LineSmoothSigmaMm"/>),
    /// measured to the smoothed curve rather than to the matching point of it so that sliding along the
    /// curve costs nothing. A long honest bend moves with its low-pass and scores nearly nothing. A sharp
    /// honest corner does not, and scores about a millimetre at its tip, so the RMS is the figure to
    /// judge on and the maximum is where to look.
    /// </para>
    ///
    /// <para>
    /// <b>Sharp turns</b>: the places the line turns more than <see cref="SharpTurnDeg"/> between a chord
    /// of <see cref="TurnChordMm"/> arriving and one leaving, each counted once however many samples it
    /// spreads over.
    /// </para>
    ///
    /// <para>
    /// <b>Zigzag</b>: turning that is undone again within <see cref="ZigzagWindowMm"/>. Over every window
    /// of that length the turns are added up twice, once as angles and once as rotations about their
    /// own axes; a line turning one way throughout gives the same answer both times, and one turning
    /// left then right gives less the second time. The difference is the zigzag. A circle and a single
    /// sharp corner both score nothing, which neither of the other two can say.
    /// </para>
    /// </summary>
    private static Noise NoiseOf(IReadOnlyList<Vector3> points, bool closed)
    {
        var x = Resample(points, closed, LineStepMm, out double length, out double step);
        int m = x.Length;
        if (m < 12) return Noise.None with { LengthMm = length };

        var smooth = LowPass(x, closed, LineSmoothSigmaMm / step);
        int reach = (int)Math.Ceiling(3.0 * LineSmoothSigmaMm / step);

        var deviation = new double[m];
        for (int i = 0; i < m; i++)
        {
            double best = double.MaxValue;
            for (int o = -reach; o < reach; o++)
            {
                int a = i + o, b = a + 1;
                if (closed) { a = Mod(a, m); b = Mod(b, m); }
                else if (a < 0 || b >= m) continue;

                best = Math.Min(best, SegmentDistance(x[i], smooth[a], smooth[b]));
            }

            deviation[i] = best == double.MaxValue ? 0.0 : best;
        }

        int worst = 0;
        double squares = 0.0;
        for (int i = 0; i < m; i++)
        {
            squares += deviation[i] * deviation[i];
            if (deviation[i] > deviation[worst]) worst = i;
        }

        var sorted = (double[])deviation.Clone();
        Array.Sort(sorted);

        // The turn at each sample, as an angle and as a rotation about the axis it turns round.
        int k = Math.Max(1, (int)Math.Round(TurnChordMm / step));
        var turn = new Vector3[m];
        var degrees = new double[m];
        for (int i = 0; i < m; i++)
        {
            if (!closed && (i < k || i >= m - k)) continue;

            var a = x[i] - x[Mod(i - k, m)];
            var b = x[Mod(i + k, m)] - x[i];
            if (a.Length < 1e-9 || b.Length < 1e-9) continue;

            degrees[i] = Angle(a, b);
            var about = a.Cross(b);
            if (about.Length > 1e-12) turn[i] = about.Normalize() * degrees[i];
        }

        int sharp = 0;
        for (int i = 0; i < m; i++)
        {
            if (degrees[i] <= SharpTurnDeg) continue;

            bool peak = true;
            for (int o = -k; o <= k && peak; o++)
            {
                if (o == 0) continue;
                int j = i + o;
                if (closed) j = Mod(j, m);
                else if (j < 0 || j >= m) continue;

                if (degrees[j] > degrees[i] || (degrees[j] == degrees[i] && o < 0)) peak = false;
            }

            if (peak) sharp++;
        }

        // A turn measured between two chords is spread over a chord's length of samples, so the sum of
        // the angles over a chord's worth of samples is one turn.
        int half = Math.Max(1, (int)Math.Round(0.5 * ZigzagWindowMm / step));
        double zigzag = 0.0, turning = 0.0;
        for (int i = 0; i < m; i++)
        {
            turning += degrees[i];

            double sum = 0.0;
            var net = Vector3.Zero;
            int count = 0;
            for (int o = -half; o <= half; o++)
            {
                int j = i + o;
                if (closed) j = Mod(j, m);
                else if (j < 0 || j >= m) continue;

                sum += degrees[j];
                net += turn[j];
                count++;
            }

            if (count > 0) zigzag += (sum - net.Length) / count;
        }

        return new Noise(
            length, Math.Sqrt(squares / m), sorted[Math.Min(m - 1, (int)(0.95 * m))], deviation[worst], x[worst],
            sharp, zigzag / k, turning / k);
    }

    /// <summary>Several lines as one, each counted by its length.</summary>
    private static Noise Together(IReadOnlyList<Noise> parts)
    {
        double length = parts.Sum(p => p.LengthMm);
        if (length <= 0.0) return Noise.None;

        var worst = parts.OrderByDescending(p => p.MaxMm).First();
        return new Noise(
            length,
            Math.Sqrt(parts.Sum(p => p.RmsMm * p.RmsMm * p.LengthMm) / length),
            parts.Sum(p => p.P95Mm * p.LengthMm) / length,
            worst.MaxMm, worst.MaxAt,
            parts.Sum(p => p.SharpTurns), parts.Sum(p => p.ZigzagDeg), parts.Sum(p => p.TurningDeg));
    }

    private static Dictionary<string, object?> NoiseCard(Noise noise) => new()
    {
        ["lengthMm"] = R1(noise.LengthMm),
        ["wobbleRmsMm"] = R(noise.RmsMm),
        ["wobbleP95Mm"] = R(noise.P95Mm),
        ["wobbleMaxMm"] = R(noise.MaxMm),
        ["wobbleMaxAt"] = Where(noise.MaxAt),
        ["sharpTurns"] = noise.SharpTurns,
        ["sharpTurnsPer100Mm"] = R(noise.SharpPer100Mm),
        ["zigzagDegPer100Mm"] = R1(noise.ZigzagPer100Mm),
        ["turningDegPer100Mm"] = R1(noise.TurningPer100Mm),
    };

    /// <summary>
    /// How much the line's climb changes along it, in degrees per 10 mm: the bending a surface through
    /// the line is forced into along the axis. Turning within the parting plane forces none, so it is
    /// left out. Taken on the low-passed line, so the wobble is not counted as bending.
    /// </summary>
    private static (double BendDegPer10Mm, double LengthMm) ClimbChange(IReadOnlyList<Vector3> loop, Vector3 axis)
    {
        var x = Resample(loop, true, LineStepMm, out double length, out double step);
        int m = x.Length;
        if (m < 12) return (0.0, length);

        var smooth = LowPass(x, true, LineSmoothSigmaMm / step);
        int k = Math.Max(1, (int)Math.Round(TurnChordMm / step));

        var climb = new double[m];
        for (int i = 0; i < m; i++)
        {
            var along = smooth[Mod(i + k, m)] - smooth[Mod(i - k, m)];
            climb[i] = along.Length < 1e-9 ? 0.0 : Math.Asin(Math.Clamp(along.Normalize().Dot(axis), -1.0, 1.0)) * 180.0 / Math.PI;
        }

        double total = 0.0;
        for (int i = 0; i < m; i++) total += Math.Abs(climb[Mod(i + k, m)] - climb[Mod(i - k, m)]);

        // Each difference is taken across two chords, and every sample carries one.
        return (10.0 * (total / (2.0 * k)) / length, length);
    }

    private static Vector3[] Resample(
        IReadOnlyList<Vector3> points, bool closed, double spacing, out double length, out double step)
    {
        int n = points.Count;
        int segments = closed ? n : n - 1;
        step = spacing;
        length = 0.0;
        if (segments < 1) return [];

        var cumulative = new double[segments + 1];
        for (int i = 0; i < segments; i++)
            cumulative[i + 1] = cumulative[i] + points[i].DistanceTo(points[(i + 1) % n]);

        length = cumulative[segments];
        if (length < 1e-9) return [];

        int count = closed ? Math.Max(1, (int)Math.Round(length / spacing)) : (int)Math.Floor(length / spacing) + 1;
        if (closed) step = length / count;

        var result = new Vector3[count];
        int segment = 0;
        for (int i = 0; i < count; i++)
        {
            double s = i * step;
            while (segment < segments - 1 && cumulative[segment + 1] < s) segment++;

            double span = cumulative[segment + 1] - cumulative[segment];
            double t = span < 1e-12 ? 0.0 : Math.Clamp((s - cumulative[segment]) / span, 0.0, 1.0);
            result[i] = points[segment].LerpTo(points[(segment + 1) % n], t);
        }

        return result;
    }

    private static Vector3[] LowPass(Vector3[] x, bool closed, double sigmaSamples)
    {
        int m = x.Length, reach = (int)Math.Ceiling(3.0 * sigmaSamples);
        var weights = new double[reach + 1];
        for (int o = 0; o <= reach; o++) weights[o] = Math.Exp(-0.5 * o * o / (sigmaSamples * sigmaSamples));

        var result = new Vector3[m];
        for (int i = 0; i < m; i++)
        {
            var sum = Vector3.Zero;
            double total = 0.0;
            for (int o = -reach; o <= reach; o++)
            {
                int j = i + o;
                double w = weights[Math.Abs(o)];
                if (closed) j = Mod(j, m);
                else if (j < 0 || j >= m)
                {
                    // Past an open end the line is carried on as itself turned about its end point.
                    // Left out instead, the average at the end would be of what lies to one side only,
                    // and the end would stand 2 mm off its own smoothing however straight the line.
                    int end = j < 0 ? 0 : m - 1, mirrored = (2 * end) - j;
                    if (mirrored < 0 || mirrored >= m) continue;

                    sum += ((x[end] * 2.0) - x[mirrored]) * w;
                    total += w;
                    continue;
                }

                sum += x[j] * w;
                total += w;
            }

            result[i] = sum / total;
        }

        return result;
    }

    private static int Mod(int i, int m) => ((i % m) + m) % m;

    private static double[] Where(Vector3 at) => [R1(at.X), R1(at.Y), R1(at.Z)];

    // ==================================================================== a half, face by face

    /// <summary>
    /// One half of a cut mould (or the uncut mould), with each face sorted into cavity, outer wall or
    /// mating face, and a spread of sample points over it that the measures are taken at.
    /// </summary>
    private sealed class Half : IDisposable
    {
        public required string Name { get; init; }
        public required IMesh Mesh { get; init; }
        public required ISpatialIndex Index { get; init; }
        public required double[] Area { get; init; }

        /// <summary>Outward, whichever way the mesh is wound.</summary>
        public required Vector3[] Normal { get; init; }

        public required byte[] Kind { get; init; }

        // One entry a sample.
        public required Vector3[] Point { get; init; }
        public required int[] FaceOf { get; init; }

        /// <summary>The area of the half each sample stands for.</summary>
        public required double[] Share { get; init; }

        /// <summary>Straight in from the sample to the next face of the same half.</summary>
        public double[] Thickness { get; set; } = [];

        /// <summary>Whether that face is the other side of a wall rather than the other face of a corner.</summary>
        public bool[] BackToBack { get; set; } = [];

        /// <summary>Whether either end of the probe is on the mating face, so the cut made this thickness.</summary>
        public bool[] BySplit { get; set; } = [];

        /// <summary>What kind of face the probe comes out through.</summary>
        public byte[] Behind { get; set; } = [];

        /// <summary>How far the sample stands off the smoothed mating face, along its normal. NaN off that face.</summary>
        public double[] Rough { get; set; } = [];

        /// <summary>The larger of the smoothed face's two curvatures at the sample, 1/mm.</summary>
        public double[] Bend { get; set; } = [];

        /// <summary>The smoothed face's normal against the axis at the sample.</summary>
        public double[] Lean { get; set; } = [];

        public double TotalArea => Area.Sum();

        public double AreaOf(byte kind)
        {
            double total = 0.0;
            for (int f = 0; f < Area.Length; f++)
                if (Kind[f] == kind) total += Area[f];
            return total;
        }

        public bool Thin(int sample, double under) => Thickness[sample] < under && BackToBack[sample];

        // What the pictures are pointed at.
        public Vector3? Thinnest { get; set; }
        public Dictionary<string, object?>? Section { get; set; }
        public Dictionary<string, object?>? Stand { get; set; }
        public Dictionary<string, object?>? Exit { get; set; }

        /// <summary>The pieces of the exit curve where this half ends in an edge under 45°.</summary>
        public List<SharpEdge> Sharp { get; set; } = [];
        public (double AreaMm2, double MedianMm, Vector3 At)? WorstPatch { get; set; }
        public (double LocalRmsMm, Vector3 At)? Roughest { get; set; }
        public (double Mm, Vector3 At, string What)? WorstEdge { get; set; }

        /// <summary>Every hole through this half's mating face, as its rim: for the picture.</summary>
        public List<(Vector3 At, double PerimeterMm)> Holes { get; } = [];
        public List<(List<Vector3> Points, bool Closed)> CavityEdge { get; set; } = [];
        public string Note { get; set; } = "";
        public string EdgeNote { get; set; } = "";

        /// <summary>Where the half is thinnest along the pull, for the picture.</summary>
        public ThinEndMark? ThinEnd { get; set; }

        public void Dispose() => Index.Dispose();
    }

    /// <summary>
    /// Sorts the faces of <paramref name="mesh"/> and spreads samples over them. With no mould index
    /// the mesh is the uncut mould itself and has no mating face.
    ///
    /// <para>
    /// The cavity is settled on the uncut mould and carried to the halves from there. The mould's
    /// cavity has the body's vertices but not always its triangles, so a face of it can lie a few tenths
    /// of a millimetre off the body between its corners; on the uncut mould the corners say which faces
    /// are cavity, but a cut clips those faces and the new corners are no longer on the body. So a face
    /// of a half that lies on the mould's surface takes the kind of the mould face it lies on.
    /// </para>
    /// </summary>
    private Half Survey(string name, IMesh mesh, ISpatialIndex bodyIndex, ISpatialIndex? mouldIndex, byte[]? mouldKind = null)
    {
        var vs = mesh.Vertices;
        var ts = mesh.Triangles;
        int faces = ts.Length / 3;

        double sixVolumes = 0.0;
        for (int f = 0; f < faces; f++)
            sixVolumes += vs[ts[3 * f]].Dot(vs[ts[(3 * f) + 1]].Cross(vs[ts[(3 * f) + 2]]));
        double outward = sixVolumes >= 0.0 ? 1.0 : -1.0;

        var area = new double[faces];
        var normal = new Vector3[faces];
        var centres = ImmutableArray.CreateBuilder<Vector3>(faces);
        for (int f = 0; f < faces; f++)
        {
            Vector3 a = vs[ts[3 * f]], b = vs[ts[(3 * f) + 1]], c = vs[ts[(3 * f) + 2]];
            centres.Add((a + b + c) / 3.0);

            var cross = (b - a).Cross(c - a);
            double length = cross.Length;
            if (length < 1e-12) continue;

            area[f] = 0.5 * length;
            normal[f] = cross * (outward / length);
        }

        var all = centres.MoveToImmutable();
        var kind = new byte[faces];
        if (mouldIndex is null || mouldKind is null)
        {
            // Outer wall is what lies on the shell and faces the way the shell does there. Facing
            // matters: with a wall of 2 mm a channel beside the cavity comes within a millimetre of the
            // outside, but the side of it nearest the outside faces inward, away from it.
            var toBody = bodyIndex.SignedDistances(vs);
            var shellIndex = _shell is null ? null : _engine.Spatial.IndexFor(_shell).Value;
            double shellOutward = 1.0;
            if (_shell is not null)
            {
                double six = 0.0;
                var sv = _shell.Vertices;
                var st = _shell.Triangles;
                for (int t = 0; t + 2 < st.Length; t += 3) six += sv[st[t]].Dot(sv[st[t + 1]].Cross(sv[st[t + 2]]));
                shellOutward = six >= 0.0 ? 1.0 : -1.0;
            }

            Parallel.For(0, faces, f =>
            {
                int a = ts[3 * f], b = ts[(3 * f) + 1], c = ts[(3 * f) + 2];
                if (Math.Abs(toBody[a]) <= OnBodyMm && Math.Abs(toBody[b]) <= OnBodyMm && Math.Abs(toBody[c]) <= OnBodyMm)
                {
                    kind[f] = Cavity;
                    return;
                }

                if (shellIndex is null) return;     // no shell to ask: everything else is outer wall

                var on = shellIndex.ClosestPoint(all[f]);
                bool outer = on.HasValue && on.Value.Distance <= OffShellMm && (on.Value.Normal * shellOutward).Dot(normal[f]) > 0.5;
                kind[f] = outer ? Outer : Channel;
            });
        }
        else
        {
            var toMould = mouldIndex.SignedDistances(all);
            double mouldOutward = _mouldOutward;
            Parallel.For(0, faces, f =>
            {
                if (Math.Abs(toMould[f]) > OnMouldMm)
                {
                    kind[f] = Cut;
                    return;
                }

                var on = mouldIndex.ClosestPoint(all[f]);

                // Where the mating face runs out of the mould at a shallow angle the half ends in a
                // feather, and the back of the feather comes within a hundredth of the mould's own
                // face. It faces the other way, which is how it is told from that face.
                if (on.HasValue && (on.Value.Normal * mouldOutward).Dot(normal[f]) < 0.0)
                {
                    kind[f] = Cut;
                    return;
                }

                kind[f] = on.HasValue && on.Value.Triangle >= 0 && on.Value.Triangle < mouldKind.Length
                    ? mouldKind[on.Value.Triangle]
                    : Outer;
            });
        }

        // Samples on a square grid laid in each face's own plane, so a long thin face is covered along
        // its length as closely as across it.
        var points = new List<Vector3>(faces * 2);
        var faceOf = new List<int>(faces * 2);
        var share = new List<double>(faces * 2);
        for (int f = 0; f < faces; f++)
        {
            if (area[f] < 1e-9) continue;

            Vector3 a = vs[ts[3 * f]], b = vs[ts[(3 * f) + 1]], c = vs[ts[(3 * f) + 2]];
            double pitch = Math.Sqrt(kind[f] == Cut ? CutSampleMm2 : SkinSampleMm2);

            // Along the longest edge and square to it.
            Vector3 ab = b - a, bc = c - b, ca = a - c;
            Vector3 origin, alongEdge;
            if (ab.LengthSquared >= bc.LengthSquared && ab.LengthSquared >= ca.LengthSquared) { origin = a; alongEdge = ab; }
            else if (bc.LengthSquared >= ca.LengthSquared) { origin = b; alongEdge = bc; }
            else { origin = c; alongEdge = ca; }

            var e1 = alongEdge.Normalize();
            var e2 = normal[f].Cross(e1);

            double[] px = [(a - origin).Dot(e1), (b - origin).Dot(e1), (c - origin).Dot(e1)];
            double[] py = [(a - origin).Dot(e2), (b - origin).Dot(e2), (c - origin).Dot(e2)];
            double minX = px.Min(), maxX = px.Max(), minY = py.Min(), maxY = py.Max();
            double det = ((px[1] - px[0]) * (py[2] - py[0])) - ((px[2] - px[0]) * (py[1] - py[0]));

            int first = points.Count;
            if (Math.Abs(det) > 1e-12)
                for (double y = minY + (0.5 * pitch); y < maxY; y += pitch)
                    for (double x = minX + (0.5 * pitch); x < maxX; x += pitch)
                    {
                        double s = (((x - px[0]) * (py[2] - py[0])) - ((px[2] - px[0]) * (y - py[0]))) / det;
                        double t = (((px[1] - px[0]) * (y - py[0])) - ((x - px[0]) * (py[1] - py[0]))) / det;
                        if (s < 0.0 || t < 0.0 || s + t > 1.0) continue;

                        points.Add(a + ((b - a) * s) + ((c - a) * t));
                        faceOf.Add(f);
                    }

            if (points.Count == first)
            {
                points.Add((a + b + c) / 3.0);
                faceOf.Add(f);
            }

            double each = area[f] / (points.Count - first);
            for (int i = first; i < points.Count; i++) share.Add(each);
        }

        return new Half
        {
            Name = name,
            Mesh = mesh,
            Index = _engine.Spatial.BuildIndex(mesh).Value,
            Area = area,
            Normal = normal,
            Kind = kind,
            Point = [.. points],
            FaceOf = [.. faceOf],
            Share = [.. share],
        };
    }

    // ==================================================================== thin parts

    /// <summary>
    /// Sends a probe straight in from every sample and notes where it comes out of the same half, which
    /// face it comes out through, and whether the cut made either end.
    /// </summary>
    private static void MeasureThickness(Half half)
    {
        const double inset = 1e-4;
        int n = half.Point.Length;
        var thickness = new double[n];
        var backToBack = new bool[n];
        var bySplit = new bool[n];
        var behind = new byte[n];

        Parallel.For(0, n, i =>
        {
            int f = half.FaceOf[i];
            var inward = -half.Normal[f];
            var direction = Direction.From(inward);
            if (!direction.HasValue)
            {
                thickness[i] = double.PositiveInfinity;
                return;
            }

            var hit = half.Index.Raycast(half.Point[i] + (inward * inset), direction.Value);
            if (!hit.HasValue)
            {
                thickness[i] = double.PositiveInfinity;
                return;
            }

            int g = hit.Value.Triangle;
            thickness[i] = hit.Value.Distance + inset;
            backToBack[i] = half.Normal[g].Dot(half.Normal[f]) < BackToBackCos;
            bySplit[i] = half.Kind[f] == Cut || half.Kind[g] == Cut;
            behind[i] = half.Kind[g];
        });

        half.Behind = behind;
        half.Thickness = thickness;
        half.BackToBack = backToBack;
        half.BySplit = bySplit;
    }

    /// <summary>The share of a half's wall, by area, that its thinnest section is the thicker edge of.</summary>
    private const double ThinnestSharePct = 5.0;

    /// <summary>
    /// The half's thinnest section against its own size. A wall is thin or thick for the size of the
    /// piece it is part of, so the figure that says whether a half looks flimsy is a proportion.
    ///
    /// <para>
    /// The thickness is the one the thin parts are measured with: straight in from a point of the
    /// surface to the next face of the same half, where that face is the other side of a wall. The
    /// thinnest section is the thickness that a twentieth of that wall, by area, is thinner than; the
    /// very least is always a feather edge and says nothing of the piece. It is given in millimetres
    /// and as a share of the half's longest side, with the middle of the largest stretch of wall at or
    /// under it, and beside it the thickness half the wall is under.
    /// </para>
    /// </summary>
    private static Dictionary<string, object?> SectionCard(Half half)
    {
        Vector3 min = half.Mesh.Vertices[0], max = half.Mesh.Vertices[0];
        foreach (var p in half.Mesh.Vertices)
        {
            min = min.ComponentMin(p);
            max = max.ComponentMax(p);
        }

        var size = max - min;
        double longest = Math.Max(size.X, Math.Max(size.Y, size.Z));

        var wall = Enumerable.Range(0, half.Point.Length)
            .Where(i => half.BackToBack[i] && double.IsFinite(half.Thickness[i]))
            .OrderBy(i => half.Thickness[i]).ToArray();
        double total = wall.Sum(i => half.Share[i]);
        if (wall.Length == 0 || total <= 0.0)
            return new Dictionary<string, object?> { ["longestSideMm"] = R1(longest), ["thinnestMm"] = null };

        double At(double pct)
        {
            double want = total * pct / 100.0, run = 0.0;
            foreach (int i in wall)
            {
                run += half.Share[i];
                if (run >= want) return half.Thickness[i];
            }

            return half.Thickness[wall[^1]];
        }

        double thinnest = At(ThinnestSharePct), median = At(50.0);

        // Where: the largest stretch of wall at or under that thickness, joined as the thin patches are.
        var members = wall.TakeWhile(i => half.Thickness[i] <= thinnest).ToArray();
        var grid = new PointGrid(half.Point, members, PatchLinkMm);
        var parent = new Dictionary<int, int>(members.Length);
        foreach (int i in members) parent[i] = i;

        int Root(int i)
        {
            while (parent[i] != i) i = parent[i] = parent[parent[i]];
            return i;
        }

        var near = new List<int>();
        foreach (int i in members)
        {
            grid.Near(half.Point[i], PatchLinkMm, near);
            foreach (int j in near)
                if (j != i) parent[Root(j)] = Root(i);
        }

        var largest = members.GroupBy(Root).Select(g => g.ToArray()).OrderByDescending(g => g.Sum(i => half.Share[i])).First();
        double area = largest.Sum(i => half.Share[i]);
        var centre = Vector3.Zero;
        foreach (int i in largest) centre += half.Point[i] * half.Share[i];
        centre /= area;
        int at = largest.OrderBy(i => half.Point[i].DistanceSquared(centre)).First();
        half.Thinnest = half.Point[at];

        return new Dictionary<string, object?>
        {
            ["sizeMm"] = new[] { R1(size.X), R1(size.Y), R1(size.Z) },
            ["longestSideMm"] = R1(longest),
            ["wallAreaMm2"] = R1(total),
            ["thinnestMm"] = R(thinnest),
            ["thinnestPctOfLongestSide"] = R(100.0 * thinnest / longest),
            ["thinnestAt"] = Where(half.Point[at]),
            ["thinnestStretchMm2"] = R1(area),
            ["medianMm"] = R(median),
            ["medianPctOfLongestSide"] = R(100.0 * median / longest),
        };
    }

    /// <summary>
    /// Area thinner than a millimetre and than two, all of it and the part the cut made, and the
    /// largest patch the cut made under a millimetre.
    /// </summary>
    private static Dictionary<string, object?> ThinCard(Half half)
    {
        int n = half.Point.Length;
        double total = half.TotalArea;
        double under1 = 0.0, under1Split = 0.0, under2 = 0.0, under2Split = 0.0;

        // What the cut left thin, by what the mating face is thin against: the cavity (a lip along the
        // parting line), the outer wall (a feather where the mating face runs out of the mould, or a
        // sheet where it runs along under the mould's top or base), a channel, or more mating face (a
        // flap between two sheets of the cut).
        var against1 = new double[4];
        var against2 = new double[4];
        var made = new List<int>();
        for (int i = 0; i < n; i++)
        {
            if (!half.Thin(i, ThinnishMm)) continue;

            int against = half.Kind[half.FaceOf[i]] == Cut ? half.Behind[i] : half.Kind[half.FaceOf[i]];
            under2 += half.Share[i];
            if (half.BySplit[i])
            {
                under2Split += half.Share[i];
                against2[against] += half.Share[i];
            }

            if (!half.Thin(i, ThinMm)) continue;

            under1 += half.Share[i];
            if (!half.BySplit[i]) continue;

            under1Split += half.Share[i];
            against1[against] += half.Share[i];
            made.Add(i);
        }

        // Patches: thin samples the cut made, joined wherever two are within a link of each other.
        var grid = new PointGrid(half.Point, made, PatchLinkMm);
        var parent = new Dictionary<int, int>(made.Count);
        foreach (int i in made) parent[i] = i;

        int Root(int i)
        {
            while (parent[i] != i) i = parent[i] = parent[parent[i]];
            return i;
        }

        var near = new List<int>();
        foreach (int i in made)
        {
            grid.Near(half.Point[i], PatchLinkMm, near);
            foreach (int j in near)
                if (j != i) parent[Root(j)] = Root(i);
        }

        var patches = made.GroupBy(Root)
            .Select(g => (Area: g.Sum(i => half.Share[i]), Members: g.ToArray()))
            .Where(p => p.Area >= PatchLeastMm2)
            .OrderByDescending(p => p.Area)
            .ToList();

        Dictionary<string, object?>? worst = null;
        if (patches.Count > 0)
        {
            var (area, members) = patches[0];
            var centre = Vector3.Zero;
            foreach (int i in members) centre += half.Point[i] * half.Share[i];
            centre /= area;

            int at = members.OrderBy(i => half.Point[i].DistanceSquared(centre)).First();
            double median = Median(members.Select(i => half.Thickness[i]).ToArray());
            half.WorstPatch = (area, median, half.Point[at]);
            worst = new Dictionary<string, object?>
            {
                ["areaMm2"] = R1(area), ["medianMm"] = R(median), ["at"] = Where(half.Point[at]),
            };
        }

        return new Dictionary<string, object?>
        {
            ["under1Mm2"] = R1(under1),
            ["under1Pct"] = R(100.0 * under1 / total),
            ["under1BySplitMm2"] = R1(under1Split),
            ["under1BySplitPct"] = R(100.0 * under1Split / total),
            ["under2Mm2"] = R1(under2),
            ["under2Pct"] = R(100.0 * under2 / total),
            ["under2BySplitMm2"] = R1(under2Split),
            ["under2BySplitPct"] = R(100.0 * under2Split / total),
            ["under1BySplitAgainstCavityMm2"] = R1(against1[Cavity]),
            ["under1BySplitAgainstOuterWallMm2"] = R1(against1[Outer]),
            ["under1BySplitAgainstChannelMm2"] = R1(against1[Channel]),
            ["under1BySplitBetweenMatingFacesMm2"] = R1(against1[Cut]),
            ["under2BySplitAgainstCavityMm2"] = R1(against2[Cavity]),
            ["under2BySplitAgainstOuterWallMm2"] = R1(against2[Outer]),
            ["under2BySplitAgainstChannelMm2"] = R1(against2[Channel]),
            ["under2BySplitBetweenMatingFacesMm2"] = R1(against2[Cut]),
            ["patchesBySplit"] = patches.Count,
            ["worstPatchBySplit"] = worst,
        };
    }

    // ==================================================================== roughness

    /// <summary>
    /// Fits a quadric to the mating face round every sample on it and notes how far the sample stands
    /// off the fit, along the fitted face's normal. See <see cref="RoughSigmaMm"/> for what that
    /// separates. The sample itself is left out of its own fit, so a spike cannot pull the fit to it.
    /// </summary>
    private static void MeasureRoughness(Half half, Vector3 axis)
    {
        int n = half.Point.Length;
        var rough = new double[n];
        var bend = new double[n];
        var lean = new double[n];
        Array.Fill(rough, double.NaN);
        Array.Fill(bend, double.NaN);
        Array.Fill(lean, double.NaN);

        var cut = Enumerable.Range(0, n).Where(i => half.Kind[half.FaceOf[i]] == Cut).ToArray();
        var grid = new PointGrid(half.Point, cut, RoughReachMm);
        double twoSigmaSquared = 2.0 * RoughSigmaMm * RoughSigmaMm;

        // What each term of the fit would come to on a face spread evenly over the reach: the scale a
        // ridge is set against, so a strip too narrow to fix the fit across itself falls back on a
        // plane there instead of blowing up.
        double r2 = RoughReachMm * RoughReachMm;
        double[] scale = [1.0, r2, r2, r2 * r2, r2 * r2, r2 * r2];

        Parallel.For(0, cut.Length,
            () => (Near: new List<int>(256), System: new double[6, 7]),
            (c, _, local) =>
            {
                int i = cut[c];
                var p = half.Point[i];
                var own = half.Normal[half.FaceOf[i]];
                grid.Near(p, RoughReachMm, local.Near);

                var mean = Vector3.Zero;
                int used = 0;
                foreach (int j in local.Near)
                {
                    var other = half.Normal[half.FaceOf[j]];
                    if (other.Dot(own) <= 0.2) continue;

                    mean += other * (half.Share[j] * Math.Exp(-half.Point[j].DistanceSquared(p) / twoSigmaSquared));
                    used++;
                }

                if (used < 12 || mean.Length < 1e-9) return local;

                var normal = mean.Normalize();
                var seed = Math.Abs(normal.X) < 0.8 ? Vector3.UnitX : Vector3.UnitY;
                var e1 = seed.Cross(normal).Normalize();
                var e2 = normal.Cross(e1);

                var system = local.System;
                Array.Clear(system);
                Span<double> basis = stackalloc double[6];
                foreach (int j in local.Near)
                {
                    if (j == i || half.Normal[half.FaceOf[j]].Dot(own) <= 0.2) continue;

                    var d = half.Point[j] - p;
                    double x = d.Dot(e1), y = d.Dot(e2), z = d.Dot(normal);
                    double w = half.Share[j] * Math.Exp(-d.LengthSquared / twoSigmaSquared);
                    basis[0] = 1.0; basis[1] = x; basis[2] = y; basis[3] = x * x; basis[4] = x * y; basis[5] = y * y;
                    for (int r = 0; r < 6; r++)
                    {
                        for (int q = 0; q < 6; q++) system[r, q] += w * basis[r] * basis[q];
                        system[r, 6] += w * basis[r] * z;
                    }
                }

                double weight = system[0, 0];
                if (weight <= 0.0) return local;
                for (int r = 0; r < 6; r++) system[r, r] += 1e-6 * weight * scale[r];

                if (!Solve(system)) return local;

                // The sample is the origin, so the fit's height there is its constant term.
                rough[i] = -system[0, 6];
                double d2 = system[3, 6], e = system[4, 6], f2 = system[5, 6];
                double middle = d2 + f2, spread = Math.Sqrt(((d2 - f2) * (d2 - f2)) + (e * e));
                bend[i] = Math.Max(Math.Abs(middle + spread), Math.Abs(middle - spread));
                lean[i] = normal.Dot(axis);
                return local;
            },
            _ => { });

        half.Rough = rough;
        half.Bend = bend;
        half.Lean = lean;

        // The roughest patch: where the RMS over two millimetres round a sample is greatest.
        var measured = cut.Where(i => !double.IsNaN(rough[i])).ToArray();
        var localRms = new double[measured.Length];
        var patchGrid = new PointGrid(half.Point, measured, 2.0);
        Parallel.For(0, measured.Length, () => new List<int>(64), (c, _, near) =>
        {
            patchGrid.Near(half.Point[measured[c]], 2.0, near);
            if (near.Count < 8) return near;

            double squares = 0.0, weight = 0.0;
            foreach (int j in near)
            {
                squares += half.Share[j] * rough[j] * rough[j];
                weight += half.Share[j];
            }

            localRms[c] = Math.Sqrt(squares / weight);
            return near;
        }, _ => { });

        if (measured.Length > 0)
        {
            int worst = 0;
            for (int c = 1; c < measured.Length; c++)
                if (localRms[c] > localRms[worst]) worst = c;
            half.Roughest = (localRms[worst], half.Point[measured[worst]]);
        }
    }

    /// <summary>Gaussian elimination with partial pivoting on a 6 by 7 system; the answer is left in the last column.</summary>
    private static bool Solve(double[,] system)
    {
        const int size = 6;
        for (int column = 0; column < size; column++)
        {
            int pivot = column;
            for (int row = column + 1; row < size; row++)
                if (Math.Abs(system[row, column]) > Math.Abs(system[pivot, column])) pivot = row;

            if (Math.Abs(system[pivot, column]) < 1e-14) return false;

            if (pivot != column)
                for (int q = 0; q <= size; q++)
                    (system[pivot, q], system[column, q]) = (system[column, q], system[pivot, q]);

            for (int row = column + 1; row < size; row++)
            {
                double factor = system[row, column] / system[column, column];
                if (factor == 0.0) continue;
                for (int q = column; q <= size; q++) system[row, q] -= factor * system[column, q];
            }
        }

        for (int row = size - 1; row >= 0; row--)
        {
            double value = system[row, size];
            for (int q = row + 1; q < size; q++) value -= system[row, q] * system[q, size];
            system[row, size] = value / system[row, row];
        }

        return true;
    }

    private static Dictionary<string, object?> RoughCard(Half half)
    {
        var on = Enumerable.Range(0, half.Point.Length).Where(i => half.Kind[half.FaceOf[i]] == Cut).ToArray();
        var measured = on.Where(i => !double.IsNaN(half.Rough[i])).ToArray();
        double area = on.Sum(i => half.Share[i]), weight = measured.Sum(i => half.Share[i]);
        if (weight <= 0.0) return new Dictionary<string, object?> { ["measured"] = false };

        double Rms(Func<int, double> value) => Math.Sqrt(measured.Sum(i => half.Share[i] * value(i) * value(i)) / weight);

        double P99(Func<int, double> value)
        {
            double seen = 0.0;
            foreach (int i in measured.OrderBy(i => Math.Abs(value(i))))
            {
                seen += half.Share[i];
                if (seen >= 0.99 * weight) return Math.Abs(value(i));
            }

            return 0.0;
        }

        // The same stand-off read along the axis, which is how a height field's own grid would see it.
        double AlongAxis(int i) => half.Rough[i] / Math.Max(0.05, Math.Abs(half.Lean[i]));

        return new Dictionary<string, object?>
        {
            ["measured"] = true,
            ["rmsMm"] = R(Rms(i => half.Rough[i])),
            ["p99Mm"] = R(P99(i => half.Rough[i])),
            ["maxMm"] = R(measured.Max(i => Math.Abs(half.Rough[i]))),
            ["alongAxisRmsMm"] = R(Rms(AlongAxis)),
            ["alongAxisP99Mm"] = R(P99(AlongAxis)),
            ["unmeasuredPct"] = R1(100.0 * (area - weight) / area),
            ["roughestLocalRmsMm"] = half.Roughest is { } worst ? R(worst.LocalRmsMm) : null,
            ["roughestAt"] = half.Roughest is { } where ? Where(where.At) : null,
        };
    }

    // ==================================================================== edges of the mating face

    /// <summary>
    /// The two edges of a half's mating face: where it meets the cavity, joined into lines, and where
    /// it meets the outer wall, kept as loose segments under the patch of mating face each belongs to.
    /// The lip is every piece of the first edge with the angle the half's material makes there, between
    /// its mating face and its cavity: 90° is a square shoulder, a few degrees is a feather.
    /// </summary>
    private sealed record HalfEdges(
        List<(List<Vector3> Points, bool Closed)> Cavity,
        Dictionary<int, List<(Vector3 A, Vector3 B)>> OuterOfPatch,
        Func<int, int> PatchOfFace,
        List<(double LengthMm, double WedgeDeg)> Lip,
        List<(List<(Vector3 A, Vector3 B)> Rim, double PerimeterMm, double ChannelShare)> Holes,
        List<(Vector3 A, Vector3 B)> CavitySegments);

    private static HalfEdges EdgesOf(Half half)
    {
        var vs = half.Mesh.Vertices;
        var ts = half.Mesh.Triangles;
        int faces = ts.Length / 3;

        // Corners are joined by where they are, in case a boolean left a seam of doubled vertices.
        var welded = new int[vs.Length];
        var seen = new Dictionary<(long, long, long), int>(vs.Length);
        for (int i = 0; i < vs.Length; i++)
        {
            var key = ((long)Math.Round(vs[i].X * 1e5), (long)Math.Round(vs[i].Y * 1e5), (long)Math.Round(vs[i].Z * 1e5));
            if (!seen.TryGetValue(key, out int id)) seen[key] = id = i;
            welded[i] = id;
        }

        var patch = Enumerable.Range(0, faces).ToArray();
        int Root(int f)
        {
            while (patch[f] != f) f = patch[f] = patch[patch[f]];
            return f;
        }

        var firstOn = new Dictionary<long, int>(faces * 2);
        var cavity = new List<(int A, int B)>();
        var outer = new List<(int Face, int A, int B)>();
        var away = new List<(int Face, int A, int B, bool Channel)>();    // every edge of the mating face that is not on the cavity
        var lip = new List<(double, double)>();
        Vector3 Centre(int face) => (vs[ts[3 * face]] + vs[ts[(3 * face) + 1]] + vs[ts[(3 * face) + 2]]) / 3.0;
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

                byte here = half.Kind[f], there = half.Kind[g];
                if (here == Cut && there == Cut) patch[Root(f)] = Root(g);
                else if (here == Cut || there == Cut)
                {
                    int cutFace = here == Cut ? f : g;
                    if ((here == Cut ? there : here) == Cavity)
                    {
                        cavity.Add((a, b));

                        // The angle inside the material: the two faces' outward normals turn through
                        // what is left of a half turn, one way if the edge is a ridge and the other
                        // if it is a valley.
                        double length = vs[a].DistanceTo(vs[b]);
                        if (length > 1e-9 && half.Area[f] > 1e-9 && half.Area[g] > 1e-9)
                        {
                            double turn = Math.Acos(Math.Clamp(half.Normal[f].Dot(half.Normal[g]), -1.0, 1.0)) * 180.0 / Math.PI;
                            bool ridge = (Centre(g) - vs[a]).Dot(half.Normal[f]) < 0.0;
                            lip.Add((length, ridge ? 180.0 - turn : 180.0 + turn));
                        }
                    }
                    else
                    {
                        // An edge against a channel is not outer wall: the land does not end at a channel.
                        bool channel = (here == Cut ? there : here) == Channel;
                        if (!channel) outer.Add((cutFace, a, b));
                        away.Add((cutFace, a, b, channel));
                    }
                }
            }

        var outerOfPatch = new Dictionary<int, List<(Vector3, Vector3)>>();
        foreach (var (face, a, b) in outer)
        {
            int root = Root(face);
            if (!outerOfPatch.TryGetValue(root, out var list)) outerOfPatch[root] = list = [];
            list.Add((vs[a], vs[b]));
        }

        return new HalfEdges(Chain(cavity, i => vs[i]), outerOfPatch, Root, lip, HolesOf(away, Root, i => vs[i]),
            cavity.Select(e => (vs[e.A], vs[e.B])).ToList());
    }

    /// <summary>
    /// Holes through the mating face. A patch of mating face has one rim, where it runs out of the mould,
    /// and its edge on the cavity. Any other closed ring of edge where it stops against the outer wall
    /// or a channel is a hole in it: the cut came out through the far side of the half there, or a
    /// channel comes up through the land. The rim is the longest ring a patch has, and may be broken
    /// where the cavity itself reaches the outside; a hole is a ring that closes on itself and is not it.
    /// </summary>
    private static List<(List<(Vector3 A, Vector3 B)> Rim, double PerimeterMm, double ChannelShare)> HolesOf(
        List<(int Face, int A, int B, bool Channel)> away, Func<int, int> patchOf, Func<int, Vector3> at)
    {
        var holes = new List<(List<(Vector3, Vector3)>, double, double)>();
        foreach (var ofPatch in away.GroupBy(e => patchOf(e.Face)))
        {
            var edges = ofPatch.ToList();

            // Rings: edges joined through the corners they share.
            var ring = Enumerable.Range(0, edges.Count).ToArray();
            int Ring(int e)
            {
                while (ring[e] != e) e = ring[e] = ring[ring[e]];
                return e;
            }

            var at1 = new Dictionary<int, int>();
            var degree = new Dictionary<int, int>();
            for (int e = 0; e < edges.Count; e++)
                foreach (int node in new[] { edges[e].A, edges[e].B })
                {
                    degree[node] = degree.GetValueOrDefault(node) + 1;
                    if (at1.TryGetValue(node, out int other)) ring[Ring(e)] = Ring(other);
                    else at1[node] = e;
                }

            var rings = Enumerable.Range(0, edges.Count).GroupBy(Ring)
                .Select(g =>
                {
                    var own = g.Select(e => edges[e]).ToList();
                    double length = own.Sum(e => at(e.A).DistanceTo(at(e.B)));
                    double channel = own.Where(e => e.Channel).Sum(e => at(e.A).DistanceTo(at(e.B)));
                    bool closed = own.All(e => degree[e.A] % 2 == 0 && degree[e.B] % 2 == 0);
                    return (Own: own, Length: length, Channel: channel, Closed: closed);
                })
                .OrderByDescending(r => r.Length)
                .ToList();

            foreach (var r in rings.Skip(1))
                if (r.Closed && r.Length > 1e-6)
                    holes.Add((r.Own.Select(e => (at(e.A), at(e.B))).ToList(), r.Length, r.Channel / r.Length));
        }

        return holes;
    }

    /// <summary>
    /// The holes through one half's mating face. A ring that is mostly channel is a channel coming up
    /// through the land, which the mould was given and no split made; the rest the cut made.
    /// </summary>
    private static Dictionary<string, object?> HolesCard(Half half, HalfEdges edges)
    {
        static double ToSegment(Vector3 p, Vector3 a, Vector3 b)
        {
            var along = b - a;
            double length2 = along.Dot(along);
            double t = length2 < 1e-18 ? 0.0 : Math.Clamp((p - a).Dot(along) / length2, 0.0, 1.0);
            return p.DistanceTo(a + (along * t));
        }

        var made = edges.Holes.Where(h => h.ChannelShare < 0.5).ToList();
        (double Mm, Vector3 At)? nearest = null;
        (double Mm, Vector3 At)? largest = null;
        foreach (var hole in made)
        {
            Vector3 centre = default;
            foreach (var (a, b) in hole.Rim) centre += (a + b) / (2.0 * hole.Rim.Count);
            half.Holes.Add((centre, hole.PerimeterMm));
            if (largest is null || hole.PerimeterMm > largest.Value.Mm) largest = (hole.PerimeterMm, centre);

            foreach (var (a, _) in hole.Rim)
                foreach (var (c, d) in edges.CavitySegments)
                {
                    double mm = ToSegment(a, c, d);
                    if (nearest is null || mm < nearest.Value.Mm) nearest = (mm, a);
                }
        }

        return new Dictionary<string, object?>
        {
            ["count"] = made.Count,
            ["perimeterMm"] = R1(made.Sum(h => h.PerimeterMm)),
            ["largestPerimeterMm"] = largest is { } big ? R1(big.Mm) : null,
            ["largestAt"] = largest is { } where ? Where(where.At) : null,
            ["nearestToCavityEdgeMm"] = nearest is { } near ? R(near.Mm) : null,
            ["nearestAt"] = nearest is { } there ? Where(there.At) : null,
            ["channelMouths"] = edges.Holes.Count - made.Count,
        };
    }

    /// <summary>Loose edges joined end to end into lines, open or closed. A vertex where more or fewer than two meet ends a line.</summary>
    private static List<(List<Vector3> Points, bool Closed)> Chain(List<(int A, int B)> edges, Func<int, Vector3> at)
    {
        var unique = new HashSet<long>();
        var kept = new List<(int A, int B)>(edges.Count);
        foreach (var (a, b) in edges)
            if (unique.Add(a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a)) kept.Add((a, b));

        var incident = new Dictionary<int, List<int>>();
        for (int e = 0; e < kept.Count; e++)
        {
            foreach (int node in new[] { kept[e].A, kept[e].B })
            {
                if (!incident.TryGetValue(node, out var list)) incident[node] = list = new List<int>(2);
                list.Add(e);
            }
        }

        var used = new bool[kept.Count];
        var chains = new List<(List<Vector3>, bool)>();

        List<Vector3> Walk(int start, int edge, out int end)
        {
            var points = new List<Vector3> { at(start) };
            int node = start;
            while (true)
            {
                used[edge] = true;
                node = kept[edge].A == node ? kept[edge].B : kept[edge].A;
                points.Add(at(node));

                var here = incident[node];
                if (here.Count != 2) break;

                int next = here[0] == edge ? here[1] : here[0];
                if (used[next]) break;
                edge = next;
            }

            end = node;
            return points;
        }

        foreach (var (node, here) in incident)
        {
            if (here.Count == 2) continue;
            foreach (int e in here)
                if (!used[e]) chains.Add((Walk(node, e, out _), false));
        }

        for (int e = 0; e < kept.Count; e++)
        {
            if (used[e]) continue;

            var points = Walk(kept[e].A, e, out int end);
            bool closed = end == kept[e].A && points.Count > 3;
            if (closed) points.RemoveAt(points.Count - 1);
            chains.Add((points, closed));
        }

        return chains;
    }

    /// <summary>
    /// The edge where the mating face meets the cavity: the parting line as it was really cut. Scored
    /// for noise as the traced line is, and for how far it lies from the traced line.
    /// </summary>
    private static Dictionary<string, object?> CavityEdgeCard(Half half, HalfEdges edges, PartingLine line)
    {
        static double LengthOf((List<Vector3> Points, bool Closed) chain)
        {
            double length = 0.0;
            int segments = chain.Closed ? chain.Points.Count : chain.Points.Count - 1;
            for (int i = 0; i < segments; i++)
                length += chain.Points[i].DistanceTo(chain.Points[(i + 1) % chain.Points.Count]);
            return length;
        }

        var whole = edges.Cavity.Where(c => LengthOf(c) >= FragmentMm).ToList();
        var fragments = edges.Cavity.Where(c => LengthOf(c) < FragmentMm).ToList();
        half.CavityEdge = whole;

        var noise = Together(whole.Select(c => NoiseOf(c.Points, c.Closed)).ToList());

        var traced = line.Loops
            .SelectMany(l => Enumerable.Range(0, l.Count).Select(i => (P: l[i], Q: l[(i + 1) % l.Count])))
            .ToArray();
        var samples = whole.SelectMany(c => Resample(c.Points, c.Closed, 1.0, out _, out _)).ToArray();
        var off = new double[samples.Length];
        Parallel.For(0, samples.Length, i =>
        {
            double nearest = double.MaxValue;
            foreach (var (p, q) in traced) nearest = Math.Min(nearest, SegmentDistance(samples[i], p, q));
            off[i] = nearest;
        });

        int furthest = samples.Length == 0 ? -1 : Array.IndexOf(off, off.Max());

        // Where to point the close-up: at the edge's furthest from the traced line if that is far, and
        // at its worst wobble otherwise.
        if (furthest >= 0 && off[furthest] > 1.0) half.WorstEdge = (off[furthest], samples[furthest], "off the traced line");
        else if (noise.LengthMm > 0.0) half.WorstEdge = (noise.MaxMm, noise.MaxAt, "worst wobble");

        var card = NoiseCard(noise);
        card["chains"] = whole.Count;
        card["fragments"] = fragments.Count;
        card["fragmentsMm"] = R1(fragments.Sum(LengthOf));
        // The lip: how sharp the half is along this edge, by length of edge.
        var wedges = edges.Lip.OrderBy(l => l.WedgeDeg).ToArray();
        double edgeLength = wedges.Sum(l => l.LengthMm);
        double At(double share)
        {
            double run = 0.0;
            foreach (var (length, wedge) in wedges)
            {
                run += length;
                if (run >= share * edgeLength) return wedge;
            }

            return wedges.Length == 0 ? double.NaN : wedges[^1].WedgeDeg;
        }

        if (edgeLength > 0.0)
        {
            card["lipP10Deg"] = R1(At(0.1));
            card["lipMedianDeg"] = R1(At(0.5));
            card["pctOfEdgeLipUnder30Deg"] = R1(100.0 * wedges.Where(l => l.WedgeDeg < 30.0).Sum(l => l.LengthMm) / edgeLength);
            card["pctOfEdgeLipUnder45Deg"] = R1(100.0 * wedges.Where(l => l.WedgeDeg < 45.0).Sum(l => l.LengthMm) / edgeLength);
        }

        card["offTracedMeanMm"] = R(samples.Length == 0 ? 0.0 : off.Average());
        card["offTracedMaxMm"] = R(furthest < 0 ? 0.0 : off[furthest]);
        card["offTracedMaxAt"] = furthest < 0 ? null : Where(samples[furthest]);
        return card;
    }

    /// <summary>
    /// The land: from each millimetre of the traced line, straight to the nearest point of the edge
    /// where the same patch of mating face meets the mould's outer wall. A channel's wall is not outer
    /// wall, so the land beside a channel is measured to the outside of the mould like any other. A point of the line whose patch
    /// never reaches the outer wall (the patch across a hole through the body) has no land and is
    /// counted as enclosed; one more than <see cref="OnFaceMm"/> from any mating face is counted as off
    /// it.
    /// </summary>
    private static Dictionary<string, object?> LandCard(Half half, HalfEdges edges, PartingLine line)
    {
        var cut = Enumerable.Range(0, half.Point.Length).Where(i => half.Kind[half.FaceOf[i]] == Cut).ToArray();
        var grid = new PointGrid(half.Point, cut, OnFaceMm);
        var along = line.Loops.SelectMany(l => Resample(l, true, 1.0, out _, out _)).ToArray();

        var land = new double[along.Length];
        Parallel.For(0, along.Length, () => new List<int>(128), (i, _, near) =>
        {
            grid.Near(along[i], OnFaceMm, near);
            if (near.Count == 0)
            {
                land[i] = double.NaN;               // off the face
                return near;
            }

            int nearest = near.OrderBy(j => half.Point[j].DistanceSquared(along[i])).First();
            if (!edges.OuterOfPatch.TryGetValue(edges.PatchOfFace(half.FaceOf[nearest]), out var outer))
            {
                land[i] = double.PositiveInfinity;  // enclosed
                return near;
            }

            double best = double.MaxValue;
            foreach (var (a, b) in outer) best = Math.Min(best, SegmentDistance(along[i], a, b));
            land[i] = best;
            return near;
        }, _ => { });

        var measured = Enumerable.Range(0, along.Length).Where(i => double.IsFinite(land[i])).OrderBy(i => land[i]).ToArray();
        int count = Math.Max(1, along.Length);
        var card = new Dictionary<string, object?>
        {
            ["lineMm"] = along.Length,
            ["pctOfLineEnclosed"] = R1(100.0 * land.Count(double.IsPositiveInfinity) / count),
            ["pctOfLineOffTheFace"] = R1(100.0 * land.Count(double.IsNaN) / count),
        };

        if (measured.Length == 0) return card;

        card["minMm"] = R(land[measured[0]]);
        card["minAt"] = Where(along[measured[0]]);
        card["p10Mm"] = R(land[measured[(int)(0.1 * (measured.Length - 1))]]);
        card["medianMm"] = R(land[measured[measured.Length / 2]]);
        card["pctOfLineUnder1Mm"] = R1(100.0 * measured.Count(i => land[i] < ThinMm) / count);
        card["pctOfLineUnder2Mm"] = R1(100.0 * measured.Count(i => land[i] < ThinnishMm) / count);
        return card;
    }

    // ==================================================================== curving

    /// <summary>
    /// How much the mating face bends, against how much the line does. Heights are along the axis the
    /// parting mesh was built on. The overshoot is how far the face rises above the line's highest
    /// point and dips below its lowest, added together: a face stretched across a line has no need to
    /// leave the line's own range, so this is bending the line did not ask for. The two bends are the
    /// face's mean turn between two places 10 mm apart (see <see cref="FaceTurns"/>) and the line's mean
    /// change of climb, both as degrees per 10 mm. Off the flat is how far the mating face,
    /// and the line, lie from the one flat plane that fits each best (RMS and furthest): a split that
    /// could have been a flat cut scores nothing, and the face cannot score less than its line by much.
    /// </summary>
    private static Dictionary<string, object?> CurvingCard(IReadOnlyList<Half> halves, PartingLine line, Vector3 axis)
    {
        double low = double.MaxValue, high = double.MinValue;
        var turns = new List<double>();
        foreach (var half in halves)
        {
            for (int i = 0; i < half.Point.Length; i++)
            {
                if (half.Kind[half.FaceOf[i]] != Cut) continue;

                double height = half.Point[i].Dot(axis);
                low = Math.Min(low, height);
                high = Math.Max(high, height);
            }

            turns.AddRange(FaceTurns(half));
        }

        turns.Sort();

        var heights = line.Loops.SelectMany(l => l).Select(p => p.Dot(axis)).ToArray();
        double lineLow = heights.Min(), lineHigh = heights.Max();

        var onFace = halves
            .SelectMany(half => Enumerable.Range(0, half.Point.Length)
                .Where(i => half.Kind[half.FaceOf[i]] == Cut)
                .Select(i => (half.Point[i], half.Share[i])))
            .ToArray();
        var onLine = line.Loops.SelectMany(l => Resample(l, true, 1.0, out _, out _)).Select(p => (p, 1.0)).ToArray();
        var (faceOffRms, faceOffMax) = OffTheFlat(onFace);
        var (lineOffRms, lineOffMax) = OffTheFlat(onLine);

        var climbs = line.Loops.Select(l => ClimbChange(l, axis)).ToList();
        double lineLength = climbs.Sum(c => c.LengthMm);

        return new Dictionary<string, object?>
        {
            ["faceHeightRangeMm"] = high >= low ? R1(high - low) : null,
            ["lineHeightRangeMm"] = R1(lineHigh - lineLow),
            ["overshootMm"] = high >= low ? R1(Math.Max(0.0, high - lineHigh) + Math.Max(0.0, lineLow - low)) : null,
            ["faceBendDegPer10Mm"] = turns.Count > 0 ? R1(turns.Average()) : null,
            ["faceBendP90DegPer10Mm"] = turns.Count > 0 ? R1(turns[(int)(0.9 * (turns.Count - 1))]) : null,
            ["lineBendDegPer10Mm"] = lineLength > 0.0 ? R1(climbs.Sum(c => c.BendDegPer10Mm * c.LengthMm) / lineLength) : null,
            ["faceOffFlatRmsMm"] = R(faceOffRms),
            ["faceOffFlatMaxMm"] = R(faceOffMax),
            ["lineOffFlatRmsMm"] = R(lineOffRms),
            ["lineOffFlatMaxMm"] = R(lineOffMax),
        };
    }

    /// <summary>
    /// How much a half's mating face turns over 10 mm, in degrees, one figure for every pair of places on
    /// it between 9 and 11 mm apart. The face's direction at a place is that of the flat plane fitted to
    /// everything of it within <see cref="BendFitMm"/>, so steps and ripples a few millimetres long - the
    /// roughness - are averaged away and what is left is the face bending. A sample in every so many is
    /// used, enough for a few thousand places a half.
    /// </summary>
    private static List<double> FaceTurns(Half half)
    {
        var turns = new List<double>();
        var cut = Enumerable.Range(0, half.Point.Length).Where(i => half.Kind[half.FaceOf[i]] == Cut).ToArray();
        if (cut.Length < 64) return turns;

        int stride = Math.Max(1, cut.Length / 3000);
        var picks = cut.Where((_, i) => i % stride == 0).ToArray();
        var grid = new PointGrid(half.Point, cut, BendFitMm);
        var at = picks.Select(i => half.Point[i]).ToArray();
        var facing = new Vector3[picks.Length];

        Parallel.For(0, picks.Length, () => new List<int>(512), (p, _, near) =>
        {
            grid.Near(at[p], BendFitMm, near);
            if (near.Count < 12) return near;

            var (_, normal, _, _) = FitPlane(near.Select(j => (half.Point[j], half.Share[j])).ToArray());
            facing[p] = normal.Dot(half.Normal[half.FaceOf[picks[p]]]) < 0.0 ? -normal : normal;
            return near;
        }, _ => { });

        var apart = new PointGrid(at, Enumerable.Range(0, at.Length), 11.0);
        var others = new List<int>();
        for (int p = 0; p < at.Length; p++)
        {
            if (facing[p].LengthSquared < 0.5) continue;

            apart.Near(at[p], 11.0, others);
            foreach (int q in others)
            {
                if (q <= p || facing[q].LengthSquared < 0.5 || at[p].DistanceTo(at[q]) < 9.0) continue;

                turns.Add(Math.Acos(Math.Clamp(facing[p].Dot(facing[q]), -1.0, 1.0)) * 180.0 / Math.PI);
            }
        }

        return turns;
    }

    /// <summary>
    /// How far weighted points lie from the plane that fits them best: RMS and furthest.
    /// </summary>
    private static (double RmsMm, double MaxMm) OffTheFlat((Vector3 Point, double Weight)[] points)
    {
        var (_, _, rms, furthest) = FitPlane(points);
        return (rms, furthest);
    }

    /// <summary>
    /// The plane that fits weighted points best: through their centre, square to the direction they are
    /// spread least along. With it, how far the points lie from it, RMS and furthest.
    /// </summary>
    private static (Vector3 Centre, Vector3 Normal, double RmsMm, double MaxMm) FitPlane((Vector3 Point, double Weight)[] points)
    {
        double total = points.Sum(p => p.Weight);
        if (points.Length < 3 || total <= 0.0) return (Vector3.Zero, Vector3.Zero, 0.0, 0.0);

        var centre = new Vector3(
            points.Sum(p => p.Weight * p.Point.X) / total,
            points.Sum(p => p.Weight * p.Point.Y) / total,
            points.Sum(p => p.Weight * p.Point.Z) / total);

        var c = new double[3, 3];
        foreach (var (point, weight) in points)
        {
            double[] d = [point.X - centre.X, point.Y - centre.Y, point.Z - centre.Z];
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    c[i, j] += weight * d[i] * d[j] / total;
        }

        // Jacobi: turn the three axes until the spread has no cross terms left.
        var v = new double[3, 3] { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } };
        for (int sweep = 0; sweep < 32; sweep++)
        {
            double off = Math.Abs(c[0, 1]) + Math.Abs(c[0, 2]) + Math.Abs(c[1, 2]);
            if (off < 1e-14 * (Math.Abs(c[0, 0]) + Math.Abs(c[1, 1]) + Math.Abs(c[2, 2]) + 1e-300)) break;

            foreach (var (p, q) in new[] { (0, 1), (0, 2), (1, 2) })
            {
                if (Math.Abs(c[p, q]) < 1e-300) continue;

                double theta = (c[q, q] - c[p, p]) / (2.0 * c[p, q]);
                double t = Math.Sign(theta) / (Math.Abs(theta) + Math.Sqrt((theta * theta) + 1.0));
                if (theta == 0.0) t = 1.0;
                double cos = 1.0 / Math.Sqrt((t * t) + 1.0), sin = t * cos;

                for (int k = 0; k < 3; k++)
                {
                    double kp = c[k, p], kq = c[k, q];
                    c[k, p] = (cos * kp) - (sin * kq);
                    c[k, q] = (sin * kp) + (cos * kq);
                }

                for (int k = 0; k < 3; k++)
                {
                    double pk = c[p, k], qk = c[q, k];
                    c[p, k] = (cos * pk) - (sin * qk);
                    c[q, k] = (sin * pk) + (cos * qk);
                }

                for (int k = 0; k < 3; k++)
                {
                    double kp = v[k, p], kq = v[k, q];
                    v[k, p] = (cos * kp) - (sin * kq);
                    v[k, q] = (sin * kp) + (cos * kq);
                }
            }
        }

        int least = c[0, 0] <= c[1, 1] && c[0, 0] <= c[2, 2] ? 0 : c[1, 1] <= c[2, 2] ? 1 : 2;
        var normal = new Vector3(v[0, least], v[1, least], v[2, least]);
        double furthest = points.Max(p => Math.Abs((p.Point - centre).Dot(normal)));
        return (centre, normal, Math.Sqrt(Math.Max(0.0, c[least, least])), furthest);
    }

    // ==================================================================== the two entry points

    /// <summary>What can be said of the body before any parting mesh is built: the traced line's noise, and how thin the uncut mould already is.</summary>
    private Dictionary<string, object?> QualityOfBody(MouldMesh mould, PartingLine line, ISpatialIndex bodyIndex)
    {
        var clock = Stopwatch.StartNew();
        var loops = line.Loops.Select(l => NoiseOf(l, true)).ToList();

        using var own = Survey("mould", mould.Mesh, bodyIndex, null);
        _mouldKind = own.Kind;
        _mouldEnds = (mould.Mesh.Vertices.Min(p => p.Z), mould.Mesh.Vertices.Max(p => p.Z));
        _mouldOutward = OutwardOf(mould.Mesh);
        MeasureThickness(own);
        double total = own.TotalArea, under1 = 0.0, under2 = 0.0;
        for (int i = 0; i < own.Point.Length; i++)
        {
            if (own.Thin(i, ThinnishMm)) under2 += own.Share[i];
            if (own.Thin(i, ThinMm)) under1 += own.Share[i];
        }

        return new Dictionary<string, object?>
        {
            ["line"] = new Dictionary<string, object?>
            {
                ["perLoop"] = loops.Select(NoiseCard).ToArray(),
                ["all"] = NoiseCard(Together(loops)),
            },
            ["mould"] = new Dictionary<string, object?>
            {
                ["areaMm2"] = R1(total),
                ["cavityAreaMm2"] = R1(own.AreaOf(Cavity)),
                ["channelAreaMm2"] = _shell is null ? null : R1(own.AreaOf(Channel)),
                ["samples"] = own.Point.Length,
                ["under1Mm2"] = R1(under1),
                ["under1Pct"] = R(100.0 * under1 / total),
                ["under2Mm2"] = R1(under2),
                ["under2Pct"] = R(100.0 * under2 / total),
            },
            ["ms"] = clock.ElapsedMilliseconds,
        };
    }

    /// <summary>
    /// The quality of one parting mesh's two halves, or null for a parting mesh this is not asked of.
    /// Nothing it does can fail the sweep it is called from: whatever goes wrong is written into its
    /// own entry.
    /// </summary>
    private Dictionary<string, object?>? QualityOfSweep(
        string sweep, IReadOnlyList<IMesh> pieces, PartingLine line, Vector3 axis,
        ISpatialIndex bodyIndex, ISpatialIndex mouldIndex, bool draw)
    {
        if (!QualitySweeps.Contains(sweep)) return null;

        var clock = Stopwatch.StartNew();
        var surveyed = new List<Half>();
        try
        {
            if (pieces.Count != 2)
            {
                if (draw) DrawNoHalves(sweep, $"{pieces.Count} piece(s): no halves to show");
                return new Dictionary<string, object?> { ["measured"] = false, ["reason"] = $"{pieces.Count} piece(s)" };
            }

            bool firstIsUpper = pieces[0].Vertices.Average(p => p.Dot(axis)) >= pieces[1].Vertices.Average(p => p.Dot(axis));
            var cards = new List<Dictionary<string, object?>>();
            foreach (var (name, piece) in new[] { ("upper", pieces[firstIsUpper ? 0 : 1]), ("lower", pieces[firstIsUpper ? 1 : 0]) })
            {
                var half = Survey(name, piece, bodyIndex, mouldIndex, _mouldKind);
                surveyed.Add(half);
                MeasureThickness(half);
                MeasureRoughness(half, axis);
                var edges = EdgesOf(half);
                var (exit, sharp) = ExitOf(half.Mesh, half.Kind);
                half.Exit = exit;
                half.Sharp = sharp;
                var thinEnd = ThinEndCard(half.Mesh, half.Index, half.Kind, axis, _mouldEnds.Min, _mouldEnds.Max, _wallMm, out var thinEndMark);
                half.ThinEnd = thinEndMark;

                var card = new Dictionary<string, object?>
                {
                    ["name"] = name,
                    ["areaMm2"] = R1(half.TotalArea),
                    ["matingAreaMm2"] = R1(half.AreaOf(Cut)),
                    ["samples"] = half.Point.Length,
                    ["thin"] = ThinCard(half),
                    ["section"] = SectionCard(half),
                    ["standUp"] = StandUpCard(half.Mesh, _mouldEnds.Min, _mouldEnds.Max),
                    ["roughness"] = RoughCard(half),
                    ["cavityEdge"] = CavityEdgeCard(half, edges, line),
                    ["land"] = LandCard(half, edges, line),
                    ["holes"] = HolesCard(half, edges),
                    ["exit"] = exit,
                    ["thinEnd"] = thinEnd,
                };
                cards.Add(card);
                half.Note = NoteOf(card);
                half.EdgeNote = EdgeNoteOf(card);
                half.Section = (Dictionary<string, object?>)card["section"]!;
                half.Stand = (Dictionary<string, object?>)card["standUp"]!;
            }

            var result = new Dictionary<string, object?>
            {
                ["measured"] = true,
                ["halves"] = cards,
                ["curving"] = CurvingCard(surveyed, line, axis),

                // A mould is carried straight up z. Where the halves do not pull apart square to
                // that, the mating face runs at a slant through the block and each half is a wedge.
                ["wedge"] = new Dictionary<string, object?>
                {
                    ["pullOffSquareDeg"] = R1(Math.Asin(Math.Clamp(Math.Abs(axis.Normalize().Z), 0.0, 1.0)) * 180.0 / Math.PI),
                    ["thinEndOverThickEnd"] = cards.Select(c => ((Dictionary<string, object?>)c["standUp"]!)["thinEndOverThickEnd"]).ToArray(),
                },
            };

            if (draw)
            {
                DrawHalves(sweep, surveyed, line, axis);
                DrawStanding(sweep, surveyed, axis);
            }

            result["ms"] = clock.ElapsedMilliseconds;
            return result;
        }
        catch (Exception e)
        {
            _out.WriteLine($"  {sweep}: quality threw {e}");
            return new Dictionary<string, object?> { ["measured"] = false, ["reason"] = $"threw {e.GetType().Name}: {e.Message}" };
        }
        finally
        {
            foreach (var half in surveyed) half.Dispose();
        }
    }

    /// <summary>The line under a half's picture from its mating side: the figures of the face a glance should be checked against.</summary>
    private static string NoteOf(Dictionary<string, object?> card)
    {
        var rough = (Dictionary<string, object?>)card["roughness"]!;
        var thin = (Dictionary<string, object?>)card["thin"]!;
        var land = (Dictionary<string, object?>)card["land"]!;
        var edge = (Dictionary<string, object?>)card["cavityEdge"]!;
        var section = (Dictionary<string, object?>)card["section"]!;
        int holes = card["holes"] is Dictionary<string, object?> h && h["count"] is int count ? count : 0;
        return FormattableString.Invariant(
            $"land p10 {Get(land, "p10Mm"):0.0} mm · thinnest {Get(section, "thinnestMm"):0.0} mm = {Get(section, "thinnestPctOfLongestSide"):0.0}% · rough p99 {Get(rough, "p99Mm"):0.00} · edge wobble {Get(edge, "wobbleRmsMm"):0.00} · cut thin <1 mm {Get(thin, "under1BySplitMm2"):0} mm²")
            + (holes > 0 ? $" · {holes} hole{(holes == 1 ? "" : "s")}" : "");
    }

    /// <summary>The line under a half's picture across its thickness: whether it stands, and how sharply it ends.</summary>
    private static string EdgeNoteOf(Dictionary<string, object?> card)
    {
        var stand = (Dictionary<string, object?>)card["standUp"]!;
        string standing = stand["tippingDeg"] is double tips ? FormattableString.Invariant($"tips at {tips:0}°") : "nothing flat to stand on";
        return $"{standing} · {ThinEndNote(card["thinEnd"] as Dictionary<string, object?>)} · {ExitNote(card["exit"] as Dictionary<string, object?>)}";
    }

    // ==================================================================== the line alone

    /// <summary>
    /// The line's noise and nothing else, for every body in a few seconds: what a change to the tracing
    /// is iterated against before a whole scorecard is worth running. Written to
    /// <c>FABOLUS_SCORECARD_DIR</c> as <c>line-noise.md</c> when that is set.
    /// </summary>
    [DiagnosticFact]
    public void LineNoiseOnly()
    {
        string[] files =
        [
            "chin.3mf", "ear.3mf", "eye.3mf", "larynx_large.3mf", "larynx_small.3mf", "nose.3mf", "scalp.3mf",
            "test bolus standard.3mf",
        ];

        var md = new System.Text.StringBuilder();
        md.AppendLine("| body | loop | length mm | wobble RMS / p95 / max mm | sharp turns per 100 mm | zigzag deg per 100 mm | turning deg per 100 mm |");
        md.AppendLine("|---|---|---|---|---|---|---|");
        foreach (string file in files)
        {
            string id = Path.GetFileNameWithoutExtension(file).Replace(' ', '_');
            var (mould, _) = Open(Asset(file));
            var traced = _sut.GeneratePartingLineFromBody(_sut.GetBodyMesh(mould).Value, LineRecipe);
            if (traced.IsFailure)
            {
                md.AppendLine($"| {id} | line failed: {traced.Error.Description} |");
                continue;
            }

            var loops = traced.Value.Loops.Select(l => NoiseOf(l, true)).ToList();
            var rows = loops.Select((noise, i) => (Name: i.ToString(), Noise: noise)).ToList();
            if (loops.Count > 1) rows.Add(("all", Together(loops)));
            foreach (var (name, noise) in rows)
                md.AppendLine(FormattableString.Invariant(
                    $"| {id} | {name} | {noise.LengthMm:0} | {noise.RmsMm:0.000} / {noise.P95Mm:0.00} / {noise.MaxMm:0.00} | {noise.SharpPer100Mm:0.0} | {noise.ZigzagPer100Mm:0} | {noise.TurningPer100Mm:0} |"));
        }

        _out.WriteLine(md.ToString());
        if (Environment.GetEnvironmentVariable("FABOLUS_SCORECARD_DIR") is { Length: > 0 } directory)
        {
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, "line-noise.md"), md.ToString());
        }
    }

    /// <summary>
    /// Writes <c>scorecard.md</c> again from the body files already in <c>FABOLUS_SCORECARD_DIR</c>,
    /// cutting nothing: for when a table or a threshold of the report changed and the measurements did
    /// not.
    /// </summary>
    [DiagnosticFact]
    public void RewriteSummary()
    {
        if (Environment.GetEnvironmentVariable("FABOLUS_SCORECARD_DIR") is not { Length: > 0 } directory) return;

        PartingScorecardReport.WriteSummary(directory);
        _out.WriteLine($"rewrote {Path.Combine(directory, "scorecard.md")}");
    }

    // ==================================================================== helpers

    /// <summary>Points in a grid of cubes, for finding the ones within a reach of somewhere.</summary>
    private sealed class PointGrid
    {
        private readonly Dictionary<(int, int, int), List<int>> _cells = new();
        private readonly Vector3[] _points;
        private readonly double _cell;

        public PointGrid(Vector3[] points, IEnumerable<int> members, double cell)
        {
            _points = points;
            _cell = cell;
            foreach (int i in members)
            {
                var key = Key(points[i]);
                if (!_cells.TryGetValue(key, out var list)) _cells[key] = list = [];
                list.Add(i);
            }
        }

        private (int, int, int) Key(Vector3 p) =>
            ((int)Math.Floor(p.X / _cell), (int)Math.Floor(p.Y / _cell), (int)Math.Floor(p.Z / _cell));

        /// <summary>Every member within <paramref name="reach"/> of <paramref name="at"/>, itself included.</summary>
        public void Near(Vector3 at, double reach, List<int> into)
        {
            into.Clear();
            int span = (int)Math.Ceiling(reach / _cell);
            var (cx, cy, cz) = Key(at);
            double limit = reach * reach;
            for (int x = cx - span; x <= cx + span; x++)
                for (int y = cy - span; y <= cy + span; y++)
                    for (int z = cz - span; z <= cz + span; z++)
                    {
                        if (!_cells.TryGetValue((x, y, z), out var list)) continue;
                        foreach (int i in list)
                            if (_points[i].DistanceSquared(at) <= limit) into.Add(i);
                    }
        }
    }
}
