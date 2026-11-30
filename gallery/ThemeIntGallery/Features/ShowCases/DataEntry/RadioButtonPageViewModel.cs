using ReactiveUI;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// Per-theme radio button state for a single pane in <see cref="RadioButtonPage"/> so Light and Dark
/// panes remain mutually independent within the same visual root.
/// </summary>
public sealed class RadioThemeBoardViewModel : ReactiveObject
{
    private bool _isUnselectedChecked;
    private bool _isSelectedChecked = true;

    /// <summary>
    /// Initializes a new instance of the <see cref="RadioThemeBoardViewModel"/> class.
    /// </summary>
    public RadioThemeBoardViewModel(string activeGroupName, string disabledGroupName)
    {
        ActiveGroupName   = activeGroupName;
        DisabledGroupName = disabledGroupName;
    }

    /// <summary>
    /// Gets the active radio button group name for this theme pane.
    /// </summary>
    public string ActiveGroupName { get; }

    /// <summary>
    /// Gets the disabled radio button group name for this theme pane.
    /// </summary>
    public string DisabledGroupName { get; }

    /// <summary>
    /// Gets or sets whether the "Unselected" radio button is checked.
    /// </summary>
    public bool IsUnselectedChecked
    {
        get => _isUnselectedChecked;
        set => this.RaiseAndSetIfChanged(ref _isUnselectedChecked, value);
    }

    /// <summary>
    /// Gets or sets whether the "Selected" radio button is checked.
    /// </summary>
    public bool IsSelectedChecked
    {
        get => _isSelectedChecked;
        set => this.RaiseAndSetIfChanged(ref _isSelectedChecked, value);
    }

    /// <summary>
    /// Gets the unchecked state for the disabled sample radio button.
    /// </summary>
    public bool IsDisabledUnselectedChecked => false;

    /// <summary>
    /// Gets the checked state for the disabled sample radio button.
    /// </summary>
    public bool IsDisabledSelectedChecked => true;
}

/// <summary>
/// ViewModel for <see cref="RadioButtonPage"/> supplying isolated Light and Dark radio button states.
/// </summary>
public sealed class RadioButtonPageViewModel : ShowCasePageViewModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RadioButtonPageViewModel"/> class.
    /// </summary>
    public RadioButtonPageViewModel(IScreen hostScreen)
        : base(hostScreen, RadioButtonPage.Route)
    {
    }

    /// <summary>
    /// Gets the isolated radio button state for the Light showcase pane.
    /// </summary>
    public RadioThemeBoardViewModel LightRadioGroup { get; } = new("LightRadioState", "LightRadioDis");

    /// <summary>
    /// Gets the isolated radio button state for the Dark showcase pane.
    /// </summary>
    public RadioThemeBoardViewModel DarkRadioGroup { get; } = new("DarkRadioState", "DarkRadioDis");
}
