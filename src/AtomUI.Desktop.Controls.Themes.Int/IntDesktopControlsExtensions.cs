using AtomUI.Controls.Themes.Int;
using AtomUI.DesignLanguages.Int;
using AtomUI.Generated.AtomUIDesktopControlsThemesInt;
using AtomUI.Theme.Languages;

[assembly: DesignLanguageThemePackage(typeof(IntLanguage))]

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Registers Int UI values for all 112 <c>AtomUI.Desktop.Controls</c> control tokens
/// (transitively registering <c>AtomUI.Controls.Themes.Int</c>).
/// </summary>
public static class IntDesktopControlsExtensions
{
    public static DesignLanguageBuilder<IntLanguage> AddDesktopControls(this DesignLanguageBuilder<IntLanguage> language)
    {
        ArgumentNullException.ThrowIfNull(language);
        language.AddCommonControls();
        GeneratedControlTokenRuleRegistration.Register(language.Theme);
        return language;
    }
}
