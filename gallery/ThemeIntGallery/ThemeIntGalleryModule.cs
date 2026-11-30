using AtomUI.Icons.AntDesign;
using AtomUI.Toolkits.GalleryBase.Configuration;
using AtomUI.Toolkits.GalleryBase.Localization;
using AtomUI.Toolkits.GalleryBase.Navigation;
using AtomUI.Toolkits.GalleryBase.Routing;
using Avalonia.Controls;
using ReactiveUI;
using ThemeIntGallery.Features.Community;
using ThemeIntGallery.Features.Foundations;
using ThemeIntGallery.Features.IconCatalog;
using ThemeIntGallery.Features.Overview;
using ThemeIntGallery.Features.ShowCases;
using ThemeIntGallery.Localization;
using ThemeIntGallery.Models;

namespace ThemeIntGallery;

public static class ThemeIntGalleryModule
{
    internal const string DesignBasicsGroupKey = "DesignBasics";
    internal const string IconsGroupKey = "Icons";
    internal const string ComponentsGroupKey = "Components";
    internal const string GeneralSubGroupKey = "General";
    internal const string LayoutSubGroupKey = "Layout";
    internal const string NavigationSubGroupKey = "Navigation";
    internal const string DataEntrySubGroupKey = "DataEntry";
    internal const string DataDisplaySubGroupKey = "DataDisplay";
    internal const string FeedbackSubGroupKey = "Feedback";
    internal const string IconRoutePrefix = "Icons/";

    private static readonly Lazy<IReadOnlyList<GalleryRouteDescriptor>> RouteDescriptors =
        new(CreateRouteDescriptors);

    public static GalleryBaseConfiguration CreateConfiguration()
    {
        var options = new GalleryBaseOptions();
        Configure(options);
        return options.BuildConfiguration();
    }

    public static GalleryBaseConfiguration GetConfiguration()
    {
        return GalleryBaseConfigurationProvider.Current ?? CreateConfiguration();
    }

    public static string IconRouteKey(string category) => $"{IconRoutePrefix}{category}";

    public static void Configure(GalleryBaseOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        ConfigureBranding(options.Branding);
        ConfigureNavigation(options.Navigation);
        foreach (var route in RouteDescriptors.Value)
        {
            options.Routes.Map(route);
        }
    }

    public static void RegisterViews(DefaultViewLocator locator)
    {
        ArgumentNullException.ThrowIfNull(locator);
        foreach (var route in RouteDescriptors.Value)
        {
            route.RegisterView(locator);
        }
    }

    internal static GalleryLocalizedText<WorkspaceWindowLangResourceKind> LocalizedIconCategory(string category)
    {
        if (!Enum.TryParse<WorkspaceWindowLangResourceKind>($"IconCategory{category}", out var resourceKind))
        {
            throw new InvalidOperationException($"No localized header exists for icon category '{category}'.");
        }

        return new GalleryLocalizedText<WorkspaceWindowLangResourceKind>(resourceKind, category);
    }

    private static void ConfigureBranding(GalleryBrandingOptions branding)
    {
        branding.AppName = "AtomUI Int Gallery";
        branding.Logo = "avares://ThemeIntGallery/Assets/atomui-int.svg";
        branding.VersionText = GalleryVersionInfo.DisplayVersion;
        branding.Links.Add(new GalleryLink("Website", GalleryProjectLinks.Website, Icon(AntDesignIconKind.GlobalOutlined)));
        branding.Links.Add(new GalleryLink("Gitee", GalleryProjectLinks.AtomUIGitee, Icon(AntDesignIconKind.GiteeOutlined)));
        branding.Links.Add(new GalleryLink("GitHub", GalleryProjectLinks.GitHub, Icon(AntDesignIconKind.GithubOutlined)));
    }

    private static void ConfigureNavigation(GalleryNavigationBuilder navigation)
    {
        navigation.DefaultRoute = OverviewViewModel.ID;
        navigation.AddPage(
            OverviewViewModel.ID,
            Localized(WorkspaceWindowLangResourceKind.NavigationOverview, "Overview"),
            Icon(AntDesignIconKind.HomeOutlined));

        navigation.AddPage(
            CommunityViewModel.ID,
            Localized(WorkspaceWindowLangResourceKind.NavigationCommunity, "Community"),
            Icon(AntDesignIconKind.TeamOutlined));

        var basics = navigation.AddGroup(
            DesignBasicsGroupKey,
            Localized(WorkspaceWindowLangResourceKind.NavigationDesignBasics, "Design Basics"),
            Icon(AntDesignIconKind.BgColorsOutlined));
        basics.AddPage(ColorsPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationColors, "Colors"), Icon(AntDesignIconKind.SkinOutlined));
        basics.AddPage(TypographyPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationTypography, "Typography"), Icon(AntDesignIconKind.FontSizeOutlined));
        basics.AddPage(SpacingPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationSpacing, "Spacing"), Icon(AntDesignIconKind.ColumnWidthOutlined));
        basics.AddPage(TokensPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationTokens, "Tokens"), Icon(AntDesignIconKind.CodeOutlined));

        var icons = navigation.AddGroup(
            IconsGroupKey,
            Localized(WorkspaceWindowLangResourceKind.NavigationIcons, "Icons"),
            Icon(AntDesignIconKind.StarOutlined));
        foreach (var category in new IconInfoRepository().Categories)
        {
            icons.AddPage(IconRouteKey(category), LocalizedIconCategory(category), IconCategoryIcon(category));
        }

        var components = navigation.AddGroup(
            ComponentsGroupKey,
            Localized(WorkspaceWindowLangResourceKind.NavigationComponents, "Components"),
            Icon(AntDesignIconKind.AppstoreOutlined));

        components.AddGroup(GeneralSubGroupKey, Localized(WorkspaceWindowLangResourceKind.NavigationGroupGeneral, "General"), Icon(AntDesignIconKind.ControlOutlined))
                  .AddPage(ButtonPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationButton, "Button"))
                  .AddPage(LinkPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationLink, "Link"))
                  .AddPage(SplitButtonPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationSplitButton, "SplitButton"))
                  .AddPage(DropdownButtonPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationDropdownButton, "DropdownButton"))
                  .AddPage(WindowPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationWindow, "Window"));

        components.AddGroup(LayoutSubGroupKey, Localized(WorkspaceWindowLangResourceKind.NavigationGroupLayout, "Layout"), Icon(AntDesignIconKind.LayoutOutlined))
                  .AddPage(SeparatorPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationSeparator, "Separator"))
                  .AddPage(SplitterPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationSplitter, "Splitter"))
                  .AddPage(GroupBoxPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationGroupBox, "GroupBox"));

        components.AddGroup(NavigationSubGroupKey, Localized(WorkspaceWindowLangResourceKind.NavigationGroupNavigation, "Navigation"), Icon(AntDesignIconKind.MenuOutlined))
                  .AddPage(TabControlPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationTabControl, "TabControl"))
                  .AddPage(MenuPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationMenu, "Menu"))
                  .AddPage(ToolbarPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationToolbar, "Toolbar"))
                  .AddPage(BreadcrumbPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationBreadcrumb, "Breadcrumb"));

        components.AddGroup(DataEntrySubGroupKey, Localized(WorkspaceWindowLangResourceKind.NavigationGroupDataEntry, "Data Entry"), Icon(AntDesignIconKind.FormOutlined))
                  .AddPage(LineEditPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationLineEdit, "LineEdit"))
                  .AddPage(SearchEditPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationSearchEdit, "SearchEdit"))
                  .AddPage(ComboBoxPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationComboBox, "ComboBox"))
                  .AddPage(SelectPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationSelect, "Select"))
                  .AddPage(CheckBoxPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationCheckBox, "CheckBox"))
                  .AddPage(RadioButtonPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationRadioButton, "RadioButton"))
                  .AddPage(ToggleSwitchPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationToggleSwitch, "ToggleSwitch"))
                  .AddPage(SegmentedPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationSegmented, "Segmented"))
                  .AddPage(DatePickerPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationDatePicker, "DatePicker"))
                  .AddPage(ColorPickerPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationColorPicker, "ColorPicker"));

        components.AddGroup(DataDisplaySubGroupKey, Localized(WorkspaceWindowLangResourceKind.NavigationGroupDataDisplay, "Data Display"), Icon(AntDesignIconKind.DatabaseOutlined))
                  .AddPage(TreeViewPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationTreeView, "TreeView"))
                  .AddPage(ListBoxPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationListBox, "ListBox"))
                  .AddPage(DataGridPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationDataGrid, "DataGrid"))
                  .AddPage(TagPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationTag, "Tag"))
                  .AddPage(ShortcutAndCodePage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationShortcutAndCode, "Shortcut and Code"))
                  .AddPage(ToolTipPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationToolTip, "ToolTip"));

        components.AddGroup(FeedbackSubGroupKey, Localized(WorkspaceWindowLangResourceKind.NavigationGroupFeedback, "Feedback"), Icon(AntDesignIconKind.BellOutlined))
                  .AddPage(AlertPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationAlert, "Alert"))
                  .AddPage(BannerPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationBanner, "Banner"))
                  .AddPage(NotificationPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationNotification, "Notification"))
                  .AddPage(PopupPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationPopup, "Popup"))
                  .AddPage(DialogPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationDialog, "Dialog"))
                  .AddPage(ProgressBarPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationProgressBar, "ProgressBar"))
                  .AddPage(LoaderPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationLoader, "Loader"))
                  .AddPage(ScrollViewerPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationScrollViewer, "ScrollViewer"));

        navigation.DefaultOpenKeys.Add(DesignBasicsGroupKey);
        navigation.DefaultOpenKeys.Add(ComponentsGroupKey);
    }

    private static IReadOnlyList<GalleryRouteDescriptor> CreateRouteDescriptors()
    {
        var routes = new GalleryRouteRegistry();
        routes.Map<OverviewViewModel, OverviewPage>(OverviewViewModel.ID, static s => new OverviewViewModel(s), static () => new OverviewPage());
        routes.Map<CommunityViewModel, CommunityPage>(CommunityViewModel.ID, static s => new CommunityViewModel(s), static () => new CommunityPage());

        // Design Basics (4)
        MapShowCase<ColorsPage>(routes, ColorsPage.Route);
        MapShowCase<TypographyPage>(routes, TypographyPage.Route);
        MapShowCase<SpacingPageViewModel, SpacingPage>(routes, SpacingPage.Route, static s => new SpacingPageViewModel(s));
        MapShowCase<TokensPage>(routes, TokensPage.Route);

        // Components — General (5)
        MapShowCase<ButtonPageViewModel, ButtonPage>(routes, ButtonPage.Route, static s => new ButtonPageViewModel(s));
        MapShowCase<LinkPageViewModel, LinkPage>(routes, LinkPage.Route, static s => new LinkPageViewModel(s));
        MapShowCase<SplitButtonPageViewModel, SplitButtonPage>(routes, SplitButtonPage.Route, static s => new SplitButtonPageViewModel(s));
        MapShowCase<DropdownButtonPageViewModel, DropdownButtonPage>(routes, DropdownButtonPage.Route, static s => new DropdownButtonPageViewModel(s));
        MapShowCase<WindowPageViewModel, WindowPage>(routes, WindowPage.Route, static s => new WindowPageViewModel(s));

        // Components — Layout (3)
        MapShowCase<SeparatorPageViewModel, SeparatorPage>(routes, SeparatorPage.Route, static s => new SeparatorPageViewModel(s));
        MapShowCase<SplitterPageViewModel, SplitterPage>(routes, SplitterPage.Route, static s => new SplitterPageViewModel(s));
        MapShowCase<GroupBoxPageViewModel, GroupBoxPage>(routes, GroupBoxPage.Route, static s => new GroupBoxPageViewModel(s));

        // Components — Navigation (4)
        MapShowCase<TabControlPage>(routes, TabControlPage.Route);
        MapShowCase<MenuPageViewModel, MenuPage>(routes, MenuPage.Route, static s => new MenuPageViewModel(s));
        MapShowCase<ToolbarPageViewModel, ToolbarPage>(routes, ToolbarPage.Route, static s => new ToolbarPageViewModel(s));
        MapShowCase<BreadcrumbPageViewModel, BreadcrumbPage>(routes, BreadcrumbPage.Route, static s => new BreadcrumbPageViewModel(s));

        // Components — Data Entry (10)
        MapShowCase<LineEditPage>(routes, LineEditPage.Route);
        MapShowCase<SearchEditPage>(routes, SearchEditPage.Route);
        MapShowCase<ComboBoxPageViewModel, ComboBoxPage>(routes, ComboBoxPage.Route, static s => new ComboBoxPageViewModel(s));
        MapShowCase<SelectPageViewModel, SelectPage>(routes, SelectPage.Route, static s => new SelectPageViewModel(s));
        MapShowCase<CheckBoxPageViewModel, CheckBoxPage>(routes, CheckBoxPage.Route, static s => new CheckBoxPageViewModel(s));
        MapShowCase<RadioButtonPageViewModel, RadioButtonPage>(routes, RadioButtonPage.Route, static s => new RadioButtonPageViewModel(s));
        MapShowCase<ToggleSwitchPageViewModel, ToggleSwitchPage>(routes, ToggleSwitchPage.Route, static s => new ToggleSwitchPageViewModel(s));
        MapShowCase<SegmentedPage>(routes, SegmentedPage.Route);
        MapShowCase<DatePickerPage>(routes, DatePickerPage.Route);
        MapShowCase<ColorPickerPage>(routes, ColorPickerPage.Route);

        // Components — Data Display (6)
        MapShowCase<TreeViewPage>(routes, TreeViewPage.Route);
        MapShowCase<ListBoxPage>(routes, ListBoxPage.Route);
        MapShowCase<DataGridPage>(routes, DataGridPage.Route);
        MapShowCase<TagPage>(routes, TagPage.Route);
        MapShowCase<ShortcutAndCodePage>(routes, ShortcutAndCodePage.Route);
        MapShowCase<ToolTipPageViewModel, ToolTipPage>(routes, ToolTipPage.Route, static s => new ToolTipPageViewModel(s));

        // Components — Feedback (8)
        MapShowCase<AlertPageViewModel, AlertPage>(routes, AlertPage.Route, static s => new AlertPageViewModel(s));
        MapShowCase<BannerPageViewModel, BannerPage>(routes, BannerPage.Route, static s => new BannerPageViewModel(s));
        MapShowCase<NotificationPageViewModel, NotificationPage>(routes, NotificationPage.Route, static s => new NotificationPageViewModel(s));
        MapShowCase<PopupPageViewModel, PopupPage>(routes, PopupPage.Route, static s => new PopupPageViewModel(s));
        MapShowCase<DialogPageViewModel, DialogPage>(routes, DialogPage.Route, static s => new DialogPageViewModel(s));
        MapShowCase<ProgressBarPageViewModel, ProgressBarPage>(routes, ProgressBarPage.Route, static s => new ProgressBarPageViewModel(s));
        MapShowCase<LoaderPageViewModel, LoaderPage>(routes, LoaderPage.Route, static s => new LoaderPageViewModel(s));
        MapShowCase<ScrollViewerPageViewModel, ScrollViewerPage>(routes, ScrollViewerPage.Route, static s => new ScrollViewerPageViewModel(s));

        // Icons (10)
        foreach (var category in new IconInfoRepository().Categories)
        {
            var captured = category;
            routes.Map<IconCatalogPageViewModel, IconCatalogPage>(
                IconRouteKey(captured),
                screen => new IconCatalogPageViewModel(screen, captured),
                static () => new IconCatalogPage());
        }

        return routes.Routes;
    }

    private static void MapShowCase<TView>(GalleryRouteRegistry routes, string routeId)
        where TView : class, IViewFor<ShowCasePageViewModel<TView>>, new()
    {
        routes.Map<ShowCasePageViewModel<TView>, TView>(
            routeId,
            screen => new ShowCasePageViewModel<TView>(screen, routeId),
            static () => new TView());
    }

    private static void MapShowCase<TViewModel, TView>(
        GalleryRouteRegistry routes,
        string routeId,
        Func<IScreen, TViewModel> viewModelFactory)
        where TViewModel : class, IRoutableViewModel
        where TView : class, IViewFor<TViewModel>, new()
    {
        routes.Map(
            routeId,
            viewModelFactory,
            static () => new TView());
    }

    private static GalleryLocalizedText<WorkspaceWindowLangResourceKind> Localized(
        WorkspaceWindowLangResourceKind kind,
        string fallback)
    {
        return new GalleryLocalizedText<WorkspaceWindowLangResourceKind>(kind, fallback);
    }

    internal static Func<PathIcon> Icon(AntDesignIconKind kind)
    {
        return () => (PathIcon)new AntDesignIconProvider(kind).ProvideValue(null!);
    }

    private static Func<PathIcon> IconCategoryIcon(string category)
    {
        return Icon(category switch
        {
            "Database" => AntDesignIconKind.DatabaseOutlined,
            "Editor" => AntDesignIconKind.CodeOutlined,
            "FilesAndNodes" => AntDesignIconKind.FolderOutlined,
            "General" => AntDesignIconKind.ControlOutlined,
            "Ides" => AntDesignIconKind.LaptopOutlined,
            "Learn" => AntDesignIconKind.ReadOutlined,
            "Plugins" => AntDesignIconKind.ApiOutlined,
            "RunDebugTerminalBuild" => AntDesignIconKind.PlayCircleOutlined,
            "SystemAndMisc" => AntDesignIconKind.SettingOutlined,
            "Vcs" => AntDesignIconKind.BranchesOutlined,
            _ => throw new InvalidOperationException($"No navigation icon exists for icon category '{category}'.")
        });
    }
}
