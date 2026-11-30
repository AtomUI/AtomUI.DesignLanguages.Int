using AtomUI.Toolkits.GalleryBase.Controls;

namespace ThemeIntGallery.Features.ShowCases;

public partial class ListBoxPage : GalleryReactiveUserControl<ShowCasePageViewModel<ListBoxPage>>
{
    public const string Route = "ListBox";

    public ListBoxPage()
    {
        InitializeComponent();
    }
}
