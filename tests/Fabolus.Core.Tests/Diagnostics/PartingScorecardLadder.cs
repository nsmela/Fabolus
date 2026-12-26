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
/// body's longest side (see <c>FABOLUS_SCORECARD_WALL</c>), each drawn with the millimetres it comes
/// to. Every step is the fixture's own mould built again at that wall and split with the height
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

                // What each face is, cheaply: off the uncut mould is the mating face, on the body is the cavity.
                var mouldIndex = _engine.Spatial.IndexFor(mould.Mesh).Value;
                foreach (var piece in rung.Pieces)
                {
                    var centres = ImmutableArray.CreateBuilder<Vector3>(piece.Triangles.Length / 3);
                    for (int t = 0; t + 2 < piece.Triangles.Length; t += 3)
                        centres.Add((piece.Vertices[piece.Triangles[t]] + piece.Vertices[piece.Triangles[t + 1]] + piece.Vertices[piece.Triangles[t + 2]]) / 3.0);

                    var at = centres.ToImmutable();
                    var offMould = mouldIndex.SignedDistances(at);
                    var offBody = bodyIndex.SignedDistances(at);
                    var kind = new byte[at.Length];
                    for (int f = 0; f < kind.Length; f++)
                        kind[f] = Math.Abs(offMould[f]) > 0.01 ? Cut : Math.Abs(offBody[f]) < OnBodyMm ? Cavity : Outer;
                    rung.Kinds.Add(kind);
                }

                var (mouldMin, mouldMax) = BoundsOf(mould.Mesh);
                foreach (var piece in rung.Pieces) rung.Stands.Add(StandUpCard(piece, mouldMin.Z, mouldMax.Z));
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
                    var size = rung.Built!.Size;
                    string note = ReferenceEquals(name, ways[0].Name)
                        ? string.Create(CultureInfo.InvariantCulture, $"mould {size.X:0} x {size.Y:0} x {size.Z:0} mm")
                        : ReferenceEquals(name, ways[1].Name) ? rung.Standing : name;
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
                $"{id}: the mould at each wall, split with the height field, halves pulled apart (upper half on the right; figures are upper / lower). One camera a row{bodyText}",
                [("mating face", MatingFace), ("cavity", CavityFace), ("outer wall", OuterFace)]);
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
                ["problem"] = r.Problem,
                ["ms"] = r.Ms,
            }).ToList(),
        };
        File.WriteAllText(Path.Combine(directory, $"{id}-wall-ladder{suffix}.json"), JsonSerializer.Serialize(written, Json));
    }

    /// <summary>The wall of a rung as it is to be read under its picture: the share and the millimetres, both.</summary>
    private static string LadderLabel(Rung rung)
    {
        if (rung.Built is not { } built) return rung.Step;

        double share = 100.0 * built.WallMm / built.BodyLongestMm;
        if (built.Percent is { } percent)
        {
            double asked = built.BodyLongestMm * percent / 100.0;
            return asked < built.WallMm - 1e-9
                ? string.Create(CultureInfo.InvariantCulture, $"{percent:0.##}% of the body is {asked:0.0} mm: raised to the least, {built.WallMm:0.0} mm wall")
                : string.Create(CultureInfo.InvariantCulture, $"{percent:0.##}% of the body = {built.WallMm:0.0} mm wall");
        }

        return string.Create(CultureInfo.InvariantCulture, $"{(built.Rebuilt ? rung.Step : "as saved")}: {built.WallMm:0.0#} mm wall = {share:0.0}% of the body");
    }

    private static Vector3 CentroidOf(IMesh mesh)
    {
        var sum = Vector3.Zero;
        foreach (var p in mesh.Vertices) sum += p;
        return sum / mesh.Vertices.Length;
    }
}
