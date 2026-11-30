using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Int UI values for <see cref="WindowToken"/> (Figma Main window 217:51116).
/// Keeps the 40 DIP main title bar height invariant across densities and aligns frame borders with Active/Inactive chrome.
/// </summary>
[ControlTokenRule]
internal sealed class WindowTokenRule : IControlTokenRule<IntToken, WindowToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<WindowToken> target)
    {
        var token    = target.Own;
        var global   = target.Global;
        var language = context.Language;
        var isDark   = context.Variant.IsDark;

        token.DefaultBackground        = global.ColorBgContainer;
        token.DefaultForeground        = global.ColorText;
        token.CornerRadius             = new CornerRadius(10);
        token.SystemBarColor           = new SolidColorBrush(isDark ? language.Gray2 : language.Gray13);
        token.TitleBarHeight           = 40;
        token.FrameBorderActive        = isDark ? language.Gray5 : Color.FromArgb(0xA8, 0x26, 0x26, 0x26);
        token.FrameBorderInactive      = isDark ? language.Gray3 : Color.FromArgb(0x64, 0x26, 0x26, 0x26);
        token.FrameShadows             = global.WindowFrameShadows;
        token.FullscreenPopoverShadows = language.PopupShadow;
    }
}
