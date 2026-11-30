using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Int UI values for <see cref="WindowTitleBarToken"/> (Figma Main window 217:51116).
/// Uses <see cref="IntToken.Gray13"/> (Light) / <see cref="IntToken.Gray2"/> (Dark) chrome surface,
/// distinct Active/Inactive foregrounds, and 40 DIP invariant desktop title bar height.
/// </summary>
[ControlTokenRule]
internal sealed class WindowTitleBarTokenRule : IControlTokenRule<IntToken, WindowTitleBarToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<WindowTitleBarToken> target)
    {
        var token    = target.Own;
        var global   = target.Global;
        var language = context.Language;
        var isDark   = context.Variant.IsDark;

        // WindowTitleBarTheme binds Background to ColorBgContainer (Map token, not a Seed token).
        global.ColorBgContainer = isDark ? language.Gray2 : language.Gray13;

        TitleBarActionTokenCalculator.Calculate(in context, global, token);
        token.LogoAndTitleSpacing     = global.SizeUnit * 2;
        token.LogoAndLeftAddOnSpacing = global.SpacingXXS;
        token.TitleBarPadding         = new Thickness(token.LogoAndTitleSpacing * 1.8, 0);
        token.CaptionButtonIconSize   = global.IconSize;
        token.WindowsCaptionIconSize  = 11;
        token.LogoSize                = global.SizeUnit * 4;
        token.CaptionButtonPadding    = new Thickness(global.SizeUnit * 2);
        token.CaptionGroupSpacing     = global.SizeUnit * 2;

        token.Height                  = 40;
        token.HeaderHorizontalSpacing = 8;

        token.WindowsCloseButtonHoverBgColor   = Color.FromRgb(0xE8, 0x11, 0x23);
        token.WindowsCloseButtonPressedBgColor = Color.FromArgb(0xCC, 0xE8, 0x11, 0x23);
        token.WindowsCloseButtonHoverColor     = Colors.White;

        token.TitleFontSize   = 13;
        token.TitleFontWeight = FontWeight.SemiBold;
    }
}
