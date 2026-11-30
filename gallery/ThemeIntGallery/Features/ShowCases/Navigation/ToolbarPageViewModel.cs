using ReactiveUI;
using ThemeIntGallery.Commands;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// ViewModel for <see cref="ToolbarPage"/> managing toolbar action feedback and scope selection.
/// </summary>
public sealed class ToolbarPageViewModel : ShowCasePageViewModel
{
    private string _activeScope = "Scope: All";
    private string _lastActionText = "Click any toolbar action, scope dropdown, or tool window button.";

    public string ActiveScope
    {
        get => _activeScope;
        private set => this.RaiseAndSetIfChanged(ref _activeScope, value);
    }

    public string LastActionText
    {
        get => _lastActionText;
        private set => this.RaiseAndSetIfChanged(ref _lastActionText, value);
    }

    public RelayCommand<string> InvokeActionCommand { get; }
    public RelayCommand<string> SelectScopeCommand { get; }

    public ToolbarPageViewModel(IScreen hostScreen)
        : base(hostScreen, ToolbarPage.Route)
    {
        InvokeActionCommand = new RelayCommand<string>(action =>
        {
            LastActionText = $"Toolbar action triggered: {action}";
        });

        SelectScopeCommand = new RelayCommand<string>(scope =>
        {
            ActiveScope    = $"Scope: {scope}";
            LastActionText = $"Filter scope changed to {scope}.";
        });
    }
}
