using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="BorderBeamToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class BorderBeamTokenRule : IControlTokenRule<IntToken, BorderBeamToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<BorderBeamToken> target)
    {
        var token = target.Own;
        token.BeamSize              = 100d;
        token.BeamOpacity           = 0.90d;
        token.MotionDuration        = TimeSpan.FromSeconds(6);
        token.MaxVisibleStopPercent = 70d;
    }
}
