using AtomUI.DesignLanguages.Int;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="TagToken"/> (Grade B harmonized, Figma 3458:80872).</summary>
[ControlTokenRule]
internal sealed class TagTokenRule : IControlTokenRule<IntToken, TagToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<TagToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        TagTokenCalculator.Calculate(in context, global, token);

        token.TagCloseIconSize  = global.IconSizeXS;
        token.DefaultBg         = context.Variant.IsDark ? context.Language.Gray3 : context.Language.Gray13;
        token.DefaultColor      = global.ColorText;
        token.FilledStatusSolid = false;
        token.SuccessColor      = global.ColorSuccess;
        token.InfoColor         = global.ColorInfo;
        token.WarningColor      = global.ColorWarning;
        token.ErrorColor        = global.ColorError;
        var solidText = ColorUtils.IsBright(global.ColorBgSolid, Colors.White)
            ? context.Language.Gray1
            : Colors.White;
        token.SolidTextColor = ColorContrast.OnSolid(solidText, global.ColorBgSolid, global.ColorBgContainer);
    }
}
