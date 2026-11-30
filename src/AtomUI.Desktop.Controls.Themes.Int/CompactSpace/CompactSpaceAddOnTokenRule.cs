using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="CompactSpaceAddOnToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class CompactSpaceAddOnTokenRule : IControlTokenRule<IntToken, CompactSpaceAddOnToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<CompactSpaceAddOnToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        token.AddonBg        = context.Variant.IsDark ? context.Language.Gray2 : context.Language.Gray13;
        token.AddOnPadding   = new Thickness(global.ControlPaddingHorizontal, 0);
        token.AddOnPaddingSM = new Thickness(global.ControlPaddingHorizontalSM, 0);
        token.AddOnPaddingLG = new Thickness(global.UniformlyPaddingSM, 0);
    }
}
