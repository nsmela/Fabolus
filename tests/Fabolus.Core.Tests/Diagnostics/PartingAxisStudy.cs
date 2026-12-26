using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Tests.Diagnostics;
using Fabolus.Tests.Fixtures;
using Xunit;
using Xunit.Abstractions;

namespace Fabolus.Core.Tests.Diagnostics;

/// <summary>
/// Why the axis chosen for a parting surface moves when the line it is chosen from barely does. The
/// same body's line as traced and as faired differ by a fifth of a millimetre and their best-fit
/// normals by a fifth of a degree, and <see cref="PartingAxisFit.Choose"/> has put their axes up to
/// eleven degrees apart. This lays the two side by side: what each is scored at its own normal and at
/// the axis chosen for it, what each would have scored on the other's axis, and how the candidates
/// fall out one rule at a time.
/// </summary>
[Collection("GeometryEngine collection")]
[Trait("Category", "Diagnostics")]
public class PartingAxisStudy
{
    private readonly IGeometryEngine _engine;
    private readonly PartingMeshFeature _sut;
    private readonly ITestOutputHelper _out;

    public PartingAxisStudy(GeometryEngineFixture fixture, ITestOutputHelper output)
    {
        _engine = fixture.Engine;
        _sut = new PartingMeshFeature(_engine);
        _out = output;
    }

    private static PartingLineParameters Traced => new()
    {
        Source = PartingLineSource.ExtrusionBorder,
        PullDirection = Vector3.UnitY,
    };

    private static PartingLineParameters Faired => Traced with
    {
        Fairing = PartingLineFairingOptions.Default with
        {
            BackwardStepMm = double.Parse(
                Environment.GetEnvironmentVariable("FABOLUS_BACKWARD_STEP") ?? "1", System.Globalization.CultureInfo.InvariantCulture),
        },
    };

    /// <summary>
    /// The settings the axis is chosen with, one after another. FABOLUS_AXIS_FIT is "objective" or
    /// "objective,key=value,..." over the options of <see cref="PartingAxisOptions"/>, and several of
    /// those separated by semicolons are each run on the same lines. Unset, the settings the app uses.
    /// </summary>
    private static IEnumerable<(string Name, PartingAxisOptions Options)> OptionsFromEnvironment()
    {
        string asked = Environment.GetEnvironmentVariable("FABOLUS_AXIS_FIT") ?? "";
        foreach (string one in asked.Split(';').Select(part => part.Trim()).DefaultIfEmpty(""))
            yield return (one.Length == 0 ? "as the app chooses" : one, PartingAxisStudyOptions.Parse(PartingAxisOptions.Default, one));
    }

    [DiagnosticTheory]
    [InlineData("chin.3mf")]
    [InlineData("ear.3mf")]
    [InlineData("eye.3mf")]
    [InlineData("larynx_large.3mf")]
    [InlineData("larynx_small.3mf")]
    [InlineData("nose.3mf")]
    [InlineData("scalp.3mf")]
    [InlineData("test bolus standard.3mf")]
    public void WhyTheAxisMoves(string file)
    {
        var mould = SavedMoulds.Mould(SavedMoulds.Open(_engine, Asset(file)).Value).Value;
        var body = _sut.GetBodyMesh(mould).Value;

        var lines = new (string Name, PartingLine Line)[]
        {
            ("traced", _sut.GeneratePartingLineFromBody(body, Traced).Value),
            ("faired", _sut.GeneratePartingLineFromBody(body, Faired).Value),
        };

        foreach (var (name, options) in OptionsFromEnvironment())
            Report(file, name, options, lines);
    }

    private void Report(string file, string name, PartingAxisOptions options, (string Name, PartingLine Line)[] lines)
    {
        var fitted = lines.Select(l => PartingAxisFit.FittedNormal(l.Line.Loops[0])).ToArray();
        var chosen = lines.Select(l => PartingAxisFit.Choose(l.Line, options)).ToArray();

        _out.WriteLine($"=== {file}: {name}: {options}");
        _out.WriteLine(
            $"  the two best-fit normals are {Angle(fitted[0], fitted[1]):F2} deg apart, the two chosen axes {Angle(chosen[0].Axis, chosen[1].Axis):F2} deg; " +
            $"lean off square to world Z: traced normal {Lean(fitted[0]):F1}, traced axis {Lean(chosen[0].Axis):F1}, faired normal {Lean(fitted[1]):F1}, faired axis {Lean(chosen[1].Axis):F1} deg");
        _out.WriteLine(
            $"  SUMMARY | {name} | {Path.GetFileNameWithoutExtension(file)} | {Angle(fitted[0], fitted[1]):F2} | {chosen[0].TiltDeg:F2} | {chosen[1].TiltDeg:F2} | {Angle(chosen[0].Axis, chosen[1].Axis):F2} | " +
            $"{Lean(fitted[1]):F1} | {Lean(chosen[0].Axis):F1} | {Lean(chosen[1].Axis):F1} | " +
            $"{chosen[1].FootprintCrossings + chosen[1].FootprintOverlaps} | {chosen[1].BackwardDeg:F2} | {chosen[1].SteepLengthMm:F1} | {chosen[1].HeightRangeMm:F1} |");
        _out.WriteLine("  " + Header);

        for (int l = 0; l < lines.Length; l++)
        {
            var line = lines[l].Line;
            _out.WriteLine($"  {lines[l].Name,-7} at its normal        {Row(PartingAxisFit.Score(line, fitted[l], options.SteepDeg, options.SteepBandDeg))}");
            _out.WriteLine($"  {lines[l].Name,-7} at its chosen axis   {Row(chosen[l])}");
            _out.WriteLine($"  {lines[l].Name,-7} at the other's axis  {Row(PartingAxisFit.Score(line, chosen[1 - l].Axis, options.SteepDeg, options.SteepBandDeg))}");
        }

        if (Environment.GetEnvironmentVariable("FABOLUS_AXIS_RINGS") != "1") return;

        // How each thing chosen on varies with distance from the normal: the best and worst of each
        // in rings two degrees wide, on the line as it is looked at.
        for (int l = 0; l < lines.Length; l++)
        {
            var line = options.SmoothingMm > 0.0
                ? new PartingLine(lines[l].Line.Loops
                    .Select(loop => (IReadOnlyList<Vector3>)PartingLineFairing.FairFree(loop, options.SmoothingMm)).ToList())
                : lines[l].Line;
            var candidates = new List<PartingAxisScore> { PartingAxisFit.Score(line, fitted[l], options.SteepDeg, options.SteepBandDeg) };
            candidates.AddRange(PartingAxisFit.Cone(fitted[l], options.MaxTiltDeg, options.Directions)
                .Select(direction => PartingAxisFit.Score(line, direction, options.SteepDeg, options.SteepBandDeg)));

            _out.WriteLine($"  {lines[l].Name}: {candidates.Count} directions");
            for (double from = 0.0; from < options.MaxTiltDeg; from += 2.0)
            {
                var ring = candidates.Where(c => c.TiltDeg >= from && c.TiltDeg < from + 2.0).ToList();
                if (ring.Count == 0) continue;

                _out.WriteLine(
                    $"      {from,4:F0}-{from + 2.0,2:F0} deg: {ring.Count,3} directions; " +
                    $"crossings {ring.Min(c => c.FootprintCrossings + c.FootprintOverlaps)} to {ring.Max(c => c.FootprintCrossings + c.FootprintOverlaps)}; " +
                    $"backwards {ring.Min(c => c.BackwardDeg),6:F2} to {ring.Max(c => c.BackwardDeg),6:F2} deg in {ring.Min(c => c.BackSteps)} to {ring.Max(c => c.BackSteps)} steps; " +
                    $"steep {ring.Min(c => c.SteepLengthMm),6:F1} to {ring.Max(c => c.SteepLengthMm),6:F1} mm, near steep {ring.Min(c => c.NearSteepLengthMm),6:F1} to {ring.Max(c => c.NearSteepLengthMm),6:F1}; " +
                    $"lean {ring.Min(c => Lean(c.Axis)),4:F1} to {ring.Max(c => Lean(c.Axis)),4:F1} deg");
            }
        }
    }

    private const string Header =
        "                               off normal  crossings  overlaps  back steps  backwards deg  steep mm  steepest deg  height mm";

    private static string Row(PartingAxisScore s) =>
        $"{s.TiltDeg,9:F2}  {s.FootprintCrossings,9}  {s.FootprintOverlaps,8}  {s.BackSteps,10}  {s.BackwardDeg,13:F2}  {s.SteepLengthMm,8:F1}  {s.SteepestClimbDeg,12:F1}  {s.HeightRangeMm,9:F1}";

    /// <summary>How far a direction is from square to the mould's extrusion axis, world Z, in degrees.</summary>
    private static double Lean(Vector3 axis) =>
        Math.Asin(Math.Clamp(Math.Abs(axis.Normalize().Dot(Vector3.UnitZ)), 0.0, 1.0)) * 180.0 / Math.PI;

    private static double Angle(Vector3 a, Vector3 b) =>
        Math.Acos(Math.Clamp(Math.Abs(a.Normalize().Dot(b.Normalize())), 0.0, 1.0)) * 180.0 / Math.PI;

    private static string Asset(string name)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !Directory.Exists(Path.Combine(directory.FullName, "tests", "files", "3mf")))
            directory = directory.Parent;

        return Path.Combine(directory!.FullName, "tests", "files", "3mf", name);
    }
}

/// <summary>Sets one numeric option of <see cref="PartingAxisOptions"/> by name, for a scratch run of the study.</summary>
internal static class PartingAxisStudyOptions
{
    /// <summary>"objective", "key=value" or several of either separated by commas, laid over <paramref name="basis"/>.</summary>
    public static PartingAxisOptions Parse(PartingAxisOptions basis, string? text)
    {
        var options = basis;
        if (string.IsNullOrWhiteSpace(text)) return options;

        foreach (string part in text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (Enum.TryParse<PartingAxisObjective>(part, true, out var objective))
            {
                options = options with { Objective = objective };
                continue;
            }

            string[] pair = part.Split('=');
            if (pair.Length == 2) options = With(options, pair[0], pair[1]);
        }

        return options;
    }

    public static PartingAxisOptions With(PartingAxisOptions options, string name, string value)
    {
        var property = typeof(PartingAxisOptions).GetProperties()
            .FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase) && p.CanWrite);
        if (property is null) return options;

        // A record's "with" by name: copy, then set the one property on the copy.
        var copy = options with { };
        object? parsed = property.PropertyType == typeof(int)
            ? int.Parse(value, System.Globalization.CultureInfo.InvariantCulture)
            : property.PropertyType == typeof(double)
                ? double.Parse(value, System.Globalization.CultureInfo.InvariantCulture)
                : property.PropertyType.IsEnum ? Enum.Parse(property.PropertyType, value, true) : null;
        if (parsed is null) return options;

        property.SetValue(copy, parsed);
        return copy;
    }
}
