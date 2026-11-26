using AtomUI;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.Int;
using AtomUI.Localization;
using AtomUI.Toolkits.GalleryBase.Shell;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
using IntGallery.Features.IconCatalog;
using IntGallery.Features.Overview;
using IntGallery.Models;
using IntGallery.Workspace.ViewModels;
using IntGallery.Workspace.Views;
using ReactiveUI;
using DesktopButton = AtomUI.Desktop.Controls.Button;
using NavMenuNode = AtomUI.Desktop.Controls.NavMenuNode;

namespace IntGallery.Tests;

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
            var expectedTopLevel = IntGalleryModule.CreateConfiguration().NavigationNodes.Count;
            host.SidebarNavMenu.Items.Count.ShouldBe(expectedTopLevel);

            var collapseBtn = host.SidebarHeaderAction.ShouldBeOfType<DesktopButton>();
            AutomationProperties.GetName(collapseBtn).ShouldBe("Collapse navigation");
            collapseBtn.RaiseEvent(new RoutedEventArgs(DesktopButton.ClickEvent));
            host.SidebarNavMenu.IsInlineCollapsed.ShouldBeTrue();
            AutomationProperties.GetName(collapseBtn).ShouldBe("Expand navigation");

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
            languageManager.ChangeLanguage(LanguageTags.EnUS);
            window.Close();
            Dispatcher.UIThread.RunJobs();
        }
    }

    [Fact]
    public async Task Overview_uses_webp_banner_dynamic_package_commands_and_anti_race_copy()
    {
        AvaloniaTestApp.EnsureInitialized();
        AssetLoader.Exists(new Uri("avares://IntGallery/Assets/atomui-int-banner.webp")).ShouldBeTrue();
        AssetLoader.Exists(new Uri("avares://IntGallery/Assets/atomui-int-banner.png")).ShouldBeFalse();

        var vm = new OverviewViewModel(new TestScreen());
        vm.DotNetCliInstallCommand.ShouldContain("AtomUI.Icons.Int");
        vm.DotNetCliInstallCommand.ShouldContain("AtomUI.Fonts.JetBrainsMono");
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
        using var repo = new IconInfoRepository();
        foreach (var category in repo.Categories)
        {
            foreach (var theme in new[] { IconThemeType.Outlined, IconThemeType.Filled })
            {
                repo.Category = category;
                repo.IconTheme = theme;
                repo.Filter = null;
                repo.RefreshIconInfos();
                repo.HasMatches.ShouldBeTrue($"{category}/{theme}");
                foreach (var info in repo.ActivatedIconInfos!)
                {
                    var icon = info.Icon.ShouldBeAssignableTo<IntIcon>()!;
                    icon.HasGeneratedGeometryMetadata.ShouldBeTrue(info.Name);
                    icon.GeneratedViewBox.Width.ShouldBeGreaterThan(0);
                    icon.GeneratedViewBox.Height.ShouldBeGreaterThan(0);
                }
            }
        }

        repo.Category = "General";
        repo.IconTheme = IconThemeType.Outlined;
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
            var r1 = page.RequestCopyAsync("GeneralSearchOutlined");
            var r2 = page.RequestCopyAsync("GeneralSettingsOutlined");
            writes["GeneralSettingsOutlined"].SetResult();
            (await r2).ShouldBeTrue();
            writes["GeneralSearchOutlined"].SetResult();
            (await r1).ShouldBeFalse();
            feedback.Count.ShouldBe(1);
            feedback[0].ShouldContain("GeneralSettingsOutlined");
        }
        finally
        {
            host.Close();
            Dispatcher.UIThread.RunJobs();
        }
    }

    [Fact]
    public void All_basics_and_showcase_routes_mount_cleanly_in_light_and_dark_themes()
    {
        AvaloniaTestApp.EnsureInitialized();
        var configuration = IntGalleryModule.CreateConfiguration();
        var window = new WorkspaceWindow { Width = 1280, Height = 820 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();

            var routeKeys = configuration.NavigationNodes
                .SelectMany(n => n.IsRoute ? [n.Key.Value] : n.Children.Select(c => c.Key.Value))
                .ToArray();

            foreach (var isDark in new[] { false, true })
            {
                window.ViewModel!.ToggleDarkModeCommand.Execute(isDark).Subscribe();
                Dispatcher.UIThread.RunJobs();

                foreach (var routeKey in routeKeys)
                {
                    window.ViewModel.CaseNavigation.CanNavigateTo(routeKey).ShouldBeTrue(routeKey);
                    window.ViewModel.CaseNavigation.NavigateToCommand.Execute(routeKey).Subscribe();
                    Dispatcher.UIThread.RunJobs();
                    window.UpdateLayout();
                }
            }
        }
        finally
        {
            window.ViewModel!.ToggleDarkModeCommand.Execute(false).Subscribe();
            Dispatcher.UIThread.RunJobs();
            window.Close();
            Dispatcher.UIThread.RunJobs();
        }
    }

    private sealed class TestScreen : IScreen
    {
        public RoutingState Router { get; } = new();
    }
}
