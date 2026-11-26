// This code is auto generated. Do not modify.

using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using AtomUI.Controls;
namespace AtomUI.Icons.Int;

public class RunDebugTerminalBuildRunOutlined : IntIcon
{
    public RunDebugTerminalBuildRunOutlined()
    {
        IconTheme = IconThemeType.Outlined;
        ViewBox = new Rect(0, 0, 16, 16);
    }

    internal override bool HasGeneratedGeometryMetadata => true;
    internal override Rect GeneratedViewBox => new Rect(0, 0, 16, 16);
    internal override Rect GeneratedGeometryBounds => new Rect(4.5, 3, 8.5, 10);
    internal override Matrix GeneratedZoomMatrix => new Matrix(1.2307692307692308, 0, 0, 1.2307692307692308, -1.8461538461538467, -1.8461538461538467);

    private static readonly DrawingInstruction[] StaticInstructions = [
        new PolygonDrawingInstruction()
        {
            Opacity = 1,
            StrokeBrush = IconBrushType.Stroke,
            IsStrokeEnabled = true,
            IsStrokeWidthCustomizable = true,
            IsStrokeLinecapCustomizable = true,
            IsStrokeLinejoinCustomizable = true,
            Points = [new Avalonia.Point(4.5, 3), new Avalonia.Point(13, 8), new Avalonia.Point(4.5, 13)],
        },
    ];

    protected override IList<DrawingInstruction> DrawingInstructions => StaticInstructions;
}

