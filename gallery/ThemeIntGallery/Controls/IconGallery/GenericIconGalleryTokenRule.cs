using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace ThemeIntGallery.Controls;

[ControlTokenRule]
internal sealed class GenericIconGalleryTokenRule : IControlTokenRule<LanguageDesignToken, IconGalleryToken>
{
    public void Apply(in TokenEvaluationContext<LanguageDesignToken> context, ControlTokenTarget<IconGalleryToken> target)
    {
        var own = target.Own;
        var global = target.Global;
        own.SearchInputMargin = new Thickness(
            0,
            global.UniformlyMarginXS,
            global.UniformlyMarginXS,
            global.UniformlyMarginXS);
        own.GalleryIconSize = 48;
        own.InfoItemSize = 150;
    }
}
