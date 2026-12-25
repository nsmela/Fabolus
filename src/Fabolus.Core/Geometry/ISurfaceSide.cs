using GeometryEngine.Core.Geometry;

namespace Fabolus.Core.Geometry;

/// <summary>
/// A surface that can say which side of it a point is on as well as where its closest point is.
///
/// <para>
/// Separate from <see cref="ISurfaceProjector"/> because most callers only ever put a point on the
/// surface and need no side. <see cref="PartingLineFairing"/> does: a line allowed to float off a
/// body's facets is allowed to float outside them and never to sink inside, and telling the two
/// apart takes the surface's facing at the closest point.
/// </para>
/// </summary>
public interface ISurfaceSide
{
    /// <summary>
    /// The closest point on the surface to <paramref name="point"/>, and whether
    /// <paramref name="point"/> is inside the solid the surface bounds.
    /// </summary>
    Vector3 Project(Vector3 point, out bool inside);
}

/// <summary>
/// A body's skin through the mesh's own spatial index: the closest point of it, and which side of it
/// a point is on. The index is the mesh's and lives as long as it does, so there is nothing to
/// release.
/// </summary>
internal sealed class BodySkin(ISpatialIndex index) : ISurfaceProjector, ISurfaceSide
{
    public Vector3 Project(Vector3 point)
    {
        var closest = index.ClosestPoint(point);
        return closest.HasValue ? closest.Value.Point : point;
    }

    /// <remarks>
    /// The side is read from the facing of the face the closest point is on. That is exact wherever
    /// the closest point is inside a face, and within a fraction of a millimetre of a smooth rim -
    /// the only place this is asked - it is right at the edges between faces too.
    /// </remarks>
    public Vector3 Project(Vector3 point, out bool inside)
    {
        inside = false;

        var closest = index.ClosestPoint(point);
        if (!closest.HasValue) return point;

        Vector3 on = closest.Value.Point;
        Vector3 facing = closest.Value.Normal;
        inside = (point - on).Dot(facing) < 0.0;
        return on;
    }

    public void Dispose() { }
}
