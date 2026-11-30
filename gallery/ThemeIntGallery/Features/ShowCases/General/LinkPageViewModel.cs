using System.Collections.ObjectModel;
using AtomUI.Desktop.Controls;
using ReactiveUI;
using ThemeIntGallery.Commands;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// Data item driving the declarative <see cref="NotificationCard"/> example on <see cref="LinkPage"/>.
/// </summary>
public sealed class LinkNotificationExampleItem
{
    public NotificationType Type { get; }
    public string Title { get; }
    public string Description { get; }
    public RelayCommand ViewCommitsCommand { get; }
    public RelayCommand ConfigureCommand { get; }

    public LinkNotificationExampleItem(
        NotificationType type,
        string title,
        string description,
        Action<string> reportAction)
    {
        Type               = type;
        Title              = title;
        Description        = description;
        ViewCommitsCommand = new RelayCommand(() => reportAction("Opened commit log (844 commits on main)."));
        ConfigureCommand   = new RelayCommand(() => reportAction("Opened VCS notification preferences."));
    }
}

/// <summary>
/// ViewModel for <see cref="LinkPage"/> managing action feedback and the contextual notification card example.
/// </summary>
public sealed class LinkPageViewModel : ShowCasePageViewModel
{
    private string _statusText = "Click any link or dropdown option to inspect live feedback.";

    /// <summary>
    /// Gets the live feedback message for link actions.
    /// </summary>
    public string StatusText
    {
        get => _statusText;
        private set => this.RaiseAndSetIfChanged(ref _statusText, value);
    }

    /// <summary>
    /// Gets the active notification card collection (0 or 1 item) bound to a declarative <c>ItemsControl</c>.
    /// </summary>
    public ObservableCollection<LinkNotificationExampleItem> NotificationCards { get; } = [];

    /// <summary>
    /// Gets whether the contextual notification card has been dismissed and can be restored.
    /// </summary>
    public bool CanRestoreNotification => NotificationCards.Count == 0;

    /// <summary>
    /// Reports an action triggered by an inline or dropdown link.
    /// </summary>
    public RelayCommand<string> InvokeActionCommand { get; }

    /// <summary>
    /// Restores the dismissed notification card example.
    /// </summary>
    public RelayCommand RestoreNotificationCommand { get; }

    public LinkPageViewModel(IScreen hostScreen)
        : base(hostScreen, LinkPage.Route)
    {
        InvokeActionCommand        = new RelayCommand<string>(message => StatusText = message);
        RestoreNotificationCommand = new RelayCommand(RestoreNotification);
        NotificationCards.CollectionChanged += (_, _) => this.RaisePropertyChanged(nameof(CanRestoreNotification));

        PopulateNotificationCard();
    }

    /// <summary>
    /// Removes a dismissed <see cref="LinkNotificationExampleItem"/> from <see cref="NotificationCards"/>.
    /// </summary>
    public void DismissNotification(LinkNotificationExampleItem item)
    {
        if (NotificationCards.Remove(item))
        {
            StatusText = "Dismissed example NotificationCard.";
        }
    }

    private void RestoreNotification()
    {
        PopulateNotificationCard();
        StatusText = "Restored example NotificationCard.";
    }

    private void PopulateNotificationCard()
    {
        NotificationCards.Clear();
        NotificationCards.Add(new LinkNotificationExampleItem(
            NotificationType.Information,
            "3,652 files updated in 844 commits",
            "Branch main fast-forwarded from origin/main.",
            message => StatusText = message));
    }
}
