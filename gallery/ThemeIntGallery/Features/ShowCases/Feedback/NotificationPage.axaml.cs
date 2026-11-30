using AtomUI.Desktop.Controls;
using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace ThemeIntGallery.Features.ShowCases;

public partial class NotificationPage : GalleryReactiveUserControl<NotificationPageViewModel>
{
    public const string Route = "Notification";

    private NotificationPageViewModel? _subscribedViewModel;
    private WindowNotificationManager? _notificationManager;
    private WindowMessageManager? _messageManager;

    public NotificationPage()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (_subscribedViewModel is not null)
        {
            _subscribedViewModel.ToastRequested -= HandleToastRequested;
            _subscribedViewModel = null;
        }

        if (ViewModel is not null)
        {
            _subscribedViewModel = ViewModel;
            _subscribedViewModel.ToastRequested += HandleToastRequested;
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_subscribedViewModel is not null)
        {
            _subscribedViewModel.ToastRequested -= HandleToastRequested;
            _subscribedViewModel = null;
        }

        _notificationManager?.Dispose();
        _notificationManager = null;
        _messageManager?.Dispose();
        _messageManager = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void HandlePreviewCardClosed(object? sender, RoutedEventArgs e)
    {
        if (sender is NotificationCard { DataContext: NotificationSampleItem item })
        {
            item.OwnerStack.Dismiss(item);
        }
    }

    private void HandleToastRequested(object? sender, NotificationToastRequest request)
    {
        ShowMessage(request.Content, request.Type);
    }

    private void ShowNotification(string title, string content, NotificationType type)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is null)
        {
            return;
        }

        _notificationManager ??= new WindowNotificationManager(topLevel) { MaxItems = 3 };
        _notificationManager.Show(new Notification(
            title,
            content,
            type,
            expiration: TimeSpan.FromSeconds(3)));
    }

    private void ShowMessage(string content, MessageType type)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is null)
        {
            return;
        }

        _messageManager ??= new WindowMessageManager(topLevel) { MaxItems = 3 };
        _messageManager.Show(new Message(
            content,
            type,
            expiration: TimeSpan.FromSeconds(2)));
    }

    private void HandleShowInfoNotificationClick(object? sender, RoutedEventArgs e) =>
        ShowNotification(
            "Int Design Verification",
            "Theme tokens applied cleanly across desktop controls.",
            NotificationType.Information);

    private void HandleShowSuccessNotificationClick(object? sender, RoutedEventArgs e) =>
        ShowNotification(
            "Build Succeeded",
            "All Int theme packages compiled with zero warnings.",
            NotificationType.Success);

    private void HandleShowWarningNotificationClick(object? sender, RoutedEventArgs e) =>
        ShowNotification(
            "Compact Density Active",
            "Verify minimum readable touch and pointer heights.",
            NotificationType.Warning);

    private void HandleShowErrorNotificationClick(object? sender, RoutedEventArgs e) =>
        ShowNotification(
            "Token Contract Mismatch",
            "Inspect upstream AtomUI 6.3.1 token schema checksums.",
            NotificationType.Error);

    private void HandleShowInfoMessageClick(object? sender, RoutedEventArgs e) =>
        ShowMessage("Theme switched to JetBrains Int UI.", MessageType.Information);

    private void HandleShowSuccessMessageClick(object? sender, RoutedEventArgs e) =>
        ShowMessage("Snapshot comparison passed (Δ ≤ 8).", MessageType.Success);

    private void HandleShowWarningMessageClick(object? sender, RoutedEventArgs e) =>
        ShowMessage("Two optional packages are not installed.", MessageType.Warning);

    private void HandleShowErrorMessageClick(object? sender, RoutedEventArgs e) =>
        ShowMessage("Unable to connect to local diagnostic port.", MessageType.Error);
}
