namespace Fabolus.Core.Geometry;

/// <summary>
/// The parting line as a height-field surface carries it: the stretches of it the surface can pass
/// through exactly, and the mesh that has them as edges. See <see cref="HeightFieldOptions.OnLine"/>.
///
/// <para>
/// A height field has one height over each point, so it can carry a stretch of line only where nothing
/// else asks for a different height over the same place, and it parts the body at the line only where
/// it comes out through the skin there. Four things are therefore left out, and the grid looks after
/// them the way it always has, by keeping its nodes within the heights the line has near them:
/// </para>
///
/// <list type="bullet">
/// <item>Points closer together across the axis than half a cell are thinned to one.</item>
/// <item>A point another stretch of the line passes within twelve cells of, further off in height than
/// a slope of seventy-five degrees between them would explain, is dropped, on both stretches. A
/// hairpin is two such stretches a few points apart.</item>
/// <item>A segment that itself climbs past seventy-five degrees is not held, since a facet beside it
/// would stand on edge.</item>
/// <item>A point beside which a lower skin stands over the line, or an upper skin under it, is dropped
/// (<see cref="Buried"/>): the surface could only touch the skin there from inside the body.</item>
/// </list>
///
/// <para>
/// What is left is a set of chains, most often the whole of each loop; a run of fewer than four points
/// between two stretches that are not carried is not carried either.
/// </para>
///
/// <para>
/// A chain is in the solve as well as in the mesh. Every link between two nodes that a chain crosses is
/// cut where it crosses: each of the two nodes is joined to the line there, at the line's height, and
/// not to the other. The surface on each side is then the membrane up to the line itself, with nothing
/// of the other side in it, and the facets that touch the line slope the way the open surface beside
/// them does. Left alone that slope is whatever the membrane settles to;
/// <see cref="HeightFieldOptions.LaunchDeg"/> asks for it to follow the skin's normal instead.
/// </para>
/// </summary>
internal sealed class HeightFieldSeam
{
    /// <summary>Points of the line closer than this across the axis, in cells, are one point to the surface.</summary>
    private const double LeastStepCells = 0.5;

    /// <summary>A node this close to a chain, in cells, is moved onto it and becomes one of its points.</summary>
    private const double SnapCells = 0.2;

    /// <summary>Within this of a chain, in cells, the launch slope is asked for in full; past it, less and less.</summary>
    private const double RingCells = 1.5;

    /// <summary>The least distance from a chain, in cells, over which the skins are read at the node itself.</summary>
    private const double BandCells = 3.0;

    /// <summary>How far across the axis, in cells, another stretch of the line is looked for.</summary>
    private const double ClashReachCells = 12.0;

    /// <summary>Two stretches further apart in height than this slope between them explains, and this much, cannot both be carried.</summary>
    private static readonly double ClashSlope = Math.Tan(75.0 * Math.PI / 180.0);

    private const double ClashSlackMm = 0.5;

    /// <summary>A segment climbing more steeply than this is not held.</summary>
    private static readonly double SteepestHeld = Math.Tan(75.0 * Math.PI / 180.0);

    /// <summary>
    /// How much clear of a skin the surface is kept beside the line, as a share of the distance from
    /// the line, up to the margin kept everywhere else. At the line the two skins meet and the surface
    /// passes between them, so a fixed margin there asks for a step.
    /// </summary>
    private const double ClearPerMm = 0.35;

    /// <summary>The least kept clear of a skin anywhere beside the line: the kerf's half and as much again.</summary>
    private const double LeastClearMm = 0.1;

    /// <summary>How far from the line, in cells, a skin on the wrong side of it is looked for.</summary>
    private const double SkinReachCells = 1.5;

    /// <summary>
    /// How far over the line's height a lower skin beside it may stand, or an upper skin under it, and
    /// the line still be carried there: this much, and this much more for every mm from the line.
    /// </summary>
    private const double SkinSlackMm = 0.3;

    private const double SkinSlope = 0.5;

    /// <summary>A stretch shorter than this many points is not worth a seam of its own.</summary>
    private const int LeastChain = 4;

    /// <summary>The radius, in mm, the body's normal at a point of the line is averaged over.</summary>
    private const double NormalReachMm = 2.0;

    // EXPERIMENT - to be removed before this is committed.
    private static string Experiment => Environment.GetEnvironmentVariable("FABOLUS_SEAM_BAND") ?? "";

    // EXPERIMENT - to be removed before this is committed.
    internal static Action<Vector3, double, double, byte>? AstrayLog;

    /// <summary>How far on the wrong side of a skin, in mm, the finished surface may lie beside the line before the line is let go there.</summary>
    private const double AstrayMm = 0.03;

    /// <summary>How squarely a face of a skin has to face the surface, as the cosine of the angle between its normal and the axis, to be held up against it.</summary>
    private const double AstrayFacing = 0.1;

    /// <summary>How far from the line, in cells, the finished surface is held up against the skins.</summary>
    private const double AstrayReachCells = 2.0;

    /// <summary>How far along the line, in cells, each side of a place the surface went astray, the line is let go.</summary>
    private const double LetGoCells = 1.0;

    private readonly record struct Spot(double U, double V, double Z, Vector3 World);

    private readonly record struct Station(double U, double V, double Z, double Gu, double Gv);

    private readonly HeightFieldGrid _layout;
    private readonly double _inside;
    private readonly double _reach;
    private readonly List<Station[]> _chains = [];
    private readonly List<bool> _closed = [];
    private readonly bool[] _loose;
    private readonly double[] _columnTop;
    private readonly double[] _columnBottom;

    private readonly double[] _near;
    private readonly int[] _nearChain;
    private readonly int[] _nearSegment;
    private readonly double[] _nearT;

    /// <summary>Which nodes are on the line or joined to it by a cut link. Set by <see cref="Hold"/>.</summary>
    public bool[] Ring { get; }

    /// <summary>How much of the line, in mm across the axis, is carried exactly, and how much there is.</summary>
    public (double Carried, double Whole) Length { get; private set; }

    private HeightFieldSeam(HeightFieldGrid layout, HeightFieldOptions options)
    {
        _layout = layout;
        _inside = Math.Max(options.InsideMm, 0.0);
        _reach = Math.Max(options.LaunchReachMm, 0.0);

        int count = layout.Nu * layout.Nv;
        _loose = new bool[count];
        _columnTop = new double[count];
        _columnBottom = new double[count];
        Array.Fill(_columnTop, double.PositiveInfinity);
        Array.Fill(_columnBottom, double.NegativeInfinity);

        _near = new double[count];
        Array.Fill(_near, double.PositiveInfinity);
        _nearChain = new int[count];
        _nearSegment = new int[count];
        _nearT = new double[count];
        Ring = new bool[count];
    }

    /// <param name="astray">Places on the line, across the axis, to leave out whatever the rules say - what <see cref="Astray"/> found of an earlier surface.</param>
    public static HeightFieldSeam Prepare(
        PartingLine line, IMesh body, byte[] skins, HeightFieldGrid layout, HeightFieldOptions options,
        IReadOnlyList<(double U, double V)>? astray = null)
    {
        var seam = new HeightFieldSeam(layout, options);
        OverNodes(body, layout, (face, node, z) =>
        {
            if (skins[face] == HeightFieldParting.Top) seam._columnTop[node] = Math.Min(seam._columnTop[node], z);
            else if (skins[face] == HeightFieldParting.Bottom) seam._columnBottom[node] = Math.Max(seam._columnBottom[node], z);
        });

        seam.Trace(line, body, skins, Math.Clamp(options.LaunchDeg, 0.0, 80.0), astray ?? []);
        return seam;
    }

    // ==================================================================== the chains

    private void Trace(PartingLine line, IMesh body, byte[] skins, double launchDeg, IReadOnlyList<(double U, double V)> astray)
    {
        double cell = _layout.Cell, least = LeastStepCells * cell;
        var loops = new List<List<Spot>>();
        foreach (var loop in line.Loops)
        {
            var spots = new List<Spot>(loop.Count);
            foreach (var p in loop)
            {
                double u = p.Dot(_layout.U), v = p.Dot(_layout.V);
                if (spots.Count > 0 && Apart(spots[^1], u, v) < least) continue;
                spots.Add(new Spot(u, v, p.Dot(_layout.Axis), p));
            }

            while (spots.Count > 3 && Apart(spots[^1], spots[0].U, spots[0].V) < least) spots.RemoveAt(spots.Count - 1);
            if (spots.Count >= 3) loops.Add(spots);
        }

        double reach = ClashReachCells * cell;
        var normals = launchDeg > 0.0 ? new BodyNormals(body, skins) : null;
        double steepest = Math.Tan(launchDeg * Math.PI / 180.0);
        double carried = 0.0, whole = 0.0;

        var buried = Buried(loops);
        double letGo = LetGoCells * cell;
        for (int a = 0; a < loops.Count; a++)
        {
            var spots = loops[a];
            int n = spots.Count;
            var clash = new bool[n];
            for (int k = 0; k < n; k++)
                clash[k] = buried[a][k] || Clashes(loops, a, k, reach, 0.5 * least);

            foreach (var (u, v) in astray)
                for (int k = 0; k < n; k++)
                {
                    Spot p = spots[k], q = spots[(k + 1) % n];
                    double du = q.U - p.U, dv = q.V - p.V, len2 = (du * du) + (dv * dv);
                    double t = len2 < 1e-18 ? 0.0 : Math.Clamp((((u - p.U) * du) + ((v - p.V) * dv)) / len2, 0.0, 1.0);
                    double offU = u - (p.U + (t * du)), offV = v - (p.V + (t * dv));
                    if ((offU * offU) + (offV * offV) < letGo * letGo) clash[k] = clash[(k + 1) % n] = true;
                }

            var joined = new bool[n];
            for (int k = 0; k < n; k++)
            {
                Spot p = spots[k], q = spots[(k + 1) % n];
                joined[k] = !clash[k] && !clash[(k + 1) % n] && Math.Abs(q.Z - p.Z) <= SteepestHeld * Apart(p, q.U, q.V);
            }

            // A few points carried between two stretches that are not is two more places where the
            // surface changes from one way of following the line to the other, for nothing.
            if (joined.Contains(false))
            {
                int from = 0;
                while (joined[(from + n - 1) % n]) from++;
                for (int walked = 0; walked < n;)
                {
                    int k = (from + walked) % n, run = 0;
                    while (run < n && joined[(k + run) % n]) run++;
                    if (run > 0 && run + 1 < LeastChain)
                        for (int i = 0; i < run; i++) joined[(k + i) % n] = false;
                    walked += Math.Max(run, 1);
                }
            }

            bool all = true;
            for (int k = 0; k < n; k++)
            {
                Spot p = spots[k], q = spots[(k + 1) % n];
                double run = Apart(p, q.U, q.V);
                whole += run;
                if (joined[k]) carried += run;
                else
                {
                    all = false;
                    MarkLoose(p, q);
                }
            }

            // The launch slope at every point, then eased along each chain so that a rough patch of the
            // body's skin does not become a ripple in the face.
            var cross = new double[n];
            if (normals is not null)
                for (int k = 0; k < n; k++)
                    cross[k] = CrossSlope(spots, k, normals, steepest);

            if (all)
            {
                Ease(cross, 0, n, true);
                _chains.Add(Stations(spots, cross, 0, n));
                _closed.Add(true);
                continue;
            }

            int start = 0;
            while (start < n && joined[(start + n - 1) % n]) start++;
            for (int walked = 0; walked < n;)
            {
                int k = (start + walked) % n, length = 1;
                while (length <= n && joined[(k + length - 1) % n]) length++;
                walked += length;
                if (length < 2) continue;

                // Unrolled, so a chain that runs past the loop's last point is one run.
                var run = new double[length];
                for (int i = 0; i < length; i++) run[i] = cross[(k + i) % n];
                Ease(run, 0, length, false);
                for (int i = 0; i < length; i++) cross[(k + i) % n] = run[i];

                _chains.Add(Stations(spots, cross, k, length));
                _closed.Add(false);
            }
        }

        Length = (carried, whole);
    }

    private static double Apart(Spot p, double u, double v) => Math.Sqrt(((p.U - u) * (p.U - u)) + ((p.V - v) * (p.V - v)));

    /// <summary>
    /// Whether another stretch of the line passes point <paramref name="k"/> of loop <paramref name="a"/>
    /// at a height no surface through the point could also reach.
    /// </summary>
    private static bool Clashes(List<List<Spot>> loops, int a, int k, double reach, double tooClose)
    {
        var p = loops[a][k];
        for (int b = 0; b < loops.Count; b++)
        {
            var other = loops[b];
            int n = other.Count;
            for (int m = 0; m < n; m++)
            {
                int next = (m + 1) % n;
                // Only the two segments that end at the point are let off. A hairpin's two sides are a
                // few points apart along the line and as far apart in height as two separate stretches.
                if (a == b && (m == k || next == k)) continue;

                Spot s = other[m], e = other[next];
                double du = e.U - s.U, dv = e.V - s.V, len2 = (du * du) + (dv * dv);
                double t = len2 < 1e-18 ? 0.0 : Math.Clamp((((p.U - s.U) * du) + ((p.V - s.V) * dv)) / len2, 0.0, 1.0);
                double offU = p.U - (s.U + (t * du)), offV = p.V - (s.V + (t * dv));
                double away = Math.Sqrt((offU * offU) + (offV * offV));
                if (away >= reach) continue;
                if (away < tooClose || Math.Abs(p.Z - (s.Z + (t * (e.Z - s.Z)))) > ClashSlackMm + (ClashSlope * away)) return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Which points of the line the surface could only touch, not part the body at: beside them a
    /// lower skin stands over the line's height, or an upper skin under it, so a height field through
    /// the line there is inside the body on both sides of it. Carried all the same, the surface would
    /// meet the skin along the line from within, and the two faces of the cut, a kerf apart, would each
    /// shave a flake off the cavity wall.
    /// </summary>
    private List<bool[]> Buried(List<List<Spot>> loops)
    {
        int nu = _layout.Nu, nv = _layout.Nv;
        double cell = _layout.Cell, u0 = _layout.U0, v0 = _layout.V0;
        double reach = SkinReachCells * cell;
        if (Experiment.Contains("noskin")) reach = -1.0;

        var buried = new List<bool[]>();
        var nearest = new Dictionary<int, (double Away, int Loop, int Segment, double Z)>();
        for (int a = 0; a < loops.Count; a++)
        {
            var spots = loops[a];
            buried.Add(new bool[spots.Count]);
            for (int m = 0; m < spots.Count && reach > 0.0; m++)
            {
                Spot p = spots[m], q = spots[(m + 1) % spots.Count];
                double du = q.U - p.U, dv = q.V - p.V, len2 = (du * du) + (dv * dv);
                int i0 = Math.Max(0, (int)Math.Ceiling((Math.Min(p.U, q.U) - reach - u0) / cell));
                int i1 = Math.Min(nu - 1, (int)Math.Floor((Math.Max(p.U, q.U) + reach - u0) / cell));
                int j0 = Math.Max(0, (int)Math.Ceiling((Math.Min(p.V, q.V) - reach - v0) / cell));
                int j1 = Math.Min(nv - 1, (int)Math.Floor((Math.Max(p.V, q.V) + reach - v0) / cell));
                for (int j = j0; j <= j1; j++)
                    for (int i = i0; i <= i1; i++)
                    {
                        double x = u0 + (i * cell), y = v0 + (j * cell);
                        double t = len2 < 1e-18 ? 0.0 : Math.Clamp((((x - p.U) * du) + ((y - p.V) * dv)) / len2, 0.0, 1.0);
                        double offU = x - (p.U + (t * du)), offV = y - (p.V + (t * dv));
                        double away = Math.Sqrt((offU * offU) + (offV * offV));
                        int node = (j * nu) + i;
                        if (away > reach || (nearest.TryGetValue(node, out var held) && held.Away <= away)) continue;
                        nearest[node] = (away, a, m, p.Z + (t * (q.Z - p.Z)));
                    }
            }
        }

        foreach (var (node, (away, a, m, z)) in nearest)
        {
            double allow = SkinSlackMm + (SkinSlope * away);
            if (_columnBottom[node] <= z + allow && _columnTop[node] >= z - allow) continue;

            buried[a][m] = true;
            buried[a][(m + 1) % buried[a].Length] = true;
        }

        return buried;
    }

    /// <summary>Marks every corner of every cell a stretch that is not carried passes through: the grid's own hold on the line stays there.</summary>
    private void MarkLoose(Spot p, Spot q)
    {
        double cell = _layout.Cell;
        int nu = _layout.Nu, nv = _layout.Nv;
        int steps = Math.Max(1, (int)Math.Ceiling(Apart(p, q.U, q.V) / (0.25 * cell)));
        for (int s = 0; s <= steps; s++)
        {
            double f = (double)s / steps;
            int i = (int)Math.Floor((p.U + (f * (q.U - p.U)) - _layout.U0) / cell);
            int j = (int)Math.Floor((p.V + (f * (q.V - p.V)) - _layout.V0) / cell);
            for (int dj = -1; dj <= 2; dj++)
                for (int di = -1; di <= 2; di++)
                {
                    int ni = i + di, nj = j + dj;
                    if (ni >= 0 && nj >= 0 && ni < nu && nj < nv) _loose[(nj * nu) + ni] = true;
                }
        }
    }

    /// <summary>
    /// The slope across the line, to its left seen from up the axis, at which the surface leaves the
    /// body square to its skin: the slope of the plane through the line's direction and the skin's
    /// normal. No more than <paramref name="steepest"/> either way.
    /// </summary>
    private double CrossSlope(List<Spot> spots, int k, BodyNormals normals, double steepest)
    {
        int n = spots.Count;
        Spot before = spots[(k + n - 1) % n], after = spots[(k + 1) % n];
        double du = after.U - before.U, dv = after.V - before.V, run = Math.Sqrt((du * du) + (dv * dv));
        if (run < 1e-9) return 0.0;

        double tu = du / run, tv = dv / run, climb = (after.Z - before.Z) / run;
        var (normal, lowerSide) = normals.At(spots[k].World);
        double nu = normal.Dot(_layout.U), nv = normal.Dot(_layout.V), na = normal.Dot(_layout.Axis);
        double alongLine = (nu * tu) + (nv * tv), across = (-nu * tv) + (nv * tu);
        double rise = na - (alongLine * climb);
        double slope = Math.Abs(across) < 1e-9 ? steepest : Math.Min(Math.Abs(rise / across), steepest);

        // Which way it tilts: up toward the side the lower skin is on, since that is the skin it has to
        // pass over. The normal says the same wherever the skin stands up enough to say anything, and
        // where the skin lies nearly level across the line the normal's lean is noise and this is not.
        double toLower = (-lowerSide.Dot(_layout.U) * tv) + (lowerSide.Dot(_layout.V) * tu);
        if (Math.Abs(toLower) < 1e-6) return Math.Abs(across) < 1e-9 ? 0.0 : Math.Clamp(rise / across, -steepest, steepest);
        return toLower > 0.0 ? slope : -slope;
    }

    private static void Ease(double[] values, int start, int count, bool closed)
    {
        if (count < 3) return;
        var next = new double[count];
        for (int pass = 0; pass < 3; pass++)
        {
            for (int i = 0; i < count; i++)
            {
                double before = closed ? values[start + ((i + count - 1) % count)] : values[start + Math.Max(i - 1, 0)];
                double after = closed ? values[start + ((i + 1) % count)] : values[start + Math.Min(i + 1, count - 1)];
                next[i] = (0.25 * before) + (0.5 * values[start + i]) + (0.25 * after);
            }

            Array.Copy(next, 0, values, start, count);
        }
    }

    private static Station[] Stations(List<Spot> spots, double[] cross, int first, int count)
    {
        int n = spots.Count;
        var stations = new Station[count];
        for (int i = 0; i < count; i++)
        {
            int k = (first + i) % n;
            Spot before = spots[(k + n - 1) % n], after = spots[(k + 1) % n], p = spots[k];
            double du = after.U - before.U, dv = after.V - before.V, run = Math.Sqrt((du * du) + (dv * dv));
            double tu = run < 1e-9 ? 0.0 : du / run, tv = run < 1e-9 ? 0.0 : dv / run;
            double climb = run < 1e-9 ? 0.0 : (after.Z - before.Z) / run;

            // The slope of the surface at the point: the line's own climb along it, the launch across it.
            stations[i] = new Station(p.U, p.V, p.Z, (climb * tu) - (cross[k] * tv), (climb * tv) + (cross[k] * tu));
        }

        return stations;
    }

    // ==================================================================== the limits

    /// <summary>
    /// Puts the chains into the limits: a node on a chain is held at its height, every link of the
    /// grid a chain crosses is cut there, the margin kept clear of the skins is eased toward the line,
    /// and the launch slope is asked for as far as it reaches. Changes the limits it is given.
    ///
    /// <para>
    /// The skins themselves stay as the grid reads them, over the cells round each node. Read at the
    /// node alone they let a facet between two nodes skim through a skin that bulges between them, and
    /// every such place is a flake of mould cut loose; that was tried and left more specks, not fewer.
    /// What changes beside the line is only how far clear of a skin a node is kept: the full margin
    /// asks for a step half a millimetre high right where the surface has just passed between the two
    /// skins, so it is let in gradually over the first three cells.
    /// </para>
    /// </summary>
    public HeightFieldLimits Hold(HeightFieldLimits limits)
    {
        int nu = _layout.Nu, nv = _layout.Nv, count = nu * nv;
        double cell = _layout.Cell, u0 = _layout.U0, v0 = _layout.V0;
        double snap = SnapCells * cell, band = Math.Max(_reach, BandCells * cell);
        double leanFrom = RingCells * cell;
        bool leaning = _reach > leanFrom;

        var gu = new double[count];
        var gv = new double[count];
        var cutLength = new double[4 * count];
        var cutHeight = new double[4 * count];

        void Cut(int node, int link, double length, double height)
        {
            if (Experiment.Contains("nocut")) return;
            if (node < 0 || node >= count || length <= 0.0) return;
            int at = (4 * node) + link;
            if (cutLength[at] > 0.0 && cutLength[at] <= length) return;
            cutLength[at] = Math.Max(length, 0.05);
            cutHeight[at] = height;
            Ring[node] = true;
        }

        for (int c = 0; c < _chains.Count; c++)
        {
            var stations = _chains[c];
            int segments = _closed[c] ? stations.Length : stations.Length - 1;
            for (int m = 0; m < segments; m++)
            {
                Station a = stations[m], b = stations[(m + 1) % stations.Length];
                double du = b.U - a.U, dv = b.V - a.V, len2 = (du * du) + (dv * dv);

                // The nearest point of any chain to every node within the band.
                int i0 = Math.Max(0, (int)Math.Ceiling((Math.Min(a.U, b.U) - band - u0) / cell));
                int i1 = Math.Min(nu - 1, (int)Math.Floor((Math.Max(a.U, b.U) + band - u0) / cell));
                int j0 = Math.Max(0, (int)Math.Ceiling((Math.Min(a.V, b.V) - band - v0) / cell));
                int j1 = Math.Min(nv - 1, (int)Math.Floor((Math.Max(a.V, b.V) + band - v0) / cell));
                for (int j = j0; j <= j1; j++)
                    for (int i = i0; i <= i1; i++)
                    {
                        double x = u0 + (i * cell), y = v0 + (j * cell);
                        double t = len2 < 1e-18 ? 0.0 : Math.Clamp((((x - a.U) * du) + ((y - a.V) * dv)) / len2, 0.0, 1.0);
                        double offU = x - (a.U + (t * du)), offV = y - (a.V + (t * dv));
                        double away = Math.Sqrt((offU * offU) + (offV * offV));

                        int n = (j * nu) + i;
                        if (away >= _near[n]) continue;

                        _near[n] = away;
                        _nearChain[n] = c;
                        _nearSegment[n] = m;
                        _nearT[n] = t;
                        gu[n] = a.Gu + (t * (b.Gu - a.Gu));
                        gv[n] = a.Gv + (t * (b.Gv - a.Gv));
                    }

                // The links along U it crosses: one for every row of nodes between its ends.
                if (Math.Abs(dv) > 1e-12)
                    for (int j = (int)Math.Ceiling((Math.Min(a.V, b.V) - v0) / cell); j <= (int)Math.Floor((Math.Max(a.V, b.V) - v0) / cell); j++)
                    {
                        if (j < 0 || j >= nv) continue;
                        double t = ((v0 + (j * cell)) - a.V) / dv;
                        if (t < 0.0 || t > 1.0) continue;

                        double x = (a.U + (t * du) - u0) / cell, z = a.Z + (t * (b.Z - a.Z));
                        int i = (int)Math.Floor(x);
                        if (i < 0 || i >= nu - 1) continue;
                        Cut((j * nu) + i, 1, x - i, z);
                        Cut((j * nu) + i + 1, 0, i + 1 - x, z);
                    }

                // And the links along V: one for every column.
                if (Math.Abs(du) > 1e-12)
                    for (int i = (int)Math.Ceiling((Math.Min(a.U, b.U) - u0) / cell); i <= (int)Math.Floor((Math.Max(a.U, b.U) - u0) / cell); i++)
                    {
                        if (i < 0 || i >= nu) continue;
                        double t = ((u0 + (i * cell)) - a.U) / du;
                        if (t < 0.0 || t > 1.0) continue;

                        double y = (a.V + (t * dv) - v0) / cell, z = a.Z + (t * (b.Z - a.Z));
                        int j = (int)Math.Floor(y);
                        if (j < 0 || j >= nv - 1) continue;
                        Cut((j * nu) + i, 3, y - j, z);
                        Cut(((j + 1) * nu) + i, 2, j + 1 - y, z);
                    }
            }
        }

        var leanU = leaning ? new double[count] : null;
        var leanV = leaning ? new double[count] : null;
        for (int n = 0; n < count; n++)
        {
            if (_near[n] > band) continue;

            if (_near[n] <= snap)
            {
                // On the line: it will be moved onto it and made a point of it.
                var stations = _chains[_nearChain[n]];
                Station a = stations[_nearSegment[n]], b = stations[(_nearSegment[n] + 1) % stations.Length];
                limits.Top[n] = limits.Bottom[n] = a.Z + (_nearT[n] * (b.Z - a.Z));
                Ring[n] = true;
            }
            else if (Experiment.Contains("exact") && !_loose[n])
            {
                // Read at the node, and given back whatever of the margin this close to the line is
                // more than its share of the distance, since the solve takes the whole margin off.
                double back = Math.Max(0.0, _inside - (ClearPerMm * _near[n]));
                limits.Top[n] = _columnTop[n] + back;
                limits.Bottom[n] = _columnBottom[n] - back;
            }
            else if (!_loose[n])
            {
                // The skins stay as the grid has them, over the cells round the node, so that no
                // facet crosses one. Only the margin kept clear of them is eased toward the line: the
                // solve takes the whole of it off, so what is not wanted here is given back first.
                double clear = Experiment.Contains("fullmargin") ? _inside : Math.Clamp(ClearPerMm * (_near[n] - cell), LeastClearMm, Math.Max(_inside, LeastClearMm));
                double ease = Math.Max(0.0, _inside - clear);
                bool under = !double.IsPositiveInfinity(limits.Top[n]), over = !double.IsNegativeInfinity(limits.Bottom[n]);
                if (!(under && over) || limits.Top[n] > limits.Bottom[n])
                {
                    if (under) limits.Top[n] += ease;
                    if (over) limits.Bottom[n] -= ease;
                }
            }

            if (!leaning || _near[n] >= _reach) continue;

            double weight = _near[n] <= leanFrom ? 1.0 : 0.5 * (1.0 + Math.Cos(Math.PI * (_near[n] - leanFrom) / (_reach - leanFrom)));
            leanU![n] = weight * gu[n];
            leanV![n] = weight * gv[n];
        }

        return new HeightFieldLimits
        {
            Top = limits.Top, Bottom = limits.Bottom, LeanU = leanU, LeanV = leanV,
            CutLength = cutLength, CutHeight = cutHeight, WallLow = limits.WallLow, WallHigh = limits.WallHigh,
            MouldLow = limits.MouldLow, MouldHigh = limits.MouldHigh, ExitLow = limits.ExitLow, ExitHigh = limits.ExitHigh,
        };
    }

    // ==================================================================== the mesh

    /// <summary>
    /// The solved grid with the chains put into it: their points as vertices at the line's heights and
    /// their segments as edges.
    /// </summary>
    public HeightFieldGrid Mesh(HeightFieldGrid solved)
    {
        int nu = _layout.Nu, nv = _layout.Nv, count = nu * nv;
        double snap = SnapCells * _layout.Cell;
        if (_chains.Count == 0 || Experiment.Contains("nomesh")) return Carrying(solved, solved.Heights, null);
        var triangulation = new HeightFieldTriangulation(nu, nv, _layout.U0, _layout.V0, _layout.Cell);
        var heights = new List<double>(solved.Heights);

        // A node the line passes within a hair of would leave a sliver between them. It is moved onto
        // the line and becomes a point of it; the grid stays whole, since no node moves as far as a
        // sixth of a cell.
        var onSegment = new Dictionary<(int Chain, int Segment), List<(double T, int Node)>>();
        for (int n = 0; n < count; n++)
        {
            if (_near[n] > snap) continue;

            var stations = _chains[_nearChain[n]];
            Station a = stations[_nearSegment[n]], b = stations[(_nearSegment[n] + 1) % stations.Length];
            double t = _nearT[n];
            triangulation.MoveNode(n, a.U + (t * (b.U - a.U)), a.V + (t * (b.V - a.V)));
            heights[n] = a.Z + (t * (b.Z - a.Z));

            var key = (_nearChain[n], _nearSegment[n]);
            if (!onSegment.TryGetValue(key, out var list)) onSegment[key] = list = [];
            list.Add((t, n));
        }

        for (int c = 0; c < _chains.Count; c++)
        {
            var stations = _chains[c];
            var ids = new int[stations.Length];
            for (int k = 0; k < stations.Length; k++)
            {
                ids[k] = triangulation.Insert(stations[k].U, stations[k].V);
                if (ids[k] < 0) continue;
                if (ids[k] == heights.Count) heights.Add(stations[k].Z);
                else heights[ids[k]] = stations[k].Z;
            }

            int segments = _closed[c] ? stations.Length : stations.Length - 1;
            for (int m = 0; m < segments; m++)
            {
                int from = ids[m], to = ids[(m + 1) % stations.Length];
                if (from < 0 || to < 0) continue;

                if (onSegment.TryGetValue((c, m), out var between))
                {
                    between.Sort((x, y) => x.T.CompareTo(y.T));
                    foreach (var (_, node) in between)
                    {
                        if (node == from || node == to) continue;
                        triangulation.Hold(from, node);
                        from = node;
                    }
                }

                triangulation.Hold(from, to);
            }
        }

        triangulation.Relax();
        if (!(triangulation.LeastArea() > 0.0)) return Carrying(solved, solved.Heights, null);

        var mesh = new HeightFieldMesh
        {
            U = new double[triangulation.VertexCount],
            V = new double[triangulation.VertexCount],
            H = [.. heights],
            Triangles = [.. triangulation.Triangles],
        };
        for (int k = 0; k < mesh.U.Length; k++)
        {
            mesh.U[k] = triangulation.U(k);
            mesh.V[k] = triangulation.V(k);
        }

        return Carrying(solved, [.. heights.Take(count)], mesh);
    }

    /// <summary>
    /// Where the finished surface has come out on the wrong side of a skin beside a stretch of line it
    /// carries: over a point of the upper skin, or under one of the lower. Each is given as the place
    /// on the line it is beside, across the axis.
    ///
    /// <para>
    /// The rules that choose what to carry are read off the line and the skins before anything is
    /// solved, and they cannot see everything. A facet that runs from the line to the first node
    /// inside the body is straight, and the skin beside the line is not: where the skin falls away from
    /// the line faster than the facet does, the facet is outside the body under it, and the cut leaves
    /// a flake of mould there that belongs to neither half. This looks at the surface itself, against
    /// every corner, edge and face of the two skins near the line, and what it finds is left to the
    /// grid on a second solve.
    /// </para>
    /// </summary>
    public List<(double U, double V)> Astray(HeightFieldGrid meshed, IMesh body, byte[] skins)
    {
        var found = new List<(double U, double V)>();
        if (meshed.Mesh is not { } mesh || _chains.Count == 0) return found;

        int nu = _layout.Nu, nv = _layout.Nv;
        double cell = _layout.Cell, u0 = _layout.U0, v0 = _layout.V0, reach = AstrayReachCells * cell;

        // The facets by the cells they lie over, for the cells near the line only.
        var over = new Dictionary<int, List<int>>();
        for (int t = 0; (3 * t) + 2 < mesh.Triangles.Length; t++)
        {
            int a = mesh.Triangles[3 * t], b = mesh.Triangles[(3 * t) + 1], c = mesh.Triangles[(3 * t) + 2];
            int i0 = Math.Max(0, (int)Math.Floor((Math.Min(mesh.U[a], Math.Min(mesh.U[b], mesh.U[c])) - u0) / cell));
            int i1 = Math.Min(nu - 2, (int)Math.Floor((Math.Max(mesh.U[a], Math.Max(mesh.U[b], mesh.U[c])) - u0) / cell));
            int j0 = Math.Max(0, (int)Math.Floor((Math.Min(mesh.V[a], Math.Min(mesh.V[b], mesh.V[c])) - v0) / cell));
            int j1 = Math.Min(nv - 2, (int)Math.Floor((Math.Max(mesh.V[a], Math.Max(mesh.V[b], mesh.V[c])) - v0) / cell));
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    int corner = (j * nu) + i;
                    if (_near[corner] > reach + cell && _near[corner + 1] > reach + cell
                        && _near[corner + nu] > reach + cell && _near[corner + nu + 1] > reach + cell) continue;

                    if (!over.TryGetValue(corner, out var list)) over[corner] = list = [];
                    list.Add(t);
                }
        }

        void Check(Vector3 point, byte skin, double facingCos)
        {
            double u = point.Dot(_layout.U), v = point.Dot(_layout.V);
            int i = (int)Math.Floor((u - u0) / cell), j = (int)Math.Floor((v - v0) / cell);
            if (i < 0 || j < 0 || i > nu - 2 || j > nv - 2) return;

            int node = ((j + ((v - v0) - (j * cell) > 0.5 * cell ? 1 : 0)) * nu) + i + ((u - u0) - (i * cell) > 0.5 * cell ? 1 : 0);
            if (_near[node] > reach || !over.TryGetValue((j * nu) + i, out var facets)) return;

            foreach (int t in facets)
            {
                int a = mesh.Triangles[3 * t], b = mesh.Triangles[(3 * t) + 1], c = mesh.Triangles[(3 * t) + 2];
                double area = ((mesh.U[b] - mesh.U[a]) * (mesh.V[c] - mesh.V[a])) - ((mesh.V[b] - mesh.V[a]) * (mesh.U[c] - mesh.U[a]));
                if (Math.Abs(area) < 1e-12) continue;

                double wa = (((mesh.U[b] - u) * (mesh.V[c] - v)) - ((mesh.V[b] - v) * (mesh.U[c] - u))) / area;
                double wb = (((mesh.U[c] - u) * (mesh.V[a] - v)) - ((mesh.V[c] - v) * (mesh.U[a] - u))) / area;
                double wc = 1.0 - wa - wb;
                if (wa < -1e-9 || wb < -1e-9 || wc < -1e-9) continue;

                double h = (wa * mesh.H[a]) + (wb * mesh.H[b]) + (wc * mesh.H[c]), z = point.Dot(_layout.Axis);
                double wrong = skin == HeightFieldParting.Top ? h - z : z - h;
                if (wrong > 0.01) AstrayLog?.Invoke(point, wrong, facingCos, skin);
                bool faces = skin == HeightFieldParting.Top ? facingCos > AstrayFacing : facingCos < -AstrayFacing;
                if (faces && wrong > AstrayMm)
                {
                    var stations = _chains[_nearChain[node]];
                    Station from = stations[_nearSegment[node]], to = stations[(_nearSegment[node] + 1) % stations.Length];
                    found.Add((from.U + (_nearT[node] * (to.U - from.U)), from.V + (_nearT[node] * (to.V - from.V))));
                }

                return;
            }
        }

        var vs = body.Vertices;
        var ts = body.Triangles;
        for (int f = 0; (3 * f) + 2 < ts.Length; f++)
        {
            if (skins[f] != HeightFieldParting.Top && skins[f] != HeightFieldParting.Bottom) continue;

            // Only skin that faces the surface can have mould shut in between it and the surface: the
            // upper skin where it faces up the axis, the lower where it faces down. Under a lip that
            // overhangs the line the surface is over upper skin that faces down, and the mould there
            // is open to the rest of its half.
            Vector3 a = vs[ts[3 * f]], b = vs[ts[(3 * f) + 1]], c = vs[ts[(3 * f) + 2]];
            var normal = (b - a).Cross(c - a);
            double facing = normal.Length < 1e-12 ? 0.0 : normal.Dot(_layout.Axis) / normal.Length;

            Check(a, skins[f], facing);
            Check(b, skins[f], facing);
            Check(c, skins[f], facing);
            Check((a + b) * 0.5, skins[f], facing);
            Check((b + c) * 0.5, skins[f], facing);
            Check((c + a) * 0.5, skins[f], facing);
            Check((a + b + c) / 3.0, skins[f], facing);
        }

        return found;
    }

    private HeightFieldGrid Carrying(HeightFieldGrid solved, double[] heights, HeightFieldMesh? mesh) => new()
    {
        Axis = solved.Axis, U = solved.U, V = solved.V, U0 = solved.U0, V0 = solved.V0,
        Cell = solved.Cell, Nu = solved.Nu, Nv = solved.Nv, Heights = heights, Mesh = mesh,
        LineCarriedMm = mesh is null ? 0.0 : Length.Carried, LineLengthMm = Length.Whole,
    };

    // ==================================================================== shared

    /// <summary>
    /// Calls <paramref name="visit"/> with the face, the node and the height for every face of a mesh
    /// over every grid node it stands over.
    /// </summary>
    internal static void OverNodes(IMesh mesh, HeightFieldGrid grid, Action<int, int, double> visit)
    {
        var vs = mesh.Vertices;
        var ts = mesh.Triangles;
        double cell = grid.Cell;
        for (int f = 0; (3 * f) + 2 < ts.Length; f++)
        {
            Vector3 a = vs[ts[3 * f]], b = vs[ts[(3 * f) + 1]], c = vs[ts[(3 * f) + 2]];
            double au = a.Dot(grid.U), av = a.Dot(grid.V), bu = b.Dot(grid.U), bv = b.Dot(grid.V), cu = c.Dot(grid.U), cv = c.Dot(grid.V);
            double area = ((bu - au) * (cv - av)) - ((bv - av) * (cu - au));
            if (Math.Abs(area) < 1e-12) continue;

            int i0 = Math.Max(0, (int)Math.Ceiling((Math.Min(au, Math.Min(bu, cu)) - grid.U0) / cell));
            int i1 = Math.Min(grid.Nu - 1, (int)Math.Floor((Math.Max(au, Math.Max(bu, cu)) - grid.U0) / cell));
            int j0 = Math.Max(0, (int)Math.Ceiling((Math.Min(av, Math.Min(bv, cv)) - grid.V0) / cell));
            int j1 = Math.Min(grid.Nv - 1, (int)Math.Floor((Math.Max(av, Math.Max(bv, cv)) - grid.V0) / cell));
            if (i0 > i1 || j0 > j1) continue;

            double az = a.Dot(grid.Axis), bz = b.Dot(grid.Axis), cz = c.Dot(grid.Axis);
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    double x = grid.U0 + (i * cell), y = grid.V0 + (j * cell);
                    double wa = (((bu - x) * (cv - y)) - ((bv - y) * (cu - x))) / area;
                    double wb = (((cu - x) * (av - y)) - ((cv - y) * (au - x))) / area;
                    double wc = 1.0 - wa - wb;
                    if (wa < -1e-9 || wb < -1e-9 || wc < -1e-9) continue;
                    visit(f, (j * grid.Nu) + i, (wa * az) + (wb * bz) + (wc * cz));
                }
        }
    }

    /// <summary>
    /// The body's outward normal near a point, averaged over the faces round it that face the same
    /// way, and the direction from the upper skin's faces there to the lower skin's.
    /// </summary>
    private sealed class BodyNormals
    {
        private readonly Vector3[] _centre;
        private readonly Vector3[] _normal;
        private readonly byte[] _skins;

        public BodyNormals(IMesh body, byte[] skins)
        {
            var vs = body.Vertices;
            var ts = body.Triangles;
            int faces = ts.Length / 3;
            _centre = new Vector3[faces];
            _normal = new Vector3[faces];
            _skins = skins;
            for (int f = 0; f < faces; f++)
            {
                Vector3 a = vs[ts[3 * f]], b = vs[ts[(3 * f) + 1]], c = vs[ts[(3 * f) + 2]];
                _centre[f] = (a + b + c) / 3.0;
                _normal[f] = (b - a).Cross(c - a) * 0.5;
            }
        }

        public (Vector3 Normal, Vector3 ToLower) At(Vector3 point)
        {
            int nearest = -1;
            double least = double.PositiveInfinity;
            for (int f = 0; f < _centre.Length; f++)
            {
                double d = _centre[f].DistanceSquared(point);
                if (d < least && _normal[f].LengthSquared > 1e-24) { least = d; nearest = f; }
            }

            if (nearest < 0) return (Vector3.Zero, Vector3.Zero);

            // A thin wall has its other side within reach, facing the other way; that side has no say.
            var facing = _normal[nearest].Normalize();
            Vector3 sum = Vector3.Zero, upper = Vector3.Zero, lower = Vector3.Zero;
            double upperWeight = 0.0, lowerWeight = 0.0;
            double reach2 = NormalReachMm * NormalReachMm;
            for (int f = 0; f < _centre.Length; f++)
            {
                double d = _centre[f].DistanceSquared(point);
                if (d > reach2) continue;

                double area = _normal[f].Length;
                if (area < 1e-12 || _normal[f].Dot(facing) < -0.3 * area) continue;

                double weight = Math.Exp(-4.0 * d / reach2);
                sum += _normal[f] * weight;
                if (_skins[f] == HeightFieldParting.Top) { upper += _centre[f] * (area * weight); upperWeight += area * weight; }
                else if (_skins[f] == HeightFieldParting.Bottom) { lower += _centre[f] * (area * weight); lowerWeight += area * weight; }
            }

            var toLower = upperWeight > 0.0 && lowerWeight > 0.0 ? (lower / lowerWeight) - (upper / upperWeight) : Vector3.Zero;
            return (sum.LengthSquared > 1e-24 ? sum.Normalize() : facing, toLower);
        }
    }
}
