using Avalonia.Media;

namespace AtomUI.Fonts.JetBrainsMono;

/// <summary>
/// AtomUI builder extension methods for registering the embedded JetBrains Mono font.
/// </summary>
public static class JetBrainsMonoThemeManagerBuilderExtensions
{
    /// <summary>
    /// Registers the embedded JetBrains Mono font collection with the active Avalonia font manager.
    /// </summary>
    /// <param name="builder">The AtomUI application builder.</param>
    /// <returns>The configured AtomUI builder.</returns>
    public static IAtomUIBuilder UseJetBrainsMonoFont(this IAtomUIBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        JetBrainsMonoFontRegistration.EnsureRegistered(FontManager.Current);
        return builder;
    }
}
