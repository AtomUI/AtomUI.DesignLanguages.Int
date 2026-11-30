using AtomUI.Media;
using AtomUI.Theme.Derivation;
using Avalonia.Media;
using Avalonia.Styling;

namespace AtomUI.DesignLanguages.Int.Palettes;

/// <summary>
/// Authoritative JetBrains Int UI color scales aligned with Figma Int UI Kit (node 305:26005)
/// and IntelliJ Platform <c>expui/light.theme.json</c> + <c>expui/dark.theme.json</c> (idea/263.7307.200).
/// </summary>
public static class IntColorPalette
{
    /// <summary>Default Int UI primary accent (Blue-4).</summary>
    internal static readonly Color DefaultPrimary = Color.Parse("#3574F0");

    /// <summary>Default Int UI status seeds (Light baseline).</summary>
    internal static readonly Color DefaultSuccess = Color.Parse("#208A3C");
    internal static readonly Color DefaultWarning = Color.Parse("#C27D04");
    internal static readonly Color DefaultError   = Color.Parse("#DB3B4B");
    internal static readonly Color DefaultInfo    = DefaultPrimary;

    /// <summary>
    /// Official 14-step neutral Gray scale (Gray1 darkest -> Gray14 lightest, Figma 305:26005).
    /// </summary>
    internal static readonly Color Gray1  = Color.Parse("#1E1F22");
    internal static readonly Color Gray2  = Color.Parse("#2B2D30");
    internal static readonly Color Gray3  = Color.Parse("#393B40");
    internal static readonly Color Gray4  = Color.Parse("#43454A");
    internal static readonly Color Gray5  = Color.Parse("#4E5157");
    internal static readonly Color Gray6  = Color.Parse("#5A5D63");
    internal static readonly Color Gray7  = Color.Parse("#6F737A");
    internal static readonly Color Gray8  = Color.Parse("#868A91");
    internal static readonly Color Gray9  = Color.Parse("#9DA0A8");
    internal static readonly Color Gray10 = Color.Parse("#B4B8BF");
    internal static readonly Color Gray11 = Color.Parse("#CED0D6");
    internal static readonly Color Gray12 = Color.Parse("#DFE1E5");
    internal static readonly Color Gray13 = Color.Parse("#F7F8FA");
    internal static readonly Color Gray14 = Color.Parse("#FFFFFF");

    // Light-mode specific fine neutral stops from Figma Int UI Kit (305:26005) & IntelliJ expUI_light.theme.json
    internal static readonly Color LightTextPrimary    = Color.Parse("#000000"); // Light/Gray/Gray 1
    internal static readonly Color LightTooltipBg      = Color.Parse("#27282E"); // Light/Gray/Gray 2 (Tooltip / Notification)
    internal static readonly Color LightTextSecondary  = Color.Parse("#6C707E"); // Light/Gray/Gray 6
    internal static readonly Color LightTextTertiary   = Color.Parse("#818594"); // Light/Gray/Gray 7
    internal static readonly Color LightTextDisabled   = Color.Parse("#A8ADBD"); // Light/Gray/Gray 8
    internal static readonly Color LightBorder         = Color.Parse("#C9CCD6"); // Light/Gray/Gray 9
    internal static readonly Color LightBorderSecondary = Color.Parse("#EBECF0"); // Light/Gray/Gray 12
    internal static readonly Color LightBorderControl  = Color.Parse("#C9CCD6"); // Light/Gray/Gray 9 (Button/Input/Dropdown)
    internal static readonly Color LightHoverBg        = Color.Parse("#EBECF0"); // Light/Gray/Gray 12
    internal static readonly Color LightPressedBg      = Color.Parse("#DFE1E5"); // Light/Gray/Gray 11
    internal static readonly Color LightSelectionBg    = Color.Parse("#D4E2FF"); // Light/Blue/Blue 11
    internal static readonly Color LightSelectionInactive = Color.Parse("#DFE1E5"); // Light/Gray/Gray 11

    // Dark-mode specific stops from Figma Int UI Kit (305:26005) & IntelliJ expUI_dark.theme.json
    internal static readonly Color DarkTextPrimary     = Gray12; // #DFE1E5 (Dark/Gray/Gray 12)
    internal static readonly Color DarkTextSecondary   = Gray9;  // #9DA0A8 (Dark/Gray/Gray 9)
    internal static readonly Color DarkTextTertiary    = Gray7;  // #6F737A (Dark/Gray/Gray 7)
    internal static readonly Color DarkTextDisabled    = Gray7;  // #6F737A (Dark/Gray/Gray 7 — Checkbox/Input/Link disabled)
    internal static readonly Color DarkBorder          = Gray5;  // #4E5157 (Dark/Gray/Gray 5)
    internal static readonly Color DarkBorderSecondary = Gray3;  // #393B40 (Dark/Gray/Gray 3)
    internal static readonly Color DarkHoverBg         = Gray3;  // #393B40 (Dark/Gray/Gray 3)
    internal static readonly Color DarkPressedBg       = Gray4;  // #43454A (Dark/Gray/Gray 4)
    internal static readonly Color DarkSelectionBg     = Color.Parse("#2E436E"); // Dark/Blue/Blue 2
    internal static readonly Color DarkSelectionInactive = Gray4; // #43454A (Dark/Gray/Gray 4)

    // Int UI semantic accents (Figma 305:26005 Light & Dark)
    internal static readonly Color LightBlueBase   = Color.Parse("#3574F0"); // Light/Blue/Blue 4 (Primary)
    internal static readonly Color LightBlueHover  = Color.Parse("#3369D6"); // Light/Blue/Blue 3
    internal static readonly Color LightBlueActive = Color.Parse("#315FBD"); // Light/Blue/Blue 2
    internal static readonly Color LightBlueLink   = Color.Parse("#315FBD"); // Light/Blue/Blue 2 (Figma Link 46:11074)
    internal static readonly Color LightBlueBg     = Color.Parse("#F5F8FE"); // Light/Blue/Blue 13 (Banner Info bg)
    internal static readonly Color LightBlueBorder = Color.Parse("#C2D6FC"); // Light/Blue/Blue 10 (Banner Info border)

    internal static readonly Color DarkBlueBase    = Color.Parse("#3574F0"); // Dark/Blue/Blue 6 (Primary)
    internal static readonly Color DarkBlueHover   = Color.Parse("#467FF2"); // Dark/Blue/Blue 7
    internal static readonly Color DarkBlueActive  = Color.Parse("#366ACF"); // Dark/Blue/Blue 5
    internal static readonly Color DarkBlueText    = Color.Parse("#548AF7"); // Dark/Blue/Blue 8
    internal static readonly Color DarkBlueBg      = Color.Parse("#25324D"); // Dark/Blue/Blue 1
    internal static readonly Color DarkBlueBorder  = Color.Parse("#35538F"); // Dark/Blue/Blue 3

    internal static readonly Color LightGreenBase   = Color.Parse("#208A3C"); // Light/Green/Green 4 (Primary)
    internal static readonly Color LightGreenHover  = Color.Parse("#1F8039"); // Light/Green/Green 3
    internal static readonly Color LightGreenActive = Color.Parse("#1F7536"); // Light/Green/Green 2
    internal static readonly Color LightGreenBg     = Color.Parse("#F2FCF3"); // Light/Green/Green 11
    internal static readonly Color LightGreenBorder = Color.Parse("#C5E5CC"); // Light/Green/Green 9

    internal static readonly Color DarkGreenBase    = Color.Parse("#57965C"); // Dark/Green/Green 5
    internal static readonly Color DarkGreenHover   = Color.Parse("#5FAD65"); // Dark/Green/Green 6
    internal static readonly Color DarkGreenActive  = Color.Parse("#4E8052"); // Dark/Green/Green 4
    internal static readonly Color DarkGreenBg      = Color.Parse("#253627"); // Dark/Green/Green 1
    internal static readonly Color DarkGreenBorder  = Color.Parse("#375239"); // Dark/Green/Green 2

    internal static readonly Color LightYellowBase   = Color.Parse("#C27D04"); // Light/Yellow/Yellow 2
    internal static readonly Color LightYellowHover  = Color.Parse("#DF9303"); // Light/Yellow/Yellow 3
    internal static readonly Color LightYellowActive = Color.Parse("#A46704"); // Light/Yellow/Yellow 1
    internal static readonly Color LightYellowBg     = Color.Parse("#FFF8E3"); // Light/Yellow/Yellow 11
    internal static readonly Color LightYellowBorder = Color.Parse("#FED277"); // Light/Yellow/Yellow 6
    internal static readonly Color LightWarningFocus = Color.Parse("#E2A53A");

    internal static readonly Color DarkYellowBase    = Color.Parse("#D69A00");
    internal static readonly Color DarkYellowHover   = Color.Parse("#E0A819");
    internal static readonly Color DarkYellowActive  = Color.Parse("#BA8500");
    internal static readonly Color DarkYellowBg      = Color.Parse("#3D3223"); // Dark/Yellow/Yellow 1
    internal static readonly Color DarkYellowBorder  = Color.Parse("#5E4D33"); // Dark/Yellow/Yellow 2
    internal static readonly Color DarkWarningFocus  = Color.Parse("#D69A00");

    internal static readonly Color LightRedBase      = Color.Parse("#DB3B4B"); // Light/Red/Red 4 (Primary)
    internal static readonly Color LightRedHover     = Color.Parse("#CC3645"); // Light/Red/Red 3
    internal static readonly Color LightRedActive    = Color.Parse("#BC303E"); // Light/Red/Red 2
    internal static readonly Color LightRedBg        = Color.Parse("#FFF5F5"); // Light/Red/Red 12
    internal static readonly Color LightRedBorder    = Color.Parse("#FAD4D8"); // Light/Red/Red 9
    internal static readonly Color LightErrorFocus   = Color.Parse("#DB3B4B"); // Light/Red/Red 4

    internal static readonly Color DarkRedBase       = Color.Parse("#DB5C5C"); // Dark/Red/Red 6 (Primary)
    internal static readonly Color DarkRedHover      = Color.Parse("#F75464");
    internal static readonly Color DarkRedActive     = Color.Parse("#BD5757"); // Dark/Red/Red 5
    internal static readonly Color DarkRedBg         = Color.Parse("#402929"); // Dark/Red/Red 1
    internal static readonly Color DarkRedBorder     = Color.Parse("#5E3838"); // Dark/Red/Red 2
    internal static readonly Color DarkErrorFocus    = Color.Parse("#DB5C5C"); // Dark/Red/Red 6

    // Editor dedicated surfaces (INT-V02 separation)
    internal static readonly Color LightEditorBg          = Gray14;
    internal static readonly Color LightEditorFg          = Color.Parse("#080808");
    internal static readonly Color LightEditorGutterBg    = Gray14;
    internal static readonly Color LightEditorSelectionBg = Color.Parse("#A6D2FF");
    internal static readonly Color LightEditorLineBg      = Color.Parse("#F5F8FE");
    internal static readonly Color LightEditorBorder      = LightBorderSecondary;

    internal static readonly Color DarkEditorBg           = Gray1;
    internal static readonly Color DarkEditorFg           = Color.Parse("#BCBEC4");
    internal static readonly Color DarkEditorGutterBg     = Gray1;
    internal static readonly Color DarkEditorSelectionBg  = Color.Parse("#214283");
    internal static readonly Color DarkEditorLineBg       = Color.Parse("#26282E");
    internal static readonly Color DarkEditorBorder       = Gray3;

    private const double TextContrast = 4.5;

    private static readonly PaletteGenerateOption s_darkOption = new()
    {
        ThemeVariant = ThemeVariant.Dark
    };

    internal static bool IsDefaultPrimary(Color seed) =>
        seed.A == DefaultPrimary.A &&
        seed.R == DefaultPrimary.R &&
        seed.G == DefaultPrimary.G &&
        seed.B == DefaultPrimary.B;

    internal static PrimaryRamp ResolvePrimaryRamp(Color primarySeed, bool isDark, Color containerBg)
    {
        if (IsDefaultPrimary(primarySeed))
        {
            return isDark
                ? new PrimaryRamp(
                    Base: DarkBlueBase,
                    Hover: DarkBlueHover,
                    Active: DarkBlueActive,
                    Bg: DarkBlueBg,
                    BgHover: CompositeOver(DarkBlueBase, 0.24, containerBg),
                    Border: DarkBlueBorder,
                    BorderHover: DarkBlueText,
                    Text: DarkBlueText,
                    TextHover: Color.Parse("#6B9BFA"),
                    TextActive: DarkBlueBase,
                    SelectionBg: DarkSelectionBg,
                    FocusOutline: DarkBlueBase)
                : new PrimaryRamp(
                    Base: LightBlueBase,
                    Hover: LightBlueHover,
                    Active: LightBlueActive,
                    Bg: LightBlueBg,
                    BgHover: LightSelectionBg,
                    Border: LightBlueBorder,
                    BorderHover: LightBlueBase,
                    Text: LightBlueLink,
                    TextHover: LightBlueBase,
                    TextActive: Color.Parse("#2E55A3"),
                    SelectionBg: LightSelectionBg,
                    FocusOutline: LightBlueBase);
        }

        var opaqueSeed = CompositeOver(primarySeed, primarySeed.A / 255.0, containerBg);
        var ramp = ResolveSemanticRamp(opaqueSeed, isDark, containerBg);
        var endpoint = isDark ? Colors.White : Colors.Black;
        var surface = isDark ? DarkHoverBg : LightHoverBg;
        var borderOpacity = isDark ? 0.30 : 0.20;

        // The shared button recipe also paints these stops as text. The pressed Filled button uses
        // the border tint as its fill, so this tint sets the tightest contrast constraint.
        var baseColor = FitTone(ramp.Base, endpoint, candidate =>
            HasAccentContrast(candidate, surface, isDark) &&
            HasAccentContrast(candidate, CompositeOver(candidate, borderOpacity, containerBg), isDark));
        var border = CompositeOver(baseColor, borderOpacity, containerBg);
        bool ReadsOnSurfaces(Color candidate) =>
            HasAccentContrast(candidate, surface, isDark) && HasAccentContrast(candidate, border, isDark);

        var hover = FitTone(ramp.Hover, endpoint, ReadsOnSurfaces);
        var active = FitTone(ramp.Active, endpoint, ReadsOnSurfaces);

        // A state can land on the same 8-bit color after fitting. Keep feedback visible at that bound.
        if (hover == baseColor)
        {
            hover = CompositeOver(endpoint, 0.08, baseColor);
        }

        if (active == baseColor || active == hover)
        {
            active = CompositeOver(endpoint, 0.16, baseColor);
        }

        return ramp with
        {
            Base = baseColor,
            Hover = hover,
            Active = active,
            Bg = CompositeOver(baseColor, isDark ? 0.20 : 0.10, containerBg),
            BgHover = CompositeOver(baseColor, isDark ? 0.28 : 0.16, containerBg),
            Border = border,
            BorderHover = isDark ? hover : baseColor,
            Text = FitTone(ramp.Text, endpoint, ReadsOnSurfaces),
            TextHover = FitTone(ramp.TextHover, endpoint, ReadsOnSurfaces),
            TextActive = FitTone(ramp.TextActive, endpoint, ReadsOnSurfaces),
            SelectionBg = CompositeOver(baseColor, isDark ? 0.28 : 0.18, containerBg),
            FocusOutline = baseColor
        };
    }

    internal static (Color Base, Color Hover, Color Active) ResolvePrimarySolidRamp(Color seed, bool isDark,
        in PrimaryRamp accent)
    {
        if (IsDefaultPrimary(seed))
        {
            var solid = ColorContrast.FitBrandSurface(Colors.White, Colors.White, Gray1,
                accent.Base, accent.Hover, accent.Active);
            return (solid.Rest, solid.Hover, solid.Pressed);
        }
        if (!isDark)
        {
            return (accent.Base, accent.Hover, accent.Active);
        }

        var palette = PaletteGenerator.GeneratePalette(seed, s_darkOption);
        var whiteReadable = palette.Take(6)
            .Where(color => ColorUtils.Readability(Colors.White, color) >= TextContrast)
            .Distinct()
            .OrderByDescending(color => color.GetLuminance())
            .Take(2)
            .ToArray();
        if (whiteReadable.Length != 2 ||
            (whiteReadable[0] != palette[3] && whiteReadable[0] != palette[4] && whiteReadable[0] != palette[5]))
        {
            return (accent.Base, accent.Hover, accent.Active);
        }

        var rest = whiteReadable[0];
        var nextShade = whiteReadable[1];

        // Keep the fill within two steps of the palette's base and interpolate one authored step for interaction.
        return (rest, CompositeOver(nextShade, 0.20, rest), CompositeOver(nextShade, 0.40, rest));
    }

    internal static PrimaryRamp ResolveSemanticRamp(Color seed, bool isDark, Color containerBg)
    {
        var palette = PaletteGenerator.GeneratePalette(seed, isDark ? s_darkOption : null);
        var baseColor = isDark ? palette[5] : seed;
        var hover = palette[6];
        var active = isDark ? palette[4] : palette[7];

        return new PrimaryRamp(
            Base: baseColor,
            Hover: hover,
            Active: active,
            Bg: CompositeOver(baseColor, isDark ? 0.20 : 0.10, containerBg),
            BgHover: CompositeOver(baseColor, isDark ? 0.28 : 0.16, containerBg),
            Border: CompositeOver(baseColor, isDark ? 0.45 : 0.40, containerBg),
            BorderHover: isDark ? hover : baseColor,
            Text: isDark ? hover : baseColor,
            TextHover: isDark ? palette[7] : hover,
            TextActive: isDark ? baseColor : active,
            SelectionBg: CompositeOver(baseColor, isDark ? 0.28 : 0.18, containerBg),
            FocusOutline: baseColor);
    }

    private static bool HasAccentContrast(Color accent, Color surface, bool isDark)
    {
        var luminance = accent.GetLuminance();
        var surfaceLuminance = surface.GetLuminance();
        return isDark
            ? luminance + 0.05 >= TextContrast * (surfaceLuminance + 0.05)
            : surfaceLuminance + 0.05 >= TextContrast * (luminance + 0.05);
    }

    private static Color FitTone(Color color, Color endpoint, Func<Color, bool> isReadable)
    {
        if (isReadable(color))
        {
            return color;
        }

        // Mixing toward a neutral changes the tone while preserving the seed's hue.
        var low = 0.0;
        var high = 1.0;
        var result = endpoint;
        for (var step = 0; step < 10; step++)
        {
            var mix = (low + high) / 2;
            var candidate = CompositeOver(endpoint, mix, color);
            if (isReadable(candidate))
            {
                high = mix;
                result = candidate;
            }
            else
            {
                low = mix;
            }
        }

        return result;
    }

    internal static Color CompositeOver(Color foreground, double alpha, Color background)
    {
        alpha = Math.Clamp(alpha, 0.0, 1.0);
        var inv = 1.0 - alpha;
        return Color.FromArgb(
            255,
            (byte)Math.Round(foreground.R * alpha + background.R * inv),
            (byte)Math.Round(foreground.G * alpha + background.G * inv),
            (byte)Math.Round(foreground.B * alpha + background.B * inv));
    }

    internal static Color WithAlpha(Color color, double alpha) =>
        Color.FromArgb((byte)Math.Round(Math.Clamp(alpha, 0.0, 1.0) * 255.0), color.R, color.G, color.B);

    /// <summary>
    /// Selects one foreground using its lowest contrast across the supplied opaque fills.
    /// </summary>
    /// <param name="background">The resting fill.</param>
    /// <param name="hoverBackground">The optional hover fill.</param>
    /// <param name="activeBackground">The optional pressed fill.</param>
    public static Color SelectReadableOnSolid(Color background, Color? hoverBackground = null, Color? activeBackground = null)
    {
        double LowestContrast(Color foreground) => Math.Min(
            ColorUtils.Readability(foreground, background),
            Math.Min(ColorUtils.Readability(foreground, hoverBackground ?? background),
                     ColorUtils.Readability(foreground, activeBackground ?? background)));

        var lightContrast = LowestContrast(Colors.White);
        var darkContrast = LowestContrast(Gray1);
        if (Math.Max(lightContrast, darkContrast) < TextContrast &&
            LowestContrast(Colors.Black) >= TextContrast)
        {
            return Colors.Black;
        }

        return lightContrast >= darkContrast ? Colors.White : Gray1;
    }

    /// <summary>
    /// Adjusts a solid fill toward the tone that meets the text contrast target with its foreground.
    /// </summary>
    /// <param name="background">The opaque fill.</param>
    /// <param name="foreground">The opaque foreground drawn over the fill.</param>
    public static Color FitSolidBackground(Color background, Color foreground) =>
        ColorContrast.FitForeground(background, foreground);
}

internal readonly record struct PrimaryRamp(
    Color Base,
    Color Hover,
    Color Active,
    Color Bg,
    Color BgHover,
    Color Border,
    Color BorderHover,
    Color Text,
    Color TextHover,
    Color TextActive,
    Color SelectionBg,
    Color FocusOutline);
