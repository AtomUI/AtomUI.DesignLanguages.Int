using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="StepsProgressBarToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class StepsProgressBarTokenRule : IControlTokenRule<IntToken, StepsProgressBarToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<StepsProgressBarToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        LineProgressTokenCalculator.Calculate(in context, global, token);
        token.ProgressStepMarginInlineEnd = global.UniformlyMarginXXS / 2;
        token.ProgressStepMinWidth        = token.ProgressStepMarginInlineEnd;
    }
}
