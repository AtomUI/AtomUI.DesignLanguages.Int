using AtomUI.Controls;
using AtomUI.Icons.AntDesign;
using AtomUI.Toolkits.GalleryBase.Localization;
using Avalonia.Controls;
using IntGallery.Features.Community;
using IntGallery.Features.IconCatalog;
using IntGallery.Features.Overview;
using IntGallery.Models;
using IntGallery.Workspace.ViewModels;

namespace IntGallery.Tests;

public class IntGalleryModuleTests
{
    [Fact]
    public void Branding_and_navigation_expose_complete_basics_components_and_10_icon_categories()
    {
        AvaloniaTestApp.EnsureInitialized();
        var repository = new IconInfoRepository();
        var configuration = IntGalleryModule.CreateConfiguration();

        configuration.Branding.AppName.ShouldBe("AtomUI Int Gallery");
        configuration.Branding.VersionText.ShouldBe(GalleryVersionInfo.DisplayVersion);
        configuration.DefaultRoute.Value.ShouldBe(OverviewViewModel.ID);

        configuration.NavigationNodes.Select(n => n.Key.Value).ShouldBe(
        [
            OverviewViewModel.ID,
            IntGalleryModule.DesignBasicsGroupKey,
            IntGalleryModule.ComponentsGroupKey,
            IntGalleryModule.IconsGroupKey,
            CommunityViewModel.ID
        ]);

        configuration.NavigationNodes[1].Children.Count.ShouldBe(3);
        configuration.NavigationNodes[2].Children.Count.ShouldBe(12);
        configuration.NavigationNodes[3].Children.Count.ShouldBe(10);
        repository.Categories.Count.ShouldBe(10);

        configuration.DefaultOpenKeys.Select(k => k.Value).ShouldBe(
        [
            IntGalleryModule.DesignBasicsGroupKey,
            IntGalleryModule.ComponentsGroupKey
        ]);

        using var workspace = new WorkspaceWindowViewModel();
        foreach (var category in repository.Categories)
        {
            var routeKey = IntGalleryModule.IconRouteKey(category);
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
        var iconNodes = IntGalleryModule.CreateConfiguration().NavigationNodes[3].Children;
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
