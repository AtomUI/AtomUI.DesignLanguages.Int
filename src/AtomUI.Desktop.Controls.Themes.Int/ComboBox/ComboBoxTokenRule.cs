using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="ComboBoxToken"/> (Figma Combo box 3595:81748 and Dropdown 3595:82599).</summary>
[ControlTokenRule]
internal sealed class ComboBoxTokenRule : IControlTokenRule<IntToken, ComboBoxToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<ComboBoxToken> target)
    {
        var token     = target.Own;
        var global    = target.Global;
        var selection = context.Language.GetSelectionRecipe(global);
        var overlay   = context.Language.GetOverlayRecipe(global);

        InputTokenCalculator.CalculateGlobal(in context, global);
        global.ColorBgElevated     = overlay.Background;
        global.BoxShadowsSecondary = overlay.Shadow;

        token.PopupContentPadding = new Thickness(global.UniformlyPaddingXXS);
        token.ItemColor           = global.ColorText;
        token.ItemHoverColor      = global.ColorText;
        token.ItemSelectedColor   = selection.ActiveForeground;
        token.ItemBgColor         = overlay.Background;
        token.ItemHoverBgColor    = selection.HoverBackground;
        token.ItemSelectedBgColor = selection.ActiveBackground;
        token.ItemDisabledColor   = global.ColorTextDisabled;
        token.HandleHoverColor    = global.ColorText;
        token.ItemPadding         = new Thickness(global.UniformlyPaddingXS, 0);
        token.ItemHeight          = context.Variant.Density == DesignDensity.Compact ? 20.0 : 24.0;
        token.ItemMargin          = new Thickness(0, 1);
    }
}
