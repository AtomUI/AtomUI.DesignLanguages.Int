using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="AutoCompleteSearchEditToken"/> (Figma Search 1114:53694).</summary>
[ControlTokenRule]
internal sealed class AutoCompleteSearchEditTokenRule : IControlTokenRule<IntToken, AutoCompleteSearchEditToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<AutoCompleteSearchEditToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        InputTokenCalculator.CalculateGlobal(in context, global);
        AutoCompleteTokenCalculator.Calculate(in context, global, token);
    }
}
