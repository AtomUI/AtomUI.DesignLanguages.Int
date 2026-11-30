using AtomUI.Toolkits.GalleryBase.Controls;

namespace ThemeIntGallery.Features.ShowCases;

public partial class TagPage : GalleryReactiveUserControl<ShowCasePageViewModel<TagPage>>
{
    public const string Route = "Tag";

    public TagPage()
    {
        InitializeComponent();
    }
}
