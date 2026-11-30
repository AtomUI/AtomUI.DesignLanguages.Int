using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Int UI values for <see cref="FormToken"/> (aligned with IntelliJ Settings form density and label rhythm).
/// </summary>
[ControlTokenRule]
internal sealed class FormTokenRule : IControlTokenRule<IntToken, FormToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<FormToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.LabelRequiredMarkColor = global.ColorError;
        token.LabelColor             = global.ColorTextHeading;
        token.LabelFontSize          = global.FontSize;
        token.LabelColonMargin       = new Thickness(global.UniformlyMarginXXS / 2, 0, global.UniformlyMarginXS, 0);
        token.FormItemSpacing        = global.SpacingMD;
        token.VerticalLabelPadding   = new Thickness(0, 0, 0, global.UniformlyPaddingXXS);
        token.InlineItemSpacing      = global.SpacingSM;
        token.VerticalLabelMargin    = default;
    }
}
