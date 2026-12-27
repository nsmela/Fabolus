using BasicResults;
using Fabolus.Core.Geometry;

namespace Fabolus.Core.Features.Orientation;

/// <summary>
/// The parts of a mesh that every direction is scored against, measured once: each face's normal
/// and area, the distinct points of the surface, and which way the surface bends at each of them.
/// </summary>
internal sealed class OrientationSurface
{
    public required Vector3[] FaceNormals { get; init; }
    public required double[] FaceAreas { get; init; }

    /// <summary>
    /// Each position once. A mesh read from an STL repeats every corner per triangle, and the
    /// outline of the shadow is worked out from these for every direction tried.
    /// </summary>
    public required Vector3[] Points { get; init; }

    private readonly SurfaceBends _bends;

    private OrientationSurface(SurfaceBends bends)
    {
        _bends = bends;
    }

    /// <summary>
    /// Whether the solid lies under a high or low point of the surface, seen along
    /// <paramref name="up"/>. Under a high point that makes it a dome of the cavity, which traps
    /// air; under a low point it makes it a dimple the mould hangs down into, which is an island.
    /// </summary>
    /// <remarks>Asked of the way the surface bends there: see <see cref="SurfaceBends"/>.</remarks>
    public bool SolidBelow(Vector3 point, Vector3 normal, Vector3 up, bool isHighPoint) =>
        _bends.SolidBelow(point, normal, up, isHighPoint);

    public static Result<OrientationSurface> Measure(IMesh mesh)
    {
        var (ids, points, welded) = SurfaceBends.Weld(mesh);

        var normals = new List<Vector3>(mesh.TriangleCount);
        var areas = new List<double>(mesh.TriangleCount);
        var faces = new List<(int A, int B, int C)>(mesh.TriangleCount);

        for (var t = 0; t < mesh.TriangleCount; t++)
        {
            // A sliver with no area faces nowhere and overhangs nothing.
            if (!SurfaceBends.TryFace(mesh, welded, points, t, out var face, out var doubleAreaNormal))
                continue;

            var doubleArea = doubleAreaNormal.Length;
            normals.Add(doubleAreaNormal / doubleArea);
            areas.Add(doubleArea / 2);
            faces.Add(face);
        }

        if (normals.Count == 0)
            return OrientationErrors.NoSurface;

        return new OrientationSurface(new SurfaceBends(ids, points, faces))
        {
            FaceNormals = [.. normals],
            FaceAreas = [.. areas],
            Points = [.. points],
        };
    }
}
