using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Int UI values for <see cref="ProgressBarToken"/> (Figma Progress bar 8075:77809).
/// Features a 4 DIP thin rounded capsule track with crisp primary accent fill.
/// </summary>
[ControlTokenRule]
internal sealed class ProgressBarTokenRule : IControlTokenRule<IntToken, ProgressBarToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<ProgressBarToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        LineProgressTokenCalculator.Calculate(in context, global, token);
        token.LineBorderRadius             = new CornerRadius(100);
        token.LineStrokeThicknessLG        = 6;
        token.LineStrokeThickness          = 4;
        token.LineStrokeThicknessSM        = 3;
        token.LineProgressPadding          = global.UniformlyPaddingXXS / 2;
        token.InnerLabelColor              = global.ColorTextLabel;
        token.InnerLabelEmptyOpacity       = 1;
        token.ProgressActiveMotionDuration = TimeSpan.FromSeconds(2.0);
    }
}
