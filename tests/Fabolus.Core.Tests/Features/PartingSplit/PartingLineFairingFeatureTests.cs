using System.IO;
using Fabolus.Core.Features.MeshIO;
using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Core.Geometry.Metadata;
using Fabolus.Tests.Diagnostics;
using Fabolus.Tests.Fixtures;
using FluentAssertions;
using Xunit;

namespace Fabolus.Core.Tests.Features.PartingSplit;

/// <summary>
/// Fairing as the recipe carries it, on the saved bodies: that a recipe which does not ask for it
/// rebuilds the line it always did, that one which does gets a line still on the body and in the
/// middle of the wall but steering less across it, and that a line settled by hand is not touched.
/// </summary>
[Collection("GeometryEngine collection")]
public class PartingLineFairingFeatureTests
{
    private readonly IGeometryEngine _engine;
    private readonly GeometryEngineFixture _fixture;
    private readonly PartingMeshFeature _sut;

    public PartingLineFairingFeatureTests(GeometryEngineFixture fixture)
    {
        _fixture = fixture;
        _engine = fixture.Engine;
        _sut = new PartingMeshFeature(_engine);
    }

    private static PartingLineParameters Traced => new()
    {
        Source = PartingLineSource.ExtrusionBorder,
        PullDirection = Vector3.UnitY,
    };

    /// <summary>The fairing the view asks for.</summary>
    private static PartingLineParameters Faired =>
        Traced with { Fairing = PartingLineFairingOptions.Default with { BackwardStepMm = 1.0 } };

    private BodyMesh Body(string file) => _sut.GetBodyMesh(
        SavedMoulds.Mould(SavedMoulds.Open(_engine, _fixture.GetAssetPath("3mf/" + file)).Value).Value).Value;

    private PartingLine Line(BodyMesh body, PartingLineParameters recipe)
    {
        var line = _sut.GeneratePartingLineFromBody(body, recipe);
        line.IsSuccess.Should().BeTrue(line.IsFailure ? line.Error.Description : "");
        return line.Value;
    }

    // ---------------------------------------------------------------- recipes written before fairing

    [Fact]
    public void ARecipeThatDoesNotSayOtherwise_AsksForNoFairing()
    {
        PartingLineParameters.Default.Fairing.Should().BeNull();
        new PartingLineParameters().Fairing.Should().BeNull("a split saved before fairing existed carries no word of it");
    }

    [Fact]
    public void WithNoFairingAsked_TheLineIsTheTraceItself()
    {
        var body = Body("test bolus standard.3mf");

        var recipe = Line(body, Traced);
        var trace = _sut.GeneratePartingLineFromThickness(body, Traced.ThicknessOptions).Value;

        recipe.Loops.Should().HaveCount(trace.Loops.Count);
        for (int l = 0; l < trace.Loops.Count; l++)
            recipe.Loops[l].Should().Equal(trace.Loops[l], "nothing is done to a line no fairing was asked for");
    }

    // ---------------------------------------------------------------- what fairing gives

    [Theory]
    [InlineData("chin.3mf")]
    [InlineData("ear.3mf")]
    [InlineData("larynx_small.3mf")]
    [InlineData("test bolus standard.3mf")]
    public void AFairedLine_LiesOnTheBody(string file)
    {
        var body = Body(file);
        var index = _engine.Spatial.IndexFor(body.Mesh).Value;

        var line = Line(body, Faired);

        double furthest = line.Loops.SelectMany(loop => loop).Max(p => index.ClosestPoint(p).Value.Distance);
        furthest.Should().BeLessThan(PartingMeshFeature.EditedLineToleranceMm / 10.0,
            "with nothing allowed off the surface every point is put on a facet, and the editor holds a line to the body");
    }

    [Theory]
    [InlineData("chin.3mf")]
    [InlineData("ear.3mf")]
    [InlineData("larynx_large.3mf")]
    [InlineData("test bolus standard.3mf")]
    public void AFairedLine_SteersLessAcrossTheWall_ThanTheTraceItCameFrom(string file)
    {
        var body = Body(file);
        var index = _engine.Spatial.IndexFor(body.Mesh).Value;

        var traced = Line(body, Traced);
        var faired = Line(body, Faired);

        faired.Loops.Should().HaveCount(traced.Loops.Count);
        for (int l = 0; l < traced.Loops.Count; l++)
        {
            faired.Loops[l].Should().HaveCount(traced.Loops[l].Count, "fairing moves points; it does not add or drop any");

            double before = SteerRmsDeg(traced.Loops[l], index);
            double after = SteerRmsDeg(faired.Loops[l], index);
            after.Should().BeLessThan(before * 0.8, $"loop {l} steered {before:F1} degrees RMS as traced");
        }
    }

    [Theory]
    [InlineData("chin.3mf")]
    [InlineData("ear.3mf")]
    [InlineData("test bolus standard.3mf")]
    public void AFairedLine_StaysByTheTrace(string file)
    {
        var body = Body(file);

        var traced = Line(body, Traced);
        var faired = Line(body, Traced with { Fairing = PartingLineFairingOptions.Default });
        var asked = Line(body, Faired);

        for (int l = 0; l < traced.Loops.Count; l++)
        {
            // Sample by sample, for the fairing alone.
            var moved = traced.Loops[l].Zip(faired.Loops[l], (a, b) => a.DistanceTo(b)).ToArray();
            moved.Average().Should().BeLessThan(0.25, "the wobble taken out is a few tenths of a millimetre");
            moved.Max().Should().BeLessThan(2.0, "and nowhere is the line somewhere else on the rim");

            // The view's line also has its short steps backwards closed, and that moves a sample along
            // the line: further from where that sample was traced, no further from the trace. So this
            // one is measured to the traced line and not to the sample of the same number.
            var off = asked.Loops[l].Select(p => DistanceToLoop(p, traced.Loops[l])).ToArray();
            off.Average().Should().BeLessThan(0.25, "the view's line is the faired one but for the steps it closes");
            off.Max().Should().BeLessThan(2.0, "and it is nowhere somewhere else on the rim either");
        }
    }

    private static double DistanceToLoop(Vector3 point, IReadOnlyList<Vector3> loop)
    {
        double least = double.MaxValue;
        for (int i = 0; i < loop.Count; i++)
        {
            var from = loop[i];
            var along = loop[(i + 1) % loop.Count] - from;
            double length = along.LengthSquared;
            double share = length < 1e-18 ? 0.0 : Math.Clamp((point - from).Dot(along) / length, 0.0, 1.0);
            least = Math.Min(least, point.DistanceTo(from + (along * share)));
        }

        return least;
    }

    [Theory]
    [InlineData("ear.3mf")]
    [InlineData("test bolus standard.3mf")]
    public void AFairedLine_KeepsToTheMiddleHalfOfTheWall(string file)
    {
        var body = Body(file);
        var mesh = body.Mesh;

        double wall = WallThickness.Measure(_engine, mesh, WallThicknessOptions.Default).Value.Statistics.Median;
        var creases = RidgeDetection.FindRidgeContours(mesh, RidgeDetectionOptions.Default).Where(c => c.IsClosed).ToList();
        var rim = PartingStrategy.Rims(creases, wall).First(r => r.Kind == PartingRimKind.Wall);
        var band = new PartingBand(creases[rim.ContourIndices[0]], creases[rim.ContourIndices[1]]);

        var faired = Line(body, Faired);

        // Against the creases as detected, which step by a mesh edge where the bound is drawn against
        // the same creases with that taken out: hence a little over the quarter either side.
        foreach (var p in faired.Loops[0])
        {
            var a = PartingBand.Closest(p, band.First).Point;
            var b = PartingBand.Closest(p, band.Second).Point;
            var chord = b - a;
            double at = (p - a).Dot(chord) / chord.LengthSquared;
            Math.Abs(at - 0.5).Should().BeLessThan(0.33);
        }
    }

    /// <summary>
    /// On every loop of every saved body, and for the line that floats as well as the one on the
    /// facets. A fair curve shortens a spike by sliding points along the rim, and a point that has slid
    /// is beside a different stretch of wall from the one it was traced in: on larynx_large's small
    /// rim four points ended a quarter to nine tenths of a millimetre outside a wall that necks there,
    /// while well inside the bound of the wider wall they had come from.
    /// </summary>
    [Theory]
    [InlineData("chin.3mf")]
    [InlineData("ear.3mf")]
    [InlineData("eye.3mf")]
    [InlineData("larynx_large.3mf")]
    [InlineData("larynx_small.3mf")]
    [InlineData("nose.3mf")]
    [InlineData("scalp.3mf")]
    [InlineData("test bolus standard.3mf")]
    public void NoPointOfAFairedLine_IsOutsideTheWallItRunsIn(string file)
    {
        var body = Body(file);
        var mesh = body.Mesh;

        double wall = WallThickness.Measure(_engine, mesh, WallThicknessOptions.Default).Value.Statistics.Median;
        var creases = RidgeDetection.FindRidgeContours(mesh, RidgeDetectionOptions.Default).Where(c => c.IsClosed).ToList();
        var bands = PartingStrategy.Rims(creases, wall)
            .Where(r => r.Kind == PartingRimKind.Wall)
            .Select(r => new PartingBand(creases[r.ContourIndices[0]], creases[r.ContourIndices[1]]))
            .ToList();

        var outside = new List<string>();
        foreach (var recipe in new[] { Faired, Floating(0.5) })
        {
            var faired = Line(body, recipe);
            faired.Loops.Should().HaveCount(bands.Count, "every wall rim carries a loop of the line");

            for (int l = 0; l < faired.Loops.Count; l++)
            {
                var loop = faired.Loops[l];
                var band = bands.MinBy(b => loop.Average(p => Math.Min(
                    PartingBand.Closest(p, b.First).Distance, PartingBand.Closest(p, b.Second).Distance)))!;

                // The wall beside a point is the chord between the nearest points of its two creases,
                // and the point is outside it when it lies beyond either end of that chord.
                for (int i = 0; i < loop.Count; i++)
                {
                    var a = PartingBand.Closest(loop[i], band.First).Point;
                    var b = PartingBand.Closest(loop[i], band.Second).Point;
                    var chord = b - a;
                    double width = chord.Length;
                    if (width < 1e-9) continue;

                    double along = (loop[i] - a).Dot(chord) / width;
                    double beyond = Math.Max(-along, along - width);
                    if (beyond > OutsideTheWallMm)
                        outside.Add(
                            $"loop {l} point {i}, allowed {recipe.Fairing!.SurfaceToleranceMm:F1} mm off the surface: " +
                            $"{beyond:F3} mm outside a wall {width:F2} mm wide");
                }
            }
        }

        outside.Should().BeEmpty("every point of the line is held inside the wall beside it, wherever along the rim it ends");
    }

    /// <summary>
    /// Past either crease by more than this, in mm, is outside the wall. A point held at a crease is put
    /// on the body's facets after it is put on the crease, and the two differ by less than this.
    /// </summary>
    private const double OutsideTheWallMm = 0.01;

    [Theory]
    [InlineData("chin.3mf")]
    [InlineData("ear.3mf")]
    [InlineData("eye.3mf")]
    [InlineData("larynx_large.3mf")]
    [InlineData("larynx_small.3mf")]
    [InlineData("nose.3mf")]
    [InlineData("scalp.3mf")]
    [InlineData("test bolus standard.3mf")]
    public void NoStepOfAFairedLine_IsShorterThanHalfItsSpacing(string file)
    {
        // Where the rim turns a corner of the body the fair curve's points gather: three of them in
        // 1.2 mm on the small larynx, on a loop spaced at 1.5, and the loft's cutter folded through
        // itself on those edges and nowhere else.
        var faired = Line(Body(file), Faired);

        for (int l = 0; l < faired.Loops.Count; l++)
        {
            var loop = faired.Loops[l];
            var steps = Enumerable.Range(0, loop.Count).Select(i => loop[i].DistanceTo(loop[(i + 1) % loop.Count])).ToArray();
            steps.Min().Should().BeGreaterThan(0.5 * steps.Average(), $"loop {l} is spaced at {steps.Average():F2} mm");
        }
    }

    // ---------------------------------------------------------------- a line allowed off the facets

    private static PartingLineParameters Floating(double mm) =>
        Traced with { Fairing = PartingLineFairingOptions.Default with { SurfaceToleranceMm = mm, BackwardStepMm = 1.0 } };

    [Theory]
    [InlineData("chin.3mf")]
    [InlineData("ear.3mf")]
    [InlineData("larynx_small.3mf")]
    [InlineData("test bolus standard.3mf")]
    public void ALineAllowedToFloat_IsNeverInsideTheBody_NorFurtherOutThanItWasAllowed(string file)
    {
        const double allowed = 0.5;

        var body = Body(file);
        var index = _engine.Spatial.IndexFor(body.Mesh).Value;

        var line = Line(body, Floating(allowed));

        double furthest = 0.0;
        foreach (var p in line.Loops.SelectMany(loop => loop))
        {
            var closest = index.ClosestPoint(p).Value;
            Vector3 on = closest.Point;
            Vector3 facing = closest.Normal;

            closest.Distance.Should().BeLessThan(allowed + 1e-6);
            if (closest.Distance > 1e-6)
                (p - on).Dot(facing).Should().BeGreaterThan(0.0, "the line floats outside the facets, where it can be seen");

            furthest = Math.Max(furthest, closest.Distance);
        }

        furthest.Should().BeGreaterThan(0.05, "and somewhere it does float: that is what the allowance is for");
    }

    [Theory]
    [InlineData("chin.3mf")]
    [InlineData("ear.3mf")]
    [InlineData("test bolus standard.3mf")]
    public void ALineAllowedToFloat_TurnsLessThanOneHeldOnTheFacets(string file)
    {
        var body = Body(file);

        var onFacets = Line(body, Faired);
        var floating = Line(body, Floating(0.5));

        double held = TurnRmsDeg(onFacets.Loops[0]);
        double free = TurnRmsDeg(floating.Loops[0]);
        free.Should().BeLessThan(held * 0.9, $"on the facets the line turns {held:F1} degrees RMS, most of it riding them");
    }

    [Fact]
    public void AFloatingLine_IsPutOnTheBodyAsItIsTakenIntoTheEditor()
    {
        var body = Body("chin.3mf");
        var index = _engine.Spatial.IndexFor(body.Mesh).Value;
        var floating = Line(body, Floating(0.5));

        var edit = _sut.BeginPartingLineEdit(body, floating);
        edit.IsSuccess.Should().BeTrue(edit.IsFailure ? edit.Error.Description : "");

        var seeded = edit.Value.ToPartingLine();
        seeded.Loops.SelectMany(loop => loop).Max(p => index.ClosestPoint(p).Value.Distance)
            .Should().BeLessThan(PartingMeshFeature.EditedLineToleranceMm, "an edited line is held to the body");

        var kept = _sut.GeneratePartingLineFromBody(body, Floating(0.5) with { Edited = EditedPartingLine.From(seeded) });
        kept.IsSuccess.Should().BeTrue(kept.IsFailure ? kept.Error.Description : "");
    }

    [Fact]
    public void FairingGivesTheSameLineEveryTime()
    {
        var body = Body("chin.3mf");

        var once = Line(body, Faired);
        var twice = Line(body, Faired);

        for (int l = 0; l < once.Loops.Count; l++)
            twice.Loops[l].Should().Equal(once.Loops[l]);
    }

    // ---------------------------------------------------------------- a line settled by hand

    [Fact]
    public void ALineSettledByHand_IsUsedAsItWasLeft_WhateverFairingIsAsked()
    {
        var body = Body("chin.3mf");
        var byHand = Line(body, Traced);

        var rebuilt = Line(body, Faired with { Edited = EditedPartingLine.From(byHand) });
        var automatic = Line(body, Faired);

        for (int l = 0; l < byHand.Loops.Count; l++)
            rebuilt.Loops[l].Should().Equal(byHand.Loops[l], "an approved line is rebuilt point for point");

        automatic.Loops[0].Should().NotEqual(byHand.Loops[0], "the same recipe without the edit does fair the trace");
    }

    [Fact]
    public void AFairedLine_CanBeTakenIntoTheEditor_AndComesBackAsALineTheRecipeAccepts()
    {
        var body = Body("chin.3mf");
        var faired = Line(body, Faired);

        var edit = _sut.BeginPartingLineEdit(body, faired);
        edit.IsSuccess.Should().BeTrue(edit.IsFailure ? edit.Error.Description : "");

        var kept = Line(body, Faired with { Edited = EditedPartingLine.From(edit.Value.ToPartingLine()) });
        kept.Loops.Should().HaveCount(faired.Loops.Count);
    }

    // ---------------------------------------------------------------- the save file

    [Fact]
    public void FairingSurvivesASaveFile()
    {
        var asked = PartingLineFairingOptions.Default with { LengthMm = 3.5, WallShare = 0.75, SurfaceToleranceMm = 0.25 };
        var command = new SplitCommand(Faired with { Fairing = asked }, PartingMeshParameters.Default, PartingSide.Positive);
        var plain = new SplitCommand(Traced, PartingMeshParameters.Default, PartingSide.Positive);

        Restored(command).LineParameters.Fairing.Should().Be(asked);
        Restored(plain).LineParameters.Fairing.Should().BeNull();
    }

    private SplitCommand Restored(SplitCommand command)
    {
        var mesh = _engine.Generators.GenerateSphere(Vector3.Zero, 10.0, 32).Value;
        var record = MeshRecord.ForImport("sphere").WithBaseMesh(mesh) with { Commands = [command] };

        var folder = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(folder);
        try
        {
            var path = Path.Combine(folder, "roundtrip.3mf");
            new ExportMesh(_engine).Execute(mesh, record, path).IsSuccess.Should().BeTrue();

            var opened = new ImportMesh(_engine).Execute(Workspace.CreateEmpty(), path);
            opened.IsSuccess.Should().BeTrue(opened.IsFailure ? opened.Error.Description : "");

            return opened.Value.GetActiveRecord().Value.Commands.OfType<SplitCommand>().Single();
        }
        finally
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
    }

    // ---------------------------------------------------------------- the measure

    /// <summary>How much the line turns between samples 2 mm apart, RMS in degrees, in space.</summary>
    private static double TurnRmsDeg(IReadOnlyList<Vector3> loop)
    {
        var even = Evenly(loop, 2.0);
        int count = even.Length;

        double total = 0.0;
        for (int i = 0; i < count; i++)
        {
            var a = even[i] - even[(i - 1 + count) % count];
            var b = even[(i + 1) % count] - even[i];
            double cosine = Math.Clamp(a.Dot(b) / Math.Max(a.Length * b.Length, 1e-12), -1.0, 1.0);
            double degrees = Math.Acos(cosine) * 180.0 / Math.PI;
            total += degrees * degrees;
        }

        return Math.Sqrt(total / count);
    }

    private static Vector3[] Evenly(IReadOnlyList<Vector3> loop, double spacing)
    {
        int n = loop.Count;
        var cumulative = new double[n + 1];
        for (int i = 0; i < n; i++) cumulative[i + 1] = cumulative[i] + loop[i].DistanceTo(loop[(i + 1) % n]);

        int count = Math.Max((int)Math.Round(cumulative[n] / spacing), 8);
        var even = new Vector3[count];
        int segment = 0;
        for (int k = 0; k < count; k++)
        {
            double target = cumulative[n] * k / count;
            while (segment < n - 1 && cumulative[segment + 1] < target) segment++;
            double span = cumulative[segment + 1] - cumulative[segment];
            double t = span > 1e-9 ? (target - cumulative[segment]) / span : 0.0;
            even[k] = loop[segment].LerpTo(loop[(segment + 1) % n], t);
        }

        return even;
    }

    /// <summary>
    /// How much the line turns from side to side within the surface, RMS in degrees between samples
    /// 2 mm apart. The surface's facing is taken over a few millimetres of the line, so riding over
    /// one tilted facet is not counted as steering.
    /// </summary>
    private static double SteerRmsDeg(IReadOnlyList<Vector3> loop, global::GeometryEngine.Core.Geometry.ISpatialIndex index)
    {
        var even = Evenly(loop, 2.0);
        int count = even.Length;

        var facing = even.Select(p => (Vector3)index.ClosestPoint(p).Value.Normal).ToArray();
        var smooth = new Vector3[count];
        for (int i = 0; i < count; i++)
        {
            var sum = Vector3.Zero;
            for (int d = -4; d <= 4; d++)
                sum += facing[((i + d) % count + count) % count] * Math.Exp(-0.5 * d * d / 4.0);
            smooth[i] = sum.Normalize();
        }

        double total = 0.0;
        for (int i = 0; i < count; i++)
        {
            var a = even[i] - even[(i - 1 + count) % count];
            var b = even[(i + 1) % count] - even[i];
            a -= smooth[i] * a.Dot(smooth[i]);
            b -= smooth[i] * b.Dot(smooth[i]);

            double cosine = Math.Clamp(a.Dot(b) / Math.Max(a.Length * b.Length, 1e-12), -1.0, 1.0);
            double degrees = Math.Acos(cosine) * 180.0 / Math.PI;
            total += degrees * degrees;
        }

        return Math.Sqrt(total / count);
    }
}
