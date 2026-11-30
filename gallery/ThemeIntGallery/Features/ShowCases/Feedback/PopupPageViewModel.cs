using System.Collections.ObjectModel;
using AtomUI.Icons.Int;
using ReactiveUI;
using ThemeIntGallery.Commands;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// Represents one selectable action entry in the Run action popup on <see cref="PopupPage"/>.
/// </summary>
public sealed record RunActionItem(string Name, string Shortcut, IntIconKind IconKind);

/// <summary>
/// Represents one searchable item in the Search Everywhere popup on <see cref="PopupPage"/>.
/// </summary>
public sealed record SearchEverywhereItem(string Name, string Location, string Scope, IntIconKind IconKind);

/// <summary>
/// Per-theme ViewModel for the interactive Run action popup rendered in <see cref="PopupPage"/>.
/// </summary>
public sealed class RunPopupViewModel : ReactiveObject
{
    private RunActionItem? _selectedAction;

    public IReadOnlyList<RunActionItem> Actions { get; }

    public RunActionItem? SelectedAction
    {
        get => _selectedAction;
        set
        {
            if (EqualityComparer<RunActionItem?>.Default.Equals(_selectedAction, value))
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _selectedAction, value);
            this.RaisePropertyChanged(nameof(FooterText));
        }
    }

    public string FooterText => SelectedAction is null
        ? "Hold ⇧ to Debug, ⏎ to Run"
        : $"Target: {SelectedAction.Name} · Hold ⇧ to Debug, ⏎ to Run";

    public RunPopupViewModel()
    {
        Actions =
        [
            new("ThemeIntGallery.Desktop", "⌃⌥R", IntIconKind.FileTypesJava),
            new("ThemeIntGallery.Tests", "⇧F10", IntIconKind.TerminalTerminal),
            new("Edit Configurations...", "0", IntIconKind.GeneralSettings)
        ];
        _selectedAction = Actions[0];
    }
}

/// <summary>
/// ViewModel for <see cref="PopupPage"/> driving independent Light/Dark Run popups, flyout branch filtering,
/// PopupConfirm feedback, and live Search Everywhere filtering.
/// </summary>
public sealed class PopupPageViewModel : ShowCasePageViewModel
{
    private static readonly string[] AllBranches =
    [
        "release/6.0 (current)",
        "origin/release/6.0",
        "origin/main",
        "feature/int-ui-audit"
    ];

    private static readonly string[] SearchScopes = ["All", "Classes", "Files", "Symbols", "Actions"];

    private static readonly SearchEverywhereItem[] AllSearchItems =
    [
        new("IntToken.cs", "AtomUI.DesignLanguages.Int", "Files", IntIconKind.FileTypesJava),
        new("IntColorPalette.cs", "Palettes", "Files", IntIconKind.FileTypesJava),
        new("IntLanguage", "AtomUI.DesignLanguages.Int", "Classes", IntIconKind.NodesClass),
        new("MenuPopupTokenCalculator", "Themes.Int/Menu", "Classes", IntIconKind.NodesClass),
        new("BlueSelectionBg", "IntToken", "Symbols", IntIconKind.NodesProperty),
        new("PopupBorderColor", "IntToken", "Symbols", IntIconKind.NodesProperty),
        new("Switch Int Light / Dark", "View · Appearance", "Actions", IntIconKind.GeneralSettings),
        new("Toggle Compact Density", "View · Appearance", "Actions", IntIconKind.GeneralSettings)
    ];

    private string _branchQuery = string.Empty;
    private string? _selectedBranch;
    private string? _selectedGenerateAction;
    private string _flyoutFeedbackText = "Interact with any flyout or confirmation popup above.";
    private int _selectedSearchScopeIndex;
    private string _searchQuery = "Int";
    private SearchEverywhereItem? _selectedSearchResult;
    private string _searchStatusText = string.Empty;

    public RunPopupViewModel LightRunPopup { get; } = new();
    public RunPopupViewModel DarkRunPopup { get; } = new();

    public ObservableCollection<string> FilteredBranches { get; } = [];

    public IReadOnlyList<string> GenerateActions { get; } =
    [
        "Constructor",
        "Equals & GetHashCode",
        "Override Members",
        "ToString()"
    ];

    public string BranchQuery
    {
        get => _branchQuery;
        set
        {
            if (_branchQuery == value)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _branchQuery, value);
            RefreshBranches();
        }
    }

    public string? SelectedBranch
    {
        get => _selectedBranch;
        set
        {
            if (_selectedBranch == value)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _selectedBranch, value);
            if (!string.IsNullOrEmpty(value))
            {
                FlyoutFeedbackText = $"Selected branch: {value}";
            }
        }
    }

    public string? SelectedGenerateAction
    {
        get => _selectedGenerateAction;
        set
        {
            if (_selectedGenerateAction == value)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _selectedGenerateAction, value);
            if (!string.IsNullOrEmpty(value))
            {
                FlyoutFeedbackText = $"Generate action selected: {value}";
            }
        }
    }

    public string FlyoutFeedbackText
    {
        get => _flyoutFeedbackText;
        private set => this.RaiseAndSetIfChanged(ref _flyoutFeedbackText, value);
    }

    public int SelectedSearchScopeIndex
    {
        get => _selectedSearchScopeIndex;
        set
        {
            if (_selectedSearchScopeIndex == value)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _selectedSearchScopeIndex, value);
            RefreshSearchResults();
        }
    }

    public string SearchQuery
    {
        get => _searchQuery;
        set
        {
            if (_searchQuery == value)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _searchQuery, value);
            RefreshSearchResults();
        }
    }

    public ObservableCollection<SearchEverywhereItem> FilteredSearchResults { get; } = [];

    public SearchEverywhereItem? SelectedSearchResult
    {
        get => _selectedSearchResult;
        set
        {
            if (EqualityComparer<SearchEverywhereItem?>.Default.Equals(_selectedSearchResult, value))
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _selectedSearchResult, value);
            UpdateSearchStatus();
        }
    }

    public string SearchStatusText
    {
        get => _searchStatusText;
        private set => this.RaiseAndSetIfChanged(ref _searchStatusText, value);
    }

    public RelayCommand ConfirmForcePushCommand { get; }
    public RelayCommand CancelForcePushCommand { get; }

    public PopupPageViewModel(IScreen hostScreen)
        : base(hostScreen, PopupPage.Route)
    {
        ConfirmForcePushCommand = new RelayCommand(() =>
        {
            FlyoutFeedbackText = "Force push confirmed on feature/int-ui.";
        });

        CancelForcePushCommand = new RelayCommand(() =>
        {
            FlyoutFeedbackText = "Force push cancelled.";
        });

        RefreshBranches();
        _selectedGenerateAction = GenerateActions[0];
        RefreshSearchResults();
    }

    private void RefreshBranches()
    {
        var query = _branchQuery.Trim();
        FilteredBranches.Clear();
        foreach (var branch in AllBranches)
        {
            if (query.Length == 0 || branch.Contains(query, StringComparison.OrdinalIgnoreCase))
            {
                FilteredBranches.Add(branch);
            }
        }

        _selectedBranch = FilteredBranches.FirstOrDefault();
        this.RaisePropertyChanged(nameof(SelectedBranch));
    }

    private void RefreshSearchResults()
    {
        var scope = SearchScopes[Math.Clamp(_selectedSearchScopeIndex, 0, SearchScopes.Length - 1)];
        var query = _searchQuery.Trim();

        FilteredSearchResults.Clear();
        foreach (var entry in AllSearchItems)
        {
            var matchesScope = scope == "All" || entry.Scope == scope;
            var matchesQuery = query.Length == 0 ||
                               entry.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                               entry.Location.Contains(query, StringComparison.OrdinalIgnoreCase);
            if (matchesScope && matchesQuery)
            {
                FilteredSearchResults.Add(entry);
            }
        }

        _selectedSearchResult = FilteredSearchResults.FirstOrDefault();
        this.RaisePropertyChanged(nameof(SelectedSearchResult));
        UpdateSearchStatus();
    }

    private void UpdateSearchStatus()
    {
        var scope = SearchScopes[Math.Clamp(_selectedSearchScopeIndex, 0, SearchScopes.Length - 1)];
        SearchStatusText = SelectedSearchResult is null
            ? $"0 matches in {scope} for \"{_searchQuery.Trim()}\""
            : $"{FilteredSearchResults.Count} match(es) · Selected: {SelectedSearchResult.Name} ({SelectedSearchResult.Scope})";
    }
}
