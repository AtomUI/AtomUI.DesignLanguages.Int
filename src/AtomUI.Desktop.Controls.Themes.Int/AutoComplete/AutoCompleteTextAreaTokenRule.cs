using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="AutoCompleteTextAreaToken"/> (Figma Input field 3622:84458).</summary>
[ControlTokenRule]
internal sealed class AutoCompleteTextAreaTokenRule : IControlTokenRule<IntToken, AutoCompleteTextAreaToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<AutoCompleteTextAreaToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        InputTokenCalculator.CalculateGlobal(in context, global);
        AutoCompleteTokenCalculator.Calculate(in context, global, token);
    }
}
