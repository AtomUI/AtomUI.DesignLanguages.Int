using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="CardTabControlToken"/>.
/// Grade A anchored to Figma Tab (1114:53696) via <see cref="CardTabTokenCalculator"/>.
/// </summary>
[ControlTokenRule]
internal sealed class CardTabControlTokenRule : IControlTokenRule<IntToken, CardTabControlToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<CardTabControlToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        CardTabTokenCalculator.Calculate(in context, global, token);
        token.TabAndContentGutter = global.UniformlyMarginXS;
    }
}
