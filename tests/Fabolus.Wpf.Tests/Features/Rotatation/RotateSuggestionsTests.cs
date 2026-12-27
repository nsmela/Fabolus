using CommunityToolkit.Mvvm.Messaging;
using Fabolus.Core.Geometry;
using Fabolus.Core.Geometry.Metadata;
using Fabolus.Wpf.Common;
using Fabolus.Wpf.Features.Rotatation;
using HelixToolkit.Wpf.SharpDX;
using Moq;
using System.Windows.Media.Media3D;
using Xunit;

namespace Fabolus.Wpf.Tests.Features.Rotatation;

/// <summary>
/// The suggested orientations on the rotation panel: what is listed, what choosing a row does,
/// and what makes the list go away.
/// </summary>
/// <remarks>
/// A suggestion is only a preview until it is applied, and the table is only true of the mesh and
/// thresholds it was measured for. Most of these are about not leaving either one on screen after
/// it has stopped being so.
/// </remarks>
public class RotateSuggestionsTests
{
    private static readonly IGeometryEngine Engine = global::GeometryEngine.BspGeometryEngine.Create();

    [Fact]
    public void Suggesting_ListsTheBolusAsItStandsFirst_AndPreviewsTheBest() => UiThread.Run(async () =>
    {
        var vm = await ActivatedWith(PlateLyingFlat());
        Assert.False(vm.HasSuggestions);

        var drawn = 0;
        vm.SceneManager.VisualAddedOrUpdated += _ => drawn++;

        await vm.SuggestOrientationsCommand.ExecuteAsync(null);

        Assert.True(vm.HasSuggestions);
        Assert.True(vm.Suggestions[0].IsCurrent);
        Assert.Equal("Now", vm.Suggestions[0].Name);
        Assert.Equal("1", vm.Suggestions[1].Name);
        Assert.All(vm.Suggestions.Skip(1), choice => Assert.False(choice.IsCurrent));

        // Lying flat the whole top of the plate is ceiling; the first suggestion stands it up.
        Assert.Same(vm.Suggestions[1], vm.SelectedSuggestion);
        Assert.True(drawn > 0, "the best suggestion should be on screen without being asked for");
        Assert.True(vm.ApplySuggestionCommand.CanExecute(null));
        Assert.Equal(string.Empty, vm.SuggestionNote);
    });

    [Fact]
    public void ThePreview_StandsTheSuggestedDirectionUpright() => UiThread.Run(async () =>
    {
        var vm = await ActivatedWith(PlateLyingFlat());

        MeshGeometryModel3D? shown = null;
        vm.SceneManager.VisualAddedOrUpdated += visual => shown = visual as MeshGeometryModel3D ?? shown;

        await vm.SuggestOrientationsCommand.ExecuteAsync(null);

        // What is drawn is the mesh under a transform. That transform has to carry the direction
        // the suggestion calls up onto +Z, or the preview shows one orientation and Apply
        // commits another.
        var up = vm.SelectedSuggestion!.Candidate.Up;
        var previewed = shown!.Transform.Value.Transform(new Vector3D(up.X, up.Y, up.Z));

        Assert.Equal(0, previewed.X, 6);
        Assert.Equal(0, previewed.Y, 6);
        Assert.Equal(1, previewed.Z, 6);

        // And going back to the row for the bolus as it stands takes the turn off again.
        vm.SelectedSuggestion = vm.Suggestions[0];
        Assert.True(shown.Transform.Value.IsIdentity);
    });

    [Fact]
    public void Suggesting_TurnsNothing() => UiThread.Run(async () =>
    {
        var vm = await ActivatedWith(PlateLyingFlat());
        var before = vm.CurrentWorkspace;

        await vm.SuggestOrientationsCommand.ExecuteAsync(null);

        Assert.Same(before, vm.CurrentWorkspace);
    });

    [Fact]
    public void Applying_TurnsTheBolus_AndTakesTheTableDown() => UiThread.Run(async () =>
    {
        var vm = await ActivatedWith(PlateLyingFlat());
        await vm.SuggestOrientationsCommand.ExecuteAsync(null);

        await vm.ApplySuggestionCommand.ExecuteAsync(null);

        // The plate is 60 x 40 x 4 and was lying on its largest face. Stood the suggested way
        // up it is its full length tall.
        var turned = vm.CurrentWorkspace.GetActiveMesh().Value;
        var stats = Engine.Evaluators.GetStatistics(turned).Value;
        Assert.Equal(60, stats.BoundsMax.Z - stats.BoundsMin.Z, 0.01);

        Assert.False(vm.HasSuggestions);
        Assert.Empty(vm.Suggestions);
        Assert.Null(vm.SelectedSuggestion);
        Assert.False(vm.ApplySuggestionCommand.CanExecute(null));
        Assert.True(vm.IsRotationEnabled);
    });

    [Fact]
    public void TheRowForTheBolusAsItStands_CanBeChosen_ButNotApplied() => UiThread.Run(async () =>
    {
        var vm = await ActivatedWith(PlateLyingFlat());
        await vm.SuggestOrientationsCommand.ExecuteAsync(null);
        var before = vm.CurrentWorkspace;

        vm.SelectedSuggestion = vm.Suggestions[0];

        Assert.False(vm.ApplySuggestionCommand.CanExecute(null));
        await vm.ApplySuggestionCommand.ExecuteAsync(null);
        Assert.Same(before, vm.CurrentWorkspace);
        Assert.True(vm.HasSuggestions, "looking at the bolus as it stands should not throw the suggestions away");
    });

    [Fact]
    public void WhenTheBolusAlreadyStandsTheBestWayUp_ItSaysSo_AndOffersNothingToApply() => UiThread.Run(async () =>
    {
        var vm = await ActivatedWith(PlateOnItsEdge());

        await vm.SuggestOrientationsCommand.ExecuteAsync(null);

        Assert.True(vm.SelectedSuggestion!.IsCurrent);
        Assert.False(vm.ApplySuggestionCommand.CanExecute(null));
        Assert.Contains("already", vm.SuggestionNote);
        Assert.False(vm.SuggestionNoteIsWarning);

        // It is not listed a second time under a number.
        Assert.Single(vm.Suggestions, choice => choice.Candidate.IsCurrent);
    });

    [Fact]
    public void WhenEveryWayUpHasAnIsland_TheNoteIsAWarning() => UiThread.Run(async () =>
    {
        var vm = await ActivatedWith(BlockDimpledOnEveryFace());

        await vm.SuggestOrientationsCommand.ExecuteAsync(null);

        Assert.True(vm.SuggestionNoteIsWarning);
        Assert.Contains("island", vm.SuggestionNote);
        Assert.All(vm.Suggestions, choice => Assert.True(choice.HasIslands));
    });

    [Fact]
    public void MovingASlider_TakesThePreviewOver_AndLeavesTheTable() => UiThread.Run(async () =>
    {
        var vm = await ActivatedWith(PlateLyingFlat());
        await vm.SuggestOrientationsCommand.ExecuteAsync(null);

        vm.XAxisAngle = 20f;

        Assert.Null(vm.SelectedSuggestion);
        Assert.True(vm.HasSuggestions);
        Assert.False(vm.ApplySuggestionCommand.CanExecute(null));
    });

    [Fact]
    public void ChoosingARow_PutsTheSlidersBackToZero() => UiThread.Run(async () =>
    {
        var vm = await ActivatedWith(PlateLyingFlat());
        await vm.SuggestOrientationsCommand.ExecuteAsync(null);
        vm.XAxisAngle = 20f;

        vm.SelectedSuggestion = vm.Suggestions[1];

        // Otherwise the slider would still read 20 degrees beside a mesh turned some other way,
        // and the next drag to finish would commit it.
        Assert.Equal(0f, vm.XAxisAngle);
    });

    [Fact]
    public void RotatingByHand_TakesTheTableDown() => UiThread.Run(async () =>
    {
        var vm = await ActivatedWith(PlateLyingFlat());
        await vm.SuggestOrientationsCommand.ExecuteAsync(null);

        vm.XAxisAngle = 20f;
        await vm.SaveAxisRotationCommand.ExecuteAsync(null);

        // Its directions were measured on the mesh before it was turned.
        Assert.False(vm.HasSuggestions);
        Assert.Empty(vm.Suggestions);
    });

    [Fact]
    public void ChangingAThreshold_TakesTheTableDown() => UiThread.Run(async () =>
    {
        var vm = await ActivatedWith(PlateLyingFlat());
        await vm.SuggestOrientationsCommand.ExecuteAsync(null);

        vm.WarningAngle += 5f;

        // The red and yellow figures were measured against the thresholds as they were.
        Assert.False(vm.HasSuggestions);
        Assert.Null(vm.SelectedSuggestion);
    });

    [Fact]
    public void WhileSuggesting_TheSlidersAreDisabled() => UiThread.Run(async () =>
    {
        var vm = await ActivatedWith(PlateLyingFlat());

        var disabledDuring = false;
        vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(RotateViewModel.IsRotating) && vm.IsRotating)
            {
                disabledDuring = !vm.IsRotationEnabled;
            }
        };

        await vm.SuggestOrientationsCommand.ExecuteAsync(null);

        Assert.True(disabledDuring);
        Assert.True(vm.IsRotationEnabled);
    });

    private static async Task<RotateViewModel> ActivatedWith(IMesh mesh)
    {
        var vm = new RotateViewModel(new StrongReferenceMessenger(), Mock.Of<IAlertDialog>(), Engine);
        var workspace = Workspace.CreateEmpty().AddMesh(mesh.Measured(Engine), MeshRecord.ForImport("test")).Value;
        await vm.ActivateAsync(workspace);
        return vm;
    }

    private static IMesh PlateLyingFlat() =>
        Engine.Generators.GenerateBox(new Vector3(-30, -20, 0), new Vector3(30, 20, 4)).Value;

    private static IMesh PlateOnItsEdge() =>
        Engine.Generators.GenerateBox(new Vector3(-2, -20, 0), new Vector3(2, 20, 60)).Value;

    // A cube with a square dimple let into the middle of all six faces. Whichever way up it is
    // stood, a dimple faces at least partly upwards and the mould hangs down into it.
    private static IMesh BlockDimpledOnEveryFace()
    {
        var block = Engine.Generators.GenerateBox(new Vector3(-20, -20, -20), new Vector3(20, 20, 20)).Value;

        foreach (var axis in new[] { Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ })
        {
            foreach (var side in new[] { 1.0, -1.0 })
            {
                // From 10 mm inside the face to 10 mm outside it, 10 mm across.
                var centre = axis * (side * 20);
                var half = new Vector3(
                    axis.X != 0 ? 10 : 5,
                    axis.Y != 0 ? 10 : 5,
                    axis.Z != 0 ? 10 : 5);
                var dimple = Engine.Generators.GenerateBox(centre - half, centre + half).Value;
                block = Engine.Booleans.Subtract(block, dimple).Value;
            }
        }

        return block;
    }
}
