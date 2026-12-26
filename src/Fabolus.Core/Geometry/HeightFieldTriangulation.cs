namespace Fabolus.Core.Geometry;

/// <summary>
/// A triangulation of a rectangle in the plane across the axis that starts as a regular grid and can be
/// made to carry any polyline as a chain of its own edges.
///
/// <para>
/// It is what lets a height-field parting surface pass through the parting line itself. A regular grid
/// can only say what height the surface has at its nodes, and the line runs between them, so the edge
/// the surface leaves the body by is a staircase of cells however the nodes are set. Here the line's
/// points become vertices and its segments become edges, and the surface is exactly the line along them.
/// </para>
///
/// <para>
/// Nothing is rebuilt: a point is put in by splitting the triangle or the edge it lands on, and a
/// segment is recovered by flipping the edges that cross it, which keeps the triangulation valid after
/// every step. Edges that are not held are then flipped toward Delaunay, so the triangles beside the
/// line are as well shaped as the points allow.
/// </para>
/// </summary>
public sealed class HeightFieldTriangulation
{
    private readonly List<double> _u = [];
    private readonly List<double> _v = [];
    private readonly List<int> _corner = [];
    private readonly List<int> _across = [];
    private readonly List<bool> _held = [];
    private readonly List<int> _at = [];
    private readonly Stack<(int Triangle, int Edge)> _suspect = new();

    private readonly int _cellsU;
    private readonly int _cellsV;
    private readonly double _u0;
    private readonly double _v0;
    private readonly double _cell;
    private readonly double _tiny;

    /// <summary>How many segments asked for could not be made edges - each crossed an edge already held.</summary>
    public int Refused { get; private set; }

    public int VertexCount => _u.Count;

    public int TriangleCount => _corner.Count / 3;

    public double U(int vertex) => _u[vertex];

    public double V(int vertex) => _v[vertex];

    public IReadOnlyList<int> Triangles => _corner;

    /// <summary>
    /// The regular grid: node (i, j) is vertex <c>j * nu + i</c>, and each cell is split along the
    /// diagonal from its (i, j) corner to its (i+1, j+1) corner, anticlockwise seen from up the axis.
    /// </summary>
    public HeightFieldTriangulation(int nu, int nv, double u0, double v0, double cell)
    {
        _cellsU = nu - 1;
        _cellsV = nv - 1;
        _u0 = u0;
        _v0 = v0;
        _cell = cell;
        _tiny = 1e-9 * cell * cell;

        for (int j = 0; j < nv; j++)
            for (int i = 0; i < nu; i++)
            {
                _u.Add(u0 + (i * cell));
                _v.Add(v0 + (j * cell));
                _at.Add(-1);
            }

        for (int j = 0; j < _cellsV; j++)
            for (int i = 0; i < _cellsU; i++)
            {
                int a = (j * nu) + i, b = a + 1, c = a + nu + 1, d = a + nu;
                int lower = 2 * ((j * _cellsU) + i), upper = lower + 1;

                // (a, b, c): across from a is the cell to the right, from b the other half, from c the cell below.
                Add(a, b, c,
                    i + 1 < _cellsU ? lower + 3 : -1,
                    upper,
                    j > 0 ? lower - (2 * _cellsU) + 1 : -1);

                // (a, c, d): across from a is the cell above, from c the cell to the left, from d the other half.
                Add(a, c, d,
                    j + 1 < _cellsV ? lower + (2 * _cellsU) : -1,
                    i > 0 ? lower - 2 : -1,
                    lower);
            }
    }

    /// <summary>
    /// Moves a grid node, before anything has been put in. For a node the line passes so close to that
    /// a triangle between them would be a sliver: it is put on the line instead.
    /// </summary>
    public void MoveNode(int node, double u, double v)
    {
        _u[node] = u;
        _v[node] = v;
    }

    /// <summary>
    /// Splits cell (i, j) of the grid along its other diagonal, the one from its (i+1, j) corner to its
    /// (i, j+1) corner, before anything has been put in. Does nothing to a cell split that way already.
    ///
    /// <para>
    /// Which diagonal a cell is split along is free as far as the plane goes: its four corners lie on
    /// a circle, and nothing done afterwards turns it back. It is not free for the surface. Where the
    /// surface bends one way and runs straight the other, the diagonal nearer the straight direction
    /// lies in the surface, and the other is a chord across the bend: every cell folded along it is a
    /// tooth.
    /// </para>
    /// </summary>
    public void TurnCell(int i, int j)
    {
        if (i < 0 || j < 0 || i >= _cellsU || j >= _cellsV) return;

        int lower = 2 * ((j * _cellsU) + i);
        int a = (j * (_cellsU + 1)) + i, c = a + _cellsU + 2;
        int k = EdgeOf(lower, c, a);
        if (k < 0 || _across[(3 * lower) + k] < 0) return;

        Flip(lower, k);
    }

    /// <summary>
    /// Puts a point in and returns its vertex: a new one, or the vertex already there when the point
    /// lands on one.
    /// </summary>
    public int Insert(double u, double v)
    {
        int t = Locate(u, v);
        if (t < 0) return -1;

        double near = 1e-6 * _cell;
        for (int k = 0; k < 3; k++)
        {
            int c = _corner[(3 * t) + k];
            if (Math.Abs(_u[c] - u) <= near && Math.Abs(_v[c] - v) <= near) return c;
        }

        int vertex = _u.Count;
        _u.Add(u);
        _v.Add(v);
        _at.Add(-1);

        for (int k = 0; k < 3; k++)
        {
            int p = _corner[(3 * t) + ((k + 1) % 3)], q = _corner[(3 * t) + ((k + 2) % 3)];
            double length = Math.Sqrt(((_u[q] - _u[p]) * (_u[q] - _u[p])) + ((_v[q] - _v[p]) * (_v[q] - _v[p])));
            if (Orient(p, q, vertex) > 1e-5 * _cell * length) continue;

            SplitEdge(t, k, vertex);
            Settle();
            return vertex;
        }

        SplitTriangle(t, vertex);
        Settle();
        return vertex;
    }

    /// <summary>
    /// Makes the segment between two vertices an edge, and holds it: nothing done afterwards will flip
    /// it. A vertex lying on the segment divides it, and each part is held. False when an edge already
    /// held is in the way, in which case nothing is held.
    /// </summary>
    public bool Hold(int from, int to)
    {
        if (from == to) return true;

        for (int guard = 0; guard < 64; guard++)
        {
            var (state, t, k, through) = Leaving(from, to);
            if (state == Exit.IsEdge)
            {
                SetHeld(t, k, true);
                return true;
            }

            if (state == Exit.ThroughVertex)
                return Hold(from, through) && Hold(through, to);

            if (state == Exit.None)
            {
                Refused++;
                return false;
            }

            if (!Clear(from, to, t, k))
            {
                Refused++;
                return false;
            }
        }

        Refused++;
        return false;
    }

    /// <summary>Flips every edge that is not held and is not Delaunay, until none is left.</summary>
    public void Relax()
    {
        for (int t = 0; t < TriangleCount; t++)
            for (int k = 0; k < 3; k++)
                _suspect.Push((t, k));
        Settle();
    }

    /// <summary>Whether the edge between two vertices exists and is held.</summary>
    public bool IsHeld(int a, int b)
    {
        var (state, t, k, _) = Leaving(a, b);
        return state == Exit.IsEdge && _held[(3 * t) + k];
    }

    /// <summary>The least signed area of any triangle: positive when none is turned over or flat.</summary>
    public double LeastArea()
    {
        double least = double.PositiveInfinity;
        for (int t = 0; t < TriangleCount; t++)
            least = Math.Min(least, 0.5 * Orient(_corner[3 * t], _corner[(3 * t) + 1], _corner[(3 * t) + 2]));
        return least;
    }

    // ==================================================================== finding

    private int Locate(double u, double v)
    {
        int i = Math.Clamp((int)Math.Floor((u - _u0) / _cell), 0, _cellsU - 1);
        int j = Math.Clamp((int)Math.Floor((v - _v0) / _cell), 0, _cellsV - 1);
        int t = 2 * ((j * _cellsU) + i);

        for (int step = 0; step < 4096; step++)
        {
            int next = -2;
            for (int k = 0; k < 3; k++)
            {
                int p = _corner[(3 * t) + ((k + 1) % 3)], q = _corner[(3 * t) + ((k + 2) % 3)];
                if (Side(_u[p], _v[p], _u[q], _v[q], u, v) >= -_tiny) continue;
                next = _across[(3 * t) + k];
                break;
            }

            if (next == -2) return t;
            if (next < 0) break;
            t = next;
        }

        // A walk can circle in a triangulation that is not Delaunay; the search that cannot is slow and rare.
        for (t = 0; t < TriangleCount; t++)
        {
            bool inside = true;
            for (int k = 0; k < 3 && inside; k++)
            {
                int p = _corner[(3 * t) + ((k + 1) % 3)], q = _corner[(3 * t) + ((k + 2) % 3)];
                inside = Side(_u[p], _v[p], _u[q], _v[q], u, v) >= -_tiny;
            }

            if (inside) return t;
        }

        return -1;
    }

    private enum Exit { None, IsEdge, ThroughVertex, ThroughEdge }

    /// <summary>
    /// How the segment from one vertex to another leaves the first: along an edge to it, through
    /// another vertex on the way, or across the far edge of one of the triangles round it.
    /// </summary>
    private (Exit State, int Triangle, int Edge, int Through) Leaving(int from, int to)
    {
        int start = _at[from];
        if (start < 0) return (Exit.None, -1, -1, -1);

        double length = Math.Sqrt(((_u[to] - _u[from]) * (_u[to] - _u[from])) + ((_v[to] - _v[from]) * (_v[to] - _v[from])));
        double on = 1e-7 * _cell * Math.Max(length, _cell);

        foreach (bool anticlockwise in new[] { true, false })
        {
            int t = start;
            for (int guard = 0; guard < 4096; guard++)
            {
                int i = CornerOf(t, from);
                int x = _corner[(3 * t) + ((i + 1) % 3)], y = _corner[(3 * t) + ((i + 2) % 3)];

                // Edge (from, x) is across from y, edge (y, from) across from x.
                if (x == to) return (Exit.IsEdge, t, (i + 2) % 3, -1);
                if (y == to) return (Exit.IsEdge, t, (i + 1) % 3, -1);

                double sx = Orient(from, to, x), sy = Orient(from, to, y);
                if (Math.Abs(sx) <= on && Ahead(from, to, x)) return (Exit.ThroughVertex, t, -1, x);
                if (Math.Abs(sy) <= on && Ahead(from, to, y)) return (Exit.ThroughVertex, t, -1, y);
                if (sx < 0.0 && sy > 0.0) return (Exit.ThroughEdge, t, i, -1);

                int next = _across[(3 * t) + (anticlockwise ? (i + 1) % 3 : (i + 2) % 3)];
                if (next < 0 || next == start) break;
                t = next;
            }
        }

        return (Exit.None, -1, -1, -1);
    }

    private bool Ahead(int from, int to, int x)
    {
        double du = _u[to] - _u[from], dv = _v[to] - _v[from];
        double along = ((_u[x] - _u[from]) * du) + ((_v[x] - _v[from]) * dv);
        return along > 0.0 && along < (du * du) + (dv * dv);
    }

    /// <summary>
    /// Flips the edges crossing the segment until none does, starting from the one it leaves its first
    /// vertex across. An edge whose two triangles do not make a convex quadrilateral cannot be flipped
    /// yet and waits for its neighbours. False if a held edge is among them.
    /// </summary>
    private bool Clear(int from, int to, int t, int k)
    {
        var crossing = new Queue<(int P, int Q)>();

        // Collected by walking the triangles the segment passes through.
        while (true)
        {
            int p = _corner[(3 * t) + ((k + 1) % 3)], q = _corner[(3 * t) + ((k + 2) % 3)];
            if (_held[(3 * t) + k]) return false;
            crossing.Enqueue((p, q));

            int o = _across[(3 * t) + k];
            if (o < 0) return false;

            int ko = EdgeOf(o, q, p);
            int s = _corner[(3 * o) + ko];
            if (s == to) break;

            double side = Orient(from, to, s);
            double length = Math.Sqrt(((_u[to] - _u[from]) * (_u[to] - _u[from])) + ((_v[to] - _v[from]) * (_v[to] - _v[from])));
            if (Math.Abs(side) <= 1e-7 * _cell * Math.Max(length, _cell))
            {
                // A vertex on the way: clear as far as it, and let the caller go on from there.
                to = s;
                break;
            }

            // p is to the right of the segment and q to the left; the next edge crossed joins the new
            // corner to whichever of them is on the other side from it.
            t = o;
            k = side > 0.0 ? CornerOf(o, q) : CornerOf(o, p);
        }

        int stalled = 0;
        while (crossing.Count > 0)
        {
            var (p, q) = crossing.Dequeue();
            var (state, a, ka, _) = Leaving(p, q);
            if (state != Exit.IsEdge) continue;

            int b = _across[(3 * a) + ka];
            if (b < 0 || _held[(3 * a) + ka]) return false;

            int r = _corner[(3 * a) + ka];
            int kb = EdgeOf(b, _corner[(3 * a) + ((ka + 2) % 3)], _corner[(3 * a) + ((ka + 1) % 3)]);
            int s = _corner[(3 * b) + kb];
            int e1 = _corner[(3 * a) + ((ka + 1) % 3)], e2 = _corner[(3 * a) + ((ka + 2) % 3)];

            if (Orient(r, e1, s) <= _tiny || Orient(r, s, e2) <= _tiny)
            {
                crossing.Enqueue((p, q));
                if (++stalled > (4 * crossing.Count) + 16) return false;
                continue;
            }

            stalled = 0;
            Flip(a, ka);

            // The new edge joins r and s. If it still crosses the segment it goes round again.
            if (r != from && r != to && s != from && s != to)
            {
                double sr = Orient(from, to, r), ss = Orient(from, to, s);
                if ((sr > 0.0) != (ss > 0.0)) crossing.Enqueue((r, s));
            }
        }

        return true;
    }

    // ==================================================================== changing

    private void Add(int a, int b, int c, int acrossA, int acrossB, int acrossC)
    {
        int t = TriangleCount;
        _corner.Add(a); _corner.Add(b); _corner.Add(c);
        _across.Add(acrossA); _across.Add(acrossB); _across.Add(acrossC);
        _held.Add(false); _held.Add(false); _held.Add(false);
        _at[a] = t; _at[b] = t; _at[c] = t;
    }

    private void Set(int t, int a, int b, int c, int acrossA, bool heldA, int acrossB, bool heldB, int acrossC, bool heldC)
    {
        _corner[3 * t] = a; _corner[(3 * t) + 1] = b; _corner[(3 * t) + 2] = c;
        _across[3 * t] = acrossA; _across[(3 * t) + 1] = acrossB; _across[(3 * t) + 2] = acrossC;
        _held[3 * t] = heldA; _held[(3 * t) + 1] = heldB; _held[(3 * t) + 2] = heldC;
        _at[a] = t; _at[b] = t; _at[c] = t;
    }

    private int New()
    {
        int t = TriangleCount;
        for (int k = 0; k < 3; k++) { _corner.Add(-1); _across.Add(-1); _held.Add(false); }
        return t;
    }

    /// <summary>Tells the triangle on the far side of an edge who is now on this side of it.</summary>
    private void Point(int neighbour, int was, int now)
    {
        if (neighbour < 0) return;
        for (int k = 0; k < 3; k++)
            if (_across[(3 * neighbour) + k] == was) { _across[(3 * neighbour) + k] = now; return; }
    }

    private void SplitTriangle(int t, int p)
    {
        int a = _corner[3 * t], b = _corner[(3 * t) + 1], c = _corner[(3 * t) + 2];
        int n0 = _across[3 * t], n1 = _across[(3 * t) + 1], n2 = _across[(3 * t) + 2];
        bool h0 = _held[3 * t], h1 = _held[(3 * t) + 1], h2 = _held[(3 * t) + 2];
        int t1 = New(), t2 = New();

        Set(t, a, b, p, t1, false, t2, false, n2, h2);
        Set(t1, b, c, p, t2, false, t, false, n0, h0);
        Set(t2, c, a, p, t, false, t1, false, n1, h1);
        Point(n0, t, t1);
        Point(n1, t, t2);

        _suspect.Push((t, 2));
        _suspect.Push((t1, 2));
        _suspect.Push((t2, 2));
    }

    /// <summary>Puts a vertex on the edge across from corner <paramref name="k"/> of a triangle.</summary>
    private void SplitEdge(int t, int k, int vertex)
    {
        int r = _corner[(3 * t) + k], p = _corner[(3 * t) + ((k + 1) % 3)], q = _corner[(3 * t) + ((k + 2) % 3)];
        int o = _across[(3 * t) + k];
        bool held = _held[(3 * t) + k];

        int acrossQr = _across[(3 * t) + ((k + 1) % 3)], acrossRp = _across[(3 * t) + ((k + 2) % 3)];
        bool heldQr = _held[(3 * t) + ((k + 1) % 3)], heldRp = _held[(3 * t) + ((k + 2) % 3)];

        int t2 = New();
        if (o < 0)
        {
            Set(t, r, p, vertex, -1, held, t2, false, acrossRp, heldRp);
            Set(t2, r, vertex, q, -1, held, acrossQr, heldQr, t, false);
            Point(acrossQr, t, t2);
            _suspect.Push((t, 2));
            _suspect.Push((t2, 1));
            return;
        }

        int ko = EdgeOf(o, q, p);
        int s = _corner[(3 * o) + ko];
        int acrossPs = _across[(3 * o) + ((ko + 1) % 3)], acrossSq = _across[(3 * o) + ((ko + 2) % 3)];
        bool heldPs = _held[(3 * o) + ((ko + 1) % 3)], heldSq = _held[(3 * o) + ((ko + 2) % 3)];
        int o2 = New();

        Set(t, r, p, vertex, o2, held, t2, false, acrossRp, heldRp);
        Set(t2, r, vertex, q, o, held, acrossQr, heldQr, t, false);
        Set(o, s, q, vertex, t2, held, o2, false, acrossSq, heldSq);
        Set(o2, s, vertex, p, t, held, acrossPs, heldPs, o, false);
        Point(acrossQr, t, t2);
        Point(acrossPs, o, o2);

        _suspect.Push((t, 2));
        _suspect.Push((t2, 1));
        _suspect.Push((o, 2));
        _suspect.Push((o2, 1));
    }

    /// <summary>Replaces the edge across from corner <paramref name="k"/> with the other diagonal of the two triangles it joins.</summary>
    private void Flip(int t, int k)
    {
        int o = _across[(3 * t) + k];
        int r = _corner[(3 * t) + k], p = _corner[(3 * t) + ((k + 1) % 3)], q = _corner[(3 * t) + ((k + 2) % 3)];
        int ko = EdgeOf(o, q, p);
        int s = _corner[(3 * o) + ko];

        int acrossQr = _across[(3 * t) + ((k + 1) % 3)], acrossRp = _across[(3 * t) + ((k + 2) % 3)];
        bool heldQr = _held[(3 * t) + ((k + 1) % 3)], heldRp = _held[(3 * t) + ((k + 2) % 3)];
        int acrossPs = _across[(3 * o) + ((ko + 1) % 3)], acrossSq = _across[(3 * o) + ((ko + 2) % 3)];
        bool heldPs = _held[(3 * o) + ((ko + 1) % 3)], heldSq = _held[(3 * o) + ((ko + 2) % 3)];

        Set(t, r, p, s, acrossPs, heldPs, o, false, acrossRp, heldRp);
        Set(o, r, s, q, acrossSq, heldSq, acrossQr, heldQr, t, false);
        Point(acrossPs, o, t);
        Point(acrossQr, t, o);
    }

    private void SetHeld(int t, int k, bool held)
    {
        _held[(3 * t) + k] = held;
        int o = _across[(3 * t) + k];
        if (o < 0) return;

        int p = _corner[(3 * t) + ((k + 1) % 3)], q = _corner[(3 * t) + ((k + 2) % 3)];
        _held[(3 * o) + EdgeOf(o, q, p)] = held;
    }

    /// <summary>Flips the edges waiting to be looked at that are not held and not Delaunay, and whatever that disturbs.</summary>
    private void Settle()
    {
        int budget = 64 * (TriangleCount + 64);
        while (_suspect.Count > 0 && budget-- > 0)
        {
            var (t, k) = _suspect.Pop();
            int o = _across[(3 * t) + k];
            if (o < 0 || _held[(3 * t) + k]) continue;

            int r = _corner[(3 * t) + k], p = _corner[(3 * t) + ((k + 1) % 3)], q = _corner[(3 * t) + ((k + 2) % 3)];
            int ko = EdgeOf(o, q, p);
            if (ko < 0) continue;

            int s = _corner[(3 * o) + ko];
            if (!InCircle(r, p, q, s)) continue;
            if (Orient(r, p, s) <= _tiny || Orient(r, s, q) <= _tiny) continue;

            Flip(t, k);

            // After the flip t is (r, p, s) and o is (r, s, q): the four outer edges are the ones to look at again.
            _suspect.Push((t, 0));
            _suspect.Push((t, 2));
            _suspect.Push((o, 0));
            _suspect.Push((o, 1));
        }

        _suspect.Clear();
    }

    // ==================================================================== arithmetic

    private int CornerOf(int t, int vertex)
    {
        for (int k = 0; k < 3; k++)
            if (_corner[(3 * t) + k] == vertex) return k;
        return -1;
    }

    /// <summary>The corner of a triangle across from its edge from <paramref name="p"/> to <paramref name="q"/>, in that order.</summary>
    private int EdgeOf(int t, int p, int q)
    {
        for (int k = 0; k < 3; k++)
            if (_corner[(3 * t) + ((k + 1) % 3)] == p && _corner[(3 * t) + ((k + 2) % 3)] == q) return k;
        return -1;
    }

    private double Orient(int a, int b, int c) => Side(_u[a], _v[a], _u[b], _v[b], _u[c], _v[c]);

    private static double Side(double au, double av, double bu, double bv, double cu, double cv) =>
        ((bu - au) * (cv - av)) - ((bv - av) * (cu - au));

    /// <summary>Whether <paramref name="d"/> is inside the circle through an anticlockwise triangle, by more than rounding.</summary>
    private bool InCircle(int a, int b, int c, int d)
    {
        double ax = _u[a] - _u[d], ay = _v[a] - _v[d];
        double bx = _u[b] - _u[d], by = _v[b] - _v[d];
        double cx = _u[c] - _u[d], cy = _v[c] - _v[d];
        double det =
            (((ax * ax) + (ay * ay)) * ((bx * cy) - (cx * by))) -
            (((bx * bx) + (by * by)) * ((ax * cy) - (cx * ay))) +
            (((cx * cx) + (cy * cy)) * ((ax * by) - (bx * ay)));
        return det > 1e-9 * _cell * _cell * _cell * _cell;
    }
}
