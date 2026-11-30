using ReactiveUI;
using ThemeIntGallery.Commands;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// ViewModel for <see cref="SeparatorPage"/> tracking live clicks from the toolbar strip and inline links.
/// </summary>
public sealed class SeparatorPageViewModel : ShowCasePageViewModel
{
    private string _actionStatusText = "Click any toolbar action or inline link to test separator-divided controls.";

    /// <summary>
    /// Initializes a new instance of the <see cref="SeparatorPageViewModel"/> class.
    /// </summary>
    public SeparatorPageViewModel(IScreen hostScreen)
        : base(hostScreen, SeparatorPage.Route)
    {
        InvokeActionCommand = new RelayCommand<string>(action => ActionStatusText = action);
    }

    /// <summary>
    /// Gets the feedback text reflecting the last triggered toolbar button or inline link.
    /// </summary>
    public string ActionStatusText
    {
        get => _actionStatusText;
        private set => this.RaiseAndSetIfChanged(ref _actionStatusText, value);
    }

    /// <summary>
    /// Gets the command invoked when a toolbar button or inline link is clicked.
    /// </summary>
    public RelayCommand<string> InvokeActionCommand { get; }
}
