using ReactiveUI;
using ThemeIntGallery.Commands;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// ViewModel for <see cref="DropdownButtonPage"/> tracking selected dropdown menu items.
/// </summary>
public sealed class DropdownButtonPageViewModel : ShowCasePageViewModel
{
    private string _selectedActionText = "Last dropdown action: None — open any menu above.";
    private string _activeBranch = "main";

    public string SelectedActionText
    {
        get => _selectedActionText;
        private set => this.RaiseAndSetIfChanged(ref _selectedActionText, value);
    }

    public string ActiveBranch
    {
        get => _activeBranch;
        private set => this.RaiseAndSetIfChanged(ref _activeBranch, value);
    }

    public RelayCommand<string> SelectActionCommand { get; }
    public RelayCommand<string> SelectBranchCommand { get; }

    public DropdownButtonPageViewModel(IScreen hostScreen)
        : base(hostScreen, DropdownButtonPage.Route)
    {
        SelectActionCommand = new RelayCommand<string>(action =>
        {
            SelectedActionText = $"Last dropdown action: {action}";
        });

        SelectBranchCommand = new RelayCommand<string>(branch =>
        {
            ActiveBranch       = branch;
            SelectedActionText = $"Switched branch dropdown to '{branch}'.";
        });
    }
}
