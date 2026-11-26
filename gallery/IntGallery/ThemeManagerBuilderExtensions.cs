using AtomUI;
using AtomUI.Generated.IntGallery;
using AtomUI.Toolkits.GalleryBase;

namespace IntGallery;

public static class ThemeManagerBuilderExtensions
{
    public static IAtomUIBuilder UseGalleryControls(this IAtomUIBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        GeneratedControlTokenRuleRegistration.Register(builder.Theme);
        return PackageMetadata.Definition.Register(builder, static package => package
            .DependsOn(static root => root.UseGalleryBase(IntGalleryModule.Configure)));
    }
}
