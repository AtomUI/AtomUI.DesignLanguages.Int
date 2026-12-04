using System.Reflection;

namespace ThemeIntGallery;

public static class GalleryVersionInfo
{
    private const string IntVersionMetadataKey = "IntVersion";
    private const string AtomUIFontsVersionMetadataKey = "AtomUIFontsVersion";
    private const string AtomUIVersionMetadataKey = "AtomUIVersion";
    private const string AvaloniaVersionMetadataKey = "AvaloniaVersion";

    public static string DisplayVersion => $"v{Version}";

    public static string AtomUIBaselineLabel => $"AtomUI {AtomUIVersion}";

    public static string Version =>
        ReadMetadata(IntVersionMetadataKey)
        ?? typeof(GalleryVersionInfo).Assembly.GetName().Version?.ToString(3)
        ?? "6.3.2";

    public static string AtomUIVersion => ReadMetadata(AtomUIVersionMetadataKey) ?? "6.3.2";

    internal static string AtomUIFontsVersion => ReadMetadata(AtomUIFontsVersionMetadataKey)
        ?? throw new InvalidOperationException("The Gallery is missing its AtomUI.Fonts version metadata.");

    public static string AvaloniaVersion => ReadMetadata(AvaloniaVersionMetadataKey) ?? "12.2.0";

    private static string? ReadMetadata(string key)
    {
        var value = typeof(GalleryVersionInfo).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(attribute => string.Equals(attribute.Key, key, StringComparison.Ordinal))
            ?.Value;
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
