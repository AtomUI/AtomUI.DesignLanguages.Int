using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Shared Int UI values for <see cref="AbstractPopupCornerToken"/> (8 DIP floating overlay corners).</summary>
public static class PopupCornerTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractPopupCornerToken token)
    {
        var overlay = context.Language.GetOverlayRecipe(global);
        token.PopupCornerRadius = overlay.CornerRadius;
    }
}
