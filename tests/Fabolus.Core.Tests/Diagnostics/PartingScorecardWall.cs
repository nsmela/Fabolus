using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using Fabolus.Core.Features.Moulds;
using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Core.Geometry.Metadata;
using Fabolus.Tests.Diagnostics;

namespace Fabolus.Core.Tests.Diagnostics;

/// <summary>
/// The scorecard at a mould wall other than the one the fixtures were saved with.
///
/// <para>
/// Every body in tests/files/3mf holds a mould with a 2 mm wall, base and top, which is the least the
/// app allows and thinner than its own default. The land round the cavity is that wall, so a split
/// judged on those moulds is judged on the thinnest land there can be. Setting
/// <c>FABOLUS_SCORECARD_WALL="&lt;wall&gt;,&lt;base&gt;"</c> (millimetres; the base is used for the top
/// as well) builds each body's mould again at that wall before anything is measured. Only the three
/// offsets of the fixture's own mould definition change: its shape, its air channels and its trough
/// are the ones it was saved with, and the body is the one the fixture holds. No fixture is touched.
/// </para>
///
/// <para>
/// Unset, the saved mould is used as it always was. Either way the wall the mould was built with is
/// written into the body's file, the head of <c>scorecard.md</c> and the title of every sheet, so two
/// runs cannot be mistaken for each other.
/// </para>
/// </summary>
public partial class PartingScorecard
{
    private const string WallVariable = "FABOLUS_SCORECARD_WALL";

    /// <summary>The wall and base asked for, or null to use the moulds as saved. Anything unreadable is an error, not a default.</summary>
    private static (double Wall, double Base)? ChosenWall()
    {
        string? text = Environment.GetEnvironmentVariable(WallVariable);
        if (string.IsNullOrWhiteSpace(text)) return null;

        var parts = text.Split(',', StringSplitOptions.TrimEntries);
        if (parts.Length == 2
            && double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double wall)
            && double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double @base)
            && wall > 0.0 && @base > 0.0)
            return (wall, @base);

        throw new ArgumentException($"{WallVariable} must be \"<wall>,<base>\" in millimetres, for example 5,5; it is \"{text}\".");
    }

    /// <summary>
    /// The mould to score: the saved one, or the same mould built again at the chosen wall. What was
    /// done is written into <paramref name="card"/> under <c>mould</c>, and with a rebuilt mould how it
    /// compares with the saved one, which is the check that building it again is faithful: at the
    /// fixture's own offsets the two should be the same solid.
    /// </summary>
    private (MouldMesh Mould, MeshRecord Record) AtChosenWall(MouldMesh saved, MeshRecord record, Dictionary<string, object?> card)
    {
        var definition = record.MouldDefinition()
            ?? throw new InvalidOperationException("the fixture has no mould definition in its history");
        var chosen = ChosenWall();

        var about = new Dictionary<string, object?>
        {
            ["shape"] = definition.Describe(),
            ["history"] = record.Commands.Select(c => c.GetType().Name).ToArray(),
            ["airChannels"] = definition.AirChannels.Count,
            ["troughHeightMm"] = definition.TroughHeight,
            ["saved"] = Offsets(definition),
            ["rebuilt"] = chosen is not null,
            ["built"] = Offsets(definition),
        };
        card["mould"] = about;

        if (chosen is not { } wall)
        {
            ContactSheet.Label = Label(definition, rebuilt: false);
            _shell = ShellOf(definition, saved);
            return (saved, record);
        }

        MouldDefinition resized = definition switch
        {
            ConcaveMouldDefinition concave => concave with { OffsetXY = wall.Wall, OffsetBottom = wall.Base, OffsetTop = wall.Base },
            ConvexMouldDefinition convex => convex with { OffsetXY = wall.Wall, OffsetBottom = wall.Base, OffsetTop = wall.Base },
            ContouredMouldDefinition contoured => contoured with { OffsetXY = wall.Wall },
            _ => throw new NotSupportedException($"no offsets known for a {definition.GetType().Name}"),
        };

        // The fixture's own history, replayed with the one command changed. Everything before the
        // mould is the body, and comes back as the same mesh the saved mould's body does: a history
        // is remembered against its base, so the part the two share is computed once.
        if (record.BaseMesh is null) throw new InvalidOperationException("the fixture holds no base mesh to build its mould from");

        var history = record.Commands.Select(c => ReferenceEquals(c, definition) ? resized : c).ToList();
        var clock = Stopwatch.StartNew();
        var built = CommandReplay.Apply(_engine, record.BaseMesh, history);
        if (built.IsFailure)
            throw new InvalidOperationException($"building the mould at wall {wall.Wall}, base {wall.Base} failed: {built.Error.Description}");

        var rebuiltRecord = record with { Commands = history };
        var mould = MouldMesh.Create(built.Value, rebuiltRecord);
        if (mould.IsFailure)
            throw new InvalidOperationException($"the rebuilt mesh is not a mould: {mould.Error.Description}");

        about["built"] = Offsets(resized);
        about["rebuildMs"] = clock.ElapsedMilliseconds;
        about["againstSaved"] = AgainstSaved(saved.Mesh, built.Value);
        ContactSheet.Label = Label(resized, rebuilt: true);
        _shell = ShellOf(resized, mould.Value);
        return (mould.Value, rebuiltRecord);
    }

    /// <summary>
    /// The mould before the body and the channels were taken out of it, or null if it cannot be built:
    /// the quality measures use it to tell a channel's wall from the outer wall, and do without if
    /// they must.
    /// </summary>
    private IMesh? ShellOf(MouldDefinition definition, MouldMesh mould)
    {
        var body = mould.RecoverBody(_engine);
        if (body.IsFailure) return null;

        var shell = definition.Generate(_engine, body.Value);
        return shell.IsSuccess ? shell.Value : null;
    }

    private static Dictionary<string, object?> Offsets(MouldDefinition definition) => definition switch
    {
        ConcaveMouldDefinition c => new() { ["wallMm"] = c.OffsetXY, ["baseMm"] = c.OffsetBottom, ["topMm"] = c.OffsetTop },
        ConvexMouldDefinition c => new() { ["wallMm"] = c.OffsetXY, ["baseMm"] = c.OffsetBottom, ["topMm"] = c.OffsetTop },
        ContouredMouldDefinition c => new() { ["wallMm"] = c.OffsetXY, ["baseMm"] = null, ["topMm"] = null },
        _ => new() { ["wallMm"] = null, ["baseMm"] = null, ["topMm"] = null },
    };

    /// <summary>What goes into every sheet's title: the wall this run's mould has, and whether it is the saved mould.</summary>
    private static string Label(MouldDefinition definition, bool rebuilt)
    {
        var offsets = Offsets(definition);
        string Mm(string key) => offsets[key] is double value ? value.ToString("0.##", CultureInfo.InvariantCulture) : "-";
        string walls = Mm("baseMm") == Mm("topMm") ? $"wall {Mm("wallMm")}, base {Mm("baseMm")}" : $"wall {Mm("wallMm")}, base {Mm("baseMm")}, top {Mm("topMm")}";
        return $"{walls} mm, {(rebuilt ? "rebuilt" : "as saved")}";
    }

    /// <summary>
    /// A rebuilt mould beside the saved one: volume, bounds, size of mesh, and how far the surface of
    /// each lies from the other's, asked at every corner and the middle of every face.
    /// </summary>
    private Dictionary<string, object?> AgainstSaved(IMesh saved, IMesh rebuilt)
    {
        static double[] Corner(Vector3 p) => [R(p.X), R(p.Y), R(p.Z)];

        static (Vector3 Min, Vector3 Max) Bounds(IMesh mesh)
        {
            Vector3 min = mesh.Vertices[0], max = mesh.Vertices[0];
            foreach (var p in mesh.Vertices)
            {
                min = min.ComponentMin(p);
                max = max.ComponentMax(p);
            }

            return (min, max);
        }

        (double Mean, double P99, double Max) Off(IMesh from, IMesh onto)
        {
            var probes = ImmutableArray.CreateBuilder<Vector3>(from.VertexCount + (from.Triangles.Length / 3));
            probes.AddRange(from.Vertices);
            for (int t = 0; t + 2 < from.Triangles.Length; t += 3)
                probes.Add((from.Vertices[from.Triangles[t]] + from.Vertices[from.Triangles[t + 1]] + from.Vertices[from.Triangles[t + 2]]) / 3.0);

            var distances = _engine.Spatial.IndexFor(onto).Value.SignedDistances(probes.ToImmutable()).Select(Math.Abs).OrderBy(d => d).ToArray();
            return (distances.Average(), distances[(int)(0.99 * (distances.Length - 1))], distances[^1]);
        }

        var (savedMin, savedMax) = Bounds(saved);
        var (rebuiltMin, rebuiltMax) = Bounds(rebuilt);
        double savedVolume = PartingPieces.Volume(saved), rebuiltVolume = PartingPieces.Volume(rebuilt);
        var onto = Off(rebuilt, saved);
        var back = Off(saved, rebuilt);

        return new Dictionary<string, object?>
        {
            ["savedVolumeMm3"] = R1(savedVolume),
            ["rebuiltVolumeMm3"] = R1(rebuiltVolume),
            ["volumeDifferenceMm3"] = R1(rebuiltVolume - savedVolume),
            ["volumeDifferencePct"] = R(100.0 * (rebuiltVolume - savedVolume) / savedVolume),
            ["savedBoundsMin"] = Corner(savedMin),
            ["savedBoundsMax"] = Corner(savedMax),
            ["rebuiltBoundsMin"] = Corner(rebuiltMin),
            ["rebuiltBoundsMax"] = Corner(rebuiltMax),
            ["boundsWorstDifferenceMm"] = R(new[]
            {
                Math.Abs(rebuiltMin.X - savedMin.X), Math.Abs(rebuiltMin.Y - savedMin.Y), Math.Abs(rebuiltMin.Z - savedMin.Z),
                Math.Abs(rebuiltMax.X - savedMax.X), Math.Abs(rebuiltMax.Y - savedMax.Y), Math.Abs(rebuiltMax.Z - savedMax.Z),
            }.Max()),
            ["savedTriangles"] = saved.Triangles.Length / 3,
            ["rebuiltTriangles"] = rebuilt.Triangles.Length / 3,
            ["rebuiltOffSavedMeanMm"] = R(onto.Mean),
            ["rebuiltOffSavedP99Mm"] = R(onto.P99),
            ["rebuiltOffSavedMaxMm"] = R(onto.Max),
            ["savedOffRebuiltMeanMm"] = R(back.Mean),
            ["savedOffRebuiltP99Mm"] = R(back.P99),
            ["savedOffRebuiltMaxMm"] = R(back.Max),
        };
    }
}
