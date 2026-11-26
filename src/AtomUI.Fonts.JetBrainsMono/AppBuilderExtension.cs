using Avalonia;

namespace AtomUI.Fonts.JetBrainsMono;

/// <summary>
/// Avalonia <see cref="AppBuilder"/> extension methods for registering the embedded JetBrains Mono font.
/// </summary>
public static class AppBuilderExtension
{
    /// <summary>
    /// Registers the embedded JetBrains Mono font collection with Avalonia's font manager.
    /// </summary>
    /// <param name="appBuilder">The Avalonia application builder.</param>
    /// <returns>The configured application builder.</returns>
    public static AppBuilder WithJetBrainsMonoFont(this AppBuilder appBuilder)
    {
        ArgumentNullException.ThrowIfNull(appBuilder);
        return appBuilder.ConfigureFonts(JetBrainsMonoFontRegistration.EnsureRegistered);
    }
}
