using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="StatisticToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class StatisticTokenRule : IControlTokenRule<IntToken, StatisticToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<StatisticToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        StatisticTokenCalculator.Calculate(in context, global, token);
    }
}
