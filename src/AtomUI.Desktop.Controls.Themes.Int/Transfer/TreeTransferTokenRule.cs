using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="TreeTransferToken"/> (Grade B harmonized).
/// </summary>
[ControlTokenRule]
internal sealed class TreeTransferTokenRule : IControlTokenRule<IntToken, TreeTransferToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<TreeTransferToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        TransferTokenCalculator.Calculate(in context, global, token);
        token.ListWidthLG = 250;
    }
}
