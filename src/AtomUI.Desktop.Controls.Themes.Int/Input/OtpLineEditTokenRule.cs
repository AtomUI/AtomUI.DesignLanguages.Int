using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="OtpLineEditToken"/> (Grade B harmonized with Input field 3622:84458).</summary>
[ControlTokenRule]
internal sealed class OtpLineEditTokenRule : IControlTokenRule<IntToken, OtpLineEditToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<OtpLineEditToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        InputTokenCalculator.CalculateGlobal(in context, global);

        token.CellWidth   = global.ControlHeight;
        token.CellWidthLG = global.ControlHeightLG;
        token.CellWidthSM = global.ControlHeightSM;
        token.CellGap     = global.UniformlyPaddingXS;
        token.JoinCells   = false;
    }
}
