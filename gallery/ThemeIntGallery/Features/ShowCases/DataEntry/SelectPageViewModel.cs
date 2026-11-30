using ReactiveUI;
using ThemeIntGallery.Commands;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// Per-pane theme metadata for the default <see cref="SelectPage"/> dropdown showcase.
/// </summary>
public sealed record SelectThemeSpecimen(string ThemeLabel);

/// <summary>
/// Interactive branch selector state for a single pane of the toolbar dropdown showcase.
/// </summary>
public sealed class ToolbarBranchDropdownViewModel : ReactiveObject
{
    private string _selectedBranch = "release/6.0";

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolbarBranchDropdownViewModel"/> class.
    /// </summary>
    public ToolbarBranchDropdownViewModel()
    {
        SelectBranchCommand = new RelayCommand<string>(branch => SelectedBranch = branch);
    }

    /// <summary>
    /// Gets or sets the active branch name.
    /// </summary>
    public string SelectedBranch
    {
        get => _selectedBranch;
        set
        {
            if (!string.Equals(_selectedBranch, value, StringComparison.Ordinal))
            {
                this.RaiseAndSetIfChanged(ref _selectedBranch, value);
                this.RaisePropertyChanged(nameof(ButtonText));
            }
        }
    }

    /// <summary>
    /// Gets the formatted toolbar button label.
    /// </summary>
    public string ButtonText => $"Branch: {_selectedBranch}";

    /// <summary>
    /// Gets the command that updates <see cref="SelectedBranch"/>.
    /// </summary>
    public RelayCommand<string> SelectBranchCommand { get; }
}

/// <summary>
/// ViewModel for <see cref="SelectPage"/> providing isolated Light and Dark dropdown showcases.
/// </summary>
public sealed class SelectPageViewModel : ShowCasePageViewModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SelectPageViewModel"/> class.
    /// </summary>
    public SelectPageViewModel(IScreen hostScreen)
        : base(hostScreen, SelectPage.Route)
    {
    }

    /// <summary>
    /// Gets the Light pane specimen for the default dropdown showcase.
    /// </summary>
    public SelectThemeSpecimen LightDropdown { get; } = new("Int UI Light");

    /// <summary>
    /// Gets the Dark pane specimen for the default dropdown showcase.
    /// </summary>
    public SelectThemeSpecimen DarkDropdown { get; } = new("Int UI Dark");

    /// <summary>
    /// Gets the Light pane branch toolbar state.
    /// </summary>
    public ToolbarBranchDropdownViewModel LightBranchToolbar { get; } = new();

    /// <summary>
    /// Gets the Dark pane branch toolbar state.
    /// </summary>
    public ToolbarBranchDropdownViewModel DarkBranchToolbar { get; } = new();
}
