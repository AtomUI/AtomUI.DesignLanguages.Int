using AtomUI.Theme.Resources;
using Avalonia.Markup.Xaml;

namespace IntGallery.Controls;

internal sealed class GalleryControlThemesProvider : ControlThemesProvider
{
    public GalleryControlThemesProvider()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
