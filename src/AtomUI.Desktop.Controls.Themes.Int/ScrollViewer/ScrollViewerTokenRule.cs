using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Int UI values for <see cref="ScrollViewerToken"/> (Figma Scrollbar 2498:66606 / ComponentSet 6222:73552).
/// Uses an 8 DIP rounded pill thumb (r=4): Light #D9D9D9 -> #7B7C7D; Dark #48494B -> #595A5C.
/// </summary>
[ControlTokenRule]
internal sealed class ScrollViewerTokenRule : IControlTokenRule<IntToken, ScrollViewerToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<ScrollViewerToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.LiteModeThumbThickness   = 5;
        token.NormalModeThumbThickness = 8; // Figma Scrollbar 6222:73552 = 8px, r=4

        if (context.Variant.IsDark)
        {
            token.ThumbBg       = Color.Parse("#48494B");
            token.ThumbHoverBg  = Color.Parse("#595A5C");
            token.ThumbActiveBg = Color.Parse("#6F737A");
        }
        else
        {
            token.ThumbBg       = Color.Parse("#D9D9D9");
            token.ThumbHoverBg  = Color.Parse("#7B7C7D");
            token.ThumbActiveBg = Color.Parse("#6C707E");
        }

        token.ThumbCornerRadius          = new CornerRadius(token.NormalModeThumbThickness / 2);
        token.IndicatorThumbCornerRadius = new CornerRadius(token.LiteModeThumbThickness / 2);
        token.ScrollBarContentHPadding   = new Thickness(global.UniformlyPaddingXXS / 2, 0d);
        token.ScrollBarContentVPadding   = new Thickness(0d, global.UniformlyPaddingXXS / 2);
    }
}
