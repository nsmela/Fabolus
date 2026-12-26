using CommunityToolkit.Mvvm.Messaging;
using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Wpf.Common;
using Fabolus.Wpf.Features.PartingSplit;
using Moq;
using Xunit;

namespace Fabolus.Wpf.Tests.Features.PartingSplit;

/// <summary>
/// The parting view's opening recipe. These are the two settings that decide whether the split the
/// user gets is the direction-free one, and neither is visible from
/// <c>Fabolus.Core</c> - the feature layer only ever sees whatever the view hands it, so a default
/// that drifted here would silently put every new split back on the pull direction with nothing in
/// the core tests noticing.
/// </summary>
public class PartingSplitViewModelTests
{
    private static PartingSplitViewModel CreateViewModel() => new(
        new StrongReferenceMessenger(),
        new Mock<IAlertDialog>().Object,
        new Mock<IGeometryEngine>().Object);

    [Fact]
    public void OpensOnTheExtrusionBorderLine()
    {
        Assert.Equal(PartingLineSource.ExtrusionBorder, CreateViewModel().LineSource);
    }

    /// <summary>
    /// The axis always comes from the line, never from the pull direction, and which of the line's two
    /// answers is used follows the surface: the footprint's simplest direction for the flanges that fold
    /// when the footprint crosses itself, the best-fit plane for the two surfaces it made worse.
    /// </summary>
    [Fact]
    public void TakesTheAxisFromTheLine_ChosenForTheSurfaceBuiltOnIt()
    {
        var viewModel = CreateViewModel();
        Assert.Equal(PartingMeshAxisSource.LineFootprint, viewModel.MeshAxisSource);
        Assert.Equal(PartingMeshAxisSource.LineFootprint, viewModel.MeshParameters.AxisSource);

        viewModel.FlangeSweep = PartingMeshSweep.SurfaceSweep;
        Assert.Equal(PartingMeshAxisSource.LineFootprint, viewModel.MeshParameters.AxisSource);

        viewModel.FlangeSweep = PartingMeshSweep.HeightField;
        Assert.Equal(PartingMeshAxisSource.PartingLine, viewModel.MeshParameters.AxisSource);

        viewModel.FlangeSweep = PartingMeshSweep.SkinBisector;
        Assert.Equal(PartingMeshAxisSource.PartingLine, viewModel.MeshParameters.AxisSource);
    }


    /// <summary>
    /// New work is checked before it is shown or committed, and the record is not. The two have to
    /// differ: the record's default is what a project saved before the check existed replays with, and
    /// a check that arrived there could refuse to reopen a split somebody has already printed. So the
    /// check is only real if the view asks for it, which is what this holds it to.
    /// </summary>
    [Fact]
    public void AsksForTheSplitToBeChecked_WhereTheRecordDoesNot()
    {
        Assert.Equal(PartingSplitVerification.Checked, CreateViewModel().MeshParameters.Verification);
        Assert.Equal(PartingSplitVerification.None, PartingMeshParameters.Default.Verification);
    }

    /// <summary>
    /// A thin cutter, made solid by extruding rather than offsetting. The two go together: offsetting
    /// reads the cutter off a voxel grid, and a grid that resolves a tenth of a millimetre is not
    /// affordable, which is what forced the cutter to millimetres while that route was in use.
    ///
    /// <para>
    /// Asserted through the recipe the view hands the feature rather than against the constants,
    /// because the constants existing is not the claim - the claim is that the parameters leaving
    /// this view carry them, which is what decides the cutter the user is shown and the mould is
    /// broken with.
    /// </para>
    /// </summary>
    [Fact]
    public void BuildsAThinExtrudedCutter()
    {
        var parameters = CreateViewModel().MeshParameters;
        Assert.Equal(PartingMeshThickening.ExtrudeFacingFolds, parameters.Thickening);
        Assert.Equal(0.1, parameters.Depth);
    }

    /// <summary>
    /// The loft's ring is sealed through a thin wall for new work and not in the record, whose default
    /// is what a saved split replays with.
    /// </summary>
    [Fact]
    public void SealsTheLoftsRingThroughAThinWall_WhereTheRecordDoesNot()
    {
        Assert.True(CreateViewModel().MeshParameters.Loft.SealBleedRing);
        Assert.False(PartingMeshParameters.Default.Loft.SealBleedRing);
        Assert.Equal(PartingMeshParameters.Default.Loft.Centre, CreateViewModel().MeshParameters.Loft.Centre);
    }

    /// <summary>
    /// And they must be the view's own values, not ones inherited from the record. The record
    /// defaults serve replayed recipes, so the two are free to diverge - if they ever do, this is
    /// what says the view kept the cutter it names.
    /// </summary>
    [Fact]
    public void StatesTheCutterRatherThanInheritingIt()
    {
        var altered = PartingMeshParameters.Default with { Depth = 2.0 };
        Assert.NotEqual(altered.Depth, CreateViewModel().MeshParameters.Depth);

        // Read off the view rather than off a constant: the cutter thickness became a slider, so the
        // claim is that whatever the view is showing is what the parameters carry.
        var viewModel = CreateViewModel();
        Assert.Equal(viewModel.CutterDepthMm, viewModel.MeshParameters.Depth);
    }

    /// <summary>
    /// The sweep and the split method, asserted together because they only make sense as a pair: the
    /// half-space split cuts with a tool it builds itself rather than with the slab step two shows, so
    /// moving one without the other has the user approving one solid and receiving another. The radio
    /// groups that used to carry them are gone from the view, so this is the only thing pinning them.
    ///
    /// <para>
    /// Lofted to the mould by default, so the mating face takes its shape from the mould rather than
    /// carrying the body's undulation; the marching sweep is the other open sheet. Either is cut the
    /// thin severing way, which is what step two shows. The height field and the skin bisector are
    /// cut their own ways - see <see cref="CutsEachSurfaceTheWayItIsBuilt"/>.
    /// </para>
    /// </summary>
    [Fact]
    public void LoftsTheFlangeToTheMouldByDefault()
    {
        var viewModel = CreateViewModel();
        Assert.Equal(PartingMeshSweep.MouldLoft, viewModel.MeshSweep);
        Assert.Equal(PartingSplitMethod.SeveredComponents, viewModel.SplitMethod);

        viewModel.FlangeSweep = PartingMeshSweep.SurfaceSweep;
        Assert.Equal(PartingMeshSweep.SurfaceSweep, viewModel.MeshSweep);
        Assert.Equal(PartingMeshSweep.SurfaceSweep, viewModel.MeshParameters.Sweep);

        Assert.Equal(PartingSplitMethod.SeveredComponents, viewModel.MeshParameters.SplitMethod);
    }

    /// <summary>
    /// The two surfaces that are not open sheets are each cut their own way, and the recipe has to say
    /// so, because Apply cuts from the recipe alone. The height field is cut a half at a time by the
    /// two solids on either side of it. The bisector is cut by the solid it is the boundary of, which
    /// is what stopped its parting mesh being refused for crossing itself.
    /// </summary>
    [Fact]
    public void CutsEachSurfaceTheWayItIsBuilt()
    {
        var viewModel = CreateViewModel();

        viewModel.FlangeSweep = PartingMeshSweep.HeightField;
        Assert.Equal(PartingMeshSweep.HeightField, viewModel.MeshParameters.Sweep);
        Assert.Equal(PartingSplitMethod.ShiftedHalfSpaces, viewModel.MeshParameters.SplitMethod);
        Assert.True(viewModel.MeshParameters.HeightFieldHoldLine);
        Assert.True(viewModel.MeshParameters.HeightFieldOnLine);
        Assert.True(viewModel.MeshParameters.HeightFieldLeaveSquare);
        Assert.Equal(45.0, viewModel.MeshParameters.HeightFieldLaunchDeg);
        Assert.Equal(4.0, viewModel.MeshParameters.HeightFieldLaunchReachMm);
        Assert.Equal(6.0, viewModel.MeshParameters.HeightFieldLaunchBackMm);
        Assert.Equal(PartingSplitVerification.Checked, viewModel.MeshParameters.Verification);

        viewModel.FlangeSweep = PartingMeshSweep.SkinBisector;
        Assert.Equal(PartingMeshSweep.SkinBisector, viewModel.MeshParameters.Sweep);
        Assert.Equal(PartingSplitMethod.SideSolid, viewModel.MeshParameters.SplitMethod);

        viewModel.FlangeSweep = PartingMeshSweep.MouldLoft;
        Assert.Equal(PartingSplitMethod.SeveredComponents, viewModel.MeshParameters.SplitMethod);
    }

    /// <summary>
    /// A refused split says what to try next, and the height field is what to try: it parts every body
    /// measured. From the height field itself there is nothing further to suggest.
    /// </summary>
    [Fact]
    public void ARefusedSplitPointsAtTheHeightField_UnlessItWasTheHeightField()
    {
        Assert.Contains("Height field", PartingSplitViewModel.OtherSurfaceHint(PartingMeshSweep.MouldLoft));
        Assert.Contains("Height field", PartingSplitViewModel.OtherSurfaceHint(PartingMeshSweep.SkinBisector));
        Assert.Equal(string.Empty, PartingSplitViewModel.OtherSurfaceHint(PartingMeshSweep.HeightField));

        // And it is only worth suggesting because the view offers it.
        Assert.Contains(PartingMeshSweep.HeightField, PartingSplitViewModel.OfferedSweeps);
    }

    /// <summary>
    /// Only the four sweeps the view lists can reach the recipe. The planar ones are still in the
    /// enum for older save files, but picking one here would build a flange nothing on screen offers.
    /// </summary>
    [Fact]
    public void ASweepTheViewDoesNotOffer_BuildsTheLoft()
    {
        var viewModel = CreateViewModel();
        viewModel.FlangeSweep = PartingMeshSweep.PlanarWavefront;

        Assert.Equal(PartingMeshSweep.MouldLoft, viewModel.MeshSweep);
    }

    /// <summary>
    /// The recipe is fixed, not merely defaulted: nothing the user can reach changes it. A property
    /// that grew a setter again would be a step-one option coming back, which is what this catches.
    /// </summary>
    [Fact]
    public void ExposesTheRecipeAsReadOnly()
    {
        var type = typeof(PartingSplitViewModel);
        foreach (var name in new[]
                 { nameof(PartingSplitViewModel.LineSource), nameof(PartingSplitViewModel.MeshAxisSource),
                   nameof(PartingSplitViewModel.MeshSweep), nameof(PartingSplitViewModel.SplitMethod),
                   nameof(PartingSplitViewModel.Thickening), nameof(PartingSplitViewModel.LoftOptions),
                   nameof(PartingSplitViewModel.Verification) })
        {
            Assert.False(type.GetProperty(name)!.CanWrite, $"{name} must not be settable from the view");
        }
    }
}
