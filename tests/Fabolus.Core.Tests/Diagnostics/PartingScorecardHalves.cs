using Fabolus.Core.Geometry;
using Fabolus.Tests.Diagnostics;

namespace Fabolus.Core.Tests.Diagnostics;

/// <summary>
/// The pictures a split is judged by at a glance: each half on its own, large, with its mating face
/// turned to the camera and a light raking across it, so a face that is rippled, stepped or torn looks
/// it. The flange sheet shows the cut at a few hundred pixels with the halves one over the other, and at
/// that size a zigzag line, a ragged face and a flap a millimetre thick all look like a clean mould.
///
/// <para>
/// Two sheets a body. <c>-halves</c> is the one to open: a row for each parting mesh, the upper half and
/// the lower. <c>-halves-detail</c> is a row for each half: the mating face square on and tinted by its
/// roughness, then close in on its roughest patch, on the largest thin patch the cut made, and on the
/// worst of the edge where the face meets the cavity. The sheets are sized to come through
/// <c>shrink-screens.py</c> without being scaled down.
/// </para>
/// </summary>
public partial class PartingScorecard
{
    private const int HalfTile = 800;
    private const int DetailTile = 400;

    /// <summary>How far the camera is tipped off the axis for the large picture, so a steep wall of the mating face is seen as well as a flat one.</summary>
    private const double HalfTiltDeg = 28.0;

    private static readonly Rgb MatingFace = new(226, 224, 214);
    private static readonly Rgb CavityFace = new(212, 158, 118);
    private static readonly Rgb OuterFace = new(104, 112, 130);
    private static readonly Rgb ChannelFace = new(70, 120, 110);
    private static readonly Rgb ThinByCut = new(240, 48, 48);
    private static readonly Rgb ThinnishByCut = new(250, 160, 40);
    private static readonly Rgb ThinOwn = new(70, 130, 255);
    private static readonly Rgb MarkRough = new(255, 240, 60);
    private static readonly Rgb MarkEdge = new(120, 255, 120);
    private static readonly Rgb MarkHole = new(255, 255, 255);
    private static readonly Rgb MarkThinnest = new(255, 90, 215);
    private static readonly Rgb MarkTip = new(120, 255, 120);

    /// <summary>A tile of the sheet that shows both halves pulled apart and stood up: three to a row.</summary>
    private const int StandTile = 592;

    /// <summary>The light well off to the upper left, raking across a face that is square to the camera.</summary>
    private static readonly RenderOptions Raked = RenderOptions.Default with { KeyInCamera = new Vector3(-0.62, 0.55, 0.56) };

    private readonly List<Tile> _halfTiles = [];
    private readonly List<Tile> _detailTiles = [];
    private readonly List<Tile> _standTiles = [];

    private static string Shown(string sweep) => sweep == "MouldLoft" ? "Loft" : sweep == "HeightField" ? "Height field" : sweep;

    private void DrawHalves(string sweep, IReadOnlyList<Half> halves, PartingLine line, Vector3 axis)
    {
        var (_, v) = Frame(axis);
        double tilt = HalfTiltDeg * Math.PI / 180.0;

        foreach (var half in halves)
        {
            // The mating face of the upper half faces down the axis, so it is looked at from below.
            var toward = half.Name == "upper" ? axis : -axis;
            string name = $"{Shown(sweep)}, {half.Name} half";

            var look = ((toward * Math.Cos(tilt)) + (v * Math.Sin(tilt))).Normalize();
            var camera = Camera.Fit(half.Mesh, new View("mating side", look), HalfTile, HalfTile);
            var raster = RenderHalf(half, camera, HalfTile, Raked, line, thin: true);
            if (half.WorstPatch is { } thinnest) Box(raster, camera, thinnest.At, Fold);
            if (half.Roughest is { } roughest) Box(raster, camera, roughest.At, MarkRough);
            if (half.WorstEdge is { } worstEdge) Box(raster, camera, worstEdge.At, MarkEdge);
            foreach (var (at, _) in half.Holes) Box(raster, camera, at, MarkHole, reach: 11);
            MarkSharp(raster, camera, half.Sharp);
            MarkThinEnd(raster, camera, half.ThinEnd);
            _halfTiles.Add(new Tile(name, raster, half.Note));

            // And across its thickness, which is the way a knife edge is seen.
            var (edgeName, edgeLook, edgeUp) = EdgeOnView(half.Sharp, axis);
            var edgeCamera = Camera.Fit(half.Mesh, new View(edgeName, edgeLook), HalfTile, HalfTile, upward: edgeUp);
            var edgeOn = RenderHalf(half, edgeCamera, HalfTile, Options, line, thin: false);
            MarkSharp(edgeOn, edgeCamera, half.Sharp);
            MarkThinEnd(edgeOn, edgeCamera, half.ThinEnd);
            _halfTiles.Add(new Tile(edgeName, edgeOn, half.EdgeNote));

            var squareOn = Camera.Fit(half.Mesh, new View("square on", toward), DetailTile, DetailTile);
            _detailTiles.Add(new Tile($"{name}: roughness",
                RenderHalf(half, squareOn, DetailTile, Options, line, thin: false, heat: true), "0.05 to 0.3 mm"));

            if (half.Roughest is { } rough)
            {
                var close = Camera.Focus(half.Mesh, new View("square on", toward), rough.At, 9.0, DetailTile, DetailTile);
                _detailTiles.Add(new Tile("roughest patch",
                    RenderHalf(half, close, DetailTile, Raked, line, thin: false), $"RMS {rough.LocalRmsMm:0.00} mm over 2 mm"));
            }
            else
            {
                _detailTiles.Add(Blank(DetailTile, "roughest patch", "none measured"));
            }

            if (half.WorstPatch is { } patch)
            {
                // From outside the half looking back in over the patch, so a flap is seen across its
                // thickness rather than face on.
                var centre = Vector3.Zero;
                foreach (var vertex in half.Mesh.Vertices) centre += vertex;
                centre /= half.Mesh.Vertices.Length;

                var inward = Flatten(centre - patch.At, axis);
                inward = inward.Length < 1e-6 ? v : inward.Normalize();
                var across = ((toward * Math.Cos(55.0 * Math.PI / 180.0)) + (inward * Math.Sin(55.0 * Math.PI / 180.0))).Normalize();

                var close = Camera.Focus(half.Mesh, new View("from outside", across), patch.At, 9.0, DetailTile, DetailTile);
                _detailTiles.Add(new Tile("thin patch",
                    RenderHalf(half, close, DetailTile, Raked, line, thin: true), $"largest: {patch.AreaMm2:0} mm2, median {patch.MedianMm:0.00} mm"));
            }
            else
            {
                _detailTiles.Add(Blank(DetailTile, "thin patch", "the cut made none under 1 mm"));
            }

            if (half.WorstEdge is { } edge)
            {
                var close = Camera.Focus(half.Mesh, new View("square on", toward), edge.At, 8.0, DetailTile, DetailTile);
                var picture = RenderHalf(half, close, DetailTile, Raked, line, thin: false);
                foreach (var (points, closed) in half.CavityEdge)
                    MeshRasterizer.DrawPolyline(picture, close, points, closed, Realised, Options with { LineWidthPx = 1.6 });
                Box(picture, close, edge.At, MarkEdge);
                _detailTiles.Add(new Tile("cavity edge", picture, $"{edge.What} {edge.Mm:0.00} mm"));
            }
            else
            {
                _detailTiles.Add(Blank(DetailTile, "cavity edge", "none found"));
            }
        }
    }

    /// <summary>
    /// The three ways a pair of halves pulled apart along the parting axis is looked at to judge how
    /// thick they are for their size: over the shoulder so the mating face of the nearer half shows,
    /// edge on along the split so a half's thickness is seen against its height, and from above so
    /// the footprint it would stand on is seen. The mould's base is down in the first two.
    /// </summary>
    private static (string Name, Vector3 Look, Vector3 Up)[] StandingViews(Vector3 axis)
    {
        var up = Vector3.UnitZ;
        var side = up.Cross(axis);
        side = side.Length < 1e-6 ? Vector3.UnitX : side.Normalize();
        return
        [
            ("pulled apart, standing on the base", -((0.55 * axis) + (0.62 * side) + (0.56 * up)).Normalize(), up),
            ("edge on, along the split", -side, up),
            ("from above: the footprint", -up, -side),
        ];
    }

    /// <summary>Pieces as one mesh, the first moved up the axis by half the gap and the rest down it, with what each face is.</summary>
    private (IMesh Mesh, byte[] Kind) PulledApart(IReadOnlyList<IMesh> pieces, IReadOnlyList<byte[]> kinds, Vector3 axis, double gap)
    {
        var vertices = System.Collections.Immutable.ImmutableArray.CreateBuilder<Vector3>(pieces.Sum(p => p.VertexCount));
        var triangles = System.Collections.Immutable.ImmutableArray.CreateBuilder<int>(pieces.Sum(p => p.Triangles.Length));
        var kind = new List<byte>();
        for (int i = 0; i < pieces.Count; i++)
        {
            var by = axis * (i == 0 ? gap / 2.0 : -gap / 2.0);
            int offset = vertices.Count;
            foreach (var p in pieces[i].Vertices) vertices.Add(p + by);
            foreach (int corner in pieces[i].Triangles) triangles.Add(corner + offset);
            kind.AddRange(kinds[i]);
        }

        var mesh = _engine.CreateMesh(vertices.MoveToImmutable(), triangles.MoveToImmutable(), pieces[0].Metadata).Value;
        return (mesh, kind.ToArray());
    }

    /// <summary>
    /// Both halves of one parting mesh pulled apart along the axis and stood on the mould's base: what
    /// thin for its size and would tip are read off. The thinnest section of each half is boxed, and
    /// from above the middle of the footprint edge each would tip over.
    /// </summary>
    private void DrawStanding(string sweep, IReadOnlyList<Half> halves, Vector3 axis)
    {
        if (halves.Count != 2) return;

        var along = halves.SelectMany(h => h.Mesh.Vertices).Select(p => p.Dot(axis)).ToArray();
        double gap = Math.Max(12.0, 0.55 * (along.Max() - along.Min()));
        var (mesh, kind) = PulledApart([halves[0].Mesh, halves[1].Mesh], [halves[0].Kind, halves[1].Kind], axis, gap);
        Vector3 Moved(int half, Vector3 p) => p + (axis * (half == 0 ? gap / 2.0 : -gap / 2.0));

        static string Of(Dictionary<string, object?>? card, string key, string format) =>
            card is not null && card.TryGetValue(key, out object? value) && value is double number
                ? number.ToString(format, System.Globalization.CultureInfo.InvariantCulture)
                : "-";

        var views = StandingViews(axis);
        for (int v = 0; v < views.Length; v++)
        {
            var (name, look, up) = views[v];
            var camera = Camera.Fit(mesh, new View(name, look), StandTile, StandTile, upward: up);
            var raster = MeshRasterizer.Render(mesh, camera, StandTile, StandTile, Options,
                face => kind[face] switch { Cut => MatingFace, Cavity => CavityFace, Channel => ChannelFace, _ => OuterFace });

            for (int h = 0; h < 2; h++)
            {
                if (halves[h].Thinnest is { } thinnest) Box(raster, camera, Moved(h, thinnest), MarkThinnest, reach: 12);
                if (v == 2 && halves[h].Stand is { } stand && stand["betterEnd"] is string better
                    && ((List<Dictionary<string, object?>>)stand["ends"]!).FirstOrDefault(e => (string)e["end"]! == better) is { } end
                    && end.TryGetValue("tipsOverEdge", out object? edge) && edge is double[][] { Length: 2 } ends)
                    MeshRasterizer.DrawPolyline(raster, camera,
                        [Moved(h, new Vector3(ends[0][0], ends[0][1], ends[0][2])), Moved(h, new Vector3(ends[1][0], ends[1][1], ends[1][2]))],
                        false, MarkTip, Options with { LineWidthPx = 2.6, OccludedAlpha = 1.0 });
            }

            string note = v switch
            {
                0 => $"thinnest section {Of(halves[0].Section, "thinnestMm", "0.0")} / {Of(halves[1].Section, "thinnestMm", "0.0")} mm = " +
                     $"{Of(halves[0].Section, "thinnestPctOfLongestSide", "0.0")} / {Of(halves[1].Section, "thinnestPctOfLongestSide", "0.0")}% of its longest side",
                1 => StandingNote([.. halves.Select(h => h.Stand).OfType<Dictionary<string, object?>>()])
                     + $"; tall:narrow {Of(halves[0].Stand, "slenderness", "0.0")} / {Of(halves[1].Stand, "slenderness", "0.0")}",
                _ => $"narrowest footprint {Of(halves[0].Stand, "footprintNarrowestMm", "0")} / {Of(halves[1].Stand, "footprintNarrowestMm", "0")} mm, " +
                     $"height {Of(halves[0].Stand, "heightMm", "0")} / {Of(halves[1].Stand, "heightMm", "0")} mm",
            };
            _standTiles.Add(new Tile($"{(sweep == "HeightField" ? "Field" : Shown(sweep))}: {(v == 0 ? "pulled apart" : v == 1 ? "edge on" : "from above")}", raster, note));
        }
    }

    /// <summary>Holds a parting mesh's place on both sheets when it left no two halves to show.</summary>
    private void DrawNoHalves(string sweep, string reason)
    {
        for (int k = 0; k < 3; k++) _standTiles.Add(Blank(StandTile, k == 0 ? Shown(sweep) : "", k == 0 ? reason : ""));
        foreach (string half in new[] { "upper", "lower" })
        {
            _halfTiles.Add(Blank(HalfTile, $"{Shown(sweep)}, {half} half", reason));
            _halfTiles.Add(Blank(HalfTile, "", ""));
            for (int k = 0; k < 4; k++) _detailTiles.Add(Blank(DetailTile, k == 0 ? $"{Shown(sweep)}, {half} half" : "", k == 0 ? reason : ""));
        }
    }

    private void SaveHalves(string directory, string id)
    {
        if (_halfTiles.Count > 0)
            ContactSheet.Save(Path.Combine(directory, id + "-halves.png"), _halfTiles, 4, HalfTile, Options.Background,
                $"{id}: each half alone, from its mating side lit from the upper left to show relief, then across its thickness",
                [("mating face", MatingFace), ("cavity", CavityFace), ("outer wall", OuterFace), ("channel", ChannelFace),
                 ("under 1 mm, made by the cut", ThinByCut), ("under 2 mm, made by the cut", ThinnishByCut),
                 ("under 2 mm in the mould already", ThinOwn), ("traced line", LineColour),
                 ("knife edge: under 45°, thick under 30°", MarkSharpColour), ("edge under 60°", MarkKeenColour),
                 ("thinnest along the pull", MarkThinEndColour), ("box: thin patch", Fold), ("roughest", MarkRough), ("worst edge", MarkEdge), ("hole", MarkHole)]);

        if (_standTiles.Count > 0)
            ContactSheet.Save(Path.Combine(directory, id + "-standing.png"), _standTiles, 3, StandTile, Options.Background,
                $"{id}: both halves pulled apart along the parting axis, upper / lower: how thick they are for their size, and whether they would stand",
                [("mating face", MatingFace), ("cavity", CavityFace), ("outer wall", OuterFace), ("channel", ChannelFace),
                 ("box: thinnest section", MarkThinnest), ("from above: the edge of its footprint it tips over", MarkTip)]);

        if (_detailTiles.Count > 0)
            ContactSheet.Save(Path.Combine(directory, id + "-halves-detail.png"), _detailTiles, 4, DetailTile, Options.Background,
                $"{id}: each half's mating face, and close in on its worst places",
                [("off the smoothed face by 0.05 mm", Warm), ("by 0.3 mm or more", Steep), ("traced line", LineColour),
                 ("edge as cut", Realised), ("under 1 mm, made by the cut", ThinByCut), ("under 2 mm", ThinnishByCut),
                 ("in the mould already", ThinOwn)]);
    }

    private static Tile Blank(int size, string label, string note) => new(label, new Raster(size, size, Options.Background), note);

    /// <summary>
    /// A half coloured by what each face is, with the traced line over it and, when asked, the thin
    /// parts or the roughness laid over that as a tint the shading still shows through.
    /// </summary>
    private static Raster RenderHalf(
        Half half, Camera camera, int size, RenderOptions options, PartingLine line, bool thin, bool heat = false)
    {
        var raster = MeshRasterizer.Render(half.Mesh, camera, size, size, options,
            face => half.Kind[face] switch { Cut => MatingFace, Cavity => CavityFace, Channel => ChannelFace, _ => OuterFace });

        if (thin)
            Tint(raster, camera, half, 0.62, i =>
                !half.Thin(i, ThinnishMm) ? null
                : !half.BySplit[i] ? ThinOwn
                : half.Thin(i, ThinMm) ? ThinByCut : ThinnishByCut);

        if (heat)
            Tint(raster, camera, half, 0.8, i =>
                double.IsNaN(half.Rough[i]) || Math.Abs(half.Rough[i]) < 0.05 ? null
                : Rgb.Lerp(Warm, Steep, Math.Clamp((Math.Abs(half.Rough[i]) - 0.05) / 0.25, 0.0, 1.0)));

        foreach (var loop in line.Loops) MeshRasterizer.DrawPolyline(raster, camera, loop, true, LineColour, options);
        return raster;
    }

    /// <summary>
    /// Blends a colour over the picture round every sample that has one, wherever the surface drawn at
    /// that pixel is the surface the sample is on. Each pixel is tinted once, so overlapping samples do
    /// not build up to a solid colour and hide the relief under them.
    /// </summary>
    private static void Tint(Raster raster, Camera camera, Half half, double alpha, Func<int, Rgb?> colourOf)
    {
        var done = new bool[raster.Width * raster.Height];
        for (int i = 0; i < half.Point.Length; i++)
        {
            if (colourOf(i) is not { } colour) continue;

            var p = camera.Project(half.Point[i]);
            double reachMm = 0.75 * Math.Sqrt(half.Share[i]);
            int radius = Math.Max(1, (int)Math.Ceiling(reachMm * camera.Scale));
            double slack = 0.15 + (2.0 * reachMm);
            int cx = (int)Math.Round(p.X), cy = (int)Math.Round(p.Y);

            for (int y = cy - radius; y <= cy + radius; y++)
                for (int x = cx - radius; x <= cx + radius; x++)
                {
                    if (!raster.Contains(x, y)) continue;

                    int index = (y * raster.Width) + x;
                    if (done[index] || !(Math.Abs(raster.Depth[index] - p.Z) <= slack)) continue;

                    done[index] = true;
                    raster.Blend(x, y, colour, alpha);
                }
        }
    }

    /// <summary>A hollow square round a point, drawn over everything: where a close-up was taken.</summary>
    private static void Box(Raster raster, Camera camera, Vector3 at, Rgb colour, int reach = 17)
    {
        var p = camera.Project(at);
        int cx = (int)Math.Round(p.X), cy = (int)Math.Round(p.Y);
        for (int t = 0; t < 2; t++)
            for (int o = -reach; o <= reach; o++)
            {
                raster.Set(cx + o, cy - reach + t, colour);
                raster.Set(cx + o, cy + reach - t, colour);
                raster.Set(cx - reach + t, cy + o, colour);
                raster.Set(cx + reach - t, cy + o, colour);
            }
    }
}
