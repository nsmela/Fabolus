using System.Diagnostics;
using Fabolus.Core.Features.Orientation;
using Fabolus.Tests.Fixtures;
using Xunit;
using Xunit.Abstractions;

namespace Fabolus.Tests.Diagnostics;

/// <summary>
/// What the orientation suggestion offers for each scan in <c>tests/files</c>, beside the scan as
/// it was saved, and how long it took. For judging a change to the scoring or the ranking across
/// every body at once rather than on the one being looked at.
/// </summary>
[Collection("GeometryEngine collection")]
[Trait("Category", "Diagnostics")]
public class OrientationSuggestions
{
    private static readonly string[] Scans =
    [
        "eye_bolus.stl", "nose_bolus.stl", "chin_bolus.stl", "ear_bolus.stl", "ear_bolus_smoothed.stl",
        "flat_vulva.stl", "larynx small.stl", "larynx_bolus.stl", "scalp_bolus.stl", "test_smoothed_bolus.stl",
    ];

    private readonly GeometryEngineFixture _assets;
    private readonly ITestOutputHelper _log;

    public OrientationSuggestions(GeometryEngineFixture assets, ITestOutputHelper log)
    {
        _assets = assets;
        _log = log;
    }

    [DiagnosticFact]
    public void SuggestionsForEveryScan()
    {
        var feature = new SuggestOrientation(_assets.Engine);

        foreach (var scan in Scans)
        {
            var mesh = _assets.LoadStl(scan);

            var clock = Stopwatch.StartNew();
            var result = feature.Execute(mesh, OrientationSettings.Default);
            clock.Stop();

            if (result.IsFailure)
            {
                _log.WriteLine($"{scan}: failed, {result.Error.Description}");
                continue;
            }

            var suggestions = result.Value;
            _log.WriteLine(
                $"{scan}: {mesh.TriangleCount} triangles, {suggestions.DirectionsScored} directions, " +
                $"{clock.ElapsedMilliseconds} ms{(suggestions.IslandFree ? "" : ", NO island-free direction")}");
            _log.WriteLine("            up                     islands  red cm2  yellow cm2  overhang cm2  pockets  block cm3  height mm");
            _log.WriteLine(Row("as saved", suggestions.Current));

            for (var i = 0; i < suggestions.Candidates.Count; i++)
            {
                _log.WriteLine(Row($"choice {i + 1}", suggestions.Candidates[i]));
            }

            _log.WriteLine("");
        }
    }

    private static string Row(string label, OrientationCandidate candidate)
    {
        var s = candidate.Score;
        var up = $"({candidate.Up.X,5:0.00}, {candidate.Up.Y,5:0.00}, {candidate.Up.Z,5:0.00})";
        var islands = s.Islands == 0 ? "0" : $"{s.Islands} ({s.DeepestIsland:0.0} mm)";

        return $"  {label,-9} {up,-22} {islands,-8} {s.CriticalOverhangArea / 100,7:0.0}  {s.WarningOverhangArea / 100,10:0.0}  " +
               $"{s.OverhangSeverity / 100,12:0.0}  {s.AirPockets,7}  {s.BlockVolume / 1000,9:0.0}  {s.Height,9:0.0}" +
               (candidate.IsCurrent ? "  (as saved)" : "");
    }
}
