using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="TabControlToken"/>.
/// Grade A anchored to Figma Tab (1114:53696): 3px active blue underline bar and desktop tab spacing.
/// </summary>
[ControlTokenRule]
internal sealed class TabControlTokenRule : IControlTokenRule<IntToken, TabControlToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<TabControlToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        LineTabTokenCalculator.Calculate(in context, global, token);
        token.MenuEdgeThickness   = global.ControlHeight;
        token.TabAndContentGutter = global.UniformlyMarginXS;
        token.HorizontalMargin    = new Thickness(0, 0, global.UniformlyMarginSM, 0);
    }
}
