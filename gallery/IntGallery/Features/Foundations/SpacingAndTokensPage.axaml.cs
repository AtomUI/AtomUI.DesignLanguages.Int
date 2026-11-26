using AtomUI;
using AtomUI.Theme;
using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia;
using Avalonia.Controls;
using IntGallery.Features.ShowCases;

namespace IntGallery.Features.Foundations;

public sealed record TokenEntry(string Name, string Value);

public partial class SpacingAndTokensPage : GalleryReactiveUserControl<ShowCasePageViewModel>
{
    public const string Route = "SpacingAndTokens";

    private static readonly string[] InspectedTokenKeys =
    [
        "ColorPrimary", "ColorBgLayout", "ColorBgContainer", "ColorBgElevated",
        "ColorBorder", "ColorBorderSecondary", "ColorFocusBorder",
        "ColorText", "ColorTextSecondary", "ColorTextTertiary", "ColorTextDisabled",
        "ColorInfo", "ColorSuccess", "ColorWarning", "ColorError",
        "FontSize", "FontSizeSM", "FontSizeLG", "FontSizeHeading1", "FontSizeHeading2",
        "BorderRadiusXS", "BorderRadiusSM", "BorderRadius", "BorderRadiusLG",
        "ControlHeightSM", "ControlHeight", "ControlHeightLG",
        "PaddingXS", "PaddingSM", "Padding", "PaddingLG",
        "MarginXS", "MarginSM", "Margin", "MarginLG"
    ];

    private IThemeManager? _themeManager;
    private EventHandler<ThemeChangedEventArgs>? _themeChangedHandler;

    public SpacingAndTokensPage()
    {
        InitializeComponent();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _themeManager = Application.Current?.GetThemeManager();
        if (_themeManager is not null && _themeChangedHandler is null)
        {
            _themeChangedHandler = (_, _) => RefreshTokens();
            _themeManager.ThemeChanged += _themeChangedHandler;
        }
        RefreshTokens();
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

    private void HandleTokenFilterChanged(object? sender, TextChangedEventArgs e)
    {
        RefreshTokens();
    }

    private void RefreshTokens()
    {
        var current = _themeManager?.CurrentTheme;
        if (ActiveThemeSummary is not null)
        {
            ActiveThemeSummary.Text = current is null
                ? "Theme manager inactive."
                : $"Active theme: {current.ThemeId} · Appearance: {current.Appearance} · Variant: {ActualThemeVariant}";
        }

        var filter = TokenFilterInput?.Text?.Trim() ?? string.Empty;
        var entries = new List<TokenEntry>();
        foreach (var key in InspectedTokenKeys)
        {
            if (!string.IsNullOrEmpty(filter) && !key.Contains(filter, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var resolved = this.TryFindResource(key, ActualThemeVariant, out var value)
                ? value?.ToString() ?? "(null)"
                : "(unresolved)";
            entries.Add(new TokenEntry(key, resolved));
        }

        if (TokenList is not null)
        {
            TokenList.ItemsSource = entries;
        }
    }
}
