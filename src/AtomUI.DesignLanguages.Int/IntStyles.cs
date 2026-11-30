using AtomUI.Theme.Languages;

namespace AtomUI.DesignLanguages.Int;

/// <summary>
/// Styles declared by the JetBrains Int UI design language.
/// </summary>
public static class IntStyles
{
    /// <summary>
    /// Standard JetBrains Int UI (New UI) desktop style.
    /// </summary>
    public static DesignStyle Default { get; } = new("Default");

    /// <summary>
    /// All styles supported by <see cref="IntLanguage"/>.
    /// </summary>
    public static IReadOnlyList<DesignStyle> All { get; } = [Default];
}
