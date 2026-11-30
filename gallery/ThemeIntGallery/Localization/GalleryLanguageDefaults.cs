using System.Globalization;
using AtomUI.Localization;

namespace ThemeIntGallery.Localization;

public static class GalleryLanguageDefaults
{
    public static LanguageTag Resolve(CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(culture);
        var languageTag = culture.IetfLanguageTag;
        if (languageTag.Equals("zh-CN", StringComparison.OrdinalIgnoreCase) ||
            languageTag.Equals("zh-SG", StringComparison.OrdinalIgnoreCase) ||
            languageTag.StartsWith("zh-Hans-", StringComparison.OrdinalIgnoreCase) ||
            languageTag.Equals("zh-Hans", StringComparison.OrdinalIgnoreCase) ||
            languageTag.Equals("zh", StringComparison.OrdinalIgnoreCase))
        {
            return LanguageTags.ZhCN;
        }

        return LanguageTags.EnUS;
    }
}
