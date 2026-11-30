using AtomUI.Media;
using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Shared Int UI values for the <see cref="AbstractCalendarToken"/> layer (Grade B harmonized).</summary>
public static class CalendarTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractCalendarToken token)
    {
        token.FullBg            = global.ColorBgContainer;
        token.FullPanelBg       = global.ColorBgContainer;
        token.ItemActiveBg      = context.Language.BlueSelectionBg;
        token.ItemActiveColor = ColorContrast.OnSurface(global.ColorPrimaryText,
            token.ItemActiveBg, global.ColorBgContainer);
        token.YearControlWidth  = 74;
        token.MonthControlWidth = 64;
        token.WeekHeaderHeight  = global.ControlHeightSM * 0.75 + global.UniformlyPaddingXXS;
        token.WeekHeaderPadding = new Thickness(0, 0, global.UniformlyPaddingSM, global.UniformlyPaddingXXS);
        token.FullCellMargin    = new Thickness(global.UniformlyMarginXS / 2, 0);
        token.FullCellPadding   = new Thickness(
            global.UniformlyPaddingXS,
            global.UniformlyPaddingXS / 2,
            global.UniformlyPaddingXS,
            0);
        token.FullCellBorderThickness = new Thickness(0, global.LineWidthBold, 0, 0);
        token.RangeBarHeight          = global.ControlHeightSM - global.UniformlyMarginXXS;
        token.RangeBarGap             = global.UniformlyMarginXXS / 2;
        token.RangeBarLabelPadding    = new Thickness(global.UniformlyPaddingXS, 0);
    }
}
