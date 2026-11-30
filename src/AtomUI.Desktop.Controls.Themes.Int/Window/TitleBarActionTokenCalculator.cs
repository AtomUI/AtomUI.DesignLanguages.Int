using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Shared Int UI values for <see cref="AbstractTitleBarActionToken"/> (Figma Main window 217:51116),
/// clearly distinguishing Active vs Inactive window chrome surfaces and foregrounds.
/// </summary>
public static class TitleBarActionTokenCalculator
{
    public static void Calculate(
        in TokenEvaluationContext<IntToken> context,
        DesignToken global,
        AbstractTitleBarActionToken token)
    {
        var language = context.Language;
        var isDark   = context.Variant.IsDark;

        token.ActiveBgColor                = isDark ? language.Gray2 : language.Gray13;
        token.ActiveColor                  = global.ColorText;
        token.ActiveHoverBgColor           = language.ToolbarHoverBg;
        token.ActivePressedBgColor         = language.ToolbarPressedBg;
        token.CaptionButtonBackgroundInset = new Thickness(global.SizeUnit / 2);
        token.InactiveBgColor              = isDark ? language.Gray1 : language.Gray14;
        token.InactiveColor                = global.ColorTextTertiary;
        token.InactiveHoverBgColor         = language.ToolbarHoverBg;
    }

    public static CornerRadius CalculateCaptionCornerRadius(double iconSize, Thickness padding) =>
        new((iconSize + padding.Top + padding.Bottom) / 2);
}
