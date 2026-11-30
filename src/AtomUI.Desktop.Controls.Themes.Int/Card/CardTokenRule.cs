using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="CardToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class CardTokenRule : IControlTokenRule<IntToken, CardToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<CardToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        var isDark = context.Variant.IsDark;

        // Crisp neutral card surface: Gray14 (#FFFFFF) in light, Gray2 (#2B2D30) in dark with 1px hairline border.
        global.ColorBgContainer = isDark ? context.Language.Gray2 : context.Language.Gray14;

        token.HeaderBg         = Colors.Transparent;
        token.HeaderFontSizeLG = global.FontSizeLG;
        token.HeaderFontSize   = global.FontSize;
        token.HeaderFontSizeSM = global.FontSizeSM;

        token.HeaderHeightLG   = global.FontHeightLG + global.UniformlyPadding * 1.5;
        token.HeaderHeight     = global.FontHeight + global.UniformlyPaddingXS * 2;
        token.HeaderHeightSM   = global.FontHeightSM + global.UniformlyPaddingXXS * 2;
        token.ActionsBg        = global.ColorBgContainer;
        token.ActionsSpacing   = global.SpacingSM;
        token.TabsMarginBottom = new Thickness(0, 0, 0, -global.UniformlyPadding - global.LineWidth);
        token.ExtraColor       = global.ColorTextSecondary;

        token.BodyPaddingLG = global.PaddingLG;
        token.BodyPadding   = global.Padding;
        token.BodyPaddingSM = global.PaddingSM;

        token.HeaderPaddingLG = new Thickness(global.UniformlyPaddingLG, 0);
        token.HeaderPadding   = new Thickness(global.UniformlyPadding, 0);
        token.HeaderPaddingSM = new Thickness(global.UniformlyPaddingSM, 0);

        token.CardShadows = new BoxShadows(
            new BoxShadow
            {
                OffsetX = 0,
                OffsetY = 2,
                Blur    = 8,
                Spread  = 0,
                Color   = isDark ? Color.FromArgb(0x52, 0, 0, 0) : Color.FromArgb(0x1C, 0, 0, 0)
            },
            [
                new BoxShadow
                {
                    OffsetX = 0,
                    OffsetY = 1,
                    Blur    = 3,
                    Spread  = 0,
                    Color   = isDark ? Color.FromArgb(0x38, 0, 0, 0) : Color.FromArgb(0x10, 0, 0, 0)
                }
            ]);
        token.RestingShadows       = Transparent(token.CardShadows);
        token.CardGridHoverShadows = token.CardShadows;

        token.CardHeadPadding     = global.Padding;
        token.CardPaddingBase     = global.PaddingLG;
        token.CardActionsIconSize = global.IconSizeSM;
        token.CardGridItemShadows = new BoxShadows();
    }

    private static BoxShadows Transparent(BoxShadows shadows)
    {
        if (shadows.Count == 0)
        {
            return shadows;
        }

        static BoxShadow Clear(BoxShadow shadow) => shadow with { Color = Colors.Transparent };
        var rest = new BoxShadow[shadows.Count - 1];
        for (var index = 1; index < shadows.Count; index++)
        {
            rest[index - 1] = Clear(shadows[index]);
        }

        return new BoxShadows(Clear(shadows[0]), rest);
    }
}
