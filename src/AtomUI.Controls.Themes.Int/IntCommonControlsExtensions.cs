using AtomUI.DesignLanguages.Int;
using AtomUI.Generated.AtomUIControlsThemesInt;
using AtomUI.Theme.Languages;

[assembly: DesignLanguageThemePackage(typeof(IntLanguage))]

namespace AtomUI.Controls.Themes.Int;

/// <summary>
/// Registration extensions for Int values of shared <c>AtomUI.Controls</c>.
/// </summary>
public static class IntCommonControlsExtensions
{
    /// <summary>
    /// Registers the Int UI values for shared AtomUI controls (<c>AtomUI.Controls</c>).
    /// Called transitively by <c>AddDesktopControls()</c>.
    /// </summary>
    public static DesignLanguageBuilder<IntLanguage> AddCommonControls(
        this DesignLanguageBuilder<IntLanguage> language)
    {
        ArgumentNullException.ThrowIfNull(language);
        GeneratedControlTokenRuleRegistration.Register(language.Theme);
        return language;
    }
}
