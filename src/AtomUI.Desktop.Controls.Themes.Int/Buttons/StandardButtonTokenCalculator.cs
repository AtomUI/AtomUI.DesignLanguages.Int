using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Shared Int UI values of <see cref="AbstractStandardButtonToken"/>.</summary>
public static class StandardButtonTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractStandardButtonToken token)
    {
        ButtonGeometryTokenCalculator.Calculate(in context, global, token);
        token.FontWeight                 = FontWeight.Normal;
        token.DefaultBorderColorDisabled = global.ColorBorderSecondary;
    }
}
