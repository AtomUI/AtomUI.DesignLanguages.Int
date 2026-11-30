using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="ButtonToken"/> (Figma Button 733:46953).</summary>
[ControlTokenRule]
internal sealed class ButtonTokenRule : IControlTokenRule<IntToken, ButtonToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<ButtonToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        ButtonTokenCalculator.CalculateGlobal(in context, global);
        StandardButtonTokenCalculator.Calculate(in context, global, token);
        token.GroupBorderColor = global.ColorPrimaryHover;
        ButtonTokenCalculator.CalculateGeometryMetrics(global, token);
        ButtonTokenCalculator.CalculateOwn(in context, global, token);
    }
}
