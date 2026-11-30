using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Shared Int UI button global and own token calculator for Button, DropdownButton, SubmitButton, and ResetButton.
/// Aligns SM/slim height to <see cref="IntToken.SlimControlHeight"/> (24/22 DIP), 4 DIP outline corners,
/// and 2px <see cref="IntToken.FocusOutlineColor"/> keyboard focus ring.
/// </summary>
internal static class ButtonTokenCalculator
{
    public static void CalculateGlobal(in TokenEvaluationContext<IntToken> context, DesignToken global)
    {
        var language = context.Language;
        var isDark   = context.Variant.IsDark;
        var radius   = language.ControlOutlineRadius;

        global.BorderRadiusMD           = new CornerRadius(radius);
        global.BorderRadiusLG           = new CornerRadius(radius);
        global.BorderRadiusSM           = new CornerRadius(radius); // Figma Slim Button (6517:82733) uses 4px radius
        global.ControlHeightSM          = language.SlimControlHeight;
        global.ColorFocusBorder         = language.FocusOutlineColor;
        global.LineWidthFocus           = language.FocusOutlineWidth;
        global.ControlOutlineWidth      = language.FocusOutlineWidth;
        // Figma Button Disabled (146:52009): Light fill #EBECF0 / text #A8ADBD; Dark fill #4E5157 / text #868A91
        global.ColorBgContainerDisabled = isDark ? language.Gray5 : Color.Parse("#EBECF0");
        global.ColorTextDisabled        = isDark ? language.Gray8 : Color.Parse("#A8ADBD");
    }

    public static void CalculateGeometryMetrics(DesignToken global, AbstractButtonGeometryToken token)
    {
        token.ContentFontSize   = global.FontSize;
        token.ContentLineHeight = global.FontHeight;
        token.ContentPadding    = ButtonGeometryTokenCalculator.CalculateContentPadding(token, global, token.ContentLineHeight, CustomizableSizeType.Middle);
        token.IconOnyPadding    = ButtonGeometryTokenCalculator.CalculateIconPadding(token, global, token.ContentLineHeight, CustomizableSizeType.Middle);

        token.ContentFontSizeSM   = global.FontSizeSM;
        token.ContentLineHeightSM = global.FontHeightSM;
        token.ContentPaddingSM    = ButtonGeometryTokenCalculator.CalculateContentPadding(token, global, token.ContentLineHeightSM, CustomizableSizeType.Small);
        token.IconOnyPaddingSM    = ButtonGeometryTokenCalculator.CalculateIconPadding(token, global, token.ContentLineHeightSM, CustomizableSizeType.Small);

        token.ContentFontSizeLG   = global.FontSizeLG;
        token.ContentLineHeightLG = global.FontHeightLG;
        token.ContentPaddingLG    = ButtonGeometryTokenCalculator.CalculateContentPadding(token, global, token.ContentLineHeightLG, CustomizableSizeType.Large);
        token.IconOnyPaddingLG    = ButtonGeometryTokenCalculator.CalculateIconPadding(token, global, token.ContentLineHeightLG, CustomizableSizeType.Large);

        token.CirclePadding = new Thickness(token.ContentPaddingSM.Left / 2.0);
    }

    public static void CalculateOwn(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractButtonGeometryToken token)
    {
        var language = context.Language;
        var isDark   = context.Variant.IsDark;

        token.DefaultBg                = language.ButtonSecondaryBg;
        token.DefaultHoverBg           = language.ButtonSecondaryBg;
        token.DefaultActiveBg          = isDark ? language.Gray2 : language.Gray13; // Figma Button Pressed: Light #F7F8FA, Dark #2B2D30
        token.DefaultBorderColor       = language.ButtonSecondaryBorder;
        token.DefaultHoverBorderColor  = language.ButtonSecondaryHoverBorder;
        token.DefaultActiveBorderColor = isDark ? language.Gray7 : Color.Parse("#818594"); // Figma Light/Gray/Gray 7, Dark/Gray/Gray 7
        token.DefaultColor             = global.ColorText;
        token.DefaultHoverColor        = isDark ? Color.Parse("#F0F1F2") : global.ColorText; // Dark/Gray/Gray 13 on hover/press
        token.DefaultActiveColor       = isDark ? Color.Parse("#F0F1F2") : global.ColorText;

        token.DefaultShadow        = default;
        token.PrimaryShadow        = default;
        token.DangerShadow         = default;
        token.UnderlineLinkOnHover = true;
        token.UnderlineLinkAtRest  = false;
    }
}
