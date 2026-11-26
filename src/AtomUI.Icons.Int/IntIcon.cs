using AtomUI.Controls;
using Avalonia;

namespace AtomUI.Icons.Int;

/// <summary>
/// Base icon control for generated JetBrains Int UI vector icons.
/// </summary>
public class IntIcon : Icon
{
    private Rect? _geometryBounds;

    internal virtual bool HasGeneratedGeometryMetadata => false;
    internal virtual Rect GeneratedViewBox => default;
    internal virtual Rect GeneratedGeometryBounds => default;
    internal virtual Matrix GeneratedZoomMatrix => Matrix.Identity;

    protected override Matrix CalculateGlobalGeometryMatrix()
    {
        if (HasGeneratedGeometryMetadata)
        {
            return GeneratedViewBox.Equals(ViewBox)
                ? GeneratedZoomMatrix
                : CalculateZoomToFit(ViewBox, GeneratedGeometryBounds);
        }

        _geometryBounds ??= CalculateGeometryBounds();
        return CalculateZoomToFit(ViewBox, _geometryBounds ?? default);
    }

    private static Matrix CalculateZoomToFit(Rect viewbox, Rect iconBounds)
    {
        if (iconBounds.Width <= 0 && iconBounds.Height <= 0)
        {
            return Matrix.Identity;
        }

        var viewboxCenter = new Point(
            viewbox.Left + viewbox.Width / 2,
            viewbox.Top + viewbox.Height / 2);

        var leftDelta = iconBounds.Left - viewbox.Left;
        var rightDelta = viewbox.Right - iconBounds.Right;
        var topDelta = iconBounds.Top - viewbox.Top;
        var bottomDelta = viewbox.Bottom - iconBounds.Bottom;

        var minDelta = Math.Min(Math.Min(leftDelta, rightDelta), Math.Min(topDelta, bottomDelta)) / 2;

        var iconLeftDist = iconBounds.Left - viewboxCenter.X - minDelta;
        var iconRightDist = iconBounds.Right - viewboxCenter.X - minDelta;
        var iconTopDist = iconBounds.Top - viewboxCenter.Y - minDelta;
        var iconBottomDist = iconBounds.Bottom - viewboxCenter.Y - minDelta;

        var viewboxLeftDist = viewbox.Left - viewboxCenter.X;
        var viewboxRightDist = viewbox.Right - viewboxCenter.X;
        var viewboxTopDist = viewbox.Top - viewboxCenter.Y;
        var viewboxBottomDist = viewbox.Bottom - viewboxCenter.Y;

        var maxScale = double.MaxValue;
        TryClampScale(viewboxLeftDist, iconLeftDist, ref maxScale);
        TryClampScale(viewboxRightDist, iconRightDist, ref maxScale);
        TryClampScale(viewboxTopDist, iconTopDist, ref maxScale);
        TryClampScale(viewboxBottomDist, iconBottomDist, ref maxScale);

        if (maxScale > 1000 || maxScale <= 0)
        {
            maxScale = 1.0;
        }

        var transform = Matrix.Identity;
        transform *= Matrix.CreateTranslation(-viewboxCenter.X, -viewboxCenter.Y);
        transform *= Matrix.CreateScale(maxScale, maxScale);
        transform *= Matrix.CreateTranslation(viewboxCenter.X, viewboxCenter.Y);
        return transform;
    }

    private static void TryClampScale(double viewboxDist, double iconDist, ref double maxScale)
    {
        if (Math.Abs(iconDist) <= 0.0001)
        {
            return;
        }

        var scale = viewboxDist / iconDist;
        if (scale > 0 && scale < maxScale)
        {
            maxScale = scale;
        }
    }
}
