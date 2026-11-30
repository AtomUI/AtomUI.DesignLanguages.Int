using AtomUI.Toolkits.GalleryBase.Controls;

namespace ThemeIntGallery.Features.ShowCases;

public partial class TabControlPage : GalleryReactiveUserControl<ShowCasePageViewModel<TabControlPage>>
{
    public const string Route = "TabControl";

    public TabControlPage()
    {
        InitializeComponent();
    }
}
