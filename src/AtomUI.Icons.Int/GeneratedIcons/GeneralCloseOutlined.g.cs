// This code is auto generated. Do not modify.

using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using AtomUI.Controls;
namespace AtomUI.Icons.Int;

public class GeneralCloseOutlined : IntIcon
{
    public GeneralCloseOutlined()
    {
        IconTheme = IconThemeType.Outlined;
        ViewBox = new Rect(0, 0, 16, 16);
    }

    internal override bool HasGeneratedGeometryMetadata => true;
    internal override Rect GeneratedViewBox => new Rect(0, 0, 16, 16);
    internal override Rect GeneratedGeometryBounds => new Rect(4, 4, 8, 8);
    internal override Matrix GeneratedZoomMatrix => new Matrix(1.3333333333333333, 0, 0, 1.3333333333333333, -2.6666666666666661, -2.6666666666666661);

    private static readonly DrawingInstruction[] StaticInstructions = [
        new LineDrawingInstruction()
        {
            Opacity = 1,
            FillBrush = IconBrushType.Stroke,
            StartPoint = new Avalonia.Point(4, 4),
            EndPoint = new Avalonia.Point(12, 12),
        },
        new LineDrawingInstruction()
        {
            Opacity = 1,
            FillBrush = IconBrushType.Stroke,
            StartPoint = new Avalonia.Point(12, 4),
            EndPoint = new Avalonia.Point(4, 12),
        },
    ];

    protected override IList<DrawingInstruction> DrawingInstructions => StaticInstructions;
}

