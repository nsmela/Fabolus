using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Fabolus.Core.Features.Orientation;
using Fabolus.Core.Features.Transforms;
using Fabolus.Core.Geometry;
using Fabolus.Core.Geometry.Metadata;
using Fabolus.Wpf.Common;
using Fabolus.Wpf.Features.AppPreferences;
using Fabolus.Wpf.Features.Main;
using Fabolus.Wpf.Features.Viewport;
using System.Collections.ObjectModel;
using System.Numerics;
using System.Windows.Media.Media3D;

namespace Fabolus.Wpf.Features.Rotatation;
public partial class RotateViewModel : ObservableObject, IViewState {
    private readonly IAlertDialog _alert;
    private readonly IGeometryEngine _engine;
    private readonly IMessenger _messenger;
    private readonly BusyIndicator _busy;
    private readonly RotateSceneManager _sceneManager;

    private readonly TransformMesh _transformsFeature;
    private readonly SuggestOrientation _suggestFeature;

    private Workspace Workspace { get; set; } = Workspace.CreateEmpty();
    public Workspace CurrentWorkspace => Workspace;

    // The mesh on screen: the active mesh as it was before any mould was cut. The scene manager
    // draws it and suggested orientations are measured on it, so the figures offered are for
    // exactly what is being looked at.
    private IMesh? _stageMesh;

    private bool _isLocked = false;

    /// <summary>
    /// True while a rotation is being applied or cleared.
    /// </summary>
    /// <remarks>
    /// The sliders and their hover ring are suppressed for the duration. The rotation is applied
    /// off the UI thread, so the panel stays live while it runs - and a temp rotation or an axis
    /// ring shown now would be drawn against a mesh that is in the middle of being replaced, on
    /// top of a rotation the user has already committed.
    /// </remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsRotationEnabled))]
    private bool _isRotating;

    /// <summary>The inverse of <see cref="IsRotating"/>, for the sliders to bind IsEnabled to.</summary>
    public bool IsRotationEnabled => !IsRotating;

    [ObservableProperty] private float _xAxisAngle;
    [ObservableProperty] private float _yAxisAngle;
    [ObservableProperty] private float _zAxisAngle;

    partial void OnXAxisAngleChanged(float value) => SendTempRotation(Vector3.UnitX, value);
    partial void OnYAxisAngleChanged(float value) => SendTempRotation(Vector3.UnitY, value);
    partial void OnZAxisAngleChanged(float value) => SendTempRotation(Vector3.UnitZ, value);

    // Seeded from app preferences on every activation (see ActivateAsync). The values here are
    // only what a design-time instance shows, and are kept in step with the shipped defaults.
    [ObservableProperty] private float _warningAngle = 45.0f;
    [ObservableProperty] private float _criticalAngle = 65.0f;

    partial void OnWarningAngleChanged(float value) => SendOverhangSettings();
    partial void OnCriticalAngleChanged(float value) => SendOverhangSettings();

    // ---- Suggested orientations ----------------------------------------

    /// <summary>
    /// The bolus as it stands, then the orientations suggested for it, best first. Empty until
    /// they are asked for, and again as soon as the mesh or the thresholds they were measured
    /// against change.
    /// </summary>
    public ObservableCollection<OrientationChoice> Suggestions { get; } = [];

    [ObservableProperty] private bool _hasSuggestions;

    /// <summary>
    /// The row being previewed. Choosing one turns the mesh on screen that way without committing
    /// it; the row for the bolus as it stands turns it back.
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ApplySuggestionCommand))]
    private OrientationChoice? _selectedSuggestion;

    /// <summary>What the user should know about the suggestions as a whole. Empty when there is nothing to say.</summary>
    [ObservableProperty] private string _suggestionNote = string.Empty;

    /// <summary>Whether <see cref="SuggestionNote"/> is bad news rather than a remark.</summary>
    [ObservableProperty] private bool _suggestionNoteIsWarning;

    partial void OnSelectedSuggestionChanged(OrientationChoice? value) {
        if (_isLocked) return;

        ZeroSliders();
        PreviewSuggestion(value);
    }

    /// <summary>How solid the mesh is drawn, in percent. Lower lets the bed and axes show through.</summary>
    [ObservableProperty] private float _meshOpacity = RotationPreferences.Default.MeshOpacity;

    partial void OnMeshOpacityChanged(float value) => _sceneManager.SetMeshOpacity(value / 100f);

    // ---- Slider bounds -------------------------------------------------
    // Bound by the view rather than hardcoded in it, so the range a value can be given here is
    // the same one its preference is validated against. The two used to be separate literals
    // that had drifted apart, which let a user pick a default the tool would not accept - or
    // set a value in the tool that no default could express.

    public double OverhangAngleMinimum => RotationPreferences.Ranges.OverhangAngleMin;
    public double OverhangAngleMaximum => RotationPreferences.Ranges.OverhangAngleMax;

    /// <summary>How close the two thumbs may come. The pair is rejected below this.</summary>
    public double OverhangMinimumGap => RotationPreferences.Ranges.OverhangMinGap;

    public double MeshOpacityMinimum => RotationPreferences.Ranges.MeshOpacityMin;
    public double MeshOpacityMaximum => RotationPreferences.Ranges.MeshOpacityMax;

    private void ResetValues() {
        ZeroSliders();

        _sceneManager.ApplyTempRotation(new Vector3D(0, 0 ,0), 0.0f);
    }

    private void ZeroSliders() {
        _isLocked = true;

        //setting slider values
        XAxisAngle = 0.0f;
        YAxisAngle = 0.0f;
        ZAxisAngle = 0.0f;
        _isLocked = false;
    }

    public ISceneManager SceneManager => _sceneManager;


    public RotateViewModel(IMessenger messenger, IAlertDialog alert, IGeometryEngine engine) {
        _messenger = messenger;
        _busy = new BusyIndicator(messenger);
        _alert = alert;
        _engine = engine;

        _sceneManager = new RotateSceneManager(_engine, _messenger);
        _transformsFeature = new TransformMesh(_engine);
        _suggestFeature = new SuggestOrientation(_engine);
    }

    public RotateViewModel() : this(WeakReferenceMessenger.Default, new AlertDialog(), GeometryEngine.BspGeometryEngine.Create()) { }

    public async Task ActivateAsync(Workspace workspace) {
        LoadPreferences();

        // Seed the gradient from the current slider values before the first render,
        // so the initial frame matches the warning/critical thresholds. The scene
        // manager skips rendering here because it has no mesh yet.
        _sceneManager.SetOverhangs(WarningAngle, CriticalAngle);
        _sceneManager.SetMeshOpacity(MeshOpacity / 100f);

        // The info panel is already empty: MainViewModel clears it as each view is swapped in,
        // and this view publishes nothing to it.
        await UpdateWorkspaceAsync(workspace);
    }

    public Task<Workspace> DeactivateAsync() {
        _stageMesh = null;
        _sceneManager.ReleaseMesh();
        return Task.FromResult(Workspace);
    }

    private void SendTempRotation(Vector3 axis, float degrees) {
        if (_isLocked || IsRotating) return;

        // A slider takes the preview over from whichever suggestion was showing. The row is
        // deselected rather than left lit beside a mesh that is no longer turned its way.
        DeselectSuggestion();

        // process the value
        _sceneManager.ApplyTempRotation(new Vector3D(axis.X, axis.Y, axis.Z), degrees);
    }

    private void SendOverhangSettings() {
        // The suggestions were measured against the thresholds as they were, and their red and
        // yellow figures would no longer be what is red and yellow on the mesh.
        ClearSuggestions();

        _sceneManager.SetOverhangs(WarningAngle, CriticalAngle);
    }

    private void PreviewSuggestion(OrientationChoice? choice) {
        if (choice is null || choice.IsCurrent || choice.Candidate.IsCurrent) {
            _sceneManager.ApplyTempRotation(new Vector3D(0, 0, 0), 0.0f);
            return;
        }

        var axis = choice.Candidate.RotationAxis;
        var degrees = choice.Candidate.RotationRadians * 180.0 / Math.PI;
        _sceneManager.ApplyTempRotation(new Vector3D(axis.X, axis.Y, axis.Z), (float)degrees);
    }

    // Drops the selection without touching what is on screen, for a caller about to draw
    // something else there.
    private void DeselectSuggestion() {
        if (SelectedSuggestion is null) return;

        var wasLocked = _isLocked;
        _isLocked = true;
        SelectedSuggestion = null;
        _isLocked = wasLocked;
    }

    /// <summary>
    /// Empties the table, and takes down the preview if one of its rows was showing.
    /// </summary>
    /// <param name="redraw">
    /// False when the caller is about to reset the preview and redraw the mesh itself, which
    /// spares a dense scan being drawn twice.
    /// </param>
    private void ClearSuggestions(bool redraw = true) {
        if (!HasSuggestions) return;

        var wasPreviewing = SelectedSuggestion is not null;
        DeselectSuggestion();

        Suggestions.Clear();
        HasSuggestions = false;
        SuggestionNote = string.Empty;
        SuggestionNoteIsWarning = false;

        if (wasPreviewing && redraw) {
            _sceneManager.ApplyTempRotation(new Vector3D(0, 0, 0), 0.0f);
        }
    }

    /// <summary>
    /// Takes the overhang thresholds and mesh opacity from app preferences, re-read each activation
    /// so a change made in the preferences window applies without restarting. Falls back to this
    /// view model's own defaults when the store cannot be reached, as in the design-time constructor.
    ///
    /// Critical is assigned first: the range slider will not let the lower thumb cross the
    /// upper one, so raising the ceiling before the floor keeps a preferred pair higher than
    /// the current one from being clamped. A stored pair that is inverted or too close together
    /// is dropped entirely, since neither half of it describes a usable gradient on its own.
    /// </summary>
    private void LoadPreferences() {
        var prefs = _messenger.GetSection(RotationPreferences.Default).Clamped();
        CriticalAngle = prefs.OverhangCriticalAngle;
        WarningAngle = prefs.OverhangWarningAngle;
        MeshOpacity = prefs.MeshOpacity;
    }

    // The scene manager only ever renders the active mesh, so that's all it gets -
    // the Workspace itself stays here in the view model.
    private async Task UpdateWorkspaceAsync(Workspace workspace) {
        Workspace = workspace;

        var activeMeshResult = Workspace.GetActiveMesh();
        if (activeMeshResult.IsFailure) return;
        var activeMesh = activeMeshResult.Value;

        var recordResult = Workspace.GetActiveRecord();
        if (recordResult.IsFailure) return;
        var record = recordResult.Value;

        // GetMeshAtStage always returns an owned mesh (the view shows the model as it was
        // before any mould was cut); the scene manager takes ownership of it, since it
        // re-renders the mesh on every temp-rotation/overhang change.
        var stageResult = await Task.Run(() => CommandReplay.GetMeshAtStage(_engine, activeMesh, record, CommandPriority.Transform));
        if (stageResult.IsFailure) return;

        // Whatever was suggested was suggested for the mesh as it stood. Everything that replaces
        // the mesh with a preview showing resets the preview itself straight after.
        ClearSuggestions(redraw: false);

        _stageMesh = stageResult.Value;
        _sceneManager.UpdateMesh(stageResult.Value);
    }

    private void ShowAxisRotation(Vector3 axis) {
        // Hovering a slider while the rotation is being applied must not raise the ring. The
        // sliders are disabled for the duration, but the hover commands are reachable on their
        // own, so the rule lives here rather than only in the view.
        if (IsRotating) return;

        _sceneManager.ShowAxisRotation(axis);
    }

    /// <summary>
    /// Takes the axis ring down and holds off the sliders for as long as the scope is held.
    /// </summary>
    /// <remarks>
    /// A drag finishes with the pointer still over the slider, so the ring is up at the moment
    /// the rotation is committed. Left alone it would hang over the mesh for the whole rebuild.
    /// </remarks>
    private RotatingScope Rotating() => new(this);

    private readonly struct RotatingScope : IDisposable {
        private readonly RotateViewModel _owner;

        public RotatingScope(RotateViewModel owner) {
            _owner = owner;
            owner._sceneManager.ShowAxisRotation(Vector3.Zero);
            owner.IsRotating = true;
        }

        public void Dispose() => _owner.IsRotating = false;
    }

    [RelayCommand] public void ShowAxisXRotation() => ShowAxisRotation(Vector3.UnitX);
    [RelayCommand] public void ShowAxisYRotation() => ShowAxisRotation(Vector3.UnitY);
    [RelayCommand] public void ShowAxisZRotation() => ShowAxisRotation(Vector3.UnitZ);
    [RelayCommand] public void HideAxisRotation() => ShowAxisRotation(Vector3.Zero);

    [RelayCommand]
    public async Task SaveAxisRotationAsync() {
        //which axis?
        Vector3 axis;
        float degrees;
        if (XAxisAngle != 0) {
            degrees = XAxisAngle;
            axis = Vector3.UnitX;
        } else if (YAxisAngle != 0) {
            degrees = YAxisAngle;
            axis = Vector3.UnitY;
        } else if (ZAxisAngle != 0) {
            degrees = ZAxisAngle;
            axis = Vector3.UnitZ;
        } else {
            return;
        }

        // The overlay covers the rotation itself, not just the re-render after it: transforming
        // every vertex of a large bolus is the quarter-second here, and it used to run on the UI
        // thread before the flag went up.
        using var busy = _busy.Enter();
        using var rotating = Rotating();

        var workspace = Workspace;
        var radians = degrees * (float)(Math.PI / 180.0f);
        var result = await Task.Run(() => _transformsFeature.Rotate(
            workspace,
            workspace.ActiveMeshId,
            radians,
            axis));

        if (result.IsFailure) {
            _alert.ShowError(result.Error.Description);
            return;
        }

        await UpdateWorkspaceAsync(result.Value);

        ResetValues();
    }

    [RelayCommand]
    public async Task ClearRotationsAsync() {
        // Reverting the rotation replays the command list, which costs the same as applying it -
        // and this path had no overlay at all.
        using var busy = _busy.Enter();
        using var rotating = Rotating();

        var workspace = Workspace;
        var result = await Task.Run(() => _transformsFeature.ClearRotation(workspace, workspace.ActiveMeshId));

        if (result.IsFailure) {
            _alert.ShowError(result.Error.Description);
            return;
        }

        await UpdateWorkspaceAsync(result.Value);

        ResetValues();
    }

    /// <summary>
    /// Looks for the ways up that would print and cast best, and lists them beside the bolus as
    /// it stands. The best is previewed straight away; nothing is turned until one is applied.
    /// </summary>
    [RelayCommand]
    public async Task SuggestOrientationsAsync() {
        var mesh = _stageMesh;
        if (mesh is null) return;

        // A few hundred directions are measured, which is a few seconds on a dense scan.
        using var busy = _busy.Enter();
        using var rotating = Rotating();

        ClearSuggestions(redraw: false);
        ResetValues();

        // Scored by the thresholds the mesh is coloured by and the pocket depth channels are
        // placed by, so a figure in the table is the same thing the user sees elsewhere.
        var settings = OrientationSettings.Default with {
            WarningAngleDegrees = WarningAngle,
            CriticalAngleDegrees = CriticalAngle,
            PocketDepth = _messenger.GetSection(PrintBedPreferences.Default).PocketDepth,
        };

        var result = await Task.Run(() => _suggestFeature.Execute(mesh, settings));
        if (result.IsFailure) {
            _alert.ShowError(result.Error.Description);
            return;
        }

        // The view was left, or the mesh replaced, while the directions were being measured.
        if (!ReferenceEquals(mesh, _stageMesh)) return;

        ShowSuggestions(result.Value);
    }

    private void ShowSuggestions(OrientationSuggestions found) {
        var current = OrientationChoice.Current(found.Current);
        Suggestions.Add(current);

        // The bolus as it stands already has its row. When nothing found is worth turning it for,
        // saying so is clearer than listing it a second time under a number.
        var number = 1;
        foreach (var candidate in found.Candidates) {
            if (candidate.IsCurrent) continue;

            Suggestions.Add(OrientationChoice.Suggested(number++, candidate));
        }

        var best = found.Candidates.Count > 0 ? found.Candidates[0] : found.Current;
        if (!found.IslandFree) {
            SuggestionNote = "No way up is free of islands. These have the fewest.";
            SuggestionNoteIsWarning = true;
        } else if (best.IsCurrent) {
            SuggestionNote = "The bolus already stands well: nothing found is meaningfully better.";
        }

        HasSuggestions = true;
        SelectedSuggestion = best.IsCurrent ? current : Suggestions.FirstOrDefault(choice => !choice.IsCurrent) ?? current;
    }

    private bool CanApplySuggestion() => SelectedSuggestion is { IsCurrent: false };

    /// <summary>Turns the bolus the way the selected suggestion stands, as a rotation like any other.</summary>
    [RelayCommand(CanExecute = nameof(CanApplySuggestion))]
    public async Task ApplySuggestionAsync() {
        if (SelectedSuggestion is not { IsCurrent: false } choice) return;

        using var busy = _busy.Enter();
        using var rotating = Rotating();

        var workspace = Workspace;
        var axis = choice.Candidate.RotationAxis;
        var radians = (float)choice.Candidate.RotationRadians;
        var result = await Task.Run(() => _transformsFeature.Rotate(
            workspace,
            workspace.ActiveMeshId,
            radians,
            axis));

        if (result.IsFailure) {
            _alert.ShowError(result.Error.Description);
            return;
        }

        // Replaces the mesh, which clears the table: its directions were in the old frame.
        await UpdateWorkspaceAsync(result.Value);

        ResetValues();
    }
}
