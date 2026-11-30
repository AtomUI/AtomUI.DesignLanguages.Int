using AtomUI.Theme.Resources;
using Avalonia.Markup.Xaml;

namespace ThemeIntGallery.Controls;

internal sealed class GalleryControlThemesProvider : ControlThemesProvider
{
    public GalleryControlThemesProvider()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
