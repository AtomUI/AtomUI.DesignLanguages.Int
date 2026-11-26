// This code is auto generated. Do not modify.

using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using AtomUI.Controls;
namespace AtomUI.Icons.Int;

public class RunDebugTerminalBuildTerminalOutlined : IntIcon
{
    public RunDebugTerminalBuildTerminalOutlined()
    {
        IconTheme = IconThemeType.Outlined;
        ViewBox = new Rect(0, 0, 16, 16);
    }

    internal override bool HasGeneratedGeometryMetadata => true;
    internal override Rect GeneratedViewBox => new Rect(0, 0, 16, 16);
    internal override Rect GeneratedGeometryBounds => new Rect(2, 3, 12, 10);
    internal override Matrix GeneratedZoomMatrix => new Matrix(1.1428571428571428, 0, 0, 1.1428571428571428, -1.1428571428571423, -1.1428571428571423);

    private static readonly DrawingInstruction[] StaticInstructions = [
        new RectDrawingInstruction()
        {
            Opacity = 1,
            StrokeBrush = IconBrushType.Stroke,
            IsStrokeEnabled = true,
            IsStrokeWidthCustomizable = true,
            IsStrokeLinecapCustomizable = true,
            IsStrokeLinejoinCustomizable = true,
            Rect = new Rect(2, 3, 12, 10),
            RadiusX = 1.5,
            RadiusY = 1.5,
        },
        new PolylineDrawingInstruction()
        {
            Opacity = 1,
            StrokeBrush = IconBrushType.Stroke,
            IsStrokeEnabled = true,
            IsStrokeWidthCustomizable = true,
            IsStrokeLinecapCustomizable = true,
            IsStrokeLinejoinCustomizable = true,
            Points = [new Avalonia.Point(4.5, 6.5), new Avalonia.Point(7, 8.5), new Avalonia.Point(4.5, 10.5)],
        },
        new LineDrawingInstruction()
        {
            Opacity = 1,
            FillBrush = IconBrushType.Stroke,
            StartPoint = new Avalonia.Point(8.5, 10.5),
            EndPoint = new Avalonia.Point(11.5, 10.5),
        },
    ];

    protected override IList<DrawingInstruction> DrawingInstructions => StaticInstructions;
}

