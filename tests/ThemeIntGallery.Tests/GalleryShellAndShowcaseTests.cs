using System.Windows.Input;
using AtomUI;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.Int;
using AtomUI.Localization;
using AtomUI.Theme;
using AtomUI.Theme.Languages;
using AtomUI.Toolkits.GalleryBase.Shell;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
using ThemeIntGallery.Commands;
using ThemeIntGallery.Features.Foundations;
using ThemeIntGallery.Features.IconCatalog;
using ThemeIntGallery.Features.Overview;
using ThemeIntGallery.Features.ShowCases;
using ThemeIntGallery.Models;
using ThemeIntGallery.Workspace.ViewModels;
using ThemeIntGallery.Workspace.Views;
using ReactiveUI;
using DesktopButton = AtomUI.Desktop.Controls.Button;
using DesktopCheckBox = AtomUI.Desktop.Controls.CheckBox;
using DesktopDropdownButton = AtomUI.Desktop.Controls.DropdownButton;
using DesktopHyperLinkButton = AtomUI.Desktop.Controls.HyperLinkButton;
using DesktopListBox = AtomUI.Desktop.Controls.ListBox;
using DesktopMenuFlyoutPresenter = AtomUI.Desktop.Controls.MenuFlyoutPresenter;
using DesktopMenuItem = AtomUI.Desktop.Controls.MenuItem;
using DesktopNotificationCard = AtomUI.Desktop.Controls.NotificationCard;
using DesktopRadioButton = AtomUI.Desktop.Controls.RadioButton;
using DesktopSelect = AtomUI.Desktop.Controls.Select;
using DesktopSeparator = AtomUI.Desktop.Controls.Separator;
using DesktopTabStrip = AtomUI.Desktop.Controls.TabStrip;
using DesktopTextBlock = AtomUI.Desktop.Controls.TextBlock;
using DesktopToggleSwitch = AtomUI.Desktop.Controls.ToggleSwitch;
using DesktopTour = AtomUI.Desktop.Controls.Tour;
using DesktopTreeView = AtomUI.Desktop.Controls.TreeView;
using NavMenuNode = AtomUI.Desktop.Controls.NavMenuNode;

namespace ThemeIntGallery.Tests;

public class GalleryShellAndShowcaseTests
{
    [Fact]
    public void Workspace_window_mounts_shell_and_rebuilds_navigation_on_language_switch()
    {
        AvaloniaTestApp.EnsureInitialized();
        var languageManager = Application.Current!.GetLanguageManager()!;
        languageManager.ChangeLanguage(LanguageTags.EnUS);

        var window = new WorkspaceWindow();
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();

            window.Icon.ShouldNotBeNull();
            var shell = window.GetVisualDescendants().OfType<GalleryShellView>().Single();
            shell.ContentHost.Bounds.Width.ShouldBeGreaterThan(0);

            var nav = window.GetVisualDescendants().OfType<CaseNavigation>().Single();
            var host = (IGallerySidebarNavMenuHost)nav;
            var expectedTopLevel = ThemeIntGalleryModule.CreateConfiguration().NavigationNodes.Count;
            host.SidebarNavMenu.Items.Count.ShouldBe(expectedTopLevel);

            var collapseBtn = host.SidebarHeaderAction.ShouldBeOfType<DesktopButton>();
            AutomationProperties.GetName(collapseBtn).ShouldBe("Collapse navigation");

            // Ensure brand logo and collapse action button never overlap horizontally in expanded sidebar
            var brandContent = shell.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "WorkspaceBrandContent");
            var actionHost = shell.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "WorkspaceSidebarHeaderActionHost");
            brandContent.Bounds.Right.ShouldBeLessThanOrEqualTo(actionHost.Bounds.Left);

            collapseBtn.RaiseEvent(new RoutedEventArgs(DesktopButton.ClickEvent));
            host.SidebarNavMenu.IsInlineCollapsed.ShouldBeTrue();
            AutomationProperties.GetName(collapseBtn).ShouldBe("Expand navigation");

            // Verify TitleBar menu omits Design Language and provides full Theme menu plus Layout direction menu
            window.Resources.TryGetValue("WorkspaceTitleBarMenu", out var menuObj).ShouldBeTrue();
            var topMenu = menuObj.ShouldBeOfType<AtomUI.Desktop.Controls.Menu>();
            topMenu.Items.Count.ShouldBe(4); // Settings, Theme, Language, Layout direction

            var themeRoot = topMenu.Items.OfType<AtomUI.Desktop.Controls.MenuItem>().Single(m => m.Name == "ThemeMenuRoot");
            var themeSubItems = themeRoot.Items.OfType<AtomUI.Desktop.Controls.MenuItem>().ToArray();
            themeSubItems.Select(m => m.Name).ShouldBe(
            [
                "BrandColorMenuItem",
                "NeutralColorMenuItem",
                "AppearanceMenuItem",
                "CompactModeMenuItem",
                "OtherThemesMenuItem",
                "EnableMotionMenuItem",
                "EnableWaveSpiritMenuItem"
            ]);

            var layoutDirectionRoot = topMenu.Items.OfType<AtomUI.Desktop.Controls.MenuItem>()
                .Single(m => m.Name == "LayoutDirectionMenuRoot");
            var layoutDirectionItems = layoutDirectionRoot.Items.OfType<AtomUI.Desktop.Controls.MenuItem>().ToArray();
            layoutDirectionItems.Select(m => m.Name).ShouldBe(
            [
                "LayoutDirectionFollowLanguageMenuItem",
                "LayoutDirectionLeftToRightMenuItem",
                "LayoutDirectionRightToLeftMenuItem"
            ]);
            window.ViewModel!.LayoutDirectionMode.ShouldBe(FlowDirectionMode.FollowLanguage);
            window.ViewModel.IsLayoutDirectionFollowingLanguage.ShouldBeTrue();

            window.ViewModel.LayoutDirectionMode = FlowDirectionMode.RightToLeft;
            Dispatcher.UIThread.RunJobs();
            window.ViewModel.IsLayoutDirectionRightToLeft.ShouldBeTrue();
            window.FlowDirection.ShouldBe(Avalonia.Media.FlowDirection.RightToLeft);

            window.ViewModel.LayoutDirectionMode = FlowDirectionMode.LeftToRight;
            Dispatcher.UIThread.RunJobs();
            window.ViewModel.IsLayoutDirectionLeftToRight.ShouldBeTrue();
            window.FlowDirection.ShouldBe(Avalonia.Media.FlowDirection.LeftToRight);

            window.ViewModel.LayoutDirectionMode = FlowDirectionMode.FollowLanguage;
            Dispatcher.UIThread.RunJobs();
            window.ViewModel.IsLayoutDirectionFollowingLanguage.ShouldBeTrue();
            window.FlowDirection.ShouldBe(Avalonia.Media.FlowDirection.LeftToRight);

            var brandColorMenu = themeSubItems.Single(m => m.Name == "BrandColorMenuItem");
            brandColorMenu.IsEnabled.ShouldBeTrue();
            brandColorMenu.Items.OfType<AtomUI.Desktop.Controls.MenuItem>().Count().ShouldBeGreaterThan(5);

            var neutralColorMenu = themeSubItems.Single(m => m.Name == "NeutralColorMenuItem");
            neutralColorMenu.IsEnabled.ShouldBeFalse();

            var appearanceMenu = themeSubItems.Single(m => m.Name == "AppearanceMenuItem");
            appearanceMenu.Items.OfType<AtomUI.Desktop.Controls.MenuItem>().Select(m => m.Name).ShouldBe(
            [
                "LightModeMenuItem",
                "DarkModeMenuItem",
                "FollowSystemMenuItem"
            ]);

            // Exercise Brand Color selection & reset and Appearance switching
            var polarGreen = Avalonia.Media.Color.Parse("#52C41A");
            window.ViewModel!.SetBrandColorCommand.Execute(polarGreen).Subscribe();
            Dispatcher.UIThread.RunJobs();
            window.ViewModel.BrandColor.ShouldBe(polarGreen);

            window.ViewModel.SetBrandColorCommand.Execute(null).Subscribe();
            Dispatcher.UIThread.RunJobs();
            window.ViewModel.BrandColor.ShouldBeNull();

            languageManager.ChangeLanguage(LanguageTags.ZhCN);
            Dispatcher.UIThread.RunJobs();
            host.SidebarNavMenu.Items.Count.ShouldBe(expectedTopLevel);
            host.SidebarNavMenu.Items.OfType<NavMenuNode>()
                .Select(n => n.ItemKey!.Value.Value)
                .Distinct()
                .Count()
                .ShouldBe(expectedTopLevel);
        }
        finally
        {
            Application.Current!.GetFlowDirectionSettings().Mode = FlowDirectionMode.FollowLanguage;
            languageManager.ChangeLanguage(LanguageTags.EnUS);
            window.Close();
            Dispatcher.UIThread.RunJobs();
        }
    }

    [Fact]
    public async Task Overview_uses_webp_banner_dynamic_package_commands_and_anti_race_copy()
    {
        AvaloniaTestApp.EnsureInitialized();
        AssetLoader.Exists(new Uri("avares://ThemeIntGallery/Assets/atomui-int-banner.webp")).ShouldBeTrue();
        AssetLoader.Exists(new Uri("avares://ThemeIntGallery/Assets/atomui-int-banner.png")).ShouldBeFalse();

        var vm = new OverviewViewModel(new TestScreen());
        vm.DotNetCliInstallCommand.ShouldContain("AtomUI.Icons.Int");
        var fontsVersion = GalleryVersionInfo.AtomUIFontsVersion;
        foreach (var package in new[] { "AtomUI.Fonts.Inter", "AtomUI.Fonts.JetBrainsMono" })
        {
            vm.DotNetCliInstallCommand.ShouldContain($"dotnet add package {package} --version {fontsVersion}");
            vm.PackageReferenceInstallCommand.ShouldContain($"Include=\"{package}\" Version=\"{fontsVersion}\"");
            vm.PackageManagerInstallCommand.ShouldContain($"Install-Package {package} -Version {fontsVersion}");
        }
        vm.QuickStartSetupSnippet.ShouldContain(".WithFontInter()");
        vm.QuickStartSetupSnippet.ShouldContain(".WithFontJetBrainsMono()");
        vm.IncludeFonts = false;
        vm.DotNetCliInstallCommand.ShouldNotContain("AtomUI.Fonts.");
        vm.QuickStartSetupSnippet.ShouldNotContain(".WithFontInter()");
        vm.QuickStartSetupSnippet.ShouldNotContain(".WithFontJetBrainsMono()");
        vm.IncludeIcons = false;
        vm.DotNetCliInstallCommand.ShouldNotContain("AtomUI.Icons.Int");

        var writes = new Dictionary<string, TaskCompletionSource>();
        var feedback = new List<string>();
        var page = new OverviewPage(
            (text, _) => (writes[text] = new TaskCompletionSource()).Task,
            feedback.Add)
        {
            DataContext = vm
        };

        var window = new Avalonia.Controls.Window { Width = 1000, Height = 720, Content = page };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();

            var first = page.RequestCopyAsync("cmd1");
            var second = page.RequestCopyAsync("cmd2");
            writes["cmd2"].SetResult();
            (await second).ShouldBeTrue();
            writes["cmd1"].SetResult();
            (await first).ShouldBeFalse();
            feedback.Count.ShouldBe(1);
        }
        finally
        {
            window.Close();
            Dispatcher.UIThread.RunJobs();
        }
    }

    [Fact]
    public async Task Icon_repository_and_catalog_support_filtering_disposal_geometry_and_anti_race_copy()
    {
        AvaloniaTestApp.EnsureInitialized();
        var allCatalogIcons = IntIconCatalog.GetIcons();
        allCatalogIcons.Count.ShouldBe(2272);
        allCatalogIcons.Select(i => i.Name).Distinct().Count().ShouldBe(allCatalogIcons.Count);
        foreach (var entry in allCatalogIcons)
        {
            var icon = entry.Creator().ShouldBeAssignableTo<IntIcon>()!;
            var vb = icon.GeneratedViewBox;
            var gb = icon.GeneratedGeometryBounds;
            var dx = Math.Abs((gb.X + gb.Width * 0.5) - (vb.X + vb.Width * 0.5)) / vb.Width;
            var dy = Math.Abs((gb.Y + gb.Height * 0.5) - (vb.Y + vb.Height * 0.5)) / vb.Height;
            dx.ShouldBeLessThan(0.09, $"{entry.Name} is off-center horizontally (vb={vb}, gb={gb})");
            dy.ShouldBeLessThan(0.09, $"{entry.Name} is off-center vertically (vb={vb}, gb={gb})");
        }

        using var repo = new IconInfoRepository();
        repo.Categories.Count.ShouldBe(10);
        var totalFromRepo = 0;
        foreach (var category in repo.Categories)
        {
            foreach (var theme in new[] { IntIconThemeMode.Auto, IntIconThemeMode.Light, IntIconThemeMode.Dark })
            {
                repo.Category = category;
                repo.IconTheme = theme;
                repo.Filter = null;
                repo.RefreshIconInfos();
                repo.HasMatches.ShouldBeTrue($"{category}/{theme}");
                if (theme == IntIconThemeMode.Auto)
                {
                    totalFromRepo += repo.MatchedIconCount;
                }
                foreach (var info in repo.ActivatedIconInfos!)
                {
                    var icon = info.Icon.ShouldBeAssignableTo<IntIcon>()!;
                    icon.ThemeMode.ShouldBe(theme);
                    icon.HasGeneratedGeometryMetadata.ShouldBeTrue(info.Name);
                    icon.GeneratedViewBox.Width.ShouldBeGreaterThan(0);
                    icon.GeneratedViewBox.Height.ShouldBeGreaterThan(0);
                }
            }
        }
        totalFromRepo.ShouldBe(allCatalogIcons.Count);

        repo.Category = "General";
        repo.IconTheme = IntIconThemeMode.Auto;
        repo.Filter = "search";
        repo.HasMatches.ShouldBeTrue();
        repo.ActivatedIconInfos!.ShouldAllBe(i => i.Name.Contains("search", StringComparison.OrdinalIgnoreCase));

        repo.Filter = "__definitely_missing__";
        repo.HasMatches.ShouldBeFalse();
        repo.MatchedIconCount.ShouldBe(0);

        var writes = new Dictionary<string, TaskCompletionSource>();
        var feedback = new List<string>();
        var page = new IconCatalogPage(
            (text, _) => (writes[text] = new TaskCompletionSource()).Task,
            feedback.Add);
        var host = new Avalonia.Controls.Window { Width = 900, Height = 600, Content = page };
        try
        {
            host.Show();
            Dispatcher.UIThread.RunJobs();

            // Verify monochrome icons hosted inside styled IconInfoItem preserve official Int UI colors
            // rather than being hijacked by base Icon ControlTheme default ColorText (#000000),
            // while explicit LocalValue StrokeBrush still tints them.
            var monoIcon = new DatabaseList();
            var presenter = new IconPresenter { Icon = monoIcon };
            host.Content = presenter;
            Dispatcher.UIThread.RunJobs();
            monoIcon.ResolveMonochromeOverride().ShouldBeNull();
            monoIcon.StrokeBrush = Avalonia.Media.Brushes.White;
            monoIcon.ResolveMonochromeOverride().ShouldBe(Avalonia.Media.Brushes.White);
            host.Content = page;
            Dispatcher.UIThread.RunJobs();

            var r1 = page.RequestCopyAsync("GeneralSearch");
            var r2 = page.RequestCopyAsync("GeneralSettings");
            writes["GeneralSettings"].SetResult();
            (await r2).ShouldBeTrue();
            writes["GeneralSearch"].SetResult();
            (await r1).ShouldBeFalse();
            feedback.Count.ShouldBe(1);
            feedback[0].ShouldContain("GeneralSettings");
        }
        finally
        {
            host.Close();
            Dispatcher.UIThread.RunJobs();
        }
    }

    [Fact]
    public void All_basics_and_showcase_routes_mount_in_Int_light_and_dark_and_the_shell_can_switch_to_compact()
    {
        AvaloniaTestApp.EnsureInitialized();
        var configuration = ThemeIntGalleryModule.CreateConfiguration();
        var window = new WorkspaceWindow { Width = 1280, Height = 820 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();

            window.ViewModel!.CurrentDesignLanguage.ShouldBe("Int");

            static IEnumerable<string> CollectRouteKeys(IEnumerable<AtomUI.Toolkits.GalleryBase.Navigation.GalleryNavigationNode> nodes)
            {
                foreach (var node in nodes)
                {
                    if (node.IsRoute)
                    {
                        yield return node.Key.Value;
                    }
                    foreach (var childKey in CollectRouteKeys(node.Children))
                    {
                        yield return childKey;
                    }
                }
            }

            var routeKeys = CollectRouteKeys(configuration.NavigationNodes).ToArray();
            routeKeys.Length.ShouldBe(52);

            var shell = window.GetVisualDescendants().OfType<GalleryShellView>().Single();

            foreach (var isDark in new[] { false, true })
            {
                window.ViewModel.ToggleDarkModeCommand.Execute(isDark).Subscribe();
                Dispatcher.UIThread.RunJobs();

                foreach (var routeKey in routeKeys)
                {
                    window.ViewModel.CaseNavigation.CanNavigateTo(routeKey).ShouldBeTrue(routeKey);
                    window.ViewModel.CaseNavigation.NavigateToCommand.Execute(routeKey).Subscribe();
                    Dispatcher.UIThread.RunJobs();
                    window.UpdateLayout();

                    var expectedViewType = configuration.Routes.GetRequiredRoute(routeKey).ViewType;
                    shell.RoutedViewHost.Content.ShouldNotBeNull(routeKey);
                    shell.RoutedViewHost.Content!.GetType().ShouldBe(expectedViewType, $"Route '{routeKey}' rendered wrong view!");

                    if (shell.RoutedViewHost.Content is ThemeIntGallery.Features.Foundations.TokensPage tokensPage)
                    {
                        var tokenList = tokensPage.GetVisualDescendants().OfType<ItemsControl>().Single(c => c.Name == "TokenList");
                        var entries = tokenList.ItemsSource.ShouldBeAssignableTo<IEnumerable<ThemeIntGallery.Features.Foundations.RuntimeTokenEntry>>()!.ToArray();
                        entries.ShouldNotBeEmpty();
                        entries.ShouldAllBe(e => e.Value != "(unresolved)", $"Unresolved token on TokensPage in isDark={isDark}");
                    }
                }
            }

            window.ViewModel.ToggleCompactModeCommand.Execute(true).Subscribe();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();

            var theme = Application.Current!.GetThemeManager()!.CurrentTheme!;
            theme.Language.ShouldBe("Int");
            theme.Variant.Density.ShouldBe(DesignDensity.Compact);
        }
        finally
        {
            window.ViewModel!.ToggleCompactModeCommand.Execute(false).Subscribe();
            window.ViewModel.ToggleDarkModeCommand.Execute(false).Subscribe();
            Dispatcher.UIThread.RunJobs();
            window.Close();
            Dispatcher.UIThread.RunJobs();
        }
    }

    [Fact]
    public void Showcase_pages_use_real_interactive_controls_with_live_state_updates()
    {
        AvaloniaTestApp.EnsureInitialized();
        var screen = new TestScreen();
        var host   = new Avalonia.Controls.Window { Width = 1280, Height = 900 };
        try
        {
            host.Show();
            Dispatcher.UIThread.RunJobs();

            static void AssertNoRawClrTypeNames(Control root, string pageName)
            {
                var badTexts = root.GetVisualDescendants()
                                   .OfType<Avalonia.Controls.TextBlock>()
                                   .Select(tb => tb.Text)
                                   .Where(t => !string.IsNullOrEmpty(t) &&
                                               (t.Contains("Avalonia.Controls.", StringComparison.Ordinal) ||
                                                t.Contains("ThemeIntGallery.Features.", StringComparison.Ordinal)))
                                   .ToArray();
                badTexts.ShouldBeEmpty($"{pageName} rendered un-templated CLR type names: {string.Join(", ", badTexts)}");
            }

            // 1. MenuPage: Light & Dark dual-theme context menu uses real MenuFlyoutPresenter via ShowcaseTemplate
            var menuVm   = new MenuPageViewModel(screen);
            var menuPage = new MenuPage { DataContext = menuVm };
            host.Content = menuPage;
            Dispatcher.UIThread.RunJobs();
            var presenters = menuPage.GetVisualDescendants().OfType<DesktopMenuFlyoutPresenter>().ToArray();
            presenters.Length.ShouldBe(2);
            var findUsages = presenters[0].Items.OfType<DesktopMenuItem>().First(i => i.Header?.ToString() == "Find Usages");
            findUsages.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.MenuItem.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            menuVm.LastCommandText.ShouldContain("Find Usages");
            menuPage.FindControl<DesktopTextBlock>("DualThemeMenuFeedbackText")!.Text!.ShouldContain("Find Usages");

            // 2. ScrollViewerPage: synced Select and ListBox without overlapping static dropdown
            var scrollVm   = new ScrollViewerPageViewModel(screen);
            var scrollPage = new ScrollViewerPage { DataContext = scrollVm };
            host.Content = scrollPage;
            Dispatcher.UIThread.RunJobs();
            var fontSizeSelect = scrollPage.FindControl<DesktopSelect>("FontSizeSelect")!;
            var fontSizeList   = scrollPage.FindControl<DesktopListBox>("FontSizeListBox")!;
            fontSizeSelect.SelectedOption?.Header?.ToString().ShouldBe("13");
            fontSizeList.SelectedIndex = 8; // 16
            Dispatcher.UIThread.RunJobs();
            fontSizeSelect.SelectedOption?.Header?.ToString().ShouldBe("16");
            scrollVm.ActiveSizeLabel.ShouldContain("16 pt");
            scrollPage.FindControl<DesktopTextBlock>("FontSizePreviewText")!.Text!.ShouldContain("16 pt");
            AssertNoRawClrTypeNames(scrollPage, nameof(ScrollViewerPage));

            // 3. PopupPage: real ListBoxes in Run popup + TabStrip/SearchEdit filtering in Search Everywhere
            var popupVm   = new PopupPageViewModel(screen);
            var popupPage = new PopupPage { DataContext = popupVm };
            host.Content = popupPage;
            Dispatcher.UIThread.RunJobs();
            var runLists = popupPage.GetVisualDescendants()
                                    .OfType<DesktopListBox>()
                                    .Where(lb => lb.Name != "SearchResultsList")
                                    .ToArray();
            runLists.Length.ShouldBeGreaterThanOrEqualTo(2);
            runLists[0].SelectedIndex = 1;
            Dispatcher.UIThread.RunJobs();
            popupVm.LightRunPopup.FooterText.ShouldContain("ThemeIntGallery.Tests");
            var searchTabs    = popupPage.FindControl<DesktopTabStrip>("SearchScopeTabs")!;
            var searchResults = popupPage.FindControl<DesktopListBox>("SearchResultsList")!;
            searchTabs.SelectedIndex = 1; // Classes
            Dispatcher.UIThread.RunJobs();
            searchResults.Items.Count.ShouldBeGreaterThan(0);
            popupPage.FindControl<DesktopTextBlock>("SearchStatusText")!.Text!.ShouldContain("Classes");
            AssertNoRawClrTypeNames(popupPage, nameof(PopupPage));

            // 4. ToggleSwitchPage: real TabStrip + templated ListBox + live ToggleSwitch summary
            var toggleVm   = new ToggleSwitchPageViewModel(screen);
            var togglePage = new ToggleSwitchPage { DataContext = toggleVm };
            host.Content = togglePage;
            Dispatcher.UIThread.RunJobs();
            togglePage.FindControl<DesktopTabStrip>("ActionsScopeTabs").ShouldNotBeNull();
            var actionsList = togglePage.FindControl<DesktopListBox>("ActionsListBox")!;
            var rowToggles  = actionsList.GetVisualDescendants().OfType<DesktopToggleSwitch>().ToArray();
            rowToggles.Length.ShouldBe(4);
            rowToggles[3].IsChecked = true;
            Dispatcher.UIThread.RunJobs();
            togglePage.FindControl<DesktopTextBlock>("ActionsSummaryText")!.Text!.ShouldContain("4 / 4");
            AssertNoRawClrTypeNames(togglePage, nameof(ToggleSwitchPage));

            // 5. DialogPage: real BindableTreeItemNode TreeView + live search + Preferences Apply reactivity
            var dialogVm   = new DialogPageViewModel(screen);
            var dialogPage = new DialogPage { DataContext = dialogVm };
            host.Content = dialogPage;
            Dispatcher.UIThread.RunJobs();
            var settingsTree = dialogPage.FindControl<DesktopTreeView>("SettingsCategoryTree")!;
            var keymapNode   = dialogVm.FilteredCategories.Single(c => c.HeaderText == "Keymap");
            settingsTree.SelectedItem = keymapNode;
            Dispatcher.UIThread.RunJobs();
            dialogPage.FindControl<DesktopTextBlock>("SettingsPaneTitle")!.Text.ShouldBe("Keymap");
            dialogPage.FindControl<StackPanel>("KeymapSettingsPane")!.IsVisible.ShouldBeTrue();
            dialogVm.SettingsSearchQuery = "Font";
            Dispatcher.UIThread.RunJobs();
            dialogVm.FilteredCategories.Select(c => c.HeaderText).ShouldBe(["Editor"]);
            dialogVm.SettingsSearchQuery = string.Empty;
            Dispatcher.UIThread.RunJobs();
            dialogVm.LightPreferences.HasPendingChanges.ShouldBeFalse();
            dialogVm.LightPreferences.ApplyCommand.CanExecute().ShouldBeFalse();
            dialogVm.LightPreferences.EnableSplitDividers = false;
            dialogVm.LightPreferences.HasPendingChanges.ShouldBeTrue();
            dialogVm.LightPreferences.ApplyCommand.CanExecute().ShouldBeTrue();
            dialogVm.LightPreferences.ApplyCommand.Execute();
            dialogVm.LightPreferences.HasPendingChanges.ShouldBeFalse();
            dialogVm.LightPreferences.ApplyCommand.CanExecute().ShouldBeFalse();
            dialogVm.OpenDrawerCommand.Execute();
            dialogVm.IsDrawerOpen.ShouldBeTrue();
            dialogVm.CloseDrawerCommand.Execute();
            dialogVm.IsDrawerOpen.ShouldBeFalse();
            AssertNoRawClrTypeNames(dialogPage, nameof(DialogPage));

            // 6. WindowPage: real Project ListBox switches editor preview
            var windowVm   = new WindowPageViewModel(screen);
            var windowPage = new WindowPage { DataContext = windowVm };
            host.Content = windowPage;
            Dispatcher.UIThread.RunJobs();
            var projectLists = windowPage.GetVisualDescendants().OfType<DesktopListBox>().ToArray();
            projectLists.Length.ShouldBe(2);
            projectLists[0].SelectedIndex = 1;
            Dispatcher.UIThread.RunJobs();
            windowVm.LightPreview.EditorPreview.ShouldContain("IntToken");
            AssertNoRawClrTypeNames(windowPage, nameof(WindowPage));

            // 7. NotificationPage: 6 declarative NotificationCard instances (3 Light + 3 Dark) + close/restore
            var notificationVm   = new NotificationPageViewModel(screen);
            var notificationPage = new NotificationPage { DataContext = notificationVm };
            host.Content = notificationPage;
            Dispatcher.UIThread.RunJobs();
            notificationPage.GetVisualDescendants().OfType<DesktopNotificationCard>().Count().ShouldBe(6);
            notificationVm.LightBalloons.Dismiss(notificationVm.LightBalloons.Items[0]);
            Dispatcher.UIThread.RunJobs();
            notificationPage.GetVisualDescendants().OfType<DesktopNotificationCard>().Count().ShouldBe(5);
            notificationVm.RestoreBalloonsCommand.Execute();
            Dispatcher.UIThread.RunJobs();
            notificationPage.GetVisualDescendants().OfType<DesktopNotificationCard>().Count().ShouldBe(6);

            // 8. ToolTipPage: Got It walkthrough + Editor quick fix + real AtomUI Tour
            var toolTipVm   = new ToolTipPageViewModel(screen);
            var toolTipPage = new ToolTipPage { DataContext = toolTipVm };
            host.Content = toolTipPage;
            Dispatcher.UIThread.RunJobs();
            toolTipVm.LightWalkthrough.AdvanceCommand.Execute();
            toolTipVm.LightWalkthrough.StepCounterText.ShouldBe("2 of 3");
            var quickFixLink = toolTipPage.FindControl<DesktopHyperLinkButton>("ErrorQuickFixLink")!;
            quickFixLink.Command.ShouldBe(toolTipVm.ToggleErrorQuickFixCommand);
            quickFixLink.Command!.Execute(quickFixLink.CommandParameter);
            Dispatcher.UIThread.RunJobs();
            toolTipPage.FindControl<DesktopTextBlock>("ErrorDiagnosticTitle")!.Text!.ShouldContain("Resolved");
            toolTipPage.FindControl<DesktopTour>("LiveGotItTour").ShouldNotBeNull();

            // 9. CheckBoxPage: pure MVVM synchronized tri-state parent/child checkboxes
            var checkBoxVm   = new CheckBoxPageViewModel(screen);
            var checkBoxPage = new CheckBoxPage { DataContext = checkBoxVm };
            host.Content = checkBoxPage;
            Dispatcher.UIThread.RunJobs();
            var parentCheck = checkBoxPage.FindControl<DesktopCheckBox>("ParentInspectionCheck")!;
            parentCheck.IsChecked.ShouldBeNull();
            checkBoxPage.FindControl<DesktopCheckBox>("WcagRuleCheck")!.IsChecked = true;
            Dispatcher.UIThread.RunJobs();
            parentCheck.IsChecked.ShouldBe(true);

            // 10. LinkPage: real DropdownButton links + declarative NotificationCard
            var linkVm   = new LinkPageViewModel(screen);
            var linkPage = new LinkPage { DataContext = linkVm };
            host.Content = linkPage;
            Dispatcher.UIThread.RunJobs();
            linkPage.GetVisualDescendants().OfType<DesktopDropdownButton>().Count().ShouldBeGreaterThanOrEqualTo(5);
            linkPage.GetVisualDescendants().OfType<DesktopNotificationCard>().Count().ShouldBe(1);

            // 11. GroupBoxPage: real AtomUI Separator headers + Reset layout command
            var groupBoxVm   = new GroupBoxPageViewModel(screen);
            var groupBoxPage = new GroupBoxPage { DataContext = groupBoxVm };
            host.Content = groupBoxPage;
            Dispatcher.UIThread.RunJobs();
            groupBoxPage.GetVisualDescendants().OfType<DesktopSeparator>().Count().ShouldBeGreaterThanOrEqualTo(5);
            groupBoxVm.ShowIndentGuides = false;
            groupBoxVm.ResetLayoutCommand.Execute();
            groupBoxVm.ShowIndentGuides.ShouldBeTrue();

            // 12. RadioButtonPage: Light and Dark panes use isolated GroupNames & preserve Selected + Disabled checked states
            var radioVm   = new RadioButtonPageViewModel(screen);
            var radioPage = new RadioButtonPage { DataContext = radioVm };
            host.Content = radioPage;
            Dispatcher.UIThread.RunJobs();
            var dualRadios = radioPage.GetVisualDescendants()
                                      .OfType<DesktopRadioButton>()
                                      .Where(r => r.GroupName is "LightRadioState" or "DarkRadioState" or "LightRadioDis" or "DarkRadioDis")
                                      .ToArray();
            dualRadios.Length.ShouldBe(8);
            dualRadios.Count(r => r.GroupName is "LightRadioState" or "DarkRadioState" && r.IsChecked == true).ShouldBe(2);
            dualRadios.Count(r => r.GroupName is "LightRadioDis" or "DarkRadioDis" && r.IsChecked == true).ShouldBe(2);

            // 13. SelectPage: interactive Light/Dark Toolbar branch dropdowns
            var selectVm   = new SelectPageViewModel(screen);
            var selectPage = new SelectPage { DataContext = selectVm };
            host.Content = selectPage;
            Dispatcher.UIThread.RunJobs();
            selectVm.LightBranchToolbar.SelectBranchCommand.Execute("main");
            selectVm.LightBranchToolbar.ButtonText.ShouldBe("Branch: main");
            selectVm.DarkBranchToolbar.ButtonText.ShouldBe("Branch: release/6.0");

            // 14. SplitterPage & SeparatorPage & SpacingPage: live MVVM interactivity
            var splitterVm   = new SplitterPageViewModel(screen);
            var splitterPage = new SplitterPage { DataContext = splitterVm };
            host.Content = splitterPage;
            Dispatcher.UIThread.RunJobs();
            splitterVm.SelectedNode = (SplitterWorkspaceNode)splitterVm.WorkspaceNodes[0].Children[0]; // App.axaml
            Dispatcher.UIThread.RunJobs();
            splitterPage.FindControl<DesktopTextBlock>("SplitterEditorTitle")!.Text.ShouldBe("App.axaml");
            AssertNoRawClrTypeNames(splitterPage, nameof(SplitterPage));

            var separatorVm   = new SeparatorPageViewModel(screen);
            var separatorPage = new SeparatorPage { DataContext = separatorVm };
            host.Content = separatorPage;
            Dispatcher.UIThread.RunJobs();
            separatorVm.InvokeActionCommand.Execute("Toolbar action triggered: Build Project.");
            separatorPage.FindControl<DesktopTextBlock>("SeparatorStatusText")!.Text!.ShouldContain("Build Project");

            var spacingVm   = new SpacingPageViewModel(screen);
            var spacingPage = new SpacingPage { DataContext = spacingVm };
            host.Content = spacingPage;
            Dispatcher.UIThread.RunJobs();
            spacingVm.SelectedDensityIndex = 1;
            spacingVm.ApplyCommand.Execute();
            spacingVm.PreviewSizeType.ShouldBe(SizeType.Small);
            spacingVm.CancelCommand.Execute();
            spacingVm.PreviewSizeType.ShouldBe(SizeType.Middle);

            // 15. ButtonPage, AlertPage, BannerPage, ProgressBarPage, LoaderPage, Split/Dropdown/Breadcrumb/Toolbar ViewModels
            var buttonVm = new ButtonPageViewModel(screen);
            buttonVm.NextTipCommand.Execute();
            buttonVm.CurrentTipText.ShouldContain("Tip 2 of 3");
            buttonVm.ReplaceOneCommand.Execute();
            buttonVm.ExampleStatus.ShouldContain("Replaced 1");

            var alertVm = new AlertPageViewModel(screen);
            alertVm.LightBoard.DontAskAgain = true;
            alertVm.LightBoard.ConfirmExitOkCommand.Execute();
            alertVm.ResultText.ShouldContain("Do not ask again: checked");

            var bannerVm = new BannerPageViewModel(screen);
            bannerVm.DismissLessonBannerCommand.Execute();
            bannerVm.IsLessonBannerVisible.ShouldBeFalse();
            bannerVm.RestoreLessonBannerCommand.Execute();
            bannerVm.IsLessonBannerVisible.ShouldBeTrue();

            var progressVm = new ProgressBarPageViewModel(screen);
            progressVm.StepProgressCommand.Execute();
            progressVm.IndexingValue.ShouldBe(79);
            progressVm.ToggleIndexingCommand.Execute();
            progressVm.IndexingLabel.ShouldContain("stopped");
            progressVm.StatusBarText.ShouldContain("paused");

            var loaderVm = new LoaderPageViewModel(screen);
            loaderVm.ToggleScanCommand.Execute();
            loaderVm.IsScanning.ShouldBeFalse();

            var splitVm = new SplitButtonPageViewModel(screen);
            splitVm.InvokePrimaryCommand.Execute("Run Debug");
            splitVm.LastActionText.ShouldContain("Run Debug");

            var dropdownVm = new DropdownButtonPageViewModel(screen);
            dropdownVm.SelectBranchCommand.Execute("feature/int-ui");
            dropdownVm.ActiveBranch.ShouldBe("feature/int-ui");
            dropdownVm.SelectedActionText.ShouldContain("feature/int-ui");

            var breadcrumbVm = new BreadcrumbPageViewModel(screen);
            breadcrumbVm.SelectSegmentCommand.Execute("src/IntToken.cs");
            breadcrumbVm.SelectedSegmentText.ShouldContain("IntToken.cs");

            var toolbarVm = new ToolbarPageViewModel(screen);
            toolbarVm.SelectScopeCommand.Execute("Open Files");
            toolbarVm.ActiveScope.ShouldBe("Scope: Open Files");
        }
        finally
        {
            host.Close();
            Dispatcher.UIThread.RunJobs();
        }
    }

    [Fact]
    public void Shared_synchronous_commands_never_disable_sibling_buttons_during_execution()
    {
        AvaloniaTestApp.EnsureInitialized();
        var screen  = new TestScreen();
        var alertVm = new AlertPageViewModel(screen);
        var host    = new Avalonia.Controls.Window
        {
            Width   = 1100,
            Height  = 900,
            Content = new AlertPage { DataContext = alertVm }
        };

        try
        {
            host.Show();
            Dispatcher.UIThread.RunJobs();

            var sharedCommand = alertVm.LightBoard.RecordInlineActionCommand;
            var sharedButtons = host.GetVisualDescendants()
                                    .OfType<DesktopButton>()
                                    .Where(button => ReferenceEquals(button.Command, sharedCommand))
                                    .ToArray();
            sharedButtons.Length.ShouldBe(4);
            sharedButtons.ShouldAllBe(button => button.IsEffectivelyEnabled);

            var canExecuteChangedCount = 0;
            var anyButtonDisabled      = false;
            sharedCommand.CanExecuteChanged += (_, _) => canExecuteChangedCount++;
            foreach (var button in sharedButtons)
            {
                button.PropertyChanged += (_, args) =>
                {
                    if ((args.Property == Control.IsEnabledProperty || args.Property == Control.IsEffectivelyEnabledProperty) &&
                        args.NewValue is false)
                    {
                        anyButtonDisabled = true;
                    }
                };
            }

            ((IInvokeProvider)new ButtonAutomationPeer(sharedButtons[0])).Invoke();
            Dispatcher.UIThread.RunJobs();

            alertVm.ResultText.ShouldContain("Light Confirm Exit · Cancel");
            canExecuteChangedCount.ShouldBe(0);
            anyButtonDisabled.ShouldBeFalse();
            sharedButtons.ShouldAllBe(button => button.IsEffectivelyEnabled);

            // Verify dynamic CanExecute notification and typed parameter guarding on RelayCommand / RelayCommand<T>
            var statusLog = new List<string>();
            var prefsVm   = new PreferencesDialogViewModel("Light", statusLog.Add);
            var applyCanExecuteChanges = 0;
            prefsVm.ApplyCommand.CanExecuteChanged += (_, _) => applyCanExecuteChanges++;

            prefsVm.ApplyCommand.CanExecute().ShouldBeFalse();
            prefsVm.ApplyCommand.Execute();
            statusLog.ShouldBeEmpty();

            prefsVm.EnableSplitDividers = false;
            applyCanExecuteChanges.ShouldBe(1);
            prefsVm.ApplyCommand.CanExecute().ShouldBeTrue();

            prefsVm.ApplyCommand.Execute();
            applyCanExecuteChanges.ShouldBe(2);
            prefsVm.ApplyCommand.CanExecute().ShouldBeFalse();
            statusLog.Count.ShouldBe(1);

            var received = new List<int>();
            ICommand typedCommand = new RelayCommand<int>(received.Add);
            typedCommand.CanExecute(null).ShouldBeFalse();
            typedCommand.CanExecute("invalid").ShouldBeFalse();
            typedCommand.CanExecute(42).ShouldBeTrue();
            typedCommand.Execute(null);
            typedCommand.Execute("invalid");
            typedCommand.Execute(42);
            received.ShouldBe([42]);
        }
        finally
        {
            host.Close();
            Dispatcher.UIThread.RunJobs();
        }
    }

    private sealed class TestScreen : IScreen
    {
        public RoutingState Router { get; } = new();
    }
}
