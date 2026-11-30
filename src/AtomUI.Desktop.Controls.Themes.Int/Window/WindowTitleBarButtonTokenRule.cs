using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="WindowTitleBarButtonToken"/> (Figma Main window 217:51116).</summary>
[ControlTokenRule]
internal sealed class WindowTitleBarButtonTokenRule : IControlTokenRule<IntToken, WindowTitleBarButtonToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<WindowTitleBarButtonToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        TitleBarActionTokenCalculator.Calculate(in context, global, token);
        token.CaptionButtonIconSize     = global.IconSize;
        token.CaptionButtonPadding      = new Thickness(global.SizeUnit * 2);
        token.CaptionButtonCornerRadius = TitleBarActionTokenCalculator.CalculateCaptionCornerRadius(
            token.CaptionButtonIconSize,
            token.CaptionButtonPadding);
    }
}
