using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="ExpanderToken"/>.
/// Grade A desktop collapsible section styling with neutral panel headers, 4 DIP corners, and compact spacing.
/// </summary>
[ControlTokenRule]
internal sealed class ExpanderTokenRule : IControlTokenRule<IntToken, ExpanderToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<ExpanderToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.HeaderBg                 = global.ColorBgLayout;
        token.HeaderColor              = global.ColorTextHeading;
        token.HeaderFontWeight         = FontWeight.Medium;
        token.HeaderPadding            = new Thickness(global.UniformlyPaddingSM, global.UniformlyPaddingXS);
        token.HeaderPaddingSM          = new Thickness(global.UniformlyPaddingXS, global.UniformlyPaddingXXS);
        token.HeaderPaddingLG          = new Thickness(global.UniformlyPadding, global.UniformlyPaddingSM);
        token.ContentBg                = global.ColorBgContainer;
        token.ContentPadding           = new Thickness(global.UniformlyPaddingSM, global.UniformlyPaddingXS);
        token.ContentPaddingSM         = global.PaddingXS;
        token.ContentPaddingLG         = global.Padding;
        token.ExpanderBorderRadius     = global.BorderRadius;
        token.LeftExpandButtonHMargin  = new Thickness(0, 0, global.UniformlyMarginXS, 0);
        token.RightExpandButtonHMargin = new Thickness(global.UniformlyMarginXS, 0, 0, 0);
    }
}
