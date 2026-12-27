namespace Fabolus.Core.Geometry;

/// <summary>
/// Which way the surface of a solid bends at each of its points: bulging out of the solid, or
/// dished into it. That is what says which side of a high or low point the solid lies on.
/// </summary>
/// <remarks>
/// <para>The surface normal at the point looks like the way to tell, and is not. At the top of
/// a thin edge that leans - the rim of a scalp bolus stood on its side - the larger face is
/// the one leaning over, and the averaged normal points down from a point that is plainly the
/// top of the cavity.</para>
///
/// <para>What does not depend on the lean is whether the corner bulges or is dished: the
/// faces round a point and the ring of points they reach enclose a small pyramid, and the
/// way the faces are wound says whether the solid is inside it. A point that bulges has the
/// solid behind it, so below it when it is a high point and above it when it is a low one.
/// Only where the faces lie flat - the middle of a level top - is there no pyramid to ask,
/// and there the normal is exact.</para>
/// </remarks>
internal sealed class SurfaceBends
{
    // How far out of flat a corner has to be, against the cube of its size, before its bend is
    // trusted. Far above rounding error and far below any bend with a shape to it.
    private const double FlatTolerance = 1e-9;

    // A triangle with less than this for twice its area faces nowhere, and is left out.
    private const double NoArea = 1e-12;

    private readonly IReadOnlyDictionary<Vector3, int> _ids;

    // For each point: +1 where the surface round it bulges out of the solid, -1 where it is
    // dished into it, 0 where it lies flat or cannot be told.
    private readonly sbyte[] _bend;

    /// <param name="ids">Each distinct position of the surface, and its place in <paramref name="points"/>.</param>
    /// <param name="points">The distinct positions.</param>
    /// <param name="faces">The triangles over those positions, wound to face out of the solid.</param>
    public SurfaceBends(
        IReadOnlyDictionary<Vector3, int> ids, IReadOnlyList<Vector3> points, IReadOnlyList<(int A, int B, int C)> faces)
    {
        _ids = ids;
        _bend = Bends(points, faces);
    }

    /// <summary>The bends of a mesh, its corners joined by position first.</summary>
    public static SurfaceBends Measure(IMesh mesh)
    {
        var (ids, points, welded) = Weld(mesh);

        var faces = new List<(int A, int B, int C)>(mesh.TriangleCount);
        for (var t = 0; t < mesh.TriangleCount; t++)
        {
            if (TryFace(mesh, welded, points, t, out var face, out _))
                faces.Add(face);
        }

        return new SurfaceBends(ids, points, faces);
    }

    /// <summary>
    /// The corners of a mesh joined by position, as the engine joins them to find the peaks, so
    /// a peak it reports is found here by where it is. A mesh read from an STL repeats every
    /// corner per triangle.
    /// </summary>
    /// <returns>
    /// Each distinct position and its index, the positions in that order, and the index each
    /// vertex of the mesh was given.
    /// </returns>
    public static (Dictionary<Vector3, int> Ids, List<Vector3> Points, int[] Welded) Weld(IMesh mesh)
    {
        var ids = new Dictionary<Vector3, int>();
        var points = new List<Vector3>();
        var welded = new int[mesh.VertexCount];

        for (var i = 0; i < mesh.VertexCount; i++)
        {
            var position = mesh.Vertices[i];
            if (!ids.TryGetValue(position, out var id))
            {
                id = points.Count;
                ids[position] = id;
                points.Add(position);
            }

            welded[i] = id;
        }

        return (ids, points, welded);
    }

    /// <summary>
    /// Triangle <paramref name="triangle"/> of the mesh over its joined corners, and its normal
    /// scaled to twice its area. False for one with no area, which bends nothing.
    /// </summary>
    public static bool TryFace(
        IMesh mesh,
        int[] welded,
        IReadOnlyList<Vector3> points,
        int triangle,
        out (int A, int B, int C) face,
        out Vector3 doubleAreaNormal)
    {
        var a = welded[mesh.Triangles[triangle * 3]];
        var b = welded[mesh.Triangles[(triangle * 3) + 1]];
        var c = welded[mesh.Triangles[(triangle * 3) + 2]];

        face = (a, b, c);
        doubleAreaNormal = default;

        if (a == b || b == c || c == a)
            return false;

        doubleAreaNormal = (points[b] - points[a]).Cross(points[c] - points[a]);
        return doubleAreaNormal.Length > NoArea;
    }

    /// <summary>
    /// Whether the solid lies under a high or low point of the surface, seen along
    /// <paramref name="up"/>. Under a high point that makes it a dome of the mould cavity, which
    /// traps air; under a low point it makes it a dimple the mould hangs down into.
    /// </summary>
    /// <param name="point">The high or low point, at a corner of the mesh.</param>
    /// <param name="normal">The surface normal there, which decides it where the surface is flat.</param>
    public bool SolidBelow(Vector3 point, Vector3 normal, Vector3 up, bool isHighPoint)
    {
        var bend = _ids.TryGetValue(point, out var id) ? _bend[id] : (sbyte)0;
        if (bend == 0)
            return normal.Dot(up) > 0;

        return isHighPoint ? bend > 0 : bend < 0;
    }

    private static sbyte[] Bends(IReadOnlyList<Vector3> points, IReadOnlyList<(int A, int B, int C)> faces)
    {
        // The middle of the ring round each point. Every ring point is reached by two faces on a
        // closed surface, so each is counted twice and the average is unchanged.
        var ringSum = new Vector3[points.Count];
        var ringCount = new int[points.Count];

        void Reach(int from, int first, int second)
        {
            ringSum[from] += points[first] + points[second];
            ringCount[from] += 2;
        }

        foreach (var (a, b, c) in faces)
        {
            Reach(a, b, c);
            Reach(b, c, a);
            Reach(c, a, b);
        }

        // Six times the volume of the pyramid each point makes with its ring, signed by the
        // winding: positive with the solid inside it.
        var volume = new double[points.Count];
        var reach = new double[points.Count];

        void Enclose(int apex, int first, int second)
        {
            var centre = ringSum[apex] / ringCount[apex];
            var toFirst = points[first] - centre;
            var toSecond = points[second] - centre;

            volume[apex] += toFirst.Cross(toSecond).Dot(points[apex] - centre);
            reach[apex] += toFirst.Length + toSecond.Length;
        }

        foreach (var (a, b, c) in faces)
        {
            Enclose(a, b, c);
            Enclose(b, c, a);
            Enclose(c, a, b);
        }

        var bends = new sbyte[points.Count];
        for (var v = 0; v < bends.Length; v++)
        {
            if (ringCount[v] == 0)
                continue;

            var size = reach[v] / ringCount[v];
            var flat = FlatTolerance * size * size * size;
            bends[v] = volume[v] > flat ? (sbyte)1 : volume[v] < -flat ? (sbyte)-1 : (sbyte)0;
        }

        return bends;
    }
}
