using AtomUI.Media;
using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Shared Int UI values for the <see cref="AbstractDateViewerToken"/> layer (Grade B harmonized).</summary>
public static class DateViewerTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractDateViewerToken token) =>
        Calculate(in context, new ControlTokenTarget<AbstractDateViewerToken>(token, global));

    internal static void Calculate<TToken>(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<TToken> target)
        where TToken : AbstractDateViewerToken
    {
        var global = target.Global;
        var token = target.Own;
        var overlay = context.Language.GetOverlayRecipe(global);
        global.ColorBgElevated      = overlay.Background;
        global.ColorBorderSecondary = overlay.BorderColor;
        global.BoxShadowsSecondary  = overlay.Shadow;
        global.BorderRadiusLG       = overlay.CornerRadius;

        token.PanelBg               = overlay.Background;
        token.CellHoverBg           = global.ControlItemBgHover;
        token.CellRangeBg           = context.Language.BlueSelectionBg;
        var rangeText = target.FromGlobal(nameof(global.ControlItemColorActive), global.ControlItemColorActive);
        token.CellRangeColor = ColorContrast.OnSurface(rangeText, token.CellRangeBg, global.ColorBgContainer);
        token.CellCornerRadius      = global.BorderRadius;
        token.CellTodayBg           = Colors.Transparent;
        token.CellTodayColor        = global.ColorPrimaryText;
        token.CellTodayBorderColor  = global.ColorPrimary;
        token.HeaderTitleFontWeight = FontWeight.SemiBold;
        token.WeekHeaderHeight      = 0;
        token.WeekHeaderFontWeight  = FontWeight.Normal;
        token.CellActiveColor       = global.ColorPrimaryText;

        // Int UI compact desktop grid: 32x32 slot around 24x24 pill in Default (8 DIP gap),
        // 26x26 slot around 20x20 pill in Compact (6 DIP gap).
        var dateColumnWidth       = global.ControlHeightSM + global.UniformlyPaddingXS;
        var bodyHorizontalPadding = global.UniformlyPaddingSM;
        token.PanelWidth          = dateColumnWidth * 7 + bodyHorizontalPadding * 2;

        token.CellWidth            = global.ControlHeightSM;
        token.PeriodCellWidth      = global.ControlHeightLG * 1.5;
        token.PeriodCellPadding    = new Thickness(global.UniformlyPaddingXS, 0);
        token.ContentCellMinHeight = global.ControlHeightLG * 2;

        var contentSurfaceInset    = global.UniformlyMarginXXS;
        var contentHorizontalInset = contentSurfaceInset + global.UniformlyPaddingXS;
        var contentTopInset        = global.LineWidthBold + global.UniformlyPaddingXS / 2;
        token.ContentCellSurfaceMargin      = new Thickness(contentSurfaceInset, 0);
        token.ContentCellTopBorderThickness = new Thickness(0, global.LineWidthBold, 0, 0);
        token.ContentCellValueMargin        = new Thickness(contentHorizontalInset, contentTopInset, contentHorizontalInset, 0);
        token.ContentCellContentMargin      = new Thickness(contentHorizontalInset, 0);

        token.PanelPadding            = new Thickness(0);
        token.HeaderHorizontalPadding = new Thickness(global.UniformlyPaddingXS, 0);
        token.DateBodyPadding         = new Thickness(bodyHorizontalPadding, global.UniformlyPaddingXXS);
        token.HeaderBorderThickness   = new Thickness(0, 0, 0, global.LineWidth);
        token.WeekNumberOpacity       = 0.5;
    }

    public static double CalculateCellRowHeight(AbstractDateViewerToken token, DesignToken global, double cellHeight) =>
        cellHeight + global.UniformlyPaddingXS;
}
