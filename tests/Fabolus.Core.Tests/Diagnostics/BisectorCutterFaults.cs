using System.Diagnostics;
using System.Text;
using Fabolus.Core.Features.MeshIO;
using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Tests.Diagnostics;
using Fabolus.Tests.Fixtures;
using Xunit;
using Xunit.Abstractions;

namespace Fabolus.Core.Tests.Diagnostics;

/// <summary>
/// Where the skin bisector's cutter goes wrong, stage by stage, on every saved mould: the closed solid
/// the level set returns, the open sheet <see cref="SkinBisector"/> strips it down to, the slab that
/// sheet is thickened into, and - for comparison - the mould cut with the level set's solid itself, no
/// sheet and no slab. Also how much of each skin faces the wrong way for a pull along the fitted axis,
/// and along the best direction there is, which is what no parting surface between them can undo.
/// Appends its lines to the file named by <c>FABOLUS_DIAG_OUT</c> when that is set.
/// </summary>
[Collection("GeometryEngine collection")]
[Trait("Category", "Diagnostics")]
public class BisectorCutterFaults
{
    private readonly IGeometryEngine _engine;
    private readonly PartingMeshFeature _sut;
    private readonly ITestOutputHelper _out;
    private readonly StringBuilder _report = new();

    public BisectorCutterFaults(GeometryEngineFixture fixture, ITestOutputHelper output)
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

    private static PartingMeshParameters MeshRecipe => PartingMeshParameters.Default with
    {
        AxisSource = PartingMeshAxisSource.PartingLine,
        Sweep = PartingMeshSweep.SkinBisector,
        SplitMethod = PartingSplitMethod.SeveredComponents,
        Thickening = PartingMeshThickening.Extrude,
        Depth = PartingMeshParameters.DefaultDepth,
        Axis = Vector3.UnitY,
    };

    [DiagnosticTheory]
    [InlineData("chin.3mf")]
    [InlineData("ear.3mf")]
    [InlineData("eye.3mf")]
    [InlineData("larynx_large.3mf")]
    [InlineData("larynx_small.3mf")]
    [InlineData("nose.3mf")]
    [InlineData("scalp.3mf")]
    [InlineData("test bolus standard.3mf")]
    public void Stages(string file)
    {
        string id = Path.GetFileNameWithoutExtension(file).Replace(' ', '_');
        var workspace = new ImportMesh(_engine).Execute(Workspace.CreateEmpty(), Asset(file)).Value;
        var mould = MouldMesh.Create(workspace.GetActiveMesh().Value, workspace.GetActiveRecord().Value).Value;
        var body = _sut.GetBodyMesh(mould).Value;
        var line = _sut.GeneratePartingLineFromBody(body, LineRecipe).Value;
        var resolved = PartingMeshFeature.ResolveAxis(line, MeshRecipe).Value;
        var axis = resolved.Axis.Normalize();
        double mouldVolume = Volume(mould.Mesh);

        Say($"=== {id}");

        // ------------------------------------------------------------ the level set's own solid
        var clock = Stopwatch.StartNew();
        var solidResult = SkinBisector.Solid(_engine, line, body.Mesh, mould.Mesh);
        if (solidResult.IsFailure) { Say($"  level set FAILED: {solidResult.Error.Description}"); Flush(); return; }
        var (solid, min, max) = solidResult.Value;
        Say($"  level-set solid   {Topology(solid)}  ({clock.ElapsedMilliseconds} ms)");

        // ------------------------------------------------------------ the sheet stripped from it
        var bodyIndex = _engine.Spatial.IndexFor(body.Mesh).Value;
        var sheet = SkinBisector.Surface(_engine, solid, min, max, bodyIndex, 2.5).Value;
        var boxOnly = SkinBisector.Surface(_engine, solid, min, max, bodyIndex, double.MaxValue).Value;
        Say($"  sheet (bleed 2.5) {Sheet(sheet)}");
        Say($"  sheet (box only)  {Sheet(boxOnly)}");

        // ------------------------------------------------------------ the slab it is thickened into
        var raw = new PartingTools(_engine).ExtrudeFlange(sheet, resolved.Axis, resolved.Depth);
        if (raw.IsSuccess)
        {
            Say($"  slab, as extruded {Topology(raw.Value)}");
            Say($"                    crossings lie: {Where(raw.Value, sheet)}");
        }
        else Say($"  slab FAILED: {raw.Error.Description}");

        var repaired = _sut.ExtrudeFlange(sheet, resolved);
        if (repaired.IsSuccess) Say($"  slab, repaired    {Topology(repaired.Value)}");

        var rawBoxOnly = new PartingTools(_engine).ExtrudeFlange(boxOnly, resolved.Axis, resolved.Depth);
        if (rawBoxOnly.IsSuccess) Say($"  slab of box-only  {Topology(rawBoxOnly.Value)}");

        // ------------------------------------------------------------ cut with the solid itself
        clock.Restart();
        var outside = _engine.Booleans.Subtract(mould.Mesh, solid);
        var inside = _engine.Booleans.Intersect(mould.Mesh, solid);
        long cutMs = clock.ElapsedMilliseconds;
        if (outside.IsFailure || inside.IsFailure)
        {
            Say($"  cut with the solid FAILED: {(outside.IsFailure ? outside.Error : inside.Error).Description}");
        }
        else
        {
            double a = Volume(outside.Value), b = Volume(inside.Value);
            Say($"  mould - solid     {Topology(outside.Value)}  {100 * a / mouldVolume:F1}% in {Pieces(outside.Value)}");
            Say($"  mould ∩ solid     {Topology(inside.Value)}  {100 * b / mouldVolume:F1}% in {Pieces(inside.Value)}");
            Say($"                    volume: mould {mouldVolume:F1}, halves {a + b:F1}, difference {a + b - mouldVolume:F3} mm³  ({cutMs} ms)");
        }

        // ------------------------------------------------------------ the skins against a pull
        var skins = SkinBisector.Skins(_engine, body.Mesh, line, SkinBisector.DefaultSkinMarginMm);
        if (skins.IsSuccess)
        {
            var normals = Normals(skins.Value.A, +1).Concat(Normals(skins.Value.B, -1)).ToArray();
            double total = normals.Sum(n => n.Area);
            double along = Math.Min(Wrong(normals, axis), Wrong(normals, -axis));
            var (best, least) = BestPull(normals);
            double tilt = Math.Acos(Math.Min(1.0, Math.Abs(best.Dot(axis)))) * 180 / Math.PI;
            Say($"  skins             {total:F0} mm²; facing the wrong way along the fitted axis {along:F0} mm² ({100 * along / total:F1}%), " +
                $"least over all directions {least:F0} mm² ({100 * least / total:F1}%) at {tilt:F0}° from the axis");
        }

        Flush();
    }

    // ==================================================================== measures

    private string Topology(IMesh mesh)
    {
        var t = _engine.Evaluators.ValidateTopology(mesh).Value;
        int crossings = _engine.Evaluators.CountSelfIntersections(mesh).Value;
        return $"{mesh.TriangleCount,7}t  closed {(t.IsClosed ? "yes" : $"NO ({t.BoundaryEdgeCount} open)")}, " +
               $"edges >2 faces {t.NonManifoldEdgeCount}, wound against {t.InconsistentWindingEdgeCount}, " +
               $"degenerate {t.DegenerateTriangleCount}, duplicate verts {t.DuplicateVertexCount}, shells {t.ShellCount}, " +
               $"watertight {(t.IsWatertight ? "yes" : "NO")}, crossings {crossings}";
    }

    /// <summary>An open sheet: its boundary, and the vertices where that boundary touches itself.</summary>
    private string Sheet(IMesh mesh)
    {
        var (boundary, overused) = Edges(mesh);
        var at = new Dictionary<int, int>();
        foreach (var (a, b) in boundary)
        {
            at[a] = at.GetValueOrDefault(a) + 1;
            at[b] = at.GetValueOrDefault(b) + 1;
        }

        int pinches = at.Count(v => v.Value > 2);
        int crossings = _engine.Evaluators.CountSelfIntersections(mesh).Value;
        int shells = _engine.Evaluators.ValidateTopology(mesh).Value.ShellCount;
        return $"{mesh.TriangleCount,7}t  boundary edges {boundary.Count}, edges >2 faces {overused}, " +
               $"pinch vertices {pinches}, shells {shells}, crossings {crossings}";
    }

    private static (List<(int A, int B)> Boundary, int Overused) Edges(IMesh mesh)
    {
        var ts = mesh.Triangles;
        var count = new Dictionary<(int, int), int>();
        for (int f = 0; f + 2 < ts.Length; f += 3)
        {
            for (int k = 0; k < 3; k++)
            {
                int a = ts[f + k], b = ts[f + ((k + 1) % 3)];
                var key = a < b ? (a, b) : (b, a);
                count[key] = count.GetValueOrDefault(key) + 1;
            }
        }

        return (count.Where(e => e.Value == 1).Select(e => e.Key).ToList(), count.Count(e => e.Value > 2));
    }

    /// <summary>
    /// Whether the slab's crossing faces sit at the sheet's open edge, on a crease of the sheet, or in
    /// its smooth interior - which says what about the thickening made them.
    /// </summary>
    private string Where(IMesh slab, IMesh sheet)
    {
        var centroids = SelfIntersectingFaces.Centroids(slab);
        if (centroids.Length == 0) return "none";

        var vs = sheet.Vertices;
        var ts = sheet.Triangles;
        var (boundary, _) = Edges(sheet);
        var rim = boundary.SelectMany(e => new[] { vs[e.A], vs[e.B] }).ToArray();

        // A vertex is on a crease when the faces round it disagree about the normal by more than 45°.
        var first = new Vector3?[vs.Length];
        var creased = new bool[vs.Length];
        for (int f = 0; f + 2 < ts.Length; f += 3)
        {
            var n = (vs[ts[f + 1]] - vs[ts[f]]).Cross(vs[ts[f + 2]] - vs[ts[f]]);
            if (n.Length < 1e-12) continue;
            n = n.Normalize();
            for (int k = 0; k < 3; k++)
            {
                int v = ts[f + k];
                if (first[v] is null) first[v] = n;
                else if (first[v]!.Value.Dot(n) < 0.7071) creased[v] = true;
            }
        }

        var creases = Enumerable.Range(0, vs.Length).Where(v => creased[v]).Select(v => vs[v]).ToArray();
        const double near = 1.5;
        int atRim = 0, atCrease = 0, elsewhere = 0;
        foreach (var c in centroids)
        {
            if (Within(rim, c, near)) atRim++;
            else if (Within(creases, c, near)) atCrease++;
            else elsewhere++;
        }

        return $"{centroids.Length} faces: {atRim} within {near} mm of the sheet's open edge, {atCrease} at a crease (>45°), {elsewhere} elsewhere";
    }

    private static bool Within(Vector3[] points, Vector3 p, double distance)
    {
        double limit = distance * distance;
        foreach (var q in points)
            if ((q - p).LengthSquared < limit) return true;
        return false;
    }

    private string Pieces(IMesh mesh)
    {
        var parts = _engine.Evaluators.SeparateComponents(mesh);
        if (parts.IsFailure) return "? pieces";
        double whole = Math.Max(Volume(mesh), 1e-9);
        var shares = parts.Value.Select(Volume).OrderByDescending(v => v).ToArray();
        return $"{shares.Length} piece(s) [{string.Join(" ", shares.Take(4).Select(v => $"{100 * v / whole:F2}%"))}]";
    }

    /// <summary>Face normals with their areas; <paramref name="side"/> turns one skin over so that both
    /// can be asked the same question: does this face let its half leave along the pull.</summary>
    private static IEnumerable<(Vector3 Normal, double Area)> Normals(IMesh mesh, double side)
    {
        var vs = mesh.Vertices;
        var ts = mesh.Triangles;
        for (int f = 0; f + 2 < ts.Length; f += 3)
        {
            var n = (vs[ts[f + 1]] - vs[ts[f]]).Cross(vs[ts[f + 2]] - vs[ts[f]]);
            double length = n.Length;
            if (length < 1e-12) continue;
            yield return (n * (side / length), length / 2);
        }
    }

    /// <summary>
    /// The skin area that is an undercut when the half over skin A leaves along <paramref name="pull"/>
    /// and the half over skin B leaves against it. A half's cavity wall is the body's surface, with the
    /// mould's material on the side the body's normal points to, so moving that half along a direction
    /// the normal leans away from drives material into the body. Skin B's normals arrive already turned
    /// over, which makes it the one question for both.
    /// </summary>
    private static double Wrong((Vector3 Normal, double Area)[] normals, Vector3 pull) =>
        normals.Where(n => n.Normal.Dot(pull) < -0.05).Sum(n => n.Area);

    private static (Vector3 Direction, double WrongArea) BestPull((Vector3 Normal, double Area)[] normals)
    {
        const int samples = 4000;
        var best = Vector3.UnitY;
        double least = double.MaxValue;
        double golden = Math.PI * (3 - Math.Sqrt(5));
        for (int i = 0; i < samples; i++)
        {
            double y = 1 - (2 * (i + 0.5) / samples);
            double r = Math.Sqrt(Math.Max(0, 1 - (y * y)));
            var d = new Vector3(r * Math.Cos(golden * i), y, r * Math.Sin(golden * i));
            double wrong = Wrong(normals, d);
            if (wrong < least) { least = wrong; best = d; }
        }

        return (best, least);
    }

    private static double Volume(IMesh mesh)
    {
        var vs = mesh.Vertices;
        var ts = mesh.Triangles;
        double total = 0;
        for (int i = 0; i + 2 < ts.Length; i += 3) total += vs[ts[i]].Dot(vs[ts[i + 1]].Cross(vs[ts[i + 2]])) / 6.0;
        return Math.Abs(total);
    }

    private void Say(string text)
    {
        _out.WriteLine(text);
        _report.AppendLine(text);
    }

    private void Flush()
    {
        string? path = Environment.GetEnvironmentVariable("FABOLUS_DIAG_OUT");
        if (!string.IsNullOrWhiteSpace(path)) File.AppendAllText(path, _report.ToString());
    }

    private static string Asset(string name)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "tests", "files")))
            dir = dir.Parent;

        return Path.Combine(dir!.FullName, "tests", "files", "3mf", name);
    }
}
