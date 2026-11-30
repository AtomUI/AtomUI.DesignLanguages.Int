using AtomUI;
using ReactiveUI;
using ThemeIntGallery.Commands;
using ThemeIntGallery.Features.ShowCases;

namespace ThemeIntGallery.Features.Foundations;

/// <summary>
/// ViewModel for <see cref="SpacingPage"/> providing interactive control height preview and active theme telemetry.
/// </summary>
public sealed class SpacingPageViewModel : ShowCasePageViewModel
{
    private const string DefaultProjectName = "Project name";

    private string _projectName = DefaultProjectName;
    private int _selectedDensityIndex;
    private SizeType _previewSizeType = SizeType.Middle;
    private string _actionFeedback = "Choose Default (28) or Compact (24) and click Apply to preview control height alignment.";
    private string _activeThemeSummary = string.Empty;

    /// <summary>
    /// Initializes a new instance of the <see cref="SpacingPageViewModel"/> class.
    /// </summary>
    public SpacingPageViewModel(IScreen hostScreen)
        : base(hostScreen, SpacingPage.Route)
    {
        ApplyCommand  = new RelayCommand(ApplyDensityPreview);
        CancelCommand = new RelayCommand(ResetDensityPreview);
    }

    /// <summary>
    /// Gets or sets the sample project name text in the alignment bar.
    /// </summary>
    public string ProjectName
    {
        get => _projectName;
        set => this.RaiseAndSetIfChanged(ref _projectName, value);
    }

    /// <summary>
    /// Gets or sets the selected density index (0 = Default 28 DIP, 1 = Compact 24 DIP).
    /// </summary>
    public int SelectedDensityIndex
    {
        get => _selectedDensityIndex;
        set => this.RaiseAndSetIfChanged(ref _selectedDensityIndex, value);
    }

    /// <summary>
    /// Gets the applied <see cref="SizeType"/> rendered on the alignment preview controls.
    /// </summary>
    public SizeType PreviewSizeType
    {
        get => _previewSizeType;
        private set => this.RaiseAndSetIfChanged(ref _previewSizeType, value);
    }

    /// <summary>
    /// Gets the live status feedback for the alignment bar actions.
    /// </summary>
    public string ActionFeedback
    {
        get => _actionFeedback;
        private set => this.RaiseAndSetIfChanged(ref _actionFeedback, value);
    }

    /// <summary>
    /// Gets or sets the live active theme summary updated by the view from the AtomUI theme manager.
    /// </summary>
    public string ActiveThemeSummary
    {
        get => _activeThemeSummary;
        set => this.RaiseAndSetIfChanged(ref _activeThemeSummary, value);
    }

    /// <summary>
    /// Gets the command that applies the selected density preview to the alignment row.
    /// </summary>
    public RelayCommand ApplyCommand { get; }

    /// <summary>
    /// Gets the command that restores default project name and 28 DIP alignment preview.
    /// </summary>
    public RelayCommand CancelCommand { get; }

    private void ApplyDensityPreview()
    {
        var isCompact = SelectedDensityIndex == 1;
        PreviewSizeType = isCompact ? SizeType.Small : SizeType.Middle;
        var label = isCompact ? "Compact (24 DIP)" : "Default (28 DIP)";
        ActionFeedback = $"Applied {label} preview for \"{ProjectName}\".";
    }

    private void ResetDensityPreview()
    {
        ProjectName          = DefaultProjectName;
        SelectedDensityIndex = 0;
        PreviewSizeType      = SizeType.Middle;
        ActionFeedback       = "Reset preview controls to Default (28 DIP).";
    }
}
