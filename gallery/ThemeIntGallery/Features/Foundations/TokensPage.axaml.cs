using System.Globalization;
using AtomUI;
using AtomUI.Theme;
using AtomUI.Theme.Schema;
using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using ThemeIntGallery.Features.ShowCases;

namespace ThemeIntGallery.Features.Foundations;

public sealed record RuntimeTokenEntry(string Name, string Value, IBrush? SwatchBrush = null)
{
    public bool HasSwatch => SwatchBrush is not null;
}

public partial class TokensPage : GalleryReactiveUserControl<ShowCasePageViewModel<TokensPage>>
{
    public const string Route = "Tokens";

    private static readonly string[] InspectedTokenKeys =
    [
        "ColorPrimary", "ColorPrimaryHover", "ColorPrimaryActive", "ColorPrimaryBg",
        "ColorBgLayout", "ColorBgContainer", "ColorBgElevated", "ColorBgSpotlight",
        "ColorBorder", "ColorBorderSecondary", "ColorFocusBorder",
        "ColorText", "ColorTextSecondary", "ColorTextTertiary", "ColorTextDisabled", "ColorTextLightSolid",
        "ColorInfo", "ColorSuccess", "ColorWarning", "ColorError",
        "ControlItemBgHover", "ControlItemBgActive", "ControlItemBgActiveDisabled",
        "FontSize", "FontSizeSM", "FontSizeLG", "FontSizeHeading1", "FontSizeHeading2",
        "BorderRadiusXS", "BorderRadiusSM", "BorderRadius", "BorderRadiusLG",
        "ControlHeightSM", "ControlHeight", "ControlHeightLG",
        "PaddingXS", "PaddingSM", "Padding", "PaddingLG",
        "MarginXS", "MarginSM", "Margin", "MarginLG",
        "LineWidth", "LineWidthFocus",
        "StateTransitionDurationFast", "StateTransitionDuration", "StateTransitionDurationPress",
        "MotionDurationEnter", "MotionDurationLeave", "EnableMotion", "EnableInteractionEffect"
    ];

    private IThemeManager? _themeManager;
    private EventHandler<ThemeChangedEventArgs>? _themeChangedHandler;

    public TokensPage()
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
        if (ActiveVariantSummary is not null)
        {
            ActiveVariantSummary.Text = current is null
                ? "Theme manager inactive."
                : $"Active theme: {current.ThemeId} · Appearance: {current.Appearance} · Density: {current.Variant.Density}";
        }

        var filter = TokenFilterInput?.Text?.Trim() ?? string.Empty;
        var entries = new List<RuntimeTokenEntry>();
        foreach (var key in InspectedTokenKeys)
        {
            if (!string.IsNullOrEmpty(filter) && !key.Contains(filter, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var resourceKey = GlobalTokenSchema.Get(key).ResourceKey;
            if (this.TryFindResource(resourceKey, ActualThemeVariant, out var value) && value is not null)
            {
                entries.Add(FormatEntry(key, value));
            }
            else
            {
                entries.Add(new RuntimeTokenEntry(key, "(unresolved)"));
            }
        }

        if (TokenList is not null)
        {
            TokenList.ItemsSource = entries;
        }
    }

    private static RuntimeTokenEntry FormatEntry(string key, object value)
    {
        return value switch
        {
            ISolidColorBrush brush => new RuntimeTokenEntry(key, FormatColor(brush.Color), brush),
            Color color => new RuntimeTokenEntry(key, FormatColor(color), new SolidColorBrush(color)),
            double number => new RuntimeTokenEntry(key, number.ToString("0.##", CultureInfo.InvariantCulture)),
            CornerRadius radius => new RuntimeTokenEntry(key, radius.IsUniform
                ? radius.TopLeft.ToString("0.##", CultureInfo.InvariantCulture)
                : radius.ToString()),
            Thickness thickness => new RuntimeTokenEntry(key, thickness.IsUniform
                ? thickness.Left.ToString("0.##", CultureInfo.InvariantCulture)
                : thickness.ToString()),
            TimeSpan duration => new RuntimeTokenEntry(key, $"{duration.TotalMilliseconds:0.##} ms"),
            _ => new RuntimeTokenEntry(key, value.ToString() ?? "(null)")
        };
    }

    private static string FormatColor(Color color)
    {
        return color.A == 255
            ? $"#{color.R:X2}{color.G:X2}{color.B:X2}"
            : $"#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}";
    }
}
