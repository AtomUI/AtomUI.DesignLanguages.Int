using AtomUI.DesignLanguages.Int;
using AtomUI.Media;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Shared Int UI values for the <see cref="AbstractImagePreviewerToken"/> layer (Grade B harmonized).</summary>
public static class ImagePreviewerTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractImagePreviewerToken token)
    {
        // Floating controls sit over arbitrary light/dark media; pair a dark neutral scrim with crisp light icons.
        token.PreviewOperationColor         = global.ColorWhite.SetAlphaF(0.90);
        token.PreviewOperationHoverColor    = global.ColorWhite;
        token.PreviewOperationColorDisabled = global.ColorWhite.SetAlphaF(0.40);
        token.PreviewOperationSize          = global.IconSize;

        token.ErrorIconSize   = global.ControlHeightLG * 1.2;
        token.MaskBgColor     = global.ColorBgMask;
        token.DialogMinWidth  = 710;
        token.DialogMinHeight = 240;
        token.CoverImageWidth = 200;

        token.TitleBarBackgroundColor = context.Variant.IsDark
            ? context.Language.Gray2
            : context.Language.Gray13;

        token.NavButtonBgColor             = context.Language.Gray1.SetAlphaF(0.76);
        token.NavButtonBgHoverColor        = context.Language.Gray1.SetAlphaF(0.88);
        token.FloatToolbarPadding          = new Thickness(global.UniformlyPaddingLG, 0);
        token.FloatToolbarIndicatorPadding = new Thickness(0);
    }
}
