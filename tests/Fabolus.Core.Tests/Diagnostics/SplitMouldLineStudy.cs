using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Tests.Diagnostics;
using Fabolus.Tests.Fixtures;
using Xunit;
using Xunit.Abstractions;

namespace Fabolus.Core.Tests.Diagnostics;

/// <summary>
/// Measurements behind the split-mould work on the line and the axis (Track C): what the line looks
/// like from the directions round its fitted axis, which of the mould loft's faults are the line's and
/// which are the loft's own, where a thickened cutter crosses itself, and where a seal is breached.
/// </summary>
[Collection("GeometryEngine collection")]
[Trait("Category", "Diagnostics")]
public class SplitMouldLineStudy
{
    private readonly IGeometryEngine _engine;
    private readonly PartingMeshFeature _sut;
    private readonly ITestOutputHelper _out;

    public SplitMouldLineStudy(GeometryEngineFixture fixture, ITestOutputHelper output)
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

    private static PartingMeshParameters MeshRecipe(PartingMeshSweep sweep) => PartingMeshParameters.Default with
    {
        AxisSource = PartingMeshAxisSource.PartingLine,
        Sweep = sweep,
        FlangeMaxSlopeDeg = 80.0,
        NormalFollowMm = 100.0,
        NormalSmoothingPasses = 5,
        Verification = PartingSplitVerification.Checked,
        Axis = Vector3.UnitY,
    };

    /// <summary>
    /// The line seen along its fitted axis and along the best direction within a few bounds of it, and
    /// - for the same two directions - whether any centre at all sees the outer loop's footprint without
    /// a backward step. A footprint that some centre sees whole is star-shaped: its back-steps about
    /// the mean of its points are the loft's choice of centre, not the line.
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
    public void AxisLandscape(string file)
    {
        var mould = SavedMoulds.Mould(SavedMoulds.Open(_engine, Asset(file)).Value).Value;
        var body = _sut.GetBodyMesh(mould).Value;
        var line = _sut.GeneratePartingLineFromBody(body, LineRecipe).Value;

        var fitted = PartingAxisFit.FittedNormal(line.Loops[0]);
        _out.WriteLine($"=== {file}: {line.Loops.Count} loop(s), outer {line.Loops[0].Count} pts");
        Print("fitted", PartingAxisFit.Score(line, fitted), line);

        foreach (double bound in new[] { 5.0, 10.0, 20.0, 30.0, 45.0 })
            Print($"best<={bound:F0}", PartingAxisFit.Choose(line, PartingAxisOptions.Default with { MaxTiltDeg = bound }), line);

        void Print(string name, PartingAxisScore s, PartingLine l)
        {
            var (centreBack, centreSteps) = LeastBackwardOverCentres(l.Loops[0], s.Axis);
            _out.WriteLine(
                $"  {name,-9} axis ({s.Axis.X:F3}, {s.Axis.Y:F3}, {s.Axis.Z:F3}) tilt {s.TiltDeg,5:F1}  crossings {s.FootprintCrossings,2}  " +
                $"back-steps {s.BackSteps,3} ({s.BackwardDeg,6:F2} deg)  steep {s.SteepLengthMm,6:F1} mm  steepest {s.SteepestClimbDeg,4:F1}  " +
                $"height {s.HeightRangeMm,5:F1} | best centre: {centreSteps} back-steps ({centreBack:F2} deg)");
        }
    }

    /// <summary>
    /// The axis each objective chooses for a body's line, beside the line's fitted normal: what a loft
    /// is given and what a height field would be, and how far apart the two are.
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
    public void AxisByObjective(string file)
    {
        var mould = SavedMoulds.Mould(SavedMoulds.Open(_engine, Asset(file)).Value).Value;
        var body = _sut.GetBodyMesh(mould).Value;
        var line = _sut.GeneratePartingLineFromBody(body, LineRecipe).Value;

        string Row(string name, PartingAxisScore s) =>
            $"{file,-24} {name,-12}: tilt {s.TiltDeg,5:F1} deg, crossings {s.FootprintCrossings} + overlaps {s.FootprintOverlaps}, " +
            $"back-steps {s.BackSteps,3} ({s.BackwardDeg:F2} deg), past 45 deg {s.SteepLengthMm,6:F1} mm, steepest {s.SteepestClimbDeg:F0} deg, " +
            $"height range {s.HeightRangeMm:F1} mm";

        var forLoft = PartingAxisFit.Choose(line, PartingAxisOptions.Default with { Objective = PartingAxisObjective.Loft });
        var forField = PartingAxisFit.Choose(line, PartingAxisOptions.Default with { Objective = PartingAxisObjective.HeightField });

        _out.WriteLine(Row("fitted", PartingAxisFit.Score(line, PartingAxisFit.FittedNormal(line.Loops[0]))));
        _out.WriteLine(Row("Loft", forLoft));
        _out.WriteLine(Row("HeightField", forField));
        double apart = Math.Acos(Math.Clamp(forLoft.Axis.Dot(forField.Axis), -1.0, 1.0)) * 180.0 / Math.PI;
        _out.WriteLine($"{file,-24} the two axes are {apart:F1} deg apart");
    }

    /// <summary>
    /// Every stretch of the line that climbs past the print limit against the chosen axis, and what it
    /// would take to bring it under: a stretch that gains <c>h</c> mm of height needs <c>h</c> mm of
    /// travel across the axis to do it at 45 degrees, and has only what it covers now. Moving the line
    /// within its wall - a quarter of the wall either side of centre, the scorecard's mark - can add
    /// at most half a wall of sideways travel to a stretch; what a stretch is short by beyond that can
    /// only come from leaving the rim. The wall is the scorecard's figure for the body.
    /// </summary>
    [DiagnosticTheory]
    [InlineData("chin.3mf", 5.6)]
    [InlineData("ear.3mf", 5.2)]
    [InlineData("eye.3mf", 5.6)]
    [InlineData("larynx_large.3mf", 10.5)]
    [InlineData("larynx_small.3mf", 5.7)]
    [InlineData("nose.3mf", 5.7)]
    [InlineData("scalp.3mf", 5.3)]
    [InlineData("test bolus standard.3mf", 10.9)]
    public void SteepStretches(string file, double wallMm)
    {
        var mould = SavedMoulds.Mould(SavedMoulds.Open(_engine, Asset(file)).Value).Value;
        var body = _sut.GetBodyMesh(mould).Value;
        var line = _sut.GeneratePartingLineFromBody(body, LineRecipe).Value;
        var chosen = PartingAxisFit.Choose(line);
        var axis = chosen.Axis;

        double within = 0, beyond = 0, furthest = 0;
        var rows = new List<string>();
        for (int l = 0; l < line.Loops.Count; l++)
        {
            var loop = line.Loops[l];
            int n = loop.Count;
            bool Steep(int i)
            {
                var step = loop[(i + 1) % n] - loop[i];
                return step.Length > 1e-9 && Math.Abs(step.Dot(axis)) / step.Length > Math.Sin(Math.PI / 4);
            }

            int start = Enumerable.Range(0, n).FirstOrDefault(i => !Steep(i), -1);
            if (start < 0) continue;

            for (int k = 1; k <= n; k++)
            {
                int i = (start + k) % n;
                if (!Steep(i)) continue;

                int first = i;
                double length = 0;
                while (k <= n && Steep((start + k) % n))
                {
                    int j = (start + k) % n;
                    length += loop[j].DistanceTo(loop[(j + 1) % n]);
                    k++;
                }

                int end = (start + k) % n;
                var whole = loop[end] - loop[first];
                double height = Math.Abs(whole.Dot(axis));
                double run = (whole - (axis * whole.Dot(axis))).Length;
                double reach = Math.Sqrt((run * run) + (0.25 * wallMm * wallMm));
                double shortBy = Math.Max(0.0, height - run);
                bool inWall = height <= reach;
                if (inWall) within += length; else beyond += length;
                if (!inWall) furthest = Math.Max(furthest, shortBy / 2.0);
                rows.Add($"    loop {l} points {first}-{end}: {length,5:F1} mm climbing {height,5:F1} mm over {run,5:F1} mm across ({Math.Atan2(height, run) * 180 / Math.PI,2:F0} deg overall), " +
                         $"short of 45 deg by {shortBy,5:F1} mm of travel: {(inWall ? "within the wall's reach" : $"needs the line about {shortBy / 2.0:F1} mm off the rim")}");
            }
        }

        _out.WriteLine(
            $"=== {file}: axis {chosen.TiltDeg:F1} deg off the fitted normal, wall {wallMm} mm: {within + beyond:F1} mm of line past 45 deg in {rows.Count} stretch(es); " +
            $"{within:F1} mm within the wall's reach, {beyond:F1} mm not (furthest about {furthest:F1} mm off the rim)");
        foreach (var row in rows) _out.WriteLine(row);
    }

    /// <summary>
    /// The least doubling back any centre sees the footprint with, over a grid of centres across its
    /// bounds. Zero means the footprint is star-shaped about that centre.
    /// </summary>
    private static (double Deg, int Steps) LeastBackwardOverCentres(IReadOnlyList<Vector3> loop, Vector3 axis)
    {
        var seed = Math.Abs(axis.Dot(Vector3.UnitY)) < 0.9 ? Vector3.UnitY : Vector3.UnitX;
        var u = seed.Cross(axis).Normalize();
        var v = axis.Cross(u);
        var x = loop.Select(p => p.Dot(u)).ToArray();
        var y = loop.Select(p => p.Dot(v)).ToArray();
        int n = x.Length;

        double bestDeg = double.MaxValue;
        int bestSteps = int.MaxValue;
        const int grid = 60;
        for (int gx = 0; gx <= grid; gx++)
        for (int gy = 0; gy <= grid; gy++)
        {
            double cx = x.Min() + ((x.Max() - x.Min()) * gx / grid);
            double cy = y.Min() + ((y.Max() - y.Min()) * gy / grid);

            var bearing = new double[n];
            for (int i = 0; i < n; i++) bearing[i] = Math.Atan2(y[i] - cy, x[i] - cx);
            double turning = 0;
            for (int i = 0; i < n; i++) turning += Wrap(bearing[(i + 1) % n] - bearing[i]);
            if (Math.Abs(turning) < Math.PI) continue;   // the centre is outside the footprint

            double sign = turning >= 0 ? 1 : -1, back = 0;
            int steps = 0;
            for (int i = 0; i < n; i++)
            {
                double step = sign * Wrap(bearing[(i + 1) % n] - bearing[i]);
                if (step < 0) { back -= step; steps++; }
            }

            if (back < bestDeg) { bestDeg = back; bestSteps = steps; }
        }

        return bestDeg == double.MaxValue ? (double.NaN, -1) : (bestDeg * 180 / Math.PI, bestSteps);
    }

    /// <summary>
    /// Where a thickened cutter crosses itself. The flange surface is built under the view's recipe on
    /// the given axis source, thickened, and every face of the cutter that passes through another is
    /// placed: inside the body or out of it, which sheet of the surface it came from, how near the line,
    /// and what the surface was doing there (turned over, a sliver, a sharp crease).
    /// </summary>
    [DiagnosticTheory]
    [InlineData("larynx_small.3mf", PartingMeshSweep.MouldLoft)]
    [InlineData("chin.3mf", PartingMeshSweep.MouldLoft)]
    [InlineData("chin.3mf", PartingMeshSweep.SurfaceSweep)]
    [InlineData("test bolus standard.3mf", PartingMeshSweep.SurfaceSweep)]
    public void CutterCrossings(string file, PartingMeshSweep sweep)
    {
        var mould = SavedMoulds.Mould(SavedMoulds.Open(_engine, Asset(file)).Value).Value;
        var body = _sut.GetBodyMesh(mould).Value;
        var line = _sut.GeneratePartingLineFromBody(body, LineRecipe).Value;
        var bodyIndex = _engine.Spatial.IndexFor(body.Mesh).Value;
        var mouldIndex = _engine.Spatial.IndexFor(mould.Mesh).Value;

        foreach (var source in Enum.GetValues<PartingMeshAxisSource>().Where(s => s != PartingMeshAxisSource.PullDirection))
        {
            var resolved = PartingMeshFeature.ResolveAxis(line, MeshRecipe(sweep) with { AxisSource = source }).Value;
            var axis = resolved.Axis.Normalize();
            var contour = _sut.GenerateOuterContour(mould, resolved).Value;
            var built = _sut.GenerateFlangeSurface(line, contour, resolved, body);
            if (built.IsFailure) { _out.WriteLine($"{file} {sweep} {source}: flange failed, {built.Error.Description}"); continue; }

            var surface = built.Value;
            var raw = new PartingTools(_engine).ExtrudeFlange(surface, axis, resolved.Depth).Value;
            var finished = _sut.ExtrudeFlange(surface, resolved).Value;
            int surfaceCount = _engine.Evaluators.CountSelfIntersections(surface).Value;
            int rawCount = _engine.Evaluators.CountSelfIntersections(raw).Value;
            int finishedCount = _engine.Evaluators.CountSelfIntersections(finished).Value;

            _out.WriteLine(
                $"=== {file} {sweep} axis {source}: surface {surface.TriangleCount} faces x{surfaceCount}, " +
                $"cutter as extruded x{rawCount}, after the repair x{finishedCount} " +
                $"({(ReferenceEquals(raw, finished) || raw.TriangleCount == finished.TriangleCount ? "repair not kept" : "repair kept")})");

            var separability = PartingSeparability.OfFlange(_engine, surface, body.Mesh, mould.Mesh, axis).Value;
            Describe(surface, raw, line, bodyIndex, mouldIndex, separability.Suspect, axis, resolved.Depth);
        }
    }

    private void Describe(
        IMesh surface, IMesh cutter, PartingLine line,
        global::GeometryEngine.Core.Geometry.ISpatialIndex bodyIndex,
        global::GeometryEngine.Core.Geometry.ISpatialIndex mouldIndex,
        IReadOnlyList<bool> suspect, Vector3 axis, double depth)
    {
        var crossing = SelfIntersectingFaces.Centroids(cutter);
        if (crossing.Length == 0) { _out.WriteLine("  no crossing faces found"); return; }

        var vs = surface.Vertices;
        var ts = surface.Triangles;
        int faces = ts.Length / 3;
        var centres = new Vector3[faces];
        var normals = new Vector3[faces];
        var altitude = new double[faces];
        for (int f = 0; f < faces; f++)
        {
            var (a, b, c) = (vs[ts[3 * f]], vs[ts[(3 * f) + 1]], vs[ts[(3 * f) + 2]]);
            centres[f] = (a + b + c) / 3.0;
            var cross = (b - a).Cross(c - a);
            double longest = Math.Max(a.DistanceTo(b), Math.Max(b.DistanceTo(c), c.DistanceTo(a)));
            normals[f] = cross.Length < 1e-12 ? Vector3.Zero : cross.Normalize();
            altitude[f] = longest < 1e-12 ? 0 : cross.Length / longest;
        }

        // The sharpest crease each face sits on: the largest angle to a face across one of its edges.
        var crease = new double[faces];
        var first = new Dictionary<(int, int), int>();
        for (int f = 0; f < faces; f++)
            for (int k = 0; k < 3; k++)
            {
                int a = ts[(3 * f) + k], b = ts[(3 * f) + ((k + 1) % 3)];
                var key = a < b ? (a, b) : (b, a);
                if (!first.TryGetValue(key, out int other)) { first[key] = f; continue; }
                double deg = Math.Acos(Math.Clamp(normals[f].Dot(normals[other]), -1, 1)) * 180 / Math.PI;
                crease[f] = Math.Max(crease[f], deg);
                crease[other] = Math.Max(crease[other], deg);
            }

        // Which sheet a face is on: the surface is the loft followed by one patch per hole, laid end to
        // end, so sheets are its connected components in order of their first face.
        var sheet = Enumerable.Range(0, faces).ToArray();
        int Root(int i) { while (sheet[i] != i) i = sheet[i] = sheet[sheet[i]]; return i; }
        foreach (var (_, f) in first) { }
        var seen = new Dictionary<(int, int), int>();
        for (int f = 0; f < faces; f++)
            for (int k = 0; k < 3; k++)
            {
                int a = ts[(3 * f) + k], b = ts[(3 * f) + ((k + 1) % 3)];
                var key = a < b ? (a, b) : (b, a);
                if (seen.TryGetValue(key, out int other)) sheet[Root(f)] = Root(other);
                else seen[key] = f;
            }
        var sheetIds = Enumerable.Range(0, faces).Select(Root).Distinct().OrderBy(r => r).ToList();

        var loopPoints = line.Loops.SelectMany((l, k) => l.Select((p, i) => (Point: p, Loop: k, Index: i))).ToArray();

        var rows = new List<(int Loop, int Index, double ToLine, bool InBody, bool InMould, int Sheet, bool Turned, double Altitude, double Crease, Vector3 At)>();
        foreach (var at in crossing)
        {
            int nearestFace = 0;
            double best = double.MaxValue;
            for (int f = 0; f < faces; f++)
            {
                double d = at.DistanceSquared(centres[f]);
                if (d < best) { best = d; nearestFace = f; }
            }

            var nearestPoint = loopPoints.OrderBy(p => p.Point.DistanceSquared(at)).First();
            rows.Add((nearestPoint.Loop, nearestPoint.Index, nearestPoint.Point.DistanceTo(at),
                bodyIndex.SignedDistance(at) <= 0, mouldIndex.SignedDistance(at) < 0,
                sheetIds.IndexOf(Root(nearestFace)), suspect[nearestFace], altitude[nearestFace], crease[nearestFace], at));
        }

        _out.WriteLine(
            $"  {rows.Count} crossing faces: {rows.Count(r => r.InBody)} inside the body, {rows.Count(r => !r.InBody && r.InMould)} in the mating face, " +
            $"{rows.Count(r => !r.InMould)} outside the mould; on a turned-over face {rows.Count(r => r.Turned)}; " +
            $"on a face thinner than the cutter ({depth} mm) {rows.Count(r => r.Altitude < depth)}; on a crease past 60 deg {rows.Count(r => r.Crease > 60)}; " +
            $"by sheet [{string.Join(", ", sheetIds.Select((_, k) => rows.Count(r => r.Sheet == k)))}]");

        foreach (var group in rows.GroupBy(r => (r.Loop, Bucket: r.Index / 6)).OrderByDescending(g => g.Count()).Take(12))
        {
            var g = group.ToList();
            var mid = g[g.Count / 2];
            _out.WriteLine(
                $"    loop {group.Key.Loop} near point {g.Min(r => r.Index)}-{g.Max(r => r.Index)}: {g.Count} faces, {g.Min(r => r.ToLine):F1}-{g.Max(r => r.ToLine):F1} mm from the line, " +
                $"in body {g.Count(r => r.InBody)}, turned {g.Count(r => r.Turned)}, thin {g.Count(r => r.Altitude < depth)}, creased {g.Count(r => r.Crease > 60)} " +
                $"(crease median {g.Select(r => r.Crease).OrderBy(c => c).ElementAt(g.Count / 2):F0} deg, altitude median {g.Select(r => r.Altitude).OrderBy(c => c).ElementAt(g.Count / 2):F3} mm), " +
                $"sheets [{string.Join(",", g.Select(r => r.Sheet).Distinct().OrderBy(s => s))}], height {mid.At.Dot(axis):F1} at ({mid.At.X:F1}, {mid.At.Y:F1}, {mid.At.Z:F1})");
        }
    }

    /// <summary>
    /// Which points of the flange's inner edge sit outside the body: on which sheet, beside which
    /// stretch of line, and how thick the body is there.
    /// </summary>
    [DiagnosticTheory]
    [InlineData("larynx_small.3mf")]
    public void SealBreaches(string file)
    {
        var mould = SavedMoulds.Mould(SavedMoulds.Open(_engine, Asset(file)).Value).Value;
        var body = _sut.GetBodyMesh(mould).Value;
        var line = _sut.GeneratePartingLineFromBody(body, LineRecipe).Value;
        var bodyIndex = _engine.Spatial.IndexFor(body.Mesh).Value;
        var tools = new PartingTools(_engine);

        foreach (var source in Enum.GetValues<PartingMeshAxisSource>().Where(s => s != PartingMeshAxisSource.PullDirection))
        {
            var resolved = PartingMeshFeature.ResolveAxis(line, MeshRecipe(PartingMeshSweep.MouldLoft) with { AxisSource = source }).Value;
            var axis = resolved.Axis.Normalize();
            var loft = tools.GenerateMouldLoftFlangeMesh(line.Loops[0], axis, body.Mesh, mould.Mesh).Value;
            var contour = _sut.GenerateOuterContour(mould, resolved).Value;
            var surface = _sut.GenerateFlangeSurface(line, contour, resolved, body).Value;
            var seal = _sut.InspectFlangeSeal(surface, body, line, resolved).Value;

            _out.WriteLine($"=== {file} axis {source}: {seal.Count} inner-edge points, {seal.Count(p => !p.IsSealed)} outside the body");
            foreach (var point in seal.Where(p => !p.IsSealed))
            {
                var nearest = line.Loops.SelectMany((l, k) => l.Select((p, i) => (Point: p, Loop: k, Index: i)))
                    .OrderBy(p => p.Point.DistanceSquared(point.Position)).First();
                bool onLoft = loft.Vertices.Any(v => v.DistanceTo(point.Position) < 1e-6);
                var onLine = bodyIndex.ClosestPoint(nearest.Point);
                // How thick the body is under the line there: the first point back outside, going in.
                double thickness = double.NaN;
                if (onLine.HasValue)
                {
                    var inward = -onLine.Value.Normal.Normalize();
                    for (double t = 0.2; t < 30; t += 0.1)
                        if (bodyIndex.SignedDistance(nearest.Point + (inward * t)) > 0) { thickness = t; break; }
                }

                _out.WriteLine(
                    $"  {point.SignedDistance:F3} mm outside at ({point.Position.X:F1}, {point.Position.Y:F1}, {point.Position.Z:F1}), on the {(onLoft ? "loft's bleed ring" : "hole patch's edge")}, " +
                    $"beside loop {nearest.Loop} point {nearest.Index} ({nearest.Point.DistanceTo(point.Position):F2} mm from the line), body {thickness:F1} mm thick along the normal there");
            }
        }
    }

    private static double Wrap(double a)
    {
        while (a > Math.PI) a -= Math.Tau;
        while (a < -Math.PI) a += Math.Tau;
        return a;
    }

    private static string Asset(string name)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "tests", "files")))
            dir = dir.Parent;

        return Path.Combine(dir!.FullName, "tests", "files", "3mf", name);
    }
}
