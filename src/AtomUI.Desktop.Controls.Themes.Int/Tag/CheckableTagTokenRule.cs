using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="CheckableTagToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class CheckableTagTokenRule : IControlTokenRule<IntToken, CheckableTagToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<CheckableTagToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        TagTokenCalculator.Calculate(in context, global, token);
    }
}
