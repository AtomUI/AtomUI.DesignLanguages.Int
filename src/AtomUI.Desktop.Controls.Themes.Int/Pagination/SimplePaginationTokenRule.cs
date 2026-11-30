using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="SimplePaginationToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class SimplePaginationTokenRule : IControlTokenRule<IntToken, SimplePaginationToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<SimplePaginationToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        // Inset vertical padding for the 2px Int focus outline while preserving horizontal text padding.
        var paginationPadding = global.InputPaddingSM;
        var paginationOutline = global.ControlOutlineWidth;
        global.InputPaddingSM = new Thickness(
            paginationPadding.Left,
            Math.Max(0, paginationPadding.Top - paginationOutline),
            paginationPadding.Right,
            Math.Max(0, paginationPadding.Bottom - paginationOutline));

        PaginationTokenCalculator.Calculate(in context, global, token);
        token.ItemInputBg = global.ColorBgContainer;
    }
}
