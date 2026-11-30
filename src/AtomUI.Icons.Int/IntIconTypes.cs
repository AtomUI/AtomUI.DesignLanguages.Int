using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace AtomUI.Icons.Int;

/// <summary>
/// Controls which JetBrains Int UI palette/geometry variant an <see cref="IntIcon"/> renders.
/// </summary>
public enum IntIconThemeMode
{
    /// <summary>
    /// Automatically follows the active Avalonia <see cref="Avalonia.Styling.ThemeVariant"/> (Light or Dark).
    /// </summary>
    Auto = 0,

    /// <summary>
    /// Forces the official JetBrains Int UI Light theme palette and geometry.
    /// </summary>
    Light = 1,

    /// <summary>
    /// Forces the official JetBrains Int UI Dark theme palette and geometry.
    /// </summary>
    Dark = 2
}

public readonly record struct IntGradientStop(double Offset, uint Argb);

public abstract class IntIconPaint
{
    private IBrush? _cachedBrush;

    internal IBrush GetBrush() => _cachedBrush ??= BuildBrush();

    protected abstract IBrush BuildBrush();
}

public sealed class IntSolidPaint : IntIconPaint
{
    public uint Argb { get; }

    public IntSolidPaint(uint argb)
    {
        Argb = argb;
    }

    protected override IBrush BuildBrush()
    {
        return new ImmutableSolidColorBrush(Color.FromUInt32(Argb));
    }
}

public sealed class IntLinearGradientPaint : IntIconPaint
{
    public double X1 { get; }
    public double Y1 { get; }
    public double X2 { get; }
    public double Y2 { get; }
    public bool UserSpaceOnUse { get; }
    public Matrix? Transform { get; }
    public IReadOnlyList<IntGradientStop> Stops { get; }

    public IntLinearGradientPaint(
        double x1,
        double y1,
        double x2,
        double y2,
        bool userSpaceOnUse,
        Matrix? transform,
        IntGradientStop[] stops)
    {
        X1 = x1;
        Y1 = y1;
        X2 = x2;
        Y2 = y2;
        UserSpaceOnUse = userSpaceOnUse;
        Transform = transform;
        Stops = stops;
    }

    protected override IBrush BuildBrush()
    {
        var unit = UserSpaceOnUse ? RelativeUnit.Absolute : RelativeUnit.Relative;
        var stops = new GradientStops();
        for (var i = 0; i < Stops.Count; i++)
        {
            stops.Add(new GradientStop(Color.FromUInt32(Stops[i].Argb), Stops[i].Offset));
        }

        var brush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(X1, Y1, unit),
            EndPoint = new RelativePoint(X2, Y2, unit),
            GradientStops = stops
        };

        if (Transform.HasValue && !Transform.Value.IsIdentity)
        {
            brush.TransformOrigin = new RelativePoint(0, 0, RelativeUnit.Absolute);
            brush.Transform = new MatrixTransform(Transform.Value);
        }

        return brush;
    }
}

public sealed class IntRadialGradientPaint : IntIconPaint
{
    public double Cx { get; }
    public double Cy { get; }
    public double R { get; }
    public double Fx { get; }
    public double Fy { get; }
    public bool UserSpaceOnUse { get; }
    public Matrix? Transform { get; }
    public IReadOnlyList<IntGradientStop> Stops { get; }

    public IntRadialGradientPaint(
        double cx,
        double cy,
        double r,
        double fx,
        double fy,
        bool userSpaceOnUse,
        Matrix? transform,
        IntGradientStop[] stops)
    {
        Cx = cx;
        Cy = cy;
        R = r;
        Fx = fx;
        Fy = fy;
        UserSpaceOnUse = userSpaceOnUse;
        Transform = transform;
        Stops = stops;
    }

    protected override IBrush BuildBrush()
    {
        var unit = UserSpaceOnUse ? RelativeUnit.Absolute : RelativeUnit.Relative;
        var stops = new GradientStops();
        for (var i = 0; i < Stops.Count; i++)
        {
            stops.Add(new GradientStop(Color.FromUInt32(Stops[i].Argb), Stops[i].Offset));
        }

        var brush = new RadialGradientBrush
        {
            Center = new RelativePoint(Cx, Cy, unit),
            GradientOrigin = new RelativePoint(Fx, Fy, unit),
            RadiusX = new RelativeScalar(R, unit),
            RadiusY = new RelativeScalar(R, unit),
            GradientStops = stops
        };

        if (Transform.HasValue && !Transform.Value.IsIdentity)
        {
            brush.TransformOrigin = new RelativePoint(0, 0, RelativeUnit.Absolute);
            brush.Transform = new MatrixTransform(Transform.Value);
        }

        return brush;
    }
}

public sealed class IntClipDef
{
    public string PathData { get; }
    public Matrix? Transform { get; }

    private Geometry? _cachedGeometry;

    public IntClipDef(string pathData, Matrix? transform = null)
    {
        PathData = pathData;
        Transform = transform;
    }

    internal Geometry GetGeometry()
    {
        if (_cachedGeometry is not null)
        {
            return _cachedGeometry;
        }

        var geo = StreamGeometry.Parse(PathData);
        if (Transform.HasValue && !Transform.Value.IsIdentity)
        {
            geo.Transform = new MatrixTransform(Transform.Value);
        }

        _cachedGeometry = geo;
        return geo;
    }
}

public sealed class IntIconLayer
{
    private Geometry? _cachedGeometry;
    private IPen? _cachedPen;

    public string? PathData { get; init; }
    public Rect? RectBounds { get; init; }
    public Point? Center { get; init; }
    public double RadiusX { get; init; }
    public double RadiusY { get; init; }
    public Point[]? Points { get; init; }
    public bool IsPolygonClosed { get; init; } = true;

    public string? Text { get; init; }
    public string? FontFamilyName { get; init; }
    public double TextX { get; init; }
    public double TextY { get; init; }
    public double FontSize { get; init; }
    public bool TextBold { get; init; }
    public string? TextAnchor { get; init; }

    public IntIconPaint? Fill { get; init; }
    public IntIconPaint? Stroke { get; init; }
    public double StrokeWidth { get; init; } = 1.0;
    public PenLineCap StrokeLineCap { get; init; } = PenLineCap.Flat;
    public PenLineJoin StrokeLineJoin { get; init; } = PenLineJoin.Miter;
    public double StrokeMiterLimit { get; init; } = 4.0;
    public double Opacity { get; init; } = 1.0;
    public Matrix? Transform { get; init; }
    public IntClipDef[]? GroupClips { get; init; }
    public IntClipDef[]? LocalClips { get; init; }

    internal Geometry? GetGeometry()
    {
        if (_cachedGeometry is not null)
        {
            return _cachedGeometry;
        }

        if (!string.IsNullOrEmpty(PathData))
        {
            _cachedGeometry = StreamGeometry.Parse(PathData);
        }
        else if (RectBounds.HasValue)
        {
            _cachedGeometry = new RectangleGeometry(RectBounds.Value, RadiusX, RadiusY);
        }
        else if (Center.HasValue)
        {
            _cachedGeometry = new EllipseGeometry
            {
                Center = Center.Value,
                RadiusX = RadiusX,
                RadiusY = RadiusY
            };
        }
        else if (Points is { Length: > 0 })
        {
            _cachedGeometry = new PolylineGeometry(Points, IsPolygonClosed);
        }

        return _cachedGeometry;
    }

    internal IPen? GetStrokePen(IBrush? overrideBrush)
    {
        if (Stroke is null || StrokeWidth <= 0)
        {
            return null;
        }

        if (overrideBrush is not null)
        {
            return new Pen(overrideBrush, StrokeWidth, null, StrokeLineCap, StrokeLineJoin, StrokeMiterLimit);
        }

        return _cachedPen ??= new Pen(
            Stroke.GetBrush(),
            StrokeWidth,
            null,
            StrokeLineCap,
            StrokeLineJoin,
            StrokeMiterLimit);
    }

    internal IBrush? GetFillBrush(IBrush? overrideBrush)
    {
        if (Fill is null)
        {
            return null;
        }

        return overrideBrush ?? Fill.GetBrush();
    }
}
