using ReactiveUI;
using ThemeIntGallery.Commands;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// ViewModel for <see cref="MenuPage"/> tracking invoked commands across inline context menus,
/// right-click <see cref="AtomUI.Desktop.Controls.ContextMenu"/>, and desktop menu bars.
/// </summary>
public sealed class MenuPageViewModel : ShowCasePageViewModel
{
    private string _lastCommandText = "Last invoked command: None — select any menu or context menu item.";

    /// <summary>
    /// Gets the formatted description of the most recently invoked menu command.
    /// </summary>
    public string LastCommandText
    {
        get => _lastCommandText;
        private set => this.RaiseAndSetIfChanged(ref _lastCommandText, value);
    }

    /// <summary>
    /// Invokes a named menu command and updates <see cref="LastCommandText"/>.
    /// </summary>
    public RelayCommand<string> InvokeCommand { get; }

    public MenuPageViewModel(IScreen hostScreen)
        : base(hostScreen, MenuPage.Route)
    {
        InvokeCommand = new RelayCommand<string>(commandName =>
        {
            LastCommandText = $"Last invoked command: {commandName}";
        });
    }
}
