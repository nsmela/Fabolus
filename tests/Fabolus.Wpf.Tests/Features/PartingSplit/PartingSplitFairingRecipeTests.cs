using CommunityToolkit.Mvvm.Messaging;
using Fabolus.Core.Features.PartingSplit;
using Fabolus.Core.Geometry;
using Fabolus.Wpf.Common;
using Fabolus.Wpf.Features.PartingSplit;
using Moq;
using Xunit;

namespace Fabolus.Wpf.Tests.Features.PartingSplit;

/// <summary>
/// The view's recipe asks for the traced line to be made fair, and for it to stay on the body. The
/// second matters as much as the first: the line editor starts from the line the recipe traces and
/// holds every point it is handed to the body's surface, so a recipe that let the line off the facets
/// would trace a line the editor then refuses.
/// </summary>
public class PartingSplitFairingRecipeTests
{
    private static readonly IGeometryEngine Engine = global::GeometryEngine.BspGeometryEngine.Create();

    private static PartingSplitViewModel View() => new(
        new StrongReferenceMessenger(), new Mock<IAlertDialog>().Object, Engine);

    [Fact]
    public void TheViewAsksForTheTracedLineToBeMadeFair()
    {
        var fairing = View().LineParameters.Fairing;

        Assert.NotNull(fairing);
        Assert.Equal(PartingLineFairingOptions.Default with { BackwardStepMm = 1.0 }, fairing);
    }

    [Fact]
    public void TheViewsLine_HasItsShortStepsBackwardsClosed_WhichTheRecordsDefaultDoesNot()
    {
        // The pull is taken along the line's own normal unless another direction is clearly better,
        // and a loft folds over on a step backwards seen from there, however short.
        Assert.Equal(1.0, View().LineParameters.Fairing!.BackwardStepMm);
        Assert.Equal(0.0, PartingLineFairingOptions.Default.BackwardStepMm);
        Assert.Null(new PartingLineParameters().Fairing);
    }

    [Fact]
    public void TheViewsLineStaysOnTheBody_AndInTheMiddleHalfOfTheWall()
    {
        var fairing = View().LineParameters.Fairing!;

        Assert.Equal(0.0, fairing.SurfaceToleranceMm);
        Assert.True(fairing.SurfaceToleranceMm <= PartingMeshFeature.EditedLineToleranceMm);
        Assert.Equal(0.5, fairing.WallShare);
    }
}
