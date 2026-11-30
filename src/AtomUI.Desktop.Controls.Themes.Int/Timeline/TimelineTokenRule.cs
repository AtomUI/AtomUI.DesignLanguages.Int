using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="TimelineToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class TimelineTokenRule : IControlTokenRule<IntToken, TimelineToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<TimelineToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.IndicatorTailColor      = global.ColorBorderSecondary;
        token.IndicatorTailWidth      = global.LineWidthBold;
        token.IndicatorDotBorderWidth = global.LineWidth * 2;
        token.ItemPaddingBottom       = new Thickness(0, 0, 0, global.UniformlyPadding);
        token.ItemPaddingBottomLG     = token.ItemPaddingBottom * 2;

        token.IndicatorStartModeMargin  = new Thickness(0, 0, global.UniformlyMarginSM, 0);
        token.IndicatorEndModeMargin    = new Thickness(global.UniformlyMarginSM, 0, 0, 0);
        token.IndicatorMiddleModeMargin = new Thickness(global.UniformlyMarginSM, 0);

        token.IndicatorSize    = global.SizeSM;
        token.IndicatorDotSize = 8;
    }
}
