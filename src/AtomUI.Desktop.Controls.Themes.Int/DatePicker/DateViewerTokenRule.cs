using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="DateViewerToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class DateViewerTokenRule : IControlTokenRule<IntToken, DateViewerToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<DateViewerToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        DateViewerTokenCalculator.Calculate(in context, target);

        token.CellHeight            = global.ControlHeightSM;
        token.CellRowHeight         = DateViewerTokenCalculator.CalculateCellRowHeight(token, global, token.CellHeight);
        token.FooterBorderThickness = new Thickness(0, global.LineWidth, 0, 0);
    }
}
