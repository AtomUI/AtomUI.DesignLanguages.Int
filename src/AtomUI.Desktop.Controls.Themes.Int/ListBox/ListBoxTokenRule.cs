using AtomUI.Media;
using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="ListBoxToken"/>.
/// Grade A anchored to Figma Tree/List (1113:52835): crisp primary row text, active
/// <see cref="IntToken.BlueSelectionBg"/> vs inactive <see cref="IntToken.BlueSelectionInactiveBg"/> selection,
/// and 1px border hairlines.
/// </summary>
[ControlTokenRule]
internal sealed class ListBoxTokenRule : IControlTokenRule<IntToken, ListBoxToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<ListBoxToken> target)
    {
        var token     = target.Own;
        var global    = target.Global;
        var selection = context.Language.GetSelectionRecipe(global);

        token.ItemColor                  = global.ColorText;
        token.ItemHoverColor             = global.ColorText;

        token.ItemBgColor         = global.ColorTransparent;
        token.ItemHoverBgColor    = selection.HoverBackground;
        token.ItemSelectedBgColor = selection.ActiveBackground;
        token.ItemSelectedColor = ColorContrast.OnSurface(selection.ActiveForeground,
            token.ItemSelectedBgColor, global.ColorBgContainer);
        token.ItemSelectedIndicatorColor = ColorContrast.OnSurface(global.ColorPrimary,
            token.ItemSelectedBgColor, global.ColorBgContainer, ColorContrast.Indicator);

        token.ItemDisabledColor = global.ColorTextDisabled;

        token.ItemPaddingLG = new Thickness(global.UniformlyPaddingSM, 0);
        token.ItemPadding   = new Thickness(global.UniformlyPaddingXS, 0);
        token.ItemPaddingSM = new Thickness(global.UniformlyPaddingXXS, 0);

        token.ContentPadding = new Thickness(0);
        token.ItemMargin     = new Thickness(0);

        token.FilterHighlightColor    = global.ColorPrimary;
        token.SelectedIndicatorMargin = new Thickness(global.UniformlyMarginXXS, 0, 0, 0);
    }
}
