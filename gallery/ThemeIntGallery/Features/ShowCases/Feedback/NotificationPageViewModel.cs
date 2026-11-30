using System.Collections.ObjectModel;
using AtomUI.Desktop.Controls;
using ReactiveUI;
using ThemeIntGallery.Commands;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// Declarative data model for a live <see cref="NotificationCard"/> rendered inside <see cref="NotificationPage"/>.
/// </summary>
public sealed class NotificationSampleItem
{
    public NotificationBalloonStackViewModel OwnerStack { get; }
    public NotificationType Type { get; }
    public string Title { get; }
    public string Description { get; }
    public string ActionText { get; }
    public RelayCommand InvokeActionCommand { get; }

    public NotificationSampleItem(
        NotificationBalloonStackViewModel ownerStack,
        NotificationType type,
        string title,
        string description,
        string actionText,
        string feedbackMessage,
        Action<string, MessageType> onInvoke)
    {
        OwnerStack  = ownerStack;
        Type        = type;
        Title       = title;
        Description = description;
        ActionText  = actionText;
        InvokeActionCommand = new RelayCommand(() =>
        {
            var messageType = type switch
            {
                NotificationType.Error   => MessageType.Error,
                NotificationType.Warning => MessageType.Warning,
                NotificationType.Success => MessageType.Success,
                _                        => MessageType.Information
            };
            onInvoke(feedbackMessage, messageType);
        });
    }
}

/// <summary>
/// Holds one independent stack (Light or Dark) of dismissible <see cref="NotificationSampleItem"/> cards.
/// </summary>
public sealed class NotificationBalloonStackViewModel : ReactiveObject
{
    private readonly string _themeLabel;
    private readonly Action<string, MessageType> _onActionInvoked;
    private readonly Action<string> _onDismissed;

    public ObservableCollection<NotificationSampleItem> Items { get; } = [];

    public NotificationBalloonStackViewModel(
        string themeLabel,
        Action<string, MessageType> onActionInvoked,
        Action<string> onDismissed)
    {
        _themeLabel      = themeLabel;
        _onActionInvoked = onActionInvoked;
        _onDismissed     = onDismissed;
        Reset();
    }

    public void Reset()
    {
        Items.Clear();
        Items.Add(new NotificationSampleItem(
            this,
            NotificationType.Information,
            "3,652 files updated in 844 commits",
            "Branch release/6.0 synced successfully.",
            "View commits",
            $"{_themeLabel} · Opened commit log for release/6.0 (844 commits).",
            _onActionInvoked));
        Items.Add(new NotificationSampleItem(
            this,
            NotificationType.Warning,
            "Low memory",
            "Consider increasing the heap size for large solutions.",
            "Analyze memory use",
            $"{_themeLabel} · Launched heap memory snapshot analyzer.",
            _onActionInvoked));
        Items.Add(new NotificationSampleItem(
            this,
            NotificationType.Error,
            "Cannot update",
            "master has no tracked branch",
            "Choose upstream branch",
            $"{_themeLabel} · Prompted to select upstream tracking branch.",
            _onActionInvoked));
    }

    public void Dismiss(NotificationSampleItem item)
    {
        if (Items.Remove(item))
        {
            _onDismissed($"Dismissed notification card: \"{item.Title}\".");
        }
    }
}

/// <summary>
/// Event payload emitted by <see cref="NotificationPageViewModel"/> when a live toast should be displayed.
/// </summary>
public sealed record NotificationToastRequest(string Content, MessageType Type);

/// <summary>
/// ViewModel for <see cref="NotificationPage"/> managing declarative Light/Dark <see cref="NotificationCard"/> stacks.
/// </summary>
public sealed class NotificationPageViewModel : ShowCasePageViewModel
{
    private string _statusText = "Click any NotificationCard action link or close (×) button above.";

    public NotificationBalloonStackViewModel LightBalloons { get; }
    public NotificationBalloonStackViewModel DarkBalloons { get; }

    public string StatusText
    {
        get => _statusText;
        private set => this.RaiseAndSetIfChanged(ref _statusText, value);
    }

    public bool CanRestoreBalloons => LightBalloons.Items.Count < 3 || DarkBalloons.Items.Count < 3;

    public RelayCommand RestoreBalloonsCommand { get; }

    public event EventHandler<NotificationToastRequest>? ToastRequested;

    public NotificationPageViewModel(IScreen hostScreen)
        : base(hostScreen, NotificationPage.Route)
    {
        LightBalloons = new NotificationBalloonStackViewModel("Light", HandleActionInvoked, HandleDismissed);
        DarkBalloons  = new NotificationBalloonStackViewModel("Dark", HandleActionInvoked, HandleDismissed);

        LightBalloons.Items.CollectionChanged += (_, _) => this.RaisePropertyChanged(nameof(CanRestoreBalloons));
        DarkBalloons.Items.CollectionChanged  += (_, _) => this.RaisePropertyChanged(nameof(CanRestoreBalloons));

        RestoreBalloonsCommand = new RelayCommand(() =>
        {
            LightBalloons.Reset();
            DarkBalloons.Reset();
            StatusText = "Restored all Light and Dark NotificationCard samples.";
        });
    }

    private void HandleActionInvoked(string message, MessageType type)
    {
        StatusText = message;
        ToastRequested?.Invoke(this, new NotificationToastRequest(message, type));
    }

    private void HandleDismissed(string message)
    {
        StatusText = message;
    }
}
