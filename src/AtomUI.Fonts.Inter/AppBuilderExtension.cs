using Avalonia;

namespace AtomUI.Fonts.Inter;

/// <summary>
/// Avalonia <see cref="AppBuilder"/> extension methods for registering the embedded Inter font.
/// </summary>
public static class AppBuilderExtension
{
    /// <summary>
    /// Registers the embedded Inter font collection with Avalonia's font manager.
    /// </summary>
    /// <param name="appBuilder">The Avalonia application builder.</param>
    /// <returns>The configured application builder.</returns>
    public static AppBuilder WithAtomUIInterFont(this AppBuilder appBuilder)
    {
        ArgumentNullException.ThrowIfNull(appBuilder);
        return appBuilder.ConfigureFonts(InterFontRegistration.EnsureRegistered);
    }
}
