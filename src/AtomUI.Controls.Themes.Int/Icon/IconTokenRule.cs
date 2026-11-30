using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia.Media;

namespace AtomUI.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="IconToken"/> (Grade A aligned with Figma 955:20814).</summary>
[ControlTokenRule]
internal sealed class IconTokenRule : IControlTokenRule<IntToken, IconToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<IconToken> target)
    {
        var token    = target.Own;
        var global   = target.Global;
        var language = context.Language;

        token.SecondaryStrokeColor = global.ColorIcon;
        token.SecondaryFillColor   = language.BlueAccent;
        token.FallbackColor        = global.ColorIcon;
        token.StrokeWidth          = 1.5;
        token.StrokeLineCap        = PenLineCap.Round;
        token.StrokeLineJoin       = PenLineJoin.Round;
    }
}
