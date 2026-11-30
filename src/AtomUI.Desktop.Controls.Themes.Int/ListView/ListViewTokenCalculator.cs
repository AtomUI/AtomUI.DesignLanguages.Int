using AtomUI.Media;
using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Shared Int UI values for <see cref="AbstractListViewToken"/>.
/// Anchored to Figma Tree/List (1113:52835): crisp primary row text, clean hover highlight,
/// and <see cref="IntToken.BlueSelectionBg"/> active row selection.
/// </summary>
public static class ListViewTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractListViewToken token)
    {
        var selection = context.Language.GetSelectionRecipe(global);

        token.ItemColor         = global.ColorText;
        token.ItemHoverColor    = global.ColorText;

        token.ItemBgColor         = global.ColorTransparent;
        token.ItemHoverBgColor    = selection.HoverBackground;
        token.ItemSelectedBgColor = selection.ActiveBackground;
        token.ItemSelectedColor = ColorContrast.OnSurface(selection.ActiveForeground,
            token.ItemSelectedBgColor, global.ColorBgContainer);

        token.ItemDisabledColor = global.ColorTextDisabled;

        token.ItemPaddingLG = new Thickness(global.UniformlyPaddingSM, 0);
        token.ItemPadding   = new Thickness(global.UniformlyPaddingXS, 0);
        token.ItemPaddingSM = new Thickness(global.UniformlyPaddingXXS, 0);

        token.ContentPadding   = new Thickness(0);
        token.ItemMargin       = new Thickness(0);
        token.GroupHeaderColor = global.ColorTextTertiary;
    }
}
