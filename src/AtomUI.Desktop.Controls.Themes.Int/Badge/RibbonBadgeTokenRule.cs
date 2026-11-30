using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="RibbonBadgeToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class RibbonBadgeTokenRule : IControlTokenRule<IntToken, RibbonBadgeToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<RibbonBadgeToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        var foreground = target.PrimarySurface.Foreground;
        var text = target.SurfacePalette.OnFill(foreground, global.ColorPrimary);
        if (text != foreground.Color)
        {
            global.ColorTextLightSolid = text;
        }

        token.Offset             = new Point(global.UniformlyMarginXS, global.UniformlyMarginXS);
        token.CornerTransform    = new ScaleTransform(1, 0.75).ToImmutable();
        token.CornerDarkenAmount = 15;
        token.TextPadding        = new Thickness(global.UniformlyPaddingXS, 0);
    }
}
