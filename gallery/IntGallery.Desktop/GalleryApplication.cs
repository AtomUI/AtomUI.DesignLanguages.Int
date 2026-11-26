using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme;
using IntGallery.Workspace.Views;
using Window = Avalonia.Controls.Window;

namespace IntGallery.Desktop;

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
        builder.UseAntDesign(static ant => ant.WithDefaultTheme(AntDesignThemes.DaybreakBlue));
        builder.WithInitialDesignLanguage<AntDesignLanguage>();
        builder.UseMainWindow(_ => Task.FromResult<Window>(new WorkspaceWindow(LaunchOptions)));
    }
}
