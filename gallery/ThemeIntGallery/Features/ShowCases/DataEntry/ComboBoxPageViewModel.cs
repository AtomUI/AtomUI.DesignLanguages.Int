using ReactiveUI;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// Per-pane selection state for the dual-theme <see cref="ComboBoxPage"/> showcase.
/// </summary>
public sealed class ComboBoxThemeBoardViewModel : ReactiveObject
{
    private int _selectedThemeIndex;

    /// <summary>
    /// Initializes a new instance of the <see cref="ComboBoxThemeBoardViewModel"/> class.
    /// </summary>
    public ComboBoxThemeBoardViewModel(int initialThemeIndex)
    {
        _selectedThemeIndex = initialThemeIndex;
    }

    /// <summary>
    /// Gets or sets the selected theme item index for this pane.
    /// </summary>
    public int SelectedThemeIndex
    {
        get => _selectedThemeIndex;
        set => this.RaiseAndSetIfChanged(ref _selectedThemeIndex, value);
    }
}

/// <summary>
/// ViewModel for <see cref="ComboBoxPage"/> providing isolated Light and Dark pane states.
/// </summary>
public sealed class ComboBoxPageViewModel : ShowCasePageViewModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ComboBoxPageViewModel"/> class.
    /// </summary>
    public ComboBoxPageViewModel(IScreen hostScreen)
        : base(hostScreen, ComboBoxPage.Route)
    {
    }

    /// <summary>
    /// Gets the Light pane state initialized to "Int UI Light".
    /// </summary>
    public ComboBoxThemeBoardViewModel LightBoard { get; } = new(0);

    /// <summary>
    /// Gets the Dark pane state initialized to "Int UI Dark".
    /// </summary>
    public ComboBoxThemeBoardViewModel DarkBoard { get; } = new(1);
}
