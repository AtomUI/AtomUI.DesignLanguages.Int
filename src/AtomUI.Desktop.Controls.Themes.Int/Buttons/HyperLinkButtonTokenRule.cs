using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="HyperLinkButtonToken"/> (Figma Link 1041:55439).</summary>
[ControlTokenRule]
internal sealed class HyperLinkButtonTokenRule : IControlTokenRule<IntToken, HyperLinkButtonToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<HyperLinkButtonToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        ButtonTokenCalculator.CalculateGlobal(in context, global);

        token.ContentFontSize     = global.FontSize;
        token.ContentFontSizeSM   = global.FontSizeSM;
        token.ContentFontSizeLG   = global.FontSizeLG;
        token.ContentLineHeight   = global.FontHeight;
        token.ContentLineHeightSM = global.FontHeightSM;
        token.ContentLineHeightLG = global.FontHeightLG;

        var lineWidth       = global.LineWidth;
        var controlHeightSM = global.ControlHeightSM;
        var controlHeight   = global.ControlHeight;
        var controlHeightLG = global.ControlHeightLG;

        token.ContentPaddingSM = new Thickness(
            Math.Max(global.ControlPaddingHorizontalSM - lineWidth, 0),
            Math.Max((controlHeightSM - token.ContentLineHeightSM) / 2.0 - lineWidth, 0));
        token.ContentPadding = new Thickness(
            Math.Max(global.PaddingContentHorizontal - lineWidth, 0),
            Math.Max((controlHeight - token.ContentLineHeight) / 2.0 - lineWidth, 0));
        token.ContentPaddingLG = new Thickness(
            Math.Max(global.PaddingContentHorizontal - lineWidth, 0),
            Math.Max((controlHeightLG - token.ContentLineHeightLG) / 2.0 - lineWidth, 0));

        token.OnlyIconSizeSM   = global.IconSizeSM;
        token.OnlyIconSize     = global.IconSize;
        token.OnlyIconSizeLG   = global.IconSizeLG;
        token.IconMargin       = new Thickness(0, 0, global.UniformlyPaddingXXS, 0);
        token.IconOnyPadding   = UniformIconPadding(controlHeight, token.ContentLineHeight, lineWidth);
        token.IconOnyPaddingLG = UniformIconPadding(controlHeightLG, token.ContentLineHeightLG, lineWidth);
        token.IconOnyPaddingSM = UniformIconPadding(controlHeightSM, token.ContentLineHeightSM, lineWidth);
    }

    private static Thickness UniformIconPadding(double height, double lineHeight, double lineWidth) =>
        new(Math.Max((height - lineHeight) / 2.0 - lineWidth, 0));
}
