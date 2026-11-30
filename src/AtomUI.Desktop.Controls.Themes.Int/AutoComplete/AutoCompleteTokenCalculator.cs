using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Shared Int UI values of <see cref="AbstractAutoCompleteToken"/> aligned with Int Input field (3622:84458)
/// and floating dropdown list geometry (24/20 DIP rows, 4 DIP inset, 4 DIP option highlight radius).
/// </summary>
public static class AutoCompleteTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractAutoCompleteToken token)
    {
        var selection = context.Language.GetSelectionRecipe(global);
        var overlay   = context.Language.GetOverlayRecipe(global);

        global.ColorBgElevated     = overlay.Background;
        global.BoxShadowsSecondary = overlay.Shadow;

        token.OptionHeight        = context.Variant.Density == DesignDensity.Compact ? 20.0 : 24.0;
        token.OptionMargin        = new Thickness(0, 1);
        token.OptionBorderRadius  = selection.ItemCornerRadius;
        token.PopupContentPadding = new Thickness(global.UniformlyPaddingXXS);
        token.MinPopupWidth       = 140;
        token.MaxPopupWidth       = 280;
        token.OptionColor         = global.ColorText;
        token.OptionSelectedColor = selection.ActiveForeground;
    }
}
