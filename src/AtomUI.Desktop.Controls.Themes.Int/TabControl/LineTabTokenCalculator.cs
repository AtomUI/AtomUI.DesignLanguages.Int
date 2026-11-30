using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Shared Int UI values for <see cref="AbstractLineTabToken"/>.
/// Anchored to Figma Tab (1114:53696): 3px <see cref="IntToken.TabUnderlineColor"/> indicator bar,
/// crisp <see cref="IntToken.ToolbarHoverBg"/> hover chrome, and dense desktop tab rhythm.
/// </summary>
public static class LineTabTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractLineTabToken token)
    {
        var lang      = context.Language;
        var isCompact = context.Variant.Density == DesignDensity.Compact;

        TabTokenCalculator.Calculate(in context, global, token);

        global.ColorBgTextHover       = lang.ToolbarHoverBg;
        token.InkBarColor             = lang.TabUnderlineColor;
        token.InkBarThickness         = lang.TabUnderlineHeight;
        token.HorizontalItemGutter    = isCompact ? 16 : 20;
        token.HorizontalItemPadding   = new Thickness(0, isCompact ? 6 : 8);
        token.HorizontalItemPaddingLG = new Thickness(0, isCompact ? 8 : 10);
        token.HorizontalItemPaddingSM = new Thickness(0, isCompact ? 4 : 6);
        token.VerticalItemGutter      = global.SpacingXXS;
    }
}
