using Avalonia.Media;

namespace ThemeIntGallery.Workspace;

/// <summary>A named brand color offered by the Gallery Theme menu.</summary>
internal sealed record GalleryBrandSwatch(string Name, Color Color);

/// <summary>
/// Curated brand color seed presets offered under Theme → Brand Color for <c>Int</c> and other design languages.
/// </summary>
#pragma warning disable ATOMUIGEN044 // Seed color preset catalog for ThemeSelection, not control styling
internal static class GalleryBrandSwatches
{
    public const string IntLanguageId = "Int";
    public const string AntDesignLanguageId = "AntDesign";

    /// <summary>JetBrains Int UI accent colors and AtomUI named colors.</summary>
    public static IReadOnlyList<GalleryBrandSwatch> IntNamed { get; } =
    [
        new("Int Blue", Color.Parse("#3574F0")),
        new("Polar Green", Color.Parse("#52C41A")),
        new("Sunset Orange", Color.Parse("#FA8C16")),
        new("Golden Purple", Color.Parse("#722ED1")),
        new("Magenta", Color.Parse("#EB2F96"))
    ];

    /// <summary>The 500 stops of the Tailwind palette offered alongside named presets.</summary>
    public static IReadOnlyList<GalleryBrandSwatch> Tailwind500 { get; } =
    [
        new("Emerald", Color.Parse("#10B981")),
        new("Green", Color.Parse("#22C55E")),
        new("Lime", Color.Parse("#84CC16")),
        new("Orange", Color.Parse("#F97316")),
        new("Amber", Color.Parse("#F59E0B")),
        new("Yellow", Color.Parse("#EAB308")),
        new("Teal", Color.Parse("#14B8A6")),
        new("Cyan", Color.Parse("#06B6D4")),
        new("Sky", Color.Parse("#0EA5E9")),
        new("Blue", Color.Parse("#3B82F6")),
        new("Indigo", Color.Parse("#6366F1")),
        new("Violet", Color.Parse("#8B5CF6")),
        new("Purple", Color.Parse("#A855F7")),
        new("Fuchsia", Color.Parse("#D946EF")),
        new("Pink", Color.Parse("#EC4899")),
        new("Rose", Color.Parse("#F43F5E")),
        new("Red", Color.Parse("#EF4444"))
    ];

    public static IReadOnlyList<GalleryBrandSwatch> For(string designLanguage, string baseName, Color? baseColor)
    {
        var result = new List<GalleryBrandSwatch>();
        if (string.Equals(designLanguage, IntLanguageId, StringComparison.Ordinal))
        {
            if (baseColor is { } intAccent && !IntNamed.Any(s => s.Color == intAccent))
            {
                result.Add(new GalleryBrandSwatch(baseName, intAccent));
            }
            AddDistinct(result, IntNamed);
            AddDistinct(result, Tailwind500);
            return result;
        }

        if (baseColor is { } accent)
        {
            result.Add(new GalleryBrandSwatch(baseName, accent));
        }
        AddDistinct(result, IntNamed);
        AddDistinct(result, Tailwind500);
        return result;
    }

    private static void AddDistinct(List<GalleryBrandSwatch> target, IReadOnlyList<GalleryBrandSwatch> source)
    {
        foreach (var swatch in source)
        {
            if (!target.Any(existing => existing.Color == swatch.Color))
            {
                target.Add(swatch);
            }
        }
    }
}
