using AtomUI.Desktop.Controls;
using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace IntGallery.Features.ShowCases;

public partial class AlertsAndNotificationsPage : GalleryReactiveUserControl<ShowCasePageViewModel>
{
    public const string Route = "AlertsAndNotifications";

    private WindowNotificationManager? _notificationManager;
    private WindowMessageManager? _messageManager;

    public AlertsAndNotificationsPage()
    {
        InitializeComponent();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _notificationManager?.Dispose();
        _notificationManager = null;
        _messageManager?.Dispose();
        _messageManager = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void HandleShowNotificationClick(object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is null)
        {
            return;
        }

        _notificationManager ??= new WindowNotificationManager(topLevel) { MaxItems = 3 };
        _notificationManager.Show(new Notification(
            "Int Design Verification",
            "Theme tokens applied cleanly across desktop controls.",
            NotificationType.Information,
            expiration: TimeSpan.FromSeconds(3)));
    }

    private void HandleShowMessageClick(object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is null)
        {
            return;
        }

        _messageManager ??= new WindowMessageManager(topLevel) { MaxItems = 2 };
        _messageManager.Show(new Message(
            "Snapshot comparison passed (Δ ≤ 8).",
            MessageType.Success,
            expiration: TimeSpan.FromSeconds(2)));
    }
}
