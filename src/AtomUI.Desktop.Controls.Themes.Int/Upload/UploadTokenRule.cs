using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="UploadToken"/> (Grade B harmonized).</summary>
[ControlTokenRule]
internal sealed class UploadTokenRule : IControlTokenRule<IntToken, UploadToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<UploadToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        global.ColorTextLightSolid = global.ColorWhite;
        token.ActionsColor               = global.ColorIcon;
        token.PictureCardSize            = global.ControlHeightLG * 3.0;
        token.TextListItemMargin         = new Thickness(0, global.UniformlyMarginXS, 0, 0);
        token.TextListNamePadding        = new Thickness(global.UniformlyPaddingXS, 0);
        token.TextListItemPadding        = new Thickness(global.UniformlyPaddingXS, global.UniformlyPaddingXXS);
        token.TextListProgressLineHeight = 2;
        token.TextListProgressPadding    = new Thickness(
            token.TextListItemPadding.Left + global.FontSize + token.TextListNamePadding.Left,
            0,
            token.TextListItemPadding.Right,
            0);

        token.UploadThumbnailSize      = global.FontSizeHeading2;
        token.DragIconSize             = global.FontSizeHeading2 * 2;
        token.DragIconMargin           = new Thickness(0, 0, 0, global.UniformlyMarginSM);
        token.DragHeaderMargin         = new Thickness(0, 0, 0, global.UniformlyMarginXXS);
        var sideInset                  = global.LineWidth;
        token.PictureListItemMargin    = new Thickness(sideInset, global.UniformlyMarginXS, sideInset, 0);
        token.PictureListPreviewerSize = global.SizeXXL;
    }
}
