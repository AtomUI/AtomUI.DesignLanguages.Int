using AtomUI.Desktop.Controls;
using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia.Interactivity;

namespace ThemeIntGallery.Features.ShowCases;

public partial class LinkPage : GalleryReactiveUserControl<LinkPageViewModel>
{
    public const string Route = "Link";

    public LinkPage()
    {
        InitializeComponent();
    }

    private void HandleNotificationCardClosed(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is not null && sender is NotificationCard { DataContext: LinkNotificationExampleItem item })
        {
            ViewModel.DismissNotification(item);
        }
    }
}
