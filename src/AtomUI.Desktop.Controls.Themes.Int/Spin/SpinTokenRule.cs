using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="SpinToken"/> (Figma Loader 1569:59168).</summary>
[ControlTokenRule]
internal sealed class SpinTokenRule : IControlTokenRule<IntToken, SpinToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<SpinToken> target)
    {
        var token           = target.Own;
        var global          = target.Global;
        var controlHeightLG = global.ControlHeightLG;
        var controlHeight   = global.ControlHeight;
        var indicatorSize   = controlHeightLG / 2;
        var indicatorSizeSM = controlHeightLG * 0.35;
        var indicatorSizeLG = controlHeight;

        // Keep an independent Int UI spinner cycle (880ms) so disabling UI transitions (EnableMotion = false)
        // never zeroes out or freezes the loading indicator.
        token.IndicatorDuration = TimeSpan.FromMilliseconds(880);
        token.DotSize           = ((indicatorSize - global.UniformlyMarginXXS / 2) / 2) * 0.75;
        token.DotSizeLG         = ((indicatorSizeLG - global.UniformlyMarginXXS) / 2) * 0.75;
        token.DotSizeSM         = ((indicatorSizeSM - global.UniformlyMarginXXS / 2) / 2) * 0.75;
        token.IndicatorSize     = indicatorSize + 2;
        token.IndicatorSizeSM   = indicatorSizeSM + 1;
        token.IndicatorSizeLG   = indicatorSizeLG + 4;
    }
}
