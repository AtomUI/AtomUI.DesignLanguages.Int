using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="SubmitButtonToken"/> (Figma Button 733:46953).</summary>
[ControlTokenRule]
internal sealed class SubmitButtonTokenRule : IControlTokenRule<IntToken, SubmitButtonToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<SubmitButtonToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        ButtonTokenCalculator.CalculateGlobal(in context, global);
        StandardButtonTokenCalculator.Calculate(in context, global, token);
        ButtonTokenCalculator.CalculateGeometryMetrics(global, token);
        ButtonTokenCalculator.CalculateOwn(in context, global, token);
    }
}
