using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia.Animation.Easings;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="SplitViewToken"/> (Grade B harmonized with Tool window 1145:53999).</summary>
[ControlTokenRule]
internal sealed class SplitViewTokenRule : IControlTokenRule<IntToken, SplitViewToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<SplitViewToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.OpenPaneThemeLength     = 280;
        token.CompactPaneThemeLength  = 40;
        token.PaneOpenMotionDuration  = global.MotionDurationMid;
        token.PaneCloseMotionDuration = global.MotionDurationFast;
        token.PaneMotionEasing        = Easing.Parse("0.1,0.9,0.2,1.0");
    }
}
