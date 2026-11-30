using AtomUI.DesignLanguages.Int.Palettes;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.DesignLanguages.Int.TokenEvaluation;

/// <summary>
/// Seed defaults and language-token derivation for <see cref="IntLanguage"/>.
/// </summary>
internal static class LanguageTokenRules
{
    internal const string DefaultUiFontFamily =
        "fonts:AtomUIInter#Inter, Inter, -apple-system, BlinkMacSystemFont, PingFang SC, Microsoft YaHei UI, Noto Sans CJK SC, sans-serif";

    internal const string DefaultCodeFontFamily =
        "fonts:JetBrainsMono#JetBrains Mono, JetBrains Mono, Menlo, Consolas, monospace";

    internal static void DefineSeeds(in DesignVariant variant, DesignToken seed, IntToken languageSeed)
    {
        var isCompact = variant.Density == DesignDensity.Compact;

        seed.ColorPrimary     = IntColorPalette.DefaultPrimary;
        seed.ColorInfo        = IntColorPalette.DefaultInfo;
        seed.ColorSuccess     = IntColorPalette.DefaultSuccess;
        seed.ColorWarning     = IntColorPalette.DefaultWarning;
        seed.ColorError       = IntColorPalette.DefaultError;
        seed.ColorLink        = null;

        seed.FontFamily       = new FontFamily(DefaultUiFontFamily);
        seed.FontSize         = 13;

        seed.LineWidth        = 1;
        seed.BorderRadius     = new CornerRadius(4);
        seed.ControlHeight    = isCompact ? 24 : 28;
        seed.SizeUnit         = 4;
        seed.SizeStep         = 4;
        seed.EnableInteractionEffect = false;
        seed.EnableMotion            = false;
    }

    internal static void Apply(in DesignVariant variant, DesignToken seed, IntToken language)
    {
        var isDark    = variant.IsDark;
        var isCompact = variant.Density == DesignDensity.Compact;

        // 14-step neutral scale (Figma 305:26005)
        language.Gray1  = IntColorPalette.Gray1;
        language.Gray2  = IntColorPalette.Gray2;
        language.Gray3  = IntColorPalette.Gray3;
        language.Gray4  = IntColorPalette.Gray4;
        language.Gray5  = IntColorPalette.Gray5;
        language.Gray6  = IntColorPalette.Gray6;
        language.Gray7  = IntColorPalette.Gray7;
        language.Gray8  = IntColorPalette.Gray8;
        language.Gray9  = IntColorPalette.Gray9;
        language.Gray10 = IntColorPalette.Gray10;
        language.Gray11 = IntColorPalette.Gray11;
        language.Gray12 = IntColorPalette.Gray12;
        language.Gray13 = IntColorPalette.Gray13;
        language.Gray14 = IntColorPalette.Gray14;

        var containerBg = isDark ? IntColorPalette.Gray1 : IntColorPalette.Gray14;
        var primary     = IntColorPalette.ResolvePrimaryRamp(seed.ColorPrimary, isDark, containerBg);

        language.BlueAccent              = primary.Base;
        language.BlueAccentHover         = primary.Hover;
        language.BlueAccentActive        = primary.Active;
        language.BlueSelectionBg         = primary.SelectionBg;
        language.BlueSelectionInactiveBg = isDark
            ? IntColorPalette.DarkSelectionInactive
            : IntColorPalette.LightSelectionInactive;

        // 2px focus & validation rings
        language.FocusOutlineColor        = primary.FocusOutline;
        language.FocusOutlineWidth        = 2.0;
        language.ErrorFocusOutlineColor   = isDark ? IntColorPalette.DarkErrorFocus : IntColorPalette.LightErrorFocus;
        language.WarningFocusOutlineColor = isDark ? IntColorPalette.DarkWarningFocus : IntColorPalette.LightWarningFocus;

        // Independent editor palette (INT-V02)
        language.FontFamilyCode                = new FontFamily(DefaultCodeFontFamily);
        language.EditorBackground              = isDark ? IntColorPalette.DarkEditorBg : IntColorPalette.LightEditorBg;
        language.EditorForeground              = isDark ? IntColorPalette.DarkEditorFg : IntColorPalette.LightEditorFg;
        language.EditorGutterBackground        = isDark ? IntColorPalette.DarkEditorGutterBg : IntColorPalette.LightEditorGutterBg;
        language.EditorSelectionBackground     = isDark ? IntColorPalette.DarkEditorSelectionBg : IntColorPalette.LightEditorSelectionBg;
        language.EditorLineHighlightBackground = isDark ? IntColorPalette.DarkEditorLineBg : IntColorPalette.LightEditorLineBg;
        language.EditorBorderColor             = isDark ? IntColorPalette.DarkEditorBorder : IntColorPalette.LightEditorBorder;

        // Toolbar & Tab indicators
        language.ToolbarHoverBg            = isDark ? IntColorPalette.DarkHoverBg : IntColorPalette.LightHoverBg;
        language.ToolbarPressedBg          = isDark ? IntColorPalette.DarkPressedBg : IntColorPalette.LightPressedBg;
        language.ToolbarSelectedBg         = isDark ? IntColorPalette.Gray4 : IntColorPalette.LightSelectionBg;
        language.TabUnderlineColor         = primary.Base;
        language.TabUnderlineInactiveColor = isDark ? IntColorPalette.Gray9 : IntColorPalette.LightTextDisabled;
        language.TabUnderlineHeight        = 3.0;

        // Control geometry & overlays
        language.ControlOutlineRadius = seed.BorderRadius.TopLeft;
        language.PopupBorderColor     = isDark ? IntColorPalette.Gray3 : IntColorPalette.LightBorder;
        language.PopupShadow          = isDark
            ? new BoxShadows(new BoxShadow
            {
                OffsetX = 0,
                OffsetY = 6,
                Blur    = 18,
                Spread  = 0,
                Color   = Color.FromArgb(0x66, 0, 0, 0)
            })
            : new BoxShadows(new BoxShadow
            {
                OffsetX = 0,
                OffsetY = 4,
                Blur    = 14,
                Spread  = 0,
                Color   = Color.FromArgb(0x24, 0, 0, 0)
            });

        language.ButtonSecondaryBg          = isDark ? IntColorPalette.Gray2 : IntColorPalette.Gray14;
        language.ButtonSecondaryBorder      = isDark ? IntColorPalette.Gray5 : IntColorPalette.LightBorderControl;
        language.ButtonSecondaryHoverBorder = isDark ? IntColorPalette.Gray7 : IntColorPalette.LightTextDisabled;
        language.SlimControlHeight          = isCompact ? 22.0 : 24.0;
    }
}
