using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="TabStripToken"/>.
/// Grade A anchored to Figma Tab (1114:53696) via <see cref="LineTabTokenCalculator"/>.
/// </summary>
[ControlTokenRule]
internal sealed class TabStripTokenRule : IControlTokenRule<IntToken, TabStripToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<TabStripToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        LineTabTokenCalculator.Calculate(in context, global, token);
    }
}
