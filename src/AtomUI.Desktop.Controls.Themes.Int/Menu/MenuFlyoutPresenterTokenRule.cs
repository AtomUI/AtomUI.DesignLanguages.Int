using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="MenuFlyoutPresenterToken"/>.
/// Grade A anchored to Figma Context menu (7884:49935) with 1px <see cref="IntToken.PopupBorderColor"/> frame
/// and <see cref="IntToken.PopupShadow"/> elevation.
/// </summary>
[ControlTokenRule]
internal sealed class MenuFlyoutPresenterTokenRule : IControlTokenRule<IntToken, MenuFlyoutPresenterToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<MenuFlyoutPresenterToken> target)
    {
        var token   = target.Own;
        var global  = target.Global;
        var overlay = context.Language.GetOverlayRecipe(global);

        MenuPopupTokenCalculator.Calculate(in context, global, token);
        token.MenuPopupBorderColor     = overlay.BorderColor;
        token.MenuPopupBorderThickness = new Thickness(global.LineWidth);
    }
}
