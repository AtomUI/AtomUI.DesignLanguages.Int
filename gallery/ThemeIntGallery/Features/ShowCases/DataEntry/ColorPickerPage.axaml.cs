using AtomUI.Toolkits.GalleryBase.Controls;

namespace ThemeIntGallery.Features.ShowCases;

public partial class ColorPickerPage : GalleryReactiveUserControl<ShowCasePageViewModel<ColorPickerPage>>
{
    public const string Route = "ColorPicker";

    public ColorPickerPage()
    {
        InitializeComponent();
    }
}
