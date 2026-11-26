// This code is auto generated. Do not modify.

using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using AtomUI.Controls;
namespace AtomUI.Icons.Int;

public class PluginsPluginOutlined : IntIcon
{
    public PluginsPluginOutlined()
    {
        IconTheme = IconThemeType.Outlined;
        ViewBox = new Rect(0, 0, 16, 16);
    }

    internal override bool HasGeneratedGeometryMetadata => true;
    internal override Rect GeneratedViewBox => new Rect(0, 0, 16, 16);
    internal override Rect GeneratedGeometryBounds => new Rect(3, 2.5, 10, 10.5);
    internal override Matrix GeneratedZoomMatrix => new Matrix(1.1851851851851851, 0, 0, 1.1851851851851851, -1.481481481481481, -1.481481481481481);

    private static readonly DrawingInstruction[] StaticInstructions = [
        new RectDrawingInstruction()
        {
            Opacity = 1,
            StrokeBrush = IconBrushType.Stroke,
            IsStrokeEnabled = true,
            IsStrokeWidthCustomizable = true,
            IsStrokeLinecapCustomizable = true,
            IsStrokeLinejoinCustomizable = true,
            Rect = new Rect(3, 5, 10, 8),
            RadiusX = 1.5,
            RadiusY = 1.5,
        },
        new LineDrawingInstruction()
        {
            Opacity = 1,
            FillBrush = IconBrushType.Stroke,
            StartPoint = new Avalonia.Point(6, 2.5),
            EndPoint = new Avalonia.Point(6, 5),
        },
        new LineDrawingInstruction()
        {
            Opacity = 1,
            FillBrush = IconBrushType.Stroke,
            StartPoint = new Avalonia.Point(10, 2.5),
            EndPoint = new Avalonia.Point(10, 5),
        },
    ];

    protected override IList<DrawingInstruction> DrawingInstructions => StaticInstructions;
}

