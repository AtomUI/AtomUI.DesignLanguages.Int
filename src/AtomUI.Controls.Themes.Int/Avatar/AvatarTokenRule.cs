using AtomUI.DesignLanguages.Int;
using AtomUI.DesignLanguages.Int.Palettes;
using AtomUI.Theme.Languages;

namespace AtomUI.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="AvatarToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class AvatarTokenRule : IControlTokenRule<IntToken, AvatarToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<AvatarToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.ContainerSize    = global.ControlHeight;
        token.ContainerSizeLG  = global.ControlHeightLG;
        token.ContainerSizeSM  = global.ControlHeightSM;
        token.TextFontSize     = global.FontSize;
        token.TextFontSizeLG   = global.FontSizeHeading2;
        token.TextFontSizeSM   = global.FontSizeSM;
        token.GroupBorderColor = global.ColorBorderBg;
        token.AvatarBg         = context.Variant.IsDark ? context.Language.Gray5 : context.Language.Gray9;
        token.AvatarColor      = IntColorPalette.SelectReadableOnSolid(token.AvatarBg);
    }
}
