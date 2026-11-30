using AtomUI.Toolkits.GalleryBase.Controls;

namespace ThemeIntGallery.Features.ShowCases;

public partial class DatePickerPage : GalleryReactiveUserControl<ShowCasePageViewModel<DatePickerPage>>
{
    public const string Route = "DatePicker";

    public DatePickerPage()
    {
        InitializeComponent();
    }
}
