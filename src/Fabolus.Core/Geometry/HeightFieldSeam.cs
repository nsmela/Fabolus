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

    /// <summary>
    /// Within this of a chain, in cells, the launch slope is asked for in full; past it, less and less.
    /// One cell is the first row of facets beside the line, which is the edge a half has against its
    /// cavity. Every further millimetre at the full slope lifts the whole face beyond by as much again
    /// and takes it off the thin end of one half, for nothing at the cavity.
    /// </summary>
    private const double RingCells = 1.0;

    /// <summary>
    /// How far short of square to the skin, in degrees, the surface is asked to leave the line. A half
    /// whose edge against the cavity is seventy-five degrees is as sound there as one whose edge is
    /// square, and every degree the surface is tilted is height one half gives up beside the line; so
    /// the tilt asked is the one that leaves seventy-five, and where the skin leaves that already
    /// none is asked.
    ///
    /// <para>
    /// Thirty short was measured beside it (attempt s-07): an edge of sixty leaves a film under a
    /// millimetre thick six tenths of a millimetre wide all along the line, one of seventy-five half
    /// that, and on the measured moulds the skin under a millimetre against the cavity fell by a
    /// further tenth to a third for it, with the face no rougher than a tenth more than untilted.
    /// </para>
    /// </summary>
    private const double SpareDeg = 15.0;

    /// <summary>
    /// Where there is less of the mould than this round a point of the line, in mm, no slope is asked
    /// beside the line there and the nodes beside it are read as they are with none asked. See
    /// <see cref="MouldRoom"/>.
    ///
    /// <para>
    /// A slope asked beside the line needs room. It lifts the face by most of a millimetre on its way
    /// out from the line and gives that back over the next few. Where the line runs two millimetres
    /// under the top of a mould there is none of it to give: the half the face is lifted into has two
    /// millimetres over the line to begin with, and where it was 1.2 mm thick at its thin end it was
    /// left with 0.2 (chin in a mould with a wall of two, attempt s-07). With fifteen millimetres of
    /// wall the same lift is not seen.
    /// </para>
    /// </summary>
    internal const double LeastRoomMm = 4.0;

    /// <summary>
    /// How far the line's direction has to lean toward a cell's other diagonal before the cell is
    /// split along it, as half the sine of twice the angle between the line and a row of the grid: a
    /// line within three degrees of a row or a column is as near one diagonal as the other, and the
    /// cell is left as it is.
    /// </summary>
    private const double TurnFrom = 0.05;

    /// <summary>With this much of the mould round a point of the line, in mm, or more, the slope is asked in full; between <see cref="LeastRoomMm"/> and this, in part.</summary>
    internal const double FullRoomMm = 10.0;

    /// <summary>
    /// The mould as the nodes see it, for telling how much of it there is round a point of the line:
    /// how far each node is from the mould's edge across the axis, in cells and counted no further
    /// than <see cref="FullRoomMm"/>, and the mould's lowest and highest height over each node. The
    /// room at a point of the line is the least of three: across the axis to the mould's edge, up
    /// the axis to its top, down the axis to its bottom.
    /// </summary>
    internal sealed record MouldRoom(double[] AwayCells, double[] Low, double[] High);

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

    private readonly record struct Spot(double U, double V, double Z, Vector3 World);

    private readonly record struct Station(double U, double V, double Z, double Gu, double Gv);

    private readonly HeightFieldGrid _layout;
    private readonly double _inside;
    private readonly double _reach;
    private readonly double _back;
    private readonly bool _launching;
    private readonly double _runU;
    private readonly double _runV;
    private readonly List<Station[]> _chains = [];
    private readonly List<bool> _closed = [];
    private readonly bool[] _loose;
    private readonly double[] _columnTop;
    private readonly double[] _columnBottom;

    private readonly double[] _near;
    private readonly int[] _nearChain;
    private readonly int[] _nearSegment;
    private readonly double[] _nearT;
    private readonly bool[] _tilted;

    /// <summary>How much of the line, in mm across the axis, is carried exactly, and how much there is.</summary>
    public (double Carried, double Whole) Length { get; private set; }

    private HeightFieldSeam(HeightFieldGrid layout, HeightFieldOptions options, double runU, double runV)
    {
        _layout = layout;
        (_runU, _runV) = (runU, runV);
        _inside = Math.Max(options.InsideMm, 0.0);
        _reach = Math.Max(options.LaunchReachMm, 0.0);
        _back = Math.Max(options.LaunchBackMm, 0.0);
        _launching = options.LaunchDeg > 0.0;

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
        _tilted = new bool[count];
    }

    /// <param name="runU">The slope the surface runs at wherever nothing bends it, as its rise per mm along U - see <see cref="HeightFieldLimits.RunU"/>.</param>
    /// <param name="runV">The same along V.</param>
    public static HeightFieldSeam Prepare(
        PartingLine line, IMesh body, byte[] skins, HeightFieldGrid layout, HeightFieldOptions options,
        double runU = 0.0, double runV = 0.0)
    {
        var seam = new HeightFieldSeam(layout, options, runU, runV);
        OverNodes(body, layout, (face, node, z) =>
        {
            if (skins[face] == HeightFieldParting.Top) seam._columnTop[node] = Math.Min(seam._columnTop[node], z);
            else if (skins[face] == HeightFieldParting.Bottom) seam._columnBottom[node] = Math.Max(seam._columnBottom[node], z);
        });

        seam.Trace(line, body, skins, Math.Clamp(options.LaunchDeg, 0.0, 80.0));
        return seam;
    }

    // ==================================================================== the chains

    private void Trace(PartingLine line, IMesh body, byte[] skins, double launchDeg)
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
        for (int a = 0; a < loops.Count; a++)
        {
            var spots = loops[a];
            int n = spots.Count;
            var clash = new bool[n];
            for (int k = 0; k < n; k++)
                clash[k] = buried[a][k] || Clashes(loops, a, k, reach, 0.5 * least);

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

            // The launch slope at every point as the skin there asks for it.
            var cross = new double[n];
            if (normals is not null)
                for (int k = 0; k < n; k++)
                    cross[k] = CrossSlope(spots, k, normals, steepest);

            if (all)
            {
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
    /// The slope across the line, to its left seen from up the axis, that the surface is asked to
    /// leave the body at: <see cref="SpareDeg"/> short of the slope of the plane through the line's
    /// direction and the skin's normal, which is the one that leaves square to the skin. No more than
    /// <paramref name="steepest"/> either way, and none where the skin stands within
    /// <see cref="SpareDeg"/> of square to a level surface already.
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
        double square = Math.Abs(across) < 1e-9 ? 0.5 * Math.PI : Math.Atan(Math.Abs(rise / across));
        double needed = Math.Min(Math.Tan(Math.Max(square - (SpareDeg * Math.PI / 180.0), 0.0)), steepest);

        // What the surface has across the line with nothing asked: the slope of the plane it runs
        // along. Where that is as much as is needed, or more, it is what is asked, which is nothing.
        double left = (-_runU * tv) + (_runV * tu);

        // Which way it tilts: up toward the side the lower skin is on, since that is the skin it has to
        // pass over. The normal says the same wherever the skin stands up enough to say anything, and
        // where the skin lies nearly level across the line the normal's lean is noise and this is not.
        double toLower = (-lowerSide.Dot(_layout.U) * tv) + (lowerSide.Dot(_layout.V) * tu);
        if (Math.Abs(toLower) < 1e-6)
        {
            if (Math.Abs(across) < 1e-9) return left;
            toLower = rise / across;
        }

        return toLower > 0.0 ? Math.Max(left, needed) : Math.Min(left, -needed);
    }

    /// <summary>
    /// A chain's points with the slope asked of the surface at each: the line's own climb along it and
    /// the launch across it.
    ///
    /// <para>
    /// Both are taken a point at a time. Averaging them along the chain first was tried, over two,
    /// four and eight millimetres, on a faired line and on one that was not: the face beside the line
    /// was no smoother for it by any measure (attempt s-07). The ribs it was meant for came from the
    /// nodes beside the line being held level against the slope asked of them - see <see cref="Beside"/>.
    /// </para>
    /// </summary>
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
    /// <param name="cells">The skins a cell at a time, as they are without the line: needed to ask a slope at the line, and not otherwise.</param>
    /// <param name="room">The mould round the line; null when there is no mould to run out of.</param>
    internal HeightFieldLimits Hold(HeightFieldLimits limits, HeightFieldParting.SkinCells? cells = null, MouldRoom? room = null)
    {
        int nu = _layout.Nu, nv = _layout.Nv, count = nu * nv;
        double cell = _layout.Cell, u0 = _layout.U0, v0 = _layout.V0;
        double snap = SnapCells * cell, band = Math.Max(_reach, BandCells * cell);
        double leanFrom = RingCells * cell;
        bool leaning = _reach > leanFrom;

        // The cells a carried stretch of the line passes through, when a slope is asked beside it.
        var crossed = leaning && _launching && cells is not null ? new bool[(nu - 1) * (nv - 1)] : null;

        var gu = new double[count];
        var gv = new double[count];
        var cutLength = new double[4 * count];
        var cutHeight = new double[4 * count];

        void Cut(int node, int link, double length, double height)
        {
            if (node < 0 || node >= count || length <= 0.0) return;
            int at = (4 * node) + link;
            if (cutLength[at] > 0.0 && cutLength[at] <= length) return;
            cutLength[at] = Math.Max(length, 0.05);
            cutHeight[at] = height;
        }

        for (int c = 0; c < _chains.Count; c++)
        {
            var stations = _chains[c];
            int segments = _closed[c] ? stations.Length : stations.Length - 1;
            for (int m = 0; m < segments; m++)
            {
                Station a = stations[m], b = stations[(m + 1) % stations.Length];
                double du = b.U - a.U, dv = b.V - a.V, len2 = (du * du) + (dv * dv);

                if (crossed is not null) MarkCrossed(crossed, a, b);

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

        // A node that will be moved onto the line is the line, and the four cells round it touch it
        // there. The skins are divided along faces of the body and the line is not, so a cell that
        // touches the line at a corner can hold a sliver of the skin from the other side of it.
        if (crossed is not null)
            for (int n = 0; n < count; n++)
            {
                if (_near[n] > snap) continue;

                int i = n % nu, j = n / nu;
                for (int cj = Math.Max(j - 1, 0); cj <= Math.Min(j, nv - 2); cj++)
                    for (int ci = Math.Max(i - 1, 0); ci <= Math.Min(i, nu - 2); ci++)
                        crossed[(cj * (nu - 1)) + ci] = true;
            }

        var leanU = leaning ? new double[count] : null;
        var leanV = leaning ? new double[count] : null;
        var leanShare = leaning ? new double[count] : null;

        // What the slope lifts the surface by is given back past the reach: a spring to where the
        // surface lies with no slope asked, on every node but those the slope is asked of. A spring
        // of weight w beside links of weight one lets a difference die away over 1/sqrt(w) cells.
        double[]? back = null;
        if (leaning && _launching && _back > 0.0)
        {
            back = new double[count];
            Array.Fill(back, (cell / _back) * (cell / _back));
        }
        var freed = new List<(int Node, double Top, double Bottom)>();
        for (int n = 0; n < count; n++)
        {
            if (_near[n] > band) continue;

            if (_near[n] <= snap)
            {
                // On the line: it will be moved onto it and made a point of it.
                var stations = _chains[_nearChain[n]];
                Station a = stations[_nearSegment[n]], b = stations[(_nearSegment[n] + 1) % stations.Length];
                limits.Top[n] = limits.Bottom[n] = a.Z + (_nearT[n] * (b.Z - a.Z));
            }
            else if (!_loose[n])
            {
                // The skins stay as the grid has them, over the cells round the node, so that no
                // facet crosses one. Only the margin kept clear of them is eased toward the line: the
                // solve takes the whole of it off, so what is not wanted here is given back first.
                double clear = Math.Clamp(ClearPerMm * (_near[n] - cell), LeastClearMm, Math.Max(_inside, LeastClearMm));
                double ease = Math.Max(0.0, _inside - clear);
                bool under = !double.IsPositiveInfinity(limits.Top[n]), over = !double.IsNegativeInfinity(limits.Bottom[n]);
                if (!(under && over) || limits.Top[n] > limits.Bottom[n])
                {
                    if (under) limits.Top[n] += ease;
                    if (over) limits.Bottom[n] -= ease;
                }

                if (crossed is not null && Room(n, room) > 0.0 && Beside(n, crossed, cells!) is { } free)
                {
                    under = !double.IsPositiveInfinity(free.Top);
                    over = !double.IsNegativeInfinity(free.Bottom);
                    if (!(under && over) || free.Top > free.Bottom)
                        free = (under ? free.Top + ease : free.Top, over ? free.Bottom - ease : free.Bottom);
                    freed.Add((n, free.Top, free.Bottom));
                }
            }

            if (!leaning || _near[n] >= _reach) continue;

            double kept = Room(n, room);
            if (kept <= 0.0) continue;

            if (back is not null) back[n] = 0.0;
            double weight = kept * (_near[n] <= leanFrom ? 1.0 : 0.5 * (1.0 + Math.Cos(Math.PI * (_near[n] - leanFrom) / (_reach - leanFrom))));
            leanU![n] = weight * gu[n];
            leanV![n] = weight * gv[n];
            leanShare![n] = weight;
            _tilted[n] = weight > 0.0;
        }

        double[]? finestTop = null, finestBottom = null;
        if (freed.Count > 0)
        {
            finestTop = (double[])limits.Top.Clone();
            finestBottom = (double[])limits.Bottom.Clone();
            foreach (var (node, top, bottom) in freed) (finestTop[node], finestBottom[node]) = (top, bottom);
        }

        return new HeightFieldLimits
        {
            Top = limits.Top, Bottom = limits.Bottom, FinestTop = finestTop, FinestBottom = finestBottom,
            LeanU = leanU, LeanV = leanV, LeanShare = leanShare, Back = back,
            CutLength = cutLength, CutHeight = cutHeight,
            MouldLow = limits.MouldLow, MouldHigh = limits.MouldHigh, RunU = limits.RunU, RunV = limits.RunV,
        };
    }

    /// <summary>
    /// How much of what is asked beside the line is asked at a node, from none to all of it: by how
    /// much of the mould there is round the point of the line the node is nearest
    /// (<see cref="LeastRoomMm"/>). Every node beside one point of the line has the same answer.
    /// </summary>
    private double Room(int node, MouldRoom? room)
    {
        if (room is null) return 1.0;

        var stations = _chains[_nearChain[node]];
        Station a = stations[_nearSegment[node]], b = stations[(_nearSegment[node] + 1) % stations.Length];
        double t = _nearT[node], cell = _layout.Cell;
        int i = Math.Clamp((int)Math.Round((a.U + (t * (b.U - a.U)) - _layout.U0) / cell), 0, _layout.Nu - 1);
        int j = Math.Clamp((int)Math.Round((a.V + (t * (b.V - a.V)) - _layout.V0) / cell), 0, _layout.Nv - 1);
        int at = (j * _layout.Nu) + i;
        double z = a.Z + (t * (b.Z - a.Z));
        double least = Math.Min(room.AwayCells[at] * cell, Math.Min(room.High[at] - z, z - room.Low[at]));
        return Math.Clamp((least - LeastRoomMm) / (FullRoomMm - LeastRoomMm), 0.0, 1.0);
    }

    /// <summary>Marks every cell the stretch of a chain from one station to the next passes through.</summary>
    private void MarkCrossed(bool[] crossed, Station a, Station b)
    {
        int nu = _layout.Nu, nv = _layout.Nv;
        double cell = _layout.Cell;
        double x0 = (a.U - _layout.U0) / cell, y0 = (a.V - _layout.V0) / cell;
        double dx = ((b.U - _layout.U0) / cell) - x0, dy = ((b.V - _layout.V0) / cell) - y0;

        // Where it crosses a line of the grid, either way; between two crossings it is in one cell.
        var cuts = new List<double> { 0.0, 1.0 };
        if (Math.Abs(dx) > 1e-12)
            for (int i = (int)Math.Ceiling(Math.Min(x0, x0 + dx)); i <= (int)Math.Floor(Math.Max(x0, x0 + dx)); i++)
                cuts.Add(Math.Clamp((i - x0) / dx, 0.0, 1.0));
        if (Math.Abs(dy) > 1e-12)
            for (int j = (int)Math.Ceiling(Math.Min(y0, y0 + dy)); j <= (int)Math.Floor(Math.Max(y0, y0 + dy)); j++)
                cuts.Add(Math.Clamp((j - y0) / dy, 0.0, 1.0));
        cuts.Sort();

        for (int k = 0; k + 1 < cuts.Count; k++)
        {
            double t = 0.5 * (cuts[k] + cuts[k + 1]);
            int ci = (int)Math.Floor(x0 + (t * dx)), cj = (int)Math.Floor(y0 + (t * dy));
            if (ci >= 0 && cj >= 0 && ci < nu - 1 && cj < nv - 1) crossed[(cj * (nu - 1)) + ci] = true;
        }
    }

    /// <summary>
    /// The limits of a node beside a carried stretch of the line, read on its own side of the line: the
    /// skins straight over and under the node itself, and over the cells round it that the line does
    /// not pass through. Null for a node none of whose cells the line passes through, which has
    /// nothing of the line in its limits to begin with.
    ///
    /// <para>
    /// As the grid reads them, the limits of every corner of a cell the line passes through take in
    /// both skins and the line itself, and where the skin lies nearly level across the line that is a
    /// ceiling and a floor at the line's own height: the corner is held there, and the surface leaves
    /// the line level for its first cell whatever slope is asked of it. That first cell is the edge a
    /// half has against its cavity. The line is an edge of the mesh, so no facet beside it reaches
    /// across to the skin on the other side, and the corner need only keep clear of what is on its own.
    /// </para>
    /// </summary>
    private (double Top, double Bottom)? Beside(int node, bool[] crossed, HeightFieldParting.SkinCells cells)
    {
        int nu = _layout.Nu, nv = _layout.Nv, i = node % nu, j = node / nu;
        double top = _columnTop[node], bottom = _columnBottom[node];
        bool any = false;
        for (int dj = -1; dj <= 0; dj++)
            for (int di = -1; di <= 0; di++)
            {
                int ci = i + di, cj = j + dj;
                if (ci < 0 || cj < 0 || ci >= nu - 1 || cj >= nv - 1) continue;

                int c = (cj * (nu - 1)) + ci;
                if (crossed[c]) { any = true; continue; }

                top = Math.Min(top, cells.Top[c]);
                bottom = Math.Max(bottom, cells.Bottom[c]);
            }

        return any ? (top, bottom) : null;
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
        if (_chains.Count == 0) return Carrying(solved, solved.Heights, null);
        var triangulation = new HeightFieldTriangulation(nu, nv, _layout.U0, _layout.V0, _layout.Cell);
        var heights = new List<double>(solved.Heights);
        AlongTheLine(triangulation);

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
    /// Splits every cell a slope is asked over along the diagonal nearer the line's direction.
    ///
    /// <para>
    /// Beside the line the tilted surface is the line carried outward: straight along the line, and
    /// bent across it where the tilt eases out. A cell split along the diagonal that runs with the
    /// line has that edge in the surface. Split along the other it is folded across the bend, and with
    /// every cell of the grid split the same way the face beside the line was toothed wherever the
    /// line ran against the diagonal and smooth where it ran with it (attempt s-07). Where no slope
    /// is asked nothing changes.
    /// </para>
    /// </summary>
    private void AlongTheLine(HeightFieldTriangulation triangulation)
    {
        int nu = _layout.Nu, nv = _layout.Nv;
        for (int j = 0; j + 1 < nv; j++)
            for (int i = 0; i + 1 < nu; i++)
            {
                int nearest = -1;
                foreach (int n in new[] { (j * nu) + i, (j * nu) + i + 1, ((j + 1) * nu) + i, ((j + 1) * nu) + i + 1 })
                    if (nearest < 0 || _near[n] < _near[nearest]) nearest = n;
                if (!_tilted[nearest]) continue;

                var stations = _chains[_nearChain[nearest]];
                Station a = stations[_nearSegment[nearest]], b = stations[(_nearSegment[nearest] + 1) % stations.Length];
                double du = b.U - a.U, dv = b.V - a.V;

                // The grid's own diagonal runs up to the right. Turned where the line runs down to the right.
                if (du * dv < -TurnFrom * ((du * du) + (dv * dv))) triangulation.TurnCell(i, j);
            }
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
