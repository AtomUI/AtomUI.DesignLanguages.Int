using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Int UI values for <see cref="ArrowDecoratedBoxToken"/> (Figma Popup 58:8661).
/// Provides a 1px <see cref="IntToken.PopupBorderColor"/> integrated border around arrow-anchored popovers.
/// </summary>
[ControlTokenRule]
internal sealed class ArrowDecoratedBoxTokenRule : IControlTokenRule<IntToken, ArrowDecoratedBoxToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<ArrowDecoratedBoxToken> target)
    {
        var token   = target.Own;
        var global  = target.Global;
        var overlay = context.Language.GetOverlayRecipe(global);

        token.ArrowSize              = Math.Min(12.0, global.SizePopupArrow);
        token.ArrowTipRadius         = global.BorderRadiusXS.TopLeft;
        token.ArrowBaseRadius        = global.BorderRadiusSM.TopLeft;
        token.ArrowStrokeColor       = overlay.BorderColor;
        token.ArrowStrokeThickness   = global.LineWidth;
        token.ContentBorderColor     = overlay.BorderColor;
        token.ContentBorderThickness = new Thickness(global.LineWidth);
        token.ContentPadding         = global.PaddingXS;
        token.ContentMinHeight       = global.ControlHeight;
    }
}
