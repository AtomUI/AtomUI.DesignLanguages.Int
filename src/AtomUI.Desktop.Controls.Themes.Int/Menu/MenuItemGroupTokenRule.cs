using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="MenuItemGroupToken"/>.
/// Anchored to Figma Context menu (7884:49935) section group header weight.
/// </summary>
[ControlTokenRule]
internal sealed class MenuItemGroupTokenRule : IControlTokenRule<IntToken, MenuItemGroupToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<MenuItemGroupToken> target)
    {
        target.Own.TitleFontWeight = FontWeight.Medium;
    }
}
