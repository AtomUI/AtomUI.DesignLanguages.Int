using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="StatisticCountUpToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class StatisticCountUpTokenRule : IControlTokenRule<IntToken, StatisticCountUpToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<StatisticCountUpToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        StatisticValueTokenCalculator.Calculate(in context, global, token);
    }
}
