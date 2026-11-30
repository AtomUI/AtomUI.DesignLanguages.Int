using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Int UI values for <see cref="PopupToken"/> (Figma Popup 58:8661).
/// Uses 8 DIP floating corners, 1px hairline <see cref="IntToken.PopupBorderColor"/> ring, and <see cref="IntToken.PopupShadow"/>.
/// </summary>
[ControlTokenRule]
internal sealed class PopupTokenRule : IControlTokenRule<IntToken, PopupToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<PopupToken> target)
    {
        var token   = target.Own;
        var global  = target.Global;
        var overlay = context.Language.GetOverlayRecipe(global);

        PopupCornerTokenCalculator.Calculate(in context, global, token);

        var popupShadows        = DialogTokenCalculator.WithOutlineRing(overlay.BorderColor, overlay.Shadow);
        token.OverlayHostShadow = popupShadows;
        token.PopupRootShadow   = popupShadows;
        token.MarginToAnchor    = global.UniformlyMarginXXS;
    }
}
