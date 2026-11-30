using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="CascaderToken"/> (Grade B harmonized with Dropdown 3595:82599).</summary>
[ControlTokenRule]
internal sealed class CascaderTokenRule : IControlTokenRule<IntToken, CascaderToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<CascaderToken> target)
    {
        var token     = target.Own;
        var global    = target.Global;
        var selection = context.Language.GetSelectionRecipe(global);
        var overlay   = context.Language.GetOverlayRecipe(global);

        InputTokenCalculator.CalculateGlobal(in context, global);
        global.ColorBgElevated     = overlay.Background;
        global.BoxShadowsSecondary = overlay.Shadow;

        SelectInputTokenCalculator.Calculate(in context, global, token);

        var optionHeight        = context.Variant.Density == DesignDensity.Compact ? 20.0 : 24.0;
        var itemPaddingVertical = Math.Max(0, Math.Round((optionHeight - global.FontHeight) / 2.0));

        token.ControlWidth             = 184;
        token.ControlItemWidth         = 120;
        token.DropdownHeight           = 180;
        token.OptionHoverBg            = selection.HoverBackground;
        token.OptionSelectedBg         = selection.ActiveBackground;
        token.OptionSelectedFontWeight = FontWeight.Normal;
        token.OptionPadding            = new Thickness(global.UniformlyPaddingXS, itemPaddingVertical);
        token.MenuPadding              = global.PaddingXXS;
        token.OptionMargin             = new Thickness(0, 1);
        token.OptionBorderRadius       = selection.ItemCornerRadius;
        token.OptionSelectedColor      = selection.ActiveForeground;
        token.HeaderHeight             = optionHeight;
        token.FilterHighlightColor     = global.ColorPrimary;
        token.ItemHeaderSpacing        = global.SpacingXXS;
    }
}
