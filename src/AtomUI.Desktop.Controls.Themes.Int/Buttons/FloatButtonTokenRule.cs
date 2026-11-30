using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="FloatButtonToken"/> (Grade B harmonized with Int overlays and buttons).</summary>
[ControlTokenRule]
internal sealed class FloatButtonTokenRule : IControlTokenRule<IntToken, FloatButtonToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<FloatButtonToken> target)
    {
        var token    = target.Own;
        var global   = target.Global;
        var language = context.Language;
        var overlay  = language.GetOverlayRecipe(global);

        global.ColorBorder    = language.ButtonSecondaryBorder;
        global.BorderRadiusMD = new CornerRadius(language.ControlOutlineRadius);
        global.BorderRadiusLG = overlay.CornerRadius;

        token.HasOutline                   = true;
        token.OutlineOnlyShadow            = false;
        token.CapsuleDescription           = false;
        token.UppercaseDescription         = false;
        token.DescriptionWeight            = FontWeight.Normal;
        token.OutlineDescriptionLineHeight = Math.Ceiling(global.FontSize * 1.2);
        token.FloatButtonShadows           = overlay.Shadow;
        token.DefaultBg                    = overlay.Background;
        token.DefaultHoverBg               = language.ToolbarHoverBg;
        token.DefaultActiveBg              = language.ToolbarPressedBg;
        token.DefaultIconColor             = global.ColorText;
        token.PrimaryColor                 = global.ColorTextLightSolid;
        token.FloatButtonIconSize          = global.IconSizeLG;
        token.FloatButtonSize              = Math.Max(36, global.ControlHeightLG + 4);
        token.DescriptionLineHeight        = global.FontSizeSM * 1.2;
        token.FloatOffsetX                 = global.UniformlyMargin;
        token.FloatOffsetY                 = global.UniformlyMargin;
    }
}
