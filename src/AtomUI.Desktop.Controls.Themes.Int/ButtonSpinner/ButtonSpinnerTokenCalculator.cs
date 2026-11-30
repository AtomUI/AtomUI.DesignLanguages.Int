using AtomUI.DesignLanguages.Int;
using AtomUI.Media;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Shared Int UI values of <see cref="AbstractButtonSpinnerToken"/> for <see cref="ButtonSpinnerToken"/>
/// and <see cref="NumericUpDownToken"/>.
/// </summary>
public static class ButtonSpinnerTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractButtonSpinnerToken token)
    {
        var language = context.Language;

        token.HandleWidth        = context.Variant.Density == DesignDensity.Compact ? 18 : 20;
        token.HandleIconSize     = Math.Max(8, global.FontSize * 0.65);
        token.HandleBg           = global.ColorBgContainer;
        token.FilledHandleBg     = CalculateFilledHandleBackground(token, global, token.HandleBg);
        token.HandleHoverBg      = language.ToolbarHoverBg;
        token.HandleActiveBg     = language.ToolbarPressedBg;
        token.HandleIconColor    = global.ColorIcon;
        token.HandleHoverColor   = global.ColorText;
        token.HandlePressedColor = global.ColorPrimary;
        token.HandleBorderColor  = global.ColorBorder;
    }

    public static Color CalculateFilledHandleBackground(
        AbstractButtonSpinnerToken token,
        DesignToken global,
        Color handleBg) =>
        ColorUtils.OnBackground(global.ColorFillSecondary, handleBg);
}
