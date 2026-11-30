using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="ResetButtonToken"/> (Figma Button 733:46953).</summary>
[ControlTokenRule]
internal sealed class ResetButtonTokenRule : IControlTokenRule<IntToken, ResetButtonToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<ResetButtonToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        ButtonTokenCalculator.CalculateGlobal(in context, global);
        StandardButtonTokenCalculator.Calculate(in context, global, token);
        ButtonTokenCalculator.CalculateGeometryMetrics(global, token);
        ButtonTokenCalculator.CalculateOwn(in context, global, token);
    }
}
