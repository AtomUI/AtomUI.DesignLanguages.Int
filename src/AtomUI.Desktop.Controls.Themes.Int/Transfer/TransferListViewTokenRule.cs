using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="TransferListViewToken"/> (Grade B harmonized).
/// </summary>
[ControlTokenRule]
internal sealed class TransferListViewTokenRule : IControlTokenRule<IntToken, TransferListViewToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<TransferListViewToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        ListViewTokenCalculator.Calculate(in context, global, token);
        token.PaginationMargin = new Thickness(0, global.UniformlyMarginXXS);
    }
}
