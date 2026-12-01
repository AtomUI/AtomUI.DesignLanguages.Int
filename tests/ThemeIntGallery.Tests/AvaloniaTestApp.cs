using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.DesignLanguages.Int;
using AtomUI.Desktop.Controls.Themes.Int;
using AtomUI.Fonts.Inter;
using AtomUI.Fonts.JetBrainsMono;
using Avalonia;
using Avalonia.Headless;
using ReactiveUI.Avalonia;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace ThemeIntGallery.Tests;

internal static class AvaloniaTestApp
{
    private static int _initialized;

    public static void EnsureInitialized()
    {
        if (Interlocked.CompareExchange(ref _initialized, 1, 0) != 0)
        {
            return;
        }

        try
        {
            BuildAvaloniaApp().SetupWithoutStarting();
        }
        catch
        {
            Volatile.Write(ref _initialized, 0);
            throw;
        }
    }

    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<TestApplication>()
                         .UseSkia()
                         .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                         .UseReactiveUI(build =>
                             build.ConfigureViewLocator(ThemeIntGalleryModule.RegisterViews))
                         .WithAtomUIInterFont()
                         .WithJetBrainsMonoFont()
                         .UseAtomUI(builder =>
                         {
                             BaseGalleryApplication.ConfigureCore(builder);
                             builder.UseInt(static intLang => intLang
                                 .AddDesktopControls()
                                 .AddDesktopColorPicker()
                                 .AddDesktopDataGrid());
                             // Provide the upstream baseline for popup size and feedback motion comparisons.
                             builder.UseAntDesign(static ant => ant.WithDefaultTheme(AntDesignThemes.DaybreakBlue));
                             builder.WithInitialDesignLanguage<IntLanguage>();
                         });
    }
}

internal sealed partial class TestApplication : Application;
