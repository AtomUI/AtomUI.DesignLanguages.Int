using System.Collections.ObjectModel;
using ReactiveUI;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// Declarative model for one toggleable action row inside <see cref="ToggleSwitchPage"/>.
/// </summary>
public sealed class ToggleActionItem : ReactiveObject
{
    private readonly Action _onToggled;
    private bool _isEnabled;

    public string Title { get; }
    public string Scope { get; }

    public bool IsEnabled
    {
        get => _isEnabled;
        set
        {
            if (_isEnabled == value)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _isEnabled, value);
            _onToggled();
        }
    }

    public ToggleActionItem(string title, string scope, bool initialState, Action onToggled)
    {
        Title      = title;
        Scope      = scope;
        _isEnabled = initialState;
        _onToggled = onToggled;
    }
}

/// <summary>
/// ViewModel for <see cref="ToggleSwitchPage"/> managing scoped Search Everywhere / Actions toggles.
/// </summary>
public sealed class ToggleSwitchPageViewModel : ShowCasePageViewModel
{
    private static readonly string[] ScopeLabels = ["All", "Editor", "Actions"];

    private readonly ToggleActionItem[] _allActions;
    private int _selectedScopeIndex = 2;
    private ToggleActionItem? _selectedAction;

    public ObservableCollection<ToggleActionItem> FilteredActions { get; } = [];

    public int SelectedScopeIndex
    {
        get => _selectedScopeIndex;
        set
        {
            if (_selectedScopeIndex == value)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _selectedScopeIndex, value);
            RefreshFilteredActions();
            this.RaisePropertyChanged(nameof(SummaryText));
        }
    }

    public ToggleActionItem? SelectedAction
    {
        get => _selectedAction;
        set => this.RaiseAndSetIfChanged(ref _selectedAction, value);
    }

    public string SummaryText
    {
        get
        {
            var scope  = ScopeLabels[Math.Clamp(_selectedScopeIndex, 0, ScopeLabels.Length - 1)];
            var active = _allActions.Count(static item => item.IsEnabled);
            return $"Scope: {scope} · Active toggles: {active} / {_allActions.Length}";
        }
    }

    public ToggleSwitchPageViewModel(IScreen hostScreen)
        : base(hostScreen, ToggleSwitchPage.Route)
    {
        _allActions =
        [
            new ToggleActionItem("Appearance: Show inner whitespaces", "Actions", true, NotifySummaryChanged),
            new ToggleActionItem("Appearance: Show leading whitespaces", "Actions", true, NotifySummaryChanged),
            new ToggleActionItem("Editor: Show trailing whitespaces", "Editor", true, NotifySummaryChanged),
            new ToggleActionItem("Editor: Show all whitespaces", "Editor", false, NotifySummaryChanged)
        ];

        RefreshFilteredActions();
    }

    private void RefreshFilteredActions()
    {
        var scope = ScopeLabels[Math.Clamp(_selectedScopeIndex, 0, ScopeLabels.Length - 1)];
        FilteredActions.Clear();

        foreach (var item in _allActions)
        {
            if (scope is "All" or "Actions" || item.Scope == scope)
            {
                FilteredActions.Add(item);
            }
        }

        if (_selectedAction is null || !FilteredActions.Contains(_selectedAction))
        {
            SelectedAction = FilteredActions.FirstOrDefault();
        }
    }

    private void NotifySummaryChanged()
    {
        this.RaisePropertyChanged(nameof(SummaryText));
    }
}
