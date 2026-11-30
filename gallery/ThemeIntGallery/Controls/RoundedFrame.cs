using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace ThemeIntGallery.Controls;

/// <summary>
/// A <see cref="Border"/> that clips its child strictly to the inner rounded-rectangle geometry
/// derived from <see cref="Border.CornerRadius"/> and <see cref="Border.BorderThickness"/>.
/// Unlike <see cref="Visual.ClipToBounds"/>, this clips child backgrounds cleanly to rounded corners
/// without clipping the outer <see cref="Border.BoxShadow"/>.
/// </summary>
public class RoundedFrame : Border
{
    static RoundedFrame()
    {
        AffectsArrange<RoundedFrame>(CornerRadiusProperty, BorderThicknessProperty);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var arranged = base.ArrangeOverride(finalSize);
        UpdateChildClip(arranged);
        return arranged;
    }

    private void UpdateChildClip(Size finalSize)
    {
        var child = Child;
        if (child is null)
        {
            return;
        }

        var cr = CornerRadius;
        if (cr.TopLeft <= 0 && cr.TopRight <= 0 && cr.BottomRight <= 0 && cr.BottomLeft <= 0)
        {
            child.Clip = null;
            return;
        }

        var bt = BorderThickness;
        var innerW = Math.Max(0, finalSize.Width - bt.Left - bt.Right);
        var innerH = Math.Max(0, finalSize.Height - bt.Top - bt.Bottom);
        if (innerW <= 0 || innerH <= 0)
        {
            child.Clip = null;
            return;
        }

        // Inset radius by half-stroke to sit cleanly inside the 1px border stroke without gaps or corner bleed.
        var rTL = Math.Max(0, cr.TopLeft - Math.Max(bt.Left, bt.Top) * 0.5);
        var rTR = Math.Max(0, cr.TopRight - Math.Max(bt.Right, bt.Top) * 0.5);
        var rBR = Math.Max(0, cr.BottomRight - Math.Max(bt.Right, bt.Bottom) * 0.5);
        var rBL = Math.Max(0, cr.BottomLeft - Math.Max(bt.Left, bt.Bottom) * 0.5);

        child.Clip = BuildRoundedRectGeometry(innerW, innerH, rTL, rTR, rBR, rBL);
    }

    private static StreamGeometry BuildRoundedRectGeometry(
        double w,
        double h,
        double rTL,
        double rTR,
        double rBR,
        double rBL)
    {
        var maxR = Math.Min(w, h) * 0.5;
        rTL = Math.Min(rTL, maxR);
        rTR = Math.Min(rTR, maxR);
        rBR = Math.Min(rBR, maxR);
        rBL = Math.Min(rBL, maxR);

        var geometry = new StreamGeometry();
        using var ctx = geometry.Open();

        ctx.BeginFigure(new Point(rTL, 0), isFilled: true);
        ctx.LineTo(new Point(w - rTR, 0));
        if (rTR > 0)
        {
            ctx.ArcTo(new Point(w, rTR), new Size(rTR, rTR), 0, false, SweepDirection.Clockwise);
        }

        ctx.LineTo(new Point(w, h - rBR));
        if (rBR > 0)
        {
            ctx.ArcTo(new Point(w - rBR, h), new Size(rBR, rBR), 0, false, SweepDirection.Clockwise);
        }

        ctx.LineTo(new Point(rBL, h));
        if (rBL > 0)
        {
            ctx.ArcTo(new Point(0, h - rBL), new Size(rBL, rBL), 0, false, SweepDirection.Clockwise);
        }

        ctx.LineTo(new Point(0, rTL));
        if (rTL > 0)
        {
            ctx.ArcTo(new Point(rTL, 0), new Size(rTL, rTL), 0, false, SweepDirection.Clockwise);
        }

        ctx.EndFigure(isClosed: true);
        return geometry;
    }
}
