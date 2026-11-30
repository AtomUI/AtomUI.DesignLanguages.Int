using AtomUI;
using AtomUI.Theme;
using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia;

namespace ThemeIntGallery.Features.Foundations;

/// <summary>
/// Spacing and density foundation page displaying scale rulers, corner radius tokens, and interactive height alignment.
/// </summary>
public partial class SpacingPage : GalleryReactiveUserControl<SpacingPageViewModel>
{
    public const string Route = "Spacing";

    private IThemeManager? _themeManager;
    private EventHandler<ThemeChangedEventArgs>? _themeChangedHandler;

    public SpacingPage()
    {
        InitializeComponent();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _themeManager = Application.Current?.GetThemeManager();
        if (_themeManager is not null && _themeChangedHandler is null)
        {
            _themeChangedHandler = (_, _) => RefreshSummary();
            _themeManager.ThemeChanged += _themeChangedHandler;
        }
        RefreshSummary();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        RefreshSummary();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_themeManager is not null && _themeChangedHandler is not null)
        {
            _themeManager.ThemeChanged -= _themeChangedHandler;
            _themeChangedHandler = null;
        }
        _themeManager = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void RefreshSummary()
    {
        if (ViewModel is null)
        {
            return;
        }

        var current = _themeManager?.CurrentTheme ?? Application.Current?.GetThemeManager()?.CurrentTheme;
        ViewModel.ActiveThemeSummary = current is null
            ? "Theme manager inactive."
            : $"Active theme: {current.ThemeId} · Appearance: {current.Appearance} · Density: {current.Variant.Density}";
    }
}
