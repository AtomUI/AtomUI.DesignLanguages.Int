using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI Grade B harmonized values for the shared <see cref="AbstractColorPickerToken"/> trigger layer.
/// </summary>
public static class ColorPickerTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractColorPickerToken token)
    {
        token.ColorBlockDisabledOpacity = 0.4;
        token.ColorBlockInnerShadows    = new BoxShadows(new BoxShadow
        {
            IsInset = true,
            Spread  = global.LineWidth,
            Color   = global.ColorBorder
        });
        token.TransparentBgSize = global.SizeXS;
        token.TriggerPadding    = new Thickness(global.UniformlyPaddingXXS - global.LineWidth);
        token.TriggerTextMargin = new Thickness(
            global.UniformlyMarginXS,
            0,
            Math.Max(0, global.UniformlyMarginXS - global.UniformlyPaddingXXS + global.LineWidth),
            0);
    }
}
