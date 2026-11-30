using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Shared Int UI values for <see cref="AbstractProgressToken"/> (Figma Progress bar 8075:77809).
/// Uses primary accent fill over a visible neutral track.
/// </summary>
public static class ProgressTokenCalculator
{
    public static void Calculate(
        in TokenEvaluationContext<IntToken> context,
        DesignToken global,
        AbstractProgressToken token)
    {
        token.DefaultColor   = global.ColorPrimary;
        // Figma Progress Bar (7059:86470): Light track #DFE1E5 (Gray12), Dark track #43454A (Gray4)
        token.RemainingColor = context.Variant.IsDark
            ? context.Language.Gray4
            : context.Language.Gray12;
    }
}
