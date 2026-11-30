using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="SpaceToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class SpaceTokenRule : IControlTokenRule<IntToken, SpaceToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<SpaceToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        token.GapSmallSize  = global.SpacingXS;
        token.GapMiddleSize = global.Spacing;
        token.GapLargeSize  = global.SpacingLG;
    }
}
