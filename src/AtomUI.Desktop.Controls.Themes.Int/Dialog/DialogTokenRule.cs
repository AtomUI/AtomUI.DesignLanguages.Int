using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="DialogToken"/> (Figma Dialog 1041:54281).</summary>
[ControlTokenRule]
internal sealed class DialogTokenRule : IControlTokenRule<IntToken, DialogToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<DialogToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        DialogTokenCalculator.Calculate(in context, global, token);
        token.HeaderPadding = DialogTokenCalculator.CalculateHeaderPadding(token, global);
        token.MinHeight     = DialogTokenCalculator.CalculateMinimumHeight(token, global, token.HeaderPadding);
        token.MinWidth      = 200;
    }
}
