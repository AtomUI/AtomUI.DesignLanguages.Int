using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="TextBoxToken"/> (Figma Input field 3622:84458).</summary>
[ControlTokenRule]
internal sealed class TextBoxTokenRule : IControlTokenRule<IntToken, TextBoxToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<TextBoxToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        InputTokenCalculator.CalculateGlobal(in context, global);

        token.ContentPadding   = global.InputPadding;
        token.ContentPaddingSM = global.InputPaddingSM;
        token.ContentPaddingLG = global.InputPaddingLG;
    }
}
