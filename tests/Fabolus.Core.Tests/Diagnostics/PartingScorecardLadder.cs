using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Tests.Diagnostics;

namespace Fabolus.Core.Tests.Diagnostics;

/// <summary>
/// One body's mould at several walls, side by side, for choosing a wall by eye.
///
/// <para>
/// A mould wall is thin or thick for the size of the mould it is on: two millimetres is a tenth of a
/// small mould's thickness and a hundredth of a large one's length. So the steps are shares of the
/// body's longest side, with or without millimetres added (see <c>FABOLUS_SCORECARD_WALL</c>), each
/// drawn with the millimetres it comes to and the size of the mould it makes. Every step is the fixture's own mould built again at that wall and split with the height
/// field, the two halves pulled apart along the parting axis and stood on the mould's base. One
/// camera serves a whole row, so a half is larger in the picture only where it is larger.
/// </para>
///
/// <para>
/// <c>FABOLUS_LADDER_BODIES</c> names the bodies (default <c>larynx_large;nose</c>, the largest and
/// the smallest mould) and <c>FABOLUS_LADDER_STEPS</c> the walls (default <c>saved;3%;5%;8%</c>), both
/// separated by semicolons. The sheets go to <c>FABOLUS_SCORECARD_DIR</c> as
/// <c>&lt;body&gt;-wall-ladder.png</c> with the figures beside them in a file of the same name;
/// <c>FABOLUS_LADDER_SUFFIX</c> is added to that name, so a second ladder of the same body at other
/// walls can sit beside the first.
/// </para>
/// </summary>
public partial class PartingScorecard
{
    private const int LadderTile = 640;

    /// <summary>One step of the ladder: a wall, the mould built at it, and its halves.</summary>
    private sealed class Rung(string step)
    {
        public string Step { get; } = step;
        public BuiltMould? Built { get; set; }
        public IReadOnlyList<IMesh> Pieces { get; set; } = [];
        public List<byte[]> Kinds { get; } = [];
        public string? Problem { get; set; }
        public long Ms { get; set; }
        public List<Dictionary<string, object?>> Stands { get; } = [];
        public List<Dictionary<string, object?>> Exits { get; } = [];
        public List<List<SharpEdge>> Sharp { get; } = [];
        public List<Dictionary<string, object?>> ThinEnds { get; } = [];
        public List<ThinEndMark?> ThinMarks { get; } = [];
        public string Standing { get; set; } = "";
    }

    [DiagnosticFact]
    public void WallLadder()
    {
        string? directory = Environment.GetEnvironmentVariable("FABOLUS_SCORECARD_DIR");
        if (string.IsNullOrWhiteSpace(directory))
            throw new InvalidOperationException("set FABOLUS_SCORECARD_DIR to the folder the ladder's sheets go in");

        static string[] Listed(string variable, string otherwise)
        {
            string? text = Environment.GetEnvironmentVariable(variable);
            return (string.IsNullOrWhiteSpace(text) ? otherwise : text)
                .Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        }

        string[] steps = Listed("FABOLUS_LADDER_STEPS", "saved;3%;5%;8%");
        foreach (string body in Listed("FABOLUS_LADDER_BODIES", "larynx_large;nose"))
            Ladder(body.EndsWith(".3mf", StringComparison.OrdinalIgnoreCase) ? body : body + ".3mf", steps, directory);
    }

    private void Ladder(string file, string[] steps, string directory)
    {
        string id = Path.GetFileNameWithoutExtension(file).Replace(' ', '_');
        string suffix = Environment.GetEnvironmentVariable("FABOLUS_LADDER_SUFFIX") ?? "";
        var (saved, record) = Open(Asset(file));
        var recipe = Variants.First(v => v.Name == "HeightField").Recipe;

        // The body is the same under every wall, so its line and its axis are traced once.
        var body = _sut.GetBodyMesh(saved).Value;
        var bodyIndex = _engine.Spatial.IndexFor(body.Mesh).Value;
        var line = _sut.GeneratePartingLineFromBody(body, LineRecipe).Value;
        var resolved = PartingMeshFeature.ResolveAxis(line, recipe).Value;
        var axis = resolved.Axis.Normalize();

        var rungs = new List<Rung>();
        foreach (string step in steps)
        {
            var rung = new Rung(step);
            rungs.Add(rung);
            var clock = Stopwatch.StartNew();
            try
            {
                var built = MouldAt(saved, record, ParseWall(step));
                rung.Built = built;
                var mould = built.Mould;
                var rungBody = _sut.GetBodyMesh(mould).Value;

                var contour = _sut.GenerateOuterContour(mould, resolved);
                if (contour.IsFailure) throw new InvalidOperationException("outer contour: " + contour.Error.Description);

                var surface = _sut.GenerateFlangeSurface(line, contour.Value, resolved, rungBody);
                if (surface.IsFailure) throw new InvalidOperationException("parting surface: " + surface.Error.Description);

                var halves = _sut.SplitMouldByHalfSpaces(mould, surface.Value, resolved);
                if (halves.IsFailure) throw new InvalidOperationException("cut: " + halves.Error.Description);

                rung.Pieces = PartingPieces.Substantial(
                    [
                        .. _engine.Evaluators.SeparateComponents(halves.Value.Positive).Value,
                        .. _engine.Evaluators.SeparateComponents(halves.Value.Negative).Value,
                    ])
                    .OrderByDescending(p => CentroidOf(p).Dot(axis)).ToList();

                // What each face is, cheaply: off the uncut mould is the mating face, on the body is
                // the cavity. The back of a feather lies on the mould's face too, facing against it.
                var mouldIndex = _engine.Spatial.IndexFor(mould.Mesh).Value;
                double mouldOutward = OutwardOf(mould.Mesh);
                foreach (var piece in rung.Pieces)
                {
                    double pieceOutward = OutwardOf(piece);
                    var vs = piece.Vertices;
                    var ts = piece.Triangles;
                    var centres = ImmutableArray.CreateBuilder<Vector3>(ts.Length / 3);
                    for (int t = 0; t + 2 < ts.Length; t += 3)
                        centres.Add((vs[ts[t]] + vs[ts[t + 1]] + vs[ts[t + 2]]) / 3.0);

                    var at = centres.ToImmutable();
                    var offMould = mouldIndex.SignedDistances(at);
                    var offBody = bodyIndex.SignedDistances(at);
                    var kind = new byte[at.Length];
                    for (int f = 0; f < kind.Length; f++)
                    {
                        if (Math.Abs(offMould[f]) > 0.01)
                        {
                            kind[f] = Cut;
                            continue;
                        }

                        var facing = (vs[ts[(3 * f) + 1]] - vs[ts[3 * f]]).Cross(vs[ts[(3 * f) + 2]] - vs[ts[3 * f]]) * pieceOutward;
                        var on = mouldIndex.ClosestPoint(at[f]);
                        kind[f] = on.HasValue && (on.Value.Normal * mouldOutward).Dot(facing) < 0.0 ? Cut
                            : Math.Abs(offBody[f]) < OnBodyMm ? Cavity : Outer;
                    }

                    rung.Kinds.Add(kind);
                    var (exit, sharp) = ExitOf(piece, kind);
                    rung.Exits.Add(exit);
                    rung.Sharp.Add(sharp);
                }

                var (mouldMin, mouldMax) = BoundsOf(mould.Mesh);
                foreach (var piece in rung.Pieces) rung.Stands.Add(StandUpCard(piece, mouldMin.Z, mouldMax.Z));
                for (int i = 0; i < rung.Pieces.Count; i++)
                {
                    using var pieceIndex = _engine.Spatial.BuildIndex(rung.Pieces[i]).Value;
                    rung.ThinEnds.Add(ThinEndCard(rung.Pieces[i], pieceIndex, rung.Kinds[i], axis, mouldMin.Z, mouldMax.Z, built.WallMm, out var thinMark));
                    rung.ThinMarks.Add(thinMark);
                }

                rung.Standing = StandingNote(rung.Stands);
            }
            catch (Exception e)
            {
                rung.Problem = $"{e.GetType().Name}: {e.Message}";
                _out.WriteLine($"  {id} at {step}: {e}");
            }

            rung.Ms = clock.ElapsedMilliseconds;
            _out.WriteLine($"  {id} at {step}: {(rung.Problem ?? $"{rung.Pieces.Count} piece(s)")} in {rung.Ms} ms; {rung.Built?.Label}");
        }

        // One gap and one camera a row for every rung, taken from all of them together.
        var drawn = rungs.Where(r => r.Pieces.Count > 0).ToList();
        var tiles = new List<Tile>();
        if (drawn.Count > 0)
        {
            double reach = drawn.Max(r =>
            {
                var along = r.Built!.Mould.Mesh.Vertices.Select(p => p.Dot(axis)).ToArray();
                return along.Max() - along.Min();
            });
            double gap = Math.Max(12.0, 0.75 * reach);

            var apart = drawn.ToDictionary(r => r, r => PulledApart(r.Pieces, r.Kinds, axis, gap));
            var frame = Join(apart.Values.Select(a => a.Mesh).ToList());
            var ways = StandingViews(axis);

            foreach (var (name, look, upward) in ways)
            {
                var camera = Camera.Fit(frame, new View(name, look), LadderTile, LadderTile, upward: upward);
                foreach (var rung in rungs)
                {
                    string label = LadderLabel(rung);
                    if (!apart.TryGetValue(rung, out var moved))
                    {
                        tiles.Add(Blank(LadderTile, label, rung.Problem is { } why ? why[..Math.Min(why.Length, 70)] : "nothing to draw"));
                        continue;
                    }

                    var raster = MeshRasterizer.Render(moved.Mesh, camera, LadderTile, LadderTile, Options,
                        face => moved.Kind[face] switch { Cut => MatingFace, Cavity => CavityFace, _ => OuterFace });
                    for (int i = 0; i < rung.Sharp.Count; i++)
                    {
                        var by = axis * (i == 0 ? gap / 2.0 : -gap / 2.0);
                        MarkSharp(raster, camera, rung.Sharp[i], p => p + by);
                        if (i < rung.ThinMarks.Count) MarkThinEnd(raster, camera, rung.ThinMarks[i], p => p + by);
                    }

                    static string Of(Dictionary<string, object?> card, string key) =>
                        card.TryGetValue(key, out object? value) && value is double number ? number.ToString("0", CultureInfo.InvariantCulture) : "-";

                    string note = ReferenceEquals(name, ways[0].Name)
                        ? string.Create(CultureInfo.InvariantCulture, $"{rung.Pieces.Sum(PartingPieces.Volume) / 1000.0:0} cm³ · {rung.Standing}")
                        : ReferenceEquals(name, ways[1].Name) ? ThinEndsNote(rung.ThinEnds)
                        : $"edge under 60°: {string.Join(" / ", rung.Exits.Select(e => Of(e, "under60Mm")))} mm, under 45°: {string.Join(" / ", rung.Exits.Select(e => Of(e, "under45Mm")))} mm";
                    tiles.Add(new Tile(label, raster, note));
                }
            }
        }
        else
        {
            foreach (var rung in rungs) tiles.Add(Blank(LadderTile, LadderLabel(rung), rung.Problem ?? "nothing to draw"));
        }

        var bodySize = rungs.FirstOrDefault(r => r.Built is not null)?.Built!.About["bodySizeMm"] as double[];
        string bodyText = bodySize is null ? "" : string.Create(CultureInfo.InvariantCulture, $"; body {bodySize[0]:0} x {bodySize[1]:0} x {bodySize[2]:0} mm");
        string? label0 = ContactSheet.Label;
        ContactSheet.Label = null;
        try
        {
            ContactSheet.Save(
                Path.Combine(directory, $"{id}-wall-ladder{suffix}.png"), tiles, rungs.Count, LadderTile, Options.Background,
                $"{id}: the mould at each wall, split with the height field, halves pulled apart (upper half on the right; figures are upper / lower). Rows: over the shoulder, edge on, from above; one camera a row. Shares are of the body's longest side{bodyText}",
                [("mating face", MatingFace), ("cavity", CavityFace), ("outer wall", OuterFace),
                 ("knife edge: a half ends in an edge under 45° (thick: under 30°)", MarkSharpColour), ("edge under 60°", MarkKeenColour), ("thinnest along the pull", MarkThinEndColour),
                 ("under the rows: volume of mould and the tilt each half falls over at; each half's thickness along the pull where it is thinnest; length of edge under 60° and 45°", Options.Background)]);
        }
        finally
        {
            ContactSheet.Label = label0;
        }

        var written = new Dictionary<string, object?>
        {
            ["body"] = id,
            ["axis"] = new[] { R(axis.X), R(axis.Y), R(axis.Z) },
            ["rungs"] = rungs.Select(r => new Dictionary<string, object?>
            {
                ["step"] = r.Step,
                ["label"] = LadderLabel(r),
                ["mould"] = r.Built?.About,
                ["pieces"] = r.Pieces.Count,
                ["pieceVolumesMm3"] = r.Pieces.Select(p => R1(PartingPieces.Volume(p))).ToArray(),
                ["standUp"] = r.Stands,
                ["exit"] = r.Exits,
                ["thinEnd"] = r.ThinEnds,
                ["problem"] = r.Problem,
                ["ms"] = r.Ms,
            }).ToList(),
        };
        File.WriteAllText(Path.Combine(directory, $"{id}-wall-ladder{suffix}.json"), JsonSerializer.Serialize(written, Json));
    }

    /// <summary>
    /// What is read under every picture of a rung: the wall as asked and the millimetres it comes to,
    /// and the size of the mould it makes, which is what has to fit on a printer's bed.
    /// </summary>
    private static string LadderLabel(Rung rung)
    {
        if (rung.Built is not { } built) return rung.Step;

        var size = built.Size;
        string mould = string.Create(CultureInfo.InvariantCulture, $" · mould {size.X:0} × {size.Y:0} × {size.Z:0} mm");
        double share = 100.0 * built.WallMm / built.BodyLongestMm;
        if (built.Percent is { } percent)
        {
            string asked = built.PlusMm > 0.0
                ? string.Create(CultureInfo.InvariantCulture, $"{percent:0.##}% + {built.PlusMm:0.##} mm")
                : string.Create(CultureInfo.InvariantCulture, $"{percent:0.##}%");
            return built.Raised
                ? string.Create(CultureInfo.InvariantCulture, $"{asked} → the least, {built.WallMm:0.0} mm wall{mould}")
                : string.Create(CultureInfo.InvariantCulture, $"{asked} = {built.WallMm:0.0} mm wall{mould}");
        }

        return string.Create(CultureInfo.InvariantCulture, $"{(built.Rebuilt ? rung.Step + ":" : "saved:")} {built.WallMm:0.0} mm wall = {share:0.0}%{mould}");
    }

    private static Vector3 CentroidOf(IMesh mesh)
    {
        var sum = Vector3.Zero;
        foreach (var p in mesh.Vertices) sum += p;
        return sum / mesh.Vertices.Length;
    }
}
