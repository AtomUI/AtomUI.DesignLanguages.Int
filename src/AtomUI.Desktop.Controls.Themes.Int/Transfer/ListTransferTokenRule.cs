using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="ListTransferToken"/> (Grade B harmonized).
/// </summary>
[ControlTokenRule]
internal sealed class ListTransferTokenRule : IControlTokenRule<IntToken, ListTransferToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<ListTransferToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        TransferTokenCalculator.Calculate(in context, global, token);
        token.ListWidthLG = 250;
    }
}
