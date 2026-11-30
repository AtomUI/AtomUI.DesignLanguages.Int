using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="LineEditToken"/> (Figma Input field 3622:84458).</summary>
[ControlTokenRule]
internal sealed class LineEditTokenRule : IControlTokenRule<IntToken, LineEditToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<LineEditToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        var frame  = InputTokenCalculator.CalculateFieldGlobal(in context, global);

        token.InputFontSize   = global.FontSize;
        token.InputFontSizeLG = global.FontSizeLG;
        token.InputFontSizeSM = global.FontSizeSM;
        token.TransparentOutlineBorder = frame.Transparent;
        token.BottomOutlineBorder      = frame.Bottom;
    }
}
