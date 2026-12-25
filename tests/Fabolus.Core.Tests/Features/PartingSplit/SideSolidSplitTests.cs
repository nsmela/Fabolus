using System.Collections.Immutable;
using Fabolus.Core.Features.Moulds;
using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Core.Geometry.Metadata;
using Fabolus.Tests.Diagnostics;
using Fabolus.Tests.Fixtures;
using FluentAssertions;
using Xunit;

namespace Fabolus.Core.Tests.Features.PartingSplit;

/// <summary>
/// <see cref="PartingSplitMethod.SideSolid"/>: the mould split by the two sides of a closed solid, with
/// no sheet stripped from it and nothing thickened. What it returns on a shape whose answer is known,
/// what it refuses, and that it parts larynx_large under the check the thickened bisector fails.
/// </summary>
[Collection("GeometryEngine collection")]
public class SideSolidSplitTests
{
    private const double BodyRadius = 10.0;

    private readonly IGeometryEngine _engine;
    private readonly GeometryEngineFixture _fixture;
    private readonly PartingMeshFeature _sut;

    public SideSolidSplitTests(GeometryEngineFixture fixture)
    {
        _fixture = fixture;
        _engine = fixture.Engine;
        _sut = new PartingMeshFeature(_engine);
    }

    private static PartingMeshParameters Recipe => PartingMeshParameters.Default with
    {
        AxisSource = PartingMeshAxisSource.PartingLine,
        Sweep = PartingMeshSweep.SkinBisector,
        SplitMethod = PartingSplitMethod.SideSolid,
        Verification = PartingSplitVerification.Checked,
    };

    [Fact]
    public void ASphereMould_PartedAtTheEquator_ComesBackAsTwoHalvesThatAreTheWholeMould()
    {
        var (mould, _) = SphereMould();

        var split = _sut.SplitBySideSolid(mould, Equator(BodyRadius), Recipe);

        split.IsSuccess.Should().BeTrue(split.IsFailure ? split.Error.Description : "");
        split.Value.Report.WasChecked.Should().BeTrue();
        split.Value.Report.Warnings.Should().BeEmpty("a level cut across a convex mould parts along its own normal");

        foreach (var half in new[] { split.Value.Positive, split.Value.Negative })
        {
            var topology = _engine.Evaluators.ValidateTopology(half).Value;
            topology.IsWatertight.Should().BeTrue();
            topology.IsManifold.Should().BeTrue();
        }

        // No kerf: the halves share the parting surface, so between them they are all of the mould.
        double whole = Volume(mould.Mesh);
        (Volume(split.Value.Positive) + Volume(split.Value.Negative)).Should().BeApproximately(whole, 1e-6 * whole);
        (Volume(split.Value.Negative) / whole).Should().BeInRange(0.3, 0.5, "the equator halves the mould, near enough");
    }

    [Fact]
    public void TheSolidStandsWhereTheCutterDoes_SoOneThatCrossesItselfIsRefused()
    {
        var (mould, body) = SphereMould();
        var overlapping = Joined(Box(-30, -30, 0.0), Box(-25, -5.0, 30));

        var split = _sut.SplitBySideSolid(mould, overlapping, body, Resolved);

        split.IsFailure.Should().BeTrue();
        split.Error.Code.Should().Be("Split.CutterCrossesItself");
    }

    [Fact]
    public void ASolidThatIsNotClosed_IsRefused()
    {
        var (mould, body) = SphereMould();
        var box = Box(-30, -30, 0.0);
        var open = _engine.CreateMesh(box.Vertices, box.Triangles.RemoveRange(0, 3), box.Metadata).Value;

        var split = _sut.SplitBySideSolid(mould, open, body, Resolved);

        split.IsFailure.Should().BeTrue();
        split.Error.Code.Should().Be("Split.CutterNotSolid");
    }

    [Fact]
    public void ASolidThatMissesTheMould_LeavesItInOnePiece()
    {
        var (mould, body) = SphereMould();

        var split = _sut.SplitBySideSolid(mould, Box(-30, 40, 60), body, Resolved);

        split.IsFailure.Should().BeTrue();
        split.Error.Should().Be(MeshErrors.SplitProducedSinglePiece);
    }

    [Fact]
    public void ASolidThatSlicesClearOfTheCavity_IsRefusedByTheSameCountOfPieces()
    {
        // What the pieces are asked is what a thickened cutter's are asked. A slice off the floor that
        // never reaches the cavity leaves the cavity's wall a shell on its own: three pieces, not two.
        var (mould, body) = SphereMould();
        double floor = mould.Mesh.Vertices.Min(v => v.Y);

        var split = _sut.SplitBySideSolid(mould, Box(-30, floor - 10.0, floor + 2.0), body, Resolved);

        split.IsFailure.Should().BeTrue();
        split.Error.Code.Should().Be("Split.ExtraPieces");
    }

    [Fact]
    public void ASweepWhoseSurfaceBoundsNoSolid_IsRefused()
    {
        var (mould, _) = SphereMould();

        var split = _sut.SplitBySideSolid(mould, Equator(BodyRadius), Recipe with { Sweep = PartingMeshSweep.MouldLoft });

        split.IsFailure.Should().BeTrue();
        split.Error.Code.Should().Be("Split.NoSideSolid");
    }

    [Fact]
    public void LarynxLarge_IsPartedUnderTheCheck()
    {
        // The thickened bisector is refused here ("the parting mesh folds through itself"): the faults
        // are made by stripping the level set to a sheet and thickening it, and this does neither.
        var mould = SavedMoulds.Mould(SavedMoulds.Open(_engine, _fixture.GetAssetPath("3mf/larynx_large.3mf")).Value).Value;
        var line = new PartingLineParameters { Source = PartingLineSource.ExtrusionBorder, PullDirection = Vector3.UnitY };

        var cut = _sut.CutMouldReporting(mould, line, Recipe);

        cut.IsSuccess.Should().BeTrue(cut.IsFailure ? cut.Error.Description : "");
        cut.Value.Report.WasChecked.Should().BeTrue();

        double whole = Volume(mould.Mesh);
        var shares = _engine.Evaluators.SeparateComponents(cut.Value.Mesh).Value
            .Select(piece => Volume(piece) / whole).OrderByDescending(share => share).ToList();
        shares.Should().HaveCount(2);
        shares[1].Should().BeGreaterThan(0.2, "measured at 57/43");
        (shares[0] + shares[1]).Should().BeApproximately(1.0, 1e-5, "nothing is removed");
    }

    // ---------------------------------------------------------------- fixtures

    private static PartingMeshParameters Resolved => Recipe with { Axis = Vector3.UnitY };

    private (MouldMesh Mould, BodyMesh Body) SphereMould()
    {
        var sphere = _engine.Generators.GenerateSphere(Vector3.Zero, BodyRadius, 32).Value;
        var (workspace, id) = GeometryEngineFixture.AddBody(Workspace.CreateEmpty(), sphere);

        var moulded = new GenerateMould(_engine).Execute(workspace, id,
            new ConvexMouldDefinition(OffsetXY: 3.0, OffsetBottom: 3.0, OffsetTop: 3.0) { TargetMeshId = id });
        moulded.IsSuccess.Should().BeTrue(moulded.IsFailure ? moulded.Error.Description : "");

        var mould = MouldMesh.Create(moulded.Value.GetMesh(id).Value, moulded.Value.GetRecord(id).Value).Value;
        return (mould, BodyMesh.Create(_engine, mould).Value);
    }

    /// <summary>A box across everything in X and Z, between two heights.</summary>
    private IMesh Box(double x, double fromY, double toY) =>
        _engine.Generators.GenerateBox(new Vector3(x, fromY, -30), new Vector3(30, toY, 30)).Value;

    private IMesh Joined(IMesh a, IMesh b) =>
        _engine.CreateMesh(
            a.Vertices.AddRange(b.Vertices),
            a.Triangles.AddRange(b.Triangles.Select(corner => corner + a.VertexCount)),
            MeshMetadata.Named("joined")).Value;

    private static PartingLine Equator(double radius) =>
        new([Enumerable.Range(0, 120).Select(i =>
        {
            double a = 2 * Math.PI * i / 120;
            return new Vector3(radius * Math.Cos(a), 0.0, radius * Math.Sin(a));
        })]);

    private static double Volume(IMesh mesh)
    {
        var vs = mesh.Vertices;
        var ts = mesh.Triangles;
        double total = 0;
        for (int i = 0; i + 2 < ts.Length; i += 3) total += vs[ts[i]].Dot(vs[ts[i + 1]].Cross(vs[ts[i + 2]])) / 6.0;
        return Math.Abs(total);
    }
}
