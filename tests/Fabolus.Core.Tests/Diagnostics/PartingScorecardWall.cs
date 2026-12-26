using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using Fabolus.Core.Features.AirChannels;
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
/// <c>FABOLUS_SCORECARD_WALL</c> builds each body's mould again at another wall before anything is
/// measured. It takes two forms:
/// </para>
///
/// <list type="bullet">
/// <item><c>"5%"</c>: the wall, the base and the top are each that share of the longest side of the
/// box round the body the mould is built round (the body as smoothed and turned, not the mesh it was
/// imported as), and never less than 2.5 mm. A wall is thin or thick for the size of the mould it is
/// on, so this is the form that means the same on a small body as on a large one.</item>
/// <item><c>"1.5%+15"</c>: that share and so many millimetres more. One share of the longest side does
/// not suit a small body and a large one alike: the walls picked by eye off the ladder were nearly
/// the same thickness at every size, 15 to 18 mm, so the wall the moulds are judged at is 15 mm and
/// 1.5% of the body's longest side.</item>
/// <item><c>"&lt;wall&gt;,&lt;base&gt;"</c>: millimetres; the base is used for the top as well.</item>
/// </list>
///
/// <para>
/// The three offsets of the fixture's own mould definition change, and with them the length of its
/// air channels, each carried up to end 2 mm above the new top as the app's mould view leaves them
/// whenever the wall is changed. (Left at their saved lengths they stop inside a thicker top and the
/// cavity is a closed void.) The mould's shape, its trough and where its channels stand are the ones
/// it was saved with, and the body is the one the fixture holds. Asked for the offsets it already
/// has, a fixture's history is replayed with nothing changed at all. No fixture is touched. Unset
/// (or <c>saved</c>), the saved mould is used as it always was. Either way
/// the wall the mould was built with, in millimetres and as a share of the body's and of the mould's
/// longest side, is written into the body's file, the head of <c>scorecard.md</c> and the title of
/// every sheet, so two runs cannot be mistaken for each other.
/// </para>
/// </summary>
public partial class PartingScorecard
{
    private const string WallVariable = "FABOLUS_SCORECARD_WALL";

    /// <summary>A wall asked for as a share of the body is never thinner than this, which is the app's own default wall.</summary>
    private const double LeastWallOfAShareMm = 2.5;

    /// <summary>How far above the top of the mould the app's mould view ends every air channel.</summary>
    private const double ChannelClearanceMm = 2.0;

    /// <summary>A wall asked for: a share of the body's longest side with or without millimetres added, or millimetres alone.</summary>
    private sealed record WallAsk(string Text, double? Percent, double PlusMm, double WallMm, double BaseMm);

    /// <summary>A mould to work on, and everything a report has to say about how it was come by.</summary>
    private sealed record BuiltMould(
        MouldMesh Mould, MeshRecord Record, MouldDefinition Definition, bool Rebuilt,
        double WallMm, double? Percent, double PlusMm, bool Raised, double BodyLongestMm, Vector3 Size,
        Dictionary<string, object?> About, string Label);

    /// <summary>Reads a wall: <c>5%</c>, <c>1.5%+15</c>, <c>5,5</c>, or nothing (or <c>saved</c>) for the mould as saved. Anything else is an error, not a default.</summary>
    private static WallAsk? ParseWall(string? text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Trim().Equals("saved", StringComparison.OrdinalIgnoreCase)) return null;

        text = text.Trim();
        int sign = text.IndexOf('%');
        if (sign >= 0)
        {
            // A share, and after it nothing or "+<millimetres>".
            string rest = text[(sign + 1)..].Trim();
            double plus = 0.0;
            bool restReads = rest.Length == 0
                || (rest.StartsWith('+') && double.TryParse(rest[1..].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out plus) && plus >= 0.0);
            if (restReads
                && double.TryParse(text[..sign].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double percent)
                && percent >= 0.0 && percent <= 100.0 && (percent > 0.0 || plus > 0.0))
                return new WallAsk(text, percent, plus, double.NaN, double.NaN);
        }
        else
        {
            var parts = text.Split(',', StringSplitOptions.TrimEntries);
            if (parts.Length == 2
                && double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double wall)
                && double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double @base)
                && wall > 0.0 && @base > 0.0)
                return new WallAsk(text, null, 0.0, wall, @base);
        }

        throw new ArgumentException(
            $"{WallVariable} must be a share of the body's longest side such as \"5%\", a share and millimetres such as \"1.5%+15\", or \"<wall>,<base>\" in millimetres such as \"5,5\"; it is \"{text}\".");
    }

    private static (Vector3 Min, Vector3 Max) BoundsOf(IMesh mesh)
    {
        Vector3 min = mesh.Vertices[0], max = mesh.Vertices[0];
        foreach (var p in mesh.Vertices)
        {
            min = min.ComponentMin(p);
            max = max.ComponentMax(p);
        }

        return (min, max);
    }

    private static double Longest(Vector3 size) => Math.Max(size.X, Math.Max(size.Y, size.Z));

    /// <summary>
    /// The mould to score: the saved one, or the same mould built again at the chosen wall. What was
    /// done is written into <paramref name="card"/> under <c>mould</c>, and with a rebuilt mould how it
    /// compares with the saved one, which is the check that building it again is faithful: at the
    /// fixture's own offsets the two should be the same solid.
    /// </summary>
    private (MouldMesh Mould, MeshRecord Record) AtChosenWall(MouldMesh saved, MeshRecord record, Dictionary<string, object?> card)
    {
        var built = MouldAt(saved, record, ParseWall(Environment.GetEnvironmentVariable(WallVariable)));
        card["mould"] = built.About;
        ContactSheet.Label = built.Label;
        _shell = ShellOf(built.Definition, built.Mould);
        _wallMm = built.WallMm;
        return (built.Mould, built.Record);
    }

    /// <summary>
    /// The fixture's mould at a wall: as saved when nothing is asked, otherwise built again from the
    /// fixture's own history with only the mould's offsets changed. Changes nothing but what it returns.
    /// </summary>
    private BuiltMould MouldAt(MouldMesh saved, MeshRecord record, WallAsk? ask)
    {
        var definition = record.MouldDefinition()
            ?? throw new InvalidOperationException("the fixture has no mould definition in its history");

        var body = saved.RecoverBody(_engine);
        if (body.IsFailure) throw new InvalidOperationException($"the body the mould was built round cannot be recovered: {body.Error.Description}");

        var (bodyMin, bodyMax) = BoundsOf(body.Value);
        var bodySize = bodyMax - bodyMin;
        double bodyLongest = Longest(bodySize);

        var about = new Dictionary<string, object?>
        {
            ["shape"] = definition.Describe(),
            ["history"] = record.Commands.Select(c => c.GetType().Name).ToArray(),
            ["airChannels"] = definition.AirChannels.Count,
            ["troughHeightMm"] = definition.TroughHeight,
            ["saved"] = Offsets(definition),
            ["asked"] = ask?.Text ?? "saved",
            ["rebuilt"] = ask is not null,
            ["built"] = Offsets(definition),
            ["bodySizeMm"] = new[] { R1(bodySize.X), R1(bodySize.Y), R1(bodySize.Z) },
            ["bodyLongestSideMm"] = R1(bodyLongest),
        };

        void Sizes(MouldDefinition of, IMesh mould)
        {
            var (min, max) = BoundsOf(mould);
            var size = max - min;
            double wallMm = Offsets(of)["wallMm"] is double w ? w : double.NaN;
            about["mouldSizeMm"] = new[] { R1(size.X), R1(size.Y), R1(size.Z) };
            about["mouldLongestSideMm"] = R1(Longest(size));
            about["wallPctOfBodyLongestSide"] = R(100.0 * wallMm / bodyLongest);
            about["wallPctOfMouldLongestSide"] = R(100.0 * wallMm / Longest(size));
        }

        if (ask is null)
        {
            Sizes(definition, saved.Mesh);
            var (min, max) = BoundsOf(saved.Mesh);
            double savedWall = Offsets(definition)["wallMm"] is double w ? w : double.NaN;
            return new BuiltMould(saved, record, definition, false, savedWall, null, 0.0, false, bodyLongest, max - min, about, Label(definition, null, bodyLongest, rebuilt: false));
        }

        double wall = ask.WallMm, @base = ask.BaseMm;
        bool raised = false;
        if (ask.Percent is { } percent)
        {
            double share = (bodyLongest * percent / 100.0) + ask.PlusMm;
            raised = share < LeastWallOfAShareMm;

            // To a hundredth of a millimetre, so the wall a label gives is the wall that was built.
            wall = @base = Math.Round(Math.Max(LeastWallOfAShareMm, share), 2);
            about["percentAsked"] = percent;
            about["plusMmAsked"] = ask.PlusMm;
            about["raisedToTheLeastWall"] = raised;
        }

        MouldDefinition resized = definition switch
        {
            ConcaveMouldDefinition concave => concave with { OffsetXY = wall, OffsetBottom = @base, OffsetTop = @base },
            ConvexMouldDefinition convex => convex with { OffsetXY = wall, OffsetBottom = @base, OffsetTop = @base },
            ContouredMouldDefinition contoured => contoured with { OffsetXY = wall },
            _ => throw new NotSupportedException($"no offsets known for a {definition.GetType().Name}"),
        };

        // The channels go up with the top, as they do in the app. At the fixture's own offsets they
        // are left alone, so that those offsets replay the history exactly as it was saved.
        bool sameOffsets = Offsets(definition).All(entry => Equals(entry.Value, Offsets(resized)[entry.Key]));
        var savedLengths = ChannelLengths(definition);
        if (!sameOffsets && definition.AirChannels.Count > 0)
        {
            var shellAtWall = resized.Generate(_engine, body.Value);
            if (shellAtWall.IsFailure)
                throw new InvalidOperationException($"the mould's shell at wall {wall:0.##}, base {@base:0.##} cannot be built: {shellAtWall.Error.Description}");

            resized = WithChannelsUpTo(resized, BoundsOf(shellAtWall.Value).Max.Z);
        }

        about["channels"] = new Dictionary<string, object?>
        {
            ["carriedUpToTheNewTop"] = !sameOffsets && definition.AirChannels.Count > 0,
            ["endAboveTheTopMm"] = ChannelClearanceMm,
            ["savedLengthsMm"] = savedLengths,
            ["builtLengthsMm"] = ChannelLengths(resized),
        };

        // The fixture's own history, replayed with the one command changed. Everything before the
        // mould is the body, and comes back as the same mesh the saved mould's body does: a history
        // is remembered against its base, so the part the two share is computed once.
        if (record.BaseMesh is null) throw new InvalidOperationException("the fixture holds no base mesh to build its mould from");

        var history = record.Commands.Select(c => ReferenceEquals(c, definition) ? resized : c).ToList();
        var clock = Stopwatch.StartNew();
        var built = CommandReplay.Apply(_engine, record.BaseMesh, history);
        if (built.IsFailure)
            throw new InvalidOperationException($"building the mould at wall {wall:0.##}, base {@base:0.##} failed: {built.Error.Description}");

        var rebuiltRecord = record with { Commands = history };
        var mould = MouldMesh.Create(built.Value, rebuiltRecord);
        if (mould.IsFailure)
            throw new InvalidOperationException($"the rebuilt mesh is not a mould: {mould.Error.Description}");

        about["built"] = Offsets(resized);
        about["rebuildMs"] = clock.ElapsedMilliseconds;
        about["againstSaved"] = AgainstSaved(saved.Mesh, built.Value);
        Sizes(resized, built.Value);
        var (builtMin, builtMax) = BoundsOf(built.Value);
        return new BuiltMould(
            mould.Value, rebuiltRecord, resized, true, wall, ask.Percent, ask.PlusMm, raised, bodyLongest, builtMax - builtMin, about,
            Label(resized, ask, bodyLongest, rebuilt: true));
    }

    /// <summary>
    /// The definition with every air channel ending <see cref="ChannelClearanceMm"/> above a mould whose
    /// top is at <paramref name="mouldTopZ"/>. This is what the app's mould view does to its channels
    /// whenever the wall is changed; a history replayed with other offsets does not do it of itself.
    /// </summary>
    private static MouldDefinition WithChannelsUpTo(MouldDefinition definition, double mouldTopZ)
    {
        // Never shorter than the channel's own tip, which is the app's rule too.
        float Length(double startZ, double tipLengthMm) => (float)Math.Max(mouldTopZ + ChannelClearanceMm - startZ, tipLengthMm);

        return definition with
        {
            AirChannels = definition.AirChannels
                .Select(channel => channel with
                {
                    DomainModel = channel.DomainModel switch
                    {
                        StraightAirChannel straight => straight with { TotalLength = Length(straight.StartPoint.Z, channel.TipLength) },
                        AngledAirChannel angled => angled with { TotalLength = Length(angled.StartPoint.Z, channel.TipLength) },
                        PaintedAirChannel { Path.Count: > 0 } painted => painted with { TotalLength = Length(painted.Path[0].Z, channel.TipLength) },
                        var other => other,
                    },
                })
                .ToList(),
        };
    }

    private static double[] ChannelLengths(MouldDefinition definition) => definition.AirChannels
        .Select(channel => channel.DomainModel switch
        {
            StraightAirChannel straight => R(straight.TotalLength),
            AngledAirChannel angled => R(angled.TotalLength),
            PaintedAirChannel painted => R(painted.TotalLength),
            _ => 0.0,
        })
        .ToArray();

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

    /// <summary>
    /// What goes into every sheet's title: the wall this run's mould has, in millimetres and as a share
    /// of the body's longest side (the share asked for, or the one the millimetres come to), and
    /// whether it is the saved mould.
    /// </summary>
    private static string Label(MouldDefinition definition, WallAsk? ask, double bodyLongestMm, bool rebuilt)
    {
        var offsets = Offsets(definition);
        string Mm(string key) => offsets[key] is double value ? value.ToString("0.##", CultureInfo.InvariantCulture) : "-";
        string how = rebuilt ? "rebuilt" : "as saved";

        if (ask?.Percent is { } percent)
        {
            string plus = ask.PlusMm > 0.0 ? string.Create(CultureInfo.InvariantCulture, $" + {ask.PlusMm:0.##} mm") : "";
            return string.Create(CultureInfo.InvariantCulture, $"wall {percent:0.##}% of the body{plus} = {Mm("wallMm")} mm, {how}");
        }

        string walls = Mm("baseMm") == Mm("topMm") ? $"wall {Mm("wallMm")}, base {Mm("baseMm")}" : $"wall {Mm("wallMm")}, base {Mm("baseMm")}, top {Mm("topMm")}";
        string share = offsets["wallMm"] is double wall && bodyLongestMm > 0.0
            ? string.Create(CultureInfo.InvariantCulture, $" = {100.0 * wall / bodyLongestMm:0.#}% of the body")
            : "";
        return $"{walls} mm{share}, {how}";
    }

    /// <summary>
    /// A rebuilt mould beside the saved one: volume, bounds, size of mesh, how far the surface of
    /// each lies from the other's, asked at every corner and the middle of every face, and the
    /// separate parts each is made of. A mould whose cavity opens to the outside through its channels
    /// is one part. A second part is either a stray bit, which would come out of every split as a
    /// speck, or the cavity closed inside the mould: the channels are the ones the fixture was saved
    /// with, and a top thicker than they are long leaves them short of the outside.
    /// </summary>
    private Dictionary<string, object?> AgainstSaved(IMesh saved, IMesh rebuilt)
    {
        static double[] Corner(Vector3 p) => [R(p.X), R(p.Y), R(p.Z)];

        (double Mean, double P99, double Max) Off(IMesh from, IMesh onto)
        {
            var probes = ImmutableArray.CreateBuilder<Vector3>(from.VertexCount + (from.Triangles.Length / 3));
            probes.AddRange(from.Vertices);
            for (int t = 0; t + 2 < from.Triangles.Length; t += 3)
                probes.Add((from.Vertices[from.Triangles[t]] + from.Vertices[from.Triangles[t + 1]] + from.Vertices[from.Triangles[t + 2]]) / 3.0);

            var distances = _engine.Spatial.IndexFor(onto).Value.SignedDistances(probes.ToImmutable()).Select(Math.Abs).OrderBy(d => d).ToArray();
            return (distances.Average(), distances[(int)(0.99 * (distances.Length - 1))], distances[^1]);
        }

        // The parts a mesh falls into, biggest first.
        List<Dictionary<string, object?>> Parts(IMesh mesh)
        {
            var parts = _engine.Evaluators.SeparateComponents(mesh);
            if (parts.IsFailure) return [];

            return parts.Value.OrderByDescending(part => Math.Abs(PartingPieces.Volume(part))).Select(part =>
            {
                var (min, max) = BoundsOf(part);
                return new Dictionary<string, object?>
                {
                    ["volumeMm3"] = R(PartingPieces.Volume(part)),
                    ["meanThicknessMm"] = R(PartingPieces.MeanThickness(part)),
                    ["speck"] = PartingPieces.IsSpeck(part),
                    ["triangles"] = part.Triangles.Length / 3,
                    ["boundsMin"] = Corner(min),
                    ["boundsMax"] = Corner(max),
                };
            }).ToList();
        }

        var (savedMin, savedMax) = BoundsOf(saved);
        var (rebuiltMin, rebuiltMax) = BoundsOf(rebuilt);
        var savedParts = Parts(saved);
        var rebuiltParts = Parts(rebuilt);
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
            ["savedParts"] = savedParts.Count,
            ["rebuiltParts"] = rebuiltParts.Count,
            ["savedPartsBeyondTheFirst"] = savedParts.Skip(1).ToList(),
            ["rebuiltPartsBeyondTheFirst"] = rebuiltParts.Skip(1).ToList(),
        };
    }
}
