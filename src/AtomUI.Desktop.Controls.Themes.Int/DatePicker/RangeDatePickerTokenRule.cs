using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="RangeDatePickerToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class RangeDatePickerTokenRule : IControlTokenRule<IntToken, RangeDatePickerToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<RangeDatePickerToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        InputTokenCalculator.CalculateGlobal(in context, global);
        DatePickerTokenCalculator.Calculate(in context, global, token);

        token.ItemWidth       = Math.Max(44, global.ControlHeightLG * 1.4);
        token.ItemHeight      = Math.Max(20, global.ControlHeight - 4);
        token.PeriodHostWidth = token.ItemWidth;
        token.ItemPadding     = TimeViewTokenCalculator.CalculateTimeItemPadding(token.ItemWidth, token.ItemHeight);

        var range = RangePickerInputTokenCalculator.Calculate(global);
        token.RangePickerArrowMargin        = range.ArrowMargin;
        token.RangePickerIndicatorThickness = range.IndicatorThickness;
        token.RangePanelSpacing             = 16;
    }
}
