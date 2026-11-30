using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="MarqueeLabelToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class MarqueeLabelTokenRule : IControlTokenRule<IntToken, MarqueeLabelToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<MarqueeLabelToken> target)
    {
        var token = target.Own;
        token.CycleSpace   = 200;
        token.DefaultSpeed = 150;
    }
}
