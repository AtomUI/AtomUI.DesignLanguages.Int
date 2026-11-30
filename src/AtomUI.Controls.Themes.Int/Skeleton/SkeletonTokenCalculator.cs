using AtomUI.Controls.DesignTokens;
using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;

namespace AtomUI.Controls.Themes.Int;

/// <summary>Shared Int UI calculator for <see cref="AbstractSkeletonToken"/> consumed by desktop skeleton rules.</summary>
public static class SkeletonTokenCalculator
{
    public static void Calculate(
        in TokenEvaluationContext<IntToken> context,
        DesignToken global,
        AbstractSkeletonToken token)
    {
        token.TitleHeight           = Math.Max(14, global.ControlHeight / 2.0);
        token.BlockRadius           = global.BorderRadius;
        token.LoadingMotionDuration = TimeSpan.FromSeconds(1.4);
    }
}
