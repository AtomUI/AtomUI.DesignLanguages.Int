using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="TreeViewToken"/>.
/// Grade A anchored to Figma Tree (1113:52835): 24/20 DIP row height, active <see cref="IntToken.BlueSelectionBg"/>
/// vs inactive <see cref="IntToken.BlueSelectionInactiveBg"/> selection, and unified directory-node selection fill.
/// </summary>
[ControlTokenRule]
internal sealed class TreeViewTokenRule : IControlTokenRule<IntToken, TreeViewToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<TreeViewToken> target)
    {
        var token     = target.Own;
        var global    = target.Global;
        var selection = context.Language.GetSelectionRecipe(global);

        TreeViewTokenCalculator.Calculate(in context, global, token);
        token.DirectoryNodeSelectedBg    = selection.ActiveBackground;
        token.DirectoryNodeSelectedColor = selection.ActiveForeground;
    }
}
