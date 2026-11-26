// This code is auto generated. Do not modify.

using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using AtomUI.Controls;
namespace AtomUI.Icons.Int;

public class EditorCodeOutlined : IntIcon
{
    public EditorCodeOutlined()
    {
        IconTheme = IconThemeType.Outlined;
        ViewBox = new Rect(0, 0, 16, 16);
    }

    internal override bool HasGeneratedGeometryMetadata => true;
    internal override Rect GeneratedViewBox => new Rect(0, 0, 16, 16);
    internal override Rect GeneratedGeometryBounds => new Rect(2.5, 4.5, 11, 7);
    internal override Matrix GeneratedZoomMatrix => new Matrix(1.1851851851851851, 0, 0, 1.1851851851851851, -1.481481481481481, -1.481481481481481);

    private static readonly DrawingInstruction[] StaticInstructions = [
        new PolylineDrawingInstruction()
        {
            Opacity = 1,
            StrokeBrush = IconBrushType.Stroke,
            IsStrokeEnabled = true,
            IsStrokeWidthCustomizable = true,
            IsStrokeLinecapCustomizable = true,
            IsStrokeLinejoinCustomizable = true,
            Points = [new Avalonia.Point(5.5, 4.5), new Avalonia.Point(2.5, 8), new Avalonia.Point(5.5, 11.5)],
        },
        new PolylineDrawingInstruction()
        {
            Opacity = 1,
            StrokeBrush = IconBrushType.Stroke,
            IsStrokeEnabled = true,
            IsStrokeWidthCustomizable = true,
            IsStrokeLinecapCustomizable = true,
            IsStrokeLinejoinCustomizable = true,
            Points = [new Avalonia.Point(10.5, 4.5), new Avalonia.Point(13.5, 8), new Avalonia.Point(10.5, 11.5)],
        },
    ];

    protected override IList<DrawingInstruction> DrawingInstructions => StaticInstructions;
}

