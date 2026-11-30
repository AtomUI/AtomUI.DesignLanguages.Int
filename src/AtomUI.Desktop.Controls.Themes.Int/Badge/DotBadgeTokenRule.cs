using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="DotBadgeToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class DotBadgeTokenRule : IControlTokenRule<IntToken, DotBadgeToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<DotBadgeToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.DotSize     = Math.Max(6, global.FontSizeSM / 2);
        token.DotColor    = global.ColorError;
        token.ShadowSize  = global.LineWidth;
        token.ShadowColor = global.ColorBorderBg;
        token.LabelMargin = new Thickness(global.UniformlyMarginXS, 0, 0, 0);
    }
}
