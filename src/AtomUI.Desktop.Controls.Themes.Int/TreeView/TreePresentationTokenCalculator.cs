using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Shared Int UI presentation geometry and selection colors for TreeView, TransferTreeView, and TreeSelect.
/// Anchored to Figma Tree (1113:52835): 24/20 DIP row rhythm and distinct active BlueSelectionBg.
/// </summary>
internal static class TreePresentationTokenCalculator
{
    internal static (
        double HeaderHeight,
        Color NodeHoverBg,
        Color NodeSelectedBg,
        Color NodeSelectedColor,
        Thickness TreeItemMargin,
        Thickness TreeItemHeaderPadding,
        Thickness TreeItemHeaderMargin,
        Thickness TreeNodeSwitcherMargin,
        Thickness TreeNodeIconMargin,
        Color FilterHighlightColor)
        Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global)
    {
        var selection = context.Language.GetSelectionRecipe(global);
        var rowHeight = context.Variant.Density == DesignDensity.Compact ? 20.0 : 24.0;
        return (
            rowHeight,
            selection.HoverBackground,
            selection.ActiveBackground,
            selection.ActiveForeground,
            new Thickness(0, 0, 0, 1),
            new Thickness(global.UniformlyPaddingXS, 0),
            new Thickness(global.UniformlyMarginXXS, 0, 0, 0),
            new Thickness(0, 0, global.UniformlyPaddingXXS, 0),
            new Thickness(global.UniformlyPaddingXXS, 0, 0, 0),
            global.ColorPrimary);
    }
}
