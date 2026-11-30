using System.Globalization;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Data;
using Avalonia.Media;
using Avalonia.Styling;

namespace AtomUI.Icons.Int;

/// <summary>
/// Base icon control for JetBrains Int UI vector icons.
/// Preserves exact upstream ViewBox proportions, multi-color paints, gradients, strokes,
/// clip paths, transforms, and automatic Light/Dark theme switching without zoom-to-fit distortion.
/// </summary>
public class IntIcon : Icon
{
    public static readonly StyledProperty<IntIconThemeMode> ThemeModeProperty =
        AvaloniaProperty.Register<IntIcon, IntIconThemeMode>(nameof(ThemeMode), IntIconThemeMode.Auto);

    private IBrush? _explicitStrokeBrush;
    private IBrush? _explicitFillBrush;
    private IBrush? _templatedStrokeBrush;
    private IBrush? _templatedFillBrush;

    static IntIcon()
    {
        AffectsRender<IntIcon>(ThemeModeProperty, IsEnabledProperty);
    }

    public IntIcon()
    {
        ActualThemeVariantChanged += HandleActualThemeVariantChanged;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == StrokeBrushProperty)
        {
            var value = change.GetNewValue<IBrush?>();
            if (change.Priority <= BindingPriority.LocalValue)
            {
                _explicitStrokeBrush = value;
            }
            else if (change.Priority <= BindingPriority.Template)
            {
                _explicitStrokeBrush  = null;
                _templatedStrokeBrush = value;
            }
            else
            {
                _explicitStrokeBrush  = null;
                _templatedStrokeBrush = null;
            }
            InvalidateVisual();
        }
        else if (change.Property == FillBrushProperty)
        {
            var value = change.GetNewValue<IBrush?>();
            if (change.Priority <= BindingPriority.LocalValue)
            {
                _explicitFillBrush = value;
            }
            else if (change.Priority <= BindingPriority.Template)
            {
                _explicitFillBrush  = null;
                _templatedFillBrush = value;
            }
            else
            {
                _explicitFillBrush  = null;
                _templatedFillBrush = null;
            }
            InvalidateVisual();
        }
    }

    /// <summary>
    /// Gets or sets whether this icon follows the active theme variant (<see cref="IntIconThemeMode.Auto"/>)
    /// or forces the official Light or Dark palette.
    /// </summary>
    public IntIconThemeMode ThemeMode
    {
        get => GetValue(ThemeModeProperty);
        set => SetValue(ThemeModeProperty, value);
    }

    internal virtual bool HasGeneratedGeometryMetadata => false;
    internal virtual Rect GeneratedViewBox => default;
    internal virtual Rect? GeneratedRawViewBox => null;
    internal virtual Rect? GeneratedDarkViewBox => null;
    internal virtual Rect? GeneratedDarkRawViewBox => null;
    internal virtual Rect GeneratedGeometryBounds => default;
    internal virtual Matrix GeneratedZoomMatrix => Matrix.Identity;
    internal virtual bool IsMonochrome => false;
    internal virtual IReadOnlyList<IntIconLayer> LightLayers => Array.Empty<IntIconLayer>();
    internal virtual IReadOnlyList<IntIconLayer>? DarkLayers => null;

    protected override IList<DrawingInstruction> DrawingInstructions => Array.Empty<DrawingInstruction>();

    protected override Matrix CalculateGlobalGeometryMatrix()
    {
        // JetBrains Int UI icons rely on exact optical padding inside their native 16x16 / 14x14 / 20x20 grid.
        return Matrix.Identity;
    }

    private void HandleActualThemeVariantChanged(object? sender, EventArgs e)
    {
        if (ThemeMode == IntIconThemeMode.Auto)
        {
            InvalidateVisual();
        }
    }

    internal bool ResolveUseDarkLayers()
    {
        return ThemeMode switch
        {
            IntIconThemeMode.Dark => true,
            IntIconThemeMode.Light => false,
            _ => ActualThemeVariant == ThemeVariant.Dark
        };
    }

    public override void Render(DrawingContext context)
    {
        var bounds = Bounds;
        if (Background is not null)
        {
            context.FillRectangle(Background, new Rect(bounds.Size));
        }

        var useDark = ResolveUseDarkLayers();
        var layers = useDark ? (DarkLayers ?? LightLayers) : LightLayers;
        var activeViewBox = useDark && GeneratedDarkViewBox.HasValue ? GeneratedDarkViewBox.Value : ViewBox;
        var rawViewBox = useDark
            ? (GeneratedDarkRawViewBox ?? GeneratedRawViewBox ?? activeViewBox)
            : (GeneratedRawViewBox ?? activeViewBox);
        if (layers.Count == 0 || activeViewBox.Width <= 0 || activeViewBox.Height <= 0)
        {
            return;
        }

        var destSize = bounds.Size;
        if (destSize.Width <= 0 || destSize.Height <= 0)
        {
            destSize = DesiredSize.Deflate(Margin);
        }
        if (destSize.Width <= 0 || destSize.Height <= 0)
        {
            return;
        }

        // Standard SVG preserveAspectRatio="xMidYMid meet" with overflow="hidden" viewport clip
        var scale = Math.Min(destSize.Width / activeViewBox.Width, destSize.Height / activeViewBox.Height);
        var renderedWidth = activeViewBox.Width * scale;
        var renderedHeight = activeViewBox.Height * scale;
        var offsetX = (destSize.Width - renderedWidth) * 0.5;
        var offsetY = (destSize.Height - renderedHeight) * 0.5;

        var viewportRect = new Rect(offsetX, offsetY, renderedWidth, renderedHeight);
        var viewBoxMatrix =
            Matrix.CreateTranslation(-activeViewBox.X, -activeViewBox.Y) *
            Matrix.CreateScale(scale, scale) *
            Matrix.CreateTranslation(offsetX, offsetY);

        // Allow brush tinting on monochrome icons when:
        // 1) A caller explicitly supplies StrokeBrush/FillBrush at LocalValue/Animation priority, OR
        // 2) A host control template (e.g., Primary/Danger Button, SplitButton, Link, Disabled state) supplies a
        //    high-contrast solid foreground, semantic accent color, or disabled brush.
        // Default neutral ColorText on standard enabled surfaces preserves authentic JetBrains Int UI icon tones.
        var monoOverride = ResolveMonochromeOverride(useDark);

        using var viewportClip = context.PushClip(viewportRect);
        using var viewBoxTransform = context.PushTransform(viewBoxMatrix);
        using var rawClip = rawViewBox.Equals(activeViewBox) ? default : context.PushClip(rawViewBox);

        for (var i = 0; i < layers.Count; i++)
        {
            RenderLayer(context, layers[i], monoOverride);
        }
    }

    internal IBrush? ResolveMonochromeOverride() => ResolveMonochromeOverride(ResolveUseDarkLayers());

    internal IBrush? ResolveMonochromeOverride(bool useDark)
    {
        if (!IsMonochrome)
        {
            return null;
        }

        if ((_explicitStrokeBrush ?? _explicitFillBrush) is { } explicitBrush)
        {
            return explicitBrush;
        }

        var templated = _templatedStrokeBrush ?? _templatedFillBrush;
        if (templated is ISolidColorBrush solid)
        {
            var c = solid.Color;
            if (!IsEffectivelyEnabled || c.A < 255)
            {
                return solid;
            }

            var maxChannel = Math.Max(c.R, Math.Max(c.G, c.B));
            var minChannel = Math.Min(c.R, Math.Min(c.G, c.B));
            var chroma = maxChannel - minChannel;
            if (chroma >= 36)
            {
                // Semantic accent tint (e.g., Primary blue link, Danger red action, Success green)
                return solid;
            }

            var luma = (0.2126 * c.R + 0.7152 * c.G + 0.0722 * c.B) / 255.0;
            if (!useDark && luma >= 0.72)
            {
                // Light-on-dark/solid surface (e.g., White icon inside Primary blue / Danger red button)
                return solid;
            }

            if (useDark && (luma <= 0.28 || luma >= 0.96))
            {
                // Pure white on solid accent button or dark icon on bright solid surface in Dark mode
                return solid;
            }
        }

        return null;
    }

    private static void RenderLayer(DrawingContext context, IntIconLayer layer, IBrush? monoOverride)
    {
        var pushed = new Stack<DrawingContext.PushedState>(6);
        try
        {
            if (layer.GroupClips is { Length: > 0 } groupClips)
            {
                for (var i = 0; i < groupClips.Length; i++)
                {
                    pushed.Push(context.PushGeometryClip(groupClips[i].GetGeometry()));
                }
            }

            if (layer.Transform.HasValue && !layer.Transform.Value.IsIdentity)
            {
                pushed.Push(context.PushTransform(layer.Transform.Value));
            }

            if (layer.LocalClips is { Length: > 0 } localClips)
            {
                for (var i = 0; i < localClips.Length; i++)
                {
                    pushed.Push(context.PushGeometryClip(localClips[i].GetGeometry()));
                }
            }

            if (layer.Opacity < 1.0)
            {
                pushed.Push(context.PushOpacity(layer.Opacity));
            }

            if (!string.IsNullOrEmpty(layer.Text))
            {
                var brush = layer.GetFillBrush(monoOverride);
                if (brush is not null)
                {
                    var fontFamily = string.Equals(layer.FontFamilyName, "monospace", StringComparison.OrdinalIgnoreCase)
                        ? new FontFamily("Menlo, Consolas, DejaVu Sans Mono, monospace")
                        : !string.IsNullOrEmpty(layer.FontFamilyName)
                            ? new FontFamily(layer.FontFamilyName)
                            : FontFamily.Default;
                    var typeface = new Typeface(
                        fontFamily,
                        FontStyle.Normal,
                        layer.TextBold ? FontWeight.Bold : FontWeight.Normal);
                    var formatted = new FormattedText(
                        layer.Text,
                        CultureInfo.InvariantCulture,
                        FlowDirection.LeftToRight,
                        typeface,
                        layer.FontSize > 0 ? layer.FontSize : 8.0,
                        brush);
                    var x = layer.TextX;
                    if (string.Equals(layer.TextAnchor, "middle", StringComparison.OrdinalIgnoreCase))
                    {
                        x -= formatted.Width * 0.5;
                    }
                    else if (string.Equals(layer.TextAnchor, "end", StringComparison.OrdinalIgnoreCase))
                    {
                        x -= formatted.Width;
                    }
                    var y = layer.TextY - formatted.Baseline;
                    context.DrawText(formatted, new Point(x, y));
                }
                return;
            }

            var geometry = layer.GetGeometry();
            if (geometry is null)
            {
                return;
            }

            var fillBrush = layer.GetFillBrush(monoOverride);
            var strokePen = layer.GetStrokePen(monoOverride);
            if (fillBrush is not null || strokePen is not null)
            {
                context.DrawGeometry(fillBrush, strokePen, geometry);
            }
        }
        finally
        {
            while (pushed.Count > 0)
            {
                pushed.Pop().Dispose();
            }
        }
    }
}
