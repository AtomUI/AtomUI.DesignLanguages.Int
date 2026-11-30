using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Shared Int UI values for the <see cref="AbstractTimeViewToken"/> layer (Grade B harmonized).</summary>
public static class TimeViewTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractTimeViewToken token)
    {
        token.ItemMargin        = new Thickness(global.UniformlyMarginXXS, 0);
        // Int UI floating picker popups use crisp bordered cards without pointer arrows.
        token.PopupArrowVisible = false;
    }

    public static Thickness CalculateTimeItemPadding(double itemWidth, double itemHeight) =>
        new(Math.Max(0, (itemWidth - itemHeight) / 2), 0, 0, 0);
}
