using AtomUI.Media;
using AtomUI.Theme.Derivation;
using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Int UI values for <see cref="CheckBoxToken"/> (Figma Checkbox 3590:81582 / _Checkbox 7936:67406).
/// 16x16 indicator with crisp 3 DIP corners, #A8ADBD/#5A5D63 resting border, and #F7F8FA/#393B40 disabled fill.
/// </summary>
[ControlTokenRule]
internal sealed class CheckBoxTokenRule : IControlTokenRule<IntToken, CheckBoxToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<CheckBoxToken> target)
    {
        var token    = target.Own;
        var global   = target.Global;
        var language = context.Language;
        var isDark   = context.Variant.IsDark;

        global.BorderRadiusSM           = new CornerRadius(3);
        global.ColorWhite               = global.ColorTextLightSolid;
        global.ColorBorder              = isDark ? language.Gray6 : Color.Parse("#A8ADBD"); // Figma _Checkbox 7936:67406
        global.ColorBgContainerDisabled = isDark ? language.Gray3 : language.Gray13;        // Light #F7F8FA, Dark #393B40

        token.CheckIndicatorSize        = global.ControlInteractiveSize;
        token.CheckedMarkSize           = token.CheckIndicatorSize * 0.6;
        token.IndicatorTristateMarkSize   = token.CheckIndicatorSize * 0.5;
        token.IndicatorTristateMarkHeight = null;
        token.IndicatorHoverBorderColor = global.ColorPrimaryHover;
        token.TextMargin                = new Thickness(global.UniformlyMarginXS, 0, global.UniformlyMarginXS, 0);
        token.IndicatorTristateMarkColor = ColorContrast.OnSurface(global.ColorPrimary, global.ColorBgContainer,
            global.ColorBgContainer, ColorContrast.Indicator);
        PrimarySurface.FitIndicatorForeground(global);
    }
}
