using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="AvatarGroupToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class AvatarGroupTokenRule : IControlTokenRule<IntToken, AvatarGroupToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<AvatarGroupToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        token.GroupSpace       = global.UniformlyMarginXXS;
        token.GroupOverlapping = global.UniformlyMarginXS;
    }
}
