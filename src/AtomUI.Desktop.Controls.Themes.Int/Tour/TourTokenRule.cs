using AtomUI.DesignLanguages.Int;
using AtomUI.DesignLanguages.Int.Palettes;
using AtomUI.Media;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="TourToken"/> (Grade B harmonized with Int overlay recipe).</summary>
[ControlTokenRule]
internal sealed class TourTokenRule : IControlTokenRule<IntToken, TourToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<TourToken> target)
    {
        var token   = target.Own;
        var global  = target.Global;
        var overlay = context.Language.GetOverlayRecipe(global);

        token.CloseBtnSize          = global.FontSize * global.RelativeLineHeight;
        // The primary tour reverses its panel colors on the next action.
        global.ColorWhite          = global.ColorTextLightSolid;
        var prevTint = ColorUtils.OnBackground(global.ColorTextLightSolid.SetAlphaF(0.15), global.ColorPrimary);
        var nextTint = ColorUtils.OnBackground(global.ColorPrimary.SetAlphaF(0.10), global.ColorWhite);
        token.PrimaryPrevBtnBg      = IntColorPalette.FitSolidBackground(prevTint, global.ColorTextLightSolid);
        token.PrimaryNextBtnHoverBg = IntColorPalette.FitSolidBackground(nextTint, global.ColorPrimary);
        token.IndicatorSize         = 6;
        token.TourBorderRadius      = overlay.CornerRadius;
        token.TourViewMinWidth      = 200;
        token.TourViewMinHeight     = 120;
        token.HeaderColor           = global.ColorTextHeading;
        token.PopupMarginToAnchor   = global.SpacingXXS;
    }
}
