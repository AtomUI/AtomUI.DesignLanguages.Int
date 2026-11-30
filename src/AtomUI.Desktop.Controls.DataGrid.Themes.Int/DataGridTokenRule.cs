using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.DesignLanguages.Int;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="DataGridToken"/>.
/// Grade A anchored to Figma Table (node 8022:79218) and IntelliJ Platform <c>Table.*</c> keys:
/// 28/24 DIP dense header and row rhythm, crisp 1px hairlines, and distinct active (<c>BlueSelectionBg</c>)
/// vs inactive (<c>BlueSelectionInactiveBg</c>) selection states.
/// </summary>
[ControlTokenRule]
internal sealed class DataGridTokenRule : IControlTokenRule<IntToken, DataGridToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<DataGridToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        var lang   = context.Language;
        var table  = lang.GetTableRecipe(global, context.Variant);

        var hoverFillSolid  = ColorUtils.OnBackground(table.RowHoverBackground, table.RowBackground);
        var headerHoverBg   = ColorUtils.OnBackground(global.ColorFillSecondary, table.HeaderBackground);
        var headerActiveBg  = ColorUtils.OnBackground(global.ColorFill, table.HeaderBackground);
        var baseAction      = global.ColorIcon;
        var baseActionHover = global.ColorIconHover;

        token.HeaderBg                = table.HeaderBackground;
        token.HeaderColor             = table.HeaderForeground;
        token.HeaderSortActiveBg      = headerActiveBg;
        token.HeaderSortHoverBg       = headerHoverBg;
        token.BodySortBg              = table.HeaderBackground;
        token.RowHoverBg              = hoverFillSolid;
        token.RowSelectedBg           = table.RowSelectedBackground;
        token.RowSelectedHoverBg      = table.RowSelectedHoverBackground;
        token.RowExpandedBg           = table.HeaderBackground;
        token.CellPadding             = table.CellPadding;
        token.CellPaddingMD           = table.CellPaddingMedium;
        token.CellPaddingSM           = table.CellPaddingSmall;
        token.BorderColor             = table.BorderColor;
        token.HeaderBorderRadius      = table.CornerRadius;
        token.FooterBg                = table.HeaderBackground;
        token.FooterColor             = global.ColorTextHeading;
        token.CellFontSize            = global.FontSize;
        token.CellFontSizeMD          = global.FontSize;
        token.CellFontSizeSM          = global.FontSizeSM;
        token.HeaderSplitColor        = table.BorderColor;
        token.FixedHeaderSortActiveBg = headerActiveBg;
        token.HeaderFilterHoverBg     = headerHoverBg;

        token.FilterDropdownMenuBg = global.ColorBgElevated;
        token.FilterDropdownBg     = global.ColorBgElevated;
        token.ExpandIconBg         = table.RowBackground;
        token.SelectionColumnWidth = global.ControlHeight;

        token.ExpandIconMargin = new Thickness(
            0,
            Math.Max(0, (global.FontSize * global.FontHeight - global.LineWidth * 3) / 2 -
                        Math.Ceiling((global.FontSizeSM * 1.4 - global.LineWidth * 3) / 2)),
            0,
            0);
        token.HeaderIconColor = ColorUtils.FromRgbF(
            baseAction.GetAlphaF() * global.OpacityLoading,
            baseAction.GetRedF(),
            baseAction.GetGreenF(),
            baseAction.GetBlueF());
        token.HeaderIconHoverColor = ColorUtils.FromRgbF(
            baseActionHover.GetAlphaF(),
            baseActionHover.GetRedF(),
            baseActionHover.GetGreenF(),
            baseActionHover.GetBlueF());

        var expandHalfInner = global.ControlInteractiveSize / 2 - global.LineWidth;
        var expandSize      = expandHalfInner * 2 + global.LineWidth * 3;
        token.ExpandIconHalfInner       = expandHalfInner;
        token.ExpandIconSize            = expandSize;
        token.RowReorderIndicatorSize   = global.SizeMD;
        token.ExpandIconScale           = global.ControlInteractiveSize / expandSize;
        token.SortIconSize              = global.FontHeight / 2.5;
        token.SortIndicatorLayoutMargin = new Thickness(global.UniformlyMarginXS, 0, 0, 0);
        token.FilterIndicatorPadding    = new Thickness(global.UniformlyPaddingXXS, global.UniformlyPaddingXS);

        // Aliased table tokens
        token.TableFontSize                  = token.CellFontSize;
        token.TableBg                        = table.RowBackground;
        token.TableRadius                    = token.HeaderBorderRadius;
        token.TablePadding                   = token.CellPadding;
        token.TablePaddingMiddle             = token.CellPaddingMD;
        token.TablePaddingSmall              = token.CellPaddingSM;
        token.TableBorderColor               = token.BorderColor;
        token.TableHeaderTextColor           = token.HeaderColor;
        token.TableHeaderBg                  = token.HeaderBg;
        token.TableFooterTextColor           = token.FooterColor;
        token.TableFooterBg                  = token.FooterBg;
        token.TableHeaderCellSplitColor      = token.HeaderSplitColor;
        token.TableHeaderSortBg              = token.HeaderSortActiveBg;
        token.TableHeaderSortHoverBg         = token.HeaderSortHoverBg;
        token.TableBodySortBg                = token.BodySortBg;
        token.TableFixedHeaderSortActiveBg   = token.FixedHeaderSortActiveBg;
        token.TableHeaderFilterActiveBg      = token.HeaderFilterHoverBg;
        token.TableFilterDropdownBg          = token.FilterDropdownBg;
        token.TableRowHoverBg                = token.RowHoverBg;
        token.TableSelectedRowBg             = token.RowSelectedBg;
        token.TableTopLeftColumnCornerRadius = new CornerRadius(table.CornerRadius.TopLeft, 0, 0, 0);

        token.TableFontSizeMiddle       = token.CellFontSizeMD;
        token.TableFontSizeSmall        = token.CellFontSizeSM;
        token.TableSelectionColumnWidth = token.SelectionColumnWidth;
        token.TableExpandIconBg         = token.ExpandIconBg;
        token.TableExpandColumnWidth    = global.ControlInteractiveSize + global.UniformlyPadding * 2;
        token.TableExpandedRowBg        = token.RowExpandedBg;

        // Filter dropdown & frozen edge shadows
        token.TableFilterDropdownWidth               = 120;
        token.TableFilterDropdownHeight              = 264;
        token.TableFilterDropdownSearchWidth         = 140;
        token.TableFilterButtonSpacing               = global.UniformlyMarginXS;
        token.TableFilterButtonContainerMargin       = new Thickness(0, global.UniformlyMarginXS, 0, 0);
        token.TableFilterButtonLayoutSeparatorMargin = new Thickness(0, global.UniformlyMarginXXS, 0, 0);
        token.TableFilterDropdownPadding             = global.PaddingXS;
        token.LeftFrozenShadows = new BoxShadows(new BoxShadow
        {
            OffsetX = 10,
            OffsetY = 0,
            Blur    = 8,
            Spread  = -8,
            IsInset = true,
            Color   = global.ColorSplit
        });
        token.RightFrozenShadows = new BoxShadows(new BoxShadow
        {
            OffsetX = -10,
            OffsetY = 0,
            Blur    = 8,
            Spread  = -8,
            IsInset = true,
            Color   = global.ColorSplit
        });
        token.ColumnReorderActiveBg = headerHoverBg;

        // Grade B harmonized pagination spacing
        token.PaginationMargin        = new Thickness(0, global.UniformlyMarginSM);
        token.PaginationMarginSM      = new Thickness(0, global.UniformlyMarginXS);
        token.PaginationPanelMargin   = new Thickness(global.UniformlyMarginSM, 0);
        token.PaginationPanelMarginSM = new Thickness(global.UniformlyMarginXS, 0);

        var selection = new SurfaceStateInputs(table.RowSelectedForeground,
            target.FromOwn(nameof(token.TableSelectedRowBg), token.TableSelectedRowBg),
            target.FromOwn(nameof(token.RowSelectedHoverBg), token.RowSelectedHoverBg));
        target.SetSelectedRow(selection, ColorContrast.FitTextOnFixedFills);
    }
}
