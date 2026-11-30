using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia.Interactivity;

namespace ThemeIntGallery.Features.ShowCases;

public partial class PopupPage : GalleryReactiveUserControl<PopupPageViewModel>
{
    public const string Route = "Popup";

    public PopupPage()
    {
        InitializeComponent();
    }

    private void HandleForcePushConfirmed(object? sender, RoutedEventArgs e)
    {
        ViewModel?.ConfirmForcePushCommand.Execute();
    }

    private void HandleForcePushCancelled(object? sender, RoutedEventArgs e)
    {
        ViewModel?.CancelForcePushCommand.Execute();
    }
}
