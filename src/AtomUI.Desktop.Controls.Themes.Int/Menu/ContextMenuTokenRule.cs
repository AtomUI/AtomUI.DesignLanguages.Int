using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="ContextMenuToken"/>.
/// Grade A anchored to Figma Context menu (7884:49935) via <see cref="MenuPopupTokenCalculator"/>.
/// </summary>
[ControlTokenRule]
internal sealed class ContextMenuTokenRule : IControlTokenRule<IntToken, ContextMenuToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<ContextMenuToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        MenuPopupTokenCalculator.Calculate(in context, global, token);
        token.ContextMenuOffsetX = global.SpacingXXS;
        token.ContextMenuOffsetY = global.SpacingXXS;
    }
}
