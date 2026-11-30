using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="QRCodeToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class QRCodeTokenRule : IControlTokenRule<IntToken, QRCodeToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<QRCodeToken> target)
    {
        var token            = target.Own;
        var global           = target.Global;
        var colorBgContainer = global.ColorBgContainer;

        token.QRCodeTextColor           = global.ColorText;
        token.QRCodeMaskBackgroundColor = Color.FromArgb(244, colorBgContainer.R, colorBgContainer.G, colorBgContainer.B);
    }
}
