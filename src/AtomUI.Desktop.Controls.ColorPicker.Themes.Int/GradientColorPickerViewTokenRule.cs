using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI Grade B values for <see cref="GradientColorPickerViewToken"/>.</summary>
[ControlTokenRule]
internal sealed class GradientColorPickerViewTokenRule : IControlTokenRule<IntToken, GradientColorPickerViewToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<GradientColorPickerViewToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        ColorPickerViewTokenCalculator.Calculate(in context, global, token);
        token.ColorPickerHandlerSizeSM   = 12;
        token.ColorPickerPresetColorSize = 22;
        token.ColorPickerSliderTrackSize = 8;
        ColorPickerViewTokenCalculator.CalculateSliderSizes(
            token,
            global,
            token.ColorPickerHandlerSizeSM,
            token.ColorPickerPresetColorSize,
            token.ColorPickerSliderTrackSize);
    }
}
