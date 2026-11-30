using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI Grade B values for <see cref="GradientColorPickerToken"/>.</summary>
[ControlTokenRule]
internal sealed class GradientColorPickerTokenRule : IControlTokenRule<IntToken, GradientColorPickerToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<GradientColorPickerToken> target)
    {
        ColorPickerTokenCalculator.Calculate(in context, target.Global, target.Own);
    }
}
