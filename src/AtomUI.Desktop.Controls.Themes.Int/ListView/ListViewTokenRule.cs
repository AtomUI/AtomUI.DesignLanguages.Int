using AtomUI.Media;
using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="ListViewToken"/>.
/// Grade A anchored to Figma Tree/List (1113:52835) via <see cref="ListViewTokenCalculator"/>.
/// </summary>
[ControlTokenRule]
internal sealed class ListViewTokenRule : IControlTokenRule<IntToken, ListViewToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<ListViewToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        ListViewTokenCalculator.Calculate(in context, global, token);
        token.GroupHeaderPadding         = new Thickness(global.UniformlyPaddingXS, global.UniformlyPaddingXXS);
        token.SelectedIndicatorMargin    = new Thickness(global.UniformlyMarginXXS, 0, 0, 0);
        token.ItemSelectedIndicatorColor = ColorContrast.OnSurface(global.ColorPrimary,
            token.ItemSelectedBgColor, global.ColorBgContainer, ColorContrast.Indicator);
        token.PaginationMargin           = new Thickness(0, global.UniformlyMarginXS);
    }
}
