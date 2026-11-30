using AtomUI.Toolkits.GalleryBase.Controls;
using ThemeIntGallery.Features.ShowCases;

namespace ThemeIntGallery.Features.Foundations;

public partial class ColorsPage : GalleryReactiveUserControl<ShowCasePageViewModel<ColorsPage>>
{
    public const string Route = "Colors";

    public ColorsPage()
    {
        InitializeComponent();
    }
}
