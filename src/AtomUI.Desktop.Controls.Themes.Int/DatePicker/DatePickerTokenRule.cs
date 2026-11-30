using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="DatePickerToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class DatePickerTokenRule : IControlTokenRule<IntToken, DatePickerToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<DatePickerToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        InputTokenCalculator.CalculateGlobal(in context, global);
        DatePickerTokenCalculator.Calculate(in context, global, token);

        token.HeaderBorderThickness = new Thickness(0, 0, 0, global.LineWidth);
        token.ItemWidth             = Math.Max(44, global.ControlHeightLG * 1.4);
        token.ItemHeight            = Math.Max(20, global.ControlHeight - 4);
        token.PeriodHostWidth       = token.ItemWidth;
        token.ItemPadding           = TimeViewTokenCalculator.CalculateTimeItemPadding(token.ItemWidth, token.ItemHeight);
    }
}
