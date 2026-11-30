using AtomUI.Desktop.Controls;
using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using DesktopTextBlock = AtomUI.Desktop.Controls.TextBlock;

namespace ThemeIntGallery.Features.ShowCases;

public partial class AlertPage : GalleryReactiveUserControl<AlertPageViewModel>
{
    public const string Route = "Alert";

    private AlertPageViewModel? _subscribedViewModel;
    private CancellationTokenSource? _detachCancellation;
    private bool _isAttached;

    public AlertPage()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (_subscribedViewModel is not null)
        {
            _subscribedViewModel.ModalAlertRequested -= HandleModalAlertRequested;
            _subscribedViewModel = null;
        }

        if (ViewModel is not null)
        {
            _subscribedViewModel = ViewModel;
            _subscribedViewModel.ModalAlertRequested += HandleModalAlertRequested;
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _isAttached = true;
        _detachCancellation?.Dispose();
        _detachCancellation = new CancellationTokenSource();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _isAttached = false;
        _detachCancellation?.Cancel();
        _detachCancellation?.Dispose();
        _detachCancellation = null;

        if (_subscribedViewModel is not null)
        {
            _subscribedViewModel.ModalAlertRequested -= HandleModalAlertRequested;
            _subscribedViewModel = null;
        }

        base.OnDetachedFromVisualTree(e);
    }

    private void HandleModalAlertRequested(object? sender, ModalAlertRequest request)
    {
        _ = ShowModalAlertAsync(request);
    }

    private async Task ShowModalAlertAsync(ModalAlertRequest request)
    {
        if (!_isAttached || _detachCancellation is null)
        {
            return;
        }

        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is null)
        {
            return;
        }

        var token = _detachCancellation.Token;
        var content = new DesktopTextBlock
        {
            Text         = request.Message,
            TextWrapping = TextWrapping.Wrap
        };

        var options = new MessageBoxOptions
        {
            Title            = request.Title,
            Style            = request.Style,
            HostType         = DialogHostType.Overlay,
            MaxWidth         = 440,
            IsMaskClosable   = true,
            OkButtonText     = request.OkText,
            CancelButtonText = request.CancelText
        };

        try
        {
            var result = await MessageBox.ShowMessageBoxModalAsync(
                content,
                options: options,
                topLevel: topLevel,
                cancellationToken: token);

            if (_isAttached && !token.IsCancellationRequested)
            {
                ViewModel?.ReportModalResult(request.Title, result);
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            // View detached while modal was active.
        }
    }
}
