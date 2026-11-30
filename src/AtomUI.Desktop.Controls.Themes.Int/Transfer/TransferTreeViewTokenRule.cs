using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="TransferTreeViewToken"/> (Grade B harmonized).
/// </summary>
[ControlTokenRule]
internal sealed class TransferTreeViewTokenRule : IControlTokenRule<IntToken, TransferTreeViewToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<TransferTreeViewToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        TreeViewTokenCalculator.Calculate(in context, global, token);
    }
}
