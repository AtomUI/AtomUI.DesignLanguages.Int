using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="GroupBoxToken"/>.
/// Grade A anchored to Figma Group header (7985:87624): 1px <see cref="DesignToken.ColorBorderSecondary"/> hairline
/// frame with crisp SemiBold section title and desktop content padding.
/// </summary>
[ControlTokenRule]
internal sealed class GroupBoxTokenRule : IControlTokenRule<IntToken, GroupBoxToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<GroupBoxToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        global.ColorBorder = global.ColorBorderSecondary;

        token.ContentPadding = global.PaddingXS;
        token.HeaderContainerMargin = new Thickness(
            global.UniformlyMarginSM,
            global.UniformlyMarginXS,
            global.UniformlyMarginSM,
            0);
        token.HeaderContentPadding = new Thickness(global.UniformlyPaddingXXS, 0);
        token.HeaderIconMargin     = new Thickness(0, 0, global.UniformlyMarginXXS, 0);
        token.HeaderFontWeight     = FontWeight.SemiBold;
    }
}
