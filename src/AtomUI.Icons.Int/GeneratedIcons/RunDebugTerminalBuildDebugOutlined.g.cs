// This code is auto generated. Do not modify.

using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using AtomUI.Controls;
namespace AtomUI.Icons.Int;

public class RunDebugTerminalBuildDebugOutlined : IntIcon
{
    public RunDebugTerminalBuildDebugOutlined()
    {
        IconTheme = IconThemeType.Outlined;
        ViewBox = new Rect(0, 0, 16, 16);
    }

    internal override bool HasGeneratedGeometryMetadata => true;
    internal override Rect GeneratedViewBox => new Rect(0, 0, 16, 16);
    internal override Rect GeneratedGeometryBounds => new Rect(4.5, 2.5, 7, 9.5);
    internal override Matrix GeneratedZoomMatrix => new Matrix(1.1851851851851851, 0, 0, 1.1851851851851851, -1.481481481481481, -1.481481481481481);

    private static readonly DrawingInstruction[] StaticInstructions = [
        new CircleDrawingInstruction()
        {
            Opacity = 1,
            StrokeBrush = IconBrushType.Stroke,
            IsStrokeEnabled = true,
            IsStrokeWidthCustomizable = true,
            IsStrokeLinecapCustomizable = true,
            IsStrokeLinejoinCustomizable = true,
            Center = new Avalonia.Point(8, 8.5),
            Radius = 3.5,
        },
        new LineDrawingInstruction()
        {
            Opacity = 1,
            FillBrush = IconBrushType.Stroke,
            StartPoint = new Avalonia.Point(8, 2.5),
            EndPoint = new Avalonia.Point(8, 5),
        },
    ];

    protected override IList<DrawingInstruction> DrawingInstructions => StaticInstructions;
}

