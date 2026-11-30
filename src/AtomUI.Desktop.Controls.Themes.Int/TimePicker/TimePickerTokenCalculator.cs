using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Shared Int UI values for the <see cref="AbstractTimePickerToken"/> layer (Grade B harmonized).</summary>
public static class TimePickerTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractTimePickerToken token)
    {
        var overlay = context.Language.GetOverlayRecipe(global);
        global.ColorBgElevated     = overlay.Background;
        global.BoxShadowsSecondary = overlay.Shadow;

        TimeViewTokenCalculator.Calculate(in context, global, token);
        token.ButtonsMargin       = new Thickness(0, global.UniformlyMarginXS, 0, 0);
        token.CenterItemContent   = true;
        token.ItemBackgroundInset = new Thickness(global.LineWidth * 2, global.LineWidth);
    }
}
