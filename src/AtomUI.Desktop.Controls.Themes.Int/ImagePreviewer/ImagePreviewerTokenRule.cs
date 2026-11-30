using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="ImagePreviewerToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class ImagePreviewerTokenRule : IControlTokenRule<IntToken, ImagePreviewerToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<ImagePreviewerToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        global.ColorTextLightSolid = global.ColorWhite;
        ImagePreviewerTokenCalculator.Calculate(in context, global, token);
        token.ImagePreviewSwitchSize = global.ControlHeightLG;
    }
}
