using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="ImageGroupPreviewerToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class ImageGroupPreviewerTokenRule : IControlTokenRule<IntToken, ImageGroupPreviewerToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<ImageGroupPreviewerToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        global.ColorTextLightSolid = global.ColorWhite;
        ImagePreviewerTokenCalculator.Calculate(in context, global, token);
    }
}
