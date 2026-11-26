using AtomUI.Toolkits.GalleryBase.Controls;
using IntGallery.Features.ShowCases;

namespace IntGallery.Features.Foundations;

public partial class ColorsPage : GalleryReactiveUserControl<ShowCasePageViewModel>
{
    public const string Route = "Colors";

    public ColorsPage()
    {
        InitializeComponent();
    }
}
