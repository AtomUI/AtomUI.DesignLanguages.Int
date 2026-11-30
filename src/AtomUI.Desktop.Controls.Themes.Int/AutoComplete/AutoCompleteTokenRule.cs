using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="AutoCompleteToken"/> (Figma Input field 3622:84458).</summary>
[ControlTokenRule]
internal sealed class AutoCompleteTokenRule : IControlTokenRule<IntToken, AutoCompleteToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<AutoCompleteToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        InputTokenCalculator.CalculateGlobal(in context, global);
        AutoCompleteTokenCalculator.Calculate(in context, global, token);
    }
}
