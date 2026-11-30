using AtomUI.DesignLanguages.Int.Palettes;
using AtomUI.Media;
using AtomUI.Theme.Derivation;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Media;
using Avalonia.Styling;

namespace AtomUI.DesignLanguages.Int.TokenEvaluation;

/// <summary>
/// Derives all Global Map tokens for <see cref="IntLanguage"/> across Light/Dark and Default/Compact variants.
/// Follows Figma Int UI Kit (305:26005, 733:46971, 7990:79465) and IntelliJ Platform expui themes.
/// </summary>
internal static class MapTokenRules
{
    private static readonly PaletteGenerateOption s_darkPaletteOption = new()
    {
        ThemeVariant = ThemeVariant.Dark
    };

    internal static void Apply(in DesignVariant variant, IntToken language, DesignToken token)
    {
        var isDark    = variant.IsDark;
        var isCompact = variant.Density == DesignDensity.Compact;

        var primarySeed = token.ColorPrimary;
        var linkSeed    = token.ColorLink;
        var successSeed = token.ColorSuccess;
        var warningSeed = token.ColorWarning;
        var errorSeed   = token.ColorError;
        var infoSeed    = token.ColorInfo;
        var bgBase      = token.ColorBgBase ?? (isDark ? language.Gray1 : language.Gray14);
        var textBase    = token.ColorTextBase ?? (isDark ? language.Gray12 : IntColorPalette.LightTextPrimary);

        token.ColorBgBase   = bgBase;
        token.ColorTextBase = textBase;

        // 1. Populate all preset primary color palettes (used by Tag, Badge, Alert, Status indicators)
        SetupPresetColorPalettes(token, isDark);

        // 2. Populate baseline Map ladders (fonts, sizes, control heights, radii, motion) so every Map token is written
        CalculatorUtils.CalculateFontMapTokenValues(token);
        CalculatorUtils.CalculateSizeMapTokenValues(token);
        CalculatorUtils.CalculateControlHeightMapTokenValues(token);
        CalculatorUtils.CalculateStyleMapTokenValues(token);

        // 3. Apply authoritative Int UI colors (Light / Dark)
        WriteColors(isDark, primarySeed, linkSeed, successSeed, warningSeed, errorSeed, infoSeed, language, token);

        // 4. Apply Int UI typography scale (Figma 733:46971)
        WriteTypography(token);

        // 5. Apply Int UI spacing, corner radii, control heights, and density step (Figma 7990:79465)
        WriteGeometry(isCompact, token);

        // 6. Crisp Int UI motion & micro-state transition timings (decoupled from choreography durations)
        token.MotionDurationFast            = TimeSpan.FromMilliseconds(100);
        token.MotionDurationMid             = TimeSpan.FromMilliseconds(150);
        token.MotionDurationSlow            = TimeSpan.FromMilliseconds(220);
        token.MotionDurationVerySlow        = TimeSpan.FromMilliseconds(350);
        token.MotionDurationEnter           = TimeSpan.FromMilliseconds(140);
        token.MotionDurationLeave           = TimeSpan.FromMilliseconds(100);
        token.MotionEasingEnter             = null;
        token.MotionEasingLeave             = null;
        token.MotionEaseOut                 = new SplineEasing(0.16, 1, 0.3, 1);
        token.MotionEaseIn                  = new SplineEasing(0.4, 0, 1, 1);
        token.MotionEaseInOut               = new SplineEasing(0.4, 0, 0.2, 1);
        token.MotionEaseEmphasized          = new SplineEasing(0.2, 0, 0, 1);
        token.StateTransitionDurationFast   = TimeSpan.FromMilliseconds(60);
        token.StateTransitionDuration       = TimeSpan.FromMilliseconds(80);
        token.StateTransitionDurationSlow   = TimeSpan.FromMilliseconds(120);
        token.StateTransitionDurationPress  = TimeSpan.FromMilliseconds(50);
        token.StateTransitionEasing         = new SplineEasing(0.4, 0, 0.2, 1);
        token.StateTransitionEasingOverride = null;
    }

    private static void SetupPresetColorPalettes(DesignToken token, bool isDark)
    {
        var option = isDark ? s_darkPaletteOption : null;
        foreach (var presetColor in PresetPrimaryColor.AllColorTypes())
        {
            var colors   = PaletteGenerator.GeneratePalette(token.GetPresetPrimaryColor(presetColor.Type).Color(), option);
            var colorMap = ColorMap.FromColors(colors);
            token.SetColorPalette(presetColor, colorMap);
        }
    }

    private static void WriteColors(
        bool isDark,
        Color primarySeed,
        Color? linkSeed,
        Color successSeed,
        Color warningSeed,
        Color errorSeed,
        Color infoSeed,
        IntToken language,
        DesignToken token)
    {
        var containerBg = isDark ? language.Gray1 : language.Gray14;
        var primary     = IntColorPalette.ResolvePrimaryRamp(primarySeed, isDark, containerBg);
        var solid       = IntColorPalette.ResolvePrimarySolidRamp(primarySeed, isDark, primary);

        // Solid consumers share the surface ramp. Accent ink and tints keep the appearance ramp.
        token.ColorPrimary            = solid.Base;
        token.ColorPrimaryHover       = solid.Hover;
        token.ColorPrimaryActive      = solid.Active;
        token.ColorPrimaryBg          = primary.Bg;
        token.ColorPrimaryBgHover     = primary.BgHover;
        token.ColorPrimaryBorder      = primary.Border;
        token.ColorPrimaryBorderHover = primary.BorderHover;
        token.ColorPrimaryText        = primary.Text;
        token.ColorPrimaryTextHover   = primary.TextHover;
        token.ColorPrimaryTextActive  = primary.TextActive;

        // Link ramp (follows ColorLink seed when explicitly provided, otherwise follows primary)
        if (linkSeed is { } explicitLink)
        {
            var linkRamp = IntColorPalette.ResolvePrimaryRamp(explicitLink, isDark, containerBg);
            token.ColorLink       = linkRamp.Text;
            token.ColorLinkHover  = linkRamp.TextHover;
            token.ColorLinkActive = linkRamp.TextActive;
        }
        else
        {
            token.ColorLink       = primary.Text;
            token.ColorLinkHover  = primary.TextHover;
            token.ColorLinkActive = primary.TextActive;
        }

        // Semantic status ramps: use official Int UI values when seed matches default, else derive via PaletteGenerator
        WriteSemanticRamp(
            seed: successSeed,
            defaultSeed: IntColorPalette.DefaultSuccess,
            isDark: isDark,
            containerBg: containerBg,
            officialBase: isDark ? IntColorPalette.DarkGreenBase : IntColorPalette.LightGreenBase,
            officialHover: isDark ? IntColorPalette.DarkGreenHover : IntColorPalette.LightGreenHover,
            officialActive: isDark ? IntColorPalette.DarkGreenActive : IntColorPalette.LightGreenActive,
            officialBg: isDark ? IntColorPalette.DarkGreenBg : IntColorPalette.LightGreenBg,
            officialBorder: isDark ? IntColorPalette.DarkGreenBorder : IntColorPalette.LightGreenBorder,
            setBase: c => token.ColorSuccess = c,
            setHover: c => token.ColorSuccessHover = c,
            setActive: c => token.ColorSuccessActive = c,
            setBg: c => token.ColorSuccessBg = c,
            setBgHover: c => token.ColorSuccessBgHover = c,
            setBorder: c => token.ColorSuccessBorder = c,
            setBorderHover: c => token.ColorSuccessBorderHover = c,
            setText: c => token.ColorSuccessText = c,
            setTextHover: c => token.ColorSuccessTextHover = c,
            setTextActive: c => token.ColorSuccessTextActive = c);

        WriteSemanticRamp(
            seed: warningSeed,
            defaultSeed: IntColorPalette.DefaultWarning,
            isDark: isDark,
            containerBg: containerBg,
            officialBase: isDark ? IntColorPalette.DarkYellowBase : IntColorPalette.LightYellowBase,
            officialHover: isDark ? IntColorPalette.DarkYellowHover : IntColorPalette.LightYellowHover,
            officialActive: isDark ? IntColorPalette.DarkYellowActive : IntColorPalette.LightYellowActive,
            officialBg: isDark ? IntColorPalette.DarkYellowBg : IntColorPalette.LightYellowBg,
            officialBorder: isDark ? IntColorPalette.DarkYellowBorder : IntColorPalette.LightYellowBorder,
            setBase: c => token.ColorWarning = c,
            setHover: c => token.ColorWarningHover = c,
            setActive: c => token.ColorWarningActive = c,
            setBg: c => token.ColorWarningBg = c,
            setBgHover: c => token.ColorWarningBgHover = c,
            setBorder: c => token.ColorWarningBorder = c,
            setBorderHover: c => token.ColorWarningBorderHover = c,
            setText: c => token.ColorWarningText = c,
            setTextHover: c => token.ColorWarningTextHover = c,
            setTextActive: c => token.ColorWarningTextActive = c);

        WriteSemanticRamp(
            seed: errorSeed,
            defaultSeed: IntColorPalette.DefaultError,
            isDark: isDark,
            containerBg: containerBg,
            officialBase: isDark ? IntColorPalette.DarkRedBase : IntColorPalette.LightRedBase,
            officialHover: isDark ? IntColorPalette.DarkRedHover : IntColorPalette.LightRedHover,
            officialActive: isDark ? IntColorPalette.DarkRedActive : IntColorPalette.LightRedActive,
            officialBg: isDark ? IntColorPalette.DarkRedBg : IntColorPalette.LightRedBg,
            officialBorder: isDark ? IntColorPalette.DarkRedBorder : IntColorPalette.LightRedBorder,
            setBase: c => token.ColorError = c,
            setHover: c => token.ColorErrorHover = c,
            setActive: c => token.ColorErrorActive = c,
            setBg: c => token.ColorErrorBg = c,
            setBgHover: c => token.ColorErrorBgHover = c,
            setBorder: c => token.ColorErrorBorder = c,
            setBorderHover: c => token.ColorErrorBorderHover = c,
            setText: c => token.ColorErrorText = c,
            setTextHover: c => token.ColorErrorTextHover = c,
            setTextActive: c => token.ColorErrorTextActive = c);
        token.ColorErrorBgActive = IntColorPalette.CompositeOver(token.ColorError, isDark ? 0.28 : 0.16, containerBg);

        WriteSemanticRamp(
            seed: infoSeed,
            defaultSeed: IntColorPalette.DefaultInfo,
            isDark: isDark,
            containerBg: containerBg,
            officialBase: primary.Base,
            officialHover: primary.Hover,
            officialActive: primary.Active,
            officialBg: primary.Bg,
            officialBorder: primary.Border,
            setBase: c => token.ColorInfo = c,
            setHover: c => token.ColorInfoHover = c,
            setActive: c => token.ColorInfoActive = c,
            setBg: c => token.ColorInfoBg = c,
            setBgHover: c => token.ColorInfoBgHover = c,
            setBorder: c => token.ColorInfoBorder = c,
            setBorderHover: c => token.ColorInfoBorderHover = c,
            setText: c => token.ColorInfoText = c,
            setTextHover: c => token.ColorInfoTextHover = c,
            setTextActive: c => token.ColorInfoTextActive = c);

        // Neutral surfaces & typography (Figma 305:26005)
        if (isDark)
        {
            token.ColorBgLayout    = language.Gray2;
            token.ColorBgContainer = language.Gray1;
            token.ColorBgElevated  = language.Gray2;
            token.ColorBgSpotlight = language.Gray3;
            token.ColorBgBlur      = ColorUtils.FromRgbF(0.06, 255, 255, 255);

            token.ColorText           = IntColorPalette.DarkTextPrimary;
            token.ColorTextSecondary  = IntColorPalette.DarkTextSecondary;
            token.ColorTextTertiary   = IntColorPalette.DarkTextTertiary;
            token.ColorTextQuaternary = IntColorPalette.DarkTextDisabled;

            token.ColorFill           = language.Gray4;
            token.ColorFillSecondary  = language.Gray3;
            token.ColorFillTertiary   = IntColorPalette.CompositeOver(language.Gray3, 0.72, language.Gray1);
            token.ColorFillQuaternary = IntColorPalette.CompositeOver(language.Gray2, 0.55, language.Gray1);

            token.ColorBorder          = IntColorPalette.DarkBorder;
            token.ColorBorderSecondary = IntColorPalette.DarkBorderSecondary;

            token.ColorBgSolid       = language.Gray4;
            token.ColorBgSolidHover  = language.Gray5;
            token.ColorBgSolidActive = language.Gray3;
            token.ColorBgMask        = Color.FromArgb(0x88, 0, 0, 0);
        }
        else
        {
            token.ColorBgLayout    = language.Gray13;
            token.ColorBgContainer = language.Gray14;
            token.ColorBgElevated  = language.Gray14;
            token.ColorBgSpotlight = IntColorPalette.LightTooltipBg;
            token.ColorBgBlur      = Colors.Transparent;

            token.ColorText           = IntColorPalette.LightTextPrimary;
            token.ColorTextSecondary  = IntColorPalette.LightTextSecondary;
            token.ColorTextTertiary   = IntColorPalette.LightTextTertiary;
            token.ColorTextQuaternary = IntColorPalette.LightTextDisabled;

            token.ColorFill           = IntColorPalette.LightPressedBg;
            token.ColorFillSecondary  = IntColorPalette.LightHoverBg;
            token.ColorFillTertiary   = language.Gray13;
            token.ColorFillQuaternary = Color.Parse("#FAFBFD");

            token.ColorBorder          = IntColorPalette.LightBorder;
            token.ColorBorderSecondary = IntColorPalette.LightBorderSecondary;

            token.ColorBgSolid       = language.Gray2;
            token.ColorBgSolidHover  = language.Gray3;
            token.ColorBgSolidActive = language.Gray1;
            token.ColorBgMask        = Color.FromArgb(0x59, 0, 0, 0);
        }

        token.ColorWhite          = Colors.White;
        token.ColorBlack          = Colors.Black;
        token.SelectionBackground = primary.SelectionBg;
        token.SelectionForeground = token.ColorText;
    }

    private static void WriteSemanticRamp(
        Color seed,
        Color defaultSeed,
        bool isDark,
        Color containerBg,
        Color officialBase,
        Color officialHover,
        Color officialActive,
        Color officialBg,
        Color officialBorder,
        Action<Color> setBase,
        Action<Color> setHover,
        Action<Color> setActive,
        Action<Color> setBg,
        Action<Color> setBgHover,
        Action<Color> setBorder,
        Action<Color> setBorderHover,
        Action<Color> setText,
        Action<Color> setTextHover,
        Action<Color> setTextActive)
    {
        void SetSolid(Color rest, Color hover, Color active, ReadOnlySpan<Color> shades = default)
        {
            var solid = ColorContrast.FitBrandSurface(Colors.White, Colors.White, IntColorPalette.Gray1,
                rest, hover, active, adjacentShades: shades);
            setBase(solid.Rest);
            setHover(solid.Hover);
            setActive(solid.Pressed);
        }

        if (seed == defaultSeed)
        {
            SetSolid(officialBase, officialHover, officialActive);
            setBg(officialBg);
            setBgHover(IntColorPalette.CompositeOver(officialBase, isDark ? 0.24 : 0.14, containerBg));
            setBorder(officialBorder);
            setBorderHover(officialBase);
            setText(officialBase);
            setTextHover(officialHover);
            setTextActive(officialActive);
            return;
        }

        var ramp = IntColorPalette.IsDefaultPrimary(seed)
            ? IntColorPalette.ResolvePrimaryRamp(seed, isDark, containerBg)
            : IntColorPalette.ResolveSemanticRamp(seed, isDark, containerBg);
        var palette = PaletteGenerator.GeneratePalette(seed, isDark ? s_darkPaletteOption : null);
        SetSolid(ramp.Base, ramp.Hover, ramp.Active, palette.ToArray());
        setBg(ramp.Bg);
        setBgHover(ramp.BgHover);
        setBorder(ramp.Border);
        setBorderHover(ramp.BorderHover);
        setText(ramp.Text);
        setTextHover(ramp.TextHover);
        setTextActive(ramp.TextActive);
    }

    private static void WriteTypography(DesignToken token)
    {
        // Figma 733:46971 exact Int UI typography scale relative to seed.FontSize (default 13)
        var delta = token.FontSize - 13.0;

        token.FontSizeSM = Math.Max(10, 12 + delta);
        token.FontSizeLG = 14 + delta;
        token.FontSizeXL = 16 + delta;

        token.FontSizeHeading1 = 20 + delta;
        token.FontSizeHeading2 = 16 + delta;
        token.FontSizeHeading3 = 14 + delta;
        token.FontSizeHeading4 = 13 + delta;
        token.FontSizeHeading5 = 12 + delta;

        token.FontHeight   = 16 + delta;
        token.FontHeightSM = 16 + delta;
        token.FontHeightLG = 20 + delta;

        token.RelativeLineHeight         = token.FontHeight / token.FontSize;
        token.RelativeLineHeightSM       = token.FontHeightSM / token.FontSizeSM;
        token.RelativeLineHeightLG       = token.FontHeightLG / token.FontSizeLG;
        token.RelativeLineHeightHeading1 = (24 + delta) / token.FontSizeHeading1;
        token.RelativeLineHeightHeading2 = (20 + delta) / token.FontSizeHeading2;
        token.RelativeLineHeightHeading3 = (18 + delta) / token.FontSizeHeading3;
        token.RelativeLineHeightHeading4 = (16 + delta) / token.FontSizeHeading4;
        token.RelativeLineHeightHeading5 = (16 + delta) / token.FontSizeHeading5;
    }

    private static void WriteGeometry(bool isCompact, DesignToken token)
    {
        // Control height ladder (Figma 7990:79465 + IntelliJ Compact Mode)
        var baseHeight = token.ControlHeight;
        token.ControlHeightXS = Math.Max(16, baseHeight - (isCompact ? 6 : 8));
        token.ControlHeightSM = Math.Max(18, baseHeight - 4);
        token.ControlHeightLG = baseHeight + 4;

        // Corner radius ladder (crisp 2 / 3 / 4 / 8 default, 2 / 3 / 4 / 6 compact)
        var r = token.BorderRadius.TopLeft;
        token.BorderRadiusXS    = new CornerRadius(Math.Max(1, r - 2));
        token.BorderRadiusSM    = new CornerRadius(Math.Max(2, r - 1));
        token.BorderRadiusLG    = new CornerRadius(isCompact ? r + 2 : r + 4);
        token.BorderRadiusOuter = new CornerRadius(Math.Max(2, r));

        // Spacing ladder (Default: 4/8/12/16/20, Compact: 4/6/8/12/16)
        if (isCompact)
        {
            token.SizeXXS = 4;
            token.SizeXS  = 6;
            token.SizeSM  = 8;
            token.Size    = 12;
            token.SizeMS  = 12;
            token.SizeMD  = 14;
            token.SizeLG  = 16;
            token.SizeXL  = 24;
            token.SizeXXL = 36;
        }
        else
        {
            token.SizeXXS = 4;
            token.SizeXS  = 8;
            token.SizeSM  = 12;
            token.Size    = 16;
            token.SizeMS  = 14;
            token.SizeMD  = 16;
            token.SizeLG  = 20;
            token.SizeXL  = 28;
            token.SizeXXL = 40;
        }
    }
}
