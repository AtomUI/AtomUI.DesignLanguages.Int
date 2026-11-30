using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="CardTabStripToken"/>.
/// Grade A anchored to Figma Tab (1114:53696) via <see cref="CardTabTokenCalculator"/>.
/// </summary>
[ControlTokenRule]
internal sealed class CardTabStripTokenRule : IControlTokenRule<IntToken, CardTabStripToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<CardTabStripToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        CardTabTokenCalculator.Calculate(in context, global, token);
    }
}
