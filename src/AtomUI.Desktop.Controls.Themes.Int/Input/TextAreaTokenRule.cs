using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="TextAreaToken"/> (Figma Input field 3622:84458).</summary>
[ControlTokenRule]
internal sealed class TextAreaTokenRule : IControlTokenRule<IntToken, TextAreaToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<TextAreaToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        var frame  = InputTokenCalculator.CalculateFieldGlobal(in context, global);

        token.ResizeIndicatorLineColor = global.ColorTextTertiary;
        token.ResizeHandleSize         = global.SizeXS;

        var lineWidth = global.LineWidth;
        token.RightAddOnPadding    = new Thickness(0, 0, Math.Max(global.ControlPaddingHorizontal - lineWidth, 0), 0);
        token.RightAddOnPaddingSM  = new Thickness(0, 0, Math.Max(global.ControlPaddingHorizontalSM - lineWidth, 0), 0);
        token.RightAddOnPaddingLG  = new Thickness(0, 0, Math.Max(global.ControlPaddingHorizontal - lineWidth, 0), 0);
        token.LeftInnerAddOnMargin = new Thickness(0, 0, global.UniformlyMarginXXS, 0);
        token.TransparentOutlineBorder = frame.Transparent;
        token.BottomOutlineBorder      = frame.Bottom;
    }
}
