using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Int UI values for <see cref="SplitterToken"/> (Figma Tool window 1145:53999).
/// Renders a crisp 1px <c>ColorBorderSecondary</c> hairline with a comfortable 16 DIP drag hit area.
/// </summary>
[ControlTokenRule]
internal sealed class SplitterTokenRule : IControlTokenRule<IntToken, SplitterToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<SplitterToken> target)
    {
        var token    = target.Own;
        var global   = target.Global;
        var language = context.Language;

        token.SplitBarDraggableSize          = 16;
        token.SplitBarSize                   = 1;
        token.SplitTriggerSize               = 6;
        token.SplitBarHandleSize             = token.SplitTriggerSize + global.FontSizeSM * 2;
        var collapseOffset                   = token.SplitBarSize / 2d + 1d;
        token.SplitBarCollapseOffset         = collapseOffset;
        token.SplitBarCollapseOffsetNegative = -(global.FontSizeSM + collapseOffset);
        token.SplitBarCollapseCrossOffset    = -token.SplitBarDraggableSize / 2d;

        token.HandleLineThickness    = token.SplitBarSize;
        token.HandleLineColor        = global.ColorBorderSecondary;
        token.HandleLineHoverColor   = language.BlueAccent;
        token.HandleLineDragColor    = language.BlueAccentActive;
        token.HandleGripColor        = context.Variant.IsDark ? language.Gray6 : language.Gray10;
        token.HandleGripHoverColor   = language.BlueAccent;
        token.HandleGripDragColor    = language.BlueAccentActive;
        token.HandleIconColor        = global.ColorTextSecondary;
        token.HandleIconHoverColor   = global.ColorText;
        token.HandleIconPressedColor = global.ColorText;
        token.HandleIconSize         = global.FontSizeSM;
    }
}
