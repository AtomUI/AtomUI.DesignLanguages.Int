using AtomUI.DesignLanguages.Int;
using AtomUI.Generated.AtomUIDesktopControlsDataGridThemesInt;
using AtomUI.Theme.Languages;

[assembly: DesignLanguageThemePackage(typeof(IntLanguage))]

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Registers Int UI values for <c>AtomUI.Desktop.Controls.DataGrid</c> (<see cref="DataGridToken"/>),
/// transitively registering <c>AtomUI.Desktop.Controls.Themes.Int</c>.
/// </summary>
public static class IntDesktopDataGridExtensions
{
    public static DesignLanguageBuilder<IntLanguage> AddDesktopDataGrid(this DesignLanguageBuilder<IntLanguage> language)
    {
        ArgumentNullException.ThrowIfNull(language);
        language.AddDesktopControls();
        GeneratedControlTokenRuleRegistration.Register(language.Theme);
        return language;
    }
}
