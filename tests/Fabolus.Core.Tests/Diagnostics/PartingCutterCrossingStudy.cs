using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Tests.Diagnostics;
using Fabolus.Tests.Fixtures;
using Xunit;
using Xunit.Abstractions;

namespace Fabolus.Core.Tests.Diagnostics;

/// <summary>
/// Where the loft's cutter passes through itself. The refusal says how many times and not where, and
/// where is what says whose it is: beside a sharp turn of the line it is the line's, out at the
/// mould's wall or along a fold of the thickening it is the surface's.
///
/// <para>
/// FABOLUS_STUDY_AXES is a list separated by semicolons of "choose" (the axis the recipe resolves),
/// "normal" (the line's best-fit normal) and "tilt:degrees,bearing" (that far off the normal, toward
/// that bearing about it). Each is built and reported in turn.
/// </para>
/// </summary>
[Collection("GeometryEngine collection")]
[Trait("Category", "Diagnostics")]
public class PartingCutterCrossingStudy
{
    private readonly IGeometryEngine _engine;
    private readonly PartingMeshFeature _sut;
    private readonly ITestOutputHelper _out;

    public PartingCutterCrossingStudy(GeometryEngineFixture fixture, ITestOutputHelper output)
    {
        _engine = fixture.Engine;
        _sut = new PartingMeshFeature(_engine);
        _out = output;
    }

    private static PartingLineParameters Line => new()
    {
        Source = PartingLineSource.ExtrusionBorder,
        PullDirection = Vector3.UnitY,
        Fairing = Environment.GetEnvironmentVariable("FABOLUS_LINE_FAIRING") == "off"
            ? null
            : PartingLineFairingOptions.Default with
            {
                BackwardStepMm = double.Parse(
                    Environment.GetEnvironmentVariable("FABOLUS_BACKWARD_STEP") ?? "1", System.Globalization.CultureInfo.InvariantCulture),
            },
    };

    /// <summary>The loft as the view asks for it.</summary>
    private static PartingMeshParameters Loft => PartingMeshParameters.Default with
    {
        AxisSource = PartingMeshAxisSource.LineFootprint,
        AxisFit = PartingAxisOptions.Default with { Objective = PartingAxisObjective.Loft },
        Sweep = PartingMeshSweep.MouldLoft,
        SplitMethod = PartingSplitMethod.SeveredComponents,
        Thickening = PartingMeshThickening.ExtrudeFacingFolds,
        Loft = new PartingLoftOptions { SealBleedRing = true },
        Depth = PartingMeshParameters.DefaultDepth,
        FlangeMaxSlopeDeg = 80.0,
        NormalFollowMm = 100.0,
        RawFlange = false,
        NormalSmoothingPasses = 5,
        Verification = PartingSplitVerification.Checked,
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
    public void WhereTheCutterCrossesItself(string file)
    {
        var mould = SavedMoulds.Mould(SavedMoulds.Open(_engine, Asset(file)).Value).Value;
        var body = _sut.GetBodyMesh(mould).Value;
        var line = _sut.GeneratePartingLineFromBody(body, Line).Value;
        var normal = PartingAxisFit.FittedNormal(line.Loops[0]);

        string asked = Environment.GetEnvironmentVariable("FABOLUS_STUDY_AXES") ?? "choose;normal";
        foreach (string one in asked.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var recipe = Loft;
            if (one == "normal")
            {
                recipe = recipe with { AxisSource = PartingMeshAxisSource.PullDirection, Axis = normal };
            }
            else if (one.StartsWith("tilt:"))
            {
                var parts = one[5..].Split(',').Select(v => double.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                recipe = recipe with { AxisSource = PartingMeshAxisSource.PullDirection, Axis = Tilted(normal, parts[0], parts[1]) };
            }

            Report(file, one, mould, body, line, recipe, normal);
        }
    }

    private void Report(string file, string name, MouldMesh mould, BodyMesh body, PartingLine line, PartingMeshParameters recipe, Vector3 normal)
    {
        var resolved = PartingMeshFeature.ResolveAxis(line, recipe).Value;
        var axis = resolved.Axis.Normalize();
        double off = Math.Acos(Math.Clamp(Math.Abs(axis.Dot(normal)), 0.0, 1.0)) * 180.0 / Math.PI;

        var contour = _sut.GenerateOuterContour(mould, resolved);
        if (contour.IsFailure) { _out.WriteLine($"=== {file}: {name}: no contour - {contour.Error.Description}"); return; }

        var surface = _sut.GenerateFlangeSurface(line, contour.Value, resolved, body);
        if (surface.IsFailure) { _out.WriteLine($"=== {file}: {name}: no surface - {surface.Error.Description}"); return; }

        var cutter = _sut.ExtrudeFlange(surface.Value, resolved);
        if (cutter.IsFailure) { _out.WriteLine($"=== {file}: {name}: no cutter - {cutter.Error.Description}"); return; }

        int surfaceCount = _engine.Evaluators.CountSelfIntersections(surface.Value).Value;
        int cutterCount = _engine.Evaluators.CountSelfIntersections(cutter.Value).Value;
        var along = PartingAxisFit.Score(line, axis);
        _out.WriteLine(
            $"=== {file}: {name}: axis {off:F2} deg off the normal; surface crosses itself {surfaceCount} times, cutter {cutterCount}; " +
            $"line from here: {along.FootprintCrossings} crossings, {along.BackSteps} steps back ({along.BackwardDeg:F2} deg), {along.SteepLengthMm:F1} mm steep");
        _out.WriteLine($"  SUMMARY | {Path.GetFileNameWithoutExtension(file)} | {name} | {off:F2} | {surfaceCount} | {cutterCount} | {along.BackSteps} | {along.BackwardDeg:F2} | {along.SteepLengthMm:F1} |");

        if (cutterCount == 0) return;

        // Which pairs of the cutter's triangles pass through each other, and where on the line that is.
        var mesh = cutter.Value;
        var v = mesh.Vertices;
        var t = mesh.Triangles;
        int count = t.Length / 3;
        var low = new Vector3[count];
        var high = new Vector3[count];
        for (int f = 0; f < count; f++)
        {
            var (a, b, c) = (v[t[3 * f]], v[t[(3 * f) + 1]], v[t[(3 * f) + 2]]);
            low[f] = new Vector3(Math.Min(a.X, Math.Min(b.X, c.X)), Math.Min(a.Y, Math.Min(b.Y, c.Y)), Math.Min(a.Z, Math.Min(b.Z, c.Z)));
            high[f] = new Vector3(Math.Max(a.X, Math.Max(b.X, c.X)), Math.Max(a.Y, Math.Max(b.Y, c.Y)), Math.Max(a.Z, Math.Max(b.Z, c.Z)));
        }

        // The line by arc length, loop by loop, to say where a crossing is beside.
        var stations = new List<(int Loop, int Index, double AtMm, Vector3 P)>();
        for (int l = 0; l < line.Loops.Count; l++)
        {
            double at = 0.0;
            for (int i = 0; i < line.Loops[l].Count; i++)
            {
                stations.Add((l, i, at, line.Loops[l][i]));
                at += line.Loops[l][i].DistanceTo(line.Loops[l][(i + 1) % line.Loops[l].Count]);
            }
        }

        var centre = Vector3.Zero;
        foreach (var p in line.Loops[0]) centre += p;
        centre = centre * (1.0 / line.Loops[0].Count);

        int found = 0;
        for (int f = 0; f < count; f++)
        {
            for (int g = f + 1; g < count; g++)
            {
                if (low[f].X > high[g].X || low[g].X > high[f].X || low[f].Y > high[g].Y || low[g].Y > high[f].Y
                    || low[f].Z > high[g].Z || low[g].Z > high[f].Z)
                    continue;

                var one = new[] { v[t[3 * f]], v[t[(3 * f) + 1]], v[t[(3 * f) + 2]] };
                var other = new[] { v[t[3 * g]], v[t[(3 * g) + 1]], v[t[(3 * g) + 2]] };
                if (one.Any(p => other.Any(q => p.DistanceTo(q) < 1e-7))) continue;   // neighbours
                if (!Pierces(one, other, out var where) && !Pierces(other, one, out where)) continue;

                found++;
                if (found > 40) continue;

                var nearest = stations.OrderBy(s => s.P.DistanceTo(where)).First();
                var loop = line.Loops[nearest.Loop];
                int n = loop.Count;
                string turns = string.Join(" ", Enumerable.Range(-3, 7).Select(k =>
                {
                    int i = ((nearest.Index + k) % n + n) % n;
                    var before = loop[i] - loop[(i - 1 + n) % n];
                    var after = loop[(i + 1) % n] - loop[i];
                    double turn = Math.Acos(Math.Clamp(before.Normalize().Dot(after.Normalize()), -1.0, 1.0)) * 180.0 / Math.PI;
                    return $"{turn:F0}/{after.Length:F2}";
                }));

                _out.WriteLine(
                    $"    triangles {f} and {g} at ({where.X:F1}, {where.Y:F1}, {where.Z:F1}): {nearest.P.DistanceTo(where):F2} mm from the line, loop {nearest.Loop} point {nearest.Index} at {nearest.AtMm:F0} mm; " +
                    $"{Along(where - centre, axis):F1} mm along the axis from the line's centre, {Across(where - centre, axis):F1} mm out; " +
                    $"faces {Facing(one, axis):F2} and {Facing(other, axis):F2} to the axis, areas {Area(one):F3} and {Area(other):F3} mm2; " +
                    $"turn/step of the line there: {turns}");
            }
        }

        _out.WriteLine($"  {found} pairs of triangles pass through each other");
    }

    /// <summary>True when an edge of <paramref name="edges"/> passes through the inside of <paramref name="face"/>.</summary>
    private static bool Pierces(Vector3[] edges, Vector3[] face, out Vector3 where)
    {
        where = Vector3.Zero;
        var e1 = face[1] - face[0];
        var e2 = face[2] - face[0];
        var normal = e1.Cross(e2);
        double size = normal.Length;
        if (size < 1e-12) return false;

        for (int k = 0; k < 3; k++)
        {
            var from = edges[k];
            var to = edges[(k + 1) % 3];
            double a = (from - face[0]).Dot(normal);
            double b = (to - face[0]).Dot(normal);
            if (a * b >= 0.0) continue;

            var p = from + ((to - from) * (a / (a - b)));
            var q = p - face[0];
            double d11 = e1.Dot(e1), d12 = e1.Dot(e2), d22 = e2.Dot(e2);
            double q1 = q.Dot(e1), q2 = q.Dot(e2);
            double det = (d11 * d22) - (d12 * d12);
            if (Math.Abs(det) < 1e-18) continue;

            double s = ((q1 * d22) - (q2 * d12)) / det;
            double r = ((q2 * d11) - (q1 * d12)) / det;
            const double Inside = 1e-9;
            if (s > Inside && r > Inside && s + r < 1.0 - Inside)
            {
                where = p;
                return true;
            }
        }

        return false;
    }

    private static double Along(Vector3 offset, Vector3 axis) => offset.Dot(axis);

    private static double Across(Vector3 offset, Vector3 axis) => (offset - (axis * offset.Dot(axis))).Length;

    private static double Facing(Vector3[] face, Vector3 axis)
    {
        var normal = (face[1] - face[0]).Cross(face[2] - face[0]);
        return normal.Length < 1e-12 ? 0.0 : normal.Normalize().Dot(axis);
    }

    private static double Area(Vector3[] face) => 0.5 * (face[1] - face[0]).Cross(face[2] - face[0]).Length;

    /// <summary>The normal turned <paramref name="degrees"/> toward the bearing <paramref name="bearingDeg"/> about itself.</summary>
    private static Vector3 Tilted(Vector3 normal, double degrees, double bearingDeg)
    {
        var seed = Math.Abs(normal.Dot(Vector3.UnitY)) < 0.9 ? Vector3.UnitY : Vector3.UnitX;
        var u = seed.Cross(normal).Normalize();
        var w = normal.Cross(u);
        double tilt = degrees * Math.PI / 180.0, bearing = bearingDeg * Math.PI / 180.0;
        return ((normal * Math.Cos(tilt)) + (u * (Math.Sin(tilt) * Math.Cos(bearing))) + (w * (Math.Sin(tilt) * Math.Sin(bearing)))).Normalize();
    }

    private static string Asset(string name)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !Directory.Exists(Path.Combine(directory.FullName, "tests", "files", "3mf")))
            directory = directory.Parent;

        return Path.Combine(directory!.FullName, "tests", "files", "3mf", name);
    }
}
