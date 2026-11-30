using System.Globalization;
using AtomUI;
using AtomUI.Localization;
using AtomUI.Theme;

namespace ThemeIntGallery;

public sealed record GalleryLaunchOptions
{
    public static GalleryLaunchOptions Default { get; } = new();

    public AtomUIWindowingPlatform WindowingPlatform { get; init; } = AtomUIWindowingPlatform.Auto;
    public string? InitialRoute { get; init; }
    public string? InitialDesignLanguage { get; init; }
    public ThemeAppearance? InitialAppearance { get; init; }
    public bool? InitialCompact { get; init; }
    public LanguageTag? InitialLocale { get; init; }
    public (double Width, double Height)? InitialWindowSize { get; init; }

    public static GalleryLaunchOptions Parse(string[]? args)
    {
        if (args is null || args.Length == 0)
        {
            return Default;
        }

        var platform = AtomUIWindowingPlatform.Auto;
        string? route = null;
        string? designLanguage = null;
        ThemeAppearance? appearance = null;
        bool? compact = null;
        LanguageTag? locale = null;
        (double Width, double Height)? windowSize = null;

        for (var i = 0; i < args.Length; i++)
        {
            if (TryReadOption(args, ref i, "--windowing-platform", out var platformValue))
            {
                platform = platformValue.Trim().ToLowerInvariant() switch
                {
                    "auto" => AtomUIWindowingPlatform.Auto,
                    "wayland" => AtomUIWindowingPlatform.Wayland,
                    "x11" => AtomUIWindowingPlatform.X11,
                    _ => throw new ArgumentException($"--windowing-platform must be wayland, x11, or auto, but was '{platformValue}'.", nameof(args))
                };
            }
            else if (TryReadOption(args, ref i, "--route", out var routeValue))
            {
                route = routeValue.Trim();
            }
            else if (TryReadOption(args, ref i, "--lang", out var langValue))
            {
                designLanguage = langValue.Trim();
            }
            else if (TryReadOption(args, ref i, "--theme", out var themeValue))
            {
                appearance = themeValue.Trim().ToLowerInvariant() switch
                {
                    "light" => ThemeAppearance.Light,
                    "dark" => ThemeAppearance.Dark,
                    _ => throw new ArgumentException($"--theme must be light or dark, but was '{themeValue}'.", nameof(args))
                };
            }
            else if (TryReadOption(args, ref i, "--density", out var densityValue))
            {
                compact = densityValue.Trim().ToLowerInvariant() switch
                {
                    "default" => false,
                    "compact" => true,
                    _ => throw new ArgumentException($"--density must be default or compact, but was '{densityValue}'.", nameof(args))
                };
            }
            else if (TryReadOption(args, ref i, "--locale", out var localeValue))
            {
                locale = localeValue.Trim().ToLowerInvariant() switch
                {
                    "zh-cn" => LanguageTags.ZhCN,
                    "en-us" => LanguageTags.EnUS,
                    _ => LanguageTags.EnUS
                };
            }
            else if (TryReadOption(args, ref i, "--window-size", out var sizeValue))
            {
                var parts = sizeValue.Split('x', 'X');
                if (parts.Length == 2 &&
                    double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var width) &&
                    double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var height) &&
                    width > 0 && height > 0)
                {
                    windowSize = (width, height);
                }
            }
        }

        return new GalleryLaunchOptions
        {
            WindowingPlatform = platform,
            InitialRoute = route,
            InitialDesignLanguage = designLanguage,
            InitialAppearance = appearance,
            InitialCompact = compact,
            InitialLocale = locale,
            InitialWindowSize = windowSize
        };
    }

    private static bool TryReadOption(string[] args, ref int index, string optionName, out string value)
    {
        var current = args[index];
        if (current.StartsWith(optionName + "=", StringComparison.OrdinalIgnoreCase))
        {
            value = current[(optionName.Length + 1)..];
            return true;
        }

        if (string.Equals(current, optionName, StringComparison.OrdinalIgnoreCase))
        {
            if (++index >= args.Length)
            {
                throw new ArgumentException($"{optionName} requires a value.", nameof(args));
            }
            value = args[index];
            return true;
        }

        value = string.Empty;
        return false;
    }
}
