using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="TimePickerToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class TimePickerTokenRule : IControlTokenRule<IntToken, TimePickerToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<TimePickerToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        InputTokenCalculator.CalculateGlobal(in context, global);
        TimePickerTokenCalculator.Calculate(in context, global, token);

        token.ItemWidth       = Math.Max(44, global.ControlHeightLG * 1.4);
        token.ItemHeight      = Math.Max(20, global.ControlHeight - 4);
        token.PeriodHostWidth = token.ItemWidth;
        token.ItemPadding     = default;
    }
}
