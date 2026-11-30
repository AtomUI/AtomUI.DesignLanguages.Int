using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="MentionsToken"/> (Grade B harmonized with Input field and Dropdown).</summary>
[ControlTokenRule]
internal sealed class MentionsTokenRule : IControlTokenRule<IntToken, MentionsToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<MentionsToken> target)
    {
        var token     = target.Own;
        var global    = target.Global;
        var selection = context.Language.GetSelectionRecipe(global);
        var overlay   = context.Language.GetOverlayRecipe(global);

        InputTokenCalculator.CalculateGlobal(in context, global);
        global.ColorBgElevated     = overlay.Background;
        global.BoxShadowsSecondary = overlay.Shadow;

        token.OptionHeight        = context.Variant.Density == DesignDensity.Compact ? 20.0 : 24.0;
        token.PopupContentPadding = new Thickness(global.UniformlyPaddingXXS);
        token.MinPopupWidth       = 140;
        token.OptionColor         = global.ColorText;
        token.OptionSelectedColor = selection.ActiveForeground;
    }
}
