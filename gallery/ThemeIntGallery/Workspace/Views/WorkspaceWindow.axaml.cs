using System.Reactive;
using AtomUI;
using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using AtomUI.Toolkits.GalleryBase.Controls;
using AtomUI.Toolkits.GalleryBase.Shell;
using Avalonia.Controls;
using Avalonia.Interactivity;
using ThemeIntGallery.Workspace.ViewModels;
using DesktopMenu = AtomUI.Desktop.Controls.Menu;
using MenuItem = AtomUI.Desktop.Controls.MenuItem;

namespace ThemeIntGallery.Workspace.Views;

internal enum WindowMenuItemKind
{
    FullScreen,
    Pin,
    Minimize,
    Maximize,
    Move,
    Resize,
    BrandColor,
    NeutralColor,
    OtherThemes,
    LightMode,
    DarkMode,
    FollowSystem,
    Compact,
    Motion,
    WaveSpirit,
    LanguageZhCN,
    LanguageEnUS,
    LayoutDirectionFollowLanguage,
    LayoutDirectionLeftToRight,
    LayoutDirectionRightToLeft
}

public partial class WorkspaceWindow : ReactiveWindow<WorkspaceWindowViewModel>
{
    private const string TitleBarMenuResourceKey = "WorkspaceTitleBarMenu";
    private readonly GalleryLaunchOptions _launchOptions;
    private GalleryShellView? _shellView;
    private GalleryThemeMenu? _themeMenu;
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

        ConfigureThemeMenu();
        var navigation = new CaseNavigation
        {
            Name = "CategoryNavigation",
            ViewModel = ViewModel.CaseNavigation
        };
        _shellView = new GalleryShellView(
            ThemeIntGalleryModule.GetConfiguration(),
            navigation,
            ViewModel.Router);
        ShellHost.Children.Add(_shellView);
    }

    private void ConfigureThemeMenu()
    {
        if (ViewModel is null ||
            !Resources.TryGetValue(TitleBarMenuResourceKey, out var menuResource) ||
            menuResource is not DesktopMenu menu)
        {
            return;
        }

        var themeItems = menu.Items
            .OfType<MenuItem>()
            .SelectMany(static item => item.Items.OfType<MenuItem>())
            .Where(static item => item.Tag is WindowMenuItemKind.BrandColor or
                WindowMenuItemKind.NeutralColor or
                WindowMenuItemKind.OtherThemes)
            .ToDictionary(static item => (WindowMenuItemKind)item.Tag!);

        if (!themeItems.TryGetValue(WindowMenuItemKind.BrandColor, out var brandColorItem) ||
            !themeItems.TryGetValue(WindowMenuItemKind.NeutralColor, out var neutralColorItem) ||
            !themeItems.TryGetValue(WindowMenuItemKind.OtherThemes, out var otherThemesItem))
        {
            return;
        }

        _themeMenu = new GalleryThemeMenu(ViewModel, brandColorItem, neutralColorItem, otherThemesItem);
    }

    protected override WindowTitleBar? NotifyCreateTitleBar(WindowTitleBar? oldTitleBar)
    {
        return new GalleryWindowTitleBar { Name = "PART_TitleBar" };
    }

    protected override void NotifyConfigureTitleBar(WindowTitleBar titleBar)
    {
        base.NotifyConfigureTitleBar(titleBar);
        if (titleBar is GalleryWindowTitleBar galleryTitleBar &&
            Resources.TryGetValue(TitleBarMenuResourceKey, out var menuObj))
        {
            galleryTitleBar.Menu = menuObj as Control;
        }
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        AddHandler(MenuItem.ClickEvent, HandleMenuItemClick);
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
            ViewModel.SetAppearanceModeCommand.Execute(
                appearance == ThemeAppearance.Dark ? ThemePreference.Dark : ThemePreference.Light).Subscribe();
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

    private void ReleaseWorkspace()
    {
        if (_released)
        {
            return;
        }
        _released = true;
        RemoveHandler(MenuItem.ClickEvent, HandleMenuItemClick);
        _themeMenu?.Dispose();
        _themeMenu = null;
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
            case WindowMenuItemKind.LightMode:
                ViewModel.SetAppearanceModeCommand.Execute(ThemePreference.Light).Subscribe();
                break;
            case WindowMenuItemKind.DarkMode:
                ViewModel.SetAppearanceModeCommand.Execute(ThemePreference.Dark).Subscribe();
                break;
            case WindowMenuItemKind.FollowSystem:
                ViewModel.SetAppearanceModeCommand.Execute(ThemePreference.System).Subscribe();
                break;
            case WindowMenuItemKind.Compact:
                ViewModel.ToggleCompactModeCommand.Execute(menuItem.IsChecked).Subscribe();
                break;
            case WindowMenuItemKind.Motion:
                if (!menuItem.IsChecked &&
                    FindSiblingMenuItem(menuItem, WindowMenuItemKind.WaveSpirit) is { } waveSpiritMenuItem)
                {
                    waveSpiritMenuItem.IsChecked = false;
                }
                ViewModel.ToggleMotionCommand.Execute(menuItem.IsChecked).Subscribe();
                break;
            case WindowMenuItemKind.WaveSpirit:
                if (menuItem.IsChecked &&
                    FindSiblingMenuItem(menuItem, WindowMenuItemKind.Motion) is { } motionMenuItem)
                {
                    motionMenuItem.IsChecked = true;
                }
                ViewModel.ToggleWaveSpiritCommand.Execute(menuItem.IsChecked).Subscribe();
                break;
            case WindowMenuItemKind.LanguageZhCN:
                ViewModel.SwitchToZhCNCommand.Execute(Unit.Default).Subscribe();
                break;
            case WindowMenuItemKind.LanguageEnUS:
                ViewModel.SwitchToEnUSCommand.Execute(Unit.Default).Subscribe();
                break;
            case WindowMenuItemKind.LayoutDirectionFollowLanguage:
                ViewModel.LayoutDirectionMode = FlowDirectionMode.FollowLanguage;
                break;
            case WindowMenuItemKind.LayoutDirectionLeftToRight:
                ViewModel.LayoutDirectionMode = FlowDirectionMode.LeftToRight;
                break;
            case WindowMenuItemKind.LayoutDirectionRightToLeft:
                ViewModel.LayoutDirectionMode = FlowDirectionMode.RightToLeft;
                break;
        }
    }

    private static MenuItem? FindSiblingMenuItem(MenuItem menuItem, WindowMenuItemKind kind)
    {
        if (menuItem.Parent is not MenuItem parent)
        {
            return null;
        }

        foreach (var item in parent.Items)
        {
            if (item is MenuItem sibling &&
                sibling.Tag is WindowMenuItemKind siblingKind &&
                siblingKind == kind)
            {
                return sibling;
            }
        }

        return null;
    }
}
