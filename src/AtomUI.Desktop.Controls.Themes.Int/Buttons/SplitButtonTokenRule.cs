using AtomUI.DesignLanguages.Int;
using AtomUI.DesignLanguages.Int.Palettes;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Int UI values for <see cref="SplitButtonToken"/> (Figma Button 733:46953).
/// Preserves dual action zones with a crisp 1px inset inner separator and 4 DIP flyout gap.
/// </summary>
[ControlTokenRule]
internal sealed class SplitButtonTokenRule : IControlTokenRule<IntToken, SplitButtonToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<SplitButtonToken> target)
    {
        var token    = target.Own;
        var global   = target.Global;
        var language = context.Language;
        var radius   = language.ControlOutlineRadius;

        global.BorderRadiusMD  = new CornerRadius(radius);
        global.BorderRadiusLG  = new CornerRadius(radius);
        global.BorderRadiusSM  = new CornerRadius(Math.Max(2, radius - 1));
        global.ControlHeightSM = language.SlimControlHeight;

        var onPrimary = global.ColorTextLightSolid;
        var onDanger = IntColorPalette.SelectReadableOnSolid(global.ColorError, global.ColorErrorHover, global.ColorErrorActive);

        token.InsetSeparator       = true;
        token.GutterToFlyout       = global.UniformlyMarginXXS;
        token.SolidSeparatorColor  = onPrimary.SetAlphaF(0.30);
        token.DangerSeparatorColor = onDanger.SetAlphaF(0.30);
    }
}
