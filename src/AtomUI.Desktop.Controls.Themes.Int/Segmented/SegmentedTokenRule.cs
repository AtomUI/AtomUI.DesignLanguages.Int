using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Int UI values for <see cref="SegmentedToken"/> (Figma Segmented 7879:68072).
/// Subtle recessed tray with crisp elevated active segment surface.
/// </summary>
[ControlTokenRule]
internal sealed class SegmentedTokenRule : IControlTokenRule<IntToken, SegmentedToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<SegmentedToken> target)
    {
        var token    = target.Own;
        var global   = target.Global;
        var language = context.Language;
        var isDark   = context.Variant.IsDark;

        // Figma Segmented Control (7281:46902) & _Segmented Button (7281:46889):
        // Light track #F7F8FA + #C9CCD6 1px border / selected #FFFFFF + #C9CCD6 1px border;
        // Dark track #2B2D30 + #4E5157 1px border / selected #393B40 + #6F737A 1px border.
        token.TrackPadding                = new Thickness(global.LineWidth);
        token.TrackBg                     = isDark ? language.Gray2 : language.Gray13;
        token.TrackBorderColor            = isDark ? language.Gray5 : Color.Parse("#C9CCD6");
        token.TrackBorderThickness        = new Thickness(global.LineWidth);
        token.ItemSelectedBorderColor     = isDark ? language.Gray7 : Color.Parse("#C9CCD6");
        token.ItemSelectedBorderThickness = new Thickness(global.LineWidth);
        token.ItemColor                   = global.ColorText;
        token.ItemHoverColor              = global.ColorText;
        token.ItemHoverBg                 = isDark ? language.Gray4 : global.ColorFillSecondary;
        token.ItemSelectedBg              = isDark ? language.Gray3 : language.Gray14;
        token.ItemActiveBg                = language.ToolbarPressedBg;
        token.ItemSelectedColor           = global.ColorText;

        var lineWidth = global.LineWidth;
        token.SegmentedItemPadding = new Thickness(
            Math.Max(global.ControlPaddingHorizontal - lineWidth, 0),
            0,
            Math.Max(global.ControlPaddingHorizontal - lineWidth, 0),
            0);
        token.SegmentedItemPaddingSM = new Thickness(
            Math.Max(global.ControlPaddingHorizontalSM - lineWidth, 0),
            0,
            Math.Max(global.ControlPaddingHorizontalSM - lineWidth, 0),
            0);
        token.SegmentedItemContentMargin = new Thickness(global.UniformlyPaddingXXS, 0, 0, 0);

        var padV = token.TrackPadding.Top + token.TrackPadding.Bottom;
        token.ItemMinHeightLG = Math.Max(16, global.ControlHeightLG - padV);
        token.ItemMinHeight   = Math.Max(16, global.ControlHeight - padV);
        token.ItemMinHeightSM = Math.Max(14, global.ControlHeightSM - padV);
    }
}
