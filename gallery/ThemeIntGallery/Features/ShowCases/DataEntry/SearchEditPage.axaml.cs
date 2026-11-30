using AtomUI.Toolkits.GalleryBase.Controls;

namespace ThemeIntGallery.Features.ShowCases;

public partial class SearchEditPage : GalleryReactiveUserControl<ShowCasePageViewModel<SearchEditPage>>
{
    public const string Route = "SearchEdit";

    public SearchEditPage()
    {
        InitializeComponent();
    }
}
