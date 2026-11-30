using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="ButtonSpinnerToken"/> (Figma Input field 3622:84458).</summary>
[ControlTokenRule]
internal sealed class ButtonSpinnerTokenRule : IControlTokenRule<IntToken, ButtonSpinnerToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<ButtonSpinnerToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        InputTokenCalculator.CalculateGlobal(in context, global);
        ButtonSpinnerTokenCalculator.Calculate(in context, global, token);

        token.ControlWidth   = 90;
        token.HandleBg       = global.ColorBgContainer;
        token.FilledHandleBg = ButtonSpinnerTokenCalculator.CalculateFilledHandleBackground(token, global, token.HandleBg);
    }
}
