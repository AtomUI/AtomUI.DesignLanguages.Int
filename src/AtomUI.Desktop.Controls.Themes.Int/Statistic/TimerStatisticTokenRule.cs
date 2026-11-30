using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="TimerStatisticToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class TimerStatisticTokenRule : IControlTokenRule<IntToken, TimerStatisticToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<TimerStatisticToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        StatisticTokenCalculator.Calculate(in context, global, token);
    }
}
