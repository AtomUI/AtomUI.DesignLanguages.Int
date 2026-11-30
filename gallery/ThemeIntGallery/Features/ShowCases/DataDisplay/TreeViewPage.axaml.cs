using AtomUI.Toolkits.GalleryBase.Controls;

namespace ThemeIntGallery.Features.ShowCases;

public partial class TreeViewPage : GalleryReactiveUserControl<ShowCasePageViewModel<TreeViewPage>>
{
    public const string Route = "TreeView";

    public TreeViewPage()
    {
        InitializeComponent();
    }
}
