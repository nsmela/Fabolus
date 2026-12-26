using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Tests.Diagnostics;
using Fabolus.Tests.Fixtures;
using Xunit;
using Xunit.Abstractions;

namespace Fabolus.Core.Tests.Diagnostics;

/// <summary>
/// Where the parting line's zigzag is made. The line the app traces wobbles at the scale of the body's
/// mesh, and every stage between the rim's creases and the finished line is a candidate for having put
/// the wobble there. This measures the same noise after each stage, on the same samples, so a fix can
/// go where the noise enters rather than after it.
/// </summary>
[Collection("GeometryEngine collection")]
[Trait("Category", "Diagnostics")]
public class PartingLineNoiseStudy
{
    private readonly IGeometryEngine _engine;
    private readonly PartingMeshFeature _sut;
    private readonly ITestOutputHelper _out;

    public PartingLineNoiseStudy(GeometryEngineFixture fixture, ITestOutputHelper output)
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

    /// <summary>
    /// The noise after each stage of the trace, per rim: the two creases as the detector returns them,
    /// the crease offset as laid, after its own relaxation, after the aimed repairs, after the finishing
    /// flow (which is the line the app shows), and - as the floor a line held on this mesh cannot go
    /// under - the finished line smoothed freely in space and put back on the body.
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
    public void WhereTheNoiseEnters(string file)
    {
        var mould = SavedMoulds.Mould(SavedMoulds.Open(_engine, Asset(file)).Value).Value;
        var body = _sut.GetBodyMesh(mould).Value;
        var mesh = body.Mesh;
        var index = _engine.Spatial.IndexFor(mesh).Value;
        using var projector = new BodySkin(index);

        double wall = WallThickness.Measure(_engine, mesh, WallThicknessOptions.Default).Value.Statistics.Median;
        var closed = RidgeDetection.FindRidgeContours(mesh, RidgeDetectionOptions.Default).Where(c => c.IsClosed).ToList();
        var bands = PartingStrategy.Rims(closed, wall)
            .Where(r => r.Kind == PartingRimKind.Wall)
            .Select(r => new PartingBand(closed[r.ContourIndices[0]], closed[r.ContourIndices[1]]))
            .ToList();

        var edges = EdgeLengths(mesh);
        _out.WriteLine(
            $"=== {file}: {mesh.Vertices.Length} vertices, {mesh.Triangles.Length / 3} faces, edge median {Percentile(edges, 0.5):F2} " +
            $"p10 {Percentile(edges, 0.1):F2} p90 {Percentile(edges, 0.9):F2} mm, wall {wall:F2} mm, {bands.Count} wall rim(s)");
        _out.WriteLine("  " + LineNoise.Header);

        var shipped = _sut.GeneratePartingLineFromBody(body, LineRecipe).Value;

        for (int b = 0; b < bands.Count; b++)
        {
            var band = bands[b];
            _out.WriteLine($"  rim {b}: band span {band.Span:F2} mm");
            Row("crease A (as detected)", band.First.Points);
            Row("crease B (as detected)", band.Second.Points);
            Row("crease A put on the body", band.First.Points.Select(projector.Project).ToArray());
            Row("crease B put on the body", band.Second.Points.Select(projector.Project).ToArray());

            var laid = CreaseOffsetLine.Trace(mesh, band, out var report, projector, CreaseOffsetOptions.Default with { SmoothingPasses = 0 });
            var offset = CreaseOffsetLine.Trace(mesh, band, projector, CreaseOffsetOptions.Default);
            if (laid is null || offset is null)
            {
                _out.WriteLine("    the crease offset did not answer for this rim");
                continue;
            }

            _out.WriteLine(
                $"    offset from crease {(report!.Base == 0 ? "A" : "B")}: crossing {report.Crossing:F2} mm (p5 {report.Narrowest:F2}, p95 {report.Widest:F2}), " +
                $"{report.Samples} samples, {report.Reached} reached, {report.Clamped} clamped, {report.Short} short, {report.Dropped} dropped");
            Row("offset, as laid", laid);
            Row("offset, relaxed (4 Taubin)", offset);

            var aimed = PartingLineTreatment.Apply(
                offset.ToArray(), band, out var treated, PartingLineTreatmentOptions.Default with { PolishPasses = 0 }, projector);
            _out.WriteLine($"    treatment: {treated.Bridged} bridged, {treated.Shifted} shifted, {treated.Eased} eased, {treated.Refused} refused, {treated.Rounds} round(s)");
            Row("after the aimed repairs", aimed);

            var polished = PartingLineTreatment.Apply(offset.ToArray(), band, out _, PartingLineTreatmentOptions.Default, projector);
            Row("after the finishing flow", polished);

            // What a line on this mesh can be at best: the finished line smoothed freely, then put back.
            foreach (double sigma in new[] { 3.0, 6.0 })
            {
                var free = LineNoise.Gaussian(LineNoise.Resample(polished, 0.5), 0.5, sigma);
                Row($"  smoothed {sigma:F0} mm, off the body", free, onBody: false);
                Row($"  smoothed {sigma:F0} mm, put back", free.Select(projector.Project).ToArray());
            }
        }

        for (int l = 0; l < shipped.Loops.Count; l++)
            Row($"the app's line, loop {l}", shipped.Loops[l]);

        void Row(string name, IReadOnlyList<Vector3> points, bool onBody = true) =>
            _out.WriteLine("  " + LineNoise.Measure(points, index).Row(name));
    }

    /// <summary>
    /// The app's line faired at a grid of settings: how smooth it comes out, how far it lands from the
    /// line it started as, and how much of it is outside the middle of the wall or outside the wall.
    /// FABOLUS_FAIRING_GRID picks the grid: "length", "wall", "surface", or all three by default;
    /// also "one", "float", "facet", "lf", "pick" and "long". FABOLUS_FAIRING moves the setting the
    /// grid is varied about, as for the pictures.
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
    public void FairingSweep(string file)
    {
        var mould = SavedMoulds.Mould(SavedMoulds.Open(_engine, Asset(file)).Value).Value;
        var body = _sut.GetBodyMesh(mould).Value;
        var mesh = body.Mesh;
        var index = _engine.Spatial.IndexFor(mesh).Value;
        using var projector = new BodySkin(index);

        double wall = WallThickness.Measure(_engine, mesh, WallThicknessOptions.Default).Value.Statistics.Median;
        var closed = RidgeDetection.FindRidgeContours(mesh, RidgeDetectionOptions.Default).Where(c => c.IsClosed).ToList();
        var bands = PartingStrategy.Rims(closed, wall)
            .Where(r => r.Kind == PartingRimKind.Wall)
            .Select(r => new PartingBand(closed[r.ContourIndices[0]], closed[r.ContourIndices[1]]))
            .ToList();

        var traced = _sut.GeneratePartingLineFromBody(body, LineRecipe).Value;
        string grid = Environment.GetEnvironmentVariable("FABOLUS_FAIRING_GRID")?.Trim().ToLowerInvariant() ?? "";

        // Every grid varies one thing about a basis: the view's setting, or FABOLUS_FAIRING if set, so
        // that the wall's share (say) can be swept at a length other than the default.
        var settings = new List<(string Name, PartingLineFairingOptions Options)>();
        var basis = FairingFromEnvironment();
        if (grid is "" or "length")
            foreach (double length in new[] { 1.5, 2.5, 4.0, 6.0 })
                settings.Add(($"L {length:F1}, wall {basis.WallShare:F2}, off 0", basis with { LengthMm = length }));
        if (grid is "" or "wall")
            foreach (double share in new[] { 0.25, 0.5, 1.0, 2.0 })
                settings.Add(($"L {basis.LengthMm:F1}, wall {share:F2}, off 0", basis with { WallShare = share }));
        if (grid is "" or "surface")
            foreach (double off in new[] { 0.25, 0.5, 1.0, 2.0, 100.0 })
                settings.Add(($"L {basis.LengthMm:F1}, wall {basis.WallShare:F2}, off {off:F2}", basis with { SurfaceToleranceMm = off }));
        if (grid is "one")
            settings.Add(($"L {basis.LengthMm:F1}, wall {basis.WallShare:F2}, off 0.00", basis));
        if (grid is "float")
            foreach (double off in new[] { 0.0, 0.3, 0.5, 0.75 })
                settings.Add(($"L {basis.LengthMm:F1}, wall {basis.WallShare:F2}, off {off:F2}", basis with { SurfaceToleranceMm = off }));
        if (grid is "pick")
            foreach (double length in new[] { 2.5, 4.0 })
                foreach (double off in new[] { 0.0, 0.25, 0.5 })
                    settings.Add(($"L {length:F1}, wall {basis.WallShare:F2}, off {off:F2}", basis with { LengthMm = length, SurfaceToleranceMm = off }));
        if (grid is "facet")
            foreach (double facet in new[] { 0.0, 0.1, 0.25, 0.5, 1.0 })
                settings.Add(($"L {basis.LengthMm:F1}, wall {basis.WallShare:F2}, facet {facet:F2}", basis with { FacetAllowanceMm = facet }));
        if (grid is "lf")
            foreach (double length in new[] { 2.5, 3.0, 3.5, 4.0 })
                foreach (double facet in new[] { 0.0, 0.1, 0.25 })
                    settings.Add(($"L {length:F1}, wall {basis.WallShare:F2}, facet {facet:F2}", basis with { LengthMm = length, FacetAllowanceMm = facet }));
        if (grid is "long")
            foreach (double length in new[] { 2.5, 4.0, 6.0 })
                foreach (double off in new[] { 0.5, 1.0 })
                    settings.Add(($"L {length:F1}, wall {basis.WallShare:F2}, off {off:F2}", basis with { LengthMm = length, SurfaceToleranceMm = off }));

        _out.WriteLine($"=== {file}: {traced.Loops.Count} loop(s)");
        _out.WriteLine("  " + LineNoise.Header + " | from the traced line mean / p90 / max mm | off-centre med / max | % past 0.25 | % out of wall | held | rounds | ms");

        for (int l = 0; l < traced.Loops.Count; l++)
        {
            var loop = traced.Loops[l].ToArray();
            var band = bands.OrderBy(b => loop.Where((_, i) => i % Math.Max(loop.Length / 16, 1) == 0)
                .Average(p => Math.Min(PartingBand.Closest(p, b.First).Distance, PartingBand.Closest(p, b.Second).Distance)))
                .FirstOrDefault();

            _out.WriteLine("  " + LineNoise.Measure(loop, index).Row($"loop {l}: traced") + Placement(loop, loop, band));

            foreach (var (name, options) in settings)
            {
                var clock = System.Diagnostics.Stopwatch.StartNew();
                var fair = PartingLineFairing.Fair(loop, band, out var report, options, projector);
                long ms = clock.ElapsedMilliseconds;

                _out.WriteLine(
                    "  " + LineNoise.Measure(fair, index).Row("  " + name) + Placement(fair, loop, band) +
                    $" | {report.HeldByWall,4} | {report.Iterations,6} | {ms}");
            }
        }
    }

    /// <summary>
    /// Every turn over 25 degrees the faired line still makes at the measuring spacing, with what
    /// holds it there: whether the line is on the wall's bound, how wide the wall is, where across it
    /// the line sits, how far fairing moved it, and how sharply the traced line turned at the same
    /// place. The setting is FABOLUS_FAIRING, as for the pictures.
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
    public void SharpTurnsLeft(string file)
    {
        var options = FairingFromEnvironment();
        var mould = SavedMoulds.Mould(SavedMoulds.Open(_engine, Asset(file)).Value).Value;
        var body = _sut.GetBodyMesh(mould).Value;
        var mesh = body.Mesh;
        var index = _engine.Spatial.IndexFor(mesh).Value;
        using var projector = new BodySkin(index);

        double wall = WallThickness.Measure(_engine, mesh, WallThicknessOptions.Default).Value.Statistics.Median;
        var closed = RidgeDetection.FindRidgeContours(mesh, RidgeDetectionOptions.Default).Where(c => c.IsClosed).ToList();
        var bands = PartingStrategy.Rims(closed, wall)
            .Where(r => r.Kind == PartingRimKind.Wall)
            .Select(r => new PartingBand(closed[r.ContourIndices[0]], closed[r.ContourIndices[1]]))
            .ToList();

        var traced = _sut.GeneratePartingLineFromBody(body, LineRecipe).Value;
        _out.WriteLine($"=== {file}: L {options.LengthMm:F1}, wall {options.WallShare:F2}, off {options.SurfaceToleranceMm:F2}");

        for (int l = 0; l < traced.Loops.Count; l++)
        {
            var loop = traced.Loops[l].ToArray();
            var band = bands.OrderBy(b => loop.Where((_, i) => i % Math.Max(loop.Length / 16, 1) == 0)
                .Average(p => Math.Min(PartingBand.Closest(p, b.First).Distance, PartingBand.Closest(p, b.Second).Distance)))
                .FirstOrDefault();

            var fair = PartingLineFairing.Fair(loop, band, out var report, options, projector);
            var held = report.HeldAt.ToHashSet();

            var even = LineNoise.Resample(fair, LineNoise.SpacingMm);
            var before = LineNoise.Resample(loop, LineNoise.SpacingMm);
            double TurnAt(Vector3[] c, int i) => LineNoise.Angle(c[i] - c[(i - 1 + c.Length) % c.Length], c[(i + 1) % c.Length] - c[i]);

            int sharp = 0, onBound = 0, facets = 0;
            for (int i = 0; i < even.Length; i++)
            {
                double turn = TurnAt(even, i);
                if (turn <= 25.0) continue;
                sharp++;

                int j = Enumerable.Range(0, fair.Length).OrderBy(k => fair[k].DistanceTo(even[i])).First();
                bool isHeld = Enumerable.Range(-2, 5).Any(d => held.Contains(((j + d) % fair.Length + fair.Length) % fair.Length));


                double was = Enumerable.Range(0, before.Length)
                    .Where(k => before[k].DistanceTo(even[i]) < 4.0)
                    .Select(k => TurnAt(before, k)).DefaultIfEmpty(0.0).Max();

                string across = "";
                if (band is not null)
                {
                    var a = PartingBand.Closest(even[i], band.First).Point;
                    var b = PartingBand.Closest(even[i], band.Second).Point;
                    var chord = b - a;
                    double at = chord.LengthSquared < 1e-12 ? 0.5 : (even[i] - a).Dot(chord) / chord.LengthSquared;
                    across = $"wall {chord.Length,5:F2} mm, at {at,5:F2}";
                }

                var hit = index.ClosestPoint(even[i]);
                var normal = hit.HasValue && hit.Value.Normal.Length > 1e-9 ? hit.Value.Normal.Normalize() : Vector3.Zero;
                var u = even[i] - even[(i - 1 + even.Length) % even.Length];
                var v = even[(i + 1) % even.Length] - even[i];
                double steer = LineNoise.Angle(u - (normal * u.Dot(normal)), v - (normal * v.Dot(normal)));

                // Three kinds, in this order: the line riding over an edge between two of the body's
                // facets (it turns, but not from side to side); the line on the wall's bound, which is
                // a corner the rim makes; and what is left, which is noise.
                bool facetEdge = steer <= 12.5;
                if (facetEdge) facets++;
                else if (isHeld) onBound++;

                _out.WriteLine(
                    $"  loop {l} at {i * LineNoise.SpacingMm,6:F0} mm: turn {turn,5:F1} (steer {steer,5:F1}), traced {was,5:F1}, " +
                    $"moved {fair[j].DistanceTo(loop[j]),5:F2} mm, {across}, {(facetEdge ? "over a facet edge" : isHeld ? "on the wall's bound" : "FREE")}");
            }

            _out.WriteLine($"  loop {l}: {sharp} turn(s) over 25 deg: {facets} over a facet edge, {onBound} on the wall's bound, {sharp - facets - onBound} free; {report.HeldByWall} of {report.Points} points held");
        }
    }

    /// <summary>
    /// Every point of the faired line that lies outside the wall as the wall reads at that point, with
    /// what the bound was at its station: so that a line that left the wall can be told from a wall
    /// that reads differently a millimetre along.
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
    public void WhereTheLineLeavesTheWall(string file)
    {
        var options = FairingFromEnvironment();
        var mould = SavedMoulds.Mould(SavedMoulds.Open(_engine, Asset(file)).Value).Value;
        var body = _sut.GetBodyMesh(mould).Value;
        var mesh = body.Mesh;
        var index = _engine.Spatial.IndexFor(mesh).Value;
        using var projector = new BodySkin(index);

        double wall = WallThickness.Measure(_engine, mesh, WallThicknessOptions.Default).Value.Statistics.Median;
        var closed = RidgeDetection.FindRidgeContours(mesh, RidgeDetectionOptions.Default).Where(c => c.IsClosed).ToList();
        var bands = PartingStrategy.Rims(closed, wall)
            .Where(r => r.Kind == PartingRimKind.Wall)
            .Select(r => new PartingBand(closed[r.ContourIndices[0]], closed[r.ContourIndices[1]]))
            .ToList();

        var traced = _sut.GeneratePartingLineFromBody(body, LineRecipe).Value;
        _out.WriteLine($"=== {file}: L {options.LengthMm:F1}, wall {options.WallShare:F2}, off {options.SurfaceToleranceMm:F2}");

        for (int l = 0; l < traced.Loops.Count; l++)
        {
            var loop = traced.Loops[l].ToArray();
            var band = bands.OrderBy(b => loop.Where((_, i) => i % Math.Max(loop.Length / 16, 1) == 0)
                .Average(p => Math.Min(PartingBand.Closest(p, b.First).Distance, PartingBand.Closest(p, b.Second).Distance)))
                .FirstOrDefault();
            if (band is null) continue;

            var fair = PartingLineFairing.Fair(loop, band, out var report, options, projector);
            var held = report.HeldAt.ToHashSet();

            (double At, double Width, Vector3 Middle, Vector3 Across) Read(Vector3 p)
            {
                var a = PartingBand.Closest(p, band.First).Point;
                var b = PartingBand.Closest(p, band.Second).Point;
                var chord = b - a;
                double at = chord.LengthSquared < 1e-12 ? 0.5 : (p - a).Dot(chord) / chord.LengthSquared;
                return (at, chord.Length, (a + b) * 0.5, chord.Length < 1e-9 ? Vector3.Zero : chord / chord.Length);
            }

            var widths = loop.Select(p => Read(p).Width).OrderBy(w => w).ToArray();
            double median = widths[widths.Length / 2];
            int outside = 0;
            for (int i = 0; i < fair.Length; i++)
            {
                var now = Read(fair[i]);
                var was = Read(loop[i]);
                bool wasOut = was.At < 0.0 || was.At > 1.0;
                if (now.At >= 0.0 && now.At <= 1.0) continue;
                outside++;

                var tangent = (loop[(i + 1) % loop.Length] - loop[(i - 1 + loop.Length) % loop.Length]).Normalize();
                var move = fair[i] - loop[i];
                double inStation = (fair[i] - was.Middle).Dot(was.Across);
                double tracedOffset = (loop[i] - was.Middle).Dot(was.Across);
                _out.WriteLine(
                    $"  loop {l} point {i,4}: now at {now.At,6:F2} of a wall {now.Width,5:F2} mm; traced at {was.At,5:F2} of {was.Width,5:F2} mm{(wasOut ? " (OUT)" : "")}; " +
                    $"moved {move.Length,5:F2} mm ({move.Dot(tangent),5:F2} along, {move.Dot(was.Across),5:F2} across); in its station: {inStation,5:F2} mm from the middle, traced {tracedOffset,5:F2}; " +
                    $"{(held.Contains(i) ? "held" : "not held")}{(was.Width > median * 3.0 ? ", station unbounded" : "")}");
            }

            _out.WriteLine($"  loop {l}: {outside} of {fair.Length} points outside the wall as read at the point; median width {median:F2} mm");
        }
    }

    private const int TileSize = 440;
    private static readonly RenderOptions Options = RenderOptions.Default;
    private static readonly Rgb Before = new(255, 120, 60);
    private static readonly Rgb After = new(80, 220, 255);
    private static readonly Rgb CreaseA = new(150, 150, 90);
    private static readonly Rgb CreaseB = new(120, 150, 110);
    private static readonly Rgb Mark = new(230, 60, 220);

    /// <summary>
    /// The traced line and the faired one on the same body, whole and close in on the traced line's
    /// sharpest turns: each spot looked at straight onto the rim wall, where steering shows, and along
    /// the wall, where riding the facets does. Written to FABOLUS_FAIRING_DIR; the setting is
    /// FABOLUS_FAIRING as "length,wall share,off the surface,facet allowance,longest step backwards
    /// closed" in mm, share, mm, mm, mm (any number of them, in that order).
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
    public void FairingPictures(string file)
    {
        string? directory = Environment.GetEnvironmentVariable("FABOLUS_FAIRING_DIR");
        if (string.IsNullOrWhiteSpace(directory))
        {
            _out.WriteLine("Set FABOLUS_FAIRING_DIR to a folder for the sheets.");
            return;
        }

        var options = FairingFromEnvironment();
        string id = Path.GetFileNameWithoutExtension(file).Replace(' ', '_');

        var mould = SavedMoulds.Mould(SavedMoulds.Open(_engine, Asset(file)).Value).Value;
        var body = _sut.GetBodyMesh(mould).Value;
        var mesh = body.Mesh;
        var index = _engine.Spatial.IndexFor(mesh).Value;
        using var projector = new BodySkin(index);

        double wall = WallThickness.Measure(_engine, mesh, WallThicknessOptions.Default).Value.Statistics.Median;
        var closed = RidgeDetection.FindRidgeContours(mesh, RidgeDetectionOptions.Default).Where(c => c.IsClosed).ToList();
        var bands = PartingStrategy.Rims(closed, wall)
            .Where(r => r.Kind == PartingRimKind.Wall)
            .Select(r => new PartingBand(closed[r.ContourIndices[0]], closed[r.ContourIndices[1]]))
            .ToList();

        var traced = _sut.GeneratePartingLineFromBody(body, LineRecipe).Value;
        var faired = PartingLineFairing.Fair(traced, bands, options, projector);

        void Paint(Raster raster, Camera camera, bool before, bool after)
        {
            foreach (var band in bands)
            {
                MeshRasterizer.DrawPolyline(raster, camera, band.First.Points, true, CreaseA, Options);
                MeshRasterizer.DrawPolyline(raster, camera, band.Second.Points, true, CreaseB, Options);
            }

            if (before) foreach (var loop in traced.Loops) MeshRasterizer.DrawPolyline(raster, camera, loop, true, Before, Options);
            if (after) foreach (var loop in faired.Loops) MeshRasterizer.DrawPolyline(raster, camera, loop, true, After, Options);
        }

        var axis = PartingAxisFit.FittedNormal(traced.Loops[0]);
        var tiles = new List<Tile>();
        foreach (var view in new[] { new View("down the axis", -axis), Views.OrbitA })
            foreach (bool after in new[] { false, true })
            {
                var camera = Camera.Fit(mesh, view, TileSize, TileSize);
                var raster = MeshRasterizer.Render(mesh, camera, TileSize, TileSize, Options);
                Paint(raster, camera, !after, after);
                tiles.Add(new Tile($"{(after ? "faired" : "traced")}, {view.Name}", raster));
            }

        // The traced line's sharpest turns at the measuring spacing, no two within 15 mm.
        var spots = new List<(Vector3 At, double Turn, int Loop)>();
        for (int l = 0; l < traced.Loops.Count; l++)
        {
            var even = LineNoise.Resample(traced.Loops[l], LineNoise.SpacingMm);
            for (int i = 0; i < even.Length; i++)
                spots.Add((even[i], LineNoise.Angle(
                    even[i] - even[(i - 1 + even.Length) % even.Length], even[(i + 1) % even.Length] - even[i]), l));
        }

        var chosen = new List<(Vector3 At, double Turn, int Loop)>();
        foreach (var spot in spots.OrderByDescending(s => s.Turn))
        {
            if (chosen.Any(c => c.At.DistanceTo(spot.At) < 15.0)) continue;
            chosen.Add(spot);
            if (chosen.Count == 4) break;
        }

        foreach (var spot in chosen)
        {
            var hit = index.ClosestPoint(spot.At);
            var normal = hit.HasValue && hit.Value.Normal.Length > 1e-9 ? hit.Value.Normal.Normalize() : axis;
            var loop = traced.Loops[spot.Loop];
            int nearest = Enumerable.Range(0, loop.Count).OrderBy(i => loop[i].DistanceTo(spot.At)).First();
            var tangent = (loop[(nearest + 3) % loop.Count] - loop[(nearest - 3 + loop.Count) % loop.Count]).Normalize();
            var across = normal.Cross(tangent).Normalize();

            foreach (var (name, look) in new[] { ("onto the wall", -normal), ("along the wall", across) })
            {
                var camera = Camera.Focus(mesh, new View(name, look), spot.At, 9.0, TileSize, TileSize);
                var raster = MeshRasterizer.Render(mesh, camera, TileSize, TileSize, Options);
                Paint(raster, camera, true, true);
                MeshRasterizer.DrawMarker(raster, camera, spot.At, Mark, Options, 3);
                tiles.Add(new Tile($"{name}", raster, $"traced turns {spot.Turn:F0} deg here"));
            }
        }

        string setting = $"L {options.LengthMm:F1} mm, wall share {options.WallShare:F2}, off the surface {options.SurfaceToleranceMm:F2} mm";
        string path = Path.Combine(directory, $"{id}-fairing.png");
        ContactSheet.Save(path, tiles, 4, TileSize, Options.Background,
            $"{id}: traced and faired ({setting})",
            [("traced", Before), ("faired", After), ("creases", CreaseA), ("sharpest traced turn", Mark)]);

        _out.WriteLine($"=== {file}: {setting}");
        _out.WriteLine("  " + LineNoise.Header);
        for (int l = 0; l < traced.Loops.Count; l++)
        {
            _out.WriteLine("  " + LineNoise.Measure(traced.Loops[l], index).Row($"loop {l}: traced"));
            _out.WriteLine("  " + LineNoise.Measure(faired.Loops[l], index).Row($"loop {l}: faired"));
        }
    }

    private static readonly Rgb Earlier = new(250, 220, 70);

    /// <summary>
    /// One place on the line, close up: FABOLUS_FAIRING_SPOT is "loop,mm" - which loop, and how far
    /// round it. Written to FABOLUS_FAIRING_DIR as a sheet looking onto the wall from near and from
    /// nearer, along it, and at the whole body with the place marked; and as a table of the points
    /// either side of it, each with how far it was moved and where across the wall it lies.
    ///
    /// <para>
    /// The faired loops are written beside the sheet, one point to a row. FABOLUS_FAIRING_OTHER is a
    /// folder of those rows from another build, drawn as a third line and measured in a second table,
    /// which is how the same place is shown before and after a change to the fairing.
    /// </para>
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
    public void ACloserLook(string file)
    {
        string? directory = Environment.GetEnvironmentVariable("FABOLUS_FAIRING_DIR");
        if (string.IsNullOrWhiteSpace(directory))
        {
            _out.WriteLine("Set FABOLUS_FAIRING_DIR to a folder for the sheet.");
            return;
        }

        var invariant = System.Globalization.CultureInfo.InvariantCulture;
        var spot = (Environment.GetEnvironmentVariable("FABOLUS_FAIRING_SPOT") ?? "0,0").Split(',');
        int l = int.Parse(spot[0].Trim(), invariant);
        double atMm = double.Parse(spot[1].Trim(), invariant);
        string? other = Environment.GetEnvironmentVariable("FABOLUS_FAIRING_OTHER");
        string otherName = Environment.GetEnvironmentVariable("FABOLUS_FAIRING_OTHER_NAME") ?? "faired before";

        var options = FairingFromEnvironment();
        string id = Path.GetFileNameWithoutExtension(file).Replace(' ', '_');

        var mould = SavedMoulds.Mould(SavedMoulds.Open(_engine, Asset(file)).Value).Value;
        var body = _sut.GetBodyMesh(mould).Value;
        var mesh = body.Mesh;
        var index = _engine.Spatial.IndexFor(mesh).Value;
        using var projector = new BodySkin(index);

        double wall = WallThickness.Measure(_engine, mesh, WallThicknessOptions.Default).Value.Statistics.Median;
        var closed = RidgeDetection.FindRidgeContours(mesh, RidgeDetectionOptions.Default).Where(c => c.IsClosed).ToList();
        var bands = PartingStrategy.Rims(closed, wall)
            .Where(r => r.Kind == PartingRimKind.Wall)
            .Select(r => new PartingBand(closed[r.ContourIndices[0]], closed[r.ContourIndices[1]]))
            .ToList();

        var traced = _sut.GeneratePartingLineFromBody(body, LineRecipe).Value;
        var faired = PartingLineFairing.Fair(traced, bands, options, projector);
        if (l >= traced.Loops.Count) return;

        Directory.CreateDirectory(directory);
        for (int k = 0; k < faired.Loops.Count; k++)
            File.WriteAllLines(
                Path.Combine(directory, $"{id}-loop{k}-faired.csv"),
                faired.Loops[k].Select(p => string.Create(invariant, $"{p.X:R},{p.Y:R},{p.Z:R}")));

        Vector3[]? earlier = null;
        if (!string.IsNullOrWhiteSpace(other) && File.Exists(Path.Combine(other, $"{id}-loop{l}-faired.csv")))
            earlier = File.ReadAllLines(Path.Combine(other, $"{id}-loop{l}-faired.csv"))
                .Select(row => row.Split(',').Select(v => double.Parse(v, invariant)).ToArray())
                .Select(v => new Vector3(v[0], v[1], v[2]))
                .ToArray();

        var before = traced.Loops[l];
        var after = faired.Loops[l];
        int n = before.Count;

        // The place: the traced point that far round the loop.
        int centre = 0;
        double run = 0.0;
        for (int i = 0; i < n && run < atMm; i++)
        {
            centre = i;
            run += before[i].DistanceTo(before[(i + 1) % n]);
        }

        var band = bands.MinBy(b => before.Where((_, i) => i % Math.Max(n / 16, 1) == 0)
            .Average(p => Math.Min(PartingBand.Closest(p, b.First).Distance, PartingBand.Closest(p, b.Second).Distance)))!;

        (double At, double Width) Read(Vector3 p)
        {
            var a = PartingBand.Closest(p, band.First).Point;
            var b = PartingBand.Closest(p, band.Second).Point;
            var chord = b - a;
            return (chord.LengthSquared < 1e-12 ? 0.5 : (p - a).Dot(chord) / chord.LengthSquared, chord.Length);
        }

        void Table(string name, IReadOnlyList<Vector3> loop)
        {
            _out.WriteLine($"  {name}: point | step to the next mm | turn deg | moved mm (along, across the trace) | across the wall (0 and 1 are its creases) | wall mm");
            int m = loop.Count;
            for (int k = -9; k <= 9; k++)
            {
                int i = ((centre + k) % m + m) % m;
                var into = loop[i] - loop[(i - 1 + m) % m];
                var away = loop[(i + 1) % m] - loop[i];
                double turn = LineNoise.Angle(into, away);
                var here = Read(loop[i]);

                string moved = "";
                if (m == n)
                {
                    var tangent = (before[(i + 1) % n] - before[(i - 1 + n) % n]).Normalize();
                    var move = loop[i] - before[i];
                    double along = move.Dot(tangent);
                    moved = $"{move.Length,5:F2} ({along,5:F2}, {(move - (tangent * along)).Length,4:F2})";
                }

                _out.WriteLine($"    {i,4} | {away.Length,5:F2} | {turn,5:F1} | {moved,-19} | {here.At,5:F2} | {here.Width,5:F2}");
            }
        }

        _out.WriteLine($"=== {file}: loop {l} at {atMm:F0} mm (point {centre}); L {options.LengthMm:F1}, wall {options.WallShare:F2}, off {options.SurfaceToleranceMm:F2}");
        Table("traced", before);
        Table("faired", after);
        if (earlier is not null) Table(otherName, earlier);

        void Paint(Raster raster, Camera camera)
        {
            MeshRasterizer.DrawPolyline(raster, camera, band.First.Points, true, CreaseA, Options);
            MeshRasterizer.DrawPolyline(raster, camera, band.Second.Points, true, CreaseB, Options);
            MeshRasterizer.DrawPolyline(raster, camera, before, true, Before, Options);
            if (earlier is not null) MeshRasterizer.DrawPolyline(raster, camera, earlier, true, Earlier, Options);
            MeshRasterizer.DrawPolyline(raster, camera, after, true, After, Options);
        }

        var axis = PartingAxisFit.FittedNormal(before);
        var at = before[centre];
        var hit = index.ClosestPoint(at);
        var normal = hit.HasValue && hit.Value.Normal.Length > 1e-9 ? hit.Value.Normal.Normalize() : axis;
        var along = (before[(centre + 3) % n] - before[(centre - 3 + n) % n]).Normalize();
        var across = normal.Cross(along).Normalize();

        var tiles = new List<Tile>();
        foreach (var (name, look, reach) in new[]
        {
            ("onto the wall, 24 mm across", -normal, 12.0), ("onto the wall, 10 mm across", -normal, 5.0),
            ("along the wall", across, 12.0), ("down the pull, 60 mm across", -axis, 30.0),
        })
        {
            var camera = Camera.Focus(mesh, new View(name, look), at, reach, TileSize, TileSize);
            var raster = MeshRasterizer.Render(mesh, camera, TileSize, TileSize, Options);
            Paint(raster, camera);
            tiles.Add(new Tile(name, raster));
        }

        {
            var camera = Camera.Fit(mesh, new View("the whole body, down the pull", -axis), TileSize, TileSize);
            var raster = MeshRasterizer.Render(mesh, camera, TileSize, TileSize, Options);
            Paint(raster, camera);
            MeshRasterizer.DrawMarker(raster, camera, at, Mark, Options, 4);
            tiles.Add(new Tile("the whole body, down the pull", raster, "the place is marked"));
        }

        var legend = new List<(string, Rgb)> { ("traced", Before) };
        if (earlier is not null) legend.Add((otherName, Earlier));
        legend.Add(("faired", After));
        legend.Add(("creases", CreaseA));

        ContactSheet.Save(
            Path.Combine(directory, $"{id}-loop{l}-at-{atMm:F0}mm.png"), tiles, 5, TileSize, Options.Background,
            $"{id}: loop {l}, {atMm:F0} mm round it", [.. legend]);
    }

    private static PartingLineFairingOptions FairingFromEnvironment()
    {
        var options = PartingLineFairingOptions.Default;
        string? text = Environment.GetEnvironmentVariable("FABOLUS_FAIRING");
        if (string.IsNullOrWhiteSpace(text)) return options;

        var parts = text.Split(',').Select(p => double.Parse(p.Trim(), System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        if (parts.Length > 0) options = options with { LengthMm = parts[0] };
        if (parts.Length > 1) options = options with { WallShare = parts[1] };
        if (parts.Length > 2) options = options with { SurfaceToleranceMm = parts[2] };
        if (parts.Length > 3) options = options with { FacetAllowanceMm = parts[3] };
        if (parts.Length > 4) options = options with { BackwardStepMm = parts[4] };
        return options;
    }

    /// <summary>Where a loop lies against the one it was faired from and against its wall.</summary>
    private static string Placement(Vector3[] loop, Vector3[] from, PartingBand? band)
    {
        var away = new double[loop.Length];
        for (int i = 0; i < loop.Length; i++)
        {
            double best = double.MaxValue;
            for (int k = 0; k < from.Length; k++)
                best = Math.Min(best, SegmentDistance(loop[i], from[k], from[(k + 1) % from.Length]));
            away[i] = best;
        }

        Array.Sort(away);
        string moved = $" | {away.Average(),8:F3} / {Percentile(away, 0.9):F3} / {away[^1]:F3}";
        if (band is null) return moved;

        var off = new double[loop.Length];
        int outside = 0, pastQuarter = 0;
        for (int i = 0; i < loop.Length; i++)
        {
            var a = PartingBand.Closest(loop[i], band.First);
            var b = PartingBand.Closest(loop[i], band.Second);
            off[i] = a.Distance + b.Distance < 1e-9 ? 0.0 : Math.Abs((a.Distance / (a.Distance + b.Distance)) - 0.5);
            if (off[i] > 0.25) pastQuarter++;

            var chord = b.Point - a.Point;
            double at = chord.LengthSquared < 1e-12 ? 0.5 : (loop[i] - a.Point).Dot(chord) / chord.LengthSquared;
            if (at < 0.0 || at > 1.0) outside++;
        }

        Array.Sort(off);
        return moved + $" | {Percentile(off, 0.5),6:F3} / {off[^1]:F3} | {100.0 * pastQuarter / loop.Length,6:F1} | {100.0 * outside / loop.Length,6:F1}";
    }

    private static double SegmentDistance(Vector3 p, Vector3 a, Vector3 b)
    {
        var ab = b - a;
        double lengthSquared = ab.LengthSquared;
        double t = lengthSquared < 1e-12 ? 0.0 : Math.Clamp((p - a).Dot(ab) / lengthSquared, 0.0, 1.0);
        return p.DistanceTo(a + (ab * t));
    }

    private static double[] EdgeLengths(IMesh mesh)
    {
        var vertices = mesh.Vertices;
        var triangles = mesh.Triangles;
        var lengths = new double[triangles.Length];
        for (int i = 0; i < triangles.Length; i += 3)
            for (int e = 0; e < 3; e++)
                lengths[i + e] = vertices[triangles[i + e]].DistanceTo(vertices[triangles[i + ((e + 1) % 3)]]);
        Array.Sort(lengths);
        return lengths;
    }

    private static double Percentile(double[] sorted, double share) =>
        sorted.Length == 0 ? 0.0 : sorted[Math.Clamp((int)Math.Round(share * (sorted.Length - 1)), 0, sorted.Length - 1)];

    private static string Asset(string name)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "tests", "files")))
            dir = dir.Parent;

        return Path.Combine(dir!.FullName, "tests", "files", "3mf", name);
    }
}

/// <summary>
/// How noisy a closed curve on a body is, measured the same way whatever made the curve and however
/// densely it was sampled.
///
/// <para>
/// Everything is read off the curve resampled to <see cref="SpacingMm"/> of arc length. A turn angle
/// between neighbouring samples means nothing without the spacing it was taken at - halve the spacing
/// and a smooth curve's turns halve, while a zigzag at the mesh's own scale keeps its angle - so the
/// spacing is fixed here rather than left to whatever the stage produced.
/// </para>
/// </summary>
internal sealed record LineNoise(
    int Samples, double LengthMm, double TurnRmsDeg, double TurnMaxDeg, double TurnP95Deg, double TurnFloorDeg,
    double SteerRmsDeg, double SteerMaxDeg, double ExcessRmsDeg, double LateralRmsMm, double NormalRmsMm, double OffBodyMaxMm,
    int Over25Deg)
{
    /// <summary>The spacing every measure is taken at, in mm.</summary>
    public const double SpacingMm = 2.0;

    /// <summary>The length of curve the reference is averaged over, as a Gaussian's sigma in mm.</summary>
    public const double ReferenceSigmaMm = 4.0;

    public static string Header =>
        $"{"",-34} {"n",4} {"length",7} | turn rms {"max",5} {"p95",5} {"floor",5} {">25",3} | steer rms {"max",5} | excess rms | lateral {"normal",6} mm | off body";

    public string Row(string name) =>
        $"{name,-34} {Samples,4} {LengthMm,7:F1} | {TurnRmsDeg,8:F1} {TurnMaxDeg,5:F1} {TurnP95Deg,5:F1} {TurnFloorDeg,5:F1} {Over25Deg,3} | " +
        $"{SteerRmsDeg,9:F1} {SteerMaxDeg,5:F1} | {ExcessRmsDeg,10:F1} | {LateralRmsMm,7:F3} {NormalRmsMm,6:F3}    | {OffBodyMaxMm,8:F3}";

    /// <param name="index">The body, for its normals; null to skip what needs them.</param>
    public static LineNoise Measure(IReadOnlyList<Vector3> points, global::GeometryEngine.Core.Geometry.ISpatialIndex? index)
    {
        var loop = Resample(points, SpacingMm);
        int n = loop.Length;

        double length = 0.0;
        for (int i = 0; i < n; i++) length += loop[i].DistanceTo(loop[(i + 1) % n]);

        var normals = new Vector3[n];
        double offBody = 0.0;
        if (index is not null)
        {
            for (int i = 0; i < n; i++)
            {
                var hit = index.ClosestPoint(loop[i]);
                if (!hit.HasValue) continue;
                normals[i] = hit.Value.Normal.Length < 1e-9 ? Vector3.Zero : hit.Value.Normal.Normalize();
            }

            foreach (var p in points)
            {
                var hit = index.ClosestPoint(p);
                if (hit.HasValue) offBody = Math.Max(offBody, hit.Value.Distance);
            }
        }

        // The facing used to split a turn is the body's over a few millimetres of the line, not the one
        // facet under each sample: a facet's own tilt would otherwise count a line riding over it as
        // steering across the surface.
        var facings = Gaussian(normals, SpacingMm, ReferenceSigmaMm);
        for (int i = 0; i < n; i++)
            normals[i] = facings[i].Length < 1e-9 ? Vector3.Zero : facings[i].Normalize();

        var turn = new double[n];
        var steer = new double[n];
        for (int i = 0; i < n; i++)
        {
            var a = loop[i] - loop[(i - 1 + n) % n];
            var b = loop[(i + 1) % n] - loop[i];
            turn[i] = Angle(a, b);
            if (normals[i] != Vector3.Zero)
                steer[i] = Angle(a - (normals[i] * a.Dot(normals[i])), b - (normals[i] * b.Dot(normals[i])));
        }

        // The reference: the same curve averaged over a few millimetres of its own length. What is left
        // when it is taken away is the part of the curve shorter than that, which is the wobble; split
        // into the part across the surface (the line steering) and the part along the normal (the line
        // riding the mesh's facets).
        const double fine = 0.5;
        var dense = Resample(points, fine);
        var reference = Gaussian(dense, fine, ReferenceSigmaMm);
        double lateral = 0.0, normal = 0.0;
        int counted = 0;
        for (int i = 0; i < dense.Length; i++)
        {
            var d = dense[i] - reference[i];
            var tangent = reference[(i + 1) % dense.Length] - reference[(i - 1 + dense.Length) % dense.Length];
            if (tangent.Length < 1e-9) continue;
            tangent = tangent.Normalize();

            var facing = Vector3.Zero;
            if (index is not null)
            {
                var hit = index.ClosestPoint(dense[i]);
                if (hit.HasValue && hit.Value.Normal.Length > 1e-9) facing = hit.Value.Normal.Normalize();
            }

            d -= tangent * d.Dot(tangent);
            if (facing == Vector3.Zero)
            {
                lateral += d.LengthSquared;
            }
            else
            {
                var up = facing - (tangent * facing.Dot(tangent));
                if (up.Length < 1e-9) { lateral += d.LengthSquared; counted++; continue; }
                up = up.Normalize();
                double along = d.Dot(up);
                normal += along * along;
                lateral += (d - (up * along)).LengthSquared;
            }

            counted++;
        }

        // The turn the reference itself makes at the same spacing: a body's rim bends, and that bend is
        // not noise. The excess is what the curve turns beyond it.
        var smooth = Resample(reference, SpacingMm);
        var smoothTurn = new double[smooth.Length];
        for (int i = 0; i < smooth.Length; i++)
            smoothTurn[i] = Angle(
                smooth[i] - smooth[(i - 1 + smooth.Length) % smooth.Length],
                smooth[(i + 1) % smooth.Length] - smooth[i]);
        double floor = Rms(smoothTurn);
        double rms = Rms(turn);

        var sorted = (double[])turn.Clone();
        Array.Sort(sorted);

        return new LineNoise(
            n, length, rms, turn.Max(), sorted[Math.Clamp((int)Math.Round(0.95 * (n - 1)), 0, n - 1)], floor,
            Rms(steer), steer.Max(), Math.Sqrt(Math.Max((rms * rms) - (floor * floor), 0.0)),
            counted == 0 ? 0.0 : Math.Sqrt(lateral / counted), counted == 0 ? 0.0 : Math.Sqrt(normal / counted), offBody,
            turn.Count(t => t > 25.0));
    }

    public static double Rms(double[] values) =>
        values.Length == 0 ? 0.0 : Math.Sqrt(values.Sum(v => v * v) / values.Length);

    public static double Angle(Vector3 a, Vector3 b) =>
        a.Length < 1e-9 || b.Length < 1e-9
            ? 0.0
            : Math.Acos(Math.Clamp(a.Normalize().Dot(b.Normalize()), -1.0, 1.0)) * 180.0 / Math.PI;

    /// <summary>A closed curve at an even spacing along its own length.</summary>
    public static Vector3[] Resample(IReadOnlyList<Vector3> points, double spacing)
    {
        int n = points.Count;
        var cumulative = new double[n + 1];
        for (int i = 0; i < n; i++)
            cumulative[i + 1] = cumulative[i] + points[i].DistanceTo(points[(i + 1) % n]);

        double perimeter = cumulative[n];
        int count = Math.Max((int)Math.Round(perimeter / spacing), 8);
        var result = new Vector3[count];

        int segment = 0;
        for (int k = 0; k < count; k++)
        {
            double target = perimeter * k / count;
            while (segment < n - 1 && cumulative[segment + 1] < target) segment++;

            double span = cumulative[segment + 1] - cumulative[segment];
            double t = span > 1e-9 ? Math.Clamp((target - cumulative[segment]) / span, 0.0, 1.0) : 0.0;
            result[k] = points[segment].LerpTo(points[(segment + 1) % n], t);
        }

        return result;
    }

    /// <summary>A closed, evenly sampled curve averaged along its length with a Gaussian of the given sigma.</summary>
    public static Vector3[] Gaussian(Vector3[] loop, double spacing, double sigmaMm)
    {
        int n = loop.Length;
        int reach = Math.Min((int)Math.Ceiling(3.0 * sigmaMm / spacing), (n - 1) / 2);
        var weights = new double[(2 * reach) + 1];
        double total = 0.0;
        for (int k = -reach; k <= reach; k++)
        {
            double x = k * spacing / sigmaMm;
            total += weights[k + reach] = Math.Exp(-0.5 * x * x);
        }

        var result = new Vector3[n];
        for (int i = 0; i < n; i++)
        {
            var sum = Vector3.Zero;
            for (int k = -reach; k <= reach; k++)
                sum += loop[(((i + k) % n) + n) % n] * weights[k + reach];
            result[i] = sum / total;
        }

        return result;
    }
}
