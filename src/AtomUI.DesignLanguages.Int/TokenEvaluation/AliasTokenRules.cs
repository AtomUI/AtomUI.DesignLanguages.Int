using AtomUI.DesignLanguages.Int.Palettes;
using AtomUI.Media;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.DesignLanguages.Int.TokenEvaluation;

/// <summary>
/// Derives all Global Alias tokens for <see cref="IntLanguage"/> from effective Map and <see cref="IntToken"/> values.
/// Respects AtomUI frozen explicit overrides (never checks whether a slot is frozen; reads back effective values).
/// </summary>
internal static class AliasTokenRules
{
    internal static void Apply(in DesignVariant variant, IntToken language, DesignToken token)
    {
        var isDark = variant.IsDark;

        // ============== Background & Surfaces ============== //
        token.ColorFillContent         = token.ColorFillSecondary;
        token.ColorFillContentHover    = token.ColorFill;
        token.ColorFillAlter           = token.ColorFillTertiary;
        token.ColorBgContainerDisabled = isDark ? language.Gray2 : language.Gray13;

        // ============== Split & Hairline Borders ============== //
        token.ColorBorderBg = token.ColorBgContainer;
        token.ColorSplit    = token.ColorBorderSecondary;

        // ============== Typography & Icons ============== //
        token.ColorTextPlaceholder = token.ColorTextTertiary;
        token.ColorTextDisabled    = token.ColorTextQuaternary;
        token.ColorTextHeading     = token.ColorText;
        token.ColorTextLabel       = token.ColorTextSecondary;
        token.ColorTextDescription = token.ColorTextSecondary;
        token.ColorTextLightSolid  = IntColorPalette.SelectReadableOnSolid(
            token.ColorPrimary, token.ColorPrimaryHover, token.ColorPrimaryActive);
        token.ColorHighlight       = token.ColorError;
        token.ColorBgTextHover     = language.ToolbarHoverBg;
        token.ColorBgTextActive    = language.ToolbarPressedBg;

        token.ColorIcon      = token.ColorTextSecondary;
        token.ColorIconHover = token.ColorText;

        // ============== Validation & Focus Outlines (crisp solid 2px Int ring: 1px border + 1px solid outer spread) ============== //
        // Figma 09 Combo box.svg / 14 Input field.svg: stroke="#3574F0" stroke-width="2" (opaque, no translucent halo).
        token.LineWidthFocus             = language.FocusOutlineWidth;
        token.FocusVisualBorderThickness = new Thickness(language.FocusOutlineWidth);
        token.ColorFocusBorder           = language.FocusOutlineColor;
        token.ControlOutlineWidth        = Math.Max(0, language.FocusOutlineWidth - token.LineWidth);
        token.ColorControlOutline        = language.FocusOutlineColor;
        token.ColorErrorOutline          = language.ErrorFocusOutlineColor;
        token.ColorWarningOutline        = language.WarningFocusOutlineColor;

        token.WaveAnimationRange = token.LineWidth * 4;
        token.WaveStartOpacity   = 0.0;
        token.WaveFadeDuration   = TimeSpan.FromMilliseconds(300);
        token.WaveEasing         = null;

        // ============== Fonts & Icon Sizes ============== //
        token.FontSizeIcon = token.FontSizeSM;
        token.IconSizeXS   = 12;
        token.IconSizeSM   = 14;
        token.IconSize     = 16;
        token.IconSizeLG   = 20;

        // ============== Interactive Controls & Selection ============== //
        token.ControlInteractiveSize      = 16;
        token.ControlItemBgHover          = isDark ? IntColorPalette.DarkHoverBg : IntColorPalette.LightHoverBg;
        token.ControlItemBgActive         = language.BlueSelectionBg;
        token.ControlItemBgActiveHover    = isDark
            ? IntColorPalette.CompositeOver(language.BlueAccent, 0.34, token.ColorBgContainer)
            : IntColorPalette.CompositeOver(language.BlueAccent, 0.24, token.ColorBgContainer);
        token.ControlItemColorActive      = token.ColorText;
        token.ControlItemBgActiveDisabled = language.BlueSelectionInactiveBg;

        token.FontWeightStrong    = FontWeight.SemiBold;
        token.OpacityLoading      = 0.65;
        token.LinkDecoration      = null;
        token.LinkHoverDecoration = new TextDecorationInfo
        {
            LineType  = TextDecorationLine.Underline,
            LineStyle = LineStyle.Solid,
            Thickness = 1,
            Color     = token.ColorLinkHover
        };
        token.LinkFocusDecoration = new TextDecorationInfo
        {
            LineType  = TextDecorationLine.Underline,
            LineStyle = LineStyle.Solid,
            Thickness = 1,
            Color     = token.ColorLink ?? token.ColorInfoText
        };

        token.ControlPaddingHorizontal   = variant.Density == DesignDensity.Compact ? 8 : 10;
        token.ControlPaddingHorizontalSM = variant.Density == DesignDensity.Compact ? 6 : 8;

        // ============== Padding & Margin Ladders ============== //
        token.UniformlyPaddingXXS = token.SizeXXS;
        token.UniformlyPaddingXS  = token.SizeXS;
        token.UniformlyPaddingSM  = token.SizeSM;
        token.UniformlyPadding    = token.Size;
        token.UniformlyPaddingMD  = token.SizeMD;
        token.UniformlyPaddingLG  = token.SizeLG;
        token.UniformlyPaddingXL  = token.SizeXL;

        token.PaddingXXS = new Thickness(token.SizeXXS);
        token.PaddingXS  = new Thickness(token.SizeXS);
        token.PaddingSM  = new Thickness(token.SizeSM);
        token.Padding    = new Thickness(token.Size);
        token.PaddingMD  = new Thickness(token.SizeMD);
        token.PaddingLG  = new Thickness(token.SizeLG);
        token.PaddingXL  = new Thickness(token.SizeXL);

        // Exact vertical centering so LineEdit / ComboBox match ControlHeight (28 default / 24 compact)
        var chrome = 2 * token.LineWidth;
        token.InputContentMargin = new Thickness(token.LineWidth);
        token.InputPadding       = FieldPadding(token.ControlPaddingHorizontal - token.LineWidth, token.ControlHeight - token.FontHeight - chrome);
        token.InputPaddingSM     = FieldPadding(token.ControlPaddingHorizontalSM - token.LineWidth, token.ControlHeightSM - token.FontHeight - chrome - 2 * token.LineWidth);
        token.InputPaddingLG     = FieldPadding(token.ControlPaddingHorizontal, token.ControlHeightLG - token.FontHeightLG - chrome);

        token.InputActiveShadow = new BoxShadows(new BoxShadow
        {
            Spread = token.ControlOutlineWidth,
            Color  = token.ColorControlOutline
        });
        token.InputErrorActiveShadow = new BoxShadows(new BoxShadow
        {
            Spread = token.ControlOutlineWidth,
            Color  = token.ColorErrorOutline
        });
        token.InputWarningActiveShadow = new BoxShadows(new BoxShadow
        {
            Spread = token.ControlOutlineWidth,
            Color  = token.ColorWarningOutline
        });

        token.PaddingContentHorizontalLG = token.SizeLG;
        token.PaddingContentVerticalLG   = token.SizeMS;
        token.PaddingContentHorizontal   = token.SizeSM;
        token.PaddingContentVertical     = token.SizeXS;
        token.PaddingContentHorizontalSM = token.SizeXS;
        token.PaddingContentHorizontalXS = token.SizeXXS;
        token.PaddingContentVerticalSM   = token.SizeXXS;

        token.UniformlyMarginXXS = token.SizeXXS;
        token.UniformlyMarginXS  = token.SizeXS;
        token.UniformlyMarginSM  = token.SizeSM;
        token.UniformlyMargin    = token.Size;
        token.UniformlyMarginMD  = token.SizeMD;
        token.UniformlyMarginLG  = token.SizeLG;
        token.UniformlyMarginXL  = token.SizeXL;
        token.UniformlyMarginXXL = token.SizeXXL;

        token.SpacingXXS = token.SizeXXS;
        token.SpacingXS  = token.SizeXS;
        token.SpacingSM  = token.SizeSM;
        token.Spacing    = token.Size;
        token.SpacingMD  = token.SizeMD;
        token.SpacingLG  = token.SizeLG;
        token.SpacingXL  = token.SizeXL;
        token.SpacingXXL = token.SizeXXL;

        token.MarginXXS = new Thickness(token.SizeXXS);
        token.MarginXS  = new Thickness(token.SizeXS);
        token.MarginSM  = new Thickness(token.SizeSM);
        token.Margin    = new Thickness(token.Size);
        token.MarginMD  = new Thickness(token.SizeMD);
        token.MarginLG  = new Thickness(token.SizeLG);
        token.MarginXL  = new Thickness(token.SizeXL);
        token.MarginXXL = new Thickness(token.SizeXXL);

        // ============== Responsive Breakpoints ============== //
        const int screenXS   = 480;
        const int screenSM   = 576;
        const int screenMD   = 768;
        const int screenLG   = 992;
        const int screenXL   = 1200;
        const int screenXXL  = 1600;
        const int screenXXXL = 1920;

        token.ScreenXS      = screenXS;
        token.ScreenXSMin   = screenXS;
        token.ScreenXSMax   = screenSM - 1;
        token.ScreenSM      = screenSM;
        token.ScreenSMMin   = screenSM;
        token.ScreenSMMax   = screenMD - 1;
        token.ScreenMD      = screenMD;
        token.ScreenMDMin   = screenMD;
        token.ScreenMDMax   = screenLG - 1;
        token.ScreenLG      = screenLG;
        token.ScreenLGMin   = screenLG;
        token.ScreenLGMax   = screenXL - 1;
        token.ScreenXL      = screenXL;
        token.ScreenXLMin   = screenXL;
        token.ScreenXLMax   = screenXXL - 1;
        token.ScreenXXL     = screenXXL;
        token.ScreenXXLMin  = screenXXL;
        token.ScreenXXLMax  = screenXXXL - 1;
        token.ScreenXXXL    = screenXXXL;
        token.ScreenXXXLMin = screenXXXL;

        // ============== Elevation Shadows (crisp JetBrains desktop shadows) ============== //
        token.BoxShadows          = language.PopupShadow;
        token.BoxShadowsSecondary = language.PopupShadow;
        token.BoxShadowsTertiary  = new BoxShadows(new BoxShadow
        {
            OffsetX = 0,
            OffsetY = 1,
            Blur    = 3,
            Spread  = 0,
            Color   = isDark ? Color.FromArgb(0x40, 0, 0, 0) : Color.FromArgb(0x14, 0, 0, 0)
        });
    }

    private static Thickness FieldPadding(double horizontal, double vertical)
    {
        horizontal = Math.Max(4, horizontal);
        vertical   = Math.Max(0, vertical);
        var top    = Math.Floor(vertical / 2.0);
        return new Thickness(horizontal, top, horizontal, vertical - top);
    }
}
