using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Shared Int UI values for <see cref="AbstractDialogToken"/> (Figma Dialog 1041:54281),
/// consumed by <see cref="DialogTokenRule"/> and <see cref="MessageBoxTokenRule"/>.
/// </summary>
public static class DialogTokenCalculator
{
    public static void Calculate(
        in TokenEvaluationContext<IntToken> context,
        DesignToken global,
        AbstractDialogToken token)
    {
        var language = context.Language;
        var overlay  = language.GetOverlayRecipe(global);
        var isDark   = context.Variant.IsDark;

        // Figma Dialog (7070:146271) & Alert (3345:82978):
        // Light surface #F7F8FA (Gray 13) with #D3D5DB/#EBECF0 outline; Dark surface #2B2D30 (Gray 2) with #393B40 outline.
        var dialogSurface = isDark ? language.Gray2 : language.Gray13;
        var dialogBorder  = isDark ? language.Gray3 : Color.Parse("#D3D5DB");

        // Overlay-hosted dialogs read BoxShadows and BorderRadiusLG from target.Global (Map/Alias only).
        global.BoxShadows     = WithOutlineRing(dialogBorder, overlay.Shadow);
        global.BorderRadiusLG = overlay.CornerRadius;

        token.HeaderBg       = Colors.Transparent;
        token.HeaderFontSize = global.FontSizeHeading3;
        token.ContentBg      = dialogSurface;
        token.HeaderColor    = global.ColorTextHeading;
        token.ContentPadding = new Thickness(
            global.PaddingContentHorizontalLG, 0,
            global.PaddingContentHorizontalLG, 0);
        token.WindowContentPadding = new Thickness(
            global.PaddingContentHorizontalLG,
            global.PaddingContentVerticalLG,
            global.PaddingContentHorizontalLG,
            global.PaddingContentVerticalLG);

        token.HeaderMarginBottom     = new Thickness(0, 0, 0, global.UniformlyMarginXS);
        token.LogoSize               = global.SizeLG;
        token.CloseBtnSize           = global.ControlHeight;
        token.FooterPadding          = new Thickness(
            global.PaddingContentHorizontalLG, 0,
            global.PaddingContentHorizontalLG, global.UniformlyPaddingMD);
        token.FooterMarginTop        = new Thickness(0, global.UniformlyMarginSM, 0, 0);
        token.FooterBg               = Colors.Transparent;
        token.ButtonGroupSpacing     = global.SpacingXS;
        token.LoadingIndicatorMargin = new Thickness(0, 0, 0, global.UniformlyMargin);
    }

    public static Thickness CalculateHeaderPadding(AbstractDialogToken token, DesignToken global) =>
        new(global.PaddingContentHorizontalLG, global.UniformlyPaddingSM,
            global.PaddingContentHorizontalSM, 0);

    public static double CalculateMinimumHeight(AbstractDialogToken token, DesignToken global, Thickness headerPadding) =>
        global.ControlHeightLG + headerPadding.Top + headerPadding.Bottom + global.UniformlyMarginXS;

    internal static BoxShadows WithOutlineRing(Color borderColor, BoxShadows shadows)
    {
        var ring = new BoxShadow
        {
            OffsetX = 0,
            OffsetY = 0,
            Blur    = 0,
            Spread  = 1,
            Color   = borderColor
        };

        if (shadows.Count == 0)
        {
            return new BoxShadows(ring);
        }

        var rest = new BoxShadow[shadows.Count];
        for (var i = 0; i < shadows.Count; i++)
        {
            rest[i] = shadows[i];
        }

        return new BoxShadows(ring, rest);
    }
}
