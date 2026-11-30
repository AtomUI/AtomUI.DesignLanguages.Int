using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI Grade B values for <see cref="ColorPickerToken"/>.</summary>
[ControlTokenRule]
internal sealed class ColorPickerTokenRule : IControlTokenRule<IntToken, ColorPickerToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<ColorPickerToken> target)
    {
        ColorPickerTokenCalculator.Calculate(in context, target.Global, target.Own);
    }
}
