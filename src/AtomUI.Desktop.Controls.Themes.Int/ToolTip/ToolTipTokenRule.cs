using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Int UI values for <see cref="ToolTipToken"/> (Figma Tooltip 459:39930 / ComponentSet 5388:81364).
/// Uses #27282E (Light/Gray/Gray 2) in Light mode and #393B40 (Dark/Gray/Gray 3) in Dark mode,
/// with crisp white text and 8px padding.
/// </summary>
[ControlTokenRule]
internal sealed class ToolTipTokenRule : IControlTokenRule<IntToken, ToolTipToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<ToolTipToken> target)
    {
        var token    = target.Own;
        var global   = target.Global;
        var language = context.Language;
        var overlay  = language.GetOverlayRecipe(global);
        var isDark   = context.Variant.IsDark;

        token.ToolTipMaxWidth      = 260;
        token.ToolTipFontSize      = global.FontSize;
        token.ToolTipMinHeight     = global.ControlHeight;
        token.ToolTipBackground    = isDark ? language.Gray3 : Color.Parse("#27282E");
        token.ToolTipColor         = Colors.White;
        token.ToolTipCornerRadius  = global.BorderRadius;
        token.ContentPadding       = new Thickness(8, 8);
        token.MotionDuration       = global.MotionDurationFast;
        token.ToolTipShadows       = isDark
            ? DialogTokenCalculator.WithOutlineRing(language.Gray5, overlay.Shadow)
            : overlay.Shadow;
        token.MarginToAnchor       = 4;
        token.ArrowSize            = 10;
        token.ArrowTipRadius       = global.BorderRadiusXS.TopLeft;
        token.ArrowBaseRadius      = global.BorderRadiusXS.TopLeft;
        token.ArrowStrokeThickness = isDark ? 1 : 0;
    }
}
