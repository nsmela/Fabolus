using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using Fabolus.Core.Features.Moulds;
using Fabolus.Core.Geometry;
using Fabolus.Core.Geometry.Metadata;
using Fabolus.Tests.Diagnostics;

namespace Fabolus.Core.Tests.Diagnostics;

/// <summary>
/// Where a fixture's saved mould and a replay of its own history part company.
///
/// <para>
/// A fixture holds a mesh as it was imported, the history that turns it into a mould (smooth, turn,
/// mould) and the mould that history made on the day the fixture was saved. Replayed today the same
/// history builds a mould that is close to the saved one and is not it, which matters because the
/// scorecard at any wall but the saved one works on a replayed mould. This says which step the two
/// part at, and no more than that:
/// </para>
///
/// <list type="bullet">
/// <item>The body: the history replayed as far as the mould step, laid against the saved mould. If
/// smoothing and turning still give the body the saved mould was built round, the body lies on the
/// saved mould's cavity.</item>
/// <item>The mould step: the outer shell that step builds round that body today, before the body and
/// the channels are taken out of it, laid against the saved mould. If the body is the same and the
/// step still builds what it built then, the shell lies on the saved mould's outer walls. If the
/// body is not the same the shell is off them whatever the step does, and nothing is said of it.</item>
/// </list>
///
/// <para>
/// Each is laid against the replayed mould as well, which is the control: a body does not lie on its
/// mould where a channel opens into the cavity, nor a shell where a channel leaves it, and those
/// places are the same in both moulds. Writes <c>replay-against-saved.md</c> into
/// <c>FABOLUS_SCORECARD_DIR</c>. No fixture is touched.
/// </para>
/// </summary>
public partial class PartingScorecard
{
    /// <summary>Further apart than this at the ninetieth percentile and two surfaces are not the same surface.</summary>
    private const double ReplayApartMm = 0.05;

    /// <summary>The spacing of the points a shell is asked at: its triangles are few and long, so its corners alone say little.</summary>
    private const double ReplayShellSpacingMm = 2.0;

    private static readonly string[] ReplayFixtures =
    [
        "chin.3mf", "ear.3mf", "eye.3mf", "larynx_large.3mf", "larynx_small.3mf", "nose.3mf", "scalp.3mf", "test bolus standard.3mf",
    ];

    [DiagnosticFact]
    public void ReplayAgainstSaved()
    {
        string? directory = Environment.GetEnvironmentVariable("FABOLUS_SCORECARD_DIR");
        static string F(double value) => value.ToString("0.###", CultureInfo.InvariantCulture);
        static string Spread((double Median, double P90, double P99, double Max) of) =>
            $"{F(of.Median)} / {F(of.P90)} / {F(of.P99)} / {F(of.Max)}";

        var text = new StringBuilder();
        text.AppendLine("# A fixture's saved mould against a replay of its own history");
        text.AppendLine();
        text.AppendLine("Each fixture's history (smooth, turn, mould) replayed unchanged, and the two things it passes through laid");
        text.AppendLine("against the mould the fixture was saved with. Distances are in millimetres: median / 90th percentile /");
        text.AppendLine("99th percentile / greatest. The control is the same thing laid against the replayed mould, where only the");
        text.AppendLine("mouths of the channels keep it off. A step is named when its ninetieth percentile against the saved mould is");
        text.AppendLine($"over {F(ReplayApartMm)} mm and over twice the control's. The shell is built round the body, so where the body is");
        text.AppendLine("named the shell is off the saved walls as a matter of course and the mould step cannot be told from it.");
        text.AppendLine();
        text.AppendLine("| body | history | the replayed body off the saved mould's cavity | control: off the replayed mould's | the shell the mould step builds, off the saved mould's outer walls | control: off the replayed mould's | shell beyond the saved mould (+) or inside it (-), median mm | share of the shell over 0.05 mm off the saved mould | the two part at |");
        text.AppendLine("|---|---|---|---|---|---|---|---|---|");

        foreach (string file in ReplayFixtures)
        {
            string id = Path.GetFileNameWithoutExtension(file).Replace(' ', '_');
            var (saved, record) = Open(Asset(file));
            var definition = record.MouldDefinition()
                ?? throw new InvalidOperationException($"{id} has no mould definition in its history");
            if (record.BaseMesh is null) throw new InvalidOperationException($"{id} holds no base mesh to replay its history on");

            var body = saved.RecoverBody(_engine).Value;
            var replayed = CommandReplay.Apply(_engine, record.BaseMesh, record.Commands).Value;
            var shell = definition.Generate(_engine, body).Value;

            var savedIndex = _engine.Spatial.IndexFor(saved.Mesh).Value;
            var replayedIndex = _engine.Spatial.IndexFor(replayed).Value;

            var onBody = ReplayProbes(body, double.PositiveInfinity);
            var onShell = ReplayProbes(shell, ReplayShellSpacingMm);

            var bodyOffSaved = savedIndex.SignedDistances(onBody).Select(Math.Abs).ToArray();
            var bodyOffReplayed = replayedIndex.SignedDistances(onBody).Select(Math.Abs).ToArray();
            var shellSigned = savedIndex.SignedDistances(onShell).ToArray();
            var shellOffSaved = shellSigned.Select(Math.Abs).ToArray();
            var shellOffReplayed = replayedIndex.SignedDistances(onShell).Select(Math.Abs).ToArray();

            var bodySaved = ReplaySpread(bodyOffSaved);
            var bodyControl = ReplaySpread(bodyOffReplayed);
            var shellSaved = ReplaySpread(shellOffSaved);
            var shellControl = ReplaySpread(shellOffReplayed);
            double signedMedian = shellSigned.OrderBy(d => d).ElementAt(shellSigned.Length / 2);
            double shareOff = 100.0 * shellOffSaved.Count(d => d > ReplayApartMm) / shellOffSaved.Length;

            bool bodyMoved = bodySaved.P90 > ReplayApartMm && bodySaved.P90 > 2.0 * bodyControl.P90;
            bool shellMoved = shellSaved.P90 > ReplayApartMm && shellSaved.P90 > 2.0 * shellControl.P90;
            // A shell is built round the body, so once the body has moved the shell says nothing of
            // the mould step: it would be off the saved walls whether or not that step had changed.
            string at = (bodyMoved, shellMoved) switch
            {
                (true, _) => "the body (smooth or turn); the mould step cannot be told from it",
                (false, true) => "the mould step",
                _ => "neither",
            };

            string history = string.Join(", ", record.Commands.Select(c => c.GetType().Name));
            string row =
                $"| {id} | {history} | {Spread(bodySaved)} | {Spread(bodyControl)} | {Spread(shellSaved)} | {Spread(shellControl)} | " +
                $"{F(signedMedian)} | {F(Math.Round(shareOff, 1))}% | {at} |";
            text.AppendLine(row);
            _out.WriteLine(row);
        }

        if (string.IsNullOrWhiteSpace(directory))
        {
            _out.WriteLine("Set FABOLUS_SCORECARD_DIR to have this written as replay-against-saved.md.");
            return;
        }

        Directory.CreateDirectory(directory);
        File.WriteAllText(Path.Combine(directory, "replay-against-saved.md"), text.ToString());
    }

    /// <summary>
    /// Points on a mesh to ask distances at: every corner, and points spread over every face no
    /// further apart than <paramref name="spacing"/> (the middle alone when that is infinite).
    /// </summary>
    private static ImmutableArray<Vector3> ReplayProbes(IMesh mesh, double spacing)
    {
        var probes = ImmutableArray.CreateBuilder<Vector3>();
        probes.AddRange(mesh.Vertices);
        for (int t = 0; t + 2 < mesh.Triangles.Length; t += 3)
        {
            Vector3 a = mesh.Vertices[mesh.Triangles[t]], b = mesh.Vertices[mesh.Triangles[t + 1]], c = mesh.Vertices[mesh.Triangles[t + 2]];
            double longest = Math.Max((b - a).Length, Math.Max((c - b).Length, (a - c).Length));
            int n = double.IsFinite(spacing) ? Math.Clamp((int)Math.Ceiling(longest / spacing), 1, 64) : 1;

            // The middles of the n squared small triangles the face divides into.
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n - i; j++)
                {
                    probes.Add(a + ((b - a) * ((i + (1.0 / 3.0)) / n)) + ((c - a) * ((j + (1.0 / 3.0)) / n)));
                    if (j < n - i - 1) probes.Add(a + ((b - a) * ((i + (2.0 / 3.0)) / n)) + ((c - a) * ((j + (2.0 / 3.0)) / n)));
                }
            }
        }

        return probes.ToImmutable();
    }

    private static (double Median, double P90, double P99, double Max) ReplaySpread(double[] distances)
    {
        var sorted = distances.OrderBy(d => d).ToArray();
        double At(double share) => sorted[(int)(share * (sorted.Length - 1))];
        return (At(0.5), At(0.9), At(0.99), sorted[^1]);
    }
}
