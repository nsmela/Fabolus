using System;
using System.IO;
using CommunityToolkit.Mvvm.Messaging;
using Fabolus.Core.Features.Moulds;
using Fabolus.Core.Geometry.Metadata;
using Fabolus.Wpf.Features.AppPreferences;
using Fabolus.Wpf.Features.Moulding;
using Xunit;

namespace Fabolus.Wpf.Tests.Features.Moulding;

/// <summary>
/// The preference that sizes a new mould's wall and base from its body, and the two fixed figures
/// it stands in for.
/// </summary>
/// <remarks>
/// The setting arrived after preferences files and exported profiles were already out there, so
/// most of what is pinned here is what those read as: on, with the fixed figures they hold kept
/// for the day it is switched off.
/// </remarks>
public class MouldPreferencesTests : IDisposable
{
    private static readonly IGeometryEngine Engine = global::GeometryEngine.BspGeometryEngine.Create();

    private readonly string _tempDir;
    private readonly string _path;

    public MouldPreferencesTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"fabolus_mould_prefs_{Guid.NewGuid():N}");
        _path = Path.Combine(_tempDir, "preferences.json");
    }

    public void Dispose()
    {
        try { if (Directory.Exists(_tempDir)) { Directory.Delete(_tempDir, recursive: true); } } catch { }
    }

    // ---- the setting and its storage ------------------------------------------------------

    [Fact]
    public void SizingFromTheBody_IsOnByDefault()
    {
        Assert.True(MouldPreferences.Default.SizeWallsFromBody);
    }

    /// <summary>
    /// The fixed figures are what the setting falls back to when it is off, and what stored
    /// preferences were written against. They have not moved.
    /// </summary>
    [Fact]
    public void TheFixedWallAndBase_KeepTheirDefaults()
    {
        Assert.Equal(2.5f, MouldPreferences.Default.WallThickness);
        Assert.Equal(5.0f, MouldPreferences.Default.BaseHeight);
    }

    [Fact]
    public void SwitchedOff_PersistsAcrossStoreInstances()
    {
        var store = new AppPreferencesStore(new StrongReferenceMessenger(), _path);
        store.Set(MouldPreferences.Default with { SizeWallsFromBody = false });

        var reopened = new AppPreferencesStore(new StrongReferenceMessenger(), _path);

        Assert.False(reopened.Get<MouldPreferences>().SizeWallsFromBody);
        Assert.Contains(MouldPreferences.Keys.SizeWallsFromBody, File.ReadAllText(_path));
    }

    [Fact]
    public void SwitchedBackOn_PersistsAcrossStoreInstances()
    {
        var store = new AppPreferencesStore(new StrongReferenceMessenger(), _path);
        store.Set(MouldPreferences.Default with { SizeWallsFromBody = false });
        store.Set(MouldPreferences.Default with { SizeWallsFromBody = true });

        var reopened = new AppPreferencesStore(new StrongReferenceMessenger(), _path);

        Assert.True(reopened.Get<MouldPreferences>().SizeWallsFromBody);
    }

    /// <summary>
    /// A preferences file from before the setting existed: every mould key it could have held,
    /// and not this one. It reads as on, and the fixed figures it chose are still there.
    /// </summary>
    [Fact]
    public void AFileStoredBeforeTheSettingExisted_ReadsAsOn_AndKeepsItsFixedFigures()
    {
        Directory.CreateDirectory(_tempDir);
        File.WriteAllText(_path, """
            {
              "mould_shape": "Convex",
              "mould_wall_thickness": 4.25,
              "mould_base_height": 8,
              "mould_trough_height": 0,
              "mould_trough_offset": 2.5,
              "mould_trough_shape": "Footprint"
            }
            """);

        var mould = new AppPreferencesStore(new StrongReferenceMessenger(), _path).Get<MouldPreferences>();

        Assert.True(mould.SizeWallsFromBody);
        Assert.Equal(MouldShapeType.Convex, mould.Shape);
        Assert.Equal(4.25f, mould.WallThickness);
        Assert.Equal(8.0f, mould.BaseHeight);
    }

    [Fact]
    public void ABagWithoutTheKey_ReadsAsOn()
    {
        Assert.True(MouldPreferences.Read(new PreferenceBag()).SizeWallsFromBody);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TheSetting_RoundTripsThroughABag(bool sized)
    {
        var bag = new PreferenceBag();
        (MouldPreferences.Default with { SizeWallsFromBody = sized }).Write(bag);

        Assert.True(bag.ContainsKey(MouldPreferences.Keys.SizeWallsFromBody));
        Assert.Equal(sized, MouldPreferences.Read(bag).SizeWallsFromBody);
    }

    /// <summary>Anything that is not a true/false value is not a choice to switch it off.</summary>
    [Fact]
    public void AValueThatIsNotTrueOrFalse_ReadsAsOn()
    {
        var bag = PreferenceBag.FromDefaults();
        bag.Set(MouldPreferences.Keys.SizeWallsFromBody, "off");

        Assert.True(MouldPreferences.Read(bag).SizeWallsFromBody);
    }

    /// <summary>
    /// Every store read and every edit in the preferences window goes through Clamped, so a
    /// switch it dropped would turn itself back on at the next change to any mould setting.
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Clamped_KeepsTheSetting(bool sized)
    {
        var settings = MouldPreferences.Default with { SizeWallsFromBody = sized, WallThickness = 999f };

        Assert.Equal(sized, settings.Clamped().SizeWallsFromBody);
    }

    [Fact]
    public void AnExportedProfile_CarriesTheSetting()
    {
        var bag = PreferenceBag.FromDefaults();
        (MouldPreferences.Default with { SizeWallsFromBody = false }).Write(bag);

        var path = EnsureTempFile("profile.json");
        PreferenceProfileIO.Write(path, bag);
        var result = PreferenceProfileIO.Read(path);

        Assert.DoesNotContain(result.Adjusted, a => a.StartsWith("Size mould walls from the body", StringComparison.Ordinal));
        Assert.False(MouldPreferences.Read(result.Bag).SizeWallsFromBody);
    }

    /// <summary>
    /// A profile exported before the setting existed imports as on. It is reported with the other
    /// settings the file did not hold, the same as any setting newer than the profile.
    /// </summary>
    [Fact]
    public void AProfileExportedBeforeTheSettingExisted_ImportsAsOn()
    {
        var path = EnsureTempFile("old-profile.json");
        File.WriteAllText(path, """
            {
              "format": "fabolus-preferences",
              "version": 1,
              "settings": { "mould_wall_thickness": 4.25, "mould_base_height": 8 }
            }
            """);

        var result = PreferenceProfileIO.Read(path);
        var mould = MouldPreferences.Read(result.Bag);

        Assert.True(mould.SizeWallsFromBody);
        Assert.Equal(4.25f, mould.WallThickness);
        Assert.Contains(result.Adjusted, a => a.StartsWith("Size mould walls from the body", StringComparison.Ordinal));
    }

    // ---- the wider range ------------------------------------------------------------------

    /// <summary>
    /// A fixed wall or base up to the new maximum is a value to keep. Before the range was
    /// widened it would have been read as out of range and replaced by the default.
    /// </summary>
    [Fact]
    public void AStoredWallAndBaseUpToTheNewMaximum_AreKept()
    {
        var store = new AppPreferencesStore(new StrongReferenceMessenger(), _path);
        store.Set(MouldPreferences.Default with { WallThickness = 30f, BaseHeight = 35f });

        var reopened = new AppPreferencesStore(new StrongReferenceMessenger(), _path).Get<MouldPreferences>();

        Assert.Equal(30f, reopened.WallThickness);
        Assert.Equal(35f, reopened.BaseHeight);
    }

    [Fact]
    public void AStoredWallPastTheMaximum_StillFallsBackToTheDefault()
    {
        var bag = PreferenceBag.FromDefaults();
        bag.Set(MouldPreferences.Keys.WallThickness, MouldPreferences.Ranges.WallThicknessMax + 1f);

        Assert.Equal(MouldPreferences.Default.WallThickness, MouldPreferences.Read(bag).WallThickness);
    }

    /// <summary>
    /// The sliders have to hold what sizing proposes for any body the bed can take. The print bed
    /// can be set up to a metre a side, and a body that long is sized at 30 mm.
    /// </summary>
    [Fact]
    public void TheWallSizedForTheLargestBed_IsInsideBothSliders()
    {
        double largest = MouldWallSizing.ForLongestSide(PrintBedPreferences.Ranges.PrintBedMax);

        Assert.Equal(30.0, largest, 6);
        Assert.InRange(largest, MouldPreferences.Ranges.WallThicknessMin, MouldPreferences.Ranges.WallThicknessMax);
        Assert.InRange(largest, MouldPreferences.Ranges.BaseHeightMin, MouldPreferences.Ranges.BaseHeightMax);
    }

    // ---- what a new mould starts with -----------------------------------------------------

    /// <summary>A 40 x 60 x 50 mm box: longest side 60, so 15 + 1.5% of 60 = 15.9 mm.</summary>
    private static MeshStatistics Box() =>
        Engine.Generators.GenerateBox(new Vector3(-20, -30, 0), new Vector3(20, 30, 50)).Value.Stats(Engine)!;

    [Fact]
    public void SizedFromTheBody_TheWallAndBaseAreTheOneFigure()
    {
        var (wall, baseHeight) = MouldPreferences.Default.StartingWallAndBase(Box());

        Assert.Equal(15.9, wall, 6);
        Assert.Equal(15.9, baseHeight, 6);
    }

    [Fact]
    public void WithSizingOff_TheWallAndBaseAreTheFixedFigures()
    {
        var settings = MouldPreferences.Default with { WallThickness = 3.5f, BaseHeight = 8.0f, SizeWallsFromBody = false };

        Assert.Equal((3.5, 8.0), settings.StartingWallAndBase(Box()));
    }

    /// <summary>A body that could not be measured has no size to work from.</summary>
    [Fact]
    public void ForABodyThatCouldNotBeMeasured_TheWallAndBaseAreTheFixedFigures()
    {
        Assert.Equal((2.5, 5.0), MouldPreferences.Default.StartingWallAndBase(null));
    }

    /// <summary>
    /// Three metres is longer than any bed that can be set, and would be sized at 60 mm. The
    /// proposal is held to what the sliders can show, so the panel never opens on a value it
    /// cannot display.
    /// </summary>
    [Fact]
    public void ForABodyLongerThanAnyBed_TheWallAndBaseStopAtTheSliderMaximum()
    {
        var huge = Engine.Generators.GenerateBox(new Vector3(0, 0, 0), new Vector3(3000, 50, 50)).Value.Stats(Engine)!;

        var (wall, baseHeight) = MouldPreferences.Default.StartingWallAndBase(huge);

        Assert.Equal(MouldPreferences.Ranges.WallThicknessMax, wall);
        Assert.Equal(MouldPreferences.Ranges.BaseHeightMax, baseHeight);
    }

    [Fact]
    public void ASizedConcaveMould_TakesTheFigureForWallBaseAndTop()
    {
        var mould = Assert.IsType<ConcaveMouldDefinition>(MouldPreferences.Default.ToMouldDefinitionFor(Box()));

        Assert.Equal(15.9, mould.OffsetXY, 6);
        Assert.Equal(15.9, mould.OffsetBottom, 6);
        Assert.Equal(15.9, mould.OffsetTop, 6);
    }

    [Fact]
    public void ASizedConvexMould_TakesTheFigureForWallBaseAndTop()
    {
        var settings = MouldPreferences.Default with { Shape = MouldShapeType.Convex };
        var mould = Assert.IsType<ConvexMouldDefinition>(settings.ToMouldDefinitionFor(Box()));

        Assert.Equal(15.9, mould.OffsetXY, 6);
        Assert.Equal(15.9, mould.OffsetBottom, 6);
        Assert.Equal(15.9, mould.OffsetTop, 6);
    }

    /// <summary>A contoured shell is offset from the body all round, so the wall is all it takes.</summary>
    [Fact]
    public void ASizedContouredMould_TakesTheFigureForItsWall()
    {
        var settings = MouldPreferences.Default with { Shape = MouldShapeType.Contoured };
        var mould = Assert.IsType<ContouredMouldDefinition>(settings.ToMouldDefinitionFor(Box()));

        Assert.Equal(15.9, mould.OffsetXY, 6);
    }

    /// <summary>Sizing changes the wall and base and nothing else the preferences describe.</summary>
    [Fact]
    public void ASizedMould_KeepsThePreferredTrough()
    {
        var settings = MouldPreferences.Default with
        {
            TroughHeight = 6.0f, TroughOffset = 4.0f, TroughShape = TroughShapeType.Channels
        };

        var mould = settings.ToMouldDefinitionFor(Box());

        Assert.Equal(6.0, mould.TroughHeight, 6);
        Assert.Equal(4.0, mould.TroughOffset, 6);
        Assert.Equal(TroughShapeType.Channels, mould.TroughShape);
    }

    /// <summary>
    /// With sizing off the mould is the one the preferences always described: the same definition
    /// whether or not a body is handed over.
    /// </summary>
    [Fact]
    public void WithSizingOff_TheMouldIsTheFixedOne()
    {
        var settings = MouldPreferences.Default with { SizeWallsFromBody = false };

        Assert.Equal(settings.ToMouldDefinition(), settings.ToMouldDefinitionFor(Box()));
        Assert.Equal(new ConcaveMouldDefinition(2.5, 5.0, 5.0), settings.ToMouldDefinitionFor(Box()));
    }

    private string EnsureTempFile(string name)
    {
        Directory.CreateDirectory(_tempDir);
        return Path.Combine(_tempDir, name);
    }
}
