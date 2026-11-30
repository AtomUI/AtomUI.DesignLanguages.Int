using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Shared Int UI values for <see cref="AbstractTreeViewToken"/>.
/// Extends <see cref="TreePresentationLayerTokenCalculator"/> with drag-reorder indicator thickness.
/// </summary>
public static class TreeViewTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractTreeViewToken token)
    {
        TreePresentationLayerTokenCalculator.Calculate(in context, global, token);
        token.DragIndicatorLineWidth = global.LineWidthBold;
    }
}
