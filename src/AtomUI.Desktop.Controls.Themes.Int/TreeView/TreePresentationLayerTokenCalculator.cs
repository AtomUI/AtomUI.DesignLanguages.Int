using AtomUI.Media;
using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Shared Int UI values for <see cref="AbstractTreePresentationToken"/>.
/// Delegates to <see cref="TreePresentationTokenCalculator"/> (Figma Tree 1113:52835: 24/20 DIP row rhythm
/// and <see cref="IntToken.BlueSelectionBg"/> active selection).
/// </summary>
public static class TreePresentationLayerTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractTreePresentationToken token)
    {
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
    }
}
