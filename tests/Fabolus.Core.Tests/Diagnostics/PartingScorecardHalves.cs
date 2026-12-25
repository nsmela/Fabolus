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

    /// <summary>The light well off to the upper left, raking across a face that is square to the camera.</summary>
    private static readonly RenderOptions Raked = RenderOptions.Default with { KeyInCamera = new Vector3(-0.62, 0.55, 0.56) };

    private readonly List<Tile> _halfTiles = [];
    private readonly List<Tile> _detailTiles = [];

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
            _halfTiles.Add(new Tile(name, raster, half.Note));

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

    /// <summary>Holds a parting mesh's place on both sheets when it left no two halves to show.</summary>
    private void DrawNoHalves(string sweep, string reason)
    {
        foreach (string half in new[] { "upper", "lower" })
        {
            _halfTiles.Add(Blank(HalfTile, $"{Shown(sweep)}, {half} half", reason));
            for (int k = 0; k < 4; k++) _detailTiles.Add(Blank(DetailTile, k == 0 ? $"{Shown(sweep)}, {half} half" : "", k == 0 ? reason : ""));
        }
    }

    private void SaveHalves(string directory, string id)
    {
        if (_halfTiles.Count > 0)
            ContactSheet.Save(Path.Combine(directory, id + "-halves.png"), _halfTiles, 2, HalfTile, Options.Background,
                $"{id}: each half alone, from its mating side, lit from the upper left to show relief",
                [("mating face", MatingFace), ("cavity", CavityFace), ("outer wall", OuterFace), ("channel", ChannelFace),
                 ("under 1 mm, made by the cut", ThinByCut), ("under 2 mm, made by the cut", ThinnishByCut),
                 ("under 2 mm in the mould already", ThinOwn), ("traced line", LineColour),
                 ("box: thin patch", Fold), ("roughest", MarkRough), ("worst edge", MarkEdge)]);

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
