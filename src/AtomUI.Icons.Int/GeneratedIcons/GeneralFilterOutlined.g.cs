// This code is auto generated. Do not modify.

using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using AtomUI.Controls;
namespace AtomUI.Icons.Int;

public class GeneralFilterOutlined : IntIcon
{
    public GeneralFilterOutlined()
    {
        IconTheme = IconThemeType.Outlined;
        ViewBox = new Rect(0, 0, 16, 16);
    }

    internal override bool HasGeneratedGeometryMetadata => true;
    internal override Rect GeneratedViewBox => new Rect(0, 0, 16, 16);
    internal override Rect GeneratedGeometryBounds => new Rect(2, 3, 12, 10);
    internal override Matrix GeneratedZoomMatrix => new Matrix(1.1428571428571428, 0, 0, 1.1428571428571428, -1.1428571428571423, -1.1428571428571423);

    private static readonly DrawingInstruction[] StaticInstructions = [
        new PolygonDrawingInstruction()
        {
            Opacity = 1,
            StrokeBrush = IconBrushType.Stroke,
            IsStrokeEnabled = true,
            IsStrokeWidthCustomizable = true,
            IsStrokeLinecapCustomizable = true,
            IsStrokeLinejoinCustomizable = true,
            Points = [new Avalonia.Point(2, 3), new Avalonia.Point(14, 3), new Avalonia.Point(9.5, 8.5), new Avalonia.Point(9.5, 13), new Avalonia.Point(6.5, 12), new Avalonia.Point(6.5, 8.5)],
        },
    ];

    protected override IList<DrawingInstruction> DrawingInstructions => StaticInstructions;
}

