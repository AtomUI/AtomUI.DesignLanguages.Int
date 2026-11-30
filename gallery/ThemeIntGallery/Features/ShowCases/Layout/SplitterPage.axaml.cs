using AtomUI.Toolkits.GalleryBase.Controls;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// Splitter showcase page demonstrating horizontal, vertical, and lazy multi-pane layouts.
/// </summary>
public partial class SplitterPage : GalleryReactiveUserControl<SplitterPageViewModel>
{
    public const string Route = "Splitter";

    public SplitterPage()
    {
        InitializeComponent();
    }
}
