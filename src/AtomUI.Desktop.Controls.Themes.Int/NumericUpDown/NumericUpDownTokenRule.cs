using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="NumericUpDownToken"/> (Figma Input field 3622:84458).</summary>
[ControlTokenRule]
internal sealed class NumericUpDownTokenRule : IControlTokenRule<IntToken, NumericUpDownToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<NumericUpDownToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        InputTokenCalculator.CalculateGlobal(in context, global);
        ButtonSpinnerTokenCalculator.Calculate(in context, global, token);

        token.InputFontSizeSM = global.FontSizeSM;
        token.HandleBg        = global.ColorBgContainer;
        token.FilledHandleBg  = ButtonSpinnerTokenCalculator.CalculateFilledHandleBackground(token, global, token.HandleBg);
    }
}
