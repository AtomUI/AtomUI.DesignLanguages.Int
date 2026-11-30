using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="DashboardProgressToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class DashboardProgressTokenRule : IControlTokenRule<IntToken, DashboardProgressToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<DashboardProgressToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        CircleProgressTokenCalculator.Calculate(in context, global, token);
    }
}
