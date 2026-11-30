using Avalonia.Media;

namespace ThemeIntGallery.Workspace;

/// <summary>A named neutral color offered by the Gallery Theme menu when supported by the active language.</summary>
internal sealed record GalleryNeutralSwatch(string Name, Color Color);

/// <summary>Neutral color swatches for languages declaring a replaceable neutral base seed.</summary>
internal static class GalleryNeutralSwatches
{
    public static IReadOnlyList<GalleryNeutralSwatch> For(string designLanguage, Color? baseColor)
    {
        if (baseColor is { } own)
        {
            return [new GalleryNeutralSwatch(designLanguage, own)];
        }

        return [];
    }
}
