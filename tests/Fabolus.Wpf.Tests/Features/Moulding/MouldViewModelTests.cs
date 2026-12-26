using CommunityToolkit.Mvvm.Messaging;
using Fabolus.Core.Features.AirChannels;
using Fabolus.Core.Features.MeshIO;
using Fabolus.Core.Features.Moulds;
using Fabolus.Core.Geometry;
using Fabolus.Wpf.Common;
using Fabolus.Wpf.Features.AppPreferences;
using Fabolus.Wpf.Features.Main;
using Fabolus.Wpf.Features.Moulding;
using Moq;
using Xunit;

namespace Fabolus.Wpf.Tests.Features.Moulding;

/// <summary>
/// How the mould view spends the user's time. Rebuilding the shell is the most expensive thing
/// any tool does - most of a second on a real bolus - and every wall, base and trough slider
/// triggers it, so what these cover is that a drag costs one rebuild rather than one per step,
/// and that the user is told it is happening.
/// </summary>
/// <remarks>
/// All of these run on a dispatcher thread: the coalescing is built on a DispatcherTimer, which
/// only ticks while its dispatcher is pumping.
/// </remarks>
public class MouldViewModelTests
{
    private static readonly IGeometryEngine Engine = global::GeometryEngine.BspGeometryEngine.Create();

    /// <summary>
    /// A drag raises a change per step. Before the rebuild was deferred, each one rebuilt the
    /// whole shell on the UI thread; twenty steps meant twenty rebuilds and a frozen window.
    /// </summary>
    [Fact]
    public void DraggingASlider_RebuildsTheShellOnce_NotOncePerStep() => UiThread.Run(async () =>
    {
        var (vm, loading) = await ActivatedViewModel();
        loading.Reset();
        var before = vm.MouldRebuildCount;

        for (int i = 0; i < 20; i++)
        {
            vm.WallThickness += 0.1;
        }

        // Nothing should have started yet: the whole point is that the steps are absorbed.
        Assert.Equal(0, loading.Raised);
        Assert.Equal(before, vm.MouldRebuildCount);

        await NextCompletion(loading);

        Assert.Equal(before + 1, vm.MouldRebuildCount);
        Assert.Equal(1, loading.Raised);
        Assert.Equal(1, loading.Lowered);
    });

    /// <summary>
    /// A change made once a rebuild is under way must not be dropped, or the shell is left showing
    /// parameters the user has already moved past.
    /// </summary>
    /// <remarks>
    /// Whether it lands while the rebuild is still running - folded into it by the re-entrancy
    /// guard - or just after it finished, and which of those happens depends on how long the
    /// build takes, both end in a second rebuild. That is what is asserted, so the test does not
    /// depend on winning a race against the mesh size.
    /// </remarks>
    [Fact]
    public void ChangingASliderDuringARebuild_RebuildsAgain() => UiThread.Run(async () =>
    {
        var (vm, loading) = await ActivatedViewModel();
        loading.Reset();
        var before = vm.MouldRebuildCount;

        vm.WallThickness += 0.1;

        // Wait for the rebuild to be under way, then move the slider again.
        while (loading.Raised == 0)
        {
            await Task.Delay(1);
        }
        vm.WallThickness += 0.1;

        await SettledAsync(vm, loading);

        Assert.Equal(before + 2, vm.MouldRebuildCount);
        Assert.Equal(loading.Raised, loading.Lowered);
    });

    [Fact]
    public void OpeningTheView_BuildsTheShellBeforeActivationReturns() => UiThread.Run(async () =>
    {
        var (_, loading) = await ActivatedViewModel();

        // Not left for the debounce timer to pick up after the view is already on screen.
        Assert.True(loading.Raised >= 1, "activation should have built the shell");
        Assert.Equal(loading.Raised, loading.Lowered);
    });

    [Fact]
    public void DeactivatingWithAChangePending_DoesNotRebuild() => UiThread.Run(async () =>
    {
        var (vm, loading) = await ActivatedViewModel();
        loading.Reset();

        var before = vm.MouldRebuildCount;

        vm.WallThickness += 0.1;
        await vm.DeactivateAsync();

        // Long enough that the debounce timer would have fired had it not been stopped.
        await Task.Delay(400);

        Assert.Equal(0, loading.Raised);
        Assert.Equal(before, vm.MouldRebuildCount);
    });

    // ---- automatic channel placement ------------------------------------------------------

    [Fact]
    public void OpeningTheView_WithAutodetectOn_PlacesAChannelAtThePocket() => UiThread.Run(async () =>
    {
        var (vm, _) = await ActivatedViewModel();

        // A box traps air in one place: under the middle of its flat top.
        Assert.Equal(1, vm.ChannelCount);
    });

    [Fact]
    public void OpeningTheView_WithAutodetectOff_PlacesNothing() => UiThread.Run(async () =>
    {
        var (vm, _) = await ActivatedViewModel(PrintBedPreferences.Default with { AutodetectChannels = false });

        Assert.Equal(0, vm.ChannelCount);
    });

    [Fact]
    public void ReopeningTheView_AfterClearingEveryChannel_PlacesThemAgain() => UiThread.Run(async () =>
    {
        var (vm, loading) = await ActivatedViewModel();

        vm.ClearChannels();
        var workspace = await vm.DeactivateAsync();
        await vm.ActivateAsync(workspace);
        await SettledAsync(vm, loading);

        Assert.Equal(1, vm.ChannelCount);
    });

    [Fact]
    public void AutoPlacing_WhenEveryPocketIsVented_KeepsTheChannelsAndSaysSo() => UiThread.Run(async () =>
    {
        var alert = new Mock<IAlertDialog>();
        var (vm, loading) = await ActivatedViewModel(alert: alert.Object);

        await vm.AutoPlaceChannelsAsync();
        await SettledAsync(vm, loading);

        Assert.Equal(1, vm.ChannelCount);
        alert.Verify(a => a.ShowInfo(It.IsAny<string>()), Times.Once);
    });

    [Fact]
    public void AutoPlacing_WithAutodetectOff_AddsTheChannel() => UiThread.Run(async () =>
    {
        var (vm, loading) = await ActivatedViewModel(PrintBedPreferences.Default with { AutodetectChannels = false });

        await vm.AutoPlaceChannelsAsync();
        await SettledAsync(vm, loading);

        Assert.Equal(1, vm.ChannelCount);
    });

    // ---- air pocket markers ---------------------------------------------------------------

    [Fact]
    public void UnventedPocket_IsMarked_UntilAChannelVentsIt() => UiThread.Run(async () =>
    {
        var (vm, loading) = await ActivatedViewModel(PrintBedPreferences.Default with { AutodetectChannels = false });

        Assert.Equal(1, vm.AirPocketMarkerCount);

        await vm.AutoPlaceChannelsAsync();
        await SettledAsync(vm, loading);

        Assert.Equal(0, vm.AirPocketMarkerCount);
    });

    [Fact]
    public void ClearingTheChannels_MarksThePocketAgain() => UiThread.Run(async () =>
    {
        var (vm, loading) = await ActivatedViewModel();
        Assert.Equal(0, vm.AirPocketMarkerCount);

        vm.ClearChannels();
        await SettledAsync(vm, loading);

        Assert.Equal(1, vm.AirPocketMarkerCount);
    });

    [Fact]
    public void TurningTheMarkersOff_HidesThem() => UiThread.Run(async () =>
    {
        var (vm, _) = await ActivatedViewModel(PrintBedPreferences.Default with { AutodetectChannels = false });

        vm.ShowAirPockets = false;
        Assert.Equal(0, vm.AirPocketMarkerCount);

        vm.ShowAirPockets = true;
        Assert.Equal(1, vm.AirPocketMarkerCount); // the analysis is kept, so no wait to come back
    });

    // ---- the wall and base a mould starts with --------------------------------------------

    /// <summary>
    /// The box is 40 x 60 x 50 mm, so its longest side is 60 and the wall sized from it is
    /// 15 + 1.5% of 60 = 15.9 mm.
    /// </summary>
    private const double BoxSizedWall = 15.9;

    [Fact]
    public void ANewMould_StartsWithItsWallAndBaseSizedFromTheBody() => UiThread.Run(async () =>
    {
        var (vm, _) = await ActivatedViewModel();

        Assert.Equal(BoxSizedWall, vm.WallThickness, 6);
        Assert.Equal(BoxSizedWall, vm.BaseHeight, 6);
    });

    /// <summary>The sliders have to be able to show what the view opened with.</summary>
    [Fact]
    public void TheSizedWallAndBase_AreInsideTheirSliders() => UiThread.Run(async () =>
    {
        var (vm, _) = await ActivatedViewModel();

        Assert.InRange(vm.WallThickness, vm.WallThicknessMinimum, vm.WallThicknessMaximum);
        Assert.InRange(vm.BaseHeight, vm.BaseHeightMinimum, vm.BaseHeightMaximum);
    });

    [Fact]
    public void ANewMould_WithSizingOff_StartsWithTheFixedWallAndBase() => UiThread.Run(async () =>
    {
        var (vm, _) = await ActivatedViewModel(mould: MouldPreferences.Default with { SizeWallsFromBody = false });

        Assert.Equal(2.5, vm.WallThickness, 6);
        Assert.Equal(5.0, vm.BaseHeight, 6);
    });

    [Fact]
    public void ANewMould_WithSizingOff_StartsWithTheFixedFiguresThatWereChosen() => UiThread.Run(async () =>
    {
        var chosen = MouldPreferences.Default with { WallThickness = 3.5f, BaseHeight = 8.0f, SizeWallsFromBody = false };
        var (vm, _) = await ActivatedViewModel(mould: chosen);

        Assert.Equal(3.5, vm.WallThickness, 6);
        Assert.Equal(8.0, vm.BaseHeight, 6);
    });

    /// <summary>The fixed figures stay stored while sizing is on, but they are not what is used.</summary>
    [Fact]
    public void ANewMould_WithSizingOn_IgnoresTheFixedFigures() => UiThread.Run(async () =>
    {
        var chosen = MouldPreferences.Default with { WallThickness = 3.5f, BaseHeight = 8.0f };
        var (vm, _) = await ActivatedViewModel(mould: chosen);

        Assert.Equal(BoxSizedWall, vm.WallThickness, 6);
        Assert.Equal(BoxSizedWall, vm.BaseHeight, 6);
    });

    /// <summary>
    /// The whole path from the file: a preferences file written before sizing existed holds a
    /// fixed wall and base and no switch. The view opened against the real store sizes from the
    /// body all the same, because a missing switch reads as on.
    /// </summary>
    [Fact]
    public void WithAPreferencesFileFromBeforeSizingExisted_ANewMouldIsSizedFromTheBody() => UiThread.Run(async () =>
    {
        await WithPreferencesFile(
            """{ "mould_wall_thickness": 4.25, "mould_base_height": 8 }""",
            async (messenger, _) =>
            {
                var vm = new MouldViewModel(messenger, Mock.Of<IAlertDialog>(), Engine);
                await vm.ActivateAsync(WorkspaceWithBox());

                Assert.Equal(BoxSizedWall, vm.WallThickness, 6);
                Assert.Equal(BoxSizedWall, vm.BaseHeight, 6);
            });
    });

    /// <summary>And the same file with the switch turned off in the store goes back to its fixed figures.</summary>
    [Fact]
    public void WithSizingSwitchedOffInTheStore_ANewMouldUsesTheStoredFixedFigures() => UiThread.Run(async () =>
    {
        await WithPreferencesFile(
            """{ "mould_wall_thickness": 4.25, "mould_base_height": 8 }""",
            async (messenger, store) =>
            {
                store.Set(store.Get<MouldPreferences>() with { SizeWallsFromBody = false });

                var vm = new MouldViewModel(messenger, Mock.Of<IAlertDialog>(), Engine);
                await vm.ActivateAsync(WorkspaceWithBox());

                Assert.Equal(4.25, vm.WallThickness, 6);
                Assert.Equal(8.0, vm.BaseHeight, 6);
            });
    });

    /// <summary>
    /// A contoured shell records only its wall. Sized from the body, the base still opens at the
    /// same figure, so changing the shape in the panel does not drop to a thin base.
    /// </summary>
    [Fact]
    public void ANewContouredMould_SizedFromTheBody_ShowsTheSizedBaseToo() => UiThread.Run(async () =>
    {
        var (vm, _) = await ActivatedViewModel(mould: MouldPreferences.Default with { Shape = MouldShapeType.Contoured });

        Assert.Equal(MouldShapeType.Contoured, vm.SelectedMouldType);
        Assert.Equal(BoxSizedWall, vm.WallThickness, 6);
        Assert.Equal(BoxSizedWall, vm.BaseHeight, 6);
    });

    /// <summary>
    /// The channels are placed after the wall and base are set, so they are cut to clear the top
    /// of the mould as sized: 15.9 mm of cover over the box, and 2 mm beyond.
    /// </summary>
    [Fact]
    public void TheChannelPlacedOnOpening_ClearsTheTopOfTheSizedMould() => UiThread.Run(async () =>
    {
        var (vm, _) = await ActivatedViewModel();

        var pending = (await vm.DeactivateAsync()).GetActiveRecord().Value.PendingMould;
        var channel = Assert.IsType<AngledAirChannel>(Assert.Single(pending!.AirChannels).DomainModel);

        double top = channel.StartPoint.Z + channel.TotalLength;
        Assert.Equal(50.0 + BoxSizedWall + 2.0, top, 3);
    });

    /// <summary>
    /// Sizing only proposes where a mould starts. What the sliders are moved to is what the mould
    /// is generated with.
    /// </summary>
    [Fact]
    public void TheSliders_DecideTheMouldThatIsGenerated() => UiThread.Run(async () =>
    {
        var (vm, loading) = await ActivatedViewModel();

        vm.WallThickness = 6.0;
        vm.BaseHeight = 9.0;
        await SettledAsync(vm, loading);
        await vm.GenerateMouldCommand.ExecuteAsync(null);

        var recorded = Assert.IsType<ConcaveMouldDefinition>(
            vm.CurrentWorkspace.GetActiveRecord().Value.MouldDefinition());
        Assert.Equal(6.0, recorded.OffsetXY, 6);
        Assert.Equal(9.0, recorded.OffsetBottom, 6);
        Assert.Equal(9.0, recorded.OffsetTop, 6);
    });

    [Fact]
    public void AGeneratedMould_ReopensWithItsOwnWallAndBase() => UiThread.Run(async () =>
    {
        var (vm, loading) = await ActivatedViewModel();

        vm.WallThickness = 6.0;
        vm.BaseHeight = 9.0;
        await SettledAsync(vm, loading);
        await vm.GenerateMouldCommand.ExecuteAsync(null);
        var workspace = await vm.DeactivateAsync();

        var reopened = await Reopened(workspace);

        Assert.True(reopened.IsGenerated);
        Assert.Equal(6.0, reopened.WallThickness, 6);
        Assert.Equal(9.0, reopened.BaseHeight, 6);
    });

    /// <summary>
    /// A mould left half set up - channels placed, nothing generated - is kept on the entry, and
    /// comes back as it was left rather than sized afresh.
    /// </summary>
    [Fact]
    public void AMouldStillBeingEdited_ReopensWithItsOwnWallAndBase() => UiThread.Run(async () =>
    {
        var (vm, loading) = await ActivatedViewModel();

        vm.WallThickness = 6.0;
        vm.BaseHeight = 9.0;
        await SettledAsync(vm, loading);
        var workspace = await vm.DeactivateAsync();
        Assert.NotNull(workspace.GetActiveRecord().Value.PendingMould);

        var reopened = await Reopened(workspace);

        Assert.False(reopened.IsGenerated);
        Assert.Equal(6.0, reopened.WallThickness, 6);
        Assert.Equal(9.0, reopened.BaseHeight, 6);
    });

    /// <summary>
    /// A project saved before moulds were sized from the body: the nose test mould, recorded with
    /// a 2 mm wall, base and top. It opens as the mould it is.
    /// </summary>
    [Fact]
    public void ASavedMouldWithATwoMillimetreWall_ReopensAtTwoMillimetres() => UiThread.Run(async () =>
    {
        var saved = SavedMould("nose.3mf");
        var recorded = Assert.IsType<ConcaveMouldDefinition>(saved.GetActiveRecord().Value.MouldDefinition());
        Assert.Equal((2.0, 2.0, 2.0), (recorded.OffsetXY, recorded.OffsetBottom, recorded.OffsetTop));

        var vm = await Reopened(saved);

        Assert.True(vm.IsGenerated);
        Assert.Equal(2.0, vm.WallThickness, 6);
        Assert.Equal(2.0, vm.BaseHeight, 6);

        // And opening it changed nothing about the entry.
        var after = (await vm.DeactivateAsync()).GetActiveRecord().Value;
        Assert.Equal(recorded, after.MouldDefinition());
        Assert.Null(after.PendingMould);
    });

    /// <summary>
    /// The same body with its mould taken off is a new mould again, and on a real scan: nose is
    /// 52.4 mm along its longest side, which sizes its wall at 15.79 mm.
    /// </summary>
    [Fact]
    public void ARealBodyWithNoMould_StartsAtTheWallSizedFromIt() => UiThread.Run(async () =>
    {
        var body = new ClearMould(Engine).Execute(SavedMould("nose.3mf"));
        Assert.True(body.IsSuccess, body.IsFailure ? body.Error.Description : "");

        var vm = await Reopened(body.Value);

        Assert.False(vm.IsGenerated);
        Assert.Equal(15.79, vm.WallThickness, 2);
        Assert.Equal(15.79, vm.BaseHeight, 2);
    });

    // ---- plumbing -------------------------------------------------------------------------

    /// <summary>
    /// Waits for a rebuild to start and finish. Fails rather than hanging the run.
    /// </summary>
    private static async Task NextCompletion(LoadingLog loading)
    {
        for (int i = 0; i < 2000 && loading.Lowered == 0; i++)
        {
            await Task.Delay(5);
        }

        Assert.True(loading.Lowered > 0, "no rebuild completed within ten seconds");
    }

    /// <summary>
    /// Waits until nothing is building and nothing is queued: no new rebuild for comfortably
    /// longer than the debounce interval, with the overlay back down.
    /// </summary>
    private static async Task SettledAsync(MouldViewModel vm, LoadingLog loading)
    {
        int quiet = 0;

        for (int i = 0; i < 400 && quiet < 12; i++)
        {
            var seen = vm.MouldRebuildCount;
            await Task.Delay(25);

            quiet = vm.MouldRebuildCount == seen && loading.Raised == loading.Lowered
                ? quiet + 1
                : 0;
        }

        Assert.True(quiet >= 12, "the mould never stopped rebuilding");
    }

    /// <param name="mould">
    /// The mould preferences the view is to find stored. Left out, nothing answers for them and
    /// the view falls back to the shipped defaults, as it does with no store at all.
    /// </param>
    private static async Task<(MouldViewModel Vm, LoadingLog Loading)> ActivatedViewModel(
        PrintBedPreferences? printBed = null, IAlertDialog? alert = null, MouldPreferences? mould = null)
    {
        var messenger = new StrongReferenceMessenger();
        var loading = LoadingLog.Watching(messenger);

        if (mould is not null)
            StoredMouldPreferences.Answering(messenger, mould);

        var vm = new MouldViewModel(messenger, alert ?? Mock.Of<IAlertDialog>(), Engine);
        if (printBed is not null)
            messenger.Send(new PreferenceSectionUpdateMessage<PrintBedPreferences>(printBed));

        await vm.ActivateAsync(WorkspaceWithBox());

        return (vm, loading);
    }

    /// <summary>
    /// Runs <paramref name="body"/> against the real preference store, reading a preferences file
    /// with the given contents from a folder of its own.
    /// </summary>
    private static async Task WithPreferencesFile(string json, Func<IMessenger, AppPreferencesStore, Task> body)
    {
        var folder = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"fabolus_mould_vm_{Guid.NewGuid():N}");
        System.IO.Directory.CreateDirectory(folder);
        try
        {
            var path = System.IO.Path.Combine(folder, "preferences.json");
            System.IO.File.WriteAllText(path, json);

            var messenger = new StrongReferenceMessenger();
            await body(messenger, new AppPreferencesStore(messenger, path));
        }
        finally
        {
            try { System.IO.Directory.Delete(folder, recursive: true); } catch { }
        }
    }

    /// <summary>A fresh view model opened on a workspace, as switching to the mould tab does.</summary>
    private static async Task<MouldViewModel> Reopened(Workspace workspace)
    {
        var vm = new MouldViewModel(new StrongReferenceMessenger(), Mock.Of<IAlertDialog>(), Engine);
        await vm.ActivateAsync(workspace);
        return vm;
    }

    /// <summary>
    /// Stands where the preference store stands for the one section these tests set: it answers
    /// the request the view sends on opening, with the section as the store would hand it back.
    /// </summary>
    private sealed class StoredMouldPreferences
    {
        public static void Answering(IMessenger messenger, MouldPreferences section)
        {
            // The messenger holds the recipient, which keeps the registration alive for the test.
            messenger.Register<StoredMouldPreferences, PreferenceSectionRequestMessage<MouldPreferences>>(
                new StoredMouldPreferences(), (_, request) => request.Reply(section.Clamped()));
        }
    }

    private static Workspace WorkspaceWithBox()
    {
        // Recorded as its own base, as an import does, so a mould generated on it can be taken
        // back to the box it was built round.
        var mesh = Engine.Generators.GenerateBox(new Vector3(-20, -30, 0), new Vector3(20, 30, 50)).Value;
        return Workspace.CreateEmpty().AddMesh(mesh, MeshRecord.ForImport("bench box").WithBaseMesh(mesh)).Value;
    }

    /// <summary>One of the saved test moulds in tests/files/3mf, opened the way the app opens a project.</summary>
    private static Workspace SavedMould(string file)
    {
        var opened = new ImportMesh(Engine).Execute(Workspace.CreateEmpty(), AssetPath(System.IO.Path.Combine("3mf", file)));
        Assert.True(opened.IsSuccess, opened.IsFailure ? opened.Error.Description : "");
        return opened.Value;
    }

    /// <summary>
    /// Walks up from the test output folder to the shared tests/files directory - the output
    /// layout gains a directory when a platform is set, so a fixed number of hops gets it wrong.
    /// </summary>
    private static string AssetPath(string name)
    {
        var directory = new System.IO.DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = System.IO.Path.Combine(directory.FullName, "files", name);
            if (System.IO.File.Exists(candidate))
                return candidate;

            directory = directory.Parent;
        }

        throw new System.IO.FileNotFoundException($"Could not find tests/files/{name}.");
    }
}
