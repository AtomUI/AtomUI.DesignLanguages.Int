using AtomUI.DesignLanguages.Int;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Int UI values for <see cref="SliderToken"/> (Grade B harmonized with Int primary accent and 2px focus ring).
/// </summary>
[ControlTokenRule]
internal sealed class SliderTokenRule : IControlTokenRule<IntToken, SliderToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<SliderToken> target)
    {
        var token    = target.Own;
        var global   = target.Global;
        var language = context.Language;
        var isDark   = context.Variant.IsDark;

        var increaseThumbWidth   = 1.0;
        var controlSize          = 10.0;
        var controlSizeHover     = 12.0;
        var handleLineWidth      = global.LineWidth + increaseThumbWidth;
        var handleLineWidthHover = global.LineWidth + increaseThumbWidth * 1.5;

        token.SliderTrackSize                 = controlSizeHover;
        token.RailSize                        = 4;
        token.MarkSize                        = 8;
        token.ThumbCircleSize                 = controlSize;
        token.ThumbCircleSizeHover            = controlSizeHover;
        token.ThumbCircleBorderThickness      = new Thickness(handleLineWidth);
        token.ThumbCircleBorderThicknessHover = new Thickness(handleLineWidthHover);
        token.ThumbCornerRadius               = null;

        token.RailBg       = isDark ? language.Gray4 : language.Gray11;
        token.RailHoverBg  = isDark ? language.Gray5 : language.Gray10;
        token.TrackBg = ColorContrast.OnSurface(global.ColorPrimary,
            token.RailBg, global.ColorBgContainer, ColorContrast.Indicator);
        token.TrackHoverBg = ColorContrast.OnSurface(global.ColorPrimaryHover,
            token.RailHoverBg, global.ColorBgContainer, ColorContrast.Indicator);

        token.MarkBorderColor       = global.ColorBorder;
        token.MarkBorderColorHover  = global.ColorPrimaryHover;
        token.MarkBorderColorActive = global.ColorPrimary;

        token.ThumbCircleBorderColor         = global.ColorPrimary;
        token.ThumbCircleBorderHoverColor    = global.ColorPrimaryHover;
        token.ThumbCircleBorderActiveColor   = global.ColorPrimaryActive;
        token.ThumbCircleBorderColorDisabled = ColorUtils.OnBackground(global.ColorTextDisabled, global.ColorBgContainer);
        token.TrackBgDisabled                = global.ColorBgContainerDisabled;

        var trackCrossSize = token.ThumbCircleSizeHover;
        var crossPad       = Math.Max(0, (global.ControlHeight - trackCrossSize) / 2.0);
        token.SliderPaddingHorizontal = new Thickness(trackCrossSize / 2.0, crossPad);
        token.SliderPaddingVertical   = new Thickness(crossPad, trackCrossSize / 2.0);
        token.MarginPartWithMark      = new Thickness(0, 0, 0, Math.Max(16, global.ControlHeightLG - controlSize));

        var focus = language.FocusOutlineColor;
        token.ThumbBg                    = global.ColorBgContainer;
        token.ThumbOutlineColor          = Color.FromArgb(0x45, focus.R, focus.G, focus.B);
        token.ThumbOutlineThickness      = new Thickness(language.FocusOutlineWidth);
        token.ThumbHoverOutlineThickness = token.ThumbOutlineThickness;
        token.ThumbSize                  = token.ThumbCircleSizeHover
                                         + token.ThumbCircleBorderThicknessHover.Left * 2.0
                                         + token.ThumbOutlineThickness.Left * 2.0;
    }
}
