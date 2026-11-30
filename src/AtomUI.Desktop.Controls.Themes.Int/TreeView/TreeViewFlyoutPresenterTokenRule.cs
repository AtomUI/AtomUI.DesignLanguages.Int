using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="TreeViewFlyoutPresenterToken"/>.
/// Anchored to Figma Popup (58:8661) and Tree (1113:52835): 8 DIP overlay corners via
/// <see cref="PopupCornerTokenCalculator"/>, elevated surface, and 4–6 DIP content padding.
/// </summary>
[ControlTokenRule]
internal sealed class TreeViewFlyoutPresenterTokenRule : IControlTokenRule<IntToken, TreeViewFlyoutPresenterToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<TreeViewFlyoutPresenterToken> target)
    {
        var token     = target.Own;
        var global    = target.Global;
        var overlay   = context.Language.GetOverlayRecipe(global);
        var isCompact = context.Variant.Density == DesignDensity.Compact;

        PopupCornerTokenCalculator.Calculate(in context, global, token);
        token.PopupMinWidth       = 140;
        token.PopupMaxWidth       = 800;
        token.PopupMinHeight      = global.ControlHeightSM * 3;
        token.PopupMaxHeight      = global.ControlHeightSM * 24;
        token.PopupContentPadding = new Thickness(isCompact ? 4 : 6);
        token.PopupBgColor        = overlay.Background;
    }
}
