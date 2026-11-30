using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.DesignLanguages.Int;
using AtomUI.DesignLanguages.Int.Palettes;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="CountBadgeToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class CountBadgeTokenRule : IControlTokenRule<IntToken, CountBadgeToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<CountBadgeToken> target)
    {
        var token     = target.Own;
        var global    = target.Global;
        var lineWidth = global.LineWidth;
        var ink       = global.ColorWhite;
        var fill      = global.ColorError;
        var adjacent = context.Variant.IsDark ? global.ColorErrorActive : global.ColorErrorHover;

        token.IndicatorHeight   = Math.Max(16, Math.Round(global.FontHeight) + 2);
        token.IndicatorHeightSM = Math.Max(14, global.FontSize + 1);
        token.TextFontSize      = global.FontSizeSM;
        token.TextFontSizeSM    = Math.Max(10, global.FontSizeSM - 2);
        token.TextFontWeight    = FontWeight.Medium;
        target.SetIndicatorSurface(new SurfaceStateInputs(target.FromGlobal(nameof(global.ColorWhite), ink), fill),
            (palette, inputs) =>
            {
                if (!inputs.Rest.IsFixed && !ColorUtils.IsReadable(inputs.Foreground.Color, inputs.Rest.Color))
                {
                    var fitted = ColorUtils.IsReadable(inputs.Foreground.Color, adjacent)
                        ? adjacent : IntColorPalette.FitSolidBackground(inputs.Rest.Color, inputs.Foreground.Color);
                    inputs = inputs with { Rest = fitted };
                }
                return ColorContrast.UseBrandSurface(palette, inputs);
            });
        token.ShadowSize        = lineWidth;
        token.ShadowColor       = global.ColorBorderBg;
        token.TextPadding       = new Thickness(global.UniformlyPaddingXXS, 0);
        token.CornerRadius      = new CornerRadius(token.IndicatorHeight / 2);
        token.CornerRadiusSM    = new CornerRadius(token.IndicatorHeightSM / 2);
    }
}
