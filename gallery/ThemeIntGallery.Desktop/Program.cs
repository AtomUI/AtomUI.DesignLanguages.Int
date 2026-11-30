using AtomUI;
using AtomUI.Fonts.Inter;
using AtomUI.Fonts.JetBrainsMono;
using Avalonia;
using ReactiveUI.Avalonia;

namespace ThemeIntGallery.Desktop;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        try
        {
            BuildAvaloniaApp(args)
                .StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex)
        {
            LogException(ex);
            throw;
        }
    }

    public static AppBuilder BuildAvaloniaApp(string[]? args = null)
    {
        var launchOptions = GalleryLaunchOptions.Parse(args);
        GalleryApplication.LaunchOptions = launchOptions;

        var builder = AppBuilder.Configure<GalleryApplication>()
                                .UseReactiveUI(build =>
                                    build.ConfigureViewLocator(ThemeIntGalleryModule.RegisterViews))
                                .UseAtomUIPlatformDetect(launchOptions.WindowingPlatform)
                                .WithAtomUIDefaultOptions()
                                .WithAtomUIInterFont()
                                .WithJetBrainsMonoFont()
                                .UseAtomUI(GalleryApplication.Configure);
#if DEBUG
        builder = builder.WithDeveloperTools();
#endif
        return builder.LogToTrace();
    }

    private static void LogException(Exception ex)
    {
        var homeDirectory = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var logDirectory = Path.Combine(homeDirectory, "ThemeIntGallery", "AppCrashLogs");
        Directory.CreateDirectory(logDirectory);

        var logFileName = $"CrashLog_{DateTime.Now:yyyyMMdd_HHmmss}.log";
        var logFilePath = Path.Combine(logDirectory, logFileName);
        File.WriteAllText(
            logFilePath,
            $"CrashTime: {DateTime.Now}\r\n" +
            $"Exception Type: {ex.GetType().Name}\r\n" +
            $"Exception Message: {ex.Message}\r\n" +
            $"Stack Info:\r\n{ex.StackTrace}");
    }
}
