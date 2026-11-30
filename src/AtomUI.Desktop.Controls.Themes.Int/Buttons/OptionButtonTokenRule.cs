using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Media;
using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>Int UI values for <see cref="OptionButtonToken"/> (aligned with Button 733:46953).</summary>
[ControlTokenRule]
internal sealed class OptionButtonTokenRule : IControlTokenRule<IntToken, OptionButtonToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<OptionButtonToken> target)
    {
        var token    = target.Own;
        var global   = target.Global;
        var language = context.Language;

        ButtonTokenCalculator.CalculateGlobal(in context, global);

        target.SetSolidChecked(target.PrimarySurface, ColorContrast.UseBrandSurface);
        token.ButtonBackground                   = language.ButtonSecondaryBg;
        token.ButtonOutlineCheckedBackground     = Colors.Transparent;
        token.ButtonOutlineCheckedColor          = global.ColorPrimaryText;
        token.ButtonOutlineCheckedHoverColor     = global.ColorPrimaryTextHover;
        token.ButtonOutlineCheckedActiveColor    = global.ColorPrimaryTextActive;
        token.ButtonCheckedBackground            = language.BlueSelectionBg;
        token.ButtonColor                        = global.ColorText;
        token.ButtonCheckedBgDisabled            = global.ControlItemBgActiveDisabled;
        token.ButtonCheckedColorDisabled         = global.ColorTextDisabled;

        token.ContentFontSize     = global.FontSize;
        token.ContentFontSizeSM   = global.FontSizeSM;
        token.ContentFontSizeLG   = global.FontSizeLG;
        token.ContentLineHeight   = global.RelativeLineHeight;
        token.ContentLineHeightSM = global.RelativeLineHeightSM;
        token.ContentLineHeightLG = global.RelativeLineHeightLG;

        var controlHeight   = global.ControlHeight;
        var controlHeightSM = global.ControlHeightSM;
        var controlHeightLG = global.ControlHeightLG;
        var lineWidth       = global.LineWidth;
        token.ButtonPadding = new Thickness(Math.Max(global.PaddingContentHorizontal - lineWidth, 0), 0);

        token.ContentPadding = new Thickness(
            token.ButtonPadding.Left,
            Math.Max((controlHeight - token.ContentFontSize * token.ContentLineHeight) / 2.0 - lineWidth, 0),
            token.ButtonPadding.Right,
            Math.Max((controlHeight - token.ContentFontSize * token.ContentLineHeight) / 2.0 - lineWidth, 0));
        token.ContentPaddingLG = new Thickness(
            token.ButtonPadding.Left,
            Math.Max((controlHeightLG - token.ContentFontSizeLG * token.ContentLineHeightLG) / 2.0 - lineWidth, 0),
            token.ButtonPadding.Right,
            Math.Max((controlHeightLG - token.ContentFontSizeLG * token.ContentLineHeightLG) / 2.0 - lineWidth, 0));
        token.ContentPaddingSM = new Thickness(
            Math.Max(global.ControlPaddingHorizontalSM - lineWidth, 0),
            Math.Max((controlHeightSM - token.ContentFontSizeSM * token.ContentLineHeightSM) / 2.0 - lineWidth, 0));
    }
}
