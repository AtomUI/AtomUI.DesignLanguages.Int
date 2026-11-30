using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Shared Int UI values for <see cref="AbstractTransferToken"/>.
/// Grade B harmonized dual-pane desktop transfer sizing and header vertical alignment.
/// </summary>
public static class TransferTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractTransferToken token)
    {
        token.ListWidth    = 180;
        token.ListHeight   = 200;
        token.HeaderHeight = global.ControlHeightLG;
        token.HeaderPadding = new Thickness(
            global.UniformlyPaddingSM,
            Math.Max(2, Math.Ceiling((global.ControlHeightLG - global.LineWidth - global.FontHeight) / 2)));
    }
}
