using AtomUI;
using AtomUI.Generated.ThemeIntGallery;
using AtomUI.Toolkits.GalleryBase;

namespace ThemeIntGallery;

public static class ThemeManagerBuilderExtensions
{
    public static IAtomUIBuilder UseGalleryControls(this IAtomUIBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        GeneratedControlTokenRuleRegistration.Register(builder.Theme);
        return PackageMetadata.Definition.Register(builder, static package => package
            .DependsOn(static root => root.UseGalleryBase(ThemeIntGalleryModule.Configure)));
    }
}
