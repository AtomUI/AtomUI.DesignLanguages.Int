using AtomUI.Media;
using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="LunarCalendarToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class LunarCalendarTokenRule : IControlTokenRule<IntToken, LunarCalendarToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<LunarCalendarToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        CalendarTokenCalculator.Calculate(in context, global, token);

        if (context.Variant.IsDark)
        {
            token.ItemActiveColor = ColorContrast.OnSurface(global.ColorText, token.ItemActiveBg, global.ColorBgContainer);
        }

        token.MiniDateCellSize         = global.ControlHeightLG;
        token.MiniMonthCellWidth       = global.ControlHeightLG * 2;
        token.SecondaryTextFontSize    = global.FontSizeSM;
        token.SecondaryTextLineHeight  = global.FontHeightSM;
        token.MiniDateCellPadding      = new Thickness(0, 3);
        token.MiniDateCellCornerRadius = global.BorderRadius;
        token.MiniDateCellHeight       = Math.Max(token.MiniDateCellSize, Math.Ceiling(
            global.FontHeight + token.SecondaryTextLineHeight +
            token.MiniDateCellPadding.Top + token.MiniDateCellPadding.Bottom));

        token.MiniContentHeight = global.FontHeightSM +
                                  (token.MiniDateCellHeight + global.UniformlyMarginXS) * 6;

        token.SecondaryTextColor = global.ColorTextSecondary;
        token.WeekendTextColor   = global.ColorErrorText;
        token.HolidayMarkerColor = global.ColorError;
        token.WorkdayMarkerColor = global.ColorTextTertiary;
        token.MarkerSize         = global.UniformlyMarginXXS;
        token.MarkerMargin       = new Thickness(0, 0, global.UniformlyMarginXXS, 0);
        token.MarkerCornerRadius = new CornerRadius(token.MarkerSize / 2);

        var calendarContentHeight =
            (global.FontHeightSM + global.UniformlyMarginXS) * 3 +
            global.LineWidth * 2;
        token.FullCellMinHeight = global.ControlHeightSM +
                                  calendarContentHeight +
                                  global.UniformlyPaddingXS / 2 +
                                  global.LineWidthBold +
                                  token.SecondaryTextLineHeight +
                                  global.UniformlyMarginXXS;
        token.RangeBarTopOffset = global.ControlHeightSM +
                                  token.SecondaryTextLineHeight +
                                  global.UniformlyMarginXXS;
    }
}
