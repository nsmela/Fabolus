using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Tests.Diagnostics;
using Fabolus.Tests.Fixtures;
using Xunit;
using Xunit.Abstractions;

namespace Fabolus.Core.Tests.Diagnostics;

/// <summary>
/// Two measurements of what the mould loft is handed, as opposed to what it does with it: where the
/// body faces back at the loft's own centre, so the flange leaves the line into the body, and how much
/// of the body's skin faces away from the pull on its own side of the line whatever surface is used.
/// </summary>
[Collection("GeometryEngine collection")]
[Trait("Category", "Diagnostics")]
public class SplitMouldLoftStudy
{
    private readonly IGeometryEngine _engine;
    private readonly PartingMeshFeature _sut;
    private readonly ITestOutputHelper _out;

    public SplitMouldLoftStudy(GeometryEngineFixture fixture, ITestOutputHelper output)
    {
        _engine = fixture.Engine;
        _sut = new PartingMeshFeature(_engine);
        _out = output;
    }

    private static PartingLineParameters LineRecipe => new()
    {
        Source = PartingLineSource.ExtrusionBorder,
        PullDirection = Vector3.UnitY,
    };

    private static PartingMeshParameters MeshRecipe(PartingMeshAxisSource source) => PartingMeshParameters.Default with
    {
        AxisSource = source,
        Sweep = PartingMeshSweep.MouldLoft,
        Axis = Vector3.UnitY,
    };

    /// <summary>
    /// Where the loft leaves the line into the body. The loft goes outward from its centre; where the
    /// body's surface at the line faces that centre instead of away from it, the first rings of the
    /// flange are inside the body, the strip bled in beside them lies back against them, and the line
    /// the mould actually parts on is wherever the flange comes out again. Counted over the whole outer
    /// loop, and listed a point at a time where it happens.
    /// </summary>
    [DiagnosticTheory]
    [InlineData("chin.3mf")]
    [InlineData("ear.3mf")]
    [InlineData("eye.3mf")]
    [InlineData("larynx_large.3mf")]
    [InlineData("larynx_small.3mf")]
    [InlineData("nose.3mf")]
    [InlineData("scalp.3mf")]
    [InlineData("test bolus standard.3mf")]
    public void LoftLaunch(string file)
    {
        var mould = SavedMoulds.Mould(SavedMoulds.Open(_engine, Asset(file)).Value).Value;
        var body = _sut.GetBodyMesh(mould).Value;
        var line = _sut.GeneratePartingLineFromBody(body, LineRecipe).Value;
        var bodyIndex = _engine.Spatial.IndexFor(body.Mesh).Value;
        var tools = new PartingTools(_engine);
        var loop = line.Loops[0];
        int n = loop.Count;
        var outward = OutwardAlong(tools, body.Mesh, loop);

        foreach (var source in new[] { PartingMeshAxisSource.PartingLine, PartingMeshAxisSource.LineFootprint })
        {
            var axis = PartingMeshFeature.ResolveAxis(line, MeshRecipe(source)).Value.Axis.Normalize();
            var loft = tools.GenerateMouldLoftFlangeMesh(loop, axis, body.Mesh, mould.Mesh).Value;

            // The loft's vertices are its rings end to end: the bleed ring, the line, then outward.
            Vector3 Ring(int ring, int i) => loft.Vertices[(ring * n) + i];

            int into = 0;
            double length = 0, deepest = 0;
            var rows = new List<string>();
            for (int i = 0; i < n; i++)
            {
                var leaving = (Ring(2, i) - loop[i]).Normalize();
                double facing = outward[i].Dot(leaving);
                if (facing >= 0) continue;

                into++;
                length += loop[i].DistanceTo(loop[(i + 1) % n]);
                double inside = Enumerable.Range(2, 8).Min(r => bodyIndex.SignedDistance(Ring(r, i)));
                deepest = Math.Min(deepest, inside);
                double fold = Math.Acos(Math.Clamp((Ring(0, i) - loop[i]).Normalize().Dot(leaving), -1, 1)) * 180 / Math.PI;
                rows.Add($"    point {i,3} at height {loop[i].Dot(axis),6:F1}: body faces {Math.Acos(Math.Clamp(facing, -1, 1)) * 180 / Math.PI,4:F0} deg from the way the loft leaves, " +
                         $"bled strip {fold,4:F0} deg from the flange, flange up to {-inside:F1} mm inside the body");
            }

            _out.WriteLine(
                $"=== {file} axis {source}: the loft leaves into the body at {into} of {n} points, {length:F1} mm of line, up to {-deepest:F1} mm deep");
            foreach (var row in rows.Take(40)) _out.WriteLine(row);
        }
    }

    /// <summary>
    /// How much of the body's own skin faces away from the pull on the side of the line it is on - the
    /// overhang that is in the body and the line, whatever the flange does. The line cuts the skin into
    /// regions; each is pulled the way most of it faces, and what faces the other way by more than a
    /// few degrees is counted against it. A body whose skin the line does not cut in two comes back as
    /// one region, and its figure means nothing.
    /// </summary>
    [DiagnosticTheory]
    [InlineData("chin.3mf")]
    [InlineData("ear.3mf")]
    [InlineData("eye.3mf")]
    [InlineData("larynx_large.3mf")]
    [InlineData("larynx_small.3mf")]
    [InlineData("nose.3mf")]
    [InlineData("scalp.3mf")]
    [InlineData("test bolus standard.3mf")]
    public void SkinAgainstThePull(string file)
    {
        var mould = SavedMoulds.Mould(SavedMoulds.Open(_engine, Asset(file)).Value).Value;
        var body = _sut.GetBodyMesh(mould).Value;
        var line = _sut.GeneratePartingLineFromBody(body, LineRecipe).Value;
        var bodyIndex = _engine.Spatial.IndexFor(body.Mesh).Value;

        var vertices = body.Mesh.Vertices;
        var triangles = body.Mesh.Triangles;
        int faces = triangles.Length / 3;

        // Faces the line passes over, found by walking it a tenth of a millimetre at a time.
        var under = new bool[faces];
        foreach (var loop in line.Loops)
            for (int i = 0; i < loop.Count; i++)
            {
                var a = loop[i];
                var b = loop[(i + 1) % loop.Count];
                int steps = Math.Max(1, (int)Math.Ceiling(a.DistanceTo(b) / 0.1));
                for (int k = 0; k < steps; k++)
                {
                    var hit = bodyIndex.ClosestPoint(a + ((b - a) * ((double)k / steps)));
                    if (hit.HasValue) under[hit.Value.Triangle] = true;
                }
            }

        var across = new Dictionary<(int, int), List<int>>();
        for (int f = 0; f < faces; f++)
            for (int k = 0; k < 3; k++)
            {
                var key = Edge(f, k);
                if (!across.TryGetValue(key, out var list)) across[key] = list = new List<int>(2);
                list.Add(f);
            }

        // The line clips corners of faces no step of the walk lands on, and one such face joins the
        // two sides. So the regions are found with every face touching one under the line taken out
        // as well, and then grown back over those: each is reached from one side or the other.
        var touched = new bool[vertices.Length];
        for (int f = 0; f < faces; f++)
            if (under[f]) for (int k = 0; k < 3; k++) touched[triangles[(3 * f) + k]] = true;

        var region = Enumerable.Repeat(-1, faces).ToArray();
        int regions = 0;
        var grow = new Queue<int>();
        for (int seed = 0; seed < faces; seed++)
        {
            if (Near(seed) || region[seed] >= 0) continue;

            var queue = new Queue<int>();
            queue.Enqueue(seed);
            region[seed] = regions;
            while (queue.Count > 0)
            {
                int f = queue.Dequeue();
                grow.Enqueue(f);
                for (int k = 0; k < 3; k++)
                    foreach (int g in across[Edge(f, k)])
                        if (!Near(g) && region[g] < 0) { region[g] = regions; queue.Enqueue(g); }
            }

            regions++;
        }

        while (grow.Count > 0)
        {
            int f = grow.Dequeue();
            for (int k = 0; k < 3; k++)
                foreach (int g in across[Edge(f, k)])
                    if (!under[g] && region[g] < 0) { region[g] = region[f]; grow.Enqueue(g); }
        }

        var area = new double[faces];
        var normal = new Vector3[faces];
        for (int f = 0; f < faces; f++)
        {
            var a = vertices[triangles[3 * f]];
            var cross = (vertices[triangles[(3 * f) + 1]] - a).Cross(vertices[triangles[(3 * f) + 2]] - a);
            area[f] = cross.Length * 0.5;
            normal[f] = area[f] > 1e-12 ? cross.Normalize() : Vector3.Zero;
        }

        double total = area.Sum();
        double underLine = Enumerable.Range(0, faces).Where(f => under[f]).Sum(f => area[f]);

        foreach (var source in new[] { PartingMeshAxisSource.PartingLine, PartingMeshAxisSource.LineFootprint })
        {
            var axis = PartingMeshFeature.ResolveAxis(line, MeshRecipe(source)).Value.Axis.Normalize();
            double past3 = 0, past30 = 0;
            var parts = new List<string>();
            for (int r = 0; r < regions; r++)
            {
                var mine = Enumerable.Range(0, faces).Where(f => region[f] == r).ToList();
                double size = mine.Sum(f => area[f]);
                if (size < total * 0.01) continue;

                double pull = mine.Sum(f => area[f] * normal[f].Dot(axis)) >= 0 ? 1.0 : -1.0;
                double against3 = mine.Where(f => normal[f].Dot(axis) * pull < -Math.Sin(3 * Math.PI / 180)).Sum(f => area[f]);
                double against30 = mine.Where(f => normal[f].Dot(axis) * pull < -0.5).Sum(f => area[f]);
                past3 += against3;
                past30 += against30;
                parts.Add($"{100 * size / total:F0}% pulled {(pull > 0 ? "up" : "down")}, {100 * against3 / size:F1}% of it against");
            }

            _out.WriteLine(
                $"{file,-24} axis {source,-13}: skin {total,6:F0} mm2 in {parts.Count} region(s) [{string.Join("; ", parts)}], {100 * underLine / total:F1}% under the line; " +
                $"against its pull by more than 3 deg {100 * past3 / total,5:F1}% ({past3,6:F0} mm2), by more than 30 deg {100 * past30 / total,5:F1}% ({past30,6:F0} mm2)" +
                (parts.Count == 1 ? "  <- the line does not cut the skin in two: not a measurement" : ""));
        }

        bool Near(int f) =>
            touched[triangles[3 * f]] || touched[triangles[(3 * f) + 1]] || touched[triangles[(3 * f) + 2]];

        (int, int) Edge(int f, int k)
        {
            int a = triangles[(3 * f) + k], b = triangles[(3 * f) + ((k + 1) % 3)];
            return a < b ? (a, b) : (b, a);
        }
    }

    /// <summary>
    /// The direction the loft's bleed ring is sent along at each point of a loop, the other way round:
    /// the body's smoothed normal there, taken square to the line. Built as the loft builds it.
    /// </summary>
    private static Vector3[] OutwardAlong(PartingTools tools, IMesh body, IReadOnlyList<Vector3> loop)
    {
        int n = loop.Count;
        var normals = tools.SampleSurfaceNormals(body, loop).Value.ToArray();
        for (int pass = 0; pass < 2; pass++)
        {
            var blended = new Vector3[n];
            for (int i = 0; i < n; i++) blended[i] = normals[(i - 1 + n) % n] + (normals[i] * 2.0) + normals[(i + 1) % n];
            for (int i = 0; i < n; i++) normals[i] = blended[i].LengthSquared > 1e-12 ? blended[i].Normalize() : normals[i];
        }

        var outward = new Vector3[n];
        for (int i = 0; i < n; i++)
        {
            var tangent = (loop[(i + 1) % n] - loop[(i - 1 + n) % n]).Normalize();
            var square = normals[i] - (tangent * normals[i].Dot(tangent));
            outward[i] = square.LengthSquared > 1e-12 ? square.Normalize() : normals[i];
        }

        return outward;
    }

    private static string Asset(string name)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "tests", "files")))
            dir = dir.Parent;

        return Path.Combine(dir!.FullName, "tests", "files", "3mf", name);
    }
}
