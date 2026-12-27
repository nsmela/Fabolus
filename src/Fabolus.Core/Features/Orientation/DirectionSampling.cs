namespace Fabolus.Core.Features.Orientation;

/// <summary>Which directions to try as "up".</summary>
internal static class DirectionSampling
{
    /// <summary>
    /// <paramref name="count"/> directions spread evenly over the sphere, on a Fibonacci spiral.
    /// The same directions every time, so a mesh is always given the same suggestions.
    /// </summary>
    public static IEnumerable<Vector3> Even(int count)
    {
        var golden = Math.PI * (1 + Math.Sqrt(5));

        for (var i = 0; i < count; i++)
        {
            var z = 1 - ((2 * (i + 0.5)) / count);
            var radius = Math.Sqrt(Math.Max(0, 1 - (z * z)));
            var angle = golden * i;

            yield return new Vector3(radius * Math.Cos(angle), radius * Math.Sin(angle), z);
        }
    }

    /// <summary>
    /// The six ways to stand the mesh square to the axes it came in on. A bolus is usually drawn
    /// square to the patient, so these are often the tidy answers an even spread only lands near.
    /// </summary>
    public static IEnumerable<Vector3> Axes() =>
    [
        Vector3.UnitZ, -Vector3.UnitZ,
        Vector3.UnitX, -Vector3.UnitX,
        Vector3.UnitY, -Vector3.UnitY,
    ];

    /// <summary>
    /// The directions the most surface faces, and their opposites: a flat face on the bolus gives
    /// one of these exactly, so the mesh can be stood on it or hung from it without a tilt of a
    /// few degrees left over.
    /// </summary>
    /// <remarks>
    /// Faces are sorted by the nearest of <paramref name="bins"/>, and each of the fullest bins
    /// answers with the average normal of the faces in it rather than the bin's own direction.
    /// </remarks>
    public static IEnumerable<Vector3> MostFaced(OrientationSurface surface, IReadOnlyList<Vector3> bins, int count)
    {
        var area = new double[bins.Count];
        var sum = new Vector3[bins.Count];

        for (var f = 0; f < surface.FaceNormals.Length; f++)
        {
            var normal = surface.FaceNormals[f];

            var nearest = 0;
            var closest = double.NegativeInfinity;
            for (var b = 0; b < bins.Count; b++)
            {
                var dot = normal.Dot(bins[b]);
                if (dot > closest)
                {
                    closest = dot;
                    nearest = b;
                }
            }

            area[nearest] += surface.FaceAreas[f];
            sum[nearest] += normal * surface.FaceAreas[f];
        }

        var fullest = Enumerable.Range(0, bins.Count)
            .OrderByDescending(b => area[b])
            .ThenBy(b => b)
            .Take(count);

        foreach (var bin in fullest)
        {
            if (!(sum[bin].Length > 1e-9))
                continue;

            var direction = sum[bin].Normalize();
            yield return direction;
            yield return -direction;
        }
    }

    /// <summary>
    /// Rings of directions round <paramref name="centre"/>, one per angle in
    /// <paramref name="degrees"/>, to look more closely at a direction the even spread found.
    /// </summary>
    public static IEnumerable<Vector3> Around(Vector3 centre, IReadOnlyList<double> degrees, int perRing)
    {
        // Any two directions across the centre will do; the least aligned world axis gives the
        // steadiest pair.
        var reference = Math.Abs(centre.X) < 0.6 ? Vector3.UnitX : Vector3.UnitY;
        var u = centre.Cross(reference).Normalize();
        var w = centre.Cross(u);

        for (var ring = 0; ring < degrees.Count; ring++)
        {
            var tilt = degrees[ring] * Math.PI / 180.0;

            // Alternate rings are turned half a step, so the second fills the gaps of the first.
            var offset = ring % 2 == 0 ? 0 : Math.PI / perRing;

            for (var k = 0; k < perRing; k++)
            {
                var angle = offset + ((2 * Math.PI * k) / perRing);
                var across = (u * Math.Cos(angle)) + (w * Math.Sin(angle));

                yield return ((centre * Math.Cos(tilt)) + (across * Math.Sin(tilt))).Normalize();
            }
        }
    }
}
