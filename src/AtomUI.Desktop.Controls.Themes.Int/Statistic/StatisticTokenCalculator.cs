using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Shared Int UI values for the <see cref="AbstractStatisticToken"/> layer (Grade B harmonized).</summary>
public static class StatisticTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractStatisticToken token)
    {
        StatisticValueTokenCalculator.Calculate(in context, global, token);
        token.TitleFontSize = global.FontSizeSM;
    }
}
