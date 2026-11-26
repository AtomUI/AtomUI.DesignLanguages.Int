using System.Globalization;
using AtomUI;
using AtomUI.Desktop.Controls;
using AtomUI.Fonts.Inter;
using AtomUI.Fonts.JetBrainsMono;
using AtomUI.Localization;
using AtomUI.Theme;
using AtomUI.Toolkits.GalleryBase;
using Avalonia;
using IntGallery.Localization;

namespace IntGallery;

public abstract partial class BaseGalleryApplication : Application
{
    protected internal static void ConfigureCore(IAtomUIBuilder builder, GalleryLaunchOptions? launchOptions = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        var options = launchOptions ?? GalleryLaunchOptions.Default;

        builder.WithApplicationId("IntGallery");
        builder.UseUserThemeDirectory();
        builder.UseLanguages(
            options.InitialLocale ?? GalleryLanguageDefaults.Resolve(CultureInfo.CurrentUICulture),
            [LanguageTags.EnUS, LanguageTags.ZhCN]);
        builder.UseAtomUIInterFont();
        builder.UseJetBrainsMonoFont();
        builder.UseDesktopControls();
        builder.UseDesktopColorPicker();
        builder.UseDesktopDataGrid();
        builder.UseGalleryBase(IntGalleryModule.Configure);
        builder.UseGalleryControls();
    }
}
