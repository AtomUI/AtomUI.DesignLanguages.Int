using AtomUI.DesignLanguages.Int;
using AtomUI.Generated.AtomUIDesktopControlsColorPickerThemesInt;
using AtomUI.Theme.Languages;

[assembly: DesignLanguageThemePackage(typeof(IntLanguage))]

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Registers Int UI values for all 4 <c>AtomUI.Desktop.Controls.ColorPicker</c> control tokens
/// (transitively registering <c>AtomUI.Desktop.Controls.Themes.Int</c>).
/// </summary>
public static class IntDesktopColorPickerExtensions
{
    public static DesignLanguageBuilder<IntLanguage> AddDesktopColorPicker(this DesignLanguageBuilder<IntLanguage> language)
    {
        ArgumentNullException.ThrowIfNull(language);
        language.AddDesktopControls();
        GeneratedControlTokenRuleRegistration.Register(language.Theme);
        return language;
    }
}
