using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="CollapseToken"/>.
/// Grade B harmonized accordion container with neutral panel headers, 4 DIP corners, and clean desktop density.
/// </summary>
[ControlTokenRule]
internal sealed class CollapseTokenRule : IControlTokenRule<IntToken, CollapseToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<CollapseToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.HeaderBg                  = global.ColorBgLayout;
        token.HeaderColor               = global.ColorTextHeading;
        token.HeaderActiveColor         = global.ColorTextHeading;
        token.HeaderFontWeight          = FontWeight.Medium;
        token.HeaderPadding             = new Thickness(global.UniformlyPaddingSM, global.UniformlyPaddingXS);
        token.CollapseHeaderPaddingSM   = new Thickness(global.UniformlyPaddingXS, global.UniformlyPaddingXXS);
        token.CollapseHeaderPaddingLG   = new Thickness(global.UniformlyPadding, global.UniformlyPaddingSM);
        token.ContentBg                 = global.ColorBgContainer;
        token.ContentPadding            = new Thickness(global.UniformlyPaddingSM, global.UniformlyPaddingXS);
        token.CollapseContentPaddingSM  = global.PaddingXS;
        token.CollapseContentPaddingLG  = global.Padding;
        token.CollapsePanelBorderRadius = global.BorderRadius;
        token.LeftExpandButtonMarginSM  = new Thickness(0, 0, global.UniformlyMarginXXS, 0);
        token.LeftExpandButtonMargin    = new Thickness(0, 0, global.UniformlyMarginXS, 0);
        token.LeftExpandButtonMarginLG  = new Thickness(0, 0, global.UniformlyMarginSM, 0);
        token.RightExpandButtonMarginSM = new Thickness(global.UniformlyMarginXXS, 0, 0, 0);
        token.RightExpandButtonMargin   = new Thickness(global.UniformlyMarginXS, 0, 0, 0);
        token.RightExpandButtonMarginLG = new Thickness(global.UniformlyMarginSM, 0, 0, 0);
    }
}
