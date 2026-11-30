using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="DescriptionsToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class DescriptionsTokenRule : IControlTokenRule<IntToken, DescriptionsToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<DescriptionsToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.LabelBg       = context.Variant.IsDark ? context.Language.Gray2 : context.Language.Gray13;
        token.LabelColor    = global.ColorTextSecondary;
        token.TitleColor    = global.ColorText;
        token.ContentColor  = global.ColorText;
        token.ExtraColor    = global.ColorTextSecondary;
        token.HeaderMargin  = new Thickness(0, 0, 0, global.UniformlyMarginSM);
        token.ItemPaddingLG = new Thickness(global.UniformlyPadding, global.UniformlyPaddingSM);
        token.ItemPadding   = new Thickness(global.UniformlyPadding, global.UniformlyPaddingXS);
        token.ItemPaddingSM = new Thickness(global.UniformlyPaddingSM, global.UniformlyPaddingXXS);
        token.ColonMargin   = new Thickness(global.UniformlyMarginXXS / 2, 0, global.UniformlyMarginXS, 0);
    }
}
