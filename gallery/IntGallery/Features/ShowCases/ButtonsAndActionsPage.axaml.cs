using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia.Interactivity;
using DesktopButton = AtomUI.Desktop.Controls.Button;

namespace IntGallery.Features.ShowCases;

public partial class ButtonsAndActionsPage : GalleryReactiveUserControl<ShowCasePageViewModel>
{
    public const string Route = "ButtonsAndActions";

    public ButtonsAndActionsPage()
    {
        InitializeComponent();
    }

    private void HandleToggleLoadingClick(object? sender, RoutedEventArgs e)
    {
        if (sender is DesktopButton button)
        {
            button.IsLoading = !button.IsLoading;
        }
    }
}
