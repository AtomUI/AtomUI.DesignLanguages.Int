using AtomUI.Theme.DesignTokens;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Shared Int UI geometry for dual-input range picker arrows and active indicators.</summary>
internal static class RangePickerInputTokenCalculator
{
    internal static (Thickness ArrowMargin, double IndicatorThickness) Calculate(DesignToken global) =>
        (new Thickness(global.UniformlyMarginXS, 0), global.LineWidthBold);
}
