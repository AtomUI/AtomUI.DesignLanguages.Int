using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Int UI values for <see cref="FlyoutHostToken"/> (Figma Popup 58:8661).
/// Arrow-decorated flyouts render their integrated 1px hairline border on <see cref="ArrowDecoratedBoxToken"/>
/// while the host supplies the crisp <see cref="IntToken.PopupShadow"/>.
/// </summary>
[ControlTokenRule]
internal sealed class FlyoutHostTokenRule : IControlTokenRule<IntToken, FlyoutHostToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<FlyoutHostToken> target)
    {
        var token   = target.Own;
        var global  = target.Global;
        var overlay = context.Language.GetOverlayRecipe(global);

        token.MarginToAnchor    = global.UniformlyMarginXXS;
        token.OverlayHostShadow = overlay.Shadow;
        token.PopupRootShadow   = overlay.Shadow;
        token.HorizontalOffset  = global.UniformlyMarginXS;
        token.VerticalOffset    = global.UniformlyMarginXS;
    }
}
