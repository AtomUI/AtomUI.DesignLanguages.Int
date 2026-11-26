using Avalonia.Media;

namespace AtomUI.Fonts.Inter;

/// <summary>
/// AtomUI builder extension methods for registering the embedded Inter font.
/// </summary>
public static class InterThemeManagerBuilderExtensions
{
    /// <summary>
    /// Registers the embedded Inter font collection with the active Avalonia font manager.
    /// </summary>
    /// <param name="builder">The AtomUI application builder.</param>
    /// <returns>The configured AtomUI builder.</returns>
    public static IAtomUIBuilder UseAtomUIInterFont(this IAtomUIBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        InterFontRegistration.EnsureRegistered(FontManager.Current);
        return builder;
    }
}
