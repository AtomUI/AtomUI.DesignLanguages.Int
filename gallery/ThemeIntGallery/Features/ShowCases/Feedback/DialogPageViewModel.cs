using System.Collections.ObjectModel;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using ReactiveUI;
using ThemeIntGallery.Commands;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// Semantic category identifier for the split-sidebar Settings dialog on <see cref="DialogPage"/>.
/// </summary>
public enum SettingsSectionKey
{
    Appearance,
    Keymap,
    Editor,
    Font,
    Plugins
}

/// <summary>
/// AtomUI <see cref="BindableTreeItemNode"/> bound to the Settings <see cref="TreeView"/>.
/// </summary>
public sealed class SettingsCategoryNode : BindableTreeItemNode
{
    /// <summary>
    /// Gets the strongly-typed section identifier represented by this node.
    /// </summary>
    public SettingsSectionKey Section { get; }

    /// <summary>
    /// Gets the display title of this category node.
    /// </summary>
    public string HeaderText { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SettingsCategoryNode"/> class.
    /// </summary>
    public SettingsCategoryNode(string header, SettingsSectionKey section, params SettingsCategoryNode[] children)
    {
        HeaderText = header;
        Section    = section;
        Header     = header;
        ItemKey    = new EntityKey(header);
        Value      = section;
        IsExpanded = true;
        IsLeaf     = children.Length == 0;
        foreach (var child in children)
        {
            Children.Add(child);
        }
    }
}

/// <summary>
/// Per-theme ViewModel for the Light/Dark Preferences dialog showcase cards on <see cref="DialogPage"/>.
/// </summary>
public sealed class PreferencesDialogViewModel : ReactiveObject
{
    private readonly string _themeLabel;
    private readonly Action<string> _reportStatus;
    private bool _savedSplitDividers = true;
    private bool _enableSplitDividers = true;

    public bool EnableSplitDividers
    {
        get => _enableSplitDividers;
        set
        {
            if (_enableSplitDividers == value)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _enableSplitDividers, value);
            NotifyPendingChangesChanged();
        }
    }

    public bool HasPendingChanges => _enableSplitDividers != _savedSplitDividers;

    public RelayCommand HelpCommand { get; }
    public RelayCommand CancelCommand { get; }
    public RelayCommand ApplyCommand { get; }
    public RelayCommand OkCommand { get; }

    public PreferencesDialogViewModel(string themeLabel, Action<string> reportStatus)
    {
        _themeLabel   = themeLabel;
        _reportStatus = reportStatus;

        HelpCommand   = new RelayCommand(OpenHelp);
        ApplyCommand  = new RelayCommand(Apply, () => HasPendingChanges);
        CancelCommand = new RelayCommand(Cancel);
        OkCommand     = new RelayCommand(Confirm);
    }

    private void OpenHelp()
    {
        _reportStatus($"{_themeLabel} Preferences · Opened Preferences help.");
    }

    private void Apply()
    {
        CommitSplitDividers();
        _reportStatus($"{_themeLabel} Preferences applied (split-pane border lines: {(_savedSplitDividers ? "On" : "Off")}).");
    }

    private void Cancel()
    {
        EnableSplitDividers = _savedSplitDividers;
        _reportStatus($"{_themeLabel} Preferences cancelled (reverted unsaved changes).");
    }

    private void Confirm()
    {
        CommitSplitDividers();
        _reportStatus($"{_themeLabel} Preferences saved via OK (split-pane border lines: {(_savedSplitDividers ? "On" : "Off")}).");
    }

    private void CommitSplitDividers()
    {
        if (_savedSplitDividers == _enableSplitDividers)
        {
            return;
        }

        _savedSplitDividers = _enableSplitDividers;
        NotifyPendingChangesChanged();
    }

    private void NotifyPendingChangesChanged()
    {
        this.RaisePropertyChanged(nameof(HasPendingChanges));
        ApplyCommand.NotifyCanExecuteChanged();
    }
}

/// <summary>
/// ViewModel for <see cref="DialogPage"/> managing dual-theme Preferences cards, Move File refactor demo,
/// live Settings TreeView filtering, and overlay Dialog/Drawer open state.
/// </summary>
public sealed class DialogPageViewModel : ShowCasePageViewModel
{
    private const string DefaultMovePath = "src/AtomUI.DesignLanguages.Int/Tokens";

    private sealed record CategorySpec(string Header, SettingsSectionKey Section, params CategorySpec[] Children);

    private static readonly CategorySpec[] AllCategorySpecs =
    [
        new CategorySpec(
            "Appearance",
            SettingsSectionKey.Appearance,
            new CategorySpec("Theme", SettingsSectionKey.Appearance)),
        new CategorySpec("Keymap", SettingsSectionKey.Keymap),
        new CategorySpec(
            "Editor",
            SettingsSectionKey.Editor,
            new CategorySpec("Font", SettingsSectionKey.Font)),
        new CategorySpec("Plugins", SettingsSectionKey.Plugins)
    ];

    private string _dialogFeedbackText = "Toggle a checkbox to enable Apply, or click any dialog footer button.";
    private string _moveTargetPath = DefaultMovePath;
    private bool _openMovedFileInEditor = true;
    private string _moveFileStatusText = "Edit target path and click Refactor or Cancel.";
    private string _settingsSearchQuery = string.Empty;
    private SettingsCategoryNode? _selectedCategory;
    private bool _isOverlayDialogOpen;
    private bool _isDrawerOpen;

    public PreferencesDialogViewModel LightPreferences { get; }
    public PreferencesDialogViewModel DarkPreferences { get; }

    public string DialogFeedbackText
    {
        get => _dialogFeedbackText;
        private set => this.RaiseAndSetIfChanged(ref _dialogFeedbackText, value);
    }

    public string MoveTargetPath
    {
        get => _moveTargetPath;
        set => this.RaiseAndSetIfChanged(ref _moveTargetPath, value);
    }

    public bool OpenMovedFileInEditor
    {
        get => _openMovedFileInEditor;
        set => this.RaiseAndSetIfChanged(ref _openMovedFileInEditor, value);
    }

    public string MoveFileStatusText
    {
        get => _moveFileStatusText;
        private set => this.RaiseAndSetIfChanged(ref _moveFileStatusText, value);
    }

    public string SettingsSearchQuery
    {
        get => _settingsSearchQuery;
        set
        {
            if (_settingsSearchQuery == value)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _settingsSearchQuery, value);
            RebuildFilteredCategories();
        }
    }

    public ObservableCollection<SettingsCategoryNode> FilteredCategories { get; } = [];

    public SettingsCategoryNode? SelectedCategory
    {
        get => _selectedCategory;
        set
        {
            if (ReferenceEquals(_selectedCategory, value))
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _selectedCategory, value);
            RaiseActiveSectionChanged();
        }
    }

    public SettingsSectionKey ActiveSection => _selectedCategory?.Section ?? SettingsSectionKey.Appearance;

    public string SettingsPaneTitle => ActiveSection switch
    {
        SettingsSectionKey.Keymap  => "Keymap",
        SettingsSectionKey.Editor  => "Editor · General",
        SettingsSectionKey.Font    => "Editor · Font",
        SettingsSectionKey.Plugins => "Installed Plugins",
        _                          => "Appearance & Behavior"
    };

    public bool IsAppearanceVisible => ActiveSection == SettingsSectionKey.Appearance;
    public bool IsKeymapVisible => ActiveSection == SettingsSectionKey.Keymap;
    public bool IsEditorVisible => ActiveSection is SettingsSectionKey.Editor or SettingsSectionKey.Font;
    public bool IsPluginsVisible => ActiveSection == SettingsSectionKey.Plugins;

    public bool IsOverlayDialogOpen
    {
        get => _isOverlayDialogOpen;
        set => this.RaiseAndSetIfChanged(ref _isOverlayDialogOpen, value);
    }

    public bool IsDrawerOpen
    {
        get => _isDrawerOpen;
        set => this.RaiseAndSetIfChanged(ref _isDrawerOpen, value);
    }

    public RelayCommand CancelMoveCommand { get; }
    public RelayCommand RefactorMoveCommand { get; }
    public RelayCommand OpenOverlayDialogCommand { get; }
    public RelayCommand OpenDrawerCommand { get; }
    public RelayCommand CloseDrawerCommand { get; }

    public DialogPageViewModel(IScreen hostScreen)
        : base(hostScreen, DialogPage.Route)
    {
        LightPreferences = new PreferencesDialogViewModel("Light", msg => DialogFeedbackText = msg);
        DarkPreferences  = new PreferencesDialogViewModel("Dark", msg => DialogFeedbackText = msg);

        CancelMoveCommand = new RelayCommand(() =>
        {
            MoveTargetPath     = DefaultMovePath;
            MoveFileStatusText = "Move File cancelled; path restored.";
        });

        RefactorMoveCommand = new RelayCommand(() =>
        {
            var path = string.IsNullOrWhiteSpace(MoveTargetPath) ? "(empty path)" : MoveTargetPath.Trim();
            var mode = OpenMovedFileInEditor ? "open in editor" : "keep closed";
            MoveFileStatusText = $"Refactored IntToken.cs → {path} ({mode}).";
        });

        OpenOverlayDialogCommand = new RelayCommand(() => IsOverlayDialogOpen = true);
        OpenDrawerCommand        = new RelayCommand(() => IsDrawerOpen = true);
        CloseDrawerCommand       = new RelayCommand(() => IsDrawerOpen = false);

        RebuildFilteredCategories();
    }

    private void RebuildFilteredCategories()
    {
        var previousSection = _selectedCategory?.Section;
        var query           = _settingsSearchQuery.Trim();
        FilteredCategories.Clear();

        foreach (var spec in AllCategorySpecs)
        {
            var node = BuildFilteredNode(spec, query);
            if (node is not null)
            {
                FilteredCategories.Add(node);
            }
        }

        _selectedCategory = (previousSection.HasValue
                                ? FindNodeBySection(FilteredCategories, previousSection.Value)
                                : null)
                            ?? FilteredCategories.FirstOrDefault();
        if (_selectedCategory is not null)
        {
            _selectedCategory.IsSelected = true;
        }

        this.RaisePropertyChanged(nameof(SelectedCategory));
        RaiseActiveSectionChanged();
    }

    private static SettingsCategoryNode? BuildFilteredNode(CategorySpec spec, string query)
    {
        var matchingChildren = spec.Children
            .Select(child => BuildFilteredNode(child, query))
            .Where(static child => child is not null)
            .Cast<SettingsCategoryNode>()
            .ToArray();

        if (query.Length == 0 ||
            spec.Header.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            matchingChildren.Length > 0)
        {
            return new SettingsCategoryNode(spec.Header, spec.Section, matchingChildren);
        }

        return null;
    }

    private static SettingsCategoryNode? FindNodeBySection(IEnumerable<ITreeItemNode> nodes, SettingsSectionKey section)
    {
        foreach (var item in nodes)
        {
            if (item is SettingsCategoryNode categoryNode)
            {
                if (categoryNode.Section == section)
                {
                    return categoryNode;
                }

                var match = FindNodeBySection(categoryNode.Children, section);
                if (match is not null)
                {
                    return match;
                }
            }
        }

        return null;
    }

    private void RaiseActiveSectionChanged()
    {
        this.RaisePropertyChanged(nameof(ActiveSection));
        this.RaisePropertyChanged(nameof(SettingsPaneTitle));
        this.RaisePropertyChanged(nameof(IsAppearanceVisible));
        this.RaisePropertyChanged(nameof(IsKeymapVisible));
        this.RaisePropertyChanged(nameof(IsEditorVisible));
        this.RaisePropertyChanged(nameof(IsPluginsVisible));
    }
}
