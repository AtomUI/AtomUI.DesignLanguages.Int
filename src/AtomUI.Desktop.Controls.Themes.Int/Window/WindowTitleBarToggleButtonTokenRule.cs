using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="WindowTitleBarToggleButtonToken"/> (Figma Main window 217:51116).</summary>
[ControlTokenRule]
internal sealed class WindowTitleBarToggleButtonTokenRule : IControlTokenRule<IntToken, WindowTitleBarToggleButtonToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<WindowTitleBarToggleButtonToken> target)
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
