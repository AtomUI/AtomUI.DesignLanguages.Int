using System.ComponentModel;
using System.Reactive;
using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using AtomUI.Toolkits.GalleryBase.Controls;
using AtomUI.Toolkits.GalleryBase.Shell;
using Avalonia.Controls;
using Avalonia.Interactivity;
using IntGallery.Workspace.ViewModels;
using Menu = AtomUI.Desktop.Controls.Menu;
using MenuItem = AtomUI.Desktop.Controls.MenuItem;

namespace IntGallery.Workspace.Views;

internal enum WindowMenuItemKind
{
    FullScreen,
    Pin,
    Minimize,
    Maximize,
    Move,
    Resize,
    DarkMode,
    Compact,
    Motion,
    WaveSpirit,
    LanguageZhCN,
    LanguageEnUS
}

public partial class WorkspaceWindow : ReactiveWindow<WorkspaceWindowViewModel>
{
    private const string TitleBarMenuResourceKey = "WorkspaceTitleBarMenu";
    private readonly GalleryLaunchOptions _launchOptions;
    private GalleryShellView? _shellView;
    private MenuItem? _designLanguageMenuRoot;
    private PropertyChangedEventHandler? _viewModelPropertyChangedHandler;
    private bool _launchOptionsApplied;
    private bool _released;

    public WorkspaceWindow()
        : this(GalleryLaunchOptions.Default)
    {
    }

    public WorkspaceWindow(GalleryLaunchOptions launchOptions)
    {
        _launchOptions = launchOptions ?? GalleryLaunchOptions.Default;
        ViewModel = new WorkspaceWindowViewModel();
        InitializeComponent();
        if (_launchOptions.InitialWindowSize is { } size)
        {
            Width = size.Width;
            Height = size.Height;
        }
        BuildContent();
    }

    private void BuildContent()
    {
        if (ViewModel is null || _shellView is not null)
        {
            return;
        }

        var navigation = new CaseNavigation
        {
            Name = "CategoryNavigation",
            ViewModel = ViewModel.CaseNavigation
        };
        _shellView = new GalleryShellView(
            IntGalleryModule.GetConfiguration(),
            navigation,
            ViewModel.Router);
        ShellHost.Children.Add(_shellView);
    }

    protected override WindowTitleBar? NotifyCreateTitleBar(WindowTitleBar? oldTitleBar)
    {
        return new GalleryWindowTitleBar { Name = "PART_TitleBar" };
    }

    protected override void NotifyConfigureTitleBar(WindowTitleBar titleBar)
    {
        base.NotifyConfigureTitleBar(titleBar);
        if (titleBar is GalleryWindowTitleBar galleryTitleBar &&
            Resources.TryGetValue(TitleBarMenuResourceKey, out var menuObj) &&
            menuObj is Menu menu)
        {
            galleryTitleBar.Menu = menu;
            _designLanguageMenuRoot = menu.Items.OfType<MenuItem>()
                .FirstOrDefault(item => item.Name == "DesignLanguageMenuRoot");
            RebuildDesignLanguageMenu();
        }
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        AddHandler(MenuItem.ClickEvent, HandleMenuItemClick);
        if (ViewModel is not null && _viewModelPropertyChangedHandler is null)
        {
            _viewModelPropertyChangedHandler = (_, args) =>
            {
                if (args.PropertyName is nameof(GalleryWorkspaceViewModel.CurrentDesignLanguage) or
                    nameof(GalleryWorkspaceViewModel.AvailableThemes))
                {
                    RebuildDesignLanguageMenu();
                }
            };
            ViewModel.PropertyChanged += _viewModelPropertyChangedHandler;
        }
        RebuildDesignLanguageMenu();
        ApplyLaunchOptionsOnce();
    }

    protected override void OnClosed(EventArgs e)
    {
        ReleaseWorkspace();
        base.OnClosed(e);
    }

    private void ApplyLaunchOptionsOnce()
    {
        if (_launchOptionsApplied || ViewModel is null)
        {
            return;
        }
        _launchOptionsApplied = true;

        if (!string.IsNullOrWhiteSpace(_launchOptions.InitialDesignLanguage))
        {
            var matched = ViewModel.DesignLanguages.FirstOrDefault(lang =>
                string.Equals(lang, _launchOptions.InitialDesignLanguage, StringComparison.OrdinalIgnoreCase));
            if (matched is not null)
            {
                ViewModel.SwitchDesignLanguageCommand.Execute(matched).Subscribe();
            }
        }

        if (_launchOptions.InitialAppearance is { } appearance)
        {
            ViewModel.ToggleDarkModeCommand.Execute(appearance == ThemeAppearance.Dark).Subscribe();
        }

        if (_launchOptions.InitialCompact is { } compact)
        {
            ViewModel.ToggleCompactModeCommand.Execute(compact).Subscribe();
        }

        if (!string.IsNullOrWhiteSpace(_launchOptions.InitialRoute) &&
            ViewModel.CaseNavigation.CanNavigateTo(_launchOptions.InitialRoute))
        {
            ViewModel.CaseNavigation.NavigateToCommand.Execute(_launchOptions.InitialRoute).Subscribe();
        }
    }

    private void RebuildDesignLanguageMenu()
    {
        if (_designLanguageMenuRoot is null || ViewModel is null)
        {
            return;
        }

        _designLanguageMenuRoot.Items.Clear();
        var current = ViewModel.CurrentDesignLanguage;
        foreach (var language in ViewModel.DesignLanguages)
        {
            var item = new MenuItem
            {
                Header = language,
                ToggleType = MenuItemToggleType.Radio,
                GroupName = "GalleryDesignLanguage",
                IsChecked = string.Equals(language, current, StringComparison.OrdinalIgnoreCase),
                Tag = language
            };
            _designLanguageMenuRoot.Items.Add(item);
        }
    }

    private void ReleaseWorkspace()
    {
        if (_released)
        {
            return;
        }
        _released = true;
        RemoveHandler(MenuItem.ClickEvent, HandleMenuItemClick);
        if (ViewModel is not null && _viewModelPropertyChangedHandler is not null)
        {
            ViewModel.PropertyChanged -= _viewModelPropertyChangedHandler;
            _viewModelPropertyChangedHandler = null;
        }
        _shellView?.Dispose();
        _shellView = null;
        ViewModel?.Dispose();
    }

    private void HandleMenuItemClick(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is null || e.Source is not MenuItem menuItem || menuItem.ToggleType == MenuItemToggleType.None)
        {
            return;
        }

        if (menuItem.Tag is string designLanguageKey && !string.IsNullOrWhiteSpace(designLanguageKey))
        {
            ViewModel.SwitchDesignLanguageCommand.Execute(designLanguageKey).Subscribe();
            return;
        }

        if (menuItem.Tag is not WindowMenuItemKind kind)
        {
            return;
        }

        switch (kind)
        {
            case WindowMenuItemKind.FullScreen:
                IsFullScreenCaptionButtonVisible = menuItem.IsChecked;
                break;
            case WindowMenuItemKind.Pin:
                IsPinCaptionButtonVisible = menuItem.IsChecked;
                break;
            case WindowMenuItemKind.Minimize:
                IsMinimizeCaptionButtonVisible = menuItem.IsChecked;
                break;
            case WindowMenuItemKind.Maximize:
                IsMaximizeCaptionButtonVisible = menuItem.IsChecked;
                break;
            case WindowMenuItemKind.Move:
                IsMoveEnabled = menuItem.IsChecked;
                break;
            case WindowMenuItemKind.Resize:
                CanResize = menuItem.IsChecked;
                break;
            case WindowMenuItemKind.DarkMode:
                ViewModel.ToggleDarkModeCommand.Execute(menuItem.IsChecked).Subscribe();
                break;
            case WindowMenuItemKind.Compact:
                ViewModel.ToggleCompactModeCommand.Execute(menuItem.IsChecked).Subscribe();
                break;
            case WindowMenuItemKind.Motion:
                ViewModel.ToggleMotionCommand.Execute(menuItem.IsChecked).Subscribe();
                break;
            case WindowMenuItemKind.WaveSpirit:
                ViewModel.ToggleWaveSpiritCommand.Execute(menuItem.IsChecked).Subscribe();
                break;
            case WindowMenuItemKind.LanguageZhCN:
                ViewModel.SwitchToZhCNCommand.Execute(Unit.Default).Subscribe();
                break;
            case WindowMenuItemKind.LanguageEnUS:
                ViewModel.SwitchToEnUSCommand.Execute(Unit.Default).Subscribe();
                break;
        }
    }
}
