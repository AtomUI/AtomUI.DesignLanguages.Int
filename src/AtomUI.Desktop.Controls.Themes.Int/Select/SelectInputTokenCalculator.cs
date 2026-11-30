using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Shared Int UI values of <see cref="AbstractSelectInputToken"/> for <see cref="SelectToken"/>,
/// <see cref="CascaderToken"/>, and <see cref="TreeSelectToken"/>.
/// Keeps tag chip heights and single/multi-mode paddings aligned with Int 28/24 DIP field heights.
/// </summary>
public static class SelectInputTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractSelectInputToken token)
    {
        var dblPaddingXXS = global.UniformlyPaddingXXS * 2.0;
        var dblLineWidth  = global.LineWidth * 2.0;

        var multipleItemHeight   = Math.Max(16, Math.Min(global.ControlHeight - dblPaddingXXS, global.ControlHeight - dblLineWidth));
        var multipleItemHeightSM = Math.Max(14, Math.Min(global.ControlHeightSM - dblPaddingXXS, global.ControlHeightSM - dblLineWidth));
        var multipleItemHeightLG = Math.Max(20, Math.Min(global.ControlHeightLG - dblPaddingXXS, global.ControlHeightLG - dblLineWidth));

        token.OptionFontSize             = global.FontSize;
        token.InputFontSizeSM            = global.FontSizeSM;
        token.MultipleItemBg             = global.ColorFillSecondary;
        token.MultipleItemHeight         = multipleItemHeight;
        token.MultipleItemHeightSM       = multipleItemHeightSM;
        token.MultipleItemHeightLG       = multipleItemHeightLG;
        token.MultipleSelectorBgDisabled = global.ColorBgContainerDisabled;
        token.MultipleItemColorDisabled  = global.ColorTextDisabled;

        var lineWidth = global.LineWidth;

        var multiPaddingVertical   = Math.Max(0, Math.Round((global.ControlHeight - global.FontHeight) / 2.0 * 10) / 10 - lineWidth);
        var multiPaddingVerticalSM = Math.Max(0, Math.Round((global.ControlHeightSM - global.FontHeight) / 2.0 * 10) / 10 - lineWidth);
        var multiPaddingVerticalLG = Math.Max(0, Math.Ceiling((global.ControlHeightLG - global.FontHeightLG) / 2.0 * 10) / 10 - lineWidth);

        var multiPaddingRight   = Math.Max(0, global.ControlPaddingHorizontal - lineWidth);
        var multiPaddingRightSM = Math.Max(0, global.ControlPaddingHorizontalSM - lineWidth);
        var multiPaddingRightLG = Math.Max(0, global.ControlPaddingHorizontal - lineWidth);

        token.MultiModePadding        = new Thickness(multiPaddingVertical, multiPaddingVertical, multiPaddingRight, multiPaddingVertical);
        token.MultiModePrefixIndent   = new Thickness(Math.Max(0, multiPaddingRight - multiPaddingVertical), 0, 0, 0);
        token.MultiModePaddingSM      = new Thickness(multiPaddingVerticalSM, multiPaddingVerticalSM, multiPaddingRightSM, multiPaddingVerticalSM);
        token.MultiModePrefixIndentSM = new Thickness(Math.Max(0, multiPaddingRightSM - multiPaddingVerticalSM), 0, 0, 0);
        token.MultiModePaddingLG      = new Thickness(multiPaddingVerticalLG, multiPaddingVerticalLG, multiPaddingRightLG, multiPaddingVerticalLG);
        token.MultiModePrefixIndentLG = new Thickness(Math.Max(0, multiPaddingRightLG - multiPaddingVerticalLG), 0, 0, 0);

        token.SingleModePadding   = new Thickness(multiPaddingRight, multiPaddingVertical);
        token.SingleModePaddingSM = new Thickness(multiPaddingRightSM, multiPaddingVerticalSM);
        token.SingleModePaddingLG = new Thickness(multiPaddingRightLG, multiPaddingVerticalLG);
    }
}
