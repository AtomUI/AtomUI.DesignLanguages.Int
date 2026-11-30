using AtomUI.Media;
using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="SelectToken"/> (Figma Combo box 3595:81748 and Dropdown 3595:82599).</summary>
[ControlTokenRule]
internal sealed class SelectTokenRule : IControlTokenRule<IntToken, SelectToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<SelectToken> target)
    {
        var token     = target.Own;
        var global    = target.Global;
        var selection = context.Language.GetSelectionRecipe(global);
        var overlay   = context.Language.GetOverlayRecipe(global);
        var frame     = InputTokenCalculator.CalculateFieldGlobal(in context, global);

        global.ColorBgElevated     = overlay.Background;
        global.BoxShadowsSecondary = overlay.Shadow;

        SelectInputTokenCalculator.Calculate(in context, global, token);

        var optionHeight = context.Variant.Density == DesignDensity.Compact ? 20.0 : 24.0;
        token.TransparentOutlineBorder     = frame.Transparent;
        token.BottomOutlineBorder          = frame.Bottom;
        token.MutedSelectIndicator         = false;
        token.OptionSelectedFontWeight     = FontWeight.Normal;
        token.OptionSelectedBg             = selection.ActiveBackground;
        token.OptionSelectedColor = ColorContrast.OnSurface(selection.ActiveForeground,
            token.OptionSelectedBg, global.ColorBgContainer);
        token.OptionSelectedIndicatorColor = ColorContrast.OnSurface(global.ColorPrimary,
            token.OptionSelectedBg, global.ColorBgContainer, ColorContrast.Indicator);
        token.OptionActiveBg               = selection.HoverBackground;
        token.OptionHeight                 = optionHeight;
        token.OptionPadding                = new Thickness(global.UniformlyPaddingXS, Math.Max(0, (optionHeight - global.FontHeight) / 2.0));
        token.SelectAffixPadding           = global.PaddingXXS;
        token.FixedItemMargin              = new Thickness(Math.Floor(global.UniformlyPaddingXXS / 2.0));
        token.PopupContentPadding          = new Thickness(global.UniformlyPaddingXXS);
        token.OptionBackgroundInset        = new Thickness(0, 1);
        token.OptionBorderRadius           = selection.ItemCornerRadius;
    }
}
