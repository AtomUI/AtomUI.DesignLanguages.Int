using AtomUI.Toolkits.GalleryBase.Controls;

namespace ThemeIntGallery.Features.ShowCases;

public partial class SegmentedPage : GalleryReactiveUserControl<ShowCasePageViewModel<SegmentedPage>>
{
    public const string Route = "Segmented";

    public SegmentedPage()
    {
        InitializeComponent();
    }
}
