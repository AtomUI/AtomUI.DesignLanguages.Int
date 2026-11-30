using AtomUI.Theme;
using AtomUI.Theme.Configuration;

namespace ThemeIntGallery.Controls;

/// <summary>
/// Shared immutable <see cref="ThemeConfig"/> presets used across gallery theme scopes.
/// </summary>
public static class GalleryThemeConfigs
{
    /// <summary>
    /// JetBrains Int UI Light appearance configuration.
    /// </summary>
    public static ThemeConfig IntLight { get; } = new ThemeConfigBuilder()
        .WithLanguage("Int")
        .WithAppearance(ThemeAppearance.Light)
        .Build();

    /// <summary>
    /// JetBrains Int UI Dark appearance configuration.
    /// </summary>
    public static ThemeConfig IntDark { get; } = new ThemeConfigBuilder()
        .WithLanguage("Int")
        .WithAppearance(ThemeAppearance.Dark)
        .Build();

    /// <summary>
    /// Dark appearance override inheriting the active design language from the ancestor scope,
    /// used for action links hosted inside always-dark surfaces such as Int UI balloon notifications.
    /// </summary>
    public static ThemeConfig DarkSurface { get; } = new ThemeConfigBuilder()
        .WithAppearance(ThemeAppearance.Dark)
        .Build();
}
