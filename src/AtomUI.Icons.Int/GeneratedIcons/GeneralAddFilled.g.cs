// This code is auto generated. Do not modify.

using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using AtomUI.Controls;
namespace AtomUI.Icons.Int;

public class GeneralAddFilled : IntIcon
{
    public GeneralAddFilled()
    {
        IconTheme = IconThemeType.Filled;
        ViewBox = new Rect(0, 0, 16, 16);
    }

    internal override bool HasGeneratedGeometryMetadata => true;
    internal override Rect GeneratedViewBox => new Rect(0, 0, 16, 16);
    internal override Rect GeneratedGeometryBounds => new Rect(3, 3, 10, 10);
    internal override Matrix GeneratedZoomMatrix => new Matrix(1.2307692307692308, 0, 0, 1.2307692307692308, -1.8461538461538467, -1.8461538461538467);

    private static readonly DrawingInstruction[] StaticInstructions = [
        new LineDrawingInstruction()
        {
            Opacity = 1,
            FillBrush = IconBrushType.Fill,
            StartPoint = new Avalonia.Point(8, 3),
            EndPoint = new Avalonia.Point(8, 13),
        },
        new LineDrawingInstruction()
        {
            Opacity = 1,
            FillBrush = IconBrushType.Fill,
            StartPoint = new Avalonia.Point(3, 8),
            EndPoint = new Avalonia.Point(13, 8),
        },
    ];

    protected override IList<DrawingInstruction> DrawingInstructions => StaticInstructions;
}

