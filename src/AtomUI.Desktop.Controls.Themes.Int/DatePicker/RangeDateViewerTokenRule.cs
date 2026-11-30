using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="RangeDateViewerToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class RangeDateViewerTokenRule : IControlTokenRule<IntToken, RangeDateViewerToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<RangeDateViewerToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        DateViewerTokenCalculator.Calculate(in context, target);

        token.CellHeight    = global.ControlHeightSM;
        token.CellRowHeight = DateViewerTokenCalculator.CalculateCellRowHeight(token, global, token.CellHeight);
        token.PanelSpacing  = global.UniformlyMargin;
    }
}
