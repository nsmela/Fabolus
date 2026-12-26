using System;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.Messaging;
using Fabolus.Wpf.Common;
using Fabolus.Wpf.Features.AppPreferences;
using Fabolus.Wpf.Features.Moulding;
using Moq;
using Xunit;

namespace Fabolus.Wpf.Tests.Features.Moulding;

/// <summary>
/// The mould page of the preferences window: the switch that sizes a new mould's wall and base
/// from its body, and the two fixed figures it takes the place of.
/// </summary>
public class MouldPreferencePageTests : IDisposable
{
    private readonly string _tempDir;
    private readonly StrongReferenceMessenger _messenger = new();
    private readonly AppPreferencesStore _store;
    private readonly PreferencesViewModel _viewModel;

    private readonly ToggleRow _sized;
    private readonly NumberRow _wall;
    private readonly NumberRow _baseHeight;

    public MouldPreferencePageTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"fabolus_mould_page_{Guid.NewGuid():N}");
        _store = new AppPreferencesStore(_messenger, Path.Combine(_tempDir, "preferences.json"));
        _viewModel = new PreferencesViewModel(_messenger, new Mock<IAlertDialog>().Object);

        var rows = PreferencePageCatalog.Default.Single(s => s.Key == "mould").BuildRows(_viewModel);
        _sized = rows.OfType<ToggleRow>().Single(r => r.Label == "Size walls from the body");
        _wall = rows.OfType<NumberRow>().Single(r => r.Label == "Wall thickness");
        _baseHeight = rows.OfType<NumberRow>().Single(r => r.Label == "Base height");
    }

    public void Dispose()
    {
        try { if (Directory.Exists(_tempDir)) { Directory.Delete(_tempDir, recursive: true); } } catch { }
    }

    [Fact]
    public void SizingFromTheBody_IsOnForAFreshInstall()
    {
        Assert.True(_sized.Value);
    }

    [Fact]
    public void TheSwitch_ReachesTheStore()
    {
        _sized.Value = false;
        Assert.False(_store.Get<MouldPreferences>().SizeWallsFromBody);

        _sized.Value = true;
        Assert.True(_store.Get<MouldPreferences>().SizeWallsFromBody);
    }

    /// <summary>
    /// The caption says what the rule is, in the figures it is computed with - so a reader does
    /// not have to guess what "from the body" comes to.
    /// </summary>
    [Fact]
    public void TheSwitch_SaysWhatTheRuleIs()
    {
        Assert.Contains("15 mm", _sized.Caption);
        Assert.Contains("1.5%", _sized.Caption);
        Assert.Contains("longest side", _sized.Caption);
    }

    /// <summary>
    /// While sizing is on the two fixed figures are not what a new mould starts with, so their
    /// rows are greyed out.
    /// </summary>
    [Fact]
    public void TheFixedWallAndBase_AreDisabledWhileSizingIsOn()
    {
        _sized.Value = true;
        Assert.False(_wall.IsEnabled);
        Assert.False(_baseHeight.IsEnabled);

        _sized.Value = false;
        Assert.True(_wall.IsEnabled);
        Assert.True(_baseHeight.IsEnabled);

        // The switch itself always stays reachable, or it could not be turned back on.
        Assert.True(_sized.IsEnabled);
    }

    /// <summary>Greyed out is not cleared: what was chosen comes back when sizing is switched off.</summary>
    [Fact]
    public void TheFixedWallAndBase_KeepTheirValuesWhileSizingIsOn()
    {
        _sized.Value = false;
        _wall.Value = 4.5;
        _baseHeight.Value = 8;

        _sized.Value = true;

        Assert.Equal(4.5, _wall.Value, 6);
        Assert.Equal(8.0, _baseHeight.Value, 6);
        Assert.Equal(4.5f, _store.Get<MouldPreferences>().WallThickness);
        Assert.Equal(8.0f, _store.Get<MouldPreferences>().BaseHeight);

        _sized.Value = false;

        Assert.Equal(4.5, _wall.Value, 6);
        Assert.Equal(8.0, _baseHeight.Value, 6);
    }

    /// <summary>The spinners go as far as the sliders in the mould tab do, and the store accepts it.</summary>
    [Fact]
    public void TheFixedWallAndBase_CanBeSetUpToTheSliderMaximum()
    {
        Assert.Equal(MouldPreferences.Ranges.WallThicknessMax, _wall.Maximum);
        Assert.Equal(MouldPreferences.Ranges.BaseHeightMax, _baseHeight.Maximum);

        _sized.Value = false;
        _wall.Value = _wall.Maximum;
        _baseHeight.Value = _baseHeight.Maximum;

        Assert.Equal(MouldPreferences.Ranges.WallThicknessMax, _store.Get<MouldPreferences>().WallThickness);
        Assert.Equal(MouldPreferences.Ranges.BaseHeightMax, _store.Get<MouldPreferences>().BaseHeight);
    }

    [Fact]
    public void RestoringDefaults_SwitchesSizingBackOn()
    {
        _sized.Value = false;

        _viewModel.RestoreDefaultsCommand.Execute(null);

        Assert.True(_sized.Value);
        Assert.Equal(MouldPreferences.Default, _store.Get<MouldPreferences>());
    }

    [Fact]
    public void SearchingForSizing_FindsTheMouldPage()
    {
        _viewModel.SearchText = "body";

        Assert.Contains(_viewModel.Pages, s => s.Key == "mould");
    }
}
