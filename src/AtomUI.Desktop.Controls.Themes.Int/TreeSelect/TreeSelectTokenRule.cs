using AtomUI.Media;
using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="TreeSelectToken"/> (Figma Dropdown 3595:82599 and Tree 1113:52835).</summary>
[ControlTokenRule]
internal sealed class TreeSelectTokenRule : IControlTokenRule<IntToken, TreeSelectToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<TreeSelectToken> target)
    {
        var token   = target.Own;
        var global  = target.Global;
        var overlay = context.Language.GetOverlayRecipe(global);

        InputTokenCalculator.CalculateGlobal(in context, global);
        global.ColorBgElevated     = overlay.Background;
        global.BoxShadowsSecondary = overlay.Shadow;

        SelectInputTokenCalculator.Calculate(in context, global, token);
        var presentation = TreePresentationTokenCalculator.Calculate(in context, global);

        token.HeaderHeight           = presentation.HeaderHeight;
        token.NodeHoverBg            = presentation.NodeHoverBg;
        token.NodeSelectedBg         = presentation.NodeSelectedBg;
        token.NodeSelectedColor = ColorContrast.OnSurface(presentation.NodeSelectedColor,
            token.NodeSelectedBg, global.ColorBgContainer);
        token.TreeItemMargin         = presentation.TreeItemMargin;
        token.TreeItemHeaderPadding  = presentation.TreeItemHeaderPadding;
        token.TreeItemHeaderMargin   = presentation.TreeItemHeaderMargin;
        token.TreeNodeSwitcherMargin = presentation.TreeNodeSwitcherMargin;
        token.TreeNodeIconMargin     = presentation.TreeNodeIconMargin;
        token.FilterHighlightColor   = presentation.FilterHighlightColor;
        token.MinPopupWidth          = 280;
        token.PopupContentPadding    = new Thickness(global.UniformlyPaddingXXS);
    }
}
