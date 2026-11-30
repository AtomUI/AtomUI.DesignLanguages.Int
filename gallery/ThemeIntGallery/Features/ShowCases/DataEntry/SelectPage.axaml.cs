using AtomUI.Toolkits.GalleryBase.Controls;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// Select dropdown showcase page demonstrating single/multi-select and interactive toolbar dropdowns.
/// </summary>
public partial class SelectPage : GalleryReactiveUserControl<SelectPageViewModel>
{
    public const string Route = "Select";

    public SelectPage()
    {
        InitializeComponent();
    }
}
