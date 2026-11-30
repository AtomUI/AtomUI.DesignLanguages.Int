using AtomUI.Media;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Int UI values for <see cref="RadioButtonToken"/> (Figma Radio 3894:82006).
/// 16x16 circular indicator with solid primary checked fill and centered 6 DIP contrast dot.
/// </summary>
[ControlTokenRule]
internal sealed class RadioButtonTokenRule : IControlTokenRule<IntToken, RadioButtonToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<RadioButtonToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        var lineWidth  = global.LineWidth;
        var dotPadding = 4.0;
        var radioSize  = global.ControlInteractiveSize;
        var dotSize    = Math.Max(4.0, radioSize - (dotPadding + lineWidth) * 2.0);

        token.DotPadding                = dotPadding;
        token.RadioSize                 = radioSize;
        token.DotSize                   = dotSize;
        token.DotColorDisabled          = global.ColorTextDisabled;
        token.RadioColor                = global.ColorTextLightSolid;
        token.IndicatorHoverBorderColor = global.ColorPrimaryHover;
        token.TextMargin                = new Thickness(global.UniformlyMarginXS, 0, global.UniformlyMarginXS, 0);

        var fill = global.ColorPrimary;
        var checkedFill = target.FromOwn(nameof(token.RadioBgColor), token.RadioBgColor).OrDefault(fill);
        token.RadioColor = ColorContrast.OnSolid(token.RadioColor, checkedFill.Color, ColorContrast.Indicator);
        var indicator = new SurfaceStateInputs(target.FromOwn(nameof(token.RadioColor), token.RadioColor), checkedFill);
        target.SetCheckedIndicator(indicator, ColorContrast.FitIndicatorSurface);
    }
}
