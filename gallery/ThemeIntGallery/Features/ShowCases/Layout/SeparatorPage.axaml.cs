using AtomUI.Toolkits.GalleryBase.Controls;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// Separator showcase page demonstrating group headers, line variants, and interactive toolbar/inline dividers.
/// </summary>
public partial class SeparatorPage : GalleryReactiveUserControl<SeparatorPageViewModel>
{
    public const string Route = "Separator";

    public SeparatorPage()
    {
        InitializeComponent();
    }
}
