using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI Grade B harmonized values for the shared <see cref="AbstractColorPickerViewToken"/> popup panel.
/// </summary>
public static class ColorPickerViewTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractColorPickerViewToken token)
    {
        var overlay = context.Language.GetOverlayRecipe(global);
        global.BorderRadiusLG = overlay.CornerRadius;
        global.BoxShadows     = overlay.Shadow;

        token.EditorFontSize                    = global.FontSizeSM;
        token.ColorPickerWidth                  = 236;
        token.ColorPickerHandlerSizeLG          = 30;
        token.ColorPickerHandlerSize            = 16;
        token.ColorPickerAlphaInputWidth        = 30 + 2 * (global.LineWidth + global.InputPaddingSM.Left + 1);
        token.ColorPickerInputNumberHandleWidth = 16;
        token.ColorPickerPresetPanelWidth       = 220;
        token.ColorPickerInsetShadow            = new BoxShadows(new BoxShadow
        {
            IsInset = true,
            Blur    = 1,
            Color   = global.ColorBorder
        });
        token.ColorBlockInnerShadows = new BoxShadows(new BoxShadow
        {
            IsInset = true,
            Spread  = global.LineWidth,
            Color   = global.ColorBorder
        });
        token.ColorSpectrumHeight                 = global.ControlHeightLG * 4;
        token.ColorPickerHandlerLightColor        = context.Language.Gray14;
        token.ColorPickerHandlerDarkColor         = context.Language.Gray1;
        token.SliderContainerMargin               = new Thickness(0, 0, global.UniformlyMarginSM, 0);
        token.TransparentBgSize                   = global.SizeXS;
        token.ColorPickerPresetColorGroupPadding  = new Thickness(0, global.UniformlyPaddingXXS);
    }

    public static void CalculateSliderSizes(
        AbstractColorPickerViewToken token,
        DesignToken global,
        double handlerSize,
        double presetSize,
        double trackSize)
    {
        token.ColorPickerSliderSize = handlerSize;
        CalculateDependentSizes(token, global, handlerSize, presetSize, trackSize);
    }

    public static void CalculateDependentSizes(
        AbstractColorPickerViewToken token,
        DesignToken global,
        double handlerSize,
        double presetSize,
        double trackSize)
    {
        token.CheckedMarkSize            = presetSize * 0.6;
        token.ColorPickerSliderThumbSize = handlerSize + global.LineWidth * 2;
        token.ColorPickerPreviewSize     = trackSize * 2 + global.UniformlyMarginSM;
    }
}
