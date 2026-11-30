using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia.Controls;
using Avalonia.Interactivity;
using DesktopToolTip = AtomUI.Desktop.Controls.ToolTip;

namespace ThemeIntGallery.Features.ShowCases;

public partial class ToolTipPage : GalleryReactiveUserControl<ToolTipPageViewModel>
{
    public const string Route = "ToolTip";

    public ToolTipPage()
    {
        InitializeComponent();
    }

    private void HandleToggleButtonToolTipClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Control control)
        {
            DesktopToolTip.SetIsOpen(control, !DesktopToolTip.GetIsOpen(control));
        }
    }
}
