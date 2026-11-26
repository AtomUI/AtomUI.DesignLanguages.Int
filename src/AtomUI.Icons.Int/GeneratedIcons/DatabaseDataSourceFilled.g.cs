// This code is auto generated. Do not modify.

using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using AtomUI.Controls;
namespace AtomUI.Icons.Int;

public class DatabaseDataSourceFilled : IntIcon
{
    public DatabaseDataSourceFilled()
    {
        IconTheme = IconThemeType.Filled;
        ViewBox = new Rect(0, 0, 16, 16);
    }

    internal override bool HasGeneratedGeometryMetadata => true;
    internal override Rect GeneratedViewBox => new Rect(0, 0, 16, 16);
    internal override Rect GeneratedGeometryBounds => new Rect(3, 2.5, 10, 11);
    internal override Matrix GeneratedZoomMatrix => new Matrix(1.1851851851851851, 0, 0, 1.1851851851851851, -1.481481481481481, -1.481481481481481);

    private static readonly DrawingInstruction[] StaticInstructions = [
        new EllipseDrawingInstruction()
        {
            Opacity = 1,
            FillBrush = IconBrushType.Fill,
            Center = new Avalonia.Point(8, 4.5),
            RadiusX = 5,
            RadiusY = 2,
        },
        new PathDrawingInstruction()
        {
            Opacity = 1,
            FillBrush = IconBrushType.Fill,
            Data = StreamGeometry.Parse("M3 4.5 L3 11.5 C3 12.6 5.2 13.5 8 13.5 C10.8 13.5 13 12.6 13 11.5 L13 4.5"),
        },
    ];

    protected override IList<DrawingInstruction> DrawingInstructions => StaticInstructions;
}

