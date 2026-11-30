using ReactiveUI;
using ThemeIntGallery.Commands;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// ViewModel for <see cref="BreadcrumbPage"/> tracking the most recently clicked navigation segment.
/// </summary>
public sealed class BreadcrumbPageViewModel : ShowCasePageViewModel
{
    private string _selectedSegmentText = "Selected segment: None — click any breadcrumb segment above.";

    public string SelectedSegmentText
    {
        get => _selectedSegmentText;
        private set => this.RaiseAndSetIfChanged(ref _selectedSegmentText, value);
    }

    public RelayCommand<string> SelectSegmentCommand { get; }

    public BreadcrumbPageViewModel(IScreen hostScreen)
        : base(hostScreen, BreadcrumbPage.Route)
    {
        SelectSegmentCommand = new RelayCommand<string>(segment =>
        {
            SelectedSegmentText = $"Selected segment: {segment}";
        });
    }
}
