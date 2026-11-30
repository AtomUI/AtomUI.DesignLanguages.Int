using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Shared Int UI values for the <see cref="AbstractDatePickerToken"/> layer (Grade B harmonized).</summary>
public static class DatePickerTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractDatePickerToken token)
    {
        var overlay = context.Language.GetOverlayRecipe(global);
        global.ColorBgElevated     = overlay.Background;
        global.BoxShadowsSecondary = overlay.Shadow;

        TimeViewTokenCalculator.Calculate(in context, global, token);
        token.HeaderMargin        = default;
        token.PanelContentPadding = global.PaddingSM;
        token.ButtonsPanelMargin  = new Thickness(0, global.UniformlyMarginXS, 0, 0);
    }
}
