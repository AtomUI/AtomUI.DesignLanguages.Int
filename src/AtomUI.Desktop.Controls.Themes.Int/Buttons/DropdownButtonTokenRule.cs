using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="DropdownButtonToken"/> (Figma Button 733:46953).</summary>
[ControlTokenRule]
internal sealed class DropdownButtonTokenRule : IControlTokenRule<IntToken, DropdownButtonToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<DropdownButtonToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        ButtonTokenCalculator.CalculateGlobal(in context, global);
        ButtonGeometryTokenCalculator.Calculate(in context, global, token);
        ButtonTokenCalculator.CalculateGeometryMetrics(global, token);

        token.ExtraContentMargin   = new Thickness(token.ContentPadding.Left / 2.0, 0, 0, 0);
        token.ExtraContentMarginSM = new Thickness(token.ContentPaddingSM.Left / 2.0, 0, 0, 0);
        token.ExtraContentMarginLG = new Thickness(token.ContentPaddingLG.Left / 2.0, 0, 0, 0);
        token.MarginToAnchor       = global.UniformlyMarginXXS;

        ButtonTokenCalculator.CalculateOwn(in context, global, token);
    }
}
