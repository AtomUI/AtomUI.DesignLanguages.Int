using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Media;
using AtomUI.DesignLanguages.Int;
using AtomUI.DesignLanguages.Int.Palettes;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Int UI values for <see cref="ToggleSwitchToken"/> (Figma Toggle 6222:74504 / ComponentSet 5168:84066).
/// Uses JetBrains Int UI green ON fill (#208A3C Light / #57965C Dark), neutral OFF track (#C9CCD6 / #6F737A),
/// 20 DIP height, and clean label spacing for ON/OFF toggle content.
/// </summary>
[ControlTokenRule]
internal sealed class ToggleSwitchTokenRule : IControlTokenRule<IntToken, ToggleSwitchToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<ToggleSwitchToken> target)
    {
        var token     = target.Own;
        var global    = target.Global;
        var language  = context.Language;
        var isDark    = context.Variant.IsDark;
        var isCompact = context.Variant.Density == DesignDensity.Compact;

        var height       = isCompact ? 18.0 : 20.0; // Figma Toggle 5168:84066 = 20px
        var heightSM     = isCompact ? 15.0 : 16.0;
        var padding      = 2.0;
        var handleSize   = height - padding * 2.0;
        var handleSizeSM = heightSM - padding * 2.0;

        token.TrackHeight              = height;
        token.TrackHeightSM            = heightSM;
        token.TrackMinWidth            = isCompact ? 46.0 : 53.0; // Figma Toggle 5168:84066 = 53x20
        token.TrackMinWidthSM          = handleSizeSM * 2.0 + padding * 3.0;
        token.TrackPadding             = padding;
        token.HandleBg                 = isDark ? language.Gray7 : Color.Parse("#C9CCD6"); // Figma OFF thumb
        token.HandleCheckedBg          = isDark ? language.Gray14 : Colors.White;
        token.HandleHoverBg            = token.HandleBg;
        token.HandleCheckedHoverBg     = token.HandleCheckedBg;
        token.TrackBg                  = isDark ? language.Gray3 : Color.Parse("#F7F8FA"); // Figma OFF track
        token.TrackHoverBg             = isDark ? language.Gray4 : Color.Parse("#EBECF0");
        token.TrackBorderColor         = isDark ? language.Gray6 : Color.Parse("#C9CCD6");
        token.TrackCheckedBorderColor  = global.ColorSuccess;
        token.TrackBorderThickness     = 1;
        token.TrackCornerRadius        = new CornerRadius(3); // Figma Toggle 5168:84066 rounded rectangle r=3
        token.HandleCornerRadius       = new CornerRadius(2); // Figma Toggle rectangular knob r=2
        token.HandleSize               = new Size(handleSize, handleSize);
        token.HandleSizeSM             = new Size(handleSizeSM, handleSizeSM);
        token.EnableHandlePressStretch = false;

        token.InnerMinMargin   = handleSize / 2.0;
        token.InnerMaxMargin   = handleSize + padding * 3.0;
        token.InnerMinMarginSM = Math.Max(2.0, handleSizeSM / 2.0 - padding);
        token.InnerMaxMarginSM = handleSizeSM + padding * 3.0;

        // Figma Toggle ON uses Int Green (#208A3C Light / #57965C Dark)
        token.SwitchColor            = global.ColorSuccess;
        token.UncheckedContentColor  = isDark ? language.Gray11 : Color.Parse("#6C707E");
        token.SwitchDisabledOpacity  = global.OpacityLoading;
        token.ExtraInfoFontSize      = global.FontSizeSM;
        token.ExtraInfoFontSizeSM    = Math.Max(10, token.ExtraInfoFontSize - 1);
        token.HandleShadow           = new BoxShadow
        {
            OffsetX = 0,
            OffsetY = 1,
            Blur    = 2,
            Color   = Color.FromArgb(0x28, 0, 0, 0)
        };
        token.ContentIconSize            = Math.Max(10, heightSM - 2.0);
        token.ContentIconSizeSM          = Math.Max(8, heightSM - global.UniformlyPaddingXXS);
        token.LoadingAnimationDuration   = TimeSpan.FromMilliseconds(1200);
        token.OffStateLoadIndicatorColor = isDark
            ? Color.FromArgb(0x88, 255, 255, 255)
            : Color.FromArgb(0x66, 0, 0, 0);

        var checkedHover = global.ColorSuccessHover;
        target.SetCheckedTrack(new SurfaceStateInputs(IntColorPalette.SelectReadableOnSolid(token.SwitchColor, checkedHover),
            target.FromOwn(nameof(token.SwitchColor), token.SwitchColor), checkedHover), ColorContrast.FitBrandStates);
    }
}
