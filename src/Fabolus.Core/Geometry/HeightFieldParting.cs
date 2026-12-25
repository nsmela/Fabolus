using BasicResults;
using System.Collections.Immutable;
using GeometryEngine.Core.Geometry;

namespace Fabolus.Core.Geometry;

/// <summary>What the height-field parting surface is asked for - see <see cref="HeightFieldParting"/>.</summary>
public sealed record HeightFieldOptions
{
    /// <summary>Spacing of the grid the surface is solved and meshed on, in mm.</summary>
    public double CellMm { get; init; } = 1.0;

    /// <summary>
    /// The slope, in degrees off level, past which steepness is charged heavily. Below it the surface
    /// is a plain membrane; a climb that would go past it is spread out over more of the face instead,
    /// as far as what the surface is held to allows. 90 and above charges nothing.
    /// </summary>
    public double MaxSlopeDeg { get; init; } = 90.0;

    /// <summary>
    /// Whether the surface is held to the parting line and inside the body's two skins however steep
    /// that makes it. Off, the hold is limited to the pull of a bend at <see cref="MaxSlopeDeg"/>, so
    /// where holding on would be steeper the surface lets go and cuts across the body there: the halves
    /// then part off the line that was traced.
    /// </summary>
    public bool HoldLine { get; init; } = true;

    /// <summary>
    /// How far above or below the parting line's height at the nearest point of the line a node beside
    /// it may sit, in mm; null for no closer than the range of heights the line has within a cell of
    /// the node, which is the loosest the hold gets.
    ///
    /// <para>
    /// Null lets the surface round off what the line does within a cell - its jitter, and the corners
    /// of a climb - so the mating face is a little flatter and the body is parted a little off the
    /// line. Zero holds the surface to the line itself: the body is parted on it, and the face beside
    /// it is exactly as steep as the line.
    /// </para>
    /// </summary>
    public double? LineToleranceMm { get; init; }

    /// <summary>
    /// How far inside the body the surface keeps from the skin it runs under or over, in mm, wherever
    /// the body is thick enough to allow it. What stops the surface lying along a flat face.
    /// </summary>
    public double InsideMm { get; init; } = 0.5;

    public static HeightFieldOptions Default { get; } = new();
}

/// <summary>
/// A parting surface as heights over a regular grid across the axis: node (i, j) sits at
/// <c>U0 + i * Cell</c>, <c>V0 + j * Cell</c> in the plane and <c>Heights[j * Nu + i]</c> along the axis.
/// </summary>
public sealed class HeightFieldGrid
{
    public required Vector3 Axis { get; init; }
    public required Vector3 U { get; init; }
    public required Vector3 V { get; init; }
    public required double U0 { get; init; }
    public required double V0 { get; init; }
    public required double Cell { get; init; }
    public required int Nu { get; init; }
    public required int Nv { get; init; }
    public required double[] Heights { get; init; }

    public Vector3 Point(int i, int j, double height) =>
        (U * (U0 + (i * Cell))) + (V * (V0 + (j * Cell))) + (Axis * height);

    public Vector3 World(double u, double v, double height) => (U * u) + (V * v) + (Axis * height);

    /// <summary>
    /// The surface's height over a point of the plane, on the triangles it is meshed with: each cell is
    /// split along the diagonal from its (i, j) corner to its (i+1, j+1) corner.
    /// </summary>
    public double HeightAt(double u, double v)
    {
        double fi = (u - U0) / Cell, fj = (v - V0) / Cell;
        int i = Math.Clamp((int)Math.Floor(fi), 0, Nu - 2);
        int j = Math.Clamp((int)Math.Floor(fj), 0, Nv - 2);
        double s = Math.Clamp(fi - i, 0.0, 1.0), t = Math.Clamp(fj - j, 0.0, 1.0);

        double a = Heights[(j * Nu) + i], b = Heights[(j * Nu) + i + 1];
        double c = Heights[((j + 1) * Nu) + i + 1], d = Heights[((j + 1) * Nu) + i];
        return s >= t
            ? a + (s * (b - a)) + (t * (c - b))
            : a + (s * (c - d)) + (t * (d - a));
    }
}

/// <summary>
/// What a height-field surface has to stay between, a grid node at a time: under <see cref="Top"/> and
/// over <see cref="Bottom"/>, each taken over everything within a cell of the node so that it holds for
/// the facets between nodes too. Positive infinity in <see cref="Top"/> and negative infinity in
/// <see cref="Bottom"/> where there is no limit.
///
/// <para>
/// Where a node's ceiling is below its floor the two cannot both be met, and the surface is taken
/// anywhere between them: that is how a parting line is expressed, as a ceiling and a floor at the
/// same height, and it is also what an overhang looks like. Any source of limits will do. The one here
/// reads them off the body's two skins and the line (<see cref="HeightFieldParting.LimitsFromLine"/>).
/// </para>
/// </summary>
public sealed class HeightFieldLimits
{
    public required double[] Top { get; init; }
    public required double[] Bottom { get; init; }
}

/// <summary>
/// The parting surface as a height field over the plane across the axis: one height at every point of
/// the mould's footprint, so the two halves it divides the mould into can always be slid apart along
/// the axis. See <c>PartingMeshSweep.HeightField</c>.
///
/// <para>
/// Every other sweep builds a flange outward from the line and then has to be checked for the three
/// ways it can lock the halves together: a face turned past vertical, the flange lying over itself,
/// and halves that overlap when pulled. A height field cannot do any of them. The half above the
/// surface and the half below it are separated by a graph, and sliding one along the axis only moves
/// it further from the other.
/// </para>
///
/// <para>
/// The surface is found, not swept. The parting line divides the body's surface into two skins, the
/// one the upper half is cast against and the one the lower half is. Over every grid node the surface
/// has to stay under the first and over the second, which inside the body's footprint keeps it inside
/// the body and at the rim brings it through the line. Everywhere those leave it free - the whole of
/// the mating face - it is the membrane stretched between them: the surface of least slope energy,
/// which has no ripple of its own to add.
/// </para>
///
/// <para>
/// Where the line climbs steeply the surface has to climb with it, and that is the one thing a height
/// field cannot flatten without leaving the line. Two options say what is done about it.
/// <see cref="HeightFieldOptions.MaxSlopeDeg"/> charges slope past a limit heavily, which spreads a
/// climb over more of the face but cannot remove one the line itself makes. Turning
/// <see cref="HeightFieldOptions.HoldLine"/> off is the trade made explicit: the pull holding the
/// surface to the line and the skins is limited to what a bend at that slope exerts, so the surface
/// lets go where holding on would be steeper and cuts across the body there instead.
/// </para>
/// </summary>
public static class HeightFieldParting
{
    public static readonly Error LineDoesNotDivideBody = new("Geometry.HeightFieldLineDoesNotDivideBody",
        "The parting line does not divide the body's surface into two skins, so there is no upper and lower " +
        "side for a parting surface to run between. Trace a line that closes round the body.");

    public static readonly Error NotAHeightFieldSurface = new("Geometry.NotAHeightFieldSurface",
        "The parting surface is not the grid the height-field sweep builds, so it cannot be cut with as one. " +
        "Rebuild the parting mesh with the height-field sweep.");

    /// <summary>What an edge between two nodes inside the body weighs against one on the mating face.</summary>
    private const double CavityWeight = 1e-3;

    /// <summary>How much more a slope past the limit is charged than one under it.</summary>
    private const double OverLimitStiffness = 50.0;

    /// <summary>The most nodes the grid is allowed; past it the cell is enlarged rather than the solve refused.</summary>
    private const int MaxNodes = 600_000;

    /// <summary>The coarsest grid the solve starts on, in cells of the finest. A power of two.</summary>
    private const int CoarsestStride = 16;

    private const byte None = 0, Top = 1, Bottom = 2;

    public static (Vector3 U, Vector3 V) Frame(Vector3 axis)
    {
        var seed = Math.Abs(axis.Dot(Vector3.UnitY)) < 0.9 ? Vector3.UnitY : Vector3.UnitX;
        var u = seed.Cross(axis).Normalize();
        return (u, axis.Cross(u));
    }

    /// <summary>The surface as a mesh - see <see cref="Solve"/> and <see cref="Surface"/>.</summary>
    public static Result<IMesh> Build(
        IGeometryEngine engine, PartingLine line, IMesh body, IMesh? mould, Vector3 axis, HeightFieldOptions options)
    {
        var grid = Solve(engine, line, body, mould, axis, options);
        return grid.IsFailure ? grid.Error : Surface(engine, grid.Value);
    }

    /// <summary>
    /// Solves the surface's heights over a grid covering the mould's footprint - the body's, when there
    /// is no mould - between the limits the parting line and the body's two skins set.
    /// </summary>
    /// <param name="axis">The axis the surface is a height field over. Taken as given, never fitted here.</param>
    public static Result<HeightFieldGrid> Solve(
        IGeometryEngine engine, PartingLine line, IMesh body, IMesh? mould, Vector3 axis, HeightFieldOptions options)
    {
        if (body is null || body.IsEmpty) return MeshErrors.NullSource;
        if (line is null || !line.IsValid) return MeshErrors.InvalidPartingLine;
        if (axis.LengthSquared < 1e-18) return MeshErrors.InvalidPullDirection;

        var layout = Layout(body, mould, axis, options.CellMm);
        var limits = LimitsFromLine(engine, layout, body, line, options.LineToleranceMm);
        if (limits.IsFailure) return limits.Error;

        double start = line.Loops.SelectMany(l => l).Average(p => p.Dot(layout.Axis));
        return Solve(layout, limits.Value, options, start);
    }

    /// <summary>
    /// The grid the surface is solved on, with every height at zero: over everything the tools have to
    /// cut and a little past it, padded to a whole number of the coarsest cells the solve starts from.
    /// </summary>
    public static HeightFieldGrid Layout(IMesh body, IMesh? mould, Vector3 axis, double cellMm)
    {
        axis = axis.Normalize();
        var (u, v) = Frame(axis);

        bool hasMould = mould is { IsEmpty: false };
        double cell = Math.Max(cellMm, 0.05);
        double minU = double.MaxValue, maxU = double.MinValue, minV = double.MaxValue, maxV = double.MinValue;
        foreach (var p in (hasMould ? mould! : body).Vertices)
        {
            double pu = p.Dot(u), pv = p.Dot(v);
            minU = Math.Min(minU, pu); maxU = Math.Max(maxU, pu);
            minV = Math.Min(minV, pv); maxV = Math.Max(maxV, pv);
        }

        double margin = Math.Max(3.0 * cell, hasMould ? 3.0 : 10.0);
        double spanU = maxU - minU + (2.0 * margin), spanV = maxV - minV + (2.0 * margin);
        cell = Math.Max(cell, Math.Sqrt(spanU * spanV / MaxNodes));

        // Padded to a whole number of the coarsest cells, so every level of the solve is the one above
        // it with every other node dropped.
        int cellsU = RoundUp((int)Math.Ceiling(spanU / cell), CoarsestStride);
        int cellsV = RoundUp((int)Math.Ceiling(spanV / cell), CoarsestStride);

        return new HeightFieldGrid
        {
            Axis = axis, U = u, V = v, Cell = cell, Nu = cellsU + 1, Nv = cellsV + 1,
            U0 = (0.5 * (minU + maxU)) - (0.5 * cellsU * cell),
            V0 = (0.5 * (minV + maxV)) - (0.5 * cellsV * cell),
            Heights = new double[(cellsU + 1) * (cellsV + 1)],
        };
    }

    /// <summary>
    /// The limits the parting line sets: the body's surface divided into two skins along it, the upper
    /// one a ceiling and the lower one a floor - see <see cref="HeightFieldLimits"/>.
    /// </summary>
    /// <param name="lineToleranceMm">See <see cref="HeightFieldOptions.LineToleranceMm"/>.</param>
    public static Result<HeightFieldLimits> LimitsFromLine(
        IGeometryEngine engine, HeightFieldGrid layout, IMesh body, PartingLine line, double? lineToleranceMm = null)
    {
        var skins = Skins(engine, body, line, layout.Axis);
        if (skins.IsFailure) return skins.Error;

        var (top, bottom) = Limits(
            body, line, skins.Value, layout.U, layout.V, layout.Axis, layout.U0, layout.V0, layout.Cell, layout.Nu, layout.Nv);
        if (lineToleranceMm is { } tolerance)
            HoldToLine(
                line, layout.U, layout.V, layout.Axis, layout.U0, layout.V0, layout.Cell, layout.Nu, layout.Nv,
                Math.Max(tolerance, 0.0), top, bottom);

        return new HeightFieldLimits { Top = top, Bottom = bottom };
    }

    /// <summary>
    /// Solves the surface between limits supplied by the caller, on the grid <paramref name="layout"/>
    /// describes. This is the solver with nothing of the body or the line in it, so the limits can come
    /// from anywhere that knows which side of the surface a part of the body belongs on.
    /// </summary>
    /// <param name="start">The height the solve starts from, which is what it stays at wherever nothing limits it.</param>
    public static HeightFieldGrid Solve(
        HeightFieldGrid layout, HeightFieldLimits limits, HeightFieldOptions options, double start)
    {
        double slope = options.MaxSlopeDeg >= 89.999
            ? double.PositiveInfinity
            : Math.Tan(Math.Max(options.MaxSlopeDeg, 1.0) * Math.PI / 180.0);

        var heights = Cascade(
            layout.Nu, layout.Nv, limits.Top, limits.Bottom, layout.Cell, slope, options.HoldLine,
            Math.Max(options.InsideMm, 0.0), start);

        return new HeightFieldGrid
        {
            Axis = layout.Axis, U = layout.U, V = layout.V, U0 = layout.U0, V0 = layout.V0,
            Cell = layout.Cell, Nu = layout.Nu, Nv = layout.Nv, Heights = heights,
        };
    }

    private static int RoundUp(int value, int multiple) => ((Math.Max(value, 1) + multiple - 1) / multiple) * multiple;

    // ==================================================================== the two skins

    /// <summary>
    /// Which skin each face of the body belongs to: the one the upper half is cast against, the one the
    /// lower half is, or neither.
    ///
    /// <para>
    /// The faces the line runs over are a barrier, joined from one point's face to the next by the
    /// shortest chain across shared edges, and the rest are flooded into components across edges. The
    /// two largest by area are the skins, and the one facing more along the axis is the upper. This is
    /// the division <see cref="SkinBisector"/> makes, for the same reason: it needs nothing of the line
    /// but that it closes, where telling the sides apart by height or by facing needs the line to be
    /// the body's silhouette, which a line traced from its rim wall is not.
    /// </para>
    ///
    /// <para>
    /// Barrier faces and any small island the line cuts off belong to neither. The line itself says
    /// where the surface passes between the skins there.
    /// </para>
    /// </summary>
    private static Result<byte[]> Skins(IGeometryEngine engine, IMesh body, PartingLine line, Vector3 axis)
    {
        var vs = body.Vertices;
        var ts = body.Triangles;
        int faces = ts.Length / 3;

        var edgeFaces = new Dictionary<(int, int), List<int>>(ts.Length);
        for (int f = 0; f < faces; f++)
            for (int k = 0; k < 3; k++)
            {
                var key = Edge(ts[(3 * f) + k], ts[(3 * f) + ((k + 1) % 3)]);
                if (!edgeFaces.TryGetValue(key, out var list)) edgeFaces[key] = list = new List<int>(2);
                list.Add(f);
            }

        var centre = new Vector3[faces];
        var area = new double[faces];
        var facing = new double[faces];
        for (int f = 0; f < faces; f++)
        {
            Vector3 a = vs[ts[3 * f]], b = vs[ts[(3 * f) + 1]], c = vs[ts[(3 * f) + 2]];
            centre[f] = (a + b + c) / 3.0;
            var cross = (b - a).Cross(c - a);
            area[f] = 0.5 * cross.Length;
            facing[f] = 0.5 * cross.Dot(axis);
        }

        var index = engine.Spatial.IndexFor(body);
        if (index.IsFailure) return index.Error;

        var barrier = new bool[faces];
        foreach (var loop in line.Loops)
        {
            var at = new int[loop.Count];
            for (int i = 0; i < loop.Count; i++)
            {
                var hit = index.Value.ClosestPoint(loop[i]);
                at[i] = hit.HasValue && hit.Value.Triangle >= 0 && hit.Value.Triangle < faces ? hit.Value.Triangle : -1;
            }

            for (int i = 0; i < loop.Count; i++)
            {
                int from = at[i], to = at[(i + 1) % loop.Count];
                if (from < 0 || to < 0) continue;

                barrier[from] = barrier[to] = true;
                if (from != to)
                    Chain(from, to, (3.0 * loop[i].DistanceTo(loop[(i + 1) % loop.Count])) + 5.0);
            }
        }

        var label = new int[faces];
        Array.Fill(label, -1);
        var areas = new List<double>();
        var facings = new List<double>();
        var stack = new Stack<int>();
        for (int seed = 0; seed < faces; seed++)
        {
            if (barrier[seed] || label[seed] >= 0) continue;

            int id = areas.Count;
            double total = 0.0, faced = 0.0;
            label[seed] = id;
            stack.Push(seed);
            while (stack.Count > 0)
            {
                int f = stack.Pop();
                total += area[f];
                faced += facing[f];
                foreach (int g in Neighbours(f))
                {
                    if (barrier[g] || label[g] >= 0) continue;
                    label[g] = id;
                    stack.Push(g);
                }
            }

            areas.Add(total);
            facings.Add(faced);
        }

        if (areas.Count < 2) return LineDoesNotDivideBody;

        var order = Enumerable.Range(0, areas.Count).OrderByDescending(i => areas[i]).ToList();
        int first = order[0], second = order[1];

        // A line that leaves the second skin a sliver has not divided the body; it has nicked it.
        if (areas[second] < 0.05 * areas[first]) return LineDoesNotDivideBody;

        int upper = facings[first] / areas[first] >= facings[second] / areas[second] ? first : second;
        int lower = upper == first ? second : first;

        var skin = new byte[faces];
        for (int f = 0; f < faces; f++)
            skin[f] = label[f] == upper ? Top : label[f] == lower ? Bottom : None;
        return skin;

        IEnumerable<int> Neighbours(int f)
        {
            for (int k = 0; k < 3; k++)
                foreach (int g in edgeFaces[Edge(ts[(3 * f) + k], ts[(3 * f) + ((k + 1) % 3)])])
                    if (g != f) yield return g;
        }

        void Chain(int from, int to, double reach)
        {
            var cost = new Dictionary<int, double> { [from] = 0.0 };
            var back = new Dictionary<int, int>();
            var queue = new PriorityQueue<int, double>();
            queue.Enqueue(from, 0.0);
            while (queue.TryDequeue(out int f, out double d))
            {
                if (f == to) break;
                if (d > cost[f] || d > reach) continue;
                foreach (int g in Neighbours(f))
                {
                    double next = d + centre[f].DistanceTo(centre[g]);
                    if (cost.TryGetValue(g, out double seen) && seen <= next) continue;
                    cost[g] = next;
                    back[g] = f;
                    queue.Enqueue(g, next);
                }
            }

            for (int f = to; back.ContainsKey(f); f = back[f]) barrier[f] = true;
        }
    }

    private static (int, int) Edge(int a, int b) => a < b ? (a, b) : (b, a);

    // ==================================================================== what the surface must stay between

    /// <summary>
    /// For every node, the lowest the upper skin comes and the highest the lower skin reaches anywhere
    /// within a cell of it - infinite where there is none.
    ///
    /// <para>
    /// Taken over the node's whole neighbourhood rather than straight above and below it, which is what
    /// makes the limit hold for the surface and not only for its nodes: a facet of the mesh lies between
    /// the heights of its corners, and each corner was kept clear of everything over the facet.
    /// </para>
    ///
    /// <para>
    /// The line is laid in as both skins at once, so where it passes the two limits meet at its height
    /// and the surface goes through it. How closely is <see cref="HoldToLine"/>'s to say.
    /// </para>
    /// </summary>
    private static (double[] Top, double[] Bottom) Limits(
        IMesh body, PartingLine line, byte[] skin, Vector3 u, Vector3 v, Vector3 axis,
        double u0, double v0, double cell, int nu, int nv)
    {
        int cu = nu - 1, cv = nv - 1;
        var cellTop = new double[cu * cv];
        var cellBottom = new double[cu * cv];
        Array.Fill(cellTop, double.PositiveInfinity);
        Array.Fill(cellBottom, double.NegativeInfinity);

        var vs = body.Vertices;
        var ts = body.Triangles;
        Span<double> polygon = stackalloc double[3 * MaxCorners];
        Span<double> scratch = stackalloc double[3 * MaxCorners];
        Span<double> pu = stackalloc double[3], pv = stackalloc double[3], pz = stackalloc double[3];

        for (int f = 0; f < skin.Length; f++)
        {
            if (skin[f] == None) continue;

            for (int k = 0; k < 3; k++)
            {
                var p = vs[ts[(3 * f) + k]];
                pu[k] = p.Dot(u); pv[k] = p.Dot(v); pz[k] = p.Dot(axis);
            }

            int i0 = Math.Clamp((int)Math.Floor((Math.Min(pu[0], Math.Min(pu[1], pu[2])) - u0) / cell), 0, cu - 1);
            int i1 = Math.Clamp((int)Math.Floor((Math.Max(pu[0], Math.Max(pu[1], pu[2])) - u0) / cell), 0, cu - 1);
            int j0 = Math.Clamp((int)Math.Floor((Math.Min(pv[0], Math.Min(pv[1], pv[2])) - v0) / cell), 0, cv - 1);
            int j1 = Math.Clamp((int)Math.Floor((Math.Max(pv[0], Math.Max(pv[1], pv[2])) - v0) / cell), 0, cv - 1);

            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        polygon[3 * k] = pu[k]; polygon[(3 * k) + 1] = pv[k]; polygon[(3 * k) + 2] = pz[k];
                    }

                    double left = u0 + (i * cell), low = v0 + (j * cell);
                    int corners = 3;
                    corners = Clip(polygon, corners, scratch, 1.0, 0.0, -left);
                    corners = Clip(scratch, corners, polygon, -1.0, 0.0, left + cell);
                    corners = Clip(polygon, corners, scratch, 0.0, 1.0, -low);
                    corners = Clip(scratch, corners, polygon, 0.0, -1.0, low + cell);
                    if (corners == 0) continue;

                    double least = double.PositiveInfinity, most = double.NegativeInfinity;
                    for (int k = 0; k < corners; k++)
                    {
                        least = Math.Min(least, polygon[(3 * k) + 2]);
                        most = Math.Max(most, polygon[(3 * k) + 2]);
                    }

                    int c = (j * cu) + i;
                    if (skin[f] == Top) cellTop[c] = Math.Min(cellTop[c], least);
                    else cellBottom[c] = Math.Max(cellBottom[c], most);
                }
        }

        foreach (var loop in line.Loops)
            for (int k = 0; k < loop.Count; k++)
            {
                Vector3 p = loop[k], q = loop[(k + 1) % loop.Count];
                int steps = Math.Max(1, (int)Math.Ceiling(p.DistanceTo(q) / (0.25 * cell)));
                for (int s = 0; s <= steps; s++)
                {
                    var at = p.LerpTo(q, (double)s / steps);
                    int i = (int)Math.Floor((at.Dot(u) - u0) / cell), j = (int)Math.Floor((at.Dot(v) - v0) / cell);
                    if (i < 0 || j < 0 || i >= cu || j >= cv) continue;

                    double z = at.Dot(axis);
                    int c = (j * cu) + i;
                    cellTop[c] = Math.Min(cellTop[c], z);
                    cellBottom[c] = Math.Max(cellBottom[c], z);
                }
            }

        var top = new double[nu * nv];
        var bottom = new double[nu * nv];
        for (int j = 0; j < nv; j++)
            for (int i = 0; i < nu; i++)
            {
                double least = double.PositiveInfinity, most = double.NegativeInfinity;
                for (int dj = -1; dj <= 0; dj++)
                    for (int di = -1; di <= 0; di++)
                    {
                        int ci = i + di, cj = j + dj;
                        if (ci < 0 || cj < 0 || ci >= cu || cj >= cv) continue;
                        least = Math.Min(least, cellTop[(cj * cu) + ci]);
                        most = Math.Max(most, cellBottom[(cj * cu) + ci]);
                    }

                top[(j * nu) + i] = least;
                bottom[(j * nu) + i] = most;
            }

        return (top, bottom);
    }

    /// <summary>How far apart along the line, in cells of its footprint, two stretches are before they count as two.</summary>
    private const double OneStretchCells = 4.0;

    /// <summary>
    /// Holds every corner of a cell the line crosses to within <paramref name="tolerance"/> of the
    /// line's height at the point of it nearest that corner, seen along the axis.
    ///
    /// <para>
    /// Laid into the cells, the line only says the surface passes somewhere between the lowest and the
    /// highest it comes within a cell of a node, and where it climbs that is a wide range: the surface
    /// is free to meet the body's skin a fraction of a millimetre off the line anywhere, and more where
    /// the line is steep. Held to the nearest point, a facet whose corners all take their height from
    /// the same stretch of line passes through it to within what the line curves over one cell, and
    /// crosses it level.
    /// </para>
    ///
    /// <para>
    /// Where two separate stretches of line pass within a cell of one node - the line seen along the
    /// axis crossing itself, or two loops one over the other - no single height is on both, and the
    /// node is left free between them as before.
    /// </para>
    /// </summary>
    private static void HoldToLine(
        PartingLine line, Vector3 u, Vector3 v, Vector3 axis, double u0, double v0, double cell, int nu, int nv,
        double tolerance, double[] top, double[] bottom)
    {
        int count = nu * nv;
        var nearest = new double[count];
        Array.Fill(nearest, double.PositiveInfinity);
        var along = new double[count];
        var loopOf = new int[count];
        var low = new double[count];
        var high = new double[count];

        // Twice over the line: first for the nearest point of it to every node, then for whatever
        // other stretch of it passes the node as well.
        for (int pass = 0; pass < 2; pass++)
            for (int l = 0; l < line.Loops.Count; l++)
            {
                var loop = line.Loops[l];
                double round = 0.0;
                for (int k = 0; k < loop.Count; k++)
                {
                    var step = loop[(k + 1) % loop.Count] - loop[k];
                    round += Math.Sqrt((step.Dot(u) * step.Dot(u)) + (step.Dot(v) * step.Dot(v)));
                }

                double travelled = 0.0;
                for (int k = 0; k < loop.Count; k++)
                {
                    Vector3 p = loop[k], q = loop[(k + 1) % loop.Count];
                    double pu = p.Dot(u), pv = p.Dot(v), pz = p.Dot(axis);
                    double du = q.Dot(u) - pu, dv = q.Dot(v) - pv, dz = q.Dot(axis) - pz;
                    double planar = Math.Sqrt((du * du) + (dv * dv));

                    int steps = Math.Max(1, (int)Math.Ceiling(p.DistanceTo(q) / (0.25 * cell)));
                    int lastI = int.MinValue, lastJ = int.MinValue;
                    for (int s = 0; s <= steps; s++)
                    {
                        double f = (double)s / steps;
                        int i = (int)Math.Floor((pu + (f * du) - u0) / cell), j = (int)Math.Floor((pv + (f * dv) - v0) / cell);
                        if (i == lastI && j == lastJ) continue;
                        lastI = i; lastJ = j;
                        if (i < 0 || j < 0 || i >= nu - 1 || j >= nv - 1) continue;

                        for (int corner = 0; corner < 4; corner++)
                        {
                            int ni = i + (corner & 1), nj = j + (corner >> 1);
                            double au = u0 + (ni * cell) - pu, av = v0 + (nj * cell) - pv;
                            double t = planar < 1e-12 ? 0.0 : Math.Clamp(((au * du) + (av * dv)) / (planar * planar), 0.0, 1.0);
                            double offU = au - (t * du), offV = av - (t * dv);
                            double distance = (offU * offU) + (offV * offV);
                            double z = pz + (t * dz), at = travelled + (t * planar);

                            int n = (nj * nu) + ni;
                            if (pass == 0)
                            {
                                if (distance >= nearest[n]) continue;
                                nearest[n] = distance;
                                along[n] = at;
                                loopOf[n] = l;
                                low[n] = high[n] = z;
                            }
                            else
                            {
                                double apart = Math.Abs(at - along[n]);
                                if (loopOf[n] == l && Math.Min(apart, round - apart) <= OneStretchCells * cell) continue;
                                low[n] = Math.Min(low[n], z);
                                high[n] = Math.Max(high[n], z);
                            }
                        }
                    }

                    travelled += planar;
                }
            }

        for (int n = 0; n < count; n++)
        {
            if (double.IsPositiveInfinity(nearest[n])) continue;

            // Never looser than the range the cells already allow, which the nearest point is inside.
            double loosest = Math.Min(top[n], low[n]), highest = Math.Max(bottom[n], high[n]);
            top[n] = Math.Max(loosest, low[n] - tolerance);
            bottom[n] = Math.Min(highest, high[n] + tolerance);
        }
    }

    /// <summary>The most corners a triangle clipped to a triangle or a square can have, with room to spare.</summary>
    private const int MaxCorners = 12;

    /// <summary>
    /// The part of a polygon of (u, v, height) corners where <c>a*u + b*v + c</c> is not negative.
    /// Returns the number of corners written to <paramref name="to"/>.
    /// </summary>
    private static int Clip(ReadOnlySpan<double> from, int corners, Span<double> to, double a, double b, double c)
    {
        int written = 0;
        for (int k = 0; k < corners; k++)
        {
            int n = (k + 1) % corners;
            double pu = from[3 * k], pv = from[(3 * k) + 1], pz = from[(3 * k) + 2];
            double qu = from[3 * n], qv = from[(3 * n) + 1], qz = from[(3 * n) + 2];
            double dp = (a * pu) + (b * pv) + c, dq = (a * qu) + (b * qv) + c;

            if (dp >= 0.0 && written < MaxCorners)
            {
                to[3 * written] = pu; to[(3 * written) + 1] = pv; to[(3 * written) + 2] = pz;
                written++;
            }

            if ((dp >= 0.0) != (dq >= 0.0) && written < MaxCorners)
            {
                double t = dp / (dp - dq);
                to[3 * written] = pu + (t * (qu - pu));
                to[(3 * written) + 1] = pv + (t * (qv - pv));
                to[(3 * written) + 2] = pz + (t * (qz - pz));
                written++;
            }
        }

        return written < 3 ? 0 : written;
    }

    /// <summary>
    /// The heights a node may take, from the two limits over it. Inside a thick body that is the body
    /// less a margin off each skin; inside a thin one, its middle; where the skins cross over - the
    /// upper one lower than the lower one, as at the line and under an overhang - anywhere between them,
    /// since every height there is on the wrong side of one skin by the same total.
    /// </summary>
    private static (double Low, double High) Allowed(double top, double bottom, double inside)
    {
        bool under = !double.IsPositiveInfinity(top), over = !double.IsNegativeInfinity(bottom);
        if (under && over)
        {
            if (top - bottom >= 2.0 * inside) return (bottom + inside, top - inside);
            if (top >= bottom) return (0.5 * (top + bottom), 0.5 * (top + bottom));
            return (top, bottom);
        }

        if (under) return (double.NegativeInfinity, top - inside);
        if (over) return (bottom + inside, double.PositiveInfinity);
        return (double.NegativeInfinity, double.PositiveInfinity);
    }

    // ==================================================================== the solve

    private sealed class Level
    {
        public required int Nu { get; init; }
        public required int Nv { get; init; }
        public required double[] Top { get; init; }
        public required double[] Bottom { get; init; }
        public required double[] Low { get; init; }
        public required double[] High { get; init; }
        public required double[] H { get; init; }
    }

    /// <summary>
    /// Solves coarse to fine: each level starts from the one above it, so the broad shape of the
    /// surface is settled on a grid small enough to settle it quickly and the fine grid only has to
    /// add detail.
    /// </summary>
    private static double[] Cascade(
        int nu, int nv, double[] top, double[] bottom, double cell, double slope, bool held, double inside, double start)
    {
        int stride = CoarsestStride;
        while (stride > 1 && ((nu - 1) / stride < 4 || (nv - 1) / stride < 4)) stride /= 2;

        Level? previous = null;
        for (; stride >= 1; stride /= 2)
        {
            var level = Coarsen(nu, nv, top, bottom, stride, inside);
            if (previous is null) Array.Fill(level.H, start);
            else Prolong(previous, level);

            for (int n = 0; n < level.H.Length; n++)
                level.H[n] = Math.Clamp(level.H[n], level.Low[n], level.High[n]);

            Relax(level, cell * stride, slope, held, stride == 1 ? 800 : 3000);
            previous = level;
        }

        return previous!.H;
    }

    private static Level Coarsen(int nu, int nv, double[] top, double[] bottom, int stride, double inside)
    {
        int cu = ((nu - 1) / stride) + 1, cv = ((nv - 1) / stride) + 1;
        var level = new Level
        {
            Nu = cu, Nv = cv,
            Top = new double[cu * cv], Bottom = new double[cu * cv],
            Low = new double[cu * cv], High = new double[cu * cv], H = new double[cu * cv],
        };

        int back = (stride / 2) - 1 + (stride == 1 ? 1 : 0), ahead = stride / 2;
        for (int cj = 0; cj < cv; cj++)
            for (int ci = 0; ci < cu; ci++)
            {
                double least = double.PositiveInfinity, most = double.NegativeInfinity;
                for (int j = Math.Max(0, (cj * stride) - back); j <= Math.Min(nv - 1, (cj * stride) + ahead); j++)
                    for (int i = Math.Max(0, (ci * stride) - back); i <= Math.Min(nu - 1, (ci * stride) + ahead); i++)
                    {
                        least = Math.Min(least, top[(j * nu) + i]);
                        most = Math.Max(most, bottom[(j * nu) + i]);
                    }

                int n = (cj * cu) + ci;
                level.Top[n] = least;
                level.Bottom[n] = most;
                (level.Low[n], level.High[n]) = Allowed(least, most, inside);
            }

        return level;
    }

    private static void Prolong(Level coarse, Level fine)
    {
        for (int j = 0; j < fine.Nv; j++)
            for (int i = 0; i < fine.Nu; i++)
            {
                int ci = Math.Min(i / 2, coarse.Nu - 1), cj = Math.Min(j / 2, coarse.Nv - 1);
                int ni = Math.Min(ci + (i & 1), coarse.Nu - 1), nj = Math.Min(cj + (j & 1), coarse.Nv - 1);
                fine.H[(j * fine.Nu) + i] = 0.25 * (
                    coarse.H[(cj * coarse.Nu) + ci] + coarse.H[(cj * coarse.Nu) + ni] +
                    coarse.H[(nj * coarse.Nu) + ci] + coarse.H[(nj * coarse.Nu) + ni]);
            }
    }

    /// <summary>
    /// Settles one level: each node in turn is moved to the height that costs least given its
    /// neighbours, back and forth across the grid until nothing moves.
    ///
    /// <para>
    /// What a node pays is a spring to each neighbour, far stiffer past the slope limit when there is
    /// one, and a charge for every millimetre it sits outside its allowed heights. Held, that charge
    /// is unbounded, so the node never leaves them. Not held, it is the pull of a bend at the slope
    /// limit, so a node lets go when holding on would take more than that.
    /// </para>
    ///
    /// <para>
    /// An edge between two nodes inside the body weighs almost nothing. The surface there is cut away
    /// with the cavity, so it should have no say in where the mating face goes.
    /// </para>
    /// </summary>
    private static void Relax(Level level, double spacing, double slope, bool held, int maxSweeps)
    {
        int nu = level.Nu, nv = level.Nv;
        double[] h = level.H, low = level.Low, high = level.High;
        bool limited = !double.IsPositiveInfinity(slope);
        double reach = limited ? slope * spacing : double.PositiveInfinity;
        double hold = held ? double.PositiveInfinity : reach;

        var inBody = new bool[h.Length];
        Span<double> hk = stackalloc double[4];
        Span<double> wk = stackalloc double[4];
        const double over = 1.6, settled = 1e-4;
        bool relaxing = true;

        for (int sweep = 0; sweep < maxSweeps; sweep++)
        {
            if (sweep % 8 == 0)
                for (int n = 0; n < h.Length; n++)
                    inBody[n] = level.Top[n] > level.Bottom[n] && !double.IsInfinity(level.Top[n]) && !double.IsInfinity(level.Bottom[n])
                        && h[n] >= level.Bottom[n] && h[n] <= level.Top[n];

            double moved = 0.0;
            bool forward = (sweep & 1) == 0;
            for (int jj = 0; jj < nv; jj++)
            {
                int j = forward ? jj : nv - 1 - jj;
                for (int ii = 0; ii < nu; ii++)
                {
                    int i = forward ? ii : nu - 1 - ii;
                    int n = (j * nu) + i, count = 0;
                    bool inside = inBody[n];

                    if (i > 0) { hk[count] = h[n - 1]; wk[count++] = inside && inBody[n - 1] ? CavityWeight : 1.0; }
                    if (i < nu - 1) { hk[count] = h[n + 1]; wk[count++] = inside && inBody[n + 1] ? CavityWeight : 1.0; }
                    if (j > 0) { hk[count] = h[n - nu]; wk[count++] = inside && inBody[n - nu] ? CavityWeight : 1.0; }
                    if (j < nv - 1) { hk[count] = h[n + nu]; wk[count++] = inside && inBody[n + nu] ? CavityWeight : 1.0; }

                    double best = Cheapest(hk, wk, count, low[n], high[n], hold, reach);
                    double next = best;
                    if (relaxing && best > low[n] && best < high[n])
                    {
                        next = h[n] + (over * (best - h[n]));
                        if (next <= low[n] || next >= high[n]) next = best;
                    }

                    moved = Math.Max(moved, Math.Abs(next - h[n]));
                    h[n] = next;
                }
            }

            if (moved >= settled) continue;
            if (!relaxing) break;
            relaxing = false;
        }
    }

    /// <summary>The height that costs a node least: its springs, and the charge for leaving [low, high].</summary>
    private static double Cheapest(
        ReadOnlySpan<double> hk, ReadOnlySpan<double> wk, int count, double low, double high, double hold, double reach)
    {
        double free = Balance(hk, wk, count, 0.0, reach);
        if (free > high)
            return double.IsPositiveInfinity(hold) ? high : Math.Max(high, Balance(hk, wk, count, -hold, reach));
        if (free < low)
            return double.IsPositiveInfinity(hold) ? low : Math.Min(low, Balance(hk, wk, count, hold, reach));
        return free;
    }

    /// <summary>
    /// The height at which the springs to the neighbours pull with a net <paramref name="force"/>. Each
    /// spring pulls in proportion to the difference in height, and <see cref="OverLimitStiffness"/>
    /// times harder for the part of it past <paramref name="reach"/>. The pull only grows with height,
    /// so there is one answer and it is bracketed from the first step.
    /// </summary>
    private static double Balance(ReadOnlySpan<double> hk, ReadOnlySpan<double> wk, int count, double force, double reach)
    {
        double weight = 0.0, mean = 0.0, least = double.PositiveInfinity, most = double.NegativeInfinity;
        for (int k = 0; k < count; k++)
        {
            weight += wk[k];
            mean += wk[k] * hk[k];
            least = Math.Min(least, hk[k]);
            most = Math.Max(most, hk[k]);
        }

        mean /= weight;
        double h = mean + (force / weight);
        if (double.IsPositiveInfinity(reach)) return h;

        double a = least + Math.Min(0.0, force / weight), b = most + Math.Max(0.0, force / weight);
        h = Math.Clamp(h, a, b);
        for (int step = 0; step < 40; step++)
        {
            double pull = 0.0, stiffness = 0.0;
            for (int k = 0; k < count; k++)
            {
                double d = h - hk[k];
                pull += wk[k] * d;
                stiffness += wk[k];
                if (d > reach) { pull += wk[k] * OverLimitStiffness * (d - reach); stiffness += wk[k] * OverLimitStiffness; }
                else if (d < -reach) { pull += wk[k] * OverLimitStiffness * (d + reach); stiffness += wk[k] * OverLimitStiffness; }
            }

            double miss = pull - force;
            if (Math.Abs(miss) < 1e-10 * (1.0 + Math.Abs(force))) break;
            if (miss > 0.0) b = h; else a = h;

            double next = h - (miss / stiffness);
            if (!(next > a && next < b)) next = 0.5 * (a + b);
            if (Math.Abs(next - h) < 1e-9) { h = next; break; }
            h = next;
        }

        return h;
    }

    // ==================================================================== meshes

    /// <summary>
    /// The surface as a mesh: one vertex a node, row by row, and two triangles a cell facing along the
    /// axis. <see cref="Read"/> depends on that layout to recover the grid from the mesh.
    /// </summary>
    public static Result<IMesh> Surface(IGeometryEngine engine, HeightFieldGrid grid)
    {
        var vertices = ImmutableArray.CreateBuilder<Vector3>(grid.Nu * grid.Nv);
        var triangles = ImmutableArray.CreateBuilder<int>(6 * (grid.Nu - 1) * (grid.Nv - 1));
        Sheet(grid, grid.Heights, 0.0, true, vertices, triangles);
        return engine.CreateMesh(vertices.ToImmutable(), triangles.ToImmutable(), MeshMetadata.Named("height-field parting surface"));
    }

    /// <summary>The grid a mesh from <see cref="Surface"/> was built from.</summary>
    public static Result<HeightFieldGrid> Read(IMesh surface, Vector3 axis)
    {
        if (surface is null || surface.IsEmpty) return MeshErrors.NullSource;
        if (axis.LengthSquared < 1e-18) return MeshErrors.InvalidPullDirection;

        axis = axis.Normalize();
        var (u, v) = Frame(axis);
        var vs = surface.Vertices;
        if (vs.Length < 4) return NotAHeightFieldSurface;

        double cell = (vs[1] - vs[0]).Dot(u);
        if (!(cell > 1e-6)) return NotAHeightFieldSurface;

        int nu = 1;
        while (nu < vs.Length && Math.Abs((vs[nu] - vs[0]).Dot(v)) < 0.5 * cell) nu++;
        if (nu < 2 || vs.Length % nu != 0) return NotAHeightFieldSurface;

        int nv = vs.Length / nu;
        if (nv < 2 || surface.Triangles.Length != 6 * (nu - 1) * (nv - 1)) return NotAHeightFieldSurface;

        double u0 = vs[0].Dot(u), v0 = vs[0].Dot(v);
        var heights = new double[vs.Length];
        for (int j = 0; j < nv; j++)
            for (int i = 0; i < nu; i++)
            {
                var p = vs[(j * nu) + i];
                if (Math.Abs(p.Dot(u) - (u0 + (i * cell))) > 1e-6 * (1.0 + cell) + (1e-9 * Math.Abs(u0)) ||
                    Math.Abs(p.Dot(v) - (v0 + (j * cell))) > 1e-6 * (1.0 + cell) + (1e-9 * Math.Abs(v0)))
                    return NotAHeightFieldSurface;
                heights[(j * nu) + i] = p.Dot(axis);
            }

        return new HeightFieldGrid
        {
            Axis = axis, U = u, V = v, U0 = u0, V0 = v0, Cell = cell, Nu = nu, Nv = nv, Heights = heights,
        };
    }

    /// <summary>
    /// The kerf: the solid between the surface moved half of <paramref name="gapMm"/> up the axis and
    /// the surface moved half of it down. It is what the cut takes out of the mould, and the two faces
    /// of it are the two tools' faces, so it is the cutter the split's checks are asked of.
    ///
    /// <para>
    /// Two copies of a height field moved apart along its own axis cannot meet, however steep it is,
    /// so this has no crossing to repair. Thickening along the surface's normals, which is what the
    /// other sweeps' cutters are, crosses itself wherever the surface bends more tightly than the
    /// cutter is thick.
    /// </para>
    /// </summary>
    public static Result<IMesh> Slab(IGeometryEngine engine, IMesh surface, Vector3 axis, double gapMm)
    {
        var grid = Read(surface, axis);
        if (grid.IsFailure) return grid.Error;
        if (!(gapMm > 0.0)) return MeshErrors.InvalidMesh;

        return Solid(engine, grid.Value,
            Shifted(grid.Value.Heights, 0.5 * gapMm), 0.0,
            Shifted(grid.Value.Heights, -0.5 * gapMm), 0.0, "height-field kerf");
    }

    /// <summary>
    /// The two tools the mould is cut with: everything under the surface down to
    /// <paramref name="floor"/>, and everything over it up to <paramref name="ceiling"/>, each stopping
    /// half of <paramref name="gapMm"/> short of the surface. What the mould shares with the first is
    /// the lower half and with the second the upper.
    /// </summary>
    public static Result<(IMesh Below, IMesh Above)> Tools(
        IGeometryEngine engine, IMesh surface, Vector3 axis, double gapMm, double floor, double ceiling)
    {
        var read = Read(surface, axis);
        if (read.IsFailure) return read.Error;
        if (!(gapMm > 0.0)) return MeshErrors.InvalidMesh;

        var grid = read.Value;
        floor = Math.Min(floor, grid.Heights.Min() - gapMm - 1.0);
        ceiling = Math.Max(ceiling, grid.Heights.Max() + gapMm + 1.0);

        var below = Solid(engine, grid, Shifted(grid.Heights, -0.5 * gapMm), 0.0, null, floor, "height-field lower tool");
        if (below.IsFailure) return below.Error;

        var above = Solid(engine, grid, null, ceiling, Shifted(grid.Heights, 0.5 * gapMm), 0.0, "height-field upper tool");
        if (above.IsFailure) return above.Error;

        return (below.Value, above.Value);
    }

    private static double[] Shifted(double[] heights, double by)
    {
        var shifted = new double[heights.Length];
        for (int n = 0; n < heights.Length; n++) shifted[n] = heights[n] + by;
        return shifted;
    }

    /// <summary>
    /// A closed solid over the grid's footprint between two sheets, each either a height at every node
    /// or one level. A level sheet is a fan from its centre, which the footprint being a rectangle
    /// makes safe; the walls are one upright quad per edge of the footprint, which a height field's
    /// edge always allows.
    /// </summary>
    private static Result<IMesh> Solid(
        IGeometryEngine engine, HeightFieldGrid grid, double[]? top, double topLevel, double[]? bottom, double bottomLevel, string name)
    {
        var vertices = ImmutableArray.CreateBuilder<Vector3>();
        var triangles = ImmutableArray.CreateBuilder<int>();

        int[] upper = Sheet(grid, top, topLevel, true, vertices, triangles);
        int[] lower = Sheet(grid, bottom, bottomLevel, false, vertices, triangles);

        for (int k = 0; k < upper.Length; k++)
        {
            int n = (k + 1) % upper.Length;
            triangles.Add(upper[k]); triangles.Add(lower[k]); triangles.Add(lower[n]);
            triangles.Add(upper[k]); triangles.Add(lower[n]); triangles.Add(upper[n]);
        }

        return engine.CreateMesh(vertices.ToImmutable(), triangles.ToImmutable(), MeshMetadata.Named(name));
    }

    /// <summary>
    /// Adds one sheet and returns its vertices round the footprint's edge, anticlockwise seen from up
    /// the axis.
    /// </summary>
    private static int[] Sheet(
        HeightFieldGrid grid, double[]? heights, double level, bool facingUp,
        ImmutableArray<Vector3>.Builder vertices, ImmutableArray<int>.Builder triangles)
    {
        int nu = grid.Nu, nv = grid.Nv;
        var ring = new List<(int I, int J)>((2 * (nu - 1)) + (2 * (nv - 1)));
        for (int i = 0; i < nu - 1; i++) ring.Add((i, 0));
        for (int j = 0; j < nv - 1; j++) ring.Add((nu - 1, j));
        for (int i = nu - 1; i > 0; i--) ring.Add((i, nv - 1));
        for (int j = nv - 1; j > 0; j--) ring.Add((0, j));

        int first = vertices.Count;
        var edge = new int[ring.Count];

        if (heights is not null)
        {
            for (int j = 0; j < nv; j++)
                for (int i = 0; i < nu; i++)
                    vertices.Add(grid.Point(i, j, heights[(j * nu) + i]));

            for (int j = 0; j < nv - 1; j++)
                for (int i = 0; i < nu - 1; i++)
                {
                    int a = first + (j * nu) + i, b = a + 1, c = a + nu + 1, d = a + nu;
                    if (facingUp)
                    {
                        triangles.Add(a); triangles.Add(b); triangles.Add(c);
                        triangles.Add(a); triangles.Add(c); triangles.Add(d);
                    }
                    else
                    {
                        triangles.Add(a); triangles.Add(c); triangles.Add(b);
                        triangles.Add(a); triangles.Add(d); triangles.Add(c);
                    }
                }

            for (int k = 0; k < ring.Count; k++) edge[k] = first + (ring[k].J * nu) + ring[k].I;
            return edge;
        }

        for (int k = 0; k < ring.Count; k++)
        {
            vertices.Add(grid.Point(ring[k].I, ring[k].J, level));
            edge[k] = first + k;
        }

        int centre = vertices.Count;
        vertices.Add(grid.World(grid.U0 + (0.5 * (nu - 1) * grid.Cell), grid.V0 + (0.5 * (nv - 1) * grid.Cell), level));
        for (int k = 0; k < ring.Count; k++)
        {
            int n = (k + 1) % ring.Count;
            triangles.Add(centre);
            triangles.Add(facingUp ? edge[k] : edge[n]);
            triangles.Add(facingUp ? edge[n] : edge[k]);
        }

        return edge;
    }

    // ==================================================================== where it really parts

    /// <summary>
    /// Where the surface meets the body's skin: the parting line as it will be cast, which is the traced
    /// line only where the surface was held to it. As loose segments, one for each facet of the surface a
    /// face of the body passes through.
    /// </summary>
    public static IReadOnlyList<(Vector3 P, Vector3 Q)> RealisedLine(HeightFieldGrid grid, IMesh body)
    {
        var segments = new List<(Vector3 P, Vector3 Q)>();
        var vs = body.Vertices;
        var ts = body.Triangles;
        int cu = grid.Nu - 1, cv = grid.Nv - 1;
        double cell = grid.Cell;

        Span<double> polygon = stackalloc double[3 * MaxCorners];
        Span<double> scratch = stackalloc double[3 * MaxCorners];
        Span<double> pu = stackalloc double[3], pv = stackalloc double[3], pz = stackalloc double[3];
        Span<double> cross = stackalloc double[6];

        for (int f = 0; f + 2 < ts.Length; f += 3)
        {
            for (int k = 0; k < 3; k++)
            {
                var p = vs[ts[f + k]];
                pu[k] = p.Dot(grid.U); pv[k] = p.Dot(grid.V); pz[k] = p.Dot(grid.Axis);
            }

            int i0 = Math.Clamp((int)Math.Floor((Math.Min(pu[0], Math.Min(pu[1], pu[2])) - grid.U0) / cell), 0, cu - 1);
            int i1 = Math.Clamp((int)Math.Floor((Math.Max(pu[0], Math.Max(pu[1], pu[2])) - grid.U0) / cell), 0, cu - 1);
            int j0 = Math.Clamp((int)Math.Floor((Math.Min(pv[0], Math.Min(pv[1], pv[2])) - grid.V0) / cell), 0, cv - 1);
            int j1 = Math.Clamp((int)Math.Floor((Math.Max(pv[0], Math.Max(pv[1], pv[2])) - grid.V0) / cell), 0, cv - 1);

            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    double left = grid.U0 + (i * cell), low = grid.V0 + (j * cell);
                    double a = grid.Heights[(j * grid.Nu) + i], b = grid.Heights[(j * grid.Nu) + i + 1];
                    double c = grid.Heights[((j + 1) * grid.Nu) + i + 1], d = grid.Heights[((j + 1) * grid.Nu) + i];

                    for (int half = 0; half < 2; half++)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            polygon[3 * k] = pu[k]; polygon[(3 * k) + 1] = pv[k]; polygon[(3 * k) + 2] = pz[k];
                        }

                        // The facet's footprint: below the cell's diagonal, or above it.
                        int corners = 3;
                        if (half == 0)
                        {
                            corners = Clip(polygon, corners, scratch, 0.0, 1.0, -low);
                            corners = Clip(scratch, corners, polygon, -1.0, 0.0, left + cell);
                            corners = Clip(polygon, corners, scratch, 1.0, -1.0, low - left);
                        }
                        else
                        {
                            corners = Clip(polygon, corners, scratch, 1.0, 0.0, -left);
                            corners = Clip(scratch, corners, polygon, 0.0, -1.0, low + cell);
                            corners = Clip(polygon, corners, scratch, -1.0, 1.0, left - low);
                        }

                        if (corners == 0) continue;

                        // Over one facet both the face and the surface are flat, so the height between
                        // them is linear and where it is zero is a straight line across the polygon.
                        int found = 0;
                        for (int k = 0; k < corners && found < 2; k++)
                        {
                            int n = (k + 1) % corners;
                            double gk = Gap(scratch, k), gn = Gap(scratch, n);
                            if ((gk >= 0.0) == (gn >= 0.0)) continue;

                            double t = gk / (gk - gn);
                            cross[3 * found] = scratch[3 * k] + (t * (scratch[3 * n] - scratch[3 * k]));
                            cross[(3 * found) + 1] = scratch[(3 * k) + 1] + (t * (scratch[(3 * n) + 1] - scratch[(3 * k) + 1]));
                            cross[(3 * found) + 2] = scratch[(3 * k) + 2] + (t * (scratch[(3 * n) + 2] - scratch[(3 * k) + 2]));
                            found++;
                        }

                        if (found < 2) continue;

                        var p0 = grid.World(cross[0], cross[1], cross[2]);
                        var p1 = grid.World(cross[3], cross[4], cross[5]);
                        if (p0.DistanceSquared(p1) > 1e-18) segments.Add((p0, p1));

                        double Gap(ReadOnlySpan<double> corner, int k)
                        {
                            double s = (corner[3 * k] - left) / cell, t = (corner[(3 * k) + 1] - low) / cell;
                            double height = half == 0
                                ? a + (s * (b - a)) + (t * (c - b))
                                : a + (s * (c - d)) + (t * (d - a));
                            return corner[(3 * k) + 2] - height;
                        }
                    }
                }
        }

        return segments;
    }
}
