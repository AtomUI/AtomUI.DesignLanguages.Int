using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="SearchEditToken"/> (Figma Search 1114:53694).</summary>
[ControlTokenRule]
internal sealed class SearchEditTokenRule : IControlTokenRule<IntToken, SearchEditToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<SearchEditToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        InputTokenCalculator.CalculateGlobal(in context, global);
        token.InputFontSizeSM = global.FontSizeSM;
    }
}
