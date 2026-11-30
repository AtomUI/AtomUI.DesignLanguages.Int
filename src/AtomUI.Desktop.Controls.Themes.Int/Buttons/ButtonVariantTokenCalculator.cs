using AtomUI.Theme.Derivation;
using AtomUI.DesignLanguages.Int;
using AtomUI.DesignLanguages.Int.Palettes;
using AtomUI.Media;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Shared Int UI values of <see cref="AbstractButtonVariantToken"/>.
/// Anchored to Figma Button (733:46953) and Link (1041:55439): solid primary fill with readable foreground,
/// secondary neutral fill with crisp 1px stroke that darkens on hover without large blue tint, and flat shadowless elevation.
/// </summary>
public static class ButtonVariantTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractButtonVariantToken token)
    {
        var language = context.Language;
        var isDark   = context.Variant.IsDark;

        // JetBrains Int UI buttons are flat and crisp without heavy drop shadows.
        token.DefaultShadow = default;
        token.PrimaryShadow = default;
        token.DangerShadow  = default;

        var target = new ControlTokenTarget<AbstractButtonVariantToken>(token, global);
        var primary = target.PrimarySurface;
        var palette = target.SurfacePalette;
        token.PrimaryColor = palette.OnFill(primary.Foreground, primary.Rest.Color);
        var label = target.FromOwn(nameof(token.PrimaryColor), token.PrimaryColor).OrDefault(primary.Foreground);
        token.PrimaryHoverColor = palette.OnFill(label, global.ColorPrimaryHover);
        token.PrimaryActiveColor = palette.OnFill(label, global.ColorPrimaryActive);
        var dangerInk = IntColorPalette.SelectReadableOnSolid(global.ColorError, global.ColorErrorHover, global.ColorErrorActive);
        token.DangerColor             = dangerInk;
        token.DangerAccentColor       = IntColorPalette.FitSolidBackground(global.ColorError, dangerInk);
        global.ColorErrorHover        = IntColorPalette.FitSolidBackground(global.ColorErrorHover, dangerInk);
        global.ColorErrorActive       = IntColorPalette.FitSolidBackground(global.ColorErrorActive, dangerInk);
        token.DefaultGhostColor       = global.ColorBgContainer;
        token.GhostBg                 = Colors.Transparent;
        token.DefaultGhostBorderColor = global.ColorBgContainer;

        token.LinkHoverBg = Colors.Transparent;
        token.LinkColor   = global.ColorLink ?? global.ColorPrimaryText;

        // Figma Button (146:52009) & Slim Button (6517:82733) exact Light/Dark secondary states
        token.DefaultColor             = global.ColorText;
        token.DefaultBg                = language.ButtonSecondaryBg;
        token.DefaultBorderColor       = language.ButtonSecondaryBorder;
        token.DefaultHoverBg           = language.ButtonSecondaryBg;
        token.DefaultHoverColor        = isDark ? Color.Parse("#F0F1F2") : global.ColorText;
        token.DefaultHoverBorderColor  = language.ButtonSecondaryHoverBorder;
        token.DefaultActiveBg          = isDark ? language.Gray2 : language.Gray13;
        token.DefaultActiveColor       = isDark ? Color.Parse("#F0F1F2") : global.ColorText;
        token.DefaultActiveBorderColor = isDark ? language.Gray7 : Color.Parse("#818594");

        token.SolidTextColor = ColorUtils.IsBright(global.ColorBgSolid, Colors.White)
            ? Colors.Black
            : Colors.White;

        token.TextHoverBg         = language.ToolbarHoverBg;
        token.TextTextColor       = global.ColorText;
        token.TextTextHoverColor  = global.ColorText;
        token.TextTextActiveColor = global.ColorText;
    }
}
