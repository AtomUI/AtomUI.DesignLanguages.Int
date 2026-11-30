using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Int UI values for <see cref="AlertToken"/> (Figma Alert 3342:79586 &amp; Banner 3346:81444).
/// Pairs the four global semantic soft tints (<c>ColorInfoBg</c>/<c>ColorSuccessBg</c>/<c>ColorWarningBg</c>/<c>ColorErrorBg</c>)
/// and hairline borders with crisp icon rhythm and readable foreground text.
/// </summary>
[ControlTokenRule]
internal sealed class AlertTokenRule : IControlTokenRule<IntToken, AlertToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<AlertToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.DefaultPadding            = new Thickness(12, global.PaddingContentVertical);
        token.WithDescriptionPadding    = new Thickness(global.UniformlyPadding, global.UniformlyPaddingSM);
        token.IconDefaultMargin         = new Thickness(0, 0, global.UniformlyMarginXS, 0);
        token.IconWithDescriptionMargin = new Thickness(0, 0, global.UniformlyMarginSM, 0);
        token.ExtraElementMargin        = new Thickness(global.UniformlyMarginXS, 0, 0, 0);
        token.DescriptionLabelMargin    = new Thickness(0, global.UniformlyMarginXXS, 0, 0);

        token.CloseIconSize           = global.FontSizeIcon;
        token.DefaultIconSize         = global.IconSize;
        token.WithDescriptionIconSize = global.IconSizeLG;

        token.TextFontWeight      = FontWeight.Normal;
        token.InfoMessageColor    = global.ColorText;
        token.SuccessMessageColor = global.ColorText;
        token.WarningMessageColor = global.ColorText;
        token.ErrorMessageColor   = global.ColorText;

        token.InfoIconColor    = global.ColorInfo;
        token.SuccessIconColor = global.ColorSuccess;
        token.WarningIconColor = global.ColorWarning;
        token.ErrorIconColor   = global.ColorError;
    }
}
