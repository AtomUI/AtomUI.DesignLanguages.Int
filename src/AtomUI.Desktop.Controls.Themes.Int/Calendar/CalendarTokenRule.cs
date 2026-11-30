using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="CalendarToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class CalendarTokenRule : IControlTokenRule<IntToken, CalendarToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<CalendarToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        CalendarTokenCalculator.Calculate(in context, global, token);

        token.YearMonthCellWidth = global.ControlHeightLG * 1.5;
        // Derive mini calendar height from Int UI density (Default: 16 + 32*6 = 208 DIP; Compact: 16 + 26*6 = 172 DIP)
        // so day cells maintain crisp 8/6 DIP vertical spacing matching DatePicker instead of web-scale 248/256 DIP.
        var miniCellRowHeight   = global.ControlHeightSM + global.UniformlyPaddingXS;
        token.MiniContentHeight = global.FontHeightSM + miniCellRowHeight * 6;

        var dateContentHeight = (global.FontHeightSM + global.UniformlyMarginXS) * 3 +
                                global.LineWidth * 2;
        token.FullCellMinHeight = global.ControlHeightSM + dateContentHeight +
                                  global.UniformlyPaddingXS / 2 + global.LineWidthBold;
    }
}
