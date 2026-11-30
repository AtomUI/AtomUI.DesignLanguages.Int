using ReactiveUI;
using ThemeIntGallery.Commands;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// ViewModel for <see cref="SplitButtonPage"/> tracking main-zone clicks and flyout menu invocations.
/// </summary>
public sealed class SplitButtonPageViewModel : ShowCasePageViewModel
{
    private string _lastActionText = "Last action: None — click the button body or dropdown arrow.";

    public string LastActionText
    {
        get => _lastActionText;
        private set => this.RaiseAndSetIfChanged(ref _lastActionText, value);
    }

    public RelayCommand<string> InvokePrimaryCommand { get; }
    public RelayCommand<string> InvokeFlyoutItemCommand { get; }

    public SplitButtonPageViewModel(IScreen hostScreen)
        : base(hostScreen, SplitButtonPage.Route)
    {
        InvokePrimaryCommand = new RelayCommand<string>(label =>
        {
            LastActionText = $"Last action: Primary button zone clicked ({label}).";
        });

        InvokeFlyoutItemCommand = new RelayCommand<string>(item =>
        {
            LastActionText = $"Last action: Flyout item '{item}' selected.";
        });
    }
}
