using AtomUI.Desktop.Controls;
using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using DesktopButton = AtomUI.Desktop.Controls.Button;
using DesktopTextBlock = AtomUI.Desktop.Controls.TextBlock;
using Window = AtomUI.Desktop.Controls.Window;

namespace ThemeIntGallery.Features.ShowCases;

public partial class WindowPage : GalleryReactiveUserControl<WindowPageViewModel>
{
    public const string Route = "Window";

    private readonly List<Window> _spawnedWindows = [];

    public WindowPage()
    {
        InitializeComponent();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        foreach (var window in _spawnedWindows.ToArray())
        {
            window.Close();
        }
        _spawnedWindows.Clear();
        base.OnDetachedFromVisualTree(e);
    }

    private void HandleOpenSampleWindowClick(object? sender, RoutedEventArgs e)
    {
        ShowTrackedWindow(new Window
        {
            Title = "Int Sample Window — Active / Inactive TitleBar",
            Width = 520,
            Height = 320,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = CreateWindowBody(
                "Focus and blur this window to verify active vs inactive title bar colors, 1px frame border contrast, and caption controls.")
        });
    }

    private void HandleOpenUtilityWindowClick(object? sender, RoutedEventArgs e)
    {
        ShowTrackedWindow(new Window
        {
            Title = "Centered Utility Window",
            TitleAlignment = WindowTitleBarTitleAlignment.Center,
            IsMinimizeCaptionButtonVisible = false,
            IsMaximizeCaptionButtonVisible = false,
            Width = 440,
            Height = 260,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = CreateWindowBody(
                "Centered title bar alignment with minimize and maximize caption buttons hidden for compact tool/utility dialogs.")
        });
    }

    private void HandleOpenPinnedWindowClick(object? sender, RoutedEventArgs e)
    {
        ShowTrackedWindow(new Window
        {
            Title = "Pinnable Inspector Window",
            IsPinCaptionButtonVisible = true,
            Width = 480,
            Height = 280,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = CreateWindowBody(
                "Toggle the pin caption button in the title bar to keep this window above sibling desktop windows.")
        });
    }

    private void HandleOpenToolbarWindowClick(object? sender, RoutedEventArgs e)
    {
        var bodyText = new DesktopTextBlock
        {
            Text = "Demonstrates LeftAddOn and RightAddOn controls integrated inside the 40 DIP Int main title bar. Click any title bar action to test.",
            TextWrapping = Avalonia.Media.TextWrapping.Wrap
        };

        var projectButton = CreateTitleBarAction("Project", ButtonType.Text, () => bodyText.Text = "TitleBar LeftAddOn clicked: Project tool window toggled.");
        var vcsButton     = CreateTitleBarAction("VCS", ButtonType.Text, () => bodyText.Text = "TitleBar LeftAddOn clicked: VCS operations opened.");
        var runButton     = CreateTitleBarAction("Run", ButtonType.Primary, () => bodyText.Text = "TitleBar RightAddOn clicked: Build & Run launched.");

        ShowTrackedWindow(new Window
        {
            Title = "TitleBar Toolbar Composition",
            TitleAlignment = WindowTitleBarTitleAlignment.Center,
            LeftAddOn = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 4,
                VerticalAlignment = VerticalAlignment.Center,
                Children = { projectButton, vcsButton }
            },
            RightAddOn = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 4,
                VerticalAlignment = VerticalAlignment.Center,
                Children = { runButton }
            },
            Width = 560,
            Height = 320,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new StackPanel
            {
                Margin = new Thickness(20),
                Spacing = 10,
                Children = { bodyText }
            }
        });
    }

    private static DesktopButton CreateTitleBarAction(string content, ButtonType buttonType, Action onClick)
    {
        var button = new DesktopButton
        {
            ButtonType = buttonType,
            SizeType = AtomUI.CustomizableSizeType.Small,
            Content = content
        };
        button.Click += (_, _) => onClick();
        return button;
    }

    private static StackPanel CreateWindowBody(string message)
    {
        return new StackPanel
        {
            Margin = new Thickness(20),
            Spacing = 10,
            Children =
            {
                new DesktopTextBlock
                {
                    Text = message,
                    TextWrapping = Avalonia.Media.TextWrapping.Wrap
                }
            }
        };
    }

    private void ShowTrackedWindow(Window window)
    {
        _spawnedWindows.Add(window);
        window.Closed += (_, _) => _spawnedWindows.Remove(window);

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
