using AtomUI.Controls;
using AtomUI.Icons.AntDesign;
using AtomUI.Toolkits.GalleryBase.Localization;
using Avalonia.Controls;
using ThemeIntGallery.Features.Community;
using ThemeIntGallery.Features.IconCatalog;
using ThemeIntGallery.Features.Overview;
using ThemeIntGallery.Models;
using ThemeIntGallery.Workspace.ViewModels;

namespace ThemeIntGallery.Tests;

public class ThemeIntGalleryModuleTests
{
    [Fact]
    public void Branding_and_navigation_expose_complete_basics_components_and_10_icon_categories()
    {
        AvaloniaTestApp.EnsureInitialized();
        var repository = new IconInfoRepository();
        var configuration = ThemeIntGalleryModule.CreateConfiguration();

        configuration.Branding.AppName.ShouldBe("AtomUI Int Gallery");
        configuration.Branding.Logo.ShouldBe("avares://ThemeIntGallery/Assets/atomui-int.svg");
        configuration.Branding.VersionText.ShouldBe(GalleryVersionInfo.DisplayVersion);
        configuration.DefaultRoute.Value.ShouldBe(OverviewViewModel.ID);

        configuration.NavigationNodes.Select(n => n.Key.Value).ShouldBe(
        [
            OverviewViewModel.ID,
            CommunityViewModel.ID,
            ThemeIntGalleryModule.DesignBasicsGroupKey,
            ThemeIntGalleryModule.IconsGroupKey,
            ThemeIntGalleryModule.ComponentsGroupKey
        ]);

        configuration.NavigationNodes[2].Children.Count.ShouldBe(4);
        configuration.NavigationNodes[3].Children.Count.ShouldBe(10);
        configuration.NavigationNodes[4].Children.Count.ShouldBe(6);
        configuration.NavigationNodes[4].Children.Select(c => c.Key.Value).ShouldBe(
        [
            ThemeIntGalleryModule.GeneralSubGroupKey,
            ThemeIntGalleryModule.LayoutSubGroupKey,
            ThemeIntGalleryModule.NavigationSubGroupKey,
            ThemeIntGalleryModule.DataEntrySubGroupKey,
            ThemeIntGalleryModule.DataDisplaySubGroupKey,
            ThemeIntGalleryModule.FeedbackSubGroupKey
        ]);
        configuration.NavigationNodes[4].Children.Sum(c => c.Children.Count).ShouldBe(36);
        repository.Categories.Count.ShouldBe(10);

        // Verify zero navigation menu labels use compound "&" titles
        static IEnumerable<string> CollectHeaders(IEnumerable<AtomUI.Toolkits.GalleryBase.Navigation.GalleryNavigationNode> nodes)
        {
            foreach (var node in nodes)
            {
                yield return node.Header is IGalleryLocalizedText localized
                    ? localized.Resolve().ToString() ?? string.Empty
                    : node.Header?.ToString() ?? string.Empty;
                foreach (var child in CollectHeaders(node.Children))
                {
                    yield return child;
                }
            }
        }
        CollectHeaders(configuration.NavigationNodes).ShouldAllBe(h => !h.Contains('&'));

        // Verify every distinct ViewType registers a distinct ViewModelType so DefaultViewLocator never collides
        var distinctViewBindings = configuration.Routes.Routes
            .Select(r => (r.ViewModelType, r.ViewType))
            .Distinct()
            .ToArray();
        distinctViewBindings.Select(b => b.ViewModelType).Distinct().Count()
            .ShouldBe(distinctViewBindings.Length, "Multiple distinct ViewTypes share the same ViewModelType and would overwrite each other in DefaultViewLocator.");

        configuration.DefaultOpenKeys.Select(k => k.Value).ShouldBe(
        [
            ThemeIntGalleryModule.DesignBasicsGroupKey,
            ThemeIntGalleryModule.ComponentsGroupKey
        ]);

        using var workspace = new WorkspaceWindowViewModel();
        foreach (var category in repository.Categories)
        {
            var routeKey = ThemeIntGalleryModule.IconRouteKey(category);
            var route = configuration.Routes.GetRequiredRoute(routeKey);
            route.ViewModelType.ShouldBe(typeof(IconCatalogPageViewModel));
            route.ViewType.ShouldBe(typeof(IconCatalogPage));
            using var vm = route.CreateViewModel(workspace).ShouldBeOfType<IconCatalogPageViewModel>();
            vm.Category.ShouldBe(category);
        }
    }

    [Fact]
    public void Icon_category_nodes_supply_distinct_icons_and_localized_headers()
    {
        AvaloniaTestApp.EnsureInitialized();
        var iconNodes = ThemeIntGalleryModule.CreateConfiguration().NavigationNodes[3].Children;
        var seenTypes = new HashSet<Type>();

        foreach (var node in iconNodes)
        {
            var factory = node.Icon.ShouldBeOfType<Func<PathIcon>>(node.Key.Value);
            var first = factory().ShouldBeAssignableTo<AntDesignIcon>();
            factory().ShouldNotBeSameAs(first);
            seenTypes.Add(first.GetType()).ShouldBeTrue(node.Key.Value);
            node.Header.ShouldBeAssignableTo<IGalleryLocalizedText>();
        }
    }

    [Fact]
    public void Launch_options_parser_handles_verification_arguments()
    {
        var options = GalleryLaunchOptions.Parse(
        [
            "--route=ButtonsAndActions",
            "--lang", "int",
            "--theme=dark",
            "--density=compact",
            "--locale=zh-CN",
            "--window-size=1280x820"
        ]);

        options.InitialRoute.ShouldBe("ButtonsAndActions");
        options.InitialDesignLanguage.ShouldBe("int");
        options.InitialAppearance.ShouldBe(AtomUI.Theme.ThemeAppearance.Dark);
        options.InitialCompact.ShouldBe(true);
        options.InitialLocale.ShouldBe(AtomUI.Localization.LanguageTags.ZhCN);
        options.InitialWindowSize.ShouldBe((1280d, 820d));
    }
}
