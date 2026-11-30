using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.DesignLanguages.Int;
using AtomUI.Desktop.Controls.Themes.Int;
using AtomUI.Theme;
using ThemeIntGallery.Workspace.Views;
using Window = Avalonia.Controls.Window;

namespace ThemeIntGallery.Desktop;

public partial class GalleryApplication : BaseGalleryApplication
{
    internal static GalleryLaunchOptions LaunchOptions { get; set; } = GalleryLaunchOptions.Default;

    public GalleryApplication()
    {
        Name = "AtomUI Int Gallery";
    }

    public static void Configure(IAtomUIBuilder builder)
    {
        BaseGalleryApplication.ConfigureCore(builder, LaunchOptions);
        builder.UseInt(static intLang => intLang
            .AddDesktopControls()
            .AddDesktopColorPicker()
            .AddDesktopDataGrid());
        builder.UseAntDesign(static ant => ant.WithDefaultTheme(AntDesignThemes.DaybreakBlue));
        builder.WithInitialDesignLanguage<IntLanguage>();
        builder.UseMainWindow(_ => Task.FromResult<Window>(new WorkspaceWindow(LaunchOptions)));
    }
}
