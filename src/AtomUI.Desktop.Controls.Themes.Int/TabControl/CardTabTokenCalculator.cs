using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Shared Int UI values for <see cref="AbstractCardTabToken"/>.
/// Anchored to Figma Tab (1114:53696): neutral panel-surface inactive card tabs contrasting against active
/// <see cref="DesignToken.ColorBgContainer"/> with crisp 2 DIP gutters and compact desktop padding.
/// </summary>
public static class CardTabTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractCardTabToken token)
    {
        var lang = context.Language;

        TabTokenCalculator.Calculate(in context, global, token);

        global.ColorBgTextHover            = lang.ToolbarHoverBg;
        token.CardBg                       = global.ColorBgLayout;
        token.CardSize                     = global.ControlHeightLG;
        token.CardPadding                  = CalculateCardPadding(token, global, token.CardSize);
        token.CardPaddingSM                = new Thickness(global.UniformlyPaddingSM, global.UniformlyPaddingXXS);
        token.CardPaddingLG                = new Thickness(global.UniformlyPadding, global.UniformlyPaddingXS);
        token.VerticalItemPadding          = new Thickness(global.UniformlyPaddingXS, global.UniformlyPaddingXXS);
        token.CardGutter                   = 2;
        token.AddTabButtonMarginHorizontal = new Thickness(global.UniformlyMarginXXS, 0, 0, 0);
        token.AddTabButtonMarginVertical   = new Thickness(0, global.UniformlyMarginXXS, 0, 0);
    }

    public static Thickness CalculateCardPadding(AbstractCardTabToken token, DesignToken global, double cardSize)
    {
        var vertical = Math.Max(2, (cardSize - Math.Round(global.FontSize * global.RelativeLineHeight)) / 2 - global.LineWidth);
        return new Thickness(global.UniformlyPaddingSM, vertical);
    }
}
