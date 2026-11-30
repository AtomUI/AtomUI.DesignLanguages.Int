using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Derivation;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="RateToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class RateTokenRule : IControlTokenRule<IntToken, RateToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<RateToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.StarColor      = global.ColorPalettes[PresetPrimaryColor.Yellow].Color6;
        token.StarBg         = context.Variant.IsDark ? context.Language.Gray4 : context.Language.Gray11;
        token.StarSize       = Math.Max(16, Math.Round(global.ControlHeight * 0.65));
        token.StarSizeSM     = Math.Max(14, Math.Round(global.ControlHeightSM * 0.65));
        token.StarSizeLG     = Math.Max(20, Math.Round(global.ControlHeightLG * 0.65));
        token.StarHoverScale = 1.15;
    }
}
