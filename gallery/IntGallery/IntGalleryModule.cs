using AtomUI.Icons.AntDesign;
using AtomUI.Toolkits.GalleryBase.Configuration;
using AtomUI.Toolkits.GalleryBase.Localization;
using AtomUI.Toolkits.GalleryBase.Navigation;
using AtomUI.Toolkits.GalleryBase.Routing;
using Avalonia.Controls;
using IntGallery.Features.Community;
using IntGallery.Features.Foundations;
using IntGallery.Features.IconCatalog;
using IntGallery.Features.Overview;
using IntGallery.Features.ShowCases;
using IntGallery.Localization;
using IntGallery.Models;
using ReactiveUI;

namespace IntGallery;

public static class IntGalleryModule
{
    internal const string DesignBasicsGroupKey = "DesignBasics";
    internal const string ComponentsGroupKey = "Components";
    internal const string IconsGroupKey = "Icons";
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
        options.Shell.SidebarWidth = 248;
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
        branding.VersionText = GalleryVersionInfo.DisplayVersion;
        branding.Links.Add(new GalleryLink("Website", GalleryProjectLinks.Website, Icon(AntDesignIconKind.GlobalOutlined)));
        branding.Links.Add(new GalleryLink("Figma", GalleryProjectLinks.IntUiKitFigma, Icon(AntDesignIconKind.LayoutOutlined)));
        branding.Links.Add(new GalleryLink("GitHub", GalleryProjectLinks.GitHub, Icon(AntDesignIconKind.GithubOutlined)));
    }

    private static void ConfigureNavigation(GalleryNavigationBuilder navigation)
    {
        navigation.DefaultRoute = OverviewViewModel.ID;
        navigation.AddPage(
            OverviewViewModel.ID,
            Localized(WorkspaceWindowLangResourceKind.NavigationOverview, "Overview"),
            Icon(AntDesignIconKind.HomeOutlined));

        var basics = navigation.AddGroup(
            DesignBasicsGroupKey,
            Localized(WorkspaceWindowLangResourceKind.NavigationDesignBasics, "Design Basics"),
            Icon(AntDesignIconKind.BgColorsOutlined));
        basics.AddPage(ColorsPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationColors, "Colors & Surfaces"), Icon(AntDesignIconKind.SkinOutlined));
        basics.AddPage(TypographyAndFontsPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationTypographyAndFonts, "Typography & Fonts"), Icon(AntDesignIconKind.FontSizeOutlined));
        basics.AddPage(SpacingAndTokensPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationSpacingAndTokens, "Spacing & Tokens"), Icon(AntDesignIconKind.ColumnWidthOutlined));

        var components = navigation.AddGroup(
            ComponentsGroupKey,
            Localized(WorkspaceWindowLangResourceKind.NavigationComponents, "Components"),
            Icon(AntDesignIconKind.AppstoreOutlined));
        components.AddPage(ButtonsAndActionsPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationButtonsAndActions, "Buttons & Actions"), Icon(AntDesignIconKind.ThunderboltOutlined));
        components.AddPage(InputsAndSearchPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationInputsAndSearch, "Inputs & Search"), Icon(AntDesignIconKind.EditOutlined));
        components.AddPage(ComboBoxAndDropdownPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationComboBoxAndDropdown, "ComboBox & Dropdown"), Icon(AntDesignIconKind.DownSquareOutlined));
        components.AddPage(SelectionAndTogglesPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationSelectionAndToggles, "Selection & Toggles"), Icon(AntDesignIconKind.CheckSquareOutlined));
        components.AddPage(TabsAndToolbarsPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationTabsAndToolbars, "Tabs & Toolbars"), Icon(AntDesignIconKind.BarsOutlined));
        components.AddPage(MenusAndShortcutsPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationMenusAndShortcuts, "Menus & Shortcuts"), Icon(AntDesignIconKind.MenuOutlined));
        components.AddPage(TreeAndListPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationTreeAndList, "Tree & List"), Icon(AntDesignIconKind.ApartmentOutlined));
        components.AddPage(TableDataGridPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationTableDataGrid, "Table & DataGrid"), Icon(AntDesignIconKind.TableOutlined));
        components.AddPage(OverlaysAndTooltipsPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationOverlaysAndTooltips, "Overlays & Tooltips"), Icon(AntDesignIconKind.MessageOutlined));
        components.AddPage(AlertsAndNotificationsPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationAlertsAndNotifications, "Alerts & Notifications"), Icon(AntDesignIconKind.BellOutlined));
        components.AddPage(ProgressAndScrollbarPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationProgressAndScrollbar, "Progress & Scrollbar"), Icon(AntDesignIconKind.DashboardOutlined));
        components.AddPage(PickersAndWindowsPage.Route, Localized(WorkspaceWindowLangResourceKind.NavigationPickersAndWindows, "Pickers & Windows"), Icon(AntDesignIconKind.DesktopOutlined));

        var icons = navigation.AddGroup(
            IconsGroupKey,
            Localized(WorkspaceWindowLangResourceKind.NavigationIcons, "Icons"),
            Icon(AntDesignIconKind.StarOutlined));
        foreach (var category in new IconInfoRepository().Categories)
        {
            icons.AddPage(IconRouteKey(category), LocalizedIconCategory(category), IconCategoryIcon(category));
        }

        navigation.AddPage(
            CommunityViewModel.ID,
            Localized(WorkspaceWindowLangResourceKind.NavigationCommunity, "Community"),
            Icon(AntDesignIconKind.TeamOutlined));

        navigation.DefaultOpenKeys.Add(DesignBasicsGroupKey);
        navigation.DefaultOpenKeys.Add(ComponentsGroupKey);
    }

    private static IReadOnlyList<GalleryRouteDescriptor> CreateRouteDescriptors()
    {
        var routes = new GalleryRouteRegistry();
        routes.Map<OverviewViewModel, OverviewPage>(OverviewViewModel.ID, static s => new OverviewViewModel(s), static () => new OverviewPage());
        routes.Map<CommunityViewModel, CommunityPage>(CommunityViewModel.ID, static s => new CommunityViewModel(s), static () => new CommunityPage());

        MapShowCase<ColorsPage>(routes, ColorsPage.Route);
        MapShowCase<TypographyAndFontsPage>(routes, TypographyAndFontsPage.Route);
        MapShowCase<SpacingAndTokensPage>(routes, SpacingAndTokensPage.Route);

        MapShowCase<ButtonsAndActionsPage>(routes, ButtonsAndActionsPage.Route);
        MapShowCase<InputsAndSearchPage>(routes, InputsAndSearchPage.Route);
        MapShowCase<ComboBoxAndDropdownPage>(routes, ComboBoxAndDropdownPage.Route);
        MapShowCase<SelectionAndTogglesPage>(routes, SelectionAndTogglesPage.Route);
        MapShowCase<TabsAndToolbarsPage>(routes, TabsAndToolbarsPage.Route);
        MapShowCase<MenusAndShortcutsPage>(routes, MenusAndShortcutsPage.Route);
        MapShowCase<TreeAndListPage>(routes, TreeAndListPage.Route);
        MapShowCase<TableDataGridPage>(routes, TableDataGridPage.Route);
        MapShowCase<OverlaysAndTooltipsPage>(routes, OverlaysAndTooltipsPage.Route);
        MapShowCase<AlertsAndNotificationsPage>(routes, AlertsAndNotificationsPage.Route);
        MapShowCase<ProgressAndScrollbarPage>(routes, ProgressAndScrollbarPage.Route);
        MapShowCase<PickersAndWindowsPage>(routes, PickersAndWindowsPage.Route);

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
        where TView : class, IViewFor<ShowCasePageViewModel>, new()
    {
        routes.Map<ShowCasePageViewModel, TView>(
            routeId,
            screen => new ShowCasePageViewModel(screen, routeId),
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
