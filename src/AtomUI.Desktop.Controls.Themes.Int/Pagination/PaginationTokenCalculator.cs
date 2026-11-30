using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Shared Int UI values for the <see cref="AbstractPaginationToken"/> layer (Grade B harmonized).</summary>
public static class PaginationTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractPaginationToken token)
    {
        token.ItemSize                            = global.ControlHeight;
        token.ItemSizeSM                          = global.ControlHeightSM;
        token.ItemActiveColorDisabled             = global.ColorTextDisabled;
        token.PaginationLayoutSpacing             = global.UniformlyMarginXS;
        token.PaginationLayoutMiniSpacing         = Math.Max(global.UniformlyMarginXXS / 2, global.ControlOutlineWidth);
        token.PaginationQuickJumperInputWidth     = global.ControlHeightLG * 1.4;
        token.PaginationMiniQuickJumperInputWidth = global.ControlHeightLG * 1.2;
        token.ItemColor                           = global.ColorText;
        token.ItemHoverColor                      = global.ColorText;
        token.ItemHoverBg                         = context.Language.ToolbarHoverBg;
        token.ItemBorderRadius                    = global.BorderRadius;
    }
}
