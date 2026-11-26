using AtomUI.Desktop.Controls;
using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Window = AtomUI.Desktop.Controls.Window;

namespace IntGallery.Features.ShowCases;

public partial class PickersAndWindowsPage : GalleryReactiveUserControl<ShowCasePageViewModel>
{
    public const string Route = "PickersAndWindows";

    public PickersAndWindowsPage()
    {
        InitializeComponent();
    }

    private void HandleOpenSampleWindowClick(object? sender, RoutedEventArgs e)
    {
        var window = new Window
        {
            Title = "Int Sample Window — Active / Inactive TitleBar",
            Width = 520,
            Height = 320,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new StackPanel
            {
                Margin = new Thickness(20),
                Spacing = 10,
                Children =
                {
                    new AtomUI.Desktop.Controls.TextBlock
                    {
                        Text = "Focus and blur this window to verify active vs inactive title bar colors and caption controls.",
                        TextWrapping = Avalonia.Media.TextWrapping.Wrap
                    }
                }
            }
        };

        if (TopLevel.GetTopLevel(this) is Avalonia.Controls.Window owner)
        {
            window.Show(owner);
        }
        else
        {
            window.Show();
        }
    }
}
